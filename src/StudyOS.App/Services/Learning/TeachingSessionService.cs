using System.Globalization;
using System.Text;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// AI Öğretmen için seçilebilir konu. ToString, ComboBox seçim kutusunda
/// ham record metni yerine okunur konu başlığını gösterir.
/// </summary>
public sealed record TeachingTopicOption(string Key, string Title, string TrackKey)
{
    public override string ToString() => Title;
}

/// <summary>Öğretim oturumunun anlık durumu.</summary>
public sealed record TeachingSessionState(
    long Id,
    string SessionKey,
    string TopicKey,
    string TopicTitle,
    string Mode,
    string Difficulty,
    string Status,
    int Step,
    int TotalSteps,
    string Report)
{
    public bool IsActive => Status == "active";
    public bool IsCompleted => Status == "completed";
    public int DisplayStep => Math.Min(Step + 1, Math.Max(TotalSteps, 1));
}

/// <summary>Bir cevabın değerlendirilmesi ve oturumun yeni durumu.</summary>
public sealed record TeachingStepResult(
    bool? IsCorrect,
    string Feedback,
    string? Misconception,
    TeachingSessionState State,
    TeachingStep? NextStep);

/// <summary>Kaydedilmiş bir öğretmen/öğrenci turu.</summary>
public sealed record TeachingTurn(
    long Id,
    int TurnIndex,
    string Role,
    string Content,
    string StepKind,
    string CreatedAt);

/// <summary>Faz 4: derslerde gözlenen hata örüntüsü (yalnızca gerçek kayıtlardan).</summary>
public sealed record MisconceptionSummary(string Label, int Count, string? TopicKey);

/// <summary>
/// Faz 3 — Rehberli AI öğretim oturumu.
///
/// Akış tamamen yerel veriyle belirlenir: konu içeriğinden adımlar üretilir,
/// öğrenci cevabı deterministik değerlendiriciyle puanlanır ve her cevap
/// <c>mastery_evidence</c> ile birleşik öğrenme akışına yazılır. Dış sağlayıcı
/// kullanılsa bile değerlendirme ve ilerleme bu servistedir; sağlayıcı yalnızca
/// anlatım metnini zenginleştirebilir.
/// </summary>
public sealed class TeachingSessionService
{
    public const string ModeGuided = "guided";
    public const string ModePractice = "practice";
    public const string ModeReview = "review";

    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;
    private readonly LessonSessionService _lessons;
    private readonly LearningActivityService _activities;

    public TeachingSessionService(EntityRepository repository)
    {
        _repository = repository;
        _content = new EducationContentService(repository);
        _lessons = new LessonSessionService(repository);
        _activities = new LearningActivityService(repository);
    }

    /// <summary>Ders başlatılabilir konular (yalnızca hazır içerik).</summary>
    public async Task<IReadOnlyList<TeachingTopicOption>> GetTopicsAsync()
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT stable_key, title, track_key
            FROM content_topics
            WHERE content_status = 'ready'
            ORDER BY track_key, sort_order, title;
            """);
        return rows.Select(r => new TeachingTopicOption(
            r.Text("stable_key") ?? "",
            r.Text("title") ?? "",
            r.Text("track_key") ?? "")).ToList();
    }

    /// <summary>Yeni öğretim oturumu açar ve ilk adımı döndürür.</summary>
    public async Task<(TeachingSessionState State, TeachingStep Step)> StartAsync(
        string topicKey, string mode = ModeGuided, string difficulty = "standard", int? startStep = null)
    {
        if (string.IsNullOrWhiteSpace(topicKey))
            throw new ArgumentException("Konu anahtarı boş olamaz.", nameof(topicKey));
        if (mode is not (ModeGuided or ModePractice or ModeReview))
            throw new ArgumentOutOfRangeException(nameof(mode), "Geçersiz ders modu.");
        if (difficulty is not ("easy" or "standard" or "hard"))
            difficulty = "standard";

        var detail = await _content.GetTopicAsync(topicKey)
            ?? throw new InvalidOperationException("Konu bulunamadı.");
        var steps = TeachingContextBuilder.BuildSteps(detail, difficulty);
        if (steps.Count == 0)
            throw new InvalidOperationException("Bu konu için öğretim adımı üretilemedi.");
        var initialStep = startStep is null ? 0 : Math.Clamp(startStep.Value, 0, steps.Count - 1);
        var sessionKey = "teach:" + Guid.NewGuid().ToString("N");

        var id = await _repository.InsertAsync("teaching_sessions", new Dictionary<string, object?>
        {
            ["session_key"] = sessionKey,
            ["topic_key"] = topicKey,
            ["mode"] = mode,
            ["difficulty"] = difficulty,
            ["status"] = "active",
            ["step"] = initialStep,
            ["total_steps"] = steps.Count,
            ["report"] = "",
            ["started_at"] = Now()
        });

        await InsertTeacherTurnAsync(id, 0, steps[initialStep]);
        await _activities.RecordAsync(new LearningActivityRecord(
            "teaching-start:" + sessionKey, "ai", "teaching_started", topicKey,
            Detail: mode + "/" + difficulty));

        var state = new TeachingSessionState(
            id, sessionKey, topicKey, detail.Title, mode, difficulty, "active", initialStep, steps.Count, "");
        return (state, steps[initialStep]);
    }

    /// <summary>Mevcut soru kayıtlarından ilk mini test adımında yeni bir oturum açar.</summary>
    public async Task<(TeachingSessionState State, TeachingStep Step)> StartMiniQuizAsync(
        string topicKey, string difficulty = "standard")
    {
        var detail = await _content.GetTopicAsync(topicKey)
            ?? throw new InvalidOperationException("Konu bulunamadı.");
        var steps = TeachingContextBuilder.BuildSteps(detail, difficulty);
        var quizIndex = -1;
        for (var index = 0; index < steps.Count; index++)
        {
            if (steps[index].Kind == TeachingContextBuilder.KindQuiz)
            {
                quizIndex = index;
                break;
            }
        }
        if (quizIndex < 0)
            throw new InvalidOperationException("Bu konu için mini test sorusu bulunamadı.");

        var existing = await GetActiveSessionAsync(topicKey);
        if (existing is not null)
        {
            await AbandonAsync(existing.Id);
        }
        return await StartAsync(topicKey, ModePractice, difficulty, quizIndex);
    }

    /// <summary>Açık oturumun durumunu okur; yoksa null.</summary>
    public async Task<TeachingSessionState?> GetStateAsync(long sessionId)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT s.*, COALESCE(c.title, '') AS topic_title
            FROM teaching_sessions s
            LEFT JOIN content_topics c ON c.stable_key = s.topic_key
            WHERE s.id = $id;
            """,
            ("$id", sessionId));
        return rows.Count == 0 ? null : MapState(rows[0]);
    }

    /// <summary>Konu için en son açık oturumu bulur.</summary>
    public async Task<TeachingSessionState?> GetActiveSessionAsync(string topicKey)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT s.*, COALESCE(c.title, '') AS topic_title
            FROM teaching_sessions s
            LEFT JOIN content_topics c ON c.stable_key = s.topic_key
            WHERE s.topic_key = $topic AND s.status = 'active'
            ORDER BY s.id DESC LIMIT 1;
            """,
            ("$topic", topicKey));
        return rows.Count == 0 ? null : MapState(rows[0]);
    }

    /// <summary>Oturumun adımlarını içerikten yeniden üretir.</summary>
    public async Task<IReadOnlyList<TeachingStep>> GetStepsAsync(TeachingSessionState state)
    {
        var detail = await _content.GetTopicAsync(state.TopicKey);
        return detail is null
            ? []
            : TeachingContextBuilder.BuildSteps(detail, state.Difficulty);
    }

    /// <summary>Oturumun geçerli adımı; oturum bittiyse null.</summary>
    public async Task<TeachingStep?> GetCurrentStepAsync(TeachingSessionState state)
    {
        if (!state.IsActive) return null;
        var steps = await GetStepsAsync(state);
        return state.Step >= 0 && state.Step < steps.Count ? steps[state.Step] : null;
    }

    /// <summary>Zorluk etiketi; raporda ve arayüzde aynı dil kullanılır.</summary>
    public static string DifficultyLabel(string difficulty) => difficulty switch
    {
        "easy" => "Kolay",
        "hard" => "Zor",
        _ => "Standart"
    };

    /// <summary>
    /// Faz 4: son değerlendirilen cevaplara göre sonraki ders zorluğu önerir.
    /// Yetersiz veride "standart" döner; bu bir tahmin değil, kural tabanlı
    /// bir öneridir ve raporda açıkça belirtilir.
    /// </summary>
    public async Task<string> GetRecommendedDifficultyAsync(string topicKey, int lastAnswers = 10)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT e.is_correct
            FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            JOIN teaching_sessions s ON s.id = t.session_id
            WHERE s.topic_key = $topic AND e.is_correct IS NOT NULL
            ORDER BY e.id DESC
            LIMIT $limit;
            """,
            ("$topic", topicKey), ("$limit", Math.Clamp(lastAnswers, 1, 50)));
        if (rows.Count < 2) return "standard";

        var answered = rows.Count;
        var correct = rows.Count(r => Convert.ToInt32(r.Number("is_correct")) == 1);
        var accuracy = (double)correct / answered;
        if (accuracy < 0.5) return "easy";
        if (accuracy >= 0.85 && answered >= 4) return "hard";
        return "standard";
    }

    /// <summary>
    /// Faz 4: konu bazında hata örüntüleri. Yalnızca kaydedilmiş misconception
    /// etiketleri sayılır; boş kayıtlar ve uydurma kategoriler eklenmez.
    /// </summary>
    public async Task<IReadOnlyList<MisconceptionSummary>> GetMisconceptionsAsync(
        string? topicKey = null, int days = 90, int take = 10)
    {
        var clamped = Math.Clamp(days, 1, 365);
        var rows = await _repository.QueryAsync(
            $"""
            SELECT e.misconception AS label,
                   s.topic_key AS topic_key,
                   COUNT(*) AS n
            FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            JOIN teaching_sessions s ON s.id = t.session_id
            WHERE e.misconception IS NOT NULL AND e.misconception <> ''
              AND e.created_at >= datetime('now', '-{clamped} days')
              AND ($topic IS NULL OR s.topic_key = $topic)
            GROUP BY e.misconception, s.topic_key
            ORDER BY n DESC, label
            LIMIT $take;
            """,
            ("$topic", string.IsNullOrWhiteSpace(topicKey) ? null : topicKey),
            ("$take", Math.Clamp(take, 1, 50)));
        return rows.Select(r => new MisconceptionSummary(
            r.Text("label") ?? "",
            Convert.ToInt32(r.Number("n")),
            r.Text("topic_key"))).ToList();
    }

    /// <summary>Kaydedilmiş turlar (eskiden yeniye).</summary>
    public async Task<IReadOnlyList<TeachingTurn>> GetTurnsAsync(long sessionId)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT id, turn_index, role, content, step_kind, created_at
            FROM teaching_turns
            WHERE session_id = $id
            ORDER BY turn_index, id;
            """,
            ("$id", sessionId));
        return rows.Select(r => new TeachingTurn(
            Convert.ToInt64(r.Number("id")),
            Convert.ToInt32(r.Number("turn_index")),
            r.Text("role") ?? "",
            r.Text("content") ?? "",
            r.Text("step_kind") ?? "",
            r.Text("created_at") ?? "")).ToList();
    }

    /// <summary>
    /// Cevap beklemeyen adımı ilerletir. Cevap bekleyen adımda çağrılırsa
    /// oturum ilerlemez ve açık hata döner.
    /// </summary>
    public async Task<TeachingStepResult> AdvanceAsync(long sessionId)
    {
        var state = await GetStateAsync(sessionId)
            ?? throw new InvalidOperationException("Ders oturumu bulunamadı.");
        if (!state.IsActive)
            throw new InvalidOperationException("Bu ders oturumu artık etkin değil.");

        var step = await GetCurrentStepAsync(state)
            ?? throw new InvalidOperationException("Geçerli adım bulunamadı.");
        if (step.ExpectsAnswer)
            throw new InvalidOperationException("Bu adım bir cevap bekliyor; önce cevabı gönder.");

        return await MoveNextAsync(state, step, null, null, null);
    }

    /// <summary>
    /// Öğrenci cevabını değerlendirir, kanıt ve etkinlik kaydeder, oturumu
    /// ilerletir. Son adımdan sonra ders raporu üretilir.
    /// </summary>
    public async Task<TeachingStepResult> SubmitAnswerAsync(long sessionId, string answer)
    {
        var state = await GetStateAsync(sessionId)
            ?? throw new InvalidOperationException("Ders oturumu bulunamadı.");
        if (!state.IsActive)
            throw new InvalidOperationException("Bu ders oturumu artık etkin değil.");

        var step = await GetCurrentStepAsync(state)
            ?? throw new InvalidOperationException("Geçerli adım bulunamadı.");
        if (!step.ExpectsAnswer)
            throw new InvalidOperationException("Bu adım cevap beklemiyor; devam et.");

        TeachingEvaluation evaluation;
        if (step.Kind == TeachingContextBuilder.KindQuiz && step.QuestionId is long questionId)
        {
            var result = await _content.AnswerQuizAsync(questionId, answer.Trim());
            var feedback = result.IsCorrect
                ? "Doğru seçenek. Bu kanıt öğrenme kaydına işlendi."
                : "Yanlış seçenek. Doğru cevap " + result.CorrectOption +
                  (string.IsNullOrWhiteSpace(result.ChosenOptionExplanation ?? result.Explanation)
                      ? "."
                      : ". " + (result.ChosenOptionExplanation ?? result.Explanation));
            evaluation = new TeachingEvaluation(
                result.IsCorrect, result.IsCorrect ? 1 : 0, feedback,
                result.IsCorrect ? null : "Kavram/şık karışıklığı");
        }
        else
        {
            evaluation = TeachingAnswerEvaluator.EvaluateText(answer, step.Expected, step.Hint);
        }

        var turnId = await InsertTurnAsync(
            sessionId, await NextTurnIndex(state), "student", answer.Trim(), step.Kind);
        await _repository.InsertAsync("teaching_evaluations", new Dictionary<string, object?>
        {
            ["turn_id"] = turnId,
            ["is_correct"] = evaluation.IsCorrect is null ? null : evaluation.IsCorrect.Value ? 1 : 0,
            ["score"] = evaluation.Score,
            ["feedback"] = evaluation.Feedback,
            ["misconception"] = evaluation.Misconception,
            // Faz 18-E: değerlendirme zenginliği (v32). Kaynak her zaman
            // deterministiktir; LLM yalnızca açıklayıcı koçluk üretir ve bu
            // alanlara girmez. Confidence bilgidir, karar değiştirmez.
            ["answer_text"] = answer.Trim(),
            ["expected_text"] = step.Expected,
            ["evaluation_source"] = step.Kind == TeachingContextBuilder.KindQuiz ? "rule:quiz" : "rule",
            ["next_action"] = evaluation.IsCorrect switch
            {
                true => "advance",
                false => "retry",
                null => "hint"
            },
            ["confidence_label"] = evaluation.IsCorrect switch
            {
                true => "high",
                false => "medium",
                null => "low"
            },
            ["created_at"] = Now()
        });

        if (evaluation.IsCorrect is bool correct)
        {
            await _lessons.AddEvidenceAsync(
                state.TopicKey, correct ? "correct" : "wrong", "exercise", sessionId: null);
            await _activities.RecordAsync(new LearningActivityRecord(
                "teaching-answer:" + sessionId + ":" + turnId, "ai", "teaching_answer",
                state.TopicKey, IsCorrect: correct, Detail: step.Kind));
        }

        // P4-02: yanlış serbest metin alıştırmasında deterministik retry.
        // Quiz akışı değişmez; iki yanlış denemeden sonra doğru cevap açıklanır
        // ve ders ilerler. Ustalık kararı yine deterministik kanıtlara bağlıdır.
        var finalFeedback = evaluation.Feedback;
        if (evaluation.IsCorrect == false && step.Kind == TeachingContextBuilder.KindExercise)
        {
            var wrongAttempts = await CountWrongAnswersAfterLatestTeacherTurnAsync(state.Id);
            if (wrongAttempts < MaxExerciseRetries)
            {
                return new TeachingStepResult(
                    false, BuildRetryFeedback(step, wrongAttempts),
                    evaluation.Misconception, state, step);
            }

            finalFeedback = "Bu cevap tam olmadı. Doğru cevap: " + step.Expected +
                       ". Bu yanlış kanıt olarak kaydedildi; konuyu kısa bir tekrarla pekiştir.";
        }

        return await MoveNextAsync(state, step, evaluation.IsCorrect, finalFeedback, evaluation.Misconception);
    }

    /// <summary>Alıştırma adımında retry öncesi izin verilen yanlış deneme sayısı (P4-02).</summary>
    public const int MaxExerciseRetries = 2;

    /// <summary>
    /// Son öğretmen adımından bu yana kaydedilmiş yanlış öğrenci cevapları.
    /// Retry sırasında öğretmen turu eklenmediği için sayaç aynı adımda birikir.
    /// </summary>
    private async Task<int> CountWrongAnswersAfterLatestTeacherTurnAsync(long sessionId)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT COUNT(*) AS n
            FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            WHERE t.session_id = $id AND t.role = 'student' AND e.is_correct = 0
              AND t.turn_index > COALESCE((
                    SELECT MAX(turn_index) FROM teaching_turns
                    WHERE session_id = $id AND role = 'teacher'), -1);
            """,
            ("$id", sessionId));
        return rows.Count == 0 ? 0 : Convert.ToInt32(rows[0].Number("n"));
    }

    private static string BuildRetryFeedback(TeachingStep step, int wrongAttempts)
    {
        var hint = string.IsNullOrWhiteSpace(step.Hint)
            ? "Adımdaki kuralı ve örneği yeniden oku; cevabı kendi cümlelerinle kur."
            : step.Hint;
        return $"Tam olmadı ({wrongAttempts}. deneme). İpucu: {hint} " +
               "Aynı alıştırmayı yeniden dene; iki yanlış denemeden sonra doğru cevabı gösterip ilerleyeceğim.";
    }

    /// <summary>Oturumu kullanıcı isteğiyle kapatır ve raporu üretir.</summary>
    public async Task<TeachingSessionState> AbandonAsync(long sessionId)
    {
        var state = await GetStateAsync(sessionId)
            ?? throw new InvalidOperationException("Ders oturumu bulunamadı.");
        if (!state.IsActive) return state;

        var report = await BuildReportAsync(state);
        await _repository.ExecuteAsync(
            "UPDATE teaching_sessions SET status = 'abandoned', report = $report, completed_at = $now WHERE id = $id;",
            ("$report", report), ("$now", Now()), ("$id", sessionId));
        await _activities.RecordAsync(new LearningActivityRecord(
            "teaching-abandon:" + state.SessionKey, "ai", "teaching_abandoned", state.TopicKey));
        return state with { Status = "abandoned", Report = report };
    }

    private async Task<TeachingStepResult> MoveNextAsync(
        TeachingSessionState state, TeachingStep step, bool? isCorrect, string? feedback, string? misconception)
    {
        var steps = await GetStepsAsync(state);
        var nextIndex = state.Step + 1;
        var completed = nextIndex >= steps.Count;
        var nextStep = completed ? null : steps[nextIndex];
        var report = "";

        if (completed)
        {
            report = await BuildReportAsync(state);
            await _repository.ExecuteAsync(
                """
                UPDATE teaching_sessions
                SET status = 'completed', step = $step, report = $report, completed_at = $now
                WHERE id = $id;
                """,
                ("$step", nextIndex), ("$report", report), ("$now", Now()), ("$id", state.Id));
            await _activities.RecordAsync(new LearningActivityRecord(
                "teaching-complete:" + state.SessionKey, "ai", "teaching_completed", state.TopicKey));
        }
        else
        {
            await _repository.ExecuteAsync(
                "UPDATE teaching_sessions SET step = $step WHERE id = $id;",
                ("$step", nextIndex), ("$id", state.Id));
            await InsertTeacherTurnAsync(state.Id, await NextTurnIndex(state), nextStep!);
        }

        var updated = state with
        {
            Step = nextIndex,
            Status = completed ? "completed" : "active",
            Report = report
        };
        var message = feedback ?? "Adım tamamlandı.";
        return new TeachingStepResult(isCorrect, message, misconception, updated, nextStep);
    }

    private async Task<string> BuildReportAsync(TeachingSessionState state)
    {
        var summary = await _repository.QueryAsync(
            """
            SELECT COALESCE(SUM(e.is_correct = 1), 0) AS correct,
                   COALESCE(SUM(e.is_correct = 0), 0) AS wrong,
                   COALESCE(SUM(e.is_correct IS NOT NULL), 0) AS answered
            FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            WHERE t.session_id = $id;
            """,
            ("$id", state.Id));
        var correct = summary.Count == 0 ? 0 : Convert.ToInt32(summary[0].Number("correct"));
        var wrong = summary.Count == 0 ? 0 : Convert.ToInt32(summary[0].Number("wrong"));
        var answered = summary.Count == 0 ? 0 : Convert.ToInt32(summary[0].Number("answered"));

        var misconceptions = await _repository.QueryAsync(
            """
            SELECT e.misconception, COUNT(*) AS n
            FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            WHERE t.session_id = $id AND e.misconception IS NOT NULL AND e.misconception <> ''
            GROUP BY e.misconception
            ORDER BY n DESC LIMIT 3;
            """,
            ("$id", state.Id));

        var mastery = await _lessons.ComputeMasteryAsync(state.TopicKey);
        var recommended = await GetRecommendedDifficultyAsync(state.TopicKey);
        var sb = new StringBuilder();
        sb.Append("Ders raporu: ");
        sb.Append(answered == 0
            ? "değerlendirilen cevap yok."
            : $"{answered} cevap değerlendirildi ({correct} doğru, {wrong} yanlış).");
        sb.Append($" Ustalık: {MasteryStateLabels.Label(mastery.State)}.");
        if (misconceptions.Count > 0)
        {
            sb.Append(" Öne çıkan hatalar: ");
            sb.Append(string.Join(", ", misconceptions.Select(r => r.Text("misconception"))));
            sb.Append('.');
        }
        sb.Append($" Sonraki ders için önerilen zorluk: {DifficultyLabel(recommended)}.");
        sb.Append(' ').Append(NextStepHint(mastery.State));
        return sb.ToString();
    }

    private static string NextStepHint(MasteryState state) => state switch
    {
        MasteryState.NeedsReview => "Tekrar kuyruğundaki konuyu kısa bir tekrarla pekiştir.",
        MasteryState.Mastered => "Konu öğrenildi; ara sıra bakım tekrarı yeterli.",
        MasteryState.Proficient => "Ders ekranından 'Doğrula' ile ayrı kanıt kaydedebilirsin.",
        MasteryState.Developing or MasteryState.Familiar => "Aynı konuya kısa bir pratik dersi daha iyi gelir.",
        _ => "Konuyu içerik merkezinden okuyup yeniden dene."
    };

    private async Task InsertTeacherTurnAsync(long sessionId, int turnIndex, TeachingStep step)
    {
        var content = string.IsNullOrWhiteSpace(step.TeacherContent)
            ? step.Prompt
            : step.TeacherContent + "\n\n" + step.Prompt;
        await InsertTurnAsync(sessionId, turnIndex, "teacher", content, step.Kind);
    }

    private async Task<long> InsertTurnAsync(
        long sessionId, int turnIndex, string role, string content, string stepKind) =>
        await _repository.InsertAsync("teaching_turns", new Dictionary<string, object?>
        {
            ["session_id"] = sessionId,
            ["turn_index"] = turnIndex,
            ["role"] = role,
            ["content"] = content.Length > 4000 ? content[..4000] : content,
            ["step_kind"] = stepKind,
            ["created_at"] = Now()
        });

    private async Task<int> NextTurnIndex(TeachingSessionState state)
    {
        var rows = await _repository.QueryAsync(
            "SELECT COALESCE(MAX(turn_index), -1) + 1 AS next FROM teaching_turns WHERE session_id = $id;",
            ("$id", state.Id));
        return rows.Count == 0 ? 0 : Convert.ToInt32(rows[0].Number("next"));
    }

    private static TeachingSessionState MapState(EntityRow row) => new(
        Convert.ToInt64(row.Number("id")),
        row.Text("session_key") ?? "",
        row.Text("topic_key") ?? "",
        row.Text("topic_title") ?? "",
        row.Text("mode") ?? ModeGuided,
        row.Text("difficulty") ?? "standard",
        row.Text("status") ?? "active",
        Convert.ToInt32(row.Number("step")),
        Convert.ToInt32(row.Number("total_steps")),
        row.Text("report") ?? "");

    private static string Now() =>
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
