using System.ComponentModel;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class EnglishHubRegressionTests
{
    private static async Task<(TempDatabase Temp, EntityRepository Repository)> CreateRepositoryAsync()
    {
        var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return (temp, new EntityRepository(temp.Context));
    }

    [Fact]
    public async Task Conversation_AcceptedAnswer_CannotBeSubmittedTwice()
    {
        var (temp, repository) = await CreateRepositoryAsync();
        using (temp)
        {
            var skills = new EnglishSkillService(repository);
            var viewModel = new EnglishHubViewModel(
                new VocabularyService(repository), skills: skills, entities: repository);
            viewModel.StartConversationCommand.Execute(null);
            viewModel.ConversationAnswer = "My name is Ali.";

            await viewModel.SubmitConversationAnswerCommand.ExecuteAsync(null);
            Assert.True(viewModel.IsConversationAccepted);
            var firstCount = (await repository.QueryAsync("SELECT COUNT(*) AS n FROM english_skill_events;"))[0].Number("n");

            await viewModel.SubmitConversationAnswerCommand.ExecuteAsync(null);
            var secondCount = (await repository.QueryAsync("SELECT COUNT(*) AS n FROM english_skill_events;"))[0].Number("n");

            Assert.Equal(firstCount, secondCount);
        }
    }

    [Fact]
    public async Task PracticeChoice_IsGradedOnlyOnce()
    {
        var (temp, repository) = await CreateRepositoryAsync();
        using (temp)
        {
            var viewModel = new EnglishHubViewModel(
                new VocabularyService(repository),
                skills: new EnglishSkillService(repository),
                entities: repository);
            await viewModel.LoadAsync();
            viewModel.SelectedStudyMode = EnglishStudyModes.MultipleChoice;
            await viewModel.StartPracticeCommand.ExecuteAsync(null);
            var card = viewModel.CurrentCard;
            Assert.NotNull(card);
            var choice = card.Choices.First();

            await viewModel.SelectChoiceCommand.ExecuteAsync(choice);
            await viewModel.SelectChoiceCommand.ExecuteAsync(choice);

            Assert.True(viewModel.IsAnswerRevealed);
            Assert.Equal(1, viewModel.SessionCompletedCount);
        }
    }

    [Fact]
    public async Task QuizStartAndEnd_NotifyAllDependentProperties()
    {
        var (temp, repository) = await CreateRepositoryAsync();
        using (temp)
        {
            var viewModel = new EnglishHubViewModel(new VocabularyService(repository));
            await viewModel.LoadAsync();
            var changed = new List<string?>();
            viewModel.PropertyChanged += (_, args) => changed.Add(args.PropertyName);

            viewModel.StartQuizCommand.Execute(null);

            Assert.True(viewModel.HasQuizContent);
            Assert.True(viewModel.QuizActive);
            Assert.NotNull(viewModel.CurrentQuiz);
            Assert.Contains(nameof(viewModel.HasQuizContent), changed);
            Assert.Contains(nameof(viewModel.CurrentQuiz), changed);
            Assert.Contains(nameof(viewModel.QuizActive), changed);
            Assert.Contains(nameof(viewModel.QuizFinished), changed);
            Assert.Contains(nameof(viewModel.QuizProgressLabel), changed);

            changed.Clear();
            viewModel.EndQuizCommand.Execute(null);

            Assert.False(viewModel.HasQuizContent);
            Assert.False(viewModel.QuizActive);
            Assert.Null(viewModel.CurrentQuiz);
            Assert.Contains(nameof(viewModel.HasQuizContent), changed);
            Assert.Contains(nameof(viewModel.CurrentQuiz), changed);
            Assert.Contains(nameof(viewModel.QuizProgressLabel), changed);
        }
    }
}
