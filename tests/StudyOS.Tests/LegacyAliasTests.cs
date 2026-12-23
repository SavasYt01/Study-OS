using System.IO;
using System.Xml.Linq;
using Xunit;

namespace StudyOS.Tests;

public sealed class LegacyAliasTests
{
    [Fact]
    public void LegacyAliases_LoadAfterBlackTokens_AndAvoidInputBaseCycles()
    {
        var app = XDocument.Load(TestPaths.AppFile("App.xaml"));
        var sources = app.Descendants()
            .Where(element => element.Name.LocalName == "ResourceDictionary")
            .Select(element => (string?)element.Attribute("Source"))
            .Where(source => source is not null)
            .ToArray();

        var blackIndex = Array.FindIndex(sources, source => source == "Resources/Black/Animations.xaml");
        var aliasIndex = Array.FindIndex(sources, source => source == "Resources/Black/LegacyAliases.xaml");
        Assert.True(blackIndex >= 0);
        Assert.True(aliasIndex > blackIndex, "Legacy alias katmanı Black token'larından sonra yüklenmeli.");

        var aliases = XDocument.Load(TestPaths.AppFile("Resources", "Black", "LegacyAliases.xaml"));
        var styles = aliases.Descendants()
            .Where(element => element.Name.LocalName == "Style")
            .ToArray();
        static string? Key(XElement element) => element.Attributes()
            .FirstOrDefault(attribute => attribute.Name.LocalName == "Key")?.Value;

        foreach (var key in new[]
                 {
                     "CardStyle", "HeroCardStyle", "PageIntroCardStyle",
                     "PrimaryActionButtonStyle", "SecondaryActionButtonStyle", "NavButtonStyle"
                 })
        {
            var style = Assert.Single(styles, element => Key(element) == key);
            Assert.StartsWith("{StaticResource Black", (string?)style.Attribute("BasedOn"));
        }

        Assert.DoesNotContain(styles, style => Key(style) is "FieldTextBoxStyle" or "FieldComboBoxStyle");
    }
}
