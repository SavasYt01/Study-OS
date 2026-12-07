using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Ortak bileşen kütüphanesi sözleşmesi: dokuz kontrol aynı erişilebilirlik
/// metadata'sını taşır, stillerini Theme.xaml'den alır ve hedef görünümler
/// tekrarlanan kart XAML'i yerine bu bileşenleri kullanır.
/// </summary>
public sealed class ControlsLibraryTests
{
    private static readonly string[] ControlNames =
    [
        "PageHeader", "SectionCard", "StatCard", "EmptyState", "InlineError",
        "Skeleton", "Toolbar", "Pill", "ConfirmDialog"
    ];

    private static readonly string[] TargetViews =
    [
        "DashboardView", "AnalyticsView", "PlannerView", "SettingsView", "ResourceCatalogView"
    ];

    [Fact]
    public void Controls_Exist_WithAccessibilityMetadata_AndThemeResources()
    {
        var theme = File.ReadAllText(TestPaths.AppFile("Resources", "Theme.xaml"));

        foreach (var name in ControlNames)
        {
            var xamlPath = TestPaths.AppFile("Controls", name + ".xaml");
            var codePath = TestPaths.AppFile("Controls", name + ".xaml.cs");

            Assert.True(File.Exists(xamlPath), $"{name}.xaml bulunamadı.");
            Assert.True(File.Exists(codePath), $"{name}.xaml.cs bulunamadı.");

            var xaml = File.ReadAllText(xamlPath);
            Assert.Contains("AutomationProperties.Name=", xaml, StringComparison.Ordinal);
            Assert.Contains("Focusable=\"False\"", xaml, StringComparison.Ordinal);

            // Bileşenler kendi renk/sabotaj değerlerini taşımaz; tüm adlandırılmış
            // kaynaklar Theme.xaml içinde tanımlı olmalıdır.
            Assert.DoesNotMatch("(?:Foreground|Background|BorderBrush|Fill|Stroke)=\"#", xaml);
            Assert.DoesNotMatch("FontSize=\"[0-9]", xaml);

            foreach (Match match in Regex.Matches(xaml, @"\{StaticResource ([A-Za-z0-9_]+)\}"))
            {
                var key = match.Groups[1].Value;
                Assert.Contains($"x:Key=\"{key}\"", theme, StringComparison.Ordinal);
            }
        }
    }

    [Fact]
    public void InteractiveControls_KeepKeyboardFocusInside()
    {
        foreach (var name in new[] { "PageHeader", "SectionCard", "Toolbar" })
        {
            var xaml = File.ReadAllText(TestPaths.AppFile("Controls", name + ".xaml"));
            Assert.Contains("KeyboardNavigation.TabNavigation=\"Local\"", xaml, StringComparison.Ordinal);
        }

        var dialog = File.ReadAllText(TestPaths.AppFile("Controls", "ConfirmDialog.xaml"));
        Assert.Contains("KeyboardNavigation.TabNavigation=\"Cycle\"", dialog, StringComparison.Ordinal);
        Assert.Contains("IsDefault=\"True\"", dialog, StringComparison.Ordinal);
        Assert.Contains("IsCancel=\"True\"", dialog, StringComparison.Ordinal);

        var confirmation = File.ReadAllText(TestPaths.AppFile("Services", "IDeleteConfirmation.cs"));
        Assert.Contains("ConfirmDialog.Show", confirmation, StringComparison.Ordinal);
    }

    [Fact]
    public void TargetViews_ShareComponentLibrary_AndAvoidRepeatedCardMarkup()
    {
        var totalSectionCards = 0;
        var totalStatCards = 0;
        var directCardBorders = 0;

        foreach (var view in TargetViews)
        {
            var xaml = File.ReadAllText(TestPaths.AppFile("Views", view + ".xaml"));
            Assert.Contains("xmlns:controls=\"clr-namespace:StudyOS.App.Controls\"", xaml, StringComparison.Ordinal);

            var sectionCards = Regex.Matches(xaml, @"<controls:SectionCard(?=[\s>])").Count;
            var statCards = Regex.Matches(xaml, @"<controls:StatCard(?=[\s>])").Count;
            totalSectionCards += sectionCards;
            totalStatCards += statCards;
            directCardBorders += Regex.Matches(xaml, @"<Border Style=""\{StaticResource CardStyle\}""").Count;

            Assert.True(
                sectionCards + statCards > 0,
                $"{view} ortak kart bileşenlerinden hiçbirini kullanmıyor.");
        }

        // Beş hedef görünümde tekrarlanan kart kabuğu ortak bileşene taşındı.
        Assert.True(totalSectionCards >= 11, $"SectionCard kullanımı yetersiz: {totalSectionCards}.");
        Assert.True(totalStatCards >= 5, $"StatCard kullanımı yetersiz: {totalStatCards}.");
        Assert.True(directCardBorders <= 1, $"Doğrudan CardStyle kullanan Border sayısı: {directCardBorders}.");
    }
}
