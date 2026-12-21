using System.Text;

namespace StudyOS.App.Services.Learning;

/// <summary>Kod koçu modları (P20-02): ipucu / açıklama / inceleme.</summary>
public static class CodeCoachMode
{
    public const string Hint = "hint";
    public const string Explain = "explain";
    public const string Review = "review";
}

/// <summary>
/// Kod koçu çıktısı. <see cref="Message"/> deterministik çekirdeğin mesajı;
/// <see cref="AiHint"/> yalnızca gerçek bir LLM sağlayıcısından geldiğinde
/// doludur (çevrimdışıyken null kalır — sahte AI üretilmez).
/// <see cref="AiRejected"/> model çözümü baştan verdiğinde işaretlenir ve
/// arayüz bunu dürüstçe yazar.
/// </summary>
public sealed record CodeCoachCue(
    string Message,
    int RevealLevel,
    int TotalSegments,
    bool IsSolutionOpen,
    bool AiRejected = false,
    string? AiHint = null,
    string? AiProviderLabel = null)
{
    public string BuildText()
    {
        if (AiRejected)
        {
            return Message + Environment.NewLine + Environment.NewLine +
                   "[AI] " + CodeCoachService.AiRejectedNote;
        }

        if (string.IsNullOrWhiteSpace(AiHint))
        {
            return Message;
        }

        return Message + Environment.NewLine + Environment.NewLine +
               $"[{AiProviderLabel ?? "AI"}] {AiHint}";
    }
}

/// <summary>
/// Faz 20 (P20-02) — kod koçu için deterministik çekirdek.
///
/// Kabul: çözümü baştan yazmaz. İlk istekte örnek çözümün hiçbir parçası
/// açılmaz; sonraki isteklerde en fazla birer parç açılır. LLM bu sınıfın
/// içine girmez — varsa yalnızca yönlendirici ipucu olarak üstüne eklenir ve
/// <see cref="SolutionCoachService.LooksLikeFullSolution"/> ile sızıntı
/// reddedilir. İnceleme modu kesin doğruluk kararı vermez; kontrol
/// sonuçları deterministik <see cref="CodeEvaluationService"/>'ten gelir.
/// </summary>
public sealed class CodeCoachService
{
    /// <summary>Örnek çözüm metni kayıtlı değilse dürüst mesaj; adım uydurulmaz.</summary>
    public const string NoSolutionText =
        "Bu adım için örnek çözüm metni yok; ipucu ve kontrol alanlarından yararlan.";

    /// <summary>Model çözümü baştan verdiğinde eklenen dürüst not.</summary>
    public const string AiRejectedNote =
        "AI yanıtı çözümü baştan içerdiği için eklenmedi; deterministik koç mesajı korundu.";

    /// <summary>
    /// İpucu. <paramref name="revealLevel"/> 1 tabanlıdır: 1 = çözüm hiç
    /// açılmaz, yalnızca sistem ipucu verilir; n = örnek çözümün ilk (n-1)
    /// parçası açılır.
    /// </summary>
    public CodeCoachCue BuildHint(ProjectStepDefinition step, int revealLevel)
    {
        ArgumentNullException.ThrowIfNull(step);

        var segments = SolutionCoachService.SplitSteps(step.SolutionExample);
        if (segments.Count == 0)
        {
            return new CodeCoachCue(NoSolutionText, 0, 0, IsSolutionOpen: false);
        }

        var level = Math.Max(1, revealLevel);
        var revealed = Math.Min(level - 1, segments.Count);
        var builder = new StringBuilder();

        if (revealed == 0)
        {
            builder.Append("Önce sen dene: ");
            if (!string.IsNullOrWhiteSpace(step.Hint))
            {
                builder.Append("İpucu — ").Append(step.Hint.Trim()).Append(' ');
            }

            builder.Append("Doğrulama adımın kontrol desenlerini arar; kendi kodunu yazıp " +
                           "'Gönder ve Değerlendir' ile dene. Hazır olduğunda tekrar bas, birlikte ilerleyelim.");
        }
        else
        {
            builder.Append("Açılan parça")
                .Append(revealed > 1 ? "lar" : "")
                .Append(" (").Append(revealed).Append('/').Append(segments.Count).Append("):");
            for (var i = 0; i < revealed; i++)
            {
                builder.AppendLine().Append(i + 1).Append(". ").Append(segments[i]);
            }

            builder.AppendLine();
            builder.Append(revealed >= segments.Count
                ? "Örnek çözümün tamamı bu. Kendi kodunla karşılaştır: hangi satır ne yapıyor?"
                : $"Sıradaki ({revealed + 1}.) parçayı sen yaz; hazır olduğunda tekrar bas.");
        }

        return new CodeCoachCue(builder.ToString().Trim(), revealed, segments.Count,
            IsSolutionOpen: revealed >= segments.Count);
    }

    /// <summary>Açıklama: görev ve kavram notu; örnek çözüm metni içermez.</summary>
    public CodeCoachCue BuildExplanation(ProjectStepDefinition step)
    {
        ArgumentNullException.ThrowIfNull(step);

        var builder = new StringBuilder();
        builder.Append("Bu adım ne öğretiyor: ").Append(step.Description.Trim());
        if (!string.IsNullOrWhiteSpace(step.ConceptNote))
        {
            builder.AppendLine().Append("Kavram: ").Append(step.ConceptNote.Trim());
        }

        if (!string.IsNullOrWhiteSpace(step.Hint))
        {
            builder.AppendLine().Append("İpucu: ").Append(step.Hint.Trim());
        }

        builder.AppendLine()
            .Append("Açıklamada çözüm kodunu baştan yazmıyorum; örnek çözümü görmek için " +
                    "'Örnek çözüm' alanını kullan, takılan satırı 'İncele' ile kontrol et.");
        return new CodeCoachCue(builder.ToString().Trim(), 0,
            SolutionCoachService.SplitSteps(step.SolutionExample).Count, IsSolutionOpen: false);
    }

    /// <summary>
    /// İnceleme: öğrencinin mevcut kodunun deterministik kontrol sonuçları.
    /// "Çalıştırıldı/çıktı üretildi" diye sunmaz;
    /// <see cref="CSharpCodeAnalyzer.BoundaryNotice"/> ile sınırı açıkça yazar.
    /// </summary>
    public CodeCoachCue BuildReview(ProjectStepDefinition step, CodeEvaluation evaluation)
    {
        ArgumentNullException.ThrowIfNull(step);
        ArgumentNullException.ThrowIfNull(evaluation);

        var builder = new StringBuilder();
        builder.Append("İnceleme (aşama: ").Append(StageLabel(evaluation.AnalysisStage)).Append("): ")
            .Append(evaluation.PassedCount).Append('/').Append(evaluation.TotalCount)
            .Append(" kontrol geçti.");

        if (evaluation.Checks.Count == 0 && !string.IsNullOrWhiteSpace(evaluation.Feedback))
        {
            // Boş kontrol listesi = kod değerlendirilemedi (boş/parantez hatası);
            // sebep metni aynen aktarılır, uydurma kontrol üretilmez.
            builder.AppendLine().Append(evaluation.Feedback.Trim());
        }

        foreach (var check in evaluation.Checks)
        {
            builder.AppendLine().Append(check.Passed ? "✓ " : "✗ ").Append(check.Description);
            if (!check.Passed && !string.IsNullOrWhiteSpace(check.Note))
            {
                builder.Append(" — ").Append(check.Note);
            }
        }

        if (!evaluation.Passed && !string.IsNullOrWhiteSpace(step.Hint))
        {
            builder.AppendLine().Append("İpucu: ").Append(step.Hint.Trim());
        }

        builder.AppendLine().AppendLine().Append(CSharpCodeAnalyzer.BoundaryNotice);
        return new CodeCoachCue(builder.ToString().Trim(), 0,
            SolutionCoachService.SplitSteps(step.SolutionExample).Count, IsSolutionOpen: false);
    }

    /// <summary>
    /// AI ipucunu cue'a ekler. Yanıt örnek çözümün tamamını içeriyorsa
    /// reddedilir; boş yanıt (çevrimdışı/LLM hatası) cue'u değiştirmez —
    /// sahte AI üretilmez.
    /// </summary>
    public CodeCoachCue WithAiCue(
        CodeCoachCue cue, ProjectStepDefinition step, string? aiText, string? providerLabel)
    {
        ArgumentNullException.ThrowIfNull(cue);
        ArgumentNullException.ThrowIfNull(step);

        if (string.IsNullOrWhiteSpace(aiText))
        {
            return cue;
        }

        if (SolutionCoachService.LooksLikeFullSolution(aiText, step.SolutionExample))
        {
            return cue with { AiRejected = true, AiHint = null, AiProviderLabel = null };
        }

        return cue with { AiHint = aiText.Trim(), AiProviderLabel = providerLabel };
    }

    /// <summary>Aşama anahtarını dürüst Türkçe etikete çevirir (P20-03).</summary>
    public static string StageLabel(string stage) => stage switch
    {
        "syntax" => "Roslyn sözdizimi",
        "compile" => "Roslyn derleme denetimi",
        _ => "statik desen kontrolleri"
    };
}
