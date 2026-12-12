using System.Collections.Concurrent;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace StudyOS.App.Services.Integration;

/// <summary>YouTube arama sonucu; yalnızca API'nin döndürdüğü alanlar.</summary>
public sealed record YouTubeVideo(string VideoId, string Title, string Channel, string PublishedLabel)
{
    public string WatchUrl => $"https://www.youtube.com/watch?v={VideoId}";
}

/// <summary>Arama sonucu; anahtar yok / kota doldu / offline ayrı bildirilir, sahte boş sonuç yoktur.</summary>
public sealed record YouTubeSearchOutcome(
    bool Succeeded,
    bool NeedsApiKey,
    bool QuotaExceeded,
    bool WasOffline,
    string? ErrorMessage,
    IReadOnlyList<YouTubeVideo> Videos)
{
    public static YouTubeSearchOutcome NeedApiKey() => new(
        false, true, false, false,
        "YouTube araması için API anahtarı gerekiyor. Ayarlar → Kaynaklar bölümünden kendi anahtarını ekleyebilirsin; "
        + "anahtar olmadan video eklemeye elle URL ile devam edebilirsin.", []);
    public static YouTubeSearchOutcome Quota() => new(
        false, false, true, false,
        "YouTube günlük kotası doldu (10.000 birim). Yarın otomatik sıfırlanır; bu sürede elle URL ekleyebilirsin.", []);
    public static YouTubeSearchOutcome Offline() => new(
        false, false, false, true,
        "Çevrimdışı: YouTube'ya ulaşılamadı. Bağlantın olduğunda yeniden dene.", []);
    public static YouTubeSearchOutcome Failed(string message) => new(false, false, false, false, message, []);
}

/// <summary>
/// Faz 2: YouTube Data API v3 arama sağlayıcısı (İSTEĞE BAĞLI).
///
/// Doğrulama: developers.google.com/youtube/data — 2026-12-12. Ücretsiz; anahtar
/// kullanıcıdan alınır (kaynak koda / GitHub'a ASLA yazılmaz); günlük 10.000 kota
/// birimi, search.list = 100 birim/istek. Kurallar: 10 sn timeout + iptal,
/// sorgu başına bellek içi önbellek (aynı arama tekrar kota harcamaz),
/// video İNDİRME yok (yalnızca üst veri + izin verilen watch bağlantısı),
/// kota/offline/hata durumları ayrı bildirilir.
/// </summary>
public sealed class YouTubeService
{
    private const string SearchUrl = "https://www.googleapis.com/youtube/v3/search";

    private readonly HttpClient _client;
    private readonly ConcurrentDictionary<string, IReadOnlyList<YouTubeVideo>> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public YouTubeService(HttpClient? client = null)
    {
        _client = client ?? new HttpClient();
        _client.Timeout = TimeSpan.FromSeconds(10);
    }

    public async Task<YouTubeSearchOutcome> SearchAsync(
        string query, string? apiKey, CancellationToken cancellationToken = default)
    {
        var trimmed = (query ?? "").Trim();
        if (trimmed.Length < 2) return YouTubeSearchOutcome.Failed("Arama için en az iki karakter yaz.");
        if (string.IsNullOrWhiteSpace(apiKey)) return YouTubeSearchOutcome.NeedApiKey();

        if (_cache.TryGetValue(trimmed, out var cached))
        {
            return new YouTubeSearchOutcome(true, false, false, false, null, cached);
        }

        var url = $"{SearchUrl}?part=snippet&type=video&maxResults=8&relevanceLanguage=tr"
                  + $"&q={Uri.EscapeDataString(trimmed)}&key={Uri.EscapeDataString(apiKey!)}";
        try
        {
            using var response = await _client.GetAsync(url, cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            {
                // 403: kota aşımı veya geçersiz anahtar; gövdeden ayırt edilmeye çalışılır.
                var body = await response.Content.ReadAsStringAsync(cancellationToken);
                if (body.Contains("quotaExceeded", StringComparison.OrdinalIgnoreCase))
                {
                    return YouTubeSearchOutcome.Quota();
                }
                return YouTubeSearchOutcome.Failed(
                    "YouTube isteği reddedildi (403). Anahtarı Ayarlar → Kaynaklar bölümünden kontrol et.");
            }
            if (!response.IsSuccessStatusCode)
            {
                return YouTubeSearchOutcome.Failed($"YouTube {((int)response.StatusCode)} döndürdü; arama kaydedilmedi.");
            }

            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            var videos = new List<YouTubeVideo>();
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("items", out var items) && items.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in items.EnumerateArray())
                {
                    if (!item.TryGetProperty("id", out var id) ||
                        !id.TryGetProperty("videoId", out var videoIdElement)) continue;
                    var videoId = videoIdElement.GetString();
                    if (string.IsNullOrWhiteSpace(videoId)) continue;

                    var title = "";
                    var channel = "";
                    var published = "";
                    if (item.TryGetProperty("snippet", out var snippet))
                    {
                        title = snippet.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "";
                        channel = snippet.TryGetProperty("channelTitle", out var c) ? c.GetString() ?? "" : "";
                        published = snippet.TryGetProperty("publishedAt", out var p) &&
                                    DateTime.TryParse(p.GetString(), out var date)
                            ? date.ToString("yyyy-MM-dd")
                            : "";
                    }
                    videos.Add(new YouTubeVideo(videoId, title, channel, published));
                }
            }

            _cache[trimmed] = videos;
            return new YouTubeSearchOutcome(true, false, false, false, null, videos);
        }
        catch (HttpRequestException)
        {
            return YouTubeSearchOutcome.Offline();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return YouTubeSearchOutcome.Offline();
        }
        catch (JsonException)
        {
            return YouTubeSearchOutcome.Failed("YouTube yanıtı okunamadı; arama tekrar denenebilir.");
        }
    }
}

/// <summary>Wikimedia arama sonucu; içerik CC BY-SA olduğundan kaynak zorunludur.</summary>
public sealed record WikimediaResult(string Title, string Snippet, string PageUrl);

public sealed record WikimediaSearchOutcome(bool Succeeded, bool WasOffline, string? ErrorMessage, IReadOnlyList<WikimediaResult> Results)
{
    public static WikimediaSearchOutcome Offline() =>
        new(false, true, "Çevrimdışı: Wikimedia'ya ulaşılamadı.", []);
    public static WikimediaSearchOutcome Failed(string message) => new(false, false, message, []);
}

/// <summary>
/// Faz 2: Wikipedia (Türkçe) arama sağlayıcısı. Doğrulama: MediaWiki API
/// (tr.wikipedia.org/w/api.php) — 2026-12-12. Ücretsiz, anahtar yok.
/// İçerik CC BY-SA'dır: her sonuçta kaynak ve lisans etiketi gösterilir;
/// metin resmî müfredat gibi SUNULMAZ.
/// </summary>
public sealed class WikimediaService
{
    private const string SearchUrl = "https://tr.wikipedia.org/w/api.php";

    private readonly HttpClient _client;
    private readonly ConcurrentDictionary<string, IReadOnlyList<WikimediaResult>> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public const string LicenseLabel = "Kaynak: Wikipedia (Wikimedia) — CC BY-SA lisanslıdır; konu çalışmasında kaynak olarak kullanın.";

    public WikimediaService(HttpClient? client = null)
    {
        _client = client ?? new HttpClient();
        _client.Timeout = TimeSpan.FromSeconds(10);
        if (_client.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            _client.DefaultRequestHeaders.UserAgent.ParseAdd("StudyOS/2.0 (personal study app)");
        }
    }

    public async Task<WikimediaSearchOutcome> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var trimmed = (query ?? "").Trim();
        if (trimmed.Length < 2) return WikimediaSearchOutcome.Failed("Arama için en az iki karakter yaz.");

        if (_cache.TryGetValue(trimmed, out var cached))
        {
            return new WikimediaSearchOutcome(true, false, null, cached);
        }

        var url = $"{SearchUrl}?action=query&list=search&format=json&utf8=1&srlimit=5"
                  + $"&srsearch={Uri.EscapeDataString(trimmed)}";
        try
        {
            using var response = await _client.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return WikimediaSearchOutcome.Failed($"Wikimedia {((int)response.StatusCode)} döndürdü.");
            }

            using var document = await JsonDocument.ParseAsync(
                await response.Content.ReadAsStreamAsync(cancellationToken), cancellationToken: cancellationToken);
            var results = new List<WikimediaResult>();
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("query", out var queryElement) &&
                queryElement.TryGetProperty("search", out var search) && search.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in search.EnumerateArray())
                {
                    var title = item.TryGetProperty("title", out var titleElement) ? titleElement.GetString() : null;
                    if (string.IsNullOrWhiteSpace(title)) continue;
                    var snippet = item.TryGetProperty("snippet", out var snippetElement)
                        ? snippetElement.GetString() ?? "" : "";
                    // API özeti HTML etiketleri taşır; salt metin kalmaya kadar temizlenir.
                    snippet = System.Text.RegularExpressions.Regex.Replace(snippet, "<[^>]+>", "").Trim();
                    var pageUrl = "https://tr.wikipedia.org/wiki/" + Uri.EscapeDataString(title.Replace(' ', '_'));
                    results.Add(new WikimediaResult(title, snippet, pageUrl));
                }
            }

            _cache[trimmed] = results;
            return new WikimediaSearchOutcome(true, false, null, results);
        }
        catch (HttpRequestException)
        {
            return WikimediaSearchOutcome.Offline();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return WikimediaSearchOutcome.Offline();
        }
        catch (JsonException)
        {
            return WikimediaSearchOutcome.Failed("Wikimedia yanıtı okunamadı; arama tekrar denenebilir.");
        }
    }
}
