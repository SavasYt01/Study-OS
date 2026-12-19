using System.Text;
using System.Text.RegularExpressions;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Faz 21 (P21-01) — bir konunun önkoşul durumu. Karar tamamen deterministiktir:
/// yalnızca içerik tablosu metni (<c>content_topics.prerequisites</c>), konu
/// sırası ve <c>topic_progress</c> kullanılır; LLM veya tahmin yoktur.
/// </summary>
/// <param name="TopicKey">Konu anahtarı.</param>
/// <param name="PrerequisiteKeys">Önkoşul olarak sayılan konu anahtarları.</param>
/// <param name="UnmetTitles">Henüz "learned" olmayan önkoşul konularının başlıkları.</param>
/// <param name="Rule">
/// Kural kaynağı: <see cref="PrerequisiteService.RuleNone"/> (açıkça önkoşul yok),
/// <see cref="PrerequisiteService.RuleText"/> (metinde önceki konu başlığı geçiyor) veya
/// <see cref="PrerequisiteService.RuleSequential"/> (metin eşleşmedi; sıralı müfredat kuralı).
/// </param>
public sealed record TopicPrerequisiteState(
    string TopicKey,
    IReadOnlyList<string> PrerequisiteKeys,
    IReadOnlyList<string> UnmetTitles,
    string Rule)
{
    public bool IsLocked => UnmetTitles.Count > 0;

    /// <summary>Liste rozeti için kısa metin; kilitli değilse boş.</summary>
    public string LockLabel => IsLocked ? string.Join(", ", UnmetTitles) : "";
}

/// <summary>
/// Faz 21 (P21-01) — konu önkoşullarını çözümler.
///
/// Çözüm sırası (hepsi deterministik):
///  1. Önkoşul metni boşsa veya açıkça "yok" diyorsa → önkoşul yok.
///  2. Metin, rotada önceki bir konunun başlığını içeriyorsa → o konular önkoşuldur.
///  3. Hiç başlık eşleşmezse → sıralı müfredat kuralı: bir önceki konu önkoşuldur
///     (metin "bilmen gerekenler" olarak kaldığında sıra bozulmaz).
/// Bir önkoşul, <c>topic_progress.status = 'learned'</c> olduğunda karşılanmış sayılır.
/// </summary>
public sealed class PrerequisiteService(EntityRepository entities)
{
    public const string RuleNone = "none";
    public const string RuleText = "text";
    public const string RuleSequential = "sequential";

    private sealed record TopicRow(string Key, string Title, string Prerequisites, string Status);

    /// <summary>Rota içindeki tüm konuların önkoşul durumunu sırayla çözer.</summary>
    public async Task<IReadOnlyDictionary<string, TopicPrerequisiteState>> ResolveTrackAsync(string trackKey)
    {
        var states = new Dictionary<string, TopicPrerequisiteState>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(trackKey))
        {
            return states;
        }

        var rows = await entities.QueryAsync(
            """
            SELECT c.stable_key, c.title, c.prerequisites,
                   COALESCE(p.status, 'not_started') AS status
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.track_key = $track
            ORDER BY c.sort_order, c.id;
            """,
            ("$track", trackKey));

        var topics = rows.Select(row => new TopicRow(
            row.Text("stable_key") ?? "",
            row.Text("title") ?? "",
            row.Text("prerequisites") ?? "",
            row.Text("status") ?? "not_started")).ToList();

        var learned = topics
            .Where(topic => topic.Status == "learned")
            .Select(topic => topic.Key)
            .ToHashSet(StringComparer.Ordinal);

        for (var index = 0; index < topics.Count; index++)
        {
            var topic = topics[index];
            var (keys, rule) = ResolveRequired(topics, index);
            var unmet = keys
                .Where(key => !learned.Contains(key))
                .Select(key => topics.First(candidate => candidate.Key == key).Title)
                .ToList();
            states[topic.Key] = new TopicPrerequisiteState(topic.Key, keys, unmet, rule);
        }

        return states;
    }

    /// <summary>Tek bir konu için önkoşul durumu; konu bulunamazsa null.</summary>
    public async Task<TopicPrerequisiteState?> ResolveAsync(string topicKey)
    {
        if (string.IsNullOrWhiteSpace(topicKey))
        {
            return null;
        }

        var rows = await entities.QueryAsync(
            "SELECT track_key FROM content_topics WHERE stable_key = $key;",
            ("$key", topicKey));
        if (rows.Count == 0)
        {
            return null;
        }

        var states = await ResolveTrackAsync(rows[0].Text("track_key") ?? "");
        return states.TryGetValue(topicKey, out var state) ? state : null;
    }

    private static (IReadOnlyList<string> Keys, string Rule) ResolveRequired(
        IReadOnlyList<TopicRow> topics, int index)
    {
        var text = Normalize(topics[index].Prerequisites);
        if (IsNoneText(text) || index == 0)
        {
            return ([], RuleNone);
        }

        var matched = new List<string>();
        for (var previous = 0; previous < index; previous++)
        {
            var title = Normalize(topics[previous].Title);
            if (title.Length > 0 && ContainsAsPhrase(text, title))
            {
                matched.Add(topics[previous].Key);
            }
        }

        return matched.Count > 0
            ? (matched, RuleText)
            : ([topics[index - 1].Key], RuleSequential);
    }

    private static bool IsNoneText(string normalized) =>
        normalized.Length == 0 ||
        normalized is "yok" or "onkosul yok" or "onkosul yoktur" or "none" or "yoktur";

    /// <summary>İki yan yana kelime sınırı ile eşleşme (kısmi kelime yakalanmaz).</summary>
    private static bool ContainsAsPhrase(string text, string phrase) =>
        (" " + text + " ").Contains(" " + phrase + " ", StringComparison.Ordinal);

    /// <summary>
    /// Türkçe küçük harfe indirger, noktalama ve sembolleri boşluğa çevirir,
    /// çoklu boşlukları tekilleştirir. "Üslü Sayılar" ↔ "üslü sayılar" eşleşmesi
    /// büyük/küçük harf ve noktalama farklarından etkilenmez.
    /// </summary>
    private static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "";
        }

        var lowered = value.ToLowerInvariant().Replace('ı', 'i').Replace('İ', 'i');
        var builder = new StringBuilder(lowered.Length);
        foreach (var character in lowered)
        {
            builder.Append(char.IsLetterOrDigit(character) ? character : ' ');
        }

        return Regex.Replace(builder.ToString(), @"\s+", " ").Trim();
    }
}
