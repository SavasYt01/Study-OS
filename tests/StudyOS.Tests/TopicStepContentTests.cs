using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class TopicStepContentTests
{
    [Fact]
    public async Task Seed_AddsTenOrderedSteps_AndDoesNotOverwriteExistingStepText()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var seed = new EducationContentSeedService(repository);
        await seed.SeedAsync();

        var service = new EducationContentService(repository);
        var detail = await service.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(detail);
        Assert.Equal(EducationStepContentCatalog.StepKeys, detail.StepContents.Select(step => step.StepKey));
        Assert.Equal(10, detail.StepContents.Count);

        await repository.ExecuteAsync(
            "UPDATE topic_step_contents SET content_text = $text WHERE topic_key = $topic AND step_key = 'concept';",
            ("$text", "Kullanıcı düzenlemesi"), ("$topic", "tyt-mat-01"));
        await seed.SeedAsync();

        detail = await service.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(detail);
        Assert.Equal(10, detail.StepContents.Count);
        Assert.Equal("Kullanıcı düzenlemesi",
            detail.StepContents.Single(step => step.StepKey == "concept").Content);
    }

    [Fact]
    public async Task LearningHub_UsesStoredSteps_AndLegacyFallback()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var service = new EducationContentService(repository);
        var viewModel = new LearningHubViewModel(service, repository);
        await viewModel.LoadAsync();
        await viewModel.SelectTopicCommand.ExecuteAsync(
            viewModel.Topics.Single(topic => topic.Key == "tyt-mat-01"));

        var detail = await service.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(detail);
        viewModel.CurrentStepKey = "concept";
        Assert.Equal(detail.StepContents.Single(step => step.StepKey == "concept").Content,
            viewModel.CurrentStepContent);
        Assert.Equal("Temel kavramlar", viewModel.CurrentStepContentTitle);

        var steps = TeachingContextBuilder.BuildSteps(detail);
        Assert.Equal(detail.StepContents.Single(step => step.StepKey == "concept").Content,
            steps.First(step => step.Kind == TeachingContextBuilder.KindConcept).TeacherContent);
        Assert.Equal(detail.StepContents.Single(step => step.StepKey == "example").Content,
            steps.First(step => step.Kind == TeachingContextBuilder.KindExample).TeacherContent);

        viewModel.CurrentStepKey = "review";
        Assert.Contains("Sonraki tekrar tarihi", viewModel.CurrentStepContent);
        Assert.Contains(detail.Progress.NextReviewLabel, viewModel.CurrentStepContent);

        await viewModel.SelectTopicCommand.ExecuteAsync(
            viewModel.Topics.Single(topic => topic.Key == "tyt-mat-02"));
        var legacy = await service.GetTopicAsync("tyt-mat-02");
        Assert.NotNull(legacy);
        Assert.Empty(legacy.StepContents);
        viewModel.CurrentStepKey = "concept";
        Assert.Contains(legacy.Summary, viewModel.CurrentStepContent);
        Assert.Contains(legacy.Objectives, viewModel.CurrentStepContent);
    }
}
