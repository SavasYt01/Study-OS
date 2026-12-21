using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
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
    string CreatedAt,
    string? ReviewedBody = null,
    string? SourceUrl = null,
    string? ProviderId = null,
    string? LicenseType = null,
    string? LicenseUrl = null,
    string? Attribution = null,
    string? ContentHash = null,
    bool? StorageAllowed = null,
    bool? RedistributionAllowed = null,
    string? Capabilities = null,
    long? LibraryItemId = null,
    string? ExtractorVersion = null,
    string? GenerationProvider = null,
    string? GenerationModel = null,
    string? GenerationStatus = null,
    string? SecurityStatus = null,
    string? SecurityReport = null,
    string? LicenseConfirmedAt = null)
{
    public bool IsPending => Status == "pending";
    public string EffectiveBody => string.IsNullOrWhiteSpace(ReviewedBody) ? Body : ReviewedBody;
    public bool IsSecurityBlocked => SecurityStatus is "blocked" or "review_required";
    public string StatusLabel => Status switch
    {
        "pending" => "Onay bekliyor",
        "approved" => "Onaylandı",
        "rejected" => "Reddedildi",
        _ => Status
    };
}

/// <summary>Kaynak, lisans, üretici ve güvenlik metadata'sı.</summary>
public sealed record MaterialDraftMetadata(
    string? SourceUrl = null,
    string? ProviderId = null,
    string? LicenseType = "Unknown",
    string? LicenseUrl = null,
    string? Attribution = null,
    string? ContentHash = null,
    bool StorageAllowed = false,
    bool RedistributionAllowed = false,
    SourceCapabilities Capabilities = SourceCapabilities.UserFileImport,
    long? LibraryItemId = null,
    string? ExtractorVersion = null,
    string? GenerationProvider = "offline",
    string? GenerationModel = null,
    string? GenerationStatus = "rule_based",
    UntrustedContentSecurityReport? Security = null,
    string? LicenseConfirmedAt = null);

public sealed record MaterialSourcePageInput(
    int PageNumber,
    string SourceKind = "text",
    string? OcrStatus = "not_required",
    double? OcrConfidence = null,
    string? SourceTextHash = null,
    string? SourceText = null);

public sealed record MaterialCitationInput(
    string SectionId,
    int PageNumber,
    string QuoteText,
    string? SourceTextHash = null);

/// <summary>Faz 10 — materyal onay akışının sonucu.</summary>
public sealed record MaterialReviewResult(MaterialDraft Draft, string Message);

/// <summary>
/// İçerik Merkezi onay akışı. Üretilen metin önce pending taslak olur;
/// kullanıcı açıkça onaylayınca konu notuna eklenir. Onaylanmamış içerik
/// müfredatı veya AI öğretmen bağlamını değiştirmez.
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
    public async Task<long> SaveDraftAsync(
        string kind,
        string title,
        string sourceLabel,
        string body,
        MaterialDraftMetadata? metadata = null,
        IReadOnlyList<MaterialSourcePageInput>? pages = null,
        IReadOnlyList<MaterialCitationInput>? citations = null)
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

        metadata ??= new MaterialDraftMetadata();
        var security = metadata.Security ?? UntrustedContentGuard.Evaluate(body);
        var licenseType = SourceLicensePolicy.NormalizeLicenseType(metadata.LicenseType);
        var hasLicenseConfirmation = SourceLicensePolicy.HasExplicitConfirmation(
            licenseType, metadata.LicenseConfirmedAt);
        (var storageAllowed, var redistributionAllowed) = SourceLicensePolicy.ResolvePermissions(
            licenseType, metadata.StorageAllowed, metadata.RedistributionAllowed, metadata.LicenseConfirmedAt);
        var pageInputs = (pages ?? []).Select(page => ValidatePageInput(page, kind)).ToList();
        var pageLookup = pageInputs.ToDictionary(page => page.PageNumber);
        var citationInputs = (citations ?? [])
            .Select(citation => ValidateCitationInput(citation, pageLookup, kind))
            .ToList();
        return await _repository.ExecuteInTransactionAsync(async db =>
        {
            var id = await db.InsertAsync("material_drafts", new Dictionary<string, object?>
            {
                ["kind"] = kind,
                ["title"] = title.Trim(),
                ["source_label"] = sourceLabel ?? string.Empty,
                ["body"] = body,
                ["status"] = "pending",
                ["created_at"] = Now(),
                ["reviewed_body"] = null,
                ["source_url"] = metadata.SourceUrl ?? string.Empty,
                ["provider_id"] = metadata.ProviderId ?? string.Empty,
                ["license_type"] = licenseType,
                ["license_url"] = metadata.LicenseUrl ?? string.Empty,
                ["attribution"] = metadata.Attribution ?? string.Empty,
                ["content_hash"] = SourceLicensePolicy.NormalizeHash(metadata.ContentHash),
                ["storage_allowed"] = storageAllowed ? 1 : 0,
                ["redistribution_allowed"] = redistributionAllowed ? 1 : 0,
                ["capabilities"] = metadata.Capabilities.ToString(),
                ["library_item_id"] = metadata.LibraryItemId,
                ["extractor_version"] = metadata.ExtractorVersion ?? string.Empty,
                ["generation_provider"] = metadata.GenerationProvider ?? "offline",
                ["generation_model"] = metadata.GenerationModel ?? string.Empty,
                ["generation_status"] = metadata.GenerationStatus ?? "rule_based",
                ["security_status"] = security.Status,
                ["security_report"] = string.Join(" | ", security.Reasons),
                ["license_confirmed_at"] = hasLicenseConfirmation ? metadata.LicenseConfirmedAt!.Trim() : null
            });

            foreach (var page in pageInputs)
            {
                await db.InsertAsync("material_source_pages", new Dictionary<string, object?>
                {
                    ["draft_id"] = id,
                    ["page_number"] = page.PageNumber,
                    ["source_kind"] = page.SourceKind,
                    ["ocr_status"] = page.OcrStatus ?? "not_required",
                    ["ocr_confidence"] = page.OcrConfidence,
                    ["source_text_hash"] = page.SourceTextHash,
                    ["source_text"] = page.SourceText ?? string.Empty
                });
            }

            foreach (var citation in citationInputs)
            {
                await db.InsertAsync("material_citations", new Dictionary<string, object?>
                {
                    ["draft_id"] = id,
                    ["section_id"] = citation.SectionId,
                    ["page_number"] = citation.PageNumber,
                    ["source_text_hash"] = citation.SourceTextHash,
                    ["quote_text"] = citation.QuoteText
                });
            }

            await new LearningActivityService(db).RecordAsync(new LearningActivityRecord(
                "material-draft:" + id, "content", "material_draft_saved",
                SubjectKey: kind, Detail: title.Trim()));
            return id;
        });
    }

    /// <summary>Taslakları duruma göre listeler (varsayılan: onay bekleyenler).</summary>
    public async Task<IReadOnlyList<MaterialDraft>> ListDraftsAsync(string? status = "pending", int take = 50)
    {
        var limit = Math.Clamp(take, 1, 200);
        var rows = status is null
            ? await _repository.QueryAsync(
                "SELECT * FROM material_drafts ORDER BY id DESC LIMIT $take;", ("$take", limit))
            : await _repository.QueryAsync(
                "SELECT * FROM material_drafts WHERE status = $status ORDER BY id DESC LIMIT $take;",
                ("$status", status), ("$take", limit));
        return rows.Select(Map).ToList();
    }

    public async Task<MaterialDraft?> GetAsync(long id)
    {
        var rows = await _repository.QueryAsync(
            "SELECT * FROM material_drafts WHERE id = $id;", ("$id", id));
        return rows.Count == 0 ? null : Map(rows[0]);
    }

    /// <summary>Pending taslağın gövdesini kullanıcı düzenlemesiyle günceller.</summary>
    public async Task<MaterialDraft> UpdateDraftAsync(long id, string reviewedBody)
    {
        var draft = await GetAsync(id) ?? throw new InvalidOperationException("Taslak bulunamadı.");
        if (!draft.IsPending) throw new InvalidOperationException("İşleme alınmış taslak düzenlenemez.");
        if (string.IsNullOrWhiteSpace(reviewedBody)) throw new ArgumentException("Taslak gövdesi boş olamaz.", nameof(reviewedBody));

        var security = UntrustedContentGuard.Evaluate(reviewedBody);
        if (security.IsBlocked)
        {
            throw new InvalidOperationException("Düzenlenen metin güvenlik kontrolünden geçmedi: " +
                                                string.Join(" ", security.Reasons));
        }

        var affected = await _repository.ExecuteAsync(
            """
            UPDATE material_drafts
            SET reviewed_body = $body, security_status = $security, security_report = $report,
                generation_status = CASE
                    WHEN generation_status IN ('ocr_required', 'extraction_incomplete') THEN 'user_edited'
                    ELSE generation_status
                END
            WHERE id = $id AND status = 'pending'
              AND body = $expectedBody AND reviewed_body IS $expectedReviewed;
            """,
            ("$body", reviewedBody), ("$security", security.Status),
            ("$report", string.Join(" | ", security.Reasons)), ("$id", id),
            ("$expectedBody", draft.Body), ("$expectedReviewed", draft.ReviewedBody));
        if (affected == 0)
        {
            throw new InvalidOperationException("Taslak bu arada değiştirildi; düzenleme iptal edildi.");
        }
        return await GetAsync(id) ?? draft;
    }

    /// <summary>
    /// Taslağı onaylar. topicKey verilirse içerik merkezi konu notuna eklenir;
    /// verilmezse taslak yalnızca onaylı olarak saklanır. Güvenlik şüpheli
    /// taslaklar asla onaylanmaz.
    /// </summary>
    public async Task<MaterialReviewResult> ApproveAsync(long id, string? topicKey = null)
    {
        var existing = await GetAsync(id) ?? throw new InvalidOperationException("Taslak bulunamadı.");
        if (!existing.IsPending)
        {
            return new MaterialReviewResult(existing, "Bu taslak zaten işleme alındı.");
        }

        var resolvedTopic = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey.Trim();
        if (resolvedTopic is not null)
        {
            var topic = await _content.GetTopicAsync(resolvedTopic);
            if (topic is null)
            {
                throw new InvalidOperationException(
                    $"'{resolvedTopic}' konusu içerik merkezinde bulunamadı; onaylanan içerik böyle bir konuya bağlanamaz.");
            }
        }

        await _repository.ExecuteInTransactionAsync(async db =>
        {
            // Onay kararını transaction içinde yeniden oku; edit/approve yarışında eski body kullanılmasın.
            var rows = await db.QueryAsync("SELECT * FROM material_drafts WHERE id = $id;", ("$id", id));
            if (rows.Count == 0) throw new InvalidOperationException("Taslak bulunamadı.");
            var draft = Map(rows[0]);
            if (!draft.IsPending) throw new InvalidOperationException("Bu taslak zaten işleme alındı.");
            if (draft.GenerationStatus is "ocr_required" or "extraction_incomplete" &&
                string.IsNullOrWhiteSpace(draft.ReviewedBody))
            {
                throw new InvalidOperationException(
                    $"Taslak durumu '{draft.GenerationStatus}' olduğu için onaylanamaz; önce düzeltilmiş metin gir.");
            }

            var body = draft.EffectiveBody;
            var security = UntrustedContentGuard.Evaluate(body);
            if (security.IsBlocked || draft.IsSecurityBlocked)
            {
                throw new InvalidOperationException(
                    "Taslak prompt-injection/güvenlik kontrolünden geçmedi; onaylanamaz. " +
                    string.Join(" ", security.Reasons));
            }

            var pages = (await GetPagesAsync(db, id)).Select(page => ValidatePageInput(page, draft.Kind)).ToList();
            var pageLookup = pages.ToDictionary(page => page.PageNumber);
            var citations = await GetCitationsAsync(db, id);
            foreach (var citation in citations)
            {
                ValidateCitationInput(citation, pageLookup, draft.Kind);
            }
            if (draft.Kind == "pdf" && !string.IsNullOrWhiteSpace(draft.ContentHash) &&
                string.IsNullOrWhiteSpace(draft.ReviewedBody) && citations.Count == 0)
            {
                throw new InvalidOperationException("PDF taslağında doğrulanmış citation bulunmuyor; onaylanamaz.");
            }

            var approvedNote = resolvedTopic is null ? null : BuildApprovedNote(draft, body, pages);
            var noteSecurity = UntrustedContentGuard.Evaluate(approvedNote);
            if (noteSecurity.IsBlocked)
            {
                throw new InvalidOperationException(
                    "Kaynak metadata'sı dahil onay notu güvenlik kontrolünden geçmedi; onaylanamaz. " +
                    string.Join(" ", noteSecurity.Reasons));
            }

            var affected = await db.ExecuteAsync(
                """
                UPDATE material_drafts
                SET status = 'approved', topic_key = $topic, reviewed_at = $now
                WHERE id = $id AND status = 'pending'
                  AND body = $expectedBody AND reviewed_body IS $expectedReviewed;
                """,
                ("$topic", resolvedTopic), ("$now", Now()), ("$id", id),
                ("$expectedBody", draft.Body), ("$expectedReviewed", draft.ReviewedBody));
            if (affected == 0)
            {
                throw new InvalidOperationException("Taslak bu arada değiştirildi; onay iptal edildi, tekrar dene.");
            }

            if (resolvedTopic is not null)
            {
                await new EducationContentService(db).AppendNoteAsync(resolvedTopic, approvedNote!);
            }

            await new LearningActivityService(db).RecordAsync(new LearningActivityRecord(
                "material-approved:" + id, "content", "material_approved",
                TopicKey: resolvedTopic, SubjectKey: draft.Kind,
                Detail: draft.Title));
        });

        var updated = await GetAsync(id) ?? existing;
        return new MaterialReviewResult(updated,
            resolvedTopic is null
                ? "Taslak onaylandı; içerik merkezi konusuna bağlanmadı."
                : "Taslak onaylandı ve içerik merkezi konu notuna eklendi.");
    }

    /// <summary>Taslağı reddeder; kayıt iz bırakır.</summary>
    public async Task<MaterialReviewResult> RejectAsync(long id)
    {
        var draft = await GetAsync(id) ?? throw new InvalidOperationException("Taslak bulunamadı.");
        if (!draft.IsPending)
        {
            return new MaterialReviewResult(draft, "Bu taslak zaten işleme alındı.");
        }

        var affected = await _repository.ExecuteAsync(
            """
            UPDATE material_drafts SET status = 'rejected', reviewed_at = $now
            WHERE id = $id AND status = 'pending'
              AND body = $expectedBody AND reviewed_body IS $expectedReviewed;
            """,
            ("$now", Now()), ("$id", id),
            ("$expectedBody", draft.Body), ("$expectedReviewed", draft.ReviewedBody));
        if (affected == 0)
        {
            var current = await GetAsync(id);
            if (current is null || !current.IsPending)
            {
                return new MaterialReviewResult(current ?? draft, "Bu taslak zaten işleme alındı.");
            }
            throw new InvalidOperationException("Taslak bu arada değiştirildi; red iptal edildi.");
        }
        var updated = await GetAsync(id) ?? draft;
        return new MaterialReviewResult(updated, "Taslak reddedildi; kalıcı kayda işlenmedi.");
    }

    public Task<IReadOnlyList<MaterialSourcePageInput>> GetPagesAsync(long draftId) =>
        GetPagesAsync(_repository, draftId);

    private static async Task<IReadOnlyList<MaterialSourcePageInput>> GetPagesAsync(
        EntityRepository db,
        long draftId)
    {
        var rows = await db.QueryAsync(
            """
            SELECT page_number, source_kind, ocr_status, ocr_confidence, source_text_hash, source_text
            FROM material_source_pages WHERE draft_id = $id ORDER BY page_number;
            """, ("$id", draftId));
        return rows.Select(row => new MaterialSourcePageInput(
            Convert.ToInt32(row.Number("page_number")), row.Text("source_kind") ?? "text",
            row.Text("ocr_status"), row.Values.TryGetValue("ocr_confidence", out var confidence) && confidence is not null
                ? Convert.ToDouble(confidence) : null,
            row.Text("source_text_hash"), row.Text("source_text"))).ToList();
    }

    public Task<IReadOnlyList<MaterialCitationInput>> GetCitationsAsync(long draftId) =>
        GetCitationsAsync(_repository, draftId);

    private static async Task<IReadOnlyList<MaterialCitationInput>> GetCitationsAsync(
        EntityRepository db,
        long draftId)
    {
        var rows = await db.QueryAsync(
            """
            SELECT section_id, page_number, source_text_hash, quote_text
            FROM material_citations WHERE draft_id = $id ORDER BY id;
            """, ("$id", draftId));
        return rows.Select(row => new MaterialCitationInput(
            row.Text("section_id") ?? string.Empty,
            Convert.ToInt32(row.Number("page_number")),
            row.Text("quote_text") ?? string.Empty,
            row.Text("source_text_hash"))).ToList();
    }

    private static string BuildApprovedNote(
        MaterialDraft draft,
        string body,
        IReadOnlyList<MaterialSourcePageInput> pages)
    {
        var builder = new StringBuilder();
        builder.AppendLine($"[Onaylanan kaynak: {draft.SourceLabel}]");
        if (!string.IsNullOrWhiteSpace(draft.SourceUrl)) builder.AppendLine("Kaynak: " + draft.SourceUrl);
        if (!string.IsNullOrWhiteSpace(draft.LicenseType))
        {
            builder.AppendLine("Lisans: " + draft.LicenseType +
                               (string.IsNullOrWhiteSpace(draft.LicenseUrl) ? "" : " (" + draft.LicenseUrl + ")"));
        }
        if (!string.IsNullOrWhiteSpace(draft.ContentHash)) builder.AppendLine("İçerik SHA-256: " + draft.ContentHash);
        if (pages.Count > 0) builder.AppendLine("Sayfa referansları: " + string.Join(", ", pages.Select(p => p.PageNumber)));
        if (!string.IsNullOrWhiteSpace(draft.GenerationProvider) && draft.GenerationProvider != "offline")
        {
            builder.AppendLine($"AI taslağı: {draft.GenerationProvider} / {draft.GenerationStatus} (kullanıcı tarafından incelendi)");
        }
        builder.AppendLine();
        builder.Append(body);
        return builder.ToString();
    }

    private static MaterialDraft Map(EntityRow row) => new(
        Convert.ToInt64(row.Number("id")),
        row.Text("kind") ?? "text",
        row.Text("title") ?? "",
        row.Text("source_label") ?? "",
        row.Text("body") ?? "",
        row.Text("status") ?? "pending",
        row.Text("topic_key"),
        row.Text("created_at") ?? "",
        row.Text("reviewed_body"),
        row.Text("source_url"),
        row.Text("provider_id"),
        SourceLicensePolicy.NormalizeLicenseType(row.Text("license_type")),
        row.Text("license_url"),
        row.Text("attribution"),
        SourceLicensePolicy.NormalizeHash(row.Text("content_hash")),
        row.Values.ContainsKey("storage_allowed") ? row.Number("storage_allowed") != 0 : null,
        row.Values.ContainsKey("redistribution_allowed") ? row.Number("redistribution_allowed") != 0 : null,
        row.Text("capabilities"),
        row.Values.TryGetValue("library_item_id", out var libraryId) && libraryId is not null
            ? Convert.ToInt64(libraryId) : null,
        row.Text("extractor_version"),
        row.Text("generation_provider"),
        row.Text("generation_model"),
        row.Text("generation_status"),
        row.Text("security_status"),
        row.Text("security_report"),
        row.Text("license_confirmed_at"));

    private static MaterialSourcePageInput ValidatePageInput(
        MaterialSourcePageInput page,
        string kind)
    {
        if (page.PageNumber < 0 || (kind == "pdf" && page.PageNumber == 0))
        {
            throw new ArgumentException("Sayfa numarası geçerli olmalı.", nameof(page));
        }
        var sourceText = page.SourceText ?? string.Empty;
        var computedHash = HashText(sourceText);
        if (!string.IsNullOrWhiteSpace(page.SourceTextHash) &&
            !string.Equals(SourceLicensePolicy.NormalizeHash(page.SourceTextHash), computedHash,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Sayfa source hash'i kaynak metinle eşleşmiyor.", nameof(page));
        }
        return page with { SourceText = sourceText, SourceTextHash = computedHash };
    }

    private static MaterialCitationInput ValidateCitationInput(
        MaterialCitationInput citation,
        IReadOnlyDictionary<int, MaterialSourcePageInput> pages,
        string kind)
    {
        if (citation.PageNumber < 0 || (kind == "pdf" && citation.PageNumber == 0) ||
            string.IsNullOrWhiteSpace(citation.QuoteText))
        {
            throw new ArgumentException("Citation geçerli sayfa ve alıntı metni gerektirir.", nameof(citation));
        }
        if (!pages.TryGetValue(citation.PageNumber, out var page))
        {
            throw new ArgumentException("Citation'da kullanılan sayfa taslakta bulunamadı.", nameof(citation));
        }
        if (!ContainsNormalized(page.SourceText, citation.QuoteText))
        {
            throw new ArgumentException("Citation metni ilgili PDF sayfasında bulunamadı.", nameof(citation));
        }
        var pageHash = page.SourceTextHash ?? HashText(page.SourceText);
        if (!string.IsNullOrWhiteSpace(citation.SourceTextHash) &&
            !string.Equals(SourceLicensePolicy.NormalizeHash(citation.SourceTextHash), pageHash,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Citation source hash'i sayfa hash'iyle eşleşmiyor.", nameof(citation));
        }
        return citation with { SourceTextHash = pageHash };
    }

    private static bool ContainsNormalized(string? source, string quote)
    {
        if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(quote)) return false;
        return Normalize(source).Contains(Normalize(quote), StringComparison.OrdinalIgnoreCase);
    }

    private static string Normalize(string value) =>
        Regex.Replace(value, @"\s+", " ").Trim();

    private static string HashText(string? text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    private static string Now() =>
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
