using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class Phase7SoftwareTests
{
    [Fact]
    public async Task CodeEvaluation_DetectsEmpty_UnbalancedBraces_AndPatternChecks()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var evaluator = new CodeEvaluationService(repository);

        var empty = await evaluator.EvaluateAsync("hesap-makinesi:hm-1", "   ");
        Assert.False(empty.Passed);
        Assert.Equal("error", empty.Status);

        var unbalanced = await evaluator.EvaluateAsync("hesap-makinesi:hm-1", "static double Topla(double a, double b) { return a + b;");
        Assert.False(unbalanced.Passed);
        Assert.Equal("error", unbalanced.Status);

        // String içindeki süslü parantez yanlışlıkla dengesiz sayılmamalı.
        var passing = await evaluator.EvaluateAsync(
            "hesap-makinesi:hm-1",
            """
            static double Topla(double a, double b)
            {
                string bilgi = "{örnek}";
                return a + b;
            }
            """);
        Assert.True(passing.Passed);
        Assert.Equal("passed", passing.Status);
        Assert.Equal(1.0, passing.Score);

        var failing = await evaluator.EvaluateAsync(
            "hesap-makinesi:hm-1",
            "static void Main() { Console.WriteLine(1); }");
        Assert.False(failing.Passed);
        Assert.Equal("failed", failing.Status);
        Assert.Contains("İpucu", failing.Feedback, StringComparison.Ordinal);

        var attempts = await repository.QueryAsync("SELECT * FROM code_attempts;");
        Assert.Equal(4, attempts.Count);
    }

    [Fact]
    public async Task ProjectService_SubmitsSteps_RecordsLearningActivities_AndSavesManualProgress()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var service = new SoftwareProjectService(repository);

        var projects = await service.ListProjectsAsync();
        Assert.Equal(4, projects.Count);
        Assert.All(projects, p => Assert.Equal(0, p.CompletedSteps));

        var failed = await service.SubmitStepAsync("hesap-makinesi", "hm-1", "int x = 1;");
        Assert.False(failed.StepCompleted);
        Assert.Equal(0, failed.CompletedSteps);

        var passedCode = """
            static double Topla(double a, double b)
            {
                return a + b;
            }
            """;
        var passed = await service.SubmitStepAsync("hesap-makinesi", "hm-1", passedCode);
        Assert.True(passed.StepCompleted);
        Assert.Equal(1, passed.CompletedSteps);
        Assert.Equal(passedCode, await service.GetLastSubmissionCodeAsync("hesap-makinesi", "hm-1"));

        var activities = await repository.QueryAsync(
            "SELECT * FROM learning_activities WHERE source = 'software' AND activity_type = 'project_step';");
        Assert.Equal(2, activities.Count);
        Assert.Equal(1, Convert.ToInt32(activities[1].Number("is_correct")));

        await service.SaveStepProgressAsync("hesap-makinesi", "hm-2", true);
        var stepsAfterManual = await service.GetStepsAsync("hesap-makinesi");
        Assert.True(stepsAfterManual.Single(s => s.Key == "hm-2").IsDone);
    }

    [Fact]
    public async Task SoftwareLabViewModel_ProjectWorkflow_PreservesFeedbackAndAdvancesStep()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var codingModule = new ModuleViewModel(ModuleCatalog.All["coding"], repository);
        var viewModel = new SoftwareLabViewModel(
            new SoftwareLabService(repository), codingModule, new SoftwareProjectService(repository),
            new SoftwareRouteService(repository, new SoftwareProjectService(repository)));

        await viewModel.LoadAsync();
        Assert.Null(viewModel.ErrorMessage);
        Assert.Equal(4, viewModel.Projects.Count);
        Assert.NotNull(viewModel.SelectedProject);
        Assert.NotNull(viewModel.SelectedStep);

        viewModel.SwitchTabCommand.Execute("projects");
        Assert.Equal("projects", viewModel.ActiveTab);

        // Geçerli çözüm gönderildiğinde geri bildirim korunmalı ve sıradaki adıma geçmeli.
        viewModel.ProjectCode = """
            static double Topla(double a, double b)
            {
                return a + b;
            }
            """;
        await viewModel.SubmitProjectStepCommand.ExecuteAsync(null);

        Assert.Null(viewModel.ErrorMessage);
        Assert.NotNull(viewModel.ProjectFeedback);
        Assert.StartsWith("✓ Doğru!", viewModel.ProjectFeedback, StringComparison.Ordinal);
        Assert.True(viewModel.HasProjectEvaluationNote);
        Assert.Equal("hm-2", viewModel.SelectedStep?.Key);

        viewModel.ToggleProjectSolutionCommand.Execute(null);
        Assert.True(viewModel.ShowProjectSolution);
        Assert.False(string.IsNullOrWhiteSpace(viewModel.ProjectSolutionExample));

        viewModel.ProjectCode = "// değişti";
        viewModel.ResetProjectStepCodeCommand.Execute(null);
        Assert.Equal(viewModel.SelectedStep!.StarterCode, viewModel.ProjectCode);
    }
}
