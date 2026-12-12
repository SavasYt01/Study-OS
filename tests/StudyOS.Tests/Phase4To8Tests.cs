using System.Net;
using System.Net.Http;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 4: konu-tipe özgü öğretim stratejisi. Eşleşme yoksa genel varsayılan
/// döner; uydurma strateji üretilmez.
/// </summary>
public class SubjectStrategyTests
{
    [Fact]
    public void For_KnownTracks_ReturnSpecializedStrategies()
    {
        var math = SubjectStrategyCatalog.For("tyt-matematik");
        Assert.Equal("Matematik dersi", math.StrategyLabel);
        Assert.Equal("Adım adım çözüm", math.SolutionStepLabel);
        Assert.False(math.IsCodeOriented);

        var english = SubjectStrategyCatalog.For("ingilizce-a1");
        Assert.True(english.EncouragesVocabularyReview);

        var code = SubjectStrategyCatalog.For("csharp-baslangic");
        Assert.True(code.IsCodeOriented);
        Assert.Contains("çıktı", code.PracticeGuidance, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("bilinmeyen-rota")]
    public void For_UnknownTrack_ReturnsGenericDefault(string? trackKey)
    {
        var strategy = SubjectStrategyCatalog.For(trackKey);
        Assert.Equal("Genel ders", strategy.StrategyLabel);
        Assert.False(string.IsNullOrWhiteSpace(strategy.IntroGuidance));
    }
}

/// <summary>
/// Faz 5: nottan materyal üretimi. Çıkarımsal: yalnızca kaynak cümleleri
/// kullanılır; etiket zorunludur (kısım 10).
/// </summary>
public class StudyMaterialGeneratorTests
{
    private const string SampleNote =
        "Kesir, bir bütünün eşit parçalarını gösterir. Pay üstte, payda altta yer alır. " +
        "Payda sıfır olamaz çünkü sıfır parçaya bölme tanımsızdır. Kesirleri toplarken önce ortak payda bulunur. " +
        "Ortak payda için genellikle EKOK kullanılır. Kesirler sadeleştirilebilir ve karşılaştırılabilir.";

    [Fact]
    public void Generate_ProducesSummaryTermsAndCards()
    {
        var material = StudyMaterialGenerator.Generate("Kesirler notu", SampleNote,
            new DateTime(2026, 12, 12, 10, 0, 0, DateTimeKind.Utc));

        Assert.Equal("Kesirler notu", material.SourceTitle);
        Assert.False(string.IsNullOrWhiteSpace(material.Summary));
        Assert.Contains("Kesir", material.Summary, StringComparison.Ordinal); // kaynak cümlesinden
        Assert.Contains("kesir", material.KeyTerms); // notta en sık geçen terim
        Assert.True(material.Flashcards.Count > 0);
        Assert.All(material.Flashcards, card =>
            Assert.Contains(card.Front, card.Back, StringComparison.OrdinalIgnoreCase));
        Assert.Contains("2026-12-12", material.GeneratedAtLabel, StringComparison.Ordinal);
    }

    [Fact]
    public void Generate_EmptyBody_ReturnsEmptyMaterial_NotInventedContent()
    {
        var material = StudyMaterialGenerator.Generate("Boş", "   ");
        Assert.Equal("", material.Summary);
        Assert.Empty(material.KeyTerms);
        Assert.Empty(material.Flashcards);
    }

    [Fact]
    public void ToMarkdown_IncludesMandatoryDisclaimer()
    {
        var material = StudyMaterialGenerator.Generate("Not", SampleNote);
        var markdown = StudyMaterialGenerator.ToMarkdown(material);
        Assert.Contains("DOĞRULANMAMIŞ", markdown, StringComparison.Ordinal);
        Assert.Contains("## Özet", markdown, StringComparison.Ordinal);
        Assert.Contains("## Kelime kartları", markdown, StringComparison.Ordinal);
    }
}

/// <summary>
/// Faz 7: Open Library sağlayıcısı. Canlı API testlerde KULLANILMAZ; mock
/// HttpClient ile doğrulanır (kısım 18 kuralı).
/// </summary>
public class OpenLibraryServiceTests
{
    [Fact]
    public async Task Search_ParsesDocsIntoBooks()
    {
        const string json = """
            {"numFound":1,"docs":[
                {"title":"Matematik Sanatı","author_name":["Steven Strogatz"],"first_publish_year":2012,"key":"/works/OL123W"}
            ]}
            """;
        var service = new OpenLibraryService(FakeHttpClient(json));

        var outcome = await service.SearchAsync("matematik sanatı");

        Assert.True(outcome.Succeeded);
        Assert.False(outcome.WasOffline);
        var book = Assert.Single(outcome.Books);
        Assert.Equal("Matematik Sanatı", book.Title);
        Assert.Equal("Steven Strogatz", book.Authors);
        Assert.Equal(2012, book.FirstYear);
        Assert.Equal("https://openlibrary.org/works/OL123W", book.DetailUrl);
    }

    [Fact]
    public async Task Search_NetworkFailure_IsOfflineNotFakeEmpty()
    {
        var handler = new ThrowingHandler();
        var service = new OpenLibraryService(new HttpClient(handler));

        var outcome = await service.SearchAsync("kesirler");

        Assert.False(outcome.Succeeded);
        Assert.True(outcome.WasOffline);
        Assert.Contains("Çevrimdışı", outcome.ErrorMessage, StringComparison.Ordinal);
        Assert.Empty(outcome.Books);
    }

    [Fact]
    public async Task Search_ShortQuery_IsRejectedWithoutNetwork()
    {
        var handler = new ThrowingHandler(); // ağa hiç gidilmemeli
        var service = new OpenLibraryService(new HttpClient(handler));

        var outcome = await service.SearchAsync("a");

        Assert.False(outcome.Succeeded);
        Assert.False(handler.Called);
    }

    [Fact]
    public async Task Search_SameQueryTwice_UsesCache()
    {
        var handler = new CountingHandler(
            """{"numFound":0,"docs":[{"title":"Sıfıra Giden","first_publish_year":2000,"key":"/works/OL1W"}]}""");
        var service = new OpenLibraryService(new HttpClient(handler));

        var first = await service.SearchAsync("sıfıra giden");
        var second = await service.SearchAsync("Sıfıra Giden");

        Assert.True(first.Succeeded);
        Assert.True(second.Succeeded);
        Assert.Equal(1, handler.CallCount); // ikinci istek ağa gitmez (kısım 13: önbellek)
    }

    private static HttpClient FakeHttpClient(string json)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };
        return new HttpClient(new StaticHandler(response));
    }

    private sealed class StaticHandler(HttpResponseMessage response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(response);
    }

    private sealed class ThrowingHandler : HttpMessageHandler
    {
        public bool Called { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Called = true;
            throw new HttpRequestException("ağ yok");
        }
    }

    private sealed class CountingHandler(string json) : HttpMessageHandler
    {
        public int CallCount { get; private set; }
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            CallCount++;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
            });
        }
    }
}
