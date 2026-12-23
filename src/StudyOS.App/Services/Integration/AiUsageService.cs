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
        catch (JsonException ex)
        {
            // Bozuk sayaç JSON'u sessizce sıfırlanmasın; açık hata verilsin.
            throw new InvalidOperationException(
                "AI kullanım sayacı bozuk JSON içeriyor; mevcut sayaç sıfırlanmadı. Ayarlar verisini kontrol edin.", ex);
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

        var successDelta = success ? 1 : 0;
        var failedDelta = success ? 0 : 1;
        var promptTokens = usage?.PromptTokens ?? 0;
        var completionTokens = usage?.CompletionTokens ?? 0;
        var totalTokens = usage?.TotalTokens ?? 0;
        // Hata yoksa null binder; SQL tarafında COALESCE ile mevcut değer korunur.
        int? lastStatusCode = error?.StatusCode is null ? null : (int)error.StatusCode.Value;
        double? retryAfterSeconds = error?.RetryAfter?.TotalSeconds;

        // Bug 3: Okuma-değiştirme-yazma yerine TEK atomik UPSERT statement.
        // SQLite JSON1 fonksiyonları (json_object/json_set/json_extract) ile
        // sayaç artışı veritabanı seviyesinde atomik yapılır; eşzamanlı
        // isteklerde SQLITE_BUSY/kayıp güncelleme riski ortadan kalkar.
        // Bozuk JSON mevcutsa json_extract/json_set SQL hatası fırlatır;
        // sessizce sıfırlanmaz.
        await repository.ExecuteAsync(
            """
            INSERT INTO app_settings(key, value, updated_at)
            VALUES ($key, json_object(
                'Requests', 1,
                'Succeeded', $successDelta,
                'Failed', $failedDelta,
                'PromptTokens', $promptTokens,
                'CompletionTokens', $completionTokens,
                'TotalTokens', $totalTokens,
                'LastStatusCode', $lastStatusCode,
                'RetryAfterSeconds', $retryAfterSeconds
            ), CURRENT_TIMESTAMP)
            ON CONFLICT(key) DO UPDATE SET
                value = json_set(value,
                    '$.Requests', COALESCE(json_extract(value, '$.Requests'), 0) + 1,
                    '$.Succeeded', COALESCE(json_extract(value, '$.Succeeded'), 0) + $successDelta,
                    '$.Failed', COALESCE(json_extract(value, '$.Failed'), 0) + $failedDelta,
                    '$.PromptTokens', COALESCE(json_extract(value, '$.PromptTokens'), 0) + $promptTokens,
                    '$.CompletionTokens', COALESCE(json_extract(value, '$.CompletionTokens'), 0) + $completionTokens,
                    '$.TotalTokens', COALESCE(json_extract(value, '$.TotalTokens'), 0) + $totalTokens,
                    '$.LastStatusCode', COALESCE($lastStatusCode, json_extract(value, '$.LastStatusCode')),
                    '$.RetryAfterSeconds', COALESCE($retryAfterSeconds, json_extract(value, '$.RetryAfterSeconds'))
                ),
                updated_at = CURRENT_TIMESTAMP;
            """,
            ("$key", (object?)key),
            ("$successDelta", successDelta),
            ("$failedDelta", failedDelta),
            ("$promptTokens", promptTokens),
            ("$completionTokens", completionTokens),
            ("$totalTokens", totalTokens),
            ("$lastStatusCode", (object?)lastStatusCode),
            ("$retryAfterSeconds", (object?)retryAfterSeconds));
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
