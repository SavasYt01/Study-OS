using System.Globalization;
using System.IO;

namespace StudyOS.App.Services;

/// <summary>
/// Yanlış soru görsellerini veritabanı dışında, kullanıcıya ait uygulama
/// klasöründe tutar. Veritabanına yalnızca köke göreli yol yazılır; mutlak yol
/// yazılmaz. Uzantı ve dosya imzası birlikte doğrulanır, böylece yanlış
/// uzantılı veya desteklenmeyen dosyalar kopyalanmaz.
/// </summary>
public sealed class AttachmentStorageService
{
    public const long MaxFileSizeBytes = 10L * 1024 * 1024;

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];

    public AttachmentStorageService(string? rootDirectory = null)
    {
        RootDirectory = string.IsNullOrWhiteSpace(rootDirectory)
            ? BuildDefaultRoot()
            : Path.GetFullPath(rootDirectory);
    }

    /// <summary>Görsellerin tutulduğu kök; testlerde geçici dizin enjekte edilir.</summary>
    public string RootDirectory { get; }

    private static string BuildDefaultRoot()
    {
        // UI duman testleri üretim eklerine dokunmadan çalışabilsin diye açık
        // bir geçersiz kılma yolu desteklenir; varsayılan üretim yolu değişmez.
        var overridePath = Environment.GetEnvironmentVariable("STUDYOS_ATTACHMENTS_PATH");
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            return Path.GetFullPath(overridePath);
        }

        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StudyOS",
            "attachments",
            "questions");
    }

    /// <summary>
    /// Kaynak dosyayı doğrular ve soruya ait klasöre kopyalar. Dönen değer
    /// veritabanına yazılacak göreli yoldur (ör. <c>12/ab12...png</c>).
    /// </summary>
    public async Task<string> SaveAsync(
        long errorId, string sourcePath, CancellationToken cancellationToken = default)
    {
        if (errorId <= 0) throw new ArgumentOutOfRangeException(nameof(errorId));
        var source = ValidateSource(sourcePath);
        var extension = NormalizeExtension(Path.GetExtension(source));
        var bytes = await File.ReadAllBytesAsync(source, cancellationToken);
        if (bytes.LongLength == 0)
        {
            throw new InvalidOperationException("Seçilen dosya boş.");
        }
        if (bytes.LongLength > MaxFileSizeBytes)
        {
            throw new InvalidOperationException(
                $"Görsel en fazla {MaxFileSizeBytes / (1024 * 1024)} MB olabilir.");
        }

        ValidateMagic(bytes, extension);

        var errorFolder = Path.Combine(RootDirectory, errorId.ToString(CultureInfo.InvariantCulture));
        Directory.CreateDirectory(errorFolder);
        var fileName = Guid.NewGuid().ToString("N") + extension;
        var destination = Path.Combine(errorFolder, fileName);
        await File.WriteAllBytesAsync(destination, bytes, cancellationToken);
        return errorId.ToString(CultureInfo.InvariantCulture) + "/" + fileName;
    }

    /// <summary>Göreli yolu kök altında güvenli biçimde çözer; dosya yoksa null.</summary>
    public string? TryResolveExisting(string? relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath)) return null;
        var trimmed = relativePath.Trim();
        if (Path.IsPathRooted(trimmed))
        {
            // Eski kayıtlarda mutlak yol bulunabilir; yalnızca okumak için kabul et.
            return File.Exists(trimmed) ? trimmed : null;
        }

        var normalized = trimmed.Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.GetFullPath(Path.Combine(RootDirectory, normalized));
        var root = Path.GetFullPath(RootDirectory);
        if (!fullPath.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(fullPath, root, StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return File.Exists(fullPath) ? fullPath : null;
    }

    public bool Exists(string? relativePath) => TryResolveExisting(relativePath) is not null;

    /// <summary>Yalnızca kök altındaki göreli dosyaları siler; dış yolları yok sayar.</summary>
    public void Delete(string? relativePath)
    {
        var path = TryResolveExisting(relativePath);
        if (path is null || Path.IsPathRooted(relativePath ?? string.Empty)) return;
        try
        {
            File.Delete(path);
        }
        catch (IOException)
        {
            // Dosya başka bir süreçte açık olabilir; DB tutarlılığı bozulmaz.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    public void DeleteErrorFolder(long errorId)
    {
        if (errorId <= 0) return;
        var folder = Path.Combine(RootDirectory, errorId.ToString(CultureInfo.InvariantCulture));
        if (!Directory.Exists(folder)) return;
        try
        {
            Directory.Delete(folder, recursive: true);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    /// <summary>Yedek manifesti için kök altındaki tüm göreli dosyalar.</summary>
    public IReadOnlyList<string> ListRelativeFiles()
    {
        if (!Directory.Exists(RootDirectory)) return [];
        return Directory
            .EnumerateFiles(RootDirectory, "*", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(RootDirectory, path).Replace('\\', '/'))
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToList();
    }

    public string AbsolutePath(string relativePath)
    {
        var normalized = relativePath.Replace('/', Path.DirectorySeparatorChar);
        return Path.GetFullPath(Path.Combine(RootDirectory, normalized));
    }

    private static string ValidateSource(string sourcePath)
    {
        if (string.IsNullOrWhiteSpace(sourcePath))
        {
            throw new InvalidOperationException("Görsel dosyası seçilmedi.");
        }

        var source = Path.GetFullPath(sourcePath);
        if (!File.Exists(source))
        {
            throw new InvalidOperationException("Seçilen görsel dosyası bulunamadı.");
        }

        var extension = NormalizeExtension(Path.GetExtension(source));
        if (extension is not (".png" or ".jpg"))
        {
            throw new InvalidOperationException("Yalnızca PNG, JPG veya JPEG görselleri desteklenir.");
        }

        return source;
    }

    private static string NormalizeExtension(string? extension) => extension?.ToLowerInvariant() switch
    {
        ".png" => ".png",
        ".jpg" or ".jpeg" => ".jpg",
        _ => extension?.ToLowerInvariant() ?? string.Empty
    };

    private static void ValidateMagic(byte[] bytes, string expectedExtension)
    {
        var isPng = bytes.AsSpan().StartsWith(PngSignature);
        var isJpeg = bytes.AsSpan().StartsWith(JpegSignature);
        if (expectedExtension == ".png" && !isPng)
        {
            throw new InvalidOperationException("Dosya içeriği PNG biçimiyle uyuşmuyor.");
        }
        if (expectedExtension == ".jpg" && !isJpeg)
        {
            throw new InvalidOperationException("Dosya içeriği JPEG biçimiyle uyuşmuyor.");
        }
        if (!isPng && !isJpeg)
        {
            throw new InvalidOperationException("Desteklenmeyen görsel içeriği.");
        }
    }
}
