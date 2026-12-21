using System.Runtime.CompilerServices;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Kaynağın kullanım ve saklama izinlerini açıkça tutan metadata.</summary>
public sealed record SourceLicenseMetadata(
    string LicenseType = "Unknown",
    string? LicenseUrl = null,
    string? Attribution = null,
    bool StorageAllowed = false,
    bool RedistributionAllowed = false,
    string? SourceUrl = null,
    string? ProviderId = null,
    string? ContentHash = null,
    SourceCapabilities? Capabilities = null,
    string? LicenseConfirmedAt = null);

public sealed record SourceRegistrationResult(
    long ResourceId,
    string StableKey,
    bool IsDuplicate,
    string? Message = null);

/// <summary>
/// Sağlayıcı metadata'sını mevcut resource_catalog yapısına ekler. Duplicate
/// kontrolü, insert ve konu bağlantısı tek transaction'dadır. Bilinmeyen lisans
/// veya eksik açık onay saklama/yeniden dağıtım izni vermez.
/// </summary>
public sealed class EducationSourceCatalogService(EntityRepository repository)
{
    private static readonly ConditionalWeakTable<EntityRepository, SemaphoreSlim> RegistrationLocks = new();

    private static SemaphoreSlim GetRegistrationLock(EntityRepository repository) =>
        RegistrationLocks.GetValue(repository, _ => new SemaphoreSlim(1, 1));

    public Task<SourceRegistrationResult> RegisterAsync(
        SourceSearchItem item,
        string? topicKey = null,
        CancellationToken cancellationToken = default) =>
        RegisterCoreAsync(item, null, topicKey, cancellationToken);

    public Task<SourceRegistrationResult> RegisterAsync(
        SourceSearchItem item,
        SourceLicenseMetadata license,
        string? topicKey = null,
        CancellationToken cancellationToken = default) =>
        RegisterCoreAsync(item, license, topicKey, cancellationToken);

    public Task<SourceRegistrationResult> RegisterAsync(
        SourceDetailResult detail,
        string? topicKey = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(detail);
        if (!string.IsNullOrWhiteSpace(detail.Error))
        {
            throw new InvalidOperationException(detail.Error);
        }

        return RegisterCoreAsync(new SourceSearchItem(
            detail.SourceId, detail.Title, detail.Url, detail.Description, detail.ProviderId,
            detail.Subject, detail.Topic, detail.Level, detail.Capabilities, detail.ResourceType,
            detail.LicenseType, detail.LicenseUrl, detail.Attribution, detail.IsOfficial,
            detail.ContentHash, detail.Language, detail.ProviderName,
            detail.ExamType, detail.AccessType, detail.RequiresLogin), null, topicKey, cancellationToken);
    }

    private async Task<SourceRegistrationResult> RegisterCoreAsync(
        SourceSearchItem item,
        SourceLicenseMetadata? license,
        string? topicKey,
        CancellationToken cancellationToken)
    {
        var registrationLock = GetRegistrationLock(repository);
        await registrationLock.WaitAsync(cancellationToken);
        try
        {
            try
            {
                return await RegisterCoreLockedAsync(item, license, topicKey, cancellationToken);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19 &&
                ex.Message.Contains("resource_catalog.stable_key", StringComparison.OrdinalIgnoreCase))
            {
                // Başka bir connection aynı stable key'i eklediyse mevcut kaydı duplicate olarak oku.
                return await RegisterCoreLockedAsync(item, license, topicKey, cancellationToken);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 517)
            {
                // SQLITE_BUSY_SNAPSHOT: kısa bekleme sonrası duplicate/insert akışını yeniden dene.
                await Task.Delay(50, cancellationToken);
                return await RegisterCoreLockedAsync(item, license, topicKey, cancellationToken);
            }
        }
        finally
        {
            registrationLock.Release();
        }
    }

    private async Task<SourceRegistrationResult> RegisterCoreLockedAsync(
        SourceSearchItem item,
        SourceLicenseMetadata? license,
        string? topicKey,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        Validate(item.SourceId, item.Title, item.Url, nameof(item));
        cancellationToken.ThrowIfCancellationRequested();
        topicKey = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey.Trim();
        if (string.IsNullOrWhiteSpace(item.ProviderId)) item = item with { ProviderId = "unknown" };

        var effectiveLicense = license ?? new SourceLicenseMetadata(
            item.LicenseType, item.LicenseUrl, item.Attribution, false, false,
            item.Url, item.ProviderId, item.ContentHash, item.Capabilities);
        item = item with
        {
            ProviderId = string.IsNullOrWhiteSpace(effectiveLicense.ProviderId)
                ? item.ProviderId : effectiveLicense.ProviderId.Trim(),
            ProviderName = string.IsNullOrWhiteSpace(item.ProviderName)
                ? item.ProviderId : item.ProviderName.Trim(),
            LicenseType = SourceLicensePolicy.NormalizeLicenseType(effectiveLicense.LicenseType),
            LicenseUrl = effectiveLicense.LicenseUrl,
            Attribution = effectiveLicense.Attribution,
            ContentHash = SourceLicensePolicy.NormalizeHash(effectiveLicense.ContentHash ?? item.ContentHash),
            Capabilities = effectiveLicense.Capabilities ?? item.Capabilities
        };

        var hasExplicitLicenseConfirmation = SourceLicensePolicy.HasExplicitConfirmation(
            item.LicenseType, effectiveLicense.LicenseConfirmedAt);
        (var storageAllowed, var redistributionAllowed) = SourceLicensePolicy.ResolvePermissions(
            item.LicenseType, effectiveLicense.StorageAllowed, effectiveLicense.RedistributionAllowed,
            effectiveLicense.LicenseConfirmedAt);
        var stableKey = EducationSourceDuplicateDetector.StableKey(item.ProviderId, item.SourceId);

        return await repository.ExecuteInTransactionAsync(async db =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            var duplicates = await FindDuplicateResourceIdsAsync(db, item, cancellationToken);
            if (duplicates.Count > 1)
            {
                throw new InvalidOperationException("Birden fazla eşleşen kaynak bulundu; otomatik birleştirme yapılmadı.");
            }
            if (duplicates.Count == 1)
            {
                var existing = await db.QueryAsync(
                    "SELECT stable_key FROM resource_catalog WHERE id = $id;", ("$id", duplicates[0]));
                var existingKey = existing.Count == 0 ? stableKey : existing[0].Text("stable_key") ?? stableKey;
                if (!string.IsNullOrWhiteSpace(topicKey))
                {
                    await AttachToTopicAsync(db, duplicates[0], topicKey, cancellationToken);
                }
                return new SourceRegistrationResult(duplicates[0], existingKey, true,
                    "Aynı sağlayıcı/kaynak veya normalized URL zaten katalogda.");
            }

            await EnsureTopicAsync(db, topicKey, cancellationToken);
            var resourceId = await db.InsertAsync("resource_catalog", new Dictionary<string, object?>
            {
                ["stable_key"] = stableKey,
                ["title"] = item.Title.Trim(),
                ["description"] = item.Description ?? string.Empty,
                ["provider"] = string.IsNullOrWhiteSpace(item.ProviderName) ? item.ProviderId : item.ProviderName,
                ["url"] = item.Url.Trim(),
                ["subject"] = item.Subject ?? string.Empty,
                ["topic"] = item.Topic ?? string.Empty,
                ["exam_type"] = item.ExamType ?? string.Empty,
                ["language"] = string.IsNullOrWhiteSpace(item.Language) ? "tr" : item.Language,
                ["cefr_level"] = string.IsNullOrWhiteSpace(item.Level) ? null : item.Level,
                ["resource_type"] = string.IsNullOrWhiteSpace(item.ResourceType) ? "Lesson" : item.ResourceType,
                ["access_type"] = string.IsNullOrWhiteSpace(item.AccessType) ? "Unknown" : item.AccessType,
                ["requires_login"] = item.RequiresLogin ? 1 : 0,
                ["license_type"] = item.LicenseType,
                ["attribution"] = item.Attribution ?? string.Empty,
                ["content_mode"] = ContentMode(item.Capabilities),
                ["is_official"] = item.IsOfficial ? 1 : 0,
                ["last_verified_at"] = null,
                ["verification_status"] = "Doğrulanmadı",
                ["notes"] = "P22-01 kaynak kaydı. Bilinmeyen lisans/izin yeniden dağıtım hakkı vermez.",
                ["sort_order"] = 0,
                ["license_url"] = item.LicenseUrl ?? string.Empty,
                ["content_hash"] = item.ContentHash ?? string.Empty,
                ["storage_allowed"] = storageAllowed ? 1 : 0,
                ["redistribution_allowed"] = redistributionAllowed ? 1 : 0,
                ["provider_id"] = item.ProviderId,
                ["capabilities"] = item.Capabilities.ToString(),
                ["license_confirmed_at"] = hasExplicitLicenseConfirmation ? effectiveLicense.LicenseConfirmedAt!.Trim() : null
            });

            if (!string.IsNullOrWhiteSpace(topicKey))
            {
                await AttachToTopicAsync(db, resourceId, topicKey, cancellationToken);
            }
            return new SourceRegistrationResult(resourceId, stableKey, false);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<long>> FindDuplicateResourceIdsAsync(
        SourceSearchItem candidate,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        cancellationToken.ThrowIfCancellationRequested();
        return await FindDuplicateResourceIdsAsync(repository, candidate, cancellationToken);
    }

    private static async Task<IReadOnlyList<long>> FindDuplicateResourceIdsAsync(
        EntityRepository db,
        SourceSearchItem candidate,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var stableKey = EducationSourceDuplicateDetector.StableKey(
            string.IsNullOrWhiteSpace(candidate.ProviderId) ? "unknown" : candidate.ProviderId,
            candidate.SourceId);
        var rows = await db.QueryAsync(
            "SELECT id, stable_key, url, content_hash FROM resource_catalog;");
        var normalizedUrl = EducationSourceDuplicateDetector.NormalizeUrl(candidate.Url);
        var hash = SourceLicensePolicy.NormalizeHash(candidate.ContentHash);

        return rows.Where(row =>
                string.Equals(row.Text("stable_key"), stableKey, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrWhiteSpace(hash) &&
                 string.Equals(SourceLicensePolicy.NormalizeHash(row.Text("content_hash")), hash,
                     StringComparison.OrdinalIgnoreCase)) ||
                (!string.IsNullOrWhiteSpace(normalizedUrl) &&
                 string.Equals(EducationSourceDuplicateDetector.NormalizeUrl(row.Text("url")), normalizedUrl,
                     StringComparison.Ordinal)))
            .Select(row => row.Id)
            .Distinct()
            .ToList();
    }

    public async Task AttachToTopicAsync(
        long resourceId,
        string topicKey,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(topicKey)) throw new ArgumentException("Konu anahtarı boş olamaz.", nameof(topicKey));
        await AttachToTopicAsync(repository, resourceId, topicKey.Trim(), cancellationToken);
    }

    private static async Task AttachToTopicAsync(
        EntityRepository db,
        long resourceId,
        string topicKey,
        CancellationToken cancellationToken)
    {
        if (resourceId <= 0) throw new ArgumentOutOfRangeException(nameof(resourceId));
        if (string.IsNullOrWhiteSpace(topicKey)) throw new ArgumentException("Konu anahtarı boş olamaz.", nameof(topicKey));
        topicKey = topicKey.Trim();
        await EnsureTopicAsync(db, topicKey, cancellationToken);
        var resource = await db.QueryAsync(
            "SELECT id FROM resource_catalog WHERE id = $id;", ("$id", resourceId));
        if (resource.Count == 0) throw new KeyNotFoundException("Kaynak katalogda bulunamadı.");

        await db.ExecuteAsync(
            """
            INSERT OR IGNORE INTO resource_topic_links (topic_key, resource_id, sort_order)
            VALUES ($topic, $resource, 0);
            """,
            ("$topic", topicKey), ("$resource", resourceId));
    }

    private static async Task EnsureTopicAsync(
        EntityRepository db,
        string? topicKey,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(topicKey)) return;
        cancellationToken.ThrowIfCancellationRequested();
        var rows = await db.QueryAsync(
            "SELECT stable_key FROM content_topics WHERE stable_key = $key;", ("$key", topicKey.Trim()));
        if (rows.Count == 0)
        {
            throw new InvalidOperationException($"'{topicKey}' konusu içerik merkezinde bulunamadı.");
        }
    }

    private static string ContentMode(SourceCapabilities capabilities)
    {
        if (capabilities.HasFlag(SourceCapabilities.OpenLicensedContent)) return "OpenLicensedContent";
        if (capabilities.HasFlag(SourceCapabilities.UserFileImport)) return "UserFileImport";
        if (capabilities.HasFlag(SourceCapabilities.OfficialEmbed)) return "OfficialEmbed";
        return "LinkOnly";
    }

    private static void Validate(string sourceId, string title, string url, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(sourceId)) throw new ArgumentException("Kaynak ID boş olamaz.", parameterName);
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Kaynak başlığı boş olamaz.", parameterName);
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
        {
            throw new ArgumentException("Yalnızca geçerli HTTP/HTTPS kaynak bağlantısı kaydedilebilir.", parameterName);
        }
    }
}
