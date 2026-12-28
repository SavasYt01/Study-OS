using System.IO;
using System.Xml;
using System.Xml.Linq;
using Xunit;
using Xunit.Abstractions;

namespace StudyOS.Tests;

/// <summary>
/// Tasarım token'ları tek kaynaktan yönetilir: tipografi ölçeği, boşluklar ve
/// yarıçaplar Theme.xaml'de tanımlanır; görünümler ham sayı yerine bunları kullanır.
/// </summary>
public sealed class DesignTokenTests
{
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";
    private static readonly XNamespace Presentation = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private readonly ITestOutputHelper _output;

    public DesignTokenTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Theme_DefinesTypographyScaleAndSemanticTextStyles()
    {
        var theme = LoadTheme();

        var expectedSizes = new Dictionary<string, string>
        {
            ["FontSizeDisplay"] = "26",
            ["FontSizeH1"] = "22",
            ["FontSizeH2"] = "18",
            ["FontSizeBody"] = "13",
            ["FontSizeSmall"] = "11.5",
            ["FontSizeCaption"] = "10.5"
        };

        foreach (var (key, expected) in expectedSizes)
        {
            Assert.Equal(expected, Resource(theme, key).Value.Trim());
        }

        AssertStyleFontSize(theme, "TextDisplayStyle", "FontSizeDisplay", "Bold");
        AssertStyleFontSize(theme, "TextH1Style", "FontSizeH1", "Bold");
        AssertStyleFontSize(theme, "TextH2Style", "FontSizeH2", "SemiBold");
        AssertStyleFontSize(theme, "TextBodyStyle", "FontSizeBody", null);
        AssertStyleFontSize(theme, "TextSmallStyle", "FontSizeSmall", null);
        AssertStyleFontSize(theme, "TextCaptionStyle", "FontSizeCaption", null);

        // Sayfa ve bölüm başlıkları aynı hiyerarşiyi paylaşır.
        Assert.Equal(
            "{StaticResource TextH1Style}",
            (string?)Style(theme, "SectionTitleStyle").Attribute("BasedOn"));
        Assert.Equal(
            "{StaticResource TextCaptionStyle}",
            (string?)Style(theme, "FieldLabelStyle").Attribute("BasedOn"));
    }

    [Fact]
    public void Theme_DefinesSpacingAndRadiusTokens()
    {
        var theme = LoadTheme();

        foreach (var key in new[]
                 {
                     "Spacing4", "Spacing8", "Spacing12", "Spacing16", "Spacing24", "Spacing32",
                     "SpacingPage", "SpacingPageCompact", "SpacingBottom4", "SpacingBottom8",
                     "SpacingBottom12", "SpacingBottom16", "SpacingTop8", "SpacingRight8"
                 })
        {
            Assert.NotNull(Resource(theme, key));
        }

        foreach (var key in new[]
                 {
                     "RadiusSmall", "RadiusMedium", "RadiusLarge", "RadiusXLarge", "RadiusPill"
                 })
        {
            Assert.NotNull(Resource(theme, key));
        }

        Assert.Contains(
            theme.Descendants(Presentation + "Setter"),
            setter => (string?)setter.Attribute("Property") == "CornerRadius"
                      && (string?)setter.Attribute("Value") == "{StaticResource RadiusLarge}");
    }

    [Fact]
    public void PageHeadings_UseSharedTypographyStyles()
    {
        var expectations = new Dictionary<string, string>
        {
            ["MainWindow.xaml"] = "BlackTextCaptionStyle",
            ["Views/DashboardView.xaml"] = "TextDisplayStyle",
            ["Views/AiTutorView.xaml"] = "TextH1Style",
            ["Views/OnboardingWindow.xaml"] = "TextH1Style",
            ["Views/LearningHubView.xaml"] = "SectionTitleStyle",
            ["Views/ModuleView.xaml"] = "SectionTitleStyle",
            ["Views/AchievementsView.xaml"] = "SectionTitleStyle"
        };

        foreach (var (file, style) in expectations)
        {
            var xaml = File.ReadAllText(TestPaths.AppFile(file.Split('/')));
            Assert.Contains($"Style=\"{{StaticResource {style}}}\"", xaml, StringComparison.Ordinal);
        }

        var mainWindow = File.ReadAllText(TestPaths.AppFile("MainWindow.xaml"));
        Assert.Contains("CurrentPageTitle, StringFormat='STUDY OS / {0}'", mainWindow, StringComparison.Ordinal);
        Assert.DoesNotContain(
            "Text=\"{Binding CurrentPageTitle}\" Style=\"{StaticResource TextDisplayStyle}\"",
            mainWindow,
            StringComparison.Ordinal);

        // Sayfa başlığı bileşeni SectionTitleStyle kullanır; bu stil TextH1Style
        // üzerine kurulduğu için tüm ortak başlıklar aynı hiyerarşiyi paylaşır.
        var pageHeader = File.ReadAllText(TestPaths.AppFile("Controls", "PageHeader.xaml"));
        Assert.Contains("Style=\"{StaticResource SectionTitleStyle}\"", pageHeader, StringComparison.Ordinal);

        foreach (var sharedHeaderView in new[]
                 {
                     "Views/PlannerView.xaml",
                     "Views/AnalyticsView.xaml",
                     "Views/SettingsView.xaml",
                     "Views/ResourceCatalogView.xaml"
                 })
        {
            var xaml = File.ReadAllText(TestPaths.AppFile(sharedHeaderView.Split('/')));
            Assert.Contains("<controls:PageHeader", xaml, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Views_UseTypographyTokens_AndReportRemainingLiteralFontSizes()
    {
        var appRoot = Path.GetFullPath(Path.Combine(TestPaths.RepositoryRoot, "src", "StudyOS.App"));
        var files = Directory.GetFiles(Path.Combine(appRoot, "Views"), "*.xaml")
            .Concat(Directory.GetFiles(Path.Combine(appRoot, "Controls"), "*.xaml"))
            .Append(Path.Combine(appRoot, "MainWindow.xaml"))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var literalFontSizes = new List<string>();
        var tokenReferences = 0;

        foreach (var file in files)
        {
            var document = XDocument.Load(file, LoadOptions.SetLineInfo);
            foreach (var element in document.Descendants())
            {
                var value = (string?)element.Attribute("FontSize");
                if (value is not null)
                {
                    Count(value, element, file);
                }

                if (element.Name == Presentation + "Setter"
                    && (string?)element.Attribute("Property") == "FontSize")
                {
                    var setterValue = (string?)element.Attribute("Value");
                    if (setterValue is not null)
                    {
                        Count(setterValue, element, file);
                    }
                }
            }
        }

        _output.WriteLine(
            $"Token kullanan FontSize: {tokenReferences}; token dışı: {literalFontSizes.Count}");
        foreach (var literal in literalFontSizes)
        {
            _output.WriteLine(literal);
        }

        // Ortak kontrol kütüphanesi tipografi referanslarını görünümlerden
        // Controls klasörüne taşıdı; eşik bu paylaşılan yüzeyi birlikte sayar.
        Assert.True(tokenReferences >= 200,
            $"Tipografi token'ları yeterince kullanılmıyor: {tokenReferences}.");
        Assert.True(literalFontSizes.Count <= 3,
            "Token dışı FontSize sayısı beklenen tek seferlik sınırı aştı:" +
            Environment.NewLine + string.Join(Environment.NewLine, literalFontSizes));

        return;

        void Count(string value, XObject node, string sourceFile)
        {
            if (value.StartsWith("{StaticResource FontSize", StringComparison.Ordinal))
            {
                tokenReferences++;
                return;
            }

            // Bağlama veya dinamik kaynak üzerinden gelen boyutlar literal değildir.
            if (value.StartsWith('{'))
            {
                return;
            }

            var line = node is IXmlLineInfo info && info.HasLineInfo() ? info.LineNumber : 0;
            var folder = Path.GetFileName(Path.GetDirectoryName(sourceFile));
            literalFontSizes.Add($"{folder}/{Path.GetFileName(sourceFile)}:{line} = {value}");
        }
    }

    private static XDocument LoadTheme() =>
        XDocument.Load(TestPaths.AppFile("Resources", "Theme.xaml"), LoadOptions.SetLineInfo);

    private static XElement Resource(XDocument document, string key) =>
        document.Root!.Elements().Single(element => (string?)element.Attribute(Xaml + "Key") == key);

    private static XElement Style(XDocument document, string key) =>
        document.Root!.Elements(Presentation + "Style")
            .Single(element => (string?)element.Attribute(Xaml + "Key") == key);

    private static void AssertStyleFontSize(
        XDocument document, string styleKey, string tokenKey, string? fontWeight)
    {
        var style = Style(document, styleKey);
        var setter = style.Descendants(Presentation + "Setter")
            .Single(element => (string?)element.Attribute("Property") == "FontSize");

        Assert.Equal($"{StaticResource(tokenKey)}", (string?)setter.Attribute("Value"));

        if (fontWeight is not null)
        {
            var weight = style.Descendants(Presentation + "Setter")
                .Single(element => (string?)element.Attribute("Property") == "FontWeight");
            Assert.Equal(fontWeight, (string?)weight.Attribute("Value"));
        }

        return;

        static string StaticResource(string token) => $"{{StaticResource {token}}}";
    }
}
