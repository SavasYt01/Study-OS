using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyOS.App.Models;

/// <summary>
/// Yanlış defterindeki bir soru ve yan tablodaki zorluk/kaynak bilgisi.
/// Görsel yolları veritabanında köke göreli tutulur; ekranda yalnızca
/// gerçekten var olan dosyanın mutlak yolu bağlanır.
/// </summary>
public sealed partial class WrongQuestionItem : ObservableObject
{
    public long Id { get; init; }
    public long? SubjectId { get; init; }
    public long? TopicId { get; init; }
    public string SubjectName { get; init; } = "";
    public string TopicName { get; init; } = "";
    public string QuestionText { get; init; } = "";
    public string MistakeReason { get; init; } = "";
    public string SolutionNote { get; init; } = "";
    public string? ImagePath { get; init; }
    public string? SolutionImagePath { get; init; }
    public string Difficulty { get; init; } = WrongQuestionMetadata.Normal;
    public string? Source { get; init; }
    /// <summary>Faz 21 (P21-04): soru türü (ör. "Çoktan seçmeli", "Açık uçlu").</summary>
    public string QuestionType { get; init; } = WrongQuestionMetadata.TypeUnspecified;
    public string NextReviewAt { get; init; } = "";
    public int ReviewIntervalDays { get; init; } = 1;
    public bool IsMastered { get; init; }
    public string CreatedAt { get; init; } = "";
    public int ReviewCount { get; init; }
    public string? LastResult { get; init; }
    public string? QuestionImageAbsolutePath { get; init; }
    public string? SolutionImageAbsolutePath { get; init; }

    [ObservableProperty] private bool isSelectedForPrint;

    public bool HasQuestionImage => !string.IsNullOrWhiteSpace(QuestionImageAbsolutePath);
    public bool HasSolutionImage => !string.IsNullOrWhiteSpace(SolutionImageAbsolutePath);
    public string DifficultyLabel => WrongQuestionMetadata.DifficultyLabel(Difficulty);
    public string TypeLabel => string.IsNullOrWhiteSpace(QuestionType)
        ? WrongQuestionMetadata.TypeUnspecified
        : QuestionType;
    public string MasteryLabel => IsMastered ? "Ustalaşıldı" : "Açık";
    public string ReviewStatusLabel => IsMastered
        ? "Bakım tekrarı"
        : $"Sonraki tekrar: {FormatDate(NextReviewAt)}";
    public string SummaryLine =>
        $"{(string.IsNullOrWhiteSpace(SubjectName) ? "Ders yok" : SubjectName)} · " +
        $"{(string.IsNullOrWhiteSpace(TopicName) ? "Konu yok" : TopicName)} · " +
        $"{DifficultyLabel} · {TypeLabel} · {MasteryLabel}";
    public string DetailLine =>
        $"{MistakeReason} · {ReviewCount} tekrar · {ReviewStatusLabel}";

    private static string FormatDate(string value)
    {
        if (DateTime.TryParse(value, out var date))
        {
            return date.ToString("dd.MM.yyyy");
        }
        return string.IsNullOrWhiteSpace(value) ? "—" : value;
    }
}

public sealed record WrongQuestionReview(
    long Id,
    string ReviewedAt,
    string Result,
    int Quality,
    int IntervalDays,
    string NextReviewAt,
    string? Notes)
{
    public string ResultLabel => WrongQuestionMetadata.ResultLabel(Result);
    public string Summary =>
        $"{WrongQuestionMetadata.ResultLabel(Result)} · {IntervalDays} gün · " +
        $"{WrongQuestionMetadata.FormatTimestamp(ReviewedAt)}";
    public string Detail => string.IsNullOrWhiteSpace(Notes)
        ? $"Kalite {Quality} · sonraki {WrongQuestionMetadata.FormatTimestamp(NextReviewAt)}"
        : $"{Notes} · sonraki {WrongQuestionMetadata.FormatTimestamp(NextReviewAt)}";
}

public sealed record WrongQuestionTopicGroup(
    long? TopicId,
    string TopicName,
    string SubjectName,
    int Count,
    string? ContentTopicKey = null)
{
    public string Display => $"{TopicName} ({Count})";
    public string Detail => string.IsNullOrWhiteSpace(SubjectName)
        ? $"{Count} soru"
        : $"{SubjectName} · {Count} soru";
}

public sealed record WrongQuestionLookupOption(long? Value, string Display)
{
    /// <summary>ComboBox seçim kutusu ham record metni yerine okunur etiket gösterir.</summary>
    public override string ToString() => Display;
}

/// <summary>Hata türü dağılımı: açık yanlışların nedenine göre adet.</summary>
public sealed record WrongReasonSummaryRow(string Reason, int Count)
{
    public string Display => $"{Reason} ({Count})";
}

/// <summary>Faz 21 (P21-04): açık yanlışların soru türüne göre adeti.</summary>
public sealed record WrongQuestionTypeGroup(string Type, int Count)
{
    public string Display => $"{Type} ({Count})";
}

public sealed record WrongQuestionFilter(
    string SearchText = "",
    long? SubjectId = null,
    long? TopicId = null,
    string MistakeReason = "",
    string Difficulty = "",
    string Mastery = "",
    string QuestionType = "",
    string? ContentTopicKey = null);

public sealed record WrongQuestionDraft(
    string? QuestionText,
    long? SubjectId,
    long? TopicId,
    string? MistakeReason,
    string? SolutionNote,
    string Difficulty,
    string? Source,
    string NextReviewAt,
    int ReviewIntervalDays,
    bool IsMastered,
    string? QuestionType = null);

public static class WrongQuestionMetadata
{
    public const string Easy = "easy";
    public const string Normal = "normal";
    public const string Hard = "hard";

    public const string Success = "success";
    public const string Partial = "partial";
    public const string Fail = "fail";

    // Faz 21 (P21-04): soru türleri. Değerler doğrudan Türkçe etikettir
    // (mistake_reason ile aynı desen); analiz gruplaması bu değeri kullanır.
    public const string TypeMultipleChoice = "Çoktan seçmeli";
    public const string TypeOpenEnded = "Açık uçlu";
    public const string TypeUnspecified = "Belirtilmedi";

    public static string DifficultyLabel(string? difficulty) => difficulty switch
    {
        Easy => "Kolay",
        Normal => "Orta",
        Hard => "Zor",
        _ => "Belirtilmedi"
    };

    public static string DifficultyValue(string? label) => label switch
    {
        "Kolay" => Easy,
        "Orta" => Normal,
        "Zor" => Hard,
        _ => throw new ArgumentException("Zorluk Kolay, Orta veya Zor olmalı; bilinmeyen değer varsayılamaz.", nameof(label))
    };

    public static string ResultLabel(string? result) => result switch
    {
        Success => "Başarılı",
        Partial => "Kısmi",
        Fail => "Başarısız",
        _ => "—"
    };

    public static string FormatTimestamp(string? value)
    {
        if (DateTime.TryParse(value, out var date))
        {
            return date.ToString("dd.MM.yyyy HH:mm");
        }
        return string.IsNullOrWhiteSpace(value) ? "—" : value;
    }

    public static readonly string[] DifficultyOptions = ["Kolay", "Orta", "Zor"];
    public static readonly string[] QuestionTypeOptions =
        [TypeMultipleChoice, TypeOpenEnded, TypeUnspecified];
    public static readonly string[] ResultOptions = ["Başarılı", "Kısmi", "Başarısız"];
    public static readonly string[] MasteryOptions = ["Tümü", "Açık", "Ustalaşıldı", "Bugün tekrar"];
}
