using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class LearningPlatformTests
{
    [Fact]
    public async Task GlobalSearch_EmptyQuery_ReturnsNoInventedResults()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var service = new GlobalSearchService(new EntityRepository(temp.Context));

        Assert.Empty(await service.SearchAsync(""));
        Assert.Empty(await service.SearchAsync("   "));
    }

    [Fact]
    public async Task GlobalSearch_FindsRealTopicAndNoteRecords()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var content = new EducationContentService(entities);
        await new EducationContentSeedService(entities).SeedAsync();
        var detail = await content.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(detail);
        await entities.InsertAsync("notes", new Dictionary<string, object?>
        {
            ["title"] = "Global arama doğrulama notu",
            ["body"] = "Bu kayıt yalnızca test verisidir.",
            ["tags"] = "test"
        });
        var service = new GlobalSearchService(entities);

        var topicResults = await service.SearchAsync(detail.Title);
        Assert.Contains(topicResults, result => result.TopicKey == detail.Key && result.Category == "Ders / konu");

        var noteResults = await service.SearchAsync("Global arama doğrulama notu");
        Assert.Contains(noteResults, result => result.Category == "Not" && result.Title == "Global arama doğrulama notu");
    }

    [Fact]
    public async Task CourseCatalog_ExamFilter_UsesOnlyMatchingRealTracks()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await new EducationContentSeedService(entities).SeedAsync();
        var viewModel = new CourseCatalogViewModel(new EducationContentService(entities));
        await viewModel.LoadAsync();

        viewModel.SetExamFilter("TYT");

        Assert.NotEmpty(viewModel.VisibleTracks);
        Assert.All(viewModel.VisibleTracks, track => Assert.Equal("TYT", track.ExamType));
        Assert.NotNull(viewModel.SelectCategoryCommand);
    }
}
