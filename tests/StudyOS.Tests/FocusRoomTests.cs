using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class FocusRoomTests : IDisposable
{
    private readonly List<TempDatabase> _tempDatabases = [];

    public void Dispose()
    {
        foreach (var temp in _tempDatabases) temp.Dispose();
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(60, 1)]
    [InlineData(120, 2)]
    [InlineData(479, 2)]
    [InlineData(480, 3)]
    [InlineData(1199, 3)]
    [InlineData(1200, 4)]
    [InlineData(2399, 4)]
    [InlineData(2400, 5)]
    [InlineData(5000, 5)]
    public void LevelForMinutes_FollowsRealStudyMinutes(int minutes, int expectedLevel)
    {
        Assert.Equal(expectedLevel, FocusRoomService.LevelForMinutes(minutes));
    }

    [Fact]
    public void Decorations_RequireIncreasingLevels()
    {
        Assert.Equal(1, FocusRoomService.Decorations[0].RequiredLevel);
        Assert.True(FocusRoomService.Decorations.Skip(1)
            .Select(d => d.RequiredLevel)
            .SequenceEqual(FocusRoomService.Decorations.Skip(1).Select(d => d.RequiredLevel).OrderBy(x => x)));
        Assert.Equal(5, FocusRoomService.Decorations[^1].RequiredLevel);
    }

    [Fact]
    public async Task LoadAsync_DerivesRoomFromRealData_WithoutAnySessions()
    {
        var temp = new TempDatabase();
        _tempDatabases.Add(temp);
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new FocusRoomService(new EntityRepository(temp.Context));

        var state = await service.LoadAsync();
        Assert.Equal(1, state.Level);
        Assert.Equal(0, state.TotalMinutes);
        Assert.Equal(0, state.Pomodoros);
        Assert.Single(state.UnlockedDecorations);
        Assert.Equal(120, state.NextLevelAtMinutes);
        Assert.Contains("120 dakika", state.NextLevelLabel);
    }

    [Fact]
    public async Task LoadAsync_OnlyRealSessionsAndTasksCount()
    {
        var temp = new TempDatabase();
        _tempDatabases.Add(temp);
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);

        // 120 dakika kayıtlı çalışma (3 Pomodoro + 1 genel oturum) + tamamlanan görev + öğrenilmiş konu.
        for (var i = 0; i < 3; i++)
        {
            await entities.InsertAsync("study_sessions", new Dictionary<string, object?>
            {
                ["started_at"] = "2026-12-07 10:00:00",
                ["ended_at"] = "2026-12-07 10:30:00",
                ["duration_seconds"] = 1800,
                ["notes"] = FocusSessionService.SessionNote
            });
        }
        await entities.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Deneme",
            ["status"] = "done",
            ["completed_at"] = "2026-12-07 12:00:00"
        });
        var subjectId = await entities.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Fizik", ["category"] = "tyt"
        });
        await entities.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId, ["name"] = "Hareket", ["status"] = "learned"
        });
        // Pomodoro etiketi olmayan gerçek kayıtlı oturum da toplam çalışma süresine sayılır.
        await entities.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = "2026-12-07 15:00:00",
            ["ended_at"] = "2026-12-07 15:30:00",
            ["duration_seconds"] = 1800,
            ["notes"] = "genel çalışma"
        });

        var service = new FocusRoomService(new EntityRepository(temp.Context));
        var state = await service.LoadAsync();

        Assert.Equal(120, state.TotalMinutes);
        Assert.Equal(3, state.Pomodoros);
        Assert.Equal(1, state.CompletedTasks);
        Assert.Equal(1, state.LearnedTopics);
        Assert.Equal(2, state.Level);
        Assert.Equal(480, state.NextLevelAtMinutes);
        Assert.Contains("Kitaplık", state.UnlockedDecorations);
        Assert.DoesNotContain("Saksı bitkisi", state.UnlockedDecorations);
    }
}
