using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 5: seviye doğrulama akışı. "Tamamlamak öğrenmek değildir" kuralı:
/// Yetkin+ konu ayrı bir 'verify' kanıtıyla doğrulanır; altındaki konu reddedilir.
/// </summary>
public class MasteryVerificationTests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;
    private readonly LessonSessionService _sessions;

    public MasteryVerificationTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _sessions = new LessonSessionService(_repository);
    }

    public void Dispose() => _temp.Dispose();

    private async Task SeedContentTopicAsync(string key = "tyt-mat-01")
    {
        new EducationContentSeedService(_repository).SeedAsync().GetAwaiter().GetResult();
    }

    private async Task AddEvidenceAsync(string topicKey, string eventType, string source = "quiz", int count = 1)
    {
        for (var i = 0; i < count; i++)
        {
            await _sessions.AddEvidenceAsync(topicKey, eventType, source);
        }
    }

    [Fact]
    public async Task Verify_BelowProficient_IsRejectedWithReason()
    {
        await SeedContentTopicAsync();

        // 2 doğru → Familiar (eşik 3'ün altı)
        await AddEvidenceAsync("tyt-mat-01", "correct", count: 2);

        var result = await _sessions.VerifyMasteryAsync("tyt-mat-01");

        Assert.False(result.Verified);
        Assert.Contains("Yetkin", result.Message);

        // Reddedilen doğrulama kanıt kaydetmemeli
        var rows = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM mastery_evidence WHERE topic_key = $t AND event_type = 'verify';",
            ("$t", "tyt-mat-01"));
        Assert.Equal(0, Convert.ToInt32(rows[0].Number("n")));
    }

    [Fact]
    public async Task Verify_AtProficient_AddsVerifyEvidence_AndImprovesState()
    {
        await SeedContentTopicAsync();

        // 6 doğru → Proficient (5-6 aralığı); doğrulama +1 → 7 → Mastered
        await AddEvidenceAsync("tyt-mat-01", "correct", count: 6);
        var before = await _sessions.ComputeMasteryAsync("tyt-mat-01");
        Assert.Equal(MasteryState.Proficient, before.State);

        var result = await _sessions.VerifyMasteryAsync("tyt-mat-01");

        Assert.True(result.Verified);
        Assert.Equal(MasteryState.Mastered, result.Mastery.State);

        var verifyRows = await _repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM mastery_evidence WHERE topic_key = $t AND event_type = 'verify' AND source = 'verification';",
            ("$t", "tyt-mat-01"));
        Assert.Equal(1, Convert.ToInt32(verifyRows[0].Number("n")));
    }

    [Fact]
    public async Task Verify_Passes_MarksTopicLearned_AndRecordsReviewHistory()
    {
        await SeedContentTopicAsync();
        await AddEvidenceAsync("tyt-mat-01", "correct", count: 6);

        // Gerçek akışta konu çalışılınca oluşan ilerleme kaydı
        await _repository.ExecuteAsync(
            "INSERT INTO topic_progress (topic_key) VALUES ($t);", ("$t", "tyt-mat-01"));

        var result = await _sessions.VerifyMasteryAsync("tyt-mat-01");
        Assert.True(result.Verified);

        var progress = await _repository.QueryAsync(
            "SELECT status FROM topic_progress WHERE topic_key = $t;", ("$t", "tyt-mat-01"));
        Assert.Equal("learned", progress[0].Text("status"));

        var history = await _repository.QueryAsync(
            "SELECT action FROM review_history WHERE topic_key = $t AND action = 'verified';",
            ("$t", "tyt-mat-01"));
        Assert.Single(history);
    }

    [Fact]
    public async Task ComputeMastery_VerifyEvidence_CountsPositive()
    {
        await SeedContentTopicAsync();

        // 4 doğru → Developing; +1 verify → 5 → Proficient
        await AddEvidenceAsync("tyt-mat-01", "correct", count: 4);
        await _sessions.AddEvidenceAsync("tyt-mat-01", "verify", "verification");

        var result = await _sessions.ComputeMasteryAsync("tyt-mat-01");
        Assert.Equal(MasteryState.Proficient, result.State);
    }

    [Fact]
    public async Task OfflineTutor_VerificationQuestion_ReportsReadyCount()
    {
        await SeedContentTopicAsync();
        await AddEvidenceAsync("tyt-mat-01", "correct", count: 6); // doğrulanmamış Yetkin konu

        var context = await new StudentContextService(_repository).BuildAsync();
        Assert.Equal(1, context.VerificationReady);

        var tutor = new OfflineTutorService();
        var answer = await tutor.AnswerAsync("Bu konuyu öğrendim mi?", context);
        Assert.Contains("Doğrula", answer);
    }
}
