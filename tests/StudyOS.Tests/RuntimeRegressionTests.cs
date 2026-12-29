using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using StudyOS.App;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

[Collection("WPF")]
public sealed class RuntimeRegressionTests
{
    [Fact]
    public async Task MixedQuizTrackSelector_SelectsAllTracksAfterSetup()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var viewModel = new MixedQuizViewModel(
            new QuestionBankService(repository), new EducationContentService(repository));
        await viewModel.LoadSetupAsync();

        WpfTestRuntime.Run(() =>
        {
            var view = new MixedQuizView { DataContext = viewModel };
            var window = new Window { Content = view, Width = 1200, Height = 800 };
            try
            {
                window.Show();
                view.Measure(new Size(1200, 800));
                view.Arrange(new Rect(0, 0, 1200, 800));
                view.UpdateLayout();

                var selector = Descendants(view).OfType<ComboBox>().Single(combo =>
                    AutomationProperties.GetAutomationId(combo) == "MixedQuizTrackSelect");

                Assert.Equal(string.Empty, viewModel.SelectedTrackKey);
                Assert.Equal(string.Empty, selector.SelectedValue?.ToString());
                var selected = Assert.IsType<MixedQuizTrackOption>(selector.SelectedItem);
                Assert.Equal(string.Empty, selected.Key);
                Assert.StartsWith("Tüm rotalar", selected.Label, StringComparison.Ordinal);
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Theory]
    [InlineData(500)]
    [InlineData(360)]
    [InlineData(320)]
    public async Task PlanDayHeader_DoesNotOverlapAtNarrowWidth(int width)
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var viewModel = new PlanViewModel(new EntityRepository(temp.Context));
        await viewModel.LoadAsync();

        WpfTestRuntime.Run(() =>
        {
            LayoutState.Current.Update(width);
            var window = new Window
            {
                Width = width,
                Height = 700,
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
                Content = new PlanView { DataContext = viewModel }
            };
            try
            {
                window.Show();
                var view = (PlanView)window.Content;
                view.UpdateLayout();

                var addButton = Descendants(view).OfType<Button>().First(button => Equals(button.Content, "+"));
                var header = VisualTreeHelper.GetParent(addButton) as Grid;
                Assert.NotNull(header);
                var dayContent = header.Children.OfType<StackPanel>().Single(panel => Grid.GetColumn(panel) == 0);

                var contentRight = dayContent.TranslatePoint(new Point(dayContent.ActualWidth, 0), header).X;
                var buttonLeft = addButton.TranslatePoint(new Point(0, 0), header).X;
                Assert.True(contentRight <= buttonLeft + 1,
                    $"Gün içeriği {contentRight:F1}px, + butonu {buttonLeft:F1}px konumunda; üst üste binme var.");
            }
            finally
            {
                window.Close();
                LayoutState.Current.Update(LayoutState.DefaultWidth);
            }
        });
    }

    [Theory]
    [InlineData(700)]
    [InlineData(500)]
    [InlineData(400)]
    public async Task BillyBottomActions_StayInsideViewport(int height)
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var viewModel = new AiTutorViewModel(repository, new EducationContentService(repository));

        WpfTestRuntime.Run(() =>
        {
            var view = new BillyView { DataContext = viewModel };
            var window = new Window
            {
                Width = 1200,
                Height = height,
                WindowStyle = WindowStyle.None,
                ShowInTaskbar = false,
                Content = view
            };
            try
            {
                window.Show();
                view.Measure(new Size(1200, height));
                view.Arrange(new Rect(0, 0, 1200, height));
                view.UpdateLayout();

                foreach (var content in new[] { "Soru sor", "Yanıt isteğini iptal et" })
                {
                    var button = Descendants(view).OfType<Button>().First(candidate => Equals(candidate.Content, content));
                    var top = button.TransformToAncestor(view).Transform(new Point(0, 0)).Y;
                    var bottom = top + button.ActualHeight;
                    Assert.True(top >= -1 && bottom <= view.ActualHeight + 1,
                        $"{content}: üst={top:F1}, alt={bottom:F1}, viewport={view.ActualHeight:F1}.");
                }
            }
            finally
            {
                window.Close();
            }
        });
    }

    [Theory]
    [InlineData(1000, 64, false)]
    [InlineData(1180, 248, false)]
    [InlineData(1480, 248, false)]
    [InlineData(1480, 64, true)]
    public async Task MainWindow_Settings_KeepsSidebarVisible(int width, double expectedSidebarWidth, bool collapsed)
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var viewModel = new MainViewModel(
            new StudentProfileRepository(temp.Context), temp.Context, new BackupService(temp.Context));
        await viewModel.InitializeAsync();
        viewModel.IsSidebarCollapsed = collapsed;

        WpfTestRuntime.Run(() =>
        {
            var navigation = viewModel.NavigateCommand.ExecuteAsync("settings");
            Assert.True(navigation.Wait(TimeSpan.FromSeconds(20)), "Ayarlar gezinmesi zaman aşımına uğradı.");

            LayoutState.Current.Update(width);
            var window = new MainWindow
            {
                DataContext = viewModel,
                Width = width,
                Height = 800,
                WindowState = WindowState.Normal
            };
            try
            {
                window.Show();
                window.UpdateLayout();

                var shell = Assert.IsType<Grid>(window.Content);
                var sidebar = Assert.Single(shell.Children.OfType<Border>());
                Assert.Equal(Visibility.Visible, sidebar.Visibility);
                Assert.True(sidebar.ActualWidth > 0 && sidebar.ActualHeight > 0,
                    $"Sidebar görünmüyor: {sidebar.ActualWidth}x{sidebar.ActualHeight}.");
                Assert.Equal(expectedSidebarWidth, sidebar.ActualWidth, 1);

                var host = Assert.IsType<ContentControl>(window.FindName("PageHost"));
                Assert.IsType<SettingsView>(host.Content);

                var settingsButton = Descendants(sidebar).OfType<Button>()
                    .Single(button => Equals(button.CommandParameter, "settings"));
                Assert.True(settingsButton.IsVisible);
                Assert.True(settingsButton.ActualWidth > 0 && settingsButton.ActualHeight > 0,
                    "Ayarlar menü düğmesi görünmez veya sıfır boyutlu.");

                foreach (var button in Descendants(sidebar).OfType<Button>().Where(button => button.IsVisible))
                {
                    var left = button.TranslatePoint(new Point(0, 0), sidebar).X;
                    Assert.True(left >= -1 && left + button.ActualWidth <= sidebar.ActualWidth + 1,
                        $"Menü butonu sidebar dışına taşmış: {left:F1}+{button.ActualWidth:F1}/{sidebar.ActualWidth:F1}.");
                }
            }
            finally
            {
                window.Close();
                LayoutState.Current.Update(LayoutState.DefaultWidth);
            }
        });
    }

    private static IEnumerable<DependencyObject> Descendants(DependencyObject root)
    {
        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(root); index++)
        {
            var child = VisualTreeHelper.GetChild(root, index);
            yield return child;
            foreach (var descendant in Descendants(child)) yield return descendant;
        }
    }
}
