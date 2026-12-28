using System.IO;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Ders ekranındaki yerleşim yapılandırması için regresyon kontrolleri.</summary>
public sealed class LessonLayoutTests
{
    [Fact]
    public void LessonLeftPanel_SeparatesTracksAndTopicsWithBoundedScrolling()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));

        Assert.Contains("MaxHeight=\"180\"", xaml);
        Assert.Contains("Grid.Row=\"3\" ItemsSource=\"{Binding Learning.Topics}\"", xaml);
        Assert.Contains("ScrollViewer.VerticalScrollBarVisibility=\"Auto\"", xaml);
        Assert.DoesNotContain("Margin=\"0,28,0,0\"", xaml);
    }
}
