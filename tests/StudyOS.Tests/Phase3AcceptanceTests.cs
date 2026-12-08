using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 3 kabul denetimi regresyon testleri: Dashboard "Kaldığın yer" / "Tekrar gerekli",
/// Subjects konu sayımı ve Planner görev durum etiketleri.
/// </summary>
public class Phase3AcceptanceTests
{
    [Fact]
    public async Task Dashboard_ContinueLearning_PicksLatestSessionWithCorrectSubjectAndTopic()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO subjects (id, name, category) VALUES (1, 'Matematik', 'tyt');
            INSERT INTO topics (id, subject_id, name) VALUES (1, 1, 'Üslü ifadeler'), (2, 1, 'Türev');
            -- Eski oturum: farklı konu. Yeni oturum (büyük id) kazanmalı.
            INSERT INTO study_sessions (subject_id, topic_id, started_at, ended_at, duration_seconds)
                VALUES (1, 1, datetime('now', 'localtime', '-2 days'), datetime('now', 'localtime', '-2 days'), 300),
                       (1, 2, datetime('now', 'localtime', '-1 hours'), datetime('now', 'localtime'), 900);
            """);

        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();

        Assert.True(dashboard.HasContinueLearning);
        Assert.Equal("Matematik · Türev", dashboard.ContinueLearningLabel);
        Assert.Contains("Son çalışma:", dashboard.ContinueLearningDetail, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Dashboard_ContinueLearning_DeletedSubjectFallsBackWithoutCrash()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        // Silinen ders/konu ON DELETE SET NULL ile oturumda NULL kalır: LEFT JOIN boş döner, "Genel" etiketi kullanılır.
        await entities.ExecuteAsync("""
            INSERT INTO study_sessions (subject_id, topic_id, started_at, ended_at, duration_seconds)
                VALUES (NULL, NULL, datetime('now', 'localtime'), datetime('now', 'localtime'), 60);
            """);

        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();

        Assert.True(dashboard.HasContinueLearning);
        Assert.Equal("Genel", dashboard.ContinueLearningLabel);
        Assert.Null(dashboard.ErrorMessage);
    }

    [Fact]
    public async Task Dashboard_WithoutStudyRecords_ShowsEmptyContinueLearning()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);

        var dashboard = new DashboardViewModel(new EntityRepository(temp.Context));
        await dashboard.LoadAsync();

        Assert.False(dashboard.HasContinueLearning);
        Assert.Equal(string.Empty, dashboard.ContinueLearningLabel);
        Assert.Equal(string.Empty, dashboard.ContinueLearningDetail);
    }

    [Fact]
    public async Task Dashboard_ReviewNeeded_CountsExactRecordsWithoutDuplication()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO content_tracks (stable_key, title) VALUES ('tr-1', 'Test Alanı');
            INSERT INTO content_topics (stable_key, track_key, title) VALUES ('kt-1', 'tr-1', 'Konu');
            INSERT INTO question_errors (question_text, is_mastered) VALUES ('Yanlış 1', 0), ('Yanlış 2', 0), ('Ustalaşıldı', 1);
            INSERT INTO learning_review_items (item_key, item_type, topic_key, prompt, due_at, is_mastered)
                VALUES ('k1', 'topic', 'kt-1', 'Tekrar 1', datetime('now', '-1 day'), 0),
                       ('k2', 'topic', 'kt-1', 'Tekrar 2', datetime('now', '-1 day'), 0),
                       ('k3', 'topic', 'kt-1', 'Ustalaşılmış', datetime('now', '-1 day'), 1);
            """);

        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();

        Assert.True(dashboard.HasReviewNeeded);
        // Her satır tam bir kez sayılır: 2 açık yanlış, 2 vadesi gelen tekrar; ustalaşılmışlar hariç.
        Assert.Contains("2 açık yanlış", dashboard.ReviewNeededLabel, StringComparison.Ordinal);
        Assert.Contains("2 vadesi gelen tekrar", dashboard.ReviewNeededLabel, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Dashboard_ReviewNeeded_EmptyWhenAllMastered()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO question_errors (question_text, is_mastered) VALUES ('Ustalaşıldı', 1);
            """);

        var dashboard = new DashboardViewModel(entities);
        await dashboard.LoadAsync();

        Assert.False(dashboard.HasReviewNeeded);
        Assert.Equal(string.Empty, dashboard.ReviewNeededLabel);
    }

    [Fact]
    public async Task SubjectsModule_ShowsRealTopicCountIncludingSubtopicsOnce()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO subjects (id, name, category) VALUES (1, 'Matematik', 'tyt'), (2, 'Boş ders', 'school');
            INSERT INTO topics (id, subject_id, name) VALUES (1, 1, 'Üst konu');
            INSERT INTO topics (id, subject_id, parent_topic_id, name)
                VALUES (2, 1, 1, 'Alt konu A'), (3, 1, 1, 'Alt konu B');
            """);

        var viewModel = new ModuleViewModel(ModuleCatalog.All["subjects"], entities);
        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal(2, viewModel.Items.Count);
        var math = viewModel.Items.Single(item => item.DisplayText == "Matematik");
        // Üst konu + 2 alt konu = 3; alt konular iki kez sayılmaz.
        Assert.Contains("3 konu", math.DetailText, StringComparison.Ordinal);
        var empty = viewModel.Items.Single(item => item.DisplayText == "Boş ders");
        Assert.Contains("0 konu", empty.DetailText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SubjectsModule_ArchivedSubjectStillCountsItsTopics()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await entities.ExecuteAsync("""
            INSERT INTO subjects (id, name, category, is_active) VALUES (1, 'Arşivli ders', 'school', 0);
            INSERT INTO topics (id, subject_id, name) VALUES (1, 1, 'Konu');
            """);

        var viewModel = new ModuleViewModel(ModuleCatalog.All["subjects"], entities);
        await viewModel.LoadCommand.ExecuteAsync(null);

        // Varsayılan listede arşivli ders gizlenir (is_active = 1 filtresi).
        Assert.Empty(viewModel.Items);
        viewModel.ShowArchived = true;
        await viewModel.LoadCommand.ExecuteAsync(null);
        var archived = Assert.Single(viewModel.Items);
        Assert.Contains("1 konu", archived.DetailText, StringComparison.Ordinal);
        Assert.Contains("arşivli", archived.DetailText, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("done", true, false)]
    [InlineData("postponed", false, true)]
    [InlineData("planned", false, false)]
    public void PlannerTaskRow_MapsStatusToVisualFlags(string status, bool isDone, bool isPostponed)
    {
        var row = new WeekTaskRow(1, "Görev", "Matematik", DateOnly.FromDateTime(DateTime.Today),
            "09:00", 25, "normal", status);

        Assert.Equal(isDone, row.IsDone);
        Assert.Equal(isPostponed, row.IsPostponed);
        // Görsel ayırt etmede metin de rol oynar: durum adı DetailLabel içinde okunur.
        Assert.Contains(status switch
        {
            "done" => "Tamamlandı",
            "postponed" => "Ertelendi",
            _ => "Planlandı"
        }, row.DetailLabel, StringComparison.Ordinal);
    }
}
