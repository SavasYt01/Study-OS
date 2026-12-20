using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Yanlış kelime kaydı; birikim ve tekrar planı girişi için tek kaynak.</summary>
/// <param name="WrongCount">Bu kelimenin kaç kez yanlış cevaplandığı (gerçek sayaç).</param>
/// <param name="Resolved">Doğru cevapla veya tekrar değerlendirmesiyle kapatıldı mı.</param>
public sealed record EnglishWrongWordItem(
    long Id,
    string Word,
    string Meaning,
    string Source,
    string Skill,
    int WrongCount,
    bool Resolved,
    string NextReviewAt,
    string LastWrongAt)
{
    public string CountLabel => WrongCount == 1 ? "1 kez yanlış" : WrongCount + " kez yanlış";
    public string StateLabel => Resolved ? "Kapatıldı" : "Tekrar planında";
}

/// <summary>
/// Faz 19 (P19-05) — yanlış kelimelerin birikimi ve tekrar planına girişi.
///
/// Kural: pratikte yanlış cevaplanan kelime (kelime kartı veya düzensiz fiil)
/// buraya kaydedilir; kelime kartı olmayan yanlışlar (ör. düzensiz fiiller)
/// <c>english_wrong_words</c> üzerinden tekrar kuyruğuna girer. Kayıt silinmez,
/// yalnızca doğru cevapla veya tekrar değerlendirmesiyle kapatılır; sayımlar
/// gerçek olaylardan gelir.
/// </summary>
public sealed class EnglishWrongWordService(EntityRepository repository)
{
    public const string SourcePractice = "practice";
    public const string SourceReview = "review";
    public const string ItemKeyPrefix = "wrongword:";

    /// <summary>Yanlış kelimeyi kaydeder (aynı kelime tekrar yanlışsa sayaç artar, kayıt yeniden açılır).</summary>
    public async Task<EnglishWrongWordItem> RecordWrongAsync(
        string word, string meaning, string source = SourcePractice,
        string skill = EnglishSkills.Vocabulary, CancellationToken cancellationToken = default)
    {
        var clean = word.Trim();
        if (clean.Length == 0)
        {
            throw new InvalidOperationException("Yanlış kelime boş olamaz.");
        }
        if (!EnglishSkills.All.Contains(skill, StringComparer.Ordinal))
        {
            throw new ArgumentException($"Bilinmeyen beceri: {skill}", nameof(skill));
        }

        // UTC: kuyruk sorgusu CURRENT_TIMESTAMP (UTC) ile karşılaştırır.
        var now = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        await repository.ExecuteAsync(
            """
            INSERT INTO english_wrong_words (word, meaning, source, skill, wrong_count, resolved, last_wrong_at, next_review_at)
            VALUES ($word, $meaning, $source, $skill, 1, 0, $now, $now)
            ON CONFLICT(word) DO UPDATE SET
                meaning = CASE WHEN excluded.meaning = '' THEN english_wrong_words.meaning ELSE excluded.meaning END,
                wrong_count = english_wrong_words.wrong_count + 1,
                resolved = 0,
                last_wrong_at = excluded.last_wrong_at,
                next_review_at = excluded.next_review_at;
            """,
            ("$word", clean),
            ("$meaning", (meaning ?? "").Trim()),
            ("$source", source),
            ("$skill", skill),
            ("$now", now));

        var rows = await repository.QueryAsync(
            "SELECT id FROM english_wrong_words WHERE word = $word;",
            ("$word", clean));
        var item = await GetAsync(Convert.ToInt64(rows[0].Number("id")));
        return item ?? throw new InvalidOperationException("Yanlış kelime kaydı oluşturulamadı.");
    }

    /// <summary>
    /// Pratik kartındaki yanlış kelimeyi kaydeder. Kelime kartı → vocabulary,
    /// düzensiz fiil → grammar becerisi; bir beceri diğerine sayılmaz.
    /// </summary>
    public async Task<EnglishWrongWordItem?> RecordPracticeWrongAsync(
        long? flashcardId, long? irregularVerbId, string source = SourcePractice)
    {
        if (flashcardId is long cardId)
        {
            var rows = await repository.QueryAsync(
                "SELECT front, back FROM flashcards WHERE id = $id;", ("$id", cardId));
            if (rows.Count == 0) return null;
            return await RecordWrongAsync(
                rows[0].Text("front") ?? "", rows[0].Text("back") ?? "",
                source, EnglishSkills.Vocabulary);
        }

        if (irregularVerbId is long verbId)
        {
            var rows = await repository.QueryAsync(
                "SELECT base, meaning_tr FROM irregular_verbs WHERE id = $id;", ("$id", verbId));
            if (rows.Count == 0) return null;
            return await RecordWrongAsync(
                rows[0].Text("base") ?? "", rows[0].Text("meaning_tr") ?? "",
                source, EnglishSkills.Grammar);
        }

        return null;
    }

    /// <summary>Pratikte doğru cevaplanan kelimenin açık yanlış kaydını kapatır.</summary>
    public async Task ResolvePracticeCorrectAsync(long? flashcardId, long? irregularVerbId)
    {
        string? word = null;
        if (flashcardId is long cardId)
        {
            var rows = await repository.QueryAsync(
                "SELECT front FROM flashcards WHERE id = $id;", ("$id", cardId));
            word = rows.Count == 0 ? null : rows[0].Text("front");
        }
        else if (irregularVerbId is long verbId)
        {
            var rows = await repository.QueryAsync(
                "SELECT base FROM irregular_verbs WHERE id = $id;", ("$id", verbId));
            word = rows.Count == 0 ? null : rows[0].Text("base");
        }

        if (!string.IsNullOrWhiteSpace(word))
        {
            await ResolveByWordAsync(word);
        }
    }

    /// <summary>Kelimenin açık yanlış kaydını kapatır; kayıt yoksa sessizce geçer.</summary>
    public async Task ResolveByWordAsync(string word)
    {
        var clean = word.Trim();
        if (clean.Length == 0) return;
        await repository.ExecuteAsync(
            "UPDATE english_wrong_words SET resolved = 1 WHERE word = $word AND resolved = 0;",
            ("$word", clean));
    }

    /// <summary>Açık (veya tüm) yanlış kelimeler; en çok yanlıştan sıralı.</summary>
    public async Task<IReadOnlyList<EnglishWrongWordItem>> ListAsync(
        bool includeResolved = false, int take = 100)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, word, meaning, source, skill, wrong_count, resolved, next_review_at, last_wrong_at
            FROM english_wrong_words
            WHERE ($include = 1 OR resolved = 0)
            ORDER BY resolved, wrong_count DESC, last_wrong_at DESC, id
            LIMIT $take;
            """,
            ("$include", includeResolved ? 1 : 0),
            ("$take", Math.Clamp(take, 1, 500)));
        return rows.Select(Map).ToList();
    }

    public async Task<int> CountOpenAsync()
    {
        var rows = await repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM english_wrong_words WHERE resolved = 0;");
        return rows.Count == 0 ? 0 : Convert.ToInt32(rows[0].Number("n"));
    }

    private async Task<EnglishWrongWordItem?> GetAsync(long id)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, word, meaning, source, skill, wrong_count, resolved, next_review_at, last_wrong_at
            FROM english_wrong_words WHERE id = $id;
            """,
            ("$id", id));
        return rows.Count == 0 ? null : Map(rows[0]);
    }

    private static EnglishWrongWordItem Map(EntityRow row) => new(
        Convert.ToInt64(row.Number("id")),
        row.Text("word") ?? "",
        row.Text("meaning") ?? "",
        row.Text("source") ?? SourcePractice,
        row.Text("skill") ?? EnglishSkills.Vocabulary,
        Math.Max(1, Convert.ToInt32(row.Number("wrong_count"))),
        row.Text("resolved") == "1",
        row.Text("next_review_at") ?? "",
        row.Text("last_wrong_at") ?? "");
}
