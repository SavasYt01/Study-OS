using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;

namespace StudyOS.App.ViewModels;

/// <summary>Ders PDF'i üretilecek bir bölüm seçimi (arayüz durumu).</summary>
public sealed partial class LessonPdfSectionViewModel : ObservableObject
{
    public LessonPdfSectionViewModel(string key, string title, string description, bool isSelected)
    {
        Key = key;
        Title = title;
        Description = description;
        this.isSelected = isSelected;
    }

    public string Key { get; }
    public string Title { get; }
    public string Description { get; }

    [ObservableProperty] private bool isSelected;
}

/// <summary>Kütüphaneye kayıtlı ders PDF'i (arayüzde açılabilir liste öğesi).</summary>
public sealed record LessonPdfItemViewModel(
    long LibraryItemId,
    string Title,
    string FilePath,
    string CreatedAt,
    bool FileExists,
    string TopicKey = "")
{
    public string MetaLabel => FileExists
        ? CreatedAt
        : "Dosya bulunamadı";
}

public sealed partial class LessonViewModel : ObservableObject
{
    private readonly LessonSourceService _sources;
    private readonly Func<Task<string?>>? _youTubeKeyProvider;
    private readonly LibraryDownloadService? _downloads;
    private readonly LessonPdfExportService? _pdf;
    private readonly IPdfDocumentRenderer? _pdfRenderer;

    public LessonViewModel(
        LearningHubViewModel learning,
        AiTutorViewModel billy,
        Func<Task<string?>>? youTubeKeyProvider = null,
        LessonSourceService? sources = null,
        LibraryDownloadService? downloads = null,
        LessonPdfExportService? pdf = null,
        IPdfDocumentRenderer? pdfRenderer = null)
    {
        Learning = learning;
        Billy = billy;
        _youTubeKeyProvider = youTubeKeyProvider;
        _sources = sources ?? new LessonSourceService();
        _downloads = downloads;
        _pdf = pdf;
        _pdfRenderer = pdfRenderer;
        Learning.PropertyChanged += OnLearningPropertyChanged;

        foreach (var section in LessonPdfExportService.CreateSections())
        {
            PdfSections.Add(new LessonPdfSectionViewModel(
                section.Key, section.Title, section.Description, isSelected: true));
        }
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
        if (e.PropertyName == nameof(LearningHubViewModel.Detail))
        {
            RefreshLessonVideo();
            return;
        }

        if (e.PropertyName != nameof(LearningHubViewModel.SelectedTopic)) return;
        var generation = ++_topicContextGeneration;
        try
        {
            OnPropertyChanged(nameof(HasSelectedTopic));
            CreateLessonPdfCommand.NotifyCanExecuteChanged();
            if (Learning.SelectedTopic is { } topic)
            {
                ContextLabel = $"{Learning.SelectedTrack?.Title} · {topic.Title}";
                ResetInternetSources(topic.Title);
                RefreshLessonVideo();
                await Billy.SetTopicContextAsync(topic.Key, topic.Title);
                await RefreshLessonPdfsAsync(topic.Key);
            }
            else
            {
                ContextLabel = "Bir ders seçin";
                ResetInternetSources("");
                ClearLessonPdfs();
                ClearLessonVideo();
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

    /// <summary>Mockup'taki "Not Ekle": not ve ilerleme adımına geçer.</summary>
    [RelayCommand]
    private void ShowNotes() => Learning.SelectStepByKeyCommand.Execute("status");

    [RelayCommand]
    private void OpenFullBilly() => OpenBillyRequested?.Invoke(Learning.SelectedTopic?.Key);

    [RelayCommand]
    private void BackToCourse() => NavigateRequested?.Invoke("lesson-back");

    public event Action<string?>? OpenBillyRequested;
    public event Action<string?>? NavigateRequested;

    // --- Ders notları PDF'i (Faz 31) ---

    public ObservableCollection<LessonPdfSectionViewModel> PdfSections { get; } = [];
    public ObservableCollection<LessonPdfItemViewModel> LessonPdfs { get; } = [];

    [ObservableProperty] private bool isPdfBusy;
    [ObservableProperty] private bool includeAnswerKey;
    [ObservableProperty] private bool includeRuledLines;
    [ObservableProperty] private string pdfStatus = "Bölümleri işaretle, sonra PDF oluştur.";
    [ObservableProperty] private byte[]? pdfPreviewPng;
    [ObservableProperty] private BitmapImage? pdfPreviewImage;
    [ObservableProperty] private bool hasLessonPdfs;

    /// <summary>PDF yalnız seçili bir konu varsa ve üretim servisi bağlıysa üretilebilir.</summary>
    public bool CanCreateLessonPdf => !IsPdfBusy && HasSelectedTopic && _pdf is not null;

    // --- Ders videosu (Faz 33) ---

    [ObservableProperty] private Uri? videoSource;
    [ObservableProperty] private bool hasVideoPlayer;
    [ObservableProperty] private string videoTitle = string.Empty;
    [ObservableProperty] private string videoStatus = "Bir konu seçtiğinde video burada oynatılır.";
    [ObservableProperty] private ResourceItem? videoResource;

    /// <summary>
    /// Konu kaynaklarındaki ilk oynatılabilir videoyu (yerel dosya veya
    /// doğrudan medya dosyası bağlantısı) MediaElement için seçer. Web
    /// sayfası bağlantıları oynatılamaz; dürüst durumla açıklanır.
    /// </summary>
    private void RefreshLessonVideo()
    {
        ClearLessonVideo();

        var resource = Learning.Detail?.Resources
            .FirstOrDefault(item => item.IsVideo && IsPlayableVideoUrl(item.Url));
        if (resource is null)
        {
            VideoStatus = "Bu konuya bağlı doğrudan oynatılabilir bir video yok; " +
                          "video kaynakları aşağıda listelenir.";
            return;
        }

        VideoResource = resource;
        VideoTitle = resource.Title;
        VideoSource = CreateMediaUri(resource.Url);
        HasVideoPlayer = VideoSource is not null;
        VideoStatus = HasVideoPlayer
            ? $"Kaynak: {resource.Provider}".TrimEnd(':', ' ')
            : "Video kaynağı tarayıcıda açılır; yerel oynatma desteklenmiyor.";
    }

    private void ClearLessonVideo()
    {
        VideoSource = null;
        HasVideoPlayer = false;
        VideoResource = null;
        VideoTitle = string.Empty;
        VideoStatus = "Bir konu seçtiğinde video burada oynatılır.";
    }

    /// <summary>Yerel dosya yolu veya oynatılabilir medya uzantısı olan URL.</summary>
    private static bool IsPlayableVideoUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return false;
        var target = url.Trim();
        if (File.Exists(target)) return true;
        if (!Uri.TryCreate(target, UriKind.Absolute, out var uri)) return false;
        if (uri.IsFile) return File.Exists(uri.LocalPath);

        var extension = Path.GetExtension(uri.AbsolutePath);
        return extension is ".mp4" or ".m4v" or ".webm" or ".mov" or ".avi" or ".mkv" or ".wmv";
    }

    private static Uri? CreateMediaUri(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;
        var target = url.Trim();
        if (File.Exists(target)) return new Uri(Path.GetFullPath(target));
        return Uri.TryCreate(target, UriKind.Absolute, out var uri) ? uri : null;
    }

    partial void OnIsPdfBusyChanged(bool value) => CreateLessonPdfCommand.NotifyCanExecuteChanged();

    partial void OnPdfPreviewPngChanged(byte[]? value) => PdfPreviewImage = CreatePreviewBitmap(value);

    [RelayCommand(CanExecute = nameof(CanCreateLessonPdf))]
    private async Task CreateLessonPdfAsync()
    {
        if (IsPdfBusy) return;
        if (_pdf is null)
        {
            PdfStatus = "PDF üretimi bu oturumda kullanılamıyor.";
            return;
        }

        var topic = Learning.SelectedTopic;
        var detail = Learning.Detail;
        if (topic is null || detail is null)
        {
            PdfStatus = "Önce bir konu seç.";
            return;
        }

        var selected = PdfSections
            .Where(section => section.IsSelected)
            .Select(section => section.Key)
            .ToList();
        if (selected.Count == 0)
        {
            PdfStatus = "En az bir bölüm seç.";
            return;
        }

        IsPdfBusy = true;
        PdfStatus = "PDF oluşturuluyor…";
        try
        {
            // PDF, o konudaki Billy ders sohbetini de içerir (seçiliyse).
            var chatEntries = selected.Contains("billy")
                ? await _pdf.ListChatAsync(topic.Key)
                : Array.Empty<LessonPdfChatEntry>();

            var outcome = await _pdf.ExportAsync(new LessonPdfExportRequest(
                topic.Key,
                topic.Title,
                Learning.SelectedTrack?.Title ?? string.Empty,
                detail,
                selected,
                IncludeAnswerKey,
                chatEntries,
                IncludeRuledLines));

            if (outcome.Succeeded && outcome.FilePath is not null)
            {
                await RefreshLessonPdfsAsync(topic.Key);
                await TryPreviewLessonPdfAsync(outcome.FilePath);
                PdfStatus = outcome.Message;
            }
            else
            {
                PdfStatus = outcome.Message;
            }
        }
        catch (Exception ex)
        {
            PdfStatus = "PDF oluşturulamadı: " + ex.Message;
        }
        finally
        {
            IsPdfBusy = false;
        }
    }

    [RelayCommand]
    private void TogglePdfSection(LessonPdfSectionViewModel? section)
    {
        if (section is null) return;
        section.IsSelected = !section.IsSelected;
    }

    [RelayCommand]
    private async Task PreviewLessonPdfAsync(LessonPdfItemViewModel? file)
    {
        if (file is null || IsPdfBusy) return;
        if (!file.FileExists || !File.Exists(file.FilePath))
        {
            PdfPreviewPng = null;
            PdfStatus = "PDF dosyası bulunamadı; dosyayı yeniden oluştur.";
            return;
        }

        PdfStatus = await TryPreviewLessonPdfAsync(file.FilePath)
            ? $"Önizleme hazır: “{file.Title}”."
            : "Önizleme oluşturulamadı; dosyayı açmayı dene.";
    }

    [RelayCommand]
    private async Task OpenLessonPdfAsync(LessonPdfItemViewModel? file)
    {
        if (file is null) return;

        // PDF'in konu anahtarı Billy'ninkinden farklıysa (ör. uygulama
        // yeniden başlatıldıysa) öğretmen, açılan PDF'in konusuna bağlanır.
        if (!string.IsNullOrWhiteSpace(file.TopicKey) &&
            !string.Equals(file.TopicKey, Learning.SelectedTopic?.Key, StringComparison.Ordinal))
        {
            await Billy.SetTopicContextAsync(file.TopicKey, file.Title);
        }

        if (!LibraryResourceOpener.TryOpen("pdf", file.FilePath, out var message))
        {
            PdfStatus = message;
            return;
        }

        PdfStatus = string.IsNullOrWhiteSpace(file.TopicKey)
            ? $"“{file.Title}” varsayılan PDF uygulamasında açıldı."
            : $"“{file.Title}” açıldı; Billy bu PDF'in konusuna bağlandı.";
    }

    /// <summary>Konuya ait üretilmiş PDF'leri kütüphaneden doldurur.</summary>
    private async Task RefreshLessonPdfsAsync(string? topicKey)
    {
        if (_pdf is null)
        {
            ClearLessonPdfs();
            return;
        }

        var files = await _pdf.ListAsync(topicKey);
        LessonPdfs.Clear();
        foreach (var file in files)
        {
            LessonPdfs.Add(new LessonPdfItemViewModel(
                file.LibraryItemId, file.Title, file.FilePath, file.CreatedAt, file.FileExists,
                file.TopicKey));
        }

        HasLessonPdfs = LessonPdfs.Count > 0;
    }

    private void ClearLessonPdfs()
    {
        LessonPdfs.Clear();
        HasLessonPdfs = false;
        PdfPreviewPng = null;
    }

    /// <summary>PDF'in ilk sayfasını PNG olarak üretir; başarısızsa false döner.</summary>
    private async Task<bool> TryPreviewLessonPdfAsync(string path)
    {
        if (_pdfRenderer is null) return false;
        try
        {
            var page = await _pdfRenderer.RenderPageAsync(path, 1, zoom: 1.0);
            PdfPreviewPng = page.PngBytes.Length > 0 ? page.PngBytes : null;
            return PdfPreviewPng is not null;
        }
        catch (Exception)
        {
            PdfPreviewPng = null;
            return false;
        }
    }

    private static BitmapImage? CreatePreviewBitmap(byte[]? bytes)
    {
        if (bytes is null || bytes.Length == 0) return null;
        try
        {
            var bitmap = new BitmapImage();
            using var stream = new MemoryStream(bytes);
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze();
            return bitmap;
        }
        catch (Exception)
        {
            return null;
        }
    }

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
