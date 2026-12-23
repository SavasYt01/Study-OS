using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Ders Merkezi ekranı: ders listesi, ders detayı (ünite/konu ağacı, video ve
/// kaynak yönetimi, video notları). Tüm veri işlemleri CourseCenterService
/// üzerinden yapılır; ViewModel içinde SQL yoktur.
/// </summary>
public sealed partial class CourseCenterViewModel : ObservableObject
{
    private readonly CourseCenterService _service;
    private readonly EntityRepository _entities;
    private readonly YouTubeService _youTube = new();
    private readonly WikimediaService _wikimedia = new();

    public CourseCenterViewModel(CourseCenterService service, EntityRepository entities)
    {
        _service = service;
        _entities = entities;
    }

    public ObservableCollection<CourseOverview> Courses { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DetailHeader))]
    [NotifyPropertyChangedFor(nameof(DetailProgressLabel))]
    [NotifyCanExecuteChangedFor(nameof(AddUnitCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddTopicCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddVideoCommand))]
    private CourseOverview? selectedCourse;

    [ObservableProperty]
    private CourseDetail? detail;

    [ObservableProperty]
    private CourseTopicRow? selectedTopic;

    [ObservableProperty]
    private string newUnitName = "";

    [ObservableProperty]
    private string newTopicName = "";

    [ObservableProperty]
    private string newVideoUrl = "";

    [ObservableProperty]
    private string newVideoTitle = "";

    [ObservableProperty]
    private string newNoteText = "";

    [ObservableProperty]
    private string newNoteTimestamp = "";

    [ObservableProperty]
    private string newTaskTitle = "";

    [ObservableProperty]
    private string newTaskMinutes = "";

    [ObservableProperty]
    private LibraryPdfCandidate? selectedPdf;

    [ObservableProperty]
    private TopicQuestionStats? topicStats;

    public ObservableCollection<LibraryPdfCandidate> LibraryPdfs { get; } = [];

    public ObservableCollection<CourseTaskRow> TopicTasks { get; } = [];

    [ObservableProperty]
    private string statusMessage = "";

    [ObservableProperty]
    private string errorMessage = "";

    [ObservableProperty]
    private bool isBusy;

    /// <summary>Hata yerine "boş" durumu bildirmek için ters mantık sinyali.</summary>
    public bool IsIdle => !IsBusy;

    public string DetailHeader => Detail is null ? "Bir ders seç" : Detail.Name;

    public string DetailProgressLabel => Detail?.ProgressLabel ?? "Ders seçildiğinde ilerleme burada görünür.";

    public bool HasDetail => Detail is not null;

    partial void OnDetailChanged(CourseDetail? value)
    {
        OnPropertyChanged(nameof(HasDetail));
        OnPropertyChanged(nameof(SelectedVideoResource));
        AddUnitCommand.NotifyCanExecuteChanged();
        AddTopicCommand.NotifyCanExecuteChanged();
        AddVideoCommand.NotifyCanExecuteChanged();
        AddNoteCommand.NotifyCanExecuteChanged();
        SelectedTopic = null;
    }

    partial void OnSelectedTopicChanged(CourseTopicRow? value)
    {
        AddTopicCommand.NotifyCanExecuteChanged();
        AddVideoCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(TopicStatusHint));
        OnPropertyChanged(nameof(HasSelectedTopic));
        _ = ReloadTopicPanelAsync();
    }

    public string TopicStatusHint => SelectedTopic is null
        ? "Konu seçerek durum değiştir, video veya bağlantı ekle."
        : $"Seçili konu: {SelectedTopic.Name} ({SelectedTopic.StatusLabel})";

    partial void OnSelectedCourseChanged(CourseOverview? value) =>
        _ = ReloadDetailAsync();

    // ------------------------------------------------------------------ load

    [RelayCommand]
    private Task SelectCourseAsync(CourseOverview? course)
    {
        SelectedCourse = course;
        return Task.CompletedTask;
    }

    [RelayCommand]
    private Task SelectTopicAsync(CourseTopicRow? topic)
    {
        SelectedTopic = topic;
        return Task.CompletedTask;
    }

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = "";
        try
        {
            var courses = await _service.GetCourseOverviewsAsync();
            Courses.Clear();
            foreach (var course in courses)
            {
                Courses.Add(course);
            }

            if (SelectedCourse is null && Courses.Count > 0)
            {
                SelectedCourse = Courses[0];
            }
            else if (SelectedCourse is not null &&
                     Courses.All(c => c.Id != SelectedCourse.Id))
            {
                SelectedCourse = Courses.Count > 0 ? Courses[0] : null;
                Detail = null;
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ders listesi yüklenemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task ReloadDetailAsync()
    {
        ErrorMessage = "";
        var courseId = SelectedCourse?.Id;
        if (courseId is null)
        {
            Detail = null;
            return;
        }

        try
        {
            var detail = await _service.GetCourseDetailAsync(courseId.Value);
            // Kullanıcı bu arada başka bir ders seçtiyse eski sonucu uygulamayın.
            if (SelectedCourse?.Id != courseId.Value) return;
            Detail = detail;
            await LoadLibraryPdfsCoreAsync(quiet: true);
        }
        catch (Exception ex)
        {
            if (SelectedCourse?.Id != courseId.Value) return;
            Detail = null;
            ErrorMessage = "Ders detayı yüklenemedi: " + ex.Message;
        }
    }

    // ----------------------------------------------------------- topic CRUD

    private bool CanModifyCourse => Detail is not null;

    [RelayCommand(CanExecute = nameof(CanModifyCourse))]
    private async Task AddUnitAsync()
    {
        ClearMessages();
        if (string.IsNullOrWhiteSpace(NewUnitName))
        {
            ErrorMessage = "Ünite adı yaz.";
            return;
        }

        try
        {
            await _service.AddUnitAsync(Detail!.Id, NewUnitName);
            NewUnitName = "";
            StatusMessage = "Ünite eklendi.";
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Ünite eklenemedi: " + ex.Message;
        }
    }

    private bool CanAddTopic => Detail is not null && SelectedTopic is { IsUnit: true };

    [RelayCommand(CanExecute = nameof(CanAddTopic))]
    private async Task AddTopicAsync()
    {
        ClearMessages();
        if (string.IsNullOrWhiteSpace(NewTopicName))
        {
            ErrorMessage = "Konu adı yaz.";
            return;
        }

        try
        {
            var parentTopic = SelectedTopic!;
            await _service.AddTopicAsync(Detail!.Id, NewTopicName, parentTopic.Id);
            NewTopicName = "";
            StatusMessage = $"'{parentTopic.Name}' ünitesine konu eklendi.";
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Konu eklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task SetTopicStatusAsync(string? status)
    {
        ClearMessages();
        if (SelectedTopic is not { } topic || string.IsNullOrWhiteSpace(status)) return;

        try
        {
            await _service.SetTopicStatusAsync(topic.Id, status);
            StatusMessage = $"Konu durumu güncellendi: {topic.Name}";
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Durum güncellenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeleteTopicAsync()
    {
        ClearMessages();
        if (SelectedTopic is null) return;

        try
        {
            var error = await _service.TryDeleteTopicAsync(SelectedTopic.Id);
            if (error is not null)
            {
                ErrorMessage = error;
                return;
            }

            StatusMessage = "Konu silindi.";
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Konu silinemedi: " + ex.Message;
        }
    }

    // ------------------------------------------------------------- resources

    [RelayCommand(CanExecute = nameof(CanModifyCourse))]
    private async Task AddVideoAsync()
    {
        ClearMessages();
        if (SelectedTopic is null)
        {
            ErrorMessage = "Önce bir konu seç.";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewVideoUrl))
        {
            ErrorMessage = "YouTube bağlantısı yaz.";
            return;
        }

        try
        {
            var result = await _service.AddYouTubeAsync(
                SelectedTopic.Id, NewVideoUrl, string.IsNullOrWhiteSpace(NewVideoTitle) ? null : NewVideoTitle);
            if (!result.Success)
            {
                ErrorMessage = result.Message;
                return;
            }

            NewVideoUrl = "";
            NewVideoTitle = "";
            StatusMessage = result.Message;
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Video eklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task OpenResourceAsync(CourseResourceRow? resource)
    {
        ClearMessages();
        if (resource is null) return;

        if (resource.IsLibraryItem)
        {
            // PDF dosyasının yolu kütüphane kaydında tutulur; buraya kopyalanmaz.
            ErrorMessage = "PDF'yi 'Kütüphanem' ekranından aç; bu kayıt konu bağlantısıdır.";
            return;
        }

        if (!EducationLinkOpener.Open(resource.Url))
        {
            ErrorMessage = "Bağlantı tarayıcıda açılamadı.";
            return;
        }

        await Task.CompletedTask;
    }

    [RelayCommand]
    private async Task ToggleResourceCompletedAsync(CourseResourceRow? resource)
    {
        ClearMessages();
        if (resource is null) return;

        try
        {
            await _service.SetResourceCompletedAsync(resource.Id, !resource.IsCompleted);
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Durum güncellenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task RemoveResourceAsync(CourseResourceRow? resource)
    {
        ClearMessages();
        if (resource is null) return;

        try
        {
            await _service.RemoveResourceAsync(resource.Id);
            StatusMessage = "Kaynak kaldırıldı.";
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kaynak kaldırılamadı: " + ex.Message;
        }
    }

    [RelayCommand(CanExecute = nameof(CanModifyCourse))]
    private async Task AddNoteAsync()
    {
        ClearMessages();
        if (SelectedVideoResource is null)
        {
            ErrorMessage = "Önce bir video seç.";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewNoteText))
        {
            ErrorMessage = "Not metni yaz.";
            return;
        }

        try
        {
            int? timestamp = null;
            var stamp = NewNoteTimestamp.Trim();
            if (stamp.Length > 0)
            {
                if (TimeSpan.TryParseExact(stamp, [@"hh\:mm\:ss", @"mm\:ss"], null, out var span))
                {
                    timestamp = (int)span.TotalSeconds;
                }
                else
                {
                    ErrorMessage = "Zaman damgası biçimi ss:dd:sn veya dd:sn olmalı (örn. 03:25).";
                    return;
                }
            }

            await _service.AddVideoNoteAsync(SelectedVideoResource.Id, NewNoteText, timestamp);
            NewNoteText = "";
            NewNoteTimestamp = "";
            StatusMessage = "Not eklendi.";
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Not eklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task RemoveNoteAsync(CourseVideoNote? note)
    {
        ClearMessages();
        if (note is null) return;

        try
        {
            await _service.RemoveVideoNoteAsync(note.Id);
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Not silinemedi: " + ex.Message;
        }
    }

    /// <summary>Video notu eklemek için seçilen video kaynağı; ilk video varsayılan.</summary>
    public CourseResourceRow? SelectedVideoResource =>
        Detail?.Resources.FirstOrDefault(r => r.Kind is "video" or "playlist");

    public bool HasSelectedTopic => SelectedTopic is not null;

    public bool HasTopicTasks => TopicTasks.Count > 0;

    // -------------------------------------------- konu paneli: PDF, görev, test

    private async Task ReloadTopicPanelAsync()
    {
        TopicTasks.Clear();
        TopicStats = null;
        OnPropertyChanged(nameof(HasTopicTasks));
        var topicId = SelectedTopic?.Id;
        var detailId = Detail?.Id;
        if (topicId is null || detailId is null) return;

        try
        {
            var tasks = await _service.GetTopicTasksAsync(topicId.Value);
            // await sırasında seçim değiştiyse eski konuya ait veriyi uygulamayın.
            if (SelectedTopic?.Id != topicId.Value || Detail?.Id != detailId.Value) return;
            foreach (var task in tasks)
            {
                TopicTasks.Add(task);
            }

            OnPropertyChanged(nameof(HasTopicTasks));
            var stats = await _service.GetTopicQuestionStatsAsync(detailId.Value, topicId.Value);
            if (SelectedTopic?.Id != topicId.Value || Detail?.Id != detailId.Value) return;
            TopicStats = stats;
        }
        catch (Exception ex)
        {
            if (SelectedTopic?.Id != topicId.Value || Detail?.Id != detailId.Value) return;
            ErrorMessage = "Konu paneli yüklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private Task LoadLibraryPdfsAsync() => LoadLibraryPdfsCoreAsync(quiet: false);

    private async Task LoadLibraryPdfsCoreAsync(bool quiet)
    {
        ClearMessages();
        try
        {
            var pdfs = await _service.GetLibraryPdfCandidatesAsync();
            LibraryPdfs.Clear();
            foreach (var pdf in pdfs)
            {
                LibraryPdfs.Add(pdf);
            }

            if (LibraryPdfs.Count == 0 && !quiet)
            {
                StatusMessage = "Kütüphanede PDF yok. Önce 'Kütüphanem' ekranından PDF ekle.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kütüphane listesi yüklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task AttachPdfAsync()
    {
        ClearMessages();
        if (SelectedTopic is null)
        {
            ErrorMessage = "Önce bir konu seç.";
            return;
        }

        if (SelectedPdf is null)
        {
            ErrorMessage = "Listeden bir PDF seç.";
            return;
        }

        try
        {
            await _service.AttachLibraryPdfAsync(SelectedTopic.Id, SelectedPdf.Id, SelectedPdf.Title);
            StatusMessage = $"'{SelectedPdf.Title}' konuya bağlandı. Açma 'Kütüphanem' ekranından yapılır.";
            await ReloadDetailAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "PDF bağlanamadı: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task AddTaskAsync()
    {
        ClearMessages();
        if (SelectedTopic is null || Detail is null)
        {
            ErrorMessage = "Önce bir konu seç.";
            return;
        }

        if (string.IsNullOrWhiteSpace(NewTaskTitle))
        {
            ErrorMessage = "Görev başlığı yaz.";
            return;
        }

        var minutes = 0;
        var minutesText = NewTaskMinutes.Trim();
        if (minutesText.Length > 0 &&
            (!int.TryParse(minutesText, out minutes) || minutes is < 0 or > 480))
        {
            ErrorMessage = "Tahmini süre 0-480 dakika arasında bir sayı olmalı.";
            return;
        }

        try
        {
            await _service.AddTopicTaskAsync(Detail.Id, SelectedTopic.Id, NewTaskTitle, minutes);
            NewTaskTitle = "";
            NewTaskMinutes = "";
            StatusMessage = "Görev Planner'a eklendi.";
            await ReloadTopicPanelAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Görev eklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private async Task CompleteTaskAsync(CourseTaskRow? task)
    {
        ClearMessages();
        if (task is null) return;

        try
        {
            await _service.CompleteTopicTaskAsync(task.Id);
            StatusMessage = "Görev tamamlandı olarak işaretlendi.";
            await ReloadTopicPanelAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Görev tamamlanamadı: " + ex.Message;
        }
    }

    private void ClearMessages()
    {
        StatusMessage = "";
        ErrorMessage = "";
    }

    // ---- Faz 2: içerik keşfi (YouTube API + Wikimedia; anahtar yoksa elle URL yolu korunur) ----

    [ObservableProperty] private string discoverQuery = "";
    [ObservableProperty] private IReadOnlyList<YouTubeVideo> discoverVideos = [];
    [ObservableProperty] private string discoverMessage = "";
    [ObservableProperty] private IReadOnlyList<WikimediaResult> wikiResults = [];
    private CancellationTokenSource? _discoverCts;

    public bool HasDiscoverVideos => DiscoverVideos.Count > 0;
    public bool HasWikiResults => WikiResults.Count > 0;
    public bool HasDiscoverMessage => !string.IsNullOrWhiteSpace(DiscoverMessage);

    partial void OnDiscoverMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasDiscoverMessage));

    partial void OnDiscoverVideosChanged(IReadOnlyList<YouTubeVideo> value) =>
        OnPropertyChanged(nameof(HasDiscoverVideos));

    partial void OnWikiResultsChanged(IReadOnlyList<WikimediaResult> value) =>
        OnPropertyChanged(nameof(HasWikiResults));

    /// <summary>YouTube API anahtarı app_settings'ten okunur; kaynak koda asla yazılmaz.</summary>
    private Task<string?> GetYouTubeApiKeyAsync() =>
        AiSettingsStore.GetYouTubeApiKeyAsync(_entities);

    [RelayCommand]
    private async Task SearchVideosAsync()
    {
        _discoverCts?.Cancel();
        _discoverCts = new CancellationTokenSource();
        var token = _discoverCts.Token;
        IsBusy = true;
        try
        {
            DiscoverMessage = "YouTube'da aranıyor…";
            var apiKey = await GetYouTubeApiKeyAsync();
            var outcome = await _youTube.SearchAsync(DiscoverQuery, apiKey, token);
            DiscoverVideos = outcome.Videos;
            DiscoverMessage = outcome.Succeeded
                ? (outcome.Videos.Count == 0
                    ? "Bu aramada video bulunamadı; farklı anahtar kelimeler dene."
                    : $"{outcome.Videos.Count} video bulundu. Bir konu seçip 'Konuya ekle' ile dersine bağlayabilirsin.")
                : outcome.ErrorMessage ?? "Arama başarısız oldu.";
        }
        catch (OperationCanceledException)
        {
            // Yeni arama eskisini iptal etti; normal akış.
        }
        catch (Exception exception)
        {
            DiscoverMessage = "Arama başarısız oldu: " + exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddDiscoveredVideoAsync(YouTubeVideo? video)
    {
        ClearMessages();
        if (video is null) return;
        if (SelectedTopic is null)
        {
            ErrorMessage = "Videoyu eklemek için önce bir konu seç.";
            return;
        }
        try
        {
            var result = await _service.AddYouTubeAsync(SelectedTopic.Id, video.WatchUrl, video.Title);
            StatusMessage = result.Success ? result.Message : result.Message;
            if (result.Success) await ReloadDetailAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Video eklenemedi: " + exception.Message;
        }
    }

    [RelayCommand]
    private async Task SearchWikiAsync()
    {
        _discoverCts?.Cancel();
        _discoverCts = new CancellationTokenSource();
        var token = _discoverCts.Token;
        IsBusy = true;
        try
        {
            var outcome = await _wikimedia.SearchAsync(DiscoverQuery, token);
            WikiResults = outcome.Results;
            DiscoverMessage = outcome.Succeeded
                ? (outcome.Results.Count == 0
                    ? "Bu aramada Wikipedia makalesi bulunamadı."
                    : WikimediaService.LicenseLabel)
                : outcome.ErrorMessage ?? "Arama başarısız oldu.";
        }
        catch (OperationCanceledException)
        {
            // Yeni arama eskisini iptal etti; normal akış.
        }
        catch (Exception exception)
        {
            DiscoverMessage = "Arama başarısız oldu: " + exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void OpenDiscoveredLink(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        if (!EducationLinkOpener.Open(url))
        {
            DiscoverMessage = "Bağlantı güvenli olmadığı için açılmadı (yalnızca http/https).";
        }
    }
}
