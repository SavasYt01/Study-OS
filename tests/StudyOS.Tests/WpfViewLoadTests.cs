using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using StudyOS.App;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

public sealed class WpfViewLoadTests
{
    [Fact]
    public void CriticalViews_LoadXamlWithApplicationResourcesOnStaThread()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var app = new StudyOS.App.App();
                app.InitializeComponent();
                FrameworkElement[] views =
                [
                    new MainWindow(),
                    new DashboardView(),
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
                    new MindGymView(),
                    new HabitsPanelView(),
                    new RemindersPanelView(),
                    new OnboardingWindow()
                ];

                Assert.Equal(21, views.Length);
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });

        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();

        if (failure is not null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
