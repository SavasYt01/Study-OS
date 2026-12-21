using System.IO;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

public class EducationContentTests
{
    [Fact]
    public async Task FreshDatabase_HasVersionFiveTables_AndContentSeedIsIdempotent()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var seed = new EducationContentSeedService(repository);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        foreach (var table in DatabaseSchema.Version4Tables
                     .Concat(DatabaseSchema.Version5Tables)
                     .Concat(DatabaseSchema.Version6Tables)
                     .Concat(DatabaseSchema.Version7Tables)
                     .Concat(DatabaseSchema.Version8Tables))
        {
            var rows = await repository.QueryAsync(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $name", ("$name", table));
            Assert.Single(rows);
        }

        var first = await seed.SeedAsync();
        var second = await seed.SeedAsync();

        Assert.True(first > 0);
        Assert.Equal(0, second);
        Assert.Equal(EducationContentCatalog.Tracks.Count, await CountAsync(repository, "SELECT COUNT(*) AS n FROM content_tracks"));
        Assert.Equal(EducationContentCatalog.Topics.Count, await CountAsync(repository, "SELECT COUNT(*) AS n FROM content_topics"));
        Assert.Equal(EducationContentCatalog.Resources.Count, await CountAsync(repository, "SELECT COUNT(*) AS n FROM resource_catalog"));
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Questions.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM questions"));
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercises"));
    }

    [Fact]
    public async Task SeedFailure_RollsBackAllPartialWrites()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        await using (var connection = await temp.Context.CreateConnectionAsync())
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = """
                CREATE TRIGGER fail_seed AFTER INSERT ON resource_catalog
                BEGIN SELECT RAISE(ABORT, 'seed test failure'); END;
                """;
            await command.ExecuteNonQueryAsync();
        }

        var seed = new EducationContentSeedService(new EntityRepository(temp.Context));
        await Assert.ThrowsAnyAsync<Exception>(() => seed.SeedAsync());

        Assert.Equal(0, await CountAsync(new EntityRepository(temp.Context),
            "SELECT COUNT(*) AS n FROM content_tracks"));
        Assert.Equal(0, await CountAsync(new EntityRepository(temp.Context),
            "SELECT COUNT(*) AS n FROM resource_catalog"));
    }

    [Fact]
    public async Task ExistingResourceLinkSortOrder_IsRefreshedWithoutNewInserts()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var seed = new EducationContentSeedService(repository);
        await seed.SeedAsync();
        await repository.ExecuteAsync("UPDATE resource_topic_links SET sort_order = 99;");

        var inserted = await seed.SeedAsync();

        Assert.Equal(0, inserted);
        Assert.Equal(0, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM resource_topic_links WHERE sort_order = 99;"));
    }

    [Fact]
    public void ShippedCatalog_PassesPreWriteValidation()
    {
        EducationContentSeedService.ValidateCatalog();
    }

    [Fact]
    public async Task VersionThreeDatabase_UpgradesToCurrent_WithoutDataLoss()
    {
        using var temp = new TempDatabase();
        CreateVersionThreeDatabase(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        Assert.NotEmpty(Directory.GetFiles(temp.BackupDirectory, "*.db"));
        var repository = new EntityRepository(temp.Context);
        var subjects = await repository.QueryAsync("SELECT name FROM subjects");
        Assert.Single(subjects);
        Assert.Equal("Matematik", subjects[0].Text("name"));
        var topics = await repository.QueryAsync("SELECT name FROM topics");
        Assert.Single(topics);
        Assert.Equal("Üslü ifadeler", topics[0].Text("name"));
    }

    [Fact]
    public async Task TopicDetail_ContainsOriginalContent_ExamplesExercisesAndQuiz()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);

        var detail = await service.GetTopicAsync("tyt-mat-01");
        var english = await service.GetTopicAsync("en-a1-01");
        var csharp = await service.GetTopicAsync("cs-01");

        Assert.NotNull(detail);
        Assert.Equal("TYT Matematik", (await service.GetTracksAsync())[0].Title);
        Assert.Contains("parantez, üs", detail.Explanation, StringComparison.Ordinal);
        Assert.Equal(3, detail.Questions.Count);
        Assert.Equal(2, detail.Exercises.Count);
        Assert.Equal(EducationContentCatalog.Topics.Single(topic => topic.Key == "tyt-mat-01").ResourceKeys.Count,
            detail.Resources.Count);
        Assert.Contains(detail.Resources, resource => resource.IsVideo);
        Assert.NotNull(english);
        Assert.Contains("Ben bir öğrenciyim", english.Examples, StringComparison.Ordinal);
        Assert.NotNull(csharp);
        Assert.Contains("Console.WriteLine", csharp.Examples, StringComparison.Ordinal);
        Assert.True(detail.IsReady);
    }

    [Fact]
    public async Task ResourceFilters_SeparateFreeUnknownLanguageAndFavorites()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);

        var free = await service.GetResourcesAsync(new ResourceFilter(AccessType: "Free"));
        var unknown = await service.GetResourcesAsync(new ResourceFilter(AccessType: "Unknown"));
        var englishA1 = await service.GetResourcesAsync(new ResourceFilter(Language: "en", CefrLevel: "A1"));
        var math = await service.GetResourcesAsync(new ResourceFilter(Subject: "Matematik"));
        var topicOptions = await service.GetResourceTopicsAsync();

        Assert.Contains("C#", topicOptions);
        Assert.Contains("Web", topicOptions);
        Assert.DoesNotContain("Matematik", topicOptions);
        Assert.NotEmpty(free);
        Assert.All(free, r => Assert.Equal("Free", r.AccessType));
        Assert.Contains(free, r => r.StableKey == "bc-free");
        Assert.DoesNotContain(free, r => r.StableKey == "khan-tr");
        Assert.Contains(free, r => r.StableKey == "freecodecamp");
        Assert.Contains(free, r => r.StableKey == "bbc-learning");
        Assert.Contains(unknown, r => r.StableKey == "khan-tr");
        Assert.Equal("Doğrulanmadı", unknown.First(r => r.StableKey == "khan-tr").AccessLabel);
        Assert.All(englishA1, r => Assert.Equal("en", r.Language));
        Assert.Contains(englishA1, r => r.StableKey == "cambridge-activities");
        Assert.All(math, r => Assert.Equal("Matematik", r.Subject));

        var target = free[0];
        await service.ToggleFavoriteAsync(target.Id);
        var favorites = await service.GetResourcesAsync(new ResourceFilter(FavoritesOnly: true));
        Assert.Single(favorites);
        Assert.Equal(target.Id, favorites[0].Id);
        await service.ToggleFavoriteAsync(target.Id);
        Assert.Empty(await service.GetResourcesAsync(new ResourceFilter(FavoritesOnly: true)));
    }

    [Fact]
    public async Task Progress_TracksResourceVideoQuizExerciseAndReviewSeparately()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        var repository = new EntityRepository(temp.Context);
        const string topicKey = "tyt-mat-01";

        await service.SetTopicStatusAsync(topicKey, "needs_review");
        await service.SaveNoteAsync(topicKey, "Kesirlerde ortak paydayı unutma.");

        var video = (await service.GetResourcesAsync(new ResourceFilter(AccessType: "Unknown")))
            .First(r => r.ResourceType == "Video");
        await service.MarkResourceOpenedAsync(video.Id, topicKey);
        var afterOpen = await service.GetTopicAsync(topicKey);
        Assert.NotNull(afterOpen);
        Assert.True(afterOpen.Progress.ResourceOpened);
        Assert.False(afterOpen.Progress.VideoWatched);

        await service.SetResourceWatchedAsync(video.Id, true, topicKey);
        var exercise = (await service.GetTopicAsync(topicKey))!.Exercises[0];
        await service.SetExerciseSolvedAsync(exercise.ExerciseKey, true);

        var question = (await service.GetTopicAsync(topicKey))!.Questions[0];
        var correctRows = await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", question.Id));
        var correct = correctRows[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";
        var wrongResult = await service.AnswerQuizAsync(question.Id, wrong);
        var correctResult = await service.AnswerQuizAsync(question.Id, correct);

        Assert.False(wrongResult.IsCorrect);
        Assert.True(correctResult.IsCorrect);
        Assert.Equal(2, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_attempts"));

        var detail = await service.GetTopicAsync(topicKey);
        Assert.NotNull(detail);
        Assert.Equal("needs_review", detail.Progress.Status);
        Assert.True(detail.Progress.ResourceOpened);
        Assert.True(detail.Progress.VideoWatched);
        Assert.True(detail.Progress.QuizSolved);
        Assert.True(detail.Progress.ExerciseSolved);
        Assert.Equal("Kesirlerde ortak paydayı unutma.", detail.Note);

        var history = await service.GetReviewHistoryAsync();
        Assert.Contains(history, h => h.Action == "needs_review");
        Assert.Contains(history, h => h.Action == "quiz_wrong");
    }

    [Fact]
    public async Task Reseeding_DoesNotOverwriteUserNotesProgressOrFavorites()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        var repository = new EntityRepository(temp.Context);
        const string topicKey = "cs-02";

        await service.SetTopicStatusAsync(topicKey, "learned");
        await service.SaveNoteAsync(topicKey, "Benim notum korunmalı.");
        var resource = (await service.GetResourcesAsync(new ResourceFilter()))[0];
        await service.ToggleFavoriteAsync(resource.Id);

        var inserted = await new EducationContentSeedService(repository).SeedAsync();

        Assert.Equal(0, inserted);
        var detail = await service.GetTopicAsync(topicKey);
        Assert.NotNull(detail);
        Assert.Equal("learned", detail.Progress.Status);
        Assert.NotNull(detail.Progress.LearnedAt);
        Assert.Equal("Benim notum korunmalı.", detail.Note);
        Assert.Single(await service.GetResourcesAsync(new ResourceFilter(FavoritesOnly: true)));
    }

    [Theory]
    [InlineData(0, 0, 1, 0)]
    [InlineData(1, 0, 3, 1)]
    [InlineData(2, 0, 7, 1)]
    [InlineData(3, 0, 14, 1)]
    [InlineData(2, 3, 14, 4)]
    [InlineData(0, 3, 1, 0)]
    public void ReviewScheduling_IsDeterministic(int quality, int repetitions, int expectedDays, int expectedRepetitions)
    {
        var (interval, nextRepetitions) = ReviewSchedulingService.Schedule(quality, repetitions);
        Assert.Equal(expectedDays, interval);
        Assert.Equal(expectedRepetitions, nextRepetitions);
        Assert.Throws<ArgumentOutOfRangeException>(() => ReviewSchedulingService.Schedule(4, 0));
    }

    [Fact]
    public async Task WrongQuizAnswer_CreatesReviewAndWrongBook_AndLearnedIsBlockedUntilCorrectRetry()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        var repository = new EntityRepository(temp.Context);
        const string topicKey = "tyt-mat-01";

        var question = (await service.GetTopicAsync(topicKey))!.Questions[0];
        var correct = (await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", question.Id)))[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";
        var itemKey = $"quiz:{question.Id}";

        var wrongResult = await service.AnswerQuizAsync(question.Id, wrong);
        Assert.False(wrongResult.IsCorrect);
        Assert.True(wrongResult.RequiresReason);

        var dueItems = await service.GetDueReviewsAsync();
        var review = Assert.Single(dueItems, d => d.ItemKey == itemKey);
        Assert.Equal(topicKey, review.TopicKey);
        Assert.Equal("Bilinmiyor", review.ErrorReason);
        Assert.False(review.IsMastered);
        Assert.Contains("tekrar", review.Remediation, StringComparison.OrdinalIgnoreCase);

        var wrongBook = await repository.QueryAsync("SELECT * FROM question_errors");
        Assert.Single(wrongBook);
        Assert.Equal(question.Prompt, wrongBook[0].Text("question_text"));
        Assert.Equal("Bilinmiyor", wrongBook[0].Text("mistake_reason"));

        var detail = await service.GetTopicAsync(topicKey);
        Assert.NotNull(detail);
        Assert.Equal("needs_review", detail.Progress.Status);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.SetTopicStatusAsync(topicKey, "learned"));

        const string guidanceText = "KURALLAR bölümündeki formülü yeniden yaz";
        await service.RecordWrongAnswerReasonAsync(question.Id, "Formül unutma");
        var afterReason = await service.GetDueReviewsAsync();
        Assert.Equal("Formül unutma", afterReason.First(d => d.ItemKey == itemKey).ErrorReason);
        var updatedWrongBook = await repository.QueryAsync("SELECT * FROM question_errors");
        Assert.Equal("Formül unutma", updatedWrongBook[0].Text("mistake_reason"));
        Assert.Contains(question.Explanation, updatedWrongBook[0].Text("solution_note"), StringComparison.Ordinal);
        Assert.Contains(guidanceText, updatedWrongBook[0].Text("solution_note"), StringComparison.Ordinal);

        var stillWrong = await service.RetryReviewQuestionAsync(itemKey, wrong);
        Assert.False(stillWrong.IsCorrect);
        Assert.NotEmpty(await service.GetDueReviewsAsync());

        var retry = await service.RetryReviewQuestionAsync(itemKey, correct);
        Assert.True(retry.IsCorrect);
        Assert.True(retry.RetryCompleted);
        var maintenance = Assert.Single(await repository.QueryAsync(
            "SELECT is_mastered, interval_days, due_at FROM learning_review_items WHERE item_key = $key",
            ("$key", itemKey)));
        Assert.Equal(1, Convert.ToInt32(maintenance.Number("is_mastered")));
        // Doğru cevap artık tek SRS kuralından geçiyor; eski sabit 30 günlük
        // "master" kısayolu kaldırıldı (yanlış sonrası ilk doğru 14 gün).
        var expectedInterval = ReviewSchedulingService.ScheduleCorrectAnswer(0).IntervalDays;
        Assert.Equal(expectedInterval, Convert.ToInt32(maintenance.Number("interval_days")));
        Assert.True(DateTime.TryParse(maintenance.Text("due_at"), out var maintenanceDue) &&
                    maintenanceDue > DateTime.UtcNow.AddDays(expectedInterval - 2));
        Assert.DoesNotContain(await service.GetDueReviewsAsync(), d => d.ItemKey == itemKey);
        var masteredWrongBook = Assert.Single(await repository.QueryAsync("SELECT * FROM question_errors"));
        Assert.Equal(1, Convert.ToInt32(masteredWrongBook.Number("is_mastered")));
        Assert.Contains(guidanceText, masteredWrongBook.Text("solution_note"), StringComparison.Ordinal);

        await service.SetTopicStatusAsync(topicKey, "learned");
        Assert.Equal("learned", (await service.GetTopicAsync(topicKey))!.Progress.Status);
        Assert.Equal(3, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_attempts"));
        Assert.Single(await repository.QueryAsync(
            "SELECT id FROM learning_review_events WHERE item_key = $key", ("$key", itemKey)));
    }

    [Fact]
    public async Task RatingReview_PostponesDueDate_AndWritesEvent()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        const string topicKey = "tyt-mat-02";
        var question = (await service.GetTopicAsync(topicKey))!.Questions[0];
        var repository = new EntityRepository(temp.Context);
        var correct = (await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", question.Id)))[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";
        var itemKey = $"quiz:{question.Id}";

        await service.AnswerQuizAsync(question.Id, wrong);
        Assert.NotEmpty(await service.GetDueReviewsAsync());

        await service.RateReviewItemAsync(itemKey, 2);

        Assert.Empty(await service.GetDueReviewsAsync());
        var eventRow = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM learning_review_events WHERE item_key = $key", ("$key", itemKey)));
        Assert.Equal(2, Convert.ToInt32(eventRow.Number("quality")));
        Assert.Equal(7, Convert.ToInt32(eventRow.Number("interval_days")));
    }

    [Fact]
    public async Task VersionFourDatabase_UpgradesToCurrent_WithoutDataLoss()
    {
        using var temp = new TempDatabase();
        CreateVersionFourDatabase(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        var repository = new EntityRepository(temp.Context);
        foreach (var table in DatabaseSchema.Version5Tables
                     .Concat(DatabaseSchema.Version6Tables)
                     .Concat(DatabaseSchema.Version7Tables)
                     .Concat(DatabaseSchema.Version8Tables))
        {
            Assert.Single(await repository.QueryAsync(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $name", ("$name", table)));
        }

        var note = Assert.Single(await repository.QueryAsync("SELECT content FROM content_topic_notes"));
        Assert.Equal("Korunacak not", note.Text("content"));
        var progress = Assert.Single(await repository.QueryAsync("SELECT status FROM topic_progress"));
        Assert.Equal("learned", progress.Text("status"));
    }

    [Fact]
    public async Task DueReview_UsesRealQuestionOptions_AndKeepsMasteredMaintenance()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        var repository = new EntityRepository(temp.Context);
        const string topicKey = "tyt-mat-01";
        var question = (await service.GetTopicAsync(topicKey))!.Questions[0];
        var correct = (await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", question.Id)))[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";
        var itemKey = $"quiz:{question.Id}";

        await service.AnswerQuizAsync(question.Id, wrong);
        var review = Assert.Single(await service.GetDueReviewsAsync(), d => d.ItemKey == itemKey);
        var choices = await service.GetQuestionChoicesAsync(question.Id);
        Assert.Equal(4, choices.Count);
        Assert.Equal(question.OptionA, choices[0].Text);
        Assert.Equal(question.OptionB, choices[1].Text);
        Assert.Equal(question.OptionC, choices[2].Text);
        Assert.Equal(question.OptionD, choices[3].Text);

        await service.RetryReviewQuestionAsync(itemKey, correct);
        var maintenance = Assert.Single(await repository.QueryAsync(
            "SELECT is_mastered, interval_days, due_at FROM learning_review_items WHERE item_key = $key",
            ("$key", itemKey)));
        Assert.Equal(1, Convert.ToInt32(maintenance.Number("is_mastered")));
        // Doğru cevap artık tek SRS kuralından geçiyor; eski sabit 30 günlük
        // "master" kısayolu kaldırıldı (yanlış sonrası ilk doğru 14 gün).
        var expectedInterval = ReviewSchedulingService.ScheduleCorrectAnswer(0).IntervalDays;
        Assert.Equal(expectedInterval, Convert.ToInt32(maintenance.Number("interval_days")));
        Assert.True(DateTime.TryParse(maintenance.Text("due_at"), out var maintenanceDue) &&
                    maintenanceDue > DateTime.UtcNow.AddDays(expectedInterval - 2));
        Assert.DoesNotContain(await service.GetDueReviewsAsync(), d => d.ItemKey == itemKey);
        await service.SetTopicStatusAsync(topicKey, "learned");
    }

    [Fact]
    public async Task LegacyReviewSchedule_JoinsDueQueue_AndRatingMovesItForward()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var past = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");

        var errorId = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "Eski yanlış soru", ["next_review_at"] = past,
            ["review_interval_days"] = 1, ["is_mastered"] = 0
        });
        var cardId = await repository.InsertAsync("flashcards", new Dictionary<string, object?>
        {
            ["front"] = "word", ["back"] = "kelime", ["next_review_at"] = past,
            ["review_interval_days"] = 1, ["is_mastered"] = 0
        });
        await repository.ExecuteAsync(
            "INSERT INTO legacy_review_schedule (source_table, source_id, is_open, due_at, interval_days) VALUES " +
            "('question_errors', $error, 1, $due, 1), ('flashcards', $card, 1, $due, 1);",
            ("$error", errorId), ("$card", cardId), ("$due", past));

        var dueItems = await service.GetDueReviewsAsync();
        var legacyError = Assert.Single(dueItems, d => d.ItemKey == $"legacy:question_errors:{errorId}");
        var legacyCard = Assert.Single(dueItems, d => d.ItemKey == $"legacy:flashcards:{cardId}");
        Assert.False(legacyError.HasQuestion);
        Assert.False(legacyCard.HasQuestion);

        Assert.Equal(14, await service.RateReviewAsync(legacyError.ItemKey, 3));
        Assert.Equal(14, await service.RateReviewAsync(legacyCard.ItemKey, 3));

        var remaining = await service.GetDueReviewsAsync();
        Assert.DoesNotContain(remaining, d => d.ItemKey == legacyError.ItemKey);
        Assert.DoesNotContain(remaining, d => d.ItemKey == legacyCard.ItemKey);
        Assert.Equal(1, Convert.ToInt32((await repository.QueryAsync(
            "SELECT is_mastered FROM question_errors WHERE id = $id", ("$id", errorId)))[0].Number("is_mastered")));
        Assert.Equal(1, Convert.ToInt32((await repository.QueryAsync(
            "SELECT is_mastered FROM flashcards WHERE id = $id", ("$id", cardId)))[0].Number("is_mastered")));
    }

    [Fact]
    public async Task WrongBookUpdates_UseStableLink_NotAmbiguousPrompt()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        var repository = new EntityRepository(temp.Context);
        const string topicKey = "tyt-mat-01";
        var question = (await service.GetTopicAsync(topicKey))!.Questions[0];
        var correct = (await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", question.Id)))[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";
        var itemKey = $"quiz:{question.Id}";

        await service.AnswerQuizAsync(question.Id, wrong);
        var linkedId = Convert.ToInt64(Assert.Single(await repository.QueryAsync(
            "SELECT question_error_id FROM question_error_review_links WHERE review_item_key = $key",
            ("$key", itemKey))).Number("question_error_id"));
        var duplicateId = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = question.Prompt, ["is_mastered"] = 0
        });

        await service.RecordWrongAnswerReasonAsync(question.Id, "Formül unutma");
        var linked = Assert.Single(await repository.QueryAsync(
            "SELECT mistake_reason FROM question_errors WHERE id = $id", ("$id", linkedId)));
        var duplicate = Assert.Single(await repository.QueryAsync(
            "SELECT mistake_reason FROM question_errors WHERE id = $id", ("$id", duplicateId)));
        Assert.Equal("Formül unutma", linked.Text("mistake_reason"));
        Assert.True(string.IsNullOrEmpty(duplicate.Text("mistake_reason")));

        await service.RetryReviewQuestionAsync(itemKey, correct);
        Assert.Equal(1, Convert.ToInt32((await repository.QueryAsync(
            "SELECT is_mastered FROM question_errors WHERE id = $id", ("$id", linkedId)))[0].Number("is_mastered")));
        Assert.Equal(0, Convert.ToInt32((await repository.QueryAsync(
            "SELECT is_mastered FROM question_errors WHERE id = $id", ("$id", duplicateId)))[0].Number("is_mastered")));
    }

    [Fact]
    public async Task QuizWrites_RollBackTogether_WhenWrongBookInsertFails()
    {
        using var temp = new TempDatabase();
        var service = await CreateSeededServiceAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var question = (await service.GetTopicAsync("tyt-mat-01"))!.Questions[0];
        var correct = (await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id", ("$id", question.Id)))[0].Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";
        await repository.ExecuteAsync(
            "CREATE TRIGGER fail_wrongbook BEFORE INSERT ON question_errors " +
            "BEGIN SELECT RAISE(ABORT, 'forced wrongbook failure'); END;");

        await Assert.ThrowsAsync<Microsoft.Data.Sqlite.SqliteException>(
            () => service.AnswerQuizAsync(question.Id, wrong));

        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_attempts"));
        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM learning_review_items"));
        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM review_history"));
        Assert.Equal(0, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_errors"));
    }

    private static async Task<EducationContentService> CreateSeededServiceAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return new EducationContentService(repository);
    }

    private static async Task<int> CountAsync(EntityRepository repository, string sql)
        => Convert.ToInt32((await repository.QueryAsync(sql))[0].Number("n"));

    private static void CreateVersionThreeDatabase(string path)
    {
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        Execute(connection, DatabaseSchema.Version1Script);
        Execute(connection, DatabaseSchema.SchemaVersionTableScript);
        Execute(connection, $"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
        Execute(connection, "INSERT INTO subjects (name, category) VALUES ('Matematik', 'TYT');");
        Execute(connection, "INSERT INTO topics (subject_id, name) VALUES (1, 'Üslü ifadeler');");
        Execute(connection, DatabaseSchema.Version2Script);
        Execute(connection, DatabaseSchema.Version3Script);
        Execute(connection, "UPDATE schema_version SET version = 3;");
        connection.Close();
    }

    private static void CreateVersionFourDatabase(string path)
    {
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        Execute(connection, DatabaseSchema.Version1Script);
        Execute(connection, DatabaseSchema.SchemaVersionTableScript);
        Execute(connection, $"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
        Execute(connection, DatabaseSchema.Version2Script);
        Execute(connection, DatabaseSchema.Version3Script);
        Execute(connection, DatabaseSchema.Version4Script);
        Execute(connection, "INSERT INTO content_tracks (stable_key, title) VALUES ('test-track', 'Test Yolu');");
        Execute(connection, "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('test-topic', 'test-track', 'Test Konu');");
        Execute(connection, "INSERT INTO topic_progress (topic_key, status) VALUES ('test-topic', 'learned');");
        Execute(connection, "INSERT INTO content_topic_notes (topic_key, content) VALUES ('test-topic', 'Korunacak not');");
        Execute(connection, "UPDATE schema_version SET version = 4;");
        connection.Close();
    }

    private static void Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
