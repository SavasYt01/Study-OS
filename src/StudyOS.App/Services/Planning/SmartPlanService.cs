using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Planning;

/// <summary>Tek bir AI plan önerisi. Reason alanı neden önerildiğini açıklar.</summary>
public sealed record SuggestedBlock(string Kind, string Title, int Minutes, string Reason);

/// <summary>Günlük plan önerisi. Yeterli veri yoksa Blocks boştur ve açıkça söylenir.</summary>
public sealed record DailyPlanSuggestion(
    DateOnly Date,
    IReadOnlyList<SuggestedBlock> Blocks,
    string ReasonSummary,
    bool HasData);

/// <summary>Haftalık değerlendirme raporu; tüm satırlar gerçek kayıtlardan üretilir.</summary>
public sealed record WeeklyReview(
    DateOnly WeekStart,
    int PlannedBlocks,
    int DoneBlocks,
    int PlannedMinutes,
    int RecordedMinutes,
    int PostponedCount,
    IReadOnlyList<string> CategoryMinutes,
    IReadOnlyList<string> Suggestions)
{
    public string CompletionLabel =>
        PlannedBlocks == 0 ? "Bu hafta plan yok" : $"{DoneBlocks}/{PlannedBlocks} blok tamamlandı";
}

/// <summary>
/// Akıllı planlayıcı: SRS kuyruğu, zayıf konular ve mevcut haftalık plandan
/// günlük öneri üretir; hafta sonunda gerçekleşen çalışmadan değerlendirme
/// raporu hazırlar. Kural tabanlıdır (offline); hiçbir sayı uydurmaz —
/// yeterli veri yoksa bunu açıkça bildirir.
/// </summary>
public sealed class SmartPlanService
{
    private readonly EntityRepository _entities;
    private readonly EducationContentService _content;
    private readonly StudyPlanService _plans;

    public SmartPlanService(EntityRepository entities, EducationContentService content, StudyPlanService plans)
    {
        _entities = entities;
        _content = content;
        _plans = plans;
    }

    public async Task<DailyPlanSuggestion> BuildDailySuggestionAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var weekStart = PlannerService.StartOfWeek(date);
        var dayOffset = date.DayNumber - weekStart.DayNumber;
        if (dayOffset is < 0 or > 6)
        {
            return new DailyPlanSuggestion(date, [], "Tarih bu haftanın dışında.", false);
        }

        var pendingReviews = await _content.GetPendingReviewCountAsync();
        var dueWords = await CountAsync(
            "SELECT COUNT(*) AS n FROM flashcards WHERE is_mastered = 0 AND next_review_at <= datetime('now', 'localtime');");
        var weakTopics = await QueryListAsync(
            """
            SELECT ct.title AS title
            FROM topic_progress tp
            JOIN content_topics ct ON ct.stable_key = tp.topic_key
            WHERE tp.status = 'needs_review'
            ORDER BY tp.updated_at DESC
            LIMIT 2;
            """);
        var existingBlocks = await CountAsync(
            "SELECT COUNT(*) AS n FROM weekly_plan_blocks WHERE week_start = $week AND day_offset = $day AND is_done = 0;",
            ("$week", StudyPlanService.WeekKey(weekStart)), ("$day", dayOffset));

        var blocks = new List<SuggestedBlock>();
        if (pendingReviews > 0)
        {
            blocks.Add(new SuggestedBlock(
                "Konu tekrarı", $"{pendingReviews} bekleyen tekrarı çöz", 15,
                $"Tekrar kuyruğunda {pendingReviews} kayıt vadesi geldi; aralıklı tekrar unutmayı engeller."));
        }
        if (dueWords > 0)
        {
            blocks.Add(new SuggestedBlock(
                "İngilizce kelime", $"{dueWords} kelimeyi tekrar et", 10,
                $"{dueWords} kelimenin tekrar zamanı geldi; kısa günlük tekrar kelimeyi kalıcı yapar."));
        }
        if (weakTopics.Count > 0)
        {
            blocks.Add(new SuggestedBlock(
                "Soru çözme", $"{weakTopics[0]} konusundan soru çöz", 25,
                $"'{weakTopics[0]}' konusu tekrar gerektiriyor; yeni konudan önce pekiştirilmeli."));
        }

        if (blocks.Count == 0)
        {
            return new DailyPlanSuggestion(
                date, [],
                existingBlocks > 0
                    ? $"Bugün için tekrar/eksik önerisi yok; {existingBlocks} planlı bloğun var. Vadesi gelen tekrar oluştuğunda yeni öneri üretilecek."
                    : "Bugün için öneri üretilemedi: bekleyen tekrar, vadesi gelen kelime veya tekrar gerektiren konu kaydı yok. İlk dersini tamamladığında öneriler veriye dayanacak.",
                false);
        }

        var total = blocks.Sum(b => b.Minutes);
        var reason = $"Bu öneri gerçek kayıtlarından üretildi: {pendingReviews} bekleyen tekrar, {dueWords} vadesi gelen kelime" +
                     (weakTopics.Count > 0 ? $", {weakTopics.Count} tekrar gerektiren konu" : string.Empty) +
                     $". Toplam {total} dakika" +
                     (existingBlocks > 0 ? $" (mevcut {existingBlocks} planlı blok korunur)." : ".");
        return new DailyPlanSuggestion(date, blocks, reason, true);
    }

    /// <summary>Onaylanan günlük öneriyi haftalık plana blok olarak ekler.</summary>
    public async Task<int> ApplySuggestionAsync(
        DateOnly date, IReadOnlyList<SuggestedBlock> blocks, CancellationToken cancellationToken = default)
    {
        var weekStart = PlannerService.StartOfWeek(date);
        var dayOffset = date.DayNumber - weekStart.DayNumber;
        var added = 0;
        foreach (var block in blocks)
        {
            await _plans.AddBlockAsync(
                weekStart, dayOffset, block.Title, "AI önerisi",
                null, block.Minutes, $"AI önerisi: {block.Reason}", cancellationToken, block.Kind);
            added++;
        }
        return added;
    }

    public async Task<WeeklyReview> BuildWeeklyReviewAsync(DateOnly weekStart, CancellationToken cancellationToken = default)
    {
        var summary = await _plans.GetWeekSummaryAsync(weekStart, cancellationToken);
        var blocks = await _plans.LoadWeekAsync(weekStart, cancellationToken);

        var postponed = blocks.Count(b => b.Status == "postponed");
        var categoryMinutes = blocks
            .GroupBy(b => b.Category)
            .Select(g => new
            {
                Category = g.Key,
                Minutes = g.Sum(b => b.DurationMinutes ?? 0),
                Done = g.Count(b => b.IsDone),
                Total = g.Count()
            })
            .OrderByDescending(x => x.Minutes)
            .Take(5)
            .Select(x => $"{x.Category}: {x.Minutes} dk planlandı, {x.Done}/{x.Total} tamamlandı")
                .ToList();

        var suggestions = new List<string>();
        if (summary.TotalBlocks == 0)
        {
            suggestions.Add("Bu hafta için plan bloğu yok; haftalık plan oluştur veya günlük AI önerisini uygula.");
        }
        else
        {
            var ratio = summary.PlannedMinutes == 0
                ? 0
                : summary.RecordedMinutes * 100 / summary.PlannedMinutes;
            if (ratio < 50)
            {
                suggestions.Add($"Kaydedilen süre planlananın %{ratio}'ı; blokları daha kısa tutmak (15-25 dk) programı gerçekçi yapabilir.");
            }
            else if (ratio >= 90)
            {
                suggestions.Add($"Planlanan sürenin %{ratio}'ini gerçekleştirdin; mevcut blok uzunlukları sana uygun, koru.");
            }
            if (postponed > 0)
            {
                suggestions.Add($"{postponed} blok ertelendi; ertelenen görevleri hafta içi kısa boşluklara dağıtmak yükü dengeler.");
            }
            if (categoryMinutes.Count > 0 && summary.TotalBlocks > 0)
            {
                suggestions.Add("En çok zaman ayrılan kategoriye bakarak diğer derslerle dengeli olup olmadığını değerlendir.");
            }
        }

        return new WeeklyReview(
            weekStart, summary.TotalBlocks, summary.DoneBlocks,
            summary.PlannedMinutes, summary.RecordedMinutes,
            postponed, categoryMinutes, suggestions);
    }

    private async Task<long> CountAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        try
        {
            var rows = await _entities.QueryAsync(sql, parameters);
            return rows.Count == 0 ? 0 : Convert.ToInt64(rows[0].Values.First().Value);
        }
        catch
        {
            return 0;
        }
    }

    private async Task<List<string>> QueryListAsync(string sql)
    {
        try
        {
            var rows = await _entities.QueryAsync(sql);
            return rows.Select(r => r.Text("title") ?? "").Where(t => t.Length > 0).ToList();
        }
        catch
        {
            return [];
        }
    }
}
