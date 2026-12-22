using System.Net;

namespace StudyOS.App.Services.Integration;

/// <summary>Sağlayıcıdan dönen token kullanım metadata'sı.</summary>
public sealed record AiTokenUsage(int? PromptTokens, int? CompletionTokens, int? TotalTokens);

/// <summary>HTTP durum kodu ve Retry-After bilgisini taşıyan provider hatası.</summary>
public sealed class AiProviderError : InvalidOperationException
{
    public AiProviderError(string message, HttpStatusCode? statusCode = null, TimeSpan? retryAfter = null)
        : base(message)
    {
        StatusCode = statusCode;
        RetryAfter = retryAfter;
    }

    public HttpStatusCode? StatusCode { get; }
    public TimeSpan? RetryAfter { get; }
}

/// <summary>Sağlayıcının son başarılı yanıtındaki token kullanımını exposes.</summary>
public interface ITutorUsageChatProvider
{
    AiTokenUsage? LastUsage { get; }
}
