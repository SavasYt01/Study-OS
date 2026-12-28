using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

public sealed partial class PdfWorkspaceViewModel : ObservableObject
{
    private readonly IPdfDocumentRenderer _renderer;
    private readonly PdfAnnotationService _annotations;
    private readonly WrongQuestionService _wrongQuestions;
    private readonly MaterialReviewService? _materialReview;
    private readonly SourceMaterialDraftService? _sourceDrafts;
    private SourceDraftPackage? _activeMaterialPackage;
    private long? _savedDraftId;
    private readonly PdfTextExtractionService _pdfText = new();
    private readonly PdfMaterialAnalyzer _materialAnalyzer = new();
    private CancellationTokenSource? _analysisCts;
    private byte[]? _currentPagePngBytes;
    private string? _activeDocumentKey;
    private PdfLibraryDocument? _pendingDocument;
    private bool _hasPendingDocumentSelection;

    public PdfWorkspaceViewModel(
        IPdfDocumentRenderer renderer,
        PdfAnnotationService annotations,
        WrongQuestionService wrongQuestions,
        ModuleViewModel libraryModule,
        MaterialReviewService? materialReview = null,
        SourceMaterialDraftService? sourceDrafts = null)
    {
        _renderer = renderer;
        _annotations = annotations;
        _wrongQuestions = wrongQuestions;
        _materialReview = materialReview;
        _sourceDrafts = sourceDrafts;
        LibraryModule = libraryModule;
    }

    /// <summary>Faz 10: PDF'den üretilen materyal onaya kadar taslakta kalır.</summary>
    public bool HasReviewFeature => _materialReview is not null || _sourceDrafts is not null;

    public ModuleViewModel LibraryModule { get; }
    public string Title => "Kütüphane ve PDF Çalışma Alanı";
    public string Description =>
        "PDF dosyalarını uygulama içinde aç, kaldığın sayfayı kaydet, kalem/fosforlu/metin notu ekle ve soruları yanlış defterine gönder.";

    [ObservableProperty] private string activeTab = "pdf";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    [ObservableProperty] private string? materialAnalysisMessage;
    [ObservableProperty] private string? materialAnalysisMarkdown;
    [ObservableProperty] private string? suggestedTopicLabel;
    [ObservableProperty] private bool hasMaterialAnalysis;
    /// <summary>Harici AI sağlayıcısına kaynak metni göndermek için açık kullanıcı onayı.</summary>
    [ObservableProperty] private bool allowExternalAiForMaterial;
    public bool CanInteract => !IsBusy;
    public bool CanSelectTool => IsPageLoaded && CanInteract;

    public ObservableCollection<PdfLibraryDocument> PdfDocuments { get; } = [];
    [ObservableProperty] private PdfLibraryDocument? selectedDocument;
    public bool HasDocuments => PdfDocuments.Count > 0;
    public bool IsDocumentsEmpty => PdfDocuments.Count == 0;

    [ObservableProperty] private int currentPage = 1;
    [ObservableProperty] private int totalPages;
    [ObservableProperty] private string pageInputText = "1";
    [ObservableProperty] private double zoom = 1.0;
    [ObservableProperty] private BitmapImage? currentPageBitmap;
    [ObservableProperty] private double pageRenderWidth = 640;
    [ObservableProperty] private double pageRenderHeight = 900;
    [ObservableProperty] private bool isPageLoaded;

    [ObservableProperty] private string activeTool = PdfAnnotationTools.Navigate;
    [ObservableProperty] private string textNoteDraft = "Önemli not";

    public ObservableCollection<PdfBookmark> Bookmarks { get; } = [];
    public ObservableCollection<PdfAnnotation> PageAnnotations { get; } = [];
    [ObservableProperty] private bool isCurrentPageBookmarked;
    public bool CanUndo => _annotations.CanUndo;
    public bool CanRedo => _annotations.CanRedo;

    // Yanlış defterine gönderme alanları
    [ObservableProperty] private IReadOnlyList<WrongQuestionLookupOption> subjects = [];
    [ObservableProperty] private WrongQuestionLookupOption? selectedSubject;
    [ObservableProperty] private IReadOnlyList<WrongQuestionLookupOption> topics = [];
    [ObservableProperty] private WrongQuestionLookupOption? selectedTopic;
    [ObservableProperty] private string wrongQuestionReason = "Bilinmiyor";
    [ObservableProperty] private string wrongQuestionText = "";
    public IReadOnlyList<string> ErrorReasons => ReviewSchedulingService.ErrorReasons;

    public string PageCounterLabel => TotalPages == 0 ? "0 / 0" : $"{CurrentPage} / {TotalPages}";
    public string ZoomLabel => $"%{(int)Math.Round(Zoom * 100)}";
    public string BookmarkButtonLabel => IsCurrentPageBookmarked ? "Yer imini kaldır" : "Sayfayı yer imle";
    public string ActiveToolLabel => ActiveTool switch
    {
        PdfAnnotationTools.Ink => "Kalem",
        PdfAnnotationTools.Highlight => "Fosforlu kalem",
        PdfAnnotationTools.TextNote => "Metin notu",
        PdfAnnotationTools.Eraser => "Silgi",
        PdfAnnotationTools.CropQuestion => "Soru alanı seç",
        _ => "Gezinme"
    };

    public event Func<string?>? RequestPdfFile;
    public event Action? AnnotationsChanged;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanInteract));
        OnPropertyChanged(nameof(CanSelectTool));
        SelectToolCommand.NotifyCanExecuteChanged();
    }
    partial void OnIsPageLoadedChanged(bool value)
    {
        OnPropertyChanged(nameof(CanSelectTool));
        SelectToolCommand.NotifyCanExecuteChanged();
    }
    partial void OnCurrentPageChanged(int value)
    {
        PageInputText = value.ToString(CultureInfo.InvariantCulture);
        OnPropertyChanged(nameof(PageCounterLabel));
    }
    partial void OnTotalPagesChanged(int value) => OnPropertyChanged(nameof(PageCounterLabel));
    partial void OnZoomChanged(double value) => OnPropertyChanged(nameof(ZoomLabel));
    partial void OnIsCurrentPageBookmarkedChanged(bool value) => OnPropertyChanged(nameof(BookmarkButtonLabel));
    partial void OnActiveToolChanged(string value) => OnPropertyChanged(nameof(ActiveToolLabel));

    partial void OnSelectedSubjectChanged(WrongQuestionLookupOption? value)
    {
        _ = RefreshTopicsGuardedAsync(value?.Value);
    }

    partial void OnSelectedDocumentChanged(PdfLibraryDocument? value)
    {
        var key = value is null ? null : $"{value.LibraryItemId}:{value.FilePath}";
        if (string.Equals(_activeDocumentKey, key, StringComparison.Ordinal)) return;
        // Doküman/material değiştiğinde harici AI izni sıfırlanır: eski PDF için
        // verilen onay, yeni PDF metninin buluta gönderilmesi için kullanılamaz.
        AllowExternalAiForMaterial = false;
        // Bayrağı sıfırlamak tek başına yetmez: devam eden analiz/request eski
        // PDF metnini harici AI'ya gönderebilir. Belge değişiminde isteği iptal
        // et ve eski belgeye ait analiz/taslak durumunu temizle.
        CancelAnalysisRequest();
        ResetMaterialAnalysisState();
        if (IsBusy)
        {
            // Meşgul işlem sırasında gelen son seçimi kaybetme; işlem bitince aç.
            _pendingDocument = value;
            _hasPendingDocumentSelection = true;
            return;
        }
        _ = OpenDocumentSelectionAsync(value);
    }

    private async Task OpenDocumentSelectionAsync(PdfLibraryDocument? value)
    {
        _activeDocumentKey = value is null ? null : $"{value.LibraryItemId}:{value.FilePath}";
        _activeMaterialPackage = null;
        if (value is null)
        {
            ResetViewerState();
            return;
        }
        await RunGuardedAsync(() => OpenDocumentCoreAsync(value), "PDF açılamadı");
    }

    public Task LoadAsync() => RunGuardedAsync(LoadAllCoreAsync, "Kütüphane yüklenemedi");

    private async Task LoadAllCoreAsync()
    {
        await LibraryModule.LoadAsync();
        Subjects = await _wrongQuestions.GetSubjectOptionsAsync();
        SelectedSubject ??= Subjects.FirstOrDefault();
        Topics = await _wrongQuestions.GetTopicOptionsAsync(SelectedSubject?.Value);
        SelectedTopic ??= Topics.FirstOrDefault();
        await RefreshDocumentsListCoreAsync();
    }

    private async Task RefreshDocumentsListCoreAsync()
    {
        var docs = await _annotations.ListPdfDocumentsAsync();
        var prevId = SelectedDocument?.LibraryItemId;
        PdfDocuments.Clear();
        foreach (var doc in docs) PdfDocuments.Add(doc);
        OnPropertyChanged(nameof(HasDocuments));
        OnPropertyChanged(nameof(IsDocumentsEmpty));

        var match = prevId.HasValue ? PdfDocuments.FirstOrDefault(d => d.LibraryItemId == prevId.Value) : null;
        SelectedDocument = match ?? PdfDocuments.FirstOrDefault();
    }

    private async Task OpenDocumentCoreAsync(PdfLibraryDocument doc)
    {
        _annotations.ResetHistoryForDocument(doc.LibraryItemId);
        NotifyHistoryProperties();

        if (!doc.FileExists)
        {
            ResetViewerState();
            ErrorMessage = $"PDF dosyası bulunamadı (taşınmış veya silinmiş): {doc.FilePath}";
            return;
        }

        var state = await _annotations.GetReadingStateAsync(doc.LibraryItemId);
        var count = await _renderer.GetPageCountAsync(doc.FilePath);
        TotalPages = count;
        Zoom = state.Zoom;
        CurrentPage = Math.Clamp(state.LastPage, 1, Math.Max(1, count));
        await RefreshBookmarksCoreAsync(doc.LibraryItemId);
        await RenderCurrentPageCoreAsync(doc);
    }

    private async Task RenderCurrentPageCoreAsync(PdfLibraryDocument doc)
    {
        if (!doc.FileExists)
        {
            ResetViewerState();
            ErrorMessage = $"PDF dosyası bulunamadı: {doc.FilePath}";
            return;
        }

        var rendered = await _renderer.RenderPageAsync(doc.FilePath, CurrentPage, Zoom);
        TotalPages = rendered.TotalPages;
        CurrentPage = rendered.PageNumber;
        _currentPagePngBytes = rendered.PngBytes;
        PageRenderWidth = Math.Round(rendered.Width * Zoom);
        PageRenderHeight = Math.Round(rendered.Height * Zoom);
        CurrentPageBitmap = CreateBitmapFromBytes(rendered.PngBytes);
        IsPageLoaded = true;

        await _annotations.SaveReadingStateAsync(doc.LibraryItemId, CurrentPage, Zoom);
        await RefreshAnnotationsCoreAsync(doc.LibraryItemId, CurrentPage);
        IsCurrentPageBookmarked = Bookmarks.Any(b => b.Page == CurrentPage);
    }

    private async Task RefreshBookmarksCoreAsync(long itemId)
    {
        var list = await _annotations.ListBookmarksAsync(itemId);
        Bookmarks.Clear();
        foreach (var bm in list) Bookmarks.Add(bm);
        IsCurrentPageBookmarked = Bookmarks.Any(b => b.Page == CurrentPage);
    }

    private async Task RefreshAnnotationsCoreAsync(long itemId, int page)
    {
        var list = await _annotations.ListAnnotationsAsync(itemId, page);
        PageAnnotations.Clear();
        foreach (var a in list) PageAnnotations.Add(a);
        NotifyHistoryProperties();
        AnnotationsChanged?.Invoke();
    }

    [RelayCommand]
    private void SwitchTab(string tab)
    {
        ActiveTab = tab;
        if (tab == "pdf")
        {
            _ = RunGuardedAsync(RefreshDocumentsListCoreAsync, "PDF listesi güncellenemedi");
        }
    }

    [RelayCommand]
    private Task AddPdfFileAsync() => RunGuardedAsync(AddPdfFileCoreAsync, "PDF eklenemedi");

    private async Task AddPdfFileCoreAsync()
    {
        var path = RequestPdfFile?.Invoke();
        if (string.IsNullOrWhiteSpace(path)) return;
        var id = await _annotations.RegisterPdfAsync(path);
        StatusMessage = "PDF kütüphaneye eklendi.";
        await RefreshDocumentsListCoreAsync();
        await LibraryModule.LoadAsync();
        SelectedDocument = PdfDocuments.FirstOrDefault(d => d.LibraryItemId == id);
    }

    [RelayCommand(CanExecute = nameof(CanSelectTool))]
    private void SelectTool(string tool)
    {
        if (!CanSelectTool) return;
        ActiveTool = tool;
    }

    [RelayCommand]
    private Task NextPageAsync() => GoToPageAsync(CurrentPage + 1);

    [RelayCommand]
    private Task PreviousPageAsync() => GoToPageAsync(CurrentPage - 1);

    [RelayCommand]
    private Task GoToInputPageAsync()
    {
        if (!int.TryParse(PageInputText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var page))
        {
            ErrorMessage = "Geçerli bir sayfa numarası gir.";
            return Task.CompletedTask;
        }
        return GoToPageAsync(page);
    }

    [RelayCommand]
    private Task JumpToBookmarkAsync(PdfBookmark? bookmark) =>
        bookmark is null ? Task.CompletedTask : GoToPageAsync(bookmark.Page);

    public Task GoToPageAsync(int page) => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null || TotalPages <= 0) return;
        CurrentPage = Math.Clamp(page, 1, TotalPages);
        await RenderCurrentPageCoreAsync(SelectedDocument);
    }, "Sayfa açılamadı");

    [RelayCommand]
    private Task ZoomInAsync() => ChangeZoomAsync(Zoom + 0.2);

    [RelayCommand]
    private Task ZoomOutAsync() => ChangeZoomAsync(Zoom - 0.2);

    [RelayCommand]
    private Task ResetZoomAsync() => ChangeZoomAsync(1.0);

    private Task ChangeZoomAsync(double targetZoom) => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null || !IsPageLoaded) return;
        Zoom = Math.Clamp(Math.Round(targetZoom, 2), 0.5, 2.5);
        await RenderCurrentPageCoreAsync(SelectedDocument);
    }, "Yakınlaştırma güncellenemedi");

    [RelayCommand]
    private Task ToggleBookmarkAsync() => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null || !IsPageLoaded) return;
        var added = await _annotations.ToggleBookmarkAsync(SelectedDocument.LibraryItemId, CurrentPage);
        await RefreshBookmarksCoreAsync(SelectedDocument.LibraryItemId);
        StatusMessage = added
            ? $"Sayfa {CurrentPage} yer imlerine eklendi."
            : $"Sayfa {CurrentPage} yer imi kaldırıldı.";
    }, "Yer imi güncellenemedi");

    [RelayCommand]
    private Task UndoAsync() => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null) return;
        if (await _annotations.UndoAsync(SelectedDocument.LibraryItemId))
        {
            await RefreshAnnotationsCoreAsync(SelectedDocument.LibraryItemId, CurrentPage);
            StatusMessage = "Son çizim/not geri alındı.";
        }
    }, "Geri alma başarısız");

    [RelayCommand]
    private Task RedoAsync() => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null) return;
        if (await _annotations.RedoAsync(SelectedDocument.LibraryItemId))
        {
            await RefreshAnnotationsCoreAsync(SelectedDocument.LibraryItemId, CurrentPage);
            StatusMessage = "İşlem yinelendi.";
        }
    }, "Yineleme başarısız");

    [RelayCommand]
    private Task SendFullPageToWrongBookAsync() =>
        SendRegionToWrongBookAsync(0, 0, 1, 1);

    public Task AddInkStrokeAsync(IReadOnlyList<PdfNormPoint> points) => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null || !IsPageLoaded || points.Count < 2) return;
        await _annotations.AddAnnotationAsync(
            SelectedDocument.LibraryItemId, CurrentPage, PdfAnnotationTools.Ink, "#8B7CFF",
            new PdfAnnotationGeometry(Points: points));
        await RefreshAnnotationsCoreAsync(SelectedDocument.LibraryItemId, CurrentPage);
    }, "Çizim kaydedilemedi");

    public Task AddHighlightAsync(double normX, double normY, double normW, double normH) => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null || !IsPageLoaded || normW < 0.01 || normH < 0.01) return;
        await _annotations.AddAnnotationAsync(
            SelectedDocument.LibraryItemId, CurrentPage, PdfAnnotationTools.Highlight, "#66FBBF24",
            new PdfAnnotationGeometry(normX, normY, normW, normH));
        await RefreshAnnotationsCoreAsync(SelectedDocument.LibraryItemId, CurrentPage);
    }, "Fosforlu işaretleme kaydedilemedi");

    public Task AddTextNoteAsync(double normX, double normY, string? noteText) => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null || !IsPageLoaded) return;
        var text = string.IsNullOrWhiteSpace(noteText) ? TextNoteDraft : noteText;
        if (string.IsNullOrWhiteSpace(text)) text = "Not";
        await _annotations.AddAnnotationAsync(
            SelectedDocument.LibraryItemId, CurrentPage, PdfAnnotationTools.TextNote, "#22D3EE",
            new PdfAnnotationGeometry(normX, normY, 0.04, 0.04), text);
        await RefreshAnnotationsCoreAsync(SelectedDocument.LibraryItemId, CurrentPage);
    }, "Metin notu kaydedilemedi");

    public Task EraseNearAsync(double normX, double normY) => RunGuardedAsync(async () =>
    {
        if (SelectedDocument is null || !IsPageLoaded) return;
        var hit = FindAnnotationAt(normX, normY);
        if (hit is null) return;
        await _annotations.DeleteAnnotationAsync(hit);
        await RefreshAnnotationsCoreAsync(SelectedDocument.LibraryItemId, CurrentPage);
    }, "İşaret silinemedi");

    public Task SendRegionToWrongBookAsync(double normX, double normY, double normW, double normH) =>
        RunGuardedAsync(async () =>
        {
            if (SelectedDocument is null || _currentPagePngBytes is null)
            {
                ErrorMessage = "Önce açık bir PDF sayfası görüntüle.";
                return;
            }
            var png = PdfDocumentService.CropPngRegion(_currentPagePngBytes, normX, normY, normW, normH);
            var id = await _annotations.SendPageImageToWrongBookAsync(
                png,
                SelectedDocument.Title,
                CurrentPage,
                SelectedSubject?.Value,
                SelectedTopic?.Value,
                WrongQuestionText,
                WrongQuestionReason);
            StatusMessage = $"Sayfa {CurrentPage} yanlış defterine eklendi (#{id}).";
            WrongQuestionText = "";
        }, "Soru yanlış defterine gönderilemedi");

    private PdfAnnotation? FindAnnotationAt(double normX, double normY)
    {
        const double tolerance = 0.04;
        foreach (var ann in PageAnnotations.Reverse())
        {
            var geom = ann.ParseGeometry();
            if (ann.Kind == PdfAnnotationTools.Ink && geom.Points is { Count: > 0 })
            {
                if (geom.Points.Any(p => Math.Abs(p.X - normX) <= tolerance && Math.Abs(p.Y - normY) <= tolerance))
                {
                    return ann;
                }
            }
            else
            {
                if (normX >= geom.X - tolerance && normX <= geom.X + geom.Width + tolerance &&
                    normY >= geom.Y - tolerance && normY <= geom.Y + geom.Height + tolerance)
                {
                    return ann;
                }
            }
        }
        return null;
    }

    private static BitmapImage? CreateBitmapFromBytes(byte[] bytes)
    {
        if (bytes.Length == 0) return null;
        var bitmap = new BitmapImage();
        using var stream = new MemoryStream(bytes);
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = stream;
        bitmap.EndInit();
        bitmap.Freeze();
        return bitmap;
    }

    private void ResetViewerState()
    {
        TotalPages = 0;
        CurrentPage = 1;
        _currentPagePngBytes = null;
        CurrentPageBitmap = null;
        IsPageLoaded = false;
        PageAnnotations.Clear();
        Bookmarks.Clear();
        IsCurrentPageBookmarked = false;
        NotifyHistoryProperties();
        AnnotationsChanged?.Invoke();
    }

    private void NotifyHistoryProperties()
    {
        OnPropertyChanged(nameof(CanUndo));
        OnPropertyChanged(nameof(CanRedo));
    }

    private async Task RefreshTopicsGuardedAsync(long? subjectId)
    {
        try
        {
            Topics = await _wrongQuestions.GetTopicOptionsAsync(subjectId);
            SelectedTopic = Topics.FirstOrDefault();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Konular yüklenemedi: " + ex.Message;
        }
    }

    [RelayCommand]
    private Task GenerateMaterialFromPdfAsync() => RunGuardedAsync(async () =>
    {
        var doc = SelectedDocument;
        if (doc is null)
        {
            MaterialAnalysisMessage = "Materyal üretmek için önce kütüphaneden bir PDF seç.";
            HasMaterialAnalysis = false;
            return;
        }

        // P1-01: Aynı anda tek analiz (IsBusy guard'ı) + iptal edilebilir iş akışı.
        _analysisCts?.Dispose();
        _analysisCts = new CancellationTokenSource();
        var analysisToken = _analysisCts.Token;

        MaterialAnalysisMessage = "PDF metni çıkarılıyor ve analiz ediliyor…";
        HasMaterialAnalysis = false;
        MaterialAnalysisMarkdown = null;
        SuggestedTopicLabel = null;

        _activeMaterialPackage = null;
        _savedDraftId = null;
        var draftRequest = new SourceDraftRequest(doc.Title, "PDF: " + doc.Title,
            LibraryItemId: doc.LibraryItemId, AllowExternalAi: AllowExternalAiForMaterial);
        PdfMaterialAnalysis analysis;
        if (_sourceDrafts is not null)
        {
            var package = await _sourceDrafts.CreatePdfDraftAsync(doc.FilePath, draftRequest, analysisToken);
            _activeMaterialPackage = package;
            analysis = package.Analysis ?? throw new InvalidOperationException("PDF analiz sonucu eksik.");
            MaterialAnalysisMarkdown = package.Body;
        }
        else
        {
            var extraction = await Task.Run(() => _pdfText.Extract(doc.FilePath, null, analysisToken), analysisToken);
            analysis = await Task.Run(() => _materialAnalyzer.Analyze(doc.Title, extraction), analysisToken);
            MaterialAnalysisMarkdown = StudyMaterialGenerator.ToMarkdown(analysis.Material);
        }

        // Metin çıkarma/analiz sırasında belge değişti veya onay geri alındıysa
        // eski PDF metnini harici AI'ya (konu önerisi) gönderme.
        ThrowIfAnalysisStale(analysisToken, doc);

        if (_sourceDrafts is not null)
        {
            var suggestions = await _sourceDrafts.SuggestTopicsAsync(draftRequest, analysis.Material.Summary, analysisToken);
            if (suggestions.Count > 0)
            {
                SuggestedTopicLabel = "Önerilen konu (onay ekranından değiştirilebilir): " +
                                      string.Join(" · ", suggestions.Take(2).Select(suggestion => suggestion.TopicTitle));
            }
        }

        // Son harici istek tamamlanırken belge değişmişse eski sonucu uygulama.
        ThrowIfAnalysisStale(analysisToken, doc);

        if (analysis.IsScanned)
        {
            MaterialAnalysisMessage =
                $"Bu PDF'ten metin çıkarılamadı ({analysis.TotalPages} sayfa, 0 sayfa metin). " +
                "Dosya büyük olasılıkla taranmış görüntü tabanlı; içeriği elle not olarak girebilirsin.";
            HasMaterialAnalysis = true;
            return;
        }

        var headingInfo = analysis.Headings.Count == 0
            ? "başlık adayı bulunamadı"
            : $"{analysis.Headings.Count} başlık adayı: {string.Join(" · ", analysis.Headings.Take(5))}" +
              (analysis.Headings.Count > 5 ? " …" : string.Empty);
        var formulaInfo = analysis.FormulaCandidates.Count == 0
            ? "formül adayı bulunamadı"
            : $"{analysis.FormulaCandidates.Count} formül adayı";

        MaterialAnalysisMessage =
            $"Analiz tamamlandı: {analysis.TextPages}/{analysis.TotalPages} sayfadan metin çıkarıldı; " +
            $"{headingInfo}; {formulaInfo}. Özet ve kartlar aşağıdaki kopyala düğmesiyle Markdown olarak alınabilir. " +
            GeneratedStudyMaterial.DisclaimerLabel;
        MaterialAnalysisMarkdown ??= StudyMaterialGenerator.ToMarkdown(analysis.Material);
        if (_activeMaterialPackage is { } statusPackage && statusPackage.GenerationStatus != "rule_based")
        {
            MaterialAnalysisMessage += $" Üretici durumu: {statusPackage.GenerationStatus}.";
            if (!string.IsNullOrWhiteSpace(statusPackage.GenerationNote))
            {
                MaterialAnalysisMessage += " " + statusPackage.GenerationNote;
            }
        }
        HasMaterialAnalysis = true;
    }, "PDF materyali üretilemedi");

    [RelayCommand]
    private void CopyGeneratedMaterial()
    {
        if (string.IsNullOrEmpty(MaterialAnalysisMarkdown)) return;
        try
        {
            System.Windows.Clipboard.SetText(MaterialAnalysisMarkdown);
            StatusMessage = "Üretilen materyal Markdown olarak panoya kopyalandı (etiketle birlikte).";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Panoya kopyalanamadı: " + ex.Message;
        }
    }

    /// <summary>Faz 10: PDF'den üretilen materyali onay bekleyen taslak olarak kaydeder.</summary>
    [RelayCommand(CanExecute = nameof(HasReviewFeature))]
    private async Task SaveMaterialDraftAsync()
    {
        if (_materialReview is null && _sourceDrafts is null) return;
        if (string.IsNullOrWhiteSpace(MaterialAnalysisMarkdown))
        {
            MaterialAnalysisMessage = "Önce 'Materyal üret' ile içerik oluştur; son üretilen içerik taslak olarak kaydedilir.";
            return;
        }
        try
        {
            if (_savedDraftId is { } existingId)
            {
                if (_materialReview is null)
                {
                    StatusMessage = $"Taslak #{existingId} zaten kaydedildi; tekrar kayıt oluşturulmadı. Onay için İçerik Analiz sekmesini kullan.";
                    return;
                }
                await _materialReview.UpdateDraftAsync(existingId, MaterialAnalysisMarkdown);
                StatusMessage = $"Taslak #{existingId} güncellendi; yeni taslak oluşturulmadı.";
                return;
            }

            if (_sourceDrafts is not null)
            {
                if (_activeMaterialPackage is null)
                {
                    throw new InvalidOperationException("Kaynak izli taslak için önce PDF analizi yapılmalı.");
                }
                var sourceDraftId = await _sourceDrafts.SaveDraftAsync(_activeMaterialPackage);
                _savedDraftId = sourceDraftId;
                StatusMessage = $"Kaynak izli taslak kaydedildi (#{sourceDraftId}). Onaylanana kadar müfredata işlenmez.";
                return;
            }

            var title = SelectedDocument?.Title ?? "PDF materyali";
            var id = await _materialReview!.SaveDraftAsync("pdf", title, "PDF: " + title, MaterialAnalysisMarkdown);
            _savedDraftId = id;
            StatusMessage = $"Taslak kaydedildi (#{id}). İçerik Analiz sekmesindeki onay akışına kadar kalıcı müfredat kaydı değildir.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Taslak kaydedilemedi: " + ex.Message;
        }
    }

    /// <summary>P1-01: Uzun PDF analizini iptal eder; yarım taslak/analiz sonucu kaydedilmez.</summary>
    [RelayCommand]
    private void CancelMaterialAnalysis()
    {
        CancelAnalysisRequest();
    }

    /// <summary>
    /// Harici AI onayı geri alındığında devam eden harici isteği iptal eder;
    /// onay snapshot'ı artık geçerli olmadığı için yeni istek gönderilmez.
    /// </summary>
    partial void OnAllowExternalAiForMaterialChanged(bool value)
    {
        if (!value)
        {
            CancelAnalysisRequest();
        }
    }

    private void CancelAnalysisRequest()
    {
        try
        {
            _analysisCts?.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // CTS zaten disposed; iptal gereksiz.
        }
    }

    /// <summary>Eski belgeye ait analiz/taslak durumunu temizler; yarım ya da
    /// eski belgeye ait sonuç yeni belgeyle karışmasın ve kaydedilmesin.</summary>
    private void ResetMaterialAnalysisState()
    {
        _activeMaterialPackage = null;
        _savedDraftId = null;
        MaterialAnalysisMessage = null;
        MaterialAnalysisMarkdown = null;
        SuggestedTopicLabel = null;
        HasMaterialAnalysis = false;
    }

    /// <summary>
    /// Analiz sonucunun hâlâ geçerli belgeye ait olduğunu doğrular. Belge
    /// değişimi veya iptal bu arada olduysa OperationCanceledException fırlatır;
    /// böylece eski PDF metni harici AI isteğine (ör. konu önerisi) girmez.
    /// </summary>
    private void ThrowIfAnalysisStale(CancellationToken analysisToken, PdfLibraryDocument doc)
    {
        analysisToken.ThrowIfCancellationRequested();
        var key = $"{doc.LibraryItemId}:{doc.FilePath}";
        if (!string.Equals(_activeDocumentKey, key, StringComparison.Ordinal))
        {
            throw new OperationCanceledException(analysisToken);
        }
    }

    private async Task RunGuardedAsync(Func<Task> action, string context)
    {
        if (IsBusy) return;
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            await action();
        }
        catch (OperationCanceledException)
        {
            // İptal normal hata gibi gösterilmez; yarım sonuç taslağa dönüşmez.
            StatusMessage = "İşlem iptal edildi; yarım analiz/taslak kaydedilmedi.";
            HasMaterialAnalysis = false;
            _activeMaterialPackage = null;
            _savedDraftId = null;
            // Eski/belgesi değişmiş analize ait metin ekranda kalmasın.
            MaterialAnalysisMarkdown = null;
            SuggestedTopicLabel = null;
        }
        catch (Exception ex)
        {
            ErrorMessage = context + ": " + ex.Message;
            try { await _annotations.LogErrorAsync(ex, "pdfworkspace.command"); }
            catch { }
        }
        finally
        {
            IsBusy = false;
            if (_hasPendingDocumentSelection)
            {
                var pending = _pendingDocument;
                _pendingDocument = null;
                _hasPendingDocumentSelection = false;
                _ = OpenDocumentSelectionAsync(pending);
            }
        }
    }
}
