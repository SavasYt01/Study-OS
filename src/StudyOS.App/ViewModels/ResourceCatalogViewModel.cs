using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;

namespace StudyOS.App.ViewModels;

public sealed partial class ResourceCatalogViewModel : ObservableObject
{
    private readonly EducationContentService _service;
    private readonly OpenLibraryService _openLibrary;
    // Catalog busy iken gelen deep-link istekleri sessizce düşmesin ve FIFO
    // sırayla açılsın diye kuyrukta bekler. Tek slot olsaydı resource1 ardından
    // resource2 gelirse resource1 kaybolurdu; kuyrukta ikisi de korunur.
    private readonly Queue<long> _pendingOpenResourceIds = new();

    public ResourceCatalogViewModel(EducationContentService service, OpenLibraryService? openLibrary = null)
    {
        _service = service;
        _openLibrary = openLibrary ?? new OpenLibraryService();
    }

    [ObservableProperty] private string searchText = "";
    [ObservableProperty] private string subject = "Tümü";
    [ObservableProperty] private string topic = "Tümü";
    [ObservableProperty] private string examType = "Tümü";
    [ObservableProperty] private string language = "Tümü";
    [ObservableProperty] private string cefrLevel = "Tümü";
    [ObservableProperty] private string resourceType = "Tümü";
    [ObservableProperty] private string accessType = "Tümü";
    [ObservableProperty] private bool favoritesOnly;
    [ObservableProperty] private bool showAdvancedFilters;
    [ObservableProperty] private IReadOnlyList<string> topics = ["Tümü"];
    [ObservableProperty] private IReadOnlyList<ResourceItem> resources = [];
    [ObservableProperty] private string statusMessage = "";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isBookSearchBusy;

    public bool CanInteract => !IsBusy;
    public bool CanBookSearch => !IsBookSearchBusy;

    partial void OnIsBookSearchBusyChanged(bool value)
    {
        SearchBooksCommand.NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanBookSearch));
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanInteract));
        ApplyFiltersCommand.NotifyCanExecuteChanged();
        ClearFiltersCommand.NotifyCanExecuteChanged();
        ToggleFavoriteCommand.NotifyCanExecuteChanged();
        OpenResourceCommand.NotifyCanExecuteChanged();
    }

    /// <summary>Tüm komutlar tek kilitle çalışır; hatalar kullanıcıya ve hata kaydına yazılır.</summary>
    private async Task RunGuardedAsync(Func<Task> action, string errorContext)
    {
        if (IsBusy) return;
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            ErrorMessage = errorContext + ": " + ex.Message;
            StatusMessage = ErrorMessage;
            try { await _service.LogErrorAsync(ex, "resourcecatalog.command"); }
            catch { /* hata kaydı yazılamazsa ana hata zaten gösterildi. */ }
        }
        finally
        {
            IsBusy = false;
            if (_pendingOpenResourceIds.Count > 0)
            {
                // Busy sırasında kuyruğa alınan deep-link'i FIFO sırayla aç.
                // Açılış kendi finally'sinde bir sonraki kuyruk kaydını
                // tetiklediği için tüm istekler sırayla işlenir; hiçbiri
                // overwrite edilmeden kaybolmaz.
                var pendingId = _pendingOpenResourceIds.Dequeue();
                _ = RunGuardedAsync(() => OpenResourceByIdCoreAsync(pendingId), "Kaynak açılamadı");
            }
        }
    }

    public IReadOnlyList<string> Subjects => EducationContentService.SubjectOptions;
    public IReadOnlyList<string> ExamTypes => EducationContentService.ExamTypeOptions;
    public IReadOnlyList<string> Languages => EducationContentService.LanguageOptions;
    public IReadOnlyList<string> CefrLevels => EducationContentService.CefrOptions;
    public IReadOnlyList<string> ResourceTypes => EducationContentService.ResourceTypeOptions;
    public IReadOnlyList<string> AccessTypes => EducationContentService.AccessOptions;

    public Task LoadAsync() => RunGuardedAsync(LoadCoreAsync, "Kaynak listesi yüklenemedi");

    private async Task LoadCoreAsync()
    {
        Topics = await _service.GetResourceTopicsAsync();
        if (!Topics.Contains(Topic))
        {
            Topic = "Tümü";
        }

        Resources = await _service.GetResourcesAsync(new ResourceFilter(
            SearchText, Subject, Topic, ExamType, Language, CefrLevel,
            ResourceType, AccessType, FavoritesOnly));
        StatusMessage = $"{Resources.Count} kaynak listeleniyor. Erişim durumu doğrulanmamış kaynaklar ayrıca işaretlidir.";
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ApplyFiltersAsync() => LoadAsync();

    [RelayCommand]
    private Task ToggleAdvancedFiltersAsync()
    {
        ShowAdvancedFilters = !ShowAdvancedFilters;
        return Task.CompletedTask;
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ClearFiltersAsync() => RunGuardedAsync(ClearFiltersCoreAsync, "Filtreler temizlenemedi");

    private async Task ClearFiltersCoreAsync()
    {
        SearchText = "";
        Subject = "Tümü";
        Topic = "Tümü";
        ExamType = "Tümü";
        Language = "Tümü";
        CefrLevel = "Tümü";
        ResourceType = "Tümü";
        AccessType = "Tümü";
        FavoritesOnly = false;
        await LoadCoreAsync();
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task ToggleFavoriteAsync(ResourceItem resource) =>
        RunGuardedAsync(() => ToggleFavoriteCoreAsync(resource), "Favori güncellenemedi");

    private async Task ToggleFavoriteCoreAsync(ResourceItem resource)
    {
        await _service.ToggleFavoriteAsync(resource.Id);
        await LoadCoreAsync();
    }

    /// <summary>Genel arama sonucundaki stabil kaynak kimliğini açar.</summary>
    public Task OpenResourceByIdAsync(long id)
    {
        if (IsBusy)
        {
            // Catalog busy iken deep-link sessizce düşmesin: kuyruğa al;
            // güncel komut bittiğinde FIFO sırayla açılsın.
            _pendingOpenResourceIds.Enqueue(id);
            StatusMessage = "Katalog meşgul; kaynak açılışı kuyruğa alındı.";
            return Task.CompletedTask;
        }
        return RunGuardedAsync(() => OpenResourceByIdCoreAsync(id), "Kaynak açılamadı");
    }

    private async Task OpenResourceByIdCoreAsync(long id)
    {
        if (Resources.All(resource => resource.Id != id)) await ClearFiltersCoreAsync();
        var resource = Resources.FirstOrDefault(candidate => candidate.Id == id);
        if (resource is null)
        {
            StatusMessage = "Aradığınız kaynak kataloğda bulunamadı.";
            return;
        }
        await OpenResourceCoreAsync(resource);
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task OpenResourceAsync(ResourceItem resource) =>
        RunGuardedAsync(() => OpenResourceCoreAsync(resource), "Bağlantı açılamadı");

    private async Task OpenResourceCoreAsync(ResourceItem resource)
    {
        if (!EducationLinkOpener.Open(resource.Url))
        {
            StatusMessage = "Bağlantı güvenli olmadığı için açılmadı (yalnızca http/https).";
            return;
        }

        await _service.MarkResourceOpenedAsync(resource.Id);
        StatusMessage = $"'{resource.Title}' tarayıcıda açıldı.";
        await LoadCoreAsync();
    }

    // ---- Faz 7: Open Library kitap araması (isteğe bağlı; offline fallback var) ----

    [ObservableProperty] private string bookSearchQuery = "";
    [ObservableProperty] private IReadOnlyList<OpenLibraryBook> bookResults = [];
    [ObservableProperty] private string bookSearchMessage = "";
    [ObservableProperty] private bool bookSearchFailed;
    private CancellationTokenSource? _bookSearchCts;

    public bool HasBookResults => BookResults.Count > 0;

    partial void OnBookResultsChanged(IReadOnlyList<OpenLibraryBook> value) =>
        OnPropertyChanged(nameof(HasBookResults));

    [RelayCommand(CanExecute = nameof(CanBookSearch))]
    private async Task SearchBooksAsync()
    {
        if (!CanBookSearch) return;
        _bookSearchCts?.Cancel();
        using var searchCts = new CancellationTokenSource();
        _bookSearchCts = searchCts;
        var token = searchCts.Token;
        IsBookSearchBusy = true;
        BookSearchFailed = false;
        try
        {
            BookSearchMessage = "Open Library'de aranıyor…";
            var outcome = await _openLibrary.SearchAsync(BookSearchQuery, token);
            BookResults = outcome.Books;
            BookSearchFailed = !outcome.Succeeded;
            if (outcome.Succeeded)
            {
                BookSearchMessage = outcome.Books.Count == 0
                    ? "Bu aramada kitap bulunamadı; farklı anahtar kelimeler dene."
                    : $"{outcome.Books.Count} kitap bulundu. Kitapları açmak için başlıklara tıkla.";
            }
            else
            {
                BookSearchMessage = outcome.ErrorMessage ?? "Arama başarısız oldu.";
            }
        }
        catch (OperationCanceledException)
        {
            // Yeni arama eski aramayı iptal etti; normal akış.
        }
        catch (Exception exception)
        {
            BookSearchFailed = true;
            BookSearchMessage = "Arama başarısız oldu: " + exception.Message;
        }
        finally
        {
            // Eski arama tamamlanırken yeni bir aramanın busy bayrağını
            // temizlemesin; yalnızca mevcut operasyon sahipliğini kapatır.
            if (ReferenceEquals(_bookSearchCts, searchCts))
            {
                _bookSearchCts = null;
                IsBookSearchBusy = false;
            }
        }
    }

    [RelayCommand]
    private void OpenBook(OpenLibraryBook book)
    {
        if (string.IsNullOrWhiteSpace(book.DetailUrl)) return;
        if (!EducationLinkOpener.Open(book.DetailUrl))
        {
            BookSearchMessage = "Bağlantı güvenli olmadığı için açılmadı (yalnızca http/https).";
        }
    }
}
