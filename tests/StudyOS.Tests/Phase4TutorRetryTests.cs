using System;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 4 (P4-01/P4-02) — AI öğretmen doğruluğu ve yeniden öğretme döngüsü.
/// Tek test içinde izole senaryolar çalıştırılır: her senaryo öğrenme tablolarını
/// temizler; böylece tam suite'de ek veritabanı/migration yükü oluşturmaz.
/// P4-01: aktif sohbet oturumu yalnızca aynı konu+mod içinde yeniden kullanılır.
/// P4-02: yanlış serbest metin alıştırmasında deterministik retry; quiz akışı
/// ve ustalık kararı değişmez.
/// </summary>
public sealed class Phase4TutorRetryTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;

    public Phase4TutorRetryTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _content = new EducationContentService(_repository);
        new EducationContentSeedService(_repository).SeedAsync().GetAwaiter().GetResult();
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task Phase4_P01_P02_Scenarios()
    {
        await P04_01_SessionSelectionAsync();
        await P04_02_RetryScenariosAsync();
    }

    // ---------------------------------------------------------- P4-01

    private async Task P04_01_SessionSelectionAsync()
    {
        var orchestrator = CreateOrchestrator();

        var first = await orchestrator.AskAsync(new TutorRequest(
            "matematik sorusu", TutorRequest.ModeChat, OfflineTutorProvider.KindName,
            EmptyContext(), TopicKey: "tyt-matematik"));

        var same = await orchestrator.AskAsync(new TutorRequest(
            "devam", TutorRequest.ModeChat, OfflineTutorProvider.KindName,
            EmptyContext(), TopicKey: "tyt-matematik"));
        Assert.Equal(first.SessionId, same.SessionId);

        var otherTopic = await orchestrator.AskAsync(new TutorRequest(
            "ingilizce sorusu", TutorRequest.ModeChat, OfflineTutorProvider.KindName,
            EmptyContext(), TopicKey: "ingilizce-a1"));
        Assert.NotEqual(first.SessionId, otherTopic.SessionId);

        var general = await orchestrator.AskAsync(new TutorRequest(
            "genel soru", TutorRequest.ModeChat, OfflineTutorProvider.KindName,
            EmptyContext()));
        Assert.NotEqual(first.SessionId, general.SessionId);
        Assert.NotEqual(otherTopic.SessionId, general.SessionId);

        var review = await orchestrator.AskAsync(new TutorRequest(
            "tekrar", TutorRequest.ModeReview, OfflineTutorProvider.KindName,
            EmptyContext(), TopicKey: "tyt-matematik"));
        Assert.NotEqual(first.SessionId, review.SessionId);

        // Kullanıcı açıkça aynı oturumu isterse konu filtresi devreye girmez.
        var continued = await orchestrator.AskAsync(new TutorRequest(
            "devam", TutorRequest.ModeChat, OfflineTutorProvider.KindName,
            EmptyContext(), TopicKey: "tyt-matematik", SessionId: first.SessionId));
        Assert.Equal(first.SessionId, continued.SessionId);

        var sessions = await _repository.QueryAsync(
            "SELECT topic_key, mode, status FROM ai_chat_sessions;");
        Assert.Equal(4, sessions.Count);
        Assert.All(sessions, s => Assert.Equal("active", s.Text("status")));
    }

    // ---------------------------------------------------------- P4-02

    private async Task P04_02_RetryScenariosAsync()
    {
        // 1) İlk yanlış cevap aynı adımda kalır ve ipucu verir.
        await ResetLearningTablesAsync();
        var (topicKey, _) = await FindTopicWithPracticeAsync();
        var service = new TeachingSessionService(_repository);
        var (state, _) = await service.StartAsync(topicKey);
        var (currentState, step) = await AdvanceToKindAsync(service, state.Id,
            TeachingContextBuilder.KindExercise);

        var wrong = await service.SubmitAnswerAsync(currentState.Id, "ZZZ-YANLIS-000");
        Assert.False(wrong.IsCorrect);
        Assert.Equal(currentState.Step, wrong.State.Step);
        Assert.NotNull(wrong.NextStep);
        Assert.Equal(step.Index, wrong.NextStep!.Index);
        Assert.Contains("İpucu", wrong.Feedback);

        // 2) İkinci yanlış cevap doğru cevabı gösterir ve dersi ilerletir.
        await ResetLearningTablesAsync();
        (state, _) = await service.StartAsync(topicKey);
        (currentState, step) = await AdvanceToKindAsync(service, state.Id,
            TeachingContextBuilder.KindExercise);

        var firstWrong = await service.SubmitAnswerAsync(currentState.Id, "ZZZ-YANLIS-000");
        Assert.Equal(currentState.Step, firstWrong.State.Step);

        var secondWrong = await service.SubmitAnswerAsync(firstWrong.State.Id, "ZZZ-YANLIS-001");
        Assert.False(secondWrong.IsCorrect);
        Assert.Contains("Doğru cevap", secondWrong.Feedback);
        Assert.True(secondWrong.State.Step > currentState.Step || secondWrong.State.IsCompleted);

        var evaluations = await _repository.QueryAsync(
            """
            SELECT e.is_correct FROM teaching_evaluations e
            JOIN teaching_turns t ON t.id = e.turn_id
            WHERE t.session_id = $id;
            """,
            ("$id", currentState.Id));
        Assert.Equal(2, evaluations.Count);
        Assert.All(evaluations, e => Assert.Equal(0, Convert.ToInt32(e.Number("is_correct"))));

        var correctEvidence = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM mastery_evidence WHERE topic_key = $topic AND event_type = 'correct';",
            ("$topic", topicKey));
        Assert.Equal(0, Convert.ToInt32(correctEvidence[0].Number("n")));

        // 3) Bir yanlışın ardından doğru cevap kanıt yazar ve ilerler.
        await ResetLearningTablesAsync();
        (state, _) = await service.StartAsync(topicKey);
        (currentState, step) = await AdvanceToKindAsync(service, state.Id,
            TeachingContextBuilder.KindExercise);

        var wrongOnce = await service.SubmitAnswerAsync(currentState.Id, "ZZZ-YANLIS-000");
        Assert.Equal(currentState.Step, wrongOnce.State.Step);

        var correct = await service.SubmitAnswerAsync(wrongOnce.State.Id, step.Expected!);
        Assert.True(correct.IsCorrect);
        Assert.True(correct.State.Step > currentState.Step || correct.State.IsCompleted);

        correctEvidence = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM mastery_evidence WHERE topic_key = $topic AND event_type = 'correct';",
            ("$topic", topicKey));
        Assert.True(Convert.ToInt32(correctEvidence[0].Number("n")) >= 1);

        // 4) Quiz yolunda retry yoktur; doğru şık gösterilir ve ders ilerler.
        await ResetLearningTablesAsync();
        (state, _) = await service.StartAsync(topicKey);
        (currentState, step) = await AdvanceToKindAsync(service, state.Id,
            TeachingContextBuilder.KindQuiz);

        var correctOption = (await _repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id;",
            ("$id", step.QuestionId!.Value)))[0].Text("correct_option")!;
        var wrongOption = correctOption == "A" ? "B" : "A";

        var quizResult = await service.SubmitAnswerAsync(currentState.Id, wrongOption);
        Assert.False(quizResult.IsCorrect);
        Assert.Contains(correctOption, quizResult.Feedback);
        Assert.True(quizResult.State.Step > currentState.Step || quizResult.State.IsCompleted);
    }

    // ---------------------------------------------------------- yardımcılar

    private static StudentContext EmptyContext() =>
        new(PendingReviews: 0, OpenTasks: 0, UnmasteredCards: 0, ContentTopics: 0,
            WeakTopics: [], MistakeReasons: []);

    private TutorOrchestrator CreateOrchestrator() =>
        new(_repository,
            new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(new OfflineTutorProvider())),
            new StudentContextService(_repository), _content, new TeachingSessionService(_repository));

    private async Task ResetLearningTablesAsync()
    {
        foreach (var table in new[]
                 {
                     "ai_interactions", "ai_chat_sessions",
                     "teaching_evaluations", "teaching_turns", "teaching_sessions",
                     "mastery_evidence", "learning_activities", "learning_review_items"
                 })
        {
            await _repository.ExecuteAsync($"DELETE FROM {table};");
        }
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

    private async Task<(TeachingSessionState State, TeachingStep Step)> AdvanceToKindAsync(
        TeachingSessionService service, long sessionId, string kind)
    {
        var state = await service.GetStateAsync(sessionId)
                    ?? throw new InvalidOperationException("Oturum bulunamadı.");
        var step = await service.GetCurrentStepAsync(state);
        var guard = 0;

        while (step is null || step.Kind != kind)
        {
            if (++guard > 60) throw new InvalidOperationException($"Adım {kind} bulunamadı.");

            if (step is { ExpectsAnswer: true })
            {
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
                var result = await service.SubmitAnswerAsync(sessionId, answer);
                state = result.State;
                step = result.NextStep;
            }
            else
            {
                var advanced = await service.AdvanceAsync(sessionId);
                state = advanced.State;
                step = advanced.NextStep;
            }
        }

        return (state, step!);
    }
}
