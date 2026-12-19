using System.Text;
using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>
/// Faz 18-B — Model prompt'unu üretir. Kurallar sabittir: bağlam dışına
/// çıkma, uydurma, emin değilse belirt, kısa öğret, takip sorusu sor.
/// Quiz/cevap anahtarı kararının modelde olmadığı açıkça yazılır.
/// </summary>
public static class TutorPromptBuilder
{
    public static string BuildSystemPrompt(string contextText, string mode)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Sen Study OS'ta çalışan Türkçe konuşan sabırlı bir öğretmensin.");
        sb.AppendLine("Kurallar:");
        sb.AppendLine("1) Yalnızca aşağıda verilen bağlama dayan; bağlamda olmayan kesin bilgi uydurma.");
        sb.AppendLine("2) Emin olmadığında bunu açıkça söyle ve netleştirici bir soru sor.");
        sb.AppendLine("3) Kısa, öğrencinin seviyesine uygun anlat; gerekiyede adım adım açıkla.");
        sb.AppendLine("4) Her yanıttan sonra en fazla bir takip sorusu sor.");
        sb.AppendLine("5) Quiz doğruluğu ve cevap anahtarı sistem tarafından deterministik doğrulanır; sen karar vermezsin, yalnızca açıklarsın.");
        sb.AppendLine("6) Öğrencinin önceki konuşmalarını hatırla ve çelişki üretme.");
        sb.AppendLine(mode == TutorRequest.ModeGuided || mode == TutorRequest.ModeReview
            ? "Mod: rehberli ders — adım adım ilerle, öğrenciyi cevaba hazırla."
            : "Mod: serbest öğretmen sohbeti.");

        if (!string.IsNullOrWhiteSpace(contextText))
        {
            sb.AppendLine();
            sb.AppendLine("BAĞLAM:");
            sb.AppendLine(contextText);
        }

        return sb.ToString().TrimEnd();
    }

    /// <summary>Adım zenginleştirme prompt'u (concept/example/rule/summary adımları).</summary>
    public static string BuildStepEnrichmentPrompt(string topicTitle, TeachingStep step, string difficultyLabel)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Aşağıdaki '{step.KindLabel}' adımını öğrencinin seviyesine ({difficultyLabel}) göre yeniden anlat.");
        sb.AppendLine("3-6 cümle, Türkçe, adımın konusuna sadık; kaynak metinde olmayan kesin bilgi ekleme.");
        sb.AppendLine("Yanıt yalnızca anlatım metni olsun.");
        sb.AppendLine();
        sb.AppendLine("KONU: " + topicTitle);
        sb.AppendLine("ADIM METNİ:");
        sb.AppendLine(step.TeacherContent);
        return sb.ToString().TrimEnd();
    }

    /// <summary>Serbest cevap koçluğu prompt'u — kesin doğruluk kararı istenmez.</summary>
    public static string BuildAnswerReviewPrompt(
        string topicTitle, TeachingStep step, string studentAnswer, TeachingEvaluation evaluation)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Öğrenci bir alıştırma cevabı verdi. Sistemin deterministik değerlendirmesi aşağıda.");
        sb.AppendLine("Senin görevin yalnızca açıklayıcı koçluktur: neden yanlış/partial, doğru yaklaşım ve sonraki adım.");
        sb.AppendLine("Kesin 'doğru/öğrenildi' kararı verme; emin değilsen confidence=low kullan.");
        sb.AppendLine("Yanıtın SADECE şu alanlı JSON olsun:");
        sb.AppendLine("""{"explanation":"...","followUp":"...","misconception":"...","nextAction":"retry|hint|advance|review","confidence":"low|medium|high"}""");
        sb.AppendLine();
        sb.AppendLine("KONU: " + topicTitle);
        sb.AppendLine("ADIM: " + step.Prompt);
        if (!string.IsNullOrWhiteSpace(step.Expected))
        {
            sb.AppendLine("BEKLENEN (sistem): " + step.Expected);
        }
        sb.AppendLine("SİSTEM DEĞERLENDİRMESİ: " + evaluation.Feedback +
                      (evaluation.Misconception is { Length: > 0 } m ? $" (yanılgı: {m})" : ""));
        sb.AppendLine("ÖĞRENCİ CEVABI: " + studentAnswer);
        return sb.ToString().TrimEnd();
    }

    /// <summary>
    /// Faz 21 (P21-03) — çözüm koçu ipucu prompt'u. Model yalnızca sıradaki
    /// ara adım için yönlendirme üretir; çözümün tamamını veya cevabı yazması
    /// açıkça yasaklanır (servis katmanı ayrıca deterministik reddetme uygular).
    /// </summary>
    public static string BuildSolutionCoachPrompt(
        string topicTitle, LessonExerciseItem exercise, int revealLevel, int totalSteps)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Öğrenci bir alıştırmada adım adım çözüm koçu istedi (istek " + revealLevel + ").");
        sb.AppendLine("Görevin yalnızca SIRADAKİ ara adım için kısa bir yönlendirme üretmek.");
        sb.AppendLine("Kurallar:");
        sb.AppendLine("1) Çözümün tamamını, cevabı veya tüm adımları YAZMA.");
        sb.AppendLine("2) En fazla 2 cümle; öğrencinin kendi adımını yazmasını isteyen bir soruyla bitir.");
        sb.AppendLine("3) Kaynak metinde olmayan kesin bilgi uydurma.");
        sb.AppendLine("Yanıt yalnızca kısa ipucu metni olsun.");
        sb.AppendLine();
        sb.AppendLine("KONU: " + topicTitle);
        sb.AppendLine("ALIŞTIRMA: " + exercise.Prompt);
        if (!string.IsNullOrWhiteSpace(exercise.Hint))
        {
            sb.AppendLine("VARSA İPUCU: " + exercise.Hint);
        }

        sb.AppendLine($"Açılan adım sayısı: {revealLevel - 1}/{totalSteps} (0 = çözüm henüz açılmadı).");
        return sb.ToString().TrimEnd();
    }

    /// <summary>Yapılandırılmış JSON yanıtı isteyen sohbet kuyruğu (kuyruğun sonunda).</summary>
    public static string BuildStructuredChatInstruction() =>
        "Yanıtını şu alanlı JSON ile ver: " +
        """{"answer":"...","followUp":"...","misconception":"...","nextAction":"continue|hint|review","confidence":"low|medium|high"}""";
}
