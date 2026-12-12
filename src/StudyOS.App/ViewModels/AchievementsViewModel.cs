using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

/// <summary>Başarılar ekranı: seri, seviye, XP, ısı haritası ve rozetler gerçek kayıtlardan hesaplanır.</summary>
public sealed partial class AchievementsViewModel : ObservableObject
{
    private readonly EntityRepository _repository;
    private readonly AchievementService _achievements;

    public AchievementsViewModel(EntityRepository repository, AchievementService? achievements = null,
        IStudentProfileRepository? profiles = null)
    {
        _repository = repository;
        _achievements = achievements ?? new AchievementService(repository);
        _profiles = profiles;
    }

    private readonly IStudentProfileRepository? _profiles;

    /// <summary>Faz 7: birleşik Profil — son 14 günün gerçek etkinlik özeti.</summary>
    public ObservableCollection<DayHistoryRow> RecentDays { get; } = [];
    [ObservableProperty] private bool hasRecentDays;
    public string RecentDaysHeader => HasRecentDays
        ? $"Öğrenme geçmişi (son {RecentDays.Count} gün)"
        : "Öğrenme geçmişi";

    /// <summary>Faz 7: öğrenci profili özeti; profil yoksa bölüm gizlenir.</summary>
    [ObservableProperty] private string? profileSummary;
    [ObservableProperty] private bool hasProfileSummary;

    public ObservableCollection<Badge> Badges { get; } = [];
    public ObservableCollection<ActivityWeek> Weeks { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private int currentStreak;
    [ObservableProperty] private int longestStreak;
    [ObservableProperty] private int level = 1;
    [ObservableProperty] private int xp;
    [ObservableProperty] private int xpIntoLevel;
    [ObservableProperty] private int xpForNextLevel = 100;
    [ObservableProperty] private double levelPercent;
    [ObservableProperty] private int totalMinutes;
    [ObservableProperty] private int completedTasks;
    [ObservableProperty] private int learnedTopics;
    [ObservableProperty] private int correctAnswers;
    [ObservableProperty] private int earnedBadgeCount;

    public string LevelLabel => $"Seviye {Level}";
    public string XpProgressLabel => $"{XpIntoLevel} / {XpForNextLevel} XP";
    public string StreakLabel => CurrentStreak == 0 ? "Bugün çalışarak seri başlat" : $"{CurrentStreak} gün üst üste";
    public string TotalHoursLabel => $"{TotalMinutes / 60} sa {TotalMinutes % 60} dk";
    public string BadgeSummary => $"{EarnedBadgeCount} / {Badges.Count} rozet";

    partial void OnLevelChanged(int value) => OnPropertyChanged(nameof(LevelLabel));
    partial void OnXpIntoLevelChanged(int value) => OnPropertyChanged(nameof(XpProgressLabel));
    partial void OnXpForNextLevelChanged(int value) => OnPropertyChanged(nameof(XpProgressLabel));
    partial void OnCurrentStreakChanged(int value) => OnPropertyChanged(nameof(StreakLabel));
    partial void OnTotalMinutesChanged(int value) => OnPropertyChanged(nameof(TotalHoursLabel));
    partial void OnEarnedBadgeCountChanged(int value) => OnPropertyChanged(nameof(BadgeSummary));
    partial void OnIsLoadingChanged(bool value) => LoadCommand.NotifyCanExecuteChanged();

    private bool CanLoad() => !IsLoading;

    [RelayCommand(CanExecute = nameof(CanLoad))]
    public async Task LoadAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var snapshot = await _achievements.GetSnapshotAsync();
            CurrentStreak = snapshot.CurrentStreak;
            LongestStreak = snapshot.LongestStreak;
            Xp = snapshot.Xp;
            Level = snapshot.Level.Level;
            XpIntoLevel = snapshot.Level.XpIntoLevel;
            XpForNextLevel = snapshot.Level.XpForNextLevel;
            LevelPercent = snapshot.Level.Percent;
            TotalMinutes = snapshot.TotalMinutes;
            CompletedTasks = snapshot.CompletedTasks;
            LearnedTopics = snapshot.LearnedTopics;
            CorrectAnswers = snapshot.CorrectAnswers;

            Weeks.Clear();
            foreach (var week in snapshot.Weeks) Weeks.Add(week);

            Badges.Clear();
            foreach (var badge in snapshot.Badges.OrderByDescending(b => b.IsEarned).ThenByDescending(b => b.ProgressPercent))
            {
                Badges.Add(badge);
            }

            EarnedBadgeCount = Badges.Count(b => b.IsEarned);
            OnPropertyChanged(nameof(BadgeSummary));

            // Faz 7: öğrenme geçmişi — yalnızca gerçek kayıtlardan; veri yoksa satır yok.
            try
            {
                var days = await new LearningHistoryService(_repository).GetRecentDaysAsync(14);
                RecentDays.Clear();
                foreach (var day in days) RecentDays.Add(day);
                HasRecentDays = RecentDays.Count > 0;
                OnPropertyChanged(nameof(RecentDaysHeader));
            }
            catch { /* geçmiş bölümü olmadan profil yüklenir */ }

            // Faz 7: profil özeti — isim, sınıf ve hedef; profil kurulmadıysa gizlenir.
            if (_profiles is not null)
            {
                try
                {
                    var profile = await _profiles.LoadAsync();
                    if (profile is not null && !string.IsNullOrWhiteSpace(profile.DisplayName))
                    {
                        var target = string.IsNullOrWhiteSpace(profile.TargetProgram)
                            ? ""
                            : $" · hedef: {profile.TargetProgram}";
                        ProfileSummary = $"{profile.DisplayName} · {profile.GradeLevel}. sınıf{target} · günlük hedef {profile.DailyTargetMinutes} dk";
                        HasProfileSummary = true;
                    }
                    else
                    {
                        HasProfileSummary = false;
                    }
                }
                catch { /* profil bölümü olmadan ekran çalışır */ }
            }
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Başarılar yüklenemedi: {exception.Message}";
            await _repository.LogErrorAsync(exception.ToString(), "AchievementsViewModel.LoadAsync");
        }
        finally
        {
            IsLoading = false;
        }
    }
}
