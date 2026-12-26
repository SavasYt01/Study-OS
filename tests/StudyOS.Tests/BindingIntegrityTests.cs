using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// XAML <c>Command="{Binding ...}"</c> adları ile C# tarafındaki gerçek komut
/// adlarını eşitler. CommunityToolkit <c>[RelayCommand]</c>, "Async" ekini sildiği
/// için (<c>AddAsync</c> → <c>AddCommand</c>) ad uyuşmazlığı derlemeden geçer ama
/// butonu sessizce ölü yapar (binding hata fırlatmaz). 2026-12-23'te tespit edilen
/// <c>SearchWikiAsyncCommand</c>/<c>AddAsyncCommand</c> kırıkları bu testin
/// yakaladığı sınıfın örneğidir.
/// </summary>
public sealed class BindingIntegrityTests
{
    [Fact]
    public void AllXamlCommandBindings_ResolveToRealCommands()
    {
        var appRoot = Path.GetFullPath(Path.Combine(TestPaths.RepositoryRoot, "src", "StudyOS.App"));
        var xamlFiles = Directory.GetFiles(appRoot, "*.xaml", SearchOption.AllDirectories)
            .Where(IsSourceFile)
            .ToArray();
        var csFiles = Directory.GetFiles(appRoot, "*.cs", SearchOption.AllDirectories)
            .Where(IsSourceFile)
            .ToArray();

        Assert.True(xamlFiles.Length >= 30, $"Beklenenden az XAML dosyası bulundu: {xamlFiles.Length}");

        // [RelayCommand] metotlarından üretilen komut adları (Async eki silinir).
        var relayPattern = new Regex(
            @"\[RelayCommand[^\]]*\]\s*(?:private|public|internal|protected)\s+(?:async\s+)?(?:[\w<>\?,\[\]\.]+\s)+(\w+)\s*\(",
            RegexOptions.Compiled);
        var generated = new HashSet<string>(StringComparer.Ordinal);
        foreach (var cs in csFiles)
        {
            foreach (Match match in relayPattern.Matches(File.ReadAllText(cs)))
            {
                var method = match.Groups[1].Value;
                var commandName = method.EndsWith("Async", StringComparison.Ordinal)
                    ? method[..^5] + "Command"
                    : method + "Command";
                generated.Add(commandName);
            }
        }

        Assert.True(generated.Count >= 100, $"Beklenenden az üretilen komut bulundu: {generated.Count}");

        // Elle tanımlanmış komut özellikleri de literal olarak C# kaynağında görünür.
        var csText = string.Join('\n', csFiles.Select(File.ReadAllText));
        var bindingPattern = new Regex(
            @"Command\s*=\s*""\{Binding\s+(?:Path=)?(\w+)",
            RegexOptions.Compiled);

        var seen = new HashSet<string>(StringComparer.Ordinal);
        var missing = new List<string>();
        foreach (var xaml in xamlFiles)
        {
            foreach (Match match in bindingPattern.Matches(File.ReadAllText(xaml)))
            {
                var name = match.Groups[1].Value;
                if (!seen.Add(name))
                {
                    continue;
                }

                var declaredAsLiteral = Regex.IsMatch(csText, $@"\b{Regex.Escape(name)}\b");
                if (!generated.Contains(name) && !declaredAsLiteral)
                {
                    missing.Add($"{Path.GetFileName(xaml)}: {name}");
                }
            }
        }

        Assert.True(seen.Count >= 50, $"Beklenenden az Command bindingi bulundu: {seen.Count}");
        Assert.True(
            missing.Count == 0,
            "Karşılığı olmayan (ölü) Command bindingleri:" + Environment.NewLine +
            string.Join(Environment.NewLine, missing));
    }

    private static bool IsSourceFile(string path) =>
        !path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}") &&
        !path.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}");
}
