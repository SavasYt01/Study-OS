using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P1-03 — AppServices tek kompozisyon kökü: paylaşılan servisler tek örnektir ve
/// ViewModel'lere enjeksiyonla verildiğinde mevcut davranış bozulmaz.
/// </summary>
public sealed class AppServicesCompositionTests
{
    private static async Task<(TempDatabase Temp, AppServices Services)> CreateAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return (temp, new AppServices(temp.Context));
    }

    [Fact]
    public async Task AppServices_ExposeSharedServiceInstances()
    {
        var (temp, services) = await CreateAsync();
        using (temp)
        {
            Assert.NotNull(services.Missions);
            Assert.NotNull(services.Achievements);
            Assert.NotNull(services.EducationContent);
            Assert.NotNull(services.AcademicCoach);
            Assert.NotNull(services.ExamAnalytics);
            Assert.NotNull(services.MaterialStudy);
            Assert.NotNull(services.MaterialReview);
            Assert.NotNull(services.StudentMemory);
            Assert.NotNull(services.StudyPlans);
            Assert.NotNull(services.Export);
            Assert.NotNull(services.SmartPlan);
            Assert.NotNull(services.LearningHistory);
            Assert.NotNull(services.LearningProjection);
            Assert.NotNull(services.ExternalLearning);
            Assert.NotNull(services.Sorbil);

            // Yaşam süresi: aynı kök aynı örnekleri döndürür.
            Assert.Same(services.Missions, services.Missions);
            Assert.Same(services.EducationContent, services.EducationContent);
            Assert.Same(services.ExternalLearning, services.ExternalLearning);
        }
    }

    [Fact]
    public async Task Dashboard_WithCompositionRootServices_LoadsWithoutError()
    {
        var (temp, services) = await CreateAsync();
        using (temp)
        {
            var dashboard = new DashboardViewModel(
                services.Entities, services.AcademicCoach,
                missions: services.Missions,
                achievements: services.Achievements,
                externalLearning: services.ExternalLearning);
            await dashboard.LoadAsync();

            Assert.Null(dashboard.ErrorMessage);
        }
    }

    [Fact]
    public async Task Analytics_WithCompositionRootServices_LoadsWithoutError()
    {
        var (temp, services) = await CreateAsync();
        using (temp)
        {
            var analytics = new AnalyticsViewModel(
                services.Entities,
                content: services.EducationContent,
                coach: services.AcademicCoach,
                examAnalytics: services.ExamAnalytics,
                material: services.MaterialStudy,
                history: services.LearningHistory as LearningHistoryService,
                projection: services.LearningProjection,
                externalLearning: services.ExternalLearning,
                materialReview: services.MaterialReview);
            await analytics.LoadAsync();

            Assert.Null(analytics.ErrorMessage);
        }
    }

    [Fact]
    public async Task SorbilCenter_WithCompositionRootServices_LoadsWithoutError()
    {
        var (temp, services) = await CreateAsync();
        using (temp)
        {
            var viewModel = new SorbilCenterViewModel(
                services.Sorbil, services.StudyPlans, services.ExternalLearning);
            await viewModel.LoadAsync();

            Assert.Null(viewModel.ErrorMessage);
        }
    }
}
