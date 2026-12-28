using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public sealed class AutomaticBackupTests
{
    [Fact]
    public async Task AutomaticBackup_CreatesFullZip_AndSkipsSameDay()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var backup = new BackupService(temp.Context);
        var storage = CreateStorage(temp);
        var current = new DateTime(2026, 12, 28, 10, 15, 0);
        using var service = new AutomaticBackupService(
            backup, attachments: storage, now: () => current);

        var first = await service.RunIfDueAsync();

        Assert.NotNull(first);
        Assert.StartsWith("studyos_auto_", Path.GetFileName(first), StringComparison.Ordinal);
        using (var archive = ZipFile.OpenRead(first!))
        {
            Assert.NotNull(archive.GetEntry("database.db"));
            Assert.NotNull(archive.GetEntry("manifest.json"));
        }

        current = current.AddHours(2);
        var second = await service.RunIfDueAsync();

        Assert.Null(second);
        Assert.Single(Directory.GetFiles(temp.BackupDirectory, "studyos_auto_*.zip"));
    }

    [Fact]
    public async Task AutomaticBackup_KeepsSeven_AndPreservesOtherBackupTypes()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var backup = new BackupService(temp.Context);
        var storage = CreateStorage(temp);
        var manual = Path.Combine(temp.BackupDirectory, "studyos_manual_20260101_000000.db");
        var full = Path.Combine(temp.BackupDirectory, "studyos_full_20260101_000000.zip");
        var migration = Path.Combine(temp.BackupDirectory, "studyos_pre_v39_20260101_000000.db");
        File.WriteAllText(manual, "manual");
        File.WriteAllText(full, "full");
        File.WriteAllText(migration, "migration");
        var start = new DateTime(2026, 1, 1, 9, 0, 0);

        for (var day = 0; day < 8; day++)
        {
            var result = await backup.RunAutomaticIfDueAsync(
                start.AddDays(day), temp.BackupDirectory, storage);
            Assert.NotNull(result);
        }

        var automaticFiles = Directory.GetFiles(temp.BackupDirectory, "studyos_auto_*.zip");
        Assert.Equal(BackupService.AutomaticBackupRetentionCount, automaticFiles.Length);
        Assert.DoesNotContain(automaticFiles, path => path.Contains("20260101_090000", StringComparison.Ordinal));
        Assert.Contains(automaticFiles, path => path.Contains("20260108_090000", StringComparison.Ordinal));
        Assert.True(File.Exists(manual));
        Assert.True(File.Exists(full));
        Assert.True(File.Exists(migration));
    }

    [Fact]
    public async Task AutomaticBackup_FailedRun_PreservesExistingAutomaticBackup()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var backup = new BackupService(temp.Context);
        var storage = CreateStorage(temp);
        var existing = Path.Combine(temp.BackupDirectory, "studyos_auto_20260101_090000.zip");
        File.WriteAllText(existing, "old automatic backup");
        var now = new DateTime(2026, 1, 2, 9, 0, 0);
        // Aynı addaki hedef bir dizin olduğunda File.Move başarısız olur;
        // bu, temizlik öncesi hata senaryosunu güvenli şekilde üretir.
        Directory.CreateDirectory(Path.Combine(
            temp.BackupDirectory, $"studyos_auto_{now:yyyyMMdd_HHmmss}.zip"));

        await Assert.ThrowsAnyAsync<Exception>(() =>
            backup.RunAutomaticIfDueAsync(now, temp.BackupDirectory, storage));

        Assert.True(File.Exists(existing));
        Assert.Equal("old automatic backup", await File.ReadAllTextAsync(existing));
    }

    private static AttachmentStorageService CreateStorage(TempDatabase temp) =>
        new(Path.Combine(temp.DirectoryPath, "attachments"));
}
