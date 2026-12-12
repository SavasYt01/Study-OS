using System.Net;
using System.Net.Http;
using System.Text;
using StudyOS.App.Data;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Faz 4: Öğretmen sağlayıcı mimarisi, fallback ve öğrenci bağlamı.</summary>
public sealed class AiProviderTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public void Dispose() => _temp.Dispose();

    private static StudentContext SampleContext() =>
        new(PendingReviews: 3, OpenTasks: 2, UnmasteredCards: 7, ContentTopics: 12,
            WeakTopics: ["Kesirler (tekrar gerekli)"], MistakeReasons: ["İşlem hatası (2)"]);

    private static HttpClient ErrorHttpClient(HttpStatusCode statusCode) => new(new StubHandler(statusCode));

    private sealed class StubHandler(HttpStatusCode statusCode) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (statusCode == HttpStatusCode.OK)
            {
                var json = request.RequestUri!.AbsolutePath.Contains("/api/generate")
                    ? """{"response":"Kesirleri eşit parçalara bölerek düşün."}"""
                    : """{"choices":[{"message":{"content":"Adım adım çözülelim."}}]}""";
                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                });
            }

            return Task.FromResult(new HttpResponseMessage(statusCode));
        }
    }

    // ------------------------------------------------------------ offline mod

    [Fact]
    public async Task OfflineProvider_AlwaysAvailable_AnswersWithoutNetwork()
    {
        var provider = new OfflineTutorProvider();
        var (available, _) = await provider.CheckAvailabilityAsync();

        Assert.True(available);
        var answer = await provider.AnswerAsync("tekrar ne yapmalıyım", SampleContext());
        Assert.Contains("3 açık kayıt", answer);
        Assert.Contains("İşlem hatası", answer);
    }

    // ------------------------------------------------------------ manager fallback

    [Fact]
    public async Task Manager_FallsBackToOffline_WhenExternalKeyMissing()
    {
        var manager = new AiProviderManager(_ =>
            Task.FromResult<IAiTutorProvider>(new ExternalTutorProvider(httpClient: ErrorHttpClient(HttpStatusCode.OK))));

        var answer = await manager.AskAsync(ExternalTutorProvider.KindName, "tekrar", SampleContext());

        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.NotNull(answer.FallbackReason);
        Assert.Contains("anahtar", answer.FallbackReason, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("3 açık kayıt", answer.Answer);
    }

    [Fact]
    public async Task Manager_FallsBackToOffline_OnUnauthorizedKey()
    {
        var manager = new AiProviderManager(_ =>
            Task.FromResult<IAiTutorProvider>(new ExternalTutorProvider(
                httpClient: ErrorHttpClient(HttpStatusCode.Unauthorized), apiKey: "gecersiz-anahtar")));

        var answer = await manager.AskAsync(ExternalTutorProvider.KindName, "tekrar", SampleContext());

        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.Contains("401/403", answer.FallbackReason);
    }

    [Fact]
    public async Task Manager_FallsBackToOffline_OnQuotaExceeded()
    {
        var manager = new AiProviderManager(_ =>
            Task.FromResult<IAiTutorProvider>(new ExternalTutorProvider(
                httpClient: ErrorHttpClient(HttpStatusCode.TooManyRequests), apiKey: "anahtar")));

        var answer = await manager.AskAsync(ExternalTutorProvider.KindName, "plan", SampleContext());

        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.Contains("429", answer.FallbackReason);
    }

    [Fact]
    public async Task Manager_FallsBackToOffline_WhenOllamaUnavailable()
    {
        var manager = new AiProviderManager(_ =>
            Task.FromResult<IAiTutorProvider>(new OllamaTutorProvider(httpClient: ErrorHttpClient(HttpStatusCode.NotFound))));

        var answer = await manager.AskAsync(OllamaTutorProvider.KindName, "tekrar", SampleContext());

        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.NotNull(answer.FallbackReason);
    }

    [Fact]
    public async Task Manager_UsesOfflineDirectly_WhenPreferredKindIsOffline()
    {
        var manager = new AiProviderManager(_ => throw new InvalidOperationException("fabrika çağrılmamalı"));

        var answer = await manager.AskAsync(OfflineTutorProvider.KindName, "tekrar", SampleContext());

        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.Null(answer.FallbackReason);
    }

    // ------------------------------------------------------------ providers succeed

    [Fact]
    public async Task OllamaProvider_ParsesResponse_OnSuccess()
    {
        var provider = new OllamaTutorProvider(httpClient: ErrorHttpClient(HttpStatusCode.OK));
        var (available, _) = await provider.CheckAvailabilityAsync();
        Assert.True(available);

        var answer = await provider.AnswerAsync("kesirler", SampleContext());
        Assert.Contains("Kesirleri", answer);
    }

    [Fact]
    public async Task ExternalProvider_ParsesResponse_OnSuccess()
    {
        var provider = new ExternalTutorProvider(httpClient: ErrorHttpClient(HttpStatusCode.OK), apiKey: "anahtar");
        var answer = await provider.AnswerAsync("denklem", SampleContext());
        Assert.Contains("Adım adım", answer);
    }

    // ------------------------------------------------------------ key protection

    [Fact]
    public void ProtectRoundTrip_RestoresKey_AndStoredValueIsNotPlaintext()
    {
        const string apiKey = "sk-test-1234567890";
        var stored = AiSettingsStore.Protect(apiKey);

        Assert.NotEqual(apiKey, stored);
        Assert.DoesNotContain("sk-test", stored);
        Assert.Equal(apiKey, AiSettingsStore.Unprotect(stored));
    }

    [Fact]
    public void Unprotect_ReturnsNull_ForCorruptValue()
    {
        Assert.Null(AiSettingsStore.Unprotect("bu-base64-degil!!!"));
        Assert.Null(AiSettingsStore.Unprotect(string.Empty));
    }

    // ------------------------------------------------------------ student context

    [Fact]
    public async Task StudentContextService_BuildsFromRealData()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);

        await repo.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Kesir tekrarı", ["status"] = "planned", ["planned_minutes"] = 25
        });
        await repo.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["mistake_reason"] = "İşlem hatası", ["is_mastered"] = 0
        });

        var service = new StudentContextService(repo);
        var context = await service.BuildAsync();

        Assert.Equal(1, context.OpenTasks);
        Assert.Contains(context.MistakeReasons, r => r.Contains("İşlem hatası"));
    }

    [Fact]
    public async Task StudentContextService_EmptyDatabase_YieldsEmptyContextWithoutThrowing()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);

        var context = await new StudentContextService(repo).BuildAsync();

        Assert.False(context.HasData);
        Assert.Equal(0, context.PendingReviews);
        Assert.Empty(context.WeakTopics);
        Assert.Empty(context.MistakeReasons);
    }
}
