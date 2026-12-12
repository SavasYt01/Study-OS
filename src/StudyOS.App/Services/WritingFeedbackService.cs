using System.Text.RegularExpressions;

namespace StudyOS.App.Services;

/// <summary>Yazma kontrolünde tek bir bulgu.</summary>
public sealed record WritingFinding(string Rule, string Message);

/// <summary>Yazma kontrolünün sonucu. Yöntem etiketi kullanıcıya açıkça gösterilir.</summary>
public sealed record WritingFeedbackReport(
    string Original,
    IReadOnlyList<WritingFinding> Findings,
    IReadOnlyList<string> Suggestions)
{
    public bool HasIssues => Findings.Count > 0;
    public string MethodLabel => "Kural tabanlı kontrol (offline); anlam değerlendirmesi yapmaz.";
}

/// <summary>
/// Kural tabanlı, offline yazma kontrolü. Cümlenin anlamını değerlendirmez;
/// yalnızca A1 düzeyinde sık yapılan yazım/yapı hatalarını bulur ve her bulguya
/// gerekçe verir. Yanlış pozitiften kaçınmak için bulgular öneri olarak sunulur,
/// kesin hüküm olarak değil.
/// </summary>
public static class WritingFeedbackService
{
    /// <summary>Metni kurallardan geçirir; boş metin açıkça bildirilir.</summary>
    public static WritingFeedbackReport Analyze(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return new WritingFeedbackReport(
                text ?? "",
                [new WritingFinding("empty", "Metin boş; önce bir cümle yaz.")],
                []);
        }

        var findings = new List<WritingFinding>();
        var suggestions = new List<string>();
        var trimmed = text.Trim();

        // 1) Cümle başı büyük harf
        var first = trimmed[0];
        if (!char.IsUpper(first))
        {
            findings.Add(new WritingFinding(
                "capital_start",
                $"Cümle büyük harfle başlamalı: \"{char.ToUpper(first)}{trimmed[1..]}\" gibi."));
            suggestions.Add($"Baş harfi büyüt: {char.ToUpper(first)}{trimmed[1..]}.");
        }

        // 2) Cümle sonu nokta/soru/ünlem
        var last = trimmed[^1];
        if (last is not ('.' or '?' or '!' or ',' or ':' or ';'))
        {
            findings.Add(new WritingFinding(
                "sentence_end",
                "Cümle nokta (.), soru (?) veya ünlem (!) ile bitmeli."));
            suggestions.Add($"{trimmed}.");
        }

        // 3) Tek başına "i" büyük "I" olmalı
        var iMatches = Regex.Matches(trimmed, @"\bi\b");
        if (iMatches.Count > 0)
        {
            findings.Add(new WritingFinding(
                "capital_i",
                $"Özne zamiri 'i' değil 'I' olmalı ({iMatches.Count} yerde)."));
            suggestions.Add(Regex.Replace(trimmed, @"\bi\b", "I"));
        }

        // 4) To be uyumu: I is/are, he/she/it are, you/we/they is
        var toBeErrors = new (Regex Pattern, string Correct, string Reason)[]
        {
            (new Regex(@"\bI\s+are\b", RegexOptions.IgnoreCase), "I am", "'I' ile 'am' kullanılır."),
            (new Regex(@"\bI\s+is\b", RegexOptions.IgnoreCase), "I am", "'I' ile 'am' kullanılır."),
            (new Regex(@"\b(he|she|it)\s+are\b", RegexOptions.IgnoreCase), "$1 is", "Tekil üçüncü şahıs 'is' alır."),
            (new Regex(@"\b(he|she|it)\s+am\b", RegexOptions.IgnoreCase), "$1 is", "Tekil üçüncü şahıs 'is' alır."),
            (new Regex(@"\b(you|we|they)\s+is\b", RegexOptions.IgnoreCase), "$1 are", "Çoğul/you öznesi 'are' alır."),
            (new Regex(@"\b(you|we|they)\s+am\b", RegexOptions.IgnoreCase), "$1 are", "Çoğul/you öznesi 'are' alır.")
        };
        foreach (var (pattern, correct, reason) in toBeErrors)
        {
            if (pattern.IsMatch(trimmed))
            {
                findings.Add(new WritingFinding(
                    "tobe_agreement",
                    $"To be uyuşmazlığı: {reason} → \"{correct}\" olmalı."));
            }
        }

        // 5) can sonrası to
        if (Regex.IsMatch(trimmed, @"\bcan(n't|not)?\s+to\b", RegexOptions.IgnoreCase))
        {
            findings.Add(new WritingFinding(
                "can_to",
                "'can/can't' sonrası 'to' kullanılmaz: can swim, can't swim."));
        }

        // 6) he/she/it + fiil-s eksikliği (basit sezgisel; öneri düzeyinde)
        var thirdSg = Regex.Match(trimmed, @"\b(he|she|it)\s+(run|eat|go|play|work|read|write|study|watch|drink|speak|live|like|need)\b",
            RegexOptions.IgnoreCase);
        if (thirdSg.Success)
        {
            findings.Add(new WritingFinding(
                "third_person_s",
                $"Üçüncü tekil şahısta fiil -s alır: \"{thirdSg.Groups[1].Value} {thirdSg.Groups[2].Value}s\" olabilir mi? Kontrol et."));
        }

        // 7) çift boşluk
        if (trimmed.Contains("  "))
        {
            findings.Add(new WritingFinding(
                "double_space",
                "Çift boşluk var; tek boşluk kullan."));
        }

        return new WritingFeedbackReport(trimmed, findings, suggestions);
    }
}
