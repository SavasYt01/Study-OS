using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>Tekrar kuyruğundaki tek bir öğe (tür + başlık + vade).</summary>
public sealed record ReviewProjectionItem(
    string Kind,
    string ItemKey,
    string Title,
    string? DueAt,
    bool IsMastered);

/// <summary>Birleşik tekrar projeksiyonu: tüm kaynaklar tek listede.</summary>
public sealed record ReviewProjection(int DueCount, IReadOnlyList<ReviewProjectionItem> DueItems)
{
    public bool HasDue => DueCount > 0;
}

/// <summary>Birleşik etkinlik içgörüsü (Faz 12): son 7 gün gerçek kayıtlardan.</summary>
public sealed record ActivityInsight(
    int Total,
    int Correct,
    int WithResult,
    double CorrectRatio,
    int PreviousTotal,
    int Delta,
    int StreakDays,
    IReadOnlyList<ActivitySubjectCount> BySubject)
{
    public string Headline => Total == 0
        ? "Son 7 günde kayıtlı etkinlik yok."
        : $"Son 7 günde {Total} etkinlik" +
          (WithResult > 0 ? $"; sonuç verenlerde doğruluk %{Math.Round(CorrectRatio)}" : "; sonuçlu kayıt yok") +
          (StreakDays > 0 ? $"; kesintisiz {StreakDays} günlük seri" : "") +
          (Delta != 0
              ? $"; geçen haftaya göre {Math.Abs(Delta)} adet { (Delta > 0 ? "arttı" : "azaldı") }."
              : "; geçen haftayla aynı.");
}

/// <summary>Etkinlik türü/başlık bazında adet.</summary>
public sealed record ActivitySubjectCount(string Subject, int Count);

/// <summary>
/// Faz 2 — Birleşik öğrenme çekirdeği okuma tarafı.
///
/// İki tek kaynak sağlar:
///  1) <see cref="GetReviewProjectionAsync"/>: SRS kuyruğu (konu tekrarı, eski
///     yanlış defteri ve kelime kartları) tek listede.
///  2) <see cref="GetTopicMasteryAsync"/>: konu ustalığı, kanıt tabanlı motorun
///     (<see cref="LessonSessionService"/>) tek hesabıyla.
///
/// Böylece AI, planner ve analytics aynı veriyi ayrı ayrı yorumlamaz.
/// </summary>
public sealed class LearningProjectionService
{
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;
    private readonly LessonSessionService _lessons;

    public LearningProjectionService(EntityRepository repository)
    {
        _repository = repository;
        _content = new EducationContentService(repository);
        _lessons = new LessonSessionService(repository);
    }

    /// <summary>Tüm tekrar kaynaklarını tek projeksiyonda toplar.</summary>
    public async Task<ReviewProjection> GetReviewProjectionAsync(int take = 30)
    {
        var due = await _content.GetDueReviewsAsync(take);
        var items = due.Select(item => new ReviewProjectionItem(
            item.ItemType,
            item.ItemKey,
            item.Prompt,
            item.DueAt,
            item.IsMastered)).ToList();
        var total = (await _content.GetPendingReviewCountAsync());
        return new ReviewProjection(total, items);
    }

    /// <summary>Konu ustalığını kanıt tabanlı motordan okur; konu yoksa NotStarted.</summary>
    public Task<MasteryResult> GetTopicMasteryAsync(string topicKey)
    {
        if (string.IsNullOrWhiteSpace(topicKey))
        {
            return Task.FromResult(new MasteryResult(MasteryState.NotStarted, "Konu anahtarı boş."));
        }
        return _lessons.ComputeMasteryAsync(topicKey);
    }

    /// <summary>Son N günün birleşik etkinlik özeti (yeni çekirdekten).</summary>
    public Task<IReadOnlyList<LearningActivitySourceSummary>> GetActivitySummaryAsync(int days = 30) =>
        new LearningActivityService(_repository).GetSourceSummaryAsync(days);

    /// <summary>
    /// Faz 12 — birleşik etkinlik içgörüsü. Son 7 gün ile bir önceki 7 gün
    /// karşılaştırılır; oran yalnızca sonuç (is_correct) taşıyan kayıtlardan
    /// hesaplanır. Veri yoksa sayılar 0'dır ve headline bunu açıkça söyler.
    /// </summary>
    public async Task<ActivityInsight> GetActivityInsightsAsync(int days = 7)
    {
        var window = Math.Clamp(days, 1, 90);
        var rows = await _repository.QueryAsync(
            """
            SELECT subject_key, source, activity_type, is_correct, occurred_at
            FROM learning_activities
            WHERE occurred_at >= datetime('now', $mod);
            """,
            ("$mod", $"-{window} days"));

        var previousRows = await _repository.QueryAsync(
            """
            SELECT COUNT(*) AS n FROM learning_activities
            WHERE occurred_at >= datetime('now', $end)
              AND occurred_at <  datetime('now', $start);
            """,
            ("$end", $"-{window * 2} days"), ("$start", $"-{window} days"));

        var total = rows.Count;
        var withResult = rows.Count(r =>
            r.Values.TryGetValue("is_correct", out var c) && c is not null and not DBNull);
        var correct = rows.Count(r =>
            r.Values.TryGetValue("is_correct", out var c) && c is not null and not DBNull && Convert.ToInt64(c) != 0);
        var ratio = withResult == 0 ? 0 : correct * 100.0 / withResult;
        var previous = previousRows.Count == 0
            ? 0
            : Convert.ToInt32(previousRows[0].Number("n"));

        var bySubject = rows
            .GroupBy(r =>
            {
                var subject = r.Text("subject_key");
                if (!string.IsNullOrWhiteSpace(subject)) return subject!;
                var source = r.Text("source");
                return string.IsNullOrWhiteSpace(source) ? "diğer" : source!;
            })
            .Select(g => new ActivitySubjectCount(g.Key, g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Subject, StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();

        var streak = ComputeStreak(rows
            .Select(r => r.Text("occurred_at") ?? "")
            .Where(v => v.Length >= 10)
            .Select(v => v[..10])
            .ToHashSet(StringComparer.Ordinal));

        return new ActivityInsight(total, correct, withResult, ratio, previous, total - previous, streak, bySubject);
    }

    private static int ComputeStreak(HashSet<string> dates)
    {
        if (dates.Count == 0) return 0;
        var day = DateTime.UtcNow.Date;
        if (!dates.Contains(day.ToString("yyyy-MM-dd")))
        {
            // Bugün kayıt yoksa seri dün bitebilir; bugünden değil dünden say.
            day = day.AddDays(-1);
            if (!dates.Contains(day.ToString("yyyy-MM-dd"))) return 0;
        }

        var streak = 0;
        while (dates.Contains(day.ToString("yyyy-MM-dd")))
        {
            streak++;
            day = day.AddDays(-1);
        }
        return streak;
    }

    /// <summary>Faz 4: konu bazında hata örüntüleri (ders kayıtlarından).</summary>
    public Task<IReadOnlyList<MisconceptionSummary>> GetMisconceptionsAsync(
        string? topicKey = null, int days = 90) =>
        new TeachingSessionService(_repository).GetMisconceptionsAsync(topicKey, days);

    /// <summary>Bir konunun son etkinlikleri; AI/planlayıcı bağlamı için.</summary>
    public async Task<IReadOnlyList<LearningActivityRow>> GetTopicActivitiesAsync(
        string topicKey, int limit = 20)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return [];
        var rows = await _repository.QueryAsync(
            """
            SELECT id, activity_key, source, activity_type, topic_key, subject_key,
                   is_correct, score, duration_seconds, detail, occurred_at
            FROM learning_activities
            WHERE topic_key = $topic
            ORDER BY occurred_at DESC, id DESC
            LIMIT $limit;
            """,
            ("$topic", topicKey),
            ("$limit", Math.Clamp(limit, 1, 200)));
        return rows.Select(r => new LearningActivityRow(
            Convert.ToInt64(r.Number("id")),
            r.Text("activity_key") ?? "",
            r.Text("source") ?? "",
            r.Text("activity_type") ?? "",
            r.Text("topic_key"),
            r.Text("subject_key"),
            r.Values.TryGetValue("is_correct", out var c) && c is not null and not DBNull
                ? Convert.ToInt64(c) != 0 : null,
            r.Values.TryGetValue("score", out var s) && s is not null and not DBNull
                ? Convert.ToDouble(s) : null,
            Convert.ToInt32(r.Number("duration_seconds")),
            r.Text("detail") ?? "",
            r.Text("occurred_at") ?? "")).ToList();
    }
}
