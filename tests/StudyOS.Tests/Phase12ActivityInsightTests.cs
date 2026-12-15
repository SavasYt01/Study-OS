using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Faz 12 — birleşik etkinlik içgörüsü: yalnızca gerçek kayıtlardan.</summary>
public class Phase12ActivityInsightTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;
    private readonly LearningProjectionService _projection;
    private readonly LearningActivityService _activities;

    public Phase12ActivityInsightTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _projection = new LearningProjectionService(_repository);
        _activities = new LearningActivityService(_repository);
    }

    public void Dispose() => _temp.Dispose();

    private static string Stamp(int daysAgo, int hour = 10) =>
        DateTime.UtcNow.AddDays(-daysAgo).ToString("yyyy-MM-dd") + $" {hour:00}:00:00";

    [Fact]
    public async Task Insights_NoData_ReportsHonestEmptyState()
    {
        var insight = await _projection.GetActivityInsightsAsync();
        Assert.Equal(0, insight.Total);
        Assert.Equal(0, insight.WithResult);
        Assert.Equal(0, insight.StreakDays);
        Assert.Contains("kayıtlı etkinlik yok", insight.Headline, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(insight.BySubject);
    }

    [Fact]
    public async Task Insights_ComputesRatioFromResultBearingRecordsOnly()
    {
        await _repository.ExecuteAsync(
            "INSERT INTO learning_activities (activity_key, source, activity_type, subject_key, is_correct, occurred_at) VALUES " +
            "('a1', 'content', 'quiz', 'Matematik', 1, $t1)," +
            "('a2', 'content', 'quiz', 'Matematik', 0, $t1)," +
            "('a3', 'content', 'note', 'Türkçe', NULL, $t1);",
            ("$t1", Stamp(0)));

        var insight = await _projection.GetActivityInsightsAsync();
        Assert.Equal(3, insight.Total);
        Assert.Equal(2, insight.WithResult);   // is_correct NULL kayıt orana girmez
        Assert.Equal(1, insight.Correct);
        Assert.Equal(50, insight.CorrectRatio, 1);
        Assert.Contains("%50", insight.Headline, StringComparison.Ordinal);

        var math = insight.BySubject.Single(s => s.Subject == "Matematik");
        Assert.Equal(2, math.Count);
    }

    [Fact]
    public async Task Insights_ComparesWithPreviousWindow()
    {
        await _repository.ExecuteAsync(
            "INSERT INTO learning_activities (activity_key, source, activity_type, occurred_at) VALUES " +
            "('p1', 'content', 'quiz', $old)," +
            "('p2', 'content', 'quiz', $old)," +
            "('n1', 'content', 'quiz', $new)," +
            "('n2', 'content', 'quiz', $new)," +
            "('n3', 'content', 'quiz', $new);",
            ("$old", Stamp(10)), ("$new", Stamp(1)));

        var insight = await _projection.GetActivityInsightsAsync();
        Assert.Equal(3, insight.Total);
        Assert.Equal(2, insight.PreviousTotal);
        Assert.Equal(1, insight.Delta);
        Assert.Contains("arttı", insight.Headline, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Insights_CountsConsecutiveDayStreak()
    {
        await _repository.ExecuteAsync(
            "INSERT INTO learning_activities (activity_key, source, activity_type, occurred_at) VALUES " +
            "('s1', 'content', 'quiz', $d0)," +
            "('s2', 'english', 'vocab', $d1)," +
            "('s3', 'content', 'quiz', $d2)," +
            "('s4', 'content', 'quiz', $gap);",
            ("$d0", Stamp(0, 9)), ("$d1", Stamp(1, 9)), ("$d2", Stamp(2, 9)), ("$gap", Stamp(5, 9)));

        var insight = await _projection.GetActivityInsightsAsync();
        Assert.Equal(3, insight.StreakDays); // bugün, dün, önceki gün — 5 gün öncesindeki kopuk kayıt sayılmaz
    }

    [Fact]
    public async Task Insights_RecordsAreSharedAcrossSources()
    {
        await _activities.RecordAsync(new LearningActivityRecord(
            "x1", "english", "vocab", SubjectKey: "İngilizce", IsCorrect: true));
        await _activities.RecordAsync(new LearningActivityRecord(
            "x2", "software", "code_run", SubjectKey: "Yazılım", IsCorrect: false));

        var insight = await _projection.GetActivityInsightsAsync();
        Assert.Equal(2, insight.Total);
        Assert.Equal(2, insight.BySubject.Count);
        Assert.Contains(insight.BySubject, s => s.Subject == "İngilizce");
        Assert.Contains(insight.BySubject, s => s.Subject == "Yazılım");
    }
}
