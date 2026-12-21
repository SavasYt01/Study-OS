using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Katalog güncellemelerinin içerik alanlarını yenilediğini, kullanıcı kimliğini
/// ve ilerlemesini koruduğunu, seed adımlarının tek transaction olduğunu doğrular.
/// </summary>
public class SeedUpdateTests
{
    private const string TopicKey = "tyt-mat-01";

    [Fact]
    public async Task SamePromptExercise_ContentChangesAreUpdated_AndSolvedFlagIsPreserved()
    {
        using var temp = new TempDatabase();
        var (service, repository, seed) = await SeedAsync(temp);
        var expected = EducationContentCatalog.Topics.Single(topic => topic.Key == TopicKey).Exercises[0];
        var exercise = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM lesson_exercises WHERE topic_key = $key AND prompt = $prompt;",
            ("$key", TopicKey), ("$prompt", expected.Prompt)));
        var keyRow = Assert.Single(await repository.QueryAsync(
            "SELECT exercise_key FROM lesson_exercise_keys WHERE exercise_id = $id;", ("$id", exercise.Id)));
        var exerciseKey = keyRow.Text("exercise_key")!;

        await service.SetExerciseSolvedAsync(exerciseKey, true);
        await repository.ExecuteAsync(
            "UPDATE lesson_exercises SET hint = 'eski ipucu', answer = 'yanlis cevap', solution = 'eski cozum' WHERE id = $id;",
            ("$id", exercise.Id));

        var inserted = await seed.SeedAsync();

        Assert.Equal(0, inserted);
        var after = Assert.Single(await repository.QueryAsync(
            "SELECT prompt, hint, answer, solution, sort_order FROM lesson_exercises WHERE id = $id;",
            ("$id", exercise.Id)));
        Assert.Equal(expected.Prompt, after.Text("prompt"));
        Assert.Equal(expected.Hint, after.Text("hint"));
        Assert.Equal(expected.Answer, after.Text("answer"));
        Assert.Equal(expected.Solution, after.Text("solution"));
        Assert.Equal(0, Convert.ToInt32(after.Number("sort_order")));

        var solved = Assert.Single(await repository.QueryAsync(
            "SELECT is_solved FROM lesson_exercise_progress WHERE exercise_key = $key;", ("$key", exerciseKey)));
        Assert.Equal(1, Convert.ToInt32(solved.Number("is_solved")));
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercises;"));
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercise_keys;"));
    }

    [Fact]
    public async Task ChangedExercisePrompt_KeepsExerciseKeyAndProgress_AndRefreshesContent()
    {
        using var temp = new TempDatabase();
        var (service, repository, seed) = await SeedAsync(temp);
        var expected = EducationContentCatalog.Topics.Single(topic => topic.Key == TopicKey).Exercises[0];
        var exercise = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM lesson_exercises WHERE topic_key = $key AND prompt = $prompt;",
            ("$key", TopicKey), ("$prompt", expected.Prompt)));
        var keyRow = Assert.Single(await repository.QueryAsync(
            "SELECT exercise_key FROM lesson_exercise_keys WHERE exercise_id = $id;", ("$id", exercise.Id)));
        var exerciseKey = keyRow.Text("exercise_key")!;

        await service.SetExerciseSolvedAsync(exerciseKey, true);
        await repository.ExecuteAsync(
            """
            UPDATE lesson_exercises
            SET prompt = 'Eski alıştırma metni', hint = 'eski', answer = 'yanlis', solution = 'eski cozum'
            WHERE id = $id;
            """, ("$id", exercise.Id));
        await repository.ExecuteAsync(
            "UPDATE lesson_exercise_keys SET prompt = 'Eski alıştırma metni' WHERE exercise_key = $key;",
            ("$key", exerciseKey));

        var inserted = await seed.SeedAsync();

        Assert.Equal(0, inserted);
        var after = Assert.Single(await repository.QueryAsync(
            "SELECT prompt, hint, answer, solution FROM lesson_exercises WHERE id = $id;", ("$id", exercise.Id)));
        Assert.Equal(expected.Prompt, after.Text("prompt"));
        Assert.Equal(expected.Hint, after.Text("hint"));
        Assert.Equal(expected.Answer, after.Text("answer"));
        Assert.Equal(expected.Solution, after.Text("solution"));

        var keyAfter = Assert.Single(await repository.QueryAsync(
            "SELECT exercise_key, prompt, sort_order FROM lesson_exercise_keys WHERE exercise_key = $key;",
            ("$key", exerciseKey)));
        Assert.Equal(exerciseKey, keyAfter.Text("exercise_key"));
        Assert.Equal(expected.Prompt, keyAfter.Text("prompt"));
        Assert.Equal(0, Convert.ToInt32(keyAfter.Number("sort_order")));

        var solved = Assert.Single(await repository.QueryAsync(
            "SELECT is_solved FROM lesson_exercise_progress WHERE exercise_key = $key;", ("$key", exerciseKey)));
        Assert.Equal(1, Convert.ToInt32(solved.Number("is_solved")));
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercises;"));
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercise_keys;"));

        Assert.Equal(0, await seed.SeedAsync());
        Assert.Equal(EducationContentCatalog.Topics.Sum(t => t.Exercises.Count), await CountAsync(repository, "SELECT COUNT(*) AS n FROM lesson_exercises;"));
    }

    [Fact]
    public async Task AmbiguousExerciseMatch_IsNotMergedAutomatically()
    {
        using var temp = new TempDatabase();
        var (service, repository, seed) = await SeedAsync(temp);
        var expected = EducationContentCatalog.Topics.Single(topic => topic.Key == TopicKey).Exercises[0];
        var exercise = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM lesson_exercises WHERE topic_key = $key AND prompt = $prompt;",
            ("$key", TopicKey), ("$prompt", expected.Prompt)));
        var keyRow = Assert.Single(await repository.QueryAsync(
            "SELECT exercise_key FROM lesson_exercise_keys WHERE exercise_id = $id;", ("$id", exercise.Id)));
        var exerciseKey = keyRow.Text("exercise_key")!;

        await service.SetExerciseSolvedAsync(exerciseKey, true);
        await repository.ExecuteAsync(
            "UPDATE lesson_exercises SET prompt = 'Eski A' WHERE id = $id;", ("$id", exercise.Id));
        await repository.ExecuteAsync(
            """
            INSERT INTO lesson_exercises (topic_key, prompt, hint, answer, solution, sort_order)
            VALUES ($topic, 'Eski B', 'ipucu', 'cevap', 'cozum', 0);
            """, ("$topic", TopicKey));

        var inserted = await seed.SeedAsync();

        Assert.Equal(1, inserted);
        var oldRow = Assert.Single(await repository.QueryAsync(
            "SELECT id, prompt FROM lesson_exercises WHERE id = $id;", ("$id", exercise.Id)));
        Assert.Equal("Eski A", oldRow.Text("prompt"));
        var duplicate = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM lesson_exercises WHERE topic_key = $key AND prompt = 'Eski B';", ("$key", TopicKey)));
        var recreated = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM lesson_exercises WHERE topic_key = $key AND prompt = $prompt;",
            ("$key", TopicKey), ("$prompt", expected.Prompt)));
        Assert.NotEqual(oldRow.Id, recreated.Id);
        Assert.NotEqual(duplicate.Id, recreated.Id);

        var preservedKey = Assert.Single(await repository.QueryAsync(
            "SELECT exercise_id FROM lesson_exercise_keys WHERE exercise_key = $key;", ("$key", exerciseKey)));
        Assert.Equal(exercise.Id, Convert.ToInt64(preservedKey.Values["exercise_id"]));
        var solved = Assert.Single(await repository.QueryAsync(
            "SELECT is_solved FROM lesson_exercise_progress WHERE exercise_key = $key;", ("$key", exerciseKey)));
        Assert.Equal(1, Convert.ToInt32(solved.Number("is_solved")));
    }

    [Fact]
    public async Task QuizSeed_RefreshesSortOrder_WithoutChangingQuestionOrUserHistory()
    {
        using var temp = new TempDatabase();
        var (service, repository, seed) = await SeedAsync(temp);
        var topic = EducationContentCatalog.Topics.Single(item => item.Key == TopicKey);
        var sql = """
            SELECT q.id, q.prompt, m.sort_order
            FROM lesson_quiz_map m
            JOIN questions q ON q.id = m.question_id
            WHERE m.topic_key = $key
            ORDER BY m.sort_order;
            """;
        var before = await repository.QueryAsync(sql, ("$key", TopicKey));
        Assert.Equal(3, before.Count);
        var firstId = before[0].Id;
        var correct = Assert.Single(await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id;", ("$id", firstId))).Text("correct_option")!;
        var wrong = correct == "A" ? "B" : "A";

        await service.AnswerQuizAsync(firstId, wrong);
        var attemptsBefore = await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_attempts;");
        var wrongBookQuery = """
            SELECT e.id, e.question_text
            FROM question_errors e
            JOIN question_error_review_links l ON l.question_error_id = e.id
            WHERE l.question_id = $id;
            """;
        var wrongBookBefore = Assert.Single(await repository.QueryAsync(wrongBookQuery, ("$id", firstId)));
        var reviewKey = $"quiz:{firstId}";
        var reviewBefore = Assert.Single(await repository.QueryAsync(
            "SELECT interval_days, due_at FROM learning_review_items WHERE item_key = $key;", ("$key", reviewKey)));

        await repository.ExecuteAsync(
            "UPDATE lesson_quiz_map SET sort_order = 99 WHERE topic_key = $key;", ("$key", TopicKey));

        var inserted = await seed.SeedAsync();

        Assert.Equal(0, inserted);
        var after = await repository.QueryAsync(sql, ("$key", TopicKey));
        Assert.Equal(before.Count, after.Count);
        Assert.Contains(after, row => row.Id == firstId);
        foreach (var row in after)
        {
            var index = topic.Questions.ToList().FindIndex(question =>
                string.Equals(question.Prompt, row.Text("prompt"), StringComparison.Ordinal));
            Assert.True(index >= 0);
            Assert.Equal(index, Convert.ToInt32(row.Number("sort_order")));
        }

        Assert.Equal(attemptsBefore, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_attempts;"));
        var wrongBookAfter = Assert.Single(await repository.QueryAsync(wrongBookQuery, ("$id", firstId)));
        Assert.Equal(wrongBookBefore.Id, wrongBookAfter.Id);
        Assert.Equal(wrongBookBefore.Text("question_text"), wrongBookAfter.Text("question_text"));
        var reviewAfter = Assert.Single(await repository.QueryAsync(
            "SELECT interval_days, due_at FROM learning_review_items WHERE item_key = $key;", ("$key", reviewKey)));
        Assert.Equal(reviewBefore.Number("interval_days"), reviewAfter.Number("interval_days"));
        Assert.Equal(reviewBefore.Text("due_at"), reviewAfter.Text("due_at"));
    }

    [Fact]
    public async Task Seed_ReportsStaleCatalogLinks_ButKeepsEveryUserLinkAndNote()
    {
        using var temp = new TempDatabase();
        var (_, repository, seed) = await SeedAsync(temp);
        var stale = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM resource_catalog WHERE stable_key = 'freecodecamp';"));

        await repository.ExecuteAsync(
            "INSERT INTO resource_topic_links (topic_key, resource_id, sort_order) VALUES ($topic, $id, 99);",
            ("$topic", TopicKey), ("$id", stale.Id));
        await repository.ExecuteAsync(
            """
            INSERT INTO content_topic_notes (topic_key, content) VALUES ($topic, 'Kullanıcı notu')
            ON CONFLICT(topic_key) DO UPDATE SET content = excluded.content;
            """, ("$topic", TopicKey));
        await repository.ExecuteAsync(
            "INSERT INTO resource_favorites (resource_id) VALUES ($id) ON CONFLICT(resource_id) DO NOTHING;",
            ("$id", stale.Id));
        await repository.ExecuteAsync(
            """
            INSERT INTO resource_watch_progress (resource_id, is_watched, topic_key)
            VALUES ($id, 1, $topic)
            ON CONFLICT(resource_id) DO UPDATE SET is_watched = 1;
            """, ("$id", stale.Id), ("$topic", TopicKey));
        await repository.ExecuteAsync(
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('user-ozel-konu', 'tyt-matematik', 'Özel konu');");
        await repository.ExecuteAsync(
            "INSERT INTO resource_topic_links (topic_key, resource_id, sort_order) VALUES ('user-ozel-konu', $id, 7);",
            ("$id", stale.Id));

        var inserted = await seed.SeedAsync();

        Assert.Equal(0, inserted);
        Assert.Single(await repository.QueryAsync(
            "SELECT resource_id FROM resource_topic_links WHERE topic_key = $key AND resource_id = $id;",
            ("$key", TopicKey), ("$id", stale.Id)));
        Assert.Contains(seed.Warnings, warning =>
            warning.Contains(TopicKey, StringComparison.Ordinal) &&
            warning.Contains(stale.Id.ToString(), StringComparison.Ordinal));
        // Katalog bağlantıları + korunan kullanıcı/stale bağlantısı beklenir.
        var expectedCatalogLinks = EducationContentCatalog.Topics.Single(topic => topic.Key == TopicKey).ResourceKeys.Count;
        Assert.Equal(expectedCatalogLinks + 1, await CountAsync(repository,
            "SELECT COUNT(*) AS n FROM resource_topic_links WHERE topic_key = $key;", ("$key", TopicKey)));
        Assert.Single(await repository.QueryAsync(
            "SELECT resource_id FROM resource_topic_links WHERE topic_key = 'user-ozel-konu';"));
        Assert.Equal("Kullanıcı notu", Assert.Single(await repository.QueryAsync(
            "SELECT content FROM content_topic_notes WHERE topic_key = $key;", ("$key", TopicKey))).Text("content"));
        Assert.Single(await repository.QueryAsync(
            "SELECT resource_id FROM resource_favorites WHERE resource_id = $id;", ("$id", stale.Id)));
        var watched = Assert.Single(await repository.QueryAsync(
            "SELECT is_watched FROM resource_watch_progress WHERE resource_id = $id;", ("$id", stale.Id)));
        Assert.Equal(1, Convert.ToInt32(watched.Number("is_watched")));
    }

    [Fact]
    public async Task SeedFailure_RollsBackExerciseQuizAndLinkChangesTogether()
    {
        using var temp = new TempDatabase();
        var (_, repository, seed) = await SeedAsync(temp);
        var exerciseId = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM lesson_exercises WHERE topic_key = $key ORDER BY id LIMIT 1;", ("$key", TopicKey))).Id;
        var stale = Assert.Single(await repository.QueryAsync(
            "SELECT id FROM resource_catalog WHERE stable_key = 'freecodecamp';"));

        await repository.ExecuteAsync(
            "UPDATE lesson_exercises SET answer = 'BOZUK CEVAP' WHERE id = $id;", ("$id", exerciseId));
        await repository.ExecuteAsync(
            "UPDATE lesson_quiz_map SET sort_order = 99 WHERE topic_key = $key;", ("$key", TopicKey));
        await repository.ExecuteAsync(
            "INSERT INTO resource_topic_links (topic_key, resource_id, sort_order) VALUES ($topic, $id, 99);",
            ("$topic", TopicKey), ("$id", stale.Id));
        await repository.ExecuteAsync(
            """
            CREATE TRIGGER fail_quiz_map_update BEFORE UPDATE ON lesson_quiz_map
            BEGIN SELECT RAISE(ABORT, 'seed quiz update failure'); END;
            """);

        await Assert.ThrowsAnyAsync<Exception>(() => seed.SeedAsync());

        Assert.Equal("BOZUK CEVAP", Assert.Single(await repository.QueryAsync(
            "SELECT answer FROM lesson_exercises WHERE id = $id;", ("$id", exerciseId))).Text("answer"));
        Assert.Single(await repository.QueryAsync(
            "SELECT resource_id FROM resource_topic_links WHERE topic_key = $key AND resource_id = $id;",
            ("$key", TopicKey), ("$id", stale.Id)));
        Assert.Equal(99, Convert.ToInt32(Assert.Single(await repository.QueryAsync(
            "SELECT sort_order FROM lesson_quiz_map WHERE topic_key = $key ORDER BY question_id LIMIT 1;",
            ("$key", TopicKey))).Number("sort_order")));
    }

    private static async Task<(EducationContentService Service, EntityRepository Repository, EducationContentSeedService Seed)> SeedAsync(
        TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var seed = new EducationContentSeedService(repository);
        await seed.SeedAsync();
        return (new EducationContentService(repository), repository, seed);
    }

    private static async Task<int> CountAsync(
        EntityRepository repository, string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await repository.QueryAsync(sql, parameters);
        return Convert.ToInt32(rows[0].Number("n"));
    }
}
