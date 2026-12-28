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

    [Fact]
    public void BlackNavStyle_SeparatesKeyboardFocusFromActiveSelection()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Resources", "Black", "Navigation.xaml"));
        var styleStart = xaml.IndexOf("x:Key=\"BlackNavButtonStyle\"", StringComparison.Ordinal);
        Assert.True(styleStart >= 0);
        var styleEnd = xaml.IndexOf("</Style>", styleStart, StringComparison.Ordinal);
        Assert.True(styleEnd > styleStart);
        var style = xaml[styleStart..styleEnd];

        var focusStart = style.IndexOf("Property=\"IsKeyboardFocused\"", StringComparison.Ordinal);
        var activeStart = style.IndexOf("Property=\"Tag\" Value=\"Active\"", StringComparison.Ordinal);
        Assert.True(focusStart >= 0);
        Assert.True(activeStart > focusStart, "Aktif rota tetikleyicisi klavye odağından sonra gelmeli.");
        var focusEnd = style.IndexOf("</Trigger>", focusStart, StringComparison.Ordinal);
        Assert.True(focusEnd > focusStart);
        var focusTrigger = style[focusStart..focusEnd];

        Assert.Contains("BlackTextSecondaryBrush", focusTrigger, StringComparison.Ordinal);
        Assert.DoesNotContain("BlackAccentBrush", focusTrigger, StringComparison.Ordinal);
        Assert.Contains("BlackAccentBrush", style[activeStart..], StringComparison.Ordinal);
    }

    [Fact]
    public void EmptyLists_UseSharedEmptyState_WithBusyAwareCountBindings()
    {
        AssertEmptyState("BillyView.xaml", "History.Count");
        AssertEmptyState("AiTutorView.xaml", "History.Count");
        AssertEmptyState("CourseCenterView.xaml", "Courses.Count");
        AssertEmptyState("SorbilCenterView.xaml", "Events.Count");
    }

    private static void AssertEmptyState(string viewName, string countBinding)
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", viewName));
        Assert.Contains("xmlns:controls=\"clr-namespace:StudyOS.App.Controls\"", xaml, StringComparison.Ordinal);
        Assert.Contains("<controls:EmptyState", xaml, StringComparison.Ordinal);
        Assert.Contains($"Path=\"{countBinding}\"", xaml, StringComparison.Ordinal);
        Assert.Contains("Path=\"IsBusy\"", xaml, StringComparison.Ordinal);
        Assert.Contains("EmptyStateVisibility", xaml, StringComparison.Ordinal);
    }

    [Fact]
    public void UserFacingText_IsReadable_AndModelDefaultsRemainUnchanged()
    {
        var ai = File.ReadAllText(TestPaths.AppFile("ViewModels", "AiTutorViewModel.cs"));
        var offline = File.ReadAllText(TestPaths.AppFile("Services", "Learning", "OfflineTutorService.cs"));
        Assert.Contains("kartta henüz ustalaşmadın", ai, StringComparison.Ordinal);
        Assert.Contains("kartta henüz ustalaşmadın", offline, StringComparison.Ordinal);
        Assert.DoesNotContain("kart ustalaşmadı", ai + offline, StringComparison.Ordinal);

        var help = File.ReadAllText(TestPaths.AppFile("Views", "HelpView.xaml"));
        Assert.Contains("Title=\"Veriler ve sağlayıcı\"", help, StringComparison.Ordinal);
        Assert.Contains("Verilerin bu bilgisayarda SQLite’ta saklanır", help, StringComparison.Ordinal);
        Assert.Contains("Billy çevrimdışı modda kural tabanlı çalışır", help, StringComparison.Ordinal);
        Assert.DoesNotContain("Verin ve sağlayıcın", help, StringComparison.Ordinal);
        Assert.DoesNotContain("gerçek bulut AI gibi etiketlenmez", help, StringComparison.Ordinal);

        var sorbil = File.ReadAllText(TestPaths.AppFile("Views", "SorbilCenterView.xaml"));
        Assert.Contains("Kendi kurslarını yukarıdaki formdan ekleyebilirsin", sorbil, StringComparison.Ordinal);
        Assert.DoesNotContain("Sahte kurs gösterilmez", sorbil, StringComparison.Ordinal);

        var providers = File.ReadAllText(TestPaths.AppFile("Services", "Integration", "AiCloudProviders.cs"));
        Assert.Contains("openai/gpt-oss-120b", providers, StringComparison.Ordinal);
        Assert.Contains("gemini-helium", providers, StringComparison.Ordinal);
    }
}
