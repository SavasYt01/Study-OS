using System.Linq;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 4 — Hata örüntüleri, uyarlanabilir zorluk ve ders sonu raporu.
/// Tüm çıktılar gerçek <c>teaching_evaluations</c> kayıtlarından üretilir.
/// </summary>
public class Phase4AdaptiveTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;
    private readonly string _topicKey;

    public Phase4AdaptiveTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        new EducationContentSeedService(_repository).SeedAsync().GetAwaiter().GetResult();
        _topicKey = _repository.QueryAsync(
            "SELECT stable_key FROM content_topics WHERE content_status = 'ready' ORDER BY stable_key LIMIT 1;")
            .GetAwaiter().GetResult()[0].Text("stable_key")!;
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task Recommended_Difficulty_Is_Based_On_Recorded_Answers()
    {
        var service = new TeachingSessionService(_repository);
        Assert.Equal("standard", await service.GetRecommendedDifficultyAsync(_topicKey));

        await SeedSessionAnswersAsync(correctCount: 1, wrongCount: 3);
        Assert.Equal("easy", await service.GetRecommendedDifficultyAsync(_topicKey));

        await ClearAnswersAsync();
        await SeedSessionAnswersAsync(correctCount: 5, wrongCount: 0);
        Assert.Equal("hard", await service.GetRecommendedDifficultyAsync(_topicKey));

        await ClearAnswersAsync();
        await SeedSessionAnswersAsync(correctCount: 2, wrongCount: 1);
        Assert.Equal("standard", await service.GetRecommendedDifficultyAsync(_topicKey));
    }

    [Fact]
    public async Task Misconceptions_Are_Aggregated_Per_Topic_And_Label()
    {
        await SeedSessionAnswersAsync(correctCount: 0, wrongCount: 2,
            misconception: "İşlem/sayı hatası");
        await SeedSessionAnswersAsync(correctCount: 0, wrongCount: 1,
            misconception: "İşlem/sayı hatası");
        await SeedSessionAnswersAsync(correctCount: 0, wrongCount: 1,
            misconception: "Kavram hatası");

        var service = new TeachingSessionService(_repository);
        var summary = await service.GetMisconceptionsAsync(_topicKey);

        Assert.Equal(2, summary.Count);
        Assert.Equal("İşlem/sayı hatası", summary[0].Label);
        Assert.Equal(3, summary[0].Count);
        Assert.Equal(_topicKey, summary[0].TopicKey);
        Assert.Equal("Kavram hatası", summary[1].Label);
    }

    [Fact]
    public async Task Misconception_Summary_Is_Empty_When_No_Evidence()
    {
        var service = new TeachingSessionService(_repository);
        Assert.Empty(await service.GetMisconceptionsAsync(_topicKey));
    }

    [Fact]
    public async Task Projection_Exposes_Misconceptions_From_Single_Point()
    {
        await SeedSessionAnswersAsync(correctCount: 0, wrongCount: 1, misconception: "Eksik/kısa cevap");
        var projection = new LearningProjectionService(_repository);

        var summary = await projection.GetMisconceptionsAsync(_topicKey);

        var item = Assert.Single(summary);
        Assert.Equal("Eksik/kısa cevap", item.Label);
    }

    [Fact]
    public async Task Report_Includes_Recommended_Difficulty_And_Mastery()
    {
        var service = new TeachingSessionService(_repository);
        var (state, _) = await service.StartAsync(_topicKey, difficulty: "easy");

        var guard = 0;
        while (state.IsActive && guard++ < 40)
        {
            var step = await service.GetCurrentStepAsync(state);
            Assert.NotNull(step);
            if (!step!.ExpectsAnswer)
            {
                state = (await service.AdvanceAsync(state.Id)).State;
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

            state = (await service.SubmitAnswerAsync(state.Id, answer)).State;
        }

        Assert.True(state.IsCompleted);
        Assert.Contains("önerilen zorluk", state.Report);
        Assert.Contains("Ustalık", state.Report);
    }

    private async Task ClearAnswersAsync()
    {
        await _repository.ExecuteAsync("DELETE FROM teaching_evaluations;");
        await _repository.ExecuteAsync("DELETE FROM teaching_turns;");
        await _repository.ExecuteAsync("DELETE FROM teaching_sessions;");
    }

    private async Task SeedSessionAnswersAsync(
        int correctCount, int wrongCount, string? misconception = null)
    {
        var sessionId = await _repository.InsertAsync("teaching_sessions", new Dictionary<string, object?>
        {
            ["session_key"] = "test:" + Guid.NewGuid().ToString("N"),
            ["topic_key"] = _topicKey,
            ["mode"] = "guided",
            ["difficulty"] = "standard",
            ["status"] = "completed",
            ["step"] = 1,
            ["total_steps"] = 1,
            ["report"] = ""
        });

        for (var i = 0; i < correctCount + wrongCount; i++)
        {
            var isCorrect = i < correctCount;
            var turnId = await _repository.InsertAsync("teaching_turns", new Dictionary<string, object?>
            {
                ["session_id"] = sessionId,
                ["turn_index"] = i,
                ["role"] = "student",
                ["content"] = "cevap " + i,
                ["step_kind"] = "exercise"
            });
            await _repository.InsertAsync("teaching_evaluations", new Dictionary<string, object?>
            {
                ["turn_id"] = turnId,
                ["is_correct"] = isCorrect ? 1 : 0,
                ["score"] = isCorrect ? 1 : 0,
                ["feedback"] = isCorrect ? "doğru" : "yanlış",
                ["misconception"] = isCorrect ? null : misconception
            });
        }
    }
}
