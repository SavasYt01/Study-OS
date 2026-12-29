using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Xml.Linq;
using StudyOS.App.Converters;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Tek kullanıcı denetiminin P1/P2 bulguları için davranış testleri.</summary>
public class P1P2RegressionTests
{
    [Fact]
    public async Task SeededQuestion_DeleteIsBlockedAndAttemptsSurvive()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var mapped = await repository.QueryAsync("SELECT question_id AS id FROM lesson_quiz_map ORDER BY question_id LIMIT 1;");
        var questionId = mapped[0].Id;
        await repository.ExecuteAsync(
            "INSERT INTO question_attempts (question_id, is_correct) VALUES ($id, 1);", ("$id", questionId));

        var reason = await ModuleDeleteGuards.QuestionAsync(repository, questionId);

        Assert.NotNull(reason);
        Assert.Contains("deneme kaydı", reason, StringComparison.Ordinal);
        Assert.Contains("içerik eşleşmesi", reason, StringComparison.Ordinal);

        var module = new ModuleViewModel(ModuleCatalog.All["questions"], repository, new AcceptConfirmation());
        await module.LoadAsync();
        module.SelectedItem = Assert.Single(module.Items, item => item.Id == questionId);
        await module.DeleteCommand.ExecuteAsync(null);

        Assert.Contains("silinemedi", module.ErrorMessage, StringComparison.Ordinal);
        Assert.Equal(1, await CountAsync(repository, "SELECT COUNT(*) AS n FROM questions WHERE id = $id;", ("$id", questionId)));
        Assert.Equal(1, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_attempts WHERE question_id = $id;", ("$id", questionId)));
        Assert.Contains("Yerleşik", module.SelectedItem.DisplayText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UserQuestion_IsLabeledSeparately_AndCanBeDeletedWithoutHistory()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var id = await repository.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["prompt"] = "Kendi sorum", ["option_a"] = "A", ["option_b"] = "B",
            ["option_c"] = "C", ["option_d"] = "D", ["correct_option"] = "A"
        });
        var module = new ModuleViewModel(ModuleCatalog.All["questions"], repository, new AcceptConfirmation());
        await module.LoadAsync();
        module.SelectedItem = Assert.Single(module.Items, item => item.Id == id);

        Assert.Contains("Kendi sorun", module.SelectedItem.DisplayText, StringComparison.Ordinal);
        Assert.Null(await ModuleDeleteGuards.QuestionAsync(repository, id));

        await module.DeleteCommand.ExecuteAsync(null);

        Assert.Null(module.ErrorMessage);
        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM questions WHERE id = $id;", ("$id", id)));
    }

    [Fact]
    public async Task SetupBanner_LivesOnlyOnDashboard_UntilProfileExists()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        await repository.SetDeferredAsync(true);
        var viewModel = new MainViewModel(repository, temp.Context, new BackupService(temp.Context));
        await viewModel.InitializeAsync();

        Assert.True(viewModel.NeedsSetup);
        Assert.True(viewModel.ShowSetupBanner);

        // Sayfa nesnelerini oluşturmadan gezinme anahtarını değiştirmek yeterli;
        // gerçek WPF görünümleri STA iş parçacığı gerektirir ve burada test edilmez.
        viewModel.CurrentPageKey = "settings";
        Assert.True(viewModel.NeedsSetup);
        Assert.False(viewModel.ShowSetupBanner);

        viewModel.CurrentPageKey = "dashboard";
        Assert.True(viewModel.ShowSetupBanner);

        await new OnboardingService(repository).SaveAsync(new StudentProfile
        {
            GradeLevel = 12, ScopeTyt = true, DailyTargetMinutes = 90
        }, [], []);
        await viewModel.InitializeAsync();

        Assert.False(viewModel.NeedsSetup);
        Assert.False(viewModel.ShowSetupBanner);
    }

    [Fact]
    public async Task Dashboard_UncheckingDoneTask_RestoresPostponedStatus()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await repository.ExecuteAsync("""
            INSERT INTO subjects (id, name, category) VALUES (1, 'Matematik', 'school');
            INSERT INTO study_tasks (id, title, subject_id, planned_start, planned_minutes, status)
                VALUES (1, 'Ertelenmiş görev', 1, date('now', 'localtime'), 25, 'postponed');
            """);
        var dashboard = new DashboardViewModel(repository);
        // Ertelenmiş görevler TodayTasks içinde gösterilmez; komutu gerçek
        // StudyTask nesnesiyle doğrudan çalıştırıyoruz.
        var task = new StudyTask { Id = 1, IsCompleted = false };

        await dashboard.ToggleTaskCommand.ExecuteAsync(task);

        Assert.Equal("done", await ScalarAsync(repository, "SELECT status FROM study_tasks WHERE id = 1;"));

        task = new StudyTask { Id = 1, IsCompleted = true };
        await dashboard.ToggleTaskCommand.ExecuteAsync(task);

        Assert.Equal("postponed", await ScalarAsync(repository, "SELECT status FROM study_tasks WHERE id = 1;"));
        Assert.Equal(0, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM app_settings WHERE key LIKE 'task_status_before_done:%';"));
    }

    [Fact]
    public async Task ExerciseCopyCode_ReportsSuccessAndClipboardFailure()
    {
        var exercise = new LessonExerciseItem(1, "key", "Soru", null, "cevap", "çözüm", false);
        var writer = new RecordingClipboardWriter();
        var viewModel = new ExerciseViewModel(exercise, writer);

        viewModel.CopyCodeCommand.Execute(null);

        Assert.Equal("cevap" + Environment.NewLine + "çözüm", writer.Text);
        Assert.False(viewModel.CopyFeedbackIsError);
        Assert.Contains("panoya kopyalandı", viewModel.CopyFeedback, StringComparison.OrdinalIgnoreCase);

        var failing = new ExerciseViewModel(exercise, new ThrowingClipboardWriter());
        failing.CopyCodeCommand.Execute(null);

        Assert.True(failing.CopyFeedbackIsError);
        Assert.Contains("Panoya kopyalanamadı", failing.CopyFeedback, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Settings_LoadBackupAndProfileEdit_UseRealCommands()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        var viewModel = new SettingsViewModel(repository, new BackupService(temp.Context), new AcceptConfirmation());
        var editRequested = false;
        viewModel.RequestEditProfile += () => editRequested = true;

        await viewModel.LoadAsync();
        Assert.Contains("Henüz profil yok", viewModel.Summary, StringComparison.Ordinal);
        viewModel.EditProfileCommand.Execute(null);
        Assert.True(editRequested);

        await viewModel.BackupCommand.ExecuteAsync(null);
        Assert.False(string.IsNullOrWhiteSpace(viewModel.LastBackupPath));
        Assert.True(File.Exists(viewModel.LastBackupPath!));
        Assert.Null(viewModel.ErrorMessage);

        viewModel.IsBusy = true;
        Assert.False(viewModel.CanInteract);
        Assert.False(viewModel.BackupCommand.CanExecute(null));
    }

    [Fact]
    public async Task Settings_ProfileActionLabel_FollowsProfileExistence()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new StudentProfileRepository(temp.Context);
        var viewModel = new SettingsViewModel(repository, new BackupService(temp.Context), new AcceptConfirmation());

        await viewModel.LoadAsync();
        Assert.Equal("Kurulumu başlat", viewModel.ProfileActionLabel);

        await repository.SaveAsync(new StudentProfile
        {
            DisplayName = "Test",
            GradeLevel = 12
        }, [], []);
        await viewModel.LoadAsync();

        Assert.Equal("Profili düzenle", viewModel.ProfileActionLabel);
    }

    [Fact]
    public async Task ResourceCatalog_FiltersClearFavoritesAndStatus_UpdateFromDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var viewModel = new ResourceCatalogViewModel(new EducationContentService(repository));

        await viewModel.LoadAsync();

        var expectedCount = EducationContentCatalog.Resources.Count;
        Assert.Equal(expectedCount, viewModel.Resources.Count);
        Assert.Contains($"{expectedCount} kaynak listeleniyor", viewModel.StatusMessage, StringComparison.Ordinal);

        viewModel.Subject = "İngilizce";
        await viewModel.ApplyFiltersCommand.ExecuteAsync(null);

        Assert.NotEmpty(viewModel.Resources);
        Assert.All(viewModel.Resources, resource => Assert.Equal("İngilizce", resource.Subject));

        await viewModel.ClearFiltersCommand.ExecuteAsync(null);
        Assert.Equal(expectedCount, viewModel.Resources.Count);

        var resource = viewModel.Resources[0];
        await viewModel.ToggleFavoriteCommand.ExecuteAsync(resource);
        viewModel.FavoritesOnly = true;
        await viewModel.ApplyFiltersCommand.ExecuteAsync(null);
        Assert.Contains(viewModel.Resources, item => item.Id == resource.Id);
        Assert.Null(viewModel.ErrorMessage);
    }

    [Fact]
    public async Task SeededTopics_HaveNonEmptyNarrativeFields()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();

        var rows = await repository.QueryAsync("""
            SELECT stable_key, summary, objectives, prerequisites FROM content_topics;
            """);

        Assert.Equal(EducationContentCatalog.Topics.Count, rows.Count);
        foreach (var row in rows)
        {
            Assert.False(string.IsNullOrWhiteSpace(row.Text("summary")), row.Text("stable_key"));
            Assert.False(string.IsNullOrWhiteSpace(row.Text("objectives")), row.Text("stable_key"));
            Assert.False(string.IsNullOrWhiteSpace(row.Text("prerequisites")), row.Text("stable_key"));
        }
        Assert.All(EducationContentCatalog.Topics, topic =>
        {
            Assert.False(string.IsNullOrWhiteSpace(topic.Title));
            Assert.False(string.IsNullOrWhiteSpace(topic.Summary));
            Assert.False(string.IsNullOrWhiteSpace(topic.Objectives));
            Assert.False(string.IsNullOrWhiteSpace(topic.Prerequisites));
        });
    }

    [Fact]
    public void AppXamlFiles_AreWellFormedXml()
    {
        var files = Directory.EnumerateFiles(TestPaths.AppFile(), "*.xaml", SearchOption.AllDirectories)
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .Where(path => !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}", StringComparison.Ordinal))
            .ToList();

        Assert.NotEmpty(files);
        foreach (var file in files)
        {
            var document = XDocument.Load(file);
            Assert.NotNull(document.Root);
        }
    }

    [Fact]
    public void CriticalViews_HaveStableAutomationIds()
    {
        Dictionary<string, string[]> expected = new()
        {
            ["MainWindow.xaml"] = ["SetupBanner", "SetupComplete"],
            ["Views/DashboardView.xaml"] = ["ToggleSession", "ResetRecoveredSession", "ToggleTask", "StartTaskSession"],
            ["Views/PlannerView.xaml"] = ["PreviousWeek", "ThisWeek", "NextWeek", "PreviewReplan", "ReplanMessage", "ReplanSuggestion", "ApplyReplan", "RejectReplan"],
            ["Views/ModuleView.xaml"] = ["ArchiveItem", "RestoreItem", "DeleteItem", "SaveModuleItem", "CancelModuleEdit", "RefreshModule"],
            ["Views/LearningHubView.xaml"] = ["QuizChoices", "CheckQuiz", "SaveErrorReason", "TopicNote", "SaveTopicNote", "ExerciseCopyCode", "StartPlacement", "CheckPlacement"],
            ["Views/ResourceCatalogView.xaml"] = ["ResourceSearch", "ResourceSubjectFilter", "FavoritesOnly", "ApplyResourceFilters", "ClearResourceFilters", "OpenResource", "ToggleResourceFavorite"],
            ["Views/SettingsView.xaml"] = ["ProfileEdit", "CreateBackup", "RestoreBackup"],
            ["Views/OnboardingWindow.xaml"] = ["SetupDefer", "SetupBack", "SetupNext", "SetupSave"]
        };

        foreach (var (relativePath, ids) in expected)
        {
            var parts = relativePath.Split('/');
            var source = File.ReadAllText(TestPaths.AppFile(parts));
            foreach (var id in ids)
            {
                Assert.Contains($"AutomationProperties.AutomationId=\"{id}\"", source,
                    StringComparison.Ordinal);
            }
        }
    }

    [Fact]
    public void XamlFacingViewModelProperties_StillExist()
    {
        Dictionary<Type, string[]> expected = new()
        {
            [typeof(MainViewModel)] =
            ["NeedsSetup", "ShowSetupBanner", "CurrentPageKey", "NavigateCommand"],
            [typeof(DashboardViewModel)] =
            ["TodayTasks", "RhythmLabel", "ToggleSessionCommand", "ResetRecoveredSessionCommand", "ToggleTaskCommand", "StartTaskSessionCommand"],
            [typeof(PlannerViewModel)] =
            ["WeekStart", "ShowPreview", "ReplanMessage", "Suggestions", "CanApplyReplan",
             "PreviewReplanCommand", "ApplyReplanCommand", "RejectReplanCommand"],
            [typeof(ModuleViewModel)] =
            ["Items", "Fields", "SelectedItem", "ErrorMessage", "StatusMessage", "DeleteLabel",
             "ArchiveCommand", "RestoreCommand", "DeleteCommand", "AddCommand", "CancelEditCommand", "LoadCommand"],
            [typeof(LearningHubViewModel)] =
            ["Topics", "SelectedTopic", "QuizQuestions", "Exercises", "Note", "ReviewButtonLabel", "SelectTrackCommand", "SaveNoteCommand"],
            [typeof(ExerciseViewModel)] = ["Exercise", "CopyFeedback", "CopyFeedbackIsError", "CopyCodeCommand"],
            [typeof(ResourceCatalogViewModel)] =
            ["Resources", "Subjects", "Topics", "FavoritesOnly", "StatusMessage",
             "ApplyFiltersCommand", "ClearFiltersCommand", "ToggleFavoriteCommand", "OpenResourceCommand"],
            [typeof(SettingsViewModel)] =
            ["Summary", "LastBackupPath", "CanInteract", "LoadCommand", "BackupCommand", "RestoreCommand", "EditProfileCommand"],
            [typeof(AnalyticsViewModel)] = ["Metrics", "HasLoaded", "ErrorMessage", "LoadCommand"]
        };

        foreach (var (viewModelType, properties) in expected)
        {
            foreach (var name in properties)
            {
                Assert.True(viewModelType.GetProperty(name) is not null,
                    $"{viewModelType.Name}.{name} XAML binding hedefi bulunamadı.");
            }
        }
    }

    [Theory]
    [InlineData(true, "Genişlet")]
    [InlineData(false, "Daralt")]
    public void BoolToStringConverter_ConvertsAndNeverWritesBack(bool value, string expected)
    {
        var converter = new BoolToStringConverter();

        Assert.Equal(expected, converter.Convert(value, typeof(string), null!, CultureInfo.InvariantCulture));
        Assert.Same(Binding.DoNothing, converter.ConvertBack("Daralt", typeof(bool), null!, CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData(true, 64d)]
    [InlineData(false, 248d)]
    public void BoolToGridLengthConverter_ConvertsAndNeverWritesBack(bool value, double expected)
    {
        var converter = new BoolToGridLengthConverter();

        var length = (GridLength)converter.Convert(value, typeof(GridLength), null!, CultureInfo.InvariantCulture);
        Assert.Equal(expected, length.Value);
        Assert.Same(Binding.DoNothing, converter.ConvertBack(length, typeof(bool), null!, CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData("dashboard", "planner", "Inactive")]
    [InlineData("planner", "planner", "Active")]
    [InlineData("", "planner", "Inactive")]
    public void ActiveNavConverter_ConvertsAndNeverWritesBack(string current, string key, string expected)
    {
        var converter = new ActiveNavConverter();

        Assert.Equal(expected, converter.Convert([current, key], typeof(string), null!, CultureInfo.InvariantCulture));
        var back = converter.ConvertBack("Active", [typeof(string), typeof(string)], null!, CultureInfo.InvariantCulture);
        Assert.Equal(2, back.Length);
        Assert.All(back, item => Assert.Same(Binding.DoNothing, item));
    }

    [Theory]
    [InlineData(true, Visibility.Collapsed)]
    [InlineData(false, Visibility.Visible)]
    public void InverseBoolToVisibilityConverter_RoundTrips(bool value, Visibility expected)
    {
        var converter = new InverseBoolToVisibilityConverter();

        Assert.Equal(expected, converter.Convert(value, typeof(Visibility), null!, CultureInfo.InvariantCulture));
        Assert.Equal(value, converter.ConvertBack(expected, typeof(bool), null!, CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void InverseBoolConverter_RoundTrips(bool value, bool expected)
    {
        var converter = new InverseBoolConverter();

        Assert.Equal(expected, converter.Convert(value, typeof(bool), null!, CultureInfo.InvariantCulture));
        Assert.Equal(value, converter.ConvertBack(expected, typeof(bool), null!, CultureInfo.InvariantCulture));
    }

    [Theory]
    [InlineData(true, false, Visibility.Collapsed)]
    [InlineData(false, false, Visibility.Visible)]
    [InlineData(false, true, Visibility.Collapsed)]
    public void EmptyStateVisibilityConverter_ConvertBackIsReadOnly(bool hasItems, bool busy, Visibility expected)
    {
        var converter = new EmptyStateVisibilityConverter();

        Assert.Equal(expected, converter.Convert([hasItems, busy], typeof(Visibility), null!, CultureInfo.InvariantCulture));
        var back = converter.ConvertBack(expected, [typeof(bool), typeof(bool)], null!, CultureInfo.InvariantCulture);
        Assert.All(back, item => Assert.Same(Binding.DoNothing, item));
    }

    private static async Task<long> CountAsync(
        EntityRepository repository, string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await repository.QueryAsync(sql, parameters);
        return Convert.ToInt64(rows.Count == 0 ? 0 : rows[0].Values.First().Value);
    }

    private static async Task<object?> ScalarAsync(EntityRepository repository, string sql)
    {
        var rows = await repository.QueryAsync(sql);
        return rows.Count == 0 ? null : rows[0].Values.First().Value;
    }

    private sealed class AcceptConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => true;
    }

    private sealed class RecordingClipboardWriter : IClipboardWriter
    {
        public string? Text { get; private set; }

        public void SetText(string text) => Text = text;
    }

    private sealed class ThrowingClipboardWriter : IClipboardWriter
    {
        public void SetText(string text) => throw new InvalidOperationException("pano kapalı");
    }
}
