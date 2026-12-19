using System.IO;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Models;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 21 (P21-04) — soru/wrong-book analizi (ders/konu/tür).
/// Kabul: her yanlış kayıtlı girer ve tekrar planına girer.
/// </summary>
public class Phase21WrongBookTests
{
    private static async Task<EntityRepository> CreateSeededRepositoryAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return repository;
    }

    private static WrongQuestionService CreateWrongService(EntityRepository repository, TempDatabase temp) =>
        new(repository, new AttachmentStorageService(Path.Combine(temp.DirectoryPath, "att")));

    [Fact]
    public async Task Migration34_AddsContentTypeColumns()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        Assert.Equal(DatabaseSchema.CurrentVersion,
            await DatabaseMigrationService.ReadVersionAsync(temp.Context));

        var errorColumns = await repository.QueryAsync("PRAGMA table_info(question_errors);");
        Assert.Contains(errorColumns, column => column.Text("name") == "content_topic_key");

        var detailColumns = await repository.QueryAsync("PRAGMA table_info(question_error_details);");
        Assert.Contains(detailColumns, column => column.Text("name") == "question_type");

        var index = await repository.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type = 'index' AND name = 'ix_errors_content_topic';");
        Assert.Single(index);
    }

    [Fact]
    public async Task QuizWrong_WritesDersKonuTuri_AndEntersReviewQueue()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);

        var topics = await content.GetTopicsAsync("tyt-matematik");
        var topic = topics.First(candidate => candidate.TotalQuestionCount > 0);
        var question = (await repository.QueryAsync(
            """
            SELECT m.question_id, q.correct_option
            FROM lesson_quiz_map m
            JOIN questions q ON q.id = m.question_id
            WHERE m.topic_key = $key
            ORDER BY m.sort_order, m.question_id
            LIMIT 1;
            """,
            ("$key", topic.Key)))[0];
        var questionId = Convert.ToInt64(question.Number("question_id"));
        var correctOption = question.Text("correct_option") ?? "A";

        var result = await content.AnswerQuizAsync(questionId, correctOption == "A" ? "B" : "A");
        Assert.False(result.IsCorrect);

        var errorRow = Assert.Single(await repository.QueryAsync(
            "SELECT content_topic_key FROM question_errors;"));
        Assert.Equal(topic.Key, errorRow.Text("content_topic_key"));

        var detailRow = Assert.Single(await repository.QueryAsync(
            "SELECT d.question_type, d.source FROM question_error_details d;"));
        Assert.Equal(WrongQuestionMetadata.TypeMultipleChoice, detailRow.Text("question_type"));
        Assert.Equal("Mini test", detailRow.Text("source"));

        var wrongService = CreateWrongService(repository, temp);
        Assert.Contains(await wrongService.GetTypeGroupsAsync(), group =>
            group.Type == WrongQuestionMetadata.TypeMultipleChoice && group.Count == 1);

        var topicGroup = Assert.Single(await wrongService.GetTopicGroupsAsync());
        Assert.Equal(topic.Key, topicGroup.ContentTopicKey);
        Assert.Equal(topic.Title, topicGroup.TopicName);

        // Her yanlış tekrar planına girer.
        var due = await content.GetDueReviewsAsync();
        Assert.Contains(due, item => item.TopicKey == topic.Key);

        // Tür filtresi doğru çalışır.
        Assert.Single(await wrongService.ListAsync(
            new WrongQuestionFilter(QuestionType: WrongQuestionMetadata.TypeMultipleChoice)));
        Assert.Empty(await wrongService.ListAsync(
            new WrongQuestionFilter(QuestionType: WrongQuestionMetadata.TypeOpenEnded)));
    }

    [Fact]
    public async Task ExerciseWrong_WritesWrongBook_AndReviewItem()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);

        var topics = await content.GetTopicsAsync("tyt-matematik");
        var topic = topics.First(candidate => candidate.TotalExerciseCount > 0);
        var detail = await content.GetTopicAsync(topic.Key);
        Assert.NotNull(detail);
        var exercise = detail!.Exercises[0];

        await content.RecordExerciseWrongAsync(
            topic.Key, exercise.ExerciseKey, exercise.Prompt, exercise.Solution);

        var errorRow = Assert.Single(await repository.QueryAsync(
            "SELECT content_topic_key FROM question_errors;"));
        Assert.Equal(topic.Key, errorRow.Text("content_topic_key"));

        var detailRow = Assert.Single(await repository.QueryAsync(
            "SELECT d.question_type, d.source FROM question_error_details d;"));
        Assert.Equal(WrongQuestionMetadata.TypeOpenEnded, detailRow.Text("question_type"));
        Assert.Equal("Alıştırma", detailRow.Text("source"));

        var reviewItem = Assert.Single(await repository.QueryAsync(
            "SELECT item_key, item_type, topic_key, is_mastered FROM learning_review_items;"));
        Assert.Equal($"exercise:{exercise.ExerciseKey}", reviewItem.Text("item_key"));
        Assert.Equal("topic", reviewItem.Text("item_type"));
        Assert.Equal(topic.Key, reviewItem.Text("topic_key"));
        Assert.Equal(0, reviewItem.Number("is_mastered"));

        var history = Assert.Single(await repository.QueryAsync(
            "SELECT action FROM review_history WHERE action = 'exercise_wrong';"));
        Assert.Equal("exercise_wrong", history.Text("action"));

        var progress = Assert.Single(await repository.QueryAsync(
            "SELECT status FROM topic_progress WHERE topic_key = $key;", ("$key", topic.Key)));
        Assert.Equal("needs_review", progress.Text("status"));

        // Tekrara girer: hem due listesi hem tür analizi görür.
        var due = await content.GetDueReviewsAsync();
        Assert.Contains(due, item => item.ItemKey == $"exercise:{exercise.ExerciseKey}");
        var wrongService = CreateWrongService(repository, temp);
        Assert.Contains(await wrongService.GetTypeGroupsAsync(), group =>
            group.Type == WrongQuestionMetadata.TypeOpenEnded && group.Count == 1);
    }

    [Fact]
    public async Task LearningHub_WrongExerciseAnswer_RecordsMistake()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);
        var viewModel = new LearningHubViewModel(content, repository);

        await viewModel.LoadAsync();
        var track = viewModel.Tracks.First(candidate => candidate.Key == "tyt-matematik");
        await viewModel.SelectTrackCommand.ExecuteAsync(track);

        var topic = viewModel.Topics.First(candidate => candidate.TotalExerciseCount > 0);
        await viewModel.SelectTopicCommand.ExecuteAsync(topic);

        var detail = await content.GetTopicAsync(topic.Key);
        Assert.NotNull(detail);
        var exercise = viewModel.Exercises.First();
        // Değerlendirme yalnızca gerçek cevap varsa çalışır.
        Assert.False(string.IsNullOrWhiteSpace(detail!.Exercises[0].Answer));
        exercise.UserAnswer = "__faz21_yanlis_cevap__";
        await exercise.CheckAnswerCommand.ExecuteAsync(null);

        var wrongService = CreateWrongService(repository, temp);
        var items = await wrongService.ListAsync(new WrongQuestionFilter());
        var recorded = Assert.Single(items);
        Assert.Equal(WrongQuestionMetadata.TypeOpenEnded, recorded.QuestionType);
        Assert.Equal("Alıştırma", recorded.Source);
        Assert.False(recorded.IsMastered);

        var group = Assert.Single(await wrongService.GetTopicGroupsAsync());
        Assert.Equal(topic.Key, group.ContentTopicKey);
        Assert.Equal(topic.Title, group.TopicName);
    }

    [Fact]
    public async Task LinkedContentTopic_ResolvesLegacySubjectAndTopic()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);

        var topics = await content.GetTopicsAsync("tyt-matematik");
        var topic = topics.First(candidate => candidate.TotalQuestionCount > 0);

        var subjectId = await repository.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik",
            ["category"] = "TYT"
        });
        var personalTopicId = await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["name"] = topic.Title
        });
        await repository.InsertAsync("topic_content_links", new Dictionary<string, object?>
        {
            ["topic_id"] = personalTopicId,
            ["content_topic_key"] = topic.Key
        });

        var question = (await repository.QueryAsync(
            """
            SELECT m.question_id, q.correct_option
            FROM lesson_quiz_map m
            JOIN questions q ON q.id = m.question_id
            WHERE m.topic_key = $key
            ORDER BY m.sort_order, m.question_id
            LIMIT 1;
            """,
            ("$key", topic.Key)))[0];
        var questionId = Convert.ToInt64(question.Number("question_id"));
        var correctOption = question.Text("correct_option") ?? "A";
        await content.AnswerQuizAsync(questionId, correctOption == "A" ? "B" : "A");

        var errorRow = Assert.Single(await repository.QueryAsync(
            "SELECT subject_id, topic_id FROM question_errors;"));
        Assert.Equal(subjectId, Convert.ToInt64(errorRow.Number("subject_id")));
        Assert.Equal(personalTopicId, Convert.ToInt64(errorRow.Number("topic_id")));

        var group = Assert.Single(await CreateWrongService(repository, temp).GetTopicGroupsAsync());
        Assert.Equal(topic.Title, group.TopicName);
        Assert.Equal("Matematik", group.SubjectName);
    }

    [Fact]
    public async Task ManualEntry_KeepsSelectedQuestionType()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var service = CreateWrongService(repository, temp);

        await service.CreateAsync(new WrongQuestionDraft(
            "Geometri sorusu", null, null, "Formül unutma", "Çözüm notu",
            WrongQuestionMetadata.Hard, "Kaynak kitap",
            System.DateTime.Now.AddDays(3).ToString("yyyy-MM-dd HH:mm:ss"),
            3, false, WrongQuestionMetadata.TypeMultipleChoice));

        var saved = Assert.Single(await service.ListAsync(new WrongQuestionFilter()));
        Assert.Equal(WrongQuestionMetadata.TypeMultipleChoice, saved.QuestionType);
        Assert.Contains(await service.GetTypeGroupsAsync(), group =>
            group.Type == WrongQuestionMetadata.TypeMultipleChoice && group.Count == 1);

        // Tür alanı boş güncellenirse mevcut değer korunur.
        await service.UpdateAsync(saved.Id, new WrongQuestionDraft(
            saved.QuestionText, null, null, saved.MistakeReason, saved.SolutionNote,
            saved.Difficulty, saved.Source, saved.NextReviewAt, saved.ReviewIntervalDays,
            saved.IsMastered, QuestionType: null));

        var updated = await service.GetAsync(saved.Id);
        Assert.NotNull(updated);
        Assert.Equal(WrongQuestionMetadata.TypeMultipleChoice, updated!.QuestionType);
        Assert.Equal(saved.Id, updated.Id);
    }
}
