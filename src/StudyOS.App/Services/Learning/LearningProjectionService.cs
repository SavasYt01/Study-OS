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
