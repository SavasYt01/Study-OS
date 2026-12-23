using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Yanlış defteri sorgularını ve yan tablo yazımlarını tek yerde toplar.
/// Mevcut question_errors satırları korunur; zorluk, kaynak, çözüm görseli ve
/// tekrar geçmişi yalnızca v10 yan tablolarına yazılır. Dosya kopyalama işi
/// AttachmentStorageService üzerinden yapılır; veritabanına mutlak yol yazılmaz.
/// </summary>
public sealed class WrongQuestionService
{
    // Kayıtlı zorluk olmayan satırlarda uydurma 'normal' yerine dürüst
    // "belirtilmedi" etiketi kullanılır (question_type'teki Belirtilmedi
    // deseniyle aynı felsefe).
    private const string UnspecifiedDifficulty = "Belirtilmedi";

    private readonly EntityRepository _repository;
    private readonly AttachmentStorageService _attachments;

    public WrongQuestionService(EntityRepository repository, AttachmentStorageService attachments)
    {
        _repository = repository;
        _attachments = attachments;
    }

    public AttachmentStorageService Attachments => _attachments;

    public Task LogErrorAsync(Exception exception, string source) =>
        _repository.LogErrorAsync(exception.Message, source);

    public async Task<IReadOnlyList<WrongQuestionItem>> ListAsync(
        WrongQuestionFilter filter, CancellationToken cancellationToken = default)
    {
        var conditions = new List<string>();
        var parameters = new List<(string Name, object? Value)>();

        if (!string.IsNullOrWhiteSpace(filter.SearchText))
        {
            conditions.Add(
                "(COALESCE(e.question_text,'') LIKE $search OR COALESCE(e.solution_note,'') LIKE $search " +
                "OR COALESCE(e.mistake_reason,'') LIKE $search OR COALESCE(d.source,'') LIKE $search)");
            parameters.Add(("$search", "%" + filter.SearchText.Trim() + "%"));
        }
        if (filter.SubjectId is > 0)
        {
            conditions.Add("e.subject_id = $subjectId");
            parameters.Add(("$subjectId", filter.SubjectId));
        }
        if (filter.TopicId is > 0 || !string.IsNullOrWhiteSpace(filter.ContentTopicKey))
        {
            // Konu grubu seçimi ya kişisel (legacy) konuya ya içerik konusuna
            // aittir; ikisi birlikte AND ile boş sonuç üretmemeli.
            conditions.Add("(e.topic_id = $topicId OR e.content_topic_key = $contentTopicKey)");
            parameters.Add(("$topicId", filter.TopicId));
            parameters.Add(("$contentTopicKey", filter.ContentTopicKey ?? ""));
        }
        if (!string.IsNullOrWhiteSpace(filter.MistakeReason) && filter.MistakeReason != "Tümü")
        {
            conditions.Add("COALESCE(e.mistake_reason, 'Bilinmiyor') = $reason");
            parameters.Add(("$reason", filter.MistakeReason));
        }
        if (!string.IsNullOrWhiteSpace(filter.Difficulty) && filter.Difficulty != "Tümü")
        {
            // Zorluğu olmayan kayıt "normal" sayılmaz; filtre yalnızca gerçekten
            // kaydedilmiş zorluk değeriyle eşleşir (sessiz COALESCE varsayılanı yok).
            conditions.Add("d.difficulty = $difficulty");
            parameters.Add(("$difficulty", NormalizeDifficulty(filter.Difficulty)));
        }
        if (!string.IsNullOrWhiteSpace(filter.QuestionType) && filter.QuestionType != "Tümü")
        {
            conditions.Add("COALESCE(d.question_type, '') = $questionType");
            parameters.Add(("$questionType", filter.QuestionType));
        }
        if (filter.Mastery == "Açık")
        {
            conditions.Add("COALESCE(e.is_mastered, 0) = 0");
        }
        else if (filter.Mastery == "Ustalaşıldı")
        {
            conditions.Add("COALESCE(e.is_mastered, 0) = 1");
        }
        else if (filter.Mastery == "Bugün tekrar")
        {
            conditions.Add("COALESCE(e.is_mastered, 0) = 0 AND date(e.next_review_at) <= date('now','localtime')");
        }

        var where = conditions.Count == 0 ? "" : "WHERE " + string.Join(" AND ", conditions);
        var rows = await _repository.QueryAsync(
            $"""
             SELECT e.id, e.subject_id, e.topic_id, e.image_path, e.question_text,
                    e.mistake_reason, e.solution_note, e.next_review_at,
                    e.review_interval_days, e.is_mastered, e.created_at,
                    COALESCE(s.name, '') AS subject_name,
                    COALESCE(t.name, '') AS topic_name,
                    d.difficulty,
                    d.solution_image_path, d.source,
                    COALESCE(d.question_type, '') AS question_type,
                    (SELECT COUNT(*) FROM question_error_reviews r WHERE r.error_id = e.id) AS review_count,
                    (SELECT r2.result FROM question_error_reviews r2 WHERE r2.error_id = e.id
                     ORDER BY r2.reviewed_at DESC, r2.id DESC LIMIT 1) AS last_result
             FROM question_errors e
             LEFT JOIN subjects s ON s.id = e.subject_id
             LEFT JOIN topics t ON t.id = e.topic_id
             LEFT JOIN question_error_details d ON d.error_id = e.id
             {where}
             ORDER BY COALESCE(e.is_mastered, 0), e.next_review_at, e.id DESC;
             """,
            parameters.ToArray());

        var items = new List<WrongQuestionItem>(rows.Count);
        foreach (var row in rows)
        {
            // Eksik/bozuk kaydedilmiş aralık sessizce 1 varsayılmaz; açık hata
            // verilir (uydurma SRS değeri listede görünmesin).
            var intervalText = row.Text("review_interval_days");
            if (!int.TryParse(intervalText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var interval) ||
                interval < 1)
            {
                throw new InvalidOperationException(
                    $"Kayıt #{row.Id} için tekrar aralığı okunamıyor; kaydı düzenleyip aralığı yeniden girin.");
            }
            var questionImage = row.Text("image_path");
            var solutionImage = row.Text("solution_image_path");
            items.Add(new WrongQuestionItem
            {
                Id = row.Id,
                SubjectId = PositiveId(row.Text("subject_id")),
                TopicId = PositiveId(row.Text("topic_id")),
                SubjectName = row.Text("subject_name") ?? "",
                TopicName = row.Text("topic_name") ?? "",
                QuestionText = row.Text("question_text") ?? "",
                MistakeReason = row.Text("mistake_reason") ?? "",
                SolutionNote = row.Text("solution_note") ?? "",
                ImagePath = questionImage,
                SolutionImagePath = solutionImage,
                Difficulty = row.Text("difficulty") is { Length: > 0 } storedDifficulty
                    ? storedDifficulty
                    : UnspecifiedDifficulty,
                Source = row.Text("source"),
                QuestionType = row.Text("question_type") ?? "",
                NextReviewAt = row.Text("next_review_at") ?? "",
                ReviewIntervalDays = interval,
                IsMastered = row.Text("is_mastered") == "1",
                CreatedAt = row.Text("created_at") ?? "",
                ReviewCount = Convert.ToInt32(row.Number("review_count")),
                LastResult = row.Text("last_result"),
                QuestionImageAbsolutePath = _attachments.TryResolveExisting(questionImage),
                SolutionImageAbsolutePath = _attachments.TryResolveExisting(solutionImage)
            });
        }
        return items;
    }

    public async Task<WrongQuestionItem?> GetAsync(long id)
    {
        var items = await ListAsync(new WrongQuestionFilter(), CancellationToken.None);
        return items.FirstOrDefault(item => item.Id == id);
    }

    /// <summary>Hata türü dağılımı: açık kayıtların nedenlerine göre adet (filtreden bağımsız).</summary>
    public async Task<IReadOnlyList<WrongReasonSummaryRow>> GetReasonSummaryAsync()
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT COALESCE(NULLIF(TRIM(mistake_reason), ''), 'Bilinmiyor') AS reason,
                   COUNT(*) AS n
            FROM question_errors
            WHERE is_mastered = 0
            GROUP BY reason
            ORDER BY n DESC;
            """);
        return rows
            .Select(row => new WrongReasonSummaryRow(
                row.Text("reason") ?? "Bilinmiyor",
                Convert.ToInt32(row.Number("n"))))
            .ToList();
    }

    public async Task<IReadOnlyList<WrongQuestionTopicGroup>> GetTopicGroupsAsync()    {
        var rows = await _repository.QueryAsync(
            """
            SELECT e.topic_id, e.content_topic_key,
                   COALESCE(t.name, ct.title, 'Konu atanmamış') AS topic_name,
                   COALESCE(s.name, tr.title, '') AS subject_name, COUNT(*) AS n
            FROM question_errors e
            LEFT JOIN topics t ON t.id = e.topic_id
            LEFT JOIN subjects s ON s.id = e.subject_id
            LEFT JOIN content_topics ct ON ct.stable_key = e.content_topic_key
            LEFT JOIN content_tracks tr ON tr.stable_key = ct.track_key
            GROUP BY e.topic_id, e.content_topic_key, t.name, ct.title, s.name, tr.title
            ORDER BY subject_name, topic_name;
            """);
        return rows
            .Select(row => new WrongQuestionTopicGroup(
                PositiveId(row.Text("topic_id")),
                row.Text("topic_name") ?? "Konu atanmamış",
                row.Text("subject_name") ?? "",
                Convert.ToInt32(row.Number("n")),
                row.Text("content_topic_key")))
            .ToList();
    }

    /// <summary>
    /// Faz 21 (P21-04): soru türü dağılımı. Açık kayıtların
    /// <c>question_error_details.question_type</c> değerine göre adedi; türü
    /// olmayan kayıtlar "Belirtilmedi" altında toplanır.
    /// </summary>
    public async Task<IReadOnlyList<WrongQuestionTypeGroup>> GetTypeGroupsAsync()
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT COALESCE(NULLIF(TRIM(d.question_type), ''), 'Belirtilmedi') AS type,
                   COUNT(*) AS n
            FROM question_errors e
            LEFT JOIN question_error_details d ON d.error_id = e.id
            WHERE COALESCE(e.is_mastered, 0) = 0
            GROUP BY type
            ORDER BY n DESC, type;
            """);
        return rows
            .Select(row => new WrongQuestionTypeGroup(
                row.Text("type") ?? WrongQuestionMetadata.TypeUnspecified,
                Convert.ToInt32(row.Number("n"))))
            .ToList();
    }

    public async Task<IReadOnlyList<WrongQuestionLookupOption>> GetSubjectOptionsAsync()
    {
        var rows = await _repository.QueryAsync(
            "SELECT id, name FROM subjects ORDER BY category, sort_order, name;");
        var options = new List<WrongQuestionLookupOption> { new(null, "Ders seçilmedi") };
        options.AddRange(rows.Select(row =>
            new WrongQuestionLookupOption(PositiveId(row.Text("id")), row.Text("name") ?? "Ders")));
        return options;
    }

    public async Task<IReadOnlyList<WrongQuestionLookupOption>> GetTopicOptionsAsync(long? subjectId)
    {
        var rows = subjectId is > 0
            ? await _repository.QueryAsync(
                "SELECT id, name FROM topics WHERE subject_id = $subject ORDER BY name;",
                ("$subject", subjectId))
            : await _repository.QueryAsync(
                "SELECT id, name FROM topics ORDER BY subject_id, name;");
        var options = new List<WrongQuestionLookupOption> { new(null, "Konu seçilmedi") };
        options.AddRange(rows.Select(row =>
            new WrongQuestionLookupOption(PositiveId(row.Text("id")), row.Text("name") ?? "Konu")));
        return options;
    }

    public async Task<IReadOnlyList<WrongQuestionReview>> GetReviewsAsync(long errorId)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT id, reviewed_at, result, quality, interval_days, next_review_at, notes
            FROM question_error_reviews
            WHERE error_id = $id
            ORDER BY reviewed_at DESC, id DESC;
            """,
            ("$id", errorId));
        return rows.Select(row => new WrongQuestionReview(
            row.Id,
            row.Text("reviewed_at") ?? "",
            row.Text("result") ?? WrongQuestionMetadata.Fail,
            Convert.ToInt32(row.Number("quality")),
            Convert.ToInt32(row.Number("interval_days")),
            row.Text("next_review_at") ?? "",
            row.Text("notes"))).ToList();
    }

    /// <summary>
    /// Yeni soruyu, yan tablo ayrıntısını ve paylaşılan tekrar çizelgesini aynı
    /// transaction içinde ekler. Görseller satır kimliği oluştuktan sonra
    /// kopyalanır; kopyalama başarısız olursa satır ve klasör geri alınır.
    /// </summary>
    public async Task<long> CreateAsync(
        WrongQuestionDraft draft,
        string? questionImageSource = null,
        string? solutionImageSource = null,
        CancellationToken cancellationToken = default)
    {
        Validate(draft);
        var normalizedDue = NormalizedDue(draft.NextReviewAt);
        var values = BuildErrorValues(draft, normalizedDue);
        values["created_at"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        values["image_path"] = DBNull.Value;

        long newId = 0;
        await _repository.ExecuteInTransactionAsync(async db =>
        {
            newId = await db.InsertAsync("question_errors", values);
            await UpsertDetailsAsync(db, newId, draft, null, null);
            await SyncLegacyScheduleAsync(db, newId, draft.IsMastered, normalizedDue, draft.ReviewIntervalDays);
        }, cancellationToken);

        var savedFiles = new List<string>();
        try
        {
            if (!string.IsNullOrWhiteSpace(questionImageSource))
            {
                var relative = await _attachments.SaveAsync(newId, questionImageSource, cancellationToken);
                savedFiles.Add(relative);
                await _repository.ExecuteAsync(
                    "UPDATE question_errors SET image_path = $path WHERE id = $id;",
                    ("$path", relative), ("$id", newId));
            }
            if (!string.IsNullOrWhiteSpace(solutionImageSource))
            {
                var relative = await _attachments.SaveAsync(newId, solutionImageSource, cancellationToken);
                savedFiles.Add(relative);
                await _repository.ExecuteAsync(
                    "UPDATE question_error_details SET solution_image_path = $path, updated_at = CURRENT_TIMESTAMP " +
                    "WHERE error_id = $id;",
                    ("$path", relative), ("$id", newId));
            }
        }
        catch
        {
            await _repository.ExecuteAsync(
                "DELETE FROM legacy_review_schedule WHERE source_table = 'question_errors' AND source_id = $id;",
                ("$id", newId));
            await _repository.ExecuteAsync("DELETE FROM question_errors WHERE id = $id;", ("$id", newId));
            _attachments.DeleteErrorFolder(newId);
            throw;
        }
        return newId;
    }

    public async Task UpdateAsync(
        long id,
        WrongQuestionDraft draft,
        string? newQuestionImageSource = null,
        bool removeQuestionImage = false,
        string? newSolutionImageSource = null,
        bool removeSolutionImage = false,
        CancellationToken cancellationToken = default)
    {
        Validate(draft);
        var normalizedDue = NormalizedDue(draft.NextReviewAt);
        var existing = await GetRowAsync(id) ?? throw new InvalidOperationException("Soru bulunamadı.");
        var oldQuestionImage = existing.Text("image_path");
        var detailRows = await _repository.QueryAsync(
            "SELECT solution_image_path FROM question_error_details WHERE error_id = $id;", ("$id", id));
        var oldSolutionImage = detailRows.Count > 0 ? detailRows[0].Text("solution_image_path") : null;

        string? newQuestionPath = null;
        string? newSolutionPath = null;
        var createdFiles = new List<string>();
        try
        {
            if (!string.IsNullOrWhiteSpace(newQuestionImageSource))
            {
                newQuestionPath = await _attachments.SaveAsync(id, newQuestionImageSource, cancellationToken);
                createdFiles.Add(newQuestionPath);
            }
            if (!string.IsNullOrWhiteSpace(newSolutionImageSource))
            {
                newSolutionPath = await _attachments.SaveAsync(id, newSolutionImageSource, cancellationToken);
                createdFiles.Add(newSolutionPath);
            }

            var values = BuildErrorValues(draft, normalizedDue);
            var imageValue = removeQuestionImage
                ? null
                : newQuestionPath ?? oldQuestionImage;
            values["image_path"] = imageValue is null ? DBNull.Value : imageValue;

            await _repository.ExecuteInTransactionAsync(async db =>
            {
                await db.UpdateAsync("question_errors", id, values);
                await UpsertDetailsAsync(db, id, draft, newSolutionPath,
                    removeSolutionImage ? null : oldSolutionImage);
                await SyncLegacyScheduleAsync(db, id, draft.IsMastered, normalizedDue, draft.ReviewIntervalDays);
            }, cancellationToken);

            if ((newQuestionPath is not null || removeQuestionImage) &&
                !string.IsNullOrWhiteSpace(oldQuestionImage) && oldQuestionImage != imageValue)
            {
                _attachments.Delete(oldQuestionImage);
            }
            if (!string.IsNullOrWhiteSpace(oldSolutionImage) &&
                ((newSolutionPath is not null && oldSolutionImage != newSolutionPath) || removeSolutionImage))
            {
                _attachments.Delete(oldSolutionImage);
            }
        }
        catch
        {
            foreach (var path in createdFiles)
            {
                _attachments.Delete(path);
            }
            throw;
        }
    }

    /// <summary>
    /// Önce veritabanı bağlantıları/satırı silinir, ardından klasör. Böylece
    /// yarıda kalan bir işlemde veritabanı var olmayan dosyaya işaret etmez.
    /// </summary>
    public async Task DeleteAsync(long id)
    {
        await _repository.ExecuteInTransactionAsync(async db =>
        {
            var links = await db.QueryAsync(
                "SELECT review_item_key FROM question_error_review_links WHERE question_error_id = $id;",
                ("$id", id));
            foreach (var link in links)
            {
                var itemKey = link.Text("review_item_key");
                if (string.IsNullOrWhiteSpace(itemKey)) continue;
                var other = await db.QueryAsync(
                    "SELECT COUNT(*) AS n FROM question_error_review_links " +
                    "WHERE review_item_key = $key AND question_error_id <> $id;",
                    ("$key", itemKey), ("$id", id));
                if (Convert.ToInt32(other[0].Number("n")) == 0)
                {
                    await db.ExecuteAsync(
                        "DELETE FROM learning_review_items WHERE item_key = $key;", ("$key", itemKey));
                }
            }
            await db.ExecuteAsync(
                "DELETE FROM legacy_review_schedule WHERE source_table = 'question_errors' AND source_id = $id;",
                ("$id", id));
            await db.DeleteAsync("question_errors", id);
        });
        _attachments.DeleteErrorFolder(id);
    }

    /// <summary>
    /// Tekrar sonucunu SRS merdivenine uygular. Başarılı sonuç mevcut quiz
    /// akışıyla aynı kaliteyi (3) kullanır; kısmi 1, başarısız 0 kabul edilir.
    /// </summary>
    public async Task<WrongQuestionReview> AddReviewAsync(
        long errorId, string result, string? notes, CancellationToken cancellationToken = default)
    {
        var normalized = NormalizeResult(result);
        var row = await GetRowAsync(errorId) ?? throw new InvalidOperationException("Soru bulunamadı.");
        var currentInterval = ParseInterval(row.Text("review_interval_days"));
        var repetitions = RepetitionsFor(currentInterval);
        var quality = normalized switch
        {
            WrongQuestionMetadata.Success => ReviewSchedulingService.CorrectAnswerQuality,
            WrongQuestionMetadata.Partial => 1,
            _ => 0
        };
        var (interval, _) = ReviewSchedulingService.Schedule(quality, repetitions);
        var due = DateTime.Now.AddDays(interval);
        var dueText = due.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var reviewedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var mastered = normalized == WrongQuestionMetadata.Success;

        var review = new WrongQuestionReview(0, reviewedAt, normalized, quality,
            interval, dueText, string.IsNullOrWhiteSpace(notes) ? null : notes.Trim());

        await _repository.ExecuteInTransactionAsync(async db =>
        {
            var reviewId = await db.InsertAsync("question_error_reviews", new Dictionary<string, object?>
            {
                ["error_id"] = errorId,
                ["reviewed_at"] = reviewedAt,
                ["result"] = normalized,
                ["quality"] = quality,
                ["interval_days"] = interval,
                ["next_review_at"] = dueText,
                ["notes"] = string.IsNullOrWhiteSpace(notes) ? DBNull.Value : notes.Trim()
            });
            review = review with { Id = reviewId };
            await db.ExecuteAsync(
                "UPDATE question_errors SET next_review_at = $due, review_interval_days = $interval, " +
                "is_mastered = $mastered WHERE id = $id;",
                ("$due", dueText), ("$interval", interval), ("$mastered", mastered ? 1 : 0), ("$id", errorId));
            await db.ExecuteAsync(
                "INSERT INTO question_error_details (error_id, updated_at) VALUES ($id, CURRENT_TIMESTAMP) " +
                "ON CONFLICT(error_id) DO UPDATE SET updated_at = CURRENT_TIMESTAMP;",
                ("$id", errorId));
            await SyncLegacyScheduleAsync(db, errorId, mastered, dueText, interval);
        }, cancellationToken);
        return review;
    }

    private async Task<EntityRow?> GetRowAsync(long id)
    {
        var rows = await _repository.QueryAsync(
            "SELECT * FROM question_errors WHERE id = $id;", ("$id", id));
        return rows.Count == 0 ? null : rows[0];
    }

    private static Dictionary<string, object?> BuildErrorValues(WrongQuestionDraft draft, string normalizedDue) => new(StringComparer.Ordinal)
    {
        ["subject_id"] = draft.SubjectId is > 0 ? draft.SubjectId : DBNull.Value,
        ["topic_id"] = draft.TopicId is > 0 ? draft.TopicId : DBNull.Value,
        ["question_text"] = NullIfBlank(draft.QuestionText),
        ["mistake_reason"] = NullIfBlank(draft.MistakeReason),
        ["solution_note"] = NullIfBlank(draft.SolutionNote),
        ["next_review_at"] = normalizedDue,
        ["review_interval_days"] = Math.Clamp(draft.ReviewIntervalDays, 1, 365),
        ["is_mastered"] = draft.IsMastered ? 1 : 0
    };

    private static async Task UpsertDetailsAsync(
        EntityRepository db, long id, WrongQuestionDraft draft,
        string? newSolutionImage, string? oldSolutionImage)
    {
        var solutionImage = newSolutionImage ?? oldSolutionImage;
        await db.ExecuteAsync(
            """
            INSERT INTO question_error_details
                (error_id, difficulty, solution_image_path, source, question_type, updated_at)
            VALUES ($id, $difficulty, $solution, $source, $type, CURRENT_TIMESTAMP)
            ON CONFLICT(error_id) DO UPDATE SET
                difficulty = excluded.difficulty,
                solution_image_path = excluded.solution_image_path,
                source = excluded.source,
                question_type = CASE
                    WHEN excluded.question_type = '' THEN question_error_details.question_type
                    ELSE excluded.question_type END,
                updated_at = CURRENT_TIMESTAMP;
            """,
            ("$id", id),
            ("$difficulty", NormalizeDifficulty(draft.Difficulty)),
            ("$solution", solutionImage is null ? DBNull.Value : solutionImage),
            ("$source", NullIfBlank(draft.Source)),
            ("$type", NormalizeQuestionType(draft.QuestionType)));
    }

    /// <summary>Tür alanı boş bırakıldığında mevcut değer korunur; yalnızca dolu yazılır.</summary>
    private static string NormalizeQuestionType(string? questionType) =>
        string.IsNullOrWhiteSpace(questionType) ? "" : questionType.Trim();

    private static async Task SyncLegacyScheduleAsync(
        EntityRepository db, long id, bool mastered, string due, int interval)
    {
        var dueText = NormalizedDue(due);
        var links = await db.QueryAsync(
            "SELECT review_item_key FROM question_error_review_links " +
            "WHERE question_error_id = $id AND review_item_key IS NOT NULL;", ("$id", id));
        if (links.Count > 0)
        {
            // learning_review_items.due_at UTC standardıyla yazılır (GetDueReviewsAsync
            // CURRENT_TIMESTAMP = UTC ile karşılaştırır); question_errors/flashcards'taki
            // next_review_at yerel kuralıyla karıştırılmamalıdır.
            var dueUtc = ToUtcText(dueText);
            foreach (var link in links)
            {
                await db.ExecuteAsync(
                    "UPDATE learning_review_items SET is_mastered = $mastered, due_at = $due, " +
                    "interval_days = $interval, updated_at = CURRENT_TIMESTAMP WHERE item_key = $key;",
                    ("$key", link.Text("review_item_key")),
                    ("$mastered", mastered ? 1 : 0),
                    ("$due", dueUtc),
                    ("$interval", Math.Clamp(interval, 1, 365)));
            }
            return;
        }

        await db.ExecuteAsync(
            """
            INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
            VALUES ('question_errors', $id, $open, $due, $interval)
            ON CONFLICT(source_table, source_id) DO UPDATE SET
                is_open = excluded.is_open,
                due_at = excluded.due_at,
                interval_days = excluded.interval_days;
            """,
            ("$id", id),
            ("$open", mastered ? 0 : 1),
            ("$due", dueText),
            ("$interval", Math.Clamp(interval, 1, 365)));
    }

    private static void Validate(WrongQuestionDraft draft)
    {
        if (string.IsNullOrWhiteSpace(draft.QuestionText))
        {
            throw new InvalidOperationException("Soru veya hatırlatma metni zorunlu.");
        }
        if (draft.ReviewIntervalDays is < 1 or > 365)
        {
            throw new InvalidOperationException("Tekrar aralığı 1–365 gün arasında olmalı.");
        }
        NormalizeDifficulty(draft.Difficulty);
        NormalizeResult(draft.IsMastered ? WrongQuestionMetadata.Success : WrongQuestionMetadata.Fail);
    }

    private static string NormalizeResult(string? result) => result switch
    {
        WrongQuestionMetadata.Success or "Başarılı" => WrongQuestionMetadata.Success,
        WrongQuestionMetadata.Partial or "Kısmi" => WrongQuestionMetadata.Partial,
        WrongQuestionMetadata.Fail or "Başarısız" => WrongQuestionMetadata.Fail,
        _ => throw new InvalidOperationException("Tekrar sonucu Başarılı, Kısmi veya Başarısız olmalı.")
    };

    private static string NormalizeDifficulty(string? difficulty)
    {
        if (string.IsNullOrWhiteSpace(difficulty))
        {
            // Sessiz 'normal' varsayılanı uydurma zorluk üretir; zorluk açıkça
            // belirtilmelidir (Validate üzerinden Create/Update'te zorunlu kılınır).
            throw new InvalidOperationException("Zorluk belirtilmeli (Kolay, Orta veya Zor).");
        }
        var normalized = difficulty.Trim().ToLower(new CultureInfo("tr-TR"));
        return normalized switch
        {
            WrongQuestionMetadata.Easy or "kolay" => WrongQuestionMetadata.Easy,
            WrongQuestionMetadata.Normal or "orta" => WrongQuestionMetadata.Normal,
            WrongQuestionMetadata.Hard or "zor" => WrongQuestionMetadata.Hard,
            _ => throw new InvalidOperationException("Zorluk Kolay, Orta veya Zor olmalı.")
        };
    }

    private static int ParseInterval(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed > 0
            ? parsed
            : throw new InvalidOperationException(
                "Kayıtlı tekrar aralığı okunamıyor; kaydı düzenleyip aralığı yeniden girin.");

    private static int RepetitionsFor(int interval)
    {
        for (var i = 0; i < ReviewSchedulingService.Ladder.Length; i++)
        {
            if (ReviewSchedulingService.Ladder[i] == interval) return i;
        }
        return 0;
    }

    private static string NormalizedDue(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            // Sessiz "yarın" varsayılanı yerine açık hata: tekrar tarihi
            // kullanıcı tarafından belirtilmelidir.
            throw new InvalidOperationException("Tekrar tarihi zorunlu; boş bırakılamaz.");
        }
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out var date) ||
            DateTime.TryParse(value, new CultureInfo("tr-TR"), DateTimeStyles.AllowWhiteSpaces, out date))
        {
            return date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
        throw new InvalidOperationException("Geçerli bir tekrar tarihi gir (gg.aa.yyyy ss:dd veya yyyy-MM-dd ss:dd).");
    }

    /// <summary>Yerel zaman metnini learning_review_items.due_at'ın UTC standardına çevirir.</summary>
    private static string ToUtcText(string localDueText)
    {
        if (DateTime.TryParse(localDueText, out var local))
        {
            var utc = DateTime.SpecifyKind(local, DateTimeKind.Local).ToUniversalTime();
            return utc.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        }
        return localDueText;
    }

    private static object NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    private static long? PositiveId(string? value) =>
        long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed) && parsed > 0
            ? parsed
            : null;
}
