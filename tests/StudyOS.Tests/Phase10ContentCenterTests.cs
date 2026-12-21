using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 10 — İçerik Merkezi: materyal onay akışı (taslak → onay/red),
/// şema v30 ve dürüst sınır bildirimleri.
/// </summary>
public class Phase10ContentCenterTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;
    private readonly MaterialReviewService _review;
    private readonly EducationContentService _content;

    public Phase10ContentCenterTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _review = new MaterialReviewService(_repository);
        _content = new EducationContentService(_repository);
    }

    public void Dispose() => _temp.Dispose();

    private async Task SeedTopicAsync(string trackKey, string topicKey)
    {
        await _repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ($t, 'Test Dersi');",
            ("$t", trackKey));
        await _repository.ExecuteAsync(
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ($k, $t, 'Test Konusu');",
            ("$k", topicKey), ("$t", trackKey));
    }

    [Fact]
    public async Task Migration_V30_CreatesMaterialDrafts()
    {
        var versionRows = await _repository.QueryAsync("SELECT MAX(version) AS v FROM schema_version;");
        Assert.True(Convert.ToInt32(versionRows[0].Number("v")) >= 30, "v30 şeması uygulanmış olmalı");

        var tables = await _repository.QueryAsync(
            "SELECT name FROM sqlite_master WHERE type='table' AND name='material_drafts';");
        Assert.Single(tables);

        var cols = await _repository.QueryAsync("PRAGMA table_info(material_drafts);");
        var names = cols.Select(r => r.Text("name")).ToList();
        Assert.Contains("status", names);
        Assert.Contains("topic_key", names);
        Assert.Contains("reviewed_at", names);
    }

    [Fact]
    public async Task SaveDraftAsync_CreatesPendingDraft_AndRecordsActivity()
    {
        var id = await _review.SaveDraftAsync("text", "Kesirler özeti", "TXT: kesirler.txt", "## Özet\nİçerik");
        Assert.True(id > 0);

        var draft = await _review.GetAsync(id);
        Assert.NotNull(draft);
        Assert.Equal("pending", draft!.Status);
        Assert.True(draft.IsPending);
        Assert.Equal("Onay bekliyor", draft.StatusLabel);

        var pending = await _review.ListDraftsAsync();
        Assert.Contains(pending, d => d.Id == id);

        var activities = await _repository.QueryAsync(
            "SELECT activity_type FROM learning_activities WHERE activity_key = $k;",
            ("$k", "material-draft:" + id));
        Assert.Single(activities);
        Assert.Equal("material_draft_saved", activities[0].Text("activity_type"));
    }

    [Fact]
    public async Task SaveDraftAsync_RejectsEmptyInput()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => _review.SaveDraftAsync("video", "Başlık", "", "gövde"));
        await Assert.ThrowsAsync<ArgumentException>(() => _review.SaveDraftAsync("text", "  ", "", "gövde"));
        await Assert.ThrowsAsync<ArgumentException>(() => _review.SaveDraftAsync("text", "Başlık", "", "   "));
    }

    [Fact]
    public async Task ApproveAsync_WithTopic_WritesContentCenterNote()
    {
        await SeedTopicAsync("track-test", "test-konu");
        var id = await _review.SaveDraftAsync("text", "Konu özeti", "TXT: kaynak", "Onaylanacak içerik");

        var result = await _review.ApproveAsync(id, "test-konu");
        Assert.Contains("onaylandı", result.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("approved", result.Draft.Status);
        Assert.Equal("test-konu", result.Draft.TopicKey);

        var note = await _repository.QueryAsync(
            "SELECT content FROM content_topic_notes WHERE topic_key = $k;", ("$k", "test-konu"));
        Assert.Single(note);
        Assert.Contains("Onaylanacak içerik", note[0].Text("content"));

        var activities = await _repository.QueryAsync(
            "SELECT activity_type FROM learning_activities WHERE activity_key = $k;",
            ("$k", "material-approved:" + id));
        Assert.Single(activities);
        Assert.Equal("material_approved", activities[0].Text("activity_type"));
    }

    [Fact]
    public async Task ApproveAsync_UnknownTopic_ThrowsAndKeepsPending()
    {
        var id = await _review.SaveDraftAsync("text", "Başlık", "kaynak", "içerik");
        await Assert.ThrowsAsync<InvalidOperationException>(() => _review.ApproveAsync(id, "olmayan-konu"));

        var draft = await _review.GetAsync(id);
        Assert.Equal("pending", draft!.Status);
    }

    [Fact]
    public async Task ApproveAsync_WithoutTopic_ApprovesWithoutCurriculumBinding()
    {
        var id = await _review.SaveDraftAsync("text", "Başlık", "kaynak", "içerik");
        var result = await _review.ApproveAsync(id);
        Assert.Equal("approved", result.Draft.Status);
        Assert.Null(result.Draft.TopicKey);
        Assert.Contains("bağlanmadı", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RejectAsync_KeepsAuditTrail_AndBlocksSecondDecision()
    {
        var id = await _review.SaveDraftAsync("pdf", "PDF notu", "PDF: ders.pdf", "içerik");
        var rejected = await _review.RejectAsync(id);
        Assert.Equal("rejected", rejected.Draft.Status);
        Assert.Equal("Reddedildi", rejected.Draft.StatusLabel);

        var second = await _review.RejectAsync(id);
        Assert.Contains("zaten", second.Message, StringComparison.OrdinalIgnoreCase);

        var approved = await _review.ApproveAsync(id);
        Assert.Contains("zaten", approved.Message, StringComparison.OrdinalIgnoreCase);

        // Reddedilen içerik hiçbir zaman konu notuna yazılmaz.
        var notes = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM content_topic_notes WHERE content LIKE '%içerik%';");
        Assert.Equal(0, Convert.ToInt32(notes[0].Number("n")));
    }

    [Fact]
    public async Task ApproveAsync_RollsBackStatusNoteAndActivity_WhenActivityFails()
    {
        await SeedTopicAsync("track-rollback", "rollback-konu");
        var id = await _review.SaveDraftAsync("text", "Rollback özeti", "TXT: kaynak", "Onay içeriği");
        await _repository.ExecuteAsync(
            """
            CREATE TRIGGER fail_material_approval BEFORE INSERT ON learning_activities
            WHEN NEW.activity_key LIKE 'material-approved:%'
            BEGIN SELECT RAISE(ABORT, 'simulated activity failure'); END;
            """);

        await Assert.ThrowsAnyAsync<Exception>(() => _review.ApproveAsync(id, "rollback-konu"));

        Assert.Equal("pending", (await _review.GetAsync(id))!.Status);
        Assert.Empty(await _repository.QueryAsync(
            "SELECT content FROM content_topic_notes WHERE topic_key = $key;",
            ("$key", "rollback-konu")));
        Assert.Empty(await _repository.QueryAsync(
            "SELECT activity_key FROM learning_activities WHERE activity_key = $key;",
            ("$key", "material-approved:" + id)));
    }

    [Fact]
    public void LimitsNotice_DisclosesOcrAndSubtitleLimits()
    {
        Assert.Contains("OCR", MaterialReviewService.LimitsNotice, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("altyazı", MaterialReviewService.LimitsNotice, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("kural tabanlı", MaterialReviewService.LimitsNotice, StringComparison.OrdinalIgnoreCase);
    }
}
