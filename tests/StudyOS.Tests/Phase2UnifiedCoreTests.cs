using System.Linq;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 2 — Birleşik Öğrenme Çekirdeği. Tüm akademilerin yazdığı
/// <c>learning_activities</c> akışı ve tek okuma projeksiyonları.
/// </summary>
public class Phase2UnifiedCoreTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;

    public Phase2UnifiedCoreTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task Schema_Is_Current_And_Has_Activities_Table()
    {
        var version = await DatabaseMigrationService.ReadVersionAsync(_temp.Context);
        Assert.Equal(DatabaseSchema.CurrentVersion, version);

        var rows = await _repository.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type = 'table' AND name = 'learning_activities';");
        Assert.Single(rows);
    }

    [Fact]
    public async Task RecordAsync_Inserts_And_Is_Idempotent()
    {
        var service = new LearningActivityService(_repository);
        var record = new LearningActivityRecord(
            "manual:1", "manual", "note", "tyt-mat-01", IsCorrect: true, Detail: "test");

        Assert.True(await service.RecordAsync(record));
        Assert.False(await service.RecordAsync(record));

        var rows = await service.GetRecentAsync(10);
        var row = Assert.Single(rows);
        Assert.Equal("manual:1", row.ActivityKey);
        Assert.Equal("tyt-mat-01", row.TopicKey);
        Assert.True(row.IsCorrect);
    }

    [Fact]
    public async Task RecordAsync_Rejects_Unknown_Source()
    {
        var service = new LearningActivityService(_repository);
        await Assert.ThrowsAsync<ArgumentException>(() => service.RecordAsync(
            new LearningActivityRecord("bad:1", "unknown", "x")));
    }

    [Fact]
    public async Task Quiz_Answer_Writes_Unified_Activity()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        var questionId = await _repository.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["prompt"] = "2 + 2 kaçtır?",
            ["option_a"] = "3",
            ["option_b"] = "4",
            ["option_c"] = "5",
            ["option_d"] = "6",
            ["correct_option"] = "B",
            ["explanation"] = "4"
        });
        await _repository.InsertAsync("lesson_quiz_map", new Dictionary<string, object?>
        {
            ["question_id"] = questionId,
            ["topic_key"] = "tyt-mat-01"
        });

        var content = new EducationContentService(_repository);
        var result = await content.AnswerQuizAsync(questionId, "B");

        Assert.True(result.IsCorrect);

        var activities = await new LearningActivityService(_repository).GetRecentAsync(10, "content");
        var activity = Assert.Single(activities);
        Assert.Equal("quiz_answered", activity.ActivityType);
        Assert.Equal("tyt-mat-01", activity.TopicKey);
        Assert.True(activity.IsCorrect);
    }

    [Fact]
    public async Task Lesson_Lifecycle_Writes_Start_And_Complete_Activities()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        var lessons = new LessonSessionService(_repository);

        var sessionId = await lessons.StartSessionAsync("tyt-mat-01");
        await lessons.CompleteSessionAsync(sessionId);

        var activities = await new LearningActivityService(_repository).GetRecentAsync(10, "content");
        Assert.Contains(activities, a => a.ActivityType == "lesson_started");
        Assert.Contains(activities, a => a.ActivityType == "lesson_completed");
    }

    [Fact]
    public async Task English_Skill_Writes_Unified_Activity()
    {
        var skills = new EnglishSkillService(_repository);
        var id = await skills.LogAsync("writing", "writing_check", "deneme");

        var activities = await new LearningActivityService(_repository).GetRecentAsync(10, "english");
        var activity = Assert.Single(activities);
        Assert.Equal("skill_writing", activity.ActivityType);
        Assert.Contains(id.ToString(), activity.ActivityKey);
    }

    [Fact]
    public async Task Source_Summary_Counts_By_Source()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        var service = new LearningActivityService(_repository);
        await service.RecordAsync(new LearningActivityRecord(
            "sum:1", "content", "quiz_answered", IsCorrect: true));
        await service.RecordAsync(new LearningActivityRecord(
            "sum:2", "content", "quiz_answered", IsCorrect: false));
        await service.RecordAsync(new LearningActivityRecord(
            "sum:3", "english", "skill_reading"));

        var summary = await service.GetSourceSummaryAsync(30);
        var content = summary.Single(s => s.Source == "content");
        Assert.Equal(2, content.Total);
        Assert.Equal(1, content.Correct);
        Assert.Equal(2, content.Answered);
        Assert.Equal(0.5, content.Accuracy);
    }

    [Fact]
    public async Task Projection_Reads_Mastery_And_Review_From_Single_Point()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        var lessons = new LessonSessionService(_repository);
        await lessons.AddEvidenceAsync("tyt-mat-01", "correct", "exercise");
        await lessons.AddEvidenceAsync("tyt-mat-01", "correct", "exercise");
        await lessons.AddEvidenceAsync("tyt-mat-01", "correct", "exercise");

        var projection = new LearningProjectionService(_repository);
        var mastery = await projection.GetTopicMasteryAsync("tyt-mat-01");
        var reviews = await projection.GetReviewProjectionAsync();

        Assert.Equal(MasteryState.Developing, mastery.State);
        Assert.NotNull(reviews);
        Assert.NotNull(reviews.DueItems);
    }
}
