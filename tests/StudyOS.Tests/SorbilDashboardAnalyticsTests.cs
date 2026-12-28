using System;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Teslimat sonrası denetim: Dashboard/Analytics harici öğrenme kartları ve
/// rota modu guard kapsamının dürüst gösterimi. Harici etkinlikler yerel
/// ustalık/başarı hesaplamalarına karışmaz; gerçek ağ isteği yapılmaz.
/// </summary>
public sealed class SorbilDashboardAnalyticsTests
{
    private static async Task<(TempDatabase Temp, EntityRepository Repository)> CreateAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return (temp, new EntityRepository(temp.Context));
    }

    private static async Task<long> AddCourseWithEventAsync(EntityRepository repository, int durationMinutes)
    {
        var sorbil = new SorbilIntegrationService(new ExternalLearningService(repository));
        var courseId = await sorbil.AddCourseAsync("İngilizce A1 Temel", "Yabancı Dil", "A1",
            "https://www.sorbil.org/kurs/ingilizce-a1");
        await sorbil.AddEventAsync(courseId, "lesson_completed", DateTime.UtcNow.AddMinutes(-5), durationMinutes, "denetim");
        return courseId;
    }

    private static async Task AddLocalSessionAsync(EntityRepository repository, int durationSeconds)
    {
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        await repository.ExecuteAsync(
            "INSERT INTO study_sessions (started_at, ended_at, duration_seconds) VALUES ($s, $s, $d);",
            ("$s", now), ("$d", durationSeconds));
    }

    [Fact]
    public async Task Dashboard_ExternalCard_ShowsSeparateExternalLocalAndCombinedMinutes()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await AddCourseWithEventAsync(repository, 30);
            await AddLocalSessionAsync(repository, 3600); // 60 dk yerel

            var dashboard = new DashboardViewModel(repository);
            await dashboard.LoadAsync();

            Assert.True(dashboard.HasExternalLearning);
            Assert.Equal(30, dashboard.ExternalMinutes);
            Assert.Equal(1, dashboard.ExternalEventCount);
            Assert.Equal(60, dashboard.InternalTotalMinutes);
            Assert.Equal(90, dashboard.CombinedTotalMinutes);
            Assert.Contains("30 dk", dashboard.ExternalSummaryLabel);
            Assert.Contains("Yerel toplam: 60 dk", dashboard.ExternalInternalLabel);
            Assert.Contains("Birleşik: 90 dk", dashboard.ExternalInternalLabel);
        }
    }

    [Fact]
    public async Task Dashboard_ExternalCard_Hidden_WhenNoExternalData()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var dashboard = new DashboardViewModel(repository);
            await dashboard.LoadAsync();

            Assert.False(dashboard.HasExternalLearning);
            Assert.Null(dashboard.ErrorMessage);
        }
    }

    [Fact]
    public async Task Analytics_ExternalMetrics_AreSeparateSeries_WithCombinedTotal()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await AddCourseWithEventAsync(repository, 30);
            await AddLocalSessionAsync(repository, 3600);

            var analytics = new AnalyticsViewModel(repository);
            await analytics.LoadAsync();

            Assert.Null(analytics.ErrorMessage);
            var external = Assert.Single(analytics.Metrics, m => m.Label == "Harici öğrenme (manuel, Sorbil)");
            Assert.Contains("30 dk", external.Value);
            var local = Assert.Single(analytics.Metrics, m => m.Label == "Yerel oturum süresi (toplam)");
            Assert.Contains("60 dk", local.Value);
            var combined = Assert.Single(analytics.Metrics, m => m.Label == "Birleşik süre (harici + yerel)");
            Assert.Equal("90 dk", combined.Value);
            Assert.Contains(analytics.Notes, n => n.Contains("yerel ustalık ve başarı hesaplamalarına karışmaz"));
        }
    }

    [Fact]
    public async Task Analytics_NoExternalData_ShowsHonestNoRecordRow()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var analytics = new AnalyticsViewModel(repository);
            await analytics.LoadAsync();

            Assert.Null(analytics.ErrorMessage);
            var row = Assert.Single(analytics.Metrics, m => m.Label == "Harici öğrenme");
            Assert.Contains("kayıt yok", row.Value);
            Assert.DoesNotContain(analytics.Metrics, m => m.Label == "Birleşik süre (harici + yerel)");
        }
    }

    [Fact]
    public async Task ExternalCourseCompletion_DoesNotChangeLocalTopicMastery()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            // Yerel konu kaydı: henüz öğrenilmemiş (önce rota tohumlanır).
            await repository.ExecuteAsync(
                "INSERT INTO content_tracks (stable_key, title) VALUES ('denetim-track', 'Denetim Rotası');");
            await repository.ExecuteAsync(
                "INSERT INTO content_topics (track_key, stable_key, title, sort_order) VALUES ('denetim-track', 'en-a1-99', 'Denetim konusu', 99);");
            await repository.ExecuteAsync(
                "INSERT INTO topic_progress (topic_key, status) VALUES ('en-a1-99', 'in_progress');");

            var sorbil = new SorbilIntegrationService(new ExternalLearningService(repository));
            var courseId = await sorbil.AddCourseAsync("Sorbil A1 Kursu", "Yabancı Dil", "A1", null);
            await sorbil.AddEventAsync(courseId, "course_completed", DateTime.UtcNow, 45, null);

            var rows = await repository.QueryAsync(
                "SELECT status FROM topic_progress WHERE topic_key = 'en-a1-99';");
            Assert.Equal("in_progress", rows[0].Text("status"));
        }
    }

    [Fact]
    public async Task RouteGuardEnforcement_OnlyEnglishDailyIsActive_OtherRoutesArePreferenceOnly()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            Assert.True(ExternalLearningService.IsRouteGuardEnforced("ingilizce-a1"));
            Assert.False(ExternalLearningService.IsRouteGuardEnforced("csharp-baslangic"));
            Assert.False(ExternalLearningService.IsRouteGuardEnforced("tyt-matematik"));
            Assert.Null(ExternalLearningService.GetRouteGuardDescription("csharp-baslangic"));
            Assert.NotNull(ExternalLearningService.GetRouteGuardDescription("ingilizce-a1"));

            var preferenceOnly = new RouteModeItem("csharp-baslangic", "C# Başlangıç", "SorbilPrimary");
            Assert.False(preferenceOnly.IsEnforced);
            Assert.Contains("Yalnızca tercih kaydı", preferenceOnly.EnforcementLabel);

            var enforced = new RouteModeItem("ingilizce-a1", "İngilizce A1", "SorbilPrimary", true, "guard");
            Assert.True(enforced.IsEnforced);
            Assert.Contains("Kaynak kısıtlaması aktif", enforced.EnforcementLabel);
            Assert.DoesNotContain("guard entegrasyonu eksik", preferenceOnly.EnforcementLabel);

            // Sorbil Merkezi yüklediğinde her rota için doğru etiket üretilir.
            var external = new ExternalLearningService(repository);
            var sorbil = new SorbilIntegrationService(external);
            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);
            await viewModel.LoadAsync();
            Assert.Contains(viewModel.RouteModes, r => r.TrackKey == "ingilizce-a1" && r.IsEnforced);
            Assert.Contains(viewModel.RouteModes, r => r.TrackKey == "csharp-baslangic" && !r.IsEnforced);
            Assert.All(viewModel.RouteModes, r => Assert.False(string.IsNullOrWhiteSpace(r.EnforcementLabel)));
        }
    }
}
