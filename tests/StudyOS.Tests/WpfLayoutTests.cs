using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using StudyOS.App;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using StudyOS.App.Views;
using Xunit;

namespace StudyOS.Tests;

[Collection("WPF")]
public sealed class WpfLayoutTests
{
    [Fact]
    public async Task LearningViews_LayoutAtDesktopAndMinimumWidthWithoutDisabledHorizontalOverflow()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await new EducationContentSeedService(entities).SeedAsync();
        var content = new EducationContentService(entities);

        var home = new LearningHomeViewModel(
            content,
            new RecommendationService(entities),
            new LearningActivityService(entities),
            entities);
        await home.LoadAsync();

        var catalog = new CourseCatalogViewModel(content);
        await catalog.LoadAsync();

        var learning = new LearningHubViewModel(content, entities);
        await learning.LoadAsync();
        var billy = new AiTutorViewModel(entities, content);
        var lesson = new LessonViewModel(learning, billy);
        var main = new MainViewModel(
            new StudentProfileRepository(temp.Context),
            temp.Context,
            new BackupService(temp.Context));
        await main.InitializeAsync();

        WpfTestRuntime.Run(() =>
        {
            try
            {
                FrameworkElement[] views =
                [
                    new LearningHomeView { DataContext = home },
                    new CourseCatalogView { DataContext = catalog },
                    new CourseDetailView { DataContext = catalog },
                    new LessonView { DataContext = lesson },
                    new BillyView { DataContext = billy },
                    new AnalyticsView(),
                    new WrongBookView(),
                    new EnglishHubView(),
                    new SoftwareLearningView(),
                    new ResourceCatalogView()
                ];

                foreach (var width in new[] { 1366d, 1000d })
                {
                    LayoutState.Current.Update(width);
                    foreach (var view in views)
                    {
                        try
                        {
                            view.Measure(new Size(width, 700));
                            view.Arrange(new Rect(0, 0, width, 700));
                            view.UpdateLayout();
                        }
                        catch (Exception exception)
                        {
                            throw new InvalidOperationException(
                                $"{view.GetType().Name} {width}px ölçümünde hata oluştu.", exception);
                        }

                        Assert.True(view.ActualWidth > 0, $"{view.GetType().Name} genişliği hesaplanmadı.");
                        Assert.True(view.ActualWidth <= width + 1, $"{view.GetType().Name} pencereden taşıyor.");
                        AssertNoDisabledHorizontalOverflow(view);
                    }

                    var window = new MainWindow
                    {
                        DataContext = main,
                        Width = width,
                        Height = 768
                    };
                    try
                    {
                        window.Show();
                        window.UpdateLayout();
                        var host = (ContentControl)window.FindName("PageHost");
                        Assert.True(host.ActualWidth > 0 && host.ActualHeight > 0,
                            $"Ana içerik alanı {width}px genişliğinde hesaplanmadı.");
                        AssertNoDisabledHorizontalOverflow(window);
                    }
                    finally
                    {
                        window.Close();
                    }
                }
            }
            finally
            {
                LayoutState.Current.Update(LayoutState.DefaultWidth);
            }
        });
    }

    private static void AssertNoDisabledHorizontalOverflow(DependencyObject root)
    {
        foreach (var descendant in Descendants(root))
        {
            if (descendant is not ScrollViewer scrollViewer ||
                scrollViewer.HorizontalScrollBarVisibility != ScrollBarVisibility.Disabled ||
                scrollViewer.ViewportWidth <= 0)
            {
                continue;
            }

            Assert.True(
                scrollViewer.ExtentWidth <= scrollViewer.ViewportWidth + 2,
                $"{root.GetType().Name}: yatay kaydırma kapalı ama içerik {scrollViewer.ExtentWidth} px, viewport {scrollViewer.ViewportWidth} px.");
        }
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
