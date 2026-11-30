using System.IO;
using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class AchievementTests
{
    private static readonly DateOnly Today = new(2026, 11, 30);

    [Fact]
    public void Streak_CountsFromYesterday_WhenTodayHasNoActivity()
    {
        var days = new[] { Today.AddDays(-1), Today.AddDays(-2), Today.AddDays(-3), Today.AddDays(-10), Today.AddDays(-11) };

        var (current, longest) = AchievementService.ComputeStreaks(days, Today);

        Assert.Equal(3, current);
        Assert.Equal(3, longest);
    }

    [Fact]
    public void Streak_BreaksOnGap_AndKeepsLongestRun()
    {
        var days = new[] { Today, Today.AddDays(-2), Today.AddDays(-20), Today.AddDays(-21), Today.AddDays(-22), Today.AddDays(-23) };

        var (current, longest) = AchievementService.ComputeStreaks(days, Today);

        Assert.Equal(1, current);
        Assert.Equal(4, longest);
        Assert.Equal((0, 0), AchievementService.ComputeStreaks([], Today));
    }

    [Theory]
    [InlineData(0, 1, 0, 100)]
    [InlineData(99, 1, 99, 100)]
    [InlineData(100, 2, 0, 150)]
    [InlineData(249, 2, 149, 150)]
    [InlineData(250, 3, 0, 200)]
    public void Level_UsesGrowingThresholds(int xp, int level, int into, int needed)
    {
        Assert.Equal(new LevelInfo(level, into, needed), AchievementService.ComputeLevel(xp));
    }

    [Fact]
    public void Heatmap_HasTwelveFullWeeks_AndNoFutureMinutes()
    {
        var minutes = new Dictionary<DateOnly, int> { [Today] = 30, [Today.AddDays(1)] = 99 };

        var weeks = AchievementService.BuildWeeks(minutes, Today);

        Assert.Equal(AchievementService.HeatmapWeeks, weeks.Count);
        Assert.All(weeks, week => Assert.Equal(7, week.Days.Count));
        var today = weeks.SelectMany(w => w.Days).Single(d => d.IsToday);
        Assert.Equal(30, today.Minutes);
        Assert.Equal(2, today.Level);
        Assert.All(weeks.SelectMany(w => w.Days).Where(d => d.Date > Today), d => Assert.Equal(0, d.Minutes));
    }

    [Fact]
    public async Task Snapshot_UsesRealSessionsTasksAndAnswers()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var focus = new FocusSessionService(repository);
        var yesterday = Today.AddDays(-1).ToDateTime(new TimeOnly(10, 0));
        await focus.RecordAsync(yesterday, yesterday.AddMinutes(25));
        await focus.RecordAsync(Today.ToDateTime(new TimeOnly(9, 0)), Today.ToDateTime(new TimeOnly(9, 25)));
        await repository.ExecuteAsync("""
            INSERT INTO study_tasks (title, status, completed_at) VALUES ('Biten', 'done', '2026-11-28 12:00:00');
            INSERT INTO study_tasks (title, status) VALUES ('Açık', 'planned');
            """);

        var snapshot = await new AchievementService(repository).GetSnapshotAsync(Today);

        Assert.Equal(3, snapshot.CurrentStreak);
        Assert.Equal(50, snapshot.TotalMinutes);
        Assert.Equal(1, snapshot.CompletedTasks);
        Assert.Equal(2, snapshot.FocusSessions);
        Assert.Equal(50 * AchievementService.XpPerMinute + AchievementService.XpPerCompletedTask, snapshot.Xp);
        Assert.True(snapshot.Badges.Single(b => b.Key == "first-step").IsEarned);
        Assert.True(snapshot.Badges.Single(b => b.Key == "streak-3").IsEarned);
        Assert.False(snapshot.Badges.Single(b => b.Key == "streak-7").IsEarned);
    }

    [Fact]
    public async Task EmptyDatabase_HasNoStreakAndLevelOne()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        var viewModel = new AchievementsViewModel(new EntityRepository(temp.Context));
        await viewModel.LoadAsync();

        Assert.Null(viewModel.ErrorMessage);
        Assert.Equal(0, viewModel.CurrentStreak);
        Assert.Equal(1, viewModel.Level);
        Assert.Equal(0, viewModel.EarnedBadgeCount);
        Assert.Equal(AchievementService.HeatmapWeeks, viewModel.Weeks.Count);
    }

    [Fact]
    public async Task Focus_RecordsOnlyCompletedWorkPhase_ThenSwitchesToBreak()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var focus = new FocusViewModel(repository);

        focus.StartPauseCommand.Execute(null);
        await focus.TickAsync(DateTime.Now.AddMinutes(10));
        Assert.Equal(FocusPhase.Work, focus.Phase);
        Assert.InRange(focus.RemainingSeconds, 14 * 60, 15 * 60 + 1);

        await focus.TickAsync(DateTime.Now.AddMinutes(FocusViewModel.WorkMinutes + 1));

        Assert.False(focus.IsRunning);
        Assert.Equal(FocusPhase.ShortBreak, focus.Phase);
        Assert.Equal(1, focus.CompletedToday);
        Assert.Equal(1, focus.CompletedInCycle);
        var rows = await repository.QueryAsync(
            "SELECT duration_seconds AS s FROM study_sessions WHERE notes = $n", ("$n", FocusSessionService.SessionNote));
        Assert.Equal(FocusViewModel.WorkMinutes * 60, (int)Assert.Single(rows).Number("s"));

        focus.StartPauseCommand.Execute(null);
        await focus.TickAsync(DateTime.Now.AddMinutes(FocusViewModel.ShortBreakMinutes + 1));
        Assert.Equal(FocusPhase.Work, focus.Phase);
        Assert.Single(await repository.QueryAsync("SELECT id FROM study_sessions"));
    }

    [Fact]
    public void Navigation_ExposesAchievementsAndFocus()
    {
        var main = File.ReadAllText(TestPaths.AppFile("ViewModels", "MainViewModel.cs"));
        Assert.Contains("\"achievements\"", main, StringComparison.Ordinal);
        Assert.Contains("\"focus\"", main, StringComparison.Ordinal);
    }
}
