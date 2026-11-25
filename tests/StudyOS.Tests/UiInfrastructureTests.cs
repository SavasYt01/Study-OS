using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class UiInfrastructureTests
{
    [Fact]
    public async Task WindowPreferences_RoundTripUsesTemporaryDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new WindowPreferencesService(temp.Context);

        await service.SaveAsync(new WindowPreferences(1366, 768, false));
        var loaded = await service.LoadAsync();

        Assert.Equal(1366, loaded.Width);
        Assert.Equal(768, loaded.Height);
        Assert.False(loaded.Maximized);
    }

    [Fact]
    public async Task WindowPreferences_SaveSynchronouslyForWindowClosing()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new WindowPreferencesService(temp.Context);

        service.Save(new WindowPreferences(1280, 720, true));
        var loaded = await service.LoadAsync();

        Assert.Equal(1280, loaded.Width);
        Assert.Equal(720, loaded.Height);
        Assert.True(loaded.Maximized);
    }

    [Fact]
    public async Task WindowPreferences_ClampsInvalidStoredSize()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await using var connection = await temp.Context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO app_settings (key, value, updated_at) VALUES ('window_preferences', '{"width":10,"height":20,"maximized":true}', CURRENT_TIMESTAMP);
            """;
        await command.ExecuteNonQueryAsync();

        var loaded = await new WindowPreferencesService(temp.Context).LoadAsync();

        Assert.Equal(1000, loaded.Width);
        Assert.Equal(600, loaded.Height);
        Assert.True(loaded.Maximized);
    }

    [Fact]
    public async Task ModuleViewModel_ReportsEmptyListAndLoadsFormValues()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var definition = ModuleCatalog.All["planner"];
        var viewModel = new ModuleViewModel(definition, new EntityRepository(temp.Context));

        Assert.True(viewModel.IsEmpty);
        await viewModel.LoadAsync();
        Assert.True(viewModel.IsEmpty);

        await new EntityRepository(temp.Context).InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Matematik tekrarı",
            ["status"] = "planned"
        });
        await viewModel.LoadAsync();
        Assert.False(viewModel.IsEmpty);
        Assert.Single(viewModel.Items);
        Assert.Equal("Matematik tekrarı", viewModel.Items[0].DisplayText);

        viewModel.SelectedItem = viewModel.Items[0];
        Assert.Equal("Matematik tekrarı", viewModel.Fields.First(f => f.Key == "title").Value);
    }

    [Fact]
    public async Task LearningHubFeedback_TracksCorrectness_AndDueChoicesComeFromDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new EducationContentService(repository);
        var question = (await service.GetTopicAsync("tyt-mat-01"))!.Questions[0];
        var correct = (await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", question.Id)))[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";

        var rightQuiz = new QuizQuestionViewModel(question, service, () => Task.CompletedTask)
        {
            SelectedChoice = new StudyOS.App.Models.OptionChoice(correct, "doğru")
        };
        await rightQuiz.CheckQuizCommand.ExecuteAsync(null);
        Assert.False(rightQuiz.FeedbackIsError);

        var wrongQuiz = new QuizQuestionViewModel(question, service, () => Task.CompletedTask)
        {
            SelectedChoice = new StudyOS.App.Models.OptionChoice(wrong, "yanlış")
        };
        await wrongQuiz.CheckQuizCommand.ExecuteAsync(null);
        Assert.True(wrongQuiz.FeedbackIsError);

        var review = Assert.Single(await service.GetDueReviewsAsync());
        var due = new DueReviewViewModel(review, service, () => Task.CompletedTask);
        await due.InitializeAsync();
        Assert.Equal(4, due.Choices.Count);
        Assert.Equal(question.OptionA, due.Choices[0].Text);
        Assert.Equal(question.OptionB, due.Choices[1].Text);
    }

    [Fact]
    public async Task LearningHub_TrackChangeLoadsFirstTopicDetail()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new EducationContentService(repository);
        var viewModel = new LearningHubViewModel(service);

        await viewModel.LoadAsync();
        Assert.NotNull(viewModel.Detail);
        Assert.Equal(viewModel.SelectedTopic!.Key, viewModel.Detail!.Key);

        var secondTrack = viewModel.Tracks[1];
        await viewModel.SelectTrackCommand.ExecuteAsync(secondTrack);

        Assert.Equal(secondTrack.Key, viewModel.SelectedTrack!.Key);
        Assert.NotNull(viewModel.SelectedTopic);
        Assert.Equal(secondTrack.Key, viewModel.SelectedTopic.TrackKey);
        Assert.NotNull(viewModel.Detail);
        Assert.Equal(viewModel.SelectedTopic.Key, viewModel.Detail!.Key);
        Assert.Equal(viewModel.SelectedTopic.Title, viewModel.Detail.Title);
    }

    [Fact]
    public async Task WindowPreferences_SaveClampsOutOfRangeValues()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new WindowPreferencesService(temp.Context);

        await service.SaveAsync(new WindowPreferences(10, 20, true));
        var loaded = await service.LoadAsync();

        Assert.Equal(1000, loaded.Width);
        Assert.Equal(600, loaded.Height);
        Assert.True(loaded.Maximized);
    }

    [Fact]
    public async Task AiTutor_LoadHistoryAsync_ShowsPersistedInteractionsSafely()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var first = new AiTutorViewModel(repository) { Prompt = "tekrar sorularım" };
        await first.AskCommand.ExecuteAsync(null);

        var second = new AiTutorViewModel(repository);
        await second.LoadHistoryAsync();

        Assert.Single(second.History);
        Assert.Contains("tekrar sorularım", second.History[0]);
        Assert.False(second.IsBusy);
        Assert.False(second.CanAsk);
        second.Prompt = "Bugünkü tekrarlarım";
        Assert.True(second.CanAsk);
    }

    [Fact]
    public async Task ResourceCatalog_CommandFailureShowsErrorAndStaysRetryable()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new EducationContentService(repository);
        var resource = (await service.GetResourcesAsync(new ResourceFilter()))[0];
        await service.ToggleFavoriteAsync(resource.Id);
        await repository.ExecuteAsync("""
            CREATE TRIGGER fail_unfavorite BEFORE DELETE ON resource_favorites
            BEGIN SELECT RAISE(ABORT, 'test failure'); END;
            """);
        var viewModel = new ResourceCatalogViewModel(service);
        await viewModel.LoadAsync();
        var errorsBefore = (await repository.QueryAsync("SELECT COUNT(*) AS n FROM app_errors;"))[0].Number("n");

        await viewModel.ToggleFavoriteCommand.ExecuteAsync(resource);

        Assert.False(string.IsNullOrWhiteSpace(viewModel.ErrorMessage));
        Assert.Equal(errorsBefore + 1,
            (await repository.QueryAsync("SELECT COUNT(*) AS n FROM app_errors;"))[0].Number("n"));
        Assert.True(viewModel.CanInteract);
    }

    [Fact]
    public void LearningHubXaml_UsesAccessibleColoredFeedback_AndModuleXamlUsesExplicitComboBoxStyle()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var theme = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Resources", "Theme.xaml"));
        var learning = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Views", "LearningHubView.xaml"));
        var module = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Views", "ModuleView.xaml"));
        var dashboard = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Views", "DashboardView.xaml"));
        var analytics = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Views", "AnalyticsView.xaml"));
        var settings = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Views", "SettingsView.xaml"));
        var main = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "ViewModels", "MainViewModel.cs"));
        var onboarding = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "ViewModels", "OnboardingViewModel.cs"));
        var hubCode = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "ViewModels", "LearningHubViewModel.cs"));

        Assert.Contains("FeedbackTextBlockStyle", theme);
        Assert.Contains("ControlTemplate TargetType=\"ComboBox\"", theme);
        Assert.Contains("FeedbackIsError", theme);
        Assert.DoesNotContain("FocusVisualStyle\" Value=\"{x:Null}\"", theme);
        Assert.Contains("Property=\"IsKeyboardFocused\"", theme);
        Assert.Contains("Style=\"{StaticResource FeedbackTextBlockStyle}\"", learning);
        Assert.Contains("AutomationProperties.Name=\"Mini test sonucu\"", learning);
        Assert.Contains("AutomationProperties.Name=\"Tekrar sonucu\"", learning);
        Assert.Contains("Choices[0].Text", learning);
        Assert.Contains("ToggleExerciseSolvedCommand", learning);
        Assert.DoesNotContain("Bu konudaki alıştırmaları çalıştım olarak işaretle", learning);
        Assert.Contains("WatchButtonLabel", learning);
        Assert.Contains("İzleme durumu yalnızca bu kaynağa ait kaydedilir.", learning);
        Assert.DoesNotContain("Content=\"A seçeneği\"", learning);
        Assert.Contains("Style=\"{StaticResource FieldComboBoxStyle}\"", module);
        Assert.Contains("Content=\"{Binding FormActionLabel}\"", module);
        Assert.DoesNotContain("NewCommand", module);
        Assert.Contains("Command=\"{Binding CancelEditCommand}\"", module);
        Assert.Contains("Binding CanCancelEdit", module);
        Assert.Contains("ToggleTaskCommand", dashboard);
        Assert.Contains("HasTodayTasks", dashboard);
        Assert.Contains("HasProgress", dashboard);
        Assert.DoesNotContain("ÖRNEK VERİ", dashboard);
        Assert.DoesNotContain("Örnek veri — işaretleme kaydedilmez.", dashboard);
        Assert.Contains("Binding ShowBar", analytics);
        Assert.Contains("Yedekten geri yükle", settings);
        Assert.DoesNotContain("_ = ", main);
        Assert.DoesNotContain("_ = ", onboarding);
        Assert.DoesNotContain("_ = ", hubCode);
    }

    [Fact]
    public void UnusedPlaceholderPage_IsRemovedFromViewTemplateChain()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var app = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "App.xaml"));
        var main = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "MainWindow.xaml"));

        Assert.DoesNotContain("PlaceholderPageViewModel", app);
        Assert.DoesNotContain("PlaceholderPageView", app);
        Assert.DoesNotContain("GELİŞTİRME AŞAMASINDA", main);
        Assert.False(File.Exists(Path.Combine(root, "src", "StudyOS.App", "ViewModels", "PlaceholderPageViewModel.cs")));
        Assert.False(File.Exists(Path.Combine(root, "src", "StudyOS.App", "Views", "PlaceholderPageView.xaml")));
        Assert.False(File.Exists(Path.Combine(root, "src", "StudyOS.App", "Views", "PlaceholderPageView.xaml.cs")));
    }
}
