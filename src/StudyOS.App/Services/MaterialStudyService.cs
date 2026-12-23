using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace StudyOS.App.Services;

/// <summary>Materyalden üretilen bilgi kartı. Tüm çıktılar "AI önerisi" etiketiyle gösterilir.</summary>
public sealed record MaterialFlashcard(string Front, string Back);

/// <summary>Materyalden üretilen mini test sorusu.</summary>
public sealed record MaterialTestQuestion(
    string Question,
    IReadOnlyList<string> Options,
    int CorrectIndex,
    string Explanation);

/// <summary>Metin materyalinden kural tabanlı üretilen çalışma seti.</summary>
public sealed record MaterialStudyResult(
    string Title,
    string Summary,
    IReadOnlyList<string> Concepts,
    IReadOnlyList<MaterialFlashcard> Flashcards,
    IReadOnlyList<MaterialTestQuestion> MiniTest,
    IReadOnlyList<string> ReviewQuestions,
    string SourceLabel)
{
    /// <summary>Üretim kural tabanlıdır; UI'da "AI önerisi" olarak etiketlenir.</summary>
    public const string AiGeneratedLabel = "AI önerisi (kural tabanlı üretim; doğrulanmış kaynak değildir)";
}

/// <summary>
/// Faz 7: Materyalden çalışma içeriği üretimi. TXT/MD dosyası veya yapıştırılan
/// metinden kural tabanlı olarak özet, kavram listesi, bilgi kartı, mini test ve
/// tekrar sorusu üretir. PDF metin çıkarma bu sürümde kapsam dışıdır.
/// Üretim mevcut offline kural tabanlı yaklaşımı izler; internet gerekmez.
/// </summary>
public sealed partial class MaterialStudyService
{
    [GeneratedRegex(@"[^\w\sçğıöşüÇĞİÖŞÜ]", RegexOptions.Compiled)]
    private static partial Regex WordCleanup();

    private const int MinTextLength = 120;
    private const int MaxSentenceWords = 60;

    public async Task<MaterialStudyResult> GenerateFromFileAsync(string filePath, string? titleOverride = null)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Materyal dosyası bulunamadı.", filePath);
        }
        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        if (extension is not (".txt" or ".md"))
        {
            throw new InvalidOperationException(
                "Sadece TXT ve MD dosyaları destekleniyor. PDF metin çıkarma bu sürümde kapsam dışı.");
        }
        var text = await File.ReadAllTextAsync(filePath);
        var title = titleOverride ?? Path.GetFileNameWithoutExtension(filePath);
        return GenerateFromText(text, title, $"Dosya: {Path.GetFileName(filePath)}");
    }

    public MaterialStudyResult GenerateFromText(string text, string? title = null, string? sourceLabel = null)
    {
        var clean = NormalizeText(text);
        if (clean.Length < MinTextLength)
        {
            throw new InvalidOperationException(
                $"Metin çok kısa ({clean.Length}/{MinTextLength} karakter). Daha uzun bir materyal gerekiyor.");
        }

        var sentences = SplitSentences(clean);
        var words = Tokenize(clean);
        var wordCounts = words.GroupBy(w => w, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase);

        var displayTitle = string.IsNullOrWhiteSpace(title) ? "Adsız materyal" : title.Trim();

        // Özet: bilgi yoğunluğu yüksek (terim frekansı + uzunluk dengeli) ilk cümleler.
        var summarySentences = sentences
            .Where(s => s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length is >= 6 and <= MaxSentenceWords)
            .Select(s => (Sentence: s, Score: ScoreSentence(s, wordCounts)))
            .OrderByDescending(x => x.Score)
            .Take(4)
            .Select(x => x.Sentence)
            .ToList();
        // Seçilen cümleler metin sırasına döndürülür; akıl dışı sıralama olmasın.
        var summary = string.Join(' ', summarySentences
            .OrderBy(s => clean.IndexOf(s, StringComparison.OrdinalIgnoreCase))
            .Take(3));
        if (string.IsNullOrWhiteSpace(summary))
        {
            summary = string.Join(' ', sentences.Take(Math.Min(3, sentences.Count)));
        }

        // Kavramlar: en sık geçen, durak olmayan uzun terimler.
        var concepts = wordCounts
            .Where(kv => kv.Key.Length >= 5)
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
            .Take(8)
            .Select(kv => kv.Key)
            .ToList();

        // Bilgi kartları: kavramları içeren tanım cümlelerinden.
        var flashcards = new List<MaterialFlashcard>();
        foreach (var concept in concepts)
        {
            var definition = sentences.FirstOrDefault(s =>
                s.Contains(concept, StringComparison.OrdinalIgnoreCase) &&
                s.Length is >= 25 and <= 240 &&
                !string.Equals(s, summary, StringComparison.OrdinalIgnoreCase));
            if (definition is not null && flashcards.Count < 6)
            {
                flashcards.Add(new MaterialFlashcard(concept, definition));
            }
        }

        // Mini test: kavram boşluk doldurma, 4 şık.
        var miniTest = new List<MaterialTestQuestion>();
        var distractorPool = concepts.Where(c => c.Length >= 5).ToList();
        foreach (var concept in concepts)
        {
            if (miniTest.Count >= 5) break;
            var host = sentences.FirstOrDefault(s => s.Contains(concept, StringComparison.OrdinalIgnoreCase) && s.Length <= 220);
            if (host is null) continue;
            var distractors = distractorPool
                .Where(c => !c.Equals(concept, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c, StringComparer.Ordinal)
                .Take(3)
                .ToList();
            if (distractors.Count < 3) continue;
            var options = new List<string> { concept };
            options.AddRange(distractors);
            // Deterministik karıştır: metin uzunluğu tohumlu; doğruluk testi sabit kalır.
            var correctIndex = StableCorrectIndex(concept + host.Length);
            options.RemoveAt(0);
            options.Insert(correctIndex, concept);
            miniTest.Add(new MaterialTestQuestion(
                host.Replace(concept, "_____", StringComparison.OrdinalIgnoreCase),
                options,
                correctIndex,
                $"Doğru kavram: {concept}"));
        }

        // Tekrar soruları: terim + cümle kalıpları.
        var reviewQuestions = concepts.Take(4)
            .Select(c => $"{c} nedir, materyale göre neden önemlidir?")
            .ToList();

        return new MaterialStudyResult(
            displayTitle,
            summary,
            concepts,
            flashcards,
            miniTest,
            reviewQuestions,
            sourceLabel ?? "Yapıştırılan metin");
    }

    private static int StableCorrectIndex(string seed)
    {
        // FNV-1a: process-randomized string.GetHashCode yerine kararlı tohum.
        // uint aritmetiği int.MinValue/Math.Abs sorununu da ortadan kaldırır.
        uint hash = 2166136261;
        foreach (var value in Encoding.UTF8.GetBytes(seed))
        {
            hash = unchecked((hash ^ value) * 16777619);
        }
        return (int)(hash % 4);
    }

    private static double ScoreSentence(string sentence, Dictionary<string, int> wordCounts)
    {
        var tokens = Tokenize(sentence);
        if (tokens.Count == 0) return 0;
        var termScore = tokens.Sum(t => wordCounts.TryGetValue(t, out var count) ? count : 0);
        // Çok uzun cümleler cezalandırılır; orta uzunluk bilgi yoğunluğu taşır.
        var lengthPenalty = Math.Abs(tokens.Count - 18) / 20.0;
        return termScore / (double)tokens.Count - lengthPenalty;
    }

    private static string NormalizeText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var sb = new StringBuilder(text.Length);
        foreach (var rawLine in text.Replace("\r\n", "\n").Split('\n'))
        {
            var line = rawLine.Trim();
            // Markdown başlık/işaret temizliği.
            if (line.StartsWith('#')) line = line.TrimStart('#').Trim();
            if (line.StartsWith("- ") || line.StartsWith("* ")) line = line[2..];
            if (line.Length == 0) continue;
            sb.Append(' ').Append(line);
        }
        return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
    }

    private static List<string> SplitSentences(string text)
    {
        var parts = Regex.Split(text, @"(?<=[.!?;])\s+")
            .Select(s => s.Trim())
            .Where(s => s.Length >= 15)
            .ToList();
        return parts;
    }

    private static List<string> Tokenize(string text) =>
        text.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => WordCleanup().Replace(w, string.Empty).ToLowerInvariant())
            .Where(w => w.Length >= 2 && !IsStopWord(w))
            .ToList();

    private static bool IsStopWord(string word) => word switch
    {
        "ve" or "veya" or "ile" or "için" or "bir" or "bu" or "şu" or "daha" or "çok" or "az" or
        "ama" or "fakat" or "ancak" or "gibi" or "kadar" or "göre" or "sonra" or "önce" or "olan" or
        "olarak" or "the" or "and" or "for" or "with" or "that" or "this" or "from" or "are" or
        "was" or "were" or "have" or "has" => true,
        _ => false
    };
}
