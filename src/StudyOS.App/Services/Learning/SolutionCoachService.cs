using System.Text;
using System.Text.RegularExpressions;
using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Faz 21 (P21-03) — adım adım çözüm koçu için deterministik çekirdek.
///
/// Kabul: ara adım istenir; çözüm baştan verilmez. İlk istekte çözümün hiçbir
/// adımı açılmaz ve öğrenciden ilk ara adım yazması istenir; sonraki isteklerde
/// yalnızca birer adım açılır ve her adımda sıradaki adım öğrenciye sorulur.
/// LLM bu sınıfın içine girmez — varsa yalnızca yönlendirici ipucu olarak
/// üstüne eklenir (bkz. <see cref="SolutionCoachCue.AiHint"/>).
/// </summary>
public sealed class SolutionCoachService
{
    /// <summary>Çözüm metni kayıtlı değilse dürüst mesaj; adım uydurulmaz.</summary>
    public const string NoSolutionText =
        "Bu alıştırma için kayıtlı çözüm metni yok; ipucu ve cevap alanından yararlan.";

    private const int MinSolutionCharsForLeakCheck = 12;

    /// <summary>
    /// Verilen istek seviyesi için koç mesajı üretir.
    /// <paramref name="revealLevel"/> 1 tabanlıdır: 1 = çözüm açılmaz, yalnızca
    /// ilk ara adım istenir; n = ilk (n-1) adım açılır.
    /// </summary>
    public SolutionCoachCue BuildCue(LessonExerciseItem exercise, int revealLevel)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var steps = SplitSteps(exercise.Solution);
        if (steps.Count == 0)
        {
            return new SolutionCoachCue(NoSolutionText, 0, 0, IsComplete: true);
        }

        var level = Math.Max(1, revealLevel);
        var revealed = Math.Min(level - 1, steps.Count);
        var builder = new StringBuilder();

        if (revealed == 0)
        {
            builder.Append("Önce sen dene: çözümün ilk ara adımını yaz. ");
            if (!string.IsNullOrWhiteSpace(exercise.Hint))
            {
                builder.Append("İpucu: ").Append(exercise.Hint.Trim()).Append(' ');
            }

            builder.Append("Hazır olduğunda tekrar bas; ilk adımı birlikte kontrol edelim.");
        }
        else
        {
            builder.Append("Açılan adım")
                .Append(revealed > 1 ? "lar" : "")
                .Append(" (").Append(revealed).Append('/').Append(steps.Count).Append("):");
            for (var i = 0; i < revealed; i++)
            {
                builder.AppendLine().Append(i + 1).Append(". ").Append(steps[i]);
            }

            if (revealed >= steps.Count)
            {
                builder.AppendLine()
                    .Append("Çözümün tamamı bu. Cevabını karşılaştır: ")
                    .Append(exercise.Answer);
            }
            else
            {
                builder.AppendLine()
                    .Append("Sıradaki (").Append(revealed + 1)
                    .Append(".) adımı sen yaz; hazır olduğunda tekrar bas.");
            }
        }

        return new SolutionCoachCue(
            builder.ToString().Trim(), revealed, steps.Count, revealed >= steps.Count);
    }

    /// <summary>
    /// Çözüm metnini adımlara böler: önce satırlar; tek satırsa "→" ayracı,
    /// sonra "1. / 2)" numaralandırma denenir. Hiçbiri tutmazsa tek adım sayılır.
    /// </summary>
    public static IReadOnlyList<string> SplitSteps(string? solution)
    {
        if (string.IsNullOrWhiteSpace(solution))
        {
            return [];
        }

        var normalized = solution.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n');
        var lines = normalized.Split('\n')
            .Select(line => line.Trim())
            .Where(line => line.Length > 0)
            .ToList();
        if (lines.Count > 1)
        {
            return lines;
        }

        var single = lines[0];
        var byArrow = SplitBySeparator(single, @"(?:\s*→\s*|\s*->\s*)");
        if (byArrow.Count > 1)
        {
            return byArrow;
        }

        // "3.14" gibi ondalıklar bölüm sınırı sayılmaz: ardından boşluk şartı var.
        var numbered = Regex.Split(single, @"(?=(?<!\d)\d{1,2}[.)]\s)")
            .Select(part => part.Trim())
            .Where(part => part.Length > 0)
            .ToList();
        return numbered.Count > 1 ? numbered : [single];
    }

    /// <summary>
    /// Güvenlik kontrolü: model yanıtı çözümün tamamını içeriyorsa metin
    /// reddedilir (deterministik adım sırası bozulmaz, çözüm baştan verilmez).
    /// </summary>
    public static bool LooksLikeFullSolution(string? text, string? solution)
    {
        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(solution))
        {
            return false;
        }

        var normalizedSolution = NormalizeForLeakCheck(solution);
        if (normalizedSolution.Length < MinSolutionCharsForLeakCheck)
        {
            return false; // Çok kısa metin eşleşmesi yanlış pozitif üretir.
        }

        return NormalizeForLeakCheck(text).Contains(normalizedSolution, StringComparison.Ordinal);
    }

    private static IReadOnlyList<string> SplitBySeparator(string text, string pattern) =>
        Regex.Split(text, pattern)
            .Select(part => part.Trim())
            .Where(part => part.Length > 0)
            .ToList();

    private static string NormalizeForLeakCheck(string value) =>
        Regex.Replace(value.Trim().ToLowerInvariant(), @"\s+", " ");
}

/// <summary>
/// Çözüm koçu çıktısı. <see cref="Message"/> deterministik çekirdeğin mesajı;
/// <see cref="AiHint"/> yalnızca gerçek bir LLM sağlayıcısından geldiğinde doludur
/// (çevrimdışıyken null kalır — sahte AI üretilmez).
/// </summary>
public sealed record SolutionCoachCue(
    string Message,
    int RevealedSteps,
    int TotalSteps,
    bool IsComplete,
    string? AiHint = null,
    string? AiProviderLabel = null)
{
    public string BuildText()
    {
        if (string.IsNullOrWhiteSpace(AiHint))
        {
            return Message;
        }

        return Message + Environment.NewLine + Environment.NewLine +
               $"[{AiProviderLabel ?? "AI"}] {AiHint}";
    }
}
