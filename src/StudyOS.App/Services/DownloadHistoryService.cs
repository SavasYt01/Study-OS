using System.IO;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// İndirme kaydı: <c>library_items</c> satırı + yerel dosyanın gerçek durumu
/// (varlık ve boyut). Dosya diskten silinmişse kayıt "eksik" olarak gösterilir;
/// asla sahte "hazır" durum üretilmez.
/// </summary>
public sealed record DownloadHistoryItem(
    long Id,
    string Title,
    string Kind,
    string PathOrUrl,
    string? Source,
    string CreatedAt,
    bool FileExists,
    long SizeBytes)
{
    public string KindLabel => Kind == "video" ? "Video" : "PDF";

    public string SourceLabel => string.IsNullOrWhiteSpace(Source) ? "Elle eklendi" : Source;

    public string StatusLabel => FileExists ? "Hazır" : "Dosya eksik";

    public string SizeLabel => FileExists && SizeBytes > 0 ? FormatSize(SizeBytes) : "—";

    public string DateLabel => CreatedAt.Length >= 10 ? CreatedAt[..10] : CreatedAt;

    public static string FormatSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024.0:0.#} KB",
        _ => $"{bytes / (1024.0 * 1024.0):0.#} MB",
    };
}

/// <summary>
/// Faz 25: indirme geçmişi — kütüphaneye inen PDF/video dosyalarını
/// (<c>library_items</c>) gerçek dosya durumuyla listeler. Kayıt silindiğinde
/// yerel dosya istenirse birlikte kaldırılır; eksik dosyalar "eksik" sayılır.
/// </summary>
public sealed class DownloadHistoryService
{
    private readonly EntityRepository _repository;

    public DownloadHistoryService(EntityRepository repository) =>
        _repository = repository;

    public async Task<IReadOnlyList<DownloadHistoryItem>> GetDownloadsAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await _repository.QueryAsync(
            "SELECT id, title, kind, path_or_url, subject_category, created_at " +
            "FROM library_items WHERE lower(kind) IN ('pdf','video') " +
            "ORDER BY created_at DESC, id DESC;");

        var items = new List<DownloadHistoryItem>(rows.Count);
        foreach (var row in rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var path = (row.Text("path_or_url") ?? "").Trim();
            var fileExists = Path.IsPathRooted(path) && File.Exists(path);
            long size = 0;
            if (fileExists)
            {
                try
                {
                    size = new FileInfo(path).Length;
                }
                catch (IOException)
                {
                    size = 0;
                }
                catch (UnauthorizedAccessException)
                {
                    size = 0;
                }
            }

            items.Add(new DownloadHistoryItem(
                row.Id,
                string.IsNullOrWhiteSpace(row.Text("title")) ? "(başlıksız)" : row.Text("title")!,
                (row.Text("kind") ?? "pdf").ToLowerInvariant(),
                path,
                row.Text("subject_category"),
                row.Text("created_at") ?? "",
                fileExists,
                size));
        }
        return items;
    }

    /// <summary>
    /// Kaydı siler; <paramref name="deleteFile"/> true ise yerel dosyayı da
    /// kaldırır. Dosya zaten yoksa kayıt yine silinir (eksik kayıt temizlenir).
    /// </summary>
    public async Task<string> DeleteAsync(DownloadHistoryItem item, bool deleteFile)
    {
        ArgumentNullException.ThrowIfNull(item);
        var removed = await _repository.ExecuteAsync(
            "DELETE FROM library_items WHERE id = $id;", ("$id", item.Id));
        if (removed == 0)
        {
            return "Kayıt bulunamadı; listeyi yenile.";
        }

        if (!deleteFile)
        {
            return "Kayıt silindi; yerel dosya korundu.";
        }

        if (!item.FileExists || !Path.IsPathRooted(item.PathOrUrl))
        {
            return "Kayıt silindi; yerel dosya zaten yoktu.";
        }

        try
        {
            File.Delete(item.PathOrUrl);
            return "Kayıt ve yerel dosya silindi.";
        }
        catch (IOException)
        {
            return "Kayıt silindi; yerel dosya silinemedi (dosya başka bir uygulamada açık olabilir).";
        }
        catch (UnauthorizedAccessException)
        {
            return "Kayıt silindi; yerel dosyaya erişilemedi.";
        }
    }
}
