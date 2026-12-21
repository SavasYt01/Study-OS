using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Planning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 2 — öğrenme motoru: P2-01 birleşik tekrar projeksiyonu (4 kaynak tek görünüm),
/// P2-02 günlük/aylık geçmişte tüm akademi aktiviteleri, P2-03 plan tamamlama kaydı
/// ve gerçek geçmişten öncelikli akıllı plan (tekrar → zayıf → yarım ders → yeni konu).
/// </summary>
public sealed class LearningEnginePhase2Tests
{
    private static async Task<(TempDatabase Temp, EntityRepository Repository)> CreateAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return (temp, new EntityRepository(temp.Context));
    }

    private static async Task SeedTopicAsync(EntityRepository repository)
    {
        await repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ('phase2-track', 'Faz 2 Rotası');");
        await repository.ExecuteAsync(
            "INSERT INTO content_topics (stable_key, track_key, title, sort_order) VALUES ('phase2-topic', 'phase2-track', 'Faz 2 Konusu', 1);");
    }

    // ---------------------------------------------------------- P2-01: birleşik projeksiyon

    [Fact]
    public async Task ReviewProjection_UnifiesAllSources_WithoutDoubleCounting()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await SeedTopicAsync(repository);
            var pastUtc = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            var pastLocal = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

            await repository.InsertAsync("learning_review_items", new Dictionary<string, object?>
            {
                ["item_key"] = "phase2:review:1", ["item_type"] = "topic", ["topic_key"] = "phase2-topic",
                ["prompt"] = "SRS konusu", ["interval_days"] = 1, ["repetitions"] = 0, ["due_at"] = pastUtc
            });

            var errorId = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
            {
                ["question_text"] = "Eski yanlış", ["is_mastered"] = 0
            });
            await repository.InsertAsync("legacy_review_schedule", new Dictionary<string, object?>
            {
                ["source_table"] = "question_errors", ["source_id"] = errorId,
                ["is_open"] = 1, ["due_at"] = pastLocal, ["interval_days"] = 1
            });

            var cardId = await repository.InsertAsync("flashcards", new Dictionary<string, object?>
            {
                ["front"] = "word", ["back"] = "kelime", ["is_mastered"] = 0
            });
            await repository.InsertAsync("legacy_review_schedule", new Dictionary<string, object?>
            {
                ["source_table"] = "flashcards", ["source_id"] = cardId,
                ["is_open"] = 1, ["due_at"] = pastLocal, ["interval_days"] = 1
            });

            var projection = await new LearningProjectionService(repository).GetReviewProjectionAsync(50);

            var kinds = projection.DueItems.Select(i => i.Kind).ToHashSet();
            Assert.Contains("topic", kinds);
            Assert.Contains("legacy_wrongbook", kinds);
            Assert.Contains("legacy_flashcard", kinds);
            // Üç ayrı kaynak, üç ayrı satır; bağlı legacy kayıt çift sayılmaz.
            Assert.Equal(3, projection.DueItems.Count);
            Assert.Equal(3, projection.DueCount);
        }
    }

    // ---------------------------------------------------------- P2-02: geçmiş tutarlılığı

    [Fact]
    public async Task History_Daily_IncludesAcademyActivities()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var utcNow = DateTime.UtcNow;
            await repository.InsertAsync("learning_activities", new Dictionary<string, object?>
            {
                ["activity_key"] = "phase2:en:1", ["source"] = "english", ["activity_type"] = "skill_practice",
                ["duration_seconds"] = 600,
                ["occurred_at"] = utcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            });

            var history = new LearningHistoryService(repository);
            var days = await history.GetRecentDaysAsync(30);
            var expectedDay = TimeZoneInfo.ConvertTimeFromUtc(utcNow, TimeZoneInfo.Local).ToString("yyyy-MM-dd");

            var row = Assert.Single(days, d => d.Date == expectedDay);
            Assert.Equal(1, row.Activities);
            Assert.Equal(10, row.ActivityMinutes);
        }
    }

    [Fact]
    public async Task History_Monthly_IncludesAcademyActivities()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var utcNow = DateTime.UtcNow;
            await repository.InsertAsync("learning_activities", new Dictionary<string, object?>
            {
                ["activity_key"] = "phase2:sw:1", ["source"] = "software", ["activity_type"] = "lab_step",
                ["duration_seconds"] = 300,
                ["occurred_at"] = utcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            });

            var history = new LearningHistoryService(repository);
            var months = await history.GetMonthlyTrendAsync(3);
            var expectedMonth = utcNow.ToString("yyyy-MM", CultureInfo.InvariantCulture);

            var row = Assert.Single(months, m => m.Month == expectedMonth);
            Assert.Equal(1, row.Activities);
            Assert.Equal(5, row.ActivityMinutes);
        }
    }

    // ---------------------------------------------------------- P2-03: plan tamamlama + akıllı plan

    [Fact]
    public async Task ToggleDone_RecordsPlannerActivity_AndUnmarkRemovesProjection()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var plans = new StudyPlanService(repository);
            var weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));
            var id = await plans.AddBlockAsync(weekStart, 0, "Test blok", "Test",
                startTime: null, durationMinutes: 30, note: "not");
            var activityKey = $"plan-block:{id}:done";

            await plans.ToggleDoneAsync(id, true);
            var rows = await repository.QueryAsync(
                "SELECT * FROM learning_activities WHERE activity_key = $k;", ("$k", activityKey));
            var activity = Assert.Single(rows);
            Assert.Equal("planner", activity.Text("source"));
            Assert.Equal("plan_block_completed", activity.Text("activity_type"));
            Assert.Equal(1800, Convert.ToInt32(activity.Number("duration_seconds")));

            // İdempotent: tekrar tamamlama mükerrer kayıt oluşturmaz.
            await plans.ToggleDoneAsync(id, true);
            Assert.Single(await repository.QueryAsync(
                "SELECT id FROM learning_activities WHERE activity_key = $k;", ("$k", activityKey)));

            // Geri almada yalnızca bu bloğun projeksiyon kaydı kalkar.
            await plans.ToggleDoneAsync(id, false);
            Assert.Empty(await repository.QueryAsync(
                "SELECT id FROM learning_activities WHERE activity_key = $k;", ("$k", activityKey)));
        }
    }

    [Fact]
    public async Task SmartPlan_UnfinishedLesson_IsSuggested()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await SeedTopicAsync(repository);
            await repository.InsertAsync("learning_sessions", new Dictionary<string, object?>
            {
                ["topic_key"] = "phase2-topic", ["status"] = "active"
            });

            var smart = new SmartPlanService(repository, new EducationContentService(repository), new StudyPlanService(repository));
            var suggestion = await smart.BuildDailySuggestionAsync(DateOnly.FromDateTime(DateTime.Today));

            Assert.True(suggestion.HasData);
            Assert.Contains(suggestion.Blocks, b => b.Title.Contains("Yarım kalan dersi tamamla"));
            Assert.DoesNotContain(suggestion.Blocks, b => b.Kind == "Yeni konu");
        }
    }

    [Fact]
    public async Task SmartPlan_NewTopic_WhenNoReviewsWeakOrUnfinished()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await SeedTopicAsync(repository);

            var smart = new SmartPlanService(repository, new EducationContentService(repository), new StudyPlanService(repository));
            var suggestion = await smart.BuildDailySuggestionAsync(DateOnly.FromDateTime(DateTime.Today));

            Assert.True(suggestion.HasData);
            var block = Assert.Single(suggestion.Blocks);
            Assert.Equal("Yeni konu", block.Kind);
            Assert.Contains("Faz 2 Konusu", block.Title);
        }
    }

    [Fact]
    public async Task SmartPlan_ReviewHasPriority_OverNewTopic()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await SeedTopicAsync(repository);
            await repository.InsertAsync("learning_review_items", new Dictionary<string, object?>
            {
                ["item_key"] = "phase2:priority:1", ["item_type"] = "topic", ["topic_key"] = "phase2-topic",
                ["prompt"] = "Vadesi gelen tekrar", ["interval_days"] = 1, ["repetitions"] = 0,
                ["due_at"] = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            });

            var smart = new SmartPlanService(repository, new EducationContentService(repository), new StudyPlanService(repository));
            var suggestion = await smart.BuildDailySuggestionAsync(DateOnly.FromDateTime(DateTime.Today));

            Assert.Equal("Konu tekrarı", suggestion.Blocks[0].Kind);
            Assert.DoesNotContain(suggestion.Blocks, b => b.Kind == "Yeni konu");
        }
    }
}
