using System.Linq;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 1 — Architecture Hardening: kompozisyon kökü, merkezi hata raporlama,
/// servis arayüzleri ve SRS sözleşmesi. Bu testler yeni mimari iskeletinin
/// gerçekten kurulduğunu ve mevcut kurallarla aynı sonucu verdiğini doğrular.
/// </summary>
public class Phase1ArchitectureTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public Phase1ArchitectureTests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory)
            .GetAwaiter().GetResult();
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public void AppServices_Creates_Shared_Graph()
    {
        var services = AppServices.Create(_temp.Context);

        Assert.NotNull(services.Entities);
        Assert.NotNull(services.Profiles);
        Assert.NotNull(services.Errors);
        Assert.NotNull(services.StudentContext);
        Assert.NotNull(services.LearningHistory);
        Assert.NotNull(services.ReviewScheduler);
        Assert.NotNull(services.Plans);

        // Aynı bağlam üzerinde tekil repository paylaşılır; her servis yeni bağlantı açmaz.
        Assert.Same(services.Entities, services.Entities);
    }

    [Fact]
    public async Task AppErrorReporter_Writes_To_AppErrors()
    {
        var reporter = new AppErrorReporter(new EntityRepository(_temp.Context));
        var message = await reporter.ReportAsync(new InvalidOperationException("test-hatası"), "phase1.test");

        Assert.False(string.IsNullOrWhiteSpace(message));

        var rows = await new EntityRepository(_temp.Context).QueryAsync(
            "SELECT message, source FROM app_errors WHERE source = 'phase1.test' ORDER BY id DESC LIMIT 1;");
        Assert.Single(rows);
        Assert.Contains("test-hatası", rows[0].Text("message"));
        Assert.Equal("phase1.test", rows[0].Text("source"));
    }

    [Fact]
    public void ReviewScheduler_Matches_Static_Rule()
    {
        var scheduler = new ReviewScheduler();
        Assert.Equal(ReviewSchedulingService.Ladder, scheduler.Ladder);

        foreach (var quality in new[] { 0, 1, 2, 3 })
        {
            for (var repetitions = 0; repetitions < 6; repetitions++)
            {
                Assert.Equal(
                    ReviewSchedulingService.Schedule(quality, repetitions),
                    scheduler.Schedule(quality, repetitions));
            }
        }

        Assert.Equal(
            ReviewSchedulingService.ScheduleCorrectAnswer(2),
            scheduler.ScheduleCorrectAnswer(2));
    }

    [Fact]
    public async Task StudentContextService_Implements_Interface_And_Builds()
    {
        var repository = new EntityRepository(_temp.Context);
        IStudentContextService contextService = new StudentContextService(repository);

        var context = await contextService.BuildAsync();

        Assert.NotNull(context);
        Assert.NotNull(context.WeakTopics);
        Assert.NotNull(context.MistakeReasons);
    }
}
