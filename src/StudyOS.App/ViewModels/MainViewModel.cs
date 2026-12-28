using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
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
    public FocusViewModel Focus => _focus;
    public DashboardViewModel Dashboard => _dashboard;
    private readonly SettingsViewModel _settings;
    private readonly LearningHubViewModel _learning;
    private readonly LearningHomeViewModel _home;
    private readonly CourseCatalogViewModel _catalog;
    private readonly CourseCatalogViewModel _yksCatalog;
    private readonly LessonViewModel _lesson;
    private readonly GlobalSearchViewModel _globalSearch;
    private readonly HelpViewModel _help;
    private readonly RecommendationService _recommendationService;
    private LearningHomeView? _homeView;
    private CourseCatalogView? _catalogView;
    private CourseCatalogView? _yksCatalogView;
    private CourseDetailView? _courseDetailView;
    private CourseDetailView? _yksCourseDetailView;
    private CourseCatalogViewModel _detailCatalog;
    private CourseCatalogViewModel _lessonCatalog;
    // Her navigasyonda artan sayaç. Geciken async akışların (TrackOpened
    // handler'ları, OpenLessonDetailAsync) kullanıcı sayfa değiştirdiyse
    // navigasyon yapmaması için generation guard olarak kullanılır;
    // sayfa anahtarı tek başına yeterli değildir (örn. dashboard'a dönüldükten
    // sonra gelen eski TrackOpened course-detail zorlayabilir).
    private int _navigationGeneration;
    private LessonView? _lessonView;
    private BillyView? _billyView;
    private SearchView? _searchView;
    private HelpView? _helpView;
    private ToolsView? _toolsView;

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
    private readonly DownloadsViewModel _downloads;
    private readonly MixedQuizViewModel _mixedQuiz;
    private readonly ReminderService _reminderService;
    // Faz 27: vadesi gelen hatırlatma oturumda bir kez duyurulur. Anahtar,
    // vade kimliğidir (erteleme yeni vade, onaylama yeni gün üretir).
    private readonly Dictionary<long, string> _notifiedReminderSlots = [];
    private Reminder? _bannerReminder;
    private NotesView? _notesView;
    private ReadingView? _readingView;
    private DownloadsView? _downloadsView;
    private MixedQuizView? _mixedQuizView;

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
        _reminderService = new ReminderService(entities);
        _focus = new FocusViewModel(
            entities,
            habitService: new HabitService(entities),
            reminderService: _reminderService,
            roomService: new FocusRoomService(entities));
        var educationContent = _services?.EducationContent ?? new EducationContentService(entities);
        _learning = new LearningHubViewModel(educationContent, entities,
            history: _services?.LearningHistory as LearningHistoryService);
        _recommendationService = new RecommendationService(entities);
        var learningActivity = _services?.LearningActivity ?? new LearningActivityService(entities);
        _home = new LearningHomeViewModel(educationContent, _recommendationService, learningActivity, entities);
        _catalog = new CourseCatalogViewModel(educationContent);
        _detailCatalog = _catalog;
        _lessonCatalog = _catalog;
        _yksCatalog = new CourseCatalogViewModel(educationContent);
        _yksCatalog.SetExamFilter("YKS");
        _lesson = new LessonViewModel(
            _learning, _aiTutor,
            youTubeKeyProvider: () => AiSettingsStore.GetYouTubeApiKeyAsync(entities),
            downloads: new LibraryDownloadService(entities));
        _globalSearch = new GlobalSearchViewModel(new GlobalSearchService(entities));
        _globalSearch.OpenRequested += OnSearchResultRequested;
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
        _downloads = new DownloadsViewModel(new DownloadHistoryService(entities));
        _mixedQuiz = new MixedQuizViewModel(
            new QuestionBankService(entities), new EducationContentService(entities));
        _mindGym = new MindGymViewModel(entities);
        _help = new HelpViewModel();
        _help.NavigateRequested += OnNavigateRequested;

        _home.NavigateRequested += OnNavigateRequested;
        _home.OpenLessonRequested += OnOpenLessonRequested;
        _home.CourseRequested += OnHomeCourseRequested;
        _home.CategoryRequested += OnHomeCategoryRequested;
        _home.BillyRequested += OnBillyRequested;
        _catalog.TrackOpened += OnCatalogTrackOpened;
        _catalog.OpenLessonRequested += OnOpenLessonRequested;
        _catalog.NavigateRequested += OnNavigateRequested;
        _yksCatalog.TrackOpened += OnYksCatalogTrackOpened;
        _yksCatalog.OpenLessonRequested += OnOpenLessonRequested;
        _yksCatalog.NavigateRequested += OnNavigateRequested;
        _lesson.OpenBillyRequested += OnLessonBillyRequested;
        _lesson.NavigateRequested += OnNavigateRequested;

        currentPage = _home;
        RebuildMenuSections();
        LayoutState.Current.PropertyChanged += OnLayoutStateChanged;
    }

    [ObservableProperty] private object currentPage;
    [ObservableProperty] private string currentPageTitle = "Ana Sayfa";
    public string AppVersion => AppVersionInfo.Current;
    public AppServices? Services => _services;
    [ObservableProperty] private string examCountdownLabel = "";
    [ObservableProperty] private bool needsSetup;
    [ObservableProperty] private string currentPageKey = "dashboard";
    [ObservableProperty] private string globalSearchText = "";

    [RelayCommand]
    private async Task SearchAsync()
    {
        _globalSearch.SearchText = GlobalSearchText;
        await NavigateAsync("search");
    }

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
    // Faz 27: hatırlatma bildirim şeridi (MainWindow'da gösterilir).
    [ObservableProperty] private bool reminderBannerVisible;
    [ObservableProperty] private string reminderBannerTitle = "";
    [ObservableProperty] private string reminderBannerMessage = "";

    // Tek bir benzersiz anahtar kümesinden beslenir: önerilen kısayollar ile
    // bölüm menüleri aynı sayfayı iki kez göstermez, ikisi de aynı aktif stili üretmez.
    public ObservableCollection<NavigationItem> PrimaryNavItems { get; } = [];
    public ObservableCollection<NavigationItem> WorkspaceNavItems { get; } = [];
    public ObservableCollection<NavigationItem> ContentNavItems { get; } = [];
    public ObservableCollection<NavigationItem> GrowthNavItems { get; } = [];
    public ObservableCollection<NavigationItem> OtherNavItems { get; } = [];

    // Yeni ürün kabuğu; legacy koleksiyonlar test ve geri dönüş uyumluluğu için
    // aynı anahtarlarla doldurulmaya devam eder. Sidebar bu shell listelerini kullanır.
    public ObservableCollection<NavigationItem> ShellPrimaryNavItems { get; } = [];
    public ObservableCollection<NavigationItem> ShellExamNavItems { get; } = [];
    public ObservableCollection<NavigationItem> ShellLearningNavItems { get; } = [];
    public ObservableCollection<NavigationItem> ShellAiNavItems { get; } = [];
    public ObservableCollection<NavigationItem> ShellGrowthNavItems { get; } = [];
    public ObservableCollection<NavigationItem> LegacyToolItems { get; } = [];
    public bool HasLegacyTools => LegacyToolItems.Count > 0;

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
            await _home.LoadAsync(cancellationToken);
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
        ["dashboard", "classic-dashboard", "explore", "yks", "tyt", "ayt", "plan", "planner", "subjects", "learning", "topic-map", "questions", "mixed-quiz", "wrongbook", "exams", "learning-hub"];
    private static readonly string[] ContentKeys = ["course-center", "resource-catalog"];
    private static readonly string[] GrowthKeys = ["analytics", "history", "achievements", "focus", "ai", "mind"];
    private static readonly string[] OtherKeys = ["english", "coding", "library", "downloads", "notes", "reading", "sorbil", "help"];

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
        RebuildShellMenuSections();
    }

    private void RebuildShellMenuSections()
    {
        FillShell(ShellPrimaryNavItems, ["dashboard", "classic-dashboard", "explore", "my-courses"]);
        FillShell(ShellExamNavItems, ["yks", "tyt", "ayt", "exams", "mixed-quiz", "wrongbook"]);
        FillShell(ShellLearningNavItems, ["english", "coding", "resource-catalog", "downloads", "notes"]);
        FillShell(ShellAiNavItems, ["ai"]);
        FillShell(ShellGrowthNavItems, ["analytics", "history", "plan"]);

        var legacyKeys = new List<string>
        {
            "planner", "subjects", "learning", "topic-map", "questions", "mixed-quiz",
            "course-center", "library", "downloads", "reading", "achievements", "focus", "mind"
        };
        if (_sorbil is not null) legacyKeys.Add("sorbil");
        FillShell(LegacyToolItems, [.. legacyKeys]);
        OnPropertyChanged(nameof(HasLegacyTools));
    }

    private static void FillShell(ObservableCollection<NavigationItem> target, string[] keys)
    {
        target.Clear();
        foreach (var key in keys) target.Add(CreateNavItem(key));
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
        "dashboard" => new(key, "Ana Sayfa", "\uE80F"),
        "classic-dashboard" => new(key, "Genel Bakış", "\uE80F"),
        "explore" => new(key, "Keşfet", "\uE8B7"),
        "my-courses" => new(key, "Eğitimlerim", "\uE8F1"),
        "yks" => new(key, "YKS Merkezi", "\uE9D5"),
        "tyt" => new(key, "TYT", "\uE9D5"),
        "ayt" => new(key, "AYT", "\uE9D5"),
        "history" => new(key, "Öğrenme Geçmişim", "\uE81C"),
        "plan" => new(key, "Haftalık Plan", "\uE8FD"),
        "ai" => new(key, "Billy AI Öğretmen", "\uE99A"),
        "library" => new(key, "Kütüphanem", "\uE8F1"),
        "downloads" => new(key, "İndirme Geçmişi", "\uE896"),
        "mixed-quiz" => new(key, "Karma Test", "\uE897"),
        "notes" => new(key, "Notlarım", "\uE70B"),
        "reading" => new(key, "Okuma Takibi", "\uE736"),
        "mind" => new(key, "Zihin Antrenmanı", "\uE945"),
        "settings" => new(key, "Ayarlar", "\uE713"),
        "help" => new(key, "Yardım", "\uE897"),
        "planner" => new(key, "Çalışma Planım", "\uE787"),
        "subjects" => new(key, "Derslerim", "\uE7BE"),
        "learning" => new(key, "Dersler ve Konular", "\uE82D"),
        "topic-map" => new(key, "Konu Eşleştirme", "\uE8AB"),
        "questions" => new(key, "Soru Merkezi", "\uE897"),
        "wrongbook" => new(key, "Yanlışlarım", "\uE7BA"),
        "exams" => new(key, "Denemelerim", "\uE9D5"),
        "english" => new(key, "İngilizce", "\uE774"),
        "coding" => new(key, "Yazılım Akademisi", "\uE943"),
        "learning-hub" => new(key, "İçerik Merkezi", "\uE8B7"),
        "course-center" => new(key, "Ders Merkezi", "\uE7BE"),
        "resource-catalog" => new(key, "Kaynaklarım", "\uE8FD"),
        "sorbil" => new(key, "Sorbil Merkezi", "\uE821"),
        "analytics" => new(key, "İlerlemem", "\uE9D2"),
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

    private void CaptureLessonCatalog()
    {
        // Aynı ders içinde konu değiştirirken kaynak katalog korunur.
        if (CurrentPageKey is "learning-hub" or "lesson" or "lesson-back") return;
        _lessonCatalog = CurrentPageKey is "yks-course-detail" or "yks" or "tyt" or "ayt"
            ? _yksCatalog
            : _catalog;
    }

    private async Task OpenLessonDetailAsync()
    {
        // "Back to Course": LoadAsync/SelectTrackForDetailAsync await'ları
        // sırasında kullanıcı busy iken sayfadan çıktıysa course-detail
        // navigasyonunu zorlamasın; generation değiştiğinde vazgeç.
        var generation = _navigationGeneration;
        var catalog = _lessonCatalog;
        _detailCatalog = catalog;
        var trackKey = _learning.SelectedTrack?.Key;
        if (string.IsNullOrWhiteSpace(trackKey))
        {
            await NavigateAsync(ReferenceEquals(catalog, _yksCatalog) ? "yks" : "explore");
            return;
        }

        await catalog.LoadAsync();
        if (generation != _navigationGeneration) return;
        var track = catalog.Tracks.FirstOrDefault(item => item.Key == trackKey);
        if (track is null)
        {
            await NavigateAsync(ReferenceEquals(catalog, _yksCatalog) ? "yks" : "explore");
            return;
        }

        // Bu seçim detay sayfasını hazırlar; TrackOpened ile navigasyonu
        // yinelemez. Önbellekteki view'ın DataContext'i her geçişte yenilenir.
        await catalog.SelectTrackForDetailAsync(track);
        if (generation != _navigationGeneration) return;
        await NavigateAsync(ReferenceEquals(catalog, _yksCatalog) ? "yks-course-detail" : "course-detail");
    }

    /// <summary>
    /// Faz 27: vadesi gelen hatırlatmaları tarar ve yeni olanları bildirim
    /// şeridine taşır (öncelik sırası korunur). Aynı vade oturumda yalnız bir
    /// kez duyurulur: erteleme yeni vade yaratır, onaylama sonraki gün yeniden
    /// çağırır. Dönen değer bu kontrolde duyurulan hatırlatma sayısıdır;
    /// pencere yanıp sönmesi MainWindow tarafında bu sayıya bakılır.
    /// </summary>
    public async Task<int> CheckDueRemindersAsync(DateTime? now = null)
    {
        var moment = now ?? DateTime.Now;
        IReadOnlyList<Reminder> due;
        try
        {
            due = await _reminderService.GetDueNowAsync(moment);
        }
        catch (Exception exception)
        {
            await _entities.LogErrorAsync(exception.ToString(), "MainViewModel.CheckDueRemindersAsync");
            return 0;
        }

        var notified = 0;
        Reminder? banner = null;
        foreach (var reminder in due)
        {
            // Vade kimliği: erteleme varsa erteleme anı, tekrarlıysa gün,
            // 'once' için tek seferlik pusu. Duyurulmuşsa atla.
            var slot = reminder.SnoozedUntil
                ?? (reminder.ScheduleKind == ReminderScheduleKinds.Once
                    ? "once"
                    : moment.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            if (_notifiedReminderSlots.TryGetValue(reminder.Id, out var seen) && seen == slot)
            {
                continue;
            }
            _notifiedReminderSlots[reminder.Id] = slot;
            notified++;
            // GetDueNowAsync öncelik (high → normal → low) sırası döndürür.
            banner ??= reminder;
        }

        if (banner is null || notified == 0) return notified;

        _bannerReminder = banner;
        ReminderBannerTitle = $"HATIRLATMA · {banner.RemindAt}";
        ReminderBannerMessage = string.IsNullOrWhiteSpace(banner.Description)
            ? banner.Title
            : $"{banner.Title} — {banner.Description}";
        ReminderBannerVisible = true;
        return notified;
    }

    /// <summary>Şeridi kapatır; vade bugünkü kaldığı için yeniden duyurulmaz.</summary>
    [RelayCommand]
    private void DismissReminderBanner()
    {
        ReminderBannerVisible = false;
        _bannerReminder = null;
    }

    /// <summary>Hatırlatmayı 10 dakika erteler; yeni vade gelince şerit yeniden çıkar.</summary>
    [RelayCommand]
    private async Task SnoozeReminderBannerAsync()
    {
        var reminder = _bannerReminder;
        ReminderBannerVisible = false;
        _bannerReminder = null;
        if (reminder is null) return;
        try
        {
            await _reminderService.SnoozeAsync(reminder.Id, DateTime.Now, 10);
        }
        catch (Exception exception)
        {
            await _entities.LogErrorAsync(exception.ToString(), "MainViewModel.SnoozeReminderBannerAsync");
        }
    }

    /// <summary>Şeritten Odak &amp; Hatırlatmalar panelindeki hatırlatmalar sekmesine gider.</summary>
    [RelayCommand]
    private async Task OpenReminderBannerAsync()
    {
        ReminderBannerVisible = false;
        _bannerReminder = null;
        _focus.SwitchTabCommand.Execute("reminders");
        await NavigateAsync("focus");
    }

    [RelayCommand]
    private async Task NavigateAsync(string? pageKey)
    {
        var key = pageKey?.Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(key)) return;

        // Sayfa değişimi, katalogda bekleyen TrackOpened navigasyonunu iptal
        // eder: geciken seçim tamamlandığında kullanıcı başka sayfadayken
        // course-detail navigasyonu zorlanmasın. Aynı sayaç geciken async
        // akışlar için generation guard görevi görür.
        _navigationGeneration++;
        _catalog.CancelPendingTrackOpened();
        _yksCatalog.CancelPendingTrackOpened();

        // Sayfadan çıkarken arka planda çalışmaya devam eden zamanlayıcıları durdur;
        // VM kalıcı olduğu için playback aksi halde görünmez biçimde ilerler.
        if (key != "coding") _softwareLab.StopPlayback();

        if (key == "dashboard")
        {
            CurrentPageTitle = "Ana Sayfa";
            CurrentPageKey = "dashboard";
            CurrentPage = _homeView ??= new LearningHomeView { DataContext = _home };
            await _home.LoadAsync();
            await RefreshRecommendationAsync();
            return;
        }

        // Eski dashboard yalnızca uyumluluk anahtarıdır; yeni uygulama açılışında
        // ve menüde varsayılan olarak öğrenme platformu ana sayfası kullanılır.
        if (key == "classic-dashboard")
        {
            CurrentPageTitle = "Genel Bakış";
            CurrentPageKey = key;
            CurrentPage = _dashboard;
            await _dashboard.LoadAsync();
            return;
        }

        if (key == "lesson-back")
        {
            await OpenLessonDetailAsync();
            return;
        }

        if (key == "my-courses")
        {
            _catalog.SearchText = "";
            _catalog.SelectedCategory = "Tümü";
            _catalog.ExamTypeFilter = "Tümü";
            _catalog.SortOption = "Başladıklarım";
            _catalog.ReturnNavigationKey = "my-courses";
            CurrentPageTitle = "Eğitimlerim";
            CurrentPageKey = key;
            var myCoursesView = _catalogView ??= new CourseCatalogView { DataContext = _catalog };
            myCoursesView.HeaderTitle = "Eğitimlerim";
            myCoursesView.HeaderDescription = "Başladığın eğitimleri ve kaldığın konuları tek yerden devam ettir.";
            myCoursesView.ShowYksActions = false;
            CurrentPage = myCoursesView;
            await _catalog.LoadAsync();
            return;
        }

        if (key == "explore")
        {
            _catalog.ExamTypeFilter = "Tümü";
            _catalog.SortOption = "Varsayılan";
            _catalog.ReturnNavigationKey = "explore";
            CurrentPageTitle = "Eğitimleri Keşfet";
            CurrentPageKey = key;
            var catalogView = _catalogView ??= new CourseCatalogView { DataContext = _catalog };
            catalogView.HeaderTitle = "Eğitimleri Keşfet";
            catalogView.HeaderDescription = "İlgi alanlarına ve hedeflerine uygun eğitimleri keşfet.";
            catalogView.ShowYksActions = false;
            CurrentPage = catalogView;
            await _catalog.LoadAsync();
            return;
        }

        if (key is "course-detail" or "yks-course-detail")
        {
            CurrentPageTitle = key == "yks-course-detail" ? "YKS Eğitim Detayı" : "Eğitim Detayı";
            CurrentPageKey = key;
            var detailView = key == "yks-course-detail"
                ? _yksCourseDetailView ??= new CourseDetailView()
                : _courseDetailView ??= new CourseDetailView();
            detailView.DataContext = _detailCatalog;
            CurrentPage = detailView;
            return;
        }

        if (key == "lesson")
        {
            CaptureLessonCatalog();
            CurrentPageTitle = "Ders";
            CurrentPageKey = "learning-hub";
            CurrentPage = _lessonView ??= new LessonView { DataContext = _lesson };
            await _learning.LoadAsync();
            return;
        }

        if (key is "yks" or "tyt" or "ayt")
        {
            var examLabel = key.ToUpperInvariant();
            var pageTitle = key == "yks" ? "YKS Hazırlık Merkezi" : examLabel + " Merkezi";
            _yksCatalog.SetExamFilter(key == "yks" ? "YKS" : examLabel);
            CurrentPageTitle = pageTitle;
            CurrentPageKey = key;
            if (_yksCatalogView is null)
            {
                _yksCatalogView = new CourseCatalogView
                {
                    DataContext = _yksCatalog,
                    HeaderTitle = pageTitle,
                    HeaderDescription = "TYT ve AYT konu rotaları, denemeler ve yanlış defteri aynı hazırlık alanında.",
                    ShowYksActions = true
                };
            }
            else
            {
                _yksCatalogView.HeaderTitle = pageTitle;
            }
            CurrentPage = _yksCatalogView;
            await _yksCatalog.LoadAsync();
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

        if (key == "downloads")
        {
            CurrentPageTitle = "İndirme Geçmişi";
            CurrentPageKey = key;
            CurrentPage = _downloadsView ??= new DownloadsView { DataContext = _downloads };
            await _downloads.LoadCommand.ExecuteAsync(null);
            return;
        }

        if (key == "mixed-quiz")
        {
            CurrentPageTitle = "Karma Test";
            CurrentPageKey = key;
            CurrentPage = _mixedQuizView ??= new MixedQuizView { DataContext = _mixedQuiz };
            await _mixedQuiz.LoadSetupCommand.ExecuteAsync(null);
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
            case "search":
                CurrentPageTitle = "Genel Arama";
                CurrentPageKey = key;
                CurrentPage = _searchView ??= new SearchView { DataContext = _globalSearch };
                await _globalSearch.SearchAsync();
                break;
            case "history":
                CurrentPageTitle = "Öğrenme Geçmişim";
                CurrentPageKey = key;
                CurrentPage = _analyticsView ??= new AnalyticsView { DataContext = _analytics };
                await _analytics.SwitchTabCommand.ExecuteAsync("history");
                break;
            case "analytics":
                CurrentPageTitle = "Gelişim Analizi";
                CurrentPageKey = key;
                CurrentPage = _analyticsView ??= new AnalyticsView { DataContext = _analytics };
                await _analytics.SwitchTabCommand.ExecuteAsync("analysis");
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
                CurrentPageTitle = "Billy AI Öğretmen";
                CurrentPageKey = key;
                CurrentPage = _billyView ??= new BillyView { DataContext = _aiTutor };
                await _aiTutor.LoadHistoryAsync();
                break;
            case "classic-ai":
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
                CaptureLessonCatalog();
                CurrentPageTitle = "Ders";
                CurrentPageKey = key;
                CurrentPage = _lessonView ??= new LessonView { DataContext = _lesson };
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
            case "tools":
                CurrentPageTitle = "Tüm araçlar";
                CurrentPageKey = key;
                CurrentPage = _toolsView ??= new ToolsView { DataContext = this };
                break;
            case "help":
                CurrentPageTitle = "Yardım";
                CurrentPageKey = key;
                CurrentPage = _helpView ??= new HelpView { DataContext = _help };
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

    private async void OnNavigateRequested(string? pageKey)
    {
        try { await NavigateAsync(pageKey); }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.navigation", "Sayfa açılamadı."); }
    }

    private async void OnOpenLessonRequested(string trackKey, string? topicKey)
    {
        try
        {
            _learning.PendingTrackKey = trackKey;
            _learning.PendingTopicKey = topicKey;
            await NavigateAsync("lesson");
        }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.lesson", "Ders açılamadı."); }
    }

    private async void OnHomeCourseRequested(ContentTrackItem track)
    {
        try
        {
            _detailCatalog = _catalog;
            _catalog.ReturnNavigationKey = "dashboard";
            await _catalog.OpenTrackAsync(track);
        }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.course", "Eğitim detayı açılamadı."); }
    }

    private async void OnCatalogTrackOpened(ContentTrackItem track)
    {
        try
        {
            // Geciken TrackOpened: kullanıcı katalog sayfasından (veya
            // dashboard'tan) ayrıldıysa course-detail navigasyonunu zorlamasın.
            if (CurrentPageKey is not ("explore" or "my-courses" or "dashboard")) return;
            _detailCatalog = _catalog;
            await NavigateAsync("course-detail");
        }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.catalog", "Eğitim detayı açılamadı."); }
    }

    private async void OnYksCatalogTrackOpened(ContentTrackItem track)
    {
        try
        {
            // Geciken TrackOpened: kullanıcı YKS kataloğundan çıktıysa
            // course-detail navigasyonunu zorlamasın.
            if (CurrentPageKey is not ("yks" or "tyt" or "ayt")) return;
            _detailCatalog = _yksCatalog;
            await NavigateAsync("yks-course-detail");
        }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.yks-catalog", "YKS eğitim detayı açılamadı."); }
    }

    private async void OnHomeCategoryRequested(string categoryKey)
    {
        try
        {
            _catalog.SetCategoryByKey(categoryKey);
            await NavigateAsync("explore");
        }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.category", "Kategori açılamadı."); }
    }

    private void OnLessonBillyRequested(string? topicKey) => OnBillyRequested(topicKey, null);

    private async void OnBillyRequested(string? topicKey, string? prompt)
    {
        try
        {
            await NavigateAsync("ai");
            if (!string.IsNullOrWhiteSpace(topicKey)) await _aiTutor.SetTopicContextAsync(topicKey);
            if (!string.IsNullOrWhiteSpace(prompt)) _aiTutor.Prompt = prompt;
        }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.billy", "Billy açılamadı."); }
    }

    private async void OnSearchResultRequested(SearchResultItem result)
    {
        try
        {
            switch (result.NavigationKey)
            {
                case "lesson":
                    _learning.PendingTrackKey = result.TrackKey;
                    _learning.PendingTopicKey = result.TopicKey;
                    await NavigateAsync("lesson");
                    break;
                case "explore":
                    _detailCatalog = _catalog;
                    _catalog.ReturnNavigationKey = "explore";
                    if (!string.IsNullOrWhiteSpace(result.TrackKey))
                    {
                        await _catalog.LoadAsync();
                        var track = _catalog.Tracks.FirstOrDefault(item => item.Key == result.TrackKey);
                        if (track is not null)
                        {
                            // 'search' sayfasındayken TrackOpened guard'lanır;
                            // detay navigasyonunu açıkça yap.
                            await _catalog.SelectTrackForDetailAsync(track);
                            await NavigateAsync("course-detail");
                            break;
                        }
                    }
                    _catalog.SearchText = result.Title;
                    await NavigateAsync("explore");
                    break;
                case "resource-catalog":
                    await NavigateAsync("resource-catalog");
                    if (result.ItemId is { } resourceId)
                    {
                        await _resourceCatalog.OpenResourceByIdAsync(resourceId);
                    }
                    else
                    {
                        _resourceCatalog.SearchText = result.Title;
                        await _resourceCatalog.LoadAsync();
                    }
                    break;
                case "notes":
                    _notes.SearchText = result.ItemId is null ? result.Title : "";
                    await NavigateAsync("notes");
                    if (result.ItemId is { } noteId)
                        _notes.SelectedItem = _notes.Items.FirstOrDefault(item => item.Id == noteId);
                    break;
                case "questions":
                    await NavigateAsync("questions");
                    if (result.ItemId is { } questionId && _modules.TryGetValue("questions", out var questionModule))
                        questionModule.SelectItemById(questionId);
                    break;
                case "history":
                    if (!string.IsNullOrWhiteSpace(result.TopicKey))
                    {
                        _learning.PendingTrackKey = null;
                        _learning.PendingTopicKey = result.TopicKey;
                        await NavigateAsync("lesson");
                    }
                    else
                    {
                        // Topic_key olmayan etkinliklerde genel arama kimliği
                        // geçmiş sekmesindeki gerçek kayıt deep-link'idir.
                        _analytics.HistoryActivityId = result.ItemId;
                        await NavigateAsync("history");
                    }
                    break;
                default:
                    await NavigateAsync("explore");
                    break;
            }
        }
        catch (Exception ex) { await _errors.ReportAsync(ex, "main.search-result", "Arama sonucu açılamadı."); }
    }
}
