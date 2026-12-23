using StudyOS.App.Data;

namespace StudyOS.App.Services.Integration;

/// <summary>AI sağlayıcı tercihi ve gizlilik ayarlarının tek çözüm noktası.</summary>
public static class AiProviderPreference
{
    public const string AutoKind = "auto";

    /// <summary>Gemini için ayrı gizlilik onayı anahtarı. CrossProviderConsent'tan bağımsızdır.</summary>
    public const string GeminiPrivacyConsentKey = "ai.gemini.privacy_consent";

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
        if (IsSupportedKind(legacy))
        {
            // Gemini seçili ama ayrı onayı yoksa Groq'a (veya offline'a) düş.
            if (legacy == GeminiTutorProvider.KindName &&
                !await IsGeminiPrivacyConsentAsync(repository))
            {
                var groqKey = await AiSettingsStore.GetAsync(repository, AiSettingsStore.GroqKeyEncKey);
                return !string.IsNullOrWhiteSpace(groqKey)
                    ? GroqTutorProvider.KindName
                    : OfflineTutorProvider.KindName;
            }
            return legacy;
        }

        var primary = await AiSettingsStore.GetAsync(repository, AiSettingsStore.PrimaryProviderKey);
        if (IsSupportedKind(primary) && primary != AutoKind)
        {
            if (primary == GeminiTutorProvider.KindName &&
                !await IsGeminiPrivacyConsentAsync(repository))
            {
                var groqKey = await AiSettingsStore.GetAsync(repository, AiSettingsStore.GroqKeyEncKey);
                return !string.IsNullOrWhiteSpace(groqKey)
                    ? GroqTutorProvider.KindName
                    : OfflineTutorProvider.KindName;
            }
            return primary;
        }

        // Varsayılan bulut tercihi Groq; anahtar yoksa dürüst offline fallback.
        var defaultGroqKey = await AiSettingsStore.GetAsync(repository, AiSettingsStore.GroqKeyEncKey);
        return !string.IsNullOrWhiteSpace(defaultGroqKey)
            ? GroqTutorProvider.KindName
            : OfflineTutorProvider.KindName;
    }

    public static async Task<string> ResolvePrimaryCloudKindAsync(EntityRepository repository)
    {
        var primary = await AiSettingsStore.GetAsync(repository, AiSettingsStore.PrimaryProviderKey);
        if (primary == GeminiTutorProvider.KindName)
        {
            // Gemini ayrı gizlilik onayı olmadan birincil olamaz.
            if (!await IsGeminiPrivacyConsentAsync(repository))
            {
                return GroqTutorProvider.KindName;
            }
            return primary;
        }
        if (primary == GroqTutorProvider.KindName) return primary;
        return GroqTutorProvider.KindName;
    }

    public static async Task<string> ResolveSecondaryCloudKindAsync(
        EntityRepository repository,
        string primaryKind)
    {
        var secondary = await AiSettingsStore.GetAsync(repository, AiSettingsStore.SecondaryProviderKey);
        if (secondary == GeminiTutorProvider.KindName &&
            !await IsGeminiPrivacyConsentAsync(repository))
        {
            // Gemini ayrı gizlilik onayı olmadan ikincil (failover) olamaz;
            // Groq'a düş (primary Groq ise secondaryKind==primaryKind olup failover atlanır).
            return GroqTutorProvider.KindName;
        }
        if (secondary is GroqTutorProvider.KindName or GeminiTutorProvider.KindName &&
            secondary != primaryKind)
        {
            return secondary;
        }
        // Varsayılan ikincil: primary Groq ise Gemini (onay varsa), değilse Groq.
        if (primaryKind == GroqTutorProvider.KindName)
        {
            return await IsGeminiPrivacyConsentAsync(repository)
                ? GeminiTutorProvider.KindName
                : GroqTutorProvider.KindName;
        }
        return GroqTutorProvider.KindName;
    }

    public static async Task<bool> IsFailoverEnabledAsync(EntityRepository repository) =>
        await ReadBoolAsync(repository, AiSettingsStore.FailoverEnabledKey);

    public static async Task<bool> IsCrossProviderConsentAsync(EntityRepository repository) =>
        await ReadBoolAsync(repository, AiSettingsStore.CrossProviderConsentKey);

    /// <summary>Gemini için AYRI gizlilik onayı. CrossProviderConsent'tan bağımsızdır.</summary>
    public static async Task<bool> IsGeminiPrivacyConsentAsync(EntityRepository repository) =>
        await ReadBoolAsync(repository, GeminiPrivacyConsentKey);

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
