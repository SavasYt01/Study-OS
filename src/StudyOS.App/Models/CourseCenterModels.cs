namespace StudyOS.App.Models;

/// <summary>Konuya bağlanabilecek kütüphane PDF'i.</summary>
public sealed record LibraryPdfCandidate(long Id, string Title);

/// <summary>Konunun Planner'daki görevi (study_tasks satırı).</summary>
public sealed record CourseTaskRow(
    long Id,
    string Title,
    string Status,
    string? PlannedStart,
    int PlannedMinutes)
{
    public bool IsDone => Status == "done";

    public string StatusLabel => Status switch
    {
        "done" => "Tamamlandı",
        "postponed" => "Ertelendi",
        _ => "Planlandı"
    };

    public string PlannedLabel => DateTime.TryParse(PlannedStart, out var date)
        ? date.ToString("dd.MM.yyyy HH:mm")
        : "Tarih yok";

    public string MinutesLabel => PlannedMinutes > 0 ? $"{PlannedMinutes} dk" : "Süre atanmadı";
}

/// <summary>Konunun Soru Merkezi verisinden gelen gerçek istatistik; tahmin içermez.</summary>
public sealed record TopicQuestionStats(
    int QuestionCount,
    int AttemptCount,
    int CorrectCount,
    int OpenErrorCount)
{
    public int WrongCount => AttemptCount - CorrectCount < 0 ? 0 : AttemptCount - CorrectCount;

    public string AccuracyLabel => AttemptCount == 0
        ? "Deneme yok"
        : $"%{(int)Math.Round(100.0 * CorrectCount / AttemptCount)} doğruluk";

    public string Summary =>
        $"{QuestionCount} soru · {AttemptCount} deneme kaydı · {OpenErrorCount} açık yanlış";
}

/// <summary>Ders Merkezi'nde bir ders (subject) kartının özet verisi.</summary>
public sealed record CourseOverview(
    long Id,
    string Name,
    string Category,
    int TotalTopics,
    int LearnedTopics,
    int InProgressTopics,
    int ReviewPendingCount,
    double AverageMastery,
    string? LastStudiedAt,
    string? NextTaskTitle,
    string? NextTaskDate)
{
    public string ProgressLabel => TotalTopics == 0
        ? "Konu yok"
        : $"{LearnedTopics}/{TotalTopics} konu öğrenildi";

    public int ProgressPercent => TotalTopics == 0
        ? 0
        : (int)Math.Round(100.0 * LearnedTopics / TotalTopics);

    public string MasteryLabel => $"%{AverageMastery:0}";

    public string LastStudiedLabel => DateTime.TryParse(LastStudiedAt, out var date)
        ? $"Son çalışma: {date:dd.MM.yyyy HH:mm}"
        : "Henüz çalışılmadı";

    public string ReviewLabel => ReviewPendingCount == 0
        ? "Bekleyen tekrar yok"
        : $"{ReviewPendingCount} bekleyen tekrar";

    public string NextTaskLabel => NextTaskTitle is null
        ? "Sıradaki görev yok"
        : $"Sıradaki görev: {NextTaskTitle}";
}

/// <summary>Bir ünite (üst düzey, alt konusu olan konu) veya düz konu satırı.</summary>
public sealed record CourseTopicRow(
    long Id,
    long? ParentTopicId,
    string Name,
    string Status,
    double MasteryPercent)
{
    /// <summary>Faz 3: öğrenme yolundaki sıra numarası; VM yüklerken atanır.</summary>
    public string PathNumber { get; init; } = string.Empty;

    public bool IsUnit => ParentTopicId is null;

    public string StatusLabel => Status switch
    {
        "in_progress" => "Çalışılıyor",
        "needs_review" => "Tekrar gerekiyor",
        "learned" => "Öğrenildi",
        _ => "Başlanmadı"
    };

    public string MasteryLabel => $"%{MasteryPercent:0}";
}

/// <summary>Konuya bağlı video/playlist/PDF/bağlantı kaydı.</summary>
public sealed record CourseResourceRow(
    long Id,
    string Kind,
    string Title,
    string Url,
    bool IsCompleted,
    string? CompletedAt,
    bool IsLibraryItem,
    bool FileMissing)
{
    public string KindLabel => Kind switch
    {
        "video" => "Video",
        "playlist" => "Oynatma listesi",
        "pdf" => "PDF",
        "note" => "Not dosyası",
        _ => "Bağlantı"
    };

    public string StatusLabel => IsCompleted ? "Tamamlandı" : "Devam ediyor";

    public string OpenButtonLabel => IsLibraryItem
        ? "Kütüphanede aç"
        : Kind is "video" or "playlist" ? "YouTube'da aç" : "Tarayıcıda aç";
}

/// <summary>Zaman damgalı video notu.</summary>
public sealed record CourseVideoNote(
    long Id,
    long ResourceRowId,
    int? TimestampSeconds,
    string Note,
    string CreatedAt)
{
    public string TimestampLabel => TimestampSeconds is { } seconds
        ? TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss")
        : "—";

    public string Display => TimestampSeconds is null
        ? Note
        : $"[{TimestampLabel}] {Note}";
}

/// <summary>Ders detay ekranının tamamı.</summary>
public sealed record CourseDetail(
    long Id,
    string Name,
    string Category,
    IReadOnlyList<CourseTopicRow> Topics,
    IReadOnlyList<CourseResourceRow> Resources,
    IReadOnlyList<CourseVideoNote> Notes,
    int TotalTopics,
    int LearnedTopics)
{
    public int ProgressPercent => TotalTopics == 0
        ? 0
        : (int)Math.Round(100.0 * LearnedTopics / TotalTopics);

    public string ProgressLabel => $"{LearnedTopics}/{TotalTopics} konu öğrenildi · %{ProgressPercent}";
}

/// <summary>Video bağlantısı eklerken ayrıştırma sonucu kullanıcıya gösterilir.</summary>
public sealed record VideoParseResult(
    bool Success,
    string Message,
    string? VideoId,
    string? PlaylistId,
    string Kind,
    string NormalizedUrl,
    string Title)
{
    public static VideoParseResult Fail(string message) => new(false, message, null, null, "video", "", "");
}
