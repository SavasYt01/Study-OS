using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using StudyOS.App.Data;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;

namespace StudyOS.App.Services.Integration;

/// <summary>Groq — OpenAI uyumlu bulut sağlayıcı.</summary>
public sealed class GroqTutorProvider : ExternalTutorProvider
{
    public new const string KindName = "groq";

    public GroqTutorProvider(
        HttpClient? httpClient = null,
        string? endpoint = null,
        string? model = null,
        string? apiKey = null,
        AiUsageService? usageService = null)
        : base(httpClient,
            AiEndpointGuard.ForOfficialProvider(endpoint, "https://api.groq.com/openai/v1", "Groq"),
            model ?? "openai/gpt-oss-120b", apiKey, usageService)
    {
    }

    public override string Kind => KindName;

    public override async Task<(bool Available, string Message)> CheckAvailabilityAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await base.CheckAvailabilityAsync(cancellationToken);
        return result.Available
            ? (true, $"Groq yapılandırıldı ({_endpoint}, model: {_model}). Anahtar cihazda şifreli saklanır.")
            : (false, "Groq için API anahtarı girilmemiş. Ayarlar → Bulut AI bölümünden anahtar ekle.");
    }
}

/// <summary>Google Gemini — resmî generateContent API biçimi.</summary>
public sealed class GeminiTutorProvider : ITutorChatProvider, ITutorUsageChatProvider
{
    public const string KindName = "gemini";
    private readonly HttpClient _http;
    private readonly string _endpoint;
    private readonly string _model;
    private readonly string? _apiKey;
    private readonly AiUsageService? _usageService;

    public GeminiTutorProvider(
        HttpClient? httpClient = null,
        string? endpoint = null,
    string? model = null,
        string? apiKey = null,
        AiUsageService? usageService = null)
    {
        _http = httpClient ?? new HttpClient();
        _endpoint = AiEndpointGuard.ForOfficialProvider(
            endpoint, "https://generativelanguage.googleapis.com/v1beta", "Gemini");
        _model = string.IsNullOrWhiteSpace(model) ? "gemini-helium" : model!;
        _apiKey = apiKey;
        _usageService = usageService;
    }

    public string Kind => KindName;
    public AiTokenUsage? LastUsage { get; private set; }

    public Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            return Task.FromResult((false, "Gemini için API anahtarı girilmemiş. Ücretsiz katman girdi verilerini ürün geliştirmede kullanabilir; etkinleştirmeden önce gizlilik onayını ver."));
        }
        return Task.FromResult((true, $"Gemini yapılandırıldı ({_endpoint}, model: {_model}). Ücretsiz katman veri kullanımı uyarısını oku."));
    }

    public async Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default)
    {
        var (text, _) = await ChatAsync(BuildSystemPrompt(context), [ChatTurn.User(question)], context, cancellationToken);
        return text;
    }

    public async Task<(string Text, string Model)> ChatAsync(
        string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
        CancellationToken cancellationToken = default)
    {
        LastUsage = null;
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new AiProviderError("API anahtarı yok.");
        }

        var contents = turns.Select(turn => new
        {
            role = turn.Role == "assistant" ? "model" : "user",
            parts = new[] { new { text = turn.Content } }
        }).ToList();

        var payload = new
        {
            system_instruction = new { parts = new[] { new { text = systemPrompt } } },
            contents,
            generationConfig = new { temperature = 0.3, maxOutputTokens = 600 }
        };

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));

        using var request = new HttpRequestMessage(
            HttpMethod.Post, $"{_endpoint}/models/{_model}:generateContent")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Add("x-goog-api-key", _apiKey);

        using var response = await _http.SendAsync(request, timeout.Token);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
            response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            var error = CreateError(response, "Gemini API anahtarı reddedildi (401/403). Ayarlar'dan anahtarı kontrol et.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        if ((int)response.StatusCode == 429)
        {
            var error = CreateError(response, "Gemini kota sınırına ulaştı (429). Retry-After bilgisi kullanımı kaydedilir.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        if (!response.IsSuccessStatusCode)
        {
            var error = CreateError(response, $"Gemini HTTP {(int)response.StatusCode} döndü. Öğretmen çevrimdışı moda döner.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
        LastUsage = ReadUsage(doc.RootElement);
        var text = doc.RootElement.TryGetProperty("candidates", out var candidates) &&
                   candidates.GetArrayLength() > 0 &&
                   candidates[0].TryGetProperty("content", out var content) &&
                   content.TryGetProperty("parts", out var parts)
            ? string.Join("", parts.EnumerateArray().Select(part =>
                part.TryGetProperty("text", out var value) ? value.GetString() : null))
            : null;
        if (string.IsNullOrWhiteSpace(text))
        {
            // Boş bulut yanıtı başarı sayılmaz; kullanım başarısız kaydedilir.
            var error = new AiProviderError("Gemini boş yanıt döndürdü; kullanım başarısız olarak kaydedildi.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        await RecordAsync(true, null, cancellationToken);
        return (text.Trim(), _model);
    }

    private static AiTokenUsage? ReadUsage(JsonElement root)
    {
        if (!root.TryGetProperty("usageMetadata", out var usage)) return null;
        int? Prompt() => usage.TryGetProperty("promptTokenCount", out var value) && value.TryGetInt32(out var number) ? number : null;
        int? Completion() => usage.TryGetProperty("candidatesTokenCount", out var value) && value.TryGetInt32(out var number) ? number : null;
        int? Total() => usage.TryGetProperty("totalTokenCount", out var value) && value.TryGetInt32(out var number) ? number : null;
        return new AiTokenUsage(Prompt(), Completion(), Total());
    }

    private static AiProviderError CreateError(HttpResponseMessage response, string message)
    {
        TimeSpan? retryAfter = null;
        var header = response.Headers.RetryAfter;
        if (header is not null)
        {
            if (header.Delta is { } delta) retryAfter = delta;
            else if (header.Date is { } date)
            {
                var remaining = date - DateTimeOffset.UtcNow;
                retryAfter = remaining < TimeSpan.Zero ? TimeSpan.Zero : remaining;
            }
        }
        return new AiProviderError(message, response.StatusCode, retryAfter);
    }

    private async Task RecordAsync(bool success, AiProviderError? error, CancellationToken cancellationToken)
    {
        if (_usageService is null) return;
        try
        {
            await _usageService.RecordAsync(Kind, success, LastUsage, error, cancellationToken);
        }
        catch
        {
            // Usage kaydı ana yanıtı bozmaz.
        }
    }

    private static string BuildSystemPrompt(StudentContext context) =>
        "Sen Türkçe konuşan sabırlı bir öğretmensin. Kısa ve anlaşılır yanıt ver. " +
        "Öğrencinin durumu: bekleyen tekrar " + context.PendingReviews +
        ", açık görev " + context.OpenTasks +
        ", ustalaşmamış kart " + context.UnmasteredCards +
        (context.WeakTopics.Count > 0
            ? ", zayıf konular: " + string.Join(", ", context.WeakTopics.Take(3))
            : string.Empty) + ".";
}

/// <summary>
/// Auto modu: birincil bulut sağlayıcı; yalnızca açık failover + çapraz veri onayı
/// ile ikincil sağlayıcıya geçer. Aksi halde Offline Basic'e döner.
/// </summary>
public sealed class AutoTutorProvider : ITutorChatProvider, ITutorUsageChatProvider
{
    public const string KindName = AiProviderPreference.AutoKind;
    private readonly EntityRepository _repository;
    private readonly Func<string, Task<IAiTutorProvider>> _factory;

    public AutoTutorProvider(EntityRepository repository, Func<string, Task<IAiTutorProvider>> factory)
    {
        _repository = repository;
        _factory = factory;
    }

    public string Kind => KindName;
    public string? LastProviderKind { get; private set; }
    public string? LastFallbackReason { get; private set; }
    public AiTokenUsage? LastUsage { get; private set; }

    public async Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default)
    {
        var primaryKind = await AiProviderPreference.ResolvePrimaryCloudKindAsync(_repository);
        // Gemini birincilse ayrı gizlilik onayı kontrolü (runtime'da da uygulanır).
        if (primaryKind == GeminiTutorProvider.KindName &&
            !await AiProviderPreference.IsGeminiPrivacyConsentAsync(_repository))
        {
            return (false, "Gemini için ayrı gizlilik onayı verilmedi. Ayarlar'dan onayı verin.");
        }
        var provider = await _factory(primaryKind);
        return await provider.CheckAvailabilityAsync(cancellationToken);
    }

    public async Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default)
    {
        var (text, _) = await ChatAsync(BuildSystemPrompt(context), [ChatTurn.User(question)], context, cancellationToken);
        return text;
    }

    public async Task<(string Text, string Model)> ChatAsync(
        string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
        CancellationToken cancellationToken = default)
    {
        LastProviderKind = null;
        LastFallbackReason = null;
        LastUsage = null;

        var primaryKind = await AiProviderPreference.ResolvePrimaryCloudKindAsync(_repository);
        var secondaryKind = await AiProviderPreference.ResolveSecondaryCloudKindAsync(_repository, primaryKind);
        var primary = await _factory(primaryKind);

        try
        {
            var result = await ((ITutorChatProvider)primary).ChatAsync(systemPrompt, turns, context, cancellationToken);
            LastProviderKind = primaryKind;
            LastUsage = (primary as ITutorUsageChatProvider)?.LastUsage;
            return result;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var failover = await AiProviderPreference.IsFailoverEnabledAsync(_repository);
            var consent = await AiProviderPreference.IsCrossProviderConsentAsync(_repository);
            // Gemini'ye failover için AYRI gizlilik onayı şart; CrossProviderConsent yetmez.
            var geminiConsent = secondaryKind != GeminiTutorProvider.KindName ||
                await AiProviderPreference.IsGeminiPrivacyConsentAsync(_repository);
            if (failover && consent && geminiConsent && secondaryKind != primaryKind)
            {
                try
                {
                    var secondary = await _factory(secondaryKind);
                    var result = await ((ITutorChatProvider)secondary).ChatAsync(systemPrompt, turns, context, cancellationToken);
                    LastProviderKind = secondaryKind;
                    // Bug 2: Başarılı cloud yanıtında FallbackReason BOŞ olmalı.
                    // Offline fallback yalnızca gerçek offline durumda set edilir.
                    LastFallbackReason = null;
                    LastUsage = (secondary as ITutorUsageChatProvider)?.LastUsage;
                    return result;
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception secondaryEx)
                {
                    return await OfflineFallbackAsync(
                        systemPrompt, turns, context,
                        $"Birincil: {ex.Message} İkinci: {secondaryEx.Message}", cancellationToken);
                }
            }

            return await OfflineFallbackAsync(systemPrompt, turns, context, ex.Message, cancellationToken);
        }
    }

    private async Task<(string Text, string Model)> OfflineFallbackAsync(
        string systemPrompt,
        IReadOnlyList<ChatTurn> turns,
        StudentContext context,
        string reason,
        CancellationToken cancellationToken)
    {
        var offline = new OfflineTutorProvider();
        var result = await offline.ChatAsync(systemPrompt, turns, context, cancellationToken);
        LastProviderKind = OfflineTutorProvider.KindName;
        LastFallbackReason = reason;
        return result;
    }

    private static string BuildSystemPrompt(StudentContext context) =>
        "Sen Türkçe konuşan sabırlı bir öğretmensin. Kısa ve anlaşılır yanıt ver. " +
        "Öğrencinin durumu: bekleyen tekrar " + context.PendingReviews +
        ", açık görev " + context.OpenTasks +
        ", ustalaşmamış kart " + context.UnmasteredCards +
        (context.WeakTopics.Count > 0
            ? ", zayıf konular: " + string.Join(", ", context.WeakTopics.Take(3))
            : string.Empty) + ".";
}
