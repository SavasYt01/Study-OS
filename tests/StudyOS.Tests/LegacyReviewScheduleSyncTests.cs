using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Manuel yanlış defteri/kelime kartı kayıtlarının ortak tekrar kuyruğuna
/// aynı transaction içinde yazıldığını doğrular.
/// </summary>
public class LegacyReviewScheduleSyncTests
{
    [Theory]
    [InlineData("wrongbook", "question_errors", "question_text")]
    [InlineData("english", "flashcards", "front")]
    public async Task ManualAdd_WritesSchedule_AndAppearsInDueQueue(
        string moduleKey, string table, string requiredField)
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var viewModel = new ModuleViewModel(ModuleCatalog.All[moduleKey], repository);
        Set(viewModel, requiredField, "kuyruk testi");
        if (moduleKey == "english") Set(viewModel, "back", "karşılık");
        Set(viewModel, "next_review_at", "2020-01-01");
        Set(viewModel, "review_interval_days", "3");

        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var source = Assert.Single(await repository.QueryAsync($"SELECT id FROM {table};"));
        var id = source.Number("id");
        var schedule = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM legacy_review_schedule WHERE source_table = $table;", ("$table", table)));
        Assert.Equal(id, schedule.Number("source_id"));
        Assert.Equal(1, schedule.Number("is_open"));
        Assert.Equal(3, schedule.Number("interval_days"));

        var content = new EducationContentService(repository);
        var dueKey = $"legacy:{table}:{id}";
        Assert.Contains(await content.GetDueReviewsAsync(), item => item.ItemKey == dueKey);
    }

    [Fact]
    public async Task MasteryToggle_ClosesSchedule_AndUnmasterReopensIt()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var id = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "ustalık geçişi", ["review_interval_days"] = 3,
            ["next_review_at"] = "2020-01-01", ["is_mastered"] = 0
        });
        await repository.ExecuteAsync(
            """
            INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
            VALUES ('question_errors', $id, 1, '2020-01-01', 3);
            """, ("$id", id));

        var viewModel = new ModuleViewModel(ModuleCatalog.All["wrongbook"], repository);
        await viewModel.LoadAsync();
        viewModel.SelectedItem = Assert.Single(viewModel.Items);
        Set(viewModel, "is_mastered", "1");
        await viewModel.UpdateCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var closed = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM legacy_review_schedule WHERE source_id = $id;", ("$id", id)));
        Assert.Equal(0, closed.Number("is_open"));
        Assert.Equal(7, closed.Number("interval_days"));

        // Kayıt kaydedildikten sonra liste yenilenir ve seçim sıfırlanır.
        await viewModel.LoadAsync();
        viewModel.SelectedItem = Assert.Single(viewModel.Items);
        Set(viewModel, "is_mastered", "0");
        await viewModel.UpdateCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var reopened = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM legacy_review_schedule WHERE source_id = $id;", ("$id", id)));
        Assert.Equal(1, reopened.Number("is_open"));
        Assert.Equal(1, reopened.Number("interval_days"));
        var source = Assert.Single(await repository.QueryAsync(
            "SELECT is_mastered FROM question_errors WHERE id = $id;", ("$id", id)));
        Assert.Equal(0, source.Number("is_mastered"));

        var content = new EducationContentService(repository);
        // Yeni hata gibi yarın tarihlenir: bugünün kuyruğunda değil, açık kayıt sayısındadır.
        Assert.Equal(1, (await content.GetPendingReviewSourcesAsync()).LegacyWrongBookOpen);
        Assert.True((reopened.Text("due_at") ?? string.Empty)
            .CompareTo(DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)) > 0);
    }

    [Fact]
    public async Task ManualDueEdit_SyncsSchedule_WithoutChangingMastery()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var id = await repository.InsertAsync("flashcards", new Dictionary<string, object?>
        {
            ["front"] = "kitap", ["back"] = "book", ["next_review_at"] = "2020-01-01",
            ["review_interval_days"] = 3, ["is_mastered"] = 0
        });
        await repository.ExecuteAsync(
            """
            INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
            VALUES ('flashcards', $id, 1, '2020-01-01', 3);
            """, ("$id", id));

        var viewModel = new ModuleViewModel(ModuleCatalog.All["english"], repository);
        await viewModel.LoadAsync();
        viewModel.SelectedItem = Assert.Single(viewModel.Items);
        Set(viewModel, "next_review_at", "2021-02-03");
        Set(viewModel, "review_interval_days", "9");
        await viewModel.UpdateCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var schedule = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM legacy_review_schedule WHERE source_id = $id;", ("$id", id)));
        Assert.Equal("2021-02-03", schedule.Text("due_at"));
        Assert.Equal(9, schedule.Number("interval_days"));
        Assert.Equal(1, schedule.Number("is_open"));
    }

    [Fact]
    public async Task ManualDelete_RemovesScheduleRow_OnlyForThatRecord()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var first = await repository.InsertAsync("flashcards", new Dictionary<string, object?>
        {
            ["front"] = "bir", ["back"] = "one", ["next_review_at"] = "2020-01-01"
        });
        var second = await repository.InsertAsync("flashcards", new Dictionary<string, object?>
        {
            ["front"] = "iki", ["back"] = "two", ["next_review_at"] = "2020-01-01"
        });
        foreach (var id in new[] { first, second })
        {
            await repository.ExecuteAsync(
                """
                INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days)
                VALUES ('flashcards', $id, 1, '2020-01-01', 1);
                """, ("$id", id));
        }

        var viewModel = new ModuleViewModel(
            ModuleCatalog.All["english"], repository, new TestDeleteConfirmation());
        await viewModel.LoadAsync();
        viewModel.SelectedItem = Assert.Single(viewModel.Items, item => item.Id == first);
        await viewModel.DeleteCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        Assert.Empty(await repository.QueryAsync(
            "SELECT source_id FROM legacy_review_schedule WHERE source_id = $id;", ("$id", first)));
        Assert.Single(await repository.QueryAsync(
            "SELECT source_id FROM legacy_review_schedule WHERE source_id = $id;", ("$id", second)));
        Assert.Single(await repository.QueryAsync("SELECT id FROM flashcards;"));
    }

    [Fact]
    public async Task ManualInsert_RollsBackSource_WhenScheduleWriteFails()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await using (var connection = await temp.Context.CreateConnectionAsync())
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                CREATE TRIGGER fail_schedule BEFORE INSERT ON legacy_review_schedule
                BEGIN SELECT RAISE(ABORT, 'schedule insert failure'); END;
                """;
            await command.ExecuteNonQueryAsync();
        }

        var viewModel = new ModuleViewModel(ModuleCatalog.All["english"], repository);
        Set(viewModel, "front", "geri alma");
        Set(viewModel, "back", "rollback");
        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.False(string.IsNullOrEmpty(viewModel.ErrorMessage));
        Assert.Empty(await repository.QueryAsync("SELECT id FROM flashcards;"));
        Assert.Empty(await repository.QueryAsync("SELECT source_id FROM legacy_review_schedule;"));
    }

    [Fact]
    public async Task QuizLinkedWrongBook_IsNotDuplicatedIntoLegacyQueue()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var questionId = await repository.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["prompt"] = "2+2", ["option_a"] = "3", ["option_b"] = "4",
            ["option_c"] = "5", ["option_d"] = "6", ["correct_option"] = "B"
        });
        var errorId = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "quiz kaynaklı", ["next_review_at"] = "2020-01-01",
            ["review_interval_days"] = 1, ["is_mastered"] = 0
        });
        await repository.ExecuteAsync(
            """
            INSERT INTO question_error_review_links (question_error_id, question_id, review_item_key)
            VALUES ($error, $question, $key);
            """, ("$error", errorId), ("$question", questionId), ("$key", $"quiz:{questionId}"));

        var viewModel = new ModuleViewModel(ModuleCatalog.All["wrongbook"], repository);
        await viewModel.LoadAsync();
        viewModel.SelectedItem = Assert.Single(viewModel.Items);
        Set(viewModel, "next_review_at", "2021-02-03");
        await viewModel.UpdateCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        Assert.Empty(await repository.QueryAsync("SELECT source_id FROM legacy_review_schedule;"));
        var content = new EducationContentService(repository);
        Assert.DoesNotContain(await content.GetDueReviewsAsync(),
            item => item.ItemKey == $"legacy:question_errors:{errorId}");
    }

    private static void Set(ModuleViewModel viewModel, string key, string value) =>
        viewModel.Fields.Single(field => field.Key == key).Value = value;

    private sealed class TestDeleteConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => true;
    }
}
