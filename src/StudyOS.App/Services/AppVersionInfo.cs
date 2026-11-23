namespace StudyOS.App.Services;

/// <summary>
/// Tek sürüm kaynağı: StudyOS.App.csproj içindeki &lt;Version&gt; değeri
/// derleme kimliğine yazılır; Ayarlar ve ana pencere buradan okur.
/// </summary>
public static class AppVersionInfo
{
    public static string Current { get; } =
        typeof(AppVersionInfo).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";
}
