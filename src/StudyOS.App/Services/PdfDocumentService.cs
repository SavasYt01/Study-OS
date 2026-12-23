using System.IO;
using System.Security.Cryptography;
using System.Windows.Media.Imaging;
using StudyOS.App.Models;
using Windows.Data.Pdf;
using Windows.Storage;
using Windows.Storage.Streams;

namespace StudyOS.App.Services;

public interface IPdfDocumentRenderer
{
    Task<int> GetPageCountAsync(string filePath, CancellationToken cancellationToken = default);
    Task<PdfRenderedPage> RenderPageAsync(
        string filePath, int pageOneBased, double zoom = 1.0, CancellationToken cancellationToken = default);
}

/// <summary>
/// Windows.Data.Pdf kullanarak yerel PDF sayfalarını arka planda PNG'ye
/// dönüştürür ve sınırlı bir LRU önbelleği tutar. PDF dosyası bellekte veya
/// veritabanında tutulmaz; dosya taşındıysa veya bozuksa anlaşılır hata üretir.
/// </summary>
public sealed class PdfDocumentService : IPdfDocumentRenderer
{
    private const int MaxCacheEntries = 8;
    private readonly Dictionary<string, PdfRenderedPage> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly LinkedList<string> _lru = [];
    private readonly SemaphoreSlim _cacheGate = new(1, 1);

    public async Task<int> GetPageCountAsync(
        string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = ValidatePdfPath(filePath);
        return await Task.Run(async () =>
        {
            var file = await StorageFile.GetFileFromPathAsync(fullPath).AsTask(cancellationToken);
            var doc = await PdfDocument.LoadFromFileAsync(file).AsTask(cancellationToken);
            return (int)doc.PageCount;
        }, cancellationToken);
    }

    public async Task<PdfRenderedPage> RenderPageAsync(
        string filePath,
        int pageOneBased,
        double zoom = 1.0,
        CancellationToken cancellationToken = default)
    {
        var fullPath = ValidatePdfPath(filePath);
        var clampedZoom = Math.Clamp(zoom, 0.5, 2.5);
        var scaleBucket = Math.Round(clampedZoom * 1.4, 2);
        // Aynı yolda farklı içerik önbellekte eski sayfa olarak dönmesin:
        // mtime, boyut ve içerik hash'i dosya sürümünü birlikte taşır.
        // Hash büyük PDF'lerde UI thread'i bloke etmesin diye arka planda hesaplanır.
        var fileVersion = await Task.Run(() => GetFileVersion(fullPath), cancellationToken);
        var cacheKey = $"{fullPath}|{fileVersion}|{pageOneBased}|{scaleBucket:0.00}";

        await _cacheGate.WaitAsync(cancellationToken);
        try
        {
            if (_cache.TryGetValue(cacheKey, out var cached))
            {
                _lru.Remove(cacheKey);
                _lru.AddFirst(cacheKey);
                return cached;
            }
        }
        finally
        {
            _cacheGate.Release();
        }

        var rendered = await Task.Run(async () =>
        {
            var file = await StorageFile.GetFileFromPathAsync(fullPath).AsTask(cancellationToken);
            PdfDocument doc;
            try
            {
                doc = await PdfDocument.LoadFromFileAsync(file).AsTask(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "PDF dosyası açılamadı (bozuk veya parola korumalı olabilir): " + ex.Message, ex);
            }

            var total = (int)doc.PageCount;
            if (total == 0)
            {
                throw new InvalidOperationException("PDF belgesinde hiç sayfa yok.");
            }
            var clampedPage = Math.Clamp(pageOneBased, 1, total);
            using var page = doc.GetPage((uint)(clampedPage - 1));

            var targetWidth = (uint)Math.Clamp(Math.Round(page.Size.Width * scaleBucket), 400, 2600);
            var targetHeight = (uint)Math.Clamp(Math.Round(page.Size.Height * scaleBucket), 400, 3400);

            using var stream = new InMemoryRandomAccessStream();
            var options = new PdfPageRenderOptions
            {
                DestinationWidth = targetWidth,
                DestinationHeight = targetHeight
            };
            await page.RenderToStreamAsync(stream, options).AsTask(cancellationToken);
            await stream.FlushAsync().AsTask(cancellationToken);

            stream.Seek(0);
            using var netStream = stream.AsStreamForRead();
            using var ms = new MemoryStream();
            await netStream.CopyToAsync(ms, cancellationToken);
            var bytes = ms.ToArray();
            return new PdfRenderedPage(clampedPage, total, bytes, page.Size.Width, page.Size.Height);
        }, cancellationToken);

        await _cacheGate.WaitAsync(cancellationToken);
        try
        {
            if (!_cache.ContainsKey(cacheKey))
            {
                _cache[cacheKey] = rendered;
                _lru.AddFirst(cacheKey);
                while (_lru.Count > MaxCacheEntries && _lru.Last is not null)
                {
                    var oldest = _lru.Last.Value;
                    _lru.RemoveLast();
                    _cache.Remove(oldest);
                }
            }
        }
        finally
        {
            _cacheGate.Release();
        }

        return rendered;
    }

    public static byte[] CropPngRegion(
        byte[] pagePngBytes, double normX, double normY, double normW, double normH)
    {
        if (pagePngBytes.Length == 0)
        {
            throw new InvalidOperationException("Sayfa görseli boş.");
        }

        using var input = new MemoryStream(pagePngBytes);
        var decoder = new PngBitmapDecoder(input, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var frame = decoder.Frames[0];

        var x = Math.Clamp(normX, 0, 1);
        var y = Math.Clamp(normY, 0, 1);
        var w = Math.Clamp(normW, 0, 1 - x);
        var h = Math.Clamp(normH, 0, 1 - y);
        if (w < 0.02 || h < 0.02)
        {
            return pagePngBytes;
        }

        var px = (int)Math.Floor(x * frame.PixelWidth);
        var py = (int)Math.Floor(y * frame.PixelHeight);
        var pw = Math.Max(1, Math.Min(frame.PixelWidth - px, (int)Math.Ceiling(w * frame.PixelWidth)));
        var ph = Math.Max(1, Math.Min(frame.PixelHeight - py, (int)Math.Ceiling(h * frame.PixelHeight)));

        var cropped = new CroppedBitmap(frame, new System.Windows.Int32Rect(px, py, pw, ph));
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(cropped));
        using var output = new MemoryStream();
        encoder.Save(output);
        return output.ToArray();
    }

    private static string GetFileVersion(string fullPath)
    {
        var info = new FileInfo(fullPath);
        using var stream = new FileStream(
            fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var hash = SHA256.HashData(stream);
        return $"{info.LastWriteTimeUtc.Ticks:x}-{info.Length:x}-{Convert.ToHexString(hash)}";
    }

    private static string ValidatePdfPath(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new InvalidOperationException("PDF dosya yolu belirtilmedi.");
        }
        var fullPath = Path.GetFullPath(filePath);
        if (!string.Equals(Path.GetExtension(fullPath), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Yalnızca .pdf uzantılı dosyalar çalışma alanında açılabilir.");
        }
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException(
                $"PDF dosyası bulunamadı (taşınmış veya silinmiş olabilir): {fullPath}", fullPath);
        }
        return fullPath;
    }
}
