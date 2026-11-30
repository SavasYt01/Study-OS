using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class DashboardTests
{
    [Fact]
    public async Task Dashboard_UsesRealTasksProgressAndSessions()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await SeedDataAsync(temp.Context);

        var dashboard = new DashboardViewModel(new EntityRepository(temp.Context));
        await dashboard.LoadAsync();

        Assert.True(dashboard.HasTodayTasks);
        Assert.True(dashboard.HasProgress);
        Assert.Equal(1, dashboard.TotalTaskCount);
        Assert.Equal(0, dashboard.CompletedTaskCount);
        Assert.Equal("Gerçek görev", Assert.Single(dashboard.TodayTasks).Title);
        var progress = Assert.Single(dashboard.SubjectProgresses);
        Assert.Equal("Test Alanı", progress.Name);
        Assert.Equal(50d, progress.Percent);
        Assert.Contains("1/2", progress.Detail);
        Assert.Equal("Bugün 10 dk tamamlandı", dashboard.RhythmLabel);
        Assert.Null(dashboard.ErrorMessage);
    }

    [Fact]
    public async Task Dashboard_ShowsEmptyStateWithoutDemoData()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        var dashboard = new DashboardViewModel(new EntityRepository(temp.Context));
        await dashboard.LoadAsync();

        Assert.False(dashboard.HasTodayTasks);
        Assert.False(dashboard.HasProgress);
        Assert.Empty(dashboard.TodayTasks);
        Assert.Empty(dashboard.SubjectProgresses);
        Assert.Equal(0d, dashboard.CompletionPercent);
        Assert.Equal("Bugün oturum yok", dashboard.RhythmLabel);
        Assert.Null(dashboard.ErrorMessage);
    }

    [Fact]
    public async Task Dashboard_ToggleTask_WritesStatusToDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await SeedDataAsync(temp.Context);
        var entities = new EntityRepository(temp.Context);
        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();
        var task = Assert.Single(dashboard.TodayTasks);

        await dashboard.ToggleTaskCommand.ExecuteAsync(task);

        var completedTask = Assert.Single(dashboard.TodayTasks);
        Assert.True(completedTask.IsCompleted);
        Assert.Equal(1, dashboard.CompletedTaskCount);
        var rows = await entities.QueryAsync("SELECT status, completed_at FROM study_tasks WHERE id = 1;");
        Assert.Equal("done", rows[0].Text("status"));
        Assert.False(string.IsNullOrWhiteSpace(rows[0].Text("completed_at")));

        await dashboard.ToggleTaskCommand.ExecuteAsync(completedTask);
        Assert.False(Assert.Single(dashboard.TodayTasks).IsCompleted);
        var reopened = await entities.QueryAsync("SELECT status, completed_at FROM study_tasks WHERE id = 1;");
        Assert.Equal("planned", reopened[0].Text("status"));
        Assert.Null(reopened[0].Text("completed_at"));
    }

    [Fact]
    public async Task Dashboard_ToggleSession_CreatesAndFinishesRealSession()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();

        Assert.Equal("Oturumu başlat", dashboard.SessionActionLabel);
        Assert.False(dashboard.HasActiveSession);
        await dashboard.ToggleSessionCommand.ExecuteAsync(null);

        Assert.True(dashboard.HasActiveSession);
        Assert.Equal("Oturumu bitir", dashboard.SessionActionLabel);
        Assert.False(dashboard.HasRecoveredSession);
        Assert.Contains("0 dk tamamlandı", dashboard.RhythmLabel, StringComparison.Ordinal);
        Assert.Contains("Aktif oturum:", dashboard.RhythmDetail, StringComparison.Ordinal);
        Assert.Single(await entities.QueryAsync(
            "SELECT id FROM study_sessions WHERE ended_at IS NULL;"));
        Assert.Null(dashboard.ErrorMessage);

        await dashboard.ToggleSessionCommand.ExecuteAsync(null);

        Assert.False(dashboard.HasActiveSession);
        Assert.Equal("Oturumu başlat", dashboard.SessionActionLabel);
        var finished = Assert.Single(await entities.QueryAsync("SELECT * FROM study_sessions;"));
        Assert.False(string.IsNullOrWhiteSpace(finished.Text("ended_at")));
        Assert.True(finished.Number("duration_seconds") >= 0);
        Assert.Contains("oturum", dashboard.RhythmDetail, StringComparison.OrdinalIgnoreCase);
        Assert.Null(dashboard.ErrorMessage);
    }

    [Fact]
    public async Task Dashboard_DoesNotMoveActiveSessionToAnotherTaskSilently()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await SeedDataAsync(temp.Context);
        var entities = new EntityRepository(temp.Context);
        var secondTaskId = await entities.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "İkinci görev",
            ["planned_start"] = DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["planned_minutes"] = 20,
            ["status"] = "planned"
        });
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var sessionId = await entities.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = now, ["ended_at"] = DBNull.Value,
            ["duration_seconds"] = 0, ["notes"] = DBNull.Value
        });
        await entities.ExecuteAsync(
            "INSERT INTO study_session_task_links (session_id, task_id) VALUES ($session, 1);",
            ("$session", sessionId));
        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();
        var secondTask = Assert.Single(dashboard.TodayTasks, task => task.Id == secondTaskId);

        await dashboard.StartTaskSessionCommand.ExecuteAsync(secondTask);

        var link = Assert.Single(await entities.QueryAsync(
            "SELECT task_id FROM study_session_task_links WHERE session_id = $session;",
            ("$session", sessionId)));
        Assert.Equal(1, link.Number("task_id"));
        Assert.Contains("başka bir göreve bağlı", dashboard.RhythmDetail, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Dashboard_PostponedTask_IsHiddenButPreservedInDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO study_tasks (id, title, planned_start, planned_minutes, status)
            VALUES (1, 'Bugün yapılacak', date('now', 'localtime'), 25, 'planned'),
                   (2, 'Ertelendi', date('now', 'localtime'), 25, 'postponed');
            """);

        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();

        Assert.Equal(1, dashboard.TotalTaskCount);
        Assert.Equal("Bugün yapılacak", Assert.Single(dashboard.TodayTasks).Title);
        var rows = await entities.QueryAsync("SELECT id, status FROM study_tasks ORDER BY id;");
        Assert.Equal("planned", rows[0].Text("status"));
        Assert.Equal("postponed", rows[1].Text("status"));
    }

    private static async Task SeedDataAsync(DatabaseContext context)
    {
        var entities = new EntityRepository(context);
        await entities.ExecuteAsync("""
            INSERT INTO subjects (id, name, category) VALUES (1, 'Matematik', 'school');
            INSERT INTO study_tasks (id, title, subject_id, planned_start, planned_minutes, status)
                VALUES (1, 'Gerçek görev', 1, date('now', 'localtime'), 25, 'planned');
            INSERT INTO content_tracks (stable_key, title) VALUES ('test-track', 'Test Alanı');
            INSERT INTO content_topics (stable_key, track_key, title)
                VALUES ('test-topic-1', 'test-track', 'Birinci konu'),
                       ('test-topic-2', 'test-track', 'İkinci konu');
            INSERT INTO topic_progress (topic_key, status) VALUES ('test-topic-1', 'learned');
            INSERT INTO study_sessions (started_at, ended_at, duration_seconds)
                VALUES (datetime('now', 'localtime'), datetime('now', 'localtime'), 600);
            """);
    }
}
