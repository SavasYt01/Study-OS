using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Services.Integration;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P25 — İnternet Kaynakları genişletme: arXiv açık erişim bilimsel makale
/// sağlayıcısı (anahtar gerekmez) ve diğer sağlayıcılarla yalıtım. Sağlayıcı
/// hata verirse sahte veri üretilmez; arama yine de diğer kaynaklardan döner.
/// </summary>
public sealed class Phase25InternetSourcesTests
{
    private const string AtomFeed =
        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
        "<feed xmlns=\"http://www.w3.org/2005/Atom\">\n" +
        "  <title>arXiv Query</title>\n" +
        "  <entry>\n" +
        "    <id>http://arxiv.org/abs/2401.12345v1</id>\n" +
        "    <published>2024-01-15T00:00:00Z</published>\n" +
        "    <title>Derivatives and Their\n      Applications</title>\n" +
        "    <summary>Derivatives describe rates of change in a function.</summary>\n" +
        "    <author><name>Ali Veli</name></author>\n" +
        "    <author><name>Ayşe Demir</name></author>\n" +
        "    <link href=\"http://arxiv.org/abs/2401.12345v1\" rel=\"alternate\" type=\"text/html\"/>\n" +
        "  </entry>\n" +
        "  <entry>\n" +
        "    <id>http://arxiv.org/abs/2402.67890v2</id>\n" +
        "    <published>2024-02-20T00:00:00Z</published>\n" +
        "    <title>Linear Algebra Foundations</title>\n" +
        "    <summary>A survey of vector spaces.</summary>\n" +
        "    <author><name>Mehmet Kaya</name></author>\n" +
        "    <link href=\"http://arxiv.org/abs/2402.67890v2\" rel=\"alternate\" type=\"text/html\"/>\n" +
        "  </entry>\n" +
        "</feed>";

    [Fact]
    public async Task ArxivSearch_ParsesAtomFeed_NormalizesTextAndBuildsUrls()
    {
        var service = new ArxivService(ClientReturning(AtomFeed));

        var result = await service.SearchAsync("derivative");

        Assert.True(result.Succeeded);
        Assert.False(result.WasOffline);
        Assert.Null(result.ErrorMessage);
        Assert.Equal(2, result.Papers.Count);

        var first = result.Papers[0];
        // Başlık/özet çok satırlı gelir; tek satıra indirgenir.
        Assert.Equal("Derivatives and Their Applications", first.Title);
        Assert.Equal("Ali Veli, Ayşe Demir", first.Authors);
        Assert.Equal("2024-01-15", first.PublishedLabel);
        // arXiv http:// döndürür; hizmet https'e yükseltir.
        Assert.Equal("https://arxiv.org/abs/2401.12345v1", first.DetailUrl);
        Assert.False(string.IsNullOrWhiteSpace(first.Summary));

        var second = result.Papers[1];
        Assert.Equal("2024-02-20", second.PublishedLabel);
        Assert.StartsWith("https://arxiv.org/abs/", second.DetailUrl);
    }

    [Fact]
    public async Task ArxivSearch_HttpError_ReturnsErrorWithoutFakeData()
    {
        var service = new ArxivService(
            ClientWith(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError)));

        var result = await service.SearchAsync("derivative");

        Assert.False(result.Succeeded);
        Assert.False(result.WasOffline);
        Assert.Empty(result.Papers);
        Assert.Contains("500", result.ErrorMessage);
    }

    [Fact]
    public async Task ArxivSearch_ConnectionFailure_ReturnsOffline()
    {
        var service = new ArxivService(ClientWith(_ => throw new HttpRequestException("down")));

        var result = await service.SearchAsync("derivative");

        Assert.False(result.Succeeded);
        Assert.True(result.WasOffline);
        Assert.Empty(result.Papers);
        Assert.Contains("Çevrimdışı", result.ErrorMessage);
    }

    [Fact]
    public async Task ArxivSearch_InvalidXml_ReturnsFailureNotCrash()
    {
        var service = new ArxivService(ClientReturning("<feed><entry>bozuk"));

        var result = await service.SearchAsync("derivative");

        Assert.False(result.Succeeded);
        Assert.False(result.WasOffline);
        Assert.Empty(result.Papers);
        Assert.Contains("okunamadı", result.ErrorMessage);
    }

    [Fact]
    public async Task ArxivSearch_ShortQuery_FailsFastWithoutHttp()
    {
        var handler = new CountingHandler();
        var service = new ArxivService(new HttpClient(handler));

        var result = await service.SearchAsync("a");

        Assert.False(result.Succeeded);
        Assert.Empty(result.Papers);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task ArxivSearch_SameQueryTwice_UsesCacheWithoutSecondHttp()
    {
        var handler = new CountingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(AtomFeed, Encoding.UTF8, "application/atom+xml"),
        });
        var service = new ArxivService(new HttpClient(handler));

        var first = await service.SearchAsync("derivative");
        var second = await service.SearchAsync("derivative");

        Assert.True(first.Succeeded);
        Assert.True(second.Succeeded);
        // Önbellek: ikinci arama HTTP çağrısı yapmaz.
        Assert.Equal(1, handler.CallCount);
        Assert.Equal(first.Papers[0].Title, second.Papers[0].Title);
    }

    [Fact]
    public async Task LessonSourceSearch_ArxivFails_OthersStillReturn()
    {
        // arXiv 500 dönerse arama yine başarılı olmalı (sağlayıcı yalıtımı).
        var service = new LessonSourceService(
            new OpenLibraryService(ClientReturning(
                "{\"docs\":[{\"title\":\"Matematik\",\"author_name\":[\"Ali Veli\"]," +
                "\"first_publish_year\":1999,\"key\":\"/works/OL123W\"}]}")),
            new WikimediaService(ClientReturning(
                "{\"query\":{\"search\":[{\"title\":\"Matematik\"," +
                "\"snippet\":\"Matematik bilim dalıdır.\"}]}}")),
            new ArchiveOrgService(ClientReturning(
                "{\"response\":{\"numFound\":1,\"docs\":[{\"identifier\":\"mat-not\"," +
                "\"title\":\"Matematik Notları\",\"creator\":\"Yayınevi\"," +
                "\"mediatype\":\"texts\",\"year\":\"2020\"}]}}")),
            new YouTubeService(ClientWith(Error)),
            new ArxivService(ClientWith(Error)));

        var result = await service.SearchAsync("matematik", youTubeApiKey: null);

        Assert.True(result.Succeeded);
        Assert.Contains(result.Items, i => i.Provider == "Open Library");
        Assert.Contains(result.Items, i => i.Provider == "Wikipedia (Türkçe)");
        Assert.Contains(result.Items, i => i.Provider == "Internet Archive");
        Assert.DoesNotContain(result.Items, i => i.Provider == "arXiv");
        Assert.Contains("arXiv", result.StatusMessage);
        Assert.Contains("ulaşılamadı", result.StatusMessage);
    }

    [Fact]
    public async Task LessonSourceSearch_ArxivPapers_AreMakaleWithLicense()
    {
        var service = new LessonSourceService(
            new OpenLibraryService(ClientWith(Error)),
            new WikimediaService(ClientWith(Error)),
            new ArchiveOrgService(ClientWith(Error)),
            new YouTubeService(ClientWith(Error)),
            new ArxivService(ClientReturning(AtomFeed)));

        var result = await service.SearchAsync("derivative", youTubeApiKey: null);

        Assert.True(result.Succeeded);
        Assert.Equal(2, result.Items.Count);
        Assert.All(result.Items, i =>
        {
            Assert.Equal(LessonSourceKind.Makale, i.Kind);
            Assert.Equal("arXiv", i.Provider);
            Assert.Equal("Makale", i.KindLabel);
            Assert.Contains("arXiv", i.LicenseLabel);
            Assert.StartsWith("https://", i.Url);
            // arXiv yalnız bağlantı verir; indirme sunulmaz.
            Assert.False(i.CanDownload);
        });
        Assert.Contains("2024", result.Items[0].Subtitle);
    }

    private static readonly Func<HttpRequestMessage, HttpResponseMessage> Error =
        _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);

    private static HttpClient ClientReturning(string body) =>
        ClientWith(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        });

    private static HttpClient ClientWith(Func<HttpRequestMessage, HttpResponseMessage> responder) =>
        new(new StubHandler(responder));

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }

    private sealed class CountingHandler(
        Func<HttpRequestMessage, HttpResponseMessage>? responder = null) : HttpMessageHandler
    {
        public int CallCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            var message = responder is null
                ? new HttpResponseMessage(HttpStatusCode.OK)
                : responder(request);
            return Task.FromResult(message);
        }
    }
}
