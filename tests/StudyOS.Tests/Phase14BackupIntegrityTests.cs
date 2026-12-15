using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 14 — veri bütünlüğü: bozuk/eksik yedekler geri yüklenmez, mevcut
/// veritabanı her senaryoda değişmeden kalır ve hata dürüstçe bildirilir.
/// </summary>
public class Phase14BackupIntegrityTests
{
    [Fact]
    public async Task Restore_CorruptDatabaseFile_RejectsWithoutTouchingTarget()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (201, 'Korunan konu', 'school');");

        var corrupt = Path.Combine(temp.DirectoryPath, "corrupt.db");
        await File.WriteAllTextAsync(corrupt, "bu bir sqlite dosyası değil: " + new string('x', 512));

        var service = new BackupService(temp.Context);
        await Assert.ThrowsAnyAsync<Exception>(() => service.RestoreAsync(corrupt));

        // Hedef veritabanı aynen korunmuş olmalı.
        var rows = await entities.QueryAsync("SELECT name FROM subjects WHERE id = 201;");
        Assert.Single(rows);
        Assert.Equal("Korunan konu", rows[0].Text("name"));
        Assert.Equal(DatabaseSchema.CurrentVersion,
            await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        // Yarım bırakılmış geçici dosya kalmamalı.
        Assert.Empty(Directory.GetFiles(temp.DirectoryPath, "studyos.restore.*"));
    }

    [Fact]
    public async Task Restore_TruncatedDatabaseFile_RejectsWithoutTouchingTarget()
    {
        // Geçerli bir yedeğin ilk 100 baytı: başlık doğru ama içerik kesik.
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (202, 'Yerinde', 'school');");

        var fullBackup = await new BackupService(temp.Context).CreateBackupAsync();
        var truncated = Path.Combine(temp.DirectoryPath, "truncated.db");
        var bytes = await File.ReadAllBytesAsync(fullBackup);
        await File.WriteAllBytesAsync(truncated, bytes[..Math.Min(100, bytes.Length)]);

        var service = new BackupService(temp.Context);
        await Assert.ThrowsAnyAsync<Exception>(() => service.RestoreAsync(truncated));

        var rows = await entities.QueryAsync("SELECT name FROM subjects WHERE id = 202;");
        Assert.Single(rows);
        Assert.Equal("Yerinde", rows[0].Text("name"));
    }

    [Fact]
    public async Task Restore_NonexistentBackup_ThrowsClearError()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new BackupService(temp.Context);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.RestoreAsync(Path.Combine(temp.DirectoryPath, "yok.db")));
        Assert.Contains("bulunamadı", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Restore_ZipWithoutDatabase_ThrowsAndKeepsTarget()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (203, 'Dokunulmaz', 'school');");

        // database.db içermeyen bozuk paket.
        var badZip = Path.Combine(temp.DirectoryPath, "no-db.zip");
        using (var stream = File.Create(badZip))
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
        {
            var entry = archive.CreateEntry("manifest.json");
            using var writer = new StreamWriter(entry.Open());
            await writer.WriteAsync("{\"formatVersion\":1}");
        }

        var service = new BackupService(temp.Context);
        await Assert.ThrowsAnyAsync<Exception>(() => service.RestoreAsync(badZip));

        var rows = await entities.QueryAsync("SELECT name FROM subjects WHERE id = 203;");
        Assert.Single(rows);
        Assert.Equal("Dokunulmaz", rows[0].Text("name"));
    }

    [Fact]
    public async Task Restore_ZipWithGarbageDatabase_ThrowsAndKeepsTarget()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (204, 'Sağlam', 'school');");

        var badZip = Path.Combine(temp.DirectoryPath, "garbage-db.zip");
        using (var stream = File.Create(badZip))
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
        {
            var entry = archive.CreateEntry("database.db");
            using var writer = new StreamWriter(entry.Open());
            await writer.WriteAsync(Encoding.UTF8.GetString(Encoding.UTF8.GetBytes("garbage")));
        }

        var service = new BackupService(temp.Context);
        await Assert.ThrowsAnyAsync<Exception>(() => service.RestoreAsync(badZip));

        var rows = await entities.QueryAsync("SELECT name FROM subjects WHERE id = 204;");
        Assert.Single(rows);
        Assert.Equal("Sağlam", rows[0].Text("name"));
    }

    [Fact]
    public async Task Restore_ReportsCorruptAttachmentWithoutFailingDatabaseRestore()
    {
        // Sağlama toplamı uyuşmayan ek raporlanır (bozuk), DB yine geri yüklenir.
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var attachmentsDir = Path.Combine(temp.DirectoryPath, "attachments");
        var storage = new AttachmentStorageService(attachmentsDir);
        var entities = new EntityRepository(temp.Context);
        var wrongService = new WrongQuestionService(entities, storage);

        var sourceDir = Path.Combine(temp.DirectoryPath, "src");
        Directory.CreateDirectory(sourceDir);
        var img = AttachmentStorageTests.WriteSamplePng(Path.Combine(sourceDir, "q.png"));
        var id = await wrongService.CreateAsync(new WrongQuestionDraft(
            "Bozuk ek testi", null, null, "Dikkat", "Not",
            WrongQuestionMetadata.Normal, null, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), 1, false),
            img);

        var backupService = new BackupService(temp.Context);
        var zipPath = await backupService.CreateFullBackupAsync(temp.BackupDirectory, storage);

        // Paketteki ek içeriğini değiştir (sağlama bozulur), sonra geri yükle.
        using (var stream = File.Open(zipPath, FileMode.Open, FileAccess.ReadWrite))
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update))
        {
            var entry = archive.GetEntry("attachments/" + storage.ListRelativeFiles()[0]);
            Assert.NotNull(entry);
            entry!.Delete();
            var rewritten = archive.CreateEntry("attachments/" + storage.ListRelativeFiles()[0]);
            using var writer = new StreamWriter(rewritten.Open());
            await writer.WriteAsync("bozuk icerik");
        }

        storage.DeleteErrorFolder(id);
        var report = await backupService.RestoreWithReportAsync(zipPath, storage);

        Assert.NotEmpty(report.MissingAttachments);
        Assert.Contains(report.MissingAttachments, m => m.Contains("bozuk sağlama", StringComparison.OrdinalIgnoreCase));
        // DB geri yüklendi mi?
        var restored = await wrongService.GetAsync(id);
        Assert.NotNull(restored);
    }
}
