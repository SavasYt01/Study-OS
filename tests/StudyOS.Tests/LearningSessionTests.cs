using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 1: adım adım öğrenme oturumu, seviyeli mini test, seçenek düzeyinde
/// geri bildirim ve türetilmiş beş öğrenme durumu regresyonları.
/// </summary>
public class LearningSessionTests
{
    [Theory]
    [InlineData("not_started", false, false, 0, 0, 0, 0, false, LearningStage.NotStarted)]
    [InlineData("in_progress", true, false, 0, 2, 0, 2, false, LearningStage.Learning)]
    [InlineData("needs_review", true, true, 0, 1, 0, 1, false, LearningStage.NeedsReview)]
    [InlineData("in_progress", true, true, 2, 3, 0, 2, false, LearningStage.Improving)]
    [InlineData("learned", true, true, 1, 1, 1, 1, true, LearningStage.WellLearned)]
    public void ProgressPolicy_DerivesFiveStates(
        string status, bool hasActivity, bool quizSolved, int correctAttempts, int totalAttempts,
        int solvedExercises, int totalExercises, bool videoWatched, LearningStage expected)
    {
        var actual = LearningProgressPolicy.Derive(
            status, hasActivity, quizSolved, correctAttempts, totalAttempts,
            solvedExercises, totalExercises, videoWatched);

        Assert.Equal(expected, actual);
        Assert.False(string.IsNullOrWhiteSpace(LearningProgressPolicy.Label(expected)));
        Assert.False(string.IsNullOrWhiteSpace(LearningProgressPolicy.Description(expected)));
        Assert.False(string.IsNullOrWhiteSpace(LearningProgressPolicy.NextAction(expected)));
    }

    [Fact]
    public void ProgressPolicy_NeedsReviewTakesPrecedence_AndLearnedIsWellLearned()
    {
        Assert.Equal(
            LearningStage.NeedsReview,
            LearningProgressPolicy.Derive("needs_review", true, true, 10, 10, 10, 10, true));
        Assert.Equal(
            LearningStage.WellLearned,
            LearningProgressPolicy.Derive("learned", false, false, 0, 0, 0, 0, false));
    }

    [Theory]
    [InlineData(0, 3, "Kolay")]
    [InlineData(1, 3, "Orta")]
    [InlineData(2, 3, "Zor")]
    [InlineData(0, 1, "Orta")]
    [InlineData(0, 2, "Kolay")]
    [InlineData(1, 2, "Zor")]
    public void QuizLevelPolicy_UsesQuestionOrder(int index, int count, string expected) =>
        Assert.Equal(expected, QuizLevelPolicy.For(index, count));

    [Fact]
    public async Task LearningHub_BuildsTenStepsInRequiredOrder_AndNavigationMarksVisited()
    {
        using var temp = new TempDatabase();
        var (service, _) = await CreateSeededAsync(temp);
        var viewModel = new LearningHubViewModel(service);

        await viewModel.LoadAsync();

        string[] expectedTitles =
        [
            "Giriş", "Kavram", "Anlatım", "Örnek", "Sık hatalar",
            "Uygulama", "Mini test", "Sonuç", "Durum güncelleme", "Sonraki tekrar"
        ];
        Assert.Equal(expectedTitles, viewModel.SessionSteps.Select(step => step.Title));
        Assert.Equal("intro", viewModel.CurrentStepKey);
        Assert.True(viewModel.SessionSteps[0].IsCurrent);
        Assert.False(viewModel.CanGoPrevious);
        Assert.True(viewModel.CanGoNext);

        viewModel.NextStepCommand.Execute(null);

        Assert.Equal("concept", viewModel.CurrentStepKey);
        Assert.True(viewModel.SessionSteps[0].IsComplete);
        Assert.True(viewModel.SessionSteps[1].IsCurrent);
        Assert.True(viewModel.CanGoPrevious);

        viewModel.PreviousStepCommand.Execute(null);

        Assert.Equal("intro", viewModel.CurrentStepKey);
        Assert.True(viewModel.SessionSteps[0].IsCurrent);
    }

    [Fact]
    public async Task LearningHub_QuizAnswer_SetsChoiceLevelFeedbackAndSessionSummary()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var viewModel = new LearningHubViewModel(service);
        await viewModel.LoadAsync();
        await viewModel.SelectTopicCommand.ExecuteAsync(viewModel.Topics.First(topic => topic.Key == "tyt-mat-01"));

        var quiz = viewModel.QuizQuestions[0];
        var correct = (await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", quiz.Question.Id)))[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";
        var wrongChoice = quiz.Choices.Single(choice => choice.Letter == wrong);

        quiz.SelectedChoice = wrongChoice;
        await quiz.CheckQuizCommand.ExecuteAsync(null);

        Assert.True(quiz.IsAnswered);
        Assert.False(quiz.IsCorrect);
        Assert.True(quiz.FeedbackIsError);
        Assert.True(wrongChoice.IsWrongSelection);
        Assert.True(quiz.Choices.Single(choice => choice.Letter == correct).IsCorrect);
        Assert.Contains(correct, wrongChoice.Feedback, StringComparison.Ordinal);
        Assert.Equal(1, viewModel.QuizAnsweredCount);
        Assert.Equal(0, viewModel.QuizCorrectCount);
        Assert.Contains("1/3", viewModel.QuizSummary, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LinkedPersonalTopics_AreReadOnlyAndComeOnlyFromExplicitLinks()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var subjectId = await repository.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik", ["category"] = "TYT", ["sort_order"] = 1
        });
        var topicId = await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["name"] = "Temel Matematik",
            ["status"] = "in_progress",
            ["mastery_percent"] = 42
        });
        await repository.InsertAsync("topic_content_links", new Dictionary<string, object?>
        {
            ["topic_id"] = topicId,
            ["content_topic_key"] = "tyt-mat-01"
        });

        var linked = await service.GetLinkedPersonalTopicsAsync("tyt-mat-01");
        var item = Assert.Single(linked);
        Assert.Equal("Temel Matematik", item.Name);
        Assert.Equal("Çalışılıyor", item.StatusLabel);
        Assert.Equal("%42", item.MasteryLabel);
        Assert.Empty(await service.GetLinkedPersonalTopicsAsync("tyt-mat-02"));
    }

    [Fact]
    public async Task AcademicCoach_ReportsInsufficientData_ThenCollectsReadOnlyReport()
    {
        using var temp = new TempDatabase();
        var (_, repository) = await CreateSeededAsync(temp);
        var coach = new AcademicCoachService(repository);

        var empty = await coach.GetReportAsync();
        Assert.False(empty.HasEnoughData);
        Assert.False(string.IsNullOrWhiteSpace(empty.InsufficientMessage));

        await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = "2026-12-01 10:00:00",
            ["ended_at"] = "2026-12-01 10:20:00",
            ["duration_seconds"] = 1200
        });
        await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = "2026-12-02 10:00:00",
            ["ended_at"] = "2026-12-02 10:10:00",
            ["duration_seconds"] = 600
        });
        await repository.InsertAsync("exam_results", new Dictionary<string, object?>
        {
            ["exam_name"] = "Deneme 1",
            ["exam_type"] = "TYT",
            ["exam_date"] = "2026-12-03",
            ["correct_count"] = 30,
            ["wrong_count"] = 5,
            ["blank_count"] = 5,
            ["net_score"] = 28.75
        });

        // 2 çalışma günü tek başına yetersizdir; deneme kaydı eşiği karşılar.
        var report = await coach.GetReportAsync();
        Assert.True(report.HasEnoughData);
        Assert.NotNull(report.NextStepSummary);
        var examCard = Assert.Single(report.Cards, c => c.Title == "Son deneme değerlendirmesi");
        Assert.True(examCard.HasData);
        Assert.Contains($"net {28.75:0.##}", string.Join(' ', examCard.Items), StringComparison.Ordinal);
    }

    private static async Task<(EducationContentService Service, EntityRepository Repository)> CreateSeededAsync(
        TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return (new EducationContentService(repository), repository);
    }
}
