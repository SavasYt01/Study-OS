using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

public sealed record Badge(string Key, string Title, string Description, string Icon, int Current, int Target)
{
    public bool IsEarned => Current >= Target;
    public double ProgressPercent => Target <= 0 ? 0 : Math.Min(100d, Current * 100d / Target);
    public string ProgressLabel => IsEarned ? "Kazanıldı" : $"{Math.Min(Current, Target)} / {Target}";
}

public sealed record DayActivity(DateOnly Date, int Minutes, bool IsToday)
{
    /// <summary>0 = boş, 1–4 = artan yoğunluk (ısı haritası tonu).</summary>
    public int Level => Minutes switch
    {
        <= 0 => 0,
        < 25 => 1,
        < 60 => 2,
        < 120 => 3,
        _ => 4
    };

    public string Tooltip => $"{Date.ToString("d MMMM yyyy", CultureInfo.GetCultureInfo("tr-TR"))}: {Minutes} dk";
}

public sealed record ActivityWeek(IReadOnlyList<DayActivity> Days);

public sealed record LevelInfo(int Level, int XpIntoLevel, int XpForNextLevel)
{
    public double Percent => XpForNextLevel <= 0 ? 0 : XpIntoLevel * 100d / XpForNextLevel;
}

public sealed record AchievementSnapshot(
    int CurrentStreak,
    int LongestStreak,
    int TotalMinutes,
    int CompletedTasks,
    int LearnedTopics,
    int CorrectAnswers,
    int FocusSessions,
    int Xp,
    LevelInfo Level,
    IReadOnlyList<ActivityWeek> Weeks,
    IReadOnlyList<Badge> Badges);

/// <summary>
/// Seri, XP, seviye ve rozetleri ek tablo kullanmadan mevcut kayıtlardan hesaplar:
/// study_sessions (süre), study_tasks (tamamlanan), topic_progress (öğrenilen)
/// ve question_attempts (doğru cevap).
/// </summary>
public sealed class AchievementService(EntityRepository repository)
{
    public const int XpPerMinute = 1;
    public const int XpPerCompletedTask = 20;
    public const int XpPerLearnedTopic = 50;
    public const int XpPerCorrectAnswer = 2;
    // Faz 6: öğrenme kanıtı XP — mastery_evidence'daki gerçek doğru/hatırlama olayları.
    public const int XpPerLearningEvidence = 3;
    public const int HeatmapWeeks = 12;

    public async Task<AchievementSnapshot> GetSnapshotAsync(DateOnly? today = null)
    {
        var day = today ?? DateOnly.FromDateTime(DateTime.Now);

        var minutesByDay = new Dictionary<DateOnly, int>();
        var totalSeconds = 0d;
        var hasSession = false;
        foreach (var row in await repository.QueryAsync("""
            SELECT date(started_at) AS d, SUM(duration_seconds) AS s
            FROM study_sessions
            WHERE ended_at IS NOT NULL AND duration_seconds > 0
            GROUP BY date(started_at);
            """))
        {
            if (TryParseDate(row.Text("d"), out var date))
            {
                var seconds = row.Number("s");
                // Isı haritası tam dakikayı gösterir; toplam süre ise kesirli
                // saniyeleri kaybetmemek için ham saniyelerden hesaplanır.
                minutesByDay[date] = (int)(seconds / 60d);
                totalSeconds += seconds;
                hasSession = true;
            }
        }

        // 1–59 saniyelik oturumlar da aktif gün ve "İlk adım" rozeti sayılır;
        // bu yüzden gün kümesi tam dakikadan değil pozitif süreli satırlardan gelir.
        var activeDays = new HashSet<DateOnly>(minutesByDay.Keys);
        foreach (var row in await repository.QueryAsync("""
            SELECT DISTINCT date(completed_at, 'localtime') AS d FROM study_tasks
            WHERE status = 'done' AND completed_at IS NOT NULL;
            """))
        {
            if (TryParseDate(row.Text("d"), out var date)) activeDays.Add(date);
        }

        var totalMinutes = (int)(totalSeconds / 60d);
        var completedTasks = await CountAsync("SELECT COUNT(*) AS n FROM study_tasks WHERE status = 'done'");
        var learnedTopics = await CountAsync("""
            SELECT COUNT(*) AS n FROM topic_progress p
            JOIN content_topics c ON c.stable_key = p.topic_key
            WHERE p.status = 'learned';
            """);
        var correctAnswers = await CountAsync("SELECT COUNT(*) AS n FROM question_attempts WHERE is_correct = 1");
        var focusSessions = await CountAsync(
            "SELECT COUNT(*) AS n FROM study_sessions WHERE ended_at IS NOT NULL AND notes = $notes",
            ("$notes", FocusSessionService.SessionNote));
        // Faz 6: gerçek öğrenme kanıtı (mastery_evidence) — ekran açma XP vermez.
        var learningEvidence = await CountAsync(
            "SELECT COUNT(*) AS n FROM mastery_evidence WHERE event_type IN ('correct','recall')");

        var (current, longest) = ComputeStreaks(activeDays, day);
        var xp = ComputeXp(totalMinutes, completedTasks, learnedTopics, correctAnswers, learningEvidence);

        return new AchievementSnapshot(
            current, longest, totalMinutes, completedTasks, learnedTopics, correctAnswers, focusSessions,
            xp, ComputeLevel(xp), BuildWeeks(minutesByDay, day),
            BuildBadges(longest, totalMinutes, completedTasks, learnedTopics, correctAnswers, focusSessions, hasSession));
    }

    public static int ComputeXp(int minutes, int completedTasks, int learnedTopics, int correctAnswers,
        int learningEvidence = 0) =>
        Math.Max(0, minutes) * XpPerMinute +
        Math.Max(0, completedTasks) * XpPerCompletedTask +
        Math.Max(0, learnedTopics) * XpPerLearnedTopic +
        Math.Max(0, correctAnswers) * XpPerCorrectAnswer +
        Math.Max(0, learningEvidence) * XpPerLearningEvidence;

    /// <summary>Seviye L'den L+1'e geçmek için 100 + 50·(L−1) XP gerekir.</summary>
    public static LevelInfo ComputeLevel(int xp)
    {
        var level = 1;
        var remaining = Math.Max(0, xp);
        var needed = 100;
        while (remaining >= needed)
        {
            remaining -= needed;
            level++;
            needed = 100 + 50 * (level - 1);
        }

        return new LevelInfo(level, remaining, needed);
    }

    /// <summary>
    /// Bugün henüz çalışılmadıysa seri dünden itibaren sayılır; böylece gün
    /// bitmeden seri sıfırlanmış görünmez.
    /// </summary>
    public static (int Current, int Longest) ComputeStreaks(IEnumerable<DateOnly> activeDays, DateOnly today)
    {
        var days = new HashSet<DateOnly>(activeDays);
        var cursor = days.Contains(today) ? today : today.AddDays(-1);
        var current = 0;
        while (days.Contains(cursor))
        {
            current++;
            cursor = cursor.AddDays(-1);
        }

        var longest = 0;
        var run = 0;
        DateOnly? previous = null;
        foreach (var date in days.Order())
        {
            run = previous is { } p && p.AddDays(1) == date ? run + 1 : 1;
            longest = Math.Max(longest, run);
            previous = date;
        }

        return (current, Math.Max(longest, current));
    }

    public static IReadOnlyList<ActivityWeek> BuildWeeks(IReadOnlyDictionary<DateOnly, int> minutesByDay, DateOnly today)
    {
        var start = PlannerService.StartOfWeek(today).AddDays(-7 * (HeatmapWeeks - 1));
        var weeks = new List<ActivityWeek>(HeatmapWeeks);
        for (var w = 0; w < HeatmapWeeks; w++)
        {
            var days = new List<DayActivity>(7);
            for (var d = 0; d < 7; d++)
            {
                var date = start.AddDays(w * 7 + d);
                var minutes = date > today ? 0 : minutesByDay.GetValueOrDefault(date);
                days.Add(new DayActivity(date, minutes, date == today));
            }

            weeks.Add(new ActivityWeek(days));
        }

        return weeks;
    }

    public static IReadOnlyList<Badge> BuildBadges(
        int longestStreak, int totalMinutes, int completedTasks, int learnedTopics, int correctAnswers, int focusSessions,
        bool hasSession) =>
    [
        new("first-step", "İlk adım", "İlk çalışma oturumunu tamamla.", "\uE768", hasSession ? 1 : 0, 1),
        new("streak-3", "Isınma turu", "3 gün üst üste çalış.", "\uE945", longestStreak, 3),
        new("streak-7", "Haftalık seri", "7 gün üst üste çalış.", "\uE945", longestStreak, 7),
        new("streak-30", "Demir irade", "30 gün üst üste çalış.", "\uE945", longestStreak, 30),
        new("focus-10", "Odak ustası", "10 Pomodoro tamamla.", "\uE916", focusSessions, 10),
        new("hours-10", "10 saat", "Toplam 10 saat çalış.", "\uE823", totalMinutes, 600),
        new("hours-50", "50 saat", "Toplam 50 saat çalış.", "\uE823", totalMinutes, 3000),
        new("tasks-25", "Görev avcısı", "25 görevi tamamla.", "\uE73E", completedTasks, 25),
        new("topics-10", "Konu ustası", "10 konuyu öğrenildi olarak işaretle.", "\uE82D", learnedTopics, 10),
        new("correct-100", "Soru çözücü", "100 soruyu doğru cevapla.", "\uE897", correctAnswers, 100)
    ];

    private async Task<int> CountAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await repository.QueryAsync(sql, parameters);
        return rows.Count == 0 ? 0 : (int)rows[0].Number("n");
    }

    private static bool TryParseDate(string? text, out DateOnly date) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
