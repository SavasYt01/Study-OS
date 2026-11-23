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
    [ObservableProperty] private IReadOnlyList<string> topics = ["Tümü"];
    [ObservableProperty] private IReadOnlyList<ResourceItem> resources = [];
    [ObservableProperty] private string statusMessage = "";

    public IReadOnlyList<string> Subjects => EducationContentService.SubjectOptions;
    public IReadOnlyList<string> ExamTypes => EducationContentService.ExamTypeOptions;
    public IReadOnlyList<string> Languages => EducationContentService.LanguageOptions;
    public IReadOnlyList<string> CefrLevels => EducationContentService.CefrOptions;
    public IReadOnlyList<string> ResourceTypes => EducationContentService.ResourceTypeOptions;
    public IReadOnlyList<string> AccessTypes => EducationContentService.AccessOptions;

    public async Task LoadAsync()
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

    [RelayCommand]
    private async Task ApplyFiltersAsync() => await LoadAsync();

    [RelayCommand]
    private async Task ClearFiltersAsync()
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
        await LoadAsync();
    }

    [RelayCommand]
    private async Task ToggleFavoriteAsync(ResourceItem resource)
    {
        await _service.ToggleFavoriteAsync(resource.Id);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task OpenResourceAsync(ResourceItem resource)
    {
        if (!EducationLinkOpener.Open(resource.Url))
        {
            StatusMessage = "Bağlantı güvenli olmadığı için açılmadı (yalnızca http/https).";
            return;
        }

        await _service.MarkResourceOpenedAsync(resource.Id);
        StatusMessage = $"'{resource.Title}' tarayıcıda açıldı.";
        await LoadAsync();
    }
}
