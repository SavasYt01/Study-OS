using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>Günlük öğrenme geçmişi satırı: yalnızca gerçek kayıtlardan.</summary>
/// <summary>Arama deep-link'i için tek öğrenme etkinliği.</summary>
public sealed record HistoryActivityRow(
    long Id,
    string ActivityType,
    string? Detail,
    string? TopicKey,
    string OccurredAt,
    int? DurationSeconds)
{
    public string Title => string.IsNullOrWhiteSpace(Detail) ? ActivityType : Detail;
    public string DurationLabel => DurationSeconds is { } seconds
        ? $"{seconds / 60} dk"
        : "süre kaydı yok";
}

public sealed record DayHistoryRow(
    string Date,
    int Minutes,
    int Sessions,
    int Questions,
    int Correct,
    int MissionsDone,
    int MissionsTotal)
{
    public string CorrectLabel => Questions == 0 ? "soru yok" : $"{Correct}/{Questions} doğru";

    // P2-02: tüm akademilerin birleşik etkinlik modeli (learning_activities).
    // Ayrı kolonlarda tutulur; oturum/soru sayılarıyla çift sayılmaz.
    public int Activities { get; init; }
    public int ActivityMinutes { get; init; }

    // Birleşik etkinlik UI'da görünsün diye dürüst etiket: kayıt yoksa satır
    // gizlenir (uydurma "0 etkinlik" üretimi yoktur).
    public bool HasActivities => Activities > 0;
    public string ActivityLabel => $"{Activities} etkinlik · {ActivityMinutes} dk";
}

/// <summary>Aylık trend satırı; önceki ayla karşılaştırma bunun üzerinden yapılır.</summary>
public sealed record MonthTrendRow(string Month, int Minutes, int Questions, int Correct)
{
    public string Label => $"{Month}: {Minutes} dk · {Questions} soru ({Correct} doğru)";

    // P2-02: ayın yalnızca akademi etkinliğinden oluştuğu durumlar da trendde görünür.
    public int Activities { get; init; }
    public int ActivityMinutes { get; init; }

    // Birleşik etkinlik UI'da görünsün diye dürüst etiket: kayıt yoksa satır
    // gizlenir (uydurma "0 etkinlik" üretimi yoktur).
    public bool HasActivities => Activities > 0;
    public string ActivityLabel => $"{Activities} etkinlik · {ActivityMinutes} dk";
}

/// <summary>
/// Konu bazlı gelişim raporu (tek kartlık özet). Tüm sayılar gerçek kayıtlardan;
/// henüz çalışılmamış konu için null alanlar "hiç çalışılmadı" anlamına gelir.
/// </summary>
public sealed record TopicProgressReport(
    string TopicKey,
    string Title,
    string? FirstStudiedAt,
    string? LastStudiedAt,
    int SessionsCompleted,
    int Questions,
    int Correct,
    string? TopMistakeReason,
    string MasteryState,
    string NextSuggestion);

/// <summary>
/// Faz 2 — öğrenme geçmişi: gün bazlı geçmiş, aylık trend ve konu gelişim
/// raporu. Hiçbir sayı uydurulmaz; veri yoksa satır yok ya da açık bildirim.
/// Saat standartları: study_sessions YEREL, question_attempts/mastery_evidence
/// UTC (CURRENT_TIMESTAMP), daily_missions.mission_date tarih anahtarı.
/// </summary>
public sealed class LearningHistoryService(EntityRepository repository) : ILearningHistoryService
{
    /// <summary>Genel arama sonucundaki etkinlik kimliğini gerçek kayıttan açar.</summary>
    public async Task<HistoryActivityRow?> GetActivityAsync(long id)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, activity_type, detail, topic_key, occurred_at, duration_seconds
            FROM learning_activities WHERE id = $id;
            """,
            ("$id", id));
        var row = rows.FirstOrDefault();
        if (row is null) return null;

        int? duration = row.Values.TryGetValue("duration_seconds", out var value) &&
                        value is not null and not DBNull
            ? Convert.ToInt32(value)
            : null;
        return new HistoryActivityRow(
            row.Id,
            row.Text("activity_type") ?? "Etkinlik",
            row.Text("detail"),
            row.Text("topic_key"),
            row.Text("occurred_at") ?? "",
            duration);
    }

    /// <summary>Son N günün gerçek etkinlik özeti; etkinlik olmayan günler listeye girmez.</summary>
    public async Task<IReadOnlyList<DayHistoryRow>> GetRecentDaysAsync(int days = 30)
    {
        var clamped = Math.Clamp(days, 1, 365);
        var rows = await repository.QueryAsync(
            $"""
            SELECT d.day AS day,
                   COALESCE(s.minutes, 0) AS minutes,
                   COALESCE(s.sessions, 0) AS sessions,
                   COALESCE(q.questions, 0) AS questions,
                   COALESCE(q.correct, 0) AS correct,
                   COALESCE(m.missions_done, 0) AS missions_done,
                   COALESCE(m.missions_total, 0) AS missions_total,
                   COALESCE(a.activities, 0) AS activities,
                   COALESCE(a.activity_minutes, 0) AS activity_minutes
            FROM (
                SELECT date(ss.started_at) AS day FROM study_sessions ss
                 WHERE ss.started_at >= datetime('now', 'localtime', '{$"-{clamped} days"}')
                UNION
                SELECT date(qa.attempted_at, 'localtime') FROM question_attempts qa
                 WHERE qa.attempted_at >= datetime('now', '{$"-{clamped} days"}')
                UNION
                SELECT date(la.occurred_at, 'localtime') FROM learning_activities la
                 WHERE la.occurred_at >= datetime('now', '{$"-{clamped} days"}')
                UNION
                SELECT mission_date AS day FROM daily_missions
                 WHERE mission_date >= date('now', 'localtime', '{$"-{clamped} days"}')
            ) AS d
            LEFT JOIN (
                SELECT date(ss.started_at) AS day,
                       SUM(CASE WHEN ss.ended_at IS NOT NULL THEN ss.duration_seconds ELSE 0 END) / 60 AS minutes,
                       COUNT(*) AS sessions
                FROM study_sessions ss
                WHERE ss.started_at >= datetime('now', 'localtime', '{$"-{clamped} days"}')
                GROUP BY date(ss.started_at)
            ) AS s ON s.day = d.day
            LEFT JOIN (
                SELECT date(qa.attempted_at, 'localtime') AS day,
                       COUNT(*) AS questions,
                       SUM(qa.is_correct) AS correct
                FROM question_attempts qa
                WHERE qa.attempted_at >= datetime('now', '{$"-{clamped} days"}')
                GROUP BY date(qa.attempted_at, 'localtime')
            ) AS q ON q.day = d.day
            LEFT JOIN (
                SELECT mission_date AS day,
                       SUM(CASE WHEN status = 'done' THEN 1 ELSE 0 END) AS missions_done,
                       COUNT(*) AS missions_total
                FROM daily_missions
                GROUP BY mission_date
            ) AS m ON m.day = d.day
            LEFT JOIN (
                SELECT date(occurred_at, 'localtime') AS day,
                       COUNT(*) AS activities,
                       SUM(duration_seconds) / 60 AS activity_minutes
                FROM learning_activities
                WHERE occurred_at >= datetime('now', '{$"-{clamped} days"}')
                GROUP BY date(occurred_at, 'localtime')
            ) AS a ON a.day = d.day
            ORDER BY d.day DESC;
            """);
        return rows.Select(r => new DayHistoryRow(
            r.Text("day") ?? "",
            Convert.ToInt32(r.Number("minutes")),
            Convert.ToInt32(r.Number("sessions")),
            Convert.ToInt32(r.Number("questions")),
            Convert.ToInt32(r.Number("correct")),
            Convert.ToInt32(r.Number("missions_done")),
            Convert.ToInt32(r.Number("missions_total"))) { 
                Activities = Convert.ToInt32(r.Number("activities")),
                ActivityMinutes = Convert.ToInt32(r.Number("activity_minutes"))
            }).ToList();
    }

    /// <summary>Son N ayın (tam aylar) süre ve soru trendi; eskiden yeniye sıralı.</summary>
    /// <remarks>
    /// Ay kovaları TÜM kaynaklar için YEREL aydır: study_sessions.started_at zaten
    /// yerel metin olduğu için olduğu gibi, question_attempts/learning_activities
    /// UTC (CURRENT_TIMESTAMP) olduğu için 'localtime' ile çevrilir. Günlük
    /// sorgudaki saat standardıyla aynı çerçeve kullanılır; aksi halde ay
    /// sınırında (ör. yerel 00:30 = UTC önceki gün 21:30) kayıtlar farklı
    /// aylarda sayılabilir. İlk/son veri ayı arasındaki eksik aylar sıfır
    /// satırla doldurulur; böylece "geçen aya göre" karşılaştırması atlanan
    /// aylar üzerinden değil gerçek önceki ay üzerinden yapılır. Uçlardaki
    /// veri olmayan aylar uydurulmaz (boş veritabanı boş liste döner).
    /// </remarks>
    public async Task<IReadOnlyList<MonthTrendRow>> GetMonthlyTrendAsync(int months = 3)
    {
        var clamped = Math.Clamp(months, 2, 24);
        var rows = await repository.QueryAsync(
            $"""
            WITH months AS (
                SELECT substr(started_at, 1, 7) AS mk FROM study_sessions
                 WHERE started_at >= datetime('now', 'localtime', '{$"-{clamped} months"}', 'start of month')
                UNION
                SELECT substr(date(occurred_at, 'localtime'), 1, 7) AS mk FROM learning_activities
                 WHERE datetime(occurred_at, 'localtime') >= datetime('now', 'localtime', '{$"-{clamped} months"}', 'start of month')
                UNION
                SELECT substr(date(attempted_at, 'localtime'), 1, 7) AS mk FROM question_attempts
                 WHERE datetime(attempted_at, 'localtime') >= datetime('now', 'localtime', '{$"-{clamped} months"}', 'start of month')
            ),
            s AS (
                SELECT substr(started_at, 1, 7) AS mk,
                       SUM(CASE WHEN ended_at IS NOT NULL THEN duration_seconds ELSE 0 END) / 60 AS minutes,
                       COUNT(*) AS sessions
                FROM study_sessions
                WHERE started_at >= datetime('now', 'localtime', '{$"-{clamped} months"}', 'start of month')
                GROUP BY substr(started_at, 1, 7)
            ),
            q AS (
                SELECT substr(date(attempted_at, 'localtime'), 1, 7) AS mk,
                       COUNT(*) AS questions,
                       SUM(is_correct) AS correct
                FROM question_attempts
                WHERE datetime(attempted_at, 'localtime') >= datetime('now', 'localtime', '{$"-{clamped} months"}', 'start of month')
                GROUP BY substr(date(attempted_at, 'localtime'), 1, 7)
            ),
            a AS (
                SELECT substr(date(occurred_at, 'localtime'), 1, 7) AS mk,
                       COUNT(*) AS activities,
                       SUM(duration_seconds) / 60 AS activity_minutes
                FROM learning_activities
                WHERE datetime(occurred_at, 'localtime') >= datetime('now', 'localtime', '{$"-{clamped} months"}', 'start of month')
                GROUP BY substr(date(occurred_at, 'localtime'), 1, 7)
            )
            SELECT m.mk AS month,
                   COALESCE(s.minutes, 0) AS minutes,
                   COALESCE(s.sessions, 0) AS sessions,
                   COALESCE(q.questions, 0) AS questions,
                   COALESCE(q.correct, 0) AS correct,
                   COALESCE(a.activities, 0) AS activities,
                   COALESCE(a.activity_minutes, 0) AS activity_minutes
            FROM months m
            LEFT JOIN s ON s.mk = m.mk
            LEFT JOIN q ON q.mk = m.mk
            LEFT JOIN a ON a.mk = m.mk
            ORDER BY m.mk;
            """);
        var trend = rows.Select(r => new MonthTrendRow(
            r.Text("month") ?? "",
            Convert.ToInt32(r.Number("minutes")),
            Convert.ToInt32(r.Number("questions")),
            Convert.ToInt32(r.Number("correct"))) {
                Activities = Convert.ToInt32(r.Number("activities")),
                ActivityMinutes = Convert.ToInt32(r.Number("activity_minutes"))
            }).ToList();
        return FillMonthGaps(trend);
    }

    /// <summary>
    /// İlk ve son veri ayı arasındaki eksik takvim aylarını sıfır satırla
    /// doldurur. Böylece MonthTrend'deki son iki satır her zaman ardışık
    /// aylar olur ve önceki ay karşılaştırması doğru ayla yapılır. Veri
    /// olmayan uç aylar listeye eklenmez; tek satır/boş sonuç değişmez.
    /// </summary>
    private static IReadOnlyList<MonthTrendRow> FillMonthGaps(IReadOnlyList<MonthTrendRow> rows)
    {
        if (rows.Count < 2) return rows.ToList();
        if (!TryParseMonth(rows[0].Month, out var first) ||
            !TryParseMonth(rows[^1].Month, out var last) || last <= first)
        {
            return rows.ToList();
        }

        var byMonth = rows.ToDictionary(r => r.Month, StringComparer.Ordinal);
        var filled = new List<MonthTrendRow>(rows.Count);
        for (var month = first; month <= last; month = month.AddMonths(1))
        {
            var key = month.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            filled.Add(byMonth.TryGetValue(key, out var row)
                ? row
                : new MonthTrendRow(key, 0, 0, 0));
        }
        return filled;
    }

    private static bool TryParseMonth(string? value, out DateOnly month) =>
        DateOnly.TryParseExact(value, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out month);

    /// <summary>
    /// Konu gelişim raporu: ilk/son çalışma, tamamlanan ders, soru/doğru,
    /// en sık hata nedeni, ustalık durumu ve veriye dayalı sonraki öneri.
    /// Konu hiç çalışılmadıysa null döner (uydurma rapor yok).
    /// </summary>
    public async Task<TopicProgressReport?> GetTopicReportAsync(string topicKey)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return null;

        var meta = await repository.QueryAsync(
            """
            SELECT c.title AS title,
                   MIN(ls.started_at) AS first_at,
                   MAX(COALESCE(ls.completed_at, ls.started_at)) AS last_at,
                   COALESCE(SUM(CASE WHEN ls.status = 'completed' THEN 1 ELSE 0 END), 0) AS sessions_done
            FROM content_topics c
            LEFT JOIN learning_sessions ls ON ls.topic_key = c.stable_key
            WHERE c.stable_key = $key
            GROUP BY c.stable_key;
            """,
            ("$key", topicKey));
        if (meta.Count == 0) return null;

        // Quiz yalnızca bir konu olabilir; ders oturumu zorunlu değildir.
        var qa = await repository.QueryAsync(
            """
            SELECT COUNT(*) AS questions, COALESCE(SUM(a.is_correct), 0) AS correct,
                   MIN(a.attempted_at) AS first_at, MAX(a.attempted_at) AS last_at
            FROM question_attempts a
            JOIN lesson_quiz_map m ON m.question_id = a.question_id
            WHERE m.topic_key = $key;
            """,
            ("$key", topicKey));
        var activity = await repository.QueryAsync(
            """
            SELECT COUNT(*) AS activities, MIN(occurred_at) AS first_at, MAX(occurred_at) AS last_at
            FROM learning_activities
            WHERE topic_key = $key;
            """,
            ("$key", topicKey));
        var anyEvidence = await repository.QueryAsync(
            """
            SELECT COUNT(*) AS n, MIN(recorded_at) AS first_at, MAX(recorded_at) AS last_at
            FROM mastery_evidence WHERE topic_key = $key;
            """,
            ("$key", topicKey));

        var questions = Convert.ToInt32(qa[0].Number("questions"));
        var correct = Convert.ToInt32(qa[0].Number("correct"));
        var activityCount = Convert.ToInt32(activity[0].Number("activities"));
        var evidenceCount = Convert.ToInt32(anyEvidence[0].Number("n"));
        var sessionsDone = Convert.ToInt32(meta[0].Number("sessions_done"));
        var hasSession = meta[0].Text("first_at") is not null;
        if (!hasSession && questions == 0 && activityCount == 0 && evidenceCount == 0)
        {
            // Hiç oturum, quiz denemesi, etkinlik veya mastery kanıtı yok.
            return null;
        }

        var first = new[]
            {
                meta[0].Text("first_at"), qa[0].Text("first_at"),
                activity[0].Text("first_at"), anyEvidence[0].Text("first_at")
            }
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .OrderBy(value => value, StringComparer.Ordinal)
            .FirstOrDefault();
        var last = new[]
            {
                meta[0].Text("last_at"), qa[0].Text("last_at"),
                activity[0].Text("last_at"), anyEvidence[0].Text("last_at")
            }
            .Where(value => !string.IsNullOrWhiteSpace(value))
            .Select(value => value!)
            .OrderByDescending(value => value, StringComparer.Ordinal)
            .FirstOrDefault();

        // En sık hata nedeni: tekrar kuyruğundaki konuya bağlı kayıtlardan
        // (learning_review_items.topic_key). Genel hatalar konuya atfedilmez.
        var mistake = await repository.QueryAsync(
            """
            SELECT COALESCE(NULLIF(TRIM(error_reason), ''), 'Bilinmiyor') AS reason, COUNT(*) AS n
            FROM learning_review_items
            WHERE topic_key = $key
            GROUP BY reason
            ORDER BY n DESC LIMIT 1;
            """,
            ("$key", topicKey));

        var mastery = await new LessonSessionService(repository).ComputeMasteryAsync(topicKey);
        var suggestion = BuildSuggestion(mastery.State, questions, correct, sessionsDone);

        return new TopicProgressReport(
            topicKey,
            meta[0].Text("title") ?? topicKey,
            TrimDate(first),
            TrimDate(last),
            sessionsDone,
            questions,
            correct,
            mistake.Count > 0 ? mistake[0].Text("reason") : null,
            MasteryStateLabels.Label(mastery.State),
            suggestion);
    }

    private static string? TrimDate(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Length >= 10 ? value[..10] : value;

    private static string BuildSuggestion(MasteryState state, int questions, int correct, int sessionsDone)
    {
        return state switch
        {
            MasteryState.Mastered => "Öğrenildi; 21 günlük tekrar penceresine kadar yeni konuya geçebilirsin.",
            MasteryState.NeedsReview => "Ustalık geriledi; yeni konudan önce kısa bir tekrar yap.",
            MasteryState.Proficient => "Neredeyse öğrenildi; kısa bir doğrulama testiyle 'Öğrenildi'ye taşı.",
            MasteryState.Developing => questions > 0 && correct < questions
                ? "Gelişiyor; yanlış yaptığın soru tipinden alıştırma çöz."
                : "Gelişiyor; alıştırma sayısını artırmayı dene.",
            MasteryState.Familiar => "Tanıdık seviyede; ders oturumunu tamamlayıp mini testi çöz.",
            MasteryState.Attempted => "Henüz başlangıçta; ders oturumunu baştan tamamla.",
            _ => "Çalışma başlat; ilerleme kaydettikçe rapor dolacak."
        };
    }
}
