using System.IO;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace StudyOS.App.Services;

/// <summary>Roslyn sözdizimi denetimi sonucu.</summary>
/// <param name="Errors">Sözdizimi hataları (boş = temiz).</param>
public sealed record CodeSyntaxCheck(IReadOnlyList<string> Errors)
{
    public bool IsClean => Errors.Count == 0;
}

/// <summary>Roslyn derleme denetimi sonucu (yalnızca hata kontrolü).</summary>
/// <param name="Errors">Derleme/semantik hataları (boş = temiz).</param>
public sealed record CodeCompileCheck(IReadOnlyList<string> Errors)
{
    public bool IsClean => Errors.Count == 0;
}

/// <summary>
/// Faz 20 (P20-03) — aşamalı kod analizi.
///
/// Aşama 1 statik desen kontrolleri (<c>CodeEvaluationService</c>), aşama 2
/// Roslyn sözdizimi (<see cref="Parse"/>), aşama 3 Roslyn derleme denetimi
/// (<see cref="Compile"/>). Derleme denetimi yalnızca teşhis üretir:
/// <b>Emit yok, çalışma yok, dosya yazılmaz</b> — sonuç "derlendi" değil,
/// "derleme hatası bulunamadı" olarak sunulur. Statik/derleme denetimi
/// çalıştırma değildir ve öyle sunulmaz.
/// </summary>
public static class CSharpCodeAnalyzer
{
    /// <summary>
    /// Aşama 2 — sözdizimi: kodu derleme birimi olarak ayrıştırır. Üst düzey
    /// ifade/metot bildirimleri (yalnız başına yazılmış kod parçaları) denetim
    /// için geçici bir kabuğa alınır; hatalar olduğu gibi raporlanır.
    /// </summary>
    public static CodeSyntaxCheck Parse(string code)
    {
        var (tree, _) = NormalizeForCompilation(code ?? string.Empty);
        var errors = tree.GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error)
            .Take(10)
            .Select(Format)
            .ToList();
        return new CodeSyntaxCheck(errors);
    }

    /// <summary>
    /// Aşama 3 — derleme denetimi: yalnızca <c>GetDiagnostics()</c> ile hata
    /// kontrolü yapılır; <c>Emit</c> çağrılmaz, çıktı üretilmez, kod çalıştırılmaz.
    /// Üst düzey ifade içeren kodlar (top-level statements) derleme için
    /// geçici bir Main kabuğuna alınır; bu dönüşüm yalnızca denetim içindir.
    /// </summary>
    public static CodeCompileCheck Compile(string code)
    {
        try
        {
            var (tree, _) = NormalizeForCompilation(code ?? string.Empty);
            var compilation = CSharpCompilation.Create(
                "StudyOS.OgrenciDenetimi",
                [tree],
                GetMetadataReferences(),
                new CSharpCompilationOptions(OutputKind.ConsoleApplication));

            var errors = compilation.GetDiagnostics()
                .Where(d => d.Severity == DiagnosticSeverity.Error)
                .Take(10)
                .Select(Format)
                .ToList();
            return new CodeCompileCheck(errors);
        }
        catch (Exception)
        {
            // Denetim altyapısı düşerse dürüst geri bildirim: derleme denetimi
            // yapılamadı (sahte "temiz" sonucu üretilmez).
            return new CodeCompileCheck(
                ["Derleme denetimi bu ortamda çalıştırılamadı; sözdizimi denetimi geçerli."]);
        }
    }

    /// <summary>Denetim sonucunun UI'daki dürüst sınır metni.</summary>
    public const string BoundaryNotice =
        "Aşamalı denetim: statik desen kontrolleri + Roslyn sözdizimi/derleme hata denetimi. " +
        "Kod çalıştırılmaz, çıktı üretilmez; kesin doğruluk kendi bilgisayarında derleyip çalıştırarak doğrulanır.";

    /// <summary>
    /// Denetim için uygun türevi seçer. Önce olduğu gibi ayrıştırır (üst düzey
    /// ifadeler geçerli C#'tır); hata varsa çıplak üye bildirimleri (ör. tek
    /// başına yazılmış <c>static double Topla(...)</c>) geçici bir Main kabuğuna
    /// alınarak yeniden dener. Kabuk yalnızca denetim içindir, kaynak kod
    /// değiştirilmez.
    /// </summary>
    private static (SyntaxTree Tree, bool Wrapped) NormalizeForCompilation(string code)
    {
        var tree = CSharpSyntaxTree.ParseText(code, path: "Ogrenci.cs");
        if (!HasErrors(tree))
        {
            return (tree, false);
        }

        var root = tree.GetCompilationUnitRoot();
        var hasBareMembers = root.Members.Any(m => m is not (
            BaseNamespaceDeclarationSyntax or
            TypeDeclarationSyntax or
            EnumDeclarationSyntax or
            DelegateDeclarationSyntax));
        if (!hasBareMembers)
        {
            return (tree, false); // Gerçek sözdizimi hataları olduğu gibi raporlanır.
        }

        var usings = root.Usings.Select(u => u.ToString());
        var body = string.Join(Environment.NewLine, root.Members.Select(m =>
            m is GlobalStatementSyntax global ? global.Statement.ToString() : m.ToString()));

        var wrapped = string.Join(Environment.NewLine, usings) + Environment.NewLine +
                      "internal static class __OgrenciProgram" + Environment.NewLine +
                      "{" + Environment.NewLine +
                      "    static void Main()" + Environment.NewLine +
                      "    {" + Environment.NewLine +
                      body + Environment.NewLine +
                      "    }" + Environment.NewLine +
                      "}" + Environment.NewLine;
        var wrappedTree = CSharpSyntaxTree.ParseText(wrapped, path: "Ogrenci.cs");
        return HasErrors(wrappedTree) ? (tree, false) : (wrappedTree, true);
    }

    private static bool HasErrors(SyntaxTree tree) =>
        tree.GetDiagnostics().Any(d => d.Severity == DiagnosticSeverity.Error);

    private static IReadOnlyList<MetadataReference> _references = BuildReferences();

    private static IReadOnlyList<MetadataReference> GetMetadataReferences() => _references;

    /// <summary>
    /// Yalnızca otorite platform derlemelerinden gerekli referanslar seçilir;
    /// tam TPA listesi derlemeyi gereksiz yavaşlatır. Referanslar oturum
    /// boyunca bir kez yüklenir (deterministik, değişmez).
    /// </summary>
    private static IReadOnlyList<MetadataReference> BuildReferences()
    {
        var wanted = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "System.Private.CoreLib.dll",
            "System.Runtime.dll",
            "System.Console.dll",
            "System.Collections.dll",
            "System.Linq.dll",
            "System.Text.RegularExpressions.dll",
            "netstandard.dll",
            "mscorlib.dll"
        };

        var tpa = (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") as string ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

        var references = new List<MetadataReference>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var path in tpa)
        {
            var name = Path.GetFileName(path);
            if (!wanted.Contains(name) || !seen.Add(name)) continue;
            try
            {
                references.Add(MetadataReference.CreateFromFile(path));
            }
            catch (IOException)
            {
                // Okunamayan referans atlanır; derleme denetimi yine çalışır.
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        return references;
    }

    private static string Format(Diagnostic diagnostic)
    {
        var line = diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;
        return $"{diagnostic.Id} (satır {line}): {diagnostic.GetMessage()}";
    }
}
