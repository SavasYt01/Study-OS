using System.Linq;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 6 — çevrimdışı dinleme (diktasyon) alıştırmaları. Cümleler gerçek
/// okuma/kelime içeriğinden gelir; değerlendirme kelime örtüşmesidir ve
/// telaffuz/akıcılık puanı olmadığı açıkça bildirilir.
/// </summary>
public class Phase6ListeningTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;
    private readonly EnglishListeningService _service;

    public Phase6ListeningTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _service = new EnglishListeningService(_repository);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public void Limits_Notice_States_No_Pronunciation_Scoring()
    {
        var notice = EnglishListeningService.LimitsNotice.ToLowerInvariant();
        Assert.Contains("telaffuz", notice);
        Assert.Contains("mikrofon", notice);
        Assert.Contains("üretmez", notice);
    }

    [Fact]
    public async Task Exercises_Come_From_Seeded_Reading_Content()
    {
        var exercises = await _service.GetExercisesAsync("A1", 5);

        Assert.NotEmpty(exercises);
        Assert.All(exercises, e =>
        {
            Assert.False(string.IsNullOrWhiteSpace(e.Sentence));
            Assert.False(string.IsNullOrWhiteSpace(e.SourceTitle));
            Assert.False(string.IsNullOrWhiteSpace(e.Key));
        });
        Assert.Equal(exercises.Count, exercises.Select(e => e.Key).Distinct().Count());
    }

    [Fact]
    public async Task Evaluate_Full_Sentence_Is_Correct()
    {
        var exercise = (await _service.GetExercisesAsync("A1", 1)).Single();

        var evaluation = EnglishListeningService.Evaluate(exercise, exercise.Sentence);

        Assert.True(evaluation.IsCorrect);
        Assert.Equal(1.0, evaluation.WordMatchRatio, 3);
        Assert.Contains("Telaffuz", evaluation.Feedback);
    }

    [Fact]
    public async Task Evaluate_Partial_Answer_Is_Not_Correct()
    {
        var exercise = (await _service.GetExercisesAsync("A1", 1)).Single();

        var evaluation = EnglishListeningService.Evaluate(exercise, "the");

        Assert.False(evaluation.IsCorrect);
        Assert.InRange(evaluation.WordMatchRatio, 0, 0.8);
    }

    [Fact]
    public void Evaluate_Empty_Answer_Is_Zero()
    {
        var exercise = new ListeningExercise("k:1", "I study every morning.", "Test", "İpucu");

        var evaluation = EnglishListeningService.Evaluate(exercise, "   ");

        Assert.False(evaluation.IsCorrect);
        Assert.Equal(0, evaluation.WordMatchRatio);
    }

    [Fact]
    public async Task Record_Attempt_Writes_Skill_And_Unified_Activity()
    {
        var exercise = (await _service.GetExercisesAsync("A1", 1)).Single();
        var evaluation = EnglishListeningService.Evaluate(exercise, exercise.Sentence);

        await _service.RecordAttemptAsync(exercise, exercise.Sentence, evaluation);

        var skills = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM english_skill_events WHERE skill = 'listening';");
        Assert.True(Convert.ToInt32(skills[0].Number("n")) >= 1);

        var activities = await new LearningActivityService(_repository).GetRecentAsync(50, "english");
        Assert.Contains(activities, a =>
            a.ActivityType == "listening_attempt" &&
            a.SubjectKey == EnglishSkills.Listening &&
            a.IsCorrect == true);
    }

    [Fact]
    public async Task Speak_Without_Tts_Reports_Honest_Limitation()
    {
        var exercise = (await _service.GetExercisesAsync("A1", 1)).Single();

        var started = _service.Speak(exercise, out var message);

        Assert.False(started);
        Assert.Contains("etkin değil", message);
    }
}
