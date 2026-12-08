using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Ders Merkezi (v16): URL ayrıştırma, servis işlemleri ve şema doğrulaması.</summary>
public sealed class CourseCenterTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public void Dispose() => _temp.Dispose();

    private async Task<(EntityRepository Repo, long SubjectId)> SeedAsync()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var subjectId = await repo.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "TYT Matematik",
            ["category"] = "tyt",
            ["sort_order"] = 1,
            ["is_active"] = 1
        });
        return (repo, subjectId);
    }

    // ------------------------------------------------------------ migration

    [Fact]
    public async Task FreshDatabase_ContainsVersion16Objects()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(_temp.Context));
        await using var connection = await _temp.Context.CreateConnectionAsync();
        foreach (var table in DatabaseSchema.Version16Tables)
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='{table}';")));
        }
        foreach (var index in new[] { "ix_user_topic_resources_topic", "ix_topic_video_notes_resource" })
        {
            Assert.Equal(1, Convert.ToInt32(await ScalarAsync(connection,
                $"SELECT COUNT(*) FROM sqlite_master WHERE type='index' AND name='{index}';")));
        }
    }

    [Fact]
    public async Task SecondMigrationRun_IsIdempotentForVersion16()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(_temp.Context));
    }

    // ---------------------------------------------------------- URL parsing

    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ", "dQw4w9WgXcQ", null)]
    [InlineData("https://youtu.be/dQw4w9WgXcQ", "dQw4w9WgXcQ", null)]
    [InlineData("https://www.youtube.com/shorts/dQw4w9WgXcQ", "dQw4w9WgXcQ", null)]
    [InlineData("https://www.youtube.com/embed/dQw4w9WgXcQ", "dQw4w9WgXcQ", null)]
    [InlineData("https://music.youtube.com/watch?v=dQw4w9WgXcQ", "dQw4w9WgXcQ", null)]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ&list=PLFgquLnL59alW3xmYiWRaoz0oM3H7JSji", "dQw4w9WgXcQ", "PLFgquLnL59alW3xmYiWRaoz0oM3H7JSji")]
    [InlineData("https://www.youtube.com/playlist?list=PLFgquLnL59alW3xmYiWRaoz0oM3H7JSji", null, "PLFgquLnL59alW3xmYiWRaoz0oM3H7JSji")]
    public void Parse_RecognizesKnownYouTubeForms(string url, string? videoId, string? playlistId)
    {
        var parsed = YouTubeUrlParser.Parse(url);
        Assert.Equal(videoId, parsed.VideoId);
        Assert.Equal(playlistId, parsed.PlaylistId);
        Assert.True(parsed.HasAny);
    }

    [Theory]
    [InlineData("https://vimeo.com/123456")]
    [InlineData("https://example.com/watch?v=short")]
    [InlineData("not a url")]
    [InlineData("")]
    [InlineData(null)]
    public void Parse_RejectsUnknownOrInvalidInput(string? url)
    {
        Assert.False(YouTubeUrlParser.Parse(url).HasAny);
    }

    [Fact]
    public void BuildUrls_ProduceCanonicalLinks()
    {
        Assert.Equal("https://www.youtube.com/watch?v=abc123XYZ_-", YouTubeUrlParser.BuildWatchUrl("abc123XYZ_-"));
        Assert.Equal("https://www.youtube.com/playlist?list=PLabc123", YouTubeUrlParser.BuildPlaylistUrl("PLabc123"));
    }

    // -------------------------------------------------------------- service

    [Fact]
    public async Task AddUnitAndTopic_BuildHierarchy()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);

        var unitId = await service.AddUnitAsync(subjectId, "Temel Kavramlar");
        var topicId = await service.AddTopicAsync(subjectId, "Doğal Sayılar", unitId);

        var detail = await service.GetCourseDetailAsync(subjectId);
        Assert.Equal(2, detail.Topics.Count);
        var unit = detail.Topics.Single(t => t.Id == unitId);
        Assert.True(unit.IsUnit);
        var topic = detail.Topics.Single(t => t.Id == topicId);
        Assert.False(topic.IsUnit);
        Assert.Equal(unitId, topic.ParentTopicId);
    }

    [Fact]
    public async Task AddTopic_WithForeignUnit_IsRejected()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var otherSubject = await repo.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Fizik", ["category"] = "tyt", ["sort_order"] = 2, ["is_active"] = 1
        });
        var foreignUnit = await service.AddUnitAsync(otherSubject, "Kütle");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AddTopicAsync(subjectId, "Hata", foreignUnit));
    }

    [Fact]
    public async Task TryDeleteTopic_BlocksUnitWithChildren()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var unitId = await service.AddUnitAsync(subjectId, "Sayılar");
        await service.AddTopicAsync(subjectId, "Bölme", unitId);

        var error = await service.TryDeleteTopicAsync(unitId);
        Assert.NotNull(error);
        // Alt konu yokken silme çalışır.
        var detail = await service.GetCourseDetailAsync(subjectId);
        var child = detail.Topics.Single(t => t.Name == "Bölme");
        Assert.Null(await service.TryDeleteTopicAsync(child.Id));
    }

    [Fact]
    public async Task AddYouTube_SavesNormalizedUrlAndRejectsUnknown()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Problemler");

        var ok = await service.AddYouTubeAsync(topicId, "https://youtu.be/dQw4w9WgXcQ");
        Assert.True(ok.Success);
        Assert.Equal("video", ok.Kind);
        Assert.Equal("https://www.youtube.com/watch?v=dQw4w9WgXcQ", ok.NormalizedUrl);

        var playlist = await service.AddYouTubeAsync(topicId,
            "https://www.youtube.com/playlist?list=PLFgquLnL59alW3xmYiWRaoz0oM3H7JSji");
        Assert.Equal("playlist", playlist.Kind);

        var bad = await service.AddYouTubeAsync(topicId, "https://vimeo.com/123");
        Assert.False(bad.Success);
        Assert.False(string.IsNullOrWhiteSpace(bad.Message));

        var detail = await service.GetCourseDetailAsync(subjectId);
        Assert.Equal(2, detail.Resources.Count);
    }

    [Fact]
    public async Task SetResourceCompleted_TogglesState()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Rasyonel Sayılar");
        var result = await service.AddYouTubeAsync(topicId, "https://youtu.be/dQw4w9WgXcQ");

        var detail = await service.GetCourseDetailAsync(subjectId);
        var resource = detail.Resources.Single(r => r.Id == detail.Resources[0].Id);
        Assert.False(resource.IsCompleted);

        await service.SetResourceCompletedAsync(resource.Id, true);
        detail = await service.GetCourseDetailAsync(subjectId);
        Assert.True(detail.Resources[0].IsCompleted);

        await service.SetResourceCompletedAsync(resource.Id, false);
        detail = await service.GetCourseDetailAsync(subjectId);
        Assert.False(detail.Resources[0].IsCompleted);
    }

    [Fact]
    public async Task AddVideoNote_StoresTimestampAndValidates()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Problemler");
        var video = await service.AddYouTubeAsync(topicId, "https://youtu.be/dQw4w9WgXcQ");
        var detail = await service.GetCourseDetailAsync(subjectId);
        var resourceRowId = detail.Resources[0].Id;

        await service.AddVideoNoteAsync(resourceRowId, "Bu adımı tekrar izle", 205);
        await service.AddVideoNoteAsync(resourceRowId, "Formül notu", null);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddVideoNoteAsync(resourceRowId, " ", null));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddVideoNoteAsync(resourceRowId, "Geçersiz", -5));

        detail = await service.GetCourseDetailAsync(subjectId);
        Assert.Equal(2, detail.Notes.Count);
        var stamped = detail.Notes.Single(n => n.TimestampSeconds is not null);
        Assert.Equal(205, stamped.TimestampSeconds);
        Assert.Equal("[00:03:25] Bu adımı tekrar izle", stamped.Display);
    }

    [Fact]
    public async Task SetTopicStatus_OnlyAllowsKnownStates()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Sayılar");

        await service.SetTopicStatusAsync(topicId, "learned");
        var detail = await service.GetCourseDetailAsync(subjectId);
        Assert.Equal("learned", detail.Topics[0].Status);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.SetTopicStatusAsync(topicId, "bilmemne"));
    }

    [Fact]
    public async Task GetCourseOverviews_AggregatesCounts()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var t1 = await service.AddTopicAsync(subjectId, "Sayılar");
        await service.AddTopicAsync(subjectId, "Oran");
        await service.SetTopicStatusAsync(t1, "learned");

        var overviews = await service.GetCourseOverviewsAsync();
        var course = overviews.Single(c => c.Id == subjectId);
        Assert.Equal(2, course.TotalTopics);
        Assert.Equal(1, course.LearnedTopics);
        Assert.Equal(50, course.ProgressPercent);
        Assert.Equal("TYT Matematik", course.Name);
    }

    [Fact]
    public async Task AttachLibraryPdf_RequiresExistingItem()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Geometri");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AttachLibraryPdfAsync(topicId, 9999, "yok.pdf"));

        var libraryId = await repo.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["kind"] = "pdf",
            ["title"] = "Geometri Notu",
            ["path_or_url"] = "C:\\geometri.pdf",
            ["subject_category"] = "tyt"
        });
        await service.AttachLibraryPdfAsync(topicId, libraryId, "Geometri Notu");

        var detail = await service.GetCourseDetailAsync(subjectId);
        var pdf = detail.Resources.Single(r => r.Kind == "pdf");
        Assert.True(pdf.IsLibraryItem);
    }

    [Fact]
    public async Task RemoveResource_DeletesRowAndCascadesNotes()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Sayılar");
        await service.AddYouTubeAsync(topicId, "https://youtu.be/dQw4w9WgXcQ");
        var detail = await service.GetCourseDetailAsync(subjectId);
        var resourceId = detail.Resources[0].Id;
        await service.AddVideoNoteAsync(resourceId, "not", 10);

        await service.RemoveResourceAsync(resourceId);
        detail = await service.GetCourseDetailAsync(subjectId);
        Assert.Empty(detail.Resources);
        Assert.Empty(detail.Notes);
    }

    [Fact]
    public async Task TopicTasks_UseSharedPlannerRows()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Problemler");

        var taskId = await service.AddTopicTaskAsync(subjectId, topicId, "10 soru çöz", 45);
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddTopicTaskAsync(subjectId, topicId, " ", 30));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.AddTopicTaskAsync(subjectId, topicId, "Süre aşımı", 600));

        var tasks = await service.GetTopicTasksAsync(topicId);
        var task = Assert.Single(tasks);
        Assert.Equal("10 soru çöz", task.Title);
        Assert.False(task.IsDone);
        Assert.Equal("Planlandı", task.StatusLabel);

        await service.CompleteTopicTaskAsync(taskId);
        tasks = await service.GetTopicTasksAsync(topicId);
        Assert.True(tasks[0].IsDone);

        // Görev Planner'ın gerçek tablosunda (study_tasks) tek satırdır.
        var plannerRows = await repo.QueryAsync("SELECT COUNT(*) AS n FROM study_tasks WHERE topic_id = @t;",
            ("@t", topicId));
        Assert.Equal(1, Convert.ToInt32(plannerRows[0].Number("n")));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CompleteTopicTaskAsync(9999));
    }

    [Fact]
    public async Task LibraryPdfCandidates_ReturnOnlyPdfKind()
    {
        await SeedAsync();
        var service = new CourseCenterService(new EntityRepository(_temp.Context));
        var repo = new EntityRepository(_temp.Context);

        await repo.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["kind"] = "pdf", ["title"] = "B PDF", ["path_or_url"] = "C:\\b.pdf"
        });
        await repo.InsertAsync("library_items", new Dictionary<string, object?>
        {
            ["kind"] = "link", ["title"] = "Link", ["path_or_url"] = "https://example.com"
        });

        var pdfs = await service.GetLibraryPdfCandidatesAsync();
        var candidate = Assert.Single(pdfs);
        Assert.Equal("B PDF", candidate.Title);
    }

    [Fact]
    public async Task TopicQuestionStats_ReadRealRowsOnly()
    {
        var (repo, subjectId) = await SeedAsync();
        var service = new CourseCenterService(repo);
        var topicId = await service.AddTopicAsync(subjectId, "Sayılar");

        // Veri yokken boş istatistik: sahte sayı üretilmez.
        var empty = await service.GetTopicQuestionStatsAsync(subjectId, topicId);
        Assert.Equal(0, empty.QuestionCount);
        Assert.Equal(0, empty.AttemptCount);
        Assert.Equal("Deneme yok", empty.AccuracyLabel);

        var questionId = await repo.InsertAsync("questions", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId,
            ["topic_id"] = topicId,
            ["prompt"] = "2+2?",
            ["option_a"] = "3", ["option_b"] = "4",
            ["option_c"] = "5", ["option_d"] = "6",
            ["correct_option"] = "B"
        });
        await repo.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["chosen_option"] = "B", ["is_correct"] = 1
        });
        await repo.InsertAsync("question_attempts", new Dictionary<string, object?>
        {
            ["question_id"] = questionId, ["chosen_option"] = "A", ["is_correct"] = 0
        });
        await repo.InsertAsync("question_errors", new Dictionary<string, object?>
        {
            ["subject_id"] = subjectId, ["topic_id"] = topicId,
            ["image_path"] = "", ["question_text"] = "2+2?",
            ["mistake_reason"] = "İşlem hatası yaptım",
            ["next_review_at"] = "2099-01-01T00:00:00Z",
            ["review_interval_days"] = 1, ["is_mastered"] = 0
        });

        var stats = await service.GetTopicQuestionStatsAsync(subjectId, topicId);
        Assert.Equal(1, stats.QuestionCount);
        Assert.Equal(2, stats.AttemptCount);
        Assert.Equal(1, stats.CorrectCount);
        Assert.Equal(1, stats.OpenErrorCount);
        Assert.Equal("%50 doğruluk", stats.AccuracyLabel);
        Assert.Equal("1 soru · 2 deneme kaydı · 1 açık yanlış", stats.Summary);
    }

    private static async Task<object?> ScalarAsync(SqliteConnection connection, string sql)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        return await command.ExecuteScalarAsync();
    }
}
