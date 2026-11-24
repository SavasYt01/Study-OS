using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Views;

namespace StudyOS.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DashboardViewModel _dashboard = new();
    private readonly IStudentProfileRepository _repository;
    private readonly Dictionary<string, ModuleViewModel> _modules = new(StringComparer.OrdinalIgnoreCase);
    private readonly AnalyticsViewModel _analytics;
    private readonly AiTutorViewModel _aiTutor;
    private readonly SettingsViewModel _settings;
    private readonly LearningHubViewModel _learning;
    private readonly ResourceCatalogViewModel _resourceCatalog;

    public MainViewModel(
        IStudentProfileRepository repository,
        DatabaseContext databaseContext,
        BackupService backupService)
    {
        _repository = repository;
        var entities = new EntityRepository(databaseContext);

        foreach (var definition in ModuleCatalog.All.Values)
        {
            _modules[definition.Key] = new ModuleViewModel(definition, entities);
        }

        _analytics = new AnalyticsViewModel(entities);
        _aiTutor = new AiTutorViewModel(entities);
        var educationContent = new EducationContentService(entities);
        _learning = new LearningHubViewModel(educationContent);
        _resourceCatalog = new ResourceCatalogViewModel(educationContent);
        _settings = new SettingsViewModel(repository, backupService);
        _settings.RequestEditProfile += () => RequestSetup?.Invoke();

        currentPage = _dashboard;
    }

    [ObservableProperty] private object currentPage;
    [ObservableProperty] private string currentPageTitle = "Genel Bakış";
    public string AppVersion => AppVersionInfo.Current;
    [ObservableProperty] private bool needsSetup;
    [ObservableProperty] private string currentPageKey = "dashboard";
    [ObservableProperty] private bool isSidebarCollapsed;

    public event Action? RequestSetup;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        NeedsSetup = !await _repository.HasProfileAsync(cancellationToken);
        await _settings.LoadAsync();
        await _analytics.LoadAsync();
    }

    [RelayCommand]
    private void OpenSetup() => RequestSetup?.Invoke();

    [RelayCommand]
    private void ToggleSidebar() => IsSidebarCollapsed = !IsSidebarCollapsed;

    [RelayCommand]
    private async Task NavigateAsync(string? pageKey)
    {
        var key = pageKey?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(key)) return;

        if (key == "dashboard")
        {
            CurrentPageTitle = "Genel Bakış";
            CurrentPageKey = "dashboard";
            CurrentPage = _dashboard;
            return;
        }

        if (_modules.TryGetValue(key, out var module))
        {
            CurrentPageTitle = module.Title;
            CurrentPageKey = key;
            CurrentPage = new ModuleView { DataContext = module };
            await module.LoadAsync();
            return;
        }

        switch (key)
        {
            case "analytics":
                CurrentPageTitle = "Gelişim Analizi";
                CurrentPageKey = key;
                CurrentPage = new AnalyticsView { DataContext = _analytics };
                await _analytics.LoadAsync();
                break;
            case "ai":
                CurrentPageTitle = "AI Öğretmen";
                CurrentPageKey = key;
                CurrentPage = new AiTutorView { DataContext = _aiTutor };
                await _aiTutor.LoadHistoryAsync();
                break;
            case "learning-hub":
                CurrentPageTitle = "İçerik Merkezi";
                CurrentPageKey = key;
                CurrentPage = _learning;
                await _learning.LoadAsync();
                break;
            case "resource-catalog":
                CurrentPageTitle = "Kaynak Kataloğu";
                CurrentPageKey = key;
                CurrentPage = _resourceCatalog;
                await _resourceCatalog.LoadAsync();
                break;
            case "settings":
                CurrentPageTitle = "Ayarlar";
                CurrentPageKey = key;
                CurrentPage = new SettingsView { DataContext = _settings };
                await _settings.LoadAsync();
                break;
        }
    }
}
