using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>"Şimdi ne çalışmalıyım?" önerisi. Tümü gerçek veritabanı kayıtlarından gelir; sahte aciliyet yoktur.</summary>
public sealed record LearningRecommendation(
    string? TopicKey,
    string TopicTitle,
    string Reason,
    string Style,
    string? TrackKey)
{
    public string StyleLabel => Style switch
    {
        "quick" => "Kısa ders (5-10 dk)",
        "deep" => "Derin öğrenme (30-45 dk)",
        _ => "Standart ders (15-25 dk)"
    };
}

/// <summary>
/// Sıradaki öğrenme etkinliğini önerir (Faz 3 çekirdeği). Öncelik:
///  1. Vadesi gelen tekrarı olan konu (learning_review_items, en eski due).
///  2. Needs_review durumundaki konu (topic_progress).
///  3. Yarım kalmış konu (in_progress; learning_sessions açık oturum önceliklidir).
///  4. Hiç başlanmamış konu (sıralamada ilk; önkoşulu karşılanmamış konu atlanır — Faz 21).
/// Öneri bulunamazsa null döner — uydurma öneri yapılmaz.
/// </summary>
public sealed class RecommendationService(EntityRepository entities)
{
    private readonly PrerequisiteService _prerequisites = new(entities);
    public async Task<LearningRecommendation?> GetRecommendationAsync(
        CancellationToken cancellationToken = default, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;

        // 1) Vadesi gelen tekrar (due_at UTC standardıyla karşılaştırılır).
        var dueRows = await entities.QueryAsync(
            """
            SELECT r.topic_key, r.prompt AS title, c.title AS topic_title, c.track_key
            FROM learning_review_items r
            LEFT JOIN content_topics c ON c.stable_key = r.topic_key
            WHERE r.is_mastered = 0 AND r.due_at <= datetime('now')
            ORDER BY r.due_at LIMIT 1;
            """);
        if (dueRows.Count > 0)
        {
            var topicTitle = FirstNonEmpty(dueRows[0].Text("topic_title"), dueRows[0].Text("title"));
            return new LearningRecommendation(
                dueRows[0].Text("topic_key"), topicTitle,
                "Bu konuda vadesi gelen tekrarın var; hatırlama tekrarı en yüksek etkili adım.",
                "quick", dueRows[0].Text("track_key"));
        }

        // 2) Tekrar gereken konu.
        var reviewRows = await entities.QueryAsync(
            "SELECT stable_key, title, track_key FROM content_topics WHERE stable_key IN " +
            "(SELECT topic_key FROM topic_progress WHERE status = 'needs_review') ORDER BY title LIMIT 1;");
        if (reviewRows.Count > 0)
        {
            return new LearningRecommendation(
                reviewRows[0].Text("stable_key"), reviewRows[0].Text("title") ?? "",
                "Daha önce tekrar gerektiği işaretlenmiş; kısa bir hatırlama dersi uygun.",
                "quick", reviewRows[0].Text("track_key"));
        }

        // 3a) Açık ders oturumu olan konu (yarım kalan ders).
        var openSessionRows = await entities.QueryAsync(
            """
            SELECT s.topic_key, c.title, c.track_key, s.current_step
            FROM learning_sessions s
            JOIN content_topics c ON c.stable_key = s.topic_key
            WHERE s.status = 'active' ORDER BY s.started_at DESC LIMIT 1;
            """);
        if (openSessionRows.Count > 0)
        {
            return new LearningRecommendation(
                openSessionRows[0].Text("topic_key"), openSessionRows[0].Text("title") ?? "",
                $"Yarım kalmış dersin var (adım {Convert.ToInt32(openSessionRows[0].Number("current_step")) + 1}. adımdan devam).",
                "standard", openSessionRows[0].Text("track_key"));
        }

        // 3b) in_progress konu.
        var inProgressRows = await entities.QueryAsync(
            "SELECT stable_key, title, track_key FROM content_topics WHERE stable_key IN " +
            "(SELECT topic_key FROM topic_progress WHERE status = 'in_progress') ORDER BY title LIMIT 1;");
        if (inProgressRows.Count > 0)
        {
            return new LearningRecommendation(
                inProgressRows[0].Text("stable_key"), inProgressRows[0].Text("title") ?? "",
                "Üzerinde çalıştığın konuyu tamamlayıp kanıt biriktirmek en iyi sonraki adım.",
                "standard", inProgressRows[0].Text("track_key"));
        }

        // 4) Hiç başlanmamış ilk konu (takip sırasına göre). Faz 21 (P21-01):
        // önkoşulu karşılanmamış ileri konu önerilmez; sıra ilk uygun konuda durur.
        var freshRows = await entities.QueryAsync(
            """
            SELECT c.stable_key, c.title, c.track_key
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE p.topic_key IS NULL
            ORDER BY c.track_key, c.id
            LIMIT 200;
            """);
        var statesByTrack = new Dictionary<string, IReadOnlyDictionary<string, TopicPrerequisiteState>>(
            StringComparer.Ordinal);
        foreach (var row in freshRows)
        {
            var trackKey = row.Text("track_key") ?? "";
            if (!statesByTrack.TryGetValue(trackKey, out var states))
            {
                states = await _prerequisites.ResolveTrackAsync(trackKey);
                statesByTrack[trackKey] = states;
            }

            var topicKey = row.Text("stable_key") ?? "";
            if (states.TryGetValue(topicKey, out var state) && state.IsLocked)
            {
                continue;
            }

            return new LearningRecommendation(
                topicKey, row.Text("title") ?? "",
                "Yeni konu; standart bir dersle başlamak uygun.",
                "standard", trackKey);
        }

        return null;
    }

    private static string FirstNonEmpty(string? a, string? b) =>
        !string.IsNullOrWhiteSpace(a) ? a : (b ?? "");
}

/// <summary>Günlük görev (Kısım 11.1). Ulaşılamayan günler silinmez, cezalandırılmaz.</summary>
public sealed record DailyMissionRow(
    long Id, string MissionDate, string MissionType, string Title, int Target, int Done, string Status)
{
    public bool IsDone => Status == "done";
}

public sealed class MissionService(EntityRepository entities)
{
    /// <summary>Bugünün görevlerini üretir (idempotent: aynı tarih+tip için tekrar üretmez).</summary>
    public async Task<IReadOnlyList<DailyMissionRow>> EnsureTodayMissionsAsync(
        CancellationToken cancellationToken = default)
    {
        var today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var existing = await LoadTodayAsync();
        if (existing.Count > 0) return existing;

        // Görev 1: tekrar sayısı (gerçek due sayısından).
        var dueRows = await entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM learning_review_items WHERE is_mastered = 0 AND due_at <= datetime('now');");
        var dueCount = Convert.ToInt32(dueRows[0].Number("n"));
        if (dueCount > 0)
        {
            await entities.InsertAsync("daily_missions", new Dictionary<string, object?>
            {
                ["mission_date"] = today,
                ["mission_type"] = "review",
                ["title"] = "Bugünün tekrarlarını yap",
                ["target"] = Math.Min(dueCount, 10),
                ["done"] = 0,
                ["status"] = "open"
            });
        }

        // Görev 2: zayıf konuda alıştırma (needs_review veya düşük mastery konusundan).
        var weakRows = await entities.QueryAsync(
            "SELECT stable_key, title FROM content_topics WHERE stable_key IN " +
            "(SELECT topic_key FROM topic_progress WHERE status = 'needs_review') LIMIT 1;");
        if (weakRows.Count > 0)
        {
            await entities.InsertAsync("daily_missions", new Dictionary<string, object?>
            {
                ["mission_date"] = today,
                ["mission_type"] = "weak_topic",
                ["title"] = $"Zayıf konu: {weakRows[0].Text("title")} — kısa çalışma",
                ["target"] = 1,
                ["done"] = 0,
                ["status"] = "open"
            });
        }

        // Görev 3: dünkü yanlışları gözden geçir (question_errors açık kayıt varsa).
        var openErrors = await entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM question_errors WHERE is_mastered = 0;");
        if (Convert.ToInt32(openErrors[0].Number("n")) > 0)
        {
            await entities.InsertAsync("daily_missions", new Dictionary<string, object?>
            {
                ["mission_date"] = today,
                ["mission_type"] = "mistakes",
                ["title"] = "Açık yanlışlarını gözden geçir",
                ["target"] = Math.Min(Convert.ToInt32(openErrors[0].Number("n")), 5),
                ["done"] = 0,
                ["status"] = "open"
            });
        }

        return await LoadTodayAsync();
    }

    public async Task<IReadOnlyList<DailyMissionRow>> LoadTodayAsync()
    {
        var today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var rows = await entities.QueryAsync(
            "SELECT id, mission_date, mission_type, title, target, done, status FROM daily_missions " +
            "WHERE mission_date = $date AND status <> 'skipped' ORDER BY id;",
            ("$date", today));
        return rows.Select(Map).ToList();
    }

    /// <summary>Görev ilerlemesi: hedefe ulaşınca otomatik 'done' olur (pozitif pekiştirme).</summary>
    public async Task<bool> RecordProgressAsync(long missionId, int amount = 1)
    {
        var rows = await entities.QueryAsync(
            "SELECT target, done, status FROM daily_missions WHERE id = $id;", ("$id", missionId));
        if (rows.Count == 0 || rows[0].Text("status") == "done") return false;

        var target = Convert.ToInt32(rows[0].Number("target"));
        var done = Convert.ToInt32(rows[0].Number("done")) + amount;
        var newStatus = done >= target ? "done" : "open";
        await entities.ExecuteAsync(
            "UPDATE daily_missions SET done = $done, status = $status WHERE id = $id;",
            ("$done", Math.Min(done, target)), ("$status", newStatus), ("$id", missionId));
        return newStatus == "done";
    }

    private static DailyMissionRow Map(EntityRow row) => new(
        row.Id,
        row.Text("mission_date") ?? "",
        row.Text("mission_type") ?? "",
        row.Text("title") ?? "",
        Convert.ToInt32(row.Number("target")),
        Convert.ToInt32(row.Number("done")),
        row.Text("status") ?? "open");
}
