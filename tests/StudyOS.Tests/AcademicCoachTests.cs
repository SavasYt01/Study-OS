using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class AcademicCoachTests : IDisposable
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
    public async Task GetReportAsync_EmptyDatabase_ReportsInsufficientData()
    {
        var entities = await CreateRepositoryAsync();
        var service = new AcademicCoachService(entities);

        var report = await service.GetReportAsync();

        Assert.False(report.HasEnoughData);
        Assert.False(string.IsNullOrWhiteSpace(report.InsufficientMessage));
        // Kartlar yine de üretilir; verisi olmayan kartlar HasData=false ile "veri yok" der.
        Assert.Equal(6, report.Cards.Count);
        Assert.All(report.Cards, c => Assert.False(c.HasData));
        Assert.Null(report.NextStepSummary);
    }

    [Fact]
    public async Task GetReportAsync_PrioritizesDueReviewsInNextStep()
    {
        var entities = await CreateRepositoryAsync();
        var service = new AcademicCoachService(entities);

        // Yeterli veri: 3 çalışma günü.
        for (var day = 1; day <= 3; day++)
        {
            await entities.InsertAsync("study_sessions", new Dictionary<string, object?>
            {
                ["started_at"] = $"2026-01-0{day} 10:00:00",
                ["ended_at"] = $"2026-01-0{day} 10:30:00",
                ["duration_seconds"] = 1800,
            });
        }

        await entities.InsertAsync("content_tracks", new Dictionary<string, object?>
        {
            ["stable_key"] = "tyt-matematik", ["title"] = "TYT Matematik",
        });
        await entities.InsertAsync("content_topics", new Dictionary<string, object?>
        {
            ["stable_key"] = "mat-pozitif-sayilar", ["track_key"] = "tyt-matematik",
            ["title"] = "Pozitif Sayılar",
        });
        await entities.InsertAsync("learning_review_items", new Dictionary<string, object?>
        {
            ["item_key"] = "k1", ["item_type"] = "topic", ["topic_key"] = "mat-pozitif-sayilar",
            ["prompt"] = "Pozitif sayılar kuralları", ["due_at"] = "2020-01-01 00:00:00",
        });

        var report = await service.GetReportAsync();
        Assert.True(report.HasEnoughData);
        // Kural sırasının 1. adımı: vadesi geçmiş tekrar her zaman ilk öneridir.
        Assert.Contains("tekrar", report.NextStepSummary);
        Assert.Contains("ilk", report.NextStepSummary!);
        var upcoming = Assert.Single(report.Cards, c => c.Title == "Yaklaşan tekrarlar");
        Assert.True(upcoming.HasData);
        Assert.Contains("Pozitif sayılar kuralları", string.Join(' ', upcoming.Items));
    }

    [Fact]
    public async Task GetReportAsync_DecliningNetTriggersExamAdvice()
    {
        var entities = await CreateRepositoryAsync();
        var examService = new ExamAnalyticsService(entities);
        var coach = new AcademicCoachService(entities);

        await examService.AddExamAsync("Deneme 1", "tyt", new DateOnly(2026, 1, 1), 40, 0, 0, null);
        await examService.AddExamAsync("Deneme 2", "tyt", new DateOnly(2026, 2, 1), 30, 0, 0, null);

        var report = await coach.GetReportAsync();
        Assert.True(report.HasEnoughData);
        Assert.Contains("net düşüş", report.NextStepSummary);
        var examCard = Assert.Single(report.Cards, c => c.Title == "Son deneme değerlendirmesi");
        Assert.True(examCard.HasData);
        Assert.Contains("net değişimi", string.Join(' ', examCard.Items));
    }

    [Fact]
    public async Task GetReportAsync_WeakSubjectFromAttempts_IsRecommended()
    {
        var entities = await CreateRepositoryAsync();
        var coach = new AcademicCoachService(entities);

        var subjectId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Geometri", ["category"] = "sayısal", ["sort_order"] = 1, ["is_active"] = 1,
        });
        var strongId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Cebir", ["category"] = "sayısal", ["sort_order"] = 2, ["is_active"] = 1,
        });

        for (var i = 0; i < 12; i++)
        {
            var q = await entities.InsertAsync("questions", new Dictionary<string, object?>
            {
                ["subject_id"] = i % 2 == 0 ? subjectId : strongId,
                ["prompt"] = $"Soru {i}", ["option_a"] = "A", ["option_b"] = "B",
                ["option_c"] = "C", ["option_d"] = "D", ["correct_option"] = "A",
            });
            await entities.InsertAsync("question_attempts", new Dictionary<string, object?>
            {
                ["question_id"] = q, ["chosen_option"] = "A",
                ["is_correct"] = i % 2 == 0 ? 0 : 1, // Geometri hep yanlış, Cebir hep doğru
            });
        }

        var report = await coach.GetReportAsync();
        Assert.True(report.HasEnoughData);
        var weakCard = Assert.Single(report.Cards, c => c.Title == "Geliştirilmesi gereken alanlar");
        var strongCard = Assert.Single(report.Cards, c => c.Title == "Güçlü alanlar");
        Assert.Equal("Geometri", weakCard.Summary);
        Assert.Equal("Cebir", strongCard.Summary);
        Assert.Contains("zayıf alan Geometri", report.NextStepSummary);
    }

    [Fact]
    public async Task GetReportAsync_NoPlannedTasks_NextStepSuggestsPlanning()
    {
        var entities = await CreateRepositoryAsync();
        var coach = new AcademicCoachService(entities);

        // ≥3 çalışma günü → yeterli veri, ama plan/deneme/soru yok.
        for (var day = 1; day <= 3; day++)
        {
            await entities.InsertAsync("study_sessions", new Dictionary<string, object?>
            {
                ["started_at"] = $"2026-01-0{day} 10:00:00",
                ["ended_at"] = $"2026-01-0{day} 10:30:00",
                ["duration_seconds"] = 1800,
            });
        }

        var report = await coach.GetReportAsync();
        Assert.True(report.HasEnoughData);
        Assert.Contains("Planner", report.NextStepSummary);
    }
}
