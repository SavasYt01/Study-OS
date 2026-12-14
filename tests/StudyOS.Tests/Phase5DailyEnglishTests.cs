using System.Linq;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 5 — İngilizce A1 günlük ders akışı. Adımlar gerçek kelime/okuma
/// içeriğinden üretilir; tamamlanan adımlar beceri ve birleşik etkinlik
/// kayıtlarına yazılır.
/// </summary>
public class Phase5DailyEnglishTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;
    private readonly DailyEnglishLessonService _service;

    public Phase5DailyEnglishTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _service = new DailyEnglishLessonService(_repository);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task Schema_Is_Current_And_Has_Daily_Lesson_Tables()
    {
        var version = await DatabaseMigrationService.ReadVersionAsync(_temp.Context);
        Assert.Equal(DatabaseSchema.CurrentVersion, version);

        var rows = await _repository.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type = 'table' AND name LIKE 'english_lesson_%';");
        var names = rows.Select(r => r.Text("name")).ToList();
        Assert.Contains("english_lesson_runs", names);
        Assert.Contains("english_lesson_steps", names);
    }

    [Fact]
    public async Task EnsureToday_Creates_Four_Real_Steps_And_Is_Idempotent()
    {
        var lesson = await _service.EnsureTodayAsync();

        Assert.Equal(4, lesson.TotalCount);
        Assert.Equal(["vocabulary", "reading", "conversation", "writing"],
            lesson.Steps.Select(s => s.Key).ToArray());
        Assert.All(lesson.Steps, step => Assert.False(step.IsDone));
        Assert.False(string.IsNullOrWhiteSpace(lesson.Steps[0].Detail));
        Assert.Contains("Okuma", lesson.Steps[1].Title);

        var again = await _service.EnsureTodayAsync();
        Assert.Equal(lesson.RunId, again.RunId);
        Assert.Equal(4, again.TotalCount);
    }

    [Fact]
    public async Task Daily_Words_And_Reading_Come_From_Seeded_Content()
    {
        var words = await _service.GetTodayWordsAsync();
        Assert.NotEmpty(words);
        Assert.All(words, w => Assert.False(string.IsNullOrWhiteSpace(w.Front)));

        var reading = await _service.GetTodayReadingAsync();
        Assert.NotNull(reading);
        Assert.Equal("A1", reading!.Level);
        Assert.False(string.IsNullOrWhiteSpace(reading.Body));
    }

    [Fact]
    public async Task Completing_All_Steps_Closes_Run_And_Writes_Skill_And_Activity_Records()
    {
        var lesson = await _service.EnsureTodayAsync();
        foreach (var step in lesson.Steps)
        {
            lesson = await _service.CompleteStepAsync(lesson, step.Key, 1);
        }

        Assert.True(lesson.IsCompleted);
        Assert.Equal(4, lesson.DoneCount);

        var runRows = await _repository.QueryAsync(
            "SELECT status FROM english_lesson_runs WHERE id = $id;", ("$id", lesson.RunId));
        Assert.Equal("completed", runRows[0].Text("status"));

        var skills = await _repository.QueryAsync(
            "SELECT skill, COUNT(*) AS n FROM english_skill_events GROUP BY skill;");
        var skillNames = skills.Select(r => r.Text("skill")).ToList();
        Assert.Contains("vocabulary", skillNames);
        Assert.Contains("reading", skillNames);
        Assert.Contains("speaking", skillNames);
        Assert.Contains("writing", skillNames);

        var activities = await new LearningActivityService(_repository).GetRecentAsync(50, "english");
        Assert.Contains(activities, a => a.ActivityType == "daily_lesson_started");
        Assert.Contains(activities, a => a.ActivityType == "daily_lesson_completed");
        Assert.Contains(activities, a => a.ActivityType == "daily_vocabulary");
    }

    [Fact]
    public async Task Conversation_Rejects_Wrong_Pattern_And_Accepts_Expected()
    {
        var lesson = await _service.EnsureTodayAsync();

        var (wrong, afterWrong) = await _service.SubmitConversationAsync(lesson, "Hello there");
        Assert.False(wrong.IsAcceptable);
        Assert.False(afterWrong.Steps.Single(s => s.Key == "conversation").IsDone);
        Assert.True(afterWrong.Steps.Single(s => s.Key == "conversation").Attempts >= 1);

        var (right, afterRight) = await _service.SubmitConversationAsync(afterWrong, "My name is Ali.");
        Assert.True(right.IsAcceptable);
        Assert.True(afterRight.Steps.Single(s => s.Key == "conversation").IsDone);
    }

    [Fact]
    public async Task Each_Day_Gets_Its_Own_Run()
    {
        var monday = new DateTime(2026, 1, 5, 10, 0, 0);
        var tuesday = monday.AddDays(1);

        var first = await _service.EnsureTodayAsync(today: monday);
        var second = await _service.EnsureTodayAsync(today: tuesday);

        Assert.NotEqual(first.RunId, second.RunId);
        Assert.Equal("2026-01-05", first.RunDate);
        Assert.Equal("2026-01-06", second.RunDate);
    }
}
