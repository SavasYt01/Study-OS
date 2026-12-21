using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using StudyOS.App.Services.Learning;
using UglyToad.PdfPig;

namespace StudyOS.App.Services;

/// <summary>Sayfa bazlı çıkarılmış PDF metni.</summary>
public sealed record PdfExtractedPage(int PageNumber, string Text);

/// <summary>
/// PDF metin çıkarma sonucu. Taranmış PDF'lerde metin boştur; bu durum
/// çağırana açıkça bildirilir (sessizce boş materyal üretilmez).
/// </summary>
public sealed record PdfTextExtraction(int TotalPages, IReadOnlyList<PdfExtractedPage> Pages)
{
    public bool HasExtractableText =>
        Pages.Any(p => !string.IsNullOrWhiteSpace(p.Text));

    public bool IsTruncated => TotalPages > Pages.Count;
    public int AnalyzedPages => Pages.Count;

    public string FullText => string.Join(
        "\n\n",
        Pages.Where(p => !string.IsNullOrWhiteSpace(p.Text))
             .Select(p => p.Text));
}

/// <summary>
/// PdfPig (Apache 2.0) ile PDF sayfalarından metin çıkarır. Yalnızca okuma
/// yapar; dosya içeriğini veritabanına veya günlüklere yazmaz.
/// </summary>
public sealed class PdfTextExtractionService
{
    public const string ExtractorVersion = "pdfpig-text-v1";
    private const int MaxPages = 300;
    private const long MaxFileBytes = 50L * 1024 * 1024;

    /// <exception cref="FileNotFoundException">Dosya bulunamadığında.</exception>
    /// <exception cref="InvalidDataException">PDF açılamadığında veya bozuk olduğunda.</exception>
    public PdfTextExtraction Extract(string filePath) => Extract(filePath, null, CancellationToken.None);

    /// <summary>
    /// Metin çıkarımı; sayfa bazlı ilerleme bildirimi ve iptal desteği ile.
    /// İptal, bozuk PDF hatasına dönüştürülmez (OperationCanceledException propagate eder).
    /// </summary>
    public PdfTextExtraction Extract(string filePath, Action<int>? pageProgress, CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("PDF dosyası bulunamadı.", filePath);
        }
        if (new FileInfo(filePath).Length == 0)
        {
            throw new InvalidDataException("PDF dosyası boş.");
        }
        if (new FileInfo(filePath).Length > MaxFileBytes)
        {
            throw new InvalidDataException("PDF dosyası 50 MB sınırını aşıyor.");
        }

        try
        {
            using var document = PdfDocument.Open(filePath);
            var pageCount = Math.Min((int)document.NumberOfPages, MaxPages);
            var pages = new List<PdfExtractedPage>(pageCount);

            for (var i = 1; i <= pageCount; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var page = document.GetPage(i);
                var text = page.Text ?? string.Empty;
                pages.Add(new PdfExtractedPage(i, text));
                pageProgress?.Invoke(i);
            }

            return new PdfTextExtraction((int)document.NumberOfPages, pages);
        }
        catch (Exception ex) when (ex is not FileNotFoundException and not OperationCanceledException)
        {
            throw new InvalidDataException($"PDF açılamadı veya bozuk olabilir: {ex.Message}", ex);
        }
    }
}

/// <summary>
/// PDF'ten çıkarılan metinden başlık, anahtar kavram ve formül adayları
/// belirler; özet ve kelime kartları için mevcut StudyMaterialGenerator'ı
/// yeniden kullanır (ikinci bir üretici yazılmaz).
/// </summary>
public sealed record PdfMaterialAnalysis(
    string SourceTitle,
    int TotalPages,
    int TextPages,
    IReadOnlyList<string> Headings,
    IReadOnlyList<string> FormulaCandidates,
    GeneratedStudyMaterial Material,
    int? AnalyzedPages = null,
    bool IsTruncated = false)
{
    public bool IsScanned => TextPages == 0 && !IsTruncated;
    public IReadOnlyList<GeneratedSourcePageReference> PageReferences =>
        Material.SourcePages ?? [];
    public string ExtractorVersion => PdfTextExtractionService.ExtractorVersion;
    public int AnalyzedPageCount => AnalyzedPages ?? TextPages;
}

public sealed class PdfMaterialAnalyzer
{
    // Not: .NET invariant kültürde 'İ' (U+0130) regex IgnoreCase ile 'i' ile eşleşmediği
    // için Türkçe büyük harfli önekler açıkça listelenir.
    private static readonly Regex HeadingPrefixRegex =
        new(@"^(?:(?:bölüm|BÖLÜM|ünite|ÜNİTE|konu|KONU|unit|chapter)\s+\d+|\d+(?:\.\d+)*[.)]?)\s*",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex FormulaRegex =
        new(@"[=×÷√^π±≤≥<>]|[a-zA-Zà-ÿğışöçüĞİŞÖÇÜ]\s*[)(]|\d+\s*[+\-*/×÷]\s*\d+",
            RegexOptions.CultureInvariant);

    public PdfMaterialAnalysis Analyze(string sourceTitle, PdfTextExtraction extraction)
    {
        var textPages = extraction.Pages
            .Where(p => !string.IsNullOrWhiteSpace(p.Text))
            .ToList();

        if (textPages.Count == 0)
        {
            return new PdfMaterialAnalysis(
                sourceTitle,
                extraction.TotalPages,
                0,
                [],
                [],
                new GeneratedStudyMaterial(
                    sourceTitle,
                    extraction.IsTruncated
                        ? "PDF analizi eksik: ilk 300 sayfada metin bulunamadı; sonraki sayfalar işlenmedi. OCR veya tüm sayfa analizi gerekli."
                        : "Bu PDF'ten metin çıkarılamadı (büyük olasılıkla taranmış görüntü tabanlı bir dosya). " +
                          "Metin içeren bir PDF yükle veya içeriği elle not olarak gir.",
                    [],
                    [],
                    DateTime.Now.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture)),
                extraction.Pages.Count,
                extraction.IsTruncated);
        }

        var fullText = extraction.FullText;
        var headings = ExtractHeadings(textPages);
        var formulas = ExtractFormulas(fullText);
        var material = StudyMaterialGenerator.Generate(sourceTitle, extraction.Pages);

        return new PdfMaterialAnalysis(
            sourceTitle,
            extraction.TotalPages,
            textPages.Count,
            headings,
            formulas,
            material,
            extraction.Pages.Count,
            extraction.IsTruncated);
    }

    /// <summary>
    /// Başlık adayları: kısa, nokta ile bitmeyen satırlar; numaralı bölümlere
    /// ve "ÜNİTE/BÖLÜM/KONU" öneklerine öncelik verilir. Yalnızca kaynak
    /// metinde BULUNAN satırlar döndürülür; yeni metin yazılmaz.
    /// </summary>
    public static List<string> ExtractHeadings(IEnumerable<PdfExtractedPage> pages)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var page in pages)
        {
            var lines = page.Text.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (line.Length is < 3 or > 90) continue;
                if (line.EndsWith('.') || line.EndsWith(',') || line.EndsWith(';')) continue;

                var hasNumbering = HeadingPrefixRegex.IsMatch(line);
                var isTitleCase = CountLetters(line) >= 2 &&
                                  char.IsUpper(line[0]) &&
                                  line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length <= 12;
                // Bir sonraki satır uzun bir cümleyse bu satır muhtemelen başlıktır.
                var followedByBody = i + 1 < lines.Length &&
                                     lines[i + 1].Trim().Length > 60;

                if (hasNumbering || (isTitleCase && followedByBody))
                {
                    counts[line] = counts.TryGetValue(line, out var c) ? c + 1 : 1;
                }
            }
        }

        return counts
            .OrderByDescending(kv => HeadingPrefixRegex.IsMatch(kv.Key) ? 1 : 0)
            .ThenByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key.Length)
            .Select(kv => kv.Key)
            .Take(12)
            .ToList();
    }

    /// <summary>Formül adayları: = veya matematiksel simge içeren kısa satırlar.</summary>
    public static List<string> ExtractFormulas(string fullText)
    {
        return fullText
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(l => l.Trim())
            .Where(l => l.Length >= 3 && l.Length <= 120 && FormulaRegex.IsMatch(l))
            .Select(l => Regex.Replace(l, @"\s+", " "))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(15)
            .ToList();
    }

    private static int CountLetters(string text) =>
        text.Count(char.IsLetter);
}
