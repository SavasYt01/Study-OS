using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 21 (P21-03) — adım adım çözüm koçu.
/// Kabul: ara adım istenir; çözüm baştan verilmez. Çevrimdışıyken sahte AI yok.
/// </summary>
public class Phase21SolutionCoachTests
{
    private const string MultiStepSolution =
        "Önce verilenleri yaz: 3 kalem ve 5 silgi.\n" +
        "Toplamı hesapla: 3 + 5 = 8.\n" +
        "Sonucu cevap alanına yaz: 8.";

    private static LessonExerciseItem SampleExercise(string? solution = MultiStepSolution) =>
        new(1, "ex-coach", "3 kalem + 5 silgi kaç tane?", "Toplama yap.", "8", solution, false);

    // ==================================================== deterministik çekirdek

    [Fact]
    public void FirstRequest_AsksForIntermediateStep_WithoutRevealingSolution()
    {
        var cue = new SolutionCoachService().BuildCue(SampleExercise(), revealLevel: 1);

        Assert.Equal(0, cue.RevealedSteps);
        Assert.Equal(3, cue.TotalSteps);
        Assert.False(cue.IsComplete);
        // Çözüm baştan verilmez: hiçbir adım metni görünmez.
        Assert.DoesNotContain("3 kalem ve 5 silgi", cue.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("8.", cue.Message, StringComparison.Ordinal);
        Assert.Contains("ara adım", cue.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("İpucu: Toplama yap.", cue.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void SubsequentRequests_RevealOneStepAtATime()
    {
        var coach = new SolutionCoachService();
        var exercise = SampleExercise();

        var second = coach.BuildCue(exercise, revealLevel: 2);
        Assert.Equal(1, second.RevealedSteps);
        Assert.False(second.IsComplete);
        Assert.Contains("3 kalem ve 5 silgi", second.Message, StringComparison.Ordinal);
        // Sıradaki adım henüz açılmaz.
        Assert.DoesNotContain("Toplamı hesapla", second.Message, StringComparison.Ordinal);
        Assert.Contains("Sıradaki (2.) adımı sen yaz", second.Message, StringComparison.Ordinal);

        var third = coach.BuildCue(exercise, revealLevel: 3);
        Assert.Equal(2, third.RevealedSteps);
        Assert.False(third.IsComplete);
        Assert.Contains("Toplamı hesapla", third.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("Sonucu cevap alanına yaz", third.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void FinalRequest_RevealsWholeSolution_AndAnswer()
    {
        var cue = new SolutionCoachService().BuildCue(SampleExercise(), revealLevel: 4);

        Assert.Equal(3, cue.RevealedSteps);
        Assert.True(cue.IsComplete);
        Assert.Contains("Sonucu cevap alanına yaz", cue.Message, StringComparison.Ordinal);
        Assert.Contains("Cevabını karşılaştır: 8", cue.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void BeyondFinalLevel_KeepsStable_NoException()
    {
        var coach = new SolutionCoachService();
        var first = coach.BuildCue(SampleExercise(), revealLevel: 99);
        var second = coach.BuildCue(SampleExercise(), revealLevel: 100);

        Assert.True(first.IsComplete);
        Assert.Equal(first.Message, second.Message);
    }

    [Fact]
    public void MissingSolution_ProducesHonestMessage_WithoutFabricatedSteps()
    {
        var cue = new SolutionCoachService().BuildCue(SampleExercise(solution: "  "), revealLevel: 1);

        Assert.True(cue.IsComplete);
        Assert.Equal(0, cue.TotalSteps);
        Assert.Equal(SolutionCoachService.NoSolutionText, cue.Message);
    }

    [Theory]
    [InlineData("Adım 1: topla\nAdım 2: sonucu yaz", 2)]
    [InlineData("İlk ara adım → ara işlem → son cevap", 3)]
    [InlineData("Tek satırlık çözüm", 1)]
    public void SplitSteps_HandlesKnownFormats(string solution, int expectedSteps)
    {
        Assert.Equal(expectedSteps, SolutionCoachService.SplitSteps(solution).Count);
    }

    [Fact]
    public void LooksLikeFullSolution_DetectsLeak_AndIgnoresShortText()
    {
        Assert.True(SolutionCoachService.LooksLikeFullSolution(
            "Çözüm: " + MultiStepSolution, MultiStepSolution));
        Assert.False(SolutionCoachService.LooksLikeFullSolution(
            "İlk adımı sen yaz.", MultiStepSolution));
        // Çok kısa çözüm metni yanlış pozitif üretmez.
        Assert.False(SolutionCoachService.LooksLikeFullSolution("cevap 8", "8"));
    }

    // ==================================================== ExerciseViewModel akışı

    [Fact]
    public async Task ExerciseCoachCommand_ProgressivelyReveals_ThroughCallback()
    {
        var coach = new SolutionCoachService();
        var exercise = SampleExercise();
        var calls = new List<int>();
        var viewModel = new ExerciseViewModel(
            exercise,
            clipboard: new ThrowingClipboardWriter(),
            coach: (item, level) =>
            {
                calls.Add(level);
                return Task.FromResult(coach.BuildCue(item, level).BuildText());
            });

        await viewModel.RequestCoachCommand.ExecuteAsync(null);
        Assert.True(viewModel.HasCoachMessage);
        // İlk istekte çözümün hiçbir adımı açılmaz.
        Assert.DoesNotContain("3 kalem ve 5 silgi", viewModel.CoachMessage, StringComparison.Ordinal);
        Assert.Contains("ara adım", viewModel.CoachMessage, StringComparison.OrdinalIgnoreCase);

        await viewModel.RequestCoachCommand.ExecuteAsync(null);
        Assert.True(viewModel.HasCoachMessage);
        Assert.Contains("3 kalem ve 5 silgi", viewModel.CoachMessage, StringComparison.Ordinal);

        await viewModel.RequestCoachCommand.ExecuteAsync(null);
        await viewModel.RequestCoachCommand.ExecuteAsync(null);
        Assert.Contains("Cevabını karşılaştır: 8", viewModel.CoachMessage, StringComparison.Ordinal);

        Assert.Equal(new[] { 1, 2, 3, 4 }, calls);
        Assert.False(viewModel.IsCoachBusy);
    }

    [Fact]
    public async Task ExerciseCoachCommand_WithoutCoach_ShowsHonestMessage()
    {
        var viewModel = new ExerciseViewModel(
            SampleExercise(), clipboard: new ThrowingClipboardWriter());

        await viewModel.RequestCoachCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasCoachMessage);
        Assert.Contains("kullanılamıyor", viewModel.CoachMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExerciseCoachCommand_CallbackFailure_ReportsWithoutCrashing()
    {
        var viewModel = new ExerciseViewModel(
            SampleExercise(),
            clipboard: new ThrowingClipboardWriter(),
            coach: (_, _) => throw new InvalidOperationException("sahte hata"));

        await viewModel.RequestCoachCommand.ExecuteAsync(null);

        Assert.True(viewModel.HasCoachMessage);
        Assert.Contains("üretilemedi", viewModel.CoachMessage, StringComparison.Ordinal);
        Assert.False(viewModel.IsCoachBusy);
    }

    // ==================================================== ortak orchestrator

    [Fact]
    public async Task Orchestrator_OfflineProvider_ReturnsNull_NoFakeAi()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var orchestrator = new TutorOrchestrator(
            repository, new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(new OfflineTutorProvider())));

        var hint = await orchestrator.CoachExerciseAsync(
            "tyt-matematik", SampleExercise(), revealLevel: 2, preferredProvider: OfflineTutorProvider.KindName);

        Assert.Null(hint);
    }

    [Fact]
    public async Task Orchestrator_FakeLlm_ReturnsNextStepHint()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var fake = new FakeChatProvider("İlk olarak grupları say: kaç kalem var?");
        var orchestrator = new TutorOrchestrator(
            repository, new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));

        var hint = await orchestrator.CoachExerciseAsync(
            "tyt-matematik", SampleExercise(), revealLevel: 1, preferredProvider: ExternalTutorProvider.KindName);

        Assert.NotNull(hint);
        Assert.Equal(ExternalTutorProvider.KindName, hint!.ProviderKind);
        Assert.Equal("İlk olarak grupları say: kaç kalem var?", hint.Hint);
        Assert.Equal(1, fake.ChatCalls);
    }

    [Fact]
    public async Task Orchestrator_LlmGivingFullSolution_IsRejected()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var fake = new FakeChatProvider("Çözüm:\n" + MultiStepSolution);
        var orchestrator = new TutorOrchestrator(
            repository, new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(fake)));

        var hint = await orchestrator.CoachExerciseAsync(
            "tyt-matematik", SampleExercise(), revealLevel: 1, preferredProvider: ExternalTutorProvider.KindName);

        // Çözüm baştan verilirse yanıt reddedilir; deterministik koç akışı kalır.
        Assert.Null(hint);
    }

    [Fact]
    public async Task LearningHub_CoachFlow_UsesDeterministicCore_WhenProviderOffline()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        var content = new EducationContentService(repository);
        var viewModel = new LearningHubViewModel(content, repository);

        await viewModel.LoadAsync();
        var track = viewModel.Tracks.First(candidate => candidate.Key == "tyt-matematik");
        await viewModel.SelectTrackCommand.ExecuteAsync(track);
        var topic = viewModel.Topics.First(candidate => candidate.TotalExerciseCount > 0);
        await viewModel.SelectTopicCommand.ExecuteAsync(topic);

        var exercise = viewModel.Exercises.First();
        await exercise.RequestCoachCommand.ExecuteAsync(null);

        // Varsayılan sağlayıcı çevrimdışı: deterministik mesaj, sahte AI etiketi yok.
        Assert.True(exercise.HasCoachMessage);
        Assert.DoesNotContain("[Yerel AI]", exercise.CoachMessage, StringComparison.Ordinal);
        Assert.DoesNotContain("[Harici AI]", exercise.CoachMessage, StringComparison.Ordinal);
    }

    /// <summary>Komut dosyası yanıt üreten sahte LLM sağlayıcısı (ağ yok).</summary>
    private sealed class FakeChatProvider(string response) : ITutorChatProvider
    {
        public int ChatCalls { get; private set; }
        public string Kind => ExternalTutorProvider.KindName;

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult((true, "Sahte yerel model hazır."));

        public Task<string> AnswerAsync(string question, StudentContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult(response);

        public Task<(string Text, string Model)> ChatAsync(
            string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ChatCalls++;
            return Task.FromResult((response, "fake-model-1"));
        }
    }

    private sealed class ThrowingClipboardWriter : IClipboardWriter
    {
        public void SetText(string text) => throw new InvalidOperationException("pano yok");
    }
}
