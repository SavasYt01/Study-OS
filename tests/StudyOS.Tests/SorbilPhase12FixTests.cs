using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration.Sorbil;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 1+2 düzeltmeleri: Sorbil plan günü, Sorbil alan adı güvenliği, manuel
/// etkinlik mükerrerliği, rota modu davranış ayrımı, öğretmen hafızasının AI
/// bağlamına alınması ve müfredat doğrulamalı kurs eşleştirmesi.
/// Gerçek ağ isteği yapılmaz.
/// </summary>
public sealed class SorbilPhase12FixTests
{
    private static async Task<(TempDatabase Temp, EntityRepository Repository)> CreateAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return (temp, new EntityRepository(temp.Context));
    }

    private static SorbilIntegrationService CreateSorbil(EntityRepository repository) =>
        new(new ExternalLearningService(repository));

    private static async Task SeedCatalogTopicAsync(EntityRepository repository)
    {
        // Gerçek katalog anahtarlarıyla tohum: tyt-matematik / tyt-mat-01.
        await repository.ExecuteAsync(
            "INSERT INTO content_tracks (stable_key, title) VALUES ('tyt-matematik', 'TYT Matematik');");
        await repository.ExecuteAsync(
            "INSERT INTO content_topics (stable_key, track_key, title) VALUES ('tyt-mat-01', 'tyt-matematik', 'Sayılar ve İşlemler');");
    }

    // ---------------------------------------------------------- Faz 1.1: plan günü

    [Theory]
    [InlineData("2024-01-01", 0)] // Pazartesi
    [InlineData("2024-01-02", 1)]
    [InlineData("2024-01-03", 2)]
    [InlineData("2024-01-04", 3)]
    [InlineData("2024-01-05", 4)]
    [InlineData("2024-01-06", 5)]
    [InlineData("2024-01-07", 6)] // Pazar
    public void DayOffset_MondayThroughSunday(string date, int expected)
    {
        var parsed = DateTime.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        Assert.Equal(expected, SorbilCenterViewModel.DayOffsetOf(parsed));
    }

    [Fact]
    public async Task AddToPlan_WritesBlockToActualWeekday_NotAlwaysMonday()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var external = new ExternalLearningService(repository);
            var sorbil = new SorbilIntegrationService(external);
            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);
            await viewModel.LoadAsync();
            var course = await sorbil.AddCourseAsync("C# Temel", "Yazılım", null, null);
            var courseItem = (await sorbil.ListCoursesAsync()).Single(c => c.Id == course);

            await viewModel.AddToPlanCommand.ExecuteAsync(courseItem);

            Assert.Null(viewModel.ErrorMessage);
            var rows = await repository.QueryAsync("SELECT week_start, day_offset FROM weekly_plan_blocks;");
            var block = Assert.Single(rows);
            var today = DateTime.Today;
            var expectedOffset = SorbilCenterViewModel.DayOffsetOf(today);
            Assert.Equal(expectedOffset, Convert.ToInt32(block.Number("day_offset")));
            var expectedMonday = today.AddDays(-expectedOffset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            Assert.Equal(expectedMonday, block.Text("week_start"));
        }
    }

    [Fact]
    public async Task AddToPlan_ConfirmedMapping_TopicAppearsInBlockTitle()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await SeedCatalogTopicAsync(repository);
            var external = new ExternalLearningService(repository);
            var sorbil = new SorbilIntegrationService(external);
            var courseId = await sorbil.AddCourseAsync("TYT Kursu", "Kişisel Gelişim", null, null);
            await external.AddMappingAsync(new ExternalCourseMappingDraft(
                courseId, InternalTopicKey: "tyt-mat-01", MappingType: "primary", IsConfirmedByUser: true));

            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);
            await viewModel.LoadAsync();
            var courseItem = (await sorbil.ListCoursesAsync()).Single(c => c.Id == courseId);
            await viewModel.AddToPlanCommand.ExecuteAsync(courseItem);

            Assert.Null(viewModel.ErrorMessage);
            var rows = await repository.QueryAsync("SELECT title FROM weekly_plan_blocks;");
            var block = Assert.Single(rows);
            Assert.Contains("Sayılar ve İşlemler", block.Text("title"));
            Assert.Contains("→", block.Text("title"));
        }
    }

    // ---------------------------------------------------------- Faz 1.2: URL güvenliği

    [Fact]
    public async Task CourseUrl_OnlyOfficialSorbilHttpsDomain_Accepted()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            await Assert.ThrowsAsync<ArgumentException>(() => sorbil.AddCourseAsync(
                "Kötü", "Yazılım", null, "https://evil.example.com/kurs"));
            await Assert.ThrowsAsync<ArgumentException>(() => sorbil.AddCourseAsync(
                "Kötü", "Yazılım", null, "http://sorbil.org/kurs")); // https zorunlu
            await Assert.ThrowsAsync<ArgumentException>(() => sorbil.AddCourseAsync(
                "Kötü", "Yazılım", null, "https://sorbil.org.evil.com/kurs")); // alan adı taklidi

            var id = await sorbil.AddCourseAsync("Resmî", "Yazılım", null, "https://sorbil.org/kurs/csharp");
            Assert.True(id > 0);
            Assert.True(SorbilIntegrationService.IsSorbilUrl("https://www.sorbil.org/kurs/x"));
            Assert.True(SorbilIntegrationService.IsSorbilUrl("https://sub.sorbil.org/kurs"));
            Assert.False(SorbilIntegrationService.IsSorbilUrl("https://notsorbil.org/kurs"));
        }
    }

    [Fact]
    public async Task ResolveOpenUrl_ExternalDomain_FallsBackToOfficialHome()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            Assert.Equal(SorbilIntegrationService.OfficialHomeUrl, sorbil.ResolveOpenUrl("https://evil.example.com/x"));
            Assert.Equal(SorbilIntegrationService.OfficialHomeUrl, sorbil.ResolveOpenUrl("http://sorbil.org/kurs"));
            Assert.Equal("https://sorbil.org/kurs/x", sorbil.ResolveOpenUrl("https://sorbil.org/kurs/x"));
        }
    }

    [Fact]
    public async Task Provider_IsOfficial_False_ForLegacyExternalUrl()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            await sorbil.AddCourseAsync("Resmî Kurs", "Yazılım", null, "https://sorbil.org/kurs/x");
            // Eski kayıt simülasyonu: servisi bypass ederek harici alan adı yazar.
            await repository.ExecuteAsync(
                "INSERT INTO external_courses (provider_id, course_key, title, url, status) VALUES ('sorbil', 'legacy', 'Eski Kurs', 'https://evil.example.com/x', 'active');");

            var provider = new SorbilCourseProvider(sorbil);
            var results = await provider.SearchAsync(new SourceSearchRequest());
            var official = Assert.Single(results.Items, i => i.Title == "Resmî Kurs");
            Assert.True(official.IsOfficial);
            var legacy = Assert.Single(results.Items, i => i.Title == "Eski Kurs");
            Assert.False(legacy.IsOfficial);
            Assert.Contains("harici alan adı", legacy.Description);
            Assert.Equal(SorbilIntegrationService.OfficialHomeUrl, legacy.Url);
        }
    }

    // ---------------------------------------------------------- Faz 1.3: mükerrer etkinlik + tarih

    [Fact]
    public async Task ManualEvent_UniqueEventKey_PreventsResubmission_ButAllowsSeparateSessions()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            var first = DateTime.UtcNow.AddHours(-3);

            // Aynı gönderim kimliğiyle tekrar gönderim: ikinci kayıt oluşmaz.
            var id1 = await sorbil.AddEventAsync(courseId, "lesson_completed", first, 25, "not",
                externalEventId: "manual-key-A");
            var id2 = await sorbil.AddEventAsync(courseId, "lesson_completed", first.AddSeconds(3), 25, "not",
                externalEventId: "manual-key-A");
            Assert.Equal(id1, id2);
            Assert.Single(await sorbil.ListEventsAsync());

            // Aynı gün iki ayrı 25 dakikalık çalışma: farklı kimliklerle ayrı kaydedilir.
            var id3 = await sorbil.AddEventAsync(courseId, "lesson_completed", first.AddHours(1), 25, "not",
                externalEventId: "manual-key-B");
            Assert.NotEqual(id1, id3);
            // Kimliksiz manuel kayıtlar da her zaman benzersizdir (iki ayrı çalışma).
            var id4 = await sorbil.AddEventAsync(courseId, "lesson_completed", first.AddHours(2), 25, "not");
            var id5 = await sorbil.AddEventAsync(courseId, "lesson_completed", first.AddHours(2), 25, "not");
            Assert.NotEqual(id4, id5);

            var events = await sorbil.ListEventsAsync();
            Assert.Equal(4, events.Count);
            Assert.Equal(100, events.Sum(e => e.DurationMinutes)); // gerçek toplam süre bozulmaz
        }
    }

    [Fact]
    public async Task ViewModel_PastDateEvent_IsStoredOnChosenDate()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var external = new ExternalLearningService(repository);
            var sorbil = new SorbilIntegrationService(external);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);
            await viewModel.LoadAsync();
            viewModel.SelectedCourse = (await sorbil.ListCoursesAsync()).Single(c => c.Id == courseId);
            viewModel.NewEventType = "lesson_completed";
            viewModel.NewEventDuration = "25";
            var yesterday = DateTime.Today.AddDays(-1);
            viewModel.NewEventDate = yesterday;

            await viewModel.AddEventCommand.ExecuteAsync(null);

            Assert.Null(viewModel.ErrorMessage);
            var events = await sorbil.ListEventsAsync();
            var stored = Assert.Single(events);
            var storedDate = DateTimeOffset.Parse(stored.ActivityDateUtc, CultureInfo.InvariantCulture).UtcDateTime;
            Assert.Equal(yesterday, storedDate.Date);
        }
    }

    [Fact]
    public async Task ViewModel_EventKeyRotation_TwoIdenticalSessions_AreStoredSeparately()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var external = new ExternalLearningService(repository);
            var sorbil = new SorbilIntegrationService(external);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            var viewModel = new SorbilCenterViewModel(sorbil, new StudyPlanService(repository), external);
            await viewModel.LoadAsync();
            viewModel.SelectedCourse = (await sorbil.ListCoursesAsync()).Single(c => c.Id == courseId);
            viewModel.NewEventType = "lesson_completed";
            viewModel.NewEventDuration = "25";

            // Aynı form değerleriyle iki ardışık çalışma: anahtar her kayıttan sonra
            // rotate edildiği için iki ayrı kayıt oluşur (gün bazlı birleştirme yok).
            viewModel.NewEventNote = "aynı not";
            await viewModel.AddEventCommand.ExecuteAsync(null);
            Assert.Null(viewModel.ErrorMessage);
            viewModel.NewEventNote = "aynı not";
            await viewModel.AddEventCommand.ExecuteAsync(null);
            Assert.Null(viewModel.ErrorMessage);

            Assert.Equal(2, (await sorbil.ListEventsAsync()).Count);
        }
    }

    [Fact]
    public async Task ConcurrentSameKeySubmissions_CreateSingleEvent()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);

            // Çift tık simülasyonu: iki ayrı bağlantı/transaction, aynı gönderim kimliği.
            var otherRepository = new EntityRepository(new DatabaseContext(temp.DatabasePath));
            var otherSorbil = new SorbilIntegrationService(new ExternalLearningService(otherRepository));
            var date = DateTime.UtcNow.AddMinutes(-5);
            var first = sorbil.AddEventAsync(courseId, "lesson_completed", date, 25, "not",
                externalEventId: "manual-dblclick");
            var second = otherSorbil.AddEventAsync(courseId, "lesson_completed", date.AddSeconds(1), 25, "not",
                externalEventId: "manual-dblclick");
            var ids = await Task.WhenAll(first, second);

            Assert.Equal(ids[0], ids[1]);
            Assert.Single(await sorbil.ListEventsAsync());
        }
    }

    [Fact]
    public async Task ConcurrentDifferentKeys_Submissions_CreateSeparateEvents()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);
            var otherRepository = new EntityRepository(new DatabaseContext(temp.DatabasePath));
            var otherSorbil = new SorbilIntegrationService(new ExternalLearningService(otherRepository));
            var date = DateTime.UtcNow.AddMinutes(-5);

            var first = sorbil.AddEventAsync(courseId, "lesson_completed", date, 25, "not",
                externalEventId: "manual-key-1");
            var second = otherSorbil.AddEventAsync(courseId, "lesson_completed", date.AddMinutes(1), 25, "not",
                externalEventId: "manual-key-2");
            var ids = await Task.WhenAll(first, second);

            Assert.NotEqual(ids[0], ids[1]);
            Assert.Equal(2, (await sorbil.ListEventsAsync()).Count);
        }
    }

    // ---------------------------------------------------------- Faz 1.4: rota modu davranışları

    [Fact]
    public void RouteModes_FourMeanings_AreDistinct_AndDisabledDiffersFromSorbilPrimary()
    {
        Assert.True(ExternalLearningService.SuppressesLocalDailyLesson(ExternalLearningService.SorbilPrimary));
        Assert.True(ExternalLearningService.SuppressesLocalDailyLesson(ExternalLearningService.Disabled));
        Assert.False(ExternalLearningService.SuppressesLocalDailyLesson(ExternalLearningService.Hybrid));
        Assert.False(ExternalLearningService.SuppressesLocalDailyLesson(ExternalLearningService.StudyOSPrimary));

        // Disabled rotayı tamamen duraklatır; SorbilPrimary yalnızca ana kaynak seçer.
        Assert.True(ExternalLearningService.IsRoutePaused(ExternalLearningService.Disabled));
        Assert.False(ExternalLearningService.IsRoutePaused(ExternalLearningService.SorbilPrimary));
        Assert.False(ExternalLearningService.IsRoutePaused(ExternalLearningService.Hybrid));
        Assert.False(ExternalLearningService.IsRoutePaused(ExternalLearningService.StudyOSPrimary));

        var labels = ExternalLearningService.RouteModes
            .Select(ExternalLearningService.GetRouteModeBehaviorLabel).ToList();
        Assert.Equal(4, labels.Distinct().Count());
        Assert.Contains("Yerel ders sistemi etkin", labels[0]);
        Assert.Contains("Sorbil ana kaynak", labels[1]);
        Assert.Contains("birlikte", labels[2]);
        Assert.Contains("duraklatıldı", labels[3]);
        Assert.NotEqual(labels[1], labels[3]); // SorbilPrimary ≠ Disabled
    }

    // ---------------------------------------------------------- Faz 2.1: öğretmen hafızası

    [Fact]
    public async Task MemoryContext_IncludesTopicNotes_ExcludesDeleted_AndFallsBackToGeneral()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            var memory = new StudentMemoryService(repository);
            var noteA = await memory.AddAsync("MAT konusunda zorlanıyor", "fact", "tyt-mat-01", StudentMemoryService.SourceUser);
            await memory.AddAsync("Başka konu notu", "fact", "tyt-mat-02", StudentMemoryService.SourceUser);
            await memory.AddAsync("Hedef: her gün 30 dk", "goal", null, StudentMemoryService.SourceUser);

            var contextA = await memory.GetContextTextAsync("tyt-mat-01");
            Assert.Contains("MAT konusunda zorlanıyor", contextA);
            Assert.DoesNotContain("Başka konu notu", contextA);
            Assert.Contains("güvenilmez", contextA);

            // Silinen not sonraki bağlamda kullanılmaz.
            Assert.True(await memory.DeleteAsync(noteA));
            var afterDelete = await memory.GetContextTextAsync("tyt-mat-01");
            Assert.DoesNotContain("MAT konusunda zorlanıyor", afterDelete);

            // Konuya özel not kalmayınca genel notlar bağlama alınır.
            var fallback = await memory.GetContextTextAsync("tyt-mat-01");
            Assert.Contains("Hedef: her gün 30 dk", fallback);
        }
    }

    // ---------------------------------------------------------- Faz 2.2: eşleştirme

    [Fact]
    public async Task Mapping_RequiresExistingCurriculumTopic_AndAutoFillsTrack()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await SeedCatalogTopicAsync(repository);
            var external = new ExternalLearningService(repository);
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Kurs", "Yazılım", null, null);

            await Assert.ThrowsAsync<ArgumentException>(() => external.AddMappingAsync(
                new ExternalCourseMappingDraft(courseId, InternalTopicKey: "uydurma-konu")));
            await Assert.ThrowsAsync<ArgumentException>(() => external.AddMappingAsync(
                new ExternalCourseMappingDraft(courseId, InternalTopicKey: "")));
            await Assert.ThrowsAsync<ArgumentException>(() => external.AddMappingAsync(
                new ExternalCourseMappingDraft(courseId, InternalTrackKey: "baska-rota",
                    InternalTopicKey: "tyt-mat-01")));

            var id = await external.AddMappingAsync(new ExternalCourseMappingDraft(
                courseId, InternalTopicKey: "tyt-mat-01", MappingType: "primary", IsConfirmedByUser: true));
            Assert.True(id > 0);
            var mapping = Assert.Single(await external.ListMappingsAsync(courseId));
            Assert.Equal("tyt-matematik", mapping.InternalTrackKey); // rota konudan türetildi
        }
    }

    [Fact]
    public async Task ConfirmedMappingContextText_UsedByAiContext_OnlyWhenConfirmed()
    {
        var (temp, repository) = await CreateAsync();
        using (temp)
        {
            await SeedCatalogTopicAsync(repository);
            var external = new ExternalLearningService(repository);
            var sorbil = CreateSorbil(repository);
            var courseId = await sorbil.AddCourseAsync("Sorbil Kursu", "Yazılım", null, null);

            Assert.Equal(string.Empty, await external.GetConfirmedMappingContextTextAsync());

            await external.AddMappingAsync(new ExternalCourseMappingDraft(
                courseId, InternalTopicKey: "tyt-mat-01", MappingType: "supplementary", IsConfirmedByUser: false));
            Assert.Equal(string.Empty, await external.GetConfirmedMappingContextTextAsync()); // onaysız değildir

            await external.AddMappingAsync(new ExternalCourseMappingDraft(
                courseId, InternalTopicKey: "tyt-mat-01", SkillKey: "sk-1",
                MappingType: "primary", IsConfirmedByUser: true));
            var context = await external.GetConfirmedMappingContextTextAsync();
            Assert.Contains("Sorbil Kursu", context);
            Assert.Contains("Sayılar ve İşlemler", context);
        }
    }
}
