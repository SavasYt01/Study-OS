using StudyOS.App.Data;
using System.Globalization;
using StudyOS.App.Models;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// SRS aralığı, yanlış defteri notu, kalite eşlemesi ve bekleyen tekrar sayımı
/// için tutarlılık regresyonları. Tamamı geçici veritabanı kullanır.
/// </summary>
public class SrsConsistencyTests
{
    [Fact]
    public async Task CorrectRetry_UsesSrsSchedule_AndWritesAlignedHistoryAndEvents()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var question = await FirstQuestionAsync(service, "tyt-mat-01");
        var (correct, wrong) = await OptionsAsync(repository, question.Id);
        var itemKey = $"quiz:{question.Id}";

        await service.AnswerQuizAsync(question.Id, wrong);
        var retry = await service.RetryReviewQuestionAsync(itemKey, correct);
        Assert.True(retry.RetryCompleted);

        var expected = ReviewSchedulingService.ScheduleCorrectAnswer(0);
        var item = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM learning_review_items WHERE item_key = $key;", ("$key", itemKey)));
        Assert.Equal(expected.IntervalDays, Convert.ToInt32(item.Number("interval_days")));
        Assert.Equal(expected.Repetitions, Convert.ToInt32(item.Number("repetitions")));
        Assert.Equal(ReviewSchedulingService.CorrectAnswerQuality, Convert.ToInt32(item.Number("last_quality")));
        Assert.Equal(1, Convert.ToInt32(item.Number("is_mastered")));

        var reviewEvent = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM learning_review_events WHERE item_key = $key;", ("$key", itemKey)));
        Assert.Equal(ReviewSchedulingService.CorrectAnswerQuality, Convert.ToInt32(reviewEvent.Number("quality")));
        Assert.Equal(expected.IntervalDays, Convert.ToInt32(reviewEvent.Number("interval_days")));
        Assert.Equal(item.Text("due_at"), reviewEvent.Text("due_at"));

        var history = await service.GetReviewHistoryAsync();
        Assert.Contains(history, h => h.Action == "quiz_wrong");
        var correctHistory = Assert.Single(history, h => h.Action == "quiz_retry_correct");
        Assert.Contains(question.Prompt, correctHistory.Note!, StringComparison.Ordinal);
        Assert.Contains(ReviewSchedulingService.CorrectAnswerLabel, correctHistory.Note!, StringComparison.Ordinal);
        Assert.Contains($"{expected.IntervalDays} gün", correctHistory.Note!, StringComparison.Ordinal);

        var errorId = await LinkedErrorIdAsync(repository, itemKey);
        var wrongBook = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM question_errors WHERE id = $id;", ("$id", errorId)));
        Assert.Equal(1, Convert.ToInt32(wrongBook.Number("is_mastered")));
        Assert.Equal(expected.IntervalDays, Convert.ToInt32(wrongBook.Number("review_interval_days")));
        var expectedLocalDue = DateTime.Parse(
                item.Text("due_at")!, CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal)
            .ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        Assert.Equal(expectedLocalDue, wrongBook.Text("next_review_at"));
    }

    [Fact]
    public async Task WrongThenNextDayCorrect_DoesNotJumpStraightToThirtyDays()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var question = await FirstQuestionAsync(service, "tyt-mat-01");
        var (correct, wrong) = await OptionsAsync(repository, question.Id);
        var itemKey = $"quiz:{question.Id}";
        var yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");

        await service.AnswerQuizAsync(question.Id, wrong);
        await repository.ExecuteAsync(
            "UPDATE learning_review_items SET due_at = $due WHERE item_key = $key;",
            ("$due", yesterday), ("$key", itemKey));
        Assert.Contains(await service.GetDueReviewsAsync(), item => item.ItemKey == itemKey);
        var before = Assert.Single(await repository.QueryAsync(
            "SELECT interval_days FROM learning_review_items WHERE item_key = $key;", ("$key", itemKey)));
        Assert.Equal(1, Convert.ToInt32(before.Number("interval_days")));

        await service.RetryReviewQuestionAsync(itemKey, correct);

        var expected = ReviewSchedulingService.Schedule(ReviewSchedulingService.CorrectAnswerQuality, 0);
        var after = Assert.Single(await repository.QueryAsync(
            "SELECT * FROM learning_review_items WHERE item_key = $key;", ("$key", itemKey)));
        var interval = Convert.ToInt32(after.Number("interval_days"));
        Assert.Equal(expected.IntervalDays, interval);
        Assert.NotEqual(30, interval);
        Assert.True(interval < 30);
        Assert.Equal(expected.Repetitions, Convert.ToInt32(after.Number("repetitions")));
        Assert.NotEqual(4, Convert.ToInt32(after.Number("repetitions")));

        var errorId = await LinkedErrorIdAsync(repository, itemKey);
        var wrongBook = Assert.Single(await repository.QueryAsync(
            "SELECT review_interval_days FROM question_errors WHERE id = $id;", ("$id", errorId)));
        Assert.Equal(interval, Convert.ToInt32(wrongBook.Number("review_interval_days")));
    }

    [Fact]
    public async Task RepeatedWrongAnswer_PreservesUserSolutionNote_AndAddsMissingGuidanceOnce()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var question = await FirstQuestionAsync(service, "tyt-mat-01");
        var (_, wrong) = await OptionsAsync(repository, question.Id);
        var itemKey = $"quiz:{question.Id}";
        const string userNote = "Benim notum: önce ortak paydayı bul, sonra sadeleştir.";

        await service.AnswerQuizAsync(question.Id, wrong);
        var errorId = await LinkedErrorIdAsync(repository, itemKey);
        await repository.ExecuteAsync(
            "UPDATE question_errors SET solution_note = $note WHERE id = $id;",
            ("$note", userNote), ("$id", errorId));

        await service.AnswerQuizAsync(question.Id, wrong);
        var firstGuidance = ReviewSchedulingService.Guidance("Bilinmiyor");
        var note = (await WrongBookNoteAsync(repository, errorId))!;
        Assert.Contains(userNote, note, StringComparison.Ordinal);
        Assert.Contains(firstGuidance, note, StringComparison.Ordinal);
        Assert.Equal(2, await CountAsync(repository, "SELECT COUNT(*) AS n FROM question_attempts;"));

        await service.RecordWrongAnswerReasonAsync(question.Id, "Formül unutma");
        await service.RecordWrongAnswerReasonAsync(question.Id, "Formül unutma");
        note = (await WrongBookNoteAsync(repository, errorId))!;
        var secondGuidance = ReviewSchedulingService.Guidance("Formül unutma");
        Assert.Contains(userNote, note, StringComparison.Ordinal);
        Assert.Contains(secondGuidance, note, StringComparison.Ordinal);
        Assert.Equal(1, CountOccurrences(note, secondGuidance));
    }

    [Fact]
    public async Task RecordWrongAnswerReason_PreservesUserSolutionNote_AndAddsMissingGuidanceOnce()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var question = await FirstQuestionAsync(service, "tyt-mat-02");
        var (_, wrong) = await OptionsAsync(repository, question.Id);
        var itemKey = $"quiz:{question.Id}";
        const string userNote = "Öğretmenin verdiği özel çözüm yolu.";

        await service.AnswerQuizAsync(question.Id, wrong);
        var errorId = await LinkedErrorIdAsync(repository, itemKey);
        await repository.ExecuteAsync(
            "UPDATE question_errors SET solution_note = $note WHERE id = $id;",
            ("$note", userNote), ("$id", errorId));

        await service.RecordWrongAnswerReasonAsync(question.Id, "Dikkat hatası");
        await service.RecordWrongAnswerReasonAsync(question.Id, "Dikkat hatası");

        var note = (await WrongBookNoteAsync(repository, errorId))!;
        var guidance = ReviewSchedulingService.Guidance("Dikkat hatası");
        Assert.Contains(userNote, note, StringComparison.Ordinal);
        Assert.Equal(1, CountOccurrences(note, guidance));
    }

    [Fact]
    public async Task MapReviewItem_MapsZeroQualityAsValid_AndNullAsMissing()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var past = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd HH:mm:ss");
        int?[] qualities = [0, 1, 2, 3, null];

        foreach (var quality in qualities)
        {
            var suffix = quality?.ToString() ?? "null";
            await repository.InsertAsync("learning_review_items", new Dictionary<string, object?>
            {
                ["item_key"] = $"topic:quality:{suffix}",
                ["item_type"] = "topic",
                ["topic_key"] = "tyt-mat-01",
                ["prompt"] = $"Kalite {suffix}",
                ["interval_days"] = 1,
                ["repetitions"] = 0,
                ["due_at"] = past,
                ["last_quality"] = quality
            });
        }

        var due = await service.GetDueReviewsAsync(50);
        foreach (var quality in qualities)
        {
            var suffix = quality?.ToString() ?? "null";
            var item = Assert.Single(due, d => d.ItemKey == $"topic:quality:{suffix}");
            Assert.Equal(quality, item.LastQuality);
        }
    }

    [Fact]
    public async Task LearnedGuard_BlocksTopicLinkedOpenWrongBook_ButNotUnrelatedRecords()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var question = await FirstQuestionAsync(service, "tyt-mat-01");

        var linkedId = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "Bu konuya bağlı açık hata",
            ["is_mastered"] = 0
        });
        await repository.ExecuteAsync(
            "INSERT INTO question_error_review_links (question_error_id, question_id) VALUES ($id, $question);",
            ("$id", linkedId), ("$question", question.Id));
        var unrelatedId = await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "Konuya bağlanmamış genel hata",
            ["is_mastered"] = 0
        });

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.SetTopicStatusAsync("tyt-mat-01", "learned"));
        Assert.NotEqual("learned", (await service.GetTopicAsync("tyt-mat-01"))!.Progress.Status);

        await service.SetTopicStatusAsync("tyt-mat-02", "learned");
        Assert.Equal("learned", (await service.GetTopicAsync("tyt-mat-02"))!.Progress.Status);

        var counts = await service.GetPendingReviewSourcesAsync();
        Assert.Equal(2, counts.LegacyWrongBookOpen);
        Assert.Contains(await repository.QueryAsync("SELECT id FROM question_errors WHERE is_mastered = 0;"),
            row => row.Id == linkedId || row.Id == unrelatedId);
    }

    [Fact]
    public async Task GetPendingReviewCount_CountsAllOpenSourcesWithoutDoubleCounting()
    {
        using var temp = new TempDatabase();
        var (service, repository) = await CreateSeededAsync(temp);
        var question = await FirstQuestionAsync(service, "tyt-mat-01");
        var (correct, wrong) = await OptionsAsync(repository, question.Id);
        var itemKey = $"quiz:{question.Id}";

        Assert.Equal(0, await service.GetPendingReviewCountAsync());

        await service.AnswerQuizAsync(question.Id, wrong);
        var afterWrong = await service.GetPendingReviewSourcesAsync();
        Assert.Equal(1, afterWrong.SrsOpen);
        Assert.Equal(0, afterWrong.LegacyWrongBookOpen);
        Assert.Equal(1, afterWrong.Total);

        await repository.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["question_text"] = "Bağımsız açık hata", ["is_mastered"] = 0
        });
        await repository.InsertAsync("flashcards", new Dictionary<string, object?>
        {
            ["front"] = "word", ["back"] = "kelime", ["is_mastered"] = 0
        });
        var withLegacy = await service.GetPendingReviewSourcesAsync();
        Assert.Equal(1, withLegacy.SrsOpen);
        Assert.Equal(1, withLegacy.LegacyWrongBookOpen);
        Assert.Equal(1, withLegacy.LegacyFlashcardsOpen);
        Assert.Equal(3, await service.GetPendingReviewCountAsync());

        await service.RetryReviewQuestionAsync(itemKey, correct);
        var afterMastery = await service.GetPendingReviewSourcesAsync();
        Assert.Equal(0, afterMastery.SrsOpen);
        Assert.Equal(2, afterMastery.Total);
        Assert.Equal(2, await service.GetPendingReviewCountAsync());
    }

    private static async Task<(EducationContentService Service, EntityRepository Repository)> CreateSeededAsync(
        TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return (new EducationContentService(repository), repository);
    }

    private static async Task<QuizQuestionItem> FirstQuestionAsync(
        EducationContentService service, string topicKey)
    {
        var detail = await service.GetTopicAsync(topicKey);
        Assert.NotNull(detail);
        return detail.Questions[0];
    }

    private static async Task<(string Correct, string Wrong)> OptionsAsync(
        EntityRepository repository, long questionId)
    {
        var rows = await repository.QueryAsync(
            "SELECT correct_option FROM questions WHERE id = $id;", ("$id", questionId));
        var correct = Assert.Single(rows).Text("correct_option")!;
        return (correct, correct == "A" ? "B" : "A");
    }

    private static async Task<long> LinkedErrorIdAsync(EntityRepository repository, string itemKey)
    {
        var link = Assert.Single(await repository.QueryAsync(
            "SELECT question_error_id FROM question_error_review_links WHERE review_item_key = $key;",
            ("$key", itemKey)));
        return Convert.ToInt64(link.Number("question_error_id"));
    }

    private static async Task<string?> WrongBookNoteAsync(EntityRepository repository, long errorId)
    {
        var row = Assert.Single(await repository.QueryAsync(
            "SELECT solution_note FROM question_errors WHERE id = $id;", ("$id", errorId)));
        return row.Text("solution_note");
    }

    private static async Task<int> CountAsync(EntityRepository repository, string sql) =>
        Convert.ToInt32((await repository.QueryAsync(sql))[0].Number("n"));

    private static int CountOccurrences(string text, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = text.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }
        return count;
    }
}
