using System.Linq;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 3 — Rehberli AI öğretim oturumu. Oturum, adım üretimi, deterministik
/// değerlendirme, ustalık kanıtı ve ders raporu gerçek veritabanı üzerinde
/// doğrulanır.
/// </summary>
public class Phase3TeachingTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;

    public Phase3TeachingTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _content = new EducationContentService(_repository);
        new EducationContentSeedService(_repository).SeedAsync().GetAwaiter().GetResult();
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task Schema_Is_Current_And_Has_Teaching_Tables()
    {
        var version = await DatabaseMigrationService.ReadVersionAsync(_temp.Context);
        Assert.Equal(DatabaseSchema.CurrentVersion, version);

        var rows = await _repository.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type = 'table' AND name LIKE 'teaching_%';");
        var names = rows.Select(r => r.Text("name")).ToList();
        Assert.Contains("teaching_sessions", names);
        Assert.Contains("teaching_turns", names);
        Assert.Contains("teaching_evaluations", names);
    }

    [Fact]
    public async Task Start_Session_Creates_Steps_And_First_Turn()
    {
        var (topicKey, detail) = await FindTopicWithPracticeAsync();
        var service = new TeachingSessionService(_repository);

        var (state, step) = await service.StartAsync(topicKey);

        Assert.True(state.IsActive);
        Assert.Equal(topicKey, state.TopicKey);
        Assert.Equal(detail.Title, state.TopicTitle);
        Assert.True(state.TotalSteps >= 3);
        Assert.Equal(TeachingContextBuilder.KindConcept, step.Kind);
        Assert.False(step.ExpectsAnswer);

        var turns = await service.GetTurnsAsync(state.Id);
        Assert.NotEmpty(turns);
        Assert.Equal("teacher", turns[0].Role);
    }

    [Fact]
    public async Task Correct_Exercise_Answer_Writes_Evaluation_Evidence_And_Activity()
    {
        var (topicKey, detail) = await FindTopicWithPracticeAsync();
        var service = new TeachingSessionService(_repository);
        var (state, _) = await service.StartAsync(topicKey);

        // Cevap bekleyen ilk adıma kadar ilerle.
        var step = await service.GetCurrentStepAsync(state);
        var guard = 0;
        while (step is { ExpectsAnswer: false } && guard++ < 20)
        {
            var advanced = await service.AdvanceAsync(state.Id);
            state = advanced.State;
            step = advanced.NextStep;
        }

        Assert.NotNull(step);
        Assert.Equal(TeachingContextBuilder.KindExercise, step!.Kind);
        var expected = step.Expected;
        Assert.False(string.IsNullOrWhiteSpace(expected));

        var result = await service.SubmitAnswerAsync(state.Id, expected!);

        Assert.True(result.IsCorrect);
        Assert.NotNull(result.NextStep);

        var evaluations = await _repository.QueryAsync(
            """
            SELECT e.is_correct, e.misconception
            FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            WHERE t.session_id = $id;
            """,
            ("$id", state.Id));
        var evaluation = Assert.Single(evaluations);
        Assert.Equal(1, Convert.ToInt32(evaluation.Number("is_correct")));

        var evidence = await _repository.QueryAsync(
            """
            SELECT COUNT(*) AS n FROM mastery_evidence
            WHERE topic_key = $topic AND event_type = 'correct' AND source = 'exercise';
            """,
            ("$topic", topicKey));
        Assert.True(Convert.ToInt32(evidence[0].Number("n")) >= 1);

        var activities = await new LearningActivityService(_repository)
            .GetRecentAsync(50, "ai");
        Assert.Contains(activities, a => a.ActivityType == "teaching_answer" && a.IsCorrect == true);
    }

    [Fact]
    public async Task Wrong_Quiz_Answer_Is_Recorded_And_Opens_Review()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var service = new TeachingSessionService(_repository);
        var (state, _) = await service.StartAsync(topicKey);

        TeachingStep? step = await service.GetCurrentStepAsync(state);
        var guard = 0;
        while (step is not { Kind: TeachingContextBuilder.KindQuiz } && guard++ < 40)
        {
            if (step is { ExpectsAnswer: true })
            {
                // Alıştırmaları doğru cevaplayarak test adımına ilerle.
                var advanced = await service.SubmitAnswerAsync(state.Id, step.Expected!);
                state = advanced.State;
                step = advanced.NextStep;
            }
            else
            {
                var advanced = await service.AdvanceAsync(state.Id);
                state = advanced.State;
                step = advanced.NextStep;
            }
        }

        Assert.NotNull(step);
        Assert.NotNull(step!.QuestionId);

        var correctOption = (await _repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id;",
            ("$id", step.QuestionId!.Value)))[0].Text("correct_option");

        // Doğru şık dışında bir şık seç.
        var wrong = correctOption == "A" ? "B" : "A";
        var result = await service.SubmitAnswerAsync(state.Id, wrong);

        Assert.False(result.IsCorrect);
        Assert.NotNull(result.Misconception);

        var openReviews = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM learning_review_items WHERE topic_key = $topic AND is_mastered = 0;",
            ("$topic", topicKey));
        Assert.True(Convert.ToInt32(openReviews[0].Number("n")) >= 1);
    }

    [Fact]
    public async Task Full_Session_Completes_With_Honest_Report()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var service = new TeachingSessionService(_repository);
        var (state, _) = await service.StartAsync(topicKey);

        var guard = 0;
        while (state.IsActive && guard++ < 60)
        {
            var step = await service.GetCurrentStepAsync(state);
            Assert.NotNull(step);

            if (!step!.ExpectsAnswer)
            {
                var advanced = await service.AdvanceAsync(state.Id);
                state = advanced.State;
                continue;
            }

            string answer;
            if (step.Kind == TeachingContextBuilder.KindQuiz && step.QuestionId is long id)
            {
                answer = (await _repository.QueryAsync(
                    "SELECT correct_option FROM questions WHERE id = $id;",
                    ("$id", id)))[0].Text("correct_option")!;
            }
            else
            {
                answer = step.Expected ?? "";
            }

            var result = await service.SubmitAnswerAsync(state.Id, answer);
            state = result.State;
        }

        Assert.True(state.IsCompleted);
        Assert.Contains("Ders raporu", state.Report);
        Assert.Contains("Ustalık", state.Report);

        var activities = await new LearningActivityService(_repository)
            .GetRecentAsync(100, "ai");
        Assert.Contains(activities, a => a.ActivityType == "teaching_completed");
        Assert.Contains(activities, a => a.ActivityType == "teaching_started");
    }

    [Fact]
    public async Task Advance_Is_Rejected_When_Step_Expects_Answer()
    {
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var service = new TeachingSessionService(_repository);
        var (state, _) = await service.StartAsync(topicKey);

        var step = await service.GetCurrentStepAsync(state);
        var guard = 0;
        while (step is { ExpectsAnswer: false } && guard++ < 20)
        {
            var advanced = await service.AdvanceAsync(state.Id);
            state = advanced.State;
            step = advanced.NextStep;
        }

        Assert.NotNull(step);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.AdvanceAsync(state.Id));
    }

    [Fact]
    public void Context_Builder_Produces_Concept_Exercises_And_Summary_In_Order()
    {
        var detail = new TopicDetail(
            "test-01", "test", "Test Konusu", "Özet", "Hedefler", "Önkoşul",
            "Açıklama metni", "Örnek metni", "Kural metni", "Sık hata metni", "",
            "ready", 10,
            [
                new QuizQuestionItem(1, "Soru?", "a", "b", "c", "d", "çünkü", "a")
            ],
            [
                new LessonExerciseItem(1, "ex-1", "Alıştırma?", "ipucu", "cevap", "çözüm", false)
            ],
            [], new TopicProgressInfo("not_started", false, false, false, false, null, 0, 0, 0, 0, 0, 0, 0, null), "");

        var steps = TeachingContextBuilder.BuildSteps(detail);

        Assert.Equal(TeachingContextBuilder.KindConcept, steps[0].Kind);
        Assert.Equal(TeachingContextBuilder.KindSummary, steps[^1].Kind);
        Assert.Contains(steps, s => s.Kind == TeachingContextBuilder.KindExercise && s.Expected == "cevap");
        Assert.Contains(steps, s => s.Kind == TeachingContextBuilder.KindQuiz && s.QuestionId == 1);
        Assert.Contains("Test Konusu", TeachingContextBuilder.BuildContextText(detail));
    }

    [Fact]
    public void Evaluator_Normalizes_Turkish_Text_And_Flags_Mismatch()
    {
        var correct = TeachingAnswerEvaluator.EvaluateText("  Merhaba Dünya!  ", "merhaba dünya");
        Assert.True(correct.IsCorrect);

        var wrong = TeachingAnswerEvaluator.EvaluateText("42", "cevap");
        Assert.False(wrong.IsCorrect);
        Assert.NotNull(wrong.Misconception);

        var noAnswer = TeachingAnswerEvaluator.EvaluateText("", "cevap");
        Assert.False(noAnswer.IsCorrect);
        Assert.Equal("Cevap verilmedi", noAnswer.Misconception);
    }

    private async Task<(string TopicKey, TopicDetail Detail)> FindTopicWithPracticeAsync()
    {
        var topics = await new TeachingSessionService(_repository).GetTopicsAsync();
        foreach (var topic in topics)
        {
            var detail = await _content.GetTopicAsync(topic.Key);
            if (detail is { Exercises.Count: > 0, Questions.Count: > 0 })
            {
                return (topic.Key, detail);
            }
        }

        throw new InvalidOperationException("Alıştırma ve sorusu olan konu bulunamadı.");
    }
}
