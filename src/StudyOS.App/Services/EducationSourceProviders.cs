using System.Collections.Concurrent;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Bir eğitim kaynağının Study OS içinde hangi işlemler için kullanılabileceğini
/// bildirir. Yetenek yoksa içerik indirme veya yeniden yayımlama varsayılmaz.
/// </summary>
[Flags]
public enum SourceCapabilities
{
    None = 0,
    MetadataOnly = 1,
    OpenLicensedContent = 2,
    UserFileImport = 4,
    OfficialEmbed = 8,
    LinkOnly = 16,
    PermissionRequired = 32
}

public sealed record SourceSearchRequest(
    string Query = "",
    string? Subject = null,
    string? Topic = null,
    string? Level = null,
    int Take = 20,
    SourceCapabilities? RequiredCapabilities = null);

public sealed record SourceSearchItem(
    string SourceId,
    string Title,
    string Url,
    string Description = "",
    string ProviderId = "",
    string Subject = "",
    string Topic = "",
    string Level = "",
    SourceCapabilities Capabilities = SourceCapabilities.LinkOnly,
    string ResourceType = "Lesson",
    string LicenseType = "Unknown",
    string? LicenseUrl = null,
    string? Attribution = null,
    bool IsOfficial = false,
    string? ContentHash = null,
    string Language = "tr",
    string? ProviderName = null,
    string ExamType = "",
    string AccessType = "Unknown",
    bool RequiresLogin = false);

public sealed record SourceSearchResult(
    string ProviderId,
    IReadOnlyList<SourceSearchItem> Items,
    string? Error = null);

public sealed record SourceDetailResult(
    string SourceId,
    string Title,
    string Url,
    SourceCapabilities Capabilities,
    string Description = "",
    string ProviderId = "",
    string Subject = "",
    string Topic = "",
    string Level = "",
    string ResourceType = "Lesson",
    string LicenseType = "Unknown",
    string? LicenseUrl = null,
    string? Attribution = null,
    bool IsOfficial = false,
    string? ContentHash = null,
    string? Error = null,
    string Language = "tr",
    string? ProviderName = null,
    string ExamType = "",
    string AccessType = "Unknown",
    bool RequiresLogin = false);

public sealed record SourceImportRequest(
    string SourceId,
    string? DestinationPath = null,
    string? TopicKey = null);

public sealed record SourceImportResult(
    bool Success,
    string SourceId,
    string? LocalPath = null,
    string? ContentHash = null,
    string Message = "",
    string? Error = null);

/// <summary>Ortak eğitim kaynak sağlayıcı sözleşmesi.</summary>
public interface IEducationSourceProvider
{
    string ProviderId { get; }
    string DisplayName { get; }
    SourceCapabilities Capabilities { get; }

    Task<SourceSearchResult> SearchAsync(
        SourceSearchRequest request,
        CancellationToken cancellationToken = default);

    Task<SourceDetailResult> GetDetailsAsync(
        string sourceId,
        CancellationToken cancellationToken = default);

    Task<SourceImportResult> ImportAsync(
        SourceImportRequest request,
        CancellationToken cancellationToken = default);
}

public sealed record SourceProviderHealth(
    string ProviderId,
    string Status,
    string? LastError = null,
    string? LastCheckedAt = null,
    int? RateLimitRemaining = null);

/// <summary>
/// Sağlayıcıları tek registry'de toplar. Bir sağlayıcının hatası diğerlerinin
/// sonucunu engellemez; hata ilgili sağlayıcının result'ında raporlanır.
/// </summary>
public sealed class EducationSourceProviderRegistry
{
    private readonly ConcurrentDictionary<string, IEducationSourceProvider> _providers =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly ConcurrentDictionary<string, SourceProviderHealth> _health =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly EntityRepository? _repository;

    public EducationSourceProviderRegistry(EntityRepository? repository = null)
    {
        _repository = repository;
    }

    public IReadOnlyList<IEducationSourceProvider> Providers =>
        _providers.Values.OrderBy(p => p.ProviderId, StringComparer.OrdinalIgnoreCase).ToList();

    public void Register(IEducationSourceProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        if (string.IsNullOrWhiteSpace(provider.ProviderId))
        {
            throw new ArgumentException("Sağlayıcı ID boş olamaz.", nameof(provider));
        }

        if (!_providers.TryAdd(provider.ProviderId, provider))
        {
            throw new InvalidOperationException($"'{provider.ProviderId}' sağlayıcısı zaten kayıtlı.");
        }
    }

    public bool Unregister(string providerId)
    {
        var removed = _providers.TryRemove(providerId, out _);
        _health.TryRemove(providerId, out _);
        return removed;
    }

    public IEducationSourceProvider? Get(string providerId) =>
        _providers.TryGetValue(providerId, out var provider) ? provider : null;

    public SourceProviderHealth? GetHealth(string providerId) =>
        _health.TryGetValue(providerId, out var health) ? health : null;

    /// <summary>Bellek içi health yoksa SQLite'daki son durumu yükler.</summary>
    public async Task<SourceProviderHealth?> GetHealthAsync(
        string providerId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (_health.TryGetValue(providerId, out var cached)) return cached;
        if (_repository is null) return null;

        var rows = await _repository.QueryAsync(
            """
            SELECT provider_id, status, last_error, last_checked_at, rate_limit_remaining
            FROM source_provider_health WHERE provider_id = $id;
            """, ("$id", providerId));
        if (rows.Count == 0) return null;
        var row = rows[0];
        var health = new SourceProviderHealth(
            row.Text("provider_id") ?? providerId,
            row.Text("status") ?? "unknown",
            row.Text("last_error"),
            row.Text("last_checked_at"),
            row.Values.TryGetValue("rate_limit_remaining", out var remaining) && remaining is not null
                ? Convert.ToInt32(remaining) : null);
        _health[providerId] = health;
        return health;
    }

    public void RecordHealth(SourceProviderHealth health)
    {
        ArgumentNullException.ThrowIfNull(health);
        _health[health.ProviderId] = health with
        {
            LastCheckedAt = string.IsNullOrWhiteSpace(health.LastCheckedAt)
                ? DateTime.UtcNow.ToString("O")
                : health.LastCheckedAt
        };
    }

    private async Task RecordHealthAsync(SourceProviderHealth health)
    {
        RecordHealth(health);
        if (_repository is null) return;
        var stored = GetHealth(health.ProviderId) ?? health;
        try
        {
            await _repository.ExecuteAsync(
                """
                INSERT INTO source_provider_health
                    (provider_id, status, last_error, last_checked_at, rate_limit_remaining)
                VALUES ($id, $status, $error, $checked, $remaining)
                ON CONFLICT(provider_id) DO UPDATE SET
                    status = excluded.status, last_error = excluded.last_error,
                    last_checked_at = excluded.last_checked_at,
                    rate_limit_remaining = excluded.rate_limit_remaining;
                """,
                ("$id", stored.ProviderId), ("$status", stored.Status), ("$error", stored.LastError),
                ("$checked", stored.LastCheckedAt), ("$remaining", stored.RateLimitRemaining));
        }
        catch
        {
            // Health yazımı ana arama sonucunu bozmaz; bellek içi durum korunur.
        }
    }

    public async Task<IReadOnlyList<SourceSearchResult>> SearchAsync(
        SourceSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        var providers = Providers.Where(provider => request.RequiredCapabilities is null ||
            provider.Capabilities.HasFlag(request.RequiredCapabilities.Value)).ToList();
        var tasks = providers.Select(async provider =>
        {
            try
            {
                var result = await provider.SearchAsync(request, cancellationToken);
                if (request.RequiredCapabilities is not null)
                {
                    result = result with
                    {
                        Items = result.Items.Where(item =>
                            item.Capabilities.HasFlag(request.RequiredCapabilities.Value)).ToList()
                    };
                }
                await RecordHealthAsync(new SourceProviderHealth(
                    provider.ProviderId, string.IsNullOrWhiteSpace(result.Error) ? "healthy" : "degraded",
                    result.Error));
                return result with { ProviderId = provider.ProviderId };
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                var message = $"Sağlayıcı '{provider.ProviderId}' arama hatası: {ex.Message}";
                await RecordHealthAsync(new SourceProviderHealth(provider.ProviderId, "error", message));
                return new SourceSearchResult(provider.ProviderId, [], message);
            }
        });
        return await Task.WhenAll(tasks);
    }

    public async Task<SourceDetailResult> GetDetailsAsync(
        string providerId,
        string sourceId,
        CancellationToken cancellationToken = default)
    {
        var provider = Get(providerId)
            ?? throw new KeyNotFoundException($"'{providerId}' sağlayıcısı kayıtlı değil.");
        try
        {
            var result = await provider.GetDetailsAsync(sourceId, cancellationToken);
            await RecordHealthAsync(new SourceProviderHealth(provider.ProviderId,
                string.IsNullOrWhiteSpace(result.Error) ? "healthy" : "degraded", result.Error));
            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var message = $"Sağlayıcı '{providerId}' detay hatası: {ex.Message}";
            await RecordHealthAsync(new SourceProviderHealth(provider.ProviderId, "error", message));
            return new SourceDetailResult(sourceId, string.Empty, string.Empty,
                provider.Capabilities, Error: message);
        }
    }
}

/// <summary>
/// Doğrulanmış statik metadata/bağlantı listesi için küçük sağlayıcı. İçerik
/// indirme yeteneği yoktur; ImportAsync açıkça başarısız olur.
/// </summary>
public sealed class LinkOnlyEducationSourceProvider : IEducationSourceProvider
{
    private readonly IReadOnlyList<SourceSearchItem> _items;

    public LinkOnlyEducationSourceProvider(
        string providerId,
        string displayName,
        IEnumerable<SourceSearchItem> items,
        SourceCapabilities capabilities = SourceCapabilities.LinkOnly | SourceCapabilities.MetadataOnly)
    {
        ProviderId = string.IsNullOrWhiteSpace(providerId) ? throw new ArgumentException("ProviderId gerekir.", nameof(providerId)) : providerId;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? throw new ArgumentException("DisplayName gerekir.", nameof(displayName)) : displayName;
        Capabilities = capabilities;
        _items = items.Select(item => item with { ProviderId = ProviderId, ProviderName = DisplayName }).ToList();
    }

    public string ProviderId { get; }
    public string DisplayName { get; }
    public SourceCapabilities Capabilities { get; }

    public Task<SourceSearchResult> SearchAsync(
        SourceSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var query = request.Query.Trim();
        var take = Math.Clamp(request.Take, 1, 100);
        var matches = _items.Where(item =>
                (query.Length == 0 || Contains(item.Title, query) || Contains(item.Description, query) || Contains(item.Url, query)) &&
                (string.IsNullOrWhiteSpace(request.Subject) || string.Equals(item.Subject, request.Subject, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(request.Topic) || string.Equals(item.Topic, request.Topic, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(request.Level) || string.Equals(item.Level, request.Level, StringComparison.OrdinalIgnoreCase)) &&
                (request.RequiredCapabilities is null || item.Capabilities.HasFlag(request.RequiredCapabilities.Value)))
            .Take(take)
            .ToList();
        return Task.FromResult(new SourceSearchResult(ProviderId, matches));
    }

    public Task<SourceDetailResult> GetDetailsAsync(
        string sourceId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var item = _items.FirstOrDefault(candidate =>
            string.Equals(candidate.SourceId, sourceId, StringComparison.OrdinalIgnoreCase))
            ?? throw new KeyNotFoundException($"'{sourceId}' kaynağı bulunamadı.");
        return Task.FromResult(ToDetail(item));
    }

    public Task<SourceImportResult> ImportAsync(
        SourceImportRequest request,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(new SourceImportResult(
            false, request.SourceId,
            Error: "Bu sağlayıcı yalnızca metadata/bağlantı sunar; içerik indirme yeteneği yok.",
            Message: "Yalnızca resmî kaynak bağlantısı açılabilir."));
    }

    private static SourceDetailResult ToDetail(SourceSearchItem item) => new(
        item.SourceId, item.Title, item.Url, item.Capabilities, item.Description,
        item.ProviderId, item.Subject, item.Topic, item.Level, item.ResourceType,
        item.LicenseType, item.LicenseUrl, item.Attribution, item.IsOfficial, item.ContentHash,
        Error: null, Language: item.Language, ProviderName: item.ProviderName,
        ExamType: item.ExamType, AccessType: item.AccessType, RequiresLogin: item.RequiresLogin);

    private static bool Contains(string? source, string query) =>
        source?.Contains(query, StringComparison.OrdinalIgnoreCase) == true;
}

/// <summary>Yinelenen kaynak tespiti için kararlı URL/anahtar normalizasyonu.</summary>
public static class EducationSourceDuplicateDetector
{
    public static string StableKey(string providerId, string sourceId) =>
        $"source:{NormalizeToken(providerId)}:{NormalizeToken(sourceId)}";

    public static string NormalizeUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return string.Empty;
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            uri.Scheme is not ("http" or "https")) return url.Trim();

        var builder = new UriBuilder(uri)
        {
            Scheme = uri.Scheme.ToLowerInvariant(),
            Host = uri.Host.ToLowerInvariant(),
            Path = uri.AbsolutePath.TrimEnd('/')
        };
        var queryParts = uri.Query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(part =>
            {
                var key = part.Split('=', 2)[0];
                return !key.StartsWith("utm_", StringComparison.OrdinalIgnoreCase) &&
                       key.ToLowerInvariant() is not ("fbclid" or "gclid" or "mc_cid" or "mc_eid");
            })
            .ToArray();
        builder.Query = string.Join("&", queryParts);
        builder.Fragment = string.Empty;
        return builder.Uri.AbsoluteUri.TrimEnd('/');
    }

    public static bool IsDuplicate(
        SourceSearchItem candidate,
        IEnumerable<SourceSearchItem> existing)
    {
        var candidateUrl = NormalizeUrl(candidate.Url);
        return existing.Any(item =>
            (string.Equals(item.SourceId, candidate.SourceId, StringComparison.OrdinalIgnoreCase) &&
             string.Equals(item.ProviderId, candidate.ProviderId, StringComparison.OrdinalIgnoreCase)) ||
            (!string.IsNullOrWhiteSpace(SourceLicensePolicy.NormalizeHash(candidate.ContentHash)) &&
             string.Equals(SourceLicensePolicy.NormalizeHash(item.ContentHash),
                 SourceLicensePolicy.NormalizeHash(candidate.ContentHash), StringComparison.OrdinalIgnoreCase)) ||
            (!string.IsNullOrWhiteSpace(candidateUrl) &&
             !string.IsNullOrWhiteSpace(NormalizeUrl(item.Url)) &&
             string.Equals(NormalizeUrl(item.Url), candidateUrl, StringComparison.Ordinal)));
    }

    private static string NormalizeToken(string value) =>
        string.IsNullOrWhiteSpace(value) ? string.Empty : Uri.EscapeDataString(value.Trim().ToLowerInvariant());
}
