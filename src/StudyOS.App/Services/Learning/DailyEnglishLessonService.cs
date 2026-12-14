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
public sealed record DailyEnglishLesson(
    long RunId,
    string RunDate,
    string Level,
    string Status,
    IReadOnlyList<DailyEnglishStep> Steps)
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
        var dueWords = await _vocabulary.ListVocabularyAsync("", level, "Bugün tekrar");
        if (dueWords.Count == 0)
        {
            var all = await _vocabulary.ListVocabularyAsync("", level);
            dueWords = all.Take(5).ToList();
        }

        var readings = await _vocabulary.ListReadingTextsAsync(level);
        var reading = readings.FirstOrDefault();

        var conversationStep = _conversation.GetStep(1);

        long runId = 0;
        await _repository.ExecuteInTransactionAsync(async db =>
        {
            runId = await db.InsertAsync("english_lesson_runs", new Dictionary<string, object?>
            {
                ["run_date"] = date,
                ["level"] = level,
                ["status"] = "active",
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
                ("writing", "writing", "Yazma: Gününü anlat",
                    "En az 3 İngilizce cümle yaz. Kural tabanlı kontrol büyük harf, noktalama ve am/is/are uyumunu denetler; anlam değerlendirmez.")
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

    /// <summary>Bugünün okuma metni; yoksa null.</summary>
    public async Task<ReadingText?> GetTodayReadingAsync(string level = "A1")
    {
        await _vocabulary.EnsureSeededAsync();
        var readings = await _vocabulary.ListReadingTextsAsync(level);
        return readings.FirstOrDefault();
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
            "SELECT id, run_date, level, status FROM english_lesson_runs WHERE id = $id;",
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

        return new DailyEnglishLesson(
            Convert.ToInt64(runs[0].Number("id")),
            runs[0].Text("run_date") ?? "",
            runs[0].Text("level") ?? "A1",
            runs[0].Text("status") ?? "active",
            steps);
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
