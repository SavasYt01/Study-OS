using System.IO;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class ModuleTests
{
    [Fact]
    public async Task FreshDatabase_CreatesVersionThreeTables()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        var repository = new EntityRepository(temp.Context);
        foreach (var table in DatabaseSchema.Version3Tables)
        {
            var rows = await repository.QueryAsync(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $name", ("$name", table));
            Assert.Single(rows);
        }
    }

    [Fact]
    public async Task VersionTwoDatabase_UpgradesInPlaceWithoutDataLoss()
    {
        using var temp = new TempDatabase();
        CreateVersionTwoDatabase(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.NotEmpty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
        var rows = await new EntityRepository(temp.Context).QueryAsync("SELECT name FROM subjects");
        Assert.Single(rows);
        Assert.Equal("Matematik", rows[0].Text("name"));
    }

    [Fact]
    public async Task TopicCrud_WorksThroughRepository()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        await InsertSubjectAsync(temp, "Matematik");
        var repository = new EntityRepository(temp.Context);

        var id = await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = 1, ["name"] = "Üslü ifadeler", ["status"] = "studying", ["mastery_percent"] = 40d
        });
        await repository.UpdateAsync("topics", id, new Dictionary<string, object?> { ["mastery_percent"] = 75d });
        var rows = await repository.QueryAsync("SELECT * FROM topics WHERE id = $id", ("$id", id));

        Assert.Equal("Üslü ifadeler", rows[0].Text("name"));
        Assert.Equal(75, rows[0].Number("mastery_percent"));
        await repository.DeleteAsync("topics", id);
        Assert.Empty(await repository.QueryAsync("SELECT id FROM topics WHERE id = $id", ("$id", id)));
    }

    [Fact]
    public async Task SeedData_IsIdempotent()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        await InsertSubjectAsync(temp, "Matematik");
        var seed = new SeedDataService(new EntityRepository(temp.Context));

        var first = await seed.SeedAsync();
        var second = await seed.SeedAsync();

        Assert.True(first > 0);
        Assert.Equal(0, second);
        Assert.Equal(3, await CountAsync(temp, "SELECT COUNT(*) AS n FROM topics"));
        Assert.Equal(10, await CountAsync(temp, "SELECT COUNT(*) AS n FROM learning_steps"));
    }

    [Fact]
    public async Task ExamModule_CalculatesNetAutomatically()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var definition = ModuleCatalog.All["exams"];
        var viewModel = new ModuleViewModel(definition, new EntityRepository(temp.Context));
        Set(viewModel, "exam_name", "TTY 1");
        Set(viewModel, "exam_type", "tyt");
        Set(viewModel, "exam_date", "2026-11-23");
        Set(viewModel, "correct_count", "60");
        Set(viewModel, "wrong_count", "12");
        Set(viewModel, "blank_count", "3");

        await viewModel.AddCommand.ExecuteAsync(null);
        var rows = await new EntityRepository(temp.Context).QueryAsync("SELECT * FROM exam_results");

        Assert.Single(rows);
        Assert.Equal(57, rows[0].Number("net_score"));
    }

    [Fact]
    public async Task ExamModule_RejectsOutOfRangeCountAndNormalizesTurkishDate()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var viewModel = new ModuleViewModel(ModuleCatalog.All["exams"], repository);
        Set(viewModel, "exam_name", "TTY 1");
        Set(viewModel, "exam_type", "tyt");
        Set(viewModel, "exam_date", "2026-11-23");
        Set(viewModel, "correct_count", "-1");
        Set(viewModel, "wrong_count", "0");
        Set(viewModel, "blank_count", "0");

        await viewModel.AddCommand.ExecuteAsync(null);
        Assert.Contains("aralığında", viewModel.ErrorMessage);
        Assert.Empty(await repository.QueryAsync("SELECT id FROM exam_results;"));

        Set(viewModel, "correct_count", "60");
        Set(viewModel, "exam_date", "24.11.2026");
        await viewModel.AddCommand.ExecuteAsync(null);

        var rows = await repository.QueryAsync("SELECT exam_date FROM exam_results;");
        Assert.Equal("2026-11-24", rows[0].Text("exam_date"));
    }

    [Fact]
    public void DateColumns_UseDatePicker_AndPreserveUtcTimeWhereNeeded()
    {
        var expected = new Dictionary<string, (string Module, bool PreserveUtcTime)>
        {
            ["planned_start"] = ("planner", false),
            ["exam_date"] = ("exams", false),
            ["next_review_at"] = ("wrongbook", true),
            ["_flashcards_due"] = ("english", true)
        };

        foreach (var (key, (moduleKey, preserveUtcTime)) in expected)
        {
            var fieldKey = key == "_flashcards_due" ? "next_review_at" : key;
            using var temp = new TempDatabase();
            var viewModel = new ModuleViewModel(ModuleCatalog.All[moduleKey], new EntityRepository(temp.Context));
            var field = Assert.Single(viewModel.Fields, f => f.Key == fieldKey);
            Assert.True(field.IsDate, $"{moduleKey}.{fieldKey} DatePicker bekleniyor");
            Assert.False(field.IsTextInput, $"{moduleKey}.{fieldKey} metin kutusu olmamalı");
            Assert.Equal(preserveUtcTime, field.PreserveUtcTime);
        }
    }

    [Fact]
    public void FormField_DateValue_KeepsOriginalTimeAndUtcShape()
    {
        var utc = new FormField("next_review_at", "Sonraki tekrar")
        {
            IsDate = true,
            PreserveUtcTime = true,
            Value = "2026-11-20T09:30:00Z"
        };
        Assert.Equal(new DateTime(2026, 11, 20, 9, 30, 0, DateTimeKind.Utc), utc.DateValue);

        utc.DateValue = new DateTime(2026, 11, 25);
        Assert.Equal("2026-11-25T09:30:00Z", utc.Value);

        var sqlite = new FormField("next_review_at", "Sonraki tekrar")
        {
            IsDate = true,
            PreserveUtcTime = true,
            Value = "2026-11-20 09:30:00"
        };
        sqlite.DateValue = new DateTime(2026, 11, 25);
        Assert.Equal("2026-11-25 09:30:00", sqlite.Value);

        var dateOnly = new FormField("exam_date", "Tarih") { IsDate = true, Value = "20.11.2026" };
        Assert.Equal(new DateTime(2026, 11, 20), dateOnly.DateValue);
        dateOnly.DateValue = new DateTime(2026, 11, 24);
        Assert.Equal("2026-11-24", dateOnly.Value);
    }

    [Fact]
    public async Task WrongBook_DatePickerEdit_PreservesUtcTimeInDatabase()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "Saatli kayıt",
            ["review_interval_days"] = 1,
            ["next_review_at"] = "2026-11-20 09:30:00"
        });

        var viewModel = new ModuleViewModel(ModuleCatalog.All["wrongbook"], repository);
        await viewModel.LoadAsync();
        viewModel.SelectedItem = Assert.Single(viewModel.Items);
        var field = viewModel.Fields.First(f => f.Key == "next_review_at");
        Assert.Equal(new DateTime(2026, 11, 20, 9, 30, 0, DateTimeKind.Utc), field.DateValue);

        field.DateValue = new DateTime(2026, 11, 25);
        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);
        var rows = await repository.QueryAsync("SELECT next_review_at FROM question_errors;");
        Assert.Equal("2026-11-25 09:30:00", rows[0].Text("next_review_at"));
    }

    [Fact]
    public async Task WrongBook_RejectsIntervalOutsideOneTo365Days()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var viewModel = new ModuleViewModel(ModuleCatalog.All["wrongbook"], repository);
        Set(viewModel, "question_text", "Aralık testi");
        Set(viewModel, "review_interval_days", "366");

        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.Contains("1–365", viewModel.ErrorMessage);
        Assert.Empty(await repository.QueryAsync("SELECT id FROM question_errors;"));
    }

    [Fact]
    public async Task Library_RejectsUnsafeResourceLocation()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var viewModel = new ModuleViewModel(ModuleCatalog.All["library"], repository);
        Set(viewModel, "title", "Kaynak");
        Set(viewModel, "path_or_url", "file:///C:/secret.txt");
        Set(viewModel, "kind", "link");

        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.Contains("http(s)", viewModel.ErrorMessage);
        Assert.Empty(await repository.QueryAsync("SELECT id FROM library_items;"));
    }

    [Fact]
    public async Task WrongBook_MasteryAdvancesReviewInterval()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var id = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "Üslü ifade sorusu",
            ["review_interval_days"] = 3,
            ["next_review_at"] = "2026-11-20",
            ["is_mastered"] = 0
        });

        var viewModel = new ModuleViewModel(ModuleCatalog.All["wrongbook"], repository);
        await viewModel.LoadAsync();
        Assert.NotNull(viewModel.SelectedItem = viewModel.Items.Single());
        Set(viewModel, "is_mastered", "1");
        Assert.Equal("3", viewModel.SelectedItem!.Values["review_interval_days"]);
        await viewModel.AddCommand.ExecuteAsync(null);
        Assert.True(string.IsNullOrEmpty(viewModel.ErrorMessage), viewModel.ErrorMessage);

        var rows = await repository.QueryAsync("SELECT * FROM question_errors WHERE id = $id", ("$id", id));
        Assert.Equal(7, Convert.ToInt32(rows[0].Text("review_interval_days")));
        Assert.Equal(1, Convert.ToInt32(rows[0].Text("is_mastered")));
        Assert.NotEqual("2026-11-20", rows[0].Text("next_review_at"));
    }

    [Fact]
    public async Task ReviewScheduleFailure_RollsBackMasteryUpdate()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var id = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "İşlem testi",
            ["review_interval_days"] = 3,
            ["is_mastered"] = 0
        });
        await using (var connection = await temp.Context.CreateConnectionAsync())
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                CREATE TRIGGER fail_schedule BEFORE INSERT ON legacy_review_schedule
                BEGIN SELECT RAISE(ABORT, 'schedule test failure'); END;
                """;
            await command.ExecuteNonQueryAsync();
        }

        var viewModel = new ModuleViewModel(ModuleCatalog.All["wrongbook"], repository);
        await viewModel.LoadAsync();
        viewModel.SelectedItem = viewModel.Items.Single();
        Set(viewModel, "is_mastered", "1");
        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.False(string.IsNullOrEmpty(viewModel.ErrorMessage));
        var rows = await repository.QueryAsync(
            "SELECT review_interval_days, is_mastered FROM question_errors WHERE id = $id", ("$id", id));
        Assert.Equal("3", rows[0].Text("review_interval_days"));
        Assert.Equal("0", rows[0].Text("is_mastered"));
        Assert.Empty(await repository.QueryAsync("SELECT source_id FROM legacy_review_schedule;"));
    }

    [Fact]
    public async Task QuestionModule_RecordsAttemptAndAccuracy()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var questionId = await repository.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["prompt"] = "2 + 2 = ?", ["option_a"] = "3", ["option_b"] = "4",
            ["option_c"] = "5", ["option_d"] = "6", ["correct_option"] = "B"
        });
        await repository.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["chosen_option"] = "B", ["is_correct"] = 1
        });
        await repository.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["chosen_option"] = "A", ["is_correct"] = 0
        });

        var analytics = new AnalyticsViewModel(repository);
        await analytics.LoadAsync();

        Assert.Contains(analytics.Metrics, m => m.Label == "Soru doğruluğu" && m.Value == "1/2" && m.ShowBar);
    }

    [Fact]
    public async Task Analytics_ShowsDataThresholdWhenSparse()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var analytics = new AnalyticsViewModel(new EntityRepository(temp.Context));

        await analytics.LoadAsync();

        Assert.True(analytics.IsSparse);
        Assert.Contains(analytics.Notes, n => n.Contains("Yeterli veri yok"));
    }

    [Fact]
    public async Task Analytics_CountRowsDoNotShowFabricatedPercentages()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        for (var i = 0; i < 6; i++)
        {
            await repository.InsertAsync("subjects", new Dictionary<string, object?>
            {
                ["name"] = $"Ders {i}", ["category"] = "TYT", ["sort_order"] = i
            });
        }

        var analytics = new AnalyticsViewModel(repository);
        await analytics.LoadAsync();

        foreach (var label in new[] { "Ders", "Konu", "Deneme", "Bekleyen tekrar" })
        {
            var row = Assert.Single(analytics.Metrics, m => m.Label == label);
            Assert.Equal(0, row.Percent);
            Assert.False(row.ShowBar);
        }
        // Sıfır paydada yüzde/çubuk uydurulmaz; gerçek kayıt geldiğinde
        // aynı metrikler yeniden çubuk gösterir.
        Assert.Contains(analytics.Metrics, m => m.Label == "Görev tamamlama" && !m.ShowBar);
        Assert.Contains(analytics.Metrics, m => m.Label == "Soru doğruluğu" && !m.ShowBar);
        Assert.True(analytics.IsSparse);

        await repository.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = "Gerçek görev", ["planned_start"] = DateTime.Today.ToString("yyyy-MM-dd"),
            ["status"] = "planned"
        });
        await analytics.LoadAsync();
        Assert.Contains(analytics.Metrics, m => m.Label == "Görev tamamlama" && m.ShowBar);
    }

    [Fact]
    public async Task OfflineTutor_UsesLocalDataAndSavesInteraction()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "Test", ["is_mastered"] = 0
        });
        var tutor = new AiTutorViewModel(repository);

        tutor.Prompt = "yanlış sorularımı nasıl tekrar ederim?";
        await tutor.AskCommand.ExecuteAsync(null);

        Assert.Contains("1 açık kayıt", tutor.Response);
        Assert.Single(await repository.QueryAsync("SELECT id FROM ai_interactions"));
        Assert.Single(tutor.History);
    }

    [Fact]
    public async Task ManualBackup_CreatesFileInBackupsDirectory()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var service = new BackupService(temp.Context);

        var path = await service.CreateBackupAsync();

        Assert.True(File.Exists(path));
        Assert.Equal(temp.BackupDirectory, Path.GetDirectoryName(path));
    }

    [Fact]
    public async Task FormMode_AddUpdatesInsteadOfDuplicating_AndCancelResetsForm()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var viewModel = new ModuleViewModel(ModuleCatalog.All["planner"], repository, new AcceptingConfirmation());
        Set(viewModel, "title", "İlk görev");
        Set(viewModel, "status", "planned");

        await viewModel.AddCommand.ExecuteAsync(null);
        Assert.Equal("Ekle", viewModel.FormActionLabel);
        Assert.False(viewModel.IsEditing);
        Assert.Equal(1, await CountAsync(temp, "SELECT COUNT(*) AS n FROM study_tasks;"));

        await viewModel.LoadAsync();
        viewModel.SelectedItem = viewModel.Items.Single();
        Assert.True(viewModel.IsEditing);
        Assert.Equal("Değişiklikleri kaydet", viewModel.FormActionLabel);
        Set(viewModel, "title", "Düzenlenen görev");
        await viewModel.AddCommand.ExecuteAsync(null);

        Assert.Equal(1, await CountAsync(temp, "SELECT COUNT(*) AS n FROM study_tasks;"));
        Assert.Equal("Düzenlenen görev", (await repository.QueryAsync("SELECT title FROM study_tasks;"))[0].Text("title"));

        await viewModel.LoadAsync();
        viewModel.SelectedItem = viewModel.Items.Single();
        viewModel.CancelEditCommand.Execute(null);
        Assert.False(viewModel.IsEditing);
        Assert.Equal("", viewModel.Fields.First(f => f.Key == "title").Value);
        Assert.Equal(1, await CountAsync(temp, "SELECT COUNT(*) AS n FROM study_tasks;"));
    }

    [Fact]
    public async Task Refresh_ClearsStaleFormValues()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var viewModel = new ModuleViewModel(ModuleCatalog.All["planner"], repository, new AcceptingConfirmation());
        await viewModel.LoadAsync();
        Set(viewModel, "title", "Yarım kalan taslak");

        await viewModel.LoadAsync();

        Assert.Null(viewModel.SelectedItem);
        Assert.False(viewModel.IsEditing);
        Assert.All(viewModel.Fields, field =>
            Assert.Equal(ModuleCatalog.All["planner"].Fields.First(f => f.Key == field.Key).DefaultValue,
                field.Value));
    }

    [Fact]
    public async Task Selection_IsLockedWhileBusy_AndCanResumeAfterOperation()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var viewModel = new ModuleViewModel(
            ModuleCatalog.All["subjects"], new EntityRepository(temp.Context));
        var first = new ModuleItem { Id = 1, DisplayText = "Birinci" };
        var second = new ModuleItem { Id = 2, DisplayText = "İkinci" };
        viewModel.Items.Add(first);
        viewModel.Items.Add(second);
        viewModel.SelectedItem = first;

        viewModel.IsBusy = true;
        Assert.False(viewModel.TrySelectItem(second));
        Assert.Same(first, viewModel.SelectedItem);

        viewModel.IsBusy = false;
        Assert.True(viewModel.TrySelectItem(second));
        Assert.Same(second, viewModel.SelectedItem);
    }

    private static void Set(ModuleViewModel viewModel, string key, string value)
    {
        viewModel.Fields.Single(f => f.Key == key).Value = value;
    }

    private sealed class AcceptingConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => true;
    }

    private static Task InitializeAsync(TempDatabase temp) =>
        DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

    private static async Task<long> CountAsync(TempDatabase temp, string sql)
    {
        var rows = await new EntityRepository(temp.Context).QueryAsync(sql);
        return Convert.ToInt64(rows[0].Values.First().Value);
    }

    private static async Task InsertSubjectAsync(TempDatabase temp, string name)
    {
        await using var connection = await temp.Context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO subjects (name, category, sort_order) VALUES ($name, 'school', 1);";
        command.Parameters.AddWithValue("$name", name);
        await command.ExecuteNonQueryAsync();
    }

    private static void CreateVersionTwoDatabase(string path)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false
        }.ToString();
        using var connection = new SqliteConnection(connectionString);
        connection.Open();
        void Run(string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
        Run(DatabaseSchema.Version1Script);
        Run(DatabaseSchema.SchemaVersionTableScript);
        Run("INSERT INTO schema_version (version) VALUES (1);");
        Run(DatabaseSchema.Version2Script);
        Run("INSERT INTO subjects (name, category) VALUES ('Matematik', 'school');");
        Run($"UPDATE schema_version SET version = {DatabaseSchema.Version2};");
    }
}
