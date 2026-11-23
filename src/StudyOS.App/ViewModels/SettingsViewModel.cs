using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public sealed partial class SettingsViewModel : ObservableObject
{
    private readonly IStudentProfileRepository _profiles;
    private readonly BackupService _backupService;

    public SettingsViewModel(IStudentProfileRepository profiles, BackupService backupService)
    {
        _profiles = profiles;
        _backupService = backupService;
    }

    [ObservableProperty] private string summary = "Profil yükleniyor…";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? lastBackupPath;

    public string AppVersion => typeof(SettingsViewModel).Assembly.GetName().Version?.ToString(3) ?? "0.5.0";
    public string DatabasePath => DatabaseInitializer.DatabasePath;

    public event Action? RequestEditProfile;

    [RelayCommand]
    public async Task LoadAsync()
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

    [RelayCommand]
    private async Task BackupAsync()
    {
        ErrorMessage = null;
        try
        {
            LastBackupPath = await _backupService.CreateBackupAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Yedek oluşturulamadı: " + ex.Message;
        }
    }

    private static string YesNo(bool value) => value ? "var" : "yok";
}
