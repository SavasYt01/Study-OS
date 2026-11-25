using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Views;

namespace StudyOS.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DashboardViewModel _dashboard;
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
        _dashboard = new DashboardViewModel(entities);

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
    [ObservableProperty] private bool showAllModules = true;
    [ObservableProperty] private bool hasRecommended;
    [ObservableProperty] private string scopeLabel = "Profil kapsamı seçilmedi";

    public ObservableCollection<NavigationItem> PrimaryNavItems { get; } = [];

    public string AllModulesToggleLabel => ShowAllModules ? "Önerilenlere dön" : "Tüm modüller";

    partial void OnShowAllModulesChanged(bool value) => OnPropertyChanged(nameof(AllModulesToggleLabel));

    public event Action? RequestSetup;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        NeedsSetup = !await _repository.HasProfileAsync(cancellationToken);
        ApplyProfileScope(await _repository.LoadAsync(cancellationToken));
        await _dashboard.LoadAsync(cancellationToken);
        await _settings.LoadAsync();
        await _analytics.LoadAsync();
    }

    /// <summary>
    /// Profil kapsamı yalnızca menüde öncelik sırası belirler; hiçbir modül
    /// kapatılmaz. "Tüm modüller" ile tüm ekranlar her zaman erişilebilir kalır.
    /// </summary>
    private void ApplyProfileScope(StudentProfile? profile)
    {
        PrimaryNavItems.Clear();
        if (profile is null || !profile.HasAnyScope)
        {
            ScopeLabel = "Profil kapsamı seçilmedi • tüm modüller görünür";
            HasRecommended = false;
            ShowAllModules = true;
            return;
        }

        var keys = new List<string>();
        void Add(params string[] candidates)
        {
            foreach (var key in candidates)
            {
                if (!keys.Contains(key, StringComparer.OrdinalIgnoreCase))
                {
                    keys.Add(key);
                }
            }
        }

        // Önce kapsama özgü ekranlar, sonra ortak çalışma araçları eklenir;
        // böylece ilk altı kısayol profili gerçekten yansıtır.
        if (profile.ScopeEnglish) Add("english");
        if (profile.ScopeCoding) Add("coding");
        if (profile.ScopeTyt || profile.ScopeAyt) Add("learning-hub");
        Add("planner", "subjects", "learning", "topic-map", "questions", "wrongbook", "exams",
            "resource-catalog", "analytics");

        foreach (var key in keys.Take(6))
        {
            PrimaryNavItems.Add(CreateNavItem(key));
        }

        var labels = new List<string>();
        if (profile.ScopeSchool) labels.Add("Okul");
        if (profile.ScopeTyt) labels.Add("TYT");
        if (profile.ScopeAyt) labels.Add("AYT");
        if (profile.ScopeEnglish) labels.Add("İngilizce");
        if (profile.ScopeCoding) labels.Add("Yazılım");
        ScopeLabel = string.Join(" • ", labels);
        HasRecommended = PrimaryNavItems.Count > 0;
        ShowAllModules = !HasRecommended;
    }

    private static NavigationItem CreateNavItem(string key) => key switch
    {
        "planner" => new(key, "Çalışma Planım", "▦"),
        "subjects" => new(key, "Derslerim", "◈"),
        "learning" => new(key, "Dersler ve Konular", "▤"),
        "topic-map" => new(key, "Konu Eşleştirme", "⇄"),
        "questions" => new(key, "Soru Merkezi", "▧"),
        "wrongbook" => new(key, "Yanlış Defterim", "⌑"),
        "exams" => new(key, "Denemeler", "▣"),
        "english" => new(key, "İngilizce", "文"),
        "coding" => new(key, "Yazılım Öğrenimi", "</>"),
        "learning-hub" => new(key, "İçerik Merkezi", "◫"),
        "resource-catalog" => new(key, "Kaynak Kataloğu", "◇"),
        "analytics" => new(key, "Gelişim Analizi", "⌁"),
        _ => new(key, ModuleCatalog.All.TryGetValue(key, out var module) ? module.Title : key, "▦")
    };

    [RelayCommand]
    private void ToggleAllModules() => ShowAllModules = !ShowAllModules;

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
            await _dashboard.LoadAsync();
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
