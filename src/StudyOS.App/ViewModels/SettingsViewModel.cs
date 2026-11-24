using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly IStudentProfileRepository _profiles;
    private readonly BackupService _backupService;
    private readonly IDeleteConfirmation _confirmation;

    public SettingsViewModel(
        IStudentProfileRepository profiles,
        BackupService backupService,
        IDeleteConfirmation? confirmation = null)
    {
        _profiles = profiles;
        _backupService = backupService;
        _confirmation = confirmation ?? new WpfDeleteConfirmation();
    }

    [ObservableProperty] private string summary = "Profil yükleniyor…";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? lastBackupPath;
    [ObservableProperty] private bool isBusy;

    public bool CanInteract => !IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanInteract));
        LoadCommand.NotifyCanExecuteChanged();
        BackupCommand.NotifyCanExecuteChanged();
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
    }

    [RelayCommand]
    private void EditProfile() => RequestEditProfile?.Invoke();

    [RelayCommand(CanExecute = nameof(CanInteract))]
    private Task BackupAsync() => RunGuardedAsync(BackupCoreAsync, "Yedek oluşturulamadı");

    private async Task BackupCoreAsync() =>
        LastBackupPath = await _backupService.CreateBackupAsync();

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

        await _backupService.RestoreAsync(path);
        LastBackupPath = path;
        await LoadCoreAsync();
    }

    private static string YesNo(bool value) => value ? "var" : "yok";
}
