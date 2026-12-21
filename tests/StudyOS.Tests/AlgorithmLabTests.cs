using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class AlgorithmLabTests
{
    [Fact]
    public void Catalog_ContainsSevenDataStructuresAndSevenAlgorithms()
    {
        var structures = AlgorithmLabCatalog.All.Count(m => m.Category == "Veri Yapıları");
        var algorithms = AlgorithmLabCatalog.All.Count(m => m.Category == "Algoritmalar");
        Assert.Equal(7, structures);
        Assert.Equal(7, algorithms);
        Assert.All(AlgorithmLabCatalog.All, m =>
        {
            Assert.False(string.IsNullOrWhiteSpace(m.SummaryTr));
            Assert.False(string.IsNullOrWhiteSpace(m.AnalogyTr));
            Assert.False(string.IsNullOrWhiteSpace(m.CSharpCode));
            Assert.False(string.IsNullOrWhiteSpace(m.QuizQuestion));
            Assert.Contains(m.CorrectOption, new[] { "A", "B", "C", "D" });
        });
    }

    [Theory]
    [InlineData("bubble-sort")]
    [InlineData("selection-sort")]
    [InlineData("insertion-sort")]
    [InlineData("merge-sort")]
    [InlineData("quick-sort")]
    public void SortingAlgorithms_ProduceSortedFinalState(string key)
    {
        int[] input = [42, 9, 27, 14, 27, 3];
        int[] expected = [3, 9, 14, 27, 27, 42];

        var steps = AlgorithmStepGenerator.Generate(key, input);

        Assert.True(steps.Count >= 3);
        Assert.Equal(expected, steps[^1].Values);
    }

    [Theory]
    [InlineData("linear-search", 27, true)]
    [InlineData("linear-search", 999, false)]
    [InlineData("binary-search", 27, true)]
    [InlineData("binary-search", 999, false)]
    public void SearchAlgorithms_HandleFoundAndNotFoundTargets(string key, int target, bool shouldFind)
    {
        int[] input = [38, 14, 27, 9, 42, 18];
        var steps = AlgorithmStepGenerator.Generate(key, input, target);

        Assert.NotEmpty(steps);
        if (shouldFind)
        {
            Assert.NotNull(steps[^1].FoundIndex);
            Assert.Equal(target, steps[^1].Values[steps[^1].FoundIndex!.Value]);
        }
        else
        {
            Assert.Null(steps[^1].FoundIndex);
        }
    }

    [Theory]
    [InlineData("array")]
    [InlineData("list")]
    [InlineData("linked-list")]
    [InlineData("stack")]
    [InlineData("queue")]
    [InlineData("hash-table")]
    [InlineData("bst")]
    public void DataStructures_GenerateValidStepSequences(string key)
    {
        var steps = AlgorithmStepGenerator.Generate(key);
        Assert.True(steps.Count >= 3);
        Assert.All(steps, step => Assert.False(string.IsNullOrWhiteSpace(step.Description)));
    }

    [Fact]
    public async Task ViewModel_StepsNavigationAndQuizPersistence_WorkWithoutTouchingLearningSteps()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var stepsBefore = await repository.QueryAsync("SELECT COUNT(*) AS n FROM learning_steps WHERE track='coding';");
        var beforeCount = Convert.ToInt32(stepsBefore[0].Number("n"));

        var codingModule = new ModuleViewModel(ModuleCatalog.All["coding"], repository);
        var viewModel = new SoftwareLabViewModel(
            new SoftwareLabService(repository), codingModule, new SoftwareProjectService(repository),
            new SoftwareRouteService(repository, new SoftwareProjectService(repository)));
        await viewModel.LoadAsync();

        Assert.Null(viewModel.ErrorMessage);
        Assert.Equal(14, viewModel.Modules.Count);

        viewModel.SelectedModule = viewModel.Modules.First(m => m.Definition.Key == "bubble-sort");
        Assert.Equal(0, viewModel.CurrentStepIndex);
        Assert.False(viewModel.CanGoPrevious);

        viewModel.PreviousStepCommand.Execute(null);
        Assert.Equal(0, viewModel.CurrentStepIndex);

        viewModel.NextStepCommand.Execute(null);
        Assert.Equal(1, viewModel.CurrentStepIndex);
        Assert.True(viewModel.CanGoPrevious);

        viewModel.ResetSimulationCommand.Execute(null);
        Assert.Equal(0, viewModel.CurrentStepIndex);

        viewModel.CustomInputText = "50, 10, 30";
        viewModel.ApplyCustomInputCommand.Execute(null);
        Assert.Equal(3, viewModel.VisualCells.Count);

        await viewModel.AnswerQuizCommand.ExecuteAsync(viewModel.SelectedModule.Definition.CorrectOption);
        Assert.Contains("Doğru", viewModel.QuizFeedback, StringComparison.Ordinal);
        Assert.True(viewModel.Modules.First(m => m.Definition.Key == "bubble-sort").Completed);

        var stepsAfter = await repository.QueryAsync("SELECT COUNT(*) AS n FROM learning_steps WHERE track='coding';");
        Assert.Equal(beforeCount, Convert.ToInt32(stepsAfter[0].Number("n")));
    }
}
