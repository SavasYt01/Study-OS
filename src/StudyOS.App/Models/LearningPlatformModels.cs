namespace StudyOS.App.Models;

public sealed record CourseCategoryItem(string Key, string Title, string Description, string Glyph, int CourseCount);

public sealed record HomeContinueItem(
    string TrackKey,
    string TrackTitle,
    string TopicKey,
    string TopicTitle,
    string Description,
    string ProgressLabel,
    double ProgressPercent,
    string LastStudiedLabel);

public sealed record SearchResultItem(
    string Category,
    string Title,
    string Subtitle,
    string NavigationKey,
    string? TrackKey = null,
    string? TopicKey = null,
    long? ItemId = null);
