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
        _settings = new SettingsViewModel(repository, backupService);
        _settings.RequestEditProfile += () => RequestSetup?.Invoke();

        currentPage = _dashboard;
    }

    [ObservableProperty] private object currentPage;
    [ObservableProperty] private string currentPageTitle = "Genel Bakış";
    [ObservableProperty] private bool needsSetup;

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
    private void Navigate(string? pageKey)
    {
        var key = pageKey?.Trim().ToLowerInvariant();
        if (key == "dashboard")
        {
            CurrentPageTitle = "Genel Bakış";
            CurrentPage = _dashboard;
            return;
        }
        if (string.IsNullOrEmpty(key)) return;

        if (_modules.TryGetValue(key, out var module))
        {
            CurrentPageTitle = module.Title;
            CurrentPage = new ModuleView { DataContext = module };
            _ = module.LoadAsync();
            return;
        }

        switch (key)
        {
            case "analytics":
                CurrentPageTitle = "Gelişim Analizi";
                CurrentPage = new AnalyticsView { DataContext = _analytics };
                _ = _analytics.LoadAsync();
                break;
            case "ai":
                CurrentPageTitle = "AI Öğretmen";
                CurrentPage = new AiTutorView { DataContext = _aiTutor };
                break;
            case "settings":
                CurrentPageTitle = "Ayarlar";
                CurrentPage = new SettingsView { DataContext = _settings };
                _ = _settings.LoadAsync();
                break;
        }
    }
}
