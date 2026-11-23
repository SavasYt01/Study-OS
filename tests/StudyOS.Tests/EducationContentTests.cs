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

        Assert.Equal(5, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        foreach (var table in DatabaseSchema.Version4Tables.Concat(DatabaseSchema.Version5Tables))
        {
            var rows = await repository.QueryAsync(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $name", ("$name", table));
            Assert.Single(rows);
        }

        var first = await seed.SeedAsync();
        var second = await seed.SeedAsync();

        Assert.True(first > 0);
        Assert.Equal(0, second);
        Assert.Equal(3, await CountAsync(repository, "SELECT COUNT(*) AS n FROM content_tracks"));
        Assert.Equal(15, await CountAsync(repository, "SELECT COUNT(*) AS n FROM content_topics"));
        Assert.Equal(12, await CountAsync(repository, "SELECT COUNT(*) AS n FROM resource_catalog"));
        Assert.Equal(45, await CountAsync(repository, "SELECT COUNT(*) AS n FROM questions"));
        Assert.Equal(30, await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercises"));
    }

    [Fact]
    public async Task VersionThreeDatabase_UpgradesToFive_WithoutDataLoss()
    {
        using var temp = new TempDatabase();
        CreateVersionThreeDatabase(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(5, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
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
        Assert.Equal(2, detail.Resources.Count);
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
        Assert.DoesNotContain(free, r => r.StableKey == "freecodecamp");
        Assert.DoesNotContain(free, r => r.StableKey == "bbc-learning");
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

        await service.MarkVideoWatchedAsync(topicKey);
        await service.MarkExerciseSolvedAsync(topicKey);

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

        var due = await service.GetDueReviewsAsync();
        var review = Assert.Single(due, d => d.ItemKey == itemKey);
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
        Assert.Empty(await service.GetDueReviewsAsync());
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
    public async Task VersionFourDatabase_UpgradesToFive_WithoutDataLoss()
    {
        using var temp = new TempDatabase();
        CreateVersionFourDatabase(temp.DatabasePath);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(5, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        var repository = new EntityRepository(temp.Context);
        foreach (var table in DatabaseSchema.Version5Tables)
        {
            Assert.Single(await repository.QueryAsync(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name = $name", ("$name", table)));
        }

        var note = Assert.Single(await repository.QueryAsync("SELECT content FROM content_topic_notes"));
        Assert.Equal("Korunacak not", note.Text("content"));
        var progress = Assert.Single(await repository.QueryAsync("SELECT status FROM topic_progress"));
        Assert.Equal("learned", progress.Text("status"));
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
        using var connection = new SqliteConnection($"Data Source={path}");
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
        using var connection = new SqliteConnection($"Data Source={path}");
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
