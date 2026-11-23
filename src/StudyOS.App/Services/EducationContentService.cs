using System.Diagnostics;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>Dış kaynakları yalnızca http/https şemalarıyla açar; dosya veya komut çalıştırmaz.</summary>
public static class EducationLinkOpener
{
    public static bool IsAllowedUrl(string? url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);

    public static bool Open(string? url)
    {
        if (!IsAllowedUrl(url))
        {
            return false;
        }

        try
        {
            Process.Start(new ProcessStartInfo(url!) { UseShellExecute = true });
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

/// <summary>
/// Konu merkezli öğrenme akışı: içerik okuma, kaynak filtreleri, favoriler,
/// ilerleme, mini test, kişisel not ve tekrar geçmişi. Tüm SQL parametrelidir.
/// </summary>
public sealed class EducationContentService(EntityRepository repository)
{
    public static readonly string[] SubjectOptions = ["Tümü", "Genel", "Matematik", "İngilizce", "Yazılım"];
    public static readonly string[] ExamTypeOptions = ["Tümü", "TYT", "AYT", "Dil", "Yazılım", "Genel"];
    public static readonly string[] LanguageOptions = ["Tümü", "tr", "en"];
    public static readonly string[] CefrOptions = ["Tümü", "A1", "A2", "B1", "B2", "C1", "C2"];
    public static readonly string[] ResourceTypeOptions =
        ["Tümü", "Video", "PDF", "Lesson", "Exercise", "Quiz", "Book", "Interactive", "Documentation", "SoftwareTool", "Exam"];
    public static readonly string[] AccessOptions = ["Tümü", "Free", "FreeWithAccount", "Freemium", "Paid", "Unknown"];

    private const string ResourceSelect = """
        SELECT r.*,
               CASE WHEN f.resource_id IS NULL THEN 0 ELSE 1 END AS is_favorite,
               COALESCE(p.open_count, 0) AS open_count
        FROM resource_catalog r
        LEFT JOIN resource_favorites f ON f.resource_id = r.id
        LEFT JOIN resource_progress p ON p.resource_id = r.id
        """;

    public async Task<IReadOnlyList<ContentTrackItem>> GetTracksAsync()
    {
        var rows = await repository.QueryAsync(
            """
            SELECT t.*,
                   (SELECT COUNT(*) FROM content_topics c WHERE c.track_key = t.stable_key) AS topic_count,
                   (SELECT COUNT(*) FROM topic_progress p
                      JOIN content_topics c ON c.stable_key = p.topic_key
                     WHERE c.track_key = t.stable_key AND p.status = 'learned') AS learned_count
            FROM content_tracks t
            ORDER BY t.sort_order, t.id;
            """);
        return rows.Select(r => new ContentTrackItem(
            r.Text("stable_key") ?? "",
            r.Text("title") ?? "",
            r.Text("description") ?? "",
            r.Text("exam_type") ?? "",
            r.Text("language") ?? "tr",
            r.Text("cefr_level") ?? "",
            Convert.ToInt32(r.Number("topic_count")),
            Convert.ToInt32(r.Number("learned_count")))).ToList();
    }

    public async Task<IReadOnlyList<TopicListItem>> GetTopicsAsync(string trackKey)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT c.stable_key, c.track_key, c.title, c.summary, c.content_status,
                   c.estimated_minutes, COALESCE(p.status, 'not_started') AS progress_status
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.track_key = $track
            ORDER BY c.sort_order, c.id;
            """,
            ("$track", trackKey));
        return rows.Select(r => new TopicListItem(
            r.Text("stable_key") ?? "",
            r.Text("track_key") ?? "",
            r.Text("title") ?? "",
            r.Text("summary") ?? "",
            r.Text("progress_status") ?? "not_started",
            r.Text("content_status") ?? "ready",
            Convert.ToInt32(r.Number("estimated_minutes")))).ToList();
    }

    public async Task<TopicDetail?> GetTopicAsync(string topicKey)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT c.*, COALESCE(p.status, 'not_started') AS progress_status,
                   COALESCE(p.resource_opened, 0) AS resource_opened,
                   COALESCE(p.video_watched, 0) AS video_watched,
                   COALESCE(p.quiz_solved, 0) AS quiz_solved,
                   COALESCE(p.exercise_solved, 0) AS exercise_solved,
                   p.learned_at, COALESCE(n.content, '') AS note_content
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            LEFT JOIN content_topic_notes n ON n.topic_key = c.stable_key
            WHERE c.stable_key = $key;
            """,
            ("$key", topicKey));
        if (rows.Count == 0)
        {
            return null;
        }

        var row = rows[0];
        var questions = await repository.QueryAsync(
            """
            SELECT q.* FROM questions q
            JOIN lesson_quiz_map m ON m.question_id = q.id
            WHERE m.topic_key = $key
            ORDER BY m.sort_order, q.id;
            """,
            ("$key", topicKey));
        var exercises = await repository.QueryAsync(
            "SELECT * FROM lesson_exercises WHERE topic_key = $key ORDER BY sort_order, id;",
            ("$key", topicKey));
        var resources = await repository.QueryAsync(
            ResourceSelect + "\n" + """
                JOIN resource_topic_links l ON l.resource_id = r.id
                WHERE l.topic_key = $key
                ORDER BY l.sort_order, r.sort_order;
                """,
            ("$key", topicKey));

        return new TopicDetail(
            topicKey,
            row.Text("track_key") ?? "",
            row.Text("title") ?? "",
            row.Text("summary") ?? "",
            row.Text("objectives") ?? "",
            row.Text("prerequisites") ?? "",
            row.Text("explanation") ?? "",
            row.Text("examples") ?? "",
            row.Text("rules") ?? "",
            row.Text("common_mistakes") ?? "",
            row.Text("exercise") ?? "",
            row.Text("content_status") ?? "ready",
            Convert.ToInt32(row.Number("estimated_minutes")),
            questions.Select(MapQuestion).ToList(),
            exercises.Select(MapExercise).ToList(),
            resources.Select(MapResource).ToList(),
            new TopicProgressInfo(
                row.Text("progress_status") ?? "not_started",
                row.Number("resource_opened") != 0,
                row.Number("video_watched") != 0,
                row.Number("quiz_solved") != 0,
                row.Number("exercise_solved") != 0,
                row.Text("learned_at")),
            row.Text("note_content") ?? "");
    }

    public async Task<IReadOnlyList<string>> GetResourceTopicsAsync()
    {
        var rows = await repository.QueryAsync(
            "SELECT DISTINCT topic FROM resource_catalog WHERE topic <> '' ORDER BY topic;");
        return ["Tümü", .. rows.Select(r => r.Text("topic") ?? "")];
    }

    public async Task<IReadOnlyList<ResourceItem>> GetResourcesAsync(ResourceFilter filter)
    {
        var conditions = new List<string>();
        var parameters = new List<(string Name, object? Value)>();
        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            conditions.Add("(r.title LIKE $search OR r.description LIKE $search OR r.provider LIKE $search)");
            parameters.Add(("$search", $"%{filter.Search.Trim()}%"));
        }

        AddExact(conditions, parameters, "r.subject", filter.Subject);
        AddExact(conditions, parameters, "r.topic", filter.Topic);
        AddExact(conditions, parameters, "r.exam_type", filter.ExamType);
        AddExact(conditions, parameters, "r.language", filter.Language);
        if (!string.IsNullOrEmpty(filter.CefrLevel) && filter.CefrLevel != "Tümü")
        {
            conditions.Add("(r.cefr_level = $cefr OR r.cefr_level LIKE $cefrRange)");
            parameters.Add(("$cefr", filter.CefrLevel));
            parameters.Add(("$cefrRange", $"%{filter.CefrLevel}%"));
        }

        AddExact(conditions, parameters, "r.resource_type", filter.ResourceType);
        AddExact(conditions, parameters, "r.access_type", filter.AccessType);
        if (filter.FavoritesOnly)
        {
            conditions.Add("f.resource_id IS NOT NULL");
        }

        var where = conditions.Count == 0 ? "" : "WHERE " + string.Join(" AND ", conditions);
        var sql = ResourceSelect + $"\n{where}\nORDER BY r.sort_order, r.id;";
        var rows = await repository.QueryAsync(sql, parameters.ToArray());
        return rows.Select(MapResource).ToList();
    }

    public async Task ToggleFavoriteAsync(long resourceId)
    {
        var exists = await repository.QueryAsync(
            "SELECT resource_id FROM resource_favorites WHERE resource_id = $id;", ("$id", resourceId));
        if (exists.Count > 0)
        {
            await repository.ExecuteAsync(
                "DELETE FROM resource_favorites WHERE resource_id = $id;", ("$id", resourceId));
            return;
        }

        await repository.ExecuteAsync(
            "INSERT OR IGNORE INTO resource_favorites (resource_id) VALUES ($id);", ("$id", resourceId));
    }

    /// <summary>Yalnızca kaynağın açıldığını kaydeder; izleme ayrıca işaretlenmelidir.</summary>
    public async Task MarkResourceOpenedAsync(long resourceId, string? topicKey = null)
    {
        await repository.ExecuteAsync(
            """
            INSERT INTO resource_progress (resource_id, open_count, last_opened_at)
            VALUES ($id, 1, CURRENT_TIMESTAMP)
            ON CONFLICT(resource_id) DO UPDATE SET
                open_count = resource_progress.open_count + 1,
                last_opened_at = CURRENT_TIMESTAMP;
            """,
            ("$id", resourceId));

        if (!string.IsNullOrEmpty(topicKey))
        {
            await EnsureProgressAsync(topicKey);
            await repository.ExecuteAsync(
                """
                UPDATE topic_progress SET resource_opened = 1,
                    updated_at = CURRENT_TIMESTAMP
                WHERE topic_key = $key;
                """,
                ("$key", topicKey));
        }
    }

    /// <summary>Bağlantıyı açmak izleme sayılmaz; kullanıcı açıkça onaylar.</summary>
    public async Task MarkVideoWatchedAsync(string topicKey)
    {
        await EnsureProgressAsync(topicKey);
        await repository.ExecuteAsync(
            """
            UPDATE topic_progress SET video_watched = 1,
                status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END,
                updated_at = CURRENT_TIMESTAMP
            WHERE topic_key = $key;
            """,
            ("$key", topicKey));
    }

    public async Task SetTopicStatusAsync(string topicKey, string status)
    {
        var allowed = new[] { "not_started", "in_progress", "needs_review", "learned" };
        if (!allowed.Contains(status))
        {
            throw new ArgumentException("Geçersiz ilerleme durumu.", nameof(status));
        }

        await EnsureProgressAsync(topicKey);
        await repository.ExecuteAsync(
            """
            UPDATE topic_progress SET status = $status,
                learned_at = CASE WHEN $status = 'learned' THEN CURRENT_TIMESTAMP ELSE learned_at END,
                updated_at = CURRENT_TIMESTAMP
            WHERE topic_key = $key;
            """,
            ("$key", topicKey), ("$status", status));

        if (status is "needs_review" or "learned")
        {
            await repository.InsertAsync("review_history", new Dictionary<string, object?>
            {
                ["topic_key"] = topicKey,
                ["action"] = status,
                ["note"] = status == "needs_review" ? "Tekrar işaretlendi" : "Öğrenildi olarak işaretlendi"
            });
        }
    }

    public async Task SaveNoteAsync(string topicKey, string content)
    {
        await repository.ExecuteAsync(
            """
            INSERT INTO content_topic_notes (topic_key, content, updated_at)
            VALUES ($key, $content, CURRENT_TIMESTAMP)
            ON CONFLICT(topic_key) DO UPDATE SET
                content = excluded.content, updated_at = CURRENT_TIMESTAMP;
            """,
            ("$key", topicKey), ("$content", content));
        await TouchProgressAsync(topicKey);
    }

    public async Task<QuizResult> AnswerQuizAsync(long questionId, string chosenOption)
    {
        var normalized = chosenOption.Trim().ToUpperInvariant();
        if (normalized is not ("A" or "B" or "C" or "D"))
        {
            throw new ArgumentException("Geçerli bir seçenek seçin.", nameof(chosenOption));
        }

        var rows = await repository.QueryAsync(
            "SELECT prompt, correct_option, explanation FROM questions WHERE id = $id;",
            ("$id", questionId));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Soru bulunamadı.");
        }

        var correct = rows[0].Text("correct_option") ?? "";
        var isCorrect = correct == normalized;
        await repository.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId,
            ["chosen_option"] = normalized,
            ["is_correct"] = isCorrect ? 1 : 0
        });

        var links = await repository.QueryAsync(
            "SELECT topic_key FROM lesson_quiz_map WHERE question_id = $id;", ("$id", questionId));
        if (links.Count > 0)
        {
            var topicKey = links[0].Text("topic_key") ?? "";
            await EnsureProgressAsync(topicKey);
            await repository.ExecuteAsync(
                """
                UPDATE topic_progress SET
                    quiz_solved = CASE WHEN $correct = 1 THEN 1 ELSE quiz_solved END,
                    status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END,
                    updated_at = CURRENT_TIMESTAMP
                WHERE topic_key = $key;
                """,
                ("$key", topicKey), ("$correct", isCorrect ? 1 : 0));
            if (!isCorrect)
            {
                await repository.InsertAsync("review_history", new Dictionary<string, object?>
                {
                    ["topic_key"] = topicKey,
                    ["action"] = "quiz_wrong",
                    ["note"] = rows[0].Text("prompt")
                });
            }
        }

        return new QuizResult(isCorrect, correct, rows[0].Text("explanation") ?? "");
    }

    public async Task MarkExerciseSolvedAsync(string topicKey)
    {
        await EnsureProgressAsync(topicKey);
        await repository.ExecuteAsync(
            """
            UPDATE topic_progress SET exercise_solved = 1,
                status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END,
                updated_at = CURRENT_TIMESTAMP
            WHERE topic_key = $key;
            """,
            ("$key", topicKey));
    }

    public async Task<IReadOnlyList<ReviewHistoryItem>> GetReviewHistoryAsync(int take = 30)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT h.topic_key, c.title, h.action, h.note, h.created_at,
                   COALESCE(p.status, 'not_started') AS status
            FROM review_history h
            JOIN content_topics c ON c.stable_key = h.topic_key
            LEFT JOIN topic_progress p ON p.topic_key = h.topic_key
            ORDER BY h.id DESC
            LIMIT $take;
            """,
            ("$take", take));
        return rows.Select(r => new ReviewHistoryItem(
            r.Text("topic_key") ?? "",
            r.Text("title") ?? "",
            r.Text("action") ?? "",
            r.Text("note"),
            r.Text("created_at") ?? "",
            (r.Text("status") ?? "not_started") switch
            {
                "in_progress" => "Çalışılıyor",
                "needs_review" => "Tekrar gerekiyor",
                "learned" => "Öğrenildi",
                _ => "Başlanmadı"
            })).ToList();
    }

    private async Task EnsureProgressAsync(string topicKey)
    {
        await repository.ExecuteAsync(
            "INSERT OR IGNORE INTO topic_progress (topic_key) VALUES ($key);",
            ("$key", topicKey));
    }

    private async Task TouchProgressAsync(string topicKey)
    {
        await EnsureProgressAsync(topicKey);
        await repository.ExecuteAsync(
            """
            UPDATE topic_progress SET
                status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END,
                updated_at = CURRENT_TIMESTAMP
            WHERE topic_key = $key;
            """,
            ("$key", topicKey));
    }

    private static void AddExact(
        List<string> conditions, List<(string Name, object? Value)> parameters, string column, string value)
    {
        if (string.IsNullOrEmpty(value) || value == "Tümü")
        {
            return;
        }

        conditions.Add($"{column} = ${column.Replace('.', '_')}");
        parameters.Add(($"${column.Replace('.', '_')}", value));
    }

    private static QuizQuestionItem MapQuestion(EntityRow row) => new(
        row.Id, row.Text("prompt") ?? "",
        row.Text("option_a") ?? "", row.Text("option_b") ?? "",
        row.Text("option_c") ?? "", row.Text("option_d") ?? "",
        row.Text("explanation") ?? "");

    private static LessonExerciseItem MapExercise(EntityRow row) => new(
        row.Id, row.Text("prompt") ?? "", row.Text("hint"),
        row.Text("answer") ?? "", row.Text("solution"));

    private static ResourceItem MapResource(EntityRow row) => new(
        row.Id,
        row.Text("stable_key") ?? "",
        row.Text("title") ?? "",
        row.Text("description") ?? "",
        row.Text("provider") ?? "",
        row.Text("url") ?? "",
        row.Text("subject") ?? "",
        row.Text("topic") ?? "",
        row.Text("exam_type") ?? "",
        row.Text("language") ?? "tr",
        row.Text("cefr_level") ?? "",
        row.Text("resource_type") ?? "",
        row.Text("access_type") ?? "Unknown",
        row.Number("requires_login") != 0,
        row.Text("license_type") ?? "",
        row.Text("attribution") ?? "",
        row.Text("content_mode") ?? "",
        row.Number("is_official") != 0,
        row.Text("last_verified_at"),
        row.Text("verification_status") ?? "Doğrulanmadı",
        row.Text("notes") ?? "",
        row.Number("is_favorite") != 0,
        Convert.ToInt32(row.Number("open_count")));
}
