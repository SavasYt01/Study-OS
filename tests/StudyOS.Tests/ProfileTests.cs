using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public class ProfileTests
{
    [Fact]
    public async Task SaveAndLoad_PreservesAllFiveScopes()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);
        var profile = CreateProfile(p => { p.ScopeAyt = true; p.ScopeEnglish = true; p.ScopeCoding = true; });

        await repository.SaveAsync(profile, [], []);
        var loaded = await repository.LoadAsync();

        Assert.NotNull(loaded);
        Assert.True(loaded.ScopeSchool);
        Assert.True(loaded.ScopeTyt);
        Assert.True(loaded.ScopeAyt);
        Assert.True(loaded.ScopeEnglish);
        Assert.True(loaded.ScopeCoding);
        Assert.Equal("sayisal", loaded.ScoreType);
        Assert.Equal(11, loaded.GradeLevel);
        Assert.Equal(120, loaded.DailyTargetMinutes);
    }

    [Fact]
    public async Task SaveAndLoad_IndependentScopeCombination()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);
        var profile = CreateProfile(p =>
        {
            p.ScopeSchool = true;
            p.ScopeTyt = false;
            p.ScopeAyt = false;
            p.ScopeEnglish = false;
            p.ScopeCoding = true;
            p.ScoreType = null;
        });

        await repository.SaveAsync(profile, [], []);
        var loaded = await repository.LoadAsync();

        Assert.True(loaded!.ScopeSchool);
        Assert.False(loaded.ScopeTyt);
        Assert.False(loaded.ScopeAyt);
        Assert.False(loaded.ScopeEnglish);
        Assert.True(loaded.ScopeCoding);
    }

    [Fact]
    public async Task Slots_RoundTripInOrder()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);
        var profile = CreateProfile(_ => { });
        List<SchoolSlot> school =
        [
            new() { DayOfWeek = 5, StartTime = new TimeSpan(13, 0, 0), EndTime = new TimeSpan(14, 0, 0), SubjectName = "Fizik" },
            new() { DayOfWeek = 1, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(10, 0, 0), SubjectName = "Matematik" }
        ];
        List<StudyAvailabilitySlot> available =
        [
            new() { DayOfWeek = 2, StartTime = new TimeSpan(19, 0, 0), EndTime = new TimeSpan(21, 0, 0) }
        ];

        await repository.SaveAsync(profile, school, available);
        var (loadedSchool, loadedAvailability) = await repository.LoadSlotsAsync();

        Assert.Equal(2, loadedSchool.Count);
        Assert.Equal("Matematik", loadedSchool[0].SubjectName);
        Assert.Equal("Fizik", loadedSchool[1].SubjectName);
        Assert.Equal(new TimeSpan(9, 0, 0), loadedSchool[0].StartTime);
        Assert.Single(loadedAvailability);
        Assert.Equal(2, loadedAvailability[0].DayOfWeek);
    }

    [Fact]
    public async Task Seeding_IsIdempotentAndFollowsScopes()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);
        var profile = CreateProfile(p => { p.ScopeSchool = false; p.ScopeTyt = true; p.ScopeAyt = true; p.ScopeEnglish = true; p.ScopeCoding = true; });

        var first = await repository.SeedSubjectsAsync(profile, []);
        var second = await repository.SeedSubjectsAsync(profile, []);

        Assert.Equal(17, first); // 10 TYT + 5 AYT + 1 İngilizce + 1 Yazılım
        Assert.Equal(0, second);
        Assert.Equal(10, await CountAsync(temp, "SELECT COUNT(*) FROM subjects WHERE category = 'tyt';"));
        Assert.Equal(1, await CountAsync(temp, "SELECT COUNT(*) FROM subjects WHERE category = 'english';"));
        Assert.Equal(1, await CountAsync(temp, "SELECT COUNT(*) FROM subjects WHERE category = 'coding';"));
        Assert.Equal(0, await CountAsync(temp, "SELECT COUNT(*) FROM subjects WHERE category = 'school';"));
    }

    [Fact]
    public async Task OnboardingSave_ClearsScoreTypeWhenAytIsOff()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);
        var service = new OnboardingService(repository);
        var profile = CreateProfile(p => { p.ScopeAyt = false; p.ScoreType = "sayisal"; });

        await service.SaveAsync(profile, [], []);
        var loaded = await repository.LoadAsync();

        Assert.Null(loaded!.ScoreType);
        Assert.False(await repository.IsDeferredAsync());
    }

    private static StudentProfile CreateProfile(Action<StudentProfile> customize)
    {
        var profile = new StudentProfile
        {
            DisplayName = "Test",
            GradeLevel = 11,
            TargetProgram = "Tıp",
            ScoreType = "sayisal",
            EnglishLevel = "A2",
            CodingGoal = "csharp",
            DailyTargetMinutes = 120
        };
        customize(profile);
        return profile;
    }

    private static StudentProfileRepository CreateRepository(TempDatabase temp) => new(temp.Context);

    private static Task InitializeAsync(TempDatabase temp) =>
        DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

    private static async Task<int> CountAsync(TempDatabase temp, string sql)
    {
        await using var connection = await temp.Context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }
}
