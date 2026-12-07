using System.Globalization;
using StudyOS.App.Services;

namespace StudyOS.App.Models;

public static class HabitScheduleKinds
{
    public const string Daily = "daily";
    public const string Weekly = "weekly";
    public const string SpecificDays = "specific_days";

    public static readonly IReadOnlyList<string> All = [Daily, Weekly, SpecificDays];

    public static string Label(string kind) => kind switch
    {
        Daily => "Her gün",
        Weekly => "Haftada bir",
        SpecificDays => "Belirli günler",
        _ => kind
    };
}

public static class ReminderScheduleKinds
{
    public const string Once = "once";
    public const string Daily = "daily";
    public const string Weekdays = "weekdays";
    public const string Weekly = "weekly";
    public const string SpecificDays = "specific_days";

    public static readonly IReadOnlyList<string> All = [Once, Daily, Weekdays, Weekly, SpecificDays];

    public static string Label(string kind) => kind switch
    {
        Once => "Tek seferlik",
        Daily => "Her gün",
        Weekdays => "Hafta içi",
        Weekly => "Haftalık",
        SpecificDays => "Belirli günler",
        _ => kind
    };
}

public static class ReminderPriorities
{
    public const string Low = "low";
    public const string Normal = "normal";
    public const string High = "high";

    public static readonly IReadOnlyList<string> All = [Low, Normal, High];

    public static string Label(string priority) => priority switch
    {
        Low => "Düşük",
        Normal => "Normal",
        High => "Yüksek",
        _ => priority
    };
}

public sealed record Habit(
    long Id,
    string Title,
    string? Description,
    string ScheduleKind,
    string? DaysOfWeek,
    string? StartDate,
    string? EndDate,
    string? ReminderTime,
    bool IsActive)
{
    public string ScheduleLabel => HabitScheduleKinds.Label(ScheduleKind);

    /// <summary>ISO hafta günü listesi (1 = Pazartesi … 7 = Pazar).</summary>
    public IReadOnlyList<int> DaysList => DayListParser.Parse(DaysOfWeek);

    public string DaysLabel => ScheduleKind == HabitScheduleKinds.Daily
        ? string.Empty
        : string.Join(", ", DaysList.Select(HabitProgressPolicy.IsoDayName));
}

public sealed record HabitStats(
    int CurrentStreak,
    int BestStreak,
    int DueLast30Days,
    int CompletedLast30Days,
    bool IsDueToday,
    bool IsCompletedToday)
{
    public int CompletionRatePercent => DueLast30Days == 0
        ? 0
        : (int)Math.Round(100d * CompletedLast30Days / DueLast30Days);

    public string StreakLabel => CurrentStreak <= 0
        ? "Seri yok"
        : CurrentStreak == 1
            ? "1 gün"
            : $"{CurrentStreak} gün";

    public string Summary =>
        $"Seri: {StreakLabel} · En uzun: {BestStreak} gün · Son 30 gün: %{CompletionRatePercent}";
}

public sealed record HabitDayCell(
    DateOnly Date,
    bool IsDue,
    bool IsCompleted,
    bool IsToday,
    bool IsFuture)
{
    public string DayLabel => HabitProgressPolicy.IsoDayName(((int)Date.DayOfWeek == 0) ? 7 : (int)Date.DayOfWeek);
    public string StateLabel => IsCompleted ? "Tamamlandı" : IsFuture ? "—" : IsDue ? "Eksik" : "Gün değil";
}

public sealed record HabitWithStats(
    Habit Habit,
    HabitStats Stats,
    IReadOnlyList<HabitDayCell> Week)
{
    public bool CanCompleteToday => Stats.IsDueToday && !Stats.IsCompletedToday;
    public string TodayStateLabel => Stats.IsCompletedToday
        ? "Bugün tamamlandı ✓"
        : Stats.IsDueToday
            ? "Bugün bekliyor"
            : "Bugün planlı değil";
}

public sealed record Reminder(
    long Id,
    string Title,
    string? Description,
    string ScheduleKind,
    string? DaysOfWeek,
    string RemindAt,
    string? StartDate,
    string? EndDate,
    string Priority,
    bool IsActive,
    string? LastTriggeredAt,
    string? SnoozedUntil)
{
    public string ScheduleLabel => ReminderScheduleKinds.Label(ScheduleKind);
    public string PriorityLabel => ReminderPriorities.Label(Priority);

    public IReadOnlyList<int> DaysList => DayListParser.Parse(DaysOfWeek);

    public string DaysLabel => ScheduleKind is ReminderScheduleKinds.Daily or ReminderScheduleKinds.Weekdays
        ? string.Empty
        : string.Join(", ", DaysList.Select(HabitProgressPolicy.IsoDayName));
}

internal static class DayListParser
{
    public static IReadOnlyList<int> Parse(string? daysOfWeek)
    {
        if (string.IsNullOrWhiteSpace(daysOfWeek)) return [];
        var result = new List<int>();
        foreach (var token in daysOfWeek.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            if (int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var day)
                && day is >= 1 and <= 7)
            {
                result.Add(day);
            }
        }
        return result.Distinct().OrderBy(d => d).ToList();
    }
}
