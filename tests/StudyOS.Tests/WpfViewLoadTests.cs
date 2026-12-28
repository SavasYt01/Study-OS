using System.Windows;
using StudyOS.App;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

[Collection("WPF")]
public sealed class WpfViewLoadTests
{
    [Fact]
    public void CriticalViews_LoadXamlWithApplicationResourcesOnStaThread()
    {
        WpfTestRuntime.Run(() =>
        {
            FrameworkElement[] views =
            [
                new MainWindow(),
                new DashboardView(),
                new LearningHubView(),
                new SettingsView(),
                new SorbilCenterView(),
                new ModuleView(),
                new PlannerView(),
                new PlanView(),
                new AnalyticsView(),
                new AiTutorView(),
                new ResourceCatalogView(),
                new AchievementsView(),
                new FocusView(),
                new WrongBookView(),
                new EnglishHubView(),
                new SoftwareLearningView(),
                new PdfWorkspaceView(),
                new CourseCenterView(),
                new NotesView(),
                new ReadingView(),
                new LearningHomeView(),
                new CourseCatalogView(),
                new CourseDetailView(),
                new LessonView(),
                new BillyView(),
                new SearchView(),
                new HelpView(),
                new ToolsView(),
                new MindGymView(),
                new HabitsPanelView(),
                new RemindersPanelView(),
                new OnboardingWindow(),
                new DownloadsView(),
                new MixedQuizView()
            ];

            Assert.Equal(34, views.Length);
            var cardStyle = (Style)Application.Current.Resources["CardStyle"];
            Assert.NotNull(cardStyle.BasedOn);
            var heroStyle = (Style)Application.Current.Resources["HeroCardStyle"];
            Assert.NotNull(heroStyle.BasedOn);
        });
    }
}
