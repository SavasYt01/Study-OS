using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Karma test seçeneği: rotalar (isteğe bağlı filtre) ve soru sayıları.</summary>
public sealed record BankTrackOption(string Key, string Title, int QuestionCount);

/// <summary>Karma test sorusu: gerçek <c>questions</c> satırı + konu/rota bağlamı.</summary>
public sealed record BankQuestion(
    long Id,
    string Prompt,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string CorrectOption,
    string? Explanation,
    string TopicKey,
    string TopicTitle,
    string TrackKey,
    string TrackTitle,
    string? Difficulty = null,
    string? OptionAExplanation = null,
    string? OptionBExplanation = null,
    string? OptionCExplanation = null,
    string? OptionDExplanation = null)
{
    public string DifficultyLabel => StudyOS.App.Models.WrongQuestionMetadata.DifficultyLabel(Difficulty);

    public string GetOptionText(string letter) => letter switch
    {
        "A" => OptionA,
        "B" => OptionB,
        "C" => OptionC,
        "D" => OptionD,
        _ => ""
    };

    public string? GetOptionExplanation(string letter) => letter switch
    {
        "A" => OptionAExplanation,
        "B" => OptionBExplanation,
        "C" => OptionCExplanation,
        "D" => OptionDExplanation,
        _ => null
    };
}

/// <summary>
/// Faz 26: soru bankası — konu kataloğundaki gerçek sorulardan rastgele,
/// tekrarsız test seti seçer. Yalnız <c>lesson_quiz_map</c> ile rotaya bağlı
/// sorular alınır; sahte soru üretilmez. İstersen yalnız henüz doğru
/// çözülmemiş sorular seçilebilir.
/// </summary>
public sealed class QuestionBankService
{
    public const int MinCount = 1;
    public const int MaxCount = 50;

    private readonly EntityRepository _repository;

    public QuestionBankService(EntityRepository repository) =>
        _repository = repository;

    /// <summary>Sorusu olan rotalar ve soru sayıları (ekran filtresi için).</summary>
    public async Task<IReadOnlyList<BankTrackOption>> GetTrackOptionsAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT tr.stable_key AS track_key, tr.title AS title,
                   COUNT(*) AS question_count
            FROM content_tracks tr
            JOIN content_topics t ON t.track_key = tr.stable_key
            JOIN lesson_quiz_map m ON m.topic_key = t.stable_key
            JOIN questions q ON q.id = m.question_id
            GROUP BY tr.stable_key, tr.title, tr.sort_order
            ORDER BY tr.sort_order, tr.title;
            """);

        cancellationToken.ThrowIfCancellationRequested();
        var options = new List<BankTrackOption>(rows.Count);
        foreach (var row in rows)
        {
            var key = row.Text("track_key") ?? "";
            if (key.Length == 0) continue;
            options.Add(new BankTrackOption(
                key,
                row.Text("title") ?? key,
                (int)row.Number("question_count")));
        }
        return options;
    }

    /// <summary>
    /// Rastgele test seti: <paramref name="count"/> soru (1..50), tekrarsız,
    /// isteğe bağlı rota filtresi ve "yalnız çözülmemiş" filtresi ile.
    /// </summary>
    public async Task<IReadOnlyList<BankQuestion>> GetRandomQuestionsAsync(
        int count,
        string? trackKey = null,
        bool onlyUnanswered = false,
        CancellationToken cancellationToken = default)
    {
        var limit = Math.Clamp(count, MinCount, MaxCount);

        var sql = new System.Text.StringBuilder(
            """
            SELECT q.id, q.prompt, q.option_a, q.option_b, q.option_c, q.option_d,
                   q.correct_option, q.explanation,
                   d.difficulty, d.option_a_explanation, d.option_b_explanation,
                   d.option_c_explanation, d.option_d_explanation,
                   t.stable_key AS topic_key, t.title AS topic_title,
                   tr.stable_key AS track_key, tr.title AS track_title
            FROM questions q
            JOIN lesson_quiz_map m ON m.question_id = q.id
            JOIN content_topics t ON t.stable_key = m.topic_key
            JOIN content_tracks tr ON tr.stable_key = t.track_key
            LEFT JOIN question_details d ON d.question_id = q.id
            WHERE 1 = 1
            """);

        var parameters = new List<(string Name, object? Value)>();
        if (!string.IsNullOrWhiteSpace(trackKey))
        {
            sql.Append(" AND tr.stable_key = $track");
            parameters.Add(("$track", trackKey.Trim()));
        }
        if (onlyUnanswered)
        {
            // Henüz hiç doğru çözülmemiş sorular; yanlış denemeler eleyici değil.
            sql.Append(
                " AND NOT EXISTS (SELECT 1 FROM question_attempts a" +
                " WHERE a.question_id = q.id AND a.is_correct = 1)");
        }
        sql.Append(" ORDER BY RANDOM() LIMIT $limit;");
        parameters.Add(("$limit", limit));

        var rows = await _repository.QueryAsync(sql.ToString(), [.. parameters]);
        cancellationToken.ThrowIfCancellationRequested();

        var questions = new List<BankQuestion>(rows.Count);
        foreach (var row in rows)
        {
            var prompt = (row.Text("prompt") ?? "").Trim();
            if (prompt.Length == 0) continue;
            questions.Add(new BankQuestion(
                row.Id,
                prompt,
                row.Text("option_a") ?? "",
                row.Text("option_b") ?? "",
                row.Text("option_c") ?? "",
                row.Text("option_d") ?? "",
                row.Text("correct_option") ?? "A",
                row.Text("explanation"),
                row.Text("topic_key") ?? "",
                row.Text("topic_title") ?? "",
                row.Text("track_key") ?? "",
                row.Text("track_title") ?? "",
                row.Text("difficulty"),
                row.Text("option_a_explanation"),
                row.Text("option_b_explanation"),
                row.Text("option_c_explanation"),
                row.Text("option_d_explanation")));
        }
        return questions;
    }
}
