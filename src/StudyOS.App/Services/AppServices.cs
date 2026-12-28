using StudyOS.App.Data;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using StudyOS.App.Services.Planning;

namespace StudyOS.App.Services;

/// <summary>
/// Uygulamanın tek kompozisyon kökü. Servislerin nerede ve hangi yaşam süresiyle
/// oluşturulduğu burada tanımlanır; ViewModel'ler artık ihtiyaç duydukları
/// bağımlılıkları buradan alabilir.
///
/// Faz 1 kapsamında <c>Microsoft.Extensions.DependencyInjection</c> gibi ek bir
/// NuGet bağımlılığı eklenmedi (çevrimdışı kurulum ve mevcut test düzenini
/// bozmamak için). Bu sınıf, aynı işlevi gören açık bir fabrika köküdür.
/// </summary>
public sealed class AppServices
{
    public AppServices(DatabaseContext context, IStudentProfileRepository? profiles = null)
    {
        Context = context;
        Entities = new EntityRepository(context);
        Profiles = profiles ?? new StudentProfileRepository(context);
        Errors = new AppErrorReporter(Entities);
        Onboarding = new OnboardingService(Profiles);
        Backup = new BackupService(context);
        AutomaticBackup = new AutomaticBackupService(Backup, errors: Errors);
        WindowPreferences = new WindowPreferencesService(context);
        StudentContext = new StudentContextService(Entities, Errors);
        LearningHistory = new LearningHistoryService(Entities);
        LearningActivity = new LearningActivityService(Entities);
        LearningProjection = new LearningProjectionService(Entities);
        EducationContent = new EducationContentService(Entities);
        AcademicCoach = new AcademicCoachService(Entities);
        ExamAnalytics = new ExamAnalyticsService(Entities);
        MaterialStudy = new MaterialStudyService();
        MaterialReview = new MaterialReviewService(Entities);
        Missions = new MissionService(Entities);
        Achievements = new AchievementService(Entities);
        StudentMemory = new StudentMemoryService(Entities);
        StudyPlans = new StudyPlanService(Entities);
        Export = new ExportService(Entities);
        SmartPlan = new SmartPlanService(Entities, EducationContent, StudyPlans);
        Teaching = new TeachingSessionService(Entities);
        DailyEnglish = new DailyEnglishLessonService(Entities);
        EnglishListening = new EnglishListeningService(Entities);
        ReviewScheduler = new ReviewScheduler();
        Plans = new StudyPlanService(Entities);
        SourceCatalog = new EducationSourceCatalogService(Entities);
        SourceDrafts = SourceMaterialDraftService.CreateConfigured(Entities);
        ExternalLearning = new ExternalLearningService(Entities);
        Sorbil = new SorbilIntegrationService(ExternalLearning);
        SourceProviders = new EducationSourceProviderRegistry(Entities);
        SourceProviders.Register(new LinkOnlyEducationSourceProvider(
            "local-education-catalog", "Study OS Eğitim Katalogu",
            EducationContentCatalog.Resources.Select(resource => new SourceSearchItem(
                resource.Key, resource.Title, resource.Url, resource.Description,
                ProviderId: "local-education-catalog", ProviderName: resource.Provider,
                Subject: resource.Subject, Topic: resource.Topic, Level: resource.CefrLevel,
                Capabilities: SourceCapabilities.LinkOnly | SourceCapabilities.MetadataOnly,
                ResourceType: resource.ResourceType, LicenseType: resource.LicenseType,
                LicenseUrl: null, Attribution: resource.Attribution, IsOfficial: resource.IsOfficial,
                Language: resource.Language, ExamType: resource.ExamType,
                AccessType: resource.AccessType, RequiresLogin: resource.RequiresLogin))));
        // P22-02: resmî sağlayıcılar. Microsoft Learn Catalog API Microsoft Entra
        // kimliği gerektirdiği için yalnızca resmî bağlantılar listelenir;
        // freeCodeCamp yalnızca doğrulanmış GraphQL metaverisi sağlar;
        // YazBel CC BY-NC-SA lisansı nedeniyle yalnızca depo bağlantısı verir.
        SourceProviders.Register(new LinkOnlyEducationSourceProvider(
            "microsoft-learn", "Microsoft Learn (resmî bağlantılar)",
            [
                new SourceSearchItem("ms-learn-dotnet-tr", "Microsoft .NET ve C# Belgeleri (Türkçe)",
                    "https://learn.microsoft.com/tr-tr/dotnet/",
                    Description: "Resmî .NET/C# belge portalı. Catalog API Microsoft Entra kimliği gerektirir; Study OS yalnızca resmî bağlantı sunar.",
                    Subject: "Yazılım", Topic: "C# / .NET",
                    Capabilities: SourceCapabilities.LinkOnly | SourceCapabilities.MetadataOnly,
                    ResourceType: "Documentation", LicenseType: "Microsoft Learn kullanım koşulları",
                    Attribution: "Microsoft", IsOfficial: true, Language: "tr", ExamType: "Yazılım", AccessType: "Free"),
                new SourceSearchItem("ms-learn-csharp-path", "C# ile Kodlamaya Giriş (öğrenme yolu)",
                    "https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-1/",
                    Description: "C# söz dizimi ve temel programlama için resmî ücretsiz öğrenme yolu (İngilizce).",
                    Subject: "Yazılım", Topic: "C#",
                    Capabilities: SourceCapabilities.LinkOnly | SourceCapabilities.MetadataOnly,
                    ResourceType: "Lesson", LicenseType: "Microsoft Learn kullanım koşulları",
                    Attribution: "Microsoft Learn", IsOfficial: true, Language: "en", ExamType: "Yazılım", AccessType: "Free"),
                new SourceSearchItem("ms-learn-training-tr", "Microsoft Learn – Eğitim Kataloğu (Türkçe)",
                    "https://learn.microsoft.com/tr-tr/training/",
                    Description: "Microsoft resmî eğitim kataloğu; öğrenme yolları ve modüller.",
                    Subject: "Yazılım", Topic: "",
                    Capabilities: SourceCapabilities.LinkOnly | SourceCapabilities.MetadataOnly,
                    ResourceType: "Catalog", LicenseType: "Microsoft Learn kullanım koşulları",
                    Attribution: "Microsoft", IsOfficial: true, Language: "tr", ExamType: "Yazılım", AccessType: "Free")
            ]));
        SourceProviders.Register(new LinkOnlyEducationSourceProvider(
            "yazbel", "YazBel Python Belgeleri (yalnızca bağlantı)",
            [
                new SourceSearchItem("yazbel-python-repo", "YazBel Python Belgeleri (GitHub)",
                    "https://github.com/yazbel/python",
                    Description: "Kapsamlı Türkçe Python belgelendirmesi. Lisans CC BY-NC-SA 3.0: Study OS içinde yeniden dağıtılmaz, yalnızca resmî depo bağlantısı açılır.",
                    Subject: "Yazılım", Topic: "Python", Capabilities: SourceCapabilities.LinkOnly,
                    ResourceType: "Documentation", LicenseType: "CC BY-NC-SA 3.0",
                    LicenseUrl: "https://creativecommons.org/licenses/by-nc-sa/3.0/",
                    Attribution: "YazBel", IsOfficial: true, Language: "tr", ExamType: "Yazılım", AccessType: "Free")
            ]));
        SourceProviders.Register(new FreeCodeCampCurriculumProvider());
        SourceProviders.Register(new SorbilCourseProvider(Sorbil));
    }

    public DatabaseContext Context { get; }

    /// <summary>Tüm modüllerin paylaştığı parametreli SQLite erişim katmanı.</summary>
    public EntityRepository Entities { get; }

    public IStudentProfileRepository Profiles { get; }

    /// <summary>Merkezi hata raporlama; sessiz catch'lerin yerini alır.</summary>
    public IErrorReporter Errors { get; }

    public OnboardingService Onboarding { get; }

    public BackupService Backup { get; }

    public AutomaticBackupService AutomaticBackup { get; }

    public WindowPreferencesService WindowPreferences { get; }

    public IStudentContextService StudentContext { get; }

    public ILearningHistoryService LearningHistory { get; }

    /// <summary>Faz 2: tüm akademilerin yazdığı birleşik etkinlik akışı.</summary>
    public LearningActivityService LearningActivity { get; }

    /// <summary>Faz 2: tekrar kuyruğu ve konu ustalığı için tek okuma noktası.</summary>
    public LearningProjectionService LearningProjection { get; }

    // P1-03: ViewModel'lerin kendi `new` ile oluşturduğu servislerin tek merkezi.
    public EducationContentService EducationContent { get; }

    public AcademicCoachService AcademicCoach { get; }

    public ExamAnalyticsService ExamAnalytics { get; }

    public MaterialStudyService MaterialStudy { get; }

    public MaterialReviewService MaterialReview { get; }

    public MissionService Missions { get; }

    public AchievementService Achievements { get; }

    public StudentMemoryService StudentMemory { get; }

    public StudyPlanService StudyPlans { get; }

    public ExportService Export { get; }

    public SmartPlanService SmartPlan { get; }

    /// <summary>Faz 3: rehberli AI öğretim oturumları.</summary>
    public TeachingSessionService Teaching { get; }

    /// <summary>Faz 5: İngilizce A1 günlük ders akışı.</summary>
    public DailyEnglishLessonService DailyEnglish { get; }

    /// <summary>Faz 6: çevrimdışı dinleme alıştırmaları.</summary>
    public EnglishListeningService EnglishListening { get; }

    public IReviewScheduler ReviewScheduler { get; }

    public IPlanSummaryService Plans { get; }

    /// <summary>P22-01 kaynak sağlayıcı registry'si.</summary>
    public EducationSourceProviderRegistry SourceProviders { get; }

    /// <summary>Harici eğitim sağlayıcıları için genel kurs/etkinlik/eşleştirme servisi (v38).</summary>
    public ExternalLearningService ExternalLearning { get; }

    /// <summary>Sorbil Premium entegrasyonu facade'i; manuel kayıt, resmî API senkronizasyonu yoktur.</summary>
    public SorbilIntegrationService Sorbil { get; }

    /// <summary>P22-01 kaynak metadata ve duplicate kontrolü.</summary>
    public EducationSourceCatalogService SourceCatalog { get; }

    /// <summary>P22-01 kaynak → taslak → onay servis grafiği.</summary>
    public SourceMaterialDraftService SourceDrafts { get; }

    /// <summary>Veritabanı hazır olduktan sonra tek çağrıyla tüm servis grafiğini kurar.</summary>
    public static AppServices Create(DatabaseContext context) => new(context);
}
