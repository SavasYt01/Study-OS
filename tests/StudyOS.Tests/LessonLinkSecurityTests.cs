using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class LessonLinkSecurityTests
{
    [Theory]
    [InlineData("http://example.com/kaynak", true)]
    [InlineData("https://example.com/kaynak", true)]
    [InlineData("file:///tmp/kaynak.pdf", false)]
    [InlineData("ftp://example.com/kaynak", false)]
    [InlineData("javascript:alert(1)", false)]
    [InlineData("not-a-valid-url", false)]
    public void EducationLinkOpener_OnlyAllowsHttpAndHttps(string url, bool expected)
    {
        Assert.Equal(expected, EducationLinkOpener.IsAllowedUrl(url));
    }

    [Fact]
    public async Task OpenInternetSource_RejectsInvalidUrlWithoutOpeningIt()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var learning = new LearningHubViewModel(new EducationContentService(repository), repository);
        var viewModel = new LessonViewModel(learning, new AiTutorViewModel(repository));

        viewModel.OpenInternetSourceCommand.Execute("not-a-valid-url");

        Assert.Equal("Yalnızca http/https bağlantıları açılabilir.", viewModel.SourceSearchStatus);
    }
}
