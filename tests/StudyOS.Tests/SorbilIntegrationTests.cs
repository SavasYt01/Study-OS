using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Sorbil Premium entegrasyonu (Phase 1–9): manuel kurs/etkinlik kaydı, tekrarsızlık,
/// validasyon, kullanıcı onaylı eşleştirme, rota modları, plan entegrasyonu,
/// yedek/restore ve v37→v38 migration. Gerçek ağ isteği yapılmaz.
/// </summary>
public sealed class SorbilIntegrationTests
{
    private static async Task<(TempDatabase Temp, EntityRepository Repository)> CreateAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return (temp, new EntityRepository(temp.Context));
    }

    private static SorbilIntegrationService CreateSorbil(EntityRepository repository) =>
        new(new ExternalLearningService(repository));

    [Fact]
    public async Task Course_AddAndList_AndUrlValidation()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var id = await sorbil.AddCourseAsync("İngilizce A1 Temel", "Yabancı Dil", "A1",
                "https://www.sorbil.org/kurs/ingilizce-a1");

            var courses = await sorbil.ListCoursesAsync("Yabancı Dil");
            var course = Assert.Single(courses);
            Assert.Equal(id, course.Id);
            Assert.Equal("sorbil", course.ProviderId);
            Assert.Equal("https://www.sorbil.org/kurs/ingilizce-a1", course.Url);

            // Aynı kurs tekrar eklenirse mükerrer oluşturmaz (idempotent).
            var again = await sorbil.AddCourseAsync("İngilizce A1 Temel", "Yabancı Dil", "A1",
                "https://www.sorbil.org/kurs/ingilizce-a1");
            Assert.Equal(id, again);
            Assert.Single(await sorbil.ListCoursesAsync());

            await Assert.ThrowsAsync<ArgumentException>(() => sorbil.AddCourseAsync(
                "Kötü link", "Yabancı Dil", null, "ftp://example.com/kurs"));
            await Assert.ThrowsAsync<ArgumentException>(() => sorbil.AddCourseAsync(
                "Geçersiz kategori", "Bilim", null, null));
        }
    }

    [Fact]
    public async Task OpenUrl_ResolvesOfficialHome_WhenMissingOrInvalid()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            Assert.Equal(SorbilIntegrationService.OfficialHomeUrl, sorbil.ResolveOpenUrl(null));
            Assert.Equal(SorbilIntegrationService.OfficialHomeUrl, sorbil.ResolveOpenUrl("not-a-url"));
            Assert.Equal("https://www.sorbil.org/kurs/x", sorbil.ResolveOpenUrl("https://www.sorbil.org/kurs/x"));
        }
    }

    [Fact]
    public async Task Event_AddList_AndManualDedupe()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("C# Temel", "Yazılım", null, null);
            var date = DateTime.UtcNow.AddHours(-3);

            // Aynı form gönderiminin benzersiz kimliğiyle tekrar gönderimi mükerrer kayıt oluşturmaz.
            var first = await sorbil.AddEventAsync(courseId, "lesson_completed", date, 25, "İlk ders",
                externalEventId: "manual-submission-1");
            var second = await sorbil.AddEventAsync(courseId, "lesson_completed", date, 25, "İlk ders",
                externalEventId: "manual-submission-1");
            Assert.Equal(first, second);
            Assert.Single(await sorbil.ListEventsAsync());

            // Aynı gün iki ayrı çalışma (farklı kimlik) ayrı ayrı kaydedilir.
            var third = await sorbil.AddEventAsync(courseId, "lesson_completed", date.AddMinutes(30), 25, "İlk ders",
                externalEventId: "manual-submission-2");
            Assert.NotEqual(first, third);
            Assert.Equal(2, (await sorbil.ListEventsAsync()).Count);

            var events = await sorbil.ListEventsAsync();
            Assert.All(events, e => Assert.Equal("manual", e.DataOrigin));
            Assert.All(events, e => Assert.Equal(25, e.DurationMinutes));
        }
    }

    [Fact]
    public async Task Event_ExternalEventIdDedupe()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var external = new ExternalLearningService(repository);
            var courseId = await external.AddCourseAsync(new ExternalCourseDraft(
                "sorbil", "course-1", "Kurs", "Yazılım"));
            var draft = new ExternalLearningEventDraft(courseId, "lesson_completed",
                DateTime.UtcNow.ToString("O"), 10, ExternalEventId: "ext-123", DataOrigin: "official_export");

            var first = await external.AddEventAsync(draft);
            var second = await external.AddEventAsync(draft);
            Assert.Equal(first, second);
            Assert.Single(await external.ListEventsAsync("sorbil"));
        }
    }

    [Fact]
    public async Task Event_RejectsInvalidDurationTypeAndFutureDate()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);

            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => sorbil.AddEventAsync(
                courseId, "lesson_completed", DateTime.UtcNow, -5));
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => sorbil.AddEventAsync(
                courseId, "lesson_completed", DateTime.UtcNow, 5000));
            await Assert.ThrowsAsync<ArgumentException>(() => sorbil.AddEventAsync(
                courseId, "uydurma_tur", DateTime.UtcNow, 10));
            await Assert.ThrowsAsync<ArgumentException>(() => sorbil.AddEventAsync(
                courseId, "lesson_completed", DateTime.UtcNow.AddDays(2), 10));
            Assert.Empty(await sorbil.ListEventsAsync());
        }
    }

    [Fact]
    public async Task CourseCompleted_DoesNotAutoCompleteInternalMastery()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await repository.ExecuteAsync(
                "INSERT INTO content_tracks (stable_key, title) VALUES ('sorbil-track', 'Sorbil Dersi');");
            await repository.ExecuteAsync(
                "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('sorbil-topic', 'sorbil-track', 'Konu');");

            var sorbil = CreateSorbil(repository);
            var external = new ExternalLearningService(repository);
            var courseId = await sorbil.AddCourseAsync("İngilizce Kursu", "Yabancı Dil", "A1", null);
            await external.AddMappingAsync(new ExternalCourseMappingDraft(
                courseId, InternalTopicKey: "sorbil-topic", MappingType: "primary", IsConfirmedByUser: true));
            await sorbil.AddEventAsync(courseId, "course_completed", DateTime.UtcNow, 600,
                completionStatus: "completed");

            // Harici %100 tamamlanma bile topic_progress'u 'learned' yapmaz.
            var progress = await repository.QueryAsync(
                "SELECT status FROM topic_progress WHERE topic_key = 'sorbil-topic';");
            Assert.DoesNotContain(progress, row => row.Text("status") == "learned");

            var mappings = await external.ListMappingsAsync(courseId);
            var mapping = Assert.Single(mappings);
            Assert.True(mapping.IsConfirmedByUser);
            Assert.Equal("primary", mapping.MappingType);
        }
    }

    [Fact]
    public async Task Summary_ExternalAndInternalSeparate()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var external = new ExternalLearningService(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            await sorbil.AddEventAsync(courseId, "lesson_completed", DateTime.UtcNow, 30);
            await sorbil.AddEventAsync(courseId, "practice_completed", DateTime.UtcNow, 15);

            var summary = await sorbil.GetSummaryAsync();
            Assert.Equal(2, summary.TotalEvents);
            Assert.Equal(45, summary.TotalMinutes);
            Assert.Equal(1, summary.ActiveCourses);

            // Yerel süre ayrı tabloyu okur; harici etkinlik yerel study_sessions'a yazılmaz.
            var internalStats = await external.GetInternalStudyStatsAsync();
            Assert.Equal(0, internalStats.Minutes);
            Assert.Equal(0, internalStats.Sessions);
        }
    }

    [Fact]
    public async Task RouteMode_DefaultAndToggle_AndDataPreserved()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await new EducationContentSeedService(repository).SeedAsync();
            var external = new ExternalLearningService(repository);
            var before = await repository.QueryAsync("SELECT COUNT(*) AS n FROM content_tracks;");
            var beforeCount = Convert.ToInt32(before[0].Number("n"));

            Assert.Equal(ExternalLearningService.StudyOSPrimary, await external.GetRouteModeAsync("ingilizce-a1"));
            await external.SetRouteModeAsync("ingilizce-a1", ExternalLearningService.SorbilPrimary);
            Assert.Equal(ExternalLearningService.SorbilPrimary, await external.GetRouteModeAsync("ingilizce-a1"));
            await external.SetRouteModeAsync("ingilizce-a1", ExternalLearningService.StudyOSPrimary);
            Assert.Equal(ExternalLearningService.StudyOSPrimary, await external.GetRouteModeAsync("ingilizce-a1"));

            await Assert.ThrowsAsync<ArgumentException>(() =>
                external.SetRouteModeAsync("ingilizce-a1", "uydurma-mod"));

            // Pasifleştirme veriyi silmez.
            var after = await repository.QueryAsync("SELECT COUNT(*) AS n FROM content_tracks;");
            Assert.Equal(beforeCount, Convert.ToInt32(after[0].Number("n")));
        }
    }

    [Fact]
    public async Task Provider_ImportNeverFake_AndMembershipStaysUnverified()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var provider = new SorbilCourseProvider(sorbil);
            await sorbil.AddCourseAsync("Kurs", "Yazılım", null, "https://www.sorbil.org/kurs/x");

            var search = await provider.SearchAsync(new SourceSearchRequest());
            var item = Assert.Single(search.Items);
            Assert.True(item.Capabilities.HasFlag(SourceCapabilities.LinkOnly));
            Assert.False(item.Capabilities.HasFlag(SourceCapabilities.OpenLicensedContent));

            var imported = await provider.ImportAsync(new SourceImportRequest(item.SourceId));
            Assert.False(imported.Success);

            await sorbil.SaveMembershipAsync(new SorbilMembershipInfo(StartDate: "2026-01-01", Status: "active"));
            var membership = await sorbil.GetMembershipAsync();
            Assert.False(membership.IsVerified);
            Assert.Equal("Sorbil Premium", membership.Package);
        }
    }

    [Fact]
    public async Task BackupRestore_KeepsExternalCoursesAndEvents()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            await sorbil.AddEventAsync(courseId, "lesson_completed", DateTime.UtcNow, 20);

            var backup = new BackupService(temp.Context);
            var backupPath = await backup.CreateBackupAsync();

            // Kursu ve olayını sil, sonra yedeği geri yükle.
            await repository.ExecuteAsync("DELETE FROM external_courses WHERE id = $id;", ("$id", courseId));
            Assert.Empty(await sorbil.ListCoursesAsync());

            await backup.RestoreWithReportAsync(backupPath);
            var courses = await sorbil.ListCoursesAsync();
            Assert.Single(courses);
            Assert.Single(await sorbil.ListEventsAsync());
        }
    }

    [Fact]
    public async Task Migration_v37_to_v38_AddsTablesAndPreservesData()
    {
        using var temp = new TempDatabase();
        CreateVersion37Database(temp.DatabasePath);

        var migration = new DatabaseMigrationService(temp.DatabasePath, temp.BackupDirectory);
        await migration.MigrateAsync();

        var repository = new EntityRepository(temp.Context);
        var versionRows = await repository.QueryAsync("SELECT version FROM schema_version ORDER BY rowid DESC LIMIT 1;");
        Assert.Equal(DatabaseSchema.CurrentVersion, Convert.ToInt32(versionRows[0].Number("version")));

        foreach (var table in new[] { "external_courses", "external_learning_events", "external_course_mappings", "integration_settings" })
        {
            var rows = await repository.QueryAsync(
                "SELECT COUNT(*) AS n FROM sqlite_master WHERE type='table' AND name=$t;", ("$t", table));
            Assert.Equal(1, Convert.ToInt32(rows[0].Number("n")));
        }

        var preserved = await repository.QueryAsync(
            "SELECT value FROM app_settings WHERE key = 'sorbil-test-key';");
        Assert.Equal("korunsun", preserved[0].Text("value"));
    }

    [Fact]
    public async Task Center_EmptyState_AddEventAndPlan()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var external = new ExternalLearningService(repository);
            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);

            await viewModel.LoadAsync();
            Assert.Null(viewModel.ErrorMessage);
            Assert.False(viewModel.HasCourses);
            Assert.False(viewModel.HasEvents);

            viewModel.NewCourseTitle = "İngilizce Kursu";
            viewModel.NewCourseCategory = "Yabancı Dil";
            viewModel.NewCourseUrl = "https://www.sorbil.org/kurs/a1";
            await viewModel.AddCourseCommand.ExecuteAsync(null);
            Assert.Null(viewModel.ErrorMessage);
            Assert.True(viewModel.HasCourses);

            var course = viewModel.Courses.Single();
            viewModel.SelectCourseCommand.Execute(course);
            viewModel.NewEventType = "lesson_completed";
            viewModel.NewEventDuration = "25";
            await viewModel.AddEventCommand.ExecuteAsync(null);
            Assert.Null(viewModel.ErrorMessage);
            Assert.True(viewModel.HasEvents);
            Assert.Equal(25, viewModel.Events.Single().DurationMinutes);

            await viewModel.AddToPlanCommand.ExecuteAsync(course);
            Assert.Null(viewModel.ErrorMessage);
            var blocks = await repository.QueryAsync(
                "SELECT title FROM weekly_plan_blocks WHERE title LIKE 'Sorbil:%';");
            Assert.Single(blocks);
        }
    }

    [Fact]
    public async Task TytAyt_UnaffectedBySorbilOperations()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await new EducationContentSeedService(repository).SeedAsync();
            var tracksBefore = await repository.QueryAsync("SELECT COUNT(*) AS n FROM content_tracks;");
            var topicsBefore = await repository.QueryAsync("SELECT COUNT(*) AS n FROM content_topics;");

            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            await sorbil.AddEventAsync(courseId, "course_completed", DateTime.UtcNow, 120);

            var tracksAfter = await repository.QueryAsync("SELECT COUNT(*) AS n FROM content_tracks;");
            var topicsAfter = await repository.QueryAsync("SELECT COUNT(*) AS n FROM content_topics;");
            Assert.Equal(Convert.ToInt32(tracksBefore[0].Number("n")), Convert.ToInt32(tracksAfter[0].Number("n")));
            Assert.Equal(Convert.ToInt32(topicsBefore[0].Number("n")), Convert.ToInt32(topicsAfter[0].Number("n")));

            var tyt = await repository.QueryAsync(
                "SELECT title FROM content_tracks WHERE stable_key = 'tyt-matematik';");
            Assert.Single(tyt);
        }
    }

    /// <summary>v37 şemasını script'lerden inşa eder; migration öncesi korunan veri ekler.</summary>
    private static void CreateVersion37Database(string path)
    {
        if (File.Exists(path)) File.Delete(path);
        using var connection = new SqliteConnection($"Data Source={path}");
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
        for (var version = 2; version <= 37; version++)
        {
            var script = typeof(DatabaseSchema).GetField($"Version{version}Script")?.GetValue(null) as string;
            if (!string.IsNullOrWhiteSpace(script)) Execute(script);
            Execute($"UPDATE schema_version SET version = {version};");
        }
        Execute("INSERT INTO app_settings (key, value, updated_at) VALUES ('sorbil-test-key', 'korunsun', '2026-01-01');");
        connection.Close();
    }
}
