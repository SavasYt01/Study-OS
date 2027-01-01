using System.Text.Json;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>
/// Faz 18-A — Modelın yapılandırılmış (JSON) çıktısını güvenli biçimde ayrıştırır.
/// Bozuk/eksik JSON'da null döner; çağıran taraf güvenli metin fallback'ine
/// düşer. Ayrıştırma başarısız diye hata fırlatılmaz.
/// </summary>
public static class TutorResponseParser
{
    public static StructuredTutorFields? TryParse(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return null;

        var json = ExtractJsonObject(raw);
        if (json is null) return null;

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return null;

            var answer = ReadString(root, "answer") ?? ReadString(root, "explanation");
            var followUp = ReadString(root, "followUp");
            var misconception = ReadString(root, "misconception");
            var nextAction = ReadString(root, "nextAction") ?? "continue";
            var confidence = NormalizeConfidence(ReadString(root, "confidence"));
            var actions = ReadActions(root);

            if (answer is null && followUp is null && misconception is null) return null;
            return new StructuredTutorFields(answer, followUp, misconception, nextAction, confidence, actions);
        }
        catch (JsonException)
        {
            return null;
        }
        catch (InvalidOperationException)
        {
            return null;
        }
    }

    /// <summary>Metnin ilk '{' ile son '}' arasındaki kısmını alır; yoksa null.</summary>
    private static string? ExtractJsonObject(string raw)
    {
        var start = raw.IndexOf('{');
        var end = raw.LastIndexOf('}');
        if (start < 0 || end <= start) return null;
        return raw[start..(end + 1)];
    }

    /// <summary>
    /// İzin verilen işlem listesini okur. Bilinmeyen tipler ve bozuk alanlar
    /// sessizce atlanır (üst sınır: 3 işlem); yürütme yine de servis
    /// katmanında ayrıca doğrulanır.
    /// </summary>
    private static IReadOnlyList<TutorAction> ReadActions(JsonElement root)
    {
        if (!root.TryGetProperty("actions", out var array) ||
            array.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var actions = new List<TutorAction>();
        foreach (var item in array.EnumerateArray())
        {
            if (actions.Count >= 3) break;
            if (item.ValueKind != JsonValueKind.Object) continue;

            var type = ReadString(item, "type")?.Trim().ToLowerInvariant();
            if (!TutorAction.IsSupportedType(type)) continue;

            var title = (ReadString(item, "title") ?? ReadString(item, "text") ?? string.Empty).Trim();
            if (title.Length == 0) continue;

            int? minutes = null;
            if (item.TryGetProperty("minutes", out var m) && m.TryGetInt32(out var mValue))
            {
                minutes = mValue;
            }

            actions.Add(new TutorAction(
                type!,
                title,
                ReadString(item, "due")?.Trim(),
                minutes,
                ReadString(item, "detail")?.Trim(),
                ReadString(item, "translation")?.Trim()));
        }
        return actions;
    }

    private static string? ReadString(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static string NormalizeConfidence(string? value) => value?.ToLowerInvariant() switch
    {
        "high" => "high",
        "medium" => "medium",
        _ => "low"
    };
}
