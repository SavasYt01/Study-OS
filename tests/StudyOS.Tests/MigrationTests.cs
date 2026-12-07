using System.IO;
using System.Security.Cryptography;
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

        var backup = Assert.Single(Directory.GetFiles(temp.BackupDirectory, "*.db"));
        await DatabaseMigrationService.VerifyBackupAsync(backup, 0);
        Assert.Single(Directory.GetFiles(temp.DirectoryPath, "studyos_replace_backup_*.db"));
        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));

        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM app_settings;")));
        Assert.Equal(2, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM subjects;")));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM study_tasks;")));
        Assert.Equal("Test görev", (await ScalarAsync(connection, "SELECT title FROM study_tasks WHERE id = 1;"))?.ToString());
        Assert.Equal("Matematik", (await ScalarAsync(connection, "SELECT name FROM subjects WHERE id = 1;"))?.ToString());

        await using var identityCommand = connection.CreateCommand();
        identityCommand.CommandText = "SELECT key FROM app_settings ORDER BY key;";
        var settingsKeys = new List<string>();
        await using (var reader = await identityCommand.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync()) settingsKeys.Add(reader.GetString(0));
        }
        Assert.Equal(["theme"], settingsKeys);
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM study_tasks WHERE id = 1;")));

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

    [Fact]
    public async Task FutureDatabaseVersion_IsRejectedWithoutDowngrade()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await using (var connection = await temp.Context.CreateConnectionAsync())
        {
            await using var command = connection.CreateCommand();
            command.CommandText = $"UPDATE schema_version SET version = {DatabaseSchema.CurrentVersion + 1};";
            await command.ExecuteNonQueryAsync();
        }

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory));

        Assert.Contains("daha yeni", exception.Message);
        await using var check = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion + 1, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Empty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
    }

    [Fact]
    public async Task VersionFiveDatabase_UpgradesToSix_WithAdditiveTablesAndBackfill()
    {
        using var temp = new TempDatabase();
        CreateVersionFiveDatabase(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        var backup = Assert.Single(Directory.GetFiles(temp.BackupDirectory, "*.db"));
        await DatabaseMigrationService.VerifyBackupAsync(backup, DatabaseSchema.Version5);
        await using var connection = await temp.Context.CreateConnectionAsync();
        foreach (var table in DatabaseSchema.Version6Tables
                     .Concat(DatabaseSchema.Version7Tables)
                     .Concat(DatabaseSchema.Version8Tables)
                     .Concat(DatabaseSchema.Version9Tables)
                     .Concat(DatabaseSchema.Version10Tables)
                     .Concat(DatabaseSchema.Version11Tables)
                     .Concat(DatabaseSchema.Version12Tables))
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }

        Assert.Equal("unknown", (await ScalarAsync(connection,
            "SELECT previous_status FROM topic_archive_states;"))?.ToString());
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM question_error_review_links WHERE question_id = 1;")));
        Assert.Equal(2, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM legacy_review_schedule;")));

        await using var fkCommand = connection.CreateCommand();
        fkCommand.CommandText = "PRAGMA foreign_key_check;";
        await using var fkReader = await fkCommand.ExecuteReaderAsync();
        Assert.False(await fkReader.ReadAsync());
    }

    [Fact]
    public async Task FileGate_BlocksFileReplacement_WhileConnectionIsOpen()
    {
        using var temp = new TempDatabase();
        await using (var connection = await temp.Context.CreateConnectionAsync())
        {
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                DatabaseFileGate.WaitForQuiescenceAsync(temp.DatabasePath, timeoutMilliseconds: 50));

            Assert.Contains("açık bağlantı", exception.Message, StringComparison.Ordinal);
        }

        await DatabaseFileGate.WaitForQuiescenceAsync(temp.DatabasePath, timeoutMilliseconds: 50);
    }

    [Fact]
    public async Task FileGate_ExclusiveLease_BlocksNewConnections_UntilReleased()
    {
        using var temp = new TempDatabase();
        using var cts = new CancellationTokenSource(5000);
        Task attempt;

        using (await DatabaseFileGate.EnterExclusiveAsync(temp.DatabasePath, timeoutMilliseconds: 1000))
        {
            attempt = Task.Run(async () =>
            {
                await DatabaseFileGate.EnterAsync(temp.DatabasePath, cts.Token);
                DatabaseFileGate.Exit(temp.DatabasePath);
            }, cts.Token);

            await Task.Delay(150);
            Assert.False(attempt.IsCompleted);
        }

        await attempt.WaitAsync(TimeSpan.FromSeconds(2));
        await DatabaseFileGate.EnterAsync(temp.DatabasePath);
        DatabaseFileGate.Exit(temp.DatabasePath);
    }

    [Fact]
    public async Task FileGate_ExclusiveLease_ReleasesGate_WhenQuiescenceTimesOut()
    {
        using var temp = new TempDatabase();
        await using (var connection = await temp.Context.CreateConnectionAsync())
        {
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                DatabaseFileGate.EnterExclusiveAsync(temp.DatabasePath, timeoutMilliseconds: 50));

            Assert.Contains("açık bağlantı", exception.Message, StringComparison.Ordinal);
        }

        // Zaman aşımı kilidi sızdırmamalı; sonraki işlemler devam edebilmeli.
        using (await DatabaseFileGate.EnterExclusiveAsync(temp.DatabasePath, timeoutMilliseconds: 1000)) { }
        await DatabaseFileGate.WaitForQuiescenceAsync(temp.DatabasePath, timeoutMilliseconds: 1000);
    }

    [Fact]
    public async Task FileGate_ExclusiveLease_SerializesConcurrentReplacers()
    {
        using var temp = new TempDatabase();
        using var first = await DatabaseFileGate.EnterExclusiveAsync(temp.DatabasePath, timeoutMilliseconds: 1000);
        using var cts = new CancellationTokenSource(150);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            DatabaseFileGate.EnterExclusiveAsync(temp.DatabasePath, cts.Token, 1000));
    }

    [Fact]
    public async Task VersionOneMigration_BlocksNewConnections_DuringFileReplace()
    {
        using var temp = new TempDatabase();
        CreateVersionOneDatabase(temp.DatabasePath);
        SeedVersionOneData(temp.DatabasePath, withDuplicates: false);

        var blocked = false;
        var service = new DatabaseMigrationService(
            temp.DatabasePath,
            temp.BackupDirectory,
            (source, destination, backup) =>
            {
                // Gerçek File.Replace anında yeni bağlantı denemesi kilitle
                // karşılaşmalı; aksi halde dosya açıkken değiştirilebilir.
                using var cts = new CancellationTokenSource(2000);
                blocked = Task.Run(async () =>
                {
                    try
                    {
                        await DatabaseFileGate.EnterAsync(destination, cts.Token);
                        DatabaseFileGate.Exit(destination);
                        return false;
                    }
                    catch (OperationCanceledException)
                    {
                        return true;
                    }
                }, cts.Token).GetAwaiter().GetResult();

                File.Replace(source, destination, backup);
            });

        await service.MigrateAsync();

        Assert.True(blocked);
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
    }

    [Fact]
    public async Task VersionOneLabelWithNewerTables_IsRejectedWithoutChangingFile()
    {
        using var temp = new TempDatabase();
        CreateVersionOneDatabase(temp.DatabasePath);
        CreateVersionOneLabelWithNewerTables(temp.DatabasePath);
        var originalHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(temp.DatabasePath)));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory));

        Assert.Contains("daha yeni tablolar", exception.Message);
        Assert.Equal(originalHash, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(temp.DatabasePath))));
        Assert.Empty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
        Assert.Empty(Directory.GetFiles(temp.DirectoryPath, "studyos_failed_migration_*.db"));
    }

    [Fact]
    public async Task VersionOneLabelWithUnknownTable_IsRejectedWithoutChangingFile()
    {
        using var temp = new TempDatabase();
        CreateVersionOneDatabase(temp.DatabasePath);
        CreateVersionOneLabelWithUnknownTable(temp.DatabasePath);
        var originalHash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(temp.DatabasePath)));

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory));

        Assert.Contains("Bilinmeyen tablolar", exception.Message);
        Assert.Equal(originalHash, Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(temp.DatabasePath))));
        Assert.Empty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
    }

    [Theory]
    [InlineData(DatabaseSchema.Version5, "script:0")]
    [InlineData(DatabaseSchema.Version6, "script:0")]
    [InlineData(DatabaseSchema.Version7, "script:0")]
    [InlineData(DatabaseSchema.Version7, "after-commit")]
    public async Task InPlaceMigration_RollsBackWhenAStepFails(int version, string failurePhase)
    {
        using var temp = new TempDatabase();
        switch (version)
        {
            case DatabaseSchema.Version5:
                CreateVersionFiveDatabase(temp.DatabasePath);
                break;
            case DatabaseSchema.Version6:
                CreateVersionSixDatabase(temp.DatabasePath);
                break;
            default:
                CreateVersionSevenDatabase(temp.DatabasePath);
                break;
        }

        var service = new DatabaseMigrationService(
            temp.DatabasePath,
            temp.BackupDirectory,
            File.Replace,
            (phase, _) => phase == failurePhase
                ? throw new IOException($"Simüle edilen migration hatası: {phase}")
                : Task.CompletedTask);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.MigrateAsync());

        Assert.Contains("otomatik olarak geri konuldu", exception.Message);
        Assert.Equal(version, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal("ok", (await ScalarAsync(connection, "PRAGMA integrity_check;"))?.ToString());
        await using var fk = connection.CreateCommand();
        fk.CommandText = "PRAGMA foreign_key_check;";
        await using var fkReader = await fk.ExecuteReaderAsync();
        Assert.False(await fkReader.ReadAsync());
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM subjects WHERE id = 1 AND name = 'Matematik';")));
        Assert.NotEmpty(Directory.GetFiles(temp.DirectoryPath, "studyos_failed_migration_*.db"));
    }

    [Fact]
    public async Task VersionOneMigration_RollsBackWhenPostSwapVerificationFails()
    {
        using var temp = new TempDatabase();
        CreateVersionOneDatabase(temp.DatabasePath);
        SeedVersionOneData(temp.DatabasePath, withDuplicates: false);

        var replaceAttempts = 0;
        var service = new DatabaseMigrationService(
            temp.DatabasePath,
            temp.BackupDirectory,
            (source, destination, backup) =>
            {
                File.Replace(source, destination, backup);
                if (++replaceAttempts == 1)
                {
                    throw new IOException("Simüle edilen doğrulama hatası");
                }
            });
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.MigrateAsync());

        Assert.Contains("otomatik olarak geri konuldu", exception.Message);
        // v1 şeması tek başına schema_version tablosu içermez; kaynak sürüm 0 kabul edilir.
        Assert.Equal(0, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(2, Convert.ToInt32(await ScalarAsync(connection, "SELECT COUNT(*) FROM subjects;")));
        Assert.Equal("Test görev", (await ScalarAsync(connection, "SELECT title FROM study_tasks WHERE id = 1;"))?.ToString());
        Assert.NotEmpty(Directory.GetFiles(temp.DirectoryPath, "studyos_failed_migration_*.db"));
        Assert.Empty(Directory.GetFiles(temp.DirectoryPath, "studyos.migrate.*"));
    }

    private static void CreateVersionFiveDatabase(string path)
    {
        // Havuz açık kalırsa fiziksel bağlantı dosyada kilit bırakır ve rollback
        // File.Replace sırasında "dosya kullanılıyor" hatası alınır; diğer
        // testlerin ClearAllPools() çağrısına bağlı kalmamak için havuz kapalı.
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        void Execute(string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        Execute(DatabaseSchema.Version1Script);
        Execute(DatabaseSchema.SchemaVersionTableScript);
        Execute($"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
        Execute(DatabaseSchema.Version2Script);
        Execute(DatabaseSchema.Version3Script);
        Execute(DatabaseSchema.Version4Script);
        Execute(DatabaseSchema.Version5Script);
        Execute("""
            INSERT INTO subjects (id, name, category) VALUES (1, 'Matematik', 'school');
            INSERT INTO topics (id, subject_id, name, status) VALUES (1, 1, 'Eski konu', 'archived');
            INSERT INTO questions (id, prompt, option_a, option_b, option_c, option_d, correct_option)
                VALUES (1, 'Benzersiz soru', 'A', 'B', 'C', 'D', 'A');
            INSERT INTO question_errors (question_text, is_mastered) VALUES ('Benzersiz soru', 0);
            INSERT INTO flashcards (front, back, is_mastered) VALUES ('word', 'kelime', 0);
            UPDATE schema_version SET version = 5;
            """);
        connection.Close();
    }

    private static void CreateVersionSixDatabase(string path)
    {
        CreateVersionFiveDatabase(path);
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = DatabaseSchema.Version6Script;
        command.ExecuteNonQuery();
        command.CommandText = DatabaseSchema.Version6BackfillScript;
        command.ExecuteNonQuery();
        command.CommandText = $"UPDATE schema_version SET version = {DatabaseSchema.Version6};";
        command.ExecuteNonQuery();
    }

    private static void CreateVersionSevenDatabase(string path)
    {
        CreateVersionSixDatabase(path);
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = DatabaseSchema.Version7Script;
        command.ExecuteNonQuery();
        command.CommandText = $"UPDATE schema_version SET version = {DatabaseSchema.Version7};";
        command.ExecuteNonQuery();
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

    private static void CreateVersionOneLabelWithNewerTables(string path)
    {
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = DatabaseSchema.SchemaVersionTableScript;
        command.ExecuteNonQuery();
        command.CommandText = $"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});";
        command.ExecuteNonQuery();
        command.CommandText = DatabaseSchema.Version2Script;
        command.ExecuteNonQuery();
        command.CommandText = "INSERT INTO student_profile (display_name) VALUES ('Kullanıcı');";
        command.ExecuteNonQuery();
    }

    private static void CreateVersionOneLabelWithUnknownTable(string path)
    {
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = DatabaseSchema.SchemaVersionTableScript;
        command.ExecuteNonQuery();
        command.CommandText = $"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});";
        command.ExecuteNonQuery();
        command.CommandText = "CREATE TABLE gelecek_surum_tablosu (id INTEGER PRIMARY KEY, value TEXT);";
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

    [Fact]
    public async Task VersionNineDatabase_UpgradesToTen_PreservingQuestionErrors()
    {
        using var temp = new TempDatabase();
        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            void Exec(string sql)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            Exec(DatabaseSchema.Version1Script);
            Exec(DatabaseSchema.SchemaVersionTableScript);
            Exec($"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
            Exec(DatabaseSchema.Version2Script);
            Exec(DatabaseSchema.Version3Script);
            Exec(DatabaseSchema.Version4Script);
            Exec(DatabaseSchema.Version5Script);
            Exec(DatabaseSchema.Version6Script);
            Exec(DatabaseSchema.Version7Script);
            Exec(DatabaseSchema.Version8Script);
            Exec(DatabaseSchema.Version9Script);
            Exec("""
                INSERT INTO question_errors (id, question_text, mistake_reason, solution_note, review_interval_days, is_mastered)
                VALUES (11, 'Eski soru', 'İşlem hatası', 'Eski çözüm', 3, 0);
                UPDATE schema_version SET version = 9;
                """);
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var check = await temp.Context.CreateConnectionAsync();
        Assert.Equal("Eski soru", (await ScalarAsync(check, "SELECT question_text FROM question_errors WHERE id = 11;"))?.ToString());
        foreach (var table in DatabaseSchema.Version10Tables)
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
    }

    [Fact]
    public async Task VersionTenDatabase_UpgradesToEleven_PreservingFlashcards()
    {
        using var temp = new TempDatabase();
        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            void Exec(string sql)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            Exec(DatabaseSchema.Version1Script);
            Exec(DatabaseSchema.SchemaVersionTableScript);
            Exec($"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
            Exec(DatabaseSchema.Version2Script);
            Exec(DatabaseSchema.Version3Script);
            Exec(DatabaseSchema.Version4Script);
            Exec(DatabaseSchema.Version5Script);
            Exec(DatabaseSchema.Version6Script);
            Exec(DatabaseSchema.Version7Script);
            Exec(DatabaseSchema.Version8Script);
            Exec(DatabaseSchema.Version9Script);
            Exec(DatabaseSchema.Version10Script);
            Exec("""
                INSERT INTO flashcards (id, level, front, back, review_interval_days, is_mastered)
                VALUES (25, 'A1', 'book', 'kitap', 7, 1);
                UPDATE schema_version SET version = 10;
                """);
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var check = await temp.Context.CreateConnectionAsync();
        Assert.Equal("kitap", (await ScalarAsync(check, "SELECT back FROM flashcards WHERE id = 25;"))?.ToString());
        foreach (var table in DatabaseSchema.Version11Tables)
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
    }

    [Fact]
    public async Task VersionElevenDatabase_UpgradesToTwelve_CreatingLabTables()
    {
        using var temp = new TempDatabase();
        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            void Exec(string sql)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            Exec(DatabaseSchema.Version1Script);
            Exec(DatabaseSchema.SchemaVersionTableScript);
            Exec($"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
            Exec(DatabaseSchema.Version2Script);
            Exec(DatabaseSchema.Version3Script);
            Exec(DatabaseSchema.Version4Script);
            Exec(DatabaseSchema.Version5Script);
            Exec(DatabaseSchema.Version6Script);
            Exec(DatabaseSchema.Version7Script);
            Exec(DatabaseSchema.Version8Script);
            Exec(DatabaseSchema.Version9Script);
            Exec(DatabaseSchema.Version10Script);
            Exec(DatabaseSchema.Version11Script);
            Exec("""
                INSERT INTO irregular_verbs (base, past, participle, meaning_tr)
                VALUES ('go', 'went', 'gone', 'gitmek');
                UPDATE schema_version SET version = 11;
                """);
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var check = await temp.Context.CreateConnectionAsync();
        Assert.Equal("went", (await ScalarAsync(check, "SELECT past FROM irregular_verbs WHERE base='go';"))?.ToString());
        foreach (var table in DatabaseSchema.Version12Tables)
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
    }

    [Fact]
    public async Task VersionTwelveDatabase_UpgradesToThirteen_CreatingPdfTables()
    {
        using var temp = new TempDatabase();
        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            void Exec(string sql)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            Exec(DatabaseSchema.Version1Script);
            Exec(DatabaseSchema.SchemaVersionTableScript);
            Exec($"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
            Exec(DatabaseSchema.Version2Script);
            Exec(DatabaseSchema.Version3Script);
            Exec(DatabaseSchema.Version4Script);
            Exec(DatabaseSchema.Version5Script);
            Exec(DatabaseSchema.Version6Script);
            Exec(DatabaseSchema.Version7Script);
            Exec(DatabaseSchema.Version8Script);
            Exec(DatabaseSchema.Version9Script);
            Exec(DatabaseSchema.Version10Script);
            Exec(DatabaseSchema.Version11Script);
            Exec(DatabaseSchema.Version12Script);
            Exec("""
                INSERT INTO library_items (title, kind, path_or_url)
                VALUES ('Eski PDF', 'pdf', 'C:\\kitaplar\\eski.pdf');
                UPDATE schema_version SET version = 12;
                """);
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var check = await temp.Context.CreateConnectionAsync();
        Assert.Equal("Eski PDF", (await ScalarAsync(check, "SELECT title FROM library_items WHERE kind='pdf';"))?.ToString());
        foreach (var table in DatabaseSchema.Version13Tables)
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
        foreach (var index in new[] { "ix_pdf_bookmarks_item", "ix_pdf_annotations_item_page" })
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='{index}';")));
        }
    }

    [Fact]
    public async Task VersionThirteenDatabase_UpgradesToFourteen_CreatingHabitAndReminderTables()
    {
        using var temp = new TempDatabase();
        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            void Exec(string sql)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            Exec(DatabaseSchema.Version1Script);
            Exec(DatabaseSchema.SchemaVersionTableScript);
            Exec($"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
            Exec(DatabaseSchema.Version2Script);
            Exec(DatabaseSchema.Version3Script);
            Exec(DatabaseSchema.Version4Script);
            Exec(DatabaseSchema.Version5Script);
            Exec(DatabaseSchema.Version6Script);
            Exec(DatabaseSchema.Version7Script);
            Exec(DatabaseSchema.Version8Script);
            Exec(DatabaseSchema.Version9Script);
            Exec(DatabaseSchema.Version10Script);
            Exec(DatabaseSchema.Version11Script);
            Exec(DatabaseSchema.Version12Script);
            Exec(DatabaseSchema.Version13Script);
            Exec("""
                INSERT INTO library_items (title, kind, path_or_url)
                VALUES ('PDF', 'pdf', 'C:\\k\\a.pdf');
                INSERT INTO pdf_reading_state (library_item_id, last_page, zoom)
                VALUES (1, 4, 1.5);
                UPDATE schema_version SET version = 13;
                """);
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var check = await temp.Context.CreateConnectionAsync();
        Assert.Equal("4", (await ScalarAsync(check, "SELECT last_page FROM pdf_reading_state;"))?.ToString());
        foreach (var table in DatabaseSchema.Version14Tables)
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
        foreach (var index in new[] { "ix_habit_completions_habit", "ix_reminders_active" })
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='{index}';")));
        }
    }

    [Fact]
    public async Task VersionFourteenDatabase_UpgradesToFifteen_CreatingTargetAndGoalTables()
    {
        using var temp = new TempDatabase();
        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            void Exec(string sql)
            {
                using var cmd = connection.CreateCommand();
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
            foreach (var script in new[]
            {
                DatabaseSchema.Version1Script, DatabaseSchema.SchemaVersionTableScript,
                DatabaseSchema.Version2Script,
                DatabaseSchema.Version3Script, DatabaseSchema.Version4Script,
                DatabaseSchema.Version5Script, DatabaseSchema.Version6Script,
                DatabaseSchema.Version7Script, DatabaseSchema.Version8Script,
                DatabaseSchema.Version9Script, DatabaseSchema.Version10Script,
                DatabaseSchema.Version11Script, DatabaseSchema.Version12Script,
                DatabaseSchema.Version13Script, DatabaseSchema.Version14Script,
            })
            {
                Exec(script);
            }
            Exec($"""
                INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version14});
                INSERT INTO subjects (name, category, sort_order, is_active) VALUES ('Matematik', 'sayısal', 1, 1);
                INSERT INTO exam_results (exam_name, exam_type, exam_date, correct_count, wrong_count, blank_count, net_score)
                VALUES ('Eski Deneme', 'tyt', '2025-05-01', 30, 5, 5, 28.75);
                """);
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        await using var check = await temp.Context.CreateConnectionAsync();
        // Eski veri korunur.
        Assert.Equal("Eski Deneme", (await ScalarAsync(check, "SELECT exam_name FROM exam_results;"))?.ToString());
        foreach (var table in DatabaseSchema.Version15Tables)
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(check,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='ix_weekly_goals_week';")));
    }

    private static async Task<object?> ScalarAsync(SqliteConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }
}
