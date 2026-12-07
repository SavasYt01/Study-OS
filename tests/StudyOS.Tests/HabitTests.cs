using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class HabitTests : IDisposable
{
    private readonly List<TempDatabase> _tempDatabases = [];
    private readonly string _root = Path.Combine(
        Path.GetTempPath(), "StudyOS_HabitTests_" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        foreach (var temp in _tempDatabases) temp.Dispose();
    }

    private async Task<(EntityRepository Entities, HabitService Service)> CreateServiceAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        _tempDatabases.Add(temp);
        return (entities, new HabitService(entities));
    }

    private static Habit DailyHabit(string? start = null, string? end = null) =>
        new(1, "Matematik çalış", null, HabitScheduleKinds.Daily, null, start, end, null, true);

    private static Habit DaysHabit(params int[] days) =>
        new(2, "Sözcük çalış", null, HabitScheduleKinds.SpecificDays, string.Join(",", days), null, null, null, true);

    private static Habit WeeklyHabit() =>
        new(3, "Haftalık deneme", null, HabitScheduleKinds.Weekly, null, null, null, null, true);

    private static IReadOnlySet<DateOnly> Set(params DateOnly[] dates) => new HashSet<DateOnly>(dates);

    // --- Takvim kuralları ---

    [Fact]
    public void IsDueOn_RespectsKindDaysAndDateRange()
    {
        var monday = new DateOnly(2026, 12, 7);   // Pazartesi
        var sunday = new DateOnly(2026, 12, 13);  // Pazar

        Assert.True(HabitProgressPolicy.IsDueOn(DailyHabit(), monday));
        Assert.True(HabitProgressPolicy.IsDueOn(DaysHabit(1, 3, 5), monday));
        Assert.False(HabitProgressPolicy.IsDueOn(DaysHabit(1, 3, 5), sunday));
        Assert.True(HabitProgressPolicy.IsDueOn(WeeklyHabit(), monday));

        // Tarih aralığı dışında zorunlu gün yok.
        Assert.False(HabitProgressPolicy.IsDueOn(DailyHabit(start: "2026-12-10"), monday));
        Assert.False(HabitProgressPolicy.IsDueOn(DailyHabit(end: "2026-12-05"), monday));

        // Arşivlenen alışkanlık hiçbir gün zorunlu değil.
        Assert.False(HabitProgressPolicy.IsDueOn(DailyHabit() with { IsActive = false }, monday));
    }

    // --- Esnek seri: bugün eksik seriyi bozmaz; geçmiş kaçak sadece seriyi durdurur ---

    [Fact]
    public void CurrentStreak_TodayIncomplete_DoesNotBreakStreak()
    {
        var today = new DateOnly(2026, 12, 7);
        // Dün ve önceki gün tamamlandı; bugün henüz yapılmadı.
        var completions = Set(today.AddDays(-1), today.AddDays(-2));
        Assert.Equal(2, HabitProgressPolicy.CurrentStreak(DailyHabit(), completions, today));
    }

    [Fact]
    public void CurrentStreak_MissedDueDay_StopsButDoesNotEraseHistory()
    {
        var today = new DateOnly(2026, 12, 7); // Pazartesi
        // Cuma–Cumartesi tamamlandı, Pazar kaçtı, bugün tamamlandı.
        var completions = Set(
            new DateOnly(2026, 12, 4),
            new DateOnly(2026, 12, 5),
            new DateOnly(2026, 12, 7));
        Assert.Equal(1, HabitProgressPolicy.CurrentStreak(DailyHabit(), completions, today));
        Assert.Equal(2, HabitProgressPolicy.BestStreak(DailyHabit(), completions, today));
    }

    [Fact]
    public void CurrentStreak_TodayNotScheduled_CountsFromLastDueDay()
    {
        // Bugün Cumartesi, alışkanlık yalnızca hafta içi; Cuma'ya kadar tamamlandı.
        var saturday = new DateOnly(2026, 12, 12);
        var completions = Set(
            new DateOnly(2026, 12, 8),
            new DateOnly(2026, 12, 9),
            new DateOnly(2026, 12, 10),
            new DateOnly(2026, 12, 11));
        var habit = DaysHabit(1, 2, 3, 4, 5);
        Assert.Equal(4, HabitProgressPolicy.CurrentStreak(habit, completions, saturday));
    }

    [Fact]
    public void CurrentStreak_Weekly_CountsConsecutiveWeeksWithForgiveness()
    {
        var today = new DateOnly(2026, 12, 9); // Çarşamba, hafta henüz bitmedi.
        // İki hafta önce ve geçen hafta tamamlandı; bu hafta henüz yok → seri 2.
        var completions = Set(
            new DateOnly(2026, 11, 25),
            new DateOnly(2026, 12, 1));
        Assert.Equal(2, HabitProgressPolicy.CurrentStreak(WeeklyHabit(), completions, today));

        // Bu hafta yapıldı → seri 3.
        completions = Set(new DateOnly(2026, 11, 25), new DateOnly(2026, 12, 1), today);
        Assert.Equal(3, HabitProgressPolicy.CurrentStreak(WeeklyHabit(), completions, today));
    }

    [Fact]
    public void BestStreak_NeverDecreasesWithTodayState()
    {
        var today = new DateOnly(2026, 12, 7);
        var completions = Set(
            new DateOnly(2026, 11, 30),
            new DateOnly(2026, 12, 1),
            new DateOnly(2026, 12, 2),
            new DateOnly(2026, 12, 3));
        Assert.Equal(4, HabitProgressPolicy.BestStreak(DailyHabit(), completions, today));
    }

    [Fact]
    public void CountLast30_ComputesRateForDailyHabit()
    {
        var today = new DateOnly(2026, 12, 7);
        var completions = new HashSet<DateOnly>();
        for (var day = today.AddDays(-29); day <= today; day = day.AddDays(1))
        {
            if (day.Day % 2 == 0) completions.Add(day); // ~15 gün
        }
        var (due, completed) = HabitProgressPolicy.CountLast30(DailyHabit(), completions, today);
        Assert.Equal(30, due);
        Assert.Equal(completed, completions.Count);
        var stats = HabitService.ComputeStats(DailyHabit(), completions, today);
        Assert.Equal((int)Math.Round(100d * completions.Count / 30), stats.CompletionRatePercent);
    }

    [Fact]
    public void BuildWeek_MarksDueCompletedAndFutureDays()
    {
        var monday = new DateOnly(2026, 12, 7);
        var tuesday = new DateOnly(2026, 12, 8);
        var habit = DaysHabit(1, 3);
        var week = HabitProgressPolicy.BuildWeek(habit, Set(monday), monday, tuesday);
        Assert.Equal(7, week.Count);
        Assert.True(week[0].IsDue && week[0].IsCompleted);
        Assert.True(week[1].IsToday);
        Assert.True(week[2].IsDue);
        Assert.False(week[2].IsCompleted);
        Assert.True(week[^1].IsFuture);
    }

    // --- Servis davranışı ---

    [Fact]
    public async Task AddAsync_ValidatesDraftRules()
    {
        var (_, service) = await CreateServiceAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new HabitDraft("  ", null, HabitScheduleKinds.Daily, null, null, null, null)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new HabitDraft("X", null, "aylık", null, null, null, null)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new HabitDraft("X", null, HabitScheduleKinds.SpecificDays, "", null, null, null)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new HabitDraft("X", null, HabitScheduleKinds.Daily, null, "2026-12-10", "2026-12-01", null)));
    }

    [Fact]
    public async Task ToggleCompletion_PreventsDuplicateAndSupportsUndo()
    {
        var (entities, service) = await CreateServiceAsync();
        var id = await service.AddAsync(
            new HabitDraft("Soru çöz", null, HabitScheduleKinds.Daily, null, null, null, null));
        var today = DateOnly.FromDateTime(DateTime.Now);

        Assert.True(await service.ToggleCompletionAsync(id, today));
        Assert.False(await service.ToggleCompletionAsync(id, today)); // geri alma
        Assert.True(await service.ToggleCompletionAsync(id, today)); // yeniden işaretleme

        var rows = await entities.QueryAsync("SELECT COUNT(*) AS n FROM habit_completions WHERE habit_id = $id;",
            ("$id", id));
        Assert.Equal(1, Convert.ToInt32(rows[0].Number("n")));
    }

    [Fact]
    public async Task LinkTaskCompletion_IsIdempotentForSameDay()
    {
        var (entities, service) = await CreateServiceAsync();
        var habitId = await service.AddAsync(
            new HabitDraft("Planlı görev", null, HabitScheduleKinds.Daily, null, null, null, null));
        var taskId = await entities.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Deneme çöz",
            ["planned_start"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            ["status"] = "done",
            ["completed_at"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });
        var today = DateOnly.FromDateTime(DateTime.Now);

        await service.LinkTaskCompletionAsync(habitId, today, taskId);
        await service.LinkTaskCompletionAsync(habitId, today, taskId); // çift kayıt engeli

        var rows = await entities.QueryAsync(
            "SELECT COUNT(*) AS n, MAX(study_task_id) AS task FROM habit_completions WHERE habit_id = $id;",
            ("$id", habitId));
        Assert.Equal(1, Convert.ToInt32(rows[0].Number("n")));
        Assert.Equal(taskId, Convert.ToInt64(rows[0].Number("task")));
    }

    [Fact]
    public async Task LoadWithStatsAsync_ReflectsCompletionsAndArchive()
    {
        var (_, service) = await CreateServiceAsync();
        var activeId = await service.AddAsync(
            new HabitDraft("Kelime tekrarı", null, HabitScheduleKinds.Daily, null, null, null, null));
        var archivedId = await service.AddAsync(
            new HabitDraft("Eski rutin", null, HabitScheduleKinds.Daily, null, null, null, null));
        await service.SetActiveAsync(archivedId, false);

        var today = DateOnly.FromDateTime(DateTime.Now);
        await service.ToggleCompletionAsync(activeId, today);

        var stats = await service.LoadWithStatsAsync(today);
        var item = Assert.Single(stats);
        Assert.Equal(activeId, item.Habit.Id);
        Assert.True(item.Stats.IsDueToday);
        Assert.True(item.Stats.IsCompletedToday);
        Assert.Equal(1, item.Stats.CurrentStreak);
        Assert.Equal(7, item.Week.Count);
    }
}
