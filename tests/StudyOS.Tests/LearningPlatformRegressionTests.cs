using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class LearningPlatformRegressionTests
{
    private static async Task<(TempDatabase Temp, EntityRepository Entities, EducationContentService Content)> CreateContentAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        await new EducationContentSeedService(entities).SeedAsync();
        return (temp, entities, new EducationContentService(entities));
    }

    [Fact]
    public async Task StartedFilter_IncludesRealProgressEvenWhenTopicIsNotLearned()
    {
        var (temp, entities, content) = await CreateContentAsync();
        using (temp)
        {
            var track = (await content.GetTracksAsync()).First(item => item.TopicCount > 0);
            var topic = (await content.GetTopicsAsync(track.Key))[0];
            await entities.ExecuteAsync(
                """
                INSERT OR REPLACE INTO topic_progress
                    (topic_key, status, resource_opened, updated_at)
                VALUES ($key, 'in_progress', 1, CURRENT_TIMESTAMP);
                """,
                ("$key", topic.Key));

            var viewModel = new CourseCatalogViewModel(content);
            await viewModel.LoadAsync();
            viewModel.SortOption = "Başladıklarım";

            var visible = viewModel.VisibleTracks.Single(item => item.Key == track.Key);
            Assert.Equal(0, visible.LearnedCount);
            Assert.True(visible.StartedCount > 0);
        }
    }

    [Fact]
    public async Task CatalogTrackChange_LoadsDetailForTheNewTrack()
    {
        var (temp, _, content) = await CreateContentAsync();
        using (temp)
        {
            var viewModel = new CourseCatalogViewModel(content);
            await viewModel.LoadAsync();
            var secondTrack = viewModel.Tracks.First(item =>
                item.Key != viewModel.SelectedTrack?.Key && item.TopicCount > 0);

            await viewModel.SelectTrackCommand.ExecuteAsync(secondTrack);

            Assert.Equal(secondTrack.Key, viewModel.SelectedTrack?.Key);
            Assert.Equal(secondTrack.Key, viewModel.SelectedTopic?.TrackKey);
            Assert.Equal(viewModel.SelectedTopic?.Key, viewModel.Detail?.Key);
        }
    }

    [Fact]
    public async Task MissingPendingTopic_ClearsStaleLessonInsteadOfShowingAnotherTopic()
    {
        var (temp, entities, content) = await CreateContentAsync();
        using (temp)
        {
            var viewModel = new LearningHubViewModel(content, entities);
            await viewModel.LoadAsync();
            Assert.NotNull(viewModel.Detail);

            viewModel.PendingTopicKey = "silinmis-konu-kaydi";
            await viewModel.LoadAsync();

            Assert.Null(viewModel.SelectedTopic);
            Assert.Null(viewModel.Detail);
            Assert.Contains("bulunamadı", viewModel.StatusMessage, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public async Task SearchEmptyState_IsVisibleOnlyAfterACompletedEmptyQuery()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var viewModel = new GlobalSearchViewModel(
            new GlobalSearchService(new EntityRepository(temp.Context)));

        Assert.False(viewModel.ShowEmptyState);
        viewModel.SearchText = "kayıt bulunmayacak metin";
        Assert.False(viewModel.ShowEmptyState);

        await viewModel.SearchAsync();
        Assert.True(viewModel.ShowEmptyState);

        viewModel.SearchText = "yeni sorgu";
        Assert.False(viewModel.ShowEmptyState);
    }

    [Fact]
    public async Task TeachingAnswerStep_SeparatesContinueSubmitAndStopCommands()
    {
        var (temp, entities, content) = await CreateContentAsync();
        using (temp)
        {
            var viewModel = new AiTutorViewModel(entities, content);
            await viewModel.LoadHistoryAsync();
            viewModel.SelectedTeachingTopic = viewModel.TeachingTopics.Single(item => item.Key == "tyt-mat-01");
            await viewModel.StartTeachingCommand.ExecuteAsync(null);

            var guard = 0;
            while (viewModel.IsTeachingActive && !viewModel.TeachingExpectsAnswer && guard++ < 20)
            {
                Assert.True(viewModel.ContinueTeachingCommand.CanExecute(null));
                await viewModel.ContinueTeachingCommand.ExecuteAsync(null);
            }

            Assert.True(viewModel.IsTeachingActive);
            Assert.True(viewModel.TeachingExpectsAnswer);
            Assert.False(viewModel.ContinueTeachingCommand.CanExecute(null));
            Assert.True(viewModel.StopTeachingCommand.CanExecute(null));
            viewModel.Prompt = "Cevabım";
            Assert.True(viewModel.SubmitTeachingAnswerCommand.CanExecute(null));

            await viewModel.StopTeachingCommand.ExecuteAsync(null);
            Assert.False(viewModel.IsTeachingActive);
        }
    }

    [Fact]
    public async Task SameTopicReload_PreservesNoteStepAndAnswerViewModels()
    {
        var (temp, entities, content) = await CreateContentAsync();
        using (temp)
        {
            var viewModel = new LearningHubViewModel(content, entities);
            await viewModel.LoadAsync();
            var detail = await content.GetTopicAsync("tyt-mat-01");
            Assert.NotNull(detail);
            var track = viewModel.Tracks.Single(item => item.Key == detail.TrackKey);
            await viewModel.SelectTrackCommand.ExecuteAsync(track);
            await viewModel.SelectTopicCommand.ExecuteAsync(
                viewModel.Topics.Single(item => item.Key == "tyt-mat-01"));

            viewModel.CurrentStepKey = "example";
            viewModel.Note = "Kaydedilmemiş taslak not";
            var quiz = viewModel.QuizQuestions[0];
            quiz.SelectedChoice = quiz.Choices[0];
            quiz.IsAnswered = true;
            var exercise = viewModel.Exercises[0];
            exercise.UserAnswer = "taslak cevap";

            await viewModel.LoadAsync();

            Assert.Equal("example", viewModel.CurrentStepKey);
            Assert.Equal("Kaydedilmemiş taslak not", viewModel.Note);
            Assert.Same(quiz, viewModel.QuizQuestions[0]);
            Assert.True(viewModel.QuizQuestions[0].IsAnswered);
            Assert.Same(exercise, viewModel.Exercises[0]);
            Assert.Equal("taslak cevap", viewModel.Exercises[0].UserAnswer);
        }
    }
}
