using System.IO;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class TopicStepContentMigrationTests
{
    [Fact]
    public async Task FreshDatabase_ContainsStepContentSchema()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.Version40, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='topic_step_contents';")));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='ix_topic_step_contents_topic';")));
    }

    [Fact]
    public async Task Version39Migration_PreservesSentinelData_AndLoadsStepContents()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        await using (var connection = await temp.Context.CreateConnectionAsync())
        {
            await ExecuteAsync(connection, "DROP TABLE topic_step_contents;");
            await ExecuteAsync(connection, $"UPDATE schema_version SET version = {DatabaseSchema.Version39};");
            await ExecuteAsync(connection,
                "INSERT INTO content_tracks (stable_key, title) VALUES ('sentinel-track', 'Sentinal Yol');");
            await ExecuteAsync(connection,
                "INSERT INTO content_topics (stable_key, track_key, title, summary) VALUES " +
                "('sentinel-topic', 'sentinel-track', 'Korunacak Konu', 'Korunacak özet');");
            await ExecuteAsync(connection,
                "INSERT INTO topic_progress (topic_key, status) VALUES ('sentinel-topic', 'in_progress');");
            await ExecuteAsync(connection,
                "INSERT INTO content_topic_notes (topic_key, content) VALUES ('sentinel-topic', 'Kullanıcı notu');");
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        var backup = Assert.Single(Directory.GetFiles(temp.BackupDirectory, "*.db"));
        await DatabaseMigrationService.VerifyBackupAsync(backup, DatabaseSchema.Version39);

        await using (var connection = await temp.Context.CreateConnectionAsync())
        {
            Assert.Equal("Korunacak Konu", await ScalarAsync(connection,
                "SELECT title FROM content_topics WHERE stable_key='sentinel-topic';"));
            Assert.Equal("in_progress", await ScalarAsync(connection,
                "SELECT status FROM topic_progress WHERE topic_key='sentinel-topic';"));
            Assert.Equal("Kullanıcı notu", await ScalarAsync(connection,
                "SELECT content FROM content_topic_notes WHERE topic_key='sentinel-topic';"));
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
                "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='topic_step_contents';")));

            await ExecuteAsync(connection,
                "INSERT INTO topic_step_contents (topic_key, step_key, title, content_text, sort_order) VALUES " +
                "('sentinel-topic', 'concept', 'Kavram', 'Ayrı kavram metni', 2);");
        }

        var service = new EducationContentService(new EntityRepository(temp.Context));
        var detail = await service.GetTopicAsync("sentinel-topic");
        Assert.NotNull(detail);
        var step = Assert.Single(detail.StepContents);
        Assert.Equal("concept", step.StepKey);
        Assert.Equal("Ayrı kavram metni", step.Content);
        Assert.Equal(2, step.SortOrder);

        // İkinci açılışta migration veya yeni yedek tekrarlanmaz.
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        Assert.Single(Directory.GetFiles(temp.BackupDirectory, "*.db"));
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
