using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using StudyOS.App.Data;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;

namespace StudyOS.App.Services.Integration;

/// <summary>Öğretmen sağlayıcılarının ortak arayüzü.</summary>
public interface IAiTutorProvider
{
    string Kind { get; }
    /// <summary>Sağlayıcının şu anda kullanılabilir olup olmadığını hızlıca denetler.</summary>
    Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default);
    Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default);
}

/// <summary>
/// Faz 18-D — Çok turlu sohbet destekleyen sağlayıcılar. Sistem prompt'u +
/// önceki turlar modele birlikte aktarılır; böylece öğretmen konuşmayı hatırlar.
/// Bu arayüzü uygulamayan sağlayıcılar tek soru/yanıt modunda uyumlulukla çalışır.
/// </summary>
public interface ITutorChatProvider : IAiTutorProvider
{
    Task<(string Text, string Model)> ChatAsync(
        string systemPrompt,
        IReadOnlyList<ChatTurn> turns,
        StudentContext context,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// Ağ isteği yapmayan kural tabanlı öğretmen (Mod 1). Her zaman kullanılabilir.
/// Faz 18-D: çok turlu sözleşmeyi de karşılar; son öğrencinin sorusunu kural
/// motoruna yönlendirir (konuşma hafızası uydurmaz, yalnızca son mesajı işler).
/// </summary>
public sealed class OfflineTutorProvider : ITutorChatProvider
{
    public const string KindName = "offline";
    private readonly OfflineTutorService _service = new();

    public string Kind => KindName;

    public Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult((true, "Çevrimdışı kural tabanlı öğretmen her zaman hazır (LLM değildir)."));

    public Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default) =>
        _service.AnswerAsync(question, context);

    public async Task<(string Text, string Model)> ChatAsync(
        string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
        CancellationToken cancellationToken = default)
    {
        var lastUser = turns.LastOrDefault(t => t.Role == "user")?.Content ?? string.Empty;
        var text = await _service.AnswerAsync(lastUser, context);
        return (text, string.Empty);
    }
}

/// <summary>
/// Yerel Ollama sağlayıcısı (Mod 2). Varsayılan uç nokta
/// http://localhost:11434'dür; model bilgisayarın RAM'ine göre kullanıcı
/// tarafından seçilir. Uygulama Ollama olmadan da tam çalışır.
/// </summary>
public sealed class OllamaTutorProvider : ITutorChatProvider
{
    public const string KindName = "ollama";
    private readonly HttpClient _http;
    private readonly string _endpoint;
    private readonly string _model;

    public OllamaTutorProvider(HttpClient? httpClient = null, string? endpoint = null, string? model = null)
    {
        _http = httpClient ?? new HttpClient();
        // Faz 28: allowlist — yalnız loopback uç nokta kabul edilir.
        _endpoint = AiEndpointGuard.ForLocalProvider(endpoint, "http://localhost:11434", "Ollama");
        _model = string.IsNullOrWhiteSpace(model) ? "llama3.2:3b" : model!;
    }

    public string Kind => KindName;

    public async Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(3));
        try
        {
            using var response = await _http.GetAsync($"{_endpoint}/api/tags", timeout.Token);
            if (!response.IsSuccessStatusCode)
            {
                return (false, $"Ollama yanıt verdi ama beklenmeyen durum döndü: {(int)response.StatusCode}.");
            }
            return (true, $"Ollama erişilebilir ({_endpoint}); model: {_model}.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            return (false, "Ollama'ya ulaşılamadı (zaman aşımı). Yerel model çalışmıyor olabilir; öğretmen çevrimdışı moda döner.");
        }
        catch (Exception ex)
        {
            return (false, "Ollama'ya ulaşılamadı: " + ex.Message);
        }
    }

    public async Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default)
    {
        var systemPrompt =
            "Sen Türkçe konuşan sabırlı bir öğretmensin. Kısa ve anlaşılır yanıt ver. " +
            "Öğrencinin durumu: bekleyen tekrar " + context.PendingReviews +
            ", açık görev " + context.OpenTasks +
            ", ustalaşmamış kart " + context.UnmasteredCards +
            (context.WeakTopics.Count > 0
                ? ", zayıf konular: " + string.Join(", ", context.WeakTopics.Take(3))
                : string.Empty) + ".";

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));

        var payload = new
        {
            model = _model,
            system = systemPrompt,
            prompt = question,
            stream = false,
            options = new { temperature = 0.3, num_predict = 400 }
        };

        using var response = await _http.PostAsJsonAsync($"{_endpoint}/api/generate", payload, timeout.Token);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
        var text = doc.RootElement.TryGetProperty("response", out var value)
            ? value.GetString()
            : null;
        if (string.IsNullOrWhiteSpace(text))
        {
            // Boş yanıt başarı gibi gösterilmesin; orkestratör dürüst fallback yapsın.
            throw new AiProviderError("Yerel model boş yanıt döndürdü.");
        }
        return text.Trim();
    }

    /// <summary>
    /// Faz 18-D: /api/chat üzerinden çok turlu konuşma. Önceki turlar
    /// messages listesi olarak gönderilir; thus sohbet hafızası istemcidedir.
    /// </summary>
    public async Task<(string Text, string Model)> ChatAsync(
        string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
        CancellationToken cancellationToken = default)
    {
        var messages = new List<object> { new { role = "system", content = systemPrompt } };
        foreach (var turn in turns)
        {
            messages.Add(new { role = turn.Role, content = turn.Content });
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(60));

        var payload = new
        {
            model = _model,
            messages,
            stream = false,
            options = new { temperature = 0.3, num_predict = 600 }
        };

        using var response = await _http.PostAsJsonAsync($"{_endpoint}/api/chat", payload, timeout.Token);
        response.EnsureSuccessStatusCode();

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
        var text = doc.RootElement.TryGetProperty("message", out var message) &&
                   message.TryGetProperty("content", out var content)
            ? content.GetString()
            : null;
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new AiProviderError("Yerel model boş yanıt döndürdü.");
        }
        return (text.Trim(), _model);
    }
}

/// <summary>
/// OpenAI-uyumlu harici sağlayıcı (Mod 3). Uç nokta ve model app_settings
/// üzerinden alınır; API anahtarı DPAPI ile şifreli saklanır, kaynak koda ve
/// günlüklere yazılmaz. Kota/bitmeyen ücretsiz erişim durumunda öğretmen
/// çevrimdışı moda döner.
/// </summary>
public class ExternalTutorProvider : ITutorChatProvider, ITutorUsageChatProvider
{
    public const string KindName = "external";
    protected readonly HttpClient _http;
    protected readonly string _endpoint;
    protected readonly string _model;
    protected readonly string? _apiKey;
    private readonly AiUsageService? _usageService;

    public ExternalTutorProvider(
        HttpClient? httpClient = null,
        string? endpoint = null,
        string? model = null,
        string? apiKey = null,
        AiUsageService? usageService = null)
    {
        _http = httpClient ?? new HttpClient();
        _endpoint = string.IsNullOrWhiteSpace(endpoint) ? "https://api.openai.com/v1" : endpoint.TrimEnd('/');
        _model = string.IsNullOrWhiteSpace(model) ? "gpt-4o-mini" : model!;
        _apiKey = apiKey;
        _usageService = usageService;
    }

    public virtual string Kind => KindName;
    public AiTokenUsage? LastUsage { get; private set; }

    public virtual Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            return Task.FromResult((false, "Harici sağlayıcı için API anahtarı girilmemiş. Ayarlar → Yapay Zekâ bölümünden anahtar ekle; anahtar olmadan öğretmen çevrimdışı çalışır."));
        }
        return Task.FromResult((true, $"Harici sağlayıcı yapılandırıldı ({_endpoint}, model: {_model}). Anahtar cihazda şifreli saklanır."));
    }

    public async Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default)
    {
        LastUsage = null;
        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new AiProviderError("API anahtarı yok.");
        }

        var systemPrompt =
            "Sen Türkçe konuşan sabırlı bir öğretmensin. Kısa ve anlaşılır yanıt ver, doğrudan cevabı söylemeden önce düşünmeye yönlendir. " +
            "Öğrencinin durumu: bekleyen tekrar " + context.PendingReviews +
            ", açık görev " + context.OpenTasks +
            ", ustalaşmamış kart " + context.UnmasteredCards +
            (context.WeakTopics.Count > 0
                ? ", zayıf konular: " + string.Join(", ", context.WeakTopics.Take(3))
                : string.Empty) + ".";

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));

        var payload = new
        {
            model = _model,
            messages = new object[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = question }
            },
            temperature = 0.3,
            max_tokens = 400
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_endpoint}/chat/completions")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);

        using var response = await _http.SendAsync(request, timeout.Token);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
            response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            var error = CreateError(response, "API anahtarı reddedildi (401/403). Ayarlar'dan anahtarı kontrol et.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        if ((int)response.StatusCode == 429)
        {
            var error = CreateError(response, "Sağlayıcı kota sınırına ulaştı (429). Öğretmen çevrimdışı moda döndü.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        if (!response.IsSuccessStatusCode)
        {
            var error = CreateError(response, $"Sağlayıcı HTTP {(int)response.StatusCode} döndü. Öğretmen çevrimdışı moda döner.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
        LastUsage = ReadUsage(doc.RootElement);
        var text = doc.RootElement.TryGetProperty("choices", out var choices) &&
                   choices.GetArrayLength() > 0 &&
                   choices[0].TryGetProperty("message", out var message) &&
                   message.TryGetProperty("content", out var content)
            ? content.GetString()
            : null;
        if (string.IsNullOrWhiteSpace(text))
        {
            // Boş bulut yanıtı başarı sayılmaz; kullanım başarısız kaydedilir.
            var error = new AiProviderError("Sağlayıcı boş yanıt döndürdü; kullanım başarısız olarak kaydedildi.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        await RecordAsync(true, null, cancellationToken);
        return text.Trim();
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

        var messages = new List<object> { new { role = "system", content = systemPrompt } };
        foreach (var turn in turns)
        {
            messages.Add(new { role = turn.Role, content = turn.Content });
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(45));

        var payload = new
        {
            model = _model,
            messages,
            temperature = 0.3,
            max_tokens = 600
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{_endpoint}/chat/completions")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);

        using var response = await _http.SendAsync(request, timeout.Token);
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized ||
            response.StatusCode == System.Net.HttpStatusCode.Forbidden)
        {
            var error = CreateError(response, "API anahtarı reddedildi (401/403). Ayarlar'dan anahtarı kontrol et.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        if ((int)response.StatusCode == 429)
        {
            var error = CreateError(response, "Sağlayıcı kota sınırına ulaştı (429). Öğretmen çevrimdışı moda döndü.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        if (!response.IsSuccessStatusCode)
        {
            var error = CreateError(response, $"Sağlayıcı HTTP {(int)response.StatusCode} döndü. Öğretmen çevrimdışı moda döner.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(timeout.Token));
        LastUsage = ReadUsage(doc.RootElement);
        var text = doc.RootElement.TryGetProperty("choices", out var choices) &&
                   choices.GetArrayLength() > 0 &&
                   choices[0].TryGetProperty("message", out var message) &&
                   message.TryGetProperty("content", out var content)
            ? content.GetString()
            : null;
        if (string.IsNullOrWhiteSpace(text))
        {
            // Boş bulut yanıtı başarı sayılmaz; kullanım başarısız kaydedilir.
            var error = new AiProviderError("Sağlayıcı boş yanıt döndürdü; kullanım başarısız olarak kaydedildi.");
            await RecordAsync(false, error, cancellationToken);
            throw error;
        }
        await RecordAsync(true, null, cancellationToken);
        return (text.Trim(), _model);
    }

    private static AiTokenUsage? ReadUsage(JsonElement root)
    {
        if (!root.TryGetProperty("usage", out var usage)) return null;
        int? Prompt() => usage.TryGetProperty("prompt_tokens", out var value) && value.TryGetInt32(out var number) ? number : null;
        int? Completion() => usage.TryGetProperty("completion_tokens", out var value) && value.TryGetInt32(out var number) ? number : null;
        int? Total() => usage.TryGetProperty("total_tokens", out var value) && value.TryGetInt32(out var number) ? number : null;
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
}

/// <summary>
/// Resmî bulut sağlayıcıları (Groq/Gemini) yalnızca kendi resmî HTTPS uç
/// noktalarına istek gönderir; scheme/host allowlist'i burada uygulanır.
/// Özel/üçüncü taraf uç noktalar ancak bilinçli esnekliğin korunduğu
/// "Harici sağlayıcı" modunda kullanılabilir.
/// </summary>
public static class AiEndpointGuard
{
    public static string ForOfficialProvider(string? endpoint, string officialBaseUrl, string providerLabel)
    {
        var candidate = string.IsNullOrWhiteSpace(endpoint) ? officialBaseUrl : endpoint.Trim().TrimEnd('/');
        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException(
                $"{providerLabel} uç noktası geçerli bir absolute URL değil: {candidate}", nameof(endpoint));
        }

        var official = new Uri(officialBaseUrl);
        // Bug 4: Scheme + host + port birlikte denetlenir. Resmî sağlayıcılar
        // yalnızca varsayılan HTTPS portu (443) üzerinden erişilebilir;
        // custom port ile sahte endpoint riski engellenir.
        if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(uri.Host, official.Host, StringComparison.OrdinalIgnoreCase) ||
            !uri.IsDefaultPort)
        {
            throw new ArgumentException(
                $"{providerLabel} yalnızca resmî uç noktaya varsayılan HTTPS portu (443) ile istek gönderebilir " +
                $"({official.Host}); '{uri.Host}:{uri.Port}' reddedildi. " +
                "Özel uç nokta için 'Harici sağlayıcı' modunu kullanın.",
                nameof(endpoint));
        }
        return candidate;
    }

    /// <summary>
    /// Yerel (Ollama) sağlayıcı: istekler yalnızca loopback host'a gider
    /// (localhost, 127.0.0.1, ::1); http/https ve her port serbest — Ollama
    /// özel portta da çalışabilir. Uzak/internet adresi reddedilir: öğrenme
    /// bağlamı "Yerel AI" etiketiyle internete sızmaz. Uzak sunucu gerekiyorsa
    /// bilinçli "Harici sağlayıcı" modu kullanılır.
    /// </summary>
    public static string ForLocalProvider(string? endpoint, string defaultEndpoint, string providerLabel)
    {
        var candidate = string.IsNullOrWhiteSpace(endpoint) ? defaultEndpoint : endpoint.Trim().TrimEnd('/');
        if (!Uri.TryCreate(candidate, UriKind.Absolute, out var uri))
        {
            throw new ArgumentException(
                $"{providerLabel} uç noktası geçerli bir absolute URL değil: {candidate}", nameof(endpoint));
        }

        var isHttpScheme =
            string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        if (!isHttpScheme || !uri.IsLoopback)
        {
            throw new ArgumentException(
                $"{providerLabel} yalnızca yerel (loopback) uç noktaya istek gönderebilir; " +
                $"'{uri.Host}:{uri.Port}' reddedildi. Öğrenme bağlamı internete çıkmaz. " +
                "Uzak sunucu için 'Harici sağlayıcı' modunu kullanın.",
                nameof(endpoint));
        }
        return candidate;
    }
}

/// <summary>
/// Sağlayıcı üretim fabrikası. Faz 21 (P21-03): AI öğretmeni ve adım adım
/// çözüm koçu aynı fabrikayı paylaşır — app_settings'teki uç nokta/model/anahtar
/// (DPAPI korumalı) tek yerde okunur, iki özellik arasında tutarlılık bozulmaz.
/// </summary>
public static class AiTutorProviderFactory
{
    public static async Task<IAiTutorProvider> CreateAsync(EntityRepository repository, string kind)
    {
        switch (kind)
        {
            case OllamaTutorProvider.KindName:
                return new OllamaTutorProvider(
                    endpoint: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.OllamaEndpointKey)),
                    model: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.OllamaModelKey)));
            case ExternalTutorProvider.KindName:
                return new ExternalTutorProvider(
                    endpoint: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.ExternalEndpointKey)),
                    model: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.ExternalModelKey)),
                    apiKey: await AiSettingsStore.GetDecryptedApiKeyAsync(repository, AiSettingsStore.ExternalKeyEncKey, "Harici sağlayıcı"),
                    usageService: new AiUsageService(repository));
            case GroqTutorProvider.KindName:
                return new GroqTutorProvider(
                    endpoint: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.GroqEndpointKey)),
                    model: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.GroqModelKey)),
                    apiKey: await AiSettingsStore.GetDecryptedApiKeyAsync(repository, AiSettingsStore.GroqKeyEncKey, "Groq"),
                    usageService: new AiUsageService(repository));
            case GeminiTutorProvider.KindName:
                return new GeminiTutorProvider(
                    endpoint: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.GeminiEndpointKey)),
                    model: NullIfEmpty(await AiSettingsStore.GetAsync(repository, AiSettingsStore.GeminiModelKey)),
                    apiKey: await AiSettingsStore.GetDecryptedApiKeyAsync(repository, AiSettingsStore.GeminiKeyEncKey, "Gemini"),
                    usageService: new AiUsageService(repository));
            case AutoTutorProvider.KindName:
                return new AutoTutorProvider(repository, kind => CreateAsync(repository, kind));
            default:
                return new OfflineTutorProvider();
        }
    }

    private static string? NullIfEmpty(string value) =>
        string.IsNullOrWhiteSpace(value) ? null : value;
}

/// <summary>
/// Sağlayıcı seçimi ve geri dönüş (fallback) yönetimi. Kullanıcının seçtiği
/// sağlayıcı kullanılamazsa hatayı açıkça bildirir ve çevrimdışı öğretmene
/// döner; yanıtın hangi moddan geldiği etiketle bildirilir.
/// </summary>
public sealed class AiProviderManager
{
    public sealed record TutorAnswer(string Answer, string ProviderKind, string? FallbackReason);

    private readonly Func<string, Task<IAiTutorProvider>> _providerFactory;

    public AiProviderManager(Func<string, Task<IAiTutorProvider>> providerFactory)
    {
        _providerFactory = providerFactory;
    }

    public async Task<TutorAnswer> AskAsync(
        string preferredKind, string question, StudentContext context, CancellationToken cancellationToken = default)
    {
        var offline = new OfflineTutorProvider();
        if (preferredKind == OfflineTutorProvider.KindName)
        {
            return new TutorAnswer(await offline.AnswerAsync(question, context, cancellationToken), OfflineTutorProvider.KindName, null);
        }

        if (preferredKind == AutoTutorProvider.KindName)
        {
            try
            {
                if (await _providerFactory(preferredKind) is not AutoTutorProvider auto)
                    throw new InvalidOperationException("Auto sağlayıcı fabrika tarafından oluşturulmadı.");
                var autoAnswer = await auto.AnswerAsync(question, context, cancellationToken);
                return new TutorAnswer(autoAnswer, auto.LastProviderKind ?? OfflineTutorProvider.KindName, auto.LastFallbackReason);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                return new TutorAnswer(
                    await offline.AnswerAsync(question, context, cancellationToken),
                    OfflineTutorProvider.KindName,
                    $"Auto sağlayıcı hatası: {ex.Message}");
            }
        }

        IAiTutorProvider provider;
        try
        {
            // Fabrika hatası (örn. bozuk DPAPI anahtarı blob'u) sessizce "anahtar
            // yok" sayılmasın; dürüst fallback nedeni olarak yüzeye çıksın.
            provider = await _providerFactory(preferredKind);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            return new TutorAnswer(
                await offline.AnswerAsync(question, context, cancellationToken),
                OfflineTutorProvider.KindName,
                $"Sağlayıcı oluşturulamadı: {ex.Message}");
        }
        try
        {
            var (available, message) = await provider.CheckAvailabilityAsync(cancellationToken);
            if (!available)
            {
                return new TutorAnswer(
                    await offline.AnswerAsync(question, context, cancellationToken),
                    OfflineTutorProvider.KindName,
                    message);
            }

            var answer = await provider.AnswerAsync(question, context, cancellationToken);
            return new TutorAnswer(answer, provider.Kind, null);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new TutorAnswer(
                await offline.AnswerAsync(question, context, cancellationToken),
                OfflineTutorProvider.KindName,
                "Sağlayıcı yanıt vermedi (zaman aşımı).");
        }
        catch (Exception ex)
        {
            return new TutorAnswer(
                await offline.AnswerAsync(question, context, cancellationToken),
                OfflineTutorProvider.KindName,
                $"Sağlayıcı hatası: {ex.Message}");
        }
    }

    /// <summary>Faz 18-D — Çok turlu öğretmen sohbeti sonucu.</summary>
    public sealed record ChatAnswer(string Answer, string ProviderKind, string? FallbackReason, string? Model, AiTokenUsage? Usage = null);

    /// <summary>
    /// Çok turlu sohbet: sistem prompt'u + önceki turlar birlikte gönderilir.
    /// Kullanıcı iptali dışındaki zaman aşımında sınırlı retry (2 deneme)
    /// yapılır; başarısızsa dürüst fallback_reason ile çevrimdışı kural
    /// tabanlı öğretmene dönülür. Kullanıcı iptali (cancellationToken)
    /// asla yutulmaz, yeniden fırlatılır.
    /// </summary>
    public async Task<ChatAnswer> AskChatAsync(
        string preferredKind,
        string systemPrompt,
        IReadOnlyList<ChatTurn> turns,
        StudentContext context,
        CancellationToken cancellationToken = default,
        LocalTeacherContext? localContext = null,
        LocalRuleTeacher? localTeacher = null)
    {
        var offline = new OfflineTutorProvider();

        async Task<(string Text, string Model)> OfflineChatAsync()
        {
            if (localContext is not null && localTeacher is not null)
            {
                var text = await localTeacher.RespondAsync(
                    localContext.UserMessage, localContext, context, cancellationToken);
                return (text, string.Empty);
            }
            return await offline.ChatAsync(systemPrompt, turns, context, cancellationToken);
        }

        if (preferredKind == OfflineTutorProvider.KindName)
        {
            var (text, _) = await OfflineChatAsync();
            return new ChatAnswer(text, OfflineTutorProvider.KindName, null, null);
        }

        if (preferredKind == AutoTutorProvider.KindName)
        {
            try
            {
                if (await _providerFactory(preferredKind) is not AutoTutorProvider auto)
                    throw new InvalidOperationException("Auto sağlayıcı fabrika tarafından oluşturulmadı.");
                var (autoText, autoModel) = await auto.ChatAsync(systemPrompt, turns, context, cancellationToken);
                return new ChatAnswer(autoText, auto.LastProviderKind ?? OfflineTutorProvider.KindName,
                    auto.LastFallbackReason, autoModel, auto.LastUsage);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                var unavailable = await OfflineChatAsync();
                return new ChatAnswer(unavailable.Text, OfflineTutorProvider.KindName,
                    $"Auto sağlayıcı hatası: {ex.Message}", null);
            }
        }

        IAiTutorProvider provider;
        try
        {
            // Fabrika hatası (örn. bozuk DPAPI anahtarı blob'u) dürüst fallback
            // nedeni olarak yüzeye çıksın; "anahtar yok" gibi yutulmasın.
            provider = await _providerFactory(preferredKind);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var unavailable = await OfflineChatAsync();
            return new ChatAnswer(unavailable.Text, OfflineTutorProvider.KindName,
                $"Sağlayıcı oluşturulamadı: {ex.Message}", null);
        }
        try
        {
            var (available, message) = await provider.CheckAvailabilityAsync(cancellationToken);
            if (!available)
            {
                var fallback = await OfflineChatAsync();
                return new ChatAnswer(fallback.Text, OfflineTutorProvider.KindName, message, null);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            var unavailable = await OfflineChatAsync();
            return new ChatAnswer(unavailable.Text, OfflineTutorProvider.KindName,
                $"Sağlayıcı denetlenemedi: {ex.Message}", null);
        }

        string? lastError = null;
        for (var attempt = 0; attempt < 2; attempt++)
        {
            try
            {
                if (provider is ITutorChatProvider chat)
                {
                    var (text, model) = await chat.ChatAsync(systemPrompt, turns, context, cancellationToken);
                    // Başarılı yanıtta fallback reason boş kalır; retry bilgisi
                    // "çevrimdışı fallback" gibi yorumlanmasın — yanıtın kaynağı
                    // ProviderKind ile açıkça ayrılır.
                    return new ChatAnswer(text, provider.Kind, null,
                        string.IsNullOrWhiteSpace(model) ? null : model,
                        (provider as ITutorUsageChatProvider)?.LastUsage);
                }

                // Uyumluluk yolu: sohbet sözleşmesini uygulamayan sağlayıcı
                // yalnızca son kullanıcı mesajıyla çalışır.
                var lastUser = turns.LastOrDefault(t => t.Role == "user")?.Content ?? string.Empty;
                var answer = await provider.AnswerAsync(lastUser, context, cancellationToken);
                return new ChatAnswer(answer, provider.Kind, null, null);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                lastError = "Sağlayıcı yanıt vermedi (zaman aşımı).";
            }
            catch (Exception ex)
            {
                lastError = $"Sağlayıcı hatası: {ex.Message}";
                break; // Yapısal/kota hatalarında yeniden deneme anlamsız.
            }
        }

        var offlineAnswer = await OfflineChatAsync();
        return new ChatAnswer(offlineAnswer.Text, OfflineTutorProvider.KindName, lastError, null);
    }
}

/// <summary>
/// app_settings üzerindeki AI yapılandırmasını okur/yazar. API anahtarı DPAPI
/// (CurrentUser) ile şifrelenip base64 olarak saklanır; düz metin yazılmaz.
/// </summary>
public static class AiSettingsStore
{
    public const string ProviderKey = "ai_provider";
    public const string OllamaEndpointKey = "ai_ollama_endpoint";
    public const string OllamaModelKey = "ai_ollama_model";
    public const string ExternalEndpointKey = "ai_external_endpoint";
    public const string ExternalModelKey = "ai_external_model";
    public const string ExternalKeyEncKey = "ai_external_key_enc";
    public const string PrimaryProviderKey = "ai.provider.primary";
    public const string SecondaryProviderKey = "ai.provider.secondary";
    public const string FailoverEnabledKey = "ai.provider.failover_enabled";
    public const string CrossProviderConsentKey = "ai.provider.cross_provider_consent";
    public const string ShareLearningContextKey = "ai.privacy.share_learning_context";
    public const string GroqEndpointKey = "ai.groq.endpoint";
    public const string GroqModelKey = "ai.groq.model";
    public const string GroqKeyEncKey = "ai.groq.api_key_enc";
    public const string GeminiEndpointKey = "ai.gemini.endpoint";
    public const string GeminiModelKey = "ai.gemini.model";
    public const string GeminiKeyEncKey = "ai.gemini.api_key_enc";
    public const string YouTubeApiKeyEncKey = "youtube_api_key_enc";
    public const string LegacyYouTubeApiKeyKey = "youtube_api_key";

    private static readonly byte[] Entropy = "StudyOS.AiTutor.v1"u8.ToArray();

    public static async Task<string> GetAsync(EntityRepository repository, string key, string? fallback = null)
    {
        // Veritabanı hatalarını boş değer gibi yutma: anahtar gerçekten yoksa
        // fallback döner; bozuk/erişilemeyen kayıt açık hata olarak yüzeye çıkar.
        var rows = await repository.QueryAsync(
            "SELECT value FROM app_settings WHERE key = $key;", ("$key", key));
        return rows.Count > 0 ? rows[0].Text("value") ?? fallback ?? string.Empty : fallback ?? string.Empty;
    }

    /// <summary>
    /// Şifreli API anahtarını çözer. Kayıt mevcut ama DPAPI blobu çözülemiyorsa
    /// (bozuk veya farklı Windows kullanıcıuna ait blob) "anahtar yok" gibi
    /// sessizce null dönmez; açık hata fırlatır.
    /// </summary>
    public static async Task<string?> GetDecryptedApiKeyAsync(
        EntityRepository repository, string encKey, string providerLabel)
    {
        var stored = await GetAsync(repository, encKey);
        if (string.IsNullOrWhiteSpace(stored)) return null;
        var plain = Unprotect(stored);
        if (plain is null)
        {
            throw new InvalidOperationException(
                $"{providerLabel} için kayıtlı API anahtarı bu cihazda/kullanıcıda çözülemedi " +
                "(bozuk veya farklı Windows kullanıcısına ait DPAPI blobu). Anahtarı Ayarlar'dan yeniden girin.");
        }
        return plain;
    }

    public static async Task SetAsync(EntityRepository repository, string key, string value)
    {
        await repository.ExecuteAsync(
            """
            INSERT INTO app_settings(key, value, updated_at) VALUES ($key, $value, CURRENT_TIMESTAMP)
            ON CONFLICT(key) DO UPDATE SET value = excluded.value, updated_at = CURRENT_TIMESTAMP;
            """, ("$key", (object?)key), ("$value", value));
    }

    /// <summary>YouTube API anahtarını DPAPI ile şifreli ve atomik olarak saklar.</summary>
    public static async Task SetYouTubeApiKeyAsync(EntityRepository repository, string? plainText)
    {
        var value = string.IsNullOrWhiteSpace(plainText) ? string.Empty : Protect(plainText.Trim());
        await repository.ExecuteInTransactionAsync(async db =>
        {
            await SetAsync(db, YouTubeApiKeyEncKey, value);
            // Eski düz metin anahtarı tamamen temizlenir.
            await SetAsync(db, LegacyYouTubeApiKeyKey, string.Empty);
        });
    }

    /// <summary>
    /// Şifreli anahtarı çözer; eski düz metin kaydı varsa en iyi çabayla migrate eder.
    /// DPAPI kullanılamıyorsa mevcut anahtarı kullandırır ama yeni düz metin yazmaz.
    /// </summary>
    public static async Task<string?> GetYouTubeApiKeyAsync(EntityRepository repository)
    {
        var encrypted = await GetAsync(repository, YouTubeApiKeyEncKey);
        var decrypted = Unprotect(encrypted);
        if (!string.IsNullOrWhiteSpace(encrypted) && decrypted is null)
        {
            // Çözülemeyen şifreli kaydı "anahtar yok" gibi göstermek veya legacy
            // değerle üzerine yazmak veri kaybı demek; açıkça bildirelim.
            throw new InvalidOperationException(
                "Kayıtlı YouTube API anahtarı bu cihazda/kullanıcıda çözülemedi. " +
                "Yedek geri yüklemesi farklı bir Windows kullanıcısıyla yapılmış olabilir. Anahtarı yeniden girin.");
        }
        var legacy = await GetAsync(repository, LegacyYouTubeApiKeyKey);

        if (!string.IsNullOrWhiteSpace(decrypted))
        {
            if (!string.IsNullOrWhiteSpace(legacy))
            {
                try { await SetYouTubeApiKeyAsync(repository, decrypted); }
                catch { /* Eski anahtarı kullanmaya devam et; şifreleme sonra yeniden denenebilir. */ }
            }
            return decrypted;
        }

        if (string.IsNullOrWhiteSpace(legacy)) return null;
        var legacyValue = legacy.Trim();
        try { await SetYouTubeApiKeyAsync(repository, legacyValue); }
        catch { /* DPAPI yoksa legacy değeri okunabilir kalır. */ }
        return legacyValue;
    }

    public static string Protect(string plain)
    {
        if (string.IsNullOrEmpty(plain)) return string.Empty;
        try
        {
            return Convert.ToBase64String(
                System.Security.Cryptography.ProtectedData.Protect(
                    Encoding.UTF8.GetBytes(plain), Entropy, System.Security.Cryptography.DataProtectionScope.CurrentUser));
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            throw new InvalidOperationException("API anahtarı bu cihazda şifrelenemedi (DPAPI kullanılamıyor).");
        }
    }

    public static string? Unprotect(string stored)
    {
        if (string.IsNullOrWhiteSpace(stored)) return null;
        try
        {
            var bytes = System.Security.Cryptography.ProtectedData.Unprotect(
                Convert.FromBase64String(stored), Entropy, System.Security.Cryptography.DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes);
        }
        catch (Exception ex) when (ex is FormatException or System.Security.Cryptography.CryptographicException)
        {
            return null;
        }
    }
}
