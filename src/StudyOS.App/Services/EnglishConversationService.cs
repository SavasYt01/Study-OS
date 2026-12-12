using System.Text.RegularExpressions;

namespace StudyOS.App.Services;

/// <summary>Konuşma sahnesindeki tek adım: öğretmenin sözü ve beklenen anahtar kalıp.</summary>
public sealed record ConversationStep(
    int Index,
    string TeacherLine,
    string TeacherLineTr,
    string ExpectedPattern,
    string HintTr);

/// <summary>Adım cevabının değerlendirilmesi.</summary>
public sealed record ConversationStepResult(
    bool IsAcceptable,
    string Feedback,
    string? SuggestedCorrection);

/// <summary>
/// Metin tabanlı İngilizce konuşma öğretmeni (A1). Mikrofon/tanuma olmadan da
/// tam çalışır: öğretmen sıralı diyalog adımlarını sorar, öğrenci yazılı cevap
/// verir, sistem kalıp ve temel yazım kurallarına göre destekleyici geri bildirim
/// verir. Cevabı kesin doğru/yanlış diye damgalamaz; kabul edilebilirlik
/// beklenen kalıbın varlığına bakar.
/// </summary>
public sealed class EnglishConversationService
{
    private readonly List<ConversationStep> _steps;

    public EnglishConversationService()
    {
        _steps =
        [
            new(1, "Hello! What is your name?",
                "Merhaba! Adın ne?",
                "My name is ... / I am ...",
                "Kendi adını söyle: \"My name is Ali.\" ya da \"I am Ali.\""),
            new(2, "Nice to meet you! How are you today?",
                "Tanıştığımıza memnun oldum! Bugün nasılsın?",
                "I am fine / I am tired / I am good",
                "Duygunu 'I am ...' ile söyle: \"I am fine, thank you.\""),
            new(3, "Where are you from?",
                "Nerelisin?",
                "I am from ...",
                "Şehrini veya ülkeni söyle: \"I am from Turkey.\""),
            new(4, "How old are you?",
                "Kaç yaşındasın?",
                "I am ... years old",
                "Yaşını söyle: \"I am sixteen years old.\""),
            new(5, "What do you do every morning?",
                "Her sabah ne yaparsın?",
                "I ... every morning (Present Simple)",
                "Rutinini Present Simple ile anlat: \"I go to school every morning.\""),
            new(6, "Do you like English? Why?",
                "İngilizceyi sever misin? Neden?",
                "Yes, I do. / No, I don't. + neden",
                "Kısa cevap verip neden ekleyebilirsin: \"Yes, I do. Because I watch English videos.\""),
            new(7, "What can you do well?",
                "Ne işi iyi yaparsın?",
                "I can ... well",
                "Yeteneğini 'I can ...' ile söyle: \"I can play football well.\""),
            new(8, "It was nice talking to you. Goodbye!",
                "Seninle konuşmak güzeldi. Hoşça kal!",
                "Goodbye / Bye / See you",
                "Vedalaş: \"Goodbye!\" ya da \"See you later.\"")
        ];
    }

    public IReadOnlyList<ConversationStep> Steps => _steps;

    public ConversationStep GetStep(int index) =>
        _steps.FirstOrDefault(s => s.Index == index)
        ?? _steps[^1];

    /// <summary>Öğrenci cevabını değerlendirir; boş cevap açıkça yönlendirilir.</summary>
    public ConversationStepResult Evaluate(int stepIndex, string answer)
    {
        if (string.IsNullOrWhiteSpace(answer))
        {
            return new ConversationStepResult(
                false,
                "Boş bırakma; denemek serbest. Yanlış olursa birlikte düzeltiriz.",
                null);
        }

        var trimmed = answer.Trim();
        var step = GetStep(stepIndex);

        // Beklenen kalıp var mı?
        var patternOk = step.ExpectedPattern
            .Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(option => MatchesPattern(trimmed, option));

        var correction = FindCorrection(trimmed);
        if (!patternOk)
        {
            var feedback = correction is not null
                ? $"Cümlende küçük düzeltme var: {correction}. Şimdi kalıbı deneyelim: {step.ExpectedPattern}. {step.HintTr}"
                : $"Farklı bir yapı kullandın; sorun değil. Beklenen kalıp: {step.ExpectedPattern}. {step.HintTr}";
            return new ConversationStepResult(false, feedback, correction);
        }

        var acceptableFeedback = correction is not null
            ? $"Anladım! Küçük düzeltme: {correction} Doğru kalıbı kullandın."
            : "Doğru kalıbı kullandın, devam!";
        return new ConversationStepResult(true, acceptableFeedback, correction);
    }

    private static bool MatchesPattern(string answer, string expectedOption)
    {
        // "My name is ..." gibi şablonlarda sabit kısmın varlığına bakılır; ... jokerdir.
        var fixedPart = expectedOption
            .Replace("...", "", StringComparison.Ordinal)
            .Trim(' ', '.', '?');
        if (fixedPart.Length == 0)
        {
            return answer.Length > 0;
        }
        return answer.Contains(fixedPart, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Basit kural tabanlı düzeltme; bulgu yoksa null döner.</summary>
    private static string? FindCorrection(string answer)
    {
        var issues = new List<string>();
        var corrected = answer;

        if (Regex.IsMatch(corrected, @"\bi\b"))
        {
            corrected = Regex.Replace(corrected, @"\bi\b", "I");
            issues.Add("özne 'i' değil 'I' yazılır");
        }

        if (Regex.IsMatch(corrected, @"^\p{Ll}"))
        {
            corrected = char.ToUpper(corrected[0]) + corrected[1..];
            issues.Add("cümle büyük harfle başlar");
        }

        if (Regex.IsMatch(corrected, @"\bI\s+(are|is)\b", RegexOptions.IgnoreCase))
        {
            corrected = Regex.Replace(corrected, @"\bI\s+are\b", "I am", RegexOptions.IgnoreCase);
            corrected = Regex.Replace(corrected, @"\bI\s+is\b", "I am", RegexOptions.IgnoreCase);
            issues.Add("'I' ile 'am' kullanılır");
        }

        if (Regex.IsMatch(corrected, @"\b(he|she|it)\s+are\b", RegexOptions.IgnoreCase))
        {
            corrected = Regex.Replace(corrected, @"\b(he|she|it)\s+are\b", "$1 is", RegexOptions.IgnoreCase);
            issues.Add("tekil üçüncü şahıs 'is' alır");
        }

        var last = corrected[^1];
        if (last is not ('.' or '?' or '!'))
        {
            corrected += ".";
            issues.Add("cümle nokta ile biter");
        }

        return issues.Count == 0 ? null : $"{corrected} ({string.Join(", ", issues)}).";
    }
}
