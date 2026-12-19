using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 21 (P21-02) — ölçme-first başlangıç seviyesi.
/// Kabul: performansa göre rota değişir (doğru → learned + sıradaki konu;
/// yanlış → tekrar akışı ve tekrar önerisi).
/// </summary>
public class Phase21PlacementTests
{
    private static async Task<EntityRepository> CreateSeededRepositoryAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return repository;
    }

    /// <summary>Yalnız şema: özel rotalar katalog olmadan izole test edilir.</summary>
    private static async Task<EntityRepository> CreateSchemaOnlyRepositoryAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return new EntityRepository(temp.Context);
    }

    [Fact]
    public async Task Placement_LoadsTrackTopicsInOrder_WithHonestStates()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);

        var topics = await content.GetTopicsAsync("tyt-matematik");
        Assert.True(topics.Count >= 3);

        var test = await new PlacementService(repository, content).GetPlacementAsync("tyt-matematik");

        Assert.Equal("TYT Matematik", test.TrackTitle);
        Assert.Equal(topics.Select(topic => topic.Key), test.Items.Select(item => item.TopicKey));
        Assert.All(test.Items, item =>
        {
            Assert.Equal(PlacementState.Ready, item.State);
            Assert.True(item.IsAnswerable);
            Assert.NotNull(item.Question);
        });
        Assert.Equal(test.Items.Count, test.ReadyCount);
        Assert.Contains("konu ölçülecek", test.SummaryLabel, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Placement_CorrectAnswer_MarksLearned_AndWritesPlacementHistory()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);
        var placement = new PlacementService(repository, content);
        var topics = await content.GetTopicsAsync("tyt-matematik");
        var first = topics[0];

        var test = await placement.GetPlacementAsync("tyt-matematik");
        var item = test.Items[0];
        var correct = item.Question!.CorrectOption;

        var result = await placement.AnswerAsync(first.Key, item.Question.Id, correct);

        Assert.True(result.IsCorrect);
        Assert.True(result.TopicLearned);
        Assert.Contains("öğrenildi", result.Message, StringComparison.OrdinalIgnoreCase);

        Assert.Equal("learned", await StatusAsync(repository, first.Key));
        Assert.Equal(1, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM review_history WHERE topic_key = $key AND action = 'placement';",
            ("$key", first.Key)));
        Assert.Equal(1, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM question_attempts WHERE question_id = $id AND is_correct = 1;",
            ("$id", item.Question.Id)));
    }

    [Fact]
    public async Task Placement_WrongAnswer_EntersReviewFlow_AndRouteTurnsToReview()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);
        var placement = new PlacementService(repository, content);
        var topics = await content.GetTopicsAsync("tyt-matematik");
        var first = topics[0];

        var test = await placement.GetPlacementAsync("tyt-matematik");
        var item = test.Items[0];
        var wrong = WrongLetter(item.Question!.CorrectOption);

        var result = await placement.AnswerAsync(first.Key, item.Question.Id, wrong);

        Assert.False(result.IsCorrect);
        Assert.False(result.TopicLearned);
        Assert.Contains("tekrar listesine", result.Message, StringComparison.Ordinal);

        Assert.Equal("needs_review", await StatusAsync(repository, first.Key));
        Assert.True(await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM learning_review_items WHERE topic_key = $key AND is_mastered = 0;",
            ("$key", first.Key)) > 0);
        Assert.True(await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM question_errors WHERE COALESCE(is_mastered, 0) = 0;") > 0);
        Assert.Equal(1, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM review_history WHERE topic_key = $key AND action = 'quiz_wrong';",
            ("$key", first.Key)));

        // Rota tekrar tarafına döner: öneri artık "yeni konu" değil, tekrar nedeni taşır.
        var recommendation = await new RecommendationService(repository).GetRecommendationAsync();
        Assert.NotNull(recommendation);
        Assert.Equal(first.Key, recommendation!.TopicKey);
        Assert.Contains("tekrar", recommendation.Reason, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Placement_SkipsLearnedAndInReviewTopics()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);
        var placement = new PlacementService(repository, content);
        var topics = await content.GetTopicsAsync("tyt-matematik");

        await content.SetTopicStatusAsync(topics[0].Key, "learned");
        var secondQuestionId = await FirstQuestionIdAsync(repository, topics[1].Key);
        var secondCorrect = await CorrectOptionAsync(repository, secondQuestionId);
        await content.AnswerQuizAsync(secondQuestionId, WrongLetter(secondCorrect));

        var test = await placement.GetPlacementAsync("tyt-matematik");

        Assert.Equal(PlacementState.AlreadyLearned, test.Items[0].State);
        Assert.False(test.Items[0].IsAnswerable);
        Assert.Contains("zaten öğrenildi", test.Items[0].Note, StringComparison.Ordinal);
        Assert.Equal(PlacementState.InReview, test.Items[1].State);
        Assert.False(test.Items[1].IsAnswerable);
        Assert.Contains("tekrar kaydı", test.Items[1].Note, StringComparison.Ordinal);
        Assert.Equal(PlacementState.Ready, test.Items[2].State);
        Assert.True(test.Items[2].IsAnswerable);
        Assert.Equal(topics.Count - 2, test.ReadyCount);
        Assert.Equal(topics.Count - 2, test.Items.Count(item => item.IsAnswerable));

        // Kapsam dışı konuya cevap kaydı reddedilir; durum değiştirilmez.
        var firstQuestionId = await FirstQuestionIdAsync(repository, topics[0].Key);
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            placement.AnswerAsync(topics[0].Key, firstQuestionId, "A"));
        Assert.Equal("learned", await StatusAsync(repository, topics[0].Key));
    }

    [Fact]
    public async Task Placement_RejectsQuestionFromAnotherTopic()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);
        var placement = new PlacementService(repository, content);
        var topics = await content.GetTopicsAsync("tyt-matematik");
        var firstQuestionId = await FirstQuestionIdAsync(repository, topics[0].Key);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            placement.AnswerAsync(topics[1].Key, firstQuestionId, "A"));

        Assert.Contains("bağlı değil", exception.Message, StringComparison.Ordinal);
        Assert.Equal("not_started", await StatusAsync(repository, topics[1].Key));
    }

    [Fact]
    public async Task Placement_NoQuestionTopic_ShowsHonestNote_AndNeverMarksLearned()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSchemaOnlyRepositoryAsync(temp);
        await SeedTrackWithoutQuestionsAsync(repository, "place-empty");
        var content = new EducationContentService(repository);

        var test = await new PlacementService(repository, content).GetPlacementAsync("place-empty");

        Assert.Equal(2, test.Items.Count);
        Assert.All(test.Items, item =>
        {
            Assert.Equal(PlacementState.NoQuestion, item.State);
            Assert.False(item.IsAnswerable);
            Assert.Null(item.Question);
            Assert.Contains("soru yok", item.Note, StringComparison.Ordinal);
        });
        Assert.Equal(0, test.ReadyCount);
        Assert.Equal("Ölçülecek konu yok.", test.SummaryLabel);
        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM topic_progress;"));
    }

    [Fact]
    public async Task Placement_CorrectAnswer_ChangesRoute_ToNextUnlockedTopic()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSchemaOnlyRepositoryAsync(temp);
        await SeedPlacementTrackAsync(repository, "place-r");
        var content = new EducationContentService(repository);
        var placement = new PlacementService(repository, content);
        var prerequisites = new PrerequisiteService(repository);

        // Rota başlangıcı: yalnızca ilk konu önerilebilir (ikincisi önkoşul kilitli).
        var before = await new RecommendationService(repository).GetRecommendationAsync();
        Assert.NotNull(before);
        Assert.Equal("place-r-1", before!.TopicKey);
        Assert.True((await prerequisites.ResolveTrackAsync("place-r"))["place-r-2"].IsLocked);

        var test = await placement.GetPlacementAsync("place-r");
        var item = test.Items[0];
        var result = await placement.AnswerAsync("place-r-1", item.Question!.Id, item.Question.CorrectOption);

        Assert.True(result.TopicLearned);

        // Performansa göre rota değişir: sıradaki konu önerilir ve kilidi kalkar.
        var after = await new RecommendationService(repository).GetRecommendationAsync();
        Assert.NotNull(after);
        Assert.Equal("place-r-2", after!.TopicKey);
        Assert.False((await prerequisites.ResolveTrackAsync("place-r"))["place-r-2"].IsLocked);
    }

    [Fact]
    public async Task LearningHub_StartPlacement_BuildsQuestions_AndCorrectAnswerRefreshesRoute()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var viewModel = new LearningHubViewModel(new EducationContentService(repository), repository);

        await viewModel.LoadAsync();
        var track = viewModel.Tracks.First(candidate => candidate.Key == "tyt-matematik");
        await viewModel.SelectTrackCommand.ExecuteAsync(track);
        await viewModel.StartPlacementCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasPlacementQuestions);
        Assert.Equal(viewModel.Topics.Count, viewModel.PlacementQuestions.Count);
        Assert.Contains("konu ölçülecek", viewModel.PlacementSummaryLabel, StringComparison.Ordinal);

        var item = viewModel.PlacementQuestions[0];
        Assert.True(item.IsAnswerable);
        var correctLetter = item.Item.Question!.CorrectOption;
        item.SelectedChoice = item.Choices.First(choice => choice.Letter == correctLetter);

        await item.SubmitCommand.ExecuteAsync(null);

        Assert.True(item.IsAnswered);
        Assert.True(item.IsCorrect);
        Assert.Contains("öğrenildi", item.Feedback, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("learned",
            viewModel.Topics.First(topic => topic.Key == item.Item.TopicKey).Status);
        Assert.Equal(1, viewModel.TrackLearnedCount);
        Assert.Contains("konu öğrenildi", viewModel.TrackSummaryLabel, StringComparison.Ordinal);
    }

    [Fact]
    public void LearningHubView_Xaml_ExposesPlacementPanelBindings()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LearningHubView.xaml"));

        Assert.Contains("StartPlacementCommand", xaml, StringComparison.Ordinal);
        Assert.Contains("PlacementQuestions", xaml, StringComparison.Ordinal);
        Assert.Contains("PlacementSummaryLabel", xaml, StringComparison.Ordinal);
        Assert.Contains("AutomationProperties.AutomationId=\"StartPlacement\"", xaml, StringComparison.Ordinal);
        Assert.Contains("AutomationProperties.AutomationId=\"CheckPlacement\"", xaml, StringComparison.Ordinal);
        Assert.Contains("AutomationProperties.Name=\"Ölçme sonucu\"", xaml, StringComparison.Ordinal);
    }

    private static string WrongLetter(string correctOption) =>
        correctOption == "A" ? "B" : "A";

    private static async Task<string> StatusAsync(EntityRepository repository, string topicKey)
    {
        var rows = await repository.QueryAsync(
            "SELECT status FROM topic_progress WHERE topic_key = $key;", ("$key", topicKey));
        return rows.Count == 0 ? "not_started" : rows[0].Text("status") ?? "not_started";
    }

    private static async Task<int> CountAsync(EntityRepository repository, string sql,
        params (string Name, object? Value)[] parameters)
    {
        var rows = await repository.QueryAsync(sql, parameters);
        return Convert.ToInt32(rows[0].Number("n"));
    }

    private static async Task<long> FirstQuestionIdAsync(EntityRepository repository, string topicKey)
    {
        var rows = await repository.QueryAsync(
            "SELECT question_id FROM lesson_quiz_map WHERE topic_key = $key ORDER BY sort_order LIMIT 1;",
            ("$key", topicKey));
        Assert.NotEmpty(rows);
        return Convert.ToInt64(rows[0].Number("question_id"));
    }

    private static async Task<string> CorrectOptionAsync(EntityRepository repository, long questionId)
    {
        var rows = await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id;", ("$id", questionId));
        Assert.NotEmpty(rows);
        return rows[0].Text("correct_option") ?? "";
    }

    /// <summary>Sorusuz iki konulu özel rota (dürüst "soru yok" durumu için).</summary>
    private static async Task SeedTrackWithoutQuestionsAsync(EntityRepository repository, string trackKey)
    {
        await repository.InsertAsync("content_tracks", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey,
            ["title"] = trackKey,
            ["description"] = "Faz 21 placement test rotası"
        });
        for (var index = 1; index <= 2; index++)
        {
            await repository.InsertAsync("content_topics", new Dictionary<string, object?>
            {
                ["stable_key"] = $"{trackKey}-{index}",
                ["track_key"] = trackKey,
                ["title"] = $"Konu {index}",
                ["prerequisites"] = "",
                ["sort_order"] = index
            });
        }
    }

    /// <summary>
    /// İki konulu özel rota: birinci konuda gerçek quiz sorusu var, ikincisinin
    /// önkoşul metni birinci konunun başlığını adlandırır (Faz 21 P21-01 kuralı).
    /// </summary>
    private static async Task SeedPlacementTrackAsync(EntityRepository repository, string trackKey)
    {
        await repository.InsertAsync("content_tracks", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey,
            ["title"] = trackKey,
            ["description"] = "Faz 21 placement rota testi"
        });
        await repository.InsertAsync("content_topics", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey + "-1",
            ["track_key"] = trackKey,
            ["title"] = "Temel",
            ["prerequisites"] = "",
            ["sort_order"] = 1
        });
        await repository.InsertAsync("content_topics", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey + "-2",
            ["track_key"] = trackKey,
            ["title"] = "İleri",
            ["prerequisites"] = "Temel",
            ["sort_order"] = 2
        });
        await InsertQuestionAsync(repository, trackKey + "-1", "2 + 2 kaçtır?", "B");
    }

    private static async Task<long> InsertQuestionAsync(
        EntityRepository repository, string topicKey, string prompt, string correctOption)
    {
        var questionId = await repository.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["prompt"] = prompt,
            ["option_a"] = "3",
            ["option_b"] = "4",
            ["option_c"] = "5",
            ["option_d"] = "6",
            ["correct_option"] = correctOption,
            ["explanation"] = "2 + 2 = 4."
        });
        await repository.InsertAsync("lesson_quiz_map", new Dictionary<string, object?>
        {
            ["question_id"] = questionId,
            ["topic_key"] = topicKey,
            ["sort_order"] = 1
        });
        return questionId;
    }
}
