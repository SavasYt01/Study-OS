using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.Services;

/// <summary>Üretilmiş materyal taslağı. Onaylanmadan kalıcı müfredat kaydı olmaz.</summary>
public sealed record MaterialDraft(
    long Id,
    string Kind,
    string Title,
    string SourceLabel,
    string Body,
    string Status,
    string? TopicKey,
    string CreatedAt)
{
    public bool IsPending => Status == "pending";
    public string StatusLabel => Status switch
    {
        "pending" => "Onay bekliyor",
        "approved" => "Onaylandı",
        "rejected" => "Reddedildi",
        _ => Status
    };
}

/// <summary>Faz 10 — materyal onay akışının sonucu.</summary>
public sealed record MaterialReviewResult(MaterialDraft Draft, string Message);

/// <summary>
/// Faz 10 — İçerik Merkezi onay akışı.
///
/// Kural tabanlı üretim sonucu doğrudan kalıcı olmaz: önce taslak olarak
/// saklanır, öğrenci onaylayınca (isteğe bağlı bir konuya bağlanarak) içerik
/// merkezi kaydına dönüşür. Reddedilen taslaklar da iz bırakır.
/// </summary>
public sealed class MaterialReviewService
{
    public const string LimitsNotice =
        "Üretim kural tabanlıdır ve doğrulanmış kaynak değildir. OCR yoktur: taranmış PDF'lerde metin çıkarılamaz. " +
        "Video altyazı işlenemez; yalnızca metin/dosya girdisi kullanılabilir.";

    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;
    private readonly LearningActivityService _activities;

    public MaterialReviewService(EntityRepository repository)
    {
        _repository = repository;
        _content = new EducationContentService(repository);
        _activities = new LearningActivityService(repository);
    }

    /// <summary>Üretilen materyali onay bekleyen taslak olarak kaydeder.</summary>
    public async Task<long> SaveDraftAsync(string kind, string title, string sourceLabel, string body)
    {
        if (kind is not ("text" or "pdf"))
        {
            throw new ArgumentException("Taslak türü 'text' veya 'pdf' olmalı.", nameof(kind));
        }
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Materyal başlığı boş olamaz.", nameof(title));
        }
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new ArgumentException("Materyal içeriği boş olamaz.", nameof(body));
        }

        var id = await _repository.InsertAsync("material_drafts", new Dictionary<string, object?>
        {
            ["kind"] = kind,
            ["title"] = title.Trim(),
            ["source_label"] = sourceLabel ?? "",
            ["body"] = body,
            ["status"] = "pending",
            ["created_at"] = Now()
        });

        await _activities.RecordAsync(new LearningActivityRecord(
            "material-draft:" + id, "content", "material_draft_saved",
            SubjectKey: kind, Detail: title.Trim()));
        return id;
    }

    /// <summary>Taslakları duruma göre listeler (varsayılan: onay bekleyenler).</summary>
    public async Task<IReadOnlyList<MaterialDraft>> ListDraftsAsync(string? status = "pending", int take = 50)
    {
        var limit = Math.Clamp(take, 1, 200);
        var rows = status is null
            ? await _repository.QueryAsync(
                """
                SELECT id, kind, title, source_label, body, status, topic_key, created_at
                FROM material_drafts ORDER BY id DESC LIMIT $take;
                """, ("$take", limit))
            : await _repository.QueryAsync(
                """
                SELECT id, kind, title, source_label, body, status, topic_key, created_at
                FROM material_drafts WHERE status = $status ORDER BY id DESC LIMIT $take;
                """, ("$status", status), ("$take", limit));

        return rows.Select(Map).ToList();
    }

    public async Task<MaterialDraft?> GetAsync(long id)
    {
        var rows = await _repository.QueryAsync(
            """
            SELECT id, kind, title, source_label, body, status, topic_key, created_at
            FROM material_drafts WHERE id = $id;
            """, ("$id", id));
        return rows.Count == 0 ? null : Map(rows[0]);
    }

    /// <summary>
    /// Taslağı onaylar. topicKey verilirse içerik merkezi konu notuna yazılır
    /// (müfredata bağlama); verilmezse taslak yalnızca onaylı olarak saklanır.
    /// </summary>
    public async Task<MaterialReviewResult> ApproveAsync(long id, string? topicKey = null)
    {
        var draft = await GetAsync(id)
            ?? throw new InvalidOperationException("Taslak bulunamadı.");
        if (!draft.IsPending)
        {
            return new MaterialReviewResult(draft, "Bu taslak zaten işleme alındı.");
        }

        var resolvedTopic = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey!.Trim();
        if (resolvedTopic is not null)
        {
            var topic = await _content.GetTopicAsync(resolvedTopic);
            if (topic is null)
            {
                throw new InvalidOperationException(
                    $"'{resolvedTopic}' konusu içerik merkezinde bulunamadı; onaylanan içerik böyle bir konuya bağlanamaz.");
            }
        }

        await _repository.ExecuteAsync(
            """
            UPDATE material_drafts
            SET status = 'approved', topic_key = $topic, reviewed_at = $now
            WHERE id = $id AND status = 'pending';
            """,
            ("$topic", resolvedTopic), ("$now", Now()), ("$id", id));

        if (resolvedTopic is not null)
        {
            // Müfredata bağlama: onaylı içerik konu notuna yazılır.
            await _content.SaveNoteAsync(resolvedTopic,
                $"[Otomatik kaynak: {draft.SourceLabel}]\n{draft.Body}");
        }

        await _activities.RecordAsync(new LearningActivityRecord(
            "material-approved:" + id, "content", "material_approved",
            TopicKey: resolvedTopic, SubjectKey: draft.Kind,
            Detail: draft.Title));

        var updated = await GetAsync(id) ?? draft;
        return new MaterialReviewResult(updated,
            resolvedTopic is null
                ? "Taslak onaylandı; içerik merkezi konusuna bağlanmadı."
                : "Taslak onaylandı ve içerik merkezi konu notuna işlendi.");
    }

    /// <summary>Taslağı reddeder; kayıt iz bırakır.</summary>
    public async Task<MaterialReviewResult> RejectAsync(long id)
    {
        var draft = await GetAsync(id)
            ?? throw new InvalidOperationException("Taslak bulunamadı.");
        if (!draft.IsPending)
        {
            return new MaterialReviewResult(draft, "Bu taslak zaten işleme alındı.");
        }

        await _repository.ExecuteAsync(
            "UPDATE material_drafts SET status = 'rejected', reviewed_at = $now WHERE id = $id AND status = 'pending';",
            ("$now", Now()), ("$id", id));

        var updated = await GetAsync(id) ?? draft;
        return new MaterialReviewResult(updated, "Taslak reddedildi; kalıcı kayda işlenmedi.");
    }

    private static MaterialDraft Map(EntityRow row) => new(
        Convert.ToInt64(row.Number("id")),
        row.Text("kind") ?? "text",
        row.Text("title") ?? "",
        row.Text("source_label") ?? "",
        row.Text("body") ?? "",
        row.Text("status") ?? "pending",
        row.Text("topic_key"),
        row.Text("created_at") ?? "");

    private static string Now() =>
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
