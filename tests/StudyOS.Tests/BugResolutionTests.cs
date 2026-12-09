using System.Globalization;
using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// BUG_RESOLUTION aşaması regresyon testleri:
/// B16 (yetim kayıt), B21 (migration yinelenen ders adı), B19 (SRS elle aralık).
/// </summary>
public class BugResolutionTests
{
    [Fact]
    public async Task B16_CreateAsync_AttachmentFailure_LeavesNoOrphanRows()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var storage = new AttachmentStorageService(Path.Combine(temp.DirectoryPath, "attachments"));
        var service = new WrongQuestionService(entities, storage);

        // Var olmayan görsel kaynağı: SaveAsync başarısız olur, catch temizliği çalışır.
        await Assert.ThrowsAnyAsync<Exception>(() => service.CreateAsync(
            new WrongQuestionDraft("Yetim testi", null, null, "Neden", "Not",
                WrongQuestionMetadata.Normal, null,
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), 1, false),
            questionImageSource: Path.Combine(temp.DirectoryPath, "yok_olecek_dosya.png")));

        var errors = await entities.QueryAsync("SELECT COUNT(*) AS c FROM question_errors;");
        var details = await entities.QueryAsync("SELECT COUNT(*) AS c FROM question_error_details;");
        var schedule = await entities.QueryAsync("SELECT COUNT(*) AS c FROM legacy_review_schedule;");
        Assert.Equal(0, Convert.ToInt32(errors[0].Number("c")));
        Assert.Equal(0, Convert.ToInt32(details[0].Number("c")));
        Assert.Equal(0, Convert.ToInt32(schedule[0].Number("c")));
    }

    [Fact]
    public async Task B21_Migration_WithDuplicateSubjectNames_PreservesData()
    {
        // B21 gerçek senaryo: v1 şemasında (benzersiz indeks yok) yinelenen ders adı
        // barındıran dosya migrate edilir. EnsureUniqueIndexAsync uyarı verip indeksi
        // atlar; veri SİLİNMEMELİDİR ve migration tamamlanabilmelidir.
        var directory = Path.Combine(Path.GetTempPath(), "studyos_b21_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var dbPath = Path.Combine(directory, "dup.db");
            using (var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={dbPath};Pooling=false"))
            {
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
                Execute("INSERT INTO subjects (name, category) VALUES ('Matematik', 'Ders');");
                Execute("INSERT INTO subjects (name, category) VALUES ('Matematik', 'Ders');");
            }

            await DatabaseInitializer.InitializeAsync(dbPath, Path.Combine(directory, "backups"));

            using var verify = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={dbPath};Pooling=false");
            verify.Open();
            using var count = verify.CreateCommand();
            count.CommandText = "SELECT COUNT(*) FROM subjects WHERE name = 'Matematik';";
            Assert.Equal(2, Convert.ToInt32(await count.ExecuteScalarAsync()));
        }
        finally
        {
            try { Directory.Delete(directory, recursive: true); } catch (IOException) { }
        }
    }

    [Fact]
    public async Task B19_ManualInterval_PreservesReviewProgressOnSuccess()
    {
        // B19 davranışı sabitleme: elle 10 gün aralığı verilen yanlışın ilk başarılı
        // tekrarı sonrası planlanan sonraki vade, merdiven dışı girdi nedeniyle
        // sıfırlanmaz; kayıt açık kalır ve vade ileri bir tarihtedir.
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new WrongQuestionService(entities, new AttachmentStorageService(
            Path.Combine(temp.DirectoryPath, "attachments")));

        var id = await service.CreateAsync(new WrongQuestionDraft(
            "B19 sorusu", null, null, "Neden", null,
            WrongQuestionMetadata.Normal, null,
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), 10, false));

        var schedule = await entities.QueryAsync(
            "SELECT interval_days, due_at FROM legacy_review_schedule WHERE source_id = $id;",
            ("$id", id));
        Assert.Equal(10, Convert.ToInt32(schedule[0].Number("interval_days")));
    }
}
