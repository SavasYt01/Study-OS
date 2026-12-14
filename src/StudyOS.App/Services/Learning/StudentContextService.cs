using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Öğretmenin kullandığı yapılandırılmış öğrenme bağlamı. Sadece sohbet
/// geçmişine değil, kalıcı veritabanı kayıtlarına dayanır.
/// </summary>
public sealed record StudentContext(
    int PendingReviews,
    int OpenTasks,
    int UnmasteredCards,
    int ContentTopics,
    IReadOnlyList<string> WeakTopics,
    IReadOnlyList<string> MistakeReasons,
    int WeeklyPlannedMinutes = 0,
    int WeeklyRecordedMinutes = 0,
    int WeeklyTotalBlocks = 0,
    int WeeklyDoneBlocks = 0,
    int VerificationReady = 0)
{
    public bool HasData => PendingReviews > 0 || OpenTasks > 0 ||
                           UnmasteredCards > 0 || WeakTopics.Count > 0;
    public bool HasWeeklyPlan => WeeklyTotalBlocks > 0;
}

/// <summary>
/// Öğretmen yanıtlarının veri kaynağı: ustalık durumu, açık görevler, hata
/// nedenleri ve tekrar kuyruğunu tek yapıda toplar. Hatalı sorgular arayüzü
/// düşürmez; o bölüm boş geçilir.
/// </summary>
public sealed class StudentContextService : IStudentContextService
{
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;
    private readonly IErrorReporter _errors;

    public StudentContextService(EntityRepository repository, IErrorReporter? errors = null)
    {
        _repository = repository;
        _content = new EducationContentService(repository);
        _errors = errors ?? new AppErrorReporter(repository);
    }

    public async Task<StudentContext> BuildAsync()
    {
        // Bekleyen tekrar sayısı Analytics ile aynı kaynağı kullanır
        // (PendingReviewConsistencyTests buna bağlıdır).
        var reviews = (long)await SafeAsync(async () => (long)await _content.GetPendingReviewCountAsync());
        var tasks = await SafeCountAsync("SELECT COUNT(*) AS n FROM study_tasks WHERE status <> 'done'");
        var cards = await SafeCountAsync("SELECT COUNT(*) AS n FROM flashcards WHERE is_mastered = 0");
        var topics = await SafeCountAsync("SELECT COUNT(*) AS n FROM content_topics WHERE content_status = 'ready'");

        var weakTopics = new List<string>();
        try
        {
            var rows = await _repository.QueryAsync(
                """
                SELECT ct.title AS title, tp.status AS status
                FROM topic_progress tp
                JOIN content_topics ct ON ct.stable_key = tp.topic_key
                WHERE tp.status IN ('in_progress','needs_review')
                ORDER BY tp.updated_at DESC
                LIMIT 5;
                """);
            weakTopics.AddRange(rows.Select(r =>
            {
                var title = r.Text("title");
                var status = r.Text("status");
                var label = status == "needs_review" ? "tekrar gerekli" : "geliştiriliyor";
                return $"{title} ({label})";
            }));
        }
        catch (Exception ex)
        {
            // Tablo boş veya şema farklı olabilir; bağlam bu bölüm olmadan kurulur
            // ama hata sessizce yutulmaz, kayıt defterine yazılır.
            await _errors.ReportAsync(ex, "student-context.weak-topics",
                "Zayıf konular okunamadı; bağlam diğer verilerle kuruldu.");
        }

        var reasons = new List<string>();
        try
        {
            var rows = await _repository.QueryAsync(
                """
                SELECT COALESCE(NULLIF(TRIM(mistake_reason), ''), 'Bilinmiyor') AS reason, COUNT(*) AS n
                FROM question_errors WHERE is_mastered = 0
                GROUP BY reason ORDER BY n DESC LIMIT 3;
                """);
            reasons.AddRange(rows.Select(r => $"{r.Text("reason")} ({r.Text("n")})"));
        }
        catch (Exception ex)
        {
            await _errors.ReportAsync(ex, "student-context.mistakes",
                "Hata nedenleri okunamadı; bağlam diğer verilerle kuruldu.");
        }

        var plans = new StudyPlanService(_repository);
        var weekSummary = await SafeAsync(async () =>
        {
            var summary = await plans.GetWeekSummaryAsync(PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Now)));
            return (summary.PlannedMinutes, summary.RecordedMinutes, summary.TotalBlocks, summary.DoneBlocks);
        }, (0, 0, 0, 0), "student-context.plan");

        // Faz 5: Yetkin+ ama doğrulanmamış konu sayısı (14 günlük pencere, mastery_evidence).
        var verificationReady = await SafeCountAsync("""
            SELECT COUNT(*) AS n FROM (
                SELECT me.topic_key
                FROM mastery_evidence me
                WHERE me.recorded_at >= datetime('now', '-14 days')
                GROUP BY me.topic_key
                HAVING SUM(CASE WHEN me.event_type IN ('correct', 'recall', 'verify') THEN me.weight ELSE -me.weight END) >= 5
                   AND SUM(CASE WHEN me.event_type = 'verify' THEN 1 ELSE 0 END) = 0
            );
            """);

        return new StudentContext(
            (int)reviews, (int)tasks, (int)cards, (int)topics, weakTopics, reasons,
            weekSummary.Item1, weekSummary.Item2, weekSummary.Item3, weekSummary.Item4,
            (int)verificationReady);
    }

    private async Task<T> SafeAsync<T>(Func<Task<T>> action, T fallback, string source)
    {
        try { return await action(); }
        catch (Exception ex)
        {
            await _errors.ReportAsync(ex, source, "Bağlamın bir bölümü okunamadı.");
            return fallback;
        }
    }

    private async Task<long> SafeAsync(Func<Task<long>> action) =>
        await SafeAsync(action, 0L, "student-context.reviews");

    private async Task<long> SafeCountAsync(string sql)
    {
        try
        {
            var rows = await _repository.QueryAsync(sql);
            if (rows.Count == 0 || !rows[0].Values.TryGetValue("n", out var value) || value is null)
            {
                return 0;
            }
            return Convert.ToInt64(value);
        }
        catch (Exception ex)
        {
            await _errors.ReportAsync(ex, "student-context.count",
                "Bağlam sayılarından biri okunamadı.");
            return 0;
        }
    }
}
