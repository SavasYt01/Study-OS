using System;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 5 (PLOS) — Dashboard üç ana öğrenme alanı: İngilizce tekrar sayacı,
/// yazılım akış durumu ve haftalık plan özeti. Tümü gerçek kayıtlardan okunur.
/// </summary>
public class DashboardLearningAreaTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;

    public DashboardLearningAreaTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    private async Task<DashboardViewModel> CreateLoadedAsync()
    {
        var dashboard = new DashboardViewModel(_repository);
        await dashboard.LoadAsync();
        return dashboard;
    }

    [Fact]
    public async Task EmptyDatabase_ShowsExplicitEmptyStates()
    {
        var dashboard = await CreateLoadedAsync();

        Assert.Null(dashboard.ErrorMessage);
        Assert.Equal(0, dashboard.EnglishDueCount);
        Assert.Equal("Tekrar zamanı gelen kelime yok", dashboard.EnglishAreaLabel);
        Assert.Equal("Son 7 günde beceri pratiği kaydı yok", dashboard.EnglishAreaDetail);
        Assert.Contains("Yazılım akışı kaydı yok", dashboard.SoftwareStatusLabel);
        Assert.False(dashboard.HasWeeklyPlan);
        Assert.Contains("planlı çalışma bloğu yok", dashboard.WeeklyPlanHeading, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DueFlashcards_AreCounted()
    {
        await _repository.InsertAsync("flashcards", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["level"] = "A1",
            ["front"] = "apple",
            ["back"] = "elma",
            ["next_review_at"] = "2000-01-01 09:00:00",
            ["is_mastered"] = 0
        });
        await _repository.InsertAsync("flashcards", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["level"] = "A1",
            ["front"] = "future",
            ["back"] = "gelecek",
            ["next_review_at"] = "2099-01-01 09:00:00",
            ["is_mastered"] = 0
        });
        await _repository.InsertAsync("english_skill_events", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["skill"] = "writing",
            ["event_type"] = "writing_check"
        });

        var dashboard = await CreateLoadedAsync();

        Assert.Equal(1, dashboard.EnglishDueCount);
        Assert.Contains("1 kelimenin tekrar zamanı geldi", dashboard.EnglishAreaLabel);
        Assert.Contains("1 beceri pratiği", dashboard.EnglishAreaDetail);
    }

    [Fact]
    public async Task SoftwareTrack_ReportsCurrentTopic()
    {
        // Akış tohumlanmadan konu satırları yoktur; seed'i çalıştır.
        await new EducationContentSeedService(_repository).SeedAsync();

        var dashboard = await CreateLoadedAsync();

        Assert.Null(dashboard.ErrorMessage);
        // Tohumlanmış akışta ilk konu başlanmamıştır.
        Assert.Contains("Sıradaki konu:", dashboard.SoftwareStatusLabel);
    }

    [Fact]
    public async Task WeeklyPlanSummary_CountsBlocks()
    {
        var plans = new StudyPlanService(_repository);
        var weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));
        var doneId = await plans.AddBlockAsync(weekStart, 0, "Matematik tekrarı", "Matematik", "17:00", 30, "");
        await plans.AddBlockAsync(weekStart, 1, "Kelime çalışması", "İngilizce", "17:00", 20, "");
        await plans.ToggleDoneAsync(doneId, isDone: true);

        var dashboard = await CreateLoadedAsync();

        Assert.True(dashboard.HasWeeklyPlan);
        Assert.Equal(2, dashboard.WeeklyTotalBlocks);
        Assert.Equal(1, dashboard.WeeklyDoneBlocks);
        Assert.Equal(50, dashboard.WeeklyPlannedMinutes);
        Assert.Equal("1/2 blok tamamlandı", dashboard.WeeklyPlanHeading);
    }

    [Fact]
    public async Task ReviewCenter_UnifiesWrongBookReviewsAndDueWords()
    {
        // Faz 3: üç kuyruk (yanlış + tekrar + kelime) tek Tekrar Merkezi kartında.
        await new EducationContentSeedService(_repository).SeedAsync();
        await _repository.InsertAsync("question_errors", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["question_text"] = "yanlış soru",
            ["mistake_reason"] = "İşlem hatası"
        });
        await _repository.InsertAsync("learning_review_items", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["item_key"] = "quiz_question:2001",
            ["item_type"] = "quiz_question",
            ["topic_key"] = "en-a1-01",
            ["prompt"] = "tekrar sorusu",
            ["error_reason"] = "Bilinmiyor",
            ["due_at"] = "2000-01-01 00:00:00"
        });
        await _repository.InsertAsync("flashcards", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["level"] = "A1",
            ["front"] = "apple",
            ["back"] = "elma",
            ["next_review_at"] = "2000-01-01 09:00:00",
            ["is_mastered"] = 0
        });

        var dashboard = await CreateLoadedAsync();

        Assert.True(dashboard.HasReviewNeeded);
        Assert.Contains("tekrar zamanı gelen kelime", dashboard.ReviewNeededLabel);
        Assert.Equal(3, dashboard.TodayReviews.Count);
        Assert.Contains(dashboard.TodayReviews, r => r.Source == "Kelime" && r.Title == "apple");
        Assert.Contains(dashboard.TodayReviews, r => r.Source == "Tekrar" && r.Title == "tekrar sorusu");
        Assert.Contains(dashboard.TodayReviews, r => r.Source == "Yanlış" && r.Title == "yanlış soru");
    }
}
