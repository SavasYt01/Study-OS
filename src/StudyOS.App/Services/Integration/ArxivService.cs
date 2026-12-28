using System.Collections.Concurrent;
using System.Net.Http;
using System.Xml.Linq;

namespace StudyOS.App.Services.Integration;

/// <summary>arXiv bilimsel makale sonucu; yalnızca API'nin döndürdüğü alanlar.</summary>
public sealed record ArxivPaper(
    string Id,
    string Title,
    string Authors,
    string Summary,
    string DetailUrl,
    string PublishedLabel);

/// <summary>Arama sonucu; offline/hata durumu ayrıştırılır; sahte boş sonuç üretilmez.</summary>
public sealed record ArxivSearchOutcome(
    bool Succeeded, bool WasOffline, string? ErrorMessage, IReadOnlyList<ArxivPaper> Papers)
{
    public static ArxivSearchOutcome Offline() =>
        new(false, true, "Çevrimdışı: arXiv'e ulaşılamadı. Bağlantın olduğunda yeniden dene.", []);
    public static ArxivSearchOutcome Failed(string message) =>
        new(false, false, message, []);
}

/// <summary>
/// Faz 25: arXiv açık erişim arama sağlayıcısı (anahtar gerekmez).
///
/// Doğrulama: export.arxiv.org/api/query (Atom/XML) — 2026-12-27. Ücretsiz,
/// kayıt/anahtar yok. Kurallar: 10 sn timeout + iptal, sorgu başına bellek içi
/// önbellek, yalnız üst veri + bağlantı (tam metin indirilmez/yeniden yayımlanmaz),
/// offline/hata durumları ayrı bildirilir.
/// </summary>
public sealed class ArxivService
{
    private const string QueryUrl = "https://export.arxiv.org/api/query";

    public const string LicenseLabel =
        "arXiv — açık erişim bilimsel makale; telif yazarda kalır, kullanım esere göre değişir.";

    private readonly HttpClient _client;
    private readonly ConcurrentDictionary<string, IReadOnlyList<ArxivPaper>> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public ArxivService(HttpClient? client = null)
    {
        _client = client ?? new HttpClient();
        _client.Timeout = TimeSpan.FromSeconds(10);
        if (_client.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            _client.DefaultRequestHeaders.UserAgent.ParseAdd(
                "StudyOS/2.0 (offline-first personal study app)");
        }
    }

    public async Task<ArxivSearchOutcome> SearchAsync(
        string query, CancellationToken cancellationToken = default)
    {
        var trimmed = (query ?? "").Trim();
        if (trimmed.Length < 2)
        {
            return ArxivSearchOutcome.Failed("Arama için en az iki karakter yaz.");
        }

        if (_cache.TryGetValue(trimmed, out var cached))
        {
            return new ArxivSearchOutcome(true, false, null, cached);
        }

        var url = $"{QueryUrl}?search_query=all:{Uri.EscapeDataString(trimmed)}"
                  + "&start=0&max_results=5&sortBy=relevance";
        try
        {
            using var response = await _client.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return ArxivSearchOutcome.Failed($"arXiv {((int)response.StatusCode)} döndürdü.");
            }

            var xml = await response.Content.ReadAsStringAsync(cancellationToken);
            var papers = Parse(xml);
            _cache[trimmed] = papers;
            return new ArxivSearchOutcome(true, false, null, papers);
        }
        catch (HttpRequestException)
        {
            return ArxivSearchOutcome.Offline();
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return ArxivSearchOutcome.Offline();
        }
        catch (System.Xml.XmlException)
        {
            return ArxivSearchOutcome.Failed("arXiv yanıtı okunamadı; arama tekrar denenebilir.");
        }
    }

    /// <summary>
    /// Atom Feed ayrıştırıcı: namespace'ten bağımsız çalışır; başlıksız girişleri
    /// atar; başlık/özet çok satırlı metinleri tek satıra indirger.
    /// </summary>
    internal static IReadOnlyList<ArxivPaper> Parse(string xml)
    {
        var doc = XDocument.Parse(xml);
        var papers = new List<ArxivPaper>();
        foreach (var entry in doc.Descendants().Where(e => e.Name.LocalName == "entry"))
        {
            var id = ChildValue(entry, "id");
            var title = Normalize(ChildValue(entry, "title"));
            if (string.IsNullOrWhiteSpace(title)) continue;

            var summary = Normalize(ChildValue(entry, "summary"));
            var authors = string.Join(", ", entry.Elements()
                .Where(e => e.Name.LocalName == "author")
                .Select(a => a.Elements()
                    .FirstOrDefault(x => x.Name.LocalName == "name")?.Value)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Select(name => name!.Trim()));

            var published = ChildValue(entry, "published");
            var publishedLabel = published.Length >= 10 ? published[..10] : "";

            var alternate = entry.Elements()
                .FirstOrDefault(e => e.Name.LocalName == "link" &&
                                     (string?)e.Attribute("rel") == "alternate");
            var detailUrl = alternate?.Attribute("href")?.Value ?? id;
            // arXiv http:// döndürür; uygulama içinde güvenli https'e yükseltilir.
            if (detailUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                detailUrl = "https://" + detailUrl["http://".Length..];
            }

            papers.Add(new ArxivPaper(id, title, authors, summary, detailUrl, publishedLabel));
        }
        return papers;
    }

    private static string ChildValue(XElement parent, string localName) =>
        parent.Elements().FirstOrDefault(e => e.Name.LocalName == localName)?.Value?.Trim() ?? "";

    private static string Normalize(string? text) =>
        string.IsNullOrWhiteSpace(text)
            ? ""
            : System.Text.RegularExpressions.Regex.Replace(text.Trim(), @"\s+", " ");
}
