using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public sealed partial class CourseCatalogViewModel : ObservableObject
{
    private readonly EducationContentService _content;
    private int _detailGeneration;
    private int _trackSelectionGeneration;
    private bool _suppressSelectedTopicChanged;

    public CourseCatalogViewModel(EducationContentService content) => _content = content;

    [ObservableProperty] private IReadOnlyList<ContentTrackItem> tracks = [];
    [ObservableProperty] private IReadOnlyList<ContentTrackItem> visibleTracks = [];
    [ObservableProperty] private ContentTrackItem? selectedTrack;
    [ObservableProperty] private IReadOnlyList<TopicListItem> topics = [];
    [ObservableProperty] private TopicListItem? selectedTopic;
    [ObservableProperty] private TopicDetail? detail;
    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private string selectedCategory = "Tümü";
    [ObservableProperty] private string sortOption = "Varsayılan";
    [ObservableProperty] private string examTypeFilter = "Tümü";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string statusMessage = "";
    [ObservableProperty] private string? returnNavigationKey;

    public ObservableCollection<string> Categories { get; } = ["Tümü", "YKS", "Yabancı Dil", "Yazılım", "Teknoloji", "Genel"];
    public ObservableCollection<string> SortOptions { get; } = ["Varsayılan", "İsme göre", "Başladıklarım", "Tamamladıklarım"];
    public bool HasVisibleTracks => VisibleTracks.Count > 0;
    public bool HasTopics => Topics.Count > 0;
    public bool HasDetail => Detail is not null;

    partial void OnVisibleTracksChanged(IReadOnlyList<ContentTrackItem> value) => OnPropertyChanged(nameof(HasVisibleTracks));
    partial void OnTopicsChanged(IReadOnlyList<TopicListItem> value) => OnPropertyChanged(nameof(HasTopics));
    partial void OnDetailChanged(TopicDetail? value) => OnPropertyChanged(nameof(HasDetail));
    partial void OnSearchTextChanged(string value) => ApplyFilters();
    partial void OnSelectedCategoryChanged(string value) => ApplyFilters();
    partial void OnSortOptionChanged(string value) => ApplyFilters();
    partial void OnExamTypeFilterChanged(string value) => ApplyFilters();
    partial void OnSelectedTopicChanged(TopicListItem? value)
    {
        // Her seçim, önceki asenkron detay isteğini geçersiz kılar.
        _detailGeneration++;
        if (_suppressSelectedTopicChanged) return;
        if (value is null)
        {
            Detail = null;
            return;
        }
        _ = LoadDetailAsync(value.Key);
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            Tracks = await _content.GetTracksAsync();
            ApplyFilters();
            var selectedKey = SelectedTrack?.Key;
            SelectedTrack = selectedKey is null
                ? Tracks.FirstOrDefault()
                : Tracks.FirstOrDefault(track => track.Key == selectedKey) ?? Tracks.FirstOrDefault();
            if (SelectedTrack is not null)
            {
                await LoadTopicsAsync(SelectedTrack, cancellationToken);
            }
            else
            {
                Topics = [];
                SelectedTopic = null;
                Detail = null;
                StatusMessage = "Henüz eğitim içeriği bulunmuyor.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Eğitim kataloğu yüklenemedi: " + ex.Message;
            await _content.LogErrorAsync(ex, "courseCatalog.load");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilters()
    {
        IEnumerable<ContentTrackItem> query = Tracks;
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var search = SearchText.Trim();
            query = query.Where(track => track.Title.Contains(search, StringComparison.OrdinalIgnoreCase)
                || track.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }
        if (SelectedCategory != "Tümü") query = query.Where(track => GetCategory(track) == SelectedCategory);
        if (ExamTypeFilter != "Tümü")
        {
            query = ExamTypeFilter == "YKS"
                ? query.Where(track => track.ExamType is "TYT" or "AYT")
                : query.Where(track => track.ExamType == ExamTypeFilter);
        }
        VisibleTracks = SortOption switch
        {
            "İsme göre" => query.OrderBy(track => track.Title).ToList(),
            "Başladıklarım" => query.Where(track => track.StartedCount > 0 || track.LearnedCount > 0)
                .OrderByDescending(track => track.StartedCount).ThenByDescending(track => track.LearnedCount).ToList(),
            "Tamamladıklarım" => query.Where(track => track.TopicCount > 0 && track.LearnedCount == track.TopicCount).ToList(),
            _ => query.ToList()
        };
        OnPropertyChanged(nameof(HasVisibleTracks));
    }

    private static string GetCategory(ContentTrackItem track)
    {
        if (track.ExamType is "TYT" or "AYT") return "YKS";
        if (track.Language == "en" || track.ExamType == "Dil") return "Yabancı Dil";
        if (track.Key == "web-temelleri") return "Teknoloji";
        if (track.ExamType == "Yazılım" || track.Key is "csharp-baslangic" or "python-temel") return "Yazılım";
        return "Genel";
    }

    public Task OpenTrackAsync(ContentTrackItem track) => SelectTrackCoreAsync(track, notifyTrackOpened: true);

    /// <summary>Detay sayfasından ders bağlamını yükler; TrackOpened navigasyon olayını tetiklemez.</summary>
    public Task SelectTrackForDetailAsync(ContentTrackItem track) => SelectTrackCoreAsync(track, notifyTrackOpened: false);

    /// <summary>
    /// Sayfa navigasyonu olduğunda bekleyen TrackOpened navigasyonunu iptal eder.
    /// Geciken seçim tamamlandığında TrackOpened tetiklenmez; aksi halde kullanıcı
    /// katalog sayfasından (veya dashboard'a) ayrıldıktan sonra course-detail
    /// navigasyonu zorlanabilir. Seçim state'i korunur, yalnızca navigasyon
    /// olayı bastırılır.
    /// </summary>
    public void CancelPendingTrackOpened() => _trackSelectionGeneration++;

    public void SetCategoryByKey(string? key)
    {
        SelectedCategory = key switch
        {
            "yks" => "YKS",
            "language" => "Yabancı Dil",
            "software" => "Yazılım",
            "technology" => "Teknoloji",
            "general" => "Genel",
            _ => "Tümü"
        };
    }

    [RelayCommand]
    private Task SelectTrackAsync(ContentTrackItem? track) => SelectTrackCoreAsync(track, notifyTrackOpened: true);

    private async Task SelectTrackCoreAsync(ContentTrackItem? track, bool notifyTrackOpened)
    {
        if (track is null || IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        // Geciken istek tamamlanırken seçim değişmişse TrackOpened
        // navigasyon olayını tetiklemesin.
        var generation = ++_trackSelectionGeneration;
        try
        {
            SelectedTrack = track;
            await LoadTopicsAsync(track, CancellationToken.None);
            if (notifyTrackOpened && generation == _trackSelectionGeneration && ReferenceEquals(SelectedTrack, track))
            {
                TrackOpened?.Invoke(track);
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Eğitim detayı yüklenemedi: " + ex.Message;
            await _content.LogErrorAsync(ex, "courseCatalog.selectTrack");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task LoadTopicsAsync(ContentTrackItem track, CancellationToken cancellationToken)
    {
        Topics = await _content.GetTopicsAsync(track.Key);
        cancellationToken.ThrowIfCancellationRequested();
        Detail = null;

        // ListBox SelectedItem binding'i de property changed üzerinden detay
        // yüklediği için programatik seçimde bunu bastır; aksi halde aynı
        // konu iki kez yüklenir ve eski istek yeni seçimi ezabilir.
        _suppressSelectedTopicChanged = true;
        try
        {
            SelectedTopic = null;
            SelectedTopic = Topics.FirstOrDefault();
        }
        finally
        {
            _suppressSelectedTopicChanged = false;
        }

        if (SelectedTopic is { } selected)
        {
            await LoadDetailAsync(selected.Key, cancellationToken);
        }
        StatusMessage = Topics.Count == 0 ? "Bu eğitimde henüz konu bulunmuyor." : $"{Topics.Count} konu hazır.";
    }

    [RelayCommand]
    private void SelectCategory(string? category)
    {
        if (!string.IsNullOrWhiteSpace(category)) SelectedCategory = category;
    }

    [RelayCommand]
    private void SelectTopic(TopicListItem? topic)
    {
        if (topic is null) return;
        var retrySameSelection = ReferenceEquals(SelectedTopic, topic) && Detail?.Key != topic.Key;
        SelectedTopic = topic;
        if (retrySameSelection) _ = LoadDetailAsync(topic.Key);
    }

    private async Task LoadDetailAsync(string topicKey, CancellationToken cancellationToken = default)
    {
        var generation = ++_detailGeneration;
        try
        {
            var loaded = await _content.GetTopicAsync(topicKey);
            cancellationToken.ThrowIfCancellationRequested();
            if (generation != _detailGeneration || SelectedTopic?.Key != topicKey) return;
            Detail = loaded;
            if (loaded is null) ErrorMessage = "Seçili konu detayı bulunamadı.";
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            if (generation != _detailGeneration || SelectedTopic?.Key != topicKey) return;
            ErrorMessage = "Konu detayı yüklenemedi: " + ex.Message;
            await _content.LogErrorAsync(ex, "courseCatalog.selectTopic");
        }
    }

    [RelayCommand]
    private void OpenTopic(TopicListItem? topic)
    {
        if (topic is null || SelectedTrack is null) return;
        OpenLessonRequested?.Invoke(SelectedTrack.Key, topic.Key);
    }

    [RelayCommand]
    private void StartTrack()
    {
        var topic = SelectedTopic ?? Topics.FirstOrDefault();
        if (topic is not null && SelectedTrack is not null) OpenLessonRequested?.Invoke(SelectedTrack.Key, topic.Key);
    }

    [RelayCommand]
    private void Back()
    {
        if (!string.IsNullOrWhiteSpace(ReturnNavigationKey))
        {
            NavigateRequested?.Invoke(ReturnNavigationKey);
            return;
        }
        NavigateRequested?.Invoke(ExamTypeFilter switch
        {
            "YKS" => "yks",
            "TYT" => "tyt",
            "AYT" => "ayt",
            _ => "explore"
        });
    }

    [RelayCommand]
    private void OpenExams() => NavigateRequested?.Invoke("exams");

    [RelayCommand]
    private void OpenLearning() => NavigateRequested?.Invoke("learning-hub");

    [RelayCommand]
    private void OpenWrongBook() => NavigateRequested?.Invoke("wrongbook");

    [RelayCommand]
    private void OpenAnalytics() => NavigateRequested?.Invoke("analytics");

    [RelayCommand]
    private async Task RefreshAsync() => await LoadAsync();

    public void SetExamFilter(string filter)
    {
        ExamTypeFilter = filter;
        ApplyFilters();
    }

    public event Action<ContentTrackItem>? TrackOpened;
    public event Action<string, string?>? OpenLessonRequested;
    public event Action<string?>? NavigateRequested;
}
