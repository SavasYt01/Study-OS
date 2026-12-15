using System.Text.RegularExpressions;

namespace StudyOS.App.Data;

/// <summary>
/// Faz 15 — hassas veri temizliği. Hata kayıtları (app_errors) uygulama
/// boyunca tek noktadan yazılır; bu sınıftan geçmeyen hiçbir hata metni
/// saklanmaz. API anahtarları, token'lar, parolalar ve bağlantı metinleri
/// maskelenir. Maskelama kural tabanlıdır ve anahtarı/logu gizlemeyi amaçlar;
/// şifreleme değildir.
/// </summary>
public static partial class SensitiveDataRedactor
{
    // OpenAI/Anthropic tarzı anahtarlar: sk-..., sk-ant-...
    [GeneratedRegex(@"\bsk-[A-Za-z0-9_\-]{6,}", RegexOptions.Compiled)]
    private static partial Regex OpenAiStyleKey();

    // Authorization başlığı değerleri: Bearer xyz / Basic xyz
    [GeneratedRegex(@"\b(Bearer|Basic)\s+[A-Za-z0-9._\-+/=]{6,}", RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex AuthorizationValue();

    // key=..., token: ..., password=..., secret=... (değer en az 4 karakter)
    [GeneratedRegex(
        @"\b(api[_-]?key|apikey|access[_-]?token|refresh[_-]?token|token|password|pwd|secret|client[_-]?secret)\s*[=:]\s*[""']?[^\s""';,]{4,}",
        RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex KeyValue();

    // Bağlantı metinlerindeki parola alanı: Password=...; (DSN benzeri)
    [GeneratedRegex(
        @"\b(Data Source|Server|Host)=[^;]*;\s*(User Id|UID|Username)=[^;]*;\s*Password=[^;]*",
        RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex ConnectionString();

    /// <summary>Metindeki hassas parçaları maskeler; null/boş metni olduğu gibi döner.</summary>
    public static string Redact(string? text)
    {
        if (string.IsNullOrEmpty(text)) return text ?? string.Empty;

        var result = ConnectionString().Replace(text, "[bağlantı metni maskelendi]");
        result = KeyValue().Replace(result, static match =>
        {
            var separatorIndex = match.Value.IndexOfAny(['=', ':']);
            var key = separatorIndex > 0 ? match.Value[..separatorIndex] : match.Value;
            var separator = separatorIndex >= 0 ? match.Value[separatorIndex].ToString() : ":";
            // 3 yıldız bilinçli: yeniden eşleşmesin (maskelenmiş metin
            // ContainsSecret ile "sır içeriyor" diye raporlanmasın).
            return key + separator + "***";
        });
        result = OpenAiStyleKey().Replace(result, "sk-****");
        result = AuthorizationValue().Replace(result, static m => m.Groups[1].Value + " ****");
        return result;
    }

    /// <summary>Bir metnin maskelenmiş hâlinde anahtar içerip içermediğini test eder.</summary>
    public static bool ContainsSecret(string text) =>
        OpenAiStyleKey().IsMatch(text) ||
        AuthorizationValue().IsMatch(text) ||
        KeyValue().IsMatch(text);
}
