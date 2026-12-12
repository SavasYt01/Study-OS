using System.Globalization;

namespace StudyOS.App.Services.Learning;

/// <summary>Cevap değerlendirme sonucu.</summary>
public enum AnswerVerdict { Correct, Wrong }

/// <summary>
/// Tek sorumluluk: verilen cevabı beklenen cevaba karşı güvenilir biçimde
/// değerlendirmek. Kural 3.2 (sahte zekâ yok): bu sınıf yalnızca deterministik
/// normalizasyon ve sayısal tolerans uygular; "anlam analizi" iddiası taşımaz.
///
/// Desteklenen tipler:
///  - Numeric : "0,5" = "0.5" = "1/2"; ±tolerance (varsayılan 1e-6).
///  - Text    : trim + büyük/küçük harf duyarsız; birden çok boşluk tek boşluğa iner.
///  - Choice  : harf normalizasyonu ("b" → "B").
/// String-equality yalnız Text tipinin son adımıdır ve biçim normalizasyonundan geçer.
/// </summary>
public static class AnswerEvaluationService
{
    public const double DefaultNumericTolerance = 1e-6;

    public static AnswerVerdict Evaluate(string expected, string given, string type = "text",
        double numericTolerance = DefaultNumericTolerance)
    {
        var expectedValue = expected?.Trim() ?? "";
        var givenValue = given?.Trim() ?? "";
        if (expectedValue.Length == 0)
        {
            // Beklenen cevap tanımlanmamışsa "yanlış" demek sahte kesinlik olur;
            // değerlendirme reddedilir ve çağıran bunu "bilinmiyor" olarak gösterir.
            throw new InvalidOperationException("Beklenen cevap boş; değerlendirilemez.");
        }

        return type.Trim().ToLowerInvariant() switch
        {
            "numeric" => EvaluateNumeric(expectedValue, givenValue, numericTolerance),
            "choice" => EvaluateChoice(expectedValue, givenValue),
            "true_false" => EvaluateChoice(expectedValue, givenValue),
            "auto" => EvaluateAuto(expectedValue, givenValue, numericTolerance),
            "text" or "short_answer" or "fill_blank" => EvaluateText(expectedValue, givenValue),
            _ => EvaluateText(expectedValue, givenValue)
        };
    }

    /// <summary>
    /// Otomatik tip: iki taraf da sayıya çevriliyorsa sayısal (toleranslı),
    /// değilse metin değerlendirmesi. Alıştırmalarda cevap tipi kayıtlı olmadığı
    /// için bu varsayılandır; biçim farklılığı yanlış sayılmaz ("0,5" = "1/2").
    /// </summary>
    public static AnswerVerdict EvaluateAuto(string expected, string given, double tolerance = DefaultNumericTolerance)
    {
        if (TryParseNumber(expected, out var expectedNumber) && TryParseNumber(given, out var givenNumber))
        {
            return Math.Abs(expectedNumber - givenNumber) <= tolerance
                ? AnswerVerdict.Correct
                : AnswerVerdict.Wrong;
        }

        return EvaluateText(expected, given);
    }

    /// <summary>
    /// Sayısal değerlendirme: ondalık ayırıcı (virgül/nokta), kesir ("3/4") ve
    /// basinç boşlukları normalize edilir; |fark| ≤ tolerance ise doğru.
    /// </summary>
    public static AnswerVerdict EvaluateNumeric(string expected, string given, double tolerance = DefaultNumericTolerance)
    {
        var expectedNumber = TryParseNumber(expected, out var expectedValue);
        var givenNumber = TryParseNumber(given, out var givenValue);
        if (!expectedNumber || !givenNumber)
        {
            return AnswerVerdict.Wrong;
        }

        return Math.Abs(expectedValue - givenValue) <= tolerance
            ? AnswerVerdict.Correct
            : AnswerVerdict.Wrong;
    }

    public static AnswerVerdict EvaluateText(string expected, string given)
    {
        return NormalizeText(expected) == NormalizeText(given)
            ? AnswerVerdict.Correct
            : AnswerVerdict.Wrong;
    }

    public static AnswerVerdict EvaluateChoice(string expected, string given)
    {
        return NormalizeChoice(expected) == NormalizeChoice(given)
            ? AnswerVerdict.Correct
            : AnswerVerdict.Wrong;
    }

    public static string NormalizeText(string value) =>
        string.Join(' ', (value ?? "").Trim().ToLowerInvariant().Split(' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    public static string NormalizeChoice(string value) =>
        (value ?? "").Trim().ToUpperInvariant() switch
        {
            "A" or "B" or "C" or "D" or "E" => (value ?? "").Trim().ToUpperInvariant(),
            "DOĞRU" or "TRUE" => "DOĞRU",
            "YANLIŞ" or "FALSE" => "YANLIŞ",
            _ => (value ?? "").Trim().ToUpperInvariant()
        };

    /// <summary>Sayı ayrıştırma: tr kültürü (virgül) ve invariant (nokta) denenir; "3/4" kesri desteklenir.</summary>
    public static bool TryParseNumber(string? input, out double value)
    {
        value = 0;
        var text = (input ?? "").Trim().Replace(" ", "");
        if (text.Length == 0) return false;

        if (text.Contains('/'))
        {
            var parts = text.Split('/', 2);
            if (!TryParseSingle(parts[0], out var numerator) ||
                !TryParseSingle(parts[1], out var denominator) ||
                Math.Abs(denominator) < double.Epsilon)
            {
                return false;
            }

            value = numerator / denominator;
            return true;
        }

        return TryParseSingle(text, out value);
    }

    private static bool TryParseSingle(string text, out double value)
    {
        // Önce tr-TR (virgül ondalık), sonra invariant (nokta ondalık).
        if (double.TryParse(text, NumberStyles.Float, new CultureInfo("tr-TR"), out value)) return true;
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return true;
        value = 0;
        return false;
    }
}
