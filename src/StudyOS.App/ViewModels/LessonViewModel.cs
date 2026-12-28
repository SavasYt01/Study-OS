using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;

namespace StudyOS.App.ViewModels;

public sealed partial class LessonViewModel : ObservableObject
{
    private readonly LessonSourceService _sources;
    private readonly Func<Task<string?>>? _youTubeKeyProvider;
    private readonly LibraryDownloadService? _downloads;

    public LessonViewModel(
        LearningHubViewModel learning,
        AiTutorViewModel billy,
        Func<Task<string?>>? youTubeKeyProvider = null,
        LessonSourceService? sources = null,
        LibraryDownloadService? downloads = null)
    {
        Learning = learning;
        Billy = billy;
        _youTubeKeyProvider = youTubeKeyProvider;
        _sources = sources ?? new LessonSourceService();
        _downloads = downloads;
        Learning.PropertyChanged += OnLearningPropertyChanged;
    }

    public LearningHubViewModel Learning { get; }
    public AiTutorViewModel Billy { get; }

    [ObservableProperty] private bool isBillyVisible = true;
    [ObservableProperty] private string contextLabel = "Bir ders seçin";

    // Hızlı konu değişimlerinde (örn. konu → null → yeni konu) async void
    // handler'ları çakışabilir; yalnızca en güncel değişimin hata/etiket
    // güncellemesine izin vermek için generation guard.
    private int _topicContextGeneration;

    public bool HasSelectedTopic => Learning.SelectedTopic is not null;

    private async void OnLearningPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(LearningHubViewModel.SelectedTopic)) return;
        var generation = ++_topicContextGeneration;
        try
        {
            OnPropertyChanged(nameof(HasSelectedTopic));
            if (Learning.SelectedTopic is { } topic)
            {
                ContextLabel = $"{Learning.SelectedTrack?.Title} · {topic.Title}";
                ResetInternetSources(topic.Title);
                await Billy.SetTopicContextAsync(topic.Key, topic.Title);
            }
            else
            {
                ContextLabel = "Bir ders seçin";
                ResetInternetSources("");
                // Ders seçimi kalktığında Billy'nin konu bağlamı, seçili öğretim
                // konusu ve açık oturumu da temizlenmeli; aksi halde eski dersin
                // bağlamıyla sohbet devam eder. Null→null dahil her clear,
                // Billy'de generation'ı invalidation eder ve açık oturumu kapatır.
                await Billy.ClearTopicContextAsync();
            }
        }
        catch (System.Exception ex)
        {
            // Daha yeni bir konu seçimi geldiysa eski hatayı gösterme.
            if (generation != _topicContextGeneration) return;
            Billy.ErrorMessage = "Ders bağlamı güncellenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private void ToggleBilly() => IsBillyVisible = !IsBillyVisible;

    [RelayCommand]
    private void OpenFullBilly() => OpenBillyRequested?.Invoke(Learning.SelectedTopic?.Key);

    [RelayCommand]
    private void BackToCourse() => NavigateRequested?.Invoke("lesson-back");

    public event Action<string?>? OpenBillyRequested;
    public event Action<string?>? NavigateRequested;

    // --- İnternet kaynakları (Open Library + Wikipedia + Internet Archive + YouTube) ---

    private readonly ObservableCollection<LessonSourceItem> _internetSources = [];

    public ObservableCollection<LessonSourceItem> InternetSources => _internetSources;

    [ObservableProperty] private string sourceQuery = "";
    [ObservableProperty] private bool isSourceSearchBusy;
    [ObservableProperty] private bool hasInternetSources;
    [ObservableProperty] private string sourceSearchStatus =
        "Konu başlığını internette ara: video, PDF, kitap ve makale sonuçları burada listelenir.";

    private void ResetInternetSources(string topicTitle)
    {
        _internetSources.Clear();
        OnPropertyChanged(nameof(InternetSources));
        HasInternetSources = false;
        SourceQuery = topicTitle;
        SourceSearchStatus = string.IsNullOrWhiteSpace(topicTitle)
            ? "Konu başlığını internette ara: video, PDF, kitap ve makale sonuçları burada listelenir."
            : $"“{topicTitle}” için internette kaynak ara.";
    }

    [RelayCommand]
    private async Task SearchInternetSourcesAsync()
    {
        if (IsSourceSearchBusy) return;
        var query = (SourceQuery ?? "").Trim();
        if (query.Length < 3)
        {
            SourceSearchStatus = "Arama için en az üç karakter yaz.";
            return;
        }

        IsSourceSearchBusy = true;
        try
        {
            // YouTube anahtarı yoksa diğer üç kaynak yine çalışır (yalıtılmış).
            string? youTubeKey = null;
            try
            {
                youTubeKey = _youTubeKeyProvider is null ? null : await _youTubeKeyProvider();
            }
            catch
            {
                // Anahtar okunamazsa anahtarsız devam et; arama çökmez.
            }

            var outcome = await _sources.SearchAsync(query, youTubeKey);
            _internetSources.Clear();
            foreach (var item in outcome.Items)
            {
                _internetSources.Add(item);
            }
            HasInternetSources = _internetSources.Count > 0;
            SourceSearchStatus = outcome.StatusMessage;
        }
        catch (Exception ex)
        {
            // Beklenmeyen hata: sahte sonuç yok, açık hata mesajı var.
            HasInternetSources = _internetSources.Count > 0;
            SourceSearchStatus = "Kaynak araması başarısız: " + ex.Message;
        }
        finally
        {
            IsSourceSearchBusy = false;
        }
    }

    [RelayCommand]
    private void OpenInternetSource(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        if (!EducationLinkOpener.IsAllowedUrl(url))
        {
            SourceSearchStatus = "Yalnızca http/https bağlantıları açılabilir.";
            return;
        }

        if (!EducationLinkOpener.Open(url))
        {
            SourceSearchStatus = "Bağlantı tarayıcıda açılamadı.";
        }
    }

    // --- Yerel kütüphaneye indirme (Internet Archive PDF/video) ---

    [ObservableProperty] private bool isDownloadBusy;
    [ObservableProperty] private string downloadStatus = "";

    [RelayCommand]
    private async Task DownloadInternetSourceAsync(LessonSourceItem? item)
    {
        if (item is null || IsDownloadBusy) return;
        if (!item.CanDownload)
        {
            DownloadStatus = "Bu kaynak yalnızca bağlantı olarak sunulur; indirme yok.";
            return;
        }
        if (_downloads is null)
        {
            DownloadStatus = "İndirme bu oturumda kullanılamıyor.";
            return;
        }

        IsDownloadBusy = true;
        DownloadStatus = $"“{item.Title}” indiriliyor…";
        try
        {
            // Akış kopyalama UI thread'ini dondurmasın; raporlar sıralı gelsin
            // diye Progress<T> yerine senkron bildirim kullanılır.
            var progress = new InlineProgress(percent =>
                DownloadStatus = $"“{item.Title}” indiriliyor… %{percent:0}");
            var outcome = await Task.Run(() => _downloads.DownloadArchiveItemAsync(
                item.SourceId!, item.Title,
                item.Kind == LessonSourceKind.Video,
                progress));
            DownloadStatus = outcome.Message;
        }
        catch (Exception ex)
        {
            DownloadStatus = "İndirme başarısız: " + ex.Message;
        }
        finally
        {
            IsDownloadBusy = false;
        }
    }

    /// <summary>Çağrılan thread'de doğrudan bildiren IProgress (sıralılık için).</summary>
    private sealed class InlineProgress(Action<double> handler) : IProgress<double>
    {
        public void Report(double value) => handler(value);
    }
}
