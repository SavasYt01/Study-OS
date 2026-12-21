using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Planning;

/// <summary>Tek bir AI plan önerisi. Reason alanı neden önerildiğini açıklar.</summary>
public sealed record SuggestedBlock(string Kind, string Title, int Minutes, string Reason);

/// <summary>Faz 11 — deterministik uygulanabilirlik bulgusu. Status: ok / adjusted / blocked.</summary>
public sealed record FeasibilityFinding(string Title, string Status, string Reason)
{
    public bool IsBlocked => Status == "blocked";
    public string StatusLabel => Status switch
    {
        "ok" => "Uygun",
        "adjusted" => "Düzenlenmeli",
        "blocked" => "Uygulanamaz",
        _ => Status
    };
}

/// <summary>
/// Faz 11 — kural tabanlı uygulanabilirlik raporu. Kullanılabilirlik verisi yoksa
/// bu dürüstçe yazılır; kapasite kuralı yine de (180 dk varsayılanıyla) uygulanır.
/// </summary>
public sealed record FeasibilityReport(
    int LimitMinutes,
    int ExistingMinutes,
    int ProposedMinutes,
    int AvailableMinutes,
    bool HasAvailabilityData,
    IReadOnlyList<FeasibilityFinding> Findings)
{
    public bool HasBlocked => Findings.Any(f => f.IsBlocked);
    public int BlockedCount => Findings.Count(f => f.IsBlocked);
    public string Summary =>
        HasAvailabilityData
            ? $"Günlük kapasite {LimitMinutes} dk (müsaitlik verisine göre); mevcut {ExistingMinutes} dk + öneri {ProposedMinutes} dk. " +
              (HasBlocked ? $"{BlockedCount} öneri uygulanamaz." : "Tüm öneriler uygulanabilir.")
            : $"Müsaitlik verisi yok; varsayılan günlük sınır {LimitMinutes} dk. Mevcut {ExistingMinutes} dk + öneri {ProposedMinutes} dk. " +
              (HasBlocked ? $"{BlockedCount} öneri sınırı aşıyor." : "Tüm öneriler sınır içinde.");
}

/// <summary>Günlük plan önerisi. Yeterli veri yoksa Blocks boştur ve açıkça söylenir.</summary>
public sealed record DailyPlanSuggestion(
    DateOnly Date,
    IReadOnlyList<SuggestedBlock> Blocks,
    string ReasonSummary,
    bool HasData,
    FeasibilityReport? Feasibility = null);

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

        // P2-03 öncelik sırası: tekrar → zayıf konu → yarım kalan ders → yeni konu.
        var unfinished = await QueryListAsync(
            """
            SELECT ct.title AS title
            FROM learning_sessions ls
            JOIN content_topics ct ON ct.stable_key = ls.topic_key
            WHERE ls.status = 'active'
            ORDER BY ls.started_at DESC LIMIT 1;
            """);
        if (unfinished.Count > 0)
        {
            blocks.Add(new SuggestedBlock(
                "Ders", $"Yarım kalan dersi tamamla: {unfinished[0]}", 20,
                "Aktif ders oturumu yarım kalmış; yeni konudan önce kaldığın yerden tamamla."));
        }

        if (blocks.Count == 0)
        {
            var newTopic = await QueryListAsync(
                """
                SELECT ct.title AS title
                FROM content_topics ct
                LEFT JOIN topic_progress tp ON tp.topic_key = ct.stable_key
                WHERE tp.topic_key IS NULL OR tp.status = 'not_started'
                ORDER BY ct.sort_order, ct.id LIMIT 1;
                """);
            if (newTopic.Count > 0)
            {
                blocks.Add(new SuggestedBlock(
                    "Yeni konu", $"Yeni konuya başla: {newTopic[0]}", 25,
                    "Bekleyen tekrar, zayıf konu veya yarım ders yok; sıradaki başlamamış konudan ilerle."));
            }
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
        var feasibility = await EvaluateFeasibilityAsync(date, blocks);
        var reason = $"Bu öneri gerçek kayıtlarından üretildi: {pendingReviews} bekleyen tekrar, {dueWords} vadesi gelen kelime" +
                     (weakTopics.Count > 0 ? $", {weakTopics.Count} tekrar gerektiren konu" : string.Empty) +
                     (unfinished.Count > 0 ? ", 1 yarım kalan ders" : string.Empty) +
                     (blocks.Any(b => b.Kind == "Yeni konu") ? ", 1 yeni konu önerisi" : string.Empty) +
                     $". Toplam {total} dakika" +
                     (existingBlocks > 0 ? $" (mevcut {existingBlocks} planlı blok korunur)." : ".") +
                     " " + feasibility.Summary;
        return new DailyPlanSuggestion(date, blocks, reason, true, feasibility);
    }

    /// <summary>
    /// Faz 11 — deterministik uygulanabilirlik kontrolü. Üç kural:
    /// 1) Aynı gün aynı başlıklı blok zaten varsa (tekrar), 2) tek blok 45 dakikayı
    /// aşarsa (bölünmeli), 3) gün toplamı müsaitlik kapasitesini (yoksa 180 dk)
    /// aşarsa. AI/öneri metni ile kural sonucu ayrı tutulur.
    /// </summary>
    public async Task<FeasibilityReport> EvaluateFeasibilityAsync(
        DateOnly date, IReadOnlyList<SuggestedBlock> blocks)
    {
        var weekStart = PlannerService.StartOfWeek(date);
        var dayOffset = date.DayNumber - weekStart.DayNumber;

        var existingMinutes = (int)await CountAsync(
            "SELECT COALESCE(SUM(duration_minutes), 0) AS n FROM weekly_plan_blocks " +
            "WHERE week_start = $week AND day_offset = $day AND is_done = 0;",
            ("$week", StudyPlanService.WeekKey(weekStart)), ("$day", dayOffset));
        var existingTitles = (await QueryListAsync(
            "SELECT title FROM weekly_plan_blocks WHERE week_start = $week AND day_offset = $day;",
            ("$week", StudyPlanService.WeekKey(weekStart)), ("$day", dayOffset)))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var (availableMinutes, hasAvailability) = await GetAvailableMinutesAsync(date);
        var limit = hasAvailability ? availableMinutes : DefaultDailyLimitMinutes;

        var findings = new List<FeasibilityFinding>();
        var running = existingMinutes;
        foreach (var block in blocks)
        {
            if (existingTitles.Contains(block.Title))
            {
                findings.Add(new FeasibilityFinding(block.Title, "blocked",
                    "Bu görev bugün zaten planlı; tekrar eklenmesi programı şişirir."));
                continue;
            }

            running += block.Minutes;
            if (block.Minutes > MaxSingleBlockMinutes)
            {
                findings.Add(new FeasibilityFinding(block.Title, "adjusted",
                    $"Tek blok {block.Minutes} dk; {MaxSingleBlockMinutes} dk sınırını aşıyor. 15-25 dk'ya bölerek ekle."));
                continue;
            }

            if (running > limit)
            {
                findings.Add(new FeasibilityFinding(block.Title, "blocked",
                    $"Gün toplamı {running} dk oluyor; kapasite {limit} dk. Bloğu başka güne ertelemek gerekir."));
                continue;
            }

            findings.Add(new FeasibilityFinding(block.Title, "ok", "Sınır ve çakışma kurallarına uygun."));
        }

        var proposed = blocks.Sum(b => b.Minutes);
        return new FeasibilityReport(limit, existingMinutes, proposed, availableMinutes, hasAvailability, findings);
    }

    private const int DefaultDailyLimitMinutes = 180;
    private const int MaxSingleBlockMinutes = 45;

    private async Task<(int Minutes, bool HasData)> GetAvailableMinutesAsync(DateOnly date)
    {
        var isoDay = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
        var rows = await QueryListAsync(
            "SELECT start_time || '-' || end_time AS span FROM study_availability WHERE day_of_week = $day;",
            ("$day", isoDay));
        if (rows.Count == 0) return (0, false);

        var total = 0;
        foreach (var span in rows)
        {
            var parts = span.Split('-');
            if (parts.Length != 2) continue;
            var start = ParseTime(parts[0]);
            var end = ParseTime(parts[1]);
            if (start is not null && end is not null && end > start)
            {
                total += (int)(end.Value - start.Value).TotalMinutes;
            }
        }
        return (total, total > 0);
    }

    private static TimeSpan? ParseTime(string value)
    {
        var parts = value.Split(':');
        if (parts.Length != 2) return null;
        if (!int.TryParse(parts[0], out var hour) || !int.TryParse(parts[1], out var minute)) return null;
        if (hour is < 0 or > 23 || minute is < 0 or > 59) return null;
        return new TimeSpan(hour, minute, 0);
    }

    /// <summary>
    /// Onaylanan günlük öneriyi haftalık plana blok olarak ekler. Faz 11:
    /// uygulanabilirlik raporunda "blocked" olan bloklar eklenmez; nedeni
    /// raporla birlikte çağırana döner.
    /// </summary>
    public async Task<int> ApplySuggestionAsync(
        DateOnly date, IReadOnlyList<SuggestedBlock> blocks, CancellationToken cancellationToken = default)
    {
        var feasibility = await EvaluateFeasibilityAsync(date, blocks);
        var blocked = feasibility.Findings
            .Where(f => f.IsBlocked)
            .Select(f => f.Title)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var weekStart = PlannerService.StartOfWeek(date);
        var dayOffset = date.DayNumber - weekStart.DayNumber;
        var added = 0;
        foreach (var block in blocks)
        {
            if (blocked.Contains(block.Title)) continue;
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

    private async Task<List<string>> QueryListAsync(
        string sql, params (string Name, object? Value)[] parameters)
    {
        try
        {
            var rows = await _entities.QueryAsync(sql, parameters);
            return rows.Select(r => r.Text("title") ?? r.Text("span") ?? "").Where(t => t.Length > 0).ToList();
        }
        catch
        {
            return [];
        }
    }
}
