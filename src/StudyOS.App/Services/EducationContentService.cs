using System.Diagnostics;
using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services.Learning;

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

/// <summary>Bekleyen tekrarların kaynak bazında dökümü (kapalı kayıtlar hariç).</summary>
public sealed record PendingReviewCounts(
    int SrsOpen,
    int LegacyWrongBookOpen,
    int LegacyFlashcardsOpen)
{
    public int Total => SrsOpen + LegacyWrongBookOpen + LegacyFlashcardsOpen;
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
               COALESCE(p.open_count, 0) AS open_count,
               COALESCE(w.is_watched, 0) AS is_watched
        FROM resource_catalog r
        LEFT JOIN resource_favorites f ON f.resource_id = r.id
        LEFT JOIN resource_progress p ON p.resource_id = r.id
        LEFT JOIN resource_watch_progress w ON w.resource_id = r.id
        """;

    /// <summary>
    /// Yanlış defteri çözüm notu için tek birleştirme kuralı: kullanıcı notu boşsa
    /// üretilen metin yazılır; doluysa korunur ve eksik yönlendirme bir kez eklenir.
    /// </summary>
    private const string SolutionNoteCaseSql = """
        CASE
            WHEN COALESCE(solution_note, '') = '' THEN $generated
            WHEN instr(solution_note, $guidance) > 0 THEN solution_note
            ELSE solution_note || char(10) || $guidance
        END
        """;

    /// <summary>İçerik akışı hatalarını uygulama hata kaydına yazar.</summary>
    public Task LogErrorAsync(Exception exception, string source) =>
        repository.LogErrorAsync($"{source}: {exception.Message}", source);

    public async Task<IReadOnlyList<ContentTrackItem>> GetTracksAsync()
    {
        var rows = await repository.QueryAsync(
            """
            SELECT t.*,
                   (SELECT COUNT(*) FROM content_topics c WHERE c.track_key = t.stable_key) AS topic_count,
                   (SELECT COUNT(*) FROM topic_progress p
                      JOIN content_topics c ON c.stable_key = p.topic_key
                     WHERE c.track_key = t.stable_key AND p.status = 'learned') AS learned_count,
                   (SELECT COUNT(*) FROM topic_progress p
                      JOIN content_topics c ON c.stable_key = p.topic_key
                     WHERE c.track_key = t.stable_key) AS started_count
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
            Convert.ToInt32(r.Number("learned_count")),
            Convert.ToInt32(r.Number("started_count")))).ToList();
    }

    public async Task<IReadOnlyList<TopicListItem>> GetTopicsAsync(string trackKey)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT c.stable_key, c.track_key, c.title, c.summary, c.content_status,
                   c.estimated_minutes, COALESCE(p.status, 'not_started') AS progress_status,
                   COALESCE(p.resource_opened, 0) AS resource_opened,
                   COALESCE(p.video_watched, 0) AS video_watched,
                   COALESCE(p.quiz_solved, 0) AS quiz_solved,
                   (SELECT COUNT(*) FROM lesson_quiz_map m
                     WHERE m.topic_key = c.stable_key) AS question_total,
                   (SELECT COUNT(*) FROM question_attempts a
                      JOIN lesson_quiz_map m ON m.question_id = a.question_id
                     WHERE m.topic_key = c.stable_key) AS attempt_total,
                   (SELECT COUNT(*) FROM question_attempts a
                      JOIN lesson_quiz_map m ON m.question_id = a.question_id
                     WHERE m.topic_key = c.stable_key AND a.is_correct = 1) AS attempt_correct,
                   (SELECT COUNT(*) FROM lesson_exercises e
                     WHERE e.topic_key = c.stable_key) AS exercise_total,
                   (SELECT COUNT(*) FROM lesson_exercise_progress ep
                      JOIN lesson_exercise_keys k ON k.exercise_key = ep.exercise_key
                     WHERE k.topic_key = c.stable_key AND ep.is_solved = 1) AS exercise_solved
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
            Convert.ToInt32(r.Number("estimated_minutes")),
            Convert.ToInt32(r.Number("attempt_correct")),
            Convert.ToInt32(r.Number("attempt_total")),
            Convert.ToInt32(r.Number("question_total")),
            Convert.ToInt32(r.Number("exercise_solved")),
            Convert.ToInt32(r.Number("exercise_total")),
            r.Number("resource_opened") != 0,
            r.Number("video_watched") != 0,
            r.Number("quiz_solved") != 0)).ToList();
    }

    /// <summary>
    /// Kullanıcının topic_content_links üzerinden kurduğu kişisel konu bağlantılarını
    /// salt okunur getirir. İsim benzerliğine göre otomatik eşleştirme yapılmaz.
    /// </summary>
    public async Task<IReadOnlyList<LinkedPersonalTopic>> GetLinkedPersonalTopicsAsync(string contentTopicKey)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT t.id, t.name, t.status, t.mastery_percent
            FROM topic_content_links l
            JOIN topics t ON t.id = l.topic_id
            WHERE l.content_topic_key = $key
            ORDER BY l.sort_order, t.name;
            """,
            ("$key", contentTopicKey));
        return rows.Select(r => new LinkedPersonalTopic(
            Convert.ToInt64(r.Number("id")),
            r.Text("name") ?? "",
            r.Text("status") ?? "not_started",
            (double)r.Number("mastery_percent"))).ToList();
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
            SELECT q.*, d.difficulty, d.option_a_explanation, d.option_b_explanation,
                   d.option_c_explanation, d.option_d_explanation
            FROM questions q
            JOIN lesson_quiz_map m ON m.question_id = q.id
            LEFT JOIN question_details d ON d.question_id = q.id
            WHERE m.topic_key = $key
            ORDER BY m.sort_order, q.id;
            """,
            ("$key", topicKey));
        var exercises = await repository.QueryAsync(
            """
            SELECT e.*, COALESCE(k.exercise_key, '') AS exercise_key,
                   COALESCE(ep.is_solved, 0) AS is_solved
            FROM lesson_exercises e
            LEFT JOIN lesson_exercise_keys k ON k.exercise_id = e.id
            LEFT JOIN lesson_exercise_progress ep ON ep.exercise_key = k.exercise_key
            WHERE e.topic_key = $key
            ORDER BY k.sort_order, e.sort_order, e.id;
            """,
            ("$key", topicKey));
        var resources = await repository.QueryAsync(
            ResourceSelect + "\n" + """
                JOIN resource_topic_links l ON l.resource_id = r.id
                WHERE l.topic_key = $key
                ORDER BY l.sort_order, r.sort_order;
                """,
            ("$key", topicKey));
        var counts = await repository.QueryAsync(
            """
            SELECT
                (SELECT COUNT(*) FROM lesson_exercises e WHERE e.topic_key = $key) AS exercise_total,
                (SELECT COUNT(*) FROM lesson_exercise_progress ep
                   JOIN lesson_exercise_keys k ON k.exercise_key = ep.exercise_key
                  WHERE k.topic_key = $key AND ep.is_solved = 1) AS exercise_solved,
                (SELECT COUNT(*) FROM resource_topic_links l
                   JOIN resource_catalog r ON r.id = l.resource_id
                  WHERE l.topic_key = $key AND r.resource_type = 'Video') AS video_total,
                (SELECT COUNT(*) FROM resource_topic_links l
                   JOIN resource_catalog r ON r.id = l.resource_id
                   JOIN resource_watch_progress w ON w.resource_id = r.id
                  WHERE l.topic_key = $key AND r.resource_type = 'Video' AND w.is_watched = 1) AS video_watched,
                (SELECT COUNT(*) FROM lesson_quiz_map m
                  WHERE m.topic_key = $key) AS question_total,
                (SELECT COUNT(*) FROM question_attempts a
                   JOIN lesson_quiz_map m ON m.question_id = a.question_id
                  WHERE m.topic_key = $key) AS attempt_total,
                (SELECT COUNT(*) FROM question_attempts a
                   JOIN lesson_quiz_map m ON m.question_id = a.question_id
                  WHERE m.topic_key = $key AND a.is_correct = 1) AS attempt_correct,
                (SELECT MIN(i.due_at) FROM learning_review_items i
                  WHERE i.topic_key = $key) AS next_review_at;
            """,
            ("$key", topicKey));
        var countRow = counts[0];
        var stepRows = await repository.QueryAsync(
            """
            SELECT id, topic_key, step_key, title, content_text, sort_order
            FROM topic_step_contents
            WHERE topic_key = $key
            ORDER BY sort_order, id;
            """,
            ("$key", topicKey));
        var stepContents = stepRows.Select(step => new TopicStepContent(
            Convert.ToInt64(step.Number("id")),
            step.Text("topic_key") ?? "",
            step.Text("step_key") ?? "",
            step.Text("title") ?? "",
            step.Text("content_text") ?? "",
            Convert.ToInt32(step.Number("sort_order")))).ToList();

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
                countRow.Number("video_watched") > 0,
                row.Number("quiz_solved") != 0,
                countRow.Number("exercise_solved") > 0,
                row.Text("learned_at"),
                Convert.ToInt32(countRow.Number("exercise_solved")),
                Convert.ToInt32(countRow.Number("exercise_total")),
                Convert.ToInt32(countRow.Number("video_watched")),
                Convert.ToInt32(countRow.Number("video_total")),
                Convert.ToInt32(countRow.Number("attempt_correct")),
                Convert.ToInt32(countRow.Number("attempt_total")),
                Convert.ToInt32(countRow.Number("question_total")),
                countRow.Text("next_review_at")),
            row.Text("note_content") ?? "") { StepContents = stepContents };
    }

    public async Task<IReadOnlyList<string>> GetResourceTopicsAsync()
    {
        var rows = await repository.QueryAsync(
            "SELECT DISTINCT topic FROM resource_catalog WHERE topic <> '' ORDER BY topic;");
        return ["Tümü", .. rows.Select(r => r.Text("topic") ?? "")];
    }

    public async Task<ResourceItem?> GetResourceByIdAsync(long resourceId)
    {
        var rows = await repository.QueryAsync(
            ResourceSelect + "\nWHERE r.id = $id;", ("$id", resourceId));
        return rows.Count == 0 ? null : MapResource(rows[0]);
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
        await repository.ExecuteInTransactionAsync(async db =>
        {
        await db.ExecuteAsync(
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
            await EnsureProgressAsync(db, topicKey);
            await db.ExecuteAsync(
                """
                UPDATE topic_progress SET resource_opened = 1,
                    updated_at = CURRENT_TIMESTAMP
                WHERE topic_key = $key;
                """,
                ("$key", topicKey));
        }
        });
    }

    public async Task SetTopicStatusAsync(string topicKey, string status)
    {
        var allowed = new[] { "not_started", "in_progress", "needs_review", "learned" };
        if (!allowed.Contains(status))
        {
            throw new ArgumentException("Geçersiz ilerleme durumu.", nameof(status));
        }

        if (status == "learned")
        {
            var open = await repository.QueryAsync(
                "SELECT COUNT(*) AS n FROM learning_review_items WHERE topic_key = $key AND is_mastered = 0;",
                ("$key", topicKey));
            var openWrongBook = await repository.QueryAsync(
                """
                SELECT COUNT(DISTINCT e.id) AS n
                FROM question_errors e
                WHERE COALESCE(e.is_mastered, 0) = 0
                  AND (
                    EXISTS (
                        SELECT 1 FROM question_error_review_links l
                        JOIN lesson_quiz_map m ON m.question_id = l.question_id
                        WHERE l.question_error_id = e.id AND m.topic_key = $key
                    )
                    OR EXISTS (
                        SELECT 1 FROM question_error_review_links l
                        JOIN learning_review_items i ON i.item_key = l.review_item_key
                        WHERE l.question_error_id = e.id AND i.topic_key = $key
                    )
                  );
                """,
                ("$key", topicKey));
            if (Convert.ToInt32(open[0].Number("n")) > 0 ||
                Convert.ToInt32(openWrongBook[0].Number("n")) > 0)
            {
                throw new InvalidOperationException(
                    "Bu konuda çözülmemiş yanlışlar var. Önce tekrar listesindeki soruları doğru çözerek kayıtları tamamlayın.");
            }
        }

        await repository.ExecuteInTransactionAsync(async db =>
        {
            await EnsureProgressAsync(db, topicKey);
            await db.ExecuteAsync(
                """
                UPDATE topic_progress SET status = $status,
                    learned_at = CASE WHEN $status = 'learned' THEN CURRENT_TIMESTAMP ELSE learned_at END,
                    updated_at = CURRENT_TIMESTAMP
                WHERE topic_key = $key;
                """,
                ("$key", topicKey), ("$status", status));
            if (status is "needs_review" or "learned")
            {
                await db.InsertAsync("review_history", new Dictionary<string, object?>
                {
                    ["topic_key"] = topicKey,
                    ["action"] = status,
                    ["note"] = status == "needs_review" ? "Tekrar işaretlendi" : "Öğrenildi olarak işaretlendi"
                });
            }
        });
    }

    public async Task SaveNoteAsync(string topicKey, string content)
    {
        await repository.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                """
                INSERT INTO content_topic_notes (topic_key, content, updated_at)
                VALUES ($key, $content, CURRENT_TIMESTAMP)
                ON CONFLICT(topic_key) DO UPDATE SET
                    content = excluded.content, updated_at = CURRENT_TIMESTAMP;
                """,
                ("$key", topicKey), ("$content", content));
            await EnsureProgressAsync(db, topicKey);
            await db.ExecuteAsync(
                "UPDATE topic_progress SET status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END, updated_at = CURRENT_TIMESTAMP WHERE topic_key = $key;",
                ("$key", topicKey));
        });
    }

    /// <summary>
    /// Onaylanan kaynak materyalini mevcut konu notuna ekler. Kullanıcı notunu
    /// veya önceki onayları ezmez; boş notta doğrudan yazar.
    /// </summary>
    public async Task AppendNoteAsync(string topicKey, string content)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) throw new ArgumentException("Konu anahtarı boş olamaz.", nameof(topicKey));
        if (string.IsNullOrWhiteSpace(content)) throw new ArgumentException("Not içeriği boş olamaz.", nameof(content));

        await repository.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                """
                INSERT INTO content_topic_notes (topic_key, content, updated_at)
                VALUES ($key, $content, CURRENT_TIMESTAMP)
                ON CONFLICT(topic_key) DO UPDATE SET
                    content = CASE
                        WHEN content_topic_notes.content = '' THEN excluded.content
                        ELSE content_topic_notes.content || char(10) || char(10) || excluded.content
                    END,
                    updated_at = CURRENT_TIMESTAMP;
                """,
                ("$key", topicKey), ("$content", content));
            await EnsureProgressAsync(db, topicKey);
            await db.ExecuteAsync(
                "UPDATE topic_progress SET status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END, updated_at = CURRENT_TIMESTAMP WHERE topic_key = $key;",
                ("$key", topicKey));
        });
    }

    public async Task<QuizResult> AnswerQuizAsync(long questionId, string chosenOption, int? durationSeconds = null)
    {
        var normalized = chosenOption.Trim().ToUpperInvariant();
        if (normalized is not ("A" or "B" or "C" or "D"))
        {
            throw new ArgumentException("Geçerli bir seçenek seçin.", nameof(chosenOption));
        }

        QuizResult result = null!;
        await repository.ExecuteInTransactionAsync(
            async db => result = await AnswerQuizCoreAsync(db, questionId, normalized, durationSeconds));
        return result;
    }

    private async Task<QuizResult> AnswerQuizCoreAsync(EntityRepository db, long questionId, string normalized, int? durationSeconds = null)
    {
        var rows = await db.QueryAsync(
            """
            SELECT q.prompt, q.correct_option, q.explanation,
                   d.option_a_explanation, d.option_b_explanation,
                   d.option_c_explanation, d.option_d_explanation
            FROM questions q
            LEFT JOIN question_details d ON d.question_id = q.id
            WHERE q.id = $id;
            """,
            ("$id", questionId));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Soru bulunamadı.");
        }

        var prompt = rows[0].Text("prompt") ?? "";
        var explanation = rows[0].Text("explanation") ?? "";
        var correct = rows[0].Text("correct_option") ?? "";
        var isCorrect = correct == normalized;
        var chosenExplanation = normalized switch
        {
            "A" => rows[0].Text("option_a_explanation"),
            "B" => rows[0].Text("option_b_explanation"),
            "C" => rows[0].Text("option_c_explanation"),
            "D" => rows[0].Text("option_d_explanation"),
            _ => null
        };
        // Süre yalnızca ölçülmüşse yazılır; uydurma değer üretilmez.
        var clampedDuration = durationSeconds is > 0 and <= 7200 ? durationSeconds : null;
        await db.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId,
            ["chosen_option"] = normalized,
            ["is_correct"] = isCorrect ? 1 : 0,
            ["duration_seconds"] = clampedDuration
        });

        var links = await db.QueryAsync(
            "SELECT topic_key FROM lesson_quiz_map WHERE question_id = $id;", ("$id", questionId));
        var topicKey = links.Count > 0 ? links[0].Text("topic_key") ?? "" : "";

        // Faz 2: aynı olay birleşik çekirdeğe de yazılır. Deneme kimliği
        // benzersizdir; aynı quiz cevabı iki kez kaydedilmez.
        await new LearningActivityService(db).RecordAsync(new LearningActivityRecord(
            "quiz:" + questionId + ":" + DateTime.UtcNow.Ticks,
            "content",
            "quiz_answered",
            string.IsNullOrWhiteSpace(topicKey) ? null : topicKey,
            IsCorrect: isCorrect,
            DurationSeconds: clampedDuration ?? 0,
            Detail: prompt));
        if (!string.IsNullOrEmpty(topicKey))
        {
            await EnsureProgressAsync(db, topicKey);
            var statusSql = isCorrect
                ? """
                  UPDATE topic_progress SET
                      quiz_solved = 1,
                      status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END,
                      updated_at = CURRENT_TIMESTAMP
                  WHERE topic_key = $key;
                  """
                : """
                  UPDATE topic_progress SET
                      status = 'needs_review',
                      updated_at = CURRENT_TIMESTAMP
                  WHERE topic_key = $key;
                  """;
            await db.ExecuteAsync(statusSql, ("$key", topicKey));
        }

        var itemKey = $"quiz:{questionId}";
        var existing = await db.QueryAsync(
            "SELECT id, is_mastered, error_reason FROM learning_review_items WHERE item_key = $key;",
            ("$key", itemKey));
        var hadOpenReview = existing.Count > 0 && existing[0].Number("is_mastered") == 0;
        var savedReason = existing.Count > 0 ? existing[0].Text("error_reason") ?? "Bilinmiyor" : "Bilinmiyor";
        var reason = savedReason == "Bilinmiyor" ? "Bilinmiyor" : savedReason;

        if (!isCorrect && !string.IsNullOrEmpty(topicKey))
        {
            await UpsertReviewItemAsync(db, itemKey, "quiz_question", topicKey, questionId, prompt, reason);
            await UpsertWrongBookAsync(
                db, questionId, itemKey, prompt, reason, explanation,
                topicKey, WrongQuestionMetadata.TypeMultipleChoice, "Mini test");
            await db.InsertAsync("review_history", new Dictionary<string, object?>
            {
                ["topic_key"] = topicKey,
                ["action"] = "quiz_wrong",
                ["note"] = prompt
            });
        }
        else if (isCorrect && hadOpenReview)
        {
            // SRS aralığı, olay kaydı ve review_history tek kuraldan üretilir.
            await MasterReviewItemAsync(db, itemKey);
        }

        return new QuizResult(isCorrect, correct, explanation, !isCorrect, isCorrect && hadOpenReview, chosenExplanation);
    }

    /// <summary>Yanlış sorunun hata nedenini kaydeder; aynı kayıt yanlış defterine de işlenir.</summary>
    public async Task RecordWrongAnswerReasonAsync(long questionId, string reason)
    {
        if (!ReviewSchedulingService.ErrorReasons.Contains(reason))
        {
            throw new ArgumentException("Geçerli bir hata nedeni seçin.", nameof(reason));
        }

        await repository.ExecuteInTransactionAsync(db => RecordWrongAnswerReasonCoreAsync(db, questionId, reason));
    }

    private static async Task RecordWrongAnswerReasonCoreAsync(
        EntityRepository db, long questionId, string reason)
    {
        var itemKey = $"quiz:{questionId}";
        var rows = await db.QueryAsync(
            """
            SELECT i.topic_key, i.prompt, COALESCE(q.explanation, '') AS explanation
            FROM learning_review_items i
            LEFT JOIN questions q ON q.id = $question
            WHERE i.item_key = $key;
            """,
            ("$key", itemKey), ("$question", questionId));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Bu soru için açık bir yanlış kaydı bulunamadı.");
        }

        var topicKey = rows[0].Text("topic_key") ?? "";
        var prompt = rows[0].Text("prompt") ?? "";
        var guidance = ReviewSchedulingService.Guidance(reason);
        var generated = BuildGeneratedSolutionNote(rows[0].Text("explanation"), guidance);
        await db.ExecuteAsync(
            """
            UPDATE learning_review_items SET error_reason = $reason,
                remediation = $guidance, updated_at = CURRENT_TIMESTAMP
            WHERE item_key = $key;
            """,
            ("$key", itemKey), ("$reason", reason), ("$guidance", guidance));

        var ids = await FindQuestionErrorIdsAsync(db, questionId, itemKey, prompt);
        if (ids.Count > 0)
        {
            var (placeholders, parameters) = BuildInClause(ids);
            var all = parameters.ToList();
            all.Add(("$reason", reason));
            all.Add(("$generated", generated));
            all.Add(("$guidance", guidance));
            await db.ExecuteAsync(
                $"""
                UPDATE question_errors SET mistake_reason = $reason,
                    solution_note = {SolutionNoteCaseSql}
                WHERE id IN ({placeholders});
                """,
                all.ToArray());
        }
        await EnsureLinksAsync(db, ids, questionId, itemKey);

        await db.InsertAsync("review_history", new Dictionary<string, object?>
        {
            ["topic_key"] = topicKey,
            ["action"] = "error_reason",
            ["note"] = $"{prompt} • {reason}"
        });
    }

    /// <summary>
    /// Analiz/öğretmen ekranları için bekleyen tekrarların tek sayım API'si.
    /// Vadeli olmasa da açık kayıtlar bekliyor sayılır; kapalı kayıtlar sayılmaz.
    /// </summary>
    public async Task<int> GetPendingReviewCountAsync() => (await GetPendingReviewSourcesAsync()).Total;

    /// <summary>
    /// Açık SRS kayıtları ile SRS'ye bağlanmamış eski yanlış defteri/kart
    /// kayıtlarını kaynak bazında verir; bağlı eski satırlar çift sayılmaz.
    /// </summary>
    public async Task<PendingReviewCounts> GetPendingReviewSourcesAsync()
    {
        var rows = await repository.QueryAsync(
            """
            SELECT
                (SELECT COUNT(*) FROM learning_review_items
                  WHERE COALESCE(is_mastered, 0) = 0) AS srs_open,
                (SELECT COUNT(*) FROM question_errors e
                  WHERE COALESCE(e.is_mastered, 0) = 0
                    AND NOT EXISTS (
                        SELECT 1 FROM question_error_review_links l
                        WHERE l.question_error_id = e.id AND l.review_item_key IS NOT NULL))
                    AS legacy_wrongbook_open,
                (SELECT COUNT(*) FROM flashcards
                  WHERE COALESCE(is_mastered, 0) = 0) AS legacy_flashcards_open;
            """);
        var row = rows[0];
        return new PendingReviewCounts(
            Convert.ToInt32(row.Number("srs_open")),
            Convert.ToInt32(row.Number("legacy_wrongbook_open")),
            Convert.ToInt32(row.Number("legacy_flashcards_open")));
    }

    /// <summary>
    /// Bugün veya daha önce gelmiş tekrarlar. is_mastered=1 kayıtlar 30 günlük
    /// bakım tekrarı olarak listeye döner; açık hatalarla aynı kuyrukta durur.
    /// Eski yanlış defteri/kart kayıtları v6 yansıma tablosundan eklenir.
    /// </summary>
    public async Task<IReadOnlyList<LearningReviewItem>> GetDueReviewsAsync(int take = 30)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT i.item_key, i.item_type, i.topic_key, c.title AS topic_title,
                   i.question_id, i.prompt, i.error_reason, i.remediation,
                   i.interval_days, i.repetitions, i.due_at, i.is_mastered,
                   i.last_quality, i.last_reviewed_at, NULL AS answer
            FROM learning_review_items i
            JOIN content_topics c ON c.stable_key = i.topic_key
            WHERE i.due_at <= CURRENT_TIMESTAMP

            UNION ALL

            SELECT 'legacy:question_errors:' || e.id AS item_key,
                   'legacy_wrongbook' AS item_type,
                   'legacy' AS topic_key,
                   'Genel tekrar' AS topic_title,
                   NULL AS question_id,
                   e.question_text AS prompt,
                   'Eski kayıt' AS error_reason,
                   e.solution_note AS remediation,
                   COALESCE(e.review_interval_days, 1) AS interval_days,
                   0 AS repetitions,
                   s.due_at AS due_at,
                   CASE WHEN s.is_open = 1 THEN 0 ELSE 1 END AS is_mastered,
                   NULL AS last_quality,
                   NULL AS last_reviewed_at,
                   NULL AS answer
            FROM legacy_review_schedule s
            JOIN question_errors e ON e.id = s.source_id
            WHERE s.source_table = 'question_errors' AND s.due_at <= datetime('now', 'localtime')
              AND NOT EXISTS (
                  SELECT 1 FROM question_error_review_links l
                  WHERE l.question_error_id = e.id AND l.review_item_key IS NOT NULL)

            UNION ALL

            SELECT 'legacy:flashcards:' || f.id AS item_key,
                   'legacy_flashcard' AS item_type,
                   'legacy' AS topic_key,
                   'Genel tekrar' AS topic_title,
                   NULL AS question_id,
                   f.front AS prompt,
                   'Eski kayıt' AS error_reason,
                   NULL AS remediation,
                   COALESCE(f.review_interval_days, 1) AS interval_days,
                   0 AS repetitions,
                   s.due_at AS due_at,
                   CASE WHEN s.is_open = 1 THEN 0 ELSE 1 END AS is_mastered,
                   NULL AS last_quality,
                   NULL AS last_reviewed_at,
                   f.back AS answer
            FROM legacy_review_schedule s
            JOIN flashcards f ON f.id = s.source_id
            WHERE s.source_table = 'flashcards' AND s.due_at <= datetime('now', 'localtime')

            UNION ALL

            -- Faz 19 (P19-05): yanlış kelimeler tekrar planına girer. Kelime
            -- kartı olan yanlışlar zaten flashcards kuyruğunda değerlendirilir;
            -- burada kartı olmayan yanlışlar (ör. düzensiz fiiller) yer alır.
            SELECT 'wrongword:' || w.id AS item_key,
                   'wrong_word' AS item_type,
                   'english' AS topic_key,
                   'Yanlış kelimeler' AS topic_title,
                   NULL AS question_id,
                   w.word AS prompt,
                   'Yanlış cevap (' || w.wrong_count || ' kez)' AS error_reason,
                   CASE WHEN w.meaning = '' THEN NULL ELSE w.meaning END AS remediation,
                   1 AS interval_days,
                   w.wrong_count AS repetitions,
                   w.next_review_at AS due_at,
                   0 AS is_mastered,
                   NULL AS last_quality,
                   NULL AS last_reviewed_at,
                   w.meaning AS answer
            FROM english_wrong_words w
            WHERE w.resolved = 0
              AND w.next_review_at <= CURRENT_TIMESTAMP
              AND NOT EXISTS (
                  SELECT 1 FROM flashcards f2 WHERE lower(f2.front) = lower(w.word))

            ORDER BY due_at, item_key
            LIMIT $take;
            """,
            ("$take", take));
        return rows.Select(MapReviewItem).ToList();
    }

    /// <summary>Tekrar kartında gerçek soru seçeneklerini gösterir.</summary>
    public async Task<IReadOnlyList<OptionChoice>> GetQuestionChoicesAsync(long questionId)
    {
        var rows = await repository.QueryAsync(
            "SELECT option_a, option_b, option_c, option_d FROM questions WHERE id = $id;",
            ("$id", questionId));
        if (rows.Count == 0) return [];
        return
        [
            new("A", rows[0].Text("option_a") ?? ""),
            new("B", rows[0].Text("option_b") ?? ""),
            new("C", rows[0].Text("option_c") ?? ""),
            new("D", rows[0].Text("option_d") ?? "")
        ];
    }

    /// <summary>Tekrar listesindeki soruyu yeniden çözer; doğru cevap kaydı kapatır.</summary>
    public async Task<QuizResult> RetryReviewQuestionAsync(string itemKey, string chosenOption)
    {
        var rows = await repository.QueryAsync(
            "SELECT question_id, is_mastered FROM learning_review_items WHERE item_key = $key;",
            ("$key", itemKey));
        if (rows.Count == 0 || rows[0].Number("question_id") == 0)
        {
            throw new InvalidOperationException("Tekrar kaydı bir soruya bağlı değil.");
        }

        var questionId = Convert.ToInt64(rows[0].Number("question_id"));
        return await AnswerQuizAsync(questionId, chosenOption);
    }

    /// <summary>v5 ve eski SRS kayıtları için tek değerlendirme giriş noktası.</summary>
    public async Task<int> RateReviewAsync(string itemKey, int quality)
    {
        if (itemKey.StartsWith(EnglishWrongWordService.ItemKeyPrefix, StringComparison.Ordinal))
            return await RateWrongWordAsync(itemKey, quality);

        if (itemKey.StartsWith("legacy:", StringComparison.Ordinal))
            return await RateLegacyReviewAsync(itemKey, quality);

        await RateReviewItemAsync(itemKey, quality);
        var rows = await repository.QueryAsync(
            "SELECT interval_days FROM learning_review_items WHERE item_key = $key;", ("$key", itemKey));
        return rows.Count == 0 ? 0 : Convert.ToInt32(rows[0].Number("interval_days"));
    }

    /// <summary>
    /// Faz 19 (P19-05) — yanlış kelime tekrarı. Kalite yeterliyse kayıt kapanır
    /// (0 = kuyruktan çıkar); değilse kanonik SRS merdiveniyle yeniden planlanır.
    /// </summary>
    private async Task<int> RateWrongWordAsync(string itemKey, int quality)
    {
        if (quality is < 0 or > 3)
            throw new ArgumentOutOfRangeException(nameof(quality), "Tekrar kalitesi 0-3 arasında olmalıdır.");

        var raw = itemKey[EnglishWrongWordService.ItemKeyPrefix.Length..];
        if (!long.TryParse(raw, out var id))
        {
            throw new InvalidOperationException("Geçersiz yanlış kelime kaydı.");
        }

        var rows = await repository.QueryAsync(
            "SELECT resolved FROM english_wrong_words WHERE id = $id;", ("$id", id));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Yanlış kelime kaydı bulunamadı.");
        }

        if (quality >= ReviewSchedulingService.CorrectAnswerQuality)
        {
            await repository.ExecuteAsync(
                "UPDATE english_wrong_words SET resolved = 1 WHERE id = $id;", ("$id", id));
            return 0;
        }

        var (interval, _) = ReviewSchedulingService.Schedule(quality, 0);
        var due = DateTime.UtcNow.AddDays(interval).ToString("yyyy-MM-dd HH:mm:ss");
        await repository.ExecuteAsync(
            "UPDATE english_wrong_words SET next_review_at = $due WHERE id = $id;",
            ("$due", due), ("$id", id));
        return interval;
    }

    private async Task<int> RateLegacyReviewAsync(string itemKey, int quality)
    {
        if (quality is < 0 or > 3)
            throw new ArgumentOutOfRangeException(nameof(quality), "Tekrar kalitesi 0-3 arasında olmalıdır.");

        var parts = itemKey.Split(':', 3);
        if (parts.Length != 3 || !long.TryParse(parts[2], out var id) ||
            parts[1] is not ("question_errors" or "flashcards"))
        {
            throw new InvalidOperationException("Geçersiz eski tekrar kaydı.");
        }

        var interval = 0;
        await repository.ExecuteInTransactionAsync(async db =>
        {
            var rows = await db.QueryAsync(
                "SELECT interval_days FROM legacy_review_schedule WHERE source_table = $table AND source_id = $id;",
                ("$table", parts[1]), ("$id", id));
            if (rows.Count == 0) throw new InvalidOperationException("Tekrar kaydı bulunamadı.");

            (interval, _) = ReviewSchedulingService.Schedule(quality, 0);
            // legacy_review_schedule ve kaynak tabloları yerel saat standardını kullanır.
            var due = DateTime.Now.AddDays(interval).ToString("yyyy-MM-dd HH:mm:ss");
            await db.ExecuteAsync(
                """
                UPDATE legacy_review_schedule SET is_open = CASE WHEN $quality = 0 THEN 1 ELSE 0 END,
                    due_at = $due, interval_days = $interval
                WHERE source_table = $table AND source_id = $id;
                """,
                ("$table", parts[1]), ("$id", id), ("$quality", quality), ("$due", due), ("$interval", interval));
            await db.ExecuteAsync(
                $"UPDATE {parts[1]} SET next_review_at = $due, review_interval_days = $interval, " +
                "is_mastered = CASE WHEN $quality = 0 THEN 0 ELSE 1 END WHERE id = $id;",
                ("$id", id), ("$due", due), ("$interval", interval), ("$quality", quality));

            // Faz 19 (P19-05): kelime kartı iyi puanlanınca o kelimenin açık
            // yanlış kaydı da kapanır (tek doğruluk kaynağı korunur).
            if (parts[1] == "flashcards" && quality >= ReviewSchedulingService.CorrectAnswerQuality)
            {
                var front = await db.QueryAsync(
                    "SELECT front FROM flashcards WHERE id = $id;", ("$id", id));
                var word = front.Count == 0 ? null : front[0].Text("front");
                if (!string.IsNullOrWhiteSpace(word))
                {
                    await db.ExecuteAsync(
                        "UPDATE english_wrong_words SET resolved = 1 WHERE word = $word AND resolved = 0;",
                        ("$word", word));
                }
            }
        });
        return interval;
    }

    /// <summary>Konu kavramı için kaliteye göre sonraki tekrar tarihini hesaplar.</summary>
    public async Task RateReviewItemAsync(string itemKey, int quality)
    {
        if (quality is < 0 or > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(quality), "Tekrar kalitesi 0-3 arasında olmalıdır.");
        }

        await repository.ExecuteInTransactionAsync(db => RateReviewItemCoreAsync(db, itemKey, quality));
    }

    private static async Task RateReviewItemCoreAsync(EntityRepository db, string itemKey, int quality) =>
        await ApplyReviewGradeAsync(db, itemKey, quality, markMastered: false);

    /// <summary>
    /// Bütün SRS değerlendirmelerinin geçtiği tek yazım yolu: aralık/yineleme
    /// Schedule'dan gelir; kayıt, olay ve geçmiş aynı değerlerle yazılır.
    /// </summary>
    private static async Task ApplyReviewGradeAsync(
        EntityRepository db, string itemKey, int quality, bool markMastered)
    {
        var rows = await db.QueryAsync(
            "SELECT repetitions, topic_key, prompt FROM learning_review_items WHERE item_key = $key;",
            ("$key", itemKey));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Tekrar kaydı bulunamadı.");
        }

        var (interval, repetitions) = ReviewSchedulingService.Schedule(
            quality, Convert.ToInt32(rows[0].Number("repetitions")));
        var due = DateTime.UtcNow.AddDays(interval).ToString("yyyy-MM-dd HH:mm:ss");
        var label = ReviewSchedulingService.Ratings.First(r => r.Quality == quality).Label;
        var prompt = rows[0].Text("prompt") ?? "";
        await db.ExecuteAsync(
            """
            UPDATE learning_review_items SET interval_days = $interval,
                repetitions = $repetitions, due_at = $due, last_quality = $quality,
                last_reviewed_at = CURRENT_TIMESTAMP, updated_at = CURRENT_TIMESTAMP,
                is_mastered = CASE
                    WHEN $quality = 0 THEN 0
                    WHEN $mastered = 1 THEN 1
                    ELSE is_mastered END
            WHERE item_key = $key;
            """,
            ("$key", itemKey), ("$interval", interval), ("$repetitions", repetitions),
            ("$due", due), ("$quality", quality), ("$mastered", markMastered ? 1 : 0));
        await db.InsertAsync("learning_review_events", new Dictionary<string, object?>
        {
            ["item_key"] = itemKey,
            ["quality"] = quality,
            ["interval_days"] = interval,
            ["due_at"] = due
        });
        await db.InsertAsync("review_history", new Dictionary<string, object?>
        {
            ["topic_key"] = rows[0].Text("topic_key") ?? "",
            ["action"] = markMastered ? "quiz_retry_correct" : "srs_reviewed",
            ["note"] = markMastered ? $"{prompt} • {label} • {interval} gün" : $"{label} • {interval} gün"
        });
        if (quality == 0)
        {
            await ReopenLinkedWrongBookAsync(db, itemKey);
        }
    }

    /// <summary>
    /// Tek alıştırmanın durumunu yazar. Konu genelinde "tamamlandı" bayrağını
    /// asla değiştirmez; bir alıştırmayı çözmek tüm konuyu bitirmez.
    /// </summary>
    public async Task SetExerciseSolvedAsync(string exerciseKey, bool isSolved)
    {
        var rows = await repository.QueryAsync(
            "SELECT topic_key FROM lesson_exercise_keys WHERE exercise_key = $key;",
            ("$key", exerciseKey));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Bu alıştırmanın kalıcı kimliği bulunamadı.");
        }

        await repository.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                """
                INSERT INTO lesson_exercise_progress (exercise_key, is_solved)
                VALUES ($key, $solved)
                ON CONFLICT(exercise_key) DO UPDATE SET
                    is_solved = excluded.is_solved,
                    updated_at = CURRENT_TIMESTAMP;
                """,
                ("$key", exerciseKey), ("$solved", isSolved ? 1 : 0));
            var topicKey = rows[0].Text("topic_key") ?? "";
            await EnsureProgressAsync(db, topicKey);
            await db.ExecuteAsync(
                "UPDATE topic_progress SET status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END, updated_at = CURRENT_TIMESTAMP WHERE topic_key = $key;",
                ("$key", topicKey));
        });
    }

    /// <summary>İzleme durumu kaynağa özeldir; aynı kaynak birden fazla konuda görünse de tek kayıt tutulur.</summary>
    public async Task SetResourceWatchedAsync(long resourceId, bool isWatched, string? topicKey = null)
    {
        await repository.ExecuteInTransactionAsync(async db =>
        {
        await db.ExecuteAsync(
            """
            INSERT INTO resource_watch_progress (resource_id, is_watched, topic_key)
            VALUES ($id, $watched, $topic)
            ON CONFLICT(resource_id) DO UPDATE SET
                is_watched = excluded.is_watched,
                topic_key = COALESCE(excluded.topic_key, resource_watch_progress.topic_key),
                updated_at = CURRENT_TIMESTAMP;
            """,
            ("$id", resourceId),
            ("$watched", isWatched ? 1 : 0),
            ("$topic", string.IsNullOrEmpty(topicKey) ? null : topicKey));
        if (!string.IsNullOrEmpty(topicKey))
        {
            await EnsureProgressAsync(db, topicKey);
            await db.ExecuteAsync(
                "UPDATE topic_progress SET status = CASE WHEN status = 'not_started' THEN 'in_progress' ELSE status END, updated_at = CURRENT_TIMESTAMP WHERE topic_key = $key;",
                ("$key", topicKey));
        }
        });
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

    private async Task UpsertReviewItemAsync(
        EntityRepository db,
        string itemKey, string itemType, string topicKey, long? questionId, string prompt, string reason)
    {
        var guidance = ReviewSchedulingService.Guidance(reason);
        await db.ExecuteAsync(
            """
            INSERT INTO learning_review_items
                (item_key, item_type, topic_key, question_id, prompt, error_reason, remediation,
                 interval_days, repetitions, due_at)
            VALUES ($key, $type, $topic, $question, $prompt, $reason, $guidance, 1, 0, CURRENT_TIMESTAMP)
            ON CONFLICT(item_key) DO UPDATE SET
                error_reason = CASE
                    WHEN $reason = 'Bilinmiyor' AND error_reason <> 'Bilinmiyor'
                        THEN error_reason ELSE excluded.error_reason END,
                remediation = CASE
                    WHEN $reason = 'Bilinmiyor' AND remediation IS NOT NULL
                        THEN remediation ELSE excluded.remediation END,
                interval_days = 1,
                repetitions = 0,
                due_at = CURRENT_TIMESTAMP,
                is_mastered = 0,
                updated_at = CURRENT_TIMESTAMP;
            """,
            ("$key", itemKey), ("$type", itemType), ("$topic", topicKey), ("$question", questionId),
            ("$prompt", prompt), ("$reason", reason), ("$guidance", guidance));
    }

    private static long? QuestionIdFromItemKey(string itemKey)
    {
        var parts = itemKey.Split(':', 2);
        return parts.Length == 2 && long.TryParse(parts[1], out var id) ? id : null;
    }

    /// <summary>
    /// Kalıcı kimlik önceliklidir. Yalnızca tek anlamlı eşleşme varsa eski
    /// prompt eşleşmesine izin verilir; çakışan kayıtlar hiçbir zaman değiştirilmez.
    /// </summary>
    private static async Task<IReadOnlyList<long>> FindQuestionErrorIdsAsync(
        EntityRepository db, long? questionId, string? itemKey, string prompt)
    {
        var ids = new List<long>();
        if (!string.IsNullOrWhiteSpace(itemKey))
        {
            var byKey = await db.QueryAsync(
                "SELECT question_error_id FROM question_error_review_links WHERE review_item_key = $key;",
                ("$key", itemKey));
            ids.AddRange(byKey.Select(r => r.Id == 0 ? Convert.ToInt64(r.Number("question_error_id")) : r.Id));
        }
        if (ids.Count == 0 && questionId is not null)
        {
            var byQuestion = await db.QueryAsync(
                "SELECT question_error_id FROM question_error_review_links WHERE question_id = $id;",
                ("$id", questionId.Value));
            ids.AddRange(byQuestion.Select(r => Convert.ToInt64(r.Number("question_error_id"))));
        }
        if (ids.Count == 0 && !string.IsNullOrWhiteSpace(prompt))
        {
            var byPrompt = await db.QueryAsync(
                "SELECT id FROM question_errors WHERE question_text = $prompt;", ("$prompt", prompt));
            if (byPrompt.Count == 1) ids.Add(byPrompt[0].Id);
        }
        return ids.Distinct().ToList();
    }

    private static (string Placeholders, (string Name, object? Value)[] Parameters) BuildInClause(
        IReadOnlyList<long> ids)
    {
        var names = ids.Select((_, i) => $"$qe{i}").ToArray();
        return (string.Join(",", names), names.Select((n, i) => (n, (object?)ids[i])).ToArray());
    }

    private static async Task EnsureLinksAsync(
        EntityRepository db, IEnumerable<long> ids, long? questionId, string? itemKey)
    {
        foreach (var id in ids)
        {
            await db.ExecuteAsync(
                """
                INSERT INTO question_error_review_links
                    (question_error_id, question_id, review_item_key)
                VALUES ($id, $question, $key)
                ON CONFLICT(question_error_id) DO UPDATE SET
                    question_id = COALESCE(question_error_review_links.question_id, excluded.question_id),
                    review_item_key = COALESCE(
                        question_error_review_links.review_item_key, excluded.review_item_key);
                """,
                ("$id", id), ("$question", questionId), ("$key", itemKey));
        }
    }

    /// <summary>
    /// Faz 21 (P21-04): yanlış kaydını yanlış defterine işler. İçerik kaynağına
    /// göre ders/konu (<c>topic_content_links</c> üzerinden kişisel eşleşme) ve
    /// soru türü birlikte yazılır; böylece her yanlış ders/konu/tür kırılımına girer.
    /// </summary>
    private async Task UpsertWrongBookAsync(
        EntityRepository db, long? questionId, string itemKey, string prompt, string reason,
        string explanation, string contentTopicKey, string questionType, string source)
    {
        var ids = await FindQuestionErrorIdsAsync(db, questionId, itemKey, prompt);
        var guidance = ReviewSchedulingService.Guidance(reason);
        var generated = BuildGeneratedSolutionNote(explanation, guidance);
        var (subjectId, topicId) = await ResolveLegacyScopeAsync(db, contentTopicKey);

        if (ids.Count > 0)
        {
            var (placeholders, parameters) = BuildInClause(ids);
            var all = parameters.ToList();
            all.Add(("$reason", reason));
            all.Add(("$generated", generated));
            all.Add(("$guidance", guidance));
            all.Add(("$contentKey", NullIfBlank(contentTopicKey)));
            all.Add(("$subjectId", subjectId));
            all.Add(("$topicId", topicId));
            await db.ExecuteAsync(
                $"""
                UPDATE question_errors SET mistake_reason = $reason,
                    solution_note = {SolutionNoteCaseSql},
                    content_topic_key = COALESCE(content_topic_key, $contentKey),
                    subject_id = COALESCE(subject_id, $subjectId),
                    topic_id = COALESCE(topic_id, $topicId),
                    next_review_at = datetime('now', 'localtime', '+1 day'),
                    review_interval_days = 1, is_mastered = 0
                WHERE id IN ({placeholders});
                """,
                all.ToArray());
            await EnsureQuestionTypeAsync(db, ids, questionType, source);
            await EnsureLinksAsync(db, ids, questionId, itemKey);
            return;
        }

        var newId = await db.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = prompt,
            ["mistake_reason"] = reason,
            ["solution_note"] = generated,
            ["content_topic_key"] = NullIfBlank(contentTopicKey),
            ["subject_id"] = subjectId is long resolvedSubject ? resolvedSubject : DBNull.Value,
            ["topic_id"] = topicId is long resolvedTopic ? resolvedTopic : DBNull.Value,
            ["next_review_at"] = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss"),
            ["review_interval_days"] = 1,
            ["is_mastered"] = 0
        });
        await EnsureQuestionTypeAsync(db, [newId], questionType, source);
        await EnsureLinksAsync(db, [newId], questionId, itemKey);
    }

    /// <summary>
    /// İçerik konusunu kişisel (legacy) konu/ders kimliğine eşler. Eşleşme yoksa
    /// (kullanıcı hiç bağlamamışsa) kimlikler null kalır; zorla eşleştirme yapılmaz.
    /// </summary>
    private static async Task<(long? SubjectId, long? TopicId)> ResolveLegacyScopeAsync(
        EntityRepository db, string contentTopicKey)
    {
        if (string.IsNullOrWhiteSpace(contentTopicKey))
        {
            return (null, null);
        }

        var rows = await db.QueryAsync(
            """
            SELECT t.subject_id AS subject_id, l.topic_id AS topic_id
            FROM topic_content_links l
            LEFT JOIN topics t ON t.id = l.topic_id
            WHERE l.content_topic_key = $key
            ORDER BY l.sort_order, l.topic_id
            LIMIT 1;
            """,
            ("$key", contentTopicKey));
        if (rows.Count == 0)
        {
            return (null, null);
        }

        var subject = rows[0].Number("subject_id");
        var topic = rows[0].Number("topic_id");
        return (subject == 0 ? null : Convert.ToInt64(subject),
            topic == 0 ? null : Convert.ToInt64(topic));
    }

    /// <summary>Soru türü ve kaynağı yanlış defteri yan tablosuna yazar (idempotent).</summary>
    private static async Task EnsureQuestionTypeAsync(
        EntityRepository db, IReadOnlyList<long> ids, string questionType, string source)
    {
        var type = string.IsNullOrWhiteSpace(questionType) ? "" : questionType.Trim();
        foreach (var id in ids)
        {
            await db.ExecuteAsync(
                """
                INSERT INTO question_error_details
                    (error_id, question_type, source, updated_at)
                VALUES ($id, $type, $source, CURRENT_TIMESTAMP)
                ON CONFLICT(error_id) DO UPDATE SET
                    question_type = CASE
                        WHEN excluded.question_type = '' THEN question_error_details.question_type
                        ELSE excluded.question_type END,
                    source = COALESCE(excluded.source, question_error_details.source),
                    updated_at = CURRENT_TIMESTAMP;
                """,
                ("$id", id), ("$type", type), ("$source", NullIfBlank(source)));
        }
    }

    /// <summary>
    /// Faz 21 (P21-04): alıştırma yanlışını yanlış defterine VE tekrar planına işler.
    /// "Her yanlış kayıtlı, tekrara girer" kuralı mini test dışında alıştırmalar
    /// için de geçerlidir; kayıt konu anahtarı ve "Açık uçlu" türüyle tutulur.
    /// </summary>
    public async Task RecordExerciseWrongAsync(
        string topicKey, string exerciseKey, string prompt, string? solution)
    {
        if (string.IsNullOrWhiteSpace(topicKey))
        {
            throw new ArgumentException("Konu anahtarı boş olamaz.", nameof(topicKey));
        }

        if (string.IsNullOrWhiteSpace(exerciseKey))
        {
            throw new ArgumentException("Alıştırma anahtarı boş olamaz.", nameof(exerciseKey));
        }

        var itemKey = $"exercise:{exerciseKey}";
        await repository.ExecuteInTransactionAsync(async db =>
        {
            await EnsureProgressAsync(db, topicKey);
            await db.ExecuteAsync(
                """
                UPDATE topic_progress SET status = 'needs_review', updated_at = CURRENT_TIMESTAMP
                WHERE topic_key = $key;
                """,
                ("$key", topicKey));
            await UpsertReviewItemAsync(
                db, itemKey, "topic", topicKey, null, prompt, "Bilinmiyor");
            await UpsertWrongBookAsync(
                db, null, itemKey, prompt, "Bilinmiyor", solution ?? "",
                topicKey, WrongQuestionMetadata.TypeOpenEnded, "Alıştırma");
            await db.InsertAsync("review_history", new Dictionary<string, object?>
            {
                ["topic_key"] = topicKey,
                ["action"] = "exercise_wrong",
                ["note"] = prompt
            });
        });
    }

    private static string BuildGeneratedSolutionNote(string? explanation, string guidance) =>
        string.IsNullOrWhiteSpace(explanation) ? guidance : explanation + Environment.NewLine + guidance;

    /// <summary>Boş metin SQL'e NULL yazılır; yalnızca dolu değer saklanır.</summary>
    private static object? NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static async Task ReopenLinkedWrongBookAsync(EntityRepository db, string itemKey)
    {
        var rows = await db.QueryAsync(
            "SELECT prompt, interval_days, due_at FROM learning_review_items WHERE item_key = $key;",
            ("$key", itemKey));
        if (rows.Count == 0) return;

        var interval = Convert.ToInt32(rows[0].Number("interval_days"));
        var dueLocal = ToLocalText(rows[0].Text("due_at") ?? "");
        var ids = await FindQuestionErrorIdsAsync(
            db, QuestionIdFromItemKey(itemKey), itemKey, rows[0].Text("prompt") ?? "");
        if (ids.Count == 0) return;

        var (placeholders, parameters) = BuildInClause(ids);
        var all = parameters.ToList();
        all.Add(("$due", dueLocal));
        all.Add(("$interval", interval));
        await db.ExecuteAsync(
            $"""
            UPDATE question_errors SET is_mastered = 0,
                next_review_at = $due, review_interval_days = $interval
            WHERE id IN ({placeholders});
            """,
            all.ToArray());
        await db.ExecuteAsync(
            $"""
            UPDATE legacy_review_schedule SET is_open = 1,
                due_at = $due, interval_days = $interval
            WHERE source_table = 'question_errors' AND source_id IN ({placeholders});
            """,
            all.ToArray());
    }

    private async Task MasterReviewItemAsync(EntityRepository db, string itemKey)
    {
        // Doğru cevap Quality=3'tür; sabit 4/30/3 yazımı yoktur.
        await ApplyReviewGradeAsync(db, itemKey, ReviewSchedulingService.CorrectAnswerQuality, markMastered: true);

        var rows = await db.QueryAsync(
            "SELECT prompt, interval_days, due_at FROM learning_review_items WHERE item_key = $key;",
            ("$key", itemKey));
        if (rows.Count == 0) return;
        var interval = Convert.ToInt32(rows[0].Number("interval_days"));
        var dueUtc = rows[0].Text("due_at") ?? "";
        // learning_review_items UTC; question_errors.next_review_at yerel saat standardındadır.
        var dueLocal = ToLocalText(dueUtc);
        var ids = await FindQuestionErrorIdsAsync(
            db, QuestionIdFromItemKey(itemKey), itemKey, rows[0].Text("prompt") ?? "");
        if (ids.Count == 0) return;
        var (placeholders, parameters) = BuildInClause(ids);
        var all = parameters.ToList();
        all.Add(("$due", dueLocal));
        all.Add(("$interval", interval));
        await db.ExecuteAsync(
            $"""
            UPDATE question_errors SET is_mastered = 1,
                next_review_at = $due, review_interval_days = $interval
            WHERE id IN ({placeholders});
            """,
            all.ToArray());
    }

    private static string ToLocalText(string utcDueText)
    {
        if (DateTime.TryParse(
                utcDueText, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var utc))
        {
            return utc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
        return utcDueText;
    }

    private static LearningReviewItem MapReviewItem(EntityRow row) => new(
        row.Text("item_key") ?? "",
        row.Text("item_type") ?? "quiz_question",
        row.Text("topic_key") ?? "",
        row.Text("topic_title") ?? "",
        row.Number("question_id") == 0 ? null : Convert.ToInt64(row.Number("question_id")),
        row.Text("prompt") ?? "",
        row.Text("error_reason") ?? "Bilinmiyor",
        row.Text("remediation"),
        Convert.ToInt32(row.Number("interval_days")),
        Convert.ToInt32(row.Number("repetitions")),
        row.Text("due_at") ?? "",
        row.Number("is_mastered") != 0,
        MapNullableNumber(row, "last_quality"),
        row.Text("last_reviewed_at"),
        row.Text("answer"));

    /// <summary>
    /// Ham sütun NULL ise null, 0 ise geçerli kalite olarak okunur. Sayısal
    /// dönüşümün 0 üretmesi NULL ile karıştırılmamalıdır.
    /// </summary>
    private static int? MapNullableNumber(EntityRow row, string column) =>
        !row.Values.TryGetValue(column, out var raw) || raw is null or DBNull
            ? null
            : Convert.ToInt32(raw);

    private Task EnsureProgressAsync(string topicKey) => EnsureProgressAsync(repository, topicKey);

    private static async Task EnsureProgressAsync(EntityRepository db, string topicKey)
    {
        await db.ExecuteAsync(
            "INSERT OR IGNORE INTO topic_progress (topic_key) VALUES ($key);",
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
        row.Text("explanation") ?? "",
        row.Text("correct_option") ?? "",
        row.Text("difficulty"),
        row.Text("option_a_explanation"),
        row.Text("option_b_explanation"),
        row.Text("option_c_explanation"),
        row.Text("option_d_explanation"));

    private static LessonExerciseItem MapExercise(EntityRow row) => new(
        row.Id,
        row.Text("exercise_key") ?? "",
        row.Text("prompt") ?? "",
        row.Text("hint"),
        row.Text("answer") ?? "",
        row.Text("solution"),
        row.Number("is_solved") != 0);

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
        Convert.ToInt32(row.Number("open_count")),
        row.Number("is_watched") != 0,
        string.IsNullOrWhiteSpace(row.Text("license_url")) ? null : row.Text("license_url"),
        string.IsNullOrWhiteSpace(row.Text("content_hash")) ? null : row.Text("content_hash"),
        row.Values.ContainsKey("storage_allowed") ? row.Number("storage_allowed") != 0 : null,
        row.Values.ContainsKey("redistribution_allowed") ? row.Number("redistribution_allowed") != 0 : null,
        string.IsNullOrWhiteSpace(row.Text("provider_id")) ? null : row.Text("provider_id"),
        string.IsNullOrWhiteSpace(row.Text("capabilities")) ? null : row.Text("capabilities"),
        string.IsNullOrWhiteSpace(row.Text("license_confirmed_at")) ? null : row.Text("license_confirmed_at"));
}
