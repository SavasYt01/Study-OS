using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 7: birleşik Profil ekranı (öğrenme geçmişi + profil özeti) ve
/// TTS servisinin kullanılamazlık davranışı. Gerçek veriye dayanır.
/// </summary>
public class ProfilePhase7Tests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;

    public ProfilePhase7Tests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task Achievements_LoadAsync_PopulatesRecentDays_FromRealRecords()
    {
        new EducationContentSeedService(_repository).SeedAsync().GetAwaiter().GetResult();
        // Gerçek kayıt: bugünün ders oturumu (GetRecentDaysAsync study_sessions + question_attempts kullanır)
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        await _repository.ExecuteAsync(
            "INSERT INTO study_sessions (started_at, ended_at, duration_seconds) VALUES ($s, $s, 600);",
            ("$s", now));
        var todayUtc = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        await _repository.ExecuteAsync(
            "INSERT INTO question_attempts (question_id, chosen_option, is_correct, attempted_at) VALUES (1, 'A', 1, $at);",
            ("$at", todayUtc));

        var vm = new AchievementsViewModel(_repository);
        await vm.LoadAsync();

        Assert.True(vm.HasRecentDays);
        Assert.NotEmpty(vm.RecentDays);
        Assert.Contains("Öğrenme geçmişi", vm.RecentDaysHeader);
    }

    [Fact]
    public async Task Achievements_LoadAsync_WithoutActivity_HasNoFakeHistory()
    {
        var vm = new AchievementsViewModel(_repository);
        await vm.LoadAsync();

        // Veri yoksa sahte satır üretilmez; bölüm gizlenir.
        Assert.False(vm.HasRecentDays);
        Assert.Empty(vm.RecentDays);
    }

    [Fact]
    public async Task Achievements_LoadAsync_WithProfile_ShowsProfileSummary()
    {
        var profiles = new StudentProfileRepository(_temp.Context);
        var profile = new StudyOS.App.Models.StudentProfile
        {
            DisplayName = "Ayşe",
            GradeLevel = 11,
            TargetProgram = "Sayısal",
            DailyTargetMinutes = 120
        };
        await profiles.SaveAsync(profile, [], []);

        var vm = new AchievementsViewModel(_repository, profiles: profiles);
        await vm.LoadAsync();

        Assert.True(vm.HasProfileSummary);
        Assert.Contains("Ayşe", vm.ProfileSummary);
        Assert.Contains("Sayısal", vm.ProfileSummary);
    }

    [Fact]
    public void TtsService_EmptyText_ReturnsFalse_WithoutThrowing()
    {
        // TTS motoru olmadan da güvenli davranış: boş metin reddedilir.
        using var tts = new TtsService();
        var started = tts.Speak("   ");
        Assert.False(started);
    }
}
