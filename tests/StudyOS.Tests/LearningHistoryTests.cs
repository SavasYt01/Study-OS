using System;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 2 — öğrenme geçmişi: gün bazlı geçmiş, aylık trend ve konu gelişim
/// raporu. Tümü gerçek kayıtlardan; veri yoksa boş/null döner, uydurma yok.
/// </summary>
public class LearningHistoryTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;
    private readonly LearningHistoryService _history;

    public LearningHistoryTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _history = new LearningHistoryService(_repository);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task EmptyDatabase_ReturnsNoRowsAndNoReport()
    {
        var days = await _history.GetRecentDaysAsync(30);
        var months = await _history.GetMonthlyTrendAsync(3);
        var report = await _history.GetTopicReportAsync("tyt-mat-01");

        Assert.Empty(days);
        Assert.Empty(months);
        Assert.Null(report);
    }

    [Fact]
    public async Task CompletedSession_AppearsInDailyHistory()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        var lessons = new LessonSessionService(_repository);
        var sessionId = await lessons.StartSessionAsync("tyt-mat-01");
        await lessons.CompleteSessionAsync(sessionId);
        // Gerçek bir tamamlanmış odak oturumu: 25 dakika
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var end = DateTime.Now.AddMinutes(-5).ToString("yyyy-MM-dd HH:mm:ss");
        await _repository.InsertAsync("study_sessions", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["subject_id"] = DBNull.Value,
            ["started_at"] = now,
            ["ended_at"] = end,
            ["duration_seconds"] = 1500
        });

        var days = await _history.GetRecentDaysAsync(30);

        var today = Assert.Single(days, d => d.Date == DateTime.Today.ToString("yyyy-MM-dd"));
        Assert.Equal(25, today.Minutes);
        Assert.Equal(1, today.Sessions);
    }

    [Fact]
    public async Task TopicReport_WithSessionAndErrors_ShowsMistakeReasonAndSuggestion()
    {
        // Seed: içerik + quiz haritalı hata kaydı
        await new EducationContentSeedService(_repository).SeedAsync();
        var lessons = new LessonSessionService(_repository);
        var sessionId = await lessons.StartSessionAsync("tyt-mat-01");
        await lessons.CompleteSessionAsync(sessionId);

        // Soru + deneme + quiz haritası + tekrar kuyruğuna hata kaydı
        var questionId = await _repository.InsertAsync("questions", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["subject_id"] = DBNull.Value,
            ["prompt"] = "2+2 kaçtır?",
            ["option_a"] = "3", ["option_b"] = "4", ["option_c"] = "5", ["option_d"] = "6",
            ["correct_option"] = "B"
        });
        await _repository.InsertAsync("question_attempts", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["question_id"] = questionId,
            ["chosen_option"] = "A",
            ["is_correct"] = 0
        });
        await _repository.InsertAsync("lesson_quiz_map", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["topic_key"] = "tyt-mat-01",
            ["question_id"] = questionId
        });
        await _repository.InsertAsync("learning_review_items", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["item_key"] = "quiz_question:1001",
            ["item_type"] = "quiz_question",
            ["topic_key"] = "tyt-mat-01",
            ["question_id"] = questionId,
            ["prompt"] = "2+2 kaçtır?",
            ["error_reason"] = "İşlem hatası"
        });

        var report = await _history.GetTopicReportAsync("tyt-mat-01");

        Assert.NotNull(report);
        Assert.Equal("tyt-mat-01", report.TopicKey);
        Assert.Equal(1, report.SessionsCompleted);
        Assert.Equal(1, report.Questions);
        Assert.Equal(0, report.Correct);
        Assert.Equal("İşlem hatası", report.TopMistakeReason);
        Assert.False(string.IsNullOrWhiteSpace(report.NextSuggestion));
    }

    [Fact]
    public async Task TopicReport_NeverStudied_ReturnsNull()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        Assert.Null(await _history.GetTopicReportAsync("tyt-mat-02"));
    }

    [Fact]
    public async Task MonthlyTrend_ContainsCurrentMonth_WhenSessionsExist()
    {
        await new EducationContentSeedService(_repository).SeedAsync();
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        await _repository.InsertAsync("study_sessions", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["subject_id"] = DBNull.Value,
            ["started_at"] = now,
            ["ended_at"] = now,
            ["duration_seconds"] = 600
        });

        var months = await _history.GetMonthlyTrendAsync(3);

        var last = Assert.Single(months);
        Assert.Equal(10, last.Minutes);
        Assert.Matches(@"^\d{4}-\d{2}$", last.Month);
    }
}
