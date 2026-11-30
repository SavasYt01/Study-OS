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
                    new AnalyticsView(),
                    new AiTutorView(),
                    new ResourceCatalogView(),
                    new AchievementsView(),
                    new FocusView(),
                    new OnboardingWindow()
                ];

                Assert.Equal(10, views.Length);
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
