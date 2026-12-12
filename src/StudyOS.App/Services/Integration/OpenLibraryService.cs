using System.Collections.Concurrent;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace StudyOS.App.Services.Integration;

/// <summary>Tek kitap arama sonucu; yalnızca API'nin döndürdüğü alanlar.</summary>
public sealed record OpenLibraryBook(string Title, string Authors, int? FirstYear, string DetailUrl)
{
    public string FirstYearLabel => FirstYear is null ? "" : $"• {FirstYear}";
}

/// <summary>Arama sonucu: başarı, offline/hata durumunu ayrıştırır; sahte veri yoktur.</summary>
public sealed record OpenLibrarySearchOutcome(bool Succeeded, bool WasOffline, string? ErrorMessage, IReadOnlyList<OpenLibraryBook> Books)
{
    public static OpenLibrarySearchOutcome Offline() =>
        new(false, true, "Çevrimdışı: Open Library'ye ulaşılamadı. Bağlantın olduğunda yeniden dene.", []);
    public static OpenLibrarySearchOutcome Failed(string message) =>
        new(false, false, message, []);
}

/// <summary>
/// Faz 7: Open Library arama sağlayıcısı (İSTEĞE BAĞLI; çekirdek öğrenme deneyimi
/// bu servise bağımlı DEĞİLDİR).
///
/// API doğrulaması (kısım 13 prosedürü):
///  - Kaynak: https://openlibrary.org/dev/docs/api/search — doğrulama tarihi: 2026-12-12
///  - Ücretsiz, API anahtarı YOK, ücretli katman YOK
///  - Hız sınırı: anonim ~1 istek/sn; tanımlayıcı User-Agent ile daha toleranslı
///  - Masaüstü uygulamasından doğrudan HTTP GET desteklenir
/// Kurallar: sonuçlar önbelleğe alınır (aynı arama tekrar istek göndermez),
/// isteklerde timeout + iptal vardır, telif ihlali yoktur (yalnızca kitap üst verisi),
/// hata/offline durumunda boş sonuç yerine açık durum bildirilir.
/// </summary>
public sealed class OpenLibraryService
{
    private const string SearchUrl = "https://openlibrary.org/search.json";
    private const string VerificationDate = "2026-12-12";
    public static string VerificationNote =>
        $"Open Library arama API'si {VerificationDate} tarihinde doğrulandı: ücretsiz, anahtar gerektirmez. " +
        "Sonuçlar Open Library'den gelir; Study OS içerik üretmez.";

    private readonly HttpClient _client;
    private readonly ConcurrentDictionary<string, IReadOnlyList<OpenLibraryBook>> _cache = new(StringComparer.OrdinalIgnoreCase);

    public OpenLibraryService(HttpClient? client = null)
    {
        _client = client ?? new HttpClient();
        _client.Timeout = TimeSpan.FromSeconds(10);
        if (_client.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            // Open Library tanımlayıcı User-Agent ister (kısım 13 kuralı 2).
            _client.DefaultRequestHeaders.UserAgent.ParseAdd("StudyOS/2.0 (offline-first personal study app)");
        }
    }

    public async Task<OpenLibrarySearchOutcome> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var trimmed = (query ?? "").Trim();
        if (trimmed.Length < 2) return OpenLibrarySearchOutcome.Failed("Arama için en az iki karakter yaz.");

        var cacheKey = trimmed.ToLowerInvariant();
        if (_cache.TryGetValue(cacheKey, out var cached))
        {
            return new OpenLibrarySearchOutcome(true, false, null, cached);
        }

        try
        {
            var url = $"{SearchUrl}?q={Uri.EscapeDataString(trimmed)}&fields=title,author_name,first_publish_year,key&limit=8";
            using var response = await _client.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return OpenLibrarySearchOutcome.Failed($"Open Library {((int)response.StatusCode)} döndürdü; arama kaydedilmedi.");
            }

            using var document = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            var books = new List<OpenLibraryBook>();
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("docs", out var docs) && docs.ValueKind == JsonValueKind.Array)
            {
                foreach (var doc in docs.EnumerateArray())
                {
                    var title = doc.TryGetProperty("title", out var titleElement) ? titleElement.GetString() : null;
                    if (string.IsNullOrWhiteSpace(title)) continue;
                    var authors = "Bilinmiyor";
                    if (doc.TryGetProperty("author_name", out var authorElement) && authorElement.ValueKind == JsonValueKind.Array)
                    {
                        var names = authorElement.EnumerateArray()
                            .Select(name => name.GetString())
                            .Where(name => !string.IsNullOrWhiteSpace(name))
                            .Take(2).ToList();
                        if (names.Count > 0) authors = string.Join(", ", names!);
                    }
                    int? year = doc.TryGetProperty("first_publish_year", out var yearElement) && yearElement.TryGetInt32(out var parsed)
                        ? parsed : null;
                    var key = doc.TryGetProperty("key", out var keyElement) ? keyElement.GetString() : null;
                    var detailUrl = string.IsNullOrWhiteSpace(key) ? "" : $"https://openlibrary.org{key}";
                    books.Add(new OpenLibraryBook(title.Trim(), authors, year, detailUrl));
                }
            }

            _cache[cacheKey] = books;
            return new OpenLibrarySearchOutcome(true, false, null, books);
        }
        catch (HttpRequestException)
        {
            return OpenLibrarySearchOutcome.Offline();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return OpenLibrarySearchOutcome.Offline();
        }
        catch (JsonException)
        {
            return OpenLibrarySearchOutcome.Failed("Open Library yanıtı okunamadı; arama tekrar denenebilir.");
        }
    }
}
