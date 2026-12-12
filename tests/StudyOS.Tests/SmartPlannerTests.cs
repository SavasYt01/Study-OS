using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Planning;
using Xunit;

namespace StudyOS.Tests;

public class SmartPlannerTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;
    private readonly StudyPlanService _plans;
    private readonly EducationContentService _content;
    private readonly SmartPlanService _smart;

    public SmartPlannerTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _plans = new StudyPlanService(_repository);
        _content = new EducationContentService(_repository);
        _smart = new SmartPlanService(_repository, _content, _plans);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task Migration_V24_CreatesBlockKindColumnsAndSkillEvents()
    {
        var versionRows = await _repository.QueryAsync("SELECT MAX(version) AS v FROM schema_version;");
        Assert.True(Convert.ToInt32(versionRows[0].Number("v")) >= 24, "v24 şeması uygulanmış olmalı");

        var cols = await _repository.QueryAsync("PRAGMA table_info(weekly_plan_blocks);");
        var names = cols.Select(r => r.Text("name")).ToList();
        Assert.Contains("block_kind", names);
        Assert.Contains("status", names);
        Assert.Contains("linked_topic_key", names);

        cols = await _repository.QueryAsync("PRAGMA table_info(english_skill_events);");
        names = cols.Select(r => r.Text("name")).ToList();
        Assert.Contains("skill", names);
        Assert.Contains("event_type", names);
    }

    [Fact]
    public async Task AddBlockAsync_WithKind_StoresKind()
    {
        var weekStart = DateOnly.FromDateTime(DateTime.Today);
        var id = await _plans.AddBlockAsync(weekStart, 0, "Matematik tekrarı", "Matematik",
            "17:00", 30, "", blockKind: "Konu tekrarı");
        Assert.True(id > 0);
        var block = (await _plans.LoadWeekAsync(weekStart)).Single(b => b.Id == id);
        Assert.Equal("Konu tekrarı", block.BlockKind);
        Assert.Null(block.Status);
    }

    [Fact]
    public async Task PostponeBlockAsync_MarksPostponed()
    {
        var weekStart = DateOnly.FromDateTime(DateTime.Today);
        var id = await _plans.AddBlockAsync(weekStart, 0, "Kelime", "İngilizce", "18:00", 20, "");
        await _plans.PostponeBlockAsync(id, 1);
        var block = (await _plans.LoadWeekAsync(weekStart)).Single(b => b.Id == id);
        Assert.Equal("postponed", block.Status);
        Assert.Equal(1, block.DayOffset);
        Assert.False(block.IsDone);
    }

    [Fact]
    public async Task BuildDailySuggestion_NoData_ReportsEmptyState()
    {
        var suggestion = await _smart.BuildDailySuggestionAsync(DateOnly.FromDateTime(DateTime.Today));
        Assert.False(suggestion.HasData);
        Assert.Empty(suggestion.Blocks);
    }

    [Fact]
    public async Task BuildDailySuggestion_PendingReview_ProducesBlock()
    {
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        await _repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ('track-tyt', 'TYT Matematik');" +
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('tyt-mat-kesirler', 'track-tyt', 'Kesirler');" +
            "INSERT INTO topic_progress (topic_key, status, updated_at) VALUES ('tyt-mat-kesirler', 'needs_review', $t);" +
            "INSERT INTO learning_review_items (item_key, item_type, topic_key, prompt, due_at, is_mastered) VALUES ('k1', 'topic', 'tyt-mat-kesirler', 'Kesir tekrarı', datetime('now', 'localtime'), 0);",
            ("$t", today));

        var suggestion = await _smart.BuildDailySuggestionAsync(DateOnly.FromDateTime(DateTime.Today));
        Assert.True(suggestion.HasData);
        Assert.NotEmpty(suggestion.Blocks);
    }

    [Fact]
    public async Task ApplySuggestion_InsertsBlocksWithKind()
    {
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        await _repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ('track-tyt2', 'TYT Matematik');" +
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('tyt-mat-ondalik', 'track-tyt2', 'Ondalık sayılar');" +
            "INSERT INTO topic_progress (topic_key, status, updated_at) VALUES ('tyt-mat-ondalik', 'needs_review', $t);" +
            "INSERT INTO learning_review_items (item_key, item_type, topic_key, prompt, due_at, is_mastered) VALUES ('k2', 'topic', 'tyt-mat-ondalik', 'Ondalık tekrarı', datetime('now', 'localtime'), 0);",
            ("$t", today));

        var day = DateOnly.FromDateTime(DateTime.Today);
        var suggestion = await _smart.BuildDailySuggestionAsync(day);
        Assert.True(suggestion.HasData);
        Assert.NotEmpty(suggestion.Blocks);

        var added = await _smart.ApplySuggestionAsync(day, suggestion.Blocks);
        var blocks = await _plans.LoadWeekAsync(day);
        Assert.True(added == suggestion.Blocks.Count,
            $"added={added}, suggestionBlocks={suggestion.Blocks.Count}, dbRows={blocks.Count}, titles=[{string.Join("|", blocks.Select(b => b.Title))}]");
        Assert.All(blocks, b => Assert.False(string.IsNullOrWhiteSpace(b.BlockKind)));
    }

    [Fact]
    public async Task BuildWeeklyReview_NoData_ReportsEmptyState()
    {
        var review = await _smart.BuildWeeklyReviewAsync(DateOnly.FromDateTime(DateTime.Today));
        Assert.Equal(0, review.PlannedBlocks);
        Assert.Equal(0, review.DoneBlocks);
        Assert.Contains("plan bloğu yok", review.Suggestions.Single(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task BuildWeeklyReview_WithBlocks_ReportsPlannedMinutes()
    {
        var weekStart = DateOnly.FromDateTime(DateTime.Today);
        await _plans.AddBlockAsync(weekStart, 0, "Matematik", "Matematik", "17:00", 40, "");
        await _plans.AddBlockAsync(weekStart, 0, "Kelime", "İngilizce", "18:00", 30, "");
        var id = await _plans.AddBlockAsync(weekStart, 0, "Kod", "Yazılım", "19:00", 20, "");
        await _plans.PostponeBlockAsync(id, 1);

        var review = await _smart.BuildWeeklyReviewAsync(weekStart);
        Assert.Equal(3, review.PlannedBlocks);
        Assert.Equal(90, review.PlannedMinutes);
        Assert.Equal(1, review.PostponedCount);
        Assert.NotEmpty(review.Suggestions);
    }
}
