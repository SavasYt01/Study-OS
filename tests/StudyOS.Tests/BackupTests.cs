using System.IO;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class BackupTests
{
    [Fact]
    public async Task ManualBackups_AreValidatedAndGetUniqueNames()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new BackupService(temp.Context);

        var first = await service.CreateBackupAsync();
        var second = await service.CreateBackupAsync();

        Assert.NotEqual(first, second);
        Assert.True(new FileInfo(first).Length > 0);
        Assert.True(new FileInfo(second).Length > 0);
        await DatabaseMigrationService.VerifyBackupAsync(first, DatabaseSchema.CurrentVersion);
        await DatabaseMigrationService.VerifyBackupAsync(second, DatabaseSchema.CurrentVersion);
    }

    [Fact]
    public async Task Restore_RejectsNewerBackupWithoutTouchingDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var newerBackup = Path.Combine(temp.DirectoryPath, "future.db");
        File.Copy(temp.DatabasePath, newerBackup);
        await using (var connection = new SqliteConnection($"Data Source={newerBackup};Pooling=false"))
        {
            await connection.OpenAsync();
            await using var command = connection.CreateCommand();
            command.CommandText = $"UPDATE schema_version SET version = {DatabaseSchema.CurrentVersion + 1};";
            await command.ExecuteNonQueryAsync();
            command.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
            await command.ExecuteScalarAsync();
        }

        var service = new BackupService(temp.Context);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RestoreAsync(newerBackup));

        Assert.Contains("daha yeni", exception.Message);
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Empty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
    }

    [Fact]
    public async Task Restore_ValidatesOldBackupThenMigratesItSafely()
    {
        using var temp = new TempDatabase();
        var oldBackup = Path.Combine(temp.DirectoryPath, "v5-backup.db");
        CreateVersionFiveBackup(oldBackup, temp.DirectoryPath, temp.BackupDirectory);
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        await new BackupService(temp.Context).RestoreAsync(oldBackup);

        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Equal("Geri yüklenen", (await ScalarAsync(connection,
            "SELECT name FROM subjects WHERE id = 7;"))?.ToString());
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM study_tasks WHERE id = 9;")));
        Assert.True(Directory.GetFiles(temp.BackupDirectory, "*.db").Length >= 2);
        foreach (var table in DatabaseSchema.Version6Tables
                     .Concat(DatabaseSchema.Version7Tables)
                     .Concat(DatabaseSchema.Version8Tables))
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
    }

    [Fact]
    public async Task SettingsRestoreCommand_UsesConfirmationAndFilePicker()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var profiles = new StudentProfileRepository(temp.Context);
        await profiles.SaveAsync(new StudentProfile
        {
            DisplayName = "Özgün profil", GradeLevel = 11, ScopeSchool = true, DailyTargetMinutes = 60
        }, [], []);
        var backupPath = await new BackupService(temp.Context).CreateBackupAsync();
        await new EntityRepository(temp.Context).ExecuteAsync(
            "UPDATE student_profile SET display_name = 'Sonradan değiştirildi';");

        var confirmation = new AcceptingConfirmation();
        var viewModel = new SettingsViewModel(profiles, new BackupService(temp.Context), confirmation);
        viewModel.RequestRestoreFile += () => backupPath;

        await viewModel.RestoreCommand.ExecuteAsync(null);

        Assert.True(confirmation.WasCalled);
        Assert.Null(viewModel.ErrorMessage);
        Assert.Equal(backupPath, viewModel.LastBackupPath);
        Assert.Contains("11. sınıf", viewModel.Summary);
        Assert.Equal("Özgün profil", (await profiles.LoadAsync())!.DisplayName);
    }

    [Fact]
    public async Task Restore_RollsBackToOriginalDatabase_WhenMigrationFailsAfterSwap()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await new EntityRepository(temp.Context).ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (101, 'Korunan', 'school');");
        var oldBackup = Path.Combine(temp.DirectoryPath, "v5-backup.db");
        CreateVersionFiveBackup(oldBackup, temp.DirectoryPath, temp.BackupDirectory);

        var service = new BackupService(temp.Context, (_, _) =>
            throw new InvalidOperationException("Simüle edilen migrasyon hatası"), File.Replace);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RestoreAsync(oldBackup));

        Assert.Contains("otomatik olarak geri konuldu", exception.Message);
        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Equal("Korunan", (await ScalarAsync(connection, "SELECT name FROM subjects WHERE id = 101;"))?.ToString());
        Assert.Equal(0, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM subjects WHERE name = 'Geri yüklenen';")));
        Assert.NotEmpty(Directory.GetFiles(temp.DirectoryPath, "studyos_failed_restore_*.db"));
        Assert.Empty(Directory.GetFiles(temp.DirectoryPath, "studyos.restore.*"));
    }

    [Fact]
    public async Task Restore_KeepsOldTargetVersion_WhenMigrationFailsAfterSwap()
    {
        using var temp = new TempDatabase();
        var oldTargetBackup = Path.Combine(temp.DirectoryPath, "mevcut-v5.db");
        CreateVersionFiveBackup(oldTargetBackup, temp.DirectoryPath, temp.BackupDirectory, "Mevcut v5 verisi");
        File.Copy(oldTargetBackup, temp.DatabasePath, overwrite: true);
        var restoreBackup = Path.Combine(temp.DirectoryPath, "restore-v5.db");
        CreateVersionFiveBackup(restoreBackup, temp.DirectoryPath, temp.BackupDirectory, "Geri yüklenen v5");
        Assert.Equal(DatabaseSchema.Version5, await DatabaseMigrationService.ReadVersionAsync(temp.Context));

        var service = new BackupService(
            temp.Context,
            (path, token) => new DatabaseMigrationService(
                path, temp.BackupDirectory, File.Replace,
                (phase, _) => phase == "after-commit"
                    ? throw new IOException("Simüle edilen migration hatası")
                    : Task.CompletedTask).MigrateAsync(token),
            File.Replace);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.RestoreAsync(restoreBackup));

        Assert.Contains("otomatik olarak geri konuldu", exception.Message);
        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.Version5, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Equal("Mevcut v5 verisi", (await ScalarAsync(connection,
            "SELECT name FROM subjects WHERE id = 7;"))?.ToString());
        Assert.Equal(0, Convert.ToInt32(await ScalarAsync(connection,
            "SELECT COUNT(*) FROM subjects WHERE name = 'Geri yüklenen v5';")));
        Assert.NotEmpty(Directory.GetFiles(temp.DirectoryPath, "studyos_failed_restore_*.db"));
    }

    [Fact]
    public async Task Restore_LeavesTargetUnchanged_WhenFileReplaceFails()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await new EntityRepository(temp.Context).ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (102, 'Yerinde kalan', 'school');");
        var oldBackup = Path.Combine(temp.DirectoryPath, "v5-backup.db");
        CreateVersionFiveBackup(oldBackup, temp.DirectoryPath, temp.BackupDirectory);

        var service = new BackupService(
            temp.Context,
            (path, token) => new DatabaseMigrationService(path, temp.BackupDirectory).MigrateAsync(token),
            (_, _, _) => throw new IOException("Simüle edilen dosya değiştirme hatası"));
        await Assert.ThrowsAsync<IOException>(() => service.RestoreAsync(oldBackup));

        await using var connection = await temp.Context.CreateConnectionAsync();
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Equal("Yerinde kalan", (await ScalarAsync(connection, "SELECT name FROM subjects WHERE id = 102;"))?.ToString());
        Assert.Empty(Directory.GetFiles(temp.DirectoryPath, "studyos_failed_restore_*.db"));
    }

    [Fact]
    public async Task FullBackupZip_IncludesAttachmentsAndManifest_AndReportsMissingAttachments()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var attachmentsDir = Path.Combine(temp.DirectoryPath, "attachments");
        var sourceDir = Path.Combine(temp.DirectoryPath, "src");
        Directory.CreateDirectory(sourceDir);

        var entities = new EntityRepository(temp.Context);
        var storage = new AttachmentStorageService(attachmentsDir);
        var wrongService = new WrongQuestionService(entities, storage);
        var img = AttachmentStorageTests.WriteSamplePng(Path.Combine(sourceDir, "q.png"));
        var id = await wrongService.CreateAsync(new WrongQuestionDraft(
            "Yedeklenecek soru", null, null, "Dikkat hatası", "Not",
            WrongQuestionMetadata.Normal, null, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1, false),
            img);

        var backupService = new BackupService(temp.Context);
        var zipPath = await backupService.CreateFullBackupAsync(temp.BackupDirectory, storage);
        Assert.EndsWith(".zip", zipPath, StringComparison.OrdinalIgnoreCase);
        Assert.True(File.Exists(zipPath));

        // Soruyu ve ek dosyasını sil, sonra ZIP'ten geri yükle.
        await wrongService.DeleteAsync(id);
        Assert.Empty(storage.ListRelativeFiles());

        var report = await backupService.RestoreWithReportAsync(zipPath, storage);
        Assert.Equal(1, report.RestoredAttachments);
        Assert.Empty(report.MissingAttachments);
        var restoredItem = await wrongService.GetAsync(id);
        Assert.NotNull(restoredItem);
        Assert.True(restoredItem.HasQuestionImage);

        // Görsel silinmişken DB-only geri yükleme yapıldığında eksik ek raporlanır.
        var dbBackup = await backupService.CreateBackupAsync();
        storage.DeleteErrorFolder(id);
        var dbOnlyReport = await backupService.RestoreWithReportAsync(dbBackup, storage);
        Assert.Single(dbOnlyReport.MissingAttachments);
    }

    [Fact]
    public async Task ZipRestore_DbFailure_KeepsOriginalDatabaseIntact()
    {
        // B15: ZIP restore'da ekler DB'den ÖNCE kopyalanır; DB değişimi en son ve
        // başarısız olursa mevcut veritabanı bozulmadan kalmalıdır.
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var attachmentsDir = Path.Combine(temp.DirectoryPath, "attachments");
        var storage = new AttachmentStorageService(attachmentsDir);
        var entities = new EntityRepository(temp.Context);
        var wrongService = new WrongQuestionService(entities, storage);
        var sourceDir = Path.Combine(temp.DirectoryPath, "source");
        Directory.CreateDirectory(sourceDir);
        var image = AttachmentStorageTests.WriteSamplePng(Path.Combine(sourceDir, "question.png"));

        var id = await wrongService.CreateAsync(new WrongQuestionDraft(
            "B15 sorusu", null, null, "Dikkat hatası", "Not",
            WrongQuestionMetadata.Normal, null, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1, false), image);

        var backupService = new BackupService(temp.Context);
        var goodZip = await backupService.CreateFullBackupAsync(temp.BackupDirectory, storage);
        var relativeAttachment = Assert.Single(storage.ListRelativeFiles());
        var currentAttachment = Path.Combine(
            storage.RootDirectory, relativeAttachment.Replace('/', Path.DirectorySeparatorChar));
        var currentBytes = new byte[] { 1, 2, 3, 4, 5 };
        await File.WriteAllBytesAsync(currentAttachment, currentBytes);

        // Geçersiz (daha yeni sürümlü) bir DB içeren ZIP üret: iyi zip'i kopyala,
        // içindeki database.db'yi boz ve manifest sürümünü yükselt.
        var badZip = Path.Combine(temp.BackupDirectory, "bad.zip");
        using (var archive = System.IO.Compression.ZipFile.Open(goodZip, System.IO.Compression.ZipArchiveMode.Update))
        {
            var dbEntry = archive.GetEntry("database.db")!;
            dbEntry.Delete();
            var broken = archive.CreateEntry("database.db");
            await using var writer = new StreamWriter(broken.Open());
            await writer.WriteAsync("bu bir sqlite dosyasi degildir");
        }

        var before = await wrongService.GetAsync(id);
        Assert.NotNull(before);

        await Assert.ThrowsAnyAsync<Exception>(() => backupService.RestoreWithReportAsync(badZip, storage));

        var after = await wrongService.GetAsync(id);
        Assert.NotNull(after);
        Assert.Equal(before!.QuestionText, after.QuestionText);
        Assert.True(System.Linq.Enumerable.SequenceEqual(currentBytes, await File.ReadAllBytesAsync(currentAttachment)),
            "DB restore başarısız olduğunda mevcut ek dosya da korunmalıdır.");
    }

    private sealed class AcceptingConfirmation : IDeleteConfirmation
    {        public bool WasCalled { get; private set; }

        public bool Confirm(string title, string message)
        {
            WasCalled = true;
            return true;
        }
    }

    private static void CreateVersionFiveBackup(
        string backupPath, string directoryPath, string backupDirectory, string subjectName = "Geri yüklenen")
    {
        Directory.CreateDirectory(backupDirectory);
        var sourcePath = Path.Combine(directoryPath, "v5-source.db");
        using var connection = new SqliteConnection($"Data Source={sourcePath};Pooling=false");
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
            INSERT INTO subjects (id, name, category) VALUES (7, 'Geri yüklenen', 'school');
            INSERT INTO study_tasks (id, title, subject_id) VALUES (9, 'Geri görev', 7);
            UPDATE schema_version SET version = 5;
            """);
        Execute($"UPDATE subjects SET name = '{subjectName.Replace("'", "''", StringComparison.Ordinal)}' WHERE id = 7;");
        Execute($"VACUUM INTO '{backupPath.Replace("'", "''", StringComparison.Ordinal)}';");
        connection.Close();
        File.Delete(sourcePath);
        foreach (var suffix in new[] { "-wal", "-shm" })
        {
            if (File.Exists(sourcePath + suffix)) File.Delete(sourcePath + suffix);
        }
    }

    [Fact]
    public async Task ZipRestore_ReportsAttachmentsNotReferencedByRestoredDatabase()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var attachmentsDir = Path.Combine(temp.DirectoryPath, "attachments");
        var sourceDir = Path.Combine(temp.DirectoryPath, "src");
        Directory.CreateDirectory(sourceDir);

        var entities = new EntityRepository(temp.Context);
        var storage = new AttachmentStorageService(attachmentsDir);
        var wrongService = new WrongQuestionService(entities, storage);
        var img = AttachmentStorageTests.WriteSamplePng(Path.Combine(sourceDir, "q.png"));
        await wrongService.CreateAsync(new WrongQuestionDraft(
            "Referanslı soru", null, null, "Dikkat hatası", "Not",
            WrongQuestionMetadata.Normal, null, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1, false),
            img);

        var backupService = new BackupService(temp.Context);
        var zipPath = await backupService.CreateFullBackupAsync(temp.BackupDirectory, storage);

        // ZIP'e, manifestte listeli ama geri yüklenecek DB'de referansı olmayan
        // eski (yetim) bir ek ekle.
        var jsonOptions = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)
        {
            WriteIndented = true
        };
        // Yetim ek raporlamasını test ederken de geçerli PNG kullan; içerik
        // doğrulaması ayrı bir güvenlik kuralıdır.
        var staleBytes = File.ReadAllBytes(img);
        var staleHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(staleBytes));
        var badBytes = new byte[] { 9, 8, 7, 6 };
        var badHash = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(badBytes));
        using (var archive = System.IO.Compression.ZipFile.Open(zipPath, System.IO.Compression.ZipArchiveMode.Update))
        {
            var staleEntry = archive.CreateEntry("attachments/stale/old.png");
            await using (var staleStream = staleEntry.Open())
            {
                await staleStream.WriteAsync(staleBytes);
            }

            var badEntry = archive.CreateEntry("attachments/stale/bad.png");
            await using (var badStream = badEntry.Open())
            {
                await badStream.WriteAsync(badBytes);
            }

            var manifestEntry = archive.GetEntry("manifest.json")!;
            BackupManifest manifest;
            await using (var manifestStream = manifestEntry.Open())
            {
                manifest = (await System.Text.Json.JsonSerializer.DeserializeAsync<BackupManifest>(
                    manifestStream, jsonOptions))!;
            }
            var updated = manifest with
            {
                Attachments = manifest.Attachments.Concat(
                    new[]
                    {
                        new BackupAttachmentEntry("stale/old.png", staleBytes.Length, staleHash),
                        new BackupAttachmentEntry("stale/bad.png", badBytes.Length, badHash)
                    }).ToArray()
            };
            manifestEntry.Delete();
            var newManifestEntry = archive.CreateEntry("manifest.json");
            await using var writer = new StreamWriter(newManifestEntry.Open());
            await writer.WriteAsync(System.Text.Json.JsonSerializer.Serialize(updated, jsonOptions));
        }

        var report = await backupService.RestoreWithReportAsync(zipPath, storage);
        Assert.Equal(2, report.RestoredAttachments);
        var missing = Assert.Single(report.MissingAttachments);
        Assert.Contains("stale/bad.png", missing, StringComparison.Ordinal);
        var unreferenced = Assert.Single(report.UnreferencedAttachments);
        Assert.Equal("stale/old.png", unreferenced);
    }

    private static async Task<object?> ScalarAsync(SqliteConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }
}
