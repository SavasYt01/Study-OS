using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;

namespace StudyOS.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly IStudentProfileRepository _profiles;
    private readonly BackupService _backupService;
    private readonly ExportService? _export;
    private readonly IDeleteConfirmation _confirmation;
    private readonly EntityRepository? _repository;

    public SettingsViewModel(
        IStudentProfileRepository profiles,
        BackupService backupService,
        IDeleteConfirmation? confirmation = null,
        ExportService? exportService = null,
        EntityRepository? repository = null)
    {
        _profiles = profiles;
        _backupService = backupService;
        _export = exportService;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
        _repository = repository;
        AiProviderOptions = [AiProviderOffline, AiProviderOllama, AiProviderExternal];

    }

    [ObservableProperty] private string summary = "Profil yükleniyor…";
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
    private const string AiProviderOllama = "Yerel AI (Ollama)";
    private const string AiProviderExternal = "Harici sağlayıcı";

    public IReadOnlyList<string> AiProviderOptions { get; }
    [ObservableProperty] private string aiProvider = AiProviderOffline;
    [ObservableProperty] private string ollamaEndpoint = "";
    [ObservableProperty] private string ollamaModel = "";
    [ObservableProperty] private string externalEndpoint = "";
    [ObservableProperty] private string externalModel = "";
    [ObservableProperty] private string newApiKey = "";
    [ObservableProperty] private string newYouTubeApiKey = "";
    [ObservableProperty] private string apiKeyStatus = "";

    private string SelectedAiKind => AiProvider switch
    {
        AiProviderOllama => OllamaTutorProvider.KindName,
        AiProviderExternal => ExternalTutorProvider.KindName,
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

        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.ProviderKey, SelectedAiKind);
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.OllamaEndpointKey, OllamaEndpoint.Trim());
        await AiSettingsStore.SetAsync(_repository, AiSettingsStore.OllamaModelKey, OllamaModel.Trim());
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
        Summary = profile is null
            ? "Henüz profil yok. Kurulumu tamamla ile oluşturabilirsin."
            : $"{profile.GradeLevel}. sınıf · Okul:{YesNo(profile.ScopeSchool)} TYT:{YesNo(profile.ScopeTyt)} " +
              $"AYT:{YesNo(profile.ScopeAyt)} İngilizce:{YesNo(profile.ScopeEnglish)} Yazılım:{YesNo(profile.ScopeCoding)}\n" +
              $"Hedef: {profile.TargetProgram ?? "—"} · Günlük hedef: {profile.DailyTargetMinutes} dk";
        ExportDirectory = _export is null ? "" : await _export.ResolveDirectoryAsync();

        if (_repository is not null)
        {
            var storedKind = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ProviderKey);
            AiProvider = storedKind switch
            {
                OllamaTutorProvider.KindName => AiProviderOllama,
                ExternalTutorProvider.KindName => AiProviderExternal,
                _ => AiProviderOffline
            };
            OllamaEndpoint = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.OllamaEndpointKey);
            OllamaModel = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.OllamaModelKey);
            ExternalEndpoint = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalEndpointKey);
            ExternalModel = await AiSettingsStore.GetAsync(_repository, AiSettingsStore.ExternalModelKey);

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
}
