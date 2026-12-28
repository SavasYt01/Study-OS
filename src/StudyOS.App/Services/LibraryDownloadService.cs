using System.IO;
using System.Net.Http;
using StudyOS.App.Data;
using StudyOS.App.Services.Integration;

namespace StudyOS.App.Services;

/// <summary>İndirme sonucu; hata mesajı sahte sonuç üretmez, açıklayıcıdır.</summary>
public sealed record LibraryDownloadOutcome(
    bool Succeeded, string Message, long? LibraryItemId, string? LocalPath);

/// <summary>
/// Internet Archive'dan PDF/video dosyasını indirir ve yerel kütüphaneye
/// (<c>library_items</c>) kaydeder. Kayıt, Kütüphane modülünde ve PdfWorkspace'te
/// doğal olarak görünür (aynı tablo, aynı <c>kind</c> değerleri: pdf/video).
/// Kurallar: boyut sınırı (PDF 150 MB, video 500 MB), kısmi dosya asla kayda
/// girmez (.part → doğrulanınca taşı), aynı dosya ikinci kez indirilmez.
/// Kök dizin testlerde enjekte edilir; üretim yolu %LOCALAPPDATA%\StudyOS\library.
/// </summary>
public sealed class LibraryDownloadService
{
    public const long MaxPdfBytes = 150L * 1024 * 1024;
    public const long MaxVideoBytes = 500L * 1024 * 1024;

    private readonly EntityRepository _repository;
    private readonly HttpClient _http;
    private readonly ArchiveOrgMetadataService _metadata;

    public LibraryDownloadService(
        EntityRepository repository,
        HttpClient? httpClient = null,
        ArchiveOrgMetadataService? metadata = null,
        string? rootDirectory = null)
    {
        _repository = repository;
        // Büyük dosyalar için genel timeout uygulanmaz; iptal çağıranındır.
        _http = httpClient ?? new HttpClient { Timeout = Timeout.InfiniteTimeSpan };
        _metadata = metadata ?? new ArchiveOrgMetadataService(_http);
        RootDirectory = rootDirectory ?? BuildDefaultRoot();
    }

    /// <summary>İndirilen dosyaların kökü.</summary>
    public string RootDirectory { get; }

    private static string BuildDefaultRoot()
    {
        // UI duman testleri üretim eklerine dokunmadan çalışabilsin diye açık
        // bir geçersiz kılma yolu desteklenir (AttachmentStorageService ile aynı).
        var overridePath = Environment.GetEnvironmentVariable("STUDYOS_LIBRARY_PATH");
        if (!string.IsNullOrWhiteSpace(overridePath))
        {
            return Path.GetFullPath(overridePath);
        }
        return Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StudyOS", "library");
    }

    /// <summary>
    /// Internet Archive eşyasını indirir. <paramref name="isVideo"/> false ise
    /// PDF, true ise video dosyası seçilir. İlerleme 0–100 olarak bildirilir.
    /// </summary>
    public async Task<LibraryDownloadOutcome> DownloadArchiveItemAsync(
        string identifier,
        string title,
        bool isVideo,
        IProgress<double>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var id = (identifier ?? "").Trim();
        if (id.Length == 0)
        {
            return new LibraryDownloadOutcome(false, "İndirilecek Internet Archive kimliği yok.", null, null);
        }

        var metadata = await _metadata.GetFilesAsync(id, cancellationToken);
        if (!metadata.Succeeded)
        {
            return new LibraryDownloadOutcome(false, metadata.ErrorMessage ?? "Dosya bilgisi alınamadı.", null, null);
        }

        var file = isVideo
            ? ArchiveOrgMetadataService.PickVideo(metadata.Files)
            : ArchiveOrgMetadataService.PickPdf(metadata.Files);
        if (file is null)
        {
            return new LibraryDownloadOutcome(
                false,
                isVideo ? "Bu eşyada indirilebilir video dosyası bulunamadı."
                        : "Bu eşyada indirilebilir PDF dosyası bulunamadı.",
                null, null);
        }

        var limit = isVideo ? MaxVideoBytes : MaxPdfBytes;
        if (file.SizeBytes > limit)
        {
            return TooLargeOutcome(file.SizeBytes, limit);
        }

        var localPath = BuildLocalPath(id, file.Name);

        // Aynı dosya daha önce indirildiyse tekrar indirme; kaydı döndür.
        var existing = await _repository.QueryAsync(
            "SELECT id FROM library_items WHERE path_or_url = $path LIMIT 1;",
            ("$path", localPath));
        if (existing.Count > 0)
        {
            var existingId = existing[0].Id;
            if (File.Exists(localPath))
            {
                progress?.Report(100);
                return new LibraryDownloadOutcome(
                    true, "Bu dosya zaten kütüphanende; Kütüphane modülünde açabilirsin.",
                    existingId, localPath);
            }
            // Kayıt var ama dosya silinmiş: kaydı temizleyip yeniden indir.
            await _repository.ExecuteAsync(
                "DELETE FROM library_items WHERE id = $id;", ("$id", existingId));
        }

        var downloadUrl = $"https://archive.org/download/{Uri.EscapeDataString(id)}/{Uri.EscapeDataString(file.Name)}";
        var partPath = localPath + ".part";
        try
        {
            Directory.CreateDirectory(RootDirectory);
            using var response = await GetResponseAsync(downloadUrl, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                TryDelete(partPath);
                return new LibraryDownloadOutcome(
                    false, $"İndirme başarısız: Internet Archive {((int)response.StatusCode)} döndürdü.",
                    null, null);
            }

            var totalBytes = response.Content.Headers.ContentLength ?? file.SizeBytes;
            if (totalBytes > limit)
            {
                throw new DownloadTooLargeException(totalBytes);
            }

            long copied = 0;
            await using (var source = await OpenSourceAsync(response.Content, cancellationToken))
            await using (var target = new FileStream(
                partPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                var buffer = new byte[81920];
                var lastReported = -1;
                while (true)
                {
                    var read = await ReadSourceAsync(source, buffer.AsMemory(), cancellationToken);
                    if (read == 0) break;

                    if (read > limit - copied)
                    {
                        throw new DownloadTooLargeException(copied + read);
                    }

                    await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken);
                    copied += read;
                    if (totalBytes > 0)
                    {
                        var percent = Math.Min(99, (int)(copied * 100 / totalBytes));
                        if (percent != lastReported)
                        {
                            lastReported = percent;
                            progress?.Report(percent);
                        }
                    }
                }
            }

            if (copied == 0)
            {
                TryDelete(partPath);
                return new LibraryDownloadOutcome(
                    false, "İndirilen dosya boş; kaynak sunucu içerik döndürmedi.", null, null);
            }

            if (totalBytes > 0 && copied != totalBytes)
            {
                TryDelete(partPath);
                return new LibraryDownloadOutcome(
                    false,
                    $"Veri akışı kesildi: {copied}/{totalBytes} bayt alındı; indirme tamamlanmadı.",
                    null, null);
            }

            // Kısmi dosya yalnızca başarıdan sonra gerçek adına taşınır.
            if (File.Exists(localPath)) File.Delete(localPath);
            File.Move(partPath, localPath);
            progress?.Report(100);

            var resolvedTitle = string.IsNullOrWhiteSpace(title) ? file.Name : title.Trim();
            var kind = isVideo ? "video" : "pdf";
            var itemId = await _repository.InsertAsync("library_items", new Dictionary<string, object?>
            {
                ["title"] = resolvedTitle,
                ["kind"] = kind,
                ["path_or_url"] = localPath,
                ["subject_category"] = "internet-archive",
            });

            return new LibraryDownloadOutcome(
                true,
                $"{(isVideo ? "Video" : "PDF")} indirildi ve kütüphaneye eklendi; Kütüphane modülünde açabilirsin.",
                itemId, localPath);
        }
        catch (DownloadTooLargeException ex)
        {
            TryDelete(partPath);
            return TooLargeOutcome(ex.ActualBytes, limit);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            TryDelete(partPath);
            return new LibraryDownloadOutcome(false, "İndirme iptal edildi.", null, null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            TryDelete(partPath);
            return new LibraryDownloadOutcome(
                false, "Ağ zaman aşımı: indirme tamamlanamadı.", null, null);
        }
        catch (HttpRequestException ex)
        {
            TryDelete(partPath);
            return new LibraryDownloadOutcome(
                false, "Ağ hatası: indirme sırasında bağlantı koptu. " + ex.Message, null, null);
        }
        catch (IOException ex) when (ex.InnerException is HttpRequestException)
        {
            TryDelete(partPath);
            return new LibraryDownloadOutcome(
                false, "Ağ hatası: veri akışı okunamadı. " + ex.Message, null, null);
        }
        catch (IOException ex)
        {
            TryDelete(partPath);
            return new LibraryDownloadOutcome(
                false, "Disk hatası: indirilen dosya yazılamadı. " + ex.Message, null, null);
        }
        catch (UnauthorizedAccessException ex)
        {
            TryDelete(partPath);
            return new LibraryDownloadOutcome(
                false, "Disk/klasör hatası: indirme klasörüne erişilemedi. " + ex.Message, null, null);
        }
        catch (Exception)
        {
            TryDelete(partPath);
            throw;
        }
    }

    private async Task<HttpResponseMessage> GetResponseAsync(
        string downloadUrl, CancellationToken cancellationToken)
    {
        try
        {
            return await _http.GetAsync(
                downloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (IOException ex)
        {
            throw new HttpRequestException("Bağlantı kurulamadı.", ex);
        }
    }

    private static async Task<Stream> OpenSourceAsync(
        HttpContent content, CancellationToken cancellationToken)
    {
        try
        {
            return await content.ReadAsStreamAsync(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (IOException ex)
        {
            throw new HttpRequestException("Veri akışı açılamadı.", ex);
        }
    }

    private static async Task<int> ReadSourceAsync(
        Stream source, Memory<byte> buffer, CancellationToken cancellationToken)
    {
        try
        {
            return await source.ReadAsync(buffer, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (IOException ex)
        {
            throw new HttpRequestException("Veri akışı okunamadı.", ex);
        }
    }

    private static LibraryDownloadOutcome TooLargeOutcome(long actualBytes, long limit)
    {
        var limitMb = limit / (1024 * 1024);
        var sizeMb = actualBytes / (1024 * 1024);
        return new LibraryDownloadOutcome(
            false,
            $"Dosya çok büyük ({sizeMb} MB); sınır {limitMb} MB. Tarayıcıda açıp kaynak sürümü kullanabilirsin.",
            null, null);
    }

    private sealed class DownloadTooLargeException(long actualBytes) : Exception
    {
        public long ActualBytes { get; } = actualBytes;
    }

    /// <summary>
    /// Yerel yol: <c>{kök}/{kimlik}__{dosya adı}</c> — dosya adındaki geçersiz
    /// karakterler temizlenir, ad çakışmaları engellenir.
    /// </summary>
    private string BuildLocalPath(string identifier, string fileName)
    {
        var safeId = Sanitize(identifier);
        var safeName = Sanitize(fileName);
        return Path.Combine(RootDirectory, $"{safeId}__{safeName}");
    }

    private static string Sanitize(string value)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var chars = value.Select(c => invalid.Contains(c) ? '_' : c).ToArray();
        var cleaned = new string(chars).Trim();
        return cleaned.Length == 0 ? "dosya" : cleaned;
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path)) File.Delete(path);
        }
        catch (IOException) { /* yarım dosya temizliği başarısız olsa da kayda girmez */ }
        catch (UnauthorizedAccessException) { /* aynı */ }
    }
}
