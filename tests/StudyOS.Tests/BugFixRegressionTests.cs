using System.IO;
using System.Linq;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Bug taramasında düzeltilen kritik davranışlar için odaklı regresyon testleri.
/// </summary>
public sealed class BugFixRegressionTests
{
    [Fact]
    public void SensitiveDataRedactor_MasksJsonAndQuotedSecrets()
    {
        var json = SensitiveDataRedactor.Redact("{\"api_key\":\"my secret\"}");
        var quoted = SensitiveDataRedactor.Redact("password: \"my secret\"");

        Assert.DoesNotContain("my secret", json, StringComparison.Ordinal);
        Assert.DoesNotContain("my secret", quoted, StringComparison.Ordinal);
        Assert.Contains("***", json, StringComparison.Ordinal);
        Assert.Contains("***", quoted, StringComparison.Ordinal);
    }

    [Fact]
    public void TeachingAnswerEvaluator_RejectsSubstringFalsePositives()
    {
        Assert.False(TeachingAnswerEvaluator.EvaluateText("142", "42").IsCorrect);
        Assert.False(TeachingAnswerEvaluator.EvaluateText("maliye", "ali").IsCorrect);
        Assert.False(TeachingAnswerEvaluator.EvaluateText("ca", "cat").IsCorrect);
        Assert.True(TeachingAnswerEvaluator.EvaluateText("42.0", "42").IsCorrect);
        Assert.True(TeachingAnswerEvaluator.EvaluateText("  Cat! ", "cat").IsCorrect);
    }

    [Fact]
    public async Task ExamAnalytics_RejectsMismatchedTotalsWithoutPartialWrite()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new ExamAnalyticsService(new EntityRepository(temp.Context));

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddExamAsync(
            "Deneme", "tyt", new DateOnly(2026, 1, 10), 100, 20, 5,
            [new ExamSubjectInput("Matematik", 10, 2, 1)]));

        Assert.Empty(await service.GetExamListAsync());
    }

    [Fact]
    public async Task Migration_PreservesUnknownSubjectColumnAndValue()
    {
        using var temp = new TempDatabase();
        CreateVersionOneWithCustomColumn(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        await using var connection = await temp.Context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT custom_note FROM subjects WHERE id = 1;";
        Assert.Equal("keep-me", (await command.ExecuteScalarAsync())?.ToString());
    }

    [Fact]
    public async Task CurrentVersionMigration_RepairsMissingExternalEventIndex()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        SqliteConnection.ClearAllPools();

        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DROP INDEX ux_external_events_provider_event;";
            command.ExecuteNonQuery();
        }

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        await using var check = await temp.Context.CreateConnectionAsync();
        await using var count = check.CreateCommand();
        count.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'index' AND name = 'ux_external_events_provider_event';";
        Assert.Equal(1, Convert.ToInt32(await count.ExecuteScalarAsync()));
    }

    [Fact]
    public async Task SorbilProvider_EmptyUrlIsNotMarkedOfficial()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var sorbil = new SorbilIntegrationService(new ExternalLearningService(repository));
        var provider = new SorbilCourseProvider(sorbil);
        await sorbil.AddCourseAsync("Manuel Kurs", "Yazılım", null, null);

        var result = await provider.SearchAsync(new SourceSearchRequest());
        var item = Assert.Single(result.Items);

        Assert.False(item.IsOfficial);
        Assert.Contains("resmî URL yok", item.Description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ExportWrongBook_NeutralizesCsvFormulaAndDoesNotOverwrite()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await repository.ExecuteAsync(
            "INSERT INTO question_errors (question_text, mistake_reason) VALUES ('=2+2', 'test');");
        var service = new ExportService(repository);

        var first = await service.ExportWrongBookAsync(temp.DirectoryPath);
        var second = await service.ExportWrongBookAsync(temp.DirectoryPath);
        var content = await File.ReadAllTextAsync(first);

        Assert.NotEqual(first, second);
        Assert.Contains("'=2+2", content, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Restore_RollsBackWhenReplaceSucceedsThenThrows()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await repository.ExecuteAsync(
            "INSERT INTO subjects (id, name, category) VALUES (103, 'Original', 'school');");
        var backup = await new BackupService(temp.Context).CreateBackupAsync();
        await repository.ExecuteAsync("UPDATE subjects SET name = 'Changed' WHERE id = 103;");

        var replaceCalls = 0;
        var service = new BackupService(
            temp.Context,
            (_, _) => Task.CompletedTask,
            (source, destination, backupPath) =>
            {
                File.Replace(source, destination, backupPath);
                replaceCalls++;
                if (replaceCalls == 1)
                {
                    throw new IOException("Simüle edilen replace sonrası hata");
                }
            });

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.RestoreAsync(backup));

        Assert.Equal(2, replaceCalls);
        await using var connection = await temp.Context.CreateConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT name FROM subjects WHERE id = 103;";
        // Restore öncesi hedef 'Changed' idi; yedekteki 'Original' değerine değil,
        // koruyucu yedeğe geri dönülmesi gerekir.
        Assert.Equal("Changed", (await command.ExecuteScalarAsync())?.ToString());
    }

    [Fact]
    public void SensitiveDataRedactor_MasksShortAndMultiWordUnquotedSecrets()
    {
        var shortValue = SensitiveDataRedactor.Redact("password=my; detay");
        var multiWord = SensitiveDataRedactor.Redact("password=supersecret with space");

        Assert.DoesNotContain("password=my", shortValue, StringComparison.Ordinal);
        Assert.Contains("password=***; detay", shortValue, StringComparison.Ordinal);
        Assert.DoesNotContain("supersecret", multiWord, StringComparison.Ordinal);
        Assert.DoesNotContain("with space", multiWord, StringComparison.Ordinal);
        Assert.False(SensitiveDataRedactor.ContainsSecret(shortValue));
        Assert.False(SensitiveDataRedactor.ContainsSecret(multiWord));
    }

    [Fact]
    public async Task ExportService_HandlesCrLfFormulaAndWeeklyPlanUniqueNames()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await repository.ExecuteAsync(
            "INSERT INTO question_errors (question_text, mistake_reason) VALUES ($text, 'test');",
            ("$text", "\r\n=2+2"));
        var service = new ExportService(repository);

        var wrongBook = await service.ExportWrongBookAsync(temp.DirectoryPath);
        var content = await File.ReadAllTextAsync(wrongBook);
        var firstPlan = await service.ExportWeeklyPlanAsync(new DateOnly(2026, 1, 5), [], temp.DirectoryPath);
        var secondPlan = await service.ExportWeeklyPlanAsync(new DateOnly(2026, 1, 5), [], temp.DirectoryPath);

        Assert.Contains("'\r\n=2+2", content, StringComparison.Ordinal);
        Assert.NotEqual(firstPlan, secondPlan);
        Assert.True(File.Exists(firstPlan));
        Assert.True(File.Exists(secondPlan));
    }

    [Fact]
    public async Task WrongQuestionService_RejectsMissingDifficultyAndReviewDate()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var service = new WrongQuestionService(
            repository, new AttachmentStorageService(Path.Combine(temp.DirectoryPath, "attachments")));
        var draft = new WrongQuestionDraft(
            "Soru", null, null, "Hata", "Not", "", null, "", 1, false);

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(draft));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(
            draft with { Difficulty = WrongQuestionMetadata.Normal }));
    }

    [Fact]
    public async Task AiUsageService_ConcurrentRecordsAreNotLost()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new AiUsageService(new EntityRepository(temp.Context));

        await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => service.RecordAsync("regression-provider", true, null)));

        var day = await service.GetDayAsync("regression-provider");
        Assert.Equal(20, day.Requests);
        Assert.Equal(20, day.Succeeded);
    }

    [Fact]
    public async Task CurrentVersionMigration_StopsOnDuplicateEventKeysWithoutDeletingData()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        SqliteConnection.ClearAllPools();
        using (var connection = new SqliteConnection($"Data Source={temp.DatabasePath};Pooling=false"))
        {
            connection.Open();
            using var command = connection.CreateCommand();
            command.CommandText = "DROP INDEX ux_external_events_provider_event;";
            command.ExecuteNonQuery();
        }

        var repository = new EntityRepository(temp.Context);
        var courseId = await new ExternalLearningService(repository).AddCourseAsync(
            new ExternalCourseDraft("sorbil", "dup-course", "Kurs", "Yazılım"));
        const string sql = """
            INSERT INTO external_learning_events
                (provider_id, course_id, external_event_id, activity_type, activity_date_utc, duration_minutes, data_origin)
            VALUES ('sorbil', $course, 'duplicate-key', 'lesson_completed', '2026-01-01T00:00:00Z', 10, 'manual');
            """;
        await repository.ExecuteAsync(sql, ("$course", courseId));
        await repository.ExecuteAsync(sql, ("$course", courseId));

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory));

        Assert.Equal(2, (await repository.QueryAsync("SELECT id FROM external_learning_events;")).Count);
    }

    [Fact]
    public void WrongQuestionMetadata_UnknownDifficultyIsNotSilentlyNormal()
    {
        Assert.Equal("Belirtilmedi", WrongQuestionMetadata.DifficultyLabel(null));
        Assert.Throws<ArgumentException>(() => WrongQuestionMetadata.DifficultyValue("Belirtilmedi"));
    }

    private static void CreateVersionOneWithCustomColumn(string path)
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
        Execute("ALTER TABLE subjects ADD COLUMN custom_note TEXT;");
        Execute("INSERT INTO subjects (id, name, category, custom_note) VALUES (1, 'Matematik', 'school', 'keep-me');");
    }
}
