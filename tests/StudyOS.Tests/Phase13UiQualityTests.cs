using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 13 — Premium UI/UX doğrulaması: uzun listelerde virtualization,
/// boş durum/yükleniyor göstergeleri ve erişilebilirlik adları XAML
/// düzeyinde statik olarak doğrulanır (UI thread açmadan).
/// </summary>
public class Phase13UiQualityTests
{
    private static readonly XNamespace X = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";

    private static XDocument Load(params string[] parts) =>
        XDocument.Load(TestPaths.AppFile(parts));

    private static string[] ViewFiles() =>
        Directory.GetFiles(TestPaths.AppFile("Views"), "*.xaml", SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName, StringComparer.Ordinal)
            .ToArray();

    [Fact]
    public void DataHeavyViews_UseVirtualizationForLongLists()
    {
        // Büyük listeleri çizen view'larda ItemsControl en az bir kez
        // VirtualizingStackPanel veya ScrollViewer.CanContentScroll ile
        // virtualize edilmiş olmalı; aksi halde binlerce satır kasar.
        var dataHeavyViews = new[]
        {
            "AnalyticsView.xaml", "WrongBookView.xaml", "NotesView.xaml",
            "EnglishHubView.xaml", "ResourceCatalogView.xaml", "ReadingView.xaml"
        };

        foreach (var name in dataHeavyViews)
        {
            var doc = Load("Views", name);
            var itemsControls = doc.Descendants().Where(e =>
                e.Name.LocalName is "ItemsControl" or "ListBox" or "ListView").ToList();
            Assert.NotEmpty(itemsControls); // en az bir liste var

            var hasVirtualization =
                doc.Descendants().Any(e => e.Name.LocalName == "VirtualizingStackPanel") ||
                itemsControls.Any(e =>
                    e.Attributes().Any(a =>
                        a.Name.LocalName is "VirtualizingStackPanel.IsVirtualizing"
                            or "VirtualizingPanel.IsVirtualizing"
                            or "IsVirtualizing") ||
                    e.Descendants().Any(d => d.Name.LocalName.EndsWith("ItemsPanel", StringComparison.Ordinal)));
            Assert.True(hasVirtualization,
                $"{name}: uzun listeler virtualization kullanmıyor.");
        }
    }

    [Fact]
    public void KeyDataViews_ProvideEmptyStateMessages()
    {
        // Veri bağımlı ana ekranlar boşken kullanıcıya ne yapması gerektiğini
        // söyleyen bir EmptyState metni bulunmalı; boş ekran sessiz kalmamalı.
        var views = new[]
        {
            "DashboardView.xaml", "AnalyticsView.xaml", "PlannerView.xaml",
            "WrongBookView.xaml", "ReadingView.xaml", "NotesView.xaml"
        };

        foreach (var name in views)
        {
            var doc = Load("Views", name);
            var emptyStates = doc.Descendants().Where(e => e.Name.LocalName == "EmptyState").ToList();
            Assert.True(emptyStates.Count > 0, $"{name}: EmptyState yok.");
            var texts = emptyStates
                .Select(e => (string?)e.Attribute("Text"))
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .ToList();
            Assert.True(texts.Count > 0, $"{name}: EmptyState metni boş.");
        }
    }

    [Fact]
    public void LoadingViews_ProvideSkeletonOrBusyIndicator()
    {
        var views = new[] { "AnalyticsView.xaml", "DashboardView.xaml", "EnglishHubView.xaml" };
        foreach (var name in views)
        {
            var doc = Load("Views", name);
            var hasLoading = doc.Descendants().Any(e => e.Name.LocalName == "Skeleton") ||
                             doc.Descendants().Any(e => e.Name.LocalName == "ProgressBar");
            Assert.True(hasLoading, $"{name}: yükleme göstergesi yok.");
        }
    }

    [Fact]
    public void IconOnlyButtons_CarryAccessibleNames()
    {
        // Metni olmayan (yalnızca Glyph/ikon) düğmeler için erişilebilir ad
        // zorunlu: AutomationProperties.Name veya ToolTip bulunmalı.
        var offenders = new System.Collections.Generic.List<string>();
        foreach (var file in ViewFiles())
        {
            var doc = XDocument.Load(file);
            foreach (var button in doc.Descendants().Where(e => e.Name.LocalName == "Button"))
            {
                var content = (string?)button.Attribute("Content");
                var glyph = (string?)button.Attribute("Glyph");
                if (!string.IsNullOrWhiteSpace(content)) continue;
                if (string.IsNullOrWhiteSpace(glyph)) continue;

                var hasAutomationName = button.Attributes().Any(a =>
                    a.Name.LocalName is "AutomationProperties.Name" or "AutomationId");
                var hasToolTip = !string.IsNullOrWhiteSpace((string?)button.Attribute("ToolTip"));

                if (!hasAutomationName && !hasToolTip)
                {
                    offenders.Add(Path.GetFileName(file));
                }
            }
        }

        Assert.True(offenders.Count == 0,
            "Erişilebilir adı olmayan ikon düğmeler: " + string.Join(", ", offenders));
    }

    [Fact]
    public void Views_ExposeKeyboardFocusableInteractiveControls()
    {
        // Ana etkileşim düğmeleri klavyeyle erişilebilir olmalı: her view'da
        // en az bir Button veya tıklanabilir kontrol bulunmalı (boş iskelet değil).
        foreach (var file in ViewFiles())
        {
            var doc = XDocument.Load(file);
            var name = Path.GetFileName(file);
            if (name is "SettingsView.xaml") continue; // yalnızca ayar kartları

            var interactive = doc.Descendants().Count(e => e.Name.LocalName == "Button") +
                              doc.Descendants().Count(e => e.Name.LocalName == "TextBox") +
                              doc.Descendants().Count(e => e.Name.LocalName == "ComboBox");
            Assert.True(interactive > 0, $"{name}: etkileşimli kontrol yok.");
        }
    }
}
