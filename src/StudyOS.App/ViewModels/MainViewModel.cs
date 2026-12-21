using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.Views;

namespace StudyOS.App.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly DashboardViewModel _dashboard;
    private readonly IStudentProfileRepository _repository;
    private readonly EntityRepository _entities;
    private readonly AppServices? _services;
    private readonly IErrorReporter _errors;
    private readonly Dictionary<string, ModuleViewModel> _modules = new(StringComparer.OrdinalIgnoreCase);
    private readonly AnalyticsViewModel _analytics;
    private readonly AiTutorViewModel _aiTutor;
    private readonly PlannerViewModel _planner;
    private readonly PlanViewModel _plan;
    public PlanViewModel Plan => _plan;
    private readonly SettingsViewModel _settings;
    private readonly LearningHubViewModel _learning;
    private readonly RecommendationService _recommendationService;

    /// <summary>Bugünün öğrenme önerisi: sebep + konu başlığı; veri yoksa null.</summary>
    public LearningRecommendation? CurrentRecommendation
    {
        get => currentRecommendation;
        set
        {
            if (SetProperty(ref currentRecommendation, value))
            {
                OnPropertyChanged(nameof(HasRecommendation));
            }
        }
    }
    private LearningRecommendation? currentRecommendation;
    public bool HasRecommendation => CurrentRecommendation is not null;
    private readonly CourseCenterViewModel _courseCenter;
    private readonly ResourceCatalogViewModel _resourceCatalog;
    private readonly SorbilCenterViewModel? _sorbil;
    private SorbilCenterView? _sorbilView;
    private readonly WrongBookViewModel _wrongBook;
    private readonly EnglishHubViewModel _englishHub;
    private readonly SoftwareLabViewModel _softwareLab;
    private readonly PdfWorkspaceViewModel _pdfWorkspace;
    private readonly AchievementsViewModel _achievements;
    private readonly TtsService _tts;
    private readonly FocusViewModel _focus;
    private readonly NotesViewModel _notes;
    private readonly ReadingViewModel _reading;
    private NotesView? _notesView;
    private ReadingView? _readingView;

    // B25: sık ziyaret edilen sayfaların görselleri cache'lenir; VM'ler zaten kalıcı
    // olduğu için DataContext değişmez, böylece scroll pozisyonu korunur ve her
    // geçişte XAML parse/layout maliyeti ödenmez. ModuleView bilinçli olarak hariçtir:
    // beş farklı modül aynı View sınıfını kullandığından taze örnek doğru davranışı sağlar.
    private PlannerView? _plannerView;
    private PlanView? _planView;
    private AnalyticsView? _analyticsView;
    private AchievementsView? _achievementsView;
    private FocusView? _focusView;
    private AiTutorView? _aiTutorView;
    private CourseCenterView? _courseCenterView;
    private SettingsView? _settingsView;
    private readonly MindGymViewModel _mindGym;
    private MindGymView? _mindView;

    public MainViewModel(
        IStudentProfileRepository repository,
        DatabaseContext databaseContext,
        BackupService backupService)
        : this(repository, databaseContext, backupService, null)
    {
    }

    public MainViewModel(
        IStudentProfileRepository repository,
        DatabaseContext databaseContext,
        BackupService backupService,
        AppServices? services)
    {
        _repository = repository;
        _services = services;
        _entities = services?.Entities ?? new EntityRepository(databaseContext);
        _errors = services?.Errors ?? new AppErrorReporter(_entities);
        var entities = _entities;
        // P1-03: AppServices mevcutsa servisler tek kompozisyon kökünden paylaşılır;
        // yoksa (test/yalın kurulum) mevcut davranış korunur.
        var coachService = _services?.AcademicCoach ?? new AcademicCoachService(entities);
        _dashboard = new DashboardViewModel(entities, coachService,
            missions: _services?.Missions,
            achievements: _services?.Achievements,
            externalLearning: _services?.ExternalLearning);

        foreach (var definition in ModuleCatalog.All.Values)
        {
            _modules[definition.Key] = new ModuleViewModel(definition, entities);
        }

        _planner = new PlannerViewModel(
            _modules["planner"], new PlannerService(entities, repository));

        _plan = new PlanViewModel(entities,
            plans: _services?.StudyPlans,
            export: _services?.Export,
            smartPlan: _services?.SmartPlan);

        _analytics = new AnalyticsViewModel(entities,
            content: _services?.EducationContent,
            coach: coachService,
            examAnalytics: _services?.ExamAnalytics,
            material: _services?.MaterialStudy,
            history: _services?.LearningHistory as LearningHistoryService,
            projection: _services?.LearningProjection,
            externalLearning: _services?.ExternalLearning,
            materialReview: _services?.MaterialReview);
        _aiTutor = new AiTutorViewModel(entities,
            content: _services?.EducationContent,
            studentContext: _services?.StudentContext as StudentContextService,
            teaching: _services?.Teaching,
            memory: _services?.StudentMemory);
        _achievements = new AchievementsViewModel(entities, achievements: _services?.Achievements, profiles: _repository);
        _focus = new FocusViewModel(
            entities,
            habitService: new HabitService(entities),
            reminderService: new ReminderService(entities),
            roomService: new FocusRoomService(entities));
        var educationContent = _services?.EducationContent ?? new EducationContentService(entities);
        _learning = new LearningHubViewModel(educationContent, entities,
            history: _services?.LearningHistory as LearningHistoryService);
        _recommendationService = new RecommendationService(entities);
        _resourceCatalog = new ResourceCatalogViewModel(educationContent);
        _sorbil = _services?.Sorbil is { } sorbilService
            ? new SorbilCenterViewModel(sorbilService,
                _services.StudyPlans,
                _services.ExternalLearning)
            : null;
        _courseCenter = new CourseCenterViewModel(new CourseCenterService(entities), entities);
        var wrongService = new WrongQuestionService(entities, new AttachmentStorageService());
        _wrongBook = new WrongBookViewModel(wrongService, exportService: new ExportService(entities));
        _tts = new TtsService();
        _englishHub = new EnglishHubViewModel(
            new VocabularyService(entities),
            skills: new EnglishSkillService(entities),
            tts: _tts,
            dailyLesson: _services?.DailyEnglish ?? new DailyEnglishLessonService(entities),
            listening: _services?.EnglishListening ?? new EnglishListeningService(entities, _tts),
            entities: entities);
        var softwareProjects = new SoftwareProjectService(entities);
        _softwareLab = new SoftwareLabViewModel(
            new SoftwareLabService(entities),
            _modules["coding"],
            softwareProjects,
            new SoftwareRouteService(entities, softwareProjects),
            entities,
            studentContext: _services?.StudentContext as StudentContextService);
        _pdfWorkspace = new PdfWorkspaceViewModel(
            new PdfDocumentService(),
            new PdfAnnotationService(entities, wrongService),
            wrongService,
            _modules["library"],
            _services?.MaterialReview ?? new MaterialReviewService(entities),
            _services?.SourceDrafts ?? new SourceMaterialDraftService(entities));
        _settings = new SettingsViewModel(repository, backupService, exportService: new ExportService(entities), repository: entities);
        _settings.RequestEditProfile += () => RequestSetup?.Invoke();
        _notes = new NotesViewModel(entities);
        _reading = new ReadingViewModel(entities);
        _mindGym = new MindGymViewModel(entities);

        currentPage = _dashboard;
        RebuildMenuSections();
        LayoutState.Current.PropertyChanged += OnLayoutStateChanged;
    }

    [ObservableProperty] private object currentPage;
    [ObservableProperty] private string currentPageTitle = "Genel Bakış";
    public string AppVersion => AppVersionInfo.Current;
    public AppServices? Services => _services;
    [ObservableProperty] private string examCountdownLabel = "";
    [ObservableProperty] private bool needsSetup;
    [ObservableProperty] private string currentPageKey = "dashboard";

    /// <summary>
    /// Kurulum uyarısı profil oluşturulana kadar yalnızca Genel Bakış'ta görünür.
    /// "Daha sonra" sonrası da aynı uyarı korunur; Ayarlar'dan profil düzenleme
    /// her zaman erişilebilir olduğu için diğer ekranlarda tekrar edilmez.
    /// </summary>
    public bool ShowSetupBanner => NeedsSetup && CurrentPageKey == "dashboard";

    /// <summary>
    /// Odak sayfasındayken alt köşedeki tanıtım kısayolu gizlenir; aynı sayfa
    /// için iki ayrı giriş noktası görünmez. Menü daraltıldığında da gizlenir.
    /// </summary>
    public bool ShowFocusShortcut =>
        !string.Equals(CurrentPageKey, "focus", StringComparison.OrdinalIgnoreCase) && !EffectiveSidebarCollapsed;

    /// <summary>Pencere dar kırılımda mı? Menü zorunlu olarak ikon moduna geçer.</summary>
    public bool IsCompactLayout => LayoutState.Current.IsCompact;

    /// <summary>Kullanıcı tercihi veya dar pencere nedeniyle menü daraltılmış mı?</summary>
    public bool EffectiveSidebarCollapsed => IsSidebarCollapsed || IsCompactLayout;

    partial void OnNeedsSetupChanged(bool value) => OnPropertyChanged(nameof(ShowSetupBanner));
    partial void OnCurrentPageKeyChanged(string value)
    {
        OnPropertyChanged(nameof(ShowSetupBanner));
        OnPropertyChanged(nameof(ShowFocusShortcut));
    }
    [ObservableProperty] private bool isSidebarCollapsed;
    [ObservableProperty] private bool showAllModules = true;
    [ObservableProperty] private bool hasRecommended;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string scopeLabel = "Profil kapsamı seçilmedi";

    // Tek bir benzersiz anahtar kümesinden beslenir: önerilen kısayollar ile
    // bölüm menüleri aynı sayfayı iki kez göstermez, ikisi de aynı aktif stili üretmez.
    public ObservableCollection<NavigationItem> PrimaryNavItems { get; } = [];
    public ObservableCollection<NavigationItem> WorkspaceNavItems { get; } = [];
    public ObservableCollection<NavigationItem> ContentNavItems { get; } = [];
    public ObservableCollection<NavigationItem> GrowthNavItems { get; } = [];
    public ObservableCollection<NavigationItem> OtherNavItems { get; } = [];

    public string AllModulesToggleLabel => ShowAllModules ? "Önerilenlere dön" : "Tüm modüller";

    // Daralt/genişlet durumu tek kaynaktan (IsSidebarCollapsed) türetilir.
    public string SidebarToggleLabel => IsSidebarCollapsed ? "Genişlet" : "Daralt";
    public string SidebarToggleGlyph => IsSidebarCollapsed ? "⇥" : "⇤";
    public string SidebarToggleTooltip => IsSidebarCollapsed
        ? "Menüyü genişlet (⇥)"
        : "Menüyü daralt (⇤)";

    partial void OnShowAllModulesChanged(bool value) => OnPropertyChanged(nameof(AllModulesToggleLabel));

    partial void OnIsSidebarCollapsedChanged(bool value)
    {
        OnPropertyChanged(nameof(SidebarToggleLabel));
        OnPropertyChanged(nameof(SidebarToggleGlyph));
        OnPropertyChanged(nameof(SidebarToggleTooltip));
        OnPropertyChanged(nameof(ShowFocusShortcut));
        OnPropertyChanged(nameof(EffectiveSidebarCollapsed));
    }

    private void OnLayoutStateChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not nameof(LayoutState.IsCompact)) return;
        OnPropertyChanged(nameof(IsCompactLayout));
        OnPropertyChanged(nameof(EffectiveSidebarCollapsed));
        OnPropertyChanged(nameof(ShowFocusShortcut));
    }

    public event Action? RequestSetup;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        try
        {
            NeedsSetup = !await _repository.HasProfileAsync(cancellationToken);
            ApplyProfileScope(await _repository.LoadAsync(cancellationToken));
            await LoadExamCountdownAsync(cancellationToken);
            await _dashboard.LoadAsync(cancellationToken);
            await _settings.LoadAsync();
            await _analytics.LoadAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Üst bardaki sınav geri sayım rozeti: en yakın tarihli exam_target'e kalan
    /// gün. Hedef yoksa rozet boş kalır (gizlenir). Tarih "yyyy-MM-dd" yerel takvim
    /// anlamındadır; bugünle karşılaştırma yerel tarihte yapılır.
    /// </summary>
    private async Task LoadExamCountdownAsync(CancellationToken cancellationToken)
    {
        ExamCountdownLabel = "";
        var rows = await _entities.QueryAsync(
            "SELECT exam_type, target_date, target_net FROM exam_targets WHERE target_date IS NOT NULL ORDER BY ABS(julianday(target_date) - julianday('now','localtime')) LIMIT 1;");
        if (rows.Count == 0 || cancellationToken.IsCancellationRequested)
        {
            return;
        }

        var typeKey = string.Equals(rows[0].Text("exam_type"), "ayt", StringComparison.OrdinalIgnoreCase)
            ? "ayt" : "tyt";
        var typeLabel = typeKey == "ayt" ? "AYT" : "TYT";
        var dateText = rows[0].Text("target_date");
        if (!DateOnly.TryParse(dateText, CultureInfo.InvariantCulture, out var targetDate))
        {
            return;
        }

        var days = targetDate.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber;
        var label = days == 0
            ? $"{typeLabel} bugün!"
            : days > 0 ? $"{typeLabel}'ye {days} gün" : $"{typeLabel} · {Math.Abs(days)} gün önce";

        // Hedef net + o sınav türündeki son deneme neti: rozet bir hedefe dönüşür.
        var targetNetValue = rows[0].Number("target_net");
        double? targetNet = targetNetValue > 0 ? targetNetValue : null;
        if (targetNet is not null)
        {
            label += $" · hedef {targetNet:0.#} net";
            var lastNetRows = await _entities.QueryAsync(
                "SELECT net_score FROM exam_results WHERE exam_type = $type ORDER BY exam_date DESC, id DESC LIMIT 1;",
                ("$type", typeKey));
            if (lastNetRows.Count > 0)
            {
                var lastNet = lastNetRows[0].Number("net_score");
                var diff = lastNet - targetNet.Value;
                label += $" · son {lastNet:0.#} ({(diff >= 0 ? "+" : "")}{diff:0.#})";
            }
        }

        ExamCountdownLabel = label;
    }

    /// <summary>
    /// Profil kapsamı yalnızca menüde öncelik sırası belirler; hiçbir modül
    /// kapatılmaz. "Tüm modüller" ile tüm ekranlar her zaman erişilebilir kalır.
    /// </summary>
    private void ApplyProfileScope(StudentProfile? profile)    {
        PrimaryNavItems.Clear();
        if (profile is null || !profile.HasAnyScope)
        {
            ScopeLabel = "Profil kapsamı seçilmedi • tüm modüller görünür";
            HasRecommended = false;
            ShowAllModules = true;
            RebuildMenuSections();
            return;
        }

        var keys = new List<string>();
        // Ana ekrana dönüş önerilen görünümde de tek tıkta ulaşılabilir kalır.
        keys.Add("dashboard");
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
        RebuildMenuSections();
    }

    private static readonly string[] WorkspaceKeys =
        ["dashboard", "plan", "planner", "subjects", "learning", "topic-map", "questions", "wrongbook", "exams"];
    private static readonly string[] ContentKeys = ["course-center", "learning-hub", "resource-catalog"];
    private static readonly string[] GrowthKeys = ["analytics", "achievements", "focus", "ai", "mind"];
    private static readonly string[] OtherKeys = ["english", "coding", "library", "notes", "reading", "sorbil"];

    /// <summary>
    /// Tüm bölümler aynı anahtar listesinden üretilir; önerilen kısayolların
    /// anahtarları bölümlerde tekrar edilmez. Böylece her sayfanın tek bir menü
    /// düğmesi ve tek bir aktif menü stili vardır.
    /// </summary>
    private void RebuildMenuSections()
    {
        var recommended = new HashSet<string>(
            PrimaryNavItems.Select(item => item.Key), StringComparer.OrdinalIgnoreCase);
        Fill(WorkspaceNavItems, WorkspaceKeys, recommended);
        Fill(ContentNavItems, ContentKeys, recommended);
        Fill(GrowthNavItems, GrowthKeys, recommended);
        Fill(OtherNavItems, OtherKeys, recommended);
    }

    private static void Fill(
        ObservableCollection<NavigationItem> target, string[] keys, HashSet<string> recommended)
    {
        target.Clear();
        foreach (var key in keys)
        {
            if (!recommended.Contains(key))
            {
                target.Add(CreateNavItem(key));
            }
        }
    }

    private static NavigationItem CreateNavItem(string key) => key switch
    {
        "dashboard" => new(key, "Genel Bakış", "\uE80F"),
        "plan" => new(key, "Haftalık Plan", "\uE8FD"),
        "ai" => new(key, "AI Öğretmen", "\uE99A"),
        "library" => new(key, "Kütüphanem", "\uE8F1"),
        "notes" => new(key, "Notlarım", "\uE70B"),
        "reading" => new(key, "Okuma Takibi", "\uE736"),
        "mind" => new(key, "Zihin Antrenmanı", "\uE945"),
        "settings" => new(key, "Ayarlar", "\uE713"),
        "planner" => new(key, "Çalışma Planım", "\uE787"),
        "subjects" => new(key, "Derslerim", "\uE7BE"),
        "learning" => new(key, "Dersler ve Konular", "\uE82D"),
        "topic-map" => new(key, "Konu Eşleştirme", "\uE8AB"),
        "questions" => new(key, "Soru Merkezi", "\uE897"),
        "wrongbook" => new(key, "Yanlış Defterim", "\uE7BA"),
        "exams" => new(key, "Denemeler", "\uE9D5"),
        "english" => new(key, "İngilizce", "\uE774"),
        "coding" => new(key, "Yazılım Öğrenimi", "\uE943"),
        "learning-hub" => new(key, "İçerik Merkezi", "\uE8B7"),
        "course-center" => new(key, "Ders Merkezi", "\uE7BE"),
        "resource-catalog" => new(key, "Kaynak Kataloğu", "\uE8FD"),
        "sorbil" => new(key, "Sorbil Merkezi", "\uE821"),
        "analytics" => new(key, "Gelişim Analizi", "\uE9D2"),
        "achievements" => new(key, "Başarılar", "\uE734"),
        "focus" => new(key, "Odak Modu", "\uE916"),
        _ => new(key, ModuleCatalog.All.TryGetValue(key, out var module) ? module.Title : key, "\uE71D")
    };

    [RelayCommand]
    private void ToggleAllModules() => ShowAllModules = !ShowAllModules;

    [RelayCommand]
    private void OpenSetup() => RequestSetup?.Invoke();

    /// <summary>
    /// Dashboard "Öğrenmeye Başla": gerçek veriden öneri üretir (vadesi geçmiş
    /// tekrar → zayıf konu → açık oturum → yeni konu) ve İçerik Merkezi'ni
    /// ilgili konuyla açar. Öneri bulunamazsa merkezi olduğu gibi açar.
    /// </summary>
    [RelayCommand]
    private async Task StartLearningAsync()
    {
        try
        {
            var recommendation = await _recommendationService.GetRecommendationAsync();
            _learning.PendingTopicKey = recommendation?.TopicKey;
            CurrentRecommendation = recommendation;
        }
        catch (Exception ex)
        {
            // Öneri üretimi başarısızsa ders deneyimi engellenmemeli; merkez
            // olduğu gibi açılır (hata gösterilmez, öğrenme akışı önceliklidir).
            // Yine de hata sessizce kaybolmaz; merkezi raporlayıcıya yazılır.
            await _errors.ReportAsync(ex, "main.recommendation",
                "Öneri üretilemedi; ders merkezi açıldı.");
            _learning.PendingTopicKey = null;
        }
        await NavigateAsync("learning-hub");
    }

    /// <summary>Dashboard yüklenirken bugünün önerisini arka planda hazırlar.</summary>
    public async Task RefreshRecommendationAsync()
    {
        try
        {
            CurrentRecommendation = await _recommendationService.GetRecommendationAsync();
        }
        catch (Exception ex)
        {
            await _errors.ReportAsync(ex, "main.recommendation-refresh",
                "Günün önerisi yenilenemedi.");
            CurrentRecommendation = null;
        }
    }

    [RelayCommand]
    private void ToggleSidebar() => IsSidebarCollapsed = !IsSidebarCollapsed;

    [RelayCommand]
    private async Task NavigateAsync(string? pageKey)
    {
        var key = pageKey?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(key)) return;

        // Sayfadan çıkarken arka planda çalışmaya devam eden zamanlayıcıları durdur;
        // VM kalıcı olduğu için playback aksi halde görünmez biçimde ilerler.
        if (key != "softwarelab") _softwareLab.StopPlayback();

        if (key == "dashboard")
        {
            CurrentPageTitle = "Genel Bakış";
            CurrentPageKey = "dashboard";
            CurrentPage = _dashboard;
            await _dashboard.LoadAsync();
            // Faz 1: bugünün öğrenme önerisi gerçek veriden hazırlanır.
            await RefreshRecommendationAsync();
            return;
        }

        if (key == "plan")
        {
            CurrentPageTitle = "Haftalık Plan";
            CurrentPageKey = key;
            CurrentPage = _planView ??= new PlanView { DataContext = _plan };
            await _plan.LoadAsync();
            return;
        }

        if (key == "planner")
        {
            CurrentPageTitle = ModuleCatalog.All["planner"].Title;
            CurrentPageKey = key;
            CurrentPage = _plannerView ??= new PlannerView { DataContext = _planner };
            await _planner.LoadAsync();
            return;
        }

        if (key == "wrongbook")
        {
            CurrentPageTitle = ModuleCatalog.All["wrongbook"].Title;
            CurrentPageKey = key;
            CurrentPage = _wrongBook;
            await _wrongBook.LoadAsync();
            return;
        }

        if (key == "english")
        {
            CurrentPageTitle = ModuleCatalog.All["english"].Title;
            CurrentPageKey = key;
            CurrentPage = _englishHub;
            await _englishHub.LoadAsync();
            return;
        }

        if (key == "coding")
        {
            CurrentPageTitle = ModuleCatalog.All["coding"].Title;
            CurrentPageKey = key;
            CurrentPage = _softwareLab;
            await _softwareLab.LoadAsync();
            return;
        }

        if (key == "library")
        {
            CurrentPageTitle = ModuleCatalog.All["library"].Title;
            CurrentPageKey = key;
            CurrentPage = _pdfWorkspace;
            await _pdfWorkspace.LoadAsync();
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

        if (_notes is not null && key == "notes")
        {
            CurrentPageTitle = "Notlarım";
            CurrentPageKey = key;
            CurrentPage = _notesView ??= new NotesView { DataContext = _notes };
            await _notes.LoadAsync();
            return;
        }

        if (_reading is not null && key == "reading")
        {
            CurrentPageTitle = "Okuma Takibi";
            CurrentPageKey = key;
            CurrentPage = _readingView ??= new ReadingView { DataContext = _reading };
            await _reading.LoadAsync();
            return;
        }

        switch (key)
        {
            case "analytics":
                CurrentPageTitle = "Gelişim Analizi";
                CurrentPageKey = key;
                CurrentPage = _analyticsView ??= new AnalyticsView { DataContext = _analytics };
                await _analytics.LoadAsync();
                break;
            case "achievements":
                CurrentPageTitle = "Başarılar";
                CurrentPageKey = key;
                CurrentPage = _achievementsView ??= new AchievementsView { DataContext = _achievements };
                await _achievements.LoadAsync();
                break;
            case "focus":
                CurrentPageTitle = "Odak Modu";
                CurrentPageKey = key;
                CurrentPage = _focusView ??= new FocusView { DataContext = _focus };
                await _focus.LoadAsync();
                await _focus.LoadRoomAsync();
                break;
            case "ai":
                CurrentPageTitle = "AI Öğretmen";
                CurrentPageKey = key;
                CurrentPage = _aiTutorView ??= new AiTutorView { DataContext = _aiTutor };
                await _aiTutor.LoadHistoryAsync();
                break;
            case "course-center":
                CurrentPageTitle = "Ders Merkezi";
                CurrentPageKey = key;
                CurrentPage = _courseCenterView ??= new CourseCenterView { DataContext = _courseCenter };
                await _courseCenter.LoadAsync();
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
            case "sorbil":
                if (_sorbil is not null)
                {
                    CurrentPageTitle = "Sorbil Merkezi";
                    CurrentPageKey = key;
                    CurrentPage = _sorbilView ??= new SorbilCenterView { DataContext = _sorbil };
                    await _sorbil.LoadAsync();
                }
                break;
            case "settings":
                CurrentPageTitle = "Ayarlar";
                CurrentPageKey = key;
                CurrentPage = _settingsView ??= new SettingsView { DataContext = _settings };
                await _settings.LoadAsync();
                break;
            case "mind":
                CurrentPageTitle = "Zihin Antrenmanı";
                CurrentPageKey = key;
                CurrentPage = _mindView ??= new MindGymView { DataContext = _mindGym };
                await _mindGym.LoadAsync();
                break;
        }
    }
}
