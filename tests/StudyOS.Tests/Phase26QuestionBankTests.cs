using System;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P26 — Soru bankası / Karma Test: gerçek katalog sorularından rastgele,
/// teksiz test seti seçimi (rota filtresi, yalnız çözülmemiş filtresi, sayaç
/// kırpma) ve test akışının question_attempts kaydına yansıması.
/// </summary>
public sealed class Phase26QuestionBankTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public void Dispose() => _temp.Dispose();

    private async Task<EntityRepository> CreateSeededRepositoryAsync()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repository = new EntityRepository(_temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return repository;
    }

    [Fact]
    public async Task GetTrackOptions_ReturnsRealTracksWithQuestionCounts()
    {
        var repository = await CreateSeededRepositoryAsync();
        var bank = new QuestionBankService(repository);

        var options = await bank.GetTrackOptionsAsync();

        Assert.NotEmpty(options);
        Assert.All(options, o =>
        {
            Assert.False(string.IsNullOrWhiteSpace(o.Key));
            Assert.False(string.IsNullOrWhiteSpace(o.Title));
            Assert.True(o.QuestionCount > 0);
        });
        Assert.Equal(options.Count, options.Select(o => o.Key).Distinct().Count());

        // Toplam, rotaya bağlı gerçek soru sayısıyla birebir eşleşir.
        var rows = await repository.QueryAsync("SELECT COUNT(*) AS c FROM lesson_quiz_map;");
        Assert.Equal((int)rows[0].Number("c"), options.Sum(o => o.QuestionCount));
    }

    [Fact]
    public async Task GetRandomQuestions_ReturnsRequestedCountOfUniqueRealQuestions()
    {
        var repository = await CreateSeededRepositoryAsync();
        var bank = new QuestionBankService(repository);

        var questions = await bank.GetRandomQuestionsAsync(10);

        Assert.Equal(10, questions.Count);
        Assert.Equal(10, questions.Select(q => q.Id).Distinct().Count());
        Assert.All(questions, q =>
        {
            Assert.False(string.IsNullOrWhiteSpace(q.Prompt));
            Assert.False(string.IsNullOrWhiteSpace(q.OptionA));
            Assert.False(string.IsNullOrWhiteSpace(q.OptionD));
            Assert.Contains(q.CorrectOption, new[] { "A", "B", "C", "D" });
            Assert.False(string.IsNullOrWhiteSpace(q.TopicKey));
            Assert.False(string.IsNullOrWhiteSpace(q.TopicTitle));
            Assert.False(string.IsNullOrWhiteSpace(q.TrackKey));
            Assert.False(string.IsNullOrWhiteSpace(q.TrackTitle));
        });
    }

    [Fact]
    public async Task GetRandomQuestions_TrackFilter_OnlyReturnsThatTrack()
    {
        var repository = await CreateSeededRepositoryAsync();
        var bank = new QuestionBankService(repository);
        var track = (await bank.GetTrackOptionsAsync()).First(t => t.QuestionCount >= 3);

        var questions = await bank.GetRandomQuestionsAsync(3, trackKey: track.Key);

        Assert.Equal(3, questions.Count);
        Assert.All(questions, q => Assert.Equal(track.Key, q.TrackKey));
    }

    [Fact]
    public async Task GetRandomQuestions_CountIsClampedToBankLimits()
    {
        var repository = await CreateSeededRepositoryAsync();
        var bank = new QuestionBankService(repository);

        var tooMany = await bank.GetRandomQuestionsAsync(1000);
        var tooFew = await bank.GetRandomQuestionsAsync(0);

        Assert.True(tooMany.Count <= QuestionBankService.MaxCount);
        Assert.True(tooFew.Count >= QuestionBankService.MinCount);
    }

    [Fact]
    public async Task GetRandomQuestions_OnlyUnanswered_ExcludesCorrectlyAnswered()
    {
        var repository = await CreateSeededRepositoryAsync();
        var bank = new QuestionBankService(repository);
        var content = new EducationContentService(repository);

        var target = (await bank.GetRandomQuestionsAsync(1, trackKey: null)).Single();
        await content.AnswerQuizAsync(target.Id, target.CorrectOption);

        // Aynı kapsam için SQL'deki beklenen "çözülmemiş" sayısıyla karşılaştır.
        var trackOptions = await bank.GetTrackOptionsAsync();
        var track = trackOptions.First(t => t.Key == target.TrackKey);
        var expectedRows = await repository.QueryAsync(
            """
            SELECT COUNT(*) AS c
            FROM questions q
            JOIN lesson_quiz_map m ON m.question_id = q.id
            JOIN content_topics t ON t.stable_key = m.topic_key
            JOIN content_tracks tr ON tr.stable_key = t.track_key
            WHERE tr.stable_key = $track
              AND NOT EXISTS (SELECT 1 FROM question_attempts a
                              WHERE a.question_id = q.id AND a.is_correct = 1);
            """,
            ("$track", target.TrackKey));
        var expected = Math.Min((int)expectedRows[0].Number("c"), QuestionBankService.MaxCount);

        var unanswered = await bank.GetRandomQuestionsAsync(
            QuestionBankService.MaxCount, trackKey: target.TrackKey, onlyUnanswered: true);

        Assert.Equal(expected, unanswered.Count);
        Assert.DoesNotContain(unanswered, q => q.Id == target.Id);

        // Filtre kapatıldığında kapsam aynı büyüklüğe döner (sayaç artmaz).
        var all = await bank.GetRandomQuestionsAsync(
            QuestionBankService.MaxCount, trackKey: target.TrackKey, onlyUnanswered: false);
        Assert.True(all.Count >= unanswered.Count);
        Assert.Equal(Math.Min(track.QuestionCount, QuestionBankService.MaxCount), all.Count);
    }

    [Fact]
    public async Task MixedQuizViewModel_LoadSetup_ListsTracksAndReadiness()
    {
        var repository = await CreateSeededRepositoryAsync();
        var viewModel = CreateViewModel(repository);

        await viewModel.LoadSetupCommand.ExecuteAsync(null);

        Assert.False(viewModel.IsBusy);
        Assert.True(viewModel.HasQuestions);
        Assert.Null(viewModel.ErrorMessage);
        Assert.True(viewModel.TrackOptions.Count >= 2);
        Assert.Equal("", viewModel.TrackOptions[0].Key);
        Assert.True(viewModel.TrackOptions[0].QuestionCount > 0);
        Assert.Contains("hazır", viewModel.SetupStatus);
    }

    [Fact]
    public async Task MixedQuizViewModel_CorrectAnswer_RecordsAttemptAndScores()
    {
        var repository = await CreateSeededRepositoryAsync();
        var viewModel = CreateViewModel(repository);
        var before = await CountAttemptsAsync(repository);

        await viewModel.LoadSetupCommand.ExecuteAsync(null);
        await viewModel.StartCommand.ExecuteAsync(null);

        Assert.True(viewModel.IsQuizVisible);
        Assert.False(viewModel.IsSetupVisible);
        Assert.NotNull(viewModel.CurrentQuestion);
        Assert.Equal("Soru 1 / " + 10, viewModel.ProgressLabel);

        await viewModel.AnswerCommand.ExecuteAsync(viewModel.CurrentQuestion!.CorrectOption);

        Assert.True(viewModel.IsAnswered);
        Assert.True(viewModel.WasCorrect);
        Assert.Equal(1, viewModel.CorrectCount);
        Assert.Equal(0, viewModel.WrongCount);
        Assert.Contains("Doğru", viewModel.FeedbackText);
        Assert.Equal("Correct", OptionStateFor(viewModel, viewModel.CurrentQuestion.CorrectOption));
        Assert.Equal(before + 1, await CountAttemptsAsync(repository));
    }

    [Fact]
    public async Task MixedQuizViewModel_WrongAnswer_CountsWrongAndShowsCorrectOption()
    {
        var repository = await CreateSeededRepositoryAsync();
        var viewModel = CreateViewModel(repository);

        await viewModel.LoadSetupCommand.ExecuteAsync(null);
        await viewModel.StartCommand.ExecuteAsync(null);

        var question = viewModel.CurrentQuestion!;
        var wrong = question.CorrectOption == "A" ? "B" : "A";
        await viewModel.AnswerCommand.ExecuteAsync(wrong);

        Assert.True(viewModel.IsAnswered);
        Assert.False(viewModel.WasCorrect);
        Assert.Equal(0, viewModel.CorrectCount);
        Assert.Equal(1, viewModel.WrongCount);
        Assert.Contains("Yanlış", viewModel.FeedbackText);
        Assert.Contains(question.CorrectOption, viewModel.FeedbackText);
        Assert.Equal("Correct", OptionStateFor(viewModel, question.CorrectOption));
        Assert.Equal("Wrong", OptionStateFor(viewModel, wrong));
    }

    [Fact]
    public async Task MixedQuizViewModel_SecondClickOnSameQuestion_IsIgnored()
    {
        var repository = await CreateSeededRepositoryAsync();
        var viewModel = CreateViewModel(repository);
        var before = await CountAttemptsAsync(repository);

        await viewModel.LoadSetupCommand.ExecuteAsync(null);
        await viewModel.StartCommand.ExecuteAsync(null);

        var question = viewModel.CurrentQuestion!;
        await viewModel.AnswerCommand.ExecuteAsync(question.CorrectOption);
        await viewModel.AnswerCommand.ExecuteAsync(
            question.CorrectOption == "A" ? "B" : "A");

        Assert.Equal(1, viewModel.CorrectCount);
        Assert.Equal(0, viewModel.WrongCount);
        Assert.Equal(before + 1, await CountAttemptsAsync(repository));
    }

    [Fact]
    public async Task MixedQuizViewModel_FinishesThroughAllQuestions_ReachesResult()
    {
        var repository = await CreateSeededRepositoryAsync();
        var viewModel = CreateViewModel(repository);
        await viewModel.LoadSetupCommand.ExecuteAsync(null);
        // Tek soruluk test: akışın bitişi deterministik olur.
        viewModel.SelectedCount = 1;

        await viewModel.StartCommand.ExecuteAsync(null);

        Assert.True(viewModel.IsQuizVisible);
        Assert.Equal("Soru 1 / 1", viewModel.ProgressLabel);

        await viewModel.AnswerCommand.ExecuteAsync(viewModel.CurrentQuestion!.CorrectOption);
        viewModel.NextCommand.Execute(null);

        Assert.True(viewModel.IsResultVisible);
        Assert.False(viewModel.IsQuizVisible);
        Assert.Contains("%", viewModel.ResultLabel);
        Assert.Equal(1, viewModel.CorrectCount);
        Assert.Equal(0, viewModel.WrongCount);
        Assert.Equal("1 doğru · 0 yanlış", viewModel.ScoreLabel);
    }

    [Fact]
    public async Task MixedQuizViewModel_EmptyBank_ShowsGuidanceWithoutCrash()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repository = new EntityRepository(_temp.Context);
        var viewModel = CreateViewModel(repository);

        await viewModel.LoadSetupCommand.ExecuteAsync(null);
        await viewModel.StartCommand.ExecuteAsync(null);

        Assert.False(viewModel.HasQuestions);
        Assert.False(viewModel.IsQuizVisible);
        Assert.NotNull(viewModel.ErrorMessage);
        Assert.Contains("Soru bankası boş", viewModel.SetupStatus);
    }

    [Fact]
    public async Task MainViewModel_MixedQuizNav_ExistsAndNavigates()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        var viewModel = new MainViewModel(
            repository, temp.Context, new BackupService(temp.Context));
        await viewModel.InitializeAsync();

        var allKeys = viewModel.WorkspaceNavItems.Select(i => i.Key)
            .Concat(viewModel.OtherNavItems.Select(i => i.Key))
            .Concat(viewModel.ContentNavItems.Select(i => i.Key))
            .Concat(viewModel.GrowthNavItems.Select(i => i.Key))
            .Concat(viewModel.PrimaryNavItems.Select(i => i.Key))
            .ToList();
        Assert.Contains("mixed-quiz", allKeys);

        WpfTestRuntime.Run(() =>
        {
            var navigation = viewModel.NavigateCommand.ExecuteAsync("mixed-quiz");
            Assert.True(navigation.Wait(TimeSpan.FromSeconds(20)),
                "Karma Test gezinmesi zaman aşımına uğradı.");
        });

        Assert.Equal("mixed-quiz", viewModel.CurrentPageKey);
        Assert.Equal("Karma Test", viewModel.CurrentPageTitle);
        Assert.IsType<MixedQuizView>(viewModel.CurrentPage);
    }

    private static MixedQuizViewModel CreateViewModel(EntityRepository repository) =>
        new(new QuestionBankService(repository), new EducationContentService(repository));

    private static string OptionStateFor(MixedQuizViewModel viewModel, string option) => option switch
    {
        "A" => viewModel.OptionAState,
        "B" => viewModel.OptionBState,
        "C" => viewModel.OptionCState,
        _ => viewModel.OptionDState,
    };

    private static async Task<int> CountAttemptsAsync(EntityRepository repository)
    {
        var rows = await repository.QueryAsync("SELECT COUNT(*) AS c FROM question_attempts;");
        return (int)rows[0].Number("c");
    }
}
