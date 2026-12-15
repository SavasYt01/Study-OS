using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Services.Integration;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 10 — YouTube aramasının mock HTTP testleri: canlı API gerekmeden
/// anahtar yokluğu, kota, offline, bozuk JSON ve başarı durumları ayrılır;
/// asla sahte boş sonuç döndürülmez.
/// </summary>
public class Phase10YouTubeSearchTests
{
    private sealed class FakeHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _respond;
        public int CallCount { get; private set; }

        public FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) => _respond = respond;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(_respond(request));
        }
    }

    private static HttpResponseMessage Json(string body, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status) { Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json") };

    [Fact]
    public async Task Search_NoApiKey_ReportsNeedApiKey_WithoutNetworkCall()
    {
        var handler = new FakeHandler(_ => Json("{}"));
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("geometri", apiKey: null);

        Assert.False(outcome.Succeeded);
        Assert.True(outcome.NeedsApiKey);
        Assert.Contains("API anahtarı", outcome.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(outcome.Videos);
        Assert.Equal(0, handler.CallCount); // anahtar yokken istek atılmaz
    }

    [Fact]
    public async Task Search_ShortQuery_FailsFastWithoutNetworkCall()
    {
        var handler = new FakeHandler(_ => Json("{}"));
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("a", "anahtar");

        Assert.False(outcome.Succeeded);
        Assert.False(outcome.NeedsApiKey);
        Assert.Contains("iki karakter", outcome.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task Search_Success_ParsesOnlyApiFields()
    {
        const string body = """
            {"items":[
              {"id":{"videoId":"abc123"},"snippet":{"title":"Geometri 1","channelTitle":"Kanal","publishedAt":"2026-01-05T10:00:00Z"}},
              {"id":{"playlistId":"PLxxx"},"snippet":{"title":"Liste","channelTitle":"Kanal"}},
              {"id":{},"snippet":{"title":"Video ID'siz","channelTitle":"K"}}
            ]}
            """;
        var handler = new FakeHandler(_ => Json(body));
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("geometri", "test-anahtar");

        Assert.True(outcome.Succeeded);
        Assert.False(outcome.NeedsApiKey);
        Assert.False(outcome.QuotaExceeded);
        Assert.False(outcome.WasOffline);
        var video = Assert.Single(outcome.Videos); // videoId'siz ve playlist kayıtları atlanır
        Assert.Equal("abc123", video.VideoId);
        Assert.Equal("Geometri 1", video.Title);
        Assert.Equal("Kanal", video.Channel);
        Assert.Equal("2026-01-05", video.PublishedLabel);
        Assert.Equal("https://www.youtube.com/watch?v=abc123", video.WatchUrl);
        Assert.Equal(1, handler.CallCount);
    }

    [Fact]
    public async Task Search_SameQueryTwice_UsesCache_SingleNetworkCall()
    {
        var handler = new FakeHandler(_ =>
            Json("""{"items":[{"id":{"videoId":"v1"},"snippet":{"title":"T","channelTitle":"C"}}]}"""));
        var service = new YouTubeService(new HttpClient(handler));

        var first = await service.SearchAsync("trigonometri", "anahtar");
        var second = await service.SearchAsync("trigonometri", "anahtar");

        Assert.True(first.Succeeded);
        Assert.True(second.Succeeded);
        Assert.Single(second.Videos);
        Assert.Equal(1, handler.CallCount); // ikinci arama kota harcamaz
    }

    [Fact]
    public async Task Search_QuotaExceeded_IsDistinguishedFromOther403()
    {
        var handler = new FakeHandler(_ =>
            Json("""{"error":{"errors":[{"reason":"quotaExceeded"}]}}""", HttpStatusCode.Forbidden));
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("fizik", "anahtar");

        Assert.False(outcome.Succeeded);
        Assert.True(outcome.QuotaExceeded);
        Assert.Contains("kota", outcome.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(outcome.Videos);
    }

    [Fact]
    public async Task Search_ApiKeyRejected403_IsReportedAsKeyProblem()
    {
        var handler = new FakeHandler(_ =>
            Json("""{"error":{"errors":[{"reason":"keyInvalid"}]}}""", HttpStatusCode.Forbidden));
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("kimya", "yanlis-anahtar");

        Assert.False(outcome.Succeeded);
        Assert.False(outcome.QuotaExceeded);
        Assert.Contains("403", outcome.ErrorMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Search_ServerError_ReportsHonestFailure()
    {
        var handler = new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("biyoloji", "anahtar");

        Assert.False(outcome.Succeeded);
        Assert.False(outcome.WasOffline);
        Assert.Contains("500", outcome.ErrorMessage, StringComparison.Ordinal);
        Assert.Empty(outcome.Videos);
    }

    [Fact]
    public async Task Search_MalformedJson_ReportsRetryableFailure()
    {
        var handler = new FakeHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            { Content = new StringContent("{bozuk json", System.Text.Encoding.UTF8, "application/json") });
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("tarih", "anahtar");

        Assert.False(outcome.Succeeded);
        Assert.Contains("okunamadı", outcome.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(outcome.Videos);
    }

    [Fact]
    public async Task Search_NetworkDown_ReportsOfflineNotFakeEmpty()
    {
        var handler = new FakeHandler(_ => throw new HttpRequestException("ağ yok"));
        var service = new YouTubeService(new HttpClient(handler));

        var outcome = await service.SearchAsync("coğrafya", "anahtar");

        Assert.False(outcome.Succeeded);
        Assert.True(outcome.WasOffline);
        Assert.Contains("Çevrimdışı", outcome.ErrorMessage, StringComparison.OrdinalIgnoreCase);
        // Offline asla "başarılı + boş liste" gibi sunulmaz.
        Assert.Empty(outcome.Videos);
    }
}
