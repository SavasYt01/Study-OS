using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P1-02 — v39 veritabanı seviyesi tekillik: koşullu UNIQUE indeks, migration
/// öncesi mükerrer denetimi (veri silmeden durdurma) ve NULL/boş kimlik özgürlüğü.
/// </summary>
public sealed class ExternalEventUniquenessTests
{
    private static async Task<(TempDatabase Temp, EntityRepository Repository)> CreateCurrentAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return (temp, new EntityRepository(temp.Context));
    }

    /// <summary>Güncel şemayı oluşturur, v39 indeksini düşürür ve sürümü v38'e çevirir (gerçek v38 DB simülasyonu).</summary>
    private static async Task CreateVersion38DatabaseAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await using var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=False");
        await connection.OpenAsync();
        await using (var drop = connection.CreateCommand())
        {
            drop.CommandText = "DROP INDEX IF EXISTS ux_external_events_provider_event;";
            await drop.ExecuteNonQueryAsync();
        }
        await using (var version = connection.CreateCommand())
        {
            version.CommandText = $"UPDATE schema_version SET version = {DatabaseSchema.Version38};";
            await version.ExecuteNonQueryAsync();
        }
    }

    private static async Task<long> InsertCourseAsync(EntityRepository repository, string key) =>
        await repository.InsertAsync("external_courses", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["provider_id"] = "sorbil", ["course_key"] = key, ["title"] = "Kurs",
            ["url"] = "", ["status"] = "active"
        });

    private static Task InsertEventAsync(EntityRepository repository, long courseId, string? eventId) =>
        repository.ExecuteAsync(
            """
            INSERT INTO external_learning_events
                (provider_id, course_id, external_event_id, activity_type, activity_date_utc, duration_minutes, data_origin)
            VALUES ('sorbil', $c, $e, 'lesson_completed', '2026-12-21T10:00:00.0000000Z', 25, 'manual');
            """,
            ("$c", courseId), ("$e", (object?)eventId));

    [Fact]
    public async Task V38_To_V39_Migration_CreatesUniqueIndex_AndPreservesData()
    {
        using var temp = new TempDatabase();
        await CreateVersion38DatabaseAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var courseId = await InsertCourseAsync(repository, "kurs-1");
        await InsertEventAsync(repository, courseId, "manual-key-1");

        var migration = new DatabaseMigrationService(temp.DatabasePath, temp.BackupDirectory);
        await migration.MigrateAsync();

        var version = await repository.QueryAsync("SELECT version FROM schema_version ORDER BY rowid DESC LIMIT 1;");
        Assert.Equal(DatabaseSchema.CurrentVersion, Convert.ToInt32(version[0].Number("version")));
        var index = await repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM sqlite_master WHERE type='index' AND name='ux_external_events_provider_event';");
        Assert.Equal(1, Convert.ToInt32(index[0].Number("n")));
        Assert.Single(await repository.QueryAsync("SELECT id FROM external_learning_events;"));

        // İkinci çalıştırma idempotenttir.
        await migration.MigrateAsync();
    }

    [Fact]
    public async Task V39_Migration_StopsOnDuplicateKeys_WithoutDeletingData()
    {
        using var temp = new TempDatabase();
        await CreateVersion38DatabaseAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var courseId = await InsertCourseAsync(repository, "kurs-1");
        await InsertEventAsync(repository, courseId, "manual-dup");
        await InsertEventAsync(repository, courseId, "manual-dup");

        var migration = new DatabaseMigrationService(temp.DatabasePath, temp.BackupDirectory);
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => migration.MigrateAsync());
        Assert.Contains("durduruldu", exception.Message);

        // Hiçbir veri silinmedi; şema sürümü de değişmedi.
        Assert.Equal(2, (await repository.QueryAsync("SELECT id FROM external_learning_events;")).Count);
        var version = await repository.QueryAsync("SELECT version FROM schema_version ORDER BY rowid DESC LIMIT 1;");
        Assert.Equal(DatabaseSchema.Version38, Convert.ToInt32(version[0].Number("version")));
    }

    [Fact]
    public async Task UniqueIndex_AllowsNullAndEmptyEventIds()
    {
        var (temp, repository) = await CreateCurrentAsync();
        using (temp)
        {
            var courseId = await InsertCourseAsync(repository, "kurs-1");
            await InsertEventAsync(repository, courseId, null);
            await InsertEventAsync(repository, courseId, null);
            await InsertEventAsync(repository, courseId, "");
            await InsertEventAsync(repository, courseId, "");

            Assert.Equal(4, (await repository.QueryAsync("SELECT id FROM external_learning_events;")).Count);
        }
    }

    [Fact]
    public async Task Service_SameKeySequential_AndDifferentKeysSameDay_BehaviorPreserved()
    {
        var (temp, repository) = await CreateCurrentAsync();
        using (temp)
        {
            var sorbil = new SorbilIntegrationService(new ExternalLearningService(repository));
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            var date = DateTime.UtcNow.AddHours(-2);

            var first = await sorbil.AddEventAsync(courseId, "lesson_completed", date, 25, "not",
                externalEventId: "manual-key-A");
            var again = await sorbil.AddEventAsync(courseId, "lesson_completed", date.AddSeconds(2), 25, "not",
                externalEventId: "manual-key-A");
            Assert.Equal(first, again);

            var separate = await sorbil.AddEventAsync(courseId, "lesson_completed", date.AddHours(1), 25, "not",
                externalEventId: "manual-key-B");
            Assert.NotEqual(first, separate);
            Assert.Equal(2, (await sorbil.ListEventsAsync()).Count);
        }
    }
}
