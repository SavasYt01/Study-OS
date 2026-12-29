using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services.Learning.Tutor;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Çevrimdışı, deterministik öğretmen adapter'ı. LLM veya anlam analizi iddiası
/// taşımaz; bilinen komutları mevcut konu, soru ve öğretim oturumu kayıtlarına bağlar.
/// </summary>
public sealed class LocalRuleTeacher
{
    private readonly EducationContentService _content;
    private readonly TeachingSessionService _teaching;
    private readonly OfflineTutorService _offline = new();

    public LocalRuleTeacher(
        EntityRepository repository,
        EducationContentService? content = null,
        TeachingSessionService? teaching = null)
    {
        _content = content ?? new EducationContentService(repository);
        _teaching = teaching ?? new TeachingSessionService(repository);
    }

    public async Task<string> RespondAsync(
        string userMessage,
        LocalTeacherContext context,
        StudentContext student,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return context.Intent switch
        {
            LocalTeacherIntent.ExplainTopic => await ExplainTopicAsync(context.TopicKey),
            LocalTeacherIntent.ShowExample => await ShowExampleAsync(context.TopicKey),
            LocalTeacherIntent.CreateMiniQuiz => await CreateMiniQuizAsync(context.TopicKey),
            LocalTeacherIntent.EvaluateAnswer => await EvaluateAnswerAsync(userMessage, context),
            LocalTeacherIntent.SimplifyTopic => await SimplifyTopicAsync(context.TopicKey),
            LocalTeacherIntent.CreateExercise => await CreateExerciseAsync(context.TopicKey),
            _ => await _offline.AnswerAsync(userMessage, student)
        };
    }

    private async Task<string> ExplainTopicAsync(string? topicKey)
    {
        var detail = await GetDetailAsync(topicKey);
        if (detail is null) return MissingTopicMessage(topicKey);

        var concept = StepText(detail, "concept");
        var explanation = StepText(detail, "explanation");
        if (string.IsNullOrWhiteSpace(concept))
        {
            concept = Join(detail.Summary, detail.Objectives, detail.Prerequisites);
        }
        if (string.IsNullOrWhiteSpace(explanation))
        {
            explanation = Join(detail.Explanation, detail.Rules);
        }

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(concept)) parts.Add("Temel kavramlar:\n" + concept);
        if (!string.IsNullOrWhiteSpace(explanation)) parts.Add("Anlatım:\n" + explanation);
        if (parts.Count == 0) parts.Add(detail.Summary);
        return string.Join("\n\n", parts);
    }

    private async Task<string> ShowExampleAsync(string? topicKey)
    {
        var detail = await GetDetailAsync(topicKey);
        if (detail is null) return MissingTopicMessage(topicKey);

        var examples = StepText(detail, "example");
        if (string.IsNullOrWhiteSpace(examples)) examples = detail.Examples;
        if (!string.IsNullOrWhiteSpace(examples)) return "Çözümlü örnekler:\n" + examples;

        var exercise = detail.Exercises.FirstOrDefault();
        if (exercise is not null)
        {
            return "Bu konu için çözümlü örnek metni henüz yok. Alıştırma ipucu:\n" +
                   exercise.Prompt + (string.IsNullOrWhiteSpace(exercise.Hint) ? "" : "\n" + exercise.Hint);
        }
        return "Bu konu için örnek içeriği henüz eklenmemiş.";
    }

    private async Task<string> CreateMiniQuizAsync(string? topicKey)
    {
        var detail = await GetDetailAsync(topicKey);
        if (detail is null) return MissingTopicMessage(topicKey);
        if (detail.Questions.Count == 0)
        {
            return "Bu konu için mini sınav oluşturulabilecek soru kaydı yok.";
        }

        var (state, step) = await _teaching.StartMiniQuizAsync(detail.Key);
        return $"Mini sınav oturumu başlatıldı ({state.DisplayStep}/{state.TotalSteps}).\n\n" +
               step.Prompt + "\n\nCevabını yaz; deterministik kontrol ve açıklama cevap gönderildiğinde gösterilir.";
    }

    /// <summary>
    /// Faz 32 — "Konuyu basitleştir": konunun tam anlatımı yerine kısa, düz
    /// bir özet üretir. Metin konu kaydından gelir; yeni içerik uydurulmaz ve
    /// yanıtı çevrimdışı kural tabanlı öğretmenin ürettiği belirtilir.
    /// </summary>
    private async Task<string> SimplifyTopicAsync(string? topicKey)
    {
        var detail = await GetDetailAsync(topicKey);
        if (detail is null) return MissingTopicMessage(topicKey);

        var summary = detail.Summary;
        if (string.IsNullOrWhiteSpace(summary)) summary = detail.Explanation;

        var explanation = StepText(detail, "explanation");
        if (string.IsNullOrWhiteSpace(explanation)) explanation = detail.Explanation;

        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(summary)) parts.Add("Kısa özet:\n" + summary.Trim());
        if (!string.IsNullOrWhiteSpace(detail.Objectives)) parts.Add("Neler öğreneceksin:\n" + detail.Objectives.Trim());
        var opening = FirstSentences(explanation, 3);
        if (!string.IsNullOrWhiteSpace(opening)) parts.Add("Adım adım:\n" + opening);

        if (parts.Count == 0)
        {
            return "Bu konu için basitleştirilecek metin kaydı yok. Konu anlatımını açıp içeriği görebilirsin.";
        }

        return "Basitleştirilmiş anlatım (kısa özet; çevrimdışı kural tabanlı):\n\n" +
               string.Join("\n\n", parts) +
               "\n\nTam anlatım ders ekranındaki \"Konu Anlatımı\" adımında.";
    }

    /// <summary>
    /// Faz 32 — "Alıştırma oluştur": konunun veritabanındaki gerçek alıştırma
    /// kayıtlarını sıralar. Kayıt yoksa sahte soru üretmez, dürüst boş durum
    /// döndürür.
    /// </summary>
    private async Task<string> CreateExerciseAsync(string? topicKey)
    {
        var detail = await GetDetailAsync(topicKey);
        if (detail is null) return MissingTopicMessage(topicKey);
        if (detail.Exercises.Count == 0)
        {
            return "Bu konu için alıştırma kaydı yok. Mini sınavla başlayabilirsin.";
        }

        var lines = detail.Exercises.Select((exercise, index) =>
        {
            var line = $"{index + 1}. {exercise.Prompt}";
            if (!string.IsNullOrWhiteSpace(exercise.Hint)) line += "\n   İpucu: " + exercise.Hint.Trim();
            return line;
        });

        return "Alıştırmalar (konu kaydından):\n\n" + string.Join("\n\n", lines) +
               "\n\nCevabını yazarsan değerlendirebilirim.";
    }

    private static string FirstSentences(string? text, int count)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        var trimmed = text.Trim();
        var parts = trimmed.Split(['.', '!', '?'], StringSplitOptions.RemoveEmptyEntries)
            .Select(part => part.Trim())
            .Where(part => part.Length > 0)
            .Take(count)
            .ToList();
        return parts.Count == 0 ? trimmed : string.Join(". ", parts) + ".";
    }

    private async Task<string> EvaluateAnswerAsync(string userMessage, LocalTeacherContext context)
    {
        if (string.IsNullOrWhiteSpace(userMessage)) return "Önce cevabını yaz.";
        if (context.TeachingSessionId is long sessionId)
        {
            var state = await _teaching.GetStateAsync(sessionId);
            if (state is { IsActive: true })
            {
                var result = await _teaching.SubmitAnswerAsync(sessionId, userMessage.Trim());
                return result.Feedback;
            }
        }

        return "Değerlendirme için önce rehberli dersi veya mini sınavı başlat. " +
               "Beklenen cevap ve aktif oturum olmadan doğru/yanlış kararı veremem.";
    }

    private async Task<TopicDetail?> GetDetailAsync(string? topicKey)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return null;
        return await _content.GetTopicAsync(topicKey);
    }

    private static string? StepText(TopicDetail detail, string stepKey) =>
        detail.StepContents.FirstOrDefault(step => step.StepKey == stepKey &&
            !string.IsNullOrWhiteSpace(step.Content))?.Content;

    private static string Join(params string?[] parts) =>
        string.Join("\n\n", parts.Where(part => !string.IsNullOrWhiteSpace(part)));

    private static string MissingTopicMessage(string? topicKey) =>
        string.IsNullOrWhiteSpace(topicKey)
            ? "Önce bir konu seç. Konu seçilmeden konu anlatımı, örnek veya mini sınav üretilemez."
            : "Seçili konu bulunamadı. Başka bir konu seçip yeniden dene.";
}
