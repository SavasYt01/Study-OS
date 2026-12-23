using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

public sealed partial class LearningHomeViewModel : ObservableObject
{
    private readonly EducationContentService _content;
    private readonly RecommendationService _recommendations;
    private readonly LearningActivityService _activities;
    private readonly EntityRepository _entities;

    public LearningHomeViewModel(
        EducationContentService content,
        RecommendationService recommendations,
        LearningActivityService activities,
        EntityRepository entities)
    {
        _content = content;
        _recommendations = recommendations;
        _activities = activities;
        _entities = entities;
    }

    [ObservableProperty] private string greetingLabel = "Tekrar hoş geldin.";
    [ObservableProperty] private string dateLabel = DateTime.Now.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));
    [ObservableProperty] private HomeContinueItem? continueItem;
    [ObservableProperty] private LearningRecommendation? suggestion;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;

    public ObservableCollection<CourseCategoryItem> Categories { get; } = [];
    public ObservableCollection<ContentTrackItem> MyCourses { get; } = [];

    public bool HasContinueItem => ContinueItem is not null;
    public bool HasSuggestion => Suggestion is not null;
    public bool HasMyCourses => MyCourses.Count > 0;

    partial void OnContinueItemChanged(HomeContinueItem? value) => OnPropertyChanged(nameof(HasContinueItem));
    partial void OnSuggestionChanged(LearningRecommendation? value) => OnPropertyChanged(nameof(HasSuggestion));

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy) return;
        DateLabel = DateTime.Now.ToString("dddd, dd MMMM yyyy", new System.Globalization.CultureInfo("tr-TR"));
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var tracks = await _content.GetTracksAsync();
            Categories.Clear();
            foreach (var category in BuildCategories(tracks)) Categories.Add(category);

            MyCourses.Clear();
            var started = await GetStartedTrackKeysAsync();
            foreach (var track in tracks.Where(track => started.Contains(track.Key) || track.LearnedCount > 0)) MyCourses.Add(track);
            OnPropertyChanged(nameof(HasMyCourses));

            Suggestion = await _recommendations.GetRecommendationAsync(cancellationToken);
            ContinueItem = await GetContinueItemAsync(tracks, cancellationToken);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ana sayfa yüklenemedi: " + ex.Message;
            await _content.LogErrorAsync(ex, "learningHome.load");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task<HashSet<string>> GetStartedTrackKeysAsync()
    {
        var rows = await _entities.QueryAsync(
            """
            SELECT DISTINCT c.track_key
            FROM topic_progress p
            JOIN content_topics c ON c.stable_key = p.topic_key;
            """);
        return rows.Select(row => row.Text("track_key") ?? "").Where(key => key.Length > 0).ToHashSet(StringComparer.Ordinal);
    }

    private async Task<HomeContinueItem?> GetContinueItemAsync(
        IReadOnlyList<ContentTrackItem> tracks,
        CancellationToken cancellationToken)
    {
        var activities = await _activities.GetRecentAsync(30, cancellationToken: cancellationToken);
        foreach (var activity in activities)
        {
            if (string.IsNullOrWhiteSpace(activity.TopicKey)) continue;
            var detail = await _content.GetTopicAsync(activity.TopicKey);
            if (detail is null) continue;
            var track = tracks.FirstOrDefault(item => item.Key == detail.TrackKey);
            if (track is null) continue;
            return CreateContinueItem(track, detail, activity.OccurredAt);
        }

        var progressRows = await _entities.QueryAsync(
            """
            SELECT c.stable_key, c.track_key, c.title, c.summary, p.updated_at
            FROM topic_progress p
            JOIN content_topics c ON c.stable_key = p.topic_key
            ORDER BY p.updated_at DESC LIMIT 1;
            """);
        if (progressRows.Count == 0) return null;
        var row = progressRows[0];
        var progressTrack = tracks.FirstOrDefault(track => track.Key == row.Text("track_key"));
        if (progressTrack is null) return null;
        var progressDetail = await _content.GetTopicAsync(row.Text("stable_key") ?? "");
        return progressDetail is null ? null : CreateContinueItem(progressTrack, progressDetail, row.Text("updated_at"));
    }

    private static HomeContinueItem CreateContinueItem(ContentTrackItem track, TopicDetail detail, string? occurredAt)
    {
        var percent = track.TopicCount == 0 ? 0 : Math.Round(100d * track.LearnedCount / track.TopicCount);
        var last = DateTime.TryParse(occurredAt, out var date)
            ? $"Son çalışma: {date:dd.MM.yyyy HH:mm}"
            : "Kaldığın yerden devam et";
        return new HomeContinueItem(
            track.Key, track.Title, detail.Key, detail.Title, detail.Summary,
            $"{track.LearnedCount}/{track.TopicCount} konu öğrenildi", percent, last);
    }

    private static IReadOnlyList<CourseCategoryItem> BuildCategories(IReadOnlyList<ContentTrackItem> tracks)
    {
        var definitions = new[]
        {
            new CourseCategoryItem("yks", "YKS", "TYT ve AYT hazırlık rotaları", "\uE9D5", 0),
            new CourseCategoryItem("language", "Yabancı Dil", "İngilizce öğrenme yolları", "\uE774", 0),
            new CourseCategoryItem("software", "Yazılım", "C# ve Python temelleri", "\uE943", 0),
            new CourseCategoryItem("technology", "Teknoloji", "Web ve teknoloji eğitimleri", "\uE7C3", 0),
            new CourseCategoryItem("general", "Genel", "Diğer öğrenme rotaları", "\uE8F1", 0)
        };
        return definitions.Select(definition => definition with
        {
            CourseCount = tracks.Count(track => GetCategoryKey(track) == definition.Key)
        }).Where(category => category.CourseCount > 0).ToList();
    }

    private static string GetCategoryKey(ContentTrackItem track)
    {
        if (track.ExamType is "TYT" or "AYT") return "yks";
        if (track.Language == "en" || track.ExamType == "Dil") return "language";
        if (track.Key == "web-temelleri") return "technology";
        if (track.ExamType == "Yazılım" || track.Key is "csharp-baslangic" or "python-temel") return "software";
        return "general";
    }

    [RelayCommand]
    private async Task RefreshAsync() => await LoadAsync();

    [RelayCommand]
    private void Continue()
    {
        if (ContinueItem is { } item) OpenLessonRequested?.Invoke(item.TrackKey, item.TopicKey);
    }

    [RelayCommand]
    private void Explore() => NavigateRequested?.Invoke("explore");

    [RelayCommand]
    private void OpenCourse(ContentTrackItem? track)
    {
        if (track is not null) CourseRequested?.Invoke(track);
    }

    [RelayCommand]
    private void OpenCategory(CourseCategoryItem? category)
    {
        if (category is not null) CategoryRequested?.Invoke(category.Key);
    }

    [RelayCommand]
    private void OpenBilly(string? prompt) => BillyRequested?.Invoke(Suggestion?.TopicKey, prompt);

    public event Action<string?>? NavigateRequested;
    public event Action<string, string?>? OpenLessonRequested;
    public event Action<ContentTrackItem>? CourseRequested;
    public event Action<string>? CategoryRequested;
    public event Action<string?, string?>? BillyRequested;
}
