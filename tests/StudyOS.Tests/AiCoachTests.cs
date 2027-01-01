using System;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using StudyOS.App.Services.Integration;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 4 — AI Coach: öğrenci bağlamına haftalık plan verisi, günlük özet ve
/// haftalık değerlendirme intent'leri ve sohbet geçmişi temizleme.
/// </summary>
public class AiCoachTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;
    private readonly StudyPlanService _plans;

    public AiCoachTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _plans = new StudyPlanService(_repository);
    }

    public void Dispose() => _temp.Dispose();

    private static DateOnly CurrentWeekStart() =>
        PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));

    [Fact]
    public async Task StudentContext_IncludesWeeklyPlanSummary_FromWeeklyPlanBlocks()
    {
        var weekStart = CurrentWeekStart();
        var done = await _plans.AddBlockAsync(weekStart, 0, "Matematik tekrarı", "Matematik", "17:00", 30, "");
        await _plans.AddBlockAsync(weekStart, 1, "Kelime çalışması", "İngilizce", "17:00", 20, "");
        await _plans.ToggleDoneAsync(done, isDone: true);

        var service = new StudentContextService(_repository);
        var context = await service.BuildAsync();

        Assert.True(context.HasWeeklyPlan);
        Assert.Equal(2, context.WeeklyTotalBlocks);
        Assert.Equal(1, context.WeeklyDoneBlocks);
        Assert.Equal(50, context.WeeklyPlannedMinutes);
    }

    [Fact]
    public async Task StudentContext_WithoutPlan_ReportsNoWeeklyPlan()
    {
        var service = new StudentContextService(_repository);
        var context = await service.BuildAsync();

        Assert.False(context.HasWeeklyPlan);
        Assert.Equal(0, context.WeeklyTotalBlocks);
    }

    [Fact]
    public async Task OfflineTutor_DailySummary_ReportsPendingReviews()
    {
        var context = new StudentContext(
            PendingReviews: 4, OpenTasks: 1, UnmasteredCards: 6, ContentTopics: 10,
            WeakTopics: ["Kesirler"], MistakeReasons: [], WeeklyTotalBlocks: 0);
        var tutor = new OfflineTutorService();

        var answer = await tutor.AnswerAsync("günlük özet", context);

        Assert.Contains("4", answer);
        Assert.Contains("bekleyen tekrar", answer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OfflineTutor_DailySummary_WithoutData_SaysSoExplicitly()
    {
        var context = new StudentContext(0, 0, 0, 0, [], []);
        var tutor = new OfflineTutorService();

        var answer = await tutor.AnswerAsync("bugün ne yaptım", context);

        Assert.Contains("kayıtlı çalışma verisi yok", answer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OfflineTutor_WeeklyReview_WithoutPlan_SaysNoPlannedBlocks()
    {
        var context = new StudentContext(0, 0, 0, 0, [], []);
        var tutor = new OfflineTutorService();

        var answer = await tutor.AnswerAsync("haftalık değerlendirme", context);

        Assert.Contains("planlı çalışma bloğu yok", answer, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task OfflineTutor_WeeklyReview_WithPlan_ReportsCompletion()
    {
        var context = new StudentContext(
            PendingReviews: 0, OpenTasks: 0, UnmasteredCards: 0, ContentTopics: 0,
            WeakTopics: [], MistakeReasons: [],
            WeeklyPlannedMinutes: 90, WeeklyRecordedMinutes: 30,
            WeeklyTotalBlocks: 3, WeeklyDoneBlocks: 1);
        var tutor = new OfflineTutorService();

        var answer = await tutor.AnswerAsync("haftayı değerlendir", context);

        Assert.Contains("1/3", answer);
        Assert.Contains("planlanan 90 dk", answer);
        Assert.Contains("kaydedilen 30 dk", answer);
    }

    [Fact]
    public async Task ClearHistoryCommand_WithConfirmation_DeletesRowsAndClearsHistory()
    {
        await _repository.InsertAsync("ai_interactions", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["prompt"] = "kesirler nedir?",
            ["response"] = "Kesir, bütünün eş parçalarından birini gösterir."
        });
        var vm = new AiTutorViewModel(_repository, confirmation: new AcceptingDeleteConfirmation());
        await vm.LoadHistoryAsync();
        Assert.Single(vm.History);

        await vm.ClearHistoryCommand.ExecuteAsync(null);

        Assert.Null(vm.ErrorMessage);
        Assert.Empty(vm.History);
        var rows = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM ai_interactions;");
        Assert.Equal(0, Convert.ToInt32(rows[0].Number("n")));
    }

    [Fact]
    public async Task ClearHistoryCommand_WhenDeclined_KeepsHistory()
    {
        await _repository.InsertAsync("ai_interactions", new System.Collections.Generic.Dictionary<string, object?>
        {
            ["prompt"] = "tekrar ne zaman?",
            ["response"] = "Tekrar kuyruğunda kayıt yok."
        });
        var vm = new AiTutorViewModel(_repository, confirmation: new RejectingDeleteConfirmation());
        await vm.LoadHistoryAsync();
        Assert.Single(vm.History);

        await vm.ClearHistoryCommand.ExecuteAsync(null);

        Assert.Null(vm.ErrorMessage);
        Assert.Single(vm.History);
        var rows = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM ai_interactions;");
        Assert.Equal(1, Convert.ToInt32(rows[0].Number("n")));
    }

    [Fact]
    public async Task ClearHistoryCommand_WithEmptyHistory_DoesNotConfirmOrDelete()
    {
        var vm = new AiTutorViewModel(_repository, confirmation: new AcceptingDeleteConfirmation());
        await vm.ClearHistoryCommand.ExecuteAsync(null);

        // Onay akışı hiç çalıştırılmadan kullanıcı bilgilendirilir.
        Assert.Contains("Silinecek", vm.ProviderStatusMessage, StringComparison.OrdinalIgnoreCase);
        var rows = await _repository.QueryAsync("SELECT COUNT(*) AS n FROM ai_interactions;");
        Assert.Equal(0, Convert.ToInt32(rows[0].Number("n")));
    }

    [Fact]
    public async Task Ask_UsesCurrentProviderSelection_NotStoredPreference()
    {
        await AiSettingsStore.SetAsync(
            _repository, AiSettingsStore.ProviderKey, GroqTutorProvider.KindName);
        var requestedKinds = new List<string>();
        var manager = new AiProviderManager(kind =>
        {
            requestedKinds.Add(kind);
            return Task.FromResult<IAiTutorProvider>(new OfflineTutorProvider());
        });
        var viewModel = new AiTutorViewModel(_repository, manager: manager);
        viewModel.SelectedProvider = "Harici sağlayıcı";
        viewModel.Prompt = "Sağlayıcı seçimi testi";

        await viewModel.AskCommand.ExecuteAsync(null);

        Assert.Null(viewModel.ErrorMessage);
        Assert.Contains(ExternalTutorProvider.KindName, requestedKinds);
        // Kayıtlı tercih (Groq) değil, ekrandaki seçim kullanılır.
        Assert.DoesNotContain(GroqTutorProvider.KindName, requestedKinds);
    }

    private sealed class AcceptingDeleteConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => true;
    }

    private sealed class RejectingDeleteConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => false;
    }
}
