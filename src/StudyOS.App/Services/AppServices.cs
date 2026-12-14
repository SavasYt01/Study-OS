using StudyOS.App.Data;
using StudyOS.App.Services.Learning;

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
        WindowPreferences = new WindowPreferencesService(context);
        StudentContext = new StudentContextService(Entities, Errors);
        LearningHistory = new LearningHistoryService(Entities);
        LearningActivity = new LearningActivityService(Entities);
        LearningProjection = new LearningProjectionService(Entities);
        Teaching = new TeachingSessionService(Entities);
        DailyEnglish = new DailyEnglishLessonService(Entities);
        EnglishListening = new EnglishListeningService(Entities);
        ReviewScheduler = new ReviewScheduler();
        Plans = new StudyPlanService(Entities);
    }

    public DatabaseContext Context { get; }

    /// <summary>Tüm modüllerin paylaştığı parametreli SQLite erişim katmanı.</summary>
    public EntityRepository Entities { get; }

    public IStudentProfileRepository Profiles { get; }

    /// <summary>Merkezi hata raporlama; sessiz catch'lerin yerini alır.</summary>
    public IErrorReporter Errors { get; }

    public OnboardingService Onboarding { get; }

    public BackupService Backup { get; }

    public WindowPreferencesService WindowPreferences { get; }

    public IStudentContextService StudentContext { get; }

    public ILearningHistoryService LearningHistory { get; }

    /// <summary>Faz 2: tüm akademilerin yazdığı birleşik etkinlik akışı.</summary>
    public LearningActivityService LearningActivity { get; }

    /// <summary>Faz 2: tekrar kuyruğu ve konu ustalığı için tek okuma noktası.</summary>
    public LearningProjectionService LearningProjection { get; }

    /// <summary>Faz 3: rehberli AI öğretim oturumları.</summary>
    public TeachingSessionService Teaching { get; }

    /// <summary>Faz 5: İngilizce A1 günlük ders akışı.</summary>
    public DailyEnglishLessonService DailyEnglish { get; }

    /// <summary>Faz 6: çevrimdışı dinleme alıştırmaları.</summary>
    public EnglishListeningService EnglishListening { get; }

    public IReviewScheduler ReviewScheduler { get; }

    public IPlanSummaryService Plans { get; }

    /// <summary>Veritabanı hazır olduktan sonra tek çağrıyla tüm servis grafiğini kurar.</summary>
    public static AppServices Create(DatabaseContext context) => new(context);
}
