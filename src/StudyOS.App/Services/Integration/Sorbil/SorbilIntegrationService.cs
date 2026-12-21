using System.Text.Json;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.Services.Integration.Sorbil;

/// <summary>Sorbil Premium üyelik bilgisi; yalnızca kullanıcı tarafından girilen metadata.
/// Ödeme kartı, parola, çerez veya oturum tokenı saklanmaz; otomatik doğrulama yoktur.</summary>
public sealed record SorbilMembershipInfo(
    string Package = "Sorbil Premium",
    string PackageType = "Yıllık",
    string? StartDate = null,
    string? EndDate = null,
    string? NextRenewalDate = null,
    string Status = "unknown",
    string? LastCheckedAt = null,
    bool IsVerified = false);

/// <summary>
/// Sorbil Merkezi için facade: P22 provider mimarisi üzerinde çalışan Sorbil'e özgü
/// üyelik ayarları, kategori listesi ve resmî bağlantı yardımcıları.
/// Gerçek API senkronizasyonu yoktur; tüm ilerleme manuel olarak girilir.
/// </summary>
public sealed class SorbilIntegrationService(ExternalLearningService external)
{
    public const string ProviderId = "sorbil";
    public const string OfficialHomeUrl = "https://www.sorbil.org/";
    private const string MembershipSettingKey = "sorbil.membership";

    public static readonly IReadOnlyList<string> Categories =
        ["Yabancı Dil", "Yazılım", "Kişisel Gelişim", "Kurumsal"];

    public Task<IReadOnlyList<ExternalCourseItem>> ListCoursesAsync(
        string? category = null, CancellationToken cancellationToken = default) =>
        external.ListCoursesAsync(ProviderId, category, cancellationToken);

    public Task<long> AddCourseAsync(
        string title, string category, string? level, string? url, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Kurs başlığı boş olamaz.", nameof(title));
        if (!Categories.Contains(category, StringComparer.Ordinal))
        {
            throw new ArgumentException("Geçersiz kategori: " + category, nameof(category));
        }
        if (!string.IsNullOrWhiteSpace(url) && !ExternalLearningDefaults.IsValidUrl(url))
        {
            throw new ArgumentException("Kurs bağlantısı geçerli bir http/https adresi olmalı.", nameof(url));
        }
        var key = string.IsNullOrWhiteSpace(url) ? "manual-" + Guid.NewGuid().ToString("N") : NormalizeKey(url);
        return external.AddCourseAsync(
            new ExternalCourseDraft(ProviderId, key, title, category, level, url), cancellationToken);
    }

    public Task<IReadOnlyList<ExternalLearningEventItem>> ListEventsAsync(
        int take = 50, CancellationToken cancellationToken = default) =>
        external.ListEventsAsync(ProviderId, null, take, cancellationToken);

    public Task<long> AddEventAsync(
        long courseId, string activityType, DateTime activityDateUtc, int durationMinutes,
        string? note = null, string completionStatus = "in_progress", CancellationToken cancellationToken = default) =>
        external.AddEventAsync(new ExternalLearningEventDraft(
            courseId, activityType, activityDateUtc.ToUniversalTime().ToString("O"),
            durationMinutes, completionStatus, UserNote: note), cancellationToken);

    public Task<bool> DeleteEventAsync(long id, CancellationToken cancellationToken = default) =>
        external.DeleteEventAsync(id, cancellationToken);

    public Task<ExternalProgressSummary> GetSummaryAsync(CancellationToken cancellationToken = default) =>
        external.GetSummaryAsync(ProviderId, cancellationToken);

    public async Task<SorbilMembershipInfo> GetMembershipAsync(CancellationToken cancellationToken = default)
    {
        var json = await external.GetSettingAsync(MembershipSettingKey, cancellationToken);
        if (string.IsNullOrWhiteSpace(json)) return new SorbilMembershipInfo();
        try
        {
            return JsonSerializer.Deserialize<SorbilMembershipInfo>(json) ?? new SorbilMembershipInfo();
        }
        catch (JsonException)
        {
            return new SorbilMembershipInfo();
        }
    }

    public Task SaveMembershipAsync(SorbilMembershipInfo info, CancellationToken cancellationToken = default)
    {
        // Kullanıcı girdisi otomatik doğrulanmış sayılmaz; ödeme verisi asla saklanmaz.
        var effective = info with { IsVerified = false, LastCheckedAt = DateTime.UtcNow.ToString("O") };
        return external.SetSettingAsync(MembershipSettingKey, JsonSerializer.Serialize(effective), cancellationToken);
    }

    /// <summary>Kurs bağlantısını açmak için resmî URL'yi döner; boş/geçersizse Sorbil ana sayfasını.</summary>
    public string ResolveOpenUrl(string? courseUrl) =>
        ExternalLearningDefaults.IsValidUrl(courseUrl) ? courseUrl! : OfficialHomeUrl;

    private static string NormalizeKey(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var uri))
        {
            return (uri.Host + uri.AbsolutePath).ToLowerInvariant();
        }
        return "manual-" + Guid.NewGuid().ToString("N");
    }
}
