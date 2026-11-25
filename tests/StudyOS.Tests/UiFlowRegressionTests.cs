using System.Globalization;
using System.IO;
using System.Windows;
using StudyOS.App.Converters;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>UI akışlarında daha önce görülen tekrar eden menü, tutarsız daraltma,
/// sabit seçenek indeksi ve hata sonrası checkbox sapması regresyonları.</summary>
public class UiFlowRegressionTests
{
    private static string RepoRoot =>
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));

    private static async Task<MainViewModel> CreateMainViewModelAsync(TempDatabase temp, bool withProfile)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        if (withProfile)
        {
            await repository.SaveAsync(new StudentProfile
            {
                DisplayName = "Test",
                ScopeSchool = false,
                ScopeTyt = true,
                ScopeAyt = false,
                ScopeEnglish = true,
                ScopeCoding = true
            }, [], []);
        }

        var viewModel = new MainViewModel(repository, temp.Context, new BackupService(temp.Context));
        await viewModel.InitializeAsync();
        return viewModel;
    }

    private static List<NavigationItem> AllMenuItems(MainViewModel viewModel) =>
    [
        .. viewModel.PrimaryNavItems,
        .. viewModel.WorkspaceNavItems,
        .. viewModel.ContentNavItems,
        .. viewModel.GrowthNavItems,
        .. viewModel.OtherNavItems
    ];

    private static void AssertMenuKeysAreUnique(MainViewModel viewModel)
    {
        var keys = AllMenuItems(viewModel).Select(item => item.Key).ToList();
        Assert.Equal(keys.Count, keys.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Contains("dashboard", keys);
        Assert.Contains("planner", keys);
        Assert.Contains("learning-hub", keys);
        Assert.Contains("english", keys);
        Assert.Contains("coding", keys);
        Assert.Contains("ai", keys);
        Assert.Contains("library", keys);
    }

    [Fact]
    public async Task PrimaryNavAndWorkspaceMenu_ShowEachKeyOnlyOnce()
    {
        using var temp = new TempDatabase();
        var viewModel = await CreateMainViewModelAsync(temp, withProfile: true);

        Assert.True(viewModel.HasRecommended);
        Assert.False(viewModel.ShowAllModules);
        AssertMenuKeysAreUnique(viewModel);

        viewModel.ToggleAllModulesCommand.Execute(null);

        Assert.True(viewModel.ShowAllModules);
        AssertMenuKeysAreUnique(viewModel);
    }

    [Fact]
    public async Task ActiveNavConverter_MarksExactlyOneUniqueMenuItemActive()
    {
        using var temp = new TempDatabase();
        var viewModel = await CreateMainViewModelAsync(temp, withProfile: true);
        var converter = new ActiveNavConverter();
        var items = AllMenuItems(viewModel);

        viewModel.CurrentPageKey = "CODING";

        var active = items.Where(item =>
            (string)converter.Convert(
                [viewModel.CurrentPageKey, item.Key], typeof(string), null!, CultureInfo.InvariantCulture) == "Active").ToList();
        Assert.Single(active);
        Assert.Equal("coding", active[0].Key, ignoreCase: true);
        Assert.Equal("Inactive", converter.Convert(
            [null!, "dashboard"], typeof(string), null!, CultureInfo.InvariantCulture));
    }

    [Fact]
    public async Task SidebarToggle_LabelGlyphAndTooltipFollowCollapsedState()
    {
        using var temp = new TempDatabase();
        var viewModel = await CreateMainViewModelAsync(temp, withProfile: false);

        Assert.Equal("Daralt", viewModel.SidebarToggleLabel);
        Assert.Equal("⇤", viewModel.SidebarToggleGlyph);
        Assert.Contains("daralt", viewModel.SidebarToggleTooltip, StringComparison.OrdinalIgnoreCase);

        viewModel.ToggleSidebarCommand.Execute(null);

        Assert.True(viewModel.IsSidebarCollapsed);
        Assert.Equal("Genişlet", viewModel.SidebarToggleLabel);
        Assert.Equal("⇥", viewModel.SidebarToggleGlyph);
        Assert.Contains("genişlet", viewModel.SidebarToggleTooltip, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("Genişlet", new BoolToStringConverter().Convert(
            true, typeof(string), null!, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void ActionButtonStyles_ShowTheSameKeyboardFocusRingAsNavButtonStyle()
    {
        var theme = File.ReadAllText(Path.Combine(RepoRoot, "src", "StudyOS.App", "Resources", "Theme.xaml"));

        foreach (var styleKey in new[] { "PrimaryActionButtonStyle", "SecondaryActionButtonStyle", "NavButtonStyle" })
        {
            var start = theme.IndexOf($"x:Key=\"{styleKey}\"", StringComparison.Ordinal);
            Assert.True(start >= 0, $"{styleKey} bulunamadı.");
            var end = theme.IndexOf("</Style>", start, StringComparison.Ordinal);
            Assert.True(end > start, $"{styleKey} kapanışı bulunamadı.");
            var block = theme[start..end];

            Assert.Contains("Property=\"IsKeyboardFocused\" Value=\"True\"", block);
            Assert.Contains("TargetName=\"Bd\" Property=\"BorderBrush\" Value=\"{StaticResource AccentBrush}\"", block);
            Assert.Contains("TargetName=\"Bd\" Property=\"BorderThickness\" Value=\"2\"", block);
        }
    }

    private static LearningReviewItem CreateReview(string key, long questionId) => new(
        key, "wrong_question", "test-topic", "Test konusu", questionId, "Soru metni", "Bilinmiyor", null,
        1, 0, DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), false, null, null);

    [Fact]
    public async Task DueReview_WithoutFourChoices_DoesNotOfferEmptyAnswerButtons()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var service = new EducationContentService(repository);

        var missing = new DueReviewViewModel(CreateReview("question:999999", 999999), service, () => Task.CompletedTask);
        await missing.InitializeAsync();

        Assert.Empty(missing.Choices);
        Assert.False(missing.CanAnswerQuestion);
        Assert.True(missing.HasChoiceLoadError);
        Assert.Contains("dört seçeneği", missing.ChoiceLoadMessage, StringComparison.Ordinal);
        Assert.False(missing.AnswerCommand.CanExecute("A"));
        Assert.True(missing.ShowRatings);

        await new EducationContentSeedService(repository).SeedAsync();
        var question = (await service.GetTopicAsync("tyt-mat-01"))!.Questions[0];
        var valid = new DueReviewViewModel(
            CreateReview($"question:{question.Id}", question.Id), service, () => Task.CompletedTask);
        await valid.InitializeAsync();

        Assert.Equal(4, valid.Choices.Count);
        Assert.True(valid.CanAnswerQuestion);
        Assert.False(valid.HasChoiceLoadError);
        Assert.False(valid.ShowRatings);
        Assert.True(valid.AnswerCommand.CanExecute("A"));

        await repository.ExecuteAsync(
            "UPDATE questions SET option_a = '', option_b = '', option_c = '', option_d = '' WHERE id = $id;",
            ("$id", question.Id));
        var blank = new DueReviewViewModel(
            CreateReview($"question:{question.Id}-blank", question.Id), service, () => Task.CompletedTask);
        await blank.InitializeAsync();

        Assert.Empty(blank.Choices);
        Assert.False(blank.CanAnswerQuestion);
        Assert.True(blank.HasChoiceLoadError);
        Assert.False(blank.AnswerCommand.CanExecute("A"));
        Assert.True(blank.ShowRatings);
    }

    [Fact]
    public async Task Dashboard_ToggleFailure_RestoresCheckboxStateAndStaysBusyAware()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO subjects (id, name, category) VALUES (1, 'Matematik', 'school');
            INSERT INTO study_tasks (id, title, subject_id, planned_start, planned_minutes, status)
                VALUES (1, 'Gerçek görev', 1, date('now', 'localtime'), 25, 'planned');
            CREATE TRIGGER fail_task_toggle BEFORE UPDATE ON study_tasks
            BEGIN SELECT RAISE(ABORT, 'test failure'); END;
            """);
        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();
        var task = Assert.Single(dashboard.TodayTasks);
        Assert.False(task.IsCompleted);

        await dashboard.ToggleTaskCommand.ExecuteAsync(task);

        Assert.False(task.IsCompleted);
        Assert.Contains("Görev durumu güncellenemedi", dashboard.ErrorMessage, StringComparison.Ordinal);
        Assert.False(dashboard.IsBusy);
        Assert.True(dashboard.CanToggleTask);

        dashboard.IsBusy = true;
        Assert.False(dashboard.CanToggleTask);
        Assert.False(dashboard.ToggleTaskCommand.CanExecute(task));
    }

    [Fact]
    public void EmptyStateVisibilityConverter_HidesEmptyMessagesUntilLoadingFinishes()
    {
        var converter = new EmptyStateVisibilityConverter();

        Assert.Equal(Visibility.Visible, converter.Convert(
            [false, false], typeof(Visibility), null!, CultureInfo.InvariantCulture));
        Assert.Equal(Visibility.Collapsed, converter.Convert(
            [false, true], typeof(Visibility), null!, CultureInfo.InvariantCulture));
        Assert.Equal(Visibility.Collapsed, converter.Convert(
            [true, false], typeof(Visibility), null!, CultureInfo.InvariantCulture));
        Assert.Equal(Visibility.Visible, converter.Convert(
            [0, false], typeof(Visibility), null!, CultureInfo.InvariantCulture));
        Assert.Equal(Visibility.Visible, converter.Convert(
            [Array.Empty<string>(), false], typeof(Visibility), null!, CultureInfo.InvariantCulture));
        Assert.Equal(Visibility.Collapsed, converter.Convert(
            [new[] { "kayıt" }, false], typeof(Visibility), null!, CultureInfo.InvariantCulture));
    }

    [Fact]
    public void TargetViews_WireBusyIndicatorsEmptyStatesAndItemBasedChoices()
    {
        var main = File.ReadAllText(Path.Combine(RepoRoot, "src", "StudyOS.App", "MainWindow.xaml"));
        var dashboard = File.ReadAllText(Path.Combine(RepoRoot, "src", "StudyOS.App", "Views", "DashboardView.xaml"));
        var learning = File.ReadAllText(Path.Combine(RepoRoot, "src", "StudyOS.App", "Views", "LearningHubView.xaml"));

        Assert.Contains("Uygulama hazırlanıyor…", main);
        Assert.Contains("SidebarToggleGlyph", main);
        Assert.Contains("SidebarToggleTooltip", main);
        Assert.Contains("SidebarToggleLabel", main);
        Assert.Contains("WorkspaceNavItems", main);
        Assert.Contains("ContentNavItems", main);
        Assert.Contains("GrowthNavItems", main);
        Assert.Contains("OtherNavItems", main);

        Assert.Contains("Genel bakış yükleniyor…", dashboard);
        Assert.Contains("IsIndeterminate=\"True\"", dashboard);
        Assert.Contains("CanToggleTask", dashboard);
        Assert.Contains("HasTodayTasks", dashboard);
        Assert.Contains("HasProgress", dashboard);
        Assert.Contains("MultiBinding Converter=\"{StaticResource EmptyStateVisibility}\"", dashboard);

        Assert.Contains("İçerik yükleniyor…", learning);
        Assert.Contains("ItemsSource=\"{Binding Choices}\"", learning);
        Assert.Contains("HasChoiceLoadError", learning);
        Assert.Contains("Tekrar bekleyen kayıt yok", learning);
        Assert.Contains("Henüz kayıtlı tekrar geçmişi yok", learning);
        Assert.Contains("MultiBinding Converter=\"{StaticResource EmptyStateVisibility}\"", learning);
        Assert.Contains("İzleme durumu yalnızca bu kaynağa ait kaydedilir.", learning);
        Assert.Contains("konunun durumu", learning);
    }
}
