using System.Globalization;
using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Kütüphane PDF kayıtlarını, okuma konumunu, yer imlerini, sayfa notlarını
/// (undo/redo destekli) ve seçili sayfayı yanlış defterine gönderme akışını yönetir.
/// </summary>
public sealed class PdfAnnotationService
{
    private sealed record UndoEntry(bool WasAdded, PdfAnnotation Annotation);

    private readonly EntityRepository _repository;
    private readonly WrongQuestionService _wrongQuestionService;
    private readonly Stack<UndoEntry> _undoStack = new();
    private readonly Stack<UndoEntry> _redoStack = new();
    private long _stackDocumentId;

    public PdfAnnotationService(EntityRepository repository, WrongQuestionService wrongQuestionService)
    {
        _repository = repository;
        _wrongQuestionService = wrongQuestionService;
    }

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public Task LogErrorAsync(Exception exception, string source) =>
        _repository.LogErrorAsync(exception.Message, source);

    public async Task<IReadOnlyList<PdfLibraryDocument>> ListPdfDocumentsAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT l.id, l.title, l.path_or_url, COALESCE(l.subject_category, '') AS subject_category,
                   COALESCE(s.last_page, 1) AS last_page,
                   COALESCE(s.zoom, 1.0) AS zoom
            FROM library_items l
            LEFT JOIN pdf_reading_state s ON s.library_item_id = l.id
            WHERE lower(l.kind) = 'pdf'
            ORDER BY l.title, l.id;
            """);

        return rows.Select(r =>
        {
            var path = r.Text("path_or_url") ?? "";
            var exists = !string.IsNullOrWhiteSpace(path) &&
                         string.Equals(Path.GetExtension(path), ".pdf", StringComparison.OrdinalIgnoreCase) &&
                         File.Exists(path);
            return new PdfLibraryDocument(
                r.Id,
                r.Text("title") ?? "(PDF)",
                path,
                r.Text("subject_category") ?? "",
                exists,
                Math.Max(1, Convert.ToInt32(r.Number("last_page"))),
                Math.Clamp(r.Number("zoom") <= 0 ? 1.0 : r.Number("zoom"), 0.5, 2.5));
        }).ToList();
    }

    public async Task<long> RegisterPdfAsync(
        string filePath, string? title = null, string? subjectCategory = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        {
            throw new InvalidOperationException("Seçilen PDF dosyası bulunamadı.");
        }
        var fullPath = Path.GetFullPath(filePath);
        if (!string.Equals(Path.GetExtension(fullPath), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Yalnızca .pdf uzantılı dosyalar eklenebilir.");
        }

        var existing = await _repository.QueryAsync(
            "SELECT id FROM library_items WHERE path_or_url = $path AND lower(kind) = 'pdf' LIMIT 1;",
            ("$path", fullPath));
        if (existing.Count > 0) return existing[0].Id;

        var resolvedTitle = string.IsNullOrWhiteSpace(title)
            ? Path.GetFileNameWithoutExtension(fullPath)
            : title.Trim();

        return await _repository.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["title"] = resolvedTitle,
            ["kind"] = "pdf",
            ["path_or_url"] = fullPath,
            ["subject_category"] = string.IsNullOrWhiteSpace(subjectCategory) ? DBNull.Value : subjectCategory.Trim()
        });
    }

    public async Task<PdfReadingState> GetReadingStateAsync(long libraryItemId)
    {
        var rows = await _repository.QueryAsync(
            "SELECT last_page, zoom FROM pdf_reading_state WHERE library_item_id = $id;",
            ("$id", libraryItemId));
        if (rows.Count == 0) return new PdfReadingState(libraryItemId, 1, 1.0);
        return new PdfReadingState(
            libraryItemId,
            Math.Max(1, Convert.ToInt32(rows[0].Number("last_page"))),
            Math.Clamp(rows[0].Number("zoom") <= 0 ? 1.0 : rows[0].Number("zoom"), 0.5, 2.5));
    }

    public Task SaveReadingStateAsync(long libraryItemId, int lastPage, double zoom) =>
        _repository.ExecuteAsync(
            """
            INSERT INTO pdf_reading_state (library_item_id, last_page, zoom, updated_at)
            VALUES ($id, $page, $zoom, CURRENT_TIMESTAMP)
            ON CONFLICT(library_item_id) DO UPDATE SET
                last_page = excluded.last_page,
                zoom = excluded.zoom,
                updated_at = CURRENT_TIMESTAMP;
            """,
            ("$id", libraryItemId),
            ("$page", Math.Max(1, lastPage)),
            ("$zoom", Math.Clamp(zoom, 0.5, 2.5)));

    public async Task<IReadOnlyList<PdfBookmark>> ListBookmarksAsync(long libraryItemId)
    {
        var rows = await _repository.QueryAsync(
            "SELECT id, library_item_id, page, COALESCE(label,'') AS label, created_at FROM pdf_bookmarks WHERE library_item_id = $id ORDER BY page, id;",
            ("$id", libraryItemId));
        return rows.Select(r => new PdfBookmark(
            r.Id,
            Convert.ToInt64(r.Number("library_item_id")),
            Convert.ToInt32(r.Number("page")),
            r.Text("label") ?? "",
            r.Text("created_at") ?? "")).ToList();
    }

    public async Task<bool> ToggleBookmarkAsync(long libraryItemId, int page, string? label = null)
    {
        var existing = await _repository.QueryAsync(
            "SELECT id FROM pdf_bookmarks WHERE library_item_id = $id AND page = $page LIMIT 1;",
            ("$id", libraryItemId), ("$page", page));
        if (existing.Count > 0)
        {
            await _repository.DeleteAsync("pdf_bookmarks", existing[0].Id);
            return false;
        }
        await _repository.InsertAsync("pdf_bookmarks", new Dictionary<string, object?>
        {
            ["library_item_id"] = libraryItemId,
            ["page"] = page,
            ["label"] = string.IsNullOrWhiteSpace(label) ? $"Sayfa {page}" : label.Trim()
        });
        return true;
    }

    public void ResetHistoryForDocument(long libraryItemId)
    {
        if (_stackDocumentId == libraryItemId) return;
        _stackDocumentId = libraryItemId;
        _undoStack.Clear();
        _redoStack.Clear();
    }

    public async Task<IReadOnlyList<PdfAnnotation>> ListAnnotationsAsync(long libraryItemId, int page)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT id, library_item_id, page, kind, COALESCE(color,'#FBBF24') AS color,
                   geometry, text, created_at
            FROM pdf_annotations
            WHERE library_item_id = $id AND page = $page
            ORDER BY id;
            """,
            ("$id", libraryItemId), ("$page", page));
        return rows.Select(MapAnnotation).ToList();
    }

    public async Task<PdfAnnotation> AddAnnotationAsync(
        long libraryItemId,
        int page,
        string kind,
        string color,
        PdfAnnotationGeometry geometry,
        string? text = null)
    {
        ResetHistoryForDocument(libraryItemId);
        var json = geometry.ToJson();
        var id = await _repository.InsertAsync("pdf_annotations", new Dictionary<string, object?>
        {
            ["library_item_id"] = libraryItemId,
            ["page"] = page,
            ["kind"] = kind,
            ["color"] = color,
            ["geometry"] = json,
            ["text"] = string.IsNullOrWhiteSpace(text) ? DBNull.Value : text.Trim()
        });
        var created = new PdfAnnotation(
            id, libraryItemId, page, kind, color, json,
            string.IsNullOrWhiteSpace(text) ? null : text.Trim(),
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        _undoStack.Push(new UndoEntry(true, created));
        _redoStack.Clear();
        return created;
    }

    public async Task DeleteAnnotationAsync(PdfAnnotation annotation)
    {
        ResetHistoryForDocument(annotation.LibraryItemId);
        await _repository.DeleteAsync("pdf_annotations", annotation.Id);
        _undoStack.Push(new UndoEntry(false, annotation));
        _redoStack.Clear();
    }

    public async Task<bool> UndoAsync(long libraryItemId)
    {
        ResetHistoryForDocument(libraryItemId);
        if (_undoStack.Count == 0) return false;
        var entry = _undoStack.Pop();
        if (entry.WasAdded)
        {
            await _repository.DeleteAsync("pdf_annotations", entry.Annotation.Id);
            _redoStack.Push(entry);
        }
        else
        {
            var newId = await ReinsertAnnotationAsync(entry.Annotation);
            _redoStack.Push(entry with { Annotation = entry.Annotation with { Id = newId } });
        }
        return true;
    }

    public async Task<bool> RedoAsync(long libraryItemId)
    {
        ResetHistoryForDocument(libraryItemId);
        if (_redoStack.Count == 0) return false;
        var entry = _redoStack.Pop();
        if (entry.WasAdded)
        {
            var newId = await ReinsertAnnotationAsync(entry.Annotation);
            _undoStack.Push(entry with { Annotation = entry.Annotation with { Id = newId } });
        }
        else
        {
            await _repository.DeleteAsync("pdf_annotations", entry.Annotation.Id);
            _undoStack.Push(entry);
        }
        return true;
    }

    public async Task<long> SendPageImageToWrongBookAsync(
        byte[] pngBytes,
        string pdfTitle,
        int pageNumber,
        long? subjectId,
        long? topicId,
        string questionText,
        string mistakeReason,
        string difficultyLabel = "Orta",
        CancellationToken cancellationToken = default)
    {
        if (pngBytes.Length == 0)
        {
            throw new InvalidOperationException("Aktarılacak sayfa görseli bulunamadı.");
        }

        var tempPng = Path.Combine(Path.GetTempPath(), $"studyos_pdf_crop_{Guid.NewGuid():N}.png");
        try
        {
            await File.WriteAllBytesAsync(tempPng, pngBytes, cancellationToken);
            var text = string.IsNullOrWhiteSpace(questionText)
                ? $"{pdfTitle} — Sayfa {pageNumber} sorusu"
                : questionText.Trim();
            var draft = new WrongQuestionDraft(
                text,
                subjectId,
                topicId,
                string.IsNullOrWhiteSpace(mistakeReason) ? "Bilinmiyor" : mistakeReason,
                "",
                WrongQuestionMetadata.DifficultyValue(difficultyLabel),
                $"{pdfTitle} (s.{pageNumber})",
                DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                1,
                false);
            return await _wrongQuestionService.CreateAsync(draft, tempPng, null, cancellationToken);
        }
        finally
        {
            if (File.Exists(tempPng))
            {
                try { File.Delete(tempPng); }
                catch (IOException) { }
            }
        }
    }

    private Task<long> ReinsertAnnotationAsync(PdfAnnotation annotation) =>
        _repository.InsertAsync("pdf_annotations", new Dictionary<string, object?>
        {
            ["library_item_id"] = annotation.LibraryItemId,
            ["page"] = annotation.Page,
            ["kind"] = annotation.Kind,
            ["color"] = annotation.Color,
            ["geometry"] = annotation.GeometryJson,
            ["text"] = annotation.Text is null ? DBNull.Value : annotation.Text
        });

    private static PdfAnnotation MapAnnotation(EntityRow r) => new(
        r.Id,
        Convert.ToInt64(r.Number("library_item_id")),
        Convert.ToInt32(r.Number("page")),
        r.Text("kind") ?? PdfAnnotationTools.Ink,
        r.Text("color") ?? "#FBBF24",
        r.Text("geometry") ?? "{}",
        r.Text("text"),
        r.Text("created_at") ?? "");
}
