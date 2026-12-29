using StudyOS.App.Services;

namespace StudyOS.App.Models;

/// <summary>Aşama 11 içerik sisteminin okuma modelleri. Tüm metinler kullanıcıya Türkçe gösterilir.</summary>
public sealed record ContentTrackItem(
    string Key,
    string Title,
    string Description,
    string ExamType,
    string Language,
    string CefrLevel,
    int TopicCount,
    int LearnedCount,
    int StartedCount = 0)
{
    /// <summary>Kartlarda tek binding ile gerçek ilerleme özeti.</summary>
    public string Meta => $"{TopicCount} konu · {LearnedCount} öğrenildi";

    /// <summary>0–100 aralığında, kayıtlı konu ilerlemesinden türetilmiş gerçek yüzdelik.</summary>
    public double ProgressPercent => TopicCount == 0 ? 0 : Math.Round(100d * LearnedCount / TopicCount);

    /// <summary>ComboBox seçim kutusu ham record metni yerine okunur ders başlığı gösterir.</summary>
    public override string ToString() => Title;
}

public sealed record TopicListItem(
    string Key,
    string TrackKey,
    string Title,
    string Summary,
    string Status,
    string ContentStatus,
    int EstimatedMinutes,
    int CorrectQuizAttempts = 0,
    int TotalQuizAttempts = 0,
    int TotalQuestionCount = 0,
    int SolvedExerciseCount = 0,
    int TotalExerciseCount = 0,
    bool ResourceOpened = false,
    bool VideoWatched = false,
    bool QuizSolved = false,
    // Faz 21 (P21-01): önkoşulu karşılanmamış konu. Yalnızca öneri/kilit
    // göstergesi için kullanılır; konu incelemesi engellenmez.
    bool PrerequisiteLocked = false,
    string PrerequisiteLabel = "")
{
    /// <summary>Liste rozeti: karşılanmamış önkoşul başlıkları; kilit yoksa boş.</summary>
    public string PrerequisiteBadge =>
        string.IsNullOrWhiteSpace(PrerequisiteLabel) ? "" : "Önkoşul: " + PrerequisiteLabel;

    /// <summary>ComboBox seçim kutusu ham record metni yerine okunur konu başlığı gösterir.</summary>
    public override string ToString() => Title;

    public LearningStage LearningStage => LearningProgressPolicy.Derive(
        Status,
        ResourceOpened || VideoWatched || QuizSolved || SolvedExerciseCount > 0,
        QuizSolved,
        CorrectQuizAttempts,
        TotalQuizAttempts,
        SolvedExerciseCount,
        TotalExerciseCount,
        VideoWatched);

    public string StatusLabel => LearningProgressPolicy.Label(LearningStage);
    public string StageKey => LearningProgressPolicy.Key(LearningStage);
    public string StageDescription => LearningProgressPolicy.Description(LearningStage);

    /// <summary>
    /// Konu çalışma ilerlemesi (0–100): kaynak, mini test ve alıştırmalar
    /// eşit ağırlıklı üç kalem üzerinden hesaplanır. Tüm girdiler gerçek
    /// ilerleme kayıtlarıdır (uydurma/placeholder değer yoktur).
    /// </summary>
    public double ProgressPercent
    {
        get
        {
            var score = (ResourceOpened ? 1d : 0d)
                      + (QuizSolved ? 1d : 0d);
            var parts = 2d;
            if (TotalExerciseCount > 0)
            {
                score += Math.Min(1d, (double)SolvedExerciseCount / TotalExerciseCount);
                parts += 1d;
            }

            return Math.Round(100d * score / parts, MidpointRounding.AwayFromZero);
        }
    }
}

public sealed record TopicProgressInfo(
    string Status,
    bool ResourceOpened,
    bool VideoWatched,
    bool QuizSolved,
    bool ExerciseSolved,
    string? LearnedAt,
    int SolvedExerciseCount = 0,
    int TotalExerciseCount = 0,
    int WatchedVideoCount = 0,
    int TotalVideoCount = 0,
    int CorrectQuizAttempts = 0,
    int TotalQuizAttempts = 0,
    int TotalQuestionCount = 0,
    string? NextReviewAt = null)
{
    public LearningStage LearningStage => LearningProgressPolicy.Derive(
        Status,
        ResourceOpened || VideoWatched || QuizSolved || ExerciseSolved || SolvedExerciseCount > 0,
        QuizSolved,
        CorrectQuizAttempts,
        TotalQuizAttempts,
        SolvedExerciseCount,
        TotalExerciseCount,
        VideoWatched);

    public string StatusLabel => LearningProgressPolicy.Label(LearningStage);
    public string StageKey => LearningProgressPolicy.Key(LearningStage);
    public string StageDescription => LearningProgressPolicy.Description(LearningStage);
    public string NextAction => LearningProgressPolicy.NextAction(LearningStage);

    public string NextReviewLabel => DateTime.TryParse(NextReviewAt, out var date)
        ? $"Sonraki tekrar: {date:dd.MM.yyyy HH:mm}"
        : "Planlanmış tekrar yok";
}

/// <summary>
/// Ders içeriğinin görüntülenebilir bloğu. Açıklama metni paragraf,
/// madde listesi (•) ve örnek satırlarına ayrılır; arayüz her bloğu
/// kendi biçiminde sunar (düz metin, madde listesi, vurgulu örnek alanı).
/// </summary>
public sealed record LessonContentBlock(string Kind, IReadOnlyList<string> Lines)
{
    public const string Paragraph = "paragraph";
    public const string List = "list";
    public const string Example = "example";

    public bool IsParagraph => Kind == Paragraph;
    public bool IsList => Kind == List;
    public bool IsExample => Kind == Example;

    /// <summary>Blok satırlarının tek metin birleşimi (erişilebilirlik için).</summary>
    public string Text => string.Join(Environment.NewLine, Lines);

    /// <summary>
    /// Çok satırlı ders açıklamasını bloklara ayırır: boş satır blok sonu,
    /// "• " satırları madde listesi, "Örnek" ile başlayan satırlar örnek
    /// alanıdır. Boş metin boş liste verir.
    /// </summary>
    public static IReadOnlyList<LessonContentBlock> Parse(string? content)
    {
        var blocks = new List<LessonContentBlock>();
        if (string.IsNullOrWhiteSpace(content)) return blocks;

        var paragraph = new List<string>();
        var list = new List<string>();
        var example = new List<string>();

        void FlushParagraph()
        {
            if (paragraph.Count == 0) return;
            blocks.Add(new LessonContentBlock(Paragraph, paragraph));
            paragraph = [];
        }

        void FlushList()
        {
            if (list.Count == 0) return;
            blocks.Add(new LessonContentBlock(List, list));
            list = [];
        }

        void FlushExample()
        {
            if (example.Count == 0) return;
            blocks.Add(new LessonContentBlock(Example, example));
            example = [];
        }

        foreach (var raw in content.Replace("\r\n", "\n").Split('\n'))
        {
            var line = raw.TrimEnd();
            if (string.IsNullOrWhiteSpace(line))
            {
                FlushParagraph();
                FlushList();
                FlushExample();
                continue;
            }

            var text = line.TrimStart();
            if (text.StartsWith("Örnek", StringComparison.Ordinal))
            {
                FlushParagraph();
                FlushList();
                example.Add(text);
                continue;
            }

            if (text.StartsWith("•", StringComparison.Ordinal))
            {
                FlushParagraph();
                FlushExample();
                var item = text.StartsWith("• ", StringComparison.Ordinal)
                    ? text[2..]
                    : text[1..].TrimStart();
                if (!string.IsNullOrWhiteSpace(item)) list.Add(item);
                continue;
            }

            FlushList();
            FlushExample();
            paragraph.Add(text);
        }

        FlushParagraph();
        FlushList();
        FlushExample();
        return blocks;
    }
}

/// <summary>Oturum içi adım; veritabanına yazılmaz, ilerleme mevcut kayıtlardan türetilir.</summary>
public sealed record LearningSessionStep(
    string Key,
    int Number,
    string Title,
    string Description,
    bool IsComplete,
    bool IsCurrent);

/// <summary>topic_content_links üzerinden bağlanmış kişisel konu; otomatik eşleşme yapılmaz.</summary>
public sealed record LinkedPersonalTopic(
    long Id,
    string Name,
    string Status,
    double MasteryPercent)
{
    public string StatusLabel => Status switch
    {
        "in_progress" => "Çalışılıyor",
        "needs_review" => "Tekrar gerekiyor",
        "learned" => "Öğrenildi",
        _ => "Başlanmadı"
    };

    public string MasteryLabel => $"%{MasteryPercent:0}";
}

public sealed record QuizQuestionItem(
    long Id,
    string Prompt,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string Explanation,
    string CorrectOption,
    string? Difficulty = null,
    string? OptionAExplanation = null,
    string? OptionBExplanation = null,
    string? OptionCExplanation = null,
    string? OptionDExplanation = null)
{
    public string DifficultyLabel => WrongQuestionMetadata.DifficultyLabel(Difficulty);

    public string GetOptionText(string letter) => letter switch
    {
        "A" => OptionA,
        "B" => OptionB,
        "C" => OptionC,
        "D" => OptionD,
        _ => ""
    };

    public string? GetOptionExplanation(string letter) => letter switch
    {
        "A" => OptionAExplanation,
        "B" => OptionBExplanation,
        "C" => OptionCExplanation,
        "D" => OptionDExplanation,
        _ => null
    };

    public bool HasSameMetadata(QuizQuestionItem? other) => other is not null &&
        Difficulty == other.Difficulty &&
        OptionAExplanation == other.OptionAExplanation &&
        OptionBExplanation == other.OptionBExplanation &&
        OptionCExplanation == other.OptionCExplanation &&
        OptionDExplanation == other.OptionDExplanation;
}

public sealed record LessonExerciseItem(
    long Id,
    string ExerciseKey,
    string Prompt,
    string? Hint,
    string Answer,
    string? Solution,
    bool IsSolved);

public sealed record ResourceItem(
    long Id,
    string StableKey,
    string Title,
    string Description,
    string Provider,
    string Url,
    string Subject,
    string Topic,
    string ExamType,
    string Language,
    string CefrLevel,
    string ResourceType,
    string AccessType,
    bool RequiresLogin,
    string LicenseType,
    string Attribution,
    string ContentMode,
    bool IsOfficial,
    string? LastVerifiedAt,
    string VerificationStatus,
    string Notes,
    bool IsFavorite,
    int OpenCount,
    bool IsWatched,
    string? LicenseUrl = null,
    string? ContentHash = null,
    bool? StorageAllowed = null,
    bool? RedistributionAllowed = null,
    string? ProviderId = null,
    string? Capabilities = null,
    string? LicenseConfirmedAt = null)
{
    public string AccessLabel => AccessType switch
    {
        "Free" => "Ücretsiz",
        "FreeWithAccount" => "Ücretsiz + hesap",
        "Freemium" => "Kısmen ücretsiz",
        "Paid" => "Ücretli",
        _ => "Doğrulanmadı"
    };

    public bool IsVideo => ResourceType == "Video";

    public string FavoriteButtonLabel => IsFavorite ? "Favorilerden çıkar" : "Favorilere ekle";

    public string WatchButtonLabel => IsWatched ? "İzlemeyi kaldır" : "Bu kaynağı izledim";
}

/// <summary>Bir ders adımının ayrı ve sıralı içeriği.</summary>
public sealed record TopicStepContent(
    long Id,
    string TopicKey,
    string StepKey,
    string Title,
    string Content,
    int SortOrder);

public sealed record TopicDetail(
    string Key,
    string TrackKey,
    string Title,
    string Summary,
    string Objectives,
    string Prerequisites,
    string Explanation,
    string Examples,
    string Rules,
    string CommonMistakes,
    string Exercise,
    string ContentStatus,
    int EstimatedMinutes,
    IReadOnlyList<QuizQuestionItem> Questions,
    IReadOnlyList<LessonExerciseItem> Exercises,
    IReadOnlyList<ResourceItem> Resources,
    TopicProgressInfo Progress,
    string Note)
{
    public bool IsReady => ContentStatus == "ready";

    /// <summary>Yeni adım metinleri; eski veritabanları/kataloglar için boş listeyle fallback.</summary>
    public IReadOnlyList<TopicStepContent> StepContents { get; init; } = [];
}

public sealed record ResourceFilter(
    string Search = "",
    string Subject = "Tümü",
    string Topic = "Tümü",
    string ExamType = "Tümü",
    string Language = "Tümü",
    string CefrLevel = "Tümü",
    string ResourceType = "Tümü",
    string AccessType = "Tümü",
    bool FavoritesOnly = false);

public sealed record QuizResult(
    bool IsCorrect,
    string CorrectOption,
    string Explanation,
    bool RequiresReason = false,
    bool RetryCompleted = false,
    string? ChosenOptionExplanation = null);

public sealed record LearningReviewItem(
    string ItemKey,
    string ItemType,
    string TopicKey,
    string TopicTitle,
    long? QuestionId,
    string Prompt,
    string ErrorReason,
    string? Remediation,
    int IntervalDays,
    int Repetitions,
    string DueAt,
    bool IsMastered,
    int? LastQuality,
    string? LastReviewedAt,
    string? Answer = null)
{
    public bool HasQuestion => QuestionId.HasValue;

    public string DueLabel =>
        DateTime.TryParse(DueAt, out var date) ? date.ToString("dd.MM.yyyy HH:mm") : DueAt;
}

public sealed record OptionChoice(string Letter, string Text);

public sealed record ReviewHistoryItem(
    string TopicKey,
    string Title,
    string Action,
    string? Note,
    string CreatedAt,
    string StatusLabel);

/// <summary>Tohumlama için salt veri tanımları; kullanıcı verisi içermez.</summary>
public sealed record TrackSeed(
    string Key,
    string Title,
    string Description,
    string ExamType,
    string Language,
    string CefrLevel,
    int SortOrder);

public sealed record ResourceSeed(
    string Key,
    string Title,
    string Description,
    string Provider,
    string Url,
    string Subject,
    string Topic,
    string ExamType,
    string Language,
    string CefrLevel,
    string ResourceType,
    string AccessType,
    bool RequiresLogin,
    string LicenseType,
    string Attribution,
    string ContentMode,
    bool IsOfficial,
    string LastVerifiedAt,
    string VerificationStatus,
    string Notes,
    int SortOrder);

public sealed record QuizSeed(
    string Prompt,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string CorrectOption,
    string Explanation);

/// <summary>Onaylanmış soru metadata'sı; yalnızca açıkça kataloglanan sorulara eklenir.</summary>
public sealed record QuestionDetailSeed(
    string TopicKey,
    string Prompt,
    string? Difficulty,
    string? OptionAExplanation,
    string? OptionBExplanation,
    string? OptionCExplanation,
    string? OptionDExplanation);

public sealed record ExerciseSeed(
    string Prompt,
    string Hint,
    string Answer,
    string Solution);

public sealed record TopicStepContentSeed(
    string TopicKey,
    string StepKey,
    string Title,
    string Content,
    int SortOrder);

public sealed record TopicSeed(
    string Key,
    string TrackKey,
    string Title,
    string Summary,
    string Objectives,
    string Prerequisites,
    string Explanation,
    string Examples,
    string Rules,
    string CommonMistakes,
    string Exercise,
    int SortOrder,
    int EstimatedMinutes,
    IReadOnlyList<QuizSeed> Questions,
    IReadOnlyList<ExerciseSeed> Exercises,
    IReadOnlyList<string> ResourceKeys,
    string ContentStatus = "ready");
