using System.Diagnostics;
using System.IO;

namespace StudyOS.App.Services;

/// <summary>Opens only declared library links and common document/media files.</summary>
public static class LibraryResourceOpener
{
    private static readonly IReadOnlyDictionary<string, HashSet<string>> AllowedExtensions =
        new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["pdf"] = new(StringComparer.OrdinalIgnoreCase) { ".pdf" },
            ["note"] = new(StringComparer.OrdinalIgnoreCase) { ".txt", ".md", ".pdf" },
            ["video"] = new(StringComparer.OrdinalIgnoreCase)
            {
                ".mp4", ".m4v", ".mov", ".avi", ".mkv", ".webm", ".wmv"
            }
        };

    public static bool TryOpen(string? kind, string? location, out string message)
    {
        message = string.Empty;
        var target = location?.Trim();
        if (string.IsNullOrWhiteSpace(target))
        {
            message = "Bu kaynakta açılacak bağlantı veya dosya yolu yok.";
            return false;
        }

        if (EducationLinkOpener.IsAllowedUrl(target))
        {
            if (EducationLinkOpener.Open(target)) return true;
            message = "Bağlantı tarayıcıda açılamadı.";
            return false;
        }

        if (!Path.IsPathRooted(target) || !File.Exists(target))
        {
            message = "Dosya bulunamadı. Yolun doğru ve dosyanın erişilebilir olduğunu kontrol et.";
            return false;
        }

        var extension = Path.GetExtension(target);
        if (kind is null || !AllowedExtensions.TryGetValue(kind, out var allowed) || !allowed.Contains(extension))
        {
            message = "Bu kaynak türü için dosya biçimi desteklenmiyor.";
            return false;
        }

        try
        {
            Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            return true;
        }
        catch (Exception)
        {
            message = "Dosya varsayılan uygulamasında açılamadı.";
            return false;
        }
    }
}
