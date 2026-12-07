namespace StudyOS.App.Models;

public sealed record VocabularyEntry(
    long Id,
    string Level,
    string Front,
    string Back,
    string WordType,
    string Ipa,
    string Pronunciation,
    string ExampleEn,
    string ExampleTr,
    string Notes,
    string NextReviewAt,
    int ReviewIntervalDays,
    bool IsMastered)
{
    public string StatusLabel => IsMastered ? "Ustalaşıldı" : "Tekrar bekliyor";
    public string SummaryLine =>
        $"{Level} · {(string.IsNullOrWhiteSpace(WordType) ? "kelime" : WordType)} · {Back}";
    public string PronunciationLine =>
        string.IsNullOrWhiteSpace(Ipa) && string.IsNullOrWhiteSpace(Pronunciation)
            ? ""
            : $"{Ipa}  {Pronunciation}".Trim();
    public string ReviewLine =>
        IsMastered
            ? $"Ustalaşıldı · aralık {ReviewIntervalDays} gün"
            : $"Tekrar: {FormatDate(NextReviewAt)} · aralık {ReviewIntervalDays} gün";

    private static string FormatDate(string value) =>
        DateTime.TryParse(value, out var date) ? date.ToString("dd.MM.yyyy") : value;
}

public sealed record VocabularyDraft(
    string Level,
    string Front,
    string Back,
    string? WordType,
    string? Ipa,
    string? Pronunciation,
    string? ExampleEn,
    string? ExampleTr,
    string? Notes,
    string NextReviewAt,
    int ReviewIntervalDays,
    bool IsMastered);

public sealed record IrregularVerb(
    long Id,
    string Base,
    string Past,
    string Participle,
    string MeaningTr,
    string ExampleEn,
    string ExampleTr)
{
    public string FormsLine => $"{Base}  →  {Past}  →  {Participle}";
}

public sealed record ReadingQuestion(
    long Id,
    long TextId,
    string Prompt,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string CorrectOption,
    string Explanation);

public sealed record ReadingText(
    long Id,
    string StableKey,
    string Level,
    string Title,
    string Body,
    int SortOrder,
    IReadOnlyList<ReadingQuestion> Questions)
{
    public string HeaderLine => $"{Level} · {Title}";
}

public sealed record ReadingWordToken(
    string DisplayText,
    string CleanWord,
    bool IsWord,
    bool IsKnown)
{
    public string TooltipText => IsKnown
        ? "Kelime listende var — tıklayıp detayını gör"
        : "Tıklayıp anlamını gör veya listene ekle";
}

public static class EnglishStudyModes
{
    public const string Flashcards = "Flashcards";
    public const string MultipleChoice = "Çoktan seçmeli";
    public const string EnToTr = "EN → TR";
    public const string TrToEn = "TR → EN";
    public const string FillBlank = "Boşluk doldurma";
    public const string WrittenAnswer = "Yazılı cevap";
    public const string MixedReview = "Karışık tekrar";
    public const string IrregularVerbQuiz = "Düzensiz fiil testi";

    public static readonly IReadOnlyList<string> All =
    [
        Flashcards,
        MultipleChoice,
        EnToTr,
        TrToEn,
        FillBlank,
        WrittenAnswer,
        MixedReview,
        IrregularVerbQuiz
    ];
}

public sealed record EnglishPracticeCard(
    long? FlashcardId,
    long? IrregularVerbId,
    string Mode,
    string Level,
    string Prompt,
    string Hint,
    string ExpectedAnswer,
    string ExtraInfo,
    IReadOnlyList<string> Choices,
    int ReviewIntervalDays,
    bool IsChoiceMode,
    bool IsWrittenMode,
    bool IsFlashcardMode);
