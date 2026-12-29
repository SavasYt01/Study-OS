using System.Globalization;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Öğretme geri bildirimi (Faz 2). Kural 3.2 (sahte zekâ yok): bu servis
/// yalnızca deterministik kurallarla çalışır; "yanlışının sebebini anladım"
/// gibi desteklenemez iddialar taşımaz. Yanlış seçenek açıklaması, seçilen
/// cevabın metnini doğru cevabın metniyle yan yana koyar ve sorunun resmî
/// açıklamasını aktarır — daha fazlasını uydurmaz.
/// </summary>
public static class TeachingFeedbackService
{
    /// <summary>
    /// Alıştırmada yanlış cevaba verilen kademeli geri bildirim.
    /// 1. yanlış: yöneltme (ipucuna bakmadan bir kez daha dene).
    /// 2+ yanlış: ipucunu aç; üçüncüde çözümü incelemeyi öner.
    /// </summary>
    public static string BuildExerciseWrongFeedback(string expected, string given, int wrongAttemptCount)
    {
        var first = IsNumericLike(expected) && IsNumericLike(given)
            ? "Sayısal sonucun beklenenden farklı. İşlem sırasını, işaretleri ve basamakları adım adım kontrol et."
            : "Cevabın beklenen kavramla eşleşmedi. Sorunun tam olarak ne istediğini kendi cümlelerinle tekrar oku.";

        return wrongAttemptCount switch
        {
            <= 1 => first + " İpucuna bakmadan bir kez daha dene.",
            2 => first + " İpucunu aç; konunun mantığını hatırla ve yeniden dene.",
            _ => first + " Zorlanıyorsan çözümü incelemek daha verimli olur; sonra benzer soruyu kendin çöz."
        };
    }

    /// <summary>
    /// Mini testte yanlış seçenek için karşılaştırmalı açıklama. Seçilen ve
    /// doğru seçeneğin metinleri kaynaktan gelir; uydurma gerekçe eklenmez.
    /// </summary>
    public static string BuildQuizWrongFeedback(
        string chosenLetter, string? chosenText,
        string correctLetter, string? correctText, string? explanation,
        string? chosenOptionExplanation = null)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(chosenText))
        {
            parts.Add($"Seçtiğin ({chosenLetter}) {chosenText.Trim()}");
        }
        if (!string.IsNullOrWhiteSpace(correctText) &&
            !string.Equals(chosenText?.Trim(), correctText.Trim(), StringComparison.Ordinal))
        {
            parts.Add($"doğru cevap ({correctLetter}) {correctText.Trim()}");
        }

        var comparison = parts.Count switch
        {
            0 => "",
            1 => parts[0] + ".",
            _ => parts[0] + ", " + parts[1] + "."
        };

        var specific = string.IsNullOrWhiteSpace(chosenOptionExplanation)
            ? null
            : chosenOptionExplanation.Trim();
        var feedbackExplanation = specific ?? explanation;
        return string.IsNullOrWhiteSpace(feedbackExplanation)
            ? comparison
            : (comparison.Length > 0 ? comparison + " " : "") + feedbackExplanation.Trim();
    }

    /// <summary>"0,5", "1/2", "42", "3.14" gibi sayısal biçimleri kaba olarak ayırt eder;
    /// kesin değerlendirme AnswerEvaluationService'e aittir.</summary>
    private static bool IsNumericLike(string value)
    {
        var trimmed = value?.Trim() ?? "";
        if (trimmed.Length == 0) return false;
        if (trimmed.Contains('/'))
        {
            var parts = trimmed.Split('/');
            return parts.Length == 2
                && double.TryParse(parts[0], NumberStyles.Number, CultureInfo.CurrentCulture, out _)
                && double.TryParse(parts[1], NumberStyles.Number, CultureInfo.CurrentCulture, out _);
        }
        return double.TryParse(trimmed, NumberStyles.Number, CultureInfo.CurrentCulture, out _)
            || double.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out _);
    }
}
