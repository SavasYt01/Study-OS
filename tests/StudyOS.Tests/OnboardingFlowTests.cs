using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public class OnboardingFlowTests
{
    [Fact]
    public async Task StartupDecision_NoProfileAndNotDeferred_ShowsSetup()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);

        Assert.False(await repository.HasProfileAsync());
        Assert.False(await repository.IsDeferredAsync());
    }

    [Fact]
    public async Task DeferFlow_NoProfileButDeferred_OpensMainWithBanner()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);

        await repository.SetDeferredAsync(true);

        Assert.False(await repository.HasProfileAsync());
        Assert.True(await repository.IsDeferredAsync());
    }

    [Fact]
    public async Task SaveFlow_ProfileExistsAndDeferredCleared()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);
        var service = new OnboardingService(repository);

        await repository.SetDeferredAsync(true);
        await service.SaveAsync(CreateProfile(), [], []);

        Assert.True(await repository.HasProfileAsync());
        Assert.False(await repository.IsDeferredAsync());
    }

    [Fact]
    public async Task Validation_ReportsTurkishErrors()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var service = new OnboardingService(CreateRepository(temp));
        var profile = CreateProfile();
        profile.GradeLevel = 8;
        profile.ScopeSchool = false;
        profile.ScopeTyt = false;
        profile.ScopeAyt = false;
        profile.ScopeEnglish = false;
        profile.ScopeCoding = false;

        var errors = service.Validate(profile, [], []);

        Assert.Contains(errors, e => e.Contains("Sınıf 9 ile 12 arasında"));
        Assert.Contains(errors, e => e.Contains("En az bir öğrenme alanı"));
    }

    [Fact]
    public async Task Validation_AytRequiresScoreType()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var service = new OnboardingService(CreateRepository(temp));
        var profile = CreateProfile();
        profile.ScopeAyt = true;
        profile.ScoreType = null;

        var errors = service.Validate(profile, [], []);

        Assert.Contains(errors, e => e.Contains("puan türünü belirtmelisin"));
    }

    [Fact]
    public async Task Validation_RejectsInvalidTimeRange()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var service = new OnboardingService(CreateRepository(temp));
        var slot = new SchoolSlot { StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(9, 0, 0) };

        var errors = service.Validate(CreateProfile(), [slot], []);

        Assert.Contains(errors, e => e.Contains("bitiş saati başlangıçtan sonra olmalı"));
    }

    [Theory]
    [InlineData(false, false, OnboardingResult.Cancelled, true)]
    [InlineData(false, false, OnboardingResult.Deferred, false)]
    [InlineData(false, false, OnboardingResult.Saved, false)]
    [InlineData(false, true, OnboardingResult.Cancelled, false)]
    [InlineData(true, false, OnboardingResult.Cancelled, false)]
    public void StartupExit_OnlyWhenFirstRunWizardIsClosed(
        bool hasProfile, bool deferred, OnboardingResult result, bool expectedExit)
    {
        Assert.Equal(expectedExit,
            OnboardingFlowDecider.ShouldExitAfterOnboarding(hasProfile, deferred, result));
    }

    [Fact]
    public async Task ViewModel_AdvancesStepsAndGoesBack()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var repository = CreateRepository(temp);
        var viewModel = new OnboardingViewModel(repository, new OnboardingService(repository));

        await viewModel.NextCommand.ExecuteAsync(null);
        Assert.Equal(2, viewModel.StepIndex);
        Assert.True(viewModel.IsStep2Visible);

        viewModel.BackCommand.Execute(null);
        Assert.Equal(1, viewModel.StepIndex);
        Assert.True(viewModel.IsStep1Visible);
    }

    [Fact]
    public async Task OnboardingSave_IsLockedWhileSaveIsRunning()
    {
        using var temp = new TempDatabase();
        await InitializeAsync(temp);
        var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var service = new BlockingOnboardingService(gate.Task);
        var viewModel = new OnboardingViewModel(CreateRepository(temp), service);
        PrepareProfileForTest(viewModel);

        var saveTask = viewModel.SaveCommand.ExecuteAsync(null);

        Assert.True(viewModel.IsBusy);
        Assert.False(viewModel.CanContinue);
        await viewModel.SaveCommand.ExecuteAsync(null);
        Assert.Equal(1, service.CallCount);

        gate.SetResult();
        await saveTask;
        Assert.True(viewModel.CanContinue);
    }

    private static void PrepareProfileForTest(OnboardingViewModel viewModel)
    {
        viewModel.Profile.GradeLevel = 12;
        viewModel.Profile.ScopeTyt = true;
        viewModel.Profile.DailyTargetMinutes = 90;
    }

    private sealed class BlockingOnboardingService(Task pending) : IOnboardingService
    {
        public int CallCount { get; private set; }

        public IReadOnlyList<string> Validate(
            StudentProfile profile,
            IReadOnlyList<SchoolSlot> schoolSlots,
            IReadOnlyList<StudyAvailabilitySlot> availabilitySlots) => [];

        public async Task SaveAsync(
            StudentProfile profile,
            IReadOnlyList<SchoolSlot> schoolSlots,
            IReadOnlyList<StudyAvailabilitySlot> availabilitySlots,
            CancellationToken cancellationToken = default)
        {
            CallCount++;
            await pending.WaitAsync(cancellationToken);
        }
    }

    private static StudentProfile CreateProfile() => new()
    {
        GradeLevel = 12,
        ScopeSchool = true,
        ScopeTyt = true,
        EnglishLevel = "A1",
        CodingGoal = "csharp",
        DailyTargetMinutes = 90
    };

    private static StudentProfileRepository CreateRepository(TempDatabase temp) => new(temp.Context);

    private static Task InitializeAsync(TempDatabase temp) =>
        DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
}
