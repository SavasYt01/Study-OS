using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public sealed partial class ResourceCatalogViewModel : ObservableObject
{
    private readonly EducationContentService _service;

    public ResourceCatalogViewModel(EducationContentService service)
    {
        _service = service;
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

    public bool CanInteract => !IsBusy;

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
}
