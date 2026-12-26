using System.Collections.Concurrent;
using System.Net.Http;
using System.Text.Json;

namespace StudyOS.App.Services.Integration;

/// <summary>
/// Internet Archive (archive.org) anahtarsız arama: PDF/metin (texts) ve video (movies).
/// Doğrulama: archive.org/advancedsearch.php — 2026-12-26 (title:(matematik) AND
/// mediatype:(texts OR movies) → 256 sonuç). Ücretsiz, anahtar yok.
/// Yalnızca üst veri (başlık, oluşturucu, tür) ve ayrıntı bağlantısı gösterilir;
/// içerik indirilmez, sunucuya kopyalanmaz veya yeniden yayımlanmaz.
/// </summary>
public sealed class ArchiveOrgService
{
    private const string SearchUrl = "https://archive.org/advancedsearch.php";

    private readonly HttpClient _client;
    private readonly ConcurrentDictionary<string, ArchiveOrgSearchOutcome> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public ArchiveOrgService(HttpClient? client = null)
    {
        _client = client ?? new HttpClient();
        _client.Timeout = TimeSpan.FromSeconds(10);
        if (_client.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            // Internet Archive tanımlayıcı User-Agent ister.
            _client.DefaultRequestHeaders.UserAgent.ParseAdd("StudyOS/2.0 (offline-first personal study app)");
        }
    }

    public async Task<ArchiveOrgSearchOutcome> SearchAsync(
        string query, CancellationToken cancellationToken = default)
    {
        var trimmed = (query ?? "").Trim();
        if (trimmed.Length < 2) return ArchiveOrgSearchOutcome.Failed("Arama için en az iki karakter yaz.");

        if (_cache.TryGetValue(trimmed, out var cached)) return cached;

        // title daraltması + hem PDF/metin hem video kapsar; fl[] ile yalnızca
        // gerekli alanlar istenir (yanıt boyutu küçük kalır).
        var url = $"{SearchUrl}?q={Uri.EscapeDataString($"title:({trimmed}) AND mediatype:(texts OR movies)")}"
                  + "&fl%5B%5D=identifier&fl%5B%5D=title&fl%5B%5D=creator"
                  + "&fl%5B%5D=mediatype&fl%5B%5D=year&rows=8&page=1&output=json";
        try
        {
            using var response = await _client.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return ArchiveOrgSearchOutcome.Failed(
                    $"Internet Archive {((int)response.StatusCode)} döndürdü; arama yapılamadı.");
            }

            using var document = JsonDocument.Parse(
                await response.Content.ReadAsStreamAsync(cancellationToken));
            var items = new List<ArchiveOrgItem>();
            if (document.RootElement.ValueKind == JsonValueKind.Object &&
                document.RootElement.TryGetProperty("response", out var responseElement) &&
                responseElement.ValueKind == JsonValueKind.Object &&
                responseElement.TryGetProperty("docs", out var docs) &&
                docs.ValueKind == JsonValueKind.Array)
            {
                foreach (var doc in docs.EnumerateArray())
                {
                    var identifier = ReadString(doc, "identifier");
                    if (string.IsNullOrWhiteSpace(identifier)) continue;
                    var title = ReadString(doc, "title");
                    if (string.IsNullOrWhiteSpace(title)) title = identifier;
                    var creator = ReadString(doc, "creator");
                    if (string.IsNullOrWhiteSpace(creator)) creator = "Bilinmiyor";
                    var mediaType = ReadString(doc, "mediatype") ?? "";
                    var year = ReadString(doc, "year");
                    items.Add(new ArchiveOrgItem(identifier, title.Trim(), creator.Trim(), mediaType, year));
                }
            }

            var outcome = new ArchiveOrgSearchOutcome(true, false, null, items);
            _cache[trimmed] = outcome;
            return outcome;
        }
        catch (HttpRequestException)
        {
            return ArchiveOrgSearchOutcome.Offline();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ArchiveOrgSearchOutcome.Offline();
        }
        catch (JsonException)
        {
            return ArchiveOrgSearchOutcome.Failed(
                "Internet Archive yanıtı okunamadı; arama tekrar denenebilir.");
        }
    }

    /// <summary>
    /// Alan hem string hem de (nadir) string dizisi olabilir; ikisini de okur.
    /// </summary>
    private static string? ReadString(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out var value)) return null;
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Array => string.Join(", ",
                value.EnumerateArray()
                    .Select(v => v.ValueKind == JsonValueKind.String ? v.GetString() : null)
                    .Where(v => !string.IsNullOrWhiteSpace(v))
                    .Take(3)),
            _ => null,
        };
    }
}

/// <summary>Internet Archive sonucu; tür (PDF/metin veya video) ayrı alanladır.</summary>
public sealed record ArchiveOrgItem(
    string Identifier, string Title, string Creator, string MediaType, string? Year)
{
    public string DetailUrl => $"https://archive.org/details/{Uri.EscapeDataString(Identifier)}";

    public bool IsVideo => string.Equals(MediaType, "movies", StringComparison.OrdinalIgnoreCase);
}

public sealed record ArchiveOrgSearchOutcome(
    bool Succeeded, bool WasOffline, string? ErrorMessage, IReadOnlyList<ArchiveOrgItem> Items)
{
    public static ArchiveOrgSearchOutcome Offline() =>
        new(false, true, "Çevrimdışı: Internet Archive'a ulaşılamadı.", []);

    public static ArchiveOrgSearchOutcome Failed(string message) =>
        new(false, false, message, []);
}
