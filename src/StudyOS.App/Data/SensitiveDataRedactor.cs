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

    // JSON ve boşluklu tırnaklı değerler: "api_key":"..." / password: "a b".
    // Tırnaklı alternatif ayrı tutulur; düz değer kuralı boşlukları parçalayıp
    // secret'ın bir kısmını logda bırakmasın.
    [GeneratedRegex(
        @"(?<prefix>\b(?:api[_-]?key|apikey|access[_-]?token|refresh[_-]?token|token|password|pwd|secret|client[_-]?secret)\b\s*[""']?\s*[=:]\s*)(?<quote>[""'])(?!\*\*\*[""'])(?<value>(?:\\[\s\S]|(?!\k<quote>)[^\\])*)\k<quote>",
        RegexOptions.Compiled | RegexOptions.IgnoreCase)]
    private static partial Regex QuotedKeyValue();

    // Tırnaklı olmayan key=value biçimlerinde değer uzunluğu önemli değildir:
    // password=my; detay veya password=my secret gibi değerlerin tamamı maske
    //lenir. ;, virgül ve satır sonu değerin bitişini belirler; zaten maskelenmiş
    // *** değer ile tırnaklı değer bu kurala yeniden uygulanmaz.
    [GeneratedRegex(
        @"\b(api[_-]?key|apikey|access[_-]?token|refresh[_-]?token|token|password|pwd|secret|client[_-]?secret)\b\s*[""']?\s*[=:]\s*(?![""'])(?!\*\*\*)[^\r\n;,]+",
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
        result = QuotedKeyValue().Replace(result, static match =>
            match.Groups["prefix"].Value + match.Groups["quote"].Value + "***" + match.Groups["quote"].Value);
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
        QuotedKeyValue().IsMatch(text) ||
        KeyValue().IsMatch(text);
}
