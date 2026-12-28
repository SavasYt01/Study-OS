using System.IO;
using Xunit;

namespace StudyOS.Tests;

/// <summary>4. aşama ortak arayüz düzeltmeleri için regresyon kontrolleri.</summary>
public sealed class Stage4CommonUiTests
{
    [Fact]
    public void MainWindow_UsesBreadcrumbTitle_AndKeepsPageLevelHeaders()
    {
        var mainWindow = File.ReadAllText(TestPaths.AppFile("MainWindow.xaml"));
        var titleStart = mainWindow.IndexOf("CurrentPageTitle", StringComparison.Ordinal);
        Assert.True(titleStart >= 0);
        var titleEnd = mainWindow.IndexOf("/>", titleStart, StringComparison.Ordinal);
        Assert.True(titleEnd > titleStart);
        var title = mainWindow[titleStart..titleEnd];

        Assert.Contains("StringFormat='STUDY OS / {0}'", title, StringComparison.Ordinal);
        Assert.Contains("BlackTextCaptionStyle", title, StringComparison.Ordinal);
        Assert.DoesNotContain("TextDisplayStyle", title, StringComparison.Ordinal);

        var settings = File.ReadAllText(TestPaths.AppFile("Views", "SettingsView.xaml"));
        Assert.Contains("<controls:PageHeader", settings, StringComparison.Ordinal);
        Assert.Contains("Title=\"Ayarlar\"", settings, StringComparison.Ordinal);
    }
}
