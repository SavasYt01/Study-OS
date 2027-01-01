using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services.Integration;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>
/// Faz 18 — Öğretmen orkestratörü.
///
/// Sorumlulukları: oturum yönetimi, bağlam kurma, prompt üretimi, sağlayıcı
/// seçimi/fallback, kalıcı kayıt ve şeffaf bağlam özeti.
///
/// Sınırlar (proje kuralları): kesin doğruluk/mastery kararı burada verilmez;
/// quiz deterministik TeachingSessionService'tedir. LLM kullanılamadığında
/// yanıtlar "offline" provider_kind ile kural tabanlı öğretmenden gelir ve
/// bu dürüstçe etiketlenir.
/// </summary>
public sealed class TutorOrchestrator : ITutorOrchestrator
{
    private readonly EntityRepository _repository;
    private readonly AiProviderManager _providers;
    private readonly StudentContextService _studentContext;
    private readonly EducationContentService _content;
    private readonly TeachingSessionService _teaching;
    private readonly LocalRuleTeacher _localTeacher;
    private readonly LearningActivityService _activities;
    private readonly AiSkillFileService? _skill;
    private readonly StudentSnapshotService _snapshot;
    private readonly TutorActionExecutor _actionExecutor;

    public TutorOrchestrator(
        EntityRepository repository,
        AiProviderManager providers,
        StudentContextService? studentContext = null,
        EducationContentService? content = null,
        TeachingSessionService? teaching = null,
        AiSkillFileService? skill = null)
    {
        _repository = repository;
        _providers = providers;
        _studentContext = studentContext ?? new StudentContextService(repository);
        _content = content ?? new EducationContentService(repository);
        _teaching = teaching ?? new TeachingSessionService(repository);
        _localTeacher = new LocalRuleTeacher(repository, _content, _teaching);
        _activities = new LearningActivityService(repository);
        _snapshot = new StudentSnapshotService(repository);
        _actionExecutor = new TutorActionExecutor(repository);
        // skill.md yalnız üretimde (AiSkillFileService) bağlanır; testler
        // gerçek %APPDATA% yerine kendi geçici yollarını geçirir.
        _skill = skill;
    }

    /// <summary>Öğretmen beceri dosyası (skill.md); bağlanmadıysa boş.</summary>
    private async Task<string?> LoadSkillAsync(CancellationToken cancellationToken) =>
        _skill is null ? null : await _skill.LoadAsync(cancellationToken);

    public async Task<TutorResponse> AskAsync(TutorRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.UserMessage))
            throw new ArgumentException("Soru metni boş olamaz.", nameof(request));

        // P4-01 genişletmesi: kullanıcı açık bir oturum ID'si verse bile, oturumun
        // konu ve modu isteğin konu/modu ile eşleşmeli; aksi halde eski konu
        // turları yeni konuya karışmasın diye yeni oturum açılır.
        TutorChatSession? session = null;
        if (request.SessionId is long existing)
        {
            var stored = await GetSessionAsync(existing);
            if (stored is { Status: "active" } && SessionMatches(stored, request.TopicKey, request.Mode))
            {
                session = stored;
            }
        }
        session ??= await GetOrCreateActiveSessionAsync(request.TopicKey, request.Mode, request.PreferredProvider);

        var recent = await GetRecentTurnsAsync(session.Id, TutorContextBuilder.MaxRecentTurns);
        var contextText = await BuildContextTextAsync(
            request.TopicKey, request.ActiveStep, request.Student, recent, request.Mode,
            request.Screen, cancellationToken);
        // skill.md (öğretmen becerisi) sistem prompt'unun İLK bölümüdür:
        // Groq ve Gemini önce dosyadaki kuralları okur. Faz 34: ana sohbet
        // yolunda tarih + uygulama işlemi (doğrudan yetki) açıkça verilir.
        var systemPrompt = TutorPromptBuilder.BuildSystemPrompt(
            contextText, request.Mode, await LoadSkillAsync(cancellationToken),
            today: DateTime.Now, allowActions: true);

        var turns = new List<ChatTurn>(recent) { ChatTurn.User(request.UserMessage) };
        var localContext = new LocalTeacherContext(
            request.UserMessage, request.TopicKey, request.ActiveStep,
            request.TeachingSessionId, request.Intent);
        var answer = await _providers.AskChatAsync(
            request.PreferredProvider, systemPrompt, turns, request.Student,
            cancellationToken, localContext, _localTeacher);

        var turnIndex = await NextTurnIndexAsync(session.Id);
        var parsed = TutorResponseParser.TryParse(answer.Answer);
        var text = !string.IsNullOrWhiteSpace(parsed?.Answer) ? parsed!.Answer! : answer.Answer;

        // Faz 34 — doğrudan işlem yetkisi: yalnızca LLM sağlayıcı (çevrimdışı
        // değil) beyaz liste eylemlerini yürütür; sonuç yanıta dürüstçe eklenir
        // ve konuşma geçmişine (ai_interactions.response) böyle girer.
        IReadOnlyList<TutorActionResult> actionResults = [];
        if (parsed is { Actions.Count: > 0 } && answer.ProviderKind != OfflineTutorProvider.KindName)
        {
            actionResults = await _actionExecutor.ExecuteAsync(
                parsed.Actions, request.TopicKey, $"ai-action:{session.Id}:{turnIndex}",
                cancellationToken: cancellationToken);
            var report = TutorActionExecutor.BuildReport(actionResults);
            if (report.Length > 0) text += "\n\n" + report;
        }

        await _repository.InsertAsync("ai_interactions", new Dictionary<string, object?>
        {
            ["prompt"] = request.UserMessage,
            // Konuşma hafızasına temiz metin girer: modelin ham JSON'u değil,
            // öğrencinin gördüğü yanıt hatırlanır ve sonraki turlara o beslenir.
            ["response"] = text,
            ["context_key"] = answer.ProviderKind,
            ["session_id"] = session.Id,
            ["turn_index"] = turnIndex,
            ["model"] = answer.Model
        });
        await _activities.RecordAsync(new LearningActivityRecord(
            $"ai-chat:{session.Id}:{turnIndex}", "ai", "ai_answer", request.TopicKey,
            Detail: answer.ProviderKind));

        var topicTitle = string.IsNullOrWhiteSpace(request.TopicKey)
            ? null
            : (await _content.GetTopicAsync(request.TopicKey))?.Title;
        var summary = BuildSummary(topicTitle, request.Student, recent.Count, contextText.Length, answer.ProviderKind);

        return new TutorResponse(
            text,
            answer.ProviderKind,
            session.Id,
            summary,
            answer.FallbackReason,
            answer.Model,
            parsed?.FollowUp,
            parsed?.Misconception,
            parsed?.NextAction ?? "continue",
            parsed?.ConfidenceLabel ?? "medium",
            actionResults.Count == 0
                ? null
                : actionResults.Where(r => r.Success).Select(r => r.Message).ToList());
    }

    public async Task<TutorStepEnrichment?> EnrichStepAsync(
        string topicKey, TeachingStep step, string preferredProvider, CancellationToken cancellationToken = default)
    {
        // Yalnızca anlatım adımları zenginleştirilir; quiz/cevap adımlarına
        // LLM karışmaz (deterministik çekirdek korunur).
        if (step.Kind is not (TeachingContextBuilder.KindConcept or TeachingContextBuilder.KindExample
            or TeachingContextBuilder.KindRule or TeachingContextBuilder.KindSummary))
        {
            return null;
        }

        if (preferredProvider == OfflineTutorProvider.KindName)
        {
            return null; // Kural tabanlı modda sahte "AI anlatımı" üretilmez.
        }

        var detail = await _content.GetTopicAsync(topicKey);
        var contextText = detail is null ? string.Empty : Truncate(TeachingContextBuilder.BuildContextText(detail), 4000);
        var system = TutorPromptBuilder.BuildSystemPrompt(
            contextText, TutorRequest.ModeGuided, await LoadSkillAsync(cancellationToken));
        var user = TutorPromptBuilder.BuildStepEnrichmentPrompt(detail?.Title ?? topicKey, step, "Standart");

        try
        {
            var answer = await _providers.AskChatAsync(
                preferredProvider, system, [ChatTurn.User(user)], await _studentContext.BuildAsync(),
                cancellationToken);
            if (answer.ProviderKind == OfflineTutorProvider.KindName || string.IsNullOrWhiteSpace(answer.Answer))
            {
                return null; // Düşüş gerçekleştiyse zenginleştirme yok; deterministik metin kalır.
            }

            return new TutorStepEnrichment(answer.Answer.Trim(), answer.ProviderKind, answer.Model);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null; // Zenginleştirme isteğe bağlıdır; hata ders akışını bozmaz.
        }
    }

    public async Task<TutorAnswerReview?> ReviewAnswerAsync(
        string topicKey, TeachingStep step, string studentAnswer, TeachingEvaluation evaluation,
        string preferredProvider, CancellationToken cancellationToken = default)
    {
        // Quiz kararına LLM karışmaz; koçluk da üretilmez.
        if (step.Kind == TeachingContextBuilder.KindQuiz) return null;
        if (!step.ExpectsAnswer) return null;
        if (preferredProvider == OfflineTutorProvider.KindName) return null;

        var detail = await _content.GetTopicAsync(topicKey);
        var contextText = detail is null ? string.Empty : Truncate(TeachingContextBuilder.BuildContextText(detail), 3000);
        var system = TutorPromptBuilder.BuildSystemPrompt(
            contextText, TutorRequest.ModeGuided, await LoadSkillAsync(cancellationToken));
        var user = TutorPromptBuilder.BuildAnswerReviewPrompt(detail?.Title ?? topicKey, step, studentAnswer, evaluation);

        try
        {
            var answer = await _providers.AskChatAsync(
                preferredProvider, system, [ChatTurn.User(user)], await _studentContext.BuildAsync(),
                cancellationToken);
            if (answer.ProviderKind == OfflineTutorProvider.KindName) return null;

            var parsed = TutorResponseParser.TryParse(answer.Answer);
            if (parsed is null || string.IsNullOrWhiteSpace(parsed.Answer))
            {
                return null; // Bozuk JSON: güvenli fallback — deterministik geri bildirim korunur.
            }

            return new TutorAnswerReview(
                parsed.Answer!,
                answer.ProviderKind,
                parsed.FollowUp,
                parsed.Misconception,
                parsed.NextAction,
                parsed.ConfidenceLabel);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Faz 21 (P21-03) — çözüm koçu ipucu. Çevrimdışı sağlayıcıda null döner
    /// (deterministik SolutionCoachService ipucu kullanılır; sahte AI üretilmez).
    /// Model çözümü baştan verirse yanıt <see cref="SolutionCoachService.LooksLikeFullSolution"/>
    /// ile reddedilir ve null dönülür.
    /// </summary>
    public async Task<TutorExerciseCoach?> CoachExerciseAsync(
        string topicKey, LessonExerciseItem exercise, int revealLevel,
        string preferredProvider, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        if (preferredProvider == OfflineTutorProvider.KindName)
        {
            return null; // Kural tabanlı modda sahte "AI ipucu" üretilmez.
        }

        var steps = SolutionCoachService.SplitSteps(exercise.Solution);
        var detail = string.IsNullOrWhiteSpace(topicKey) ? null : await _content.GetTopicAsync(topicKey);
        var system = TutorPromptBuilder.BuildSystemPrompt(
            detail is null ? string.Empty : Truncate(TeachingContextBuilder.BuildContextText(detail), 2500),
            TutorRequest.ModeGuided, await LoadSkillAsync(cancellationToken));
        var user = TutorPromptBuilder.BuildSolutionCoachPrompt(
            detail?.Title ?? topicKey, exercise, revealLevel, steps.Count);

        try
        {
            var answer = await _providers.AskChatAsync(
                preferredProvider, system, [ChatTurn.User(user)], await _studentContext.BuildAsync(),
                cancellationToken);
            if (answer.ProviderKind == OfflineTutorProvider.KindName ||
                string.IsNullOrWhiteSpace(answer.Answer))
            {
                return null;
            }

            var hint = answer.Answer.Trim();
            if (SolutionCoachService.LooksLikeFullSolution(hint, exercise.Solution))
            {
                return null; // Çözüm baştan verildi: deterministik koç akışı korunur.
            }

            return new TutorExerciseCoach(hint, answer.ProviderKind, answer.Model);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null; // Koçluk isteğe bağlıdır; hata ders akışını bozmaz.
        }
    }

    /// <summary>
    /// Faz 20 (P20-02) — kod koçu ipucu. Çevrimdışı sağlayıcıda null döner
    /// (deterministik CodeCoachService mesajı kullanılır; sahte AI üretilmez).
    /// Model örnek çözümü baştan verirse yanıt
    /// <see cref="SolutionCoachService.LooksLikeFullSolution"/> ile reddedilir.
    /// </summary>
    public async Task<TutorExerciseCoach?> CoachCodeStepAsync(
        ProjectStepDefinition step, string mode, string studentCode, int revealLevel,
        string preferredProvider, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(step);
        if (preferredProvider == OfflineTutorProvider.KindName)
        {
            return null; // Kural tabanlı modda sahte "AI ipucu" üretilmez.
        }

        var segments = SolutionCoachService.SplitSteps(step.SolutionExample);
        var system = TutorPromptBuilder.BuildSystemPrompt(
            Truncate(TutorPromptBuilder.BuildCodeCoachContext(step), 2000), TutorRequest.ModeGuided,
            await LoadSkillAsync(cancellationToken));
        var user = TutorPromptBuilder.BuildCodeCoachPrompt(
            step, mode, studentCode, revealLevel, segments.Count);

        try
        {
            var answer = await _providers.AskChatAsync(
                preferredProvider, system, [ChatTurn.User(user)], await _studentContext.BuildAsync(),
                cancellationToken);
            if (answer.ProviderKind == OfflineTutorProvider.KindName ||
                string.IsNullOrWhiteSpace(answer.Answer))
            {
                return null;
            }

            var hint = answer.Answer.Trim();
            if (SolutionCoachService.LooksLikeFullSolution(hint, step.SolutionExample))
            {
                return null; // Çözüm baştan verildi: deterministik koç akışı korunur.
            }

            return new TutorExerciseCoach(hint, answer.ProviderKind, answer.Model);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null; // Koçluk isteğe bağlıdır; hata akışı bozmaz.
        }
    }

    public async Task<TutorChatSession> GetOrCreateActiveSessionAsync(        string? topicKey, string mode, string providerPreference)
    {
        // P4-01: aktif oturum yalnızca aynı konu + mod içinde yeniden kullanılır.
        // Farklı konuya/moda geçişte önceki oturumun bağlamı karışmaz.
        var storedMode = mode == TutorRequest.ModeReview ? "review" : "chat";
        var topic = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey;
        var rows = await _repository.QueryAsync(
            """
            SELECT id, session_key, topic_key, mode, status, provider_preference, started_at
            FROM ai_chat_sessions
            WHERE status = 'active'
              AND mode = $mode
              AND (($topic IS NULL AND topic_key IS NULL) OR topic_key = $topic)
            ORDER BY id DESC LIMIT 1;
            """,
            ("$mode", storedMode), ("$topic", topic));
        if (rows.Count > 0)
        {
            return MapSession(rows[0]);
        }

        var sessionKey = "chat:" + Guid.NewGuid().ToString("N");
        var id = await _repository.InsertAsync("ai_chat_sessions", new Dictionary<string, object?>
        {
            ["session_key"] = sessionKey,
            ["topic_key"] = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey,
            ["mode"] = storedMode,
            ["status"] = "active",
            ["provider_preference"] = providerPreference,
            ["started_at"] = Now()
        });
        return new TutorChatSession(id, sessionKey, topicKey,
            storedMode, "active", providerPreference, Now());
    }

    public async Task EndSessionAsync(long sessionId)
    {
        await _repository.ExecuteAsync(
            "UPDATE ai_chat_sessions SET status = 'ended', ended_at = $now WHERE id = $id AND status = 'active';",
            ("$now", Now()), ("$id", sessionId));
    }

    public async Task<string> BuildContextSummaryAsync(string? topicKey, int recentTurnCount)
    {
        var student = await _studentContext.BuildAsync();
        var topicTitle = string.IsNullOrWhiteSpace(topicKey)
            ? null
            : (await _content.GetTopicAsync(topicKey))?.Title;
        return BuildSummary(topicTitle, student, recentTurnCount, 0, null);
    }

    /// <summary>Modelle paylaşılacak bağlam metni (bütçe dahilinde).</summary>
    private async Task<string> BuildContextTextAsync(
        string? topicKey, TeachingStep? activeStep, StudentContext student,
        IReadOnlyList<ChatTurn> recentTurns, string mode, string? screen = null,
        CancellationToken cancellationToken = default)
    {
        TopicDetail? detail = null;
        if (!string.IsNullOrWhiteSpace(topicKey))
        {
            detail = await _content.GetTopicAsync(topicKey);
        }

        var packText = detail is null ? null : await BuildTeachingPackTextAsync(topicKey!);
        IReadOnlyList<MisconceptionSummary> misconceptions = string.IsNullOrWhiteSpace(topicKey)
            ? Array.Empty<MisconceptionSummary>()
            : await _teaching.GetMisconceptionsAsync(topicKey, days: 180, take: 5);

        var input = new TutorContextInput(
            mode,
            student,
            detail?.Title,
            detail is null ? null : Truncate(TeachingContextBuilder.BuildContextText(detail), 3500),
            packText,
            activeStep is null ? null : Truncate(DescribeStep(activeStep), 800),
            misconceptions,
            recentTurns,
            await BuildGoalNoteAsync(),
            StudentSnapshotText: await BuildSnapshotTextAsync(cancellationToken),
            ScreenLabel: ScreenLabelFor(screen));

        var context = TutorContextBuilder.Build(input);
        // Gizlilik varsayılanı: hafıza notları, kurs eşleştirmeleri ve harici
        // eğitim metadata'ları ancak kullanıcı açıkça paylaşımı onaylarsa bağlama eklenir.
        if (!await AiProviderPreference.IsLearningContextSharingAllowedAsync(_repository))
        {
            return context;
        }

        // Faz 2: kayıtlı öğrenci hafıza notları (güvenilmez veri olarak etiketli)
        // ve kullanıcı onaylı harici kurs↔konu eşleştirmeleri bağlama eklenir.
        var memory = await new StudentMemoryService(_repository).GetContextTextAsync(topicKey);
        var mappings = await new ExternalLearningService(_repository).GetConfirmedMappingContextTextAsync();
        var external = await BuildExternalLearningContextAsync();
        var extras = string.Join("\n\n", new[] { memory, mappings, external }.Where(text => !string.IsNullOrEmpty(text)));
        return string.IsNullOrEmpty(extras) ? context : context + "\n\n" + extras;
    }

    /// <summary>Billy her yerde: isteğin geldiği ekranın kısa Türkçe etiketi.</summary>
    private static string? ScreenLabelFor(string? screen) => screen switch
    {
        TutorRequest.ScreenAi => "AI öğretmen sohbeti",
        TutorRequest.ScreenLearning => "Öğrenme Merkezi",
        TutorRequest.ScreenEnglish => "İngilizce Hub",
        TutorRequest.ScreenSoftware => "Yazılım Laboratuvarı",
        TutorRequest.ScreenPlan => "Plan ekranı",
        _ => null
    };

    /// <summary>
    /// Gerçek ilerleme snapshot'ı (XP/sınav/etkinlik/kütüphane). Hata
    /// durumunda bağlam sessizce bu bölümsüz kalır; sohbet bozulmaz.
    /// </summary>
    private async Task<string?> BuildSnapshotTextAsync(CancellationToken cancellationToken)
    {
        try
        {
            var text = await _snapshot.BuildContextTextAsync(cancellationToken);
            return string.IsNullOrWhiteSpace(text) ? null : text;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Phase 7: yalnızca kullanıcı tarafından bildirilen/izinli harici ilerleme
    /// metadata'sını (kurs başlığı, etkinlik türü, süre, kullanıcı notu) bağlama ekler.
    /// Ders içeriği, video veya Billy konuşması eklenmez; tablo yoksa/hata olursa
    /// ana sohbet bağlamı etkilenmez.
    /// </summary>
    private async Task<string> BuildExternalLearningContextAsync()
    {
        try
        {
            var rows = await _repository.QueryAsync(
                """
                SELECT c.title AS course, e.activity_type, e.activity_date_utc, e.duration_minutes, e.user_note
                FROM external_learning_events e
                JOIN external_courses c ON c.id = e.course_id
                ORDER BY e.activity_date_utc DESC, e.id DESC LIMIT 5;
                """);
            if (rows.Count == 0) return string.Empty;

            var lines = rows.Select(row =>
            {
                var note = row.Text("user_note");
                return $"- {row.Text("course")}: {row.Text("activity_type")} " +
                       $"({row.Text("activity_date_utc")}, {Convert.ToInt32(row.Number("duration_minutes"))} dk)" +
                       (string.IsNullOrWhiteSpace(note) ? "" : $" — not: {note}");
            });
            return "HARİCİ EĞİTİM (manuel/izinli kayıtlar; içerik kopyalanmadı):\n" + string.Join("\n", lines);
        }
        catch
        {
            // Harici bağlam zenginleştirme ana sohbet bağlamını bozmaz.
            return string.Empty;
        }
    }

    /// <summary>
    /// Faz 18-F — Konu öğretim paketi (v33 alanları). Alanlar boşsa metin
    /// üretilmez; deterministik içerik (explanation/examples/rules) bağlamda
    /// zaten yer alır. Sütunlar henüz yoksa (migrate edilmemiş DB) sessizce
    /// boş geçilir.
    /// </summary>
    private async Task<string?> BuildTeachingPackTextAsync(string topicKey)
    {
        try
        {
            var rows = await _repository.QueryAsync(
                """
                SELECT teacher_intro, acceptable_answers, mastery_goal
                FROM content_topics WHERE stable_key = $key;
                """,
                ("$key", topicKey));
            if (rows.Count == 0) return null;

            var parts = new List<string>();
            var intro = rows[0].Text("teacher_intro");
            var answers = rows[0].Text("acceptable_answers");
            var goal = rows[0].Text("mastery_goal");
            if (!string.IsNullOrWhiteSpace(intro)) parts.Add("Öğretmen girişi: " + intro);
            if (!string.IsNullOrWhiteSpace(answers)) parts.Add("Kabul edilen cevaplar: " + answers);
            if (!string.IsNullOrWhiteSpace(goal)) parts.Add("Ustalık hedefi: " + goal);
            return parts.Count == 0 ? null : string.Join("\n", parts);
        }
        catch
        {
            return null;
        }
    }

    private async Task<string?> BuildGoalNoteAsync()
    {
        try
        {
            var rows = await _repository.QueryAsync(
                "SELECT target_program, english_level FROM student_profile WHERE id = 1;");
            if (rows.Count == 0) return null;
            var parts = new List<string>();
            var program = rows[0].Text("target_program");
            var english = rows[0].Text("english_level");
            if (!string.IsNullOrWhiteSpace(program)) parts.Add(program);
            if (!string.IsNullOrWhiteSpace(english)) parts.Add("İngilizce: " + english);
            return parts.Count == 0 ? null : string.Join(" · ", parts);
        }
        catch
        {
            return null;
        }
    }

    public async Task<IReadOnlyList<ChatTurn>> GetRecentTurnsAsync(long sessionId, int take)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT prompt, response
            FROM ai_interactions
            WHERE session_id = $id AND prompt IS NOT NULL AND response IS NOT NULL
            ORDER BY id DESC
            LIMIT $take;
            """,
            ("$id", sessionId), ("$take", Math.Clamp(take, 1, TutorContextBuilder.MaxRecentTurns)));
        var turns = new List<ChatTurn>();
        foreach (var row in Enumerable.Reverse(rows))
        {
            turns.Add(ChatTurn.User(row.Text("prompt") ?? ""));
            turns.Add(ChatTurn.Assistant(row.Text("response") ?? ""));
        }
        return turns;
    }

    private async Task<TutorChatSession?> GetSessionAsync(long sessionId)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT id, session_key, topic_key, mode, status, provider_preference, started_at
            FROM ai_chat_sessions WHERE id = $id;
            """,
            ("$id", sessionId));
        return rows.Count == 0 ? null : MapSession(rows[0]);
    }

    /// <summary>Oturumun konu + modu, isteğin konu/modu ile eşleşiyor mu?</summary>
    private static bool SessionMatches(TutorChatSession session, string? topicKey, string mode)
    {
        var topic = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey;
        var storedMode = mode == TutorRequest.ModeReview ? "review" : "chat";
        return string.Equals(session.TopicKey, topic, StringComparison.Ordinal)
               && string.Equals(session.Mode, storedMode, StringComparison.Ordinal);
    }

    private async Task<int> NextTurnIndexAsync(long sessionId)
    {
        var rows = await _repository.QueryAsync(
            "SELECT COALESCE(MAX(turn_index), -1) + 1 AS next FROM ai_interactions WHERE session_id = $id;",
            ("$id", sessionId));
        return rows.Count == 0 ? 0 : Convert.ToInt32(rows[0].Number("next"));
    }

    private static string BuildSummary(
        string? topicTitle, StudentContext student, int recentTurns, int contextLength, string? providerKind)
    {
        var parts = new List<string>();
        parts.Add(string.IsNullOrWhiteSpace(topicTitle) ? "Konu seçilmedi" : "Konu: " + topicTitle);
        parts.Add($"{recentTurns} önceki tur bağlamda");
        if (contextLength > 0)
        {
            parts.Add($"bağlam {contextLength.ToString("N0", CultureInfo.InvariantCulture)} karakter");
        }
        parts.Add(TutorContextBuilder.BuildStudentLine(student));
        if (providerKind is not null)
        {
            // Groq/Gemini bulut LLM'lerini "çevrimdışı kural tabanlı" diye
            // etiketleme; bilinmeyen sağlayıcılar da offline gibi gösterilmesin.
            parts.Add(providerKind switch
            {
                OfflineTutorProvider.KindName => "yanıt: çevrimdışı kural tabanlı (LLM değil)",
                // "ollama" yalnızca eski kayıtların dürüst etiketi; yeni isteklerde üretilmez.
                "ollama" => "yanıt: yerel LLM (Ollama)",
                ExternalTutorProvider.KindName => "yanıt: harici LLM",
                GroqTutorProvider.KindName => "yanıt: Groq bulut LLM",
                GeminiTutorProvider.KindName => "yanıt: Gemini bulut LLM",
                _ => $"yanıt: {providerKind} sağlayıcı"
            });
        }
        return string.Join(" · ", parts);
    }

    private static string DescribeStep(TeachingStep step) =>
        $"{step.KindLabel}: {step.TeacherContent}\n{step.Prompt}";

    private static string Truncate(string value, int maxChars) =>
        value.Length <= maxChars ? value : value[..maxChars] + "…";

    private static TutorChatSession MapSession(EntityRow row) => new(
        Convert.ToInt64(row.Number("id")),
        row.Text("session_key") ?? "",
        row.Text("topic_key"),
        row.Text("mode") ?? "chat",
        row.Text("status") ?? "active",
        row.Text("provider_preference") ?? "offline",
        row.Text("started_at") ?? "");

    private static string Now() =>
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
