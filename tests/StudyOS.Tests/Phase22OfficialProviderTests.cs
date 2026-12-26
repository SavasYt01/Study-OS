using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>P22-02 — resmî sağlayıcılar: freeCodeCamp GraphQL metadata, Microsoft Learn ve YazBel bağlantıları.</summary>
public sealed class Phase22OfficialProviderTests
{
    // 2026-12 GraphQL şeması: üst düzey superblocks { name dashedName } listesi.
    private const string CurriculumJson =
        "{\"data\":{\"superblocks\":[" +
        "{\"dashedName\":\"responsive-web-design\",\"name\":\"Responsive Web Design\"}," +
        "{\"dashedName\":\"javascript-algorithms\",\"name\":\"JavaScript Algorithms and Data Structures\"}" +
        "]}}";

    // 2026-12 şeması: Superblock.title kaldırıldı (name); blocks string dizisi,
    // okunur başlıklar blockObjects üzerinden gelir.
    private const string SuperblockJson =
        "{\"data\":{\"superblock\":{\"name\":\"Responsive Web Design\"," +
        "\"dashedName\":\"responsive-web-design\",\"blocks\":[\"b1\",\"b2\"]," +
        "\"blockObjects\":[{\"dashedName\":\"b1\",\"name\":\"HTML Basics\"}," +
        "{\"dashedName\":\"b2\",\"name\":\"CSS Basics\"}]}}}";

    [Fact]
    public async Task FreeCodeCampSearch_MapsSuperblocksToMetadataItems()
    {
        var provider = CreateProvider(_ => JsonResponse(CurriculumJson));

        var result = await provider.SearchAsync(new SourceSearchRequest());

        Assert.Null(result.Error);
        Assert.Equal(2, result.Items.Count);
        var item = result.Items[0];
        Assert.Equal("responsive-web-design", item.SourceId);
        Assert.Equal("https://www.freecodecamp.org/learn/responsive-web-design/", item.Url);
        Assert.True(item.Capabilities.HasFlag(SourceCapabilities.MetadataOnly));
        Assert.True(item.Capabilities.HasFlag(SourceCapabilities.LinkOnly));
        Assert.Contains("CC BY-NC-SA", item.LicenseType);
        Assert.Equal("freecodecamp-curriculum", item.ProviderId);

        var filtered = await provider.SearchAsync(new SourceSearchRequest(Query: "javascript"));
        var filteredItem = Assert.Single(filtered.Items);
        Assert.Equal("javascript-algorithms", filteredItem.SourceId);
    }

    [Fact]
    public async Task FreeCodeCampImport_NeverDownloadsContent()
    {
        var provider = CreateProvider(_ => JsonResponse(CurriculumJson));

        var imported = await provider.ImportAsync(new SourceImportRequest("responsive-web-design"));

        Assert.False(imported.Success);
        Assert.False(string.IsNullOrEmpty(imported.Error));
    }

    [Fact]
    public async Task FreeCodeCampSearch_HttpError_ReturnsErrorResult()
    {
        var provider = CreateProvider(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        var result = await provider.SearchAsync(new SourceSearchRequest());

        Assert.NotNull(result.Error);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task FreeCodeCampSearch_GraphQlErrors_ReturnErrorResult()
    {
        var provider = CreateProvider(_ => JsonResponse("{\"errors\":[{\"message\":\"Cannot query field\"}]}"));

        var result = await provider.SearchAsync(new SourceSearchRequest());

        Assert.NotNull(result.Error);
        Assert.Contains("Cannot query field", result.Error);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task FreeCodeCampSearch_InvalidJson_ReturnsErrorResult()
    {
        var provider = CreateProvider(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("this is not json")
        });

        var result = await provider.SearchAsync(new SourceSearchRequest());

        Assert.NotNull(result.Error);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task FreeCodeCampSearch_NotFound_FallsBackToGraphqlPath()
    {
        var handler = new StubHttpMessageHandler(request =>
            request.RequestUri!.AbsolutePath.Contains("graphql", StringComparison.OrdinalIgnoreCase)
                ? JsonResponse(CurriculumJson)
                : new HttpResponseMessage(HttpStatusCode.NotFound));
        var provider = new FreeCodeCampCurriculumProvider(new HttpClient(handler));

        var result = await provider.SearchAsync(new SourceSearchRequest());

        Assert.Null(result.Error);
        Assert.Equal(2, result.Items.Count);
        Assert.Contains(handler.RequestUrls, url => url.Contains("graphql", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task FreeCodeCampDetails_ReturnsBlocks_AndUnknownBlockThrows()
    {
        var provider = CreateProvider(_ => JsonResponse(SuperblockJson));

        var detail = await provider.GetDetailsAsync("responsive-web-design");
        Assert.Contains("HTML Basics", detail.Description);
        Assert.Equal("https://www.freecodecamp.org/learn/responsive-web-design/", detail.Url);

        var notFoundProvider = CreateProvider(_ => JsonResponse("{\"data\":{\"superblock\":null}}"));
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => notFoundProvider.GetDetailsAsync("does-not-exist"));
    }

    [Fact]
    public async Task AppServices_RegistersOfficialProviders_AndRegistryIsolatesFailures()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var services = new AppServices(temp.Context);

        Assert.NotNull(services.SourceProviders.Get("microsoft-learn"));
        Assert.NotNull(services.SourceProviders.Get("yazbel"));
        Assert.NotNull(services.SourceProviders.Get("freecodecamp-curriculum"));

        var yazbel = await services.SourceProviders.Get("yazbel")!.SearchAsync(new SourceSearchRequest());
        var item = Assert.Single(yazbel.Items);
        Assert.Equal("https://github.com/yazbel/python", item.Url);
        Assert.Contains("CC BY-NC-SA", item.LicenseType);
        Assert.False(item.Capabilities.HasFlag(SourceCapabilities.OpenLicensedContent));

        var microsoft = await services.SourceProviders.Get("microsoft-learn")!.SearchAsync(new SourceSearchRequest());
        Assert.Equal(3, microsoft.Items.Count);
        Assert.All(microsoft.Items, item => Assert.DoesNotContain("api", item.Url, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Catalog_ContainsNewOfficialResources_AndBbcUrlIsCorrected()
    {
        EducationContentSeedService.ValidateCatalog();
        var resources = EducationContentCatalog.Resources;

        foreach (var key in new[]
                 {
                     "eba", "meb-aol", "btk-akademi", "gelecegiyazanlar", "patika", "datacamp",
                     "sololearn", "yazbel", "voa-learning", "test-english", "duolingo", "busuu",
                     "quizlet", "wordwall", "anki", "loecsen", "bikifi", "alonot", "sorubak",
                     "tonguc-akademi", "doping-hafiza", "limon-ders", "furkan-morova", "coddy",
                     "tolgahan", "dersimiz-ingilizce", "yaman-ingilizce", "temelden-ingilizce", "dil-kutusu"
                 })
        {
            Assert.Contains(resources, resource => resource.Key == key);
        }

        var bbc = resources.Single(resource => resource.Key == "bbc-learning");
        Assert.Equal("https://www.bbc.co.uk/learningenglish", bbc.Url);
        Assert.All(resources, resource => Assert.StartsWith("https://", resource.Url));

        // P22-06 örnek eşleştirmeleri: TYT sayı kümeleri -> EBA; To Be -> Test-English/BBC/VOA.
        var numbers = EducationContentCatalog.Topics.Single(topic => topic.Key == "tyt-mat-01");
        Assert.Contains("eba", numbers.ResourceKeys);
        Assert.Contains("bikifi", numbers.ResourceKeys);
        Assert.Contains("alonot", numbers.ResourceKeys);
        var toBe = EducationContentCatalog.Topics.Single(topic => topic.Key == "en-a1-01");
        Assert.Contains("test-english", toBe.ResourceKeys);
        Assert.Contains("bbc-learning", toBe.ResourceKeys);
        Assert.Contains("voa-learning", toBe.ResourceKeys);
    }

    [Fact]
    public async Task Seed_RegistersNewResources_AndIsIdempotent()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var seed = new EducationContentSeedService(repository);

        var inserted = await seed.SeedAsync();
        Assert.True(inserted > 0);

        foreach (var key in new[] { "eba", "yazbel", "voa-learning", "test-english" })
        {
            var rows = await repository.QueryAsync(
                "SELECT url FROM resource_catalog WHERE stable_key = $key;", ("$key", key));
            var row = Assert.Single(rows);
            Assert.StartsWith("https://", row.Text("url"));
        }

        // İkinci çalıştırma yeni kayıt üretmez; kullanıcı verisi korunur.
        var second = await new EducationContentSeedService(repository).SeedAsync();
        Assert.Equal(0, second);
    }

    private static FreeCodeCampCurriculumProvider CreateProvider(Func<HttpRequestMessage, HttpResponseMessage> responder) =>
        new(new HttpClient(new StubHttpMessageHandler(responder)));

    private static HttpResponseMessage JsonResponse(string json) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
    };

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder)
        : HttpMessageHandler
    {
        public List<string> RequestUrls { get; } = [];

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUrls.Add(request.RequestUri!.ToString());
            return Task.FromResult(responder(request));
        }
    }
}
