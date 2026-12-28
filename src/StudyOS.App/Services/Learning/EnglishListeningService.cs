using System.Globalization;
using System.Text.RegularExpressions;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning;

/// <summary>Dinleme (dictation) alıştırması; hedef cümle gerçek okuma içeriğinden gelir.</summary>
public sealed record ListeningExercise(
    string Key,
    string Sentence,
    string SourceTitle,
    string HintTr)
{
    /// <summary>ComboBox seçim kutusu ham record metni yerine okunur kaynak başlığı gösterir.</summary>
    public override string ToString() => SourceTitle;
}

/// <summary>Dinleme cevabının değerlendirmesi. Telaffuz puanı değildir.</summary>
public sealed record ListeningEvaluation(
    bool IsCorrect,
    double WordMatchRatio,
    string Feedback)
{
    public double Score => WordMatchRatio;
}

/// <summary>
/// Faz 6 — Çevrimdışı dinleme alıştırmaları.
///
/// Cümle Windows yerel TTS ile okunur; öğrenci duyduğunu yazar. Değerlendirme
/// kelime örtüşmesine dayanır ve bunu açıkça belirtir: bu bir telaffuz veya
/// konuşma akıcılığı ölçümü değildir. Mikrofon da kullanılmaz.
/// </summary>
public sealed class EnglishListeningService
{
    public const string LimitsNotice =
        "Dinleme alıştırması kelime örtüşmesini ölçer; telaffuz, akıcılık veya konuşma puanı üretmez. " +
        "Konuşma sekmesi de metin tabanlıdır ve mikrofon kullanmaz.";

    private static readonly Regex NonWord = new(@"[^\p{L}\p{N}'\s]", RegexOptions.Compiled);
    private static readonly Regex Whitespace = new(@"\s+", RegexOptions.Compiled);

    private readonly EntityRepository _repository;
    private readonly VocabularyService _vocabulary;
    private readonly EnglishSkillService _skills;
    private readonly LearningActivityService _activities;
    private readonly TtsService? _tts;

    public EnglishListeningService(EntityRepository repository, TtsService? tts = null)
    {
        _repository = repository;
        _vocabulary = new VocabularyService(repository);
        _skills = new EnglishSkillService(repository);
        _activities = new LearningActivityService(repository);
        _tts = tts;
    }

    /// <summary>Seviyeye uygun dinleme cümleleri (okuma metinlerinden).</summary>
    public async Task<IReadOnlyList<ListeningExercise>> GetExercisesAsync(
        string level = "A1", int take = 5)
    {
        await _vocabulary.EnsureSeededAsync();
        var readings = await _vocabulary.ListReadingTextsAsync(level);
        var exercises = new List<ListeningExercise>();

        foreach (var reading in readings)
        {
            var index = 0;
            foreach (var sentence in SplitSentences(reading.Body))
            {
                index++;
                exercises.Add(new ListeningExercise(
                    $"{reading.StableKey}:{index}",
                    sentence,
                    reading.Title,
                    "Cümleyi dinle, duyduğunu yaz. Noktalama zorunlu değil."));
                if (exercises.Count >= take) return exercises;
            }
        }

        if (exercises.Count > 0) return exercises;

        // Okuma metni yoksa kelime örnek cümleleri kullanılır (yine gerçek içerik).
        var words = await _vocabulary.ListVocabularyAsync("", level);
        foreach (var word in words.Where(w => !string.IsNullOrWhiteSpace(w.ExampleEn)).Take(take))
        {
            exercises.Add(new ListeningExercise(
                "word:" + word.Id,
                word.ExampleEn,
                "Kelime örneği: " + word.Front,
                "Cümleyi dinle, duyduğunu yaz."));
        }
        return exercises;
    }

    /// <summary>Cümleyi yerel TTS ile okur. Ses yoksa false döner ve neden bildirilir.</summary>
    public bool Speak(ListeningExercise exercise, out string message)
    {
        if (_tts is null)
        {
            message = "Sesli okuma bu kurulumda etkin değil; cümleyi yazarak da çalışabilirsin.";
            return false;
        }

        var started = _tts.Speak(exercise.Sentence);
        message = started
            ? "Cümle okunuyor. Duyduğunu yaz."
            : "Sesli okuma kullanılamıyor" +
              (string.IsNullOrEmpty(_tts.LastError) ? "." : ": " + _tts.LastError);
        return started;
    }

    /// <summary>Yazılı cevabı hedef cümleyle kelime örtüşmesi üzerinden karşılaştırır.</summary>
    public static ListeningEvaluation Evaluate(ListeningExercise exercise, string answer)
    {
        var expectedWords = Words(exercise.Sentence);
        var answerWords = Words(answer);
        if (answerWords.Count == 0)
        {
            return new ListeningEvaluation(false, 0,
                "Cevap boş. Cümleyi dinleyip tahminini yaz.");
        }
        if (expectedWords.Count == 0)
        {
            return new ListeningEvaluation(false, 0, "Hedef cümle boş; alıştırma değerlendirilemedi.");
        }

        var matched = 0;
        var pool = new List<string>(expectedWords);
        foreach (var word in answerWords)
        {
            var index = pool.IndexOf(word);
            if (index >= 0)
            {
                matched++;
                pool.RemoveAt(index);
            }
        }

        var ratio = (double)matched / expectedWords.Count;
        var correct = ratio >= 0.8;
        var feedback = correct
            ? $"Yeterli örtüşme: kelimelerin %{Math.Round(ratio * 100)} kadarı doğru. (Telaffuz puanı değildir.)"
            : $"Örtüşme %{Math.Round(ratio * 100)}. Tekrar dinle ve eksik kelimelere odaklan. (Telaffuz puanı değildir.)";
        return new ListeningEvaluation(correct, ratio, feedback);
    }

    /// <summary>Denemeyi beceri geçmişine ve birleşik akışa yazar.</summary>
    public async Task RecordAttemptAsync(
        ListeningExercise exercise, string answer, ListeningEvaluation evaluation)
    {
        await _skills.LogAsync(EnglishSkills.Listening, "listening_dictation",
            $"{exercise.Key}; örtüşme={evaluation.WordMatchRatio:0.00}; doğru={evaluation.IsCorrect}");
        await _activities.RecordAsync(new LearningActivityRecord(
            "listening:" + Guid.NewGuid().ToString("N"),
            "english",
            "listening_attempt",
            SubjectKey: EnglishSkills.Listening,
            IsCorrect: evaluation.IsCorrect,
            Score: evaluation.Score,
            Detail: exercise.SourceTitle));
    }

    private static IReadOnlyList<string> SplitSentences(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return [];
        return body
            .Split(['.', '!', '?'], StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length is >= 4 and <= 18)
            .Select(s => s + ".")
            .ToList();
    }

    private static List<string> Words(string text)
    {
        var normalized = Whitespace.Replace(
            NonWord.Replace(text.ToLower(new CultureInfo("tr-TR")), " ").Trim(), " ");
        return normalized.Length == 0
            ? []
            : normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
    }
}
