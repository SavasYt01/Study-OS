using System.IO;
using StudyOS.App.Data;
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

        var rightQuiz = new QuizQuestionViewModel(question, service, () => { })
        {
            SelectedChoice = new StudyOS.App.Models.OptionChoice(correct, "doğru")
        };
        await rightQuiz.CheckQuizCommand.ExecuteAsync(null);
        Assert.False(rightQuiz.FeedbackIsError);

        var wrongQuiz = new QuizQuestionViewModel(question, service, () => { })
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
    public void LearningHubXaml_UsesAccessibleColoredFeedback_AndModuleXamlUsesExplicitComboBoxStyle()
    {
        var root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var theme = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Resources", "Theme.xaml"));
        var learning = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Views", "LearningHubView.xaml"));
        var module = File.ReadAllText(Path.Combine(root, "src", "StudyOS.App", "Views", "ModuleView.xaml"));

        Assert.Contains("FeedbackTextBlockStyle", theme);
        Assert.Contains("ControlTemplate TargetType=\"ComboBox\"", theme);
        Assert.Contains("FeedbackIsError", theme);
        Assert.Contains("Style=\"{StaticResource FeedbackTextBlockStyle}\"", learning);
        Assert.Contains("AutomationProperties.Name=\"Mini test sonucu\"", learning);
        Assert.Contains("AutomationProperties.Name=\"Tekrar sonucu\"", learning);
        Assert.Contains("Choices[0].Text", learning);
        Assert.Contains("Style=\"{StaticResource FieldComboBoxStyle}\"", module);
        Assert.DoesNotContain("Content=\"A seçeneği\"", learning);
    }
}
