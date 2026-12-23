using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class ExamAnalyticsTests : IDisposable
{
    private readonly List<TempDatabase> _tempDatabases = [];

    public void Dispose()
    {
        foreach (var temp in _tempDatabases) temp.Dispose();
    }

    private async Task<EntityRepository> CreateRepositoryAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        _tempDatabases.Add(temp);
        return entities;
    }

    [Fact]
    public async Task AddExamAsync_ComputesNetFromSubjectBreakdown_AndPersistsBothTables()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);

        var examId = await service.AddExamAsync(
            "TYT Deneme 1", "tyt", new DateOnly(2026, 1, 10), 0, 0, 0,
            [
                new ExamSubjectInput("Matematik", 20, 5, 5),
                new ExamSubjectInput("Türkçe", 25, 3, 2),
            ]);

        var exams = await service.GetExamListAsync();
        var exam = Assert.Single(exams);
        Assert.Equal(examId, exam.Id);
        Assert.Equal(20 - 5 / 4.0 + 25 - 3 / 4.0, exam.Net, 2);

        var breakdown = await service.GetSubjectBreakdownAsync(examId);
        Assert.Equal(2, breakdown.Count);
        Assert.Contains(breakdown, s => s.SubjectName == "Matematik" && Math.Abs(s.Net - 18.75) < 0.01);
    }

    [Fact]
    public async Task AddExamAsync_WithoutBreakdown_UsesTotalCounts()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);

        await service.AddExamAsync("Deneme", "ayt", new DateOnly(2026, 2, 1), 30, 8, 2, null);

        var exam = Assert.Single(await service.GetExamListAsync());
        Assert.Equal(30 - 8 / 4.0, exam.Net, 2);
        Assert.Empty(await service.GetSubjectBreakdownAsync(exam.Id));
    }

    [Fact]
    public async Task GetSubjectTrendsAsync_FlagsDecliningSubjects()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);

        // Sıralama exam_date ASC okunduğu için ikinci kayıt "son" denemedir.
        await service.AddExamAsync("Deneme 1", "tyt", new DateOnly(2026, 1, 1), 0, 0, 0,
            [new ExamSubjectInput("Matematik", 30, 0, 0), new ExamSubjectInput("Fizik", 10, 0, 0)]);
        await service.AddExamAsync("Deneme 2", "tyt", new DateOnly(2026, 2, 1), 0, 0, 0,
            [new ExamSubjectInput("Matematik", 20, 0, 0), new ExamSubjectInput("Fizik", 15, 0, 0)]);

        var trends = await service.GetSubjectTrendsAsync();
        Assert.Equal(2, trends.Count);
        var math = trends.Single(t => t.SubjectName == "Matematik");
        var physics = trends.Single(t => t.SubjectName == "Fizik");
        Assert.True(math.IsDeclining);
        Assert.Equal(-10, math.Change!.Value, 2);
        Assert.False(physics.IsDeclining);
        Assert.Equal(5, physics.Change!.Value, 2);
    }

    [Fact]
    public async Task GetSubjectTrendsAsync_ReturnsEmptyWithoutExams()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);
        Assert.Empty(await service.GetSubjectTrendsAsync());
    }

    [Fact]
    public async Task GetNetTrendAsync_UsesLatestExams_InChronologicalOrder()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);
        await service.AddExamAsync("Eski", "tyt", new DateOnly(2026, 1, 1), 10, 0, 0, null);
        await service.AddExamAsync("Orta", "tyt", new DateOnly(2026, 2, 1), 20, 0, 0, null);
        await service.AddExamAsync("Yeni", "tyt", new DateOnly(2026, 3, 1), 30, 0, 0, null);

        var trend = await service.GetNetTrendAsync(2);

        Assert.Equal(new[] { "Orta", "Yeni" }, trend.Select(point => point.ExamName).ToArray());
        Assert.Equal(new[] { "2026-02-01", "2026-03-01" }, trend.Select(point => point.ExamDate).ToArray());
    }

    [Fact]
    public async Task TargetCrud_PersistsCountdownFieldsAndDeletes()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);

        var futureDate = DateOnly.FromDateTime(DateTime.Today).AddDays(90);
        await service.SaveTargetAsync("TYT", 2026, futureDate, 80, "Bilgisayar Müh.", "ODTÜ", null);
        var target = Assert.Single(await service.GetTargetsAsync());
        Assert.Equal("TYT", target.TypeLabel);
        Assert.Equal(2026, target.ExamYear);
        Assert.Equal(futureDate, target.TargetDate);
        Assert.Equal(80, target.TargetNet!.Value, 2);
        Assert.NotNull(target.DaysRemaining);
        Assert.EndsWith("gün kaldı", target.CountdownLabel);
        Assert.Equal("Bilgisayar Müh.", target.TargetDepartment);

        await service.UpdateTargetAsync(target.Id, "AYT", null, null, null, null, null, "not");
        var updated = Assert.Single(await service.GetTargetsAsync());
        Assert.Equal("AYT", updated.TypeLabel);
        Assert.Null(updated.ExamYear);
        Assert.Null(updated.TargetDate);
        Assert.Null(updated.DaysRemaining);
        Assert.Equal("Tarih girilmedi", updated.CountdownLabel);

        await service.DeleteTargetAsync(updated.Id);
        Assert.Empty(await service.GetTargetsAsync());
    }

    [Fact]
    public async Task AddExamAsync_RejectsNegativeAndNonFiniteCounts_WithoutWritingRows()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);
        var invalidValues = new[] { -1d, double.NaN, double.PositiveInfinity, double.NegativeInfinity };

        foreach (var value in invalidValues)
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.AddExamAsync(
                "Geçersiz deneme", "tyt", new DateOnly(2026, 1, 10), value, 0, 0, null));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => service.AddExamAsync(
                "Geçersiz kırılım", "tyt", new DateOnly(2026, 1, 10), 0, 0, 0,
                [new ExamSubjectInput("Matematik", value, 0, 0)]));
        }

        Assert.Empty(await service.GetExamListAsync());
        Assert.Empty(await service.GetSubjectBreakdownAsync(1));
    }

    [Fact]
    public async Task ExamViewModel_RejectsInvalidSubjectAndTotalInputs()
    {
        var entities = await CreateRepositoryAsync();
        var viewModel = new ExamAnalyticsViewModel(new ExamAnalyticsService(entities));
        viewModel.NewExamName = "Geçersiz deneme";
        viewModel.NewExamDate = "10.01.2026";
        viewModel.NewSubjectName = "Matematik";
        viewModel.NewSubjectCorrect = "NaN";

        viewModel.AddSubjectRow();

        Assert.Empty(viewModel.NewExamSubjects);
        Assert.Contains("geçerli sayılar", viewModel.ErrorMessage);

        viewModel.NewSubjectCorrect = "-1";
        await viewModel.AddExamAsync();

        Assert.Contains("geçerli sayılar", viewModel.ErrorMessage);
        Assert.Empty(await new ExamAnalyticsService(entities).GetExamListAsync());
    }

    [Fact]
    public async Task WeeklyGoals_ComputeProgressFromRealSessionsAndTasks()
    {
        var entities = await CreateRepositoryAsync();
        var service = new ExamAnalyticsService(entities);

        var weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));
        await service.SaveGoalAsync(weekStart, "Matematik 120 dk", 120, 3, null);
        var goal = Assert.Single(await service.GetGoalsForWeekAsync(weekStart));
        Assert.Equal("Matematik 120 dk", goal.Title);
        Assert.Equal(120, goal.TargetMinutes);
        Assert.Equal(3, goal.TargetCount);

        // Gerçek ilerleme: bir tamamlanmış oturum + bir tamamlanmış görev ekle.
        await entities.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["subject_id"] = null, ["topic_id"] = null,
            ["started_at"] = $"{weekStart:yyyy-MM-dd} 10:00:00",
            ["ended_at"] = $"{weekStart:yyyy-MM-dd} 11:00:00",
            ["duration_seconds"] = 3600,
        });
        await entities.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Deneme çöz", ["planned_start"] = weekStart.ToString("yyyy-MM-dd"),
            ["status"] = "done",
        });

        Assert.Equal(60, await service.GetActualMinutesForWeekAsync(weekStart), 1);
        Assert.Equal(1, await service.GetDoneTaskCountForWeekAsync(weekStart));

        // Diğer haftanın hedefi bu haftaya sızmaz.
        await service.SaveGoalAsync(weekStart.AddDays(-7), "Geçen hafta", 60, null, null);
        Assert.Single(await service.GetGoalsForWeekAsync(weekStart));

        await service.DeleteGoalAsync(goal.Id);
        Assert.Empty(await service.GetGoalsForWeekAsync(weekStart));
    }
}
