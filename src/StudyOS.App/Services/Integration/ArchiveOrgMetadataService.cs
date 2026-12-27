using System.Net.Http;
using System.Text.Json;

namespace StudyOS.App.Services.Integration;

/// <summary>
/// Internet Archive metadata API'sinden (archive.org/metadata/{id}) bir eşyanın
/// gerçek dosya listesini okur; PDF ve video indirme bağlantısı seçer.
/// Doğrulama: 2026-12-26 — "35-parabol" (Text PDF, 534 KB) ve
/// "pbsdfl-..._Matematik_Leson_6" (h.264 MP4, 16,7 MB).
/// Yalnızca üst veri okunur; indirme LibraryDownloadService tarafından yapılır.
/// </summary>
public sealed class ArchiveOrgMetadataService
{
    private const string MetadataUrl = "https://archive.org/metadata/";

    private readonly HttpClient _http;

    public ArchiveOrgMetadataService(HttpClient? httpClient = null)
    {
        _http = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        if (_http.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            _http.DefaultRequestHeaders.UserAgent.ParseAdd("StudyOS/2.0 (offline-first personal study app)");
        }
    }

    public async Task<ArchiveOrgMetadataOutcome> GetFilesAsync(
        string identifier, CancellationToken cancellationToken = default)
    {
        var id = (identifier ?? "").Trim();
        if (id.Length == 0 || id.Any(c => !(char.IsLetterOrDigit(c) || c is '-' or '_' or '.')))
        {
            return ArchiveOrgMetadataOutcome.Failed("Geçersiz Internet Archive kimliği.");
        }

        try
        {
            using var response = await _http.GetAsync(
                MetadataUrl + Uri.EscapeDataString(id), cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return ArchiveOrgMetadataOutcome.Failed(
                    $"Internet Archive metadata {((int)response.StatusCode)} döndürdü.");
            }

            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStreamAsync(cancellationToken));
            var files = new List<ArchiveOrgFileInfo>();
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("files", out var filesElement) &&
                filesElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var file in filesElement.EnumerateArray())
                {
                    var name = file.TryGetProperty("name", out var nameElement)
                        ? nameElement.GetString() : null;
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    var format = file.TryGetProperty("format", out var formatElement)
                        ? formatElement.GetString() ?? "" : "";
                    long size = 0;
                    if (file.TryGetProperty("size", out var sizeElement))
                    {
                        var raw = sizeElement.ValueKind == JsonValueKind.String
                            ? sizeElement.GetString()
                            : sizeElement.ValueKind == JsonValueKind.Number
                                ? sizeElement.GetRawText()
                                : null;
                        if (long.TryParse(raw, out var parsed)) size = parsed;
                    }
                    files.Add(new ArchiveOrgFileInfo(name, format, size));
                }
            }

            return new ArchiveOrgMetadataOutcome(true, null, files);
        }
        catch (HttpRequestException)
        {
            return ArchiveOrgMetadataOutcome.Failed("Çevrimdışı: Internet Archive'a ulaşılamadı.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ArchiveOrgMetadataOutcome.Failed("Internet Archive metadata zaman aşımına uğradı.");
        }
        catch (JsonException)
        {
            return ArchiveOrgMetadataOutcome.Failed("Internet Archive metadata yanıtı okunamadı.");
        }
    }

    /// <summary>
    /// En iyi PDF dosyasını seçer: metin katmanlı "Text PDF" önce, sonra diğer
    /// PDF biçimleri; dosya adı uzantısı yedek ölçüt.
    /// </summary>
    public static ArchiveOrgFileInfo? PickPdf(IReadOnlyList<ArchiveOrgFileInfo> files)
    {
        var pdfs = files.Where(f =>
            f.Format.Contains("PDF", StringComparison.OrdinalIgnoreCase) ||
            f.Name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)).ToList();
        if (pdfs.Count == 0) return null;
        return pdfs.FirstOrDefault(f =>
                   f.Format.Contains("Text PDF", StringComparison.OrdinalIgnoreCase))
               ?? pdfs.OrderByDescending(f => f.SizeBytes).First();
    }

    /// <summary>
    /// En iyi video dosyasını seçer: önce .mp4 (h.264/MPEG4), sonra diğer video
    /// biçimleri; boyuta göre büyük olan tercih edilir.
    /// </summary>
    public static ArchiveOrgFileInfo? PickVideo(IReadOnlyList<ArchiveOrgFileInfo> files)
    {
        string[] videoExtensions = [".mp4", ".webm", ".mkv", ".ogv", ".avi"];
        var videos = files.Where(f => videoExtensions.Any(
            ext => f.Name.EndsWith(ext, StringComparison.OrdinalIgnoreCase))).ToList();
        if (videos.Count == 0) return null;
        return videos.FirstOrDefault(f =>
                   f.Format.Contains("h.264", StringComparison.OrdinalIgnoreCase) ||
                   f.Format.Contains("MPEG4", StringComparison.OrdinalIgnoreCase))
               ?? videos.OrderByDescending(f => f.SizeBytes).First();
    }
}

/// <summary>metadata API dosya kaydı.</summary>
public sealed record ArchiveOrgFileInfo(string Name, string Format, long SizeBytes);

public sealed record ArchiveOrgMetadataOutcome(
    bool Succeeded, string? ErrorMessage, IReadOnlyList<ArchiveOrgFileInfo> Files)
{
    public static ArchiveOrgMetadataOutcome Failed(string message) => new(false, message, []);
}
