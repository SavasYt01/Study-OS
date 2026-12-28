using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P23 — "İnternet Kaynakları": konu başlığının Internet Archive (PDF/video),
/// Open Library (kitap), Wikipedia (makale) ve isteğe bağlı YouTube (video)
/// üzerinden canlı aranması. Sağlayıcılar yalıtılmıştır; hata durumunda sahte
/// veri üretilmez.
/// </summary>
public sealed class Phase23LessonSourceTests
{
    private const string ArchiveJson =
        "{\"response\":{\"numFound\":2,\"docs\":[" +
        "{\"identifier\":\"matematik-notlari\",\"title\":\"Matematik Notları\"," +
        "\"creator\":\"Yayınevi\",\"mediatype\":\"texts\",\"year\":\"2020\"}," +
        "{\"identifier\":\"matematik-dersi\",\"title\":\"Matematik Dersi\"," +
        "\"creator\":\"Eğitim Kanalı\",\"mediatype\":\"movies\",\"year\":\"2021\"}]}}";

    private const string OpenLibraryJson =
        "{\"docs\":[{\"title\":\"Matematik\",\"author_name\":[\"Ali Veli\"]," +
        "\"first_publish_year\":1999,\"key\":\"/works/OL123W\"}]}";

    private const string WikimediaJson =
        "{\"query\":{\"search\":[{\"title\":\"Matematik\"," +
        "\"snippet\":\"<span class=\\\"searchmatch\\\">Matematik</span> bilim dalıdır.\"}]}}";

    private const string YouTubeJson =
        "{\"items\":[{\"id\":{\"videoId\":\"vid123\"},\"snippet\":{" +
        "\"title\":\"Matematik Anlatım\",\"channelTitle\":\"Ders TV\"," +
        "\"publishedAt\":\"2024-05-01T00:00:00Z\"}}]}";

    private const string ArxivXml =
        "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" +
        "<feed xmlns=\"http://www.w3.org/2005/Atom\">\n" +
        "  <entry>\n" +
        "    <id>http://arxiv.org/abs/2401.12345v1</id>\n" +
        "    <published>2024-01-15T00:00:00Z</published>\n" +
        "    <title>Derivatives and Their\n      Applications</title>\n" +
        "    <summary>Derivatives describe rates of change.</summary>\n" +
        "    <author><name>Ali Veli</name></author>\n" +
        "    <author><name>Ayşe Demir</name></author>\n" +
        "    <link href=\"http://arxiv.org/abs/2401.12345v1\" rel=\"alternate\" type=\"text/html\"/>\n" +
        "  </entry>\n" +
        "</feed>";

    [Fact]
    public async Task ArchiveOrgSearch_ParsesDocs_AndBuildsDetailUrls()
    {
        var service = new ArchiveOrgService(ClientReturning(ArchiveJson));

        var result = await service.SearchAsync("matematik");

        Assert.True(result.Succeeded);
        Assert.Equal(2, result.Items.Count);
        var pdf = Assert.Single(result.Items, i => !i.IsVideo);
        Assert.Equal("Matematik Notları", pdf.Title);
        Assert.Equal("Yayınevi", pdf.Creator);
        Assert.Equal("2020", pdf.Year);
        Assert.Equal("https://archive.org/details/matematik-notlari", pdf.DetailUrl);
        var video = Assert.Single(result.Items, i => i.IsVideo);
        Assert.Equal("https://archive.org/details/matematik-dersi", video.DetailUrl);
    }

    [Fact]
    public async Task ArchiveOrgSearch_HttpError_ReturnsErrorWithoutFakeData()
    {
        var service = new ArchiveOrgService(ClientWith(
            _ => new HttpResponseMessage(HttpStatusCode.InternalServerError)));

        var result = await service.SearchAsync("matematik");

        Assert.False(result.Succeeded);
        Assert.Empty(result.Items);
        Assert.Contains("500", result.ErrorMessage);
    }

    [Fact]
    public async Task LessonSourceSearch_CombinesAllProviders_WithKindsAndLicenses()
    {
        var service = CreateService();

        var result = await service.SearchAsync("matematik", youTubeApiKey: "test-key");

        Assert.True(result.Succeeded);
        Assert.Contains(LessonSourceKind.Video, result.Items.Select(i => i.Kind));
        Assert.Contains(LessonSourceKind.Pdf, result.Items.Select(i => i.Kind));
        Assert.Contains(LessonSourceKind.Kitap, result.Items.Select(i => i.Kind));
        Assert.Contains(LessonSourceKind.Makale, result.Items.Select(i => i.Kind));
        Assert.Contains(result.Items, i => i.Provider == "arXiv");
        Assert.All(result.Items, item =>
        {
            Assert.StartsWith("https://", item.Url);
            Assert.False(string.IsNullOrWhiteSpace(item.LicenseLabel));
            Assert.False(string.IsNullOrWhiteSpace(item.KindLabel));
        });
        Assert.Contains("Internet Archive", result.StatusMessage);
        Assert.Contains("Open Library", result.StatusMessage);
        Assert.Contains("Wikipedia", result.StatusMessage);
        Assert.Contains("YouTube", result.StatusMessage);
        Assert.Contains("arXiv", result.StatusMessage);
    }

    [Fact]
    public async Task LessonSourceSearch_WithoutYouTubeKey_SkipsYouTubeButKeepsOthers()
    {
        var service = CreateService();

        var result = await service.SearchAsync("matematik", youTubeApiKey: null);

        Assert.True(result.Succeeded);
        Assert.Contains(LessonSourceKind.Pdf, result.Items.Select(i => i.Kind));
        Assert.DoesNotContain(result.Items, i =>
            i.Provider == "YouTube" && i.Url.Contains("vid123", StringComparison.Ordinal));
    }

    [Fact]
    public async Task LessonSourceSearch_OneProviderFails_OthersStillReturn()
    {
        // Internet Archive 500 dönerse arama yine başarılı olmalı (yalıtım).
        var service = CreateService(archiveJson: null);

        var result = await service.SearchAsync("matematik", youTubeApiKey: null);

        Assert.True(result.Succeeded);
        Assert.Contains(LessonSourceKind.Kitap, result.Items.Select(i => i.Kind));
        Assert.Contains(LessonSourceKind.Makale, result.Items.Select(i => i.Kind));
        Assert.DoesNotContain(result.Items, i => i.Kind == LessonSourceKind.Pdf);
        Assert.Contains("Internet Archive", result.StatusMessage);
        Assert.Contains("ulaşılamadı", result.StatusMessage);
    }

    [Fact]
    public async Task LessonSourceSearch_AllProvidersFail_ReturnsFailureWithNoItems()
    {
        var failing = new LessonSourceService(
            new OpenLibraryService(ClientWith(Error)),
            new WikimediaService(ClientWith(Error)),
            new ArchiveOrgService(ClientWith(Error)),
            new YouTubeService(ClientWith(Error)),
            new ArxivService(ClientWith(Error)));

        var result = await failing.SearchAsync("matematik", youTubeApiKey: "test-key");

        Assert.False(result.Succeeded);
        Assert.Empty(result.Items);
        Assert.False(string.IsNullOrWhiteSpace(result.StatusMessage));
    }

    [Fact]
    public async Task LessonSourceSearch_ShortQuery_FailsFastWithoutHttp()
    {
        var handler = new CountingHandler();
        var service = new LessonSourceService(
            new OpenLibraryService(new HttpClient(handler)),
            new WikimediaService(new HttpClient(handler)),
            new ArchiveOrgService(new HttpClient(handler)),
            new YouTubeService(new HttpClient(handler)),
            new ArxivService(new HttpClient(handler)));

        var result = await service.SearchAsync("ab");

        Assert.False(result.Succeeded);
        Assert.Empty(result.Items);
        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task LessonViewModel_SearchInternetSources_PopulatesResultsAndResetsOnTopicChange()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var learning = new LearningHubViewModel(new EducationContentService(repository), repository);
        var billy = new AiTutorViewModel(repository);
        var viewModel = new LessonViewModel(
            learning, billy, youTubeKeyProvider: null, sources: CreateService());

        viewModel.SourceQuery = "matematik";
        await viewModel.SearchInternetSourcesCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasInternetSources);
        Assert.NotEmpty(viewModel.InternetSources);
        Assert.False(viewModel.IsSourceSearchBusy);
        Assert.Contains("kaynak bulundu", viewModel.SourceSearchStatus);

        // Konu değişince sonuçlar temizlenir, sorgu yeni konu başlığına döner.
        learning.SelectedTopic = new TopicListItem(
            "topic-key", "track-key", "Paragraf", "", "new", "ready", 15);

        Assert.Empty(viewModel.InternetSources);
        Assert.False(viewModel.HasInternetSources);
        Assert.Equal("Paragraf", viewModel.SourceQuery);
        Assert.Contains("Paragraf", viewModel.SourceSearchStatus);
    }

    [Fact]
    public async Task LessonViewModel_EmptyQuery_ShowsGuidanceWithoutSearching()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var handler = new CountingHandler();
        var service = new LessonSourceService(
            new OpenLibraryService(new HttpClient(handler)),
            new WikimediaService(new HttpClient(handler)),
            new ArchiveOrgService(new HttpClient(handler)),
            new YouTubeService(new HttpClient(handler)),
            new ArxivService(new HttpClient(handler)));
        var learning = new LearningHubViewModel(new EducationContentService(repository), repository);
        var viewModel = new LessonViewModel(
            learning, new AiTutorViewModel(repository), null, service);

        viewModel.SourceQuery = " ";
        await viewModel.SearchInternetSourcesCommand.ExecuteAsync(null);

        Assert.False(viewModel.HasInternetSources);
        Assert.Contains("üç karakter", viewModel.SourceSearchStatus);
        Assert.Equal(0, handler.CallCount);
    }

    private static LessonSourceService CreateService(string? archiveJson = ArchiveJson) => new(
        new OpenLibraryService(ClientReturning(OpenLibraryJson)),
        new WikimediaService(ClientReturning(WikimediaJson)),
        archiveJson is null
            ? new ArchiveOrgService(ClientWith(Error))
            : new ArchiveOrgService(ClientReturning(archiveJson)),
        new YouTubeService(ClientReturning(YouTubeJson)),
        new ArxivService(ClientReturning(ArxivXml)));

    private static readonly Func<HttpRequestMessage, HttpResponseMessage> Error =
        _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);

    private static HttpClient ClientReturning(string json) =>
        ClientWith(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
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

    private sealed class CountingHandler : HttpMessageHandler
    {
        public int CallCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
