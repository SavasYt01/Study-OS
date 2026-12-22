using StudyOS.App.Data;

namespace StudyOS.App.Services.Integration;

/// <summary>AI sağlayıcı tercihi ve gizlilik ayarlarının tek çözüm noktası.</summary>
public static class AiProviderPreference
{
    public const string AutoKind = "auto";

    public static bool IsSupportedKind(string? kind) => kind is
        OfflineTutorProvider.KindName or
        OllamaTutorProvider.KindName or
        ExternalTutorProvider.KindName or
        GroqTutorProvider.KindName or
        GeminiTutorProvider.KindName or
        AutoKind;

    /// <summary>Kullanıcının seçtiği modu veya geriye dönük tercihi döndürür.</summary>
    public static async Task<string> ResolvePreferredKindAsync(EntityRepository repository)
    {
        var legacy = await AiSettingsStore.GetAsync(repository, AiSettingsStore.ProviderKey);
        if (IsSupportedKind(legacy)) return legacy;

        var primary = await AiSettingsStore.GetAsync(repository, AiSettingsStore.PrimaryProviderKey);
        if (IsSupportedKind(primary) && primary != AutoKind) return primary;

        // Varsayılan bulut tercihi Groq; anahtar yoksa dürüst offline fallback.
        var groqKey = await AiSettingsStore.GetAsync(repository, AiSettingsStore.GroqKeyEncKey);
        return !string.IsNullOrWhiteSpace(groqKey)
            ? GroqTutorProvider.KindName
            : OfflineTutorProvider.KindName;
    }

    public static async Task<string> ResolvePrimaryCloudKindAsync(EntityRepository repository)
    {
        var primary = await AiSettingsStore.GetAsync(repository, AiSettingsStore.PrimaryProviderKey);
        if (primary is GroqTutorProvider.KindName or GeminiTutorProvider.KindName) return primary;
        return GroqTutorProvider.KindName;
    }

    public static async Task<string> ResolveSecondaryCloudKindAsync(
        EntityRepository repository,
        string primaryKind)
    {
        var secondary = await AiSettingsStore.GetAsync(repository, AiSettingsStore.SecondaryProviderKey);
        if (secondary is GroqTutorProvider.KindName or GeminiTutorProvider.KindName &&
            secondary != primaryKind)
        {
            return secondary;
        }
        return primaryKind == GroqTutorProvider.KindName
            ? GeminiTutorProvider.KindName
            : GroqTutorProvider.KindName;
    }

    public static async Task<bool> IsFailoverEnabledAsync(EntityRepository repository) =>
        await ReadBoolAsync(repository, AiSettingsStore.FailoverEnabledKey);

    public static async Task<bool> IsCrossProviderConsentAsync(EntityRepository repository) =>
        await ReadBoolAsync(repository, AiSettingsStore.CrossProviderConsentKey);

    public static async Task<bool> IsLearningContextSharingAllowedAsync(EntityRepository repository) =>
        await ReadBoolAsync(repository, AiSettingsStore.ShareLearningContextKey);

    private static async Task<bool> ReadBoolAsync(EntityRepository repository, string key)
    {
        var value = await AiSettingsStore.GetAsync(repository, key);
        return bool.TryParse(value, out var parsed)
            ? parsed
            : value == "1";
    }
}
