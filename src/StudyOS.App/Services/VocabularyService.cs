using System.Globalization;
using System.Text.RegularExpressions;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// İngilizce kelime, düzensiz fiil, okuma ve çok modlu çalışma servisi.
/// Mevcut flashcards tablosunu ve tek ReviewSchedulingService merdivenini korur;
/// detaylar flashcard_details yan tablosunda tutulur.
/// </summary>
public sealed partial class VocabularyService
{
    private readonly EntityRepository _repository;
    private readonly EnglishSeedService _seed;
    private bool _seeded;

    public VocabularyService(EntityRepository repository)
    {
        _repository = repository;
        _seed = new EnglishSeedService(repository);
    }

    public Task LogErrorAsync(Exception exception, string source) =>
        _repository.LogErrorAsync(exception.Message, source);

    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        if (_seeded) return;
        await _seed.EnsureSeededAsync(cancellationToken);
        _seeded = true;
    }

    public async Task<IReadOnlyList<VocabularyEntry>> ListVocabularyAsync(
        string search = "",
        string level = "Tümü",
        string statusFilter = "Tümü",
        CancellationToken cancellationToken = default)
    {
        await EnsureSeededAsync(cancellationToken);
        var conditions = new List<string>();
        var parameters = new List<(string Name, object? Value)>();

        if (!string.IsNullOrWhiteSpace(search))
        {
            conditions.Add(
                "(COALESCE(f.front,'') LIKE $search OR COALESCE(f.back,'') LIKE $search " +
                "OR COALESCE(d.example_en,'') LIKE $search OR COALESCE(d.word_type,'') LIKE $search)");
            parameters.Add(("$search", "%" + search.Trim() + "%"));
        }
        if (!string.IsNullOrWhiteSpace(level) && level != "Tümü")
        {
            conditions.Add("UPPER(COALESCE(f.level, 'A1')) = UPPER($level)");
            parameters.Add(("$level", level.Trim()));
        }
        if (statusFilter == "Açık")
        {
            conditions.Add("COALESCE(f.is_mastered, 0) = 0");
        }
        else if (statusFilter == "Ustalaşıldı")
        {
            conditions.Add("COALESCE(f.is_mastered, 0) = 1");
        }
        else if (statusFilter == "Bugün tekrar")
        {
            conditions.Add("COALESCE(f.is_mastered, 0) = 0 AND date(f.next_review_at) <= date('now','localtime')");
        }

        var where = conditions.Count == 0 ? "" : "WHERE " + string.Join(" AND ", conditions);
        var rows = await _repository.QueryAsync(
            $"""
             SELECT f.id, COALESCE(f.level, 'A1') AS level, f.front, f.back,
                    COALESCE(f.next_review_at, '') AS next_review_at,
                    COALESCE(f.review_interval_days, 1) AS review_interval_days,
                    COALESCE(f.is_mastered, 0) AS is_mastered,
                    COALESCE(d.word_type, '') AS word_type,
                    COALESCE(d.ipa, '') AS ipa,
                    COALESCE(d.pronunciation, '') AS pronunciation,
                    COALESCE(d.example_en, '') AS example_en,
                    COALESCE(d.example_tr, '') AS example_tr,
                    COALESCE(d.notes, '') AS notes
             FROM flashcards f
             LEFT JOIN flashcard_details d ON d.flashcard_id = f.id
             {where}
             ORDER BY COALESCE(f.is_mastered, 0), f.next_review_at, lower(f.front);
             """,
            parameters.ToArray());

        return rows.Select(MapEntry).ToList();
    }

    public async Task<long> CreateWordAsync(VocabularyDraft draft, CancellationToken cancellationToken = default)
    {
        ValidateDraft(draft);
        long id = 0;
        await _repository.ExecuteInTransactionAsync(async db =>
        {
            id = await db.InsertAsync("flashcards", BuildCardValues(draft));
            await UpsertDetailsAsync(db, id, draft);
            await SyncScheduleAsync(db, id, draft.IsMastered, draft.NextReviewAt, draft.ReviewIntervalDays);
        }, cancellationToken);
        return id;
    }

    public async Task UpdateWordAsync(long id, VocabularyDraft draft, CancellationToken cancellationToken = default)
    {
        ValidateDraft(draft);
        await _repository.ExecuteInTransactionAsync(async db =>
        {
            await db.UpdateAsync("flashcards", id, BuildCardValues(draft));
            await UpsertDetailsAsync(db, id, draft);
            await SyncScheduleAsync(db, id, draft.IsMastered, draft.NextReviewAt, draft.ReviewIntervalDays);
        }, cancellationToken);
    }

    public async Task DeleteWordAsync(long id, CancellationToken cancellationToken = default)
    {
        await _repository.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                "DELETE FROM legacy_review_schedule WHERE source_table = 'flashcards' AND source_id = $id;",
                ("$id", id));
            await db.DeleteAsync("flashcards", id);
        }, cancellationToken);
    }

    public async Task<VocabularyEntry?> AddOrQueueWordAsync(
        string word,
        string meaningTr,
        string level = "A1",
        string? exampleEn = null,
        CancellationToken cancellationToken = default)
    {
        var clean = CleanToken(word);
        if (string.IsNullOrWhiteSpace(clean))
        {
            throw new InvalidOperationException("Geçerli bir İngilizce kelime gir.");
        }
        if (string.IsNullOrWhiteSpace(meaningTr))
        {
            throw new InvalidOperationException("Kelimenin Türkçe anlamı gerekli.");
        }

        var existing = await _repository.QueryAsync(
            "SELECT id FROM flashcards WHERE lower(front) = lower($front) LIMIT 1;",
            ("$front", clean));
        var nowDue = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        long targetId;
        if (existing.Count > 0)
        {
            targetId = existing[0].Id;
            await _repository.ExecuteInTransactionAsync(async db =>
            {
                await db.ExecuteAsync(
                    // Yeniden kuyruğa alınan kart "yeni kelime" gibi davranmalı;
                    // interval sıfırlanmazsa ustalaşmış kart merdiven tepesinden devam eder.
                    "UPDATE flashcards SET back = $back, next_review_at = $due, is_mastered = 0, review_interval_days = 1 WHERE id = $id;",
                    ("$back", meaningTr.Trim()), ("$due", nowDue), ("$id", targetId));
                await SyncScheduleAsync(db, targetId, false, nowDue, 1);
            }, cancellationToken);
        }
        else
        {
            targetId = await CreateWordAsync(new VocabularyDraft(
                string.IsNullOrWhiteSpace(level) ? "A1" : level.Trim().ToUpperInvariant(),
                clean,
                meaningTr.Trim(),
                "word",
                null,
                null,
                exampleEn,
                null,
                "Okuma parçasından eklendi",
                nowDue,
                1,
                false), cancellationToken);
        }

        var all = await ListVocabularyAsync(cancellationToken: cancellationToken);
        return all.FirstOrDefault(w => w.Id == targetId);
    }

    /// <summary>
    /// Tüm İngilizce çalışma modlarında tek canonical ReviewSchedulingService
    /// merdivenini uygular.
    /// </summary>
    public async Task<(int IntervalDays, string NextReviewAt, bool Mastered)> RecordStudyOutcomeAsync(
        long flashcardId, int quality, CancellationToken cancellationToken = default)
    {
        var rows = await _repository.QueryAsync(
            "SELECT review_interval_days FROM flashcards WHERE id = $id;", ("$id", flashcardId));
        if (rows.Count == 0) throw new InvalidOperationException("Kelime kartı bulunamadı.");

        var currentInterval = Math.Max(1, Convert.ToInt32(rows[0].Number("review_interval_days")));
        var repetitions = RepetitionsFor(currentInterval);
        var (interval, _) = ReviewSchedulingService.Schedule(Math.Clamp(quality, 0, 3), repetitions);
        var nextDue = DateTime.Now.AddDays(interval).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var mastered = quality >= ReviewSchedulingService.CorrectAnswerQuality;

        await _repository.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                "UPDATE flashcards SET next_review_at = $due, review_interval_days = $interval, is_mastered = $mastered WHERE id = $id;",
                ("$due", nextDue), ("$interval", interval), ("$mastered", mastered ? 1 : 0), ("$id", flashcardId));
            await SyncScheduleAsync(db, flashcardId, mastered, nextDue, interval);
        }, cancellationToken);

        return (interval, nextDue, mastered);
    }

    public async Task<IReadOnlyList<IrregularVerb>> ListIrregularVerbsAsync(
        string search = "", CancellationToken cancellationToken = default)
    {
        await EnsureSeededAsync(cancellationToken);
        var hasSearch = !string.IsNullOrWhiteSpace(search);
        var rows = hasSearch
            ? await _repository.QueryAsync(
                """
                SELECT id, base, past, participle, meaning_tr, COALESCE(example_en,'') AS example_en, COALESCE(example_tr,'') AS example_tr
                FROM irregular_verbs
                WHERE base LIKE $q OR past LIKE $q OR participle LIKE $q OR meaning_tr LIKE $q
                ORDER BY base;
                """,
                ("$q", "%" + search.Trim() + "%"))
            : await _repository.QueryAsync(
                """
                SELECT id, base, past, participle, meaning_tr, COALESCE(example_en,'') AS example_en, COALESCE(example_tr,'') AS example_tr
                FROM irregular_verbs
                ORDER BY base;
                """);

        return rows.Select(r => new IrregularVerb(
            r.Id,
            r.Text("base") ?? "",
            r.Text("past") ?? "",
            r.Text("participle") ?? "",
            r.Text("meaning_tr") ?? "",
            r.Text("example_en") ?? "",
            r.Text("example_tr") ?? "")).ToList();
    }

    public async Task<IReadOnlyList<ReadingText>> ListReadingTextsAsync(
        string level = "Tümü", CancellationToken cancellationToken = default)
    {
        await EnsureSeededAsync(cancellationToken);
        var hasLevel = !string.IsNullOrWhiteSpace(level) && level != "Tümü";
        var textRows = hasLevel
            ? await _repository.QueryAsync(
                "SELECT id, stable_key, level, title, body, sort_order FROM reading_texts WHERE UPPER(level) = UPPER($level) ORDER BY level, sort_order, id;",
                ("$level", level.Trim()))
            : await _repository.QueryAsync(
                "SELECT id, stable_key, level, title, body, sort_order FROM reading_texts ORDER BY level, sort_order, id;");

        var questionRows = await _repository.QueryAsync(
            """
            SELECT id, text_id, prompt, option_a, option_b, option_c, option_d, correct_option, COALESCE(explanation,'') AS explanation
            FROM reading_questions
            ORDER BY text_id, id;
            """);
        var questionsByText = questionRows
            .Select(r => new ReadingQuestion(
                r.Id,
                Convert.ToInt64(r.Number("text_id")),
                r.Text("prompt") ?? "",
                r.Text("option_a") ?? "",
                r.Text("option_b") ?? "",
                r.Text("option_c") ?? "",
                r.Text("option_d") ?? "",
                r.Text("correct_option") ?? "A",
                r.Text("explanation") ?? ""))
            .GroupBy(q => q.TextId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<ReadingQuestion>)g.ToList());

        return textRows.Select(r => new ReadingText(
            r.Id,
            r.Text("stable_key") ?? "",
            r.Text("level") ?? "A1",
            r.Text("title") ?? "",
            r.Text("body") ?? "",
            Convert.ToInt32(r.Number("sort_order")),
            questionsByText.TryGetValue(r.Id, out var q) ? q : [])).ToList();
    }

    public async Task<IReadOnlyList<EnglishPracticeCard>> BuildPracticeSessionAsync(
        string mode, string level = "Tümü", int maxItems = 12, CancellationToken cancellationToken = default)
    {
        var sessionLimit = Math.Clamp(maxItems, 1, 15);
        if (mode == EnglishStudyModes.IrregularVerbQuiz)
        {
            var verbs = await ListIrregularVerbsAsync(cancellationToken: cancellationToken);
            return BuildIrregularVerbCards(verbs, sessionLimit);
        }

        var words = await ListVocabularyAsync(level: level, cancellationToken: cancellationToken);
        if (words.Count == 0)
        {
            words = await ListVocabularyAsync(cancellationToken: cancellationToken);
        }
        if (words.Count == 0) return [];

        // Aynı anda aşırı kelime yüklememek için önce vadesi gelen/açık kartlardan en fazla 12 tane seç.
        var prioritized = words
            .OrderBy(w => w.IsMastered ? 1 : 0)
            .ThenBy(w => w.NextReviewAt, StringComparer.Ordinal)
            .Take(sessionLimit)
            .ToList();

        var cards = new List<EnglishPracticeCard>(prioritized.Count);
        for (var i = 0; i < prioritized.Count; i++)
        {
            var word = prioritized[i];
            var effectiveMode = mode == EnglishStudyModes.MixedReview
                ? MixedCycleMode(i, word)
                : mode;

            cards.Add(BuildWordPracticeCard(word, words, effectiveMode, i));
        }
        return cards;
    }

    public static IReadOnlyList<ReadingWordToken> TokenizeReadingBody(
        string body, IReadOnlyList<VocabularyEntry> knownWords)
    {
        if (string.IsNullOrWhiteSpace(body)) return [];
        var knownSet = new HashSet<string>(
            knownWords.Select(w => w.Front.Trim()), StringComparer.OrdinalIgnoreCase);

        var tokens = new List<ReadingWordToken>();
        foreach (Match match in TokenRegex().Matches(body))
        {
            var raw = match.Value;
            var clean = CleanToken(raw);
            var isWord = !string.IsNullOrWhiteSpace(clean) && char.IsLetter(clean[0]);
            tokens.Add(new ReadingWordToken(raw, clean, isWord, isWord && knownSet.Contains(clean)));
        }
        return tokens;
    }

    public static string CleanToken(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
        return raw.Trim().Trim('.', ',', ';', ':', '!', '?', '"', '\'', '(', ')', '’', '“', '”');
    }

    private static string MixedCycleMode(int index, VocabularyEntry word)
    {
        var hasBlank = !string.IsNullOrWhiteSpace(word.ExampleEn) &&
                       word.ExampleEn.Contains(word.Front, StringComparison.OrdinalIgnoreCase);
        return (index % 4) switch
        {
            0 => EnglishStudyModes.EnToTr,
            1 => EnglishStudyModes.TrToEn,
            2 when hasBlank => EnglishStudyModes.FillBlank,
            _ => EnglishStudyModes.WrittenAnswer
        };
    }

    private static EnglishPracticeCard BuildWordPracticeCard(
        VocabularyEntry word, IReadOnlyList<VocabularyEntry> pool, string mode, int seed)
    {
        var hint = string.Join(" · ",
            new[] { word.WordType, word.PronunciationLine }.Where(s => !string.IsNullOrWhiteSpace(s)));
        var extra = string.IsNullOrWhiteSpace(word.ExampleEn)
            ? word.Back
            : $"{word.ExampleEn}\n{word.ExampleTr}".Trim();

        if (mode == EnglishStudyModes.Flashcards)
        {
            return new EnglishPracticeCard(
                word.Id, null, mode, word.Level, word.Front, hint, word.Back, extra,
                [], word.ReviewIntervalDays, false, false, true);
        }

        if (mode == EnglishStudyModes.WrittenAnswer)
        {
            return new EnglishPracticeCard(
                word.Id, null, mode, word.Level,
                $"Türkçe karşılığının İngilizcesini yaz: \"{word.Back}\"",
                string.IsNullOrWhiteSpace(word.WordType) ? "Yazılı cevap" : $"{word.WordType} · Yazılı cevap",
                word.Front,
                extra,
                [], word.ReviewIntervalDays, false, true, false);
        }

        if (mode == EnglishStudyModes.FillBlank)
        {
            var blanked = !string.IsNullOrWhiteSpace(word.ExampleEn)
                ? Regex.Replace(
                    word.ExampleEn,
                    $@"\b{Regex.Escape(word.Front)}\b",
                    "_____",
                    RegexOptions.IgnoreCase)
                : $"The meaning of \"_____\" is \"{word.Back}\".";
            if (!blanked.Contains("_____", StringComparison.Ordinal))
            {
                blanked = $"{word.ExampleEn}  (_____ = {word.Back})";
            }
            var choices = BuildDistractors(word.Front, pool.Select(w => w.Front).ToList(), seed);
            return new EnglishPracticeCard(
                word.Id, null, mode, word.Level, blanked,
                $"İpucu: {word.Back}", word.Front, extra,
                choices, word.ReviewIntervalDays, true, false, false);
        }

        if (mode == EnglishStudyModes.TrToEn)
        {
            var choices = BuildDistractors(word.Front, pool.Select(w => w.Front).ToList(), seed);
            return new EnglishPracticeCard(
                word.Id, null, mode, word.Level,
                $"\"{word.Back}\" kelimesinin İngilizcesi nedir?",
                hint, word.Front, extra,
                choices, word.ReviewIntervalDays, true, false, false);
        }

        // Çoktan seçmeli / EN → TR
        var trChoices = BuildDistractors(word.Back, pool.Select(w => w.Back).ToList(), seed);
        return new EnglishPracticeCard(
            word.Id, null, mode, word.Level,
            $"\"{word.Front}\" ne demek?",
            hint, word.Back, extra,
            trChoices, word.ReviewIntervalDays, true, false, false);
    }

    private static IReadOnlyList<EnglishPracticeCard> BuildIrregularVerbCards(
        IReadOnlyList<IrregularVerb> verbs, int limit)
    {
        if (verbs.Count == 0) return [];
        var selected = verbs.Take(limit).ToList();
        var cards = new List<EnglishPracticeCard>(selected.Count);
        for (var i = 0; i < selected.Count; i++)
        {
            var v = selected[i];
            var askParticiple = i % 2 == 1;
            var expected = askParticiple ? v.Participle : v.Past;
            var prompt = askParticiple
                ? $"\"{v.Base}\" ({v.MeaningTr}) fiilinin V3 (Past Participle) hali nedir?"
                : $"\"{v.Base}\" ({v.MeaningTr}) fiilinin V2 (Past Simple) hali nedir?";
            var pool = verbs.Select(x => askParticiple ? x.Participle : x.Past).ToList();
            var choices = BuildDistractors(expected, pool, i);
            cards.Add(new EnglishPracticeCard(
                null, v.Id, EnglishStudyModes.IrregularVerbQuiz, "V1-V2-V3",
                prompt, v.FormsLine, expected, $"{v.ExampleEn}\n{v.ExampleTr}".Trim(),
                choices, 1, true, false, false));
        }
        return cards;
    }

    private static IReadOnlyList<string> BuildDistractors(
        string correct, IReadOnlyList<string> pool, int seed)
    {
        var distinct = pool
            .Where(x => !string.IsNullOrWhiteSpace(x) && !string.Equals(x, correct, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var picks = new List<string> { correct };
        if (distinct.Count > 0)
        {
            var start = Math.Abs(seed * 7 + correct.Length) % distinct.Count;
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            // Adım 3 ile havuz boyutunun EBOB'u 3'ten büyükse aynı indekse dönülebilir;
            // çakışmada indeksi kaydırarak yalnızca benzersiz çeldiriciler eklenir.
            var idx = start;
            var visited = 0;
            while (visited < distinct.Count && picks.Count < 4)
            {
                if (seen.Add(distinct[idx]))
                    picks.Add(distinct[idx]);
                idx = (idx + 3) % distinct.Count;
                visited++;
            }
        }
        return picks.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
    }

    private static VocabularyEntry MapEntry(EntityRow row) => new(
        row.Id,
        row.Text("level") ?? "A1",
        row.Text("front") ?? "",
        row.Text("back") ?? "",
        row.Text("word_type") ?? "",
        row.Text("ipa") ?? "",
        row.Text("pronunciation") ?? "",
        row.Text("example_en") ?? "",
        row.Text("example_tr") ?? "",
        row.Text("notes") ?? "",
        row.Text("next_review_at") ?? "",
        Math.Max(1, Convert.ToInt32(row.Number("review_interval_days"))),
        row.Text("is_mastered") == "1");

    private static Dictionary<string, object?> BuildCardValues(VocabularyDraft draft) => new(StringComparer.Ordinal)
    {
        ["level"] = string.IsNullOrWhiteSpace(draft.Level) ? "A1" : draft.Level.Trim().ToUpperInvariant(),
        ["front"] = draft.Front.Trim(),
        ["back"] = draft.Back.Trim(),
        ["next_review_at"] = string.IsNullOrWhiteSpace(draft.NextReviewAt)
            ? DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
            : draft.NextReviewAt.Trim(),
        ["review_interval_days"] = Math.Clamp(draft.ReviewIntervalDays, 1, 365),
        ["is_mastered"] = draft.IsMastered ? 1 : 0
    };

    private static Task UpsertDetailsAsync(EntityRepository db, long flashcardId, VocabularyDraft draft) =>
        db.ExecuteAsync(
            """
            INSERT INTO flashcard_details
                (flashcard_id, word_type, ipa, pronunciation, example_en, example_tr, notes)
            VALUES ($id, $type, $ipa, $pron, $exEn, $exTr, $notes)
            ON CONFLICT(flashcard_id) DO UPDATE SET
                word_type = excluded.word_type,
                ipa = excluded.ipa,
                pronunciation = excluded.pronunciation,
                example_en = excluded.example_en,
                example_tr = excluded.example_tr,
                notes = excluded.notes;
            """,
            ("$id", flashcardId),
            ("$type", NullIfBlank(draft.WordType)),
            ("$ipa", NullIfBlank(draft.Ipa)),
            ("$pron", NullIfBlank(draft.Pronunciation)),
            ("$exEn", NullIfBlank(draft.ExampleEn)),
            ("$exTr", NullIfBlank(draft.ExampleTr)),
            ("$notes", NullIfBlank(draft.Notes)));

    private static Task SyncScheduleAsync(
        EntityRepository db, long id, bool mastered, string due, int interval) =>
        db.ExecuteAsync(
            """
            INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
            VALUES ('flashcards', $id, $open, $due, $interval)
            ON CONFLICT(source_table, source_id) DO UPDATE SET
                is_open = excluded.is_open,
                due_at = excluded.due_at,
                interval_days = excluded.interval_days;
            """,
            ("$id", id),
            ("$open", mastered ? 0 : 1),
            ("$due", due),
            ("$interval", Math.Clamp(interval, 1, 365)));

    private static void ValidateDraft(VocabularyDraft draft)
    {
        if (string.IsNullOrWhiteSpace(draft.Front) || string.IsNullOrWhiteSpace(draft.Back))
        {
            throw new InvalidOperationException("İngilizce kelime ve Türkçe anlamı zorunlu.");
        }
        if (draft.ReviewIntervalDays is < 1 or > 365)
        {
            throw new InvalidOperationException("Tekrar aralığı 1–365 gün arasında olmalı.");
        }
    }

    private static int RepetitionsFor(int interval)
    {
        for (var i = 0; i < ReviewSchedulingService.Ladder.Length; i++)
        {
            if (ReviewSchedulingService.Ladder[i] == interval) return i;
        }
        return 0;
    }

    private static object NullIfBlank(string? value) =>
        string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();

    [GeneratedRegex(@"[A-Za-z']+[.,;:!?""'()]*|\s+")]
    private static partial Regex TokenRegex();
}
