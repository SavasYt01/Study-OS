using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class ReminderTests : IDisposable
{
    private readonly List<TempDatabase> _tempDatabases = [];

    public void Dispose()
    {
        foreach (var temp in _tempDatabases) temp.Dispose();
    }

    private async Task<(EntityRepository Entities, ReminderService Service)> CreateServiceAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        _tempDatabases.Add(temp);
        return (entities, new ReminderService(entities));
    }

    private static Reminder Make(
        string kind = ReminderScheduleKinds.Daily,
        string remindAt = "09:00",
        string? days = null,
        string? startDate = null,
        string? endDate = null,
        string? lastTriggered = null,
        string? snoozedUntil = null,
        bool isActive = true) =>
        new(1, "Tekrar yap", null, kind, days, remindAt, startDate, endDate,
            ReminderPriorities.Normal, isActive, lastTriggered, snoozedUntil);

    // --- Saf zaman kuralları ---

    [Fact]
    public void IsDueNow_RespectsTimeOfDay()
    {
        var now = new DateTime(2026, 12, 7, 9, 30, 0);
        Assert.True(ReminderSchedulePolicy.IsDueNow(Make(remindAt: "09:00"), now));
        Assert.False(ReminderSchedulePolicy.IsDueNow(Make(remindAt: "10:00"), now));
        Assert.False(ReminderSchedulePolicy.IsDueNow(Make(remindAt: "09:00"), new DateTime(2026, 12, 7, 8, 59, 0)));
    }

    [Fact]
    public void IsDueNow_WeekdaysSkipsWeekend()
    {
        var saturday = new DateTime(2026, 12, 12, 10, 0, 0);
        var monday = new DateTime(2026, 12, 7, 10, 0, 0);
        var weekday = Make(kind: ReminderScheduleKinds.Weekdays, remindAt: "09:00");
        Assert.False(ReminderSchedulePolicy.IsDueNow(weekday, saturday));
        Assert.True(ReminderSchedulePolicy.IsDueNow(weekday, monday));
    }

    [Fact]
    public void IsDueNow_SpecificDaysAndDateRange()
    {
        var monday = new DateTime(2026, 12, 7, 10, 0, 0);
        var tuesday = new DateTime(2026, 12, 8, 10, 0, 0);
        var habit = Make(kind: ReminderScheduleKinds.SpecificDays, days: "1,5", remindAt: "09:00");
        Assert.True(ReminderSchedulePolicy.IsDueNow(habit, monday));
        Assert.False(ReminderSchedulePolicy.IsDueNow(habit, tuesday));

        Assert.False(ReminderSchedulePolicy.IsDueNow(
            Make(startDate: "2026-12-10"), monday), "Başlangıç tarihinden önce görünmemeli.");
        Assert.False(ReminderSchedulePolicy.IsDueNow(
            Make(endDate: "2026-12-05"), monday), "Bitiş tarihinden sonra görünmemeli.");
        Assert.False(ReminderSchedulePolicy.IsDueNow(Make(isActive: false), monday),
            "Pasif hatırlatma asla görünmemeli.");
    }

    [Fact]
    public void IsDueNow_SnoozeHidesUntilTime()
    {
        var now = new DateTime(2026, 12, 7, 9, 30, 0);
        Assert.False(ReminderSchedulePolicy.IsDueNow(
            Make(snoozedUntil: "2026-12-07 10:00:00"), now));
        Assert.True(ReminderSchedulePolicy.IsDueNow(
            Make(snoozedUntil: "2026-12-07 09:15:00"), now), "Erteleme süresi dildiyse yeniden görünür.");
    }

    [Fact]
    public void IsDueNow_OnceHidesAfterTrigger_RepeatHidesForSameDay()
    {
        var now = new DateTime(2026, 12, 7, 10, 0, 0);
        Assert.False(ReminderSchedulePolicy.IsDueNow(
            Make(kind: ReminderScheduleKinds.Once, lastTriggered: "2026-12-07 09:05:00"), now));

        var repeating = Make(lastTriggered: "2026-12-07 09:05:00");
        Assert.False(ReminderSchedulePolicy.IsDueNow(repeating, now), "Bugün tetiklendi, tekrar görünmemeli.");

        var yesterdayTriggered = Make(lastTriggered: "2026-12-06 09:05:00");
        Assert.True(ReminderSchedulePolicy.IsDueNow(yesterdayTriggered, now), "Dün tetiklenen bugün tekrar görünür.");
    }

    // --- Servis davranışı ---

    [Fact]
    public async Task AddAsync_ValidatesDraftRules()
    {
        var (_, service) = await CreateServiceAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new ReminderDraft("  ", null, ReminderScheduleKinds.Once, null, "09:00", null, null, ReminderPriorities.Normal)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new ReminderDraft("X", null, ReminderScheduleKinds.Once, null, "9am", null, null, ReminderPriorities.Normal)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new ReminderDraft("X", null, ReminderScheduleKinds.Weekly, null, "09:00", null, null, ReminderPriorities.Normal)));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AddAsync(
            new ReminderDraft("X", null, ReminderScheduleKinds.Daily, null, "09:00", null, null, "acil")));
    }

    [Fact]
    public async Task GetDueNow_SnoozeAndAcknowledge_Flow()
    {
        var (entities, service) = await CreateServiceAsync();
        var onceId = await service.AddAsync(
            new ReminderDraft("Kitap getir", null, ReminderScheduleKinds.Once, null, "09:00",
                "2026-12-07", null, ReminderPriorities.High));
        var dailyId = await service.AddAsync(
            new ReminderDraft("Kelime tekrarı", null, ReminderScheduleKinds.Daily, null, "09:00",
                null, null, ReminderPriorities.Normal));

        var now = new DateTime(2026, 12, 7, 9, 30, 0);
        var due = await service.GetDueNowAsync(now);
        Assert.Equal(2, due.Count);

        // Ertelenen listeden düşer, süre dolunca geri gelir.
        await service.SnoozeAsync(onceId, now, 10);
        var afterSnooze = await service.GetDueNowAsync(now.AddMinutes(5));
        var daily = Assert.Single(afterSnooze);
        Assert.Equal(dailyId, daily.Id);

        var afterSnoozeEnd = await service.GetDueNowAsync(now.AddMinutes(11));
        Assert.Equal(2, afterSnoozeEnd.Count);

        // Erteleme alt sınırı 1 dakikaya sıkışır: 'once' görünmez, tekrarlı 'daily' görünmeye devam eder.
        await service.SnoozeAsync(onceId, now, -5);
        var justAfter = await service.GetDueNowAsync(now.AddSeconds(1));
        var stillDaily = Assert.Single(justAfter);
        Assert.Equal(dailyId, stillDaily.Id);

        // 'once' tamamlandığında pasifleşir; tekrarlı bugün için kapanır.
        await service.SnoozeAsync(onceId, now, 1); // erteleme temizlensin diye kısa erteleme
        await service.AcknowledgeAsync(onceId, ReminderScheduleKinds.Once, now.AddMinutes(2));
        await service.AcknowledgeAsync(dailyId, ReminderScheduleKinds.Daily, now.AddMinutes(2));

        var rows = await entities.QueryAsync("SELECT id, is_active, last_triggered_at FROM reminders ORDER BY id;");
        Assert.Equal(0, Convert.ToInt32(rows[0].Number("is_active")));
        Assert.Equal(1, Convert.ToInt32(rows[1].Number("is_active")));
        Assert.NotNull(rows[1].Text("last_triggered_at"));

        var finalDue = await service.GetDueNowAsync(now.AddMinutes(3));
        Assert.Empty(finalDue);
    }

    [Fact]
    public async Task SetActiveAsync_HidesReminderFromDueList()
    {
        var (_, service) = await CreateServiceAsync();
        var id = await service.AddAsync(
            new ReminderDraft("Su iç", null, ReminderScheduleKinds.Daily, null, "08:00", null, null, ReminderPriorities.Low));
        var now = new DateTime(2026, 12, 7, 9, 0, 0);
        Assert.Single(await service.GetDueNowAsync(now));

        await service.SetActiveAsync(id, false);
        Assert.Empty(await service.GetDueNowAsync(now));
    }
}
