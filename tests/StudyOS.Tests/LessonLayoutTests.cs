using System;
using System.IO;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Ders ekranındaki yerleşim yapılandırması için regresyon kontrolleri.</summary>
public sealed class LessonLayoutTests
{
    [Fact]
    public void BillyPanel_BottomActionsUseBoundedScrolling()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Controls", "BillyPanel.xaml"));

        Assert.Contains("Grid.Row=\"3\" MaxHeight=\"240\"", xaml);
        Assert.Contains("VerticalScrollBarVisibility=\"Auto\"", xaml);
        Assert.Contains("AutomationProperties.Name=\"Billy'ye sor\"", xaml);
    }

    [Fact]
    public void LessonStepperAndNavigationAreOutsideContentScrollViewer()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "LessonView.xaml"));
        var stepperIndex = xaml.IndexOf("ItemsSource=\"{Binding Learning.SessionSteps}\"", StringComparison.Ordinal);
        var contentScrollIndex = xaml.IndexOf("<ScrollViewer Grid.Row=\"1\" VerticalScrollBarVisibility=\"Auto\" HorizontalScrollBarVisibility=\"Disabled\">", StringComparison.Ordinal);

        Assert.True(stepperIndex >= 0);
        Assert.True(contentScrollIndex > stepperIndex);
        Assert.Contains("Content=\"Önceki adım\"", xaml);
        Assert.Contains("Content=\"Sonraki adım\"", xaml);
    }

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
