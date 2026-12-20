using System.Globalization;
using System.Text;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning;

/// <summary>Günlük İngilizce dersinin tek adımı.</summary>
public sealed record DailyEnglishStep(
    long Id,
    string Key,
    string Type,
    string Title,
    string Detail,
    string Status,
    double? Score,
    int Attempts)
{
    public bool IsDone => Status == "done";
    public string StatusLabel => IsDone ? "Tamamlandı" : "Bekliyor";
}

/// <summary>Günlük ders: gün başına tek kayıt ve gerçek içerik referansları.</summary>
/// <param name="TopicKey">
/// Faz 19 (P19-02) — dersin oluşturulduğu andaki A1 müfredat sırasındaki konu
/// çapası; müfredat yoksa veya tüm konular öğrenildiyse NULL.
/// </param>
/// <param name="TopicLabel">Dürüst sıra etiketi (ör. "A1 sırası: adım 2/18 · ...").</param>
public sealed record DailyEnglishLesson(
    long RunId,
    string RunDate,
    string Level,
    string Status,
    IReadOnlyList<DailyEnglishStep> Steps,
    string? TopicKey = null,
    string TopicLabel = "")
{
    public int DoneCount => Steps.Count(s => s.IsDone);
    public int TotalCount => Steps.Count;
    public bool IsCompleted => Status == "completed" || (TotalCount > 0 && DoneCount == TotalCount);
    public DailyEnglishStep? NextStep => Steps.FirstOrDefault(s => !s.IsDone);
    public string ProgressLabel => $"{DoneCount}/{TotalCount} adım tamamlandı";
}

/// <summary>
/// Faz 5 — İngilizce A1 günlük ders akışı.
///
/// Dört beceriyi (kelime, okuma, konuşma, yazma) tek günlük planda birleştirir.
/// Plan gerçek veritabanı içeriğinden üretilir: vadesi gelen kelimeler, mevcut
/// A1 okuma metni ve konuşma kalıbı. Tamamlanan her adım
/// <c>english_skill_events</c> ve birleşik <c>learning_activities</c> akışına
/// yazılır; hiçbir ilerleme uydurulmaz.
/// </summary>
public sealed class DailyEnglishLessonService
{
    /// <summary>Faz 19 (P19-02) — İngilizce A1 müfredat rotasının anahtarı.</summary>
    public const string A1TrackKey = "ingilizce-a1";

    private readonly EntityRepository _repository;
    private readonly VocabularyService _vocabulary;
    private readonly EnglishSkillService _skills;
    private readonly LearningActivityService _activities;
    private readonly EnglishConversationService _conversation;

    public DailyEnglishLessonService(EntityRepository repository)
    {
        _repository = repository;
        _vocabulary = new VocabularyService(repository);
        _skills = new EnglishSkillService(repository);
        _activities = new LearningActivityService(repository);
        _conversation = new EnglishConversationService();
    }

    /// <summary>Bugünün dersini getirir; yoksa gerçek içerikten oluşturur.</summary>
    public async Task<DailyEnglishLesson> EnsureTodayAsync(
        string level = "A1", DateTime? today = null)
    {
        var date = (today ?? DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var existing = await GetByDateAsync(date);
        if (existing is not null) return existing;

        await _vocabulary.EnsureSeededAsync();
        // Faz 19 (P19-02): ders, A1 müfredat sırasındaki sıradaki (henüz
        // "learned" olmayan) konuya çapalanır. Sıra topic_progress'den okunur;
        // öğrenme kararı quiz akışında verilir, burada tahmin edilmez.
        var anchor = await ResolveCurriculumAnchorAsync();
        var dueWords = await _vocabulary.ListVocabularyAsync("", level, "Bugün tekrar");
        if (dueWords.Count == 0)
        {
            var all = await _vocabulary.ListVocabularyAsync("", level);
            dueWords = all.Take(5).ToList();
        }

        var readings = await _vocabulary.ListReadingTextsAsync(level);
        // Okuma metni sırayla döner (her gün aynı metin tekrar etmez); sıra
        // müfredat çapasına göre, çapa yoksa ilk metne sabitlenir.
        var reading = readings.Count == 0
            ? null
            : anchor.Position > 0
                ? readings[(anchor.Position - 1) % readings.Count]
                : readings[0];

        var conversationStep = _conversation.GetStep(1);

        long runId = 0;
        await _repository.ExecuteInTransactionAsync(async db =>
        {
            runId = await db.InsertAsync("english_lesson_runs", new Dictionary<string, object?>
            {
                ["run_date"] = date,
                ["level"] = level,
                ["status"] = "active",
                ["topic_key"] = anchor.TopicKey,
                ["created_at"] = Now()
            });

            var steps = new List<(string Key, string Type, string Title, string Detail)>
            {
                ("vocabulary", "vocabulary", "Kelime tekrarı", BuildVocabularyDetail(dueWords)),
                ("reading", "reading", reading is null ? "Okuma" : "Okuma: " + reading.Title,
                    reading is null
                        ? "Bu seviyede okuma metni yok. Kelime adımıyla devam edebilirsin."
                        : Trim(reading.Body, 600)),
                ("conversation", "conversation",
                    "Konuşma: " + conversationStep.TeacherLine,
                    conversationStep.HintTr + " | Beklenen kalıp: " + conversationStep.ExpectedPattern),
                ("writing", "writing",
                    anchor.TopicTitle is null
                        ? "Yazma: Gününü anlat"
                        : "Yazma: " + anchor.TopicTitle,
                    anchor.TopicTitle is null
                        ? "En az 3 İngilizce cümle yaz. Kural tabanlı kontrol büyük harf, noktalama ve am/is/are uyumunu denetler; anlam değerlendirmez."
                        : $"A1 sırasındaki {anchor.Position}. konu ({anchor.TopicTitle}) hakkında en az 3 İngilizce cümle yaz. " +
                          "Kural tabanlı kontrol büyük harf, noktalama ve am/is/are uyumunu denetler; anlam değerlendirmez.")
            };

            foreach (var step in steps)
            {
                await db.InsertAsync("english_lesson_steps", new Dictionary<string, object?>
                {
                    ["run_id"] = runId,
                    ["step_key"] = step.Key,
                    ["step_type"] = step.Type,
                    ["title"] = step.Title,
                    ["detail"] = step.Detail,
                    ["status"] = "pending",
                    ["attempts"] = 0
                });
            }

            await new LearningActivityService(db).RecordAsync(new LearningActivityRecord(
                "english-daily-start:" + date, "english", "daily_lesson_started",
                SubjectKey: level, Detail: date));
        });

        return await GetByIdAsync(runId)
            ?? throw new InvalidOperationException("Günlük ders oluşturulamadı.");
    }

    /// <summary>Bugünün kelime listesi (gerçek kartlar; en fazla 5).</summary>
    public async Task<IReadOnlyList<VocabularyEntry>> GetTodayWordsAsync(
        string level = "A1", int take = 5)
    {
        await _vocabulary.EnsureSeededAsync();
        var due = await _vocabulary.ListVocabularyAsync("", level, "Bugün tekrar");
        var pool = due.Count > 0 ? due : await _vocabulary.ListVocabularyAsync("", level);
        return pool.Take(Math.Clamp(take, 1, 10)).ToList();
    }

    /// <summary>Bugünün okuma metni; yoksa null. Sıra günlük ders çapasıyla aynı kuralı kullanır.</summary>
    public async Task<ReadingText?> GetTodayReadingAsync(string level = "A1")
    {
        await _vocabulary.EnsureSeededAsync();
        var readings = await _vocabulary.ListReadingTextsAsync(level);
        if (readings.Count == 0) return null;
        var position = await GetTodayTopicPositionAsync();
        return position > 0 ? readings[(position - 1) % readings.Count] : readings[0];
    }

    /// <summary>Bugünün konuşma adımı.</summary>
    public ConversationStep GetConversationPrompt() => _conversation.GetStep(1);

    /// <summary>Konuşma cevabını değerlendirir; kabul edilirse adımı tamamlar.</summary>
    public async Task<(ConversationStepResult Result, DailyEnglishLesson Lesson)> SubmitConversationAsync(
        DailyEnglishLesson lesson, string answer)
    {
        var result = _conversation.Evaluate(1, answer);
        if (!result.IsAcceptable)
        {
            var step = lesson.Steps.FirstOrDefault(s => s.Type == "conversation");
            if (step is not null)
            {
                await _repository.ExecuteAsync(
                    "UPDATE english_lesson_steps SET attempts = attempts + 1 WHERE id = $id;",
                    ("$id", step.Id));
            }
            return (result, await GetByIdAsync(lesson.RunId) ?? lesson);
        }

        var updated = await CompleteStepAsync(lesson, "conversation", result.IsAcceptable ? 1 : 0);
        return (result, updated);
    }

    /// <summary>Bir adımı tamamlar; son adımda ders kaydı da kapanır.</summary>
    public async Task<DailyEnglishLesson> CompleteStepAsync(
        DailyEnglishLesson lesson, string stepKey, double? score = null)
    {
        var step = lesson.Steps.FirstOrDefault(s => s.Key == stepKey)
            ?? throw new InvalidOperationException("Ders adımı bulunamadı.");
        if (step.IsDone) return lesson;

        await _repository.ExecuteAsync(
            """
            UPDATE english_lesson_steps
            SET status = 'done', score = $score, attempts = attempts + 1, completed_at = $now
            WHERE id = $id AND status = 'pending';
            """,
            ("$score", score), ("$now", Now()), ("$id", step.Id));

        var skill = step.Type switch
        {
            "vocabulary" => EnglishSkills.Vocabulary,
            "reading" => EnglishSkills.Reading,
            "conversation" => EnglishSkills.Speaking,
            "writing" => EnglishSkills.Writing,
            "listening" => EnglishSkills.Listening,
            _ => EnglishSkills.Reading
        };
        await _skills.LogAsync(skill, "daily_" + step.Type,
            "günlük ders adımı: " + step.Title);
        await _activities.RecordAsync(new LearningActivityRecord(
            "english-daily-step:" + step.Id, "english", "daily_" + step.Type,
            SubjectKey: lesson.Level, IsCorrect: score is null ? null : score > 0,
            Score: score, Detail: step.Title));

        var remaining = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM english_lesson_steps WHERE run_id = $run AND status = 'pending';",
            ("$run", lesson.RunId));
        if (remaining.Count > 0 && Convert.ToInt32(remaining[0].Number("n")) == 0)
        {
            await _repository.ExecuteAsync(
                "UPDATE english_lesson_runs SET status = 'completed', completed_at = $now WHERE id = $run;",
                ("$now", Now()), ("$run", lesson.RunId));
            await _activities.RecordAsync(new LearningActivityRecord(
                "english-daily-complete:" + lesson.RunId, "english", "daily_lesson_completed",
                SubjectKey: lesson.Level, Detail: lesson.RunDate));
        }

        return await GetByIdAsync(lesson.RunId) ?? lesson;
    }

    /// <summary>Bugünün ders kaydını (varsa) okur.</summary>
    public async Task<DailyEnglishLesson?> GetTodayAsync(DateTime? today = null)
    {
        var date = (today ?? DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return await GetByDateAsync(date);
    }

    private async Task<DailyEnglishLesson?> GetByDateAsync(string date)
    {
        var rows = await _repository.QueryAsync(
            "SELECT id FROM english_lesson_runs WHERE run_date = $date;",
            ("$date", date));
        return rows.Count == 0 ? null : await GetByIdAsync(rows[0].Id);
    }

    private async Task<DailyEnglishLesson?> GetByIdAsync(long runId)
    {
        var runs = await _repository.QueryAsync(
            "SELECT id, run_date, level, status, topic_key FROM english_lesson_runs WHERE id = $id;",
            ("$id", runId));
        if (runs.Count == 0) return null;

        var stepRows = await _repository.QueryAsync(
            """
            SELECT id, step_key, step_type, title, detail, status, score, attempts
            FROM english_lesson_steps
            WHERE run_id = $id
            ORDER BY id;
            """,
            ("$id", runId));
        var steps = stepRows.Select(r => new DailyEnglishStep(
            Convert.ToInt64(r.Number("id")),
            r.Text("step_key") ?? "",
            r.Text("step_type") ?? "",
            r.Text("title") ?? "",
            r.Text("detail") ?? "",
            r.Text("status") ?? "pending",
            r.Values.TryGetValue("score", out var score) && score is not null and not DBNull
                ? Convert.ToDouble(score)
                : null,
            Convert.ToInt32(r.Number("attempts")))).ToList();

        var topicKey = runs[0].Text("topic_key");
        var label = (await BuildTopicLabelAsync(topicKey)).Label;

        return new DailyEnglishLesson(
            Convert.ToInt64(runs[0].Number("id")),
            runs[0].Text("run_date") ?? "",
            runs[0].Text("level") ?? "A1",
            runs[0].Text("status") ?? "active",
            steps,
            topicKey,
            label);
    }

    /// <summary>
    /// Faz 19 (P19-02) — A1 müfredat sırasındaki sıradaki öğrenilmemiş konu.
    /// Sıra <c>content_topics.sort_order</c>; öğrenilmişlik <c>topic_progress</c>.
    /// Müfredat yüklü değilse Total=0; tüm konular öğrenildiyse konu anahtarı NULL.
    /// </summary>
    private async Task<(string? TopicKey, string? TopicTitle, int Position, int Total)>
        ResolveCurriculumAnchorAsync()
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT c.stable_key, c.title, COALESCE(p.status, 'not_started') AS status
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.track_key = $track
            ORDER BY c.sort_order, c.id;
            """,
            ("$track", A1TrackKey));
        if (rows.Count == 0) return (null, null, 0, 0);

        for (var index = 0; index < rows.Count; index++)
        {
            if (!string.Equals(rows[index].Text("status"), "learned", StringComparison.Ordinal))
            {
                return (rows[index].Text("stable_key"), rows[index].Text("title"),
                    index + 1, rows.Count);
            }
        }

        return (null, null, 0, rows.Count);
    }

    /// <summary>Kaydedilmiş çapa için sıra etiketi; çapasız eski kayıtlarda dürüst not.</summary>
    private async Task<(string? Title, int Position, int Total, string Label)> BuildTopicLabelAsync(
        string? topicKey)
    {
        var totalRows = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM content_topics WHERE track_key = $track;",
            ("$track", A1TrackKey));
        var total = totalRows.Count == 0 ? 0 : Convert.ToInt32(totalRows[0].Number("n"));

        if (!string.IsNullOrWhiteSpace(topicKey))
        {
            var rows = await _repository.QueryAsync(
                """
                SELECT c.title,
                       (SELECT COUNT(*) FROM content_topics c2
                         WHERE c2.track_key = c.track_key AND c2.sort_order < c.sort_order) + 1 AS position
                FROM content_topics c WHERE c.stable_key = $key;
                """,
                ("$key", topicKey));
            if (rows.Count > 0)
            {
                var position = Convert.ToInt32(rows[0].Number("position"));
                var title = rows[0].Text("title") ?? topicKey;
                return (title, position, total, $"A1 sırası: adım {position}/{total} · {title}");
            }
        }

        if (total == 0)
        {
            return (null, 0, 0, "A1 müfredatı bu kurulumda yüklü değil; günlük ders genel içerikle ilerler.");
        }

        var unlearned = await _repository.QueryAsync(
            """
            SELECT COUNT(*) AS n FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.track_key = $track AND COALESCE(p.status, 'not_started') <> 'learned';
            """,
            ("$track", A1TrackKey));
        var remaining = unlearned.Count == 0 ? 0 : Convert.ToInt32(unlearned[0].Number("n"));
        if (remaining == 0)
        {
            return (null, 0, total, $"A1 müfredatı tamamlandı ({total} konu).");
        }

        return (null, 0, total,
            "Bu ders kaydı müfredat çapası eklenmeden önce oluşturuldu; sıradaki konu öğrenilecek.");
    }

    /// <summary>Bugünkü dersin çapa sırası; çapa yoksa 0.</summary>
    private async Task<int> GetTodayTopicPositionAsync()
    {
        var date = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var rows = await _repository.QueryAsync(
            "SELECT topic_key FROM english_lesson_runs WHERE run_date = $date;",
            ("$date", date));
        var topicKey = rows.Count == 0 ? null : rows[0].Text("topic_key");
        if (string.IsNullOrWhiteSpace(topicKey)) return 0;

        var position = await _repository.QueryAsync(
            """
            SELECT (SELECT COUNT(*) FROM content_topics c2
                     WHERE c2.track_key = c.track_key AND c2.sort_order < c.sort_order) + 1 AS position
            FROM content_topics c WHERE c.stable_key = $key;
            """,
            ("$key", topicKey));
        return position.Count == 0 ? 0 : Convert.ToInt32(position[0].Number("position"));
    }

    private static string BuildVocabularyDetail(IReadOnlyList<VocabularyEntry> words)
    {
        if (words.Count == 0)
        {
            return "Bugün tekrar bekleyen kelime yok. Kelimeler sekmesinden yeni kelime ekleyebilirsin.";
        }

        var sb = new StringBuilder($"{words.Count} kelime: ");
        sb.Append(string.Join(" · ", words.Take(5).Select(w => w.Front + " = " + w.Back)));
        return sb.ToString();
    }

    private static string Trim(string value, int max) =>
        string.IsNullOrWhiteSpace(value) || value.Length <= max ? value : value[..max] + "…";

    private static string Now() =>
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
