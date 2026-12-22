using System.Text.Json;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Integration;

/// <summary>Günlük sağlayıcı kullanım sayacı. Soru/cevap metni veya API anahtarı saklamaz.</summary>
public sealed class AiUsageService(EntityRepository repository)
{
    private const string KeyPrefix = "ai.usage.";

    public sealed record UsageDay(
        int Requests,
        int Succeeded,
        int Failed,
        int PromptTokens,
        int CompletionTokens,
        int TotalTokens,
        int? LastStatusCode,
        double? RetryAfterSeconds);

    public sealed class Counter
    {
        public int Requests { get; set; }
        public int Succeeded { get; set; }
        public int Failed { get; set; }
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
        public int? LastStatusCode { get; set; }
        public double? RetryAfterSeconds { get; set; }
    }

    private static Counter ReadCounter(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return new Counter();
        try
        {
            return JsonSerializer.Deserialize<Counter>(json) ?? new Counter();
        }
        catch (JsonException)
        {
            return new Counter();
        }
    }

    public async Task RecordAsync(
        string providerKind,
        bool success,
        AiTokenUsage? usage,
        AiProviderError? error = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(providerKind)) return;
        var date = DateTime.UtcNow.ToString("yyyy-MM-dd");
        var key = KeyPrefix + providerKind + "." + date;
        var current = ReadCounter(await AiSettingsStore.GetAsync(repository, key));
        current.Requests++;
        if (success) current.Succeeded++; else current.Failed++;
        if (usage is not null)
        {
            current.PromptTokens += usage.PromptTokens ?? 0;
            current.CompletionTokens += usage.CompletionTokens ?? 0;
            current.TotalTokens += usage.TotalTokens ?? 0;
        }
        if (error is not null)
        {
            current.LastStatusCode = error.StatusCode is null ? null : (int)error.StatusCode.Value;
            current.RetryAfterSeconds = error.RetryAfter?.TotalSeconds;
        }
        await AiSettingsStore.SetAsync(repository, key, JsonSerializer.Serialize(current));
    }

    public async Task<UsageDay> GetDayAsync(
        string providerKind,
        DateTime? utcDate = null,
        CancellationToken cancellationToken = default)
    {
        var date = (utcDate ?? DateTime.UtcNow).ToString("yyyy-MM-dd");
        var key = KeyPrefix + providerKind + "." + date;
        var current = ReadCounter(await AiSettingsStore.GetAsync(repository, key));
        return new UsageDay(
            current.Requests,
            current.Succeeded,
            current.Failed,
            current.PromptTokens,
            current.CompletionTokens,
            current.TotalTokens,
            current.LastStatusCode,
            current.RetryAfterSeconds);
    }
}
