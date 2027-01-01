using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly IStudentProfileRepository _profiles;
    private readonly BackupService _backupService;
    private readonly ExportService? _export;
    private readonly IDeleteConfirmation _confirmation;
    private readonly EntityRepository? _repository;
    private readonly Func<string, Task<IAiTutorProvider>>? _providerFactory;

    public SettingsViewModel(
        IStudentProfileRepository profiles,
        BackupService backupService,
        IDeleteConfirmation? confirmation = null,
        ExportService? exportService = null,
        EntityRepository? repository = null,
        Func<string, Task<IAiTutorProvider>>? providerFactory = null)
    {
        _profiles = profiles;
        _backupService = backupService;
        _export = exportService;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
        _repository = repository;
        _providerFactory = providerFactory;
        AiProviderOptions = [AiProviderGroq, AiProviderGemini, AiProviderAuto, AiProviderOffline];

    }

    [ObservableProperty] private string summary = "Profil yükleniyor…";
    [ObservableProperty] private string profileActionLabel = "Profili düzenle";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    [ObservableProperty] private string? lastBackupPath;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string exportDirectory = "";

    public bool CanInteract => !IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanInteract));
        LoadCommand.NotifyCanExecuteChanged();
        BackupCommand.NotifyCanExecuteChanged();
        FullBackupCommand.NotifyCanExecuteChanged();
        RestoreCommand.NotifyCanExecuteChanged();
    }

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
        }
        finally
        {
            IsBusy = false;
        }
    }

    public string AppVersion => AppVersionInfo.Current;
    public string DatabasePath => DatabaseInitializer.DatabasePath;

    // ---- Yapay Zekâ ve Kaynaklar bölümü --------------------------------
    private const string AiProviderOffline = "Çevrimdışı öğretmen";
    private const string AiProviderExternal = "Harici sağlayıcı";
    private const string AiProviderGroq = "Groq";
    private const string AiProviderGemini = "Gemini";
    private const string AiProviderAuto = "Otomatik (onaylı)";

    public IReadOnlyList<string> AiProviderOptions { get; }
    public IReadOnlyList<string> CloudProviderOptions { get; } = [AiProviderGroq, AiProviderGemini];
    [ObservableProperty] private string aiProvider = AiProviderOffline;
    [ObservableProperty] private string externalEndpoint = "";
    [ObservableProperty] private string externalModel = "";
    [ObservableProperty] private string newApiKey = "";
    [ObservableProperty] private string newYouTubeApiKey = "";
    [ObservableProperty] private string apiKeyStatus = "";
    [ObservableProperty] private string groqModel = "";
    [ObservableProperty] private string newGroqApiKey = "";
    [ObservableProperty] private string groqKeyStatus = "";
    [ObservableProperty] private string geminiModel = "";
    [ObservableProperty] private string newGeminiApiKey = "";
    [ObservableProperty] private string geminiKeyStatus = "";
    [ObservableProperty] private string secondaryProvider = AiProviderGemini;
    [ObservableProperty] private bool failoverEnabled;
    [ObservableProperty] private bool crossProviderConsent;
    [ObservableProperty] private bool shareLearningContext;
    /// <summary>
    /// Gemini için AYRI gizlilik onayı. Groq'dan ve çapraz sağlayıcı
    /// onayından bağımsızdır; bu onay olmadan Gemini API anahtarı
    /// etkinleştirilemez (birincil sağlayıcı seçimi ve bağlantı testi
    /// engellenir, anahtarsız/izinsiz otomatik geçiş açılmaz).
    /// </summary>
    [ObservableProperty] private bool geminiPrivacyConsent;
    [ObservableProperty] private string usageSummary = "";

    /// <summary>Gemini ayrı gizlilik onayı anahtarı; AiProviderPreference ile paylaşılır.</summary>
    private const string GeminiPrivacyConsentKey = AiProviderPreference.GeminiPrivacyConsentKey;

    private string SecondaryProviderKind => SecondaryProvider switch
    {
        AiProviderGroq => GroqTutorProvider.KindName,
        _ => GeminiTutorProvider.KindName
    };

    private string SelectedAiKind => AiProvider switch
    {
        AiProviderExternal => ExternalTutorProvider.KindName,
        AiProviderGroq => GroqTutorProvider.KindName,
        AiProviderGemini => GeminiTutorProvider.KindName,
        AiProviderAuto => AutoTutorProvider.KindName,
        _ => OfflineTutorProvider.KindName
    };

    /// <summary>
    /// Öğretmen sağlayıcısını kaydeder. Harici sağlayıcı için girilen API
    /// anahtarı DPAPI ile şifrelenip saklanır; giriş alanı temizlenir ve
    /// düz metin olarak hiçbir yere yazılmaz.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SaveAiSettingsAsync() => RunGuardedAsync(async () =>
    {
        if (_repository is null)
        {
            ErrorMessage = "Yapay zekâ ayarları için veritabanı kullanılamıyor.";
            return;
        }

        // Bulgu 2: Gemini birincil sağlayıcı olarak etkinleştirilemez (ayrı onay olmadan).
        if (IsGeminiPrimaryBlocked)
        {
            ErrorMessage = GeminiConsentRequiredMessage;
            return;
        }

        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.ProviderKey, SelectedAiKind);
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.ExternalEndpointKey, ExternalEndpoint.Trim());
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.ExternalModelKey, ExternalModel.Trim());

        if (!string.IsNullOrWhiteSpace(NewApiKey))
        {
            await AiSettingsStore.SetAsync(
                _repository, AiSettingsStore.ExternalKeyEncKey, AiSettingsStore.Protect(NewApiKey.Trim()));
            NewApiKey = string.Empty;
            ApiKeyStatus = "Harici API anahtarı şifreli olarak kaydedildi.";
        }

        StatusMessage = "Yapay zekâ ayarları kaydedildi. Öğretmen ekranındaki 'Bağlantıyı test et' ile doğrulayabilirsin.";
    }, "Yapay zekâ ayarları kaydedilemedi");
    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SaveMultiCloudAiSettingsAsync() => RunGuardedAsync(async () =>
    {
        if (_repository is null)
        {
            ErrorMessage = "Bulut AI ayarları için veritabanı kullanılamıyor.";
            return;
        }

        // "API anahtarı alınmıyor" düzeltmesi: girilen anahtarlar ÖNCE
        // şifrelenip saklanır. Daha önce Gemini gizlilik onayı yokken tüm
        // kayıt (anahtarlar dahil) baştan iptal ediliyordu.
        if (!string.IsNullOrWhiteSpace(NewGroqApiKey))
        {
            await AiSettingsStore.SetAsync(_repository, AiSettingsStore.GroqKeyEncKey,
                AiSettingsStore.Protect(NewGroqApiKey.Trim()));
            NewGroqApiKey = string.Empty;
            GroqKeyStatus = "Groq API anahtarı şifreli olarak kaydedildi.";
        }
        if (!string.IsNullOrWhiteSpace(NewGeminiApiKey))
        {
            await AiSettingsStore.SetAsync(_repository, AiSettingsStore.GeminiKeyEncKey,
                AiSettingsStore.Protect(NewGeminiApiKey.Trim()));
            NewGeminiApiKey = string.Empty;
            GeminiKeyStatus = "Gemini API anahtarı şifreli olarak kaydedildi. Ücretsiz katman veri kullanım uyarısını oku.";
        }
        if (!string.IsNullOrWhiteSpace(GroqModel))
            await AiSettingsStore.SetAsync(_repository, AiSettingsStore.GroqModelKey, GroqModel.Trim());
        if (!string.IsNullOrWhiteSpace(GeminiModel))
            await AiSettingsStore.SetAsync(_repository, AiSettingsStore.GeminiModelKey, GeminiModel.Trim());

        // Bulgu 2: Gemini'nin etkinleştirilmesi ayrı gizlilik onayına bağlıdır.
        // Onay yoksa yalnızca SAĞLAYICI SEÇİMİ engellenir; anahtarlar kayıtlıdır.
        if (IsGeminiPrimaryBlocked)
        {
            ErrorMessage = GeminiConsentRequiredMessage;
            StatusMessage = "API anahtarları şifreli olarak kaydedildi; Gemini etkinleştirilemedi (ayrı gizlilik onayı gerekli).";
            return;
        }
        if (IsGeminiFailoverBlocked)
        {
            ErrorMessage = GeminiFailoverConsentRequiredMessage;
            StatusMessage = "API anahtarları şifreli olarak kaydedildi; Gemini otomatik geçişi etkinleştirilemedi (ayrı gizlilik onayı gerekli).";
            return;
        }

        var selected = SelectedAiKind;
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.ProviderKey, selected);
        var primaryKind = selected is GroqTutorProvider.KindName or GeminiTutorProvider.KindName
            ? selected
            : await AiProviderPreference.ResolvePrimaryCloudKindAsync(_repository);
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.PrimaryProviderKey, primaryKind);
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.SecondaryProviderKey, SecondaryProviderKind);
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.FailoverEnabledKey, FailoverEnabled ? "true" : "false");
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.CrossProviderConsentKey, CrossProviderConsent ? "true" : "false");
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.ShareLearningContextKey, ShareLearningContext ? "true" : "false");
        // Gemini'nin AYRI gizlilik onayı da kalıcı olarak saklanır.
        await AiSettingsStore.SetAsync(_repository, GeminiPrivacyConsentKey, GeminiPrivacyConsent ? "true" : "false");

        StatusMessage = "Bulut AI ayarları kaydedildi. Anahtarlar DPAPI ile şifreli saklanır.";
    }, "Bulut AI ayarları kaydedilemedi");

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task TestGroqConnectionAsync() => TestCloudConnectionAsync(GroqTutorProvider.KindName, "Groq");

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task TestGeminiConnectionAsync() => TestCloudConnectionAsync(GeminiTutorProvider.KindName, "Gemini");

    private async Task TestCloudConnectionAsync(string kind, string displayName)
    {
        await RunGuardedAsync(async () =>
        {
            if (_repository is null)
            {
                ErrorMessage = "Bağlantı testi için veritabanı kullanılamıyor.";
                return;
            }

            // "API anahtarı alınmıyor" düzeltmesi: kullanıcı alanı doldurup
            // doğrudan "Bağlantıyı test et"'e basıyordu; test kayıtlı (eski)
            // anahtara bakıyordu. Girilen anahtar önce şifrelenip saklanır.
            if (kind == GroqTutorProvider.KindName && !string.IsNullOrWhiteSpace(NewGroqApiKey))
            {
                await AiSettingsStore.SetAsync(_repository, AiSettingsStore.GroqKeyEncKey,
                    AiSettingsStore.Protect(NewGroqApiKey.Trim()));
                NewGroqApiKey = string.Empty;
                GroqKeyStatus = "Groq API anahtarı şifreli olarak kaydedildi.";
            }
            else if (kind == GeminiTutorProvider.KindName && !string.IsNullOrWhiteSpace(NewGeminiApiKey))
            {
                await AiSettingsStore.SetAsync(_repository, AiSettingsStore.GeminiKeyEncKey,
                    AiSettingsStore.Protect(NewGeminiApiKey.Trim()));
                NewGeminiApiKey = string.Empty;
                GeminiKeyStatus = "Gemini API anahtarı şifreli olarak kaydedildi.";
            }

            // Bulgu 2: Gemini bağlantı testi, ayrı gizlilik onayı olmadan
            // ağ çağrısı yapılmadan engellenir.
            if (kind == GeminiTutorProvider.KindName && !GeminiPrivacyConsent)
            {
                GeminiKeyStatus = "Bağlantı testi engellendi: Gemini için ayrı gizlilik onayı verilmedi.";
                ErrorMessage = GeminiConsentRequiredMessage;
                return;
            }

            var factory = _providerFactory ?? (k => AiTutorProviderFactory.CreateAsync(_repository, k));
            var provider = await factory(kind);
            var (available, message) = await provider.CheckAvailabilityAsync();
            if (!available)
            {
                if (kind == GroqTutorProvider.KindName) GroqKeyStatus = message;
                else GeminiKeyStatus = message;
                StatusMessage = $"{displayName} bağlantısı hazır değil: {message}";
                return;
            }

            var context = new StudentContext(
                PendingReviews: 0, OpenTasks: 0, UnmasteredCards: 0, ContentTopics: 0,
                WeakTopics: [], MistakeReasons: []);
            _ = await provider.AnswerAsync("Bağlantı testi: kısaca 'bağlı' de.", context);
            if (kind == GroqTutorProvider.KindName) GroqKeyStatus = $"Bağlantı başarılı · {message}";
            else GeminiKeyStatus = $"Bağlantı başarılı · {message}";
            StatusMessage = $"{displayName} bağlantı testi başarılı.";
        }, $"{displayName} bağlantı testi başarısız");
    }

    /// <summary>YouTube API anahtarını kaydeder (kurs merkezi keşfi kullanır).</summary>
    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SaveYouTubeApiKeyAsync() => RunGuardedAsync(async () =>
    {
        if (_repository is null) return;
        var hadKey = !string.IsNullOrWhiteSpace(NewYouTubeApiKey);
        await AiSettingsStore.SetYouTubeApiKeyAsync(
            _repository, hadKey ? NewYouTubeApiKey.Trim() : null);
        NewYouTubeApiKey = string.Empty;
        StatusMessage = hadKey
            ? "YouTube API anahtarı şifreli olarak kaydedildi."
            : "YouTube API anahtarı temizlendi.";
    }, "YouTube API anahtarı kaydedilemedi");

    public event Action? RequestEditProfile;

    /// <summary>Gerçek dosya seçimi görünüm katmanında yapılır; ViewModel yol doğrular.</summary>
    public event Func<string?>? RequestRestoreFile;

    [RelayCommand(CanExecute = nameof(CanInteract))]
    public Task LoadAsync() => RunGuardedAsync(LoadCoreAsync, "Profil yüklenemedi");

    private async Task LoadCoreAsync()
    {
        var profile = await _profiles.LoadAsync();
        ProfileActionLabel = profile is null ? "Kurulumu başlat" : "Profili düzenle";
        Summary = profile is null
            ? "Henüz profil yok. Kurulumu tamamla ile oluşturabilirsin."
            : $"{profile.GradeLevel}. sınıf · Okul:{YesNo(profile.ScopeSchool)} TYT:{YesNo(profile.ScopeTyt)} " +
              $"AYT:{YesNo(profile.ScopeAyt)} İngilizce:{YesNo(profile.ScopeEnglish)} Yazılım:{YesNo(profile.ScopeCoding)}\n" +
              $"Hedef: {profile.TargetProgram ?? "—"} · Günlük hedef: {profile.DailyTargetMinutes} dk";
        ExportDirectory = _export is null ? "" : await _export.ResolveDirectoryAsync();

        if (_repository is not null)
        {
            var preferredKind = await AiProviderPreference.ResolvePreferredKindAsync(_repository);
            AiProvider = preferredKind switch
            {
                ExternalTutorProvider.KindName => AiProviderExternal,
                GroqTutorProvider.KindName => AiProviderGroq,
                GeminiTutorProvider.KindName => AiProviderGemini,
                AutoTutorProvider.KindName => AiProviderAuto,
                _ => AiProviderOffline
            };
            ExternalEndpoint = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalEndpointKey);
            ExternalModel = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalModelKey);

            GroqModel = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.GroqModelKey);
            if (string.IsNullOrWhiteSpace(GroqModel)) GroqModel = "openai/gpt-oss-120b";
            GeminiModel = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.GeminiModelKey);
            if (string.IsNullOrWhiteSpace(GeminiModel)) GeminiModel = "gemini-helium";

            var secondaryKind = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.SecondaryProviderKey);
            SecondaryProvider = secondaryKind == GroqTutorProvider.KindName ? AiProviderGroq : AiProviderGemini;
            FailoverEnabled = await AiProviderPreference.IsFailoverEnabledAsync(_repository);
            CrossProviderConsent = await AiProviderPreference.IsCrossProviderConsentAsync(_repository);
            ShareLearningContext = await AiProviderPreference.IsLearningContextSharingAllowedAsync(_repository);
            // Gemini'nin ayrı gizlilik onayı yüklenir (varsayılan: kapalı).
            GeminiPrivacyConsent = await ReadBoolSettingAsync(_repository, GeminiPrivacyConsentKey);

            var groqKeyEnc = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.GroqKeyEncKey);
            GroqKeyStatus = string.IsNullOrWhiteSpace(groqKeyEnc)
                ? "girilmedi"
                : AiSettingsStore.Unprotect(groqKeyEnc) is not null
                    ? "şifreli kayıtlı"
                    : "çözülemedi — yeniden girin";
            var geminiKeyEnc = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.GeminiKeyEncKey);
            GeminiKeyStatus = string.IsNullOrWhiteSpace(geminiKeyEnc)
                ? "girilmedi"
                : AiSettingsStore.Unprotect(geminiKeyEnc) is not null
                    ? "şifreli kayıtlı"
                    : "çözülemedi — yeniden girin";

            var usageProvider = preferredKind == AutoTutorProvider.KindName
                ? await AiProviderPreference.ResolvePrimaryCloudKindAsync(_repository)
                : preferredKind;
            if (usageProvider is GroqTutorProvider.KindName or GeminiTutorProvider.KindName or ExternalTutorProvider.KindName)
            {
                var day = await new AiUsageService(_repository).GetDayAsync(usageProvider);
                UsageSummary = $"Bugün {usageProvider}: {day.Requests} istek ({day.Succeeded} başarılı, {day.Failed} başarısız).";
            }
            else
            {
                UsageSummary = "";
            }

            var keyEnc = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalKeyEncKey);
            var externalKeyStatus = string.IsNullOrWhiteSpace(keyEnc)
                ? "girilmedi"
                : AiSettingsStore.Unprotect(keyEnc) is not null
                    ? "şifreli kayıtlı"
                    : "çözülemedi — yeniden girin";
            string ytKeyStatus;
            try
            {
                var ytKey = await AiSettingsStore.GetYouTubeApiKeyAsync(_repository);
                ytKeyStatus = string.IsNullOrWhiteSpace(ytKey) ? "girilmedi" : "kayıtlı";
            }
            catch (InvalidOperationException)
            {
                ytKeyStatus = "çözülemedi — yeniden girin";
            }
            ApiKeyStatus = $"Harici anahtar: {externalKeyStatus} · YouTube anahtarı: {ytKeyStatus}";
        }
    }

    /// <summary>Dışa aktarma klasörünü kaydeder; boş bırakılırsa varsayılana döner.</summary>
    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task SaveExportDirectoryAsync() => RunGuardedAsync(async () =>
    {
        if (_export is null) return;
        await _export.SetDirectoryAsync(string.IsNullOrWhiteSpace(ExportDirectory) ? null : ExportDirectory);
        ExportDirectory = await _export.ResolveDirectoryAsync();
        StatusMessage = string.IsNullOrWhiteSpace(ExportDirectory)
            ? "Dışa aktarma klasörü varsayılana döndürüldü."
            : $"Dışa aktarma klasörü: {ExportDirectory}";
    }, "Dışa aktarma klasörü kaydedilemedi");

    [RelayCommand]
    private void EditProfile() => RequestEditProfile?.Invoke();

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task BackupAsync() => RunGuardedAsync(BackupCoreAsync, "Yedek oluşturulamadı");

    private async Task BackupCoreAsync()
    {
        LastBackupPath = await _backupService.CreateBackupAsync();
        StatusMessage = "Veritabanı yedeği oluşturuldu.";
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task FullBackupAsync() => RunGuardedAsync(FullBackupCoreAsync, "Tam yedek oluşturulamadı");

    private async Task FullBackupCoreAsync()
    {
        LastBackupPath = await _backupService.CreateFullBackupAsync();
        StatusMessage = "Veritabanı ve görsel ekleri ZIP paketine yedeklendi.";
    }

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task RestoreAsync() => RunGuardedAsync(RestoreCoreAsync, "Yedek geri yüklenemedi");

    private async Task RestoreCoreAsync()
    {
        var path = RequestRestoreFile?.Invoke();
        if (string.IsNullOrWhiteSpace(path)) return;
        if (!_confirmation.Confirm(
                "Yedeği geri yükle",
                "Mevcut veritabanı otomatik yedeklenecek ve seçilen dosya geri yüklenecek. Devam edilsin mi?"))
        {
            return;
        }

        var report = await _backupService.RestoreWithReportAsync(path);
        LastBackupPath = path;
        StatusMessage = report.MissingAttachments.Count > 0
            ? $"Yedek geri yüklendi ({report.RestoredAttachments} ek dosya). Eksik ekler: {string.Join(", ", report.MissingAttachments)}"
            : report.RestoredAttachments > 0
                ? $"Yedek ve {report.RestoredAttachments} ek dosya geri yüklendi."
                : "Veritabanı yedeği geri yüklendi.";
        await LoadCoreAsync();
    }

    private static string YesNo(bool value) => value ? "var" : "yok";

    // ---- Gemini ayrı gizlilik onayı (bulgu 2) -----------------------------

    private const string GeminiConsentRequiredMessage =
        "Gemini için ayrı gizlilik onayı verilmedi. Gemini API anahtarı/provider/test bağlantısı " +
        "etkinleştirilemez; önce 'Gemini gizlilik onayı' kutusunu işaretleyip bulut AI ayarlarını kaydet.";

    private const string GeminiFailoverConsentRequiredMessage =
        "Gemini'ye otomatik geçiş (failover) etkin ama Gemini için ayrı gizlilik onayı verilmedi. " +
        "CrossProviderConsent bu onayın yerine geçmez; geçişi kapat veya Gemini gizlilik onayını ver.";

    /// <summary>Gemini birincil sağlayıcı olarak seçili ama ayrı onayı yok → etkinleştirme engelli.</summary>
    private bool IsGeminiPrimaryBlocked =>
        !GeminiPrivacyConsent && SelectedAiKind == GeminiTutorProvider.KindName;

    /// <summary>
    /// Gemini'ye failover açık ama ayrı gizlilik onayı yok → etkinleştirme engelli.
    /// CrossProviderConsent bu ayrı onayın yerine geçemez.
    /// </summary>
    private bool IsGeminiFailoverBlocked =>
        !GeminiPrivacyConsent &&
        SecondaryProviderKind == GeminiTutorProvider.KindName && FailoverEnabled;

    private static async Task<bool> ReadBoolSettingAsync(EntityRepository repository, string key)
    {
        var value = await AiSettingsStore.GetAsync(repository, key);
        return bool.TryParse(value, out var parsed) ? parsed : value == "1";
    }
}
