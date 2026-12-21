using System.Globalization;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Haftalık planlama, öncelik, süre karşılaştırması ve onaylı yeniden planlama.</summary>
public class PlannerTests
{
    // Sabit Pazartesi 08:00: üretim kodu TimeProvider.System kullanır; testler
    // bu saati enjekte ederek 09:00 gibi slotların geçmişe kaymasını engeller.
    private static readonly DateTime FixedNow = new(2026, 11, 30, 8, 0, 0, DateTimeKind.Utc);
    private static readonly DateOnly FixedMonday = DateOnly.FromDateTime(FixedNow);
    private static readonly string Today = FixedMonday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static PlannerService CreateService(EntityRepository repository, IStudentProfileRepository profiles) =>
        new(repository, profiles, new FixedTimeProvider(FixedNow));

    // Öneriler artık varsayılan olarak seçili değil; onay testleri kullanıcı
    // seçimini açıkça yapar.
    private static IReadOnlyList<ReplanSuggestion> ApproveAll(IReadOnlyList<ReplanSuggestion> suggestions)
    {
        foreach (var suggestion in suggestions) suggestion.IsSelected = true;
        return suggestions;
    }

    [Fact]
    public async Task VersionEightDatabase_UpgradesToNine_WithoutChangingOldTasks()
    {
        using var temp = new TempDatabase();
        var monday = FixedMonday;
        CreateVersionEightDatabase(temp.DatabasePath, monday);
        var repository = new EntityRepository(temp.Context);

        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        Assert.Equal(DatabaseSchema.CurrentVersion, await DatabaseMigrationService.ReadVersionAsync(temp.Context));
        var rows = await repository.QueryAsync("""
            SELECT t.title, COALESCE(d.planned_time, '') AS planned_time,
                   COALESCE(d.priority, 'normal') AS priority
            FROM study_tasks t LEFT JOIN study_task_plan_details d ON d.task_id = t.id;
            """);
        var row = Assert.Single(rows);
        Assert.Equal("Eski görev", row.Text("title"));
        Assert.Equal(string.Empty, row.Text("planned_time"));
        Assert.Equal("normal", row.Text("priority"));
    }

    [Fact]
    public async Task PlannerCrud_UsesDefaultPriority_AndRejectsInvalidPriorityOrTime()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var module = new ModuleViewModel(ModuleCatalog.All["planner"], repository);
        Set(module, "title", "Varsayılan öncelik");
        Set(module, "planned_start", Today);
        Set(module, "planned_minutes", "25");

        await module.AddCommand.ExecuteAsync(null);

        var details = await repository.QueryAsync("""
            SELECT t.title, d.priority, COALESCE(d.planned_time, '') AS planned_time
            FROM study_tasks t JOIN study_task_plan_details d ON d.task_id = t.id;
            """);
        var added = Assert.Single(details);
        Assert.Equal("normal", added.Text("priority"));
        Assert.Equal(string.Empty, added.Text("planned_time"));

        Set(module, "title", "Geçersiz öncelik");
        Set(module, "priority", "urgent");
        await module.AddCommand.ExecuteAsync(null);
        Assert.Contains("geçerli bir seçenek", module.ErrorMessage, StringComparison.Ordinal);

        Set(module, "priority", "high");
        Set(module, "planned_time", "25:99");
        await module.AddCommand.ExecuteAsync(null);
        Assert.Contains("HH:mm", module.ErrorMessage, StringComparison.Ordinal);
        Assert.Equal(1, await CountAsync(repository, "SELECT COUNT(*) AS n FROM study_tasks;"));
    }

    [Fact]
    public async Task PostponedTask_CanBeChangedThroughExistingPlannerEditFlow()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var module = new ModuleViewModel(ModuleCatalog.All["planner"], repository);
        Set(module, "title", "Ertelenmiş görev");
        Set(module, "planned_start", Today);
        Set(module, "status", "postponed");
        await module.AddCommand.ExecuteAsync(null);
        await module.LoadAsync();
        module.SelectedItem = Assert.Single(module.Items);

        Set(module, "status", "done");
        await module.AddCommand.ExecuteAsync(null);

        Assert.Equal("done", await ScalarAsync(repository, "SELECT status FROM study_tasks;"));
    }

    [Fact]
    public async Task WeeklyView_GroupsByLocalDay_AndKeepsMissingTimeExplicit()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await InsertTaskAsync(repository, "Saatli", monday, "09:30", "planned", "high");
        await InsertTaskAsync(repository, "Saatsiz", monday, null, "planned", "normal");
        var service = CreateService(repository, profiles);

        var week = await service.LoadWeekAsync(monday);

        Assert.Equal(7, week.Days.Count);
        var firstDay = week.Days[0];
        Assert.Equal(monday, firstDay.Date);
        Assert.Equal(2, firstDay.Tasks.Count);
        Assert.Equal("09:30", firstDay.Tasks[0].TimeLabel);
        Assert.Equal("Saat belirtilmedi", firstDay.Tasks[1].TimeLabel);
        Assert.Equal("Yüksek", firstDay.Tasks[0].PriorityLabel);
    }

    [Fact]
    public async Task DurationComparison_UsesOnlyCompletedLinkedSessions()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var taskId = await InsertTaskAsync(repository, "Süre karşılaştırma",
            FixedMonday, "09:00", "planned", "normal", 60);
        var now = FixedNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var completedId = await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = now, ["ended_at"] = now, ["duration_seconds"] = 900, ["notes"] = DBNull.Value
        });
        var activeId = await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = now, ["ended_at"] = DBNull.Value, ["duration_seconds"] = 0, ["notes"] = DBNull.Value
        });
        await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = now, ["ended_at"] = now, ["duration_seconds"] = 600, ["notes"] = DBNull.Value
        });
        await repository.ExecuteAsync(
            "INSERT INTO study_session_task_links (session_id, task_id) VALUES ($a, $t), ($b, $t);",
            ("$a", completedId), ("$b", activeId), ("$t", taskId));
        var service = CreateService(repository, profiles);

        var comparison = await service.GetDurationComparisonAsync(taskId);

        Assert.Equal(60, comparison.PlannedMinutes);
        Assert.Equal(15, comparison.ActualMinutes);
        Assert.Equal(2, comparison.SessionCount);
        Assert.Equal(1, comparison.ActiveSessionCount);
        Assert.Equal(10, await service.GetUnlinkedSessionMinutesAsync());
    }

    [Fact]
    public async Task ReplanPreview_IsReadOnly_RespectsSchoolAndAvailability()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var firstId = await InsertTaskAsync(repository, "Ertelenen", monday, "09:00", "postponed", "high");
        var secondId = await InsertTaskAsync(repository, "Okul çakışması", monday, "10:00", "planned", "normal");
        var before = await SnapshotAsync(repository);
        var service = CreateService(repository, profiles);

        var preview = await service.BuildReplanPreviewAsync(monday);

        Assert.True(preview.HasSuggestions);
        Assert.Equal(2, preview.Suggestions.Count);
        Assert.All(preview.Suggestions, suggestion => Assert.False(suggestion.IsSelected));
        Assert.Contains("işaretleyip onayla", preview.Message, StringComparison.Ordinal);
        Assert.Contains(preview.Suggestions, s => s.TaskId == firstId && s.NewTime == "09:00");
        var conflict = Assert.Single(preview.Suggestions, s => s.TaskId == secondId);
        // 09:00–10:00 uygun, 10:00–11:00 okul bloğu; yüksek öncelikli görev
        // 09:00–09:30'u aldığı için ilk boş blok 09:30–10:00 olur.
        Assert.Equal("09:30", conflict.NewTime);
        Assert.Contains("okul", conflict.Reason, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(before, await SnapshotAsync(repository));
    }

    [Fact]
    public async Task ApplyReplan_UpdatesOnlySelectedRows_AndRejectionWritesNothing()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var firstId = await InsertTaskAsync(repository, "Ertelenen", monday, "09:00", "postponed", "high");
        var secondId = await InsertTaskAsync(repository, "Okul çakışması", monday, "10:00", "planned", "normal");
        var service = CreateService(repository, profiles);
        var preview = await service.BuildReplanPreviewAsync(monday);

        var rejected = await service.ApplySuggestionsAsync([]);
        Assert.Equal(0, rejected);
        Assert.Equal("10:00", await TimeAsync(repository, secondId));

        foreach (var suggestion in preview.Suggestions)
        {
            suggestion.IsSelected = suggestion.TaskId == secondId;
        }
        var changed = await service.ApplySuggestionsAsync(preview.Suggestions);

        Assert.Equal(1, changed);
        Assert.Equal("09:00", await TimeAsync(repository, firstId));
        Assert.Equal("09:30", await TimeAsync(repository, secondId));
        // Seçilmeyen ertelenmiş görev olduğu gibi kalır; seçilen planned kalır.
        Assert.Equal("postponed", await StatusAsync(repository, firstId));
        Assert.Equal("planned", await StatusAsync(repository, secondId));
    }

    [Fact]
    public async Task ApplyReplan_RejectsSuggestionWhenTaskChangedAfterPreview()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var taskId = await InsertTaskAsync(repository, "Önizleme sonrası değişen", monday,
            "09:00", "postponed", "high");
        var service = CreateService(repository, profiles);
        var preview = await service.BuildReplanPreviewAsync(monday);
        var approved = Assert.Single(preview.Suggestions);
        approved.IsSelected = true;

        await repository.ExecuteAsync(
            "UPDATE study_tasks SET planned_start = $date WHERE id = $id;",
            ("$date", monday.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            ("$id", taskId));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ApplySuggestionsAsync([approved]));

        Assert.Contains("önizlemeden sonra değişti", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(monday.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            await ScalarAsync(repository, "SELECT planned_start FROM study_tasks WHERE id = " + taskId + ";"));
        Assert.Equal("postponed", await StatusAsync(repository, taskId));
    }

    [Fact]
    public async Task ApplyReplan_RejectsWhenAnotherTaskWasAddedAfterPreview()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var taskId = await InsertTaskAsync(repository, "Önerilecek görev", monday, "09:00", "postponed", "high");
        var service = CreateService(repository, profiles);
        var preview = await service.BuildReplanPreviewAsync(monday);
        await InsertTaskAsync(repository, "Sonradan eklenen görev", monday, "09:00", "planned", "normal");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.ApplySuggestionsAsync(ApproveAll(preview.Suggestions)));

        Assert.Contains("haftanın görevleri önizlemeden sonra değişti", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("postponed", await StatusAsync(repository, taskId));
        Assert.Equal("09:00", await TimeAsync(repository, taskId));
    }

    [Fact]
    public async Task ApplyReplan_RollsBackEveryApprovedChangeOnWriteFailure()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var firstId = await InsertTaskAsync(repository, "Ertelenen", monday, "09:00", "postponed", "high");
        var secondId = await InsertTaskAsync(repository, "Okul çakışması", monday, "10:00", "planned", "normal");
        var service = CreateService(repository, profiles);
        var preview = await service.BuildReplanPreviewAsync(monday);
        await repository.ExecuteAsync(
            $"CREATE TRIGGER fail_second_update BEFORE UPDATE ON study_tasks WHEN OLD.id = {secondId} " +
            "BEGIN SELECT RAISE(ABORT, 'test failure'); END;");

        await Assert.ThrowsAnyAsync<Exception>(() => service.ApplySuggestionsAsync(ApproveAll(preview.Suggestions)));

        Assert.Equal("09:00", await TimeAsync(repository, firstId));
        Assert.Equal("10:00", await TimeAsync(repository, secondId));
        // Status da aynı transaction içinde geri alınmalı.
        Assert.Equal("postponed", await StatusAsync(repository, firstId));
        Assert.Equal("planned", await StatusAsync(repository, secondId));
    }

    [Fact]
    public async Task ReplanPreview_MovesToAnotherDay_WhenSameDayHasNoFreeSlot()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedBlockedMondayAndFreeTuesdayAsync(profiles, monday);
        var taskId = await InsertTaskAsync(repository, "Ertelenen", monday, "09:00", "postponed", "high");
        var before = await SnapshotAsync(repository);
        var service = CreateService(repository, profiles);

        var preview = await service.BuildReplanPreviewAsync(monday);

        var suggestion = Assert.Single(preview.Suggestions);
        Assert.True(suggestion.CanApply);
        Assert.True(suggestion.WasPostponed);
        Assert.Equal(monday, suggestion.OldDate);
        Assert.Equal(monday.AddDays(1), suggestion.NewDate);
        Assert.Equal("09:00", suggestion.NewTime);
        Assert.Contains("gününe önerildi", suggestion.Reason, StringComparison.Ordinal);
        Assert.Equal(before, await SnapshotAsync(repository));
    }

    [Fact]
    public async Task ReplanPreview_PastWeek_ExplainsWhyNoSlotWasSuggested()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var pastMonday = FixedMonday.AddDays(-7);
        await SeedSlotsAsync(profiles, pastMonday);
        await InsertTaskAsync(repository, "Geçmiş hafta görevi", pastMonday, "09:00", "postponed", "high");
        var before = await SnapshotAsync(repository);
        var service = CreateService(repository, profiles);

        var preview = await service.BuildReplanPreviewAsync(pastMonday);

        var suggestion = Assert.Single(preview.Suggestions);
        Assert.False(suggestion.CanApply);
        Assert.Null(suggestion.NewDate);
        Assert.Contains("Geçmiş gün", suggestion.Reason, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("bu haftanın tamamı geçmişte", preview.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(before, await SnapshotAsync(repository));
    }

    [Fact]
    public async Task ApplyReplan_PostponedSuggestion_BecomesPlanned_AndRollsBackOnFailure()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var taskId = await InsertTaskAsync(repository, "Ertelenen", monday, "09:00", "postponed", "high");
        var service = CreateService(repository, profiles);
        var preview = await service.BuildReplanPreviewAsync(monday);
        Assert.True(Assert.Single(preview.Suggestions).WasPostponed);

        await repository.ExecuteAsync(
            $"CREATE TRIGGER fail_update BEFORE UPDATE ON study_tasks WHEN OLD.id = {taskId} " +
            "BEGIN SELECT RAISE(ABORT, 'test failure'); END;");
        await Assert.ThrowsAnyAsync<Exception>(() => service.ApplySuggestionsAsync(ApproveAll(preview.Suggestions)));

        Assert.Equal("postponed", await StatusAsync(repository, taskId));
        Assert.Equal("09:00", await TimeAsync(repository, taskId));

        await repository.ExecuteAsync("DROP TRIGGER fail_update;");
        var changed = await service.ApplySuggestionsAsync(ApproveAll(preview.Suggestions));

        Assert.Equal(1, changed);
        Assert.Equal("planned", await StatusAsync(repository, taskId));
        Assert.Equal("09:00", await TimeAsync(repository, taskId));
    }

    [Fact]
    public async Task PlannerViewModel_PreviewRequiresExplicitSelection_ThenAppliesToDatabase()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var taskId = await InsertTaskAsync(repository, "VM onaylı görev", monday, "09:00", "postponed", "high");
        var module = new ModuleViewModel(ModuleCatalog.All["planner"], repository);
        var viewModel = new PlannerViewModel(module, CreateService(repository, profiles)) { WeekStart = monday };

        await viewModel.LoadAsync();
        await viewModel.PreviewReplanCommand.ExecuteAsync(null);

        Assert.True(viewModel.ShowPreview);
        Assert.False(viewModel.CanApplyReplan);
        var suggestion = Assert.Single(viewModel.Suggestions);
        Assert.False(suggestion.IsSelected);
        suggestion.IsSelected = true;
        Assert.True(viewModel.CanApplyReplan);

        await viewModel.ApplyReplanCommand.ExecuteAsync(null);

        Assert.False(viewModel.ShowPreview);
        Assert.Null(viewModel.ErrorMessage);
        Assert.Contains("1 görev", viewModel.ReplanMessage, StringComparison.Ordinal);
        Assert.Equal("09:00", await TimeAsync(repository, taskId));
        Assert.Equal("planned", await StatusAsync(repository, taskId));
    }

    [Fact]
    public async Task PlannerViewModel_RejectionAndApplyFailure_LeaveDatabaseUntouched()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var profiles = new StudentProfileRepository(temp.Context);
        var monday = FixedMonday;
        await SeedSlotsAsync(profiles, monday);
        var taskId = await InsertTaskAsync(repository, "VM ret görev", monday, "09:00", "postponed", "high");
        var module = new ModuleViewModel(ModuleCatalog.All["planner"], repository);
        var viewModel = new PlannerViewModel(module, CreateService(repository, profiles)) { WeekStart = monday };
        await viewModel.LoadAsync();
        await viewModel.PreviewReplanCommand.ExecuteAsync(null);

        viewModel.RejectReplanCommand.Execute(null);

        Assert.False(viewModel.ShowPreview);
        Assert.Empty(viewModel.Suggestions);
        Assert.Contains("reddedildi", viewModel.ReplanMessage, StringComparison.Ordinal);
        Assert.Equal("postponed", await StatusAsync(repository, taskId));

        await viewModel.PreviewReplanCommand.ExecuteAsync(null);
        Assert.Single(viewModel.Suggestions).IsSelected = true;
        await repository.ExecuteAsync(
            $"CREATE TRIGGER fail_vm_apply BEFORE UPDATE ON study_tasks WHEN OLD.id = {taskId} " +
            "BEGIN SELECT RAISE(ABORT, 'test failure'); END;");
        await viewModel.ApplyReplanCommand.ExecuteAsync(null);

        Assert.NotNull(viewModel.ErrorMessage);
        Assert.Contains("transaction geri alındı", viewModel.ErrorMessage, StringComparison.Ordinal);
        Assert.Equal("postponed", await StatusAsync(repository, taskId));
        Assert.Equal("09:00", await TimeAsync(repository, taskId));
    }

    [Fact]
    public async Task Analytics_ShowsWeeklyMetrics_AndPerMetricThresholds()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var analytics = new AnalyticsViewModel(repository);

        await analytics.LoadAsync();

        foreach (var label in new[]
                 {
                     "Haftalık planlanan görev", "Haftalık tamamlanan görev", "Haftalık gerçek süre",
                     "Bağlı görev süre farkı", "Bağlantısız oturum süresi"
                 })
        {
            Assert.Contains(analytics.Metrics, metric => metric.Label == label);
        }
        Assert.Contains(analytics.Notes, note => note.Contains("Yeterli veri yok", StringComparison.Ordinal));
        Assert.Contains(analytics.Notes, note => note.Contains("haftalık oturum süresi", StringComparison.Ordinal));
        Assert.Contains(analytics.Metrics, metric => metric.Label == "Görev tamamlama");
    }

    [Fact]
    public async Task Analytics_WeeklyMetrics_CountOnlyCurrentWeekAndLinkedSessions()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Now));
        var inWeekId = await InsertTaskAsync(repository, "Bu hafta", weekStart, "09:00", "done", "normal", 25);
        await InsertTaskAsync(repository, "Bu hafta tamamlanmadı", weekStart.AddDays(1), "09:00", "planned", "normal");
        await InsertTaskAsync(repository, "Geçen hafta", weekStart.AddDays(-7), "09:00", "done", "normal");
        var stamp = weekStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " 09:00:00";
        var oldStamp = weekStart.AddDays(-7).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " 09:00:00";
        var linkedSession = await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = stamp, ["ended_at"] = stamp, ["duration_seconds"] = 120
        });
        var unlinkedSession = await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = stamp, ["ended_at"] = stamp, ["duration_seconds"] = 60
        });
        await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = oldStamp, ["ended_at"] = oldStamp, ["duration_seconds"] = 300
        });
        await repository.ExecuteAsync(
            "INSERT INTO study_session_task_links (session_id, task_id) VALUES ($s, $t);",
            ("$s", linkedSession), ("$t", inWeekId));

        var analytics = new AnalyticsViewModel(repository);
        await analytics.LoadAsync();

        string Value(string label) => Assert.Single(analytics.Metrics, metric => metric.Label == label).Value;
        Assert.Equal("2", Value("Haftalık planlanan görev"));
        Assert.Equal("1", Value("Haftalık tamamlanan görev"));
        Assert.Equal("3 dk", Value("Haftalık gerçek süre"));
        Assert.Equal("2 / 25 dk", Value("Bağlı görev süre farkı"));
        Assert.Equal("1 dk", Value("Bağlantısız oturum süresi"));
        Assert.True(analytics.HasLoaded);
        Assert.True(unlinkedSession > 0);
    }

    [Fact]
    public async Task AiTutor_GeneralPlanUsesTasks_WithoutClaimingTopicCount()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        await repository.ExecuteAsync("""
            INSERT INTO content_tracks (stable_key, title) VALUES ('track-1', 'Matematik');
            INSERT INTO content_topics (stable_key, track_key, title) VALUES ('topic-1', 'track-1', 'Konu');
            INSERT INTO study_tasks (title, planned_start, status)
                VALUES ('Açık görev', date('now', 'localtime'), 'planned');
            """);
        var tutor = new AiTutorViewModel(repository);

        tutor.Prompt = "çalışma planı";
        await tutor.AskCommand.ExecuteAsync(null);

        Assert.Contains("1 açık görevin var", tutor.Response, StringComparison.Ordinal);
        Assert.DoesNotContain("içerik konun", tutor.Response, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AiTutor_TurkishCapitalAndMixedIntent_UseEnglishCardBranch()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        await repository.ExecuteAsync(
            "INSERT INTO flashcards (front, back, is_mastered) VALUES ('cat', 'kedi', 0);");
        var tutor = new AiTutorViewModel(repository);

        tutor.Prompt = "İngilizce kelime tekrarı";
        await tutor.AskCommand.ExecuteAsync(null);

        Assert.Contains("kelime kartın var", tutor.Response, StringComparison.Ordinal);
        Assert.Contains("1", tutor.Response, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Analytics_DoesNotMergeAuthoredAndContentTopicsByName()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = new EntityRepository(temp.Context);
        var subjectId = await repository.InsertAsync("subjects", new Dictionary<string, object?>
        {
            ["name"] = "Matematik", ["category"] = "TYT", ["sort_order"] = 1
        });
        await repository.InsertAsync("topics", new Dictionary<string, object?>
        {
            ["name"] = "Ortak Konu", ["subject_id"] = subjectId, ["mastery_percent"] = 90
        });
        await repository.ExecuteAsync("""
            INSERT INTO content_tracks (stable_key, title) VALUES ('track-1', 'Matematik');
            INSERT INTO content_topics (stable_key, track_key, title) VALUES ('topic-1', 'track-1', 'Ortak Konu');
            """);
        var analytics = new AnalyticsViewModel(repository);

        await analytics.LoadAsync();

        var topicMetric = Assert.Single(analytics.Metrics, metric => metric.Label == "Konu");
        Assert.Equal("0/1", topicMetric.Value);
        var mastery = Assert.Single(analytics.Metrics, metric => metric.Label == "Ustalık (katalog geneli)");
        Assert.Equal("%0", mastery.Value);
        Assert.Contains(analytics.Notes, note => note.Contains("isim benzerliğinden sonuç çıkarılmaz", StringComparison.Ordinal));
    }

    private static async Task SeedSlotsAsync(StudentProfileRepository profiles, DateOnly monday)
    {
        var day = ((int)monday.DayOfWeek + 6) % 7 + 1;
        await profiles.SaveAsync(
            new StudentProfile { DisplayName = "Test", DailyTargetMinutes = 60 },
            [new SchoolSlot { DayOfWeek = day, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(11, 0, 0) }],
            [new StudyAvailabilitySlot { DayOfWeek = day, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0) }]);
    }

    private static async Task SeedBlockedMondayAndFreeTuesdayAsync(
        StudentProfileRepository profiles, DateOnly monday)
    {
        var mondayDay = ((int)monday.DayOfWeek + 6) % 7 + 1;
        var tuesdayDay = mondayDay % 7 + 1;
        await profiles.SaveAsync(
            new StudentProfile { DisplayName = "Test", DailyTargetMinutes = 60 },
            [new SchoolSlot
            {
                DayOfWeek = mondayDay, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0)
            }],
            [
                new StudyAvailabilitySlot
                {
                    DayOfWeek = mondayDay, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0)
                },
                new StudyAvailabilitySlot
                {
                    DayOfWeek = tuesdayDay, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(12, 0, 0)
                }
            ]);
    }

    private static async Task<long> InsertTaskAsync(
        EntityRepository repository,
        string title,
        DateOnly date,
        string? time,
        string status,
        string priority,
        int minutes = 30)
    {
        var id = await repository.InsertAsync("study_tasks", new Dictionary<string, object?>
        {
            ["title"] = title,
            ["planned_start"] = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["planned_minutes"] = minutes,
            ["status"] = status
        });
        await repository.ExecuteAsync(
            "INSERT INTO study_task_plan_details (task_id, planned_time, priority) VALUES ($id, $time, $priority);",
            ("$id", id), ("$time", time ?? (object)DBNull.Value), ("$priority", priority));
        return id;
    }

    private static async Task<string?> TimeAsync(EntityRepository repository, long taskId)
    {
        var rows = await repository.QueryAsync(
            "SELECT planned_time FROM study_task_plan_details WHERE task_id = $id;", ("$id", taskId));
        return rows.Count == 0 ? null : rows[0].Text("planned_time");
    }

    private static async Task<string?> StatusAsync(EntityRepository repository, long taskId)
    {
        var rows = await repository.QueryAsync(
            "SELECT status FROM study_tasks WHERE id = $id;", ("$id", taskId));
        return rows.Count == 0 ? null : rows[0].Text("status");
    }

    private static async Task<List<string>> SnapshotAsync(EntityRepository repository)
    {
        var rows = await repository.QueryAsync("""
            SELECT t.id, t.planned_start, COALESCE(d.planned_time, '') AS planned_time, t.status
            FROM study_tasks t LEFT JOIN study_task_plan_details d ON d.task_id = t.id
            ORDER BY t.id;
            """);
        return rows.Select(row => string.Join("|",
            row.Id, row.Text("planned_start"), row.Text("planned_time"), row.Text("status"))).ToList();
    }

    private static async Task<object?> ScalarAsync(EntityRepository repository, string sql)
    {
        var rows = await repository.QueryAsync(sql);
        return rows.Count == 0 ? null : rows[0].Values.First().Value;
    }

    [Fact]
    public async Task SaveBlock_RefreshesVisibleWeekWhileBusy()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var viewModel = new PlanViewModel(new EntityRepository(temp.Context));
        await viewModel.LoadAsync();

        viewModel.EditingTitle = "Yeni çalışma bloğu";
        viewModel.EditingDayOffset = 0;
        viewModel.EditingDuration = "25";
        await viewModel.SaveBlockCommand.ExecuteAsync(null);

        Assert.Null(viewModel.ErrorMessage);
        var row = Assert.Single(viewModel.Days.SelectMany(day => day.Blocks),
            block => block.Title == "Yeni çalışma bloğu");
        Assert.Equal(25, row.DurationMinutes);
        Assert.False(viewModel.IsBusy);
    }

    private static async Task<long> CountAsync(EntityRepository repository, string sql) =>
        Convert.ToInt64(await ScalarAsync(repository, sql) ?? 0L);

    private static void Set(ModuleViewModel viewModel, string key, object value) =>
        viewModel.Fields.Single(field => field.Key == key).Value = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;

    private static Task InitializeAsync(TempDatabase temp) =>
        DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

    private static void CreateVersionEightDatabase(string path, DateOnly monday)
    {
        using var connection = new SqliteConnection($"Data Source={path};Pooling=false");
        connection.Open();
        void Execute(string sql)
        {
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }

        Execute(DatabaseSchema.Version1Script);
        Execute(DatabaseSchema.SchemaVersionTableScript);
        Execute($"INSERT INTO schema_version (version) VALUES ({DatabaseSchema.Version1});");
        Execute(DatabaseSchema.Version2Script);
        Execute(DatabaseSchema.Version3Script);
        Execute(DatabaseSchema.Version4Script);
        Execute(DatabaseSchema.Version5Script);
        Execute(DatabaseSchema.Version6Script);
        Execute(DatabaseSchema.Version6BackfillScript);
        Execute(DatabaseSchema.Version7Script);
        Execute(DatabaseSchema.Version8Script);
        Execute("INSERT INTO study_tasks (title, planned_start, planned_minutes, status) " +
                $"VALUES ('Eski görev', '{monday:yyyy-MM-dd}', 25, 'planned');");
        Execute($"UPDATE schema_version SET version = {DatabaseSchema.Version8};");
    }

    private sealed class FixedTimeProvider(DateTime utcNow) : TimeProvider
    {
        public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

        public override DateTimeOffset GetUtcNow() => new(utcNow.ToUniversalTime(), TimeSpan.Zero);
    }
}
