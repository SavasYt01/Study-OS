using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz B — Multi-cloud AI: Groq/Gemini serialization, kullanım sayacı,
/// onaylı failover, gizlilik varsayılanı ve ayrı DPAPI anahtarları.
/// Gerçek ağ çağrısı yoktur; tüm HTTP sahte handler üzerindedir.
/// </summary>
public sealed class MultiCloudAiTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;

    public MultiCloudAiTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    private static StudentContext SampleContext() =>
        new(PendingReviews: 1, OpenTasks: 1, UnmasteredCards: 2, ContentTopics: 3,
            WeakTopics: ["Kesirler"], MistakeReasons: ["İşlem hatası"]);

    private sealed record CapturedRequest(
        string Uri, string Body, string? Authorization, string? ApiKey);

    private sealed class StubHttpHandler(
        Func<HttpRequestMessage, string, HttpResponseMessage> responder) : HttpMessageHandler
    {
        public List<CapturedRequest> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null
                ? string.Empty
                : await request.Content.ReadAsStringAsync(cancellationToken);
            string? apiKey = null;
            if (request.Headers.TryGetValues("x-goog-api-key", out var values))
                apiKey = values.FirstOrDefault();
            Requests.Add(new CapturedRequest(
                request.RequestUri?.ToString() ?? string.Empty,
                body,
                request.Headers.Authorization?.ToString(),
                apiKey));
            return responder(request, body);
        }
    }

    private static HttpResponseMessage Json(
        string json, HttpStatusCode statusCode = HttpStatusCode.OK) =>
        new(statusCode) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private sealed class FakeCloudProvider(
        string kind, string response, bool throwError = false) : IAiTutorProvider, ITutorChatProvider
    {
        public string Kind => kind;
        public int ChatCalls { get; private set; }

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(
            CancellationToken cancellationToken = default) => Task.FromResult((true, "sahte hazır"));

        public Task<string> AnswerAsync(
            string question, StudentContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult(response);

        public Task<(string Text, string Model)> ChatAsync(
            string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
            CancellationToken cancellationToken = default)
        {
            ChatCalls++;
            if (throwError) throw new AiProviderError("birincil sağlayıcı hatası");
            return Task.FromResult((response, kind + "-model"));
        }
    }

    private sealed class CapturingChatProvider : IAiTutorProvider, ITutorChatProvider
    {
        public string Kind => GroqTutorProvider.KindName;
        public string? LastSystemPrompt { get; private set; }

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(
            CancellationToken cancellationToken = default) => Task.FromResult((true, "sahte hazır"));

        public Task<string> AnswerAsync(
            string question, StudentContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult("yanıt");

        public Task<(string Text, string Model)> ChatAsync(
            string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
            CancellationToken cancellationToken = default)
        {
            LastSystemPrompt = systemPrompt;
            return Task.FromResult(("yanıt", "groq-test-model"));
        }
    }

    [Fact]
    public async Task CloudProviders_SerializeChat_AndTrackUsageAndRateLimit()
    {
        var usage = new AiUsageService(_repository);
        var student = SampleContext();

        // Groq: OpenAI uyumlu istek + token usage + günlük sayaç.
        var groqHandler = new StubHttpHandler((_, _) => Json(
            "{\"choices\":[{\"message\":{\"role\":\"assistant\",\"content\":\"Groq yanıtı\"}}]," +
            "\"usage\":{\"prompt_tokens\":10,\"completion_tokens\":5,\"total_tokens\":15}}"));
        using var groqHttp = new HttpClient(groqHandler);
        var groq = new GroqTutorProvider(groqHttp, apiKey: "groq-test-key", usageService: usage);

        var (groqText, groqModel) = await groq.ChatAsync(
            "sistem prompt", [
                ChatTurn.User("merhaba"),
                ChatTurn.Assistant("önceki yanıt"),
                ChatTurn.User("devam")
            ], student);

        Assert.Equal("Groq yanıtı", groqText);
        Assert.Equal("openai/gpt-oss-120b", groqModel);
        Assert.Equal(15, groq.LastUsage?.TotalTokens);
        var groqRequest = Assert.Single(groqHandler.Requests);
        Assert.Contains("api.groq.com/openai/v1/chat/completions", groqRequest.Uri);
        Assert.Equal("Bearer groq-test-key", groqRequest.Authorization);
        Assert.Contains("gpt-oss-120b", groqRequest.Body);
        Assert.Contains("system", groqRequest.Body);
        Assert.Contains("assistant", groqRequest.Body);

        var groqDay = await usage.GetDayAsync(GroqTutorProvider.KindName);
        Assert.Equal(1, groqDay.Requests);
        Assert.Equal(1, groqDay.Succeeded);
        Assert.Equal(15, groqDay.TotalTokens);

        // Gemini: generateContent dönüşümü + usageMetadata + ayrı sayaç.
        var geminiHandler = new StubHttpHandler((_, _) => Json(
            "{\"candidates\":[{\"content\":{\"parts\":[{\"text\":\"Gemini \"},{\"text\":\"yanıtı\"}]}}]," +
            "\"usageMetadata\":{\"promptTokenCount\":20,\"candidatesTokenCount\":10,\"totalTokenCount\":30}}"));
        using var geminiHttp = new HttpClient(geminiHandler);
        var gemini = new GeminiTutorProvider(geminiHttp, apiKey: "gemini-test-key", usageService: usage);

        var (geminiText, geminiModel) = await gemini.ChatAsync(
            "sistem prompt", [ChatTurn.User("merhaba"), ChatTurn.Assistant("önceki")], student);

        Assert.Equal("Gemini yanıtı", geminiText);
        Assert.Equal("gemini-helium", geminiModel);
        Assert.Equal(30, gemini.LastUsage?.TotalTokens);
        var geminiRequest = Assert.Single(geminiHandler.Requests);
        Assert.Contains("generativelanguage.googleapis.com/v1beta/models/gemini-helium:generateContent", geminiRequest.Uri);
        Assert.Equal("gemini-test-key", geminiRequest.ApiKey);
        Assert.Contains("system_instruction", geminiRequest.Body);
        Assert.Contains("model", geminiRequest.Body);

        var geminiDay = await usage.GetDayAsync(GeminiTutorProvider.KindName);
        Assert.Equal(1, geminiDay.Requests);
        Assert.Equal(1, geminiDay.Succeeded);
        Assert.Equal(30, geminiDay.TotalTokens);

        // 429 + Retry-After: hata kodu ve bekleme süresi sayaçta tutulur.
        var limitedHandler = new StubHttpHandler((_, _) =>
        {
            var response = Json("{\"error\":\"rate limit\"}", HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new System.Net.Http.Headers.RetryConditionHeaderValue(TimeSpan.FromSeconds(2));
            return response;
        });
        using var limitedHttp = new HttpClient(limitedHandler);
        var limited = new GroqTutorProvider(limitedHttp, apiKey: "groq-test-key", usageService: usage);

        var error = await Assert.ThrowsAsync<AiProviderError>(() =>
            limited.ChatAsync("sistem", [ChatTurn.User("soru")], student));
        Assert.Equal(HttpStatusCode.TooManyRequests, error.StatusCode);
        Assert.Equal(TimeSpan.FromSeconds(2), error.RetryAfter);

        var limitedDay = await usage.GetDayAsync(GroqTutorProvider.KindName);
        Assert.Equal(2, limitedDay.Requests);
        Assert.Equal(1, limitedDay.Succeeded);
        Assert.Equal(1, limitedDay.Failed);
        Assert.Equal(429, limitedDay.LastStatusCode);
        Assert.Equal(2, limitedDay.RetryAfterSeconds);
    }

    [Fact]
    public async Task AutoProvider_FailoverRequiresExplicitConsent()
    {
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.PrimaryProviderKey, GroqTutorProvider.KindName);
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.SecondaryProviderKey, GeminiTutorProvider.KindName);

        var primary = new FakeCloudProvider(GroqTutorProvider.KindName, "birincil", throwError: true);
        var secondary = new FakeCloudProvider(GeminiTutorProvider.KindName, "ikincil");
        var auto = new AutoTutorProvider(_repository, kind => Task.FromResult<IAiTutorProvider>(
            kind == GroqTutorProvider.KindName ? primary : secondary));
        var manager = new AiProviderManager(kind => Task.FromResult<IAiTutorProvider>(
            kind == AutoTutorProvider.KindName ? auto :
            kind == GroqTutorProvider.KindName ? primary : secondary));
        var student = SampleContext();

        // Failover kapalı: ikincil sağlayıcıya istek gitmez, offline fallback.
        var answer = await manager.AskChatAsync(
            AutoTutorProvider.KindName, "sistem", [ChatTurn.User("soru")], student);
        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.NotNull(answer.FallbackReason);
        Assert.Equal(0, secondary.ChatCalls);

        // Failover açık ama çapraz veri onayı yok: hâlâ geçiş yok.
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.FailoverEnabledKey, "true");
        answer = await manager.AskChatAsync(
            AutoTutorProvider.KindName, "sistem", [ChatTurn.User("soru")], student);
        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.Equal(0, secondary.ChatCalls);

        // CrossProviderConsent tek başına yeterli değil: Gemini'nin AYRI onayı da gerekir.
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.CrossProviderConsentKey, "true");
        answer = await manager.AskChatAsync(
            AutoTutorProvider.KindName, "sistem", [ChatTurn.User("soru")], student);
        Assert.Equal(OfflineTutorProvider.KindName, answer.ProviderKind);
        Assert.Equal(0, secondary.ChatCalls);
        Assert.NotNull(answer.FallbackReason);

        // Hem failover hem çapraz onay hem de Gemini'nin ayrı onayı verildiğinde
        // ikincil sağlayıcı kullanılır; başarılı cloud yanıtında fallback reason boş kalır.
        await AiSettingsStore.SetAsync(_repository, AiProviderPreference.GeminiPrivacyConsentKey, "true");
        answer = await manager.AskChatAsync(
            AutoTutorProvider.KindName, "sistem", [ChatTurn.User("soru")], student);
        Assert.Equal(GeminiTutorProvider.KindName, answer.ProviderKind);
        Assert.Equal("ikincil", answer.Answer);
        Assert.Equal(1, secondary.ChatCalls);
        Assert.Null(answer.FallbackReason);
    }

    [Fact]
    public async Task PrivacyContext_DefaultOff_AndSettingsPersistSeparateEncryptedKeys()
    {
        // Varsayılan gizlilik ayarı kapalı.
        Assert.False(await AiProviderPreference.IsLearningContextSharingAllowedAsync(_repository));

        var memory = new StudentMemoryService(_repository);
        await memory.AddAsync(
            "negatif sayılarda zorlanıyor", "fact", "tyt-mat-01", StudentMemoryService.SourceUser);

        var external = new ExternalLearningService(_repository);
        var courseId = await external.AddCourseAsync(new ExternalCourseDraft(
            "sorbil", "course-1", "Gizli Kurs", "İngilizce", "A1", "https://www.sorbil.org/"));
        await external.AddEventAsync(new ExternalLearningEventDraft(
            courseId, "lesson_completed", DateTime.UtcNow.ToString("O"), 12, "completed",
            ExternalEventId: "evt-1", UserNote: "gizli not", DataOrigin: "manual"));

        var capturing = new CapturingChatProvider();
        var manager = new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(capturing));
        var orchestrator = new TutorOrchestrator(
            _repository, manager, new StudentContextService(_repository),
            new EducationContentService(_repository), new TeachingSessionService(_repository));
        var request = new TutorRequest(
            "merhaba", TutorRequest.ModeChat, GroqTutorProvider.KindName, SampleContext(),
            TopicKey: "tyt-mat-01");

        // Gizlilik kapalıyken hafıza notu ve harici kurs bağlama girmez.
        await orchestrator.AskAsync(request);
        Assert.NotNull(capturing.LastSystemPrompt);
        Assert.DoesNotContain("Gizli Kurs", capturing.LastSystemPrompt);
        Assert.DoesNotContain("negatif sayılarda", capturing.LastSystemPrompt);

        // Açık onay sonrası kayıtlı metadata bağlama eklenebilir.
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.ShareLearningContextKey, "true");
        await orchestrator.AskAsync(request);
        Assert.Contains("Gizli Kurs", capturing.LastSystemPrompt);
        Assert.Contains("negatif sayılarda", capturing.LastSystemPrompt);

        // Ayarlar ekranı iki anahtarı ayrı ayrı DPAPI ile saklar.
        var settings = new SettingsViewModel(
            new StudentProfileRepository(_temp.Context), new BackupService(_temp.Context),
            repository: _repository);
        await settings.LoadAsync();
        settings.AiProvider = "Groq";
        settings.SecondaryProvider = "Gemini";
        settings.FailoverEnabled = true;
        settings.CrossProviderConsent = true;
        settings.ShareLearningContext = true;
        settings.GroqModel = "openai/gpt-oss-120b";
        settings.GeminiModel = "gemini-helium";
        settings.NewGroqApiKey = "groq-secret-123";
        settings.NewGeminiApiKey = "gemini-secret-456";

        // Ayrı Gemini onayı olmadan failover kaydı ve anahtar etkinleştirmesi engellenir.
        await settings.SaveMultiCloudAiSettingsCommand.ExecuteAsync(null);
        Assert.NotNull(settings.ErrorMessage);

        settings.GeminiPrivacyConsent = true;
        await settings.SaveMultiCloudAiSettingsCommand.ExecuteAsync(null);
        Assert.Null(settings.ErrorMessage);

        var groqEnc = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.GroqKeyEncKey);
        var geminiEnc = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.GeminiKeyEncKey);
        Assert.DoesNotContain("groq-secret", groqEnc);
        Assert.DoesNotContain("gemini-secret", geminiEnc);
        Assert.Equal("groq-secret-123", AiSettingsStore.Unprotect(groqEnc));
        Assert.Equal("gemini-secret-456", AiSettingsStore.Unprotect(geminiEnc));
        Assert.Equal(GroqTutorProvider.KindName,
            await AiSettingsStore.GetAsync(_repository, AiSettingsStore.PrimaryProviderKey));
        Assert.Equal(GeminiTutorProvider.KindName,
            await AiSettingsStore.GetAsync(_repository, AiSettingsStore.SecondaryProviderKey));
        Assert.Equal("true",
            await AiSettingsStore.GetAsync(_repository, AiSettingsStore.FailoverEnabledKey));
        Assert.Equal("true",
            await AiSettingsStore.GetAsync(_repository, AiSettingsStore.CrossProviderConsentKey));
        Assert.Equal("true",
            await AiSettingsStore.GetAsync(_repository, AiProviderPreference.GeminiPrivacyConsentKey));
    }
}
