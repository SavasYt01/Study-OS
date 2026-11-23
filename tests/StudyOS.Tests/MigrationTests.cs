using System.IO;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using Xunit;

namespace StudyOS.Tests;

public class MigrationTests
{
    [Fact]
    public async Task FreshDatabase_CreatesV2SchemaAndWal()
    {
        using var temp = new TempDatabase();

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Equal("wal", (await ScalarAsync(connection, "PRAGMA journal_mode;"))?.ToString());
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection, "PRAGMA foreign_keys;")));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='student_profile';")));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='ux_subjects_name_category';")));
    }

    [Fact]
    public async Task VersionOneDatabase_MigratesWithoutDataLoss()
    {
        using var temp = new TempDatabase();
        CreateVersionOneDatabase(temp.DatabasePath);
        SeedVersionOneData(temp.DatabasePath, withDuplicates: false);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.NotEmpty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));

        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM app_settings;")));
        Assert.Equal(2, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM subjects;")));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM study_tasks;")));
        Assert.Equal("Test görev", (await ScalarAsync(connection, "SELECT title FROM study_tasks WHERE id = 1;"))?.ToString());
        Assert.Equal("Matematik", (await ScalarAsync(connection, "SELECT name FROM subjects WHERE id = 1;"))?.ToString());

        await using var fkCommand = connection.CreateCommand();
        fkCommand.CommandText = "PRAGMA foreign_key_check;";
        await using var fkReader = await fkCommand.ExecuteReaderAsync();
        Assert.False(await fkReader.ReadAsync());
    }

    [Fact]
    public async Task VersionOneWithDuplicateSubjects_KeepsDataAndSkipsUniqueIndex()
    {
        using var temp = new TempDatabase();
        CreateVersionOneDatabase(temp.DatabasePath);
        SeedVersionOneData(temp.DatabasePath, withDuplicates: true);

        var warnings = await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Contains(warnings, w => w.Contains("Benzersiz indeks kurulamadı"));
        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(3, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM subjects;")));
    }

    [Fact]
    public async Task SecondMigrationRun_IsIdempotent()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        // İkinci çalışta migrasyon gerekmediği için yeni yedek oluşmaz.
        Assert.Empty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
    }

    private static void CreateVersionOneDatabase(string path)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        }.ToString();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = DatabaseSchema.Version1Script;
        command.ExecuteNonQuery();
    }

    private static void SeedVersionOneData(string path, bool withDuplicates)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWrite,
            Pooling = false
        }.ToString();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO app_settings (key, value) VALUES ('theme', 'dark');
            INSERT INTO subjects (id, name, category, sort_order) VALUES (1, 'Matematik', 'school', 1);
            INSERT INTO subjects (id, name, category, sort_order) VALUES (2, 'Fizik', 'school', 2);
            INSERT INTO study_tasks (id, title, subject_id) VALUES (1, 'Test görev', 1);
            """;
        command.ExecuteNonQuery();

        if (withDuplicates)
        {
            command.CommandText = "INSERT INTO subjects (id, name, category, sort_order) VALUES (3, 'Matematik', 'school', 3);";
            command.ExecuteNonQuery();
        }
    }

    private static async Task<object?> ScalarAsync(SqliteConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }
}
