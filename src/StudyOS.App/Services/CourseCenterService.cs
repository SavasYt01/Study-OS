using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Ders Merkezi: kullanıcının kendi dersleri (subjects/topics) üzerine kurulu
/// öğrenme merkezi. Ünite hiyerarşisi için mevcut topics.parent_topic_id
/// kullanılır; yeni ders/konu kaydı oluşturmaz, mevcut veriyi okur ve
/// genişletir. Video/PDF/bağlantılar user_topic_resources tablosunda tutulur.
/// </summary>
public sealed class CourseCenterService(EntityRepository entities)
{
    private readonly EntityRepository _entities = entities ?? throw new ArgumentNullException(nameof(entities));

    // ---------------------------------------------------------------- courses

    public async Task<IReadOnlyList<CourseOverview>> GetCourseOverviewsAsync()
    {
        var subjects = await _entities.QueryAsync(
            "SELECT id, name, category FROM subjects WHERE is_active = 1 ORDER BY sort_order, name;");
        var overviews = new List<CourseOverview>(subjects.Count);

        foreach (var subject in subjects)
        {
            var id = subject.Id;
            var name = subject.Text("name") ?? "";
            var category = subject.Text("category") ?? "";

            var topicRows = await _entities.QueryAsync(
                """
                SELECT COUNT(*) AS total,
                       SUM(CASE WHEN status = 'learned' THEN 1 ELSE 0 END) AS learned,
                       SUM(CASE WHEN status = 'in_progress' THEN 1 ELSE 0 END) AS in_progress,
                       AVG(mastery_percent) AS mastery
                FROM topics WHERE subject_id = @id;
                """,
                ("@id", id));

            var reviewRows = await _entities.QueryAsync(
                """
                SELECT COUNT(*) AS pending FROM question_errors
                WHERE subject_id = @id AND is_mastered = 0;
                """,
                ("@id", id));

            var lastRow = await _entities.QueryAsync(
                "SELECT MAX(started_at) AS last FROM study_sessions WHERE subject_id = @id;",
                ("@id", id));

            var taskRow = await _entities.QueryAsync(
                """
                SELECT title, planned_start FROM study_tasks
                WHERE subject_id = @id AND status = 'planned'
                ORDER BY planned_start LIMIT 1;
                """,
                ("@id", id));

            var total = (int)topicRows.Count > 0 ? (int)topicRows[0].Number("total") : 0;
            var learned = topicRows.Count > 0 ? (int)topicRows[0].Number("learned") : 0;
            var inProgress = topicRows.Count > 0 ? (int)topicRows[0].Number("in_progress") : 0;
            var mastery = topicRows.Count > 0 ? topicRows[0].Number("mastery") : 0;
            var pending = reviewRows.Count > 0 ? (int)reviewRows[0].Number("pending") : 0;
            var last = lastRow.Count > 0 ? lastRow[0].Text("last") : null;
            var taskTitle = taskRow.Count > 0 ? taskRow[0].Text("title") : null;
            var taskDate = taskRow.Count > 0 ? taskRow[0].Text("planned_start") : null;

            overviews.Add(new CourseOverview(
                id, name, category, total, learned, inProgress, pending,
                mastery, last, taskTitle, taskDate));
        }

        return overviews;
    }

    // ----------------------------------------------------------------- detail

    public async Task<CourseDetail> GetCourseDetailAsync(long subjectId)
    {
        var subjectRows = await _entities.QueryAsync(
            "SELECT id, name, category FROM subjects WHERE id = @id;",
            ("@id", subjectId));
        if (subjectRows.Count == 0)
        {
            throw new InvalidOperationException("Ders bulunamadı.");
        }

        var topicRows = await _entities.QueryAsync(
            """
            SELECT id, parent_topic_id, name, status, mastery_percent
            FROM topics WHERE subject_id = @id
            ORDER BY parent_topic_id IS NOT NULL, id;
            """,
            ("@id", subjectId));

        var topics = topicRows.Select(row => new CourseTopicRow(
            row.Id,
            row.Values.TryGetValue("parent_topic_id", out var parent) && parent is not null
                ? Convert.ToInt64(parent)
                : null,
            row.Text("name") ?? "",
            row.Text("status") ?? "not_started",
            row.Number("mastery_percent"))).ToList();

        var resourceRows = await _entities.QueryAsync(
            """
            SELECT r.id, r.kind, r.title, r.url, r.is_completed, r.completed_at,
                   r.library_item_id, CASE
                       WHEN r.library_item_id IS NOT NULL AND li.id IS NULL THEN 1
                       ELSE 0 END AS file_missing
            FROM user_topic_resources r
            LEFT JOIN library_items li ON li.id = r.library_item_id
            WHERE r.topic_id IN (SELECT id FROM topics WHERE subject_id = @id)
            ORDER BY r.topic_id, r.sort_order, r.id;
            """,
            ("@id", subjectId));

        var resources = resourceRows.Select(row => new CourseResourceRow(
            row.Id,
            row.Text("kind") ?? "video",
            row.Text("title") ?? "",
            row.Text("url") ?? "",
            row.Number("is_completed") > 0.5,
            row.Text("completed_at"),
            row.Values.TryGetValue("library_item_id", out var lib) && lib is not null,
            row.Number("file_missing") > 0.5)).ToList();

        var noteRows = await _entities.QueryAsync(
            """
            SELECT n.id, n.resource_row_id, n.timestamp_seconds, n.note, n.created_at
            FROM topic_video_notes n
            JOIN user_topic_resources r ON r.id = n.resource_row_id
            WHERE r.topic_id IN (SELECT id FROM topics WHERE subject_id = @id)
            ORDER BY n.resource_row_id, COALESCE(n.timestamp_seconds, 0), n.id;
            """,
            ("@id", subjectId));

        var notes = noteRows.Select(row =>
        {
            int? timestamp = row.Values.TryGetValue("timestamp_seconds", out var raw) && raw is not null
                ? (int)Convert.ToInt64(raw)
                : null;
            return new CourseVideoNote(
                row.Id,
                Convert.ToInt64(row.Values["resource_row_id"] ?? 0L),
                timestamp,
                row.Text("note") ?? "",
                row.Text("created_at") ?? "");
        }).ToList();

        var total = topics.Count;
        var learned = topics.Count(t => t.Status == "learned");

        return new CourseDetail(subjectId,
            subjectRows[0].Text("name") ?? "",
            subjectRows[0].Text("category") ?? "",
            topics, resources, notes, total, learned);
    }

    // ------------------------------------------------------------ topic CRUD

    /// <summary>Ünite ekler: parent_topic_id NULL olan, alt konu barındıracak üst konu.</summary>
    public async Task<long> AddUnitAsync(long subjectId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ünite adı boş olamaz.", nameof(name));
        }

        return await _entities.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["parent_topic_id"] = DBNull.Value,
            ["name"] = name.Trim(),
            ["status"] = "not_started",
            ["mastery_percent"] = 0
        });
    }

    /// <summary>
    /// Konu ekler. unitId verilirse konu o üniteye bağlanır; verilmezse dersin
    /// doğrudan konusu olur (parent_topic_id NULL).
    /// </summary>
    public async Task<long> AddTopicAsync(long subjectId, string name, long? unitId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Konu adı boş olamaz.", nameof(name));
        }

        if (unitId is { } parent)
        {
            var unitRows = await _entities.QueryAsync(
                "SELECT id FROM topics WHERE id = @id AND subject_id = @subject;",
                ("@id", parent), ("@subject", subjectId));
            if (unitRows.Count == 0)
            {
                throw new InvalidOperationException("Ünite bu derse ait değil.");
            }
        }

        return await _entities.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["parent_topic_id"] = unitId,
            ["name"] = name.Trim(),
            ["status"] = "not_started",
            ["mastery_percent"] = 0
        });
    }

    public async Task SetTopicStatusAsync(long topicId, string status)
    {
        var allowed = new HashSet<string>(StringComparer.Ordinal)
        { "not_started", "in_progress", "needs_review", "learned" };
        if (!allowed.Contains(status))
        {
            throw new ArgumentException("Geçersiz konu durumu.", nameof(status));
        }

        await _entities.UpdateAsync("topics", topicId, new Dictionary<string, object?>
        {
            ["status"] = status
        });
    }

    public async Task RenameTopicAsync(long topicId, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Konu adı boş olamaz.", nameof(name));
        }

        await _entities.UpdateAsync("topics", topicId, new Dictionary<string, object?>
        {
            ["name"] = name.Trim()
        });
    }

    /// <summary>
    /// Konu siler. Üniteler için alt konu varsa silme reddedilir; böylece alt
    /// konular sessizce yetim kalmaz.
    /// </summary>
    public async Task<string?> TryDeleteTopicAsync(long topicId)
    {
        var childRows = await _entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM topics WHERE parent_topic_id = @id;",
            ("@id", topicId));
        if (childRows.Count > 0 && childRows[0].Number("n") > 0)
        {
            return "Bu ünitenin alt konuları var. Önce alt konuları sil veya taşı.";
        }

        await _entities.DeleteAsync("topics", topicId);
        return null;
    }

    // -------------------------------------------------------------- resources

    /// <summary>
    /// YouTube bağlantısı ekler. Video, playlist veya video+playlist kabul eder.
    /// Tanınmayan bağlantılar reddedilir; kullanıcıya nedeni açıkça söylenir.
    /// </summary>
    public async Task<VideoParseResult> AddYouTubeAsync(long topicId, string url, string? title = null)
    {
        var parsed = YouTubeUrlParser.Parse(url);
        if (!parsed.HasAny)
        {
            return VideoParseResult.Fail(
                "Bu bir geçerli YouTube video ya da oynatma listesi bağlantısı değil. " +
                "Örnek: https://www.youtube.com/watch?v=... veya .../playlist?list=...");
        }

        var kind = parsed.VideoId is not null ? "video" : "playlist";
        var normalizedUrl = (parsed.VideoId, parsed.PlaylistId) switch
        {
            ( { } v, { } p) => YouTubeUrlParser.BuildWatchUrlInPlaylist(v, p),
            ( { } v, null) => YouTubeUrlParser.BuildWatchUrl(v),
            _ => YouTubeUrlParser.BuildPlaylistUrl(parsed.PlaylistId!)
        };

        var displayTitle = string.IsNullOrWhiteSpace(title)
            ? $"YouTube {YouTubeUrlParser.Describe(parsed)}"
            : title.Trim();

        var id = await _entities.InsertAsync("user_topic_resources", new Dictionary<string, object?>
        {
            ["topic_id"] = topicId,
            ["resource_id"] = DBNull.Value,
            ["library_item_id"] = DBNull.Value,
            ["kind"] = kind,
            ["title"] = displayTitle,
            ["url"] = normalizedUrl,
            ["sort_order"] = 0,
            ["is_completed"] = 0
        });

        return new VideoParseResult(true,
            YouTubeUrlParser.Describe(parsed) + " eklendi.",
            parsed.VideoId, parsed.PlaylistId, kind, normalizedUrl, displayTitle);
    }

    /// <summary>Genel bağlantı (ders sitesi, makale vb.) ekler.</summary>
    public async Task<VideoParseResult> AddLinkAsync(long topicId, string url, string title)
    {
        if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return VideoParseResult.Fail("Geçerli bir http/https bağlantısı gir.");
        }

        var normalized = uri.ToString();
        await _entities.InsertAsync("user_topic_resources", new Dictionary<string, object?>
        {
            ["topic_id"] = topicId,
            ["resource_id"] = DBNull.Value,
            ["library_item_id"] = DBNull.Value,
            ["kind"] = "link",
            ["title"] = string.IsNullOrWhiteSpace(title) ? uri.Host : title.Trim(),
            ["url"] = normalized,
            ["sort_order"] = 0,
            ["is_completed"] = 0
        });

        return new VideoParseResult(true, "Bağlantı eklendi.", null, null, "link", normalized,
            string.IsNullOrWhiteSpace(title) ? uri.Host : title.Trim());
    }

    /// <summary>Kütüphanedeki bir PDF'i konuya bağlar; dosya yolu kopyalanmaz.</summary>
    public async Task AttachLibraryPdfAsync(long topicId, long libraryItemId, string title)
    {
        var rows = await _entities.QueryAsync(
            "SELECT id FROM library_items WHERE id = @id;",
            ("@id", libraryItemId));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Kütüphane öğesi bulunamadı.");
        }

        await _entities.InsertAsync("user_topic_resources", new Dictionary<string, object?>
        {
            ["topic_id"] = topicId,
            ["resource_id"] = DBNull.Value,
            ["library_item_id"] = libraryItemId,
            ["kind"] = "pdf",
            ["title"] = string.IsNullOrWhiteSpace(title) ? "PDF" : title.Trim(),
            ["url"] = "",
            ["sort_order"] = 0,
            ["is_completed"] = 0
        });
    }

    /// <summary>Kaynak kataloğundaki bir kaydı konuya bağlar.</summary>
    public async Task AttachCatalogResourceAsync(long topicId, long resourceId, string kind, string title)
    {
        var rows = await _entities.QueryAsync(
            "SELECT id FROM resource_catalog WHERE id = @id;",
            ("@id", resourceId));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Kaynak bulunamadı.");
        }

        await _entities.InsertAsync("user_topic_resources", new Dictionary<string, object?>
        {
            ["topic_id"] = topicId,
            ["resource_id"] = resourceId,
            ["library_item_id"] = DBNull.Value,
            ["kind"] = kind is "video" or "playlist" or "pdf" or "note" ? kind : "link",
            ["title"] = title,
            ["url"] = "",
            ["sort_order"] = 0,
            ["is_completed"] = 0
        });
    }

    /// <summary>Kaynağı tamamlandı / devam ediyor olarak işaretler.</summary>
    public async Task SetResourceCompletedAsync(long resourceRowId, bool completed)
    {
        await _entities.UpdateAsync("user_topic_resources", resourceRowId, new Dictionary<string, object?>
        {
            ["is_completed"] = completed ? 1 : 0,
            ["completed_at"] = completed ? DateTime.UtcNow.ToString("o") : DBNull.Value
        });
    }

    public async Task RemoveResourceAsync(long resourceRowId)
    {
        await _entities.DeleteAsync("user_topic_resources", resourceRowId);
    }

    // ------------------------------------------------------------------ notes

    public async Task<long> AddVideoNoteAsync(long resourceRowId, string note, int? timestampSeconds)
    {
        if (string.IsNullOrWhiteSpace(note))
        {
            throw new ArgumentException("Not boş olamaz.", nameof(note));
        }

        if (timestampSeconds is < 0 or > 86_400)
        {
            throw new ArgumentException("Zaman damgası 0 ile 24 saat arasında olmalı.", nameof(timestampSeconds));
        }

        return await _entities.InsertAsync("topic_video_notes", new Dictionary<string, object?>
        {
            ["resource_row_id"] = resourceRowId,
            ["timestamp_seconds"] = timestampSeconds,
            ["note"] = note.Trim()
        });
    }

    public async Task RemoveVideoNoteAsync(long noteId) =>
        await _entities.DeleteAsync("topic_video_notes", noteId);

    // ------------------------------------------------- kütüphane bağlama (Faz 3)

    /// <summary>Konuya bağlanabilecek kütüphane PDF'leri; dosya yolu kopyalanmaz.</summary>
    public async Task<IReadOnlyList<LibraryPdfCandidate>> GetLibraryPdfCandidatesAsync()
    {
        var rows = await _entities.QueryAsync(
            "SELECT id, title FROM library_items WHERE kind = 'pdf' ORDER BY title;");
        return rows.Select(row => new LibraryPdfCandidate(row.Id, row.Text("title") ?? "")).ToList();
    }

    // ----------------------------------------------------- konu görevleri (Faz 4)

    /// <summary>Konunun Planner'daki gerçek görevleri; ikinci bir görev sistemi kurulmaz.</summary>
    public async Task<IReadOnlyList<CourseTaskRow>> GetTopicTasksAsync(long topicId)
    {
        var rows = await _entities.QueryAsync(
            """
            SELECT id, title, status, planned_start, planned_minutes, completed_at
            FROM study_tasks WHERE topic_id = @topic
            ORDER BY status, planned_start, id;
            """,
            ("@topic", topicId));
        return rows.Select(row => new CourseTaskRow(
            row.Id,
            row.Text("title") ?? "",
            row.Text("status") ?? "planned",
            row.Text("planned_start"),
            (int)row.Number("planned_minutes"))).ToList();
    }

    public async Task<long> AddTopicTaskAsync(long subjectId, long topicId, string title, int plannedMinutes)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Görev başlığı boş olamaz.", nameof(title));
        }

        if (plannedMinutes is < 0 or > 480)
        {
            throw new ArgumentException("Tahmini süre 0-480 dakika arasında olmalı.", nameof(plannedMinutes));
        }

        return await _entities.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = title.Trim(),
            ["subject_id"] = subjectId,
            ["topic_id"] = topicId,
            ["planned_start"] = DBNull.Value,
            ["planned_minutes"] = plannedMinutes,
            ["status"] = "planned",
            ["created_at"] = DateTime.UtcNow.ToString("o")
        });
    }

    public async Task CompleteTopicTaskAsync(long taskId)
    {
        var rows = await _entities.QueryAsync(
            "SELECT status FROM study_tasks WHERE id = @id;", ("@id", taskId));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException("Görev bulunamadı.");
        }

        await _entities.UpdateAsync("study_tasks", taskId, new Dictionary<string, object?>
        {
            ["status"] = "done",
            ["completed_at"] = DateTime.UtcNow.ToString("o")
        });
    }

    // ------------------------------------------------- konu test istatistiği (Faz 5)

    /// <summary>
    /// Konunun Soru Merkezi verisi: soru sayısı ve deneme kayıtları. Test
    /// çözümü Soru Merkezi'nde yapılır; burada yalnızca gerçek kayıtlar okunur.
    /// </summary>
    public async Task<TopicQuestionStats> GetTopicQuestionStatsAsync(long subjectId, long topicId)
    {
        var questionRows = await _entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM questions WHERE subject_id = @subject AND topic_id = @topic;",
            ("@subject", subjectId), ("@topic", topicId));

        var attemptRows = await _entities.QueryAsync(
            """
            SELECT COUNT(*) AS total,
                   SUM(CASE WHEN a.is_correct = 1 THEN 1 ELSE 0 END) AS correct
            FROM question_attempts a
            JOIN questions q ON q.id = a.question_id
            WHERE q.subject_id = @subject AND q.topic_id = @topic;
            """,
            ("@subject", subjectId), ("@topic", topicId));

        var wrongRows = await _entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM question_errors WHERE subject_id = @subject AND topic_id = @topic;",
            ("@subject", subjectId), ("@topic", topicId));

        return new TopicQuestionStats(
            questionRows.Count > 0 ? (int)questionRows[0].Number("n") : 0,
            attemptRows.Count > 0 ? (int)attemptRows[0].Number("total") : 0,
            attemptRows.Count > 0 ? (int)attemptRows[0].Number("correct") : 0,
            wrongRows.Count > 0 ? (int)wrongRows[0].Number("n") : 0);
    }
}
