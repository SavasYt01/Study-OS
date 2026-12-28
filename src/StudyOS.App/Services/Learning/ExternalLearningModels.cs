namespace StudyOS.App.Services.Learning;

/// <summary>Harici eğitim sağlayıcısında (örn. Sorbil) kullanıcının kaydettiği kurs metadata'sı. Ders içeriği saklanmaz.</summary>
public sealed record ExternalCourseItem(
    long Id,
    string ProviderId,
    string CourseKey,
    string Title,
    string Category = "",
    string? Level = null,
    string Url = "",
    string Status = "active",
    string? LastStudiedAt = null,
    int TotalMinutes = 0);

/// <summary>Kullanıcı tarafından bildirilen veya izinli kaynaktan gelen harici öğrenme olayı.</summary>
public sealed record ExternalLearningEventItem(
    long Id,
    string ProviderId,
    long CourseId,
    string? ExternalEventId,
    string ActivityType,
    string ActivityDateUtc,
    int DurationMinutes,
    string CompletionStatus,
    string? TopicMappingKey,
    string? UserNote,
    string DataOrigin,
    string CourseTitle = "")
{
    public string ActivityTypeLabel => ExternalLearningDefaults.GetActivityTypeLabel(ActivityType);
}

/// <summary>Harici kurs ile Study OS müfredatı arasındaki kullanıcı onaylı eşleştirme.</summary>
public sealed record ExternalCourseMappingItem(
    long Id,
    long ExternalCourseId,
    string InternalTrackKey,
    string InternalTopicKey,
    string SkillKey,
    string MappingType,
    bool IsConfirmedByUser)
{
    public string MappingTypeLabel => ExternalLearningDefaults.GetMappingTypeLabel(MappingType);
}

/// <summary>Harici öğrenme özeti; yerel ustalık/mastery değerlerini içermez.</summary>
public sealed record ExternalProgressSummary(
    int TotalEvents,
    int TotalMinutes,
    string? LastActivityAt,
    int ActiveCourses);

public sealed record ExternalCourseDraft(
    string ProviderId,
    string CourseKey,
    string Title,
    string Category = "",
    string? Level = null,
    string? Url = null);

public sealed record ExternalLearningEventDraft(
    long CourseId,
    string ActivityType,
    string ActivityDateUtc,
    int DurationMinutes = 0,
    string CompletionStatus = "in_progress",
    string? ExternalEventId = null,
    string? TopicMappingKey = null,
    string? UserNote = null,
    string DataOrigin = "manual");

public sealed record ExternalCourseMappingDraft(
    long ExternalCourseId,
    string InternalTrackKey = "",
    string InternalTopicKey = "",
    string SkillKey = "",
    string MappingType = "supplementary",
    bool IsConfirmedByUser = false);

/// <summary>Harici öğrenme alanlarında izin verilen değerler ve validasyon yardımcıları.</summary>
public static class ExternalLearningDefaults
{
    public static readonly IReadOnlyList<string> ActivityTypes =
        ["course_started", "lesson_started", "lesson_completed", "course_completed", "practice_completed", "certificate_received"];

    public static readonly IReadOnlyList<string> MappingTypes =
        ["primary", "supplementary", "reference"];

    public static readonly IReadOnlyList<string> DataOrigins =
        ["manual", "official_api", "official_export"];

    public static string GetActivityTypeLabel(string? value) => value switch
    {
        "course_started" => "Kurs başladı",
        "lesson_started" => "Ders başladı",
        "lesson_completed" => "Ders tamamlandı",
        "course_completed" => "Kurs tamamlandı",
        "practice_completed" => "Alıştırma tamamlandı",
        "certificate_received" => "Sertifika alındı",
        _ => value ?? string.Empty
    };

    public static string GetMappingTypeLabel(string? value) => value switch
    {
        "primary" => "Birincil eşleştirme",
        "supplementary" => "Destekleyici eşleştirme",
        "reference" => "Başvuru eşleştirme",
        _ => value ?? string.Empty
    };

    public static bool IsActivityType(string? value) =>
        !string.IsNullOrWhiteSpace(value) && ActivityTypes.Contains(value, StringComparer.Ordinal);

    public static bool IsMappingType(string? value) =>
        !string.IsNullOrWhiteSpace(value) && MappingTypes.Contains(value, StringComparer.Ordinal);

    public static bool IsDataOrigin(string? value) =>
        !string.IsNullOrWhiteSpace(value) && DataOrigins.Contains(value, StringComparer.Ordinal);

    /// <summary>Yalnızca http/https resmî bağlantıları kabul eder; dosya/özel şema kabul edilmez.</summary>
    public static bool IsValidUrl(string? url) =>
        !string.IsNullOrWhiteSpace(url) &&
        Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
        (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
