using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace StudyOS.App.Services.Learning;

/// <summary>Üretilmiş kelime kartı: ön/arka yüz. İçerik kaynaktan çıkarımdır.</summary>
public sealed record GeneratedFlashcard(string Front, string Back);

/// <summary>Üretilen bölümün dayandığı PDF sayfasını korur.</summary>
public sealed record GeneratedSourcePageReference(int PageNumber, string Excerpt);

/// <summary>
/// Üretilmiş materyal. Kısım 10 kuralı: tümü "üretilmiş ve doğrulanmamış"
/// etiketiyle sunulur; resmî sınav kaynağı iddiası taşımaz, eksik bilgi uydurmaz.
/// </summary>
public sealed record GeneratedStudyMaterial(
    string SourceTitle,
    string Summary,
    IReadOnlyList<string> KeyTerms,
    IReadOnlyList<GeneratedFlashcard> Flashcards,
    string GeneratedAtLabel,
    IReadOnlyList<GeneratedSourcePageReference>? SourcePages = null)
{
    public const string DisclaimerLabel =
        "ÜRETMİŞ İÇERİK — DOĞRULANMAMIŞ: Bu özet ve kartlar notlarından otomatik çıkarımla üretildi; " +
        "yanlış olabilir. Kullanmadan önce kaynağınla karşılaştır ve gerekirse düzelt.";
}

/// <summary>
/// Faz 5: not metninden deterministik ders materyali üretimi (çıkarımsal özet,
/// anahtar terimler, kelime kartları). Yalnızca kaynak metinde BULUNAN cümleler
/// kullanılır; yeni cümle yazılmaz (kural 10: eksik bilgi uydurulmaz).
/// </summary>
public static class StudyMaterialGenerator
{
    private static readonly HashSet<string> Stopwords = new(StringComparer.OrdinalIgnoreCase)
    {
        "bir", "ve", "bu", "şu", "ile", "için", "gibi", "daha", "çok", "ama", "veya",
        "olarak", "olan", "en", "de", "da", "ki", "ne", "ya", "her", "sonra", "önce",
        "ancak", "çünkü", "eğer", "göre", "kadar", "yani", "hem", "ise", "the", "and",
        "a", "an", "of", "to", "in", "is", "are", "it", "for", "on", "with"
    };

    public static GeneratedStudyMaterial Generate(string? sourceTitle, string body, DateTime? nowUtc = null)
    {
        var text = (body ?? "").Trim();
        var sentences = SplitSentences(text);
        var terms = ExtractKeyTerms(text, sentences);

        var summary = BuildSummary(sentences);
        var flashcards = BuildFlashcards(terms, sentences);

        var generatedAt = (nowUtc ?? DateTime.UtcNow)
            .ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture);
        return new GeneratedStudyMaterial(
            string.IsNullOrWhiteSpace(sourceTitle) ? "Not" : sourceTitle.Trim(),
            summary,
            terms,
            flashcards,
            generatedAt);
    }

    /// <summary>
    /// Sayfa sınırlarını koruyarak deterministic materyal üretir. Özet/kartlar
    /// yine yalnızca kaynak metinden çıkarılır; sayfa referansları Markdown'a
    /// ayrıca yazılır.
    /// </summary>
    public static GeneratedStudyMaterial Generate(
        string? sourceTitle,
        IReadOnlyList<PdfExtractedPage> pages,
        DateTime? nowUtc = null)
    {
        ArgumentNullException.ThrowIfNull(pages);
        var textPages = pages.Where(page => !string.IsNullOrWhiteSpace(page.Text)).ToList();
        var body = string.Join("\n\n", textPages.Select(page => page.Text));
        var material = Generate(sourceTitle, body, nowUtc);
        var references = textPages.Select(page => new GeneratedSourcePageReference(
            page.PageNumber,
            Regex.Replace(page.Text, @"\s+", " ").Trim().Length > 240
                ? Regex.Replace(page.Text, @"\s+", " ").Trim()[..240] + "…"
                : Regex.Replace(page.Text, @"\s+", " ").Trim())).ToList();
        return material with { SourcePages = references };
    }

    private static string[] SplitSentences(string text)
    {
        if (text.Length == 0) return [];
        var parts = Regex.Split(text, @"(?<=[\.!\?])\s+|\r?\n+")
            .Select(part => part.Trim(' ', '-', '•', '*'))
            .Where(part => part.Length >= 12) // çok kısa parçalar cümle değildir
            .ToArray();
        return parts;
    }

    /// <summary>
    /// Türkçe ek heuristiği: çoğul ekleri (leri/ları/ler/lar) düşürerek ekli
    /// biçimleri kök kelimeyle birleştirir. Belirlenebilir, basit kuraldır;
    /// anlam analizi yapılmaz. Döndüremiyorsa null verir.
    /// </summary>
    private static string? NormalizeTerm(string raw)
    {
        var word = raw.ToLowerInvariant();
        foreach (var suffix in (string[])["leri", "ları", "ler", "lar"])
        {
            if (word.EndsWith(suffix, StringComparison.Ordinal) && word.Length - suffix.Length >= 4)
            {
                word = word[..^suffix.Length];
                break;
            }
        }
        return word.Length >= 3 ? word : null;
    }

    private static IReadOnlyList<string> ExtractKeyTerms(string text, string[] sentences)
    {
        var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (Match match in Regex.Matches(text, @"[\p{L}]{3,}"))
        {
            var word = NormalizeTerm(match.Value);
            if (word is null || Stopwords.Contains(word)) continue;
            counts[word] = counts.GetValueOrDefault(word) + 1;
        }

        return counts
            .Where(pair => pair.Value >= 2) // tek geçen kelime "anahtar" değildir
            .OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key, StringComparer.Ordinal)
            .Take(8)
            .Select(pair => pair.Key)
            .ToList();
    }

    private static string BuildSummary(string[] sentences)
    {
        if (sentences.Length == 0) return "";
        // Çıkarımsal özet: kaynaktaki ilk cümleler (en fazla 3), uydurma cümle yok.
        var taken = new List<string>();
        var length = 0;
        foreach (var sentence in sentences)
        {
            if (taken.Count >= 3 || length + sentence.Length > 520) break;
            taken.Add(sentence);
            length += sentence.Length;
        }
        return string.Join(" ", taken);
    }

    private static IReadOnlyList<GeneratedFlashcard> BuildFlashcards(
        IReadOnlyList<string> terms, string[] sentences)
    {
        var cards = new List<GeneratedFlashcard>();
        foreach (var term in terms)
        {
            var sentence = sentences.FirstOrDefault(candidate =>
                candidate.Contains(term, StringComparison.OrdinalIgnoreCase)
                && candidate.Length <= 220);
            if (sentence is null) continue;
            cards.Add(new GeneratedFlashcard(term, sentence));
            if (cards.Count >= 8) break;
        }
        return cards;
    }

    /// <summary>Yazdırılabilir / dışa aktarılabilir Markdown biçimi (etiketle birlikte).</summary>
    public static string ToMarkdown(GeneratedStudyMaterial material)
    {
        var builder = new StringBuilder();
        builder.AppendLine(CultureInfo.InvariantCulture, $"# {material.SourceTitle} — çalışma materyali");
        builder.AppendLine();
        builder.AppendLine($"> {GeneratedStudyMaterial.DisclaimerLabel}");
        builder.AppendLine();
        if (material.Summary.Length > 0)
        {
            builder.AppendLine("## Özet");
            builder.AppendLine(material.Summary);
            builder.AppendLine();
        }
        if (material.KeyTerms.Count > 0)
        {
            builder.AppendLine("## Anahtar terimler");
            foreach (var term in material.KeyTerms)
            {
                builder.AppendLine(CultureInfo.InvariantCulture, $"- {term}");
            }
            builder.AppendLine();
        }
        if (material.Flashcards.Count > 0)
        {
            builder.AppendLine("## Kelime kartları");
            foreach (var card in material.Flashcards)
            {
                builder.AppendLine(CultureInfo.InvariantCulture, $"- **{card.Front}** — {card.Back}");
            }
            builder.AppendLine();
        }
        if (material.SourcePages is { Count: > 0 })
        {
            builder.AppendLine("## Kaynak sayfaları");
            foreach (var page in material.SourcePages)
            {
                builder.AppendLine(CultureInfo.InvariantCulture,
                    $"- Sayfa {page.PageNumber}: {page.Excerpt}");
            }
            builder.AppendLine();
        }
        builder.AppendLine(CultureInfo.InvariantCulture, $"_{material.GeneratedAtLabel}_");
        return builder.ToString();
    }
}
