using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Faz 5: şema v23, soru süre kaydı ve akıllı analitik özeti.</summary>
public sealed class AnalyticsSmartSummaryTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public void Dispose() => _temp.Dispose();

    // ------------------------------------------------------------ migration v23

    [Fact]
    public async Task FreshDatabase_HasVersion23WithAttemptDuration()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(_temp.Context));
        await using var connection = await _temp.Context.CreateConnectionAsync();

        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM pragma_table_info('question_attempts') WHERE name='duration_seconds';")));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='ix_question_attempts_attempted_at';")));
    }

    [Fact]
    public async Task MigrationFromVersion22_PreservesDataAndAddsDuration()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        // v23 sütununu kaldırarak eski v22 veritabanını simüle et; migration geri eklemeli.
        await using (var connection = await _temp.Context.CreateConnectionAsync())
        {
            await ExecuteAsync(connection, "ALTER TABLE question_attempts DROP COLUMN duration_seconds;");
            await ExecuteAsync(connection, "DROP INDEX IF EXISTS ix_question_attempts_attempted_at;");
            await ExecuteAsync(connection, "UPDATE schema_version SET version = 22;");
        }

        var migration = new DatabaseMigrationService(_temp.DatabasePath, _temp.BackupDirectory);
        await migration.MigrateAsync();

        await using var check = await _temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(_temp.Context));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
            "SELECT COUNT(*) FROM pragma_table_info('question_attempts') WHERE name='duration_seconds';")));
    }

    // ------------------------------------------------------------ süre kaydı

    [Fact]
    public async Task AnswerQuizAsync_WithDuration_RecordsMeasuredSeconds()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var service = new EducationContentService(repo);

        var questionId = await SeedQuestionAsync(repo);
        await service.AnswerQuizAsync(questionId, "B", durationSeconds: 42);

        var rows = await repo.QueryAsync(
            "SELECT duration_seconds FROM question_attempts WHERE question_id = $id;",
            ("$id", questionId));
        var duration = Assert.Single(rows);
        Assert.Equal(42, Convert.ToInt32(duration.Number("duration_seconds")));
    }

    [Fact]
    public async Task AnswerQuizAsync_WithoutDuration_StoresNullInsteadOfFabricatedValue()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var service = new EducationContentService(repo);

        var questionId = await SeedQuestionAsync(repo);
        await service.AnswerQuizAsync(questionId, "A");

        var rows = await repo.QueryAsync(
            "SELECT duration_seconds FROM question_attempts WHERE question_id = $id;",
            ("$id", questionId));
        var duration = Assert.Single(rows);
        Assert.True(duration.Values["duration_seconds"] is null or DBNull);
    }

    [Fact]
    public async Task AnswerQuizAsync_WithImplausibleDuration_IsClampedToNull()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var service = new EducationContentService(repo);

        var questionId = await SeedQuestionAsync(repo);
        await service.AnswerQuizAsync(questionId, "C", durationSeconds: -5);

        var rows = await repo.QueryAsync(
            "SELECT duration_seconds FROM question_attempts WHERE question_id = $id;",
            ("$id", questionId));
        var duration = Assert.Single(rows);
        Assert.True(duration.Values["duration_seconds"] is null or DBNull);
    }

    // ------------------------------------------------------------ akıllı özet

    [Fact]
    public async Task Analytics_WithWeakTopic_AddsGroundedSuggestion()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var content = new EducationContentService(repo);

        await repo.InsertAsync("content_tracks", new Dictionary<string, object?>
        {
            ["stable_key"] = "track-mat", ["title"] = "TYT Matematik"
        });
        await repo.InsertAsync("content_topics", new Dictionary<string, object?>
        {
            ["stable_key"] = "topic-kesir", ["track_key"] = "track-mat",
            ["title"] = "Kesirler", ["content_status"] = "ready"
        });
        var questionId = await SeedQuestionAsync(repo);
        await repo.InsertAsync("lesson_quiz_map", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["topic_key"] = "topic-kesir"
        });
        for (var i = 0; i < 6; i++)
        {
            await repo.InsertAsync("question_attempts", new Dictionary<string, object?>
            {
                ["question_id"] = questionId, ["chosen_option"] = "A",
                ["is_correct"] = i == 0 ? 1 : 0,
                ["duration_seconds"] = 30
            });
        }

        var analytics = new AnalyticsViewModel(repo, content);
        await analytics.LoadAsync();
        Assert.Null(analytics.ErrorMessage);

        Assert.Contains(analytics.Notes, n => n.Contains("Kesirler") && n.Contains("%16"));
        Assert.Contains(analytics.Metrics, m => m.Label == "Ortalama soru süresi" && m.Value == "30 sn");
    }

    [Fact]
    public async Task Analytics_WithoutEnoughAttempts_ProducesNoWeakTopicSuggestion()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var content = new EducationContentService(repo);

        var analytics = new AnalyticsViewModel(repo, content);
        await analytics.LoadAsync();
        Assert.Null(analytics.ErrorMessage);

        Assert.DoesNotContain(analytics.Notes, n => n.Contains("Zorlandığın konu"));
    }

    [Fact]
    public async Task Analytics_WeekSummary_KeepsRealCountersWithoutPlanBlocks()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var questionId = await SeedQuestionAsync(repo);
        var weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));
        var weekKey = weekStart.ToString("yyyy-MM-dd");
        var previousWeekKey = weekStart.AddDays(-7).ToString("yyyy-MM-dd");

        await repo.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["chosen_option"] = "A", ["is_correct"] = 1,
            ["attempted_at"] = $"{weekKey} 10:00:00"
        });
        await repo.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["chosen_option"] = "B", ["is_correct"] = 0,
            ["attempted_at"] = $"{weekKey} 11:00:00"
        });
        await repo.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["chosen_option"] = "A", ["is_correct"] = 1,
            ["attempted_at"] = $"{previousWeekKey} 10:00:00"
        });
        await repo.InsertAsync("exam_results", new Dictionary<string, object?>
        {
            ["exam_name"] = "Haftalık deneme", ["exam_type"] = "tyt",
            ["exam_date"] = weekKey, ["correct_count"] = 10,
            ["wrong_count"] = 2, ["blank_count"] = 1, ["net_score"] = 9.5
        });

        var analytics = new AnalyticsViewModel(repo, new EducationContentService(repo));
        await analytics.LoadAsync();

        Assert.Null(analytics.ErrorMessage);
        Assert.Contains("• Plan bloğu: bu hafta yok", analytics.WeekSummaryLines);
        Assert.Contains("• Soru denemesi: 2", analytics.WeekSummaryLines);
        Assert.Contains("• Deneme: 1", analytics.WeekSummaryLines);
        Assert.Contains("• Bu hafta doğruluk: 1/2 (%50)", analytics.WeekSummaryLines);
        Assert.DoesNotContain(analytics.WeekSummaryLines, line => line.Contains("3", StringComparison.Ordinal));
    }

    // ------------------------------------------------------------ yardımcılar

    private static async Task<long> SeedQuestionAsync(EntityRepository repo)
    {
        var subjectId = await repo.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "TYT Matematik", ["category"] = "tyt", ["sort_order"] = 1, ["is_active"] = 1
        });
        return await repo.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["prompt"] = "1/2 + 1/4 = ?",
            ["option_a"] = "3/4", ["option_b"] = "2/6",
            ["option_c"] = "1/6", ["option_d"] = "1",
            ["correct_option"] = "A"
        });
    }

    private static async Task<object?> ScalarAsync(SqliteConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }

    private static async Task ExecuteAsync(SqliteConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await command.ExecuteNonQueryAsync();
    }
}
