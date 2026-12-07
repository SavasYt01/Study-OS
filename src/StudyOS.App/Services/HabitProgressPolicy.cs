using System.Globalization;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Alışkanlık takvim ve seri hesaplarının saf (DB'siz) kuralları.
/// Esnek seri ilkesi: bugün tamamlanmamış olması seriyi bozmaz; yalnızca
/// geçmişte kaçırılmış zorunlu bir gün seriyi durdurur, hiçbir geçmiş kayıt silinmez.
/// </summary>
public static class HabitProgressPolicy
{
    public static readonly IReadOnlyList<string> WeekDayNames = ["Pzt", "Sal", "Çar", "Per", "Cum", "Cmt", "Paz"];

    public static string IsoDayName(int isoDay) =>
        isoDay is >= 1 and <= 7 ? WeekDayNames[isoDay - 1] : "?";

    public static int IsoDayOfWeek(DateOnly date) => ((int)date.DayOfWeek == 0) ? 7 : (int)date.DayOfWeek;

    public static DateOnly StartOfWeek(DateOnly date) => date.AddDays(-(IsoDayOfWeek(date) - 1));

    public static bool IsDueOn(Habit habit, DateOnly date)
    {
        if (IsActiveOn(habit, date))
        {
            return habit.ScheduleKind switch
            {
                HabitScheduleKinds.Daily => true,
                HabitScheduleKinds.SpecificDays => habit.DaysList.Contains(IsoDayOfWeek(date)),
                HabitScheduleKinds.Weekly => true, // Haftalık hedef hafta içi herhangi bir gün yapılabilir.
                _ => false
            };
        }
        return false;
    }

    public static bool IsActiveOn(Habit habit, DateOnly date)
    {
        if (!habit.IsActive) return false;
        if (habit.StartDate is { } start && date < DateOnly.Parse(start, CultureInfo.InvariantCulture)) return false;
        if (habit.EndDate is { } end && date > DateOnly.Parse(end, CultureInfo.InvariantCulture)) return false;
        return true;
    }

    /// <summary>
    /// Günlük/belirli gün alışkanlıkları için gün serisi. Bugün bekleyip
    /// tamamlanmamışsa seri bugün üzerinden değil dünden devam eder;
    /// kaçırılan geçmiş bir zorunlu gün seriyi durdurur ama geçmişi sıfırlamaz.
    /// Haftalık alışkanlıkta seri hafta bazında sayılır.
    /// </summary>
    public static int CurrentStreak(Habit habit, IReadOnlySet<DateOnly> completions, DateOnly today)
    {
        if (habit.ScheduleKind == HabitScheduleKinds.Weekly)
        {
            var currentWeek = StartOfWeek(today);
            var streak = 0;
            // Bu hafta henüz bitmediği için tamamlanmamış bu hafta seriyi bozmaz.
            if (!WeekHasCompletion(habit, completions, currentWeek, today)) currentWeek = currentWeek.AddDays(-7);
            while (WeekHasCompletion(habit, completions, currentWeek, today))
            {
                streak++;
                currentWeek = currentWeek.AddDays(-7);
            }
            return streak;
        }

        var day = today;
        // Bugün zorunlu ama henüz yapılmadıysa dünden başla; bugün bitmedi, ceza yok.
        if (IsDueOn(habit, day) && !completions.Contains(day)) day = day.AddDays(-1);
        if (!IsDueOn(habit, day) && !completions.Contains(day))
        {
            // Bugün planlı değilse en son zorunlu güne geri sar.
            while (day > DateOnly.MinValue && !IsDueOn(habit, day)) day = day.AddDays(-1);
        }

        var streakDays = 0;
        while (true)
        {
            if (IsDueOn(habit, day))
            {
                if (!completions.Contains(day)) break;
                streakDays++;
            }
            day = day.AddDays(-1);
            if (streakDays > 3650) break; // koruma: makul üst sınır
        }
        return streakDays;
    }

    /// <summary>En uzun geçmiş seri; bugünün durumu bu sayıyı asla düşürmez.</summary>
    public static int BestStreak(Habit habit, IReadOnlySet<DateOnly> completions, DateOnly today)
    {
        if (completions.Count == 0) return 0;
        var earliest = completions.Min();
        var latest = completions.Max();
        if (habit.ScheduleKind == HabitScheduleKinds.Weekly)
        {
            var best = 0;
            var run = 0;
            var week = StartOfWeek(earliest);
            while (week <= StartOfWeek(today))
            {
                if (WeekHasCompletion(habit, completions, week, today))
                {
                    run++;
                    best = Math.Max(best, run);
                }
                else if (week < StartOfWeek(today))
                {
                    run = 0;
                }
                week = week.AddDays(7);
            }
            return best;
        }

        var bestDays = 0;
        var runDays = 0;
        for (var day = earliest; day <= today; day = day.AddDays(1))
        {
            if (!IsDueOn(habit, day)) continue;
            if (completions.Contains(day))
            {
                runDays++;
                bestDays = Math.Max(bestDays, runDays);
            }
            else if (day < today)
            {
                runDays = 0;
            }
        }
        return bestDays;
    }

    public static (int Due, int Completed) CountLast30(Habit habit, IReadOnlySet<DateOnly> completions, DateOnly today)
    {
        var due = 0;
        var completed = 0;
        if (habit.ScheduleKind == HabitScheduleKinds.Weekly)
        {
            for (var week = StartOfWeek(today).AddDays(-28); week <= today; week = week.AddDays(7))
            {
                if (week.AddDays(6) < DateOnly.Parse(habit.StartDate ?? "0001-01-01", CultureInfo.InvariantCulture)) continue;
                due++;
                if (WeekHasCompletion(habit, completions, week, today)) completed++;
            }
            return (due, completed);
        }

        for (var day = today.AddDays(-29); day <= today; day = day.AddDays(1))
        {
            if (!IsDueOn(habit, day)) continue;
            due++;
            if (completions.Contains(day)) completed++;
        }
        return (due, completed);
    }

    public static bool WeekHasCompletion(Habit habit, IReadOnlySet<DateOnly> completions, DateOnly weekStart, DateOnly today)
    {
        for (var day = weekStart; day <= weekStart.AddDays(6) && day <= today; day = day.AddDays(1))
        {
            if (completions.Contains(day)) return true;
        }
        return false;
    }

    public static IReadOnlyList<HabitDayCell> BuildWeek(Habit habit, IReadOnlySet<DateOnly> completions, DateOnly weekStart, DateOnly today)
    {
        var cells = new List<HabitDayCell>();
        for (var day = weekStart; day <= weekStart.AddDays(6); day = day.AddDays(1))
        {
            cells.Add(new HabitDayCell(
                day,
                IsDueOn(habit, day),
                completions.Contains(day),
                day == today,
                day > today));
        }
        return cells;
    }
}

/// <summary>Hatırlatma tekrar günlerinin saf kuralları.</summary>
public static class ReminderSchedulePolicy
{
    public static bool IsDueOn(Reminder reminder, DateOnly date)
    {
        if (!reminder.IsActive) return false;
        if (reminder.StartDate is { } start && date < DateOnly.Parse(start, CultureInfo.InvariantCulture)) return false;
        if (reminder.EndDate is { } end && date > DateOnly.Parse(end, CultureInfo.InvariantCulture)) return false;

        return reminder.ScheduleKind switch
        {
            ReminderScheduleKinds.Once => true, // Tarih kısıtı start/end ile yönetilir.
            ReminderScheduleKinds.Daily => true,
            ReminderScheduleKinds.Weekdays => HabitProgressPolicy.IsoDayOfWeek(date) <= 5,
            ReminderScheduleKinds.Weekly => reminder.DaysList.Contains(HabitProgressPolicy.IsoDayOfWeek(date)),
            ReminderScheduleKinds.SpecificDays => reminder.DaysList.Contains(HabitProgressPolicy.IsoDayOfWeek(date)),
            _ => false
        };
    }

    /// <summary>
    /// Hatırlatmanın şu anda görünür olması gerekiyor mu? 'once' tetiklenince
    /// pasifleşir; tekrarlılar gün içinde bir kez tetiklenir, erteleme süresi
    /// dolmadan yeniden görünmez.
    /// </summary>
    public static bool IsDueNow(Reminder reminder, DateTime now)
    {
        if (!IsDueOn(reminder, DateOnly.FromDateTime(now))) return false;
        if (!TimeSpan.TryParseExact(reminder.RemindAt, @"hh\:mm", CultureInfo.InvariantCulture, out var remindAt)) return false;
        if (now.TimeOfDay < remindAt) return false;

        if (reminder.SnoozedUntil is { } snoozed
            && DateTime.TryParse(snoozed, CultureInfo.InvariantCulture, DateTimeStyles.None, out var snoozedAt)
            && now < snoozedAt)
        {
            return false;
        }

        if (reminder.ScheduleKind == ReminderScheduleKinds.Once)
        {
            return reminder.LastTriggeredAt is null;
        }

        // Tekrarlı hatırlatma: bugün zaten tetiklendiyse (erteleme yoksa) gizle.
        if (reminder.SnoozedUntil is null
            && reminder.LastTriggeredAt is { } triggered
            && DateTime.TryParse(triggered, CultureInfo.InvariantCulture, DateTimeStyles.None, out var triggeredAt)
            && triggeredAt.Date == now.Date)
        {
            return false;
        }
        return true;
    }
}
