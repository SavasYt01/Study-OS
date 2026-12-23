using System.Globalization;
using System.Text.RegularExpressions;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Bir öğretim adımının değerlendirme sonucu. <see cref="IsCorrect"/> null ise
/// adım bir cevap beklemiyor (kavram/özet adımı) demektir.
/// </summary>
public sealed record TeachingEvaluation(
    bool? IsCorrect,
    double? Score,
    string Feedback,
    string? Misconception);

/// <summary>
/// Faz 3 — Deterministik cevap değerlendirici. LLM çağırmaz ve "anlam"
/// değerlendirdiğini iddia etmez; yalnızca içerikteki beklenen cevapla
/// normalleştirilmiş metin/şık karşılaştırması yapar. Amaç AI öğretmenin
/// öğrenci cevabını gerçekten kaydetmesi ve geri bildirim üretmesidir.
/// </summary>
public static class TeachingAnswerEvaluator
{
    private static readonly Regex Whitespace = new(@"\s+", RegexOptions.Compiled);
    private static readonly Regex TrailingPunctuation = new(@"[\.。!?,;:]+$", RegexOptions.Compiled);

    /// <summary>Serbest metin cevabı beklenen cevapla karşılaştırır.</summary>
    public static TeachingEvaluation EvaluateText(string? answer, string? expected, string? hint = null)
    {
        if (string.IsNullOrWhiteSpace(expected))
        {
            return new TeachingEvaluation(null, null, "Bu adımı okudun. Hazır olduğunda devam et.", null);
        }

        if (string.IsNullOrWhiteSpace(answer))
        {
            return new TeachingEvaluation(
                false, 0, "Cevap boş. Bir tahmin yaz veya ipucunu kullan.", "Cevap verilmedi");
        }

        var normalizedAnswer = Normalize(answer);
        var normalizedExpected = Normalize(expected);
        // Alt-dize eşleşmesi eksik/yanlış cevapları doğru sayabiliyor
        // (142/42, maliye/ali, ca/cat). Yalnız normalize tam eşleşme veya
        // iki metin de sayısalsa aynı sayı kabul edilir.
        var isCorrect = normalizedAnswer == normalizedExpected || AreNumericallyEqual(normalizedAnswer, normalizedExpected);

        if (isCorrect)
        {
            return new TeachingEvaluation(true, 1, "Doğru. Bu kanıt öğrenme kaydına işlendi.", null);
        }

        var misconception = ClassifyMistake(answer, expected);
        var feedback = hint is { Length: > 0 }
            ? $"Tam değil. İpucu: {hint}"
            : "Tam değil. Beklenen cevapla karşılaştırıp yeniden dene.";
        return new TeachingEvaluation(false, 0, feedback, misconception);
    }

    /// <summary>Çoktan seçmeli cevabı (A/B/C/D veya seçenek metni) değerlendirir.</summary>
    public static TeachingEvaluation EvaluateChoice(
        string? answer, string? correctOption, IReadOnlyList<string>? options = null)
    {
        if (string.IsNullOrWhiteSpace(correctOption))
        {
            return new TeachingEvaluation(null, null, "Bu adımı okudun. Hazır olduğunda devam et.", null);
        }

        if (string.IsNullOrWhiteSpace(answer))
        {
            return new TeachingEvaluation(
                false, 0, "Bir seçenek işaretle.", "Cevap verilmedi");
        }

        var normalizedAnswer = Normalize(answer);
        var normalizedCorrect = Normalize(correctOption);
        var isCorrect = normalizedAnswer == normalizedCorrect;

        // Kullanıcı şıkkın metnini yazdıysa doğru şıkkın metniyle de karşılaştır.
        if (!isCorrect && options is not null && int.TryParse(normalizedCorrect, out _) == false)
        {
            var index = "abcd".IndexOf(normalizedCorrect, StringComparison.Ordinal);
            if (index >= 0 && index < options.Count)
            {
                isCorrect = Normalize(options[index]) == normalizedAnswer;
            }
        }

        return isCorrect
            ? new TeachingEvaluation(true, 1, "Doğru seçenek. Bu kanıt öğrenme kaydına işlendi.", null)
            : new TeachingEvaluation(false, 0,
                $"Yanlış seçenek. Doğru cevap {correctOption.ToUpperInvariant()}.",
                "Kavram/şık karışıklığı");
    }

    /// <summary>Türkçe küçük harf, boşluk ve sondaki noktalama normalizasyonu.</summary>
    public static string Normalize(string value)
    {
        var lowered = value.Trim().ToLower(new CultureInfo("tr-TR"));
        var collapsed = Whitespace.Replace(lowered, " ");
        return TrailingPunctuation.Replace(collapsed, "");
    }

    private static bool AreNumericallyEqual(string answer, string expected)
    {
        if (!TryParseNumber(answer, out var answerNumber) ||
            !TryParseNumber(expected, out var expectedNumber))
        {
            return false;
        }
        return answerNumber.Equals(expectedNumber);
    }

    private static bool TryParseNumber(string value, out double number) =>
        (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number) ||
         double.TryParse(value, NumberStyles.Float, new CultureInfo("tr-TR"), out number)) &&
        double.IsFinite(number);

    private static string ClassifyMistake(string answer, string expected)
    {
        var a = Normalize(answer);
        var e = Normalize(expected);
        if (a.Length == 0) return "Cevap verilmedi";
        if (double.TryParse(a, NumberStyles.Any, CultureInfo.InvariantCulture, out _) ||
            double.TryParse(e, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
        {
            return "İşlem/sayı hatası";
        }
        if (a.Length <= 2 && e.Length > 3) return "Eksik/kısa cevap";
        return "Kavram hatası";
    }
}
