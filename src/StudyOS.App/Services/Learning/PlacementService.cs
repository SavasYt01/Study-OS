using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning;

/// <summary>Faz 21 (P21-02) — ölçme-first başlangıç seviyesi konu durumu.</summary>
public enum PlacementState
{
    /// <summary>Aday konu: sorusu var, henüz öğrenilmedi ve açık tekrar kaydı yok.</summary>
    Ready,
    /// <summary>Konu zaten öğrenildi; ölçme kapsamı dışı, atlanır.</summary>
    AlreadyLearned,
    /// <summary>Açık tekrar/yanlış kaydı var; ölçme yerine tekrar akışı işletilir.</summary>
    InReview,
    /// <summary>Konuda kayıtlı soru yok; dürüst not üretilir, otomatik işaretlenemez.</summary>
    NoQuestion
}

/// <summary>Track sırasındaki bir konu için ölçme durumu; soru yoksa Question null kalır.</summary>
public sealed record PlacementItem(
    string TopicKey,
    string TopicTitle,
    int SortOrder,
    PlacementState State,
    QuizQuestionItem? Question,
    string Note)
{
    public bool IsAnswerable => State == PlacementState.Ready && Question is not null;

    public string StateLabel => State switch
    {
        PlacementState.Ready => "Ölçülecek",
        PlacementState.AlreadyLearned => "Öğrenildi — atlandı",
        PlacementState.InReview => "Tekrar listesinde — ölçme dışı",
        _ => "Soru yok"
    };
}

/// <summary>Bir track için ölçme paketi; sıralama konu takip sırasıdır.</summary>
public sealed record PlacementTest(
    string TrackKey,
    string TrackTitle,
    IReadOnlyList<PlacementItem> Items)
{
    public int ReadyCount => Items.Count(item => item.IsAnswerable);

    public int LearnedSkipCount => Items.Count(item => item.State == PlacementState.AlreadyLearned);

    public int ReviewSkipCount => Items.Count(item => item.State == PlacementState.InReview);

    public int NoQuestionCount => Items.Count(item => item.State == PlacementState.NoQuestion);

    public string SummaryLabel => ReadyCount == 0
        ? "Ölçülecek konu yok."
        : $"{ReadyCount} konu ölçülecek. Doğru cevap konuyu öğrenildi sayılır ve rota atlar; " +
          "yanlış cevap konuyu tekrar listesine geçirir.";
}

/// <summary>Placement cevap sonucu; öğrenme durumu değişikliği açıkça taşınır.</summary>
public sealed record PlacementAnswerResult(
    bool IsCorrect,
    string CorrectOption,
    string Explanation,
    bool TopicLearned,
    string Message,
    string? ChosenOptionExplanation = null);

/// <summary>
/// Faz 21 (P21-02) — ölçme-first başlangıç seviyesi. Track sırasındaki konulardan
/// sırayla birer soru seçer; doğru cevap konuyu <c>learned</c> yapar (rota değişir),
/// yanlış cevap mevcut tekrar/yanlış defteri akışına girer. Deterministiktir;
/// LLM kullanmaz ve quiz doğruluğu veritabanındaki doğru seçenekle karşılaştırılır.
/// </summary>
public sealed class PlacementService
{
    private readonly EntityRepository _entities;
    private readonly EducationContentService _content;

    public PlacementService(EntityRepository entities, EducationContentService content)
    {
        _entities = entities;
        _content = content;
    }

    /// <summary>Track sırasındaki tüm konuları ölçme durumuyla birlikte getirir.</summary>
    public async Task<PlacementTest> GetPlacementAsync(string trackKey)
    {
        if (string.IsNullOrWhiteSpace(trackKey))
        {
            throw new ArgumentException("Rota anahtarı boş olamaz.", nameof(trackKey));
        }

        var trackRows = await _entities.QueryAsync(
            "SELECT title FROM content_tracks WHERE stable_key = $key;",
            ("$key", trackKey));
        if (trackRows.Count == 0)
        {
            throw new InvalidOperationException("Ölçme testi: rota bulunamadı.");
        }

        var topicRows = await _entities.QueryAsync(
            """
            SELECT c.stable_key, c.title, c.sort_order,
                   COALESCE(p.status, 'not_started') AS status,
                   (SELECT COUNT(*) FROM learning_review_items r
                     WHERE r.topic_key = c.stable_key AND r.is_mastered = 0) AS open_reviews
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.track_key = $track
            ORDER BY c.sort_order, c.id;
            """,
            ("$track", trackKey));

        var items = new List<PlacementItem>(topicRows.Count);
        foreach (var row in topicRows)
        {
            var topicKey = row.Text("stable_key") ?? "";
            var state = ResolveState(row.Text("status") ?? "not_started",
                Convert.ToInt32(row.Number("open_reviews")));
            var question = state == PlacementState.Ready
                ? await LoadFirstQuestionAsync(topicKey)
                : null;
            if (state == PlacementState.Ready && question is null)
            {
                state = PlacementState.NoQuestion;
            }

            items.Add(new PlacementItem(
                topicKey,
                row.Text("title") ?? "",
                Convert.ToInt32(row.Number("sort_order")),
                state,
                question,
                NoteFor(state)));
        }

        return new PlacementTest(trackKey, trackRows[0].Text("title") ?? "", items);
    }

    /// <summary>
    /// Ölçme cevabını kaydeder. Soru konuya bağlı değilse veya konu artık ölçme
    /// adayı değilse kayıt reddedilir. Doğru cevap konuyu learned yapar ve
    /// <c>review_history</c>'ye 'placement' satırı düşer; yanlış cevap mevcut
    /// quiz akışını (needs_review + tekrar + yanlış defter) işletir.
    /// </summary>
    public async Task<PlacementAnswerResult> AnswerAsync(
        string topicKey, long questionId, string chosenOption)
    {
        if (string.IsNullOrWhiteSpace(topicKey))
        {
            throw new ArgumentException("Konu anahtarı boş olamaz.", nameof(topicKey));
        }

        var linkRows = await _entities.QueryAsync(
            "SELECT 1 FROM lesson_quiz_map WHERE topic_key = $topic AND question_id = $question LIMIT 1;",
            ("$topic", topicKey), ("$question", questionId));
        if (linkRows.Count == 0)
        {
            throw new InvalidOperationException(
                "Bu soru seçili konuya bağlı değil; ölçme kaydedilmedi.");
        }

        var state = await ResolveStateAsync(topicKey);
        if (state != PlacementState.Ready)
        {
            throw new InvalidOperationException(
                "Bu konu artık ölçme adayı değil: " + NoteFor(state));
        }

        var quiz = await _content.AnswerQuizAsync(questionId, chosenOption);
        if (!quiz.IsCorrect)
        {
            // Yanlış: tekrar kaydı, yanlış defteri ve 'quiz_wrong' geçmişi
            // AnswerQuizCoreAsync içinde oluşur; rota tekrar tarafına döner.
            return new PlacementAnswerResult(
                false, quiz.CorrectOption, quiz.Explanation, false,
                $"Yanlış. Konu tekrar listesine girdi; doğru seçenek {quiz.CorrectOption}. " +
                (quiz.ChosenOptionExplanation ?? quiz.Explanation),
                quiz.ChosenOptionExplanation);
        }

        var learned = true;
        var message = "Doğru. Konu öğrenildi sayıldı; rota sıradaki konuya geçebilir.";
        try
        {
            await _content.SetTopicStatusAsync(topicKey, "learned");
        }
        catch (InvalidOperationException ex)
        {
            // Guard tetiklendi (ör. eşzamanlı açılan yanlış): dürüst mesaj, sahte öğrenme yok.
            learned = false;
            message = "Doğru cevap kaydedildi; ancak konu öğrenildi olarak işaretlenemedi. " + ex.Message;
        }

        await _entities.InsertAsync("review_history", new Dictionary<string, object?>
        {
            ["topic_key"] = topicKey,
            ["action"] = "placement",
            ["note"] = learned
                ? "Ölçme testi: doğru — konu öğrenildi sayıldı"
                : "Ölçme testi: doğru — durum değişikliği engellendi"
        });

        return new PlacementAnswerResult(
            true, quiz.CorrectOption, quiz.Explanation, learned, message, quiz.ChosenOptionExplanation);
    }

    /// <summary>Konunun anlık ölçme durumu; cevap öncesi yeniden doğrulama için.</summary>
    private async Task<PlacementState> ResolveStateAsync(string topicKey)
    {
        var rows = await _entities.QueryAsync(
            """
            SELECT COALESCE(p.status, 'not_started') AS status,
                   (SELECT COUNT(*) FROM learning_review_items r
                     WHERE r.topic_key = c.stable_key AND r.is_mastered = 0) AS open_reviews
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.stable_key = $key;
            """,
            ("$key", topicKey));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Konu bulunamadı; ölçme kaydedilmedi.");
        }

        return ResolveState(rows[0].Text("status") ?? "not_started",
            Convert.ToInt32(rows[0].Number("open_reviews")));
    }

    private static PlacementState ResolveState(string status, int openReviews)
    {
        if (status == "learned") return PlacementState.AlreadyLearned;
        if (openReviews > 0) return PlacementState.InReview;
        return PlacementState.Ready;
    }

    private static string NoteFor(PlacementState state) => state switch
    {
        PlacementState.AlreadyLearned =>
            "Bu konu zaten öğrenildi; ölçme gerekmedi.",
        PlacementState.InReview =>
            "Bu konuda çözülmemiş tekrar kaydı var; önce tekrar listesini tamamlayın.",
        PlacementState.NoQuestion =>
            "Bu konuda kayıtlı soru yok; otomatik olarak öğrenildi işaretlenemez.",
        _ => "Sırayla cevaplayın; doğru cevap konuyu öğrenildi sayar."
    };

    private async Task<QuizQuestionItem?> LoadFirstQuestionAsync(string topicKey)
    {
        var rows = await _entities.QueryAsync(
            """
            SELECT q.id, q.prompt, q.option_a, q.option_b, q.option_c, q.option_d,
                   q.explanation, q.correct_option,
                   d.difficulty, d.option_a_explanation, d.option_b_explanation,
                   d.option_c_explanation, d.option_d_explanation
            FROM lesson_quiz_map m
            JOIN questions q ON q.id = m.question_id
            LEFT JOIN question_details d ON d.question_id = q.id
            WHERE m.topic_key = $key
            ORDER BY m.sort_order, m.question_id
            LIMIT 1;
            """,
            ("$key", topicKey));
        if (rows.Count == 0)
        {
            return null;
        }

        var row = rows[0];
        return new QuizQuestionItem(
            Convert.ToInt64(row.Number("id")),
            row.Text("prompt") ?? "",
            row.Text("option_a") ?? "",
            row.Text("option_b") ?? "",
            row.Text("option_c") ?? "",
            row.Text("option_d") ?? "",
            row.Text("explanation") ?? "",
            row.Text("correct_option") ?? "",
            row.Text("difficulty"),
            row.Text("option_a_explanation"),
            row.Text("option_b_explanation"),
            row.Text("option_c_explanation"),
            row.Text("option_d_explanation"));
    }
}
