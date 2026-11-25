using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// v8: kullanıcı konuları ile içerik kataloğu konuları arasındaki ilişki yalnızca
/// kullanıcı kararıyla oluşur. İsim benzerliği otomatik eşleştirme sayılmaz.
/// </summary>
public class TopicMappingTests
{
    [Fact]
    public async Task FreshDatabase_HasVersionEightMappingTable_AndNoInferredRows()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        await CreateSubjectAndTopicAsync(repository, "Sayılar ve İşlemler");

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        foreach (var table in DatabaseSchema.Version8Tables)
        {
            Assert.Single(await repository.QueryAsync(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $name;", ("$name", table)));
        }
        Assert.Single(await repository.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type = 'index' AND name = 'ux_topic_content_links_pair';"));
        Assert.Empty(await repository.QueryAsync("SELECT id FROM topic_content_links;"));
    }

    [Fact]
    public async Task TopicMapping_UsesStableKeys_AndShowsRealTitles()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        await CreateSubjectAndTopicAsync(repository, "Üslü ifadeler");

        var viewModel = new ModuleViewModel(ModuleCatalog.All["topic-map"], repository, new AcceptingConfirmation());
        await viewModel.LoadAsync();
        Set(viewModel, "topic_id", "1");
        Set(viewModel, "content_topic_key", "tyt-mat-01");
        Set(viewModel, "sort_order", "2");
        Set(viewModel, "note", "TYT matematik temel konusu");

        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.Null(viewModel.ErrorMessage);
        var row = Assert.Single(await repository.QueryAsync("SELECT * FROM topic_content_links;"));
        Assert.Equal(1L, row.Id);
        Assert.Equal(1, row.Number("topic_id"));
        Assert.Equal("tyt-mat-01", row.Text("content_topic_key"));
        Assert.Equal(2, row.Number("sort_order"));
        Assert.Equal("TYT matematik temel konusu", row.Text("note"));

        await viewModel.LoadAsync();
        var title = Assert.Single(await repository.QueryAsync(
            "SELECT title FROM content_topics WHERE stable_key = 'tyt-mat-01';")).Text("title");
        Assert.Contains("Üslü ifadeler", viewModel.Items[0].DisplayText, StringComparison.Ordinal);
        Assert.Contains(title!, viewModel.Items[0].DisplayText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TopicMapping_DuplicatePair_IsRejected_AndUpdateKeepsOneRow()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        await CreateSubjectAndTopicAsync(repository, "Üslü ifadeler");

        var viewModel = new ModuleViewModel(ModuleCatalog.All["topic-map"], repository, new AcceptingConfirmation());
        await viewModel.LoadAsync();
        Set(viewModel, "topic_id", "1");
        Set(viewModel, "content_topic_key", "tyt-mat-01");
        await viewModel.AddCommand.ExecuteAsync(null);
        Assert.Single(await repository.QueryAsync("SELECT id FROM topic_content_links;"));

        // Add sonrası form sıfırlanır; aynı çifti yeniden girmek için alanlar tekrar doldurulur.
        Set(viewModel, "topic_id", "1");
        Set(viewModel, "content_topic_key", "tyt-mat-01");
        await viewModel.AddCommand.ExecuteAsync(null);
        Assert.Contains("zaten eşleştirildi", viewModel.ErrorMessage, StringComparison.Ordinal);
        Assert.Single(await repository.QueryAsync("SELECT id FROM topic_content_links;"));

        viewModel.SelectedItem = viewModel.Items[0];
        Set(viewModel, "note", "Güncellendi");
        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.Null(viewModel.ErrorMessage);
        var row = Assert.Single(await repository.QueryAsync("SELECT note FROM topic_content_links;"));
        Assert.Equal("Güncellendi", row.Text("note"));
    }

    [Fact]
    public async Task TopicDeleteGuard_ProtectsExplicitMapping()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        await CreateSubjectAndTopicAsync(repository, "Üslü ifadeler");
        await repository.ExecuteAsync(
            "INSERT INTO topic_content_links (topic_id, content_topic_key) VALUES (1, 'tyt-mat-01');");

        var reason = await ModuleDeleteGuards.TopicAsync(repository, 1);

        Assert.NotNull(reason);
        Assert.Contains("içerik eşleştirmesi", reason, StringComparison.Ordinal);
        Assert.Single(await repository.QueryAsync("SELECT id FROM topics WHERE id = 1;"));
    }

    [Fact]
    public async Task VersionSevenDatabase_UpgradesToEight_WithoutLosingUserProgress()
    {
        using var temp = new TempDatabase();
        CreateRealVersionSevenDatabase(temp.DatabasePath);

        var repository = new EntityRepository(temp.Context);
        Assert.Equal(0, Convert.ToInt32(await ScalarAsync(temp.Context,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='topic_content_links';")));
        Assert.Equal(DatabaseSchema.Version7, await DatabaseMigrationService.ReadVersionAsync(temp.Context));

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(temp.Context,
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='topic_content_links';")));
        var pairIndex = DatabaseSchema.RequiredIndexes.Single(i => i.Contains("topic_content_links_pair"));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(temp.Context,
            $"SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='{pairIndex}';")));
        Assert.Equal(1, Convert.ToInt32(await ScalarAsync(temp.Context,
            "SELECT COUNT(*) FROM lesson_exercise_progress WHERE is_solved = 1;")));
        Assert.Equal("Üslü ifadeler", Assert.Single(await repository.QueryAsync(
            "SELECT name FROM topics WHERE id = 1;")).Text("name"));

        await repository.ExecuteAsync(
            "INSERT INTO topic_content_links (topic_id, content_topic_key, note) VALUES (1, 'tyt-mat-01', 'korunacak');");
        Assert.Equal("korunacak", Assert.Single(await repository.QueryAsync(
            "SELECT note FROM topic_content_links;")).Text("note"));
    }

    private static void CreateRealVersionSevenDatabase(string path)
    {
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
        Execute(DatabaseSchema.Version6Script);
        Execute(DatabaseSchema.Version6BackfillScript);
        Execute(DatabaseSchema.Version7Script);
        Execute($"""
            UPDATE schema_version SET version = {DatabaseSchema.Version7};
            INSERT INTO subjects (id, name, category, sort_order) VALUES (1, 'Matematik', 'tyt', 1);
            INSERT INTO topics (id, subject_id, name, status, mastery_percent) VALUES (1, 1, 'Üslü ifadeler', 'not_started', 0);
            INSERT INTO content_tracks (id, stable_key, title) VALUES (1, 'tyt-mat', 'Matematik');
            INSERT INTO content_topics (id, stable_key, track_key, title) VALUES (1, 'tyt-mat-01', 'tyt-mat', 'Üslü ifadeler');
            INSERT INTO lesson_exercises (id, topic_key, prompt, answer) VALUES (1, 'tyt-mat-01', '2^3?', '8');
            INSERT INTO lesson_exercise_keys (exercise_key, topic_key, exercise_id, prompt) VALUES ('ex-1', 'tyt-mat-01', 1, '2^3?');
            INSERT INTO lesson_exercise_progress (exercise_key, is_solved) VALUES ('ex-1', 1);
            """);
    }

    private static async Task<object?> ScalarAsync(DatabaseContext context, string sql)
    {
        await using var connection = await context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }

    private static async Task CreateSubjectAndTopicAsync(EntityRepository repository, string topicName)
    {
        await repository.ExecuteAsync(
            "INSERT INTO subjects (id, name, category, sort_order, is_active) VALUES (1, 'Matematik', 'tyt', 1, 1);");
        await repository.ExecuteAsync(
            "INSERT INTO topics (id, subject_id, name, status, mastery_percent) " +
            "VALUES (1, 1, $name, 'not_started', 0);", ("$name", topicName));
    }

    private static void Set(ModuleViewModel viewModel, string key, string value) =>
        viewModel.Fields.Single(f => f.Key == key).Value = value;

    private sealed class AcceptingConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => true;
    }
}
