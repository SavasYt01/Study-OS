using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Birleşik öğrenme etkinliği kaydı. Tüm akademiler aynı modele yazar:
/// ders, quiz, İngilizce beceri, yazılım laboratuvarı, soru denemesi, AI,
/// okuma ve materyal çalışması.
/// </summary>
public sealed record LearningActivityRecord(
    string ActivityKey,
    string Source,
    string ActivityType,
    string? TopicKey = null,
    string? SubjectKey = null,
    bool? IsCorrect = null,
    double? Score = null,
    int DurationSeconds = 0,
    string Detail = "",
    DateTime? OccurredAtUtc = null);

/// <summary>Okuma tarafında kullanılan düz etkinlik satırı.</summary>
public sealed record LearningActivityRow(
    long Id,
    string ActivityKey,
    string Source,
    string ActivityType,
    string? TopicKey,
    string? SubjectKey,
    bool? IsCorrect,
    double? Score,
    int DurationSeconds,
    string Detail,
    string OccurredAt);

/// <summary>Kaynak bazında etkinlik sayısı ve doğruluk özeti.</summary>
public sealed record LearningActivitySourceSummary(
    string Source,
    int Total,
    int Correct,
    int Answered)
{
    public double? Accuracy => Answered == 0 ? null : (double)Correct / Answered;
}

/// <summary>
/// Faz 2 — Birleşik öğrenme çekirdeği yazma tarafı.
///
/// Mevcut tablolar silinmez; her akademi kendi tablosuna yazmaya devam eder ve
/// ayrıca buraya tek satır bırakır. <c>activity_key</c> benzersiz olduğu için
/// aynı olay iki kez kaydedilmez (INSERT OR IGNORE). Okuma tarafı
/// <see cref="LearningProjectionService"/> üzerinden tek noktadan yapılır.
/// </summary>
public sealed class LearningActivityService(EntityRepository repository)
{
    public static readonly string[] Sources =
        ["content", "english", "software", "exam", "ai", "reading", "material", "review", "planner", "manual"];

    /// <summary>Etkinliği kaydeder. Zaten varsa <c>false</c>, yeni kayıt ise <c>true</c> döner.</summary>
    public async Task<bool> RecordAsync(LearningActivityRecord record, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(record.ActivityKey))
            throw new ArgumentException("Etkinlik anahtarı boş olamaz.", nameof(record));
        if (!Sources.Contains(record.Source, StringComparer.Ordinal))
            throw new ArgumentException($"Bilinmeyen etkinlik kaynağı: {record.Source}", nameof(record));
        if (string.IsNullOrWhiteSpace(record.ActivityType))
            throw new ArgumentException("Etkinlik türü boş olamaz.", nameof(record));

        var occurredAt = record.OccurredAtUtc is null
            ? null
            : record.OccurredAtUtc.Value.ToUniversalTime()
                .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        var affected = await repository.ExecuteAsync(
            """
            INSERT OR IGNORE INTO learning_activities
                (activity_key, source, activity_type, topic_key, subject_key,
                 is_correct, score, duration_seconds, detail, occurred_at)
            VALUES
                ($key, $source, $type, $topic, $subject,
                 $correct, $score, $duration, $detail,
                 COALESCE($occurred, CURRENT_TIMESTAMP));
            """,
            ("$key", record.ActivityKey.Trim()),
            ("$source", record.Source),
            ("$type", record.ActivityType.Trim()),
            ("$topic", string.IsNullOrWhiteSpace(record.TopicKey) ? null : record.TopicKey.Trim()),
            ("$subject", string.IsNullOrWhiteSpace(record.SubjectKey) ? null : record.SubjectKey.Trim()),
            ("$correct", record.IsCorrect is null ? null : record.IsCorrect.Value ? 1 : 0),
            ("$score", record.Score),
            ("$duration", Math.Max(0, record.DurationSeconds)),
            ("$detail", record.Detail.Length > 1000 ? record.Detail[..1000] : record.Detail),
            ("$occurred", occurredAt));

        return affected > 0;
    }

    /// <summary>Son etkinlikler; isteğe bağlı kaynak filtresiyle.</summary>
    public async Task<IReadOnlyList<LearningActivityRow>> GetRecentAsync(
        int limit = 50, string? source = null, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, activity_key, source, activity_type, topic_key, subject_key,
                   is_correct, score, duration_seconds, detail, occurred_at
            FROM learning_activities
            WHERE ($source IS NULL OR source = $source)
            ORDER BY occurred_at DESC, id DESC
            LIMIT $limit;
            """,
            ("$source", string.IsNullOrWhiteSpace(source) ? null : source),
            ("$limit", Math.Clamp(limit, 1, 500)));
        return rows.Select(Map).ToList();
    }

    /// <summary>Son N günün kaynak bazında özeti. Veri yoksa boş liste döner.</summary>
    public async Task<IReadOnlyList<LearningActivitySourceSummary>> GetSourceSummaryAsync(
        int days = 30, CancellationToken cancellationToken = default)
    {
        var clamped = Math.Clamp(days, 1, 365);
        var rows = await repository.QueryAsync(
            $"""
            SELECT source,
                   COUNT(*) AS total,
                   SUM(CASE WHEN is_correct = 1 THEN 1 ELSE 0 END) AS correct,
                   SUM(CASE WHEN is_correct IS NOT NULL THEN 1 ELSE 0 END) AS answered
            FROM learning_activities
            WHERE occurred_at >= datetime('now', '{-clamped} days')
            GROUP BY source
            ORDER BY total DESC;
            """);
        return rows.Select(r => new LearningActivitySourceSummary(
            r.Text("source") ?? "",
            Convert.ToInt32(r.Number("total")),
            Convert.ToInt32(r.Number("correct")),
            Convert.ToInt32(r.Number("answered")))).ToList();
    }

    /// <summary>Son N günde toplam etkinlik sayısı.</summary>
    public async Task<int> CountAsync(int days = 30, string? source = null, CancellationToken cancellationToken = default)
    {
        var clamped = Math.Clamp(days, 1, 365);
        var rows = await repository.QueryAsync(
            $"""
            SELECT COUNT(*) AS n FROM learning_activities
            WHERE occurred_at >= datetime('now', '{-clamped} days')
              AND ($source IS NULL OR source = $source);
            """,
            ("$source", string.IsNullOrWhiteSpace(source) ? null : source));
        return rows.Count == 0 ? 0 : Convert.ToInt32(rows[0].Number("n"));
    }

    private static LearningActivityRow Map(EntityRow row) => new(
        Convert.ToInt64(row.Number("id")),
        row.Text("activity_key") ?? "",
        row.Text("source") ?? "",
        row.Text("activity_type") ?? "",
        row.Text("topic_key"),
        row.Text("subject_key"),
        row.Values.TryGetValue("is_correct", out var correct) && correct is not null and not DBNull
            ? Convert.ToInt64(correct) != 0
            : null,
        row.Values.TryGetValue("score", out var score) && score is not null and not DBNull
            ? Convert.ToDouble(score)
            : null,
        Convert.ToInt32(row.Number("duration_seconds")),
        row.Text("detail") ?? "",
        row.Text("occurred_at") ?? "");
}
