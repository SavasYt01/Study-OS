using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Planning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 11 — deterministik uygulanabilirlik kontrolü: kural sonucu ile
/// öneri metni ayrı tutulur, uygulanamaz bloklar plana eklenmez.
/// </summary>
public class Phase11FeasibilityTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;
    private readonly StudyPlanService _plans;
    private readonly SmartPlanService _smart;
    private readonly DateOnly _day;

    public Phase11FeasibilityTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _plans = new StudyPlanService(_repository);
        _smart = new SmartPlanService(_repository, new EducationContentService(_repository), _plans);
        _day = DateOnly.FromDateTime(DateTime.Today);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task EvaluateFeasibility_NoData_UsesHonestDefaultLimit()
    {
        var blocks = new[] { new SuggestedBlock("study", "Matematik tekrarı", 30, "SRS") };
        var report = await _smart.EvaluateFeasibilityAsync(_day, blocks);

        Assert.False(report.HasAvailabilityData);
        Assert.Equal(180, report.LimitMinutes);
        Assert.Contains("Müsaitlik verisi yok", report.Summary, StringComparison.OrdinalIgnoreCase);
        Assert.False(report.HasBlocked);
        Assert.Single(report.Findings);
        Assert.Equal("ok", report.Findings[0].Status);
    }

    [Fact]
    public async Task EvaluateFeasibility_DuplicateTitle_IsBlocked()
    {
        var weekStart = PlannerService.StartOfWeek(_day);
        await _plans.AddBlockAsync(weekStart, _day.DayNumber - weekStart.DayNumber,
            "Matematik tekrarı", "Matematik", null, 30, "");

        var blocks = new[] { new SuggestedBlock("study", "Matematik tekrarı", 30, "SRS") };
        var report = await _smart.EvaluateFeasibilityAsync(_day, blocks);

        Assert.True(report.HasBlocked);
        Assert.Equal("blocked", report.Findings[0].Status);
        Assert.Contains("zaten planlı", report.Findings[0].Reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task EvaluateFeasibility_OverCapacity_IsBlocked()
    {
        // Günün mevcut planı 160 dk; 30 dk'lık yeni öneri kapasiteyi (180) aşıyor.
        var weekStart = PlannerService.StartOfWeek(_day);
        var dayOffset = _day.DayNumber - weekStart.DayNumber;
        await _plans.AddBlockAsync(weekStart, dayOffset, "Uzun ders 1", "Matematik", null, 80, "");
        await _plans.AddBlockAsync(weekStart, dayOffset, "Uzun ders 2", "Fizik", null, 80, "");

        var blocks = new[] { new SuggestedBlock("study", "Yeni çalışma", 30, "SRS") };
        var report = await _smart.EvaluateFeasibilityAsync(_day, blocks);

        Assert.Equal(180, report.LimitMinutes);
        Assert.Equal(160, report.ExistingMinutes);
        Assert.True(report.HasBlocked);
        Assert.Equal("blocked", report.Findings[0].Status);
        Assert.Contains("kapasite", report.Findings[0].Reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task EvaluateFeasibility_LongBlock_IsAdjustedNotBlocked()
    {
        var blocks = new[] { new SuggestedBlock("study", "Deneme çözümü", 90, "Deneme") };
        var report = await _smart.EvaluateFeasibilityAsync(_day, blocks);

        var finding = Assert.Single(report.Findings);
        Assert.Equal("adjusted", finding.Status);
        Assert.False(finding.IsBlocked);
        Assert.Contains("böl", finding.Reason, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task EvaluateFeasibility_WithAvailability_UsesRealCapacity()
    {
        // Günün ISO gün numarası (Pazar=7): o güne ait müsaitlik penceresi eklenir.
        var isoDay = _day.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)_day.DayOfWeek;
        await _repository.ExecuteAsync("INSERT INTO student_profile (display_name) VALUES ('Test');");
        // 08:00-10:00 ve 14:00-16:00 = 240 dk müsait.
        await _repository.ExecuteAsync(
            "INSERT INTO study_availability (profile_id, day_of_week, start_time, end_time) " +
            "SELECT id, $d, '08:00', '10:00' FROM student_profile LIMIT 1;",
            ("$d", isoDay));
        await _repository.ExecuteAsync(
            "INSERT INTO study_availability (profile_id, day_of_week, start_time, end_time) " +
            "SELECT id, $d, '14:00', '16:00' FROM student_profile LIMIT 1;",
            ("$d", isoDay));

        var blocks = new[] { new SuggestedBlock("study", "Uzun çalışma", 150, "Deneme") };
        var report = await _smart.EvaluateFeasibilityAsync(_day, blocks);

        Assert.True(report.HasAvailabilityData);
        Assert.Equal(240, report.LimitMinutes);
        Assert.True(report.AvailableMinutes > 0);
        // 150 dk tek blok 45 dk sınırını aştığı için adjusted; kapasite ise uygun.
        Assert.Equal("adjusted", report.Findings[0].Status);
    }

    [Fact]
    public async Task ApplySuggestionAsync_SkipsBlockedBlocks()
    {
        var weekStart = PlannerService.StartOfWeek(_day);
        var dayOffset = _day.DayNumber - weekStart.DayNumber;
        await _plans.AddBlockAsync(weekStart, dayOffset, "Matematik tekrarı", "Matematik", null, 30, "");

        var blocks = new[]
        {
            new SuggestedBlock("study", "Matematik tekrarı", 30, "zaten var"),
            new SuggestedBlock("study", "İngilizce kelime", 25, "SRS")
        };
        var added = await _smart.ApplySuggestionAsync(_day, blocks);

        Assert.Equal(1, added);
        var week = await _plans.LoadWeekAsync(weekStart);
        var dayBlocks = week.Where(b => b.DayOffset == dayOffset).ToList();
        Assert.Equal(2, dayBlocks.Count);
        Assert.Contains(dayBlocks, b => b.Title == "İngilizce kelime" && b.DurationMinutes == 25);
        // Engellenen blok ikinci kez eklenmemiş olmalı.
        Assert.Single(dayBlocks, b => b.Title == "Matematik tekrarı");
    }

    [Fact]
    public async Task BuildDailySuggestion_CarriesFeasibilityReport()
    {
        // Veri olduğunda öneri üretilir ve rapor öneriyle birlikte gelir.
        var today = DateTime.Today.ToString("yyyy-MM-dd");
        await _repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ('track-tyt', 'TYT Matematik');" +
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('tyt-mat-kesirler', 'track-tyt', 'Kesirler');" +
            "INSERT INTO topic_progress (topic_key, status, updated_at) VALUES ('tyt-mat-kesirler', 'needs_review', $t);" +
            "INSERT INTO learning_review_items (item_key, item_type, topic_key, prompt, due_at, is_mastered) VALUES ('k1', 'topic', 'tyt-mat-kesirler', 'Kesirler', $t, 0);",
            ("$t", today));

        var suggestion = await _smart.BuildDailySuggestionAsync(_day);
        Assert.True(suggestion.HasData);
        Assert.NotNull(suggestion.Feasibility);
        Assert.False(suggestion.Feasibility!.HasAvailabilityData);
        Assert.Contains("Müsaitlik verisi yok", suggestion.Feasibility.Summary, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(suggestion.Feasibility.Summary, suggestion.ReasonSummary, StringComparison.Ordinal);
    }
}
