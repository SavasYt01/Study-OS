namespace StudyOS.App.Services;

/// <summary>Lisans ve kullanım izni kararlarını tek yerde fail-closed uygular.</summary>
public static class SourceLicensePolicy
{
    public static string NormalizeLicenseType(string? licenseType) =>
        string.IsNullOrWhiteSpace(licenseType) ? "Unknown" : licenseType.Trim();

    public static string NormalizeHash(string? contentHash) =>
        string.IsNullOrWhiteSpace(contentHash) ? string.Empty : contentHash.Trim();

    public static bool HasExplicitConfirmation(string? licenseType, string? confirmedAt) =>
        !string.Equals(NormalizeLicenseType(licenseType), "Unknown", StringComparison.OrdinalIgnoreCase) &&
        !string.IsNullOrWhiteSpace(confirmedAt);

    public static (bool StorageAllowed, bool RedistributionAllowed) ResolvePermissions(
        string? licenseType,
        bool storageAllowed,
        bool redistributionAllowed,
        string? confirmedAt)
    {
        if (!HasExplicitConfirmation(licenseType, confirmedAt)) return (false, false);
        return (storageAllowed, redistributionAllowed);
    }
}
