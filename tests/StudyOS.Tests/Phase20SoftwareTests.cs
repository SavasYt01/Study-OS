using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 20 (Yazılım 2.0) — P20-01 rota/önkoşul, P20-02 kod koçu,
/// P20-03 aşamalı analiz şema/geri bildirimi.
/// Kabul: temel doğrulanmadan ileri ders önerilmez; koç çözümü baştan
/// yazmaz; statik/derleme denetimi çalıştırma diye sunulmaz.
/// </summary>
public sealed class Phase20SoftwareTests
{
    private const string PassingCode = """
        static double Topla(double a, double b)
        {
            return a + b;
        }
        """;

    private static async Task<EntityRepository> CreateSeededRepositoryAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return repository;
    }

    private static ProjectStepDefinition Hm1() =>
        SoftwareProjectCatalog.Find("hesap-makinesi")!.Steps.First(s => s.Key == "hm-1");

    // ── P20-03: şema v36 ve aşama kaydı ─────────────────────────────────

    [Fact]
    public async Task DatabaseSchema_V36_AddsAnalysisStageWithHonestDefault()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        Assert.True(DatabaseSchema.CurrentVersion >= DatabaseSchema.Version36);

        var columns = await repository.QueryAsync("PRAGMA table_info(code_attempts);");
        Assert.Contains(columns, c => string.Equals(c.Text("name"), "analysis_stage", StringComparison.Ordinal));

        // Aşama alanı yazılmazsa dürüst varsayılan 'static' (çalıştırma iddiası yok).
        await repository.ExecuteAsync(
            "INSERT INTO code_attempts (task_key, mode, code, status, output, error, duration_ms) " +
            "VALUES ('v36-test', 'check', '', 'error', '', '', 0);");
        var rows = await repository.QueryAsync(
            "SELECT analysis_stage FROM code_attempts WHERE task_key = 'v36-test';");
        Assert.Single(rows);
        Assert.Equal("static", rows[0].Text("analysis_stage"));
    }

    [Fact]
    public async Task CodeEvaluation_RecordsAnalysisStage_PerStage()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var evaluator = new CodeEvaluationService(repository);

        // Boş kod: statik aşama.
        var empty = await evaluator.EvaluateAsync("hesap-makinesi:hm-1", "   ");
        Assert.False(empty.Passed);
        Assert.Equal("static", empty.AnalysisStage);

        // Dengeli parantezli sözdizimi hatası: syntax aşaması.
        var syntax = await evaluator.EvaluateAsync("hesap-makinesi:hm-1", "int x = ;");
        Assert.Equal("failed", syntax.Status);
        Assert.Equal("syntax", syntax.AnalysisStage);

        // Sözdizimi geçerli, tanımsız sembol: compile aşaması (Emit/çalıştırma yok).
        var compile = await evaluator.EvaluateAsync("hesap-makinesi:hm-1",
            "static double Topla(double a, double b) { return NoSuchThing; }");
        Assert.Equal("failed", compile.Status);
        Assert.Equal("compile", compile.AnalysisStage);

        // Geçerli çözüm: statik + sözdizimi + derleme denetimi temiz.
        var passing = await evaluator.EvaluateAsync("hesap-makinesi:hm-1", PassingCode);
        Assert.True(passing.Passed);
        Assert.Equal("compile", passing.AnalysisStage);

        // Aşama değeri kalıcı kayıtta da saklanır.
        var rows = await repository.QueryAsync(
            "SELECT status, analysis_stage FROM code_attempts " +
            "WHERE task_key = 'hesap-makinesi:hm-1' ORDER BY id;");
        Assert.Equal(4, rows.Count);
        Assert.Equal("static", rows[0].Text("analysis_stage"));
        Assert.Equal("syntax", rows[1].Text("analysis_stage"));
        Assert.Equal("compile", rows[2].Text("analysis_stage"));
        Assert.Equal("passed", rows[3].Text("status"));
        Assert.Equal("compile", rows[3].Text("analysis_stage"));
    }

    [Fact]
    public async Task CodeEvaluation_BoundaryNotice_NeverClaimsExecution()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var evaluator = new CodeEvaluationService(repository);

        var evaluation = await evaluator.EvaluateAsync("hesap-makinesi:hm-1", PassingCode);
        Assert.True(evaluation.Passed);
        Assert.Contains(CSharpCodeAnalyzer.BoundaryNotice, evaluation.Feedback);
        Assert.Contains("Kod çalıştırılmaz", evaluation.Feedback);
        Assert.DoesNotContain("çalıştırıldı", evaluation.Feedback);
        Assert.DoesNotContain("çıktı üretildi", evaluation.Feedback);

        // Aşama etiketleri dürüsttür: "derlendi/çalıştırıldı" demez.
        Assert.Equal("statik desen kontrolleri", CodeCoachService.StageLabel("static"));
        Assert.Equal("Roslyn sözdizimi", CodeCoachService.StageLabel("syntax"));
        Assert.Equal("Roslyn derleme denetimi", CodeCoachService.StageLabel("compile"));
    }

    // ── P20-01: rota + önkoşul ───────────────────────────────────────────

    [Fact]
    public async Task SoftwareRoute_AdvancedSuggestion_RequiresVerifiedFundamentals()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var route = new SoftwareRouteService(repository, new SoftwareProjectService(repository));

        var fresh = await route.GetStateAsync();
        Assert.True(fresh.Topics.Count > 0);
        Assert.Equal(SoftwareRouteService.TrackKey, fresh.TrackKey);
        Assert.False(fresh.FundamentalsVerified);
        Assert.Null(fresh.AdvancedSuggestion);
        Assert.Contains("Temel doğrulanmadı", fresh.StatusNote);
        Assert.Contains("önerilmiyor", fresh.StatusNote);
        Assert.Contains("kilitli", fresh.StatusNote);
        Assert.True(fresh.LockedRemaining > 0);

        // Sıradaki ders ilk konudur; henüz tamamlanmamıştır ama kilitli değildir.
        Assert.Equal(fresh.Topics[0].Key, fresh.NextLessonKey);
        Assert.False(fresh.Topics[0].IsCompleted);

        // Bütün temel konular "learned" olur → ileri seviye öneri üretilir.
        var topicRows = await repository.QueryAsync(
            "SELECT stable_key FROM content_topics WHERE track_key = $track;",
            ("$track", SoftwareRouteService.TrackKey));
        Assert.True(topicRows.Count > 0);
        foreach (var row in topicRows)
        {
            await repository.ExecuteAsync(
                """
                INSERT INTO topic_progress (topic_key, status, learned_at, updated_at)
                VALUES ($key, 'learned', CURRENT_TIMESTAMP, CURRENT_TIMESTAMP)
                ON CONFLICT(topic_key) DO UPDATE SET
                    status = 'learned',
                    learned_at = CURRENT_TIMESTAMP,
                    updated_at = CURRENT_TIMESTAMP;
                """,
                ("$key", row.Text("stable_key")));
        }

        var verified = await route.GetStateAsync();
        Assert.True(verified.FundamentalsVerified);
        Assert.NotNull(verified.AdvancedSuggestion);
        Assert.Equal(0, verified.LockedRemaining);
        Assert.Null(verified.NextLessonKey);
        Assert.Contains("Temel doğrulandı", verified.StatusNote);
        Assert.Contains(verified.AdvancedSuggestion!, verified.StatusNote);
    }

    [Fact]
    public async Task SoftwareRoute_WithoutContent_DoesNotInventSuggestion()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var route = new SoftwareRouteService(repository, new SoftwareProjectService(repository));

        var state = await route.GetStateAsync();
        Assert.Empty(state.Topics);
        Assert.False(state.FundamentalsVerified);
        Assert.Null(state.NextLessonKey);
        Assert.Null(state.AdvancedSuggestion);
        Assert.Contains("içeriği bulunamadı", state.StatusNote);
    }

    // ── P20-02: kod koçu ─────────────────────────────────────────────────

    [Fact]
    public void CodeCoachHint_DoesNotRevealSolutionOnFirstRequest()
    {
        var step = Hm1();
        var coach = new CodeCoachService();

        var first = coach.BuildHint(step, 1);
        Assert.Equal(0, first.RevealLevel);
        Assert.False(first.IsSolutionOpen);
        Assert.Contains("Önce sen dene", first.Message);
        Assert.False(SolutionCoachService.LooksLikeFullSolution(first.Message, step.SolutionExample));

        var total = SolutionCoachService.SplitSteps(step.SolutionExample).Count;
        Assert.True(total > 1);

        var second = coach.BuildHint(step, 2);
        Assert.Equal(1, second.RevealLevel);
        Assert.False(second.IsSolutionOpen);
        Assert.Contains("Açılan parça", second.Message);

        var open = coach.BuildHint(step, total + 5);
        Assert.Equal(total, open.RevealLevel);
        Assert.True(open.IsSolutionOpen);
        Assert.Contains("tamamı bu", open.Message);
    }

    [Fact]
    public void CodeCoachExplanation_TeachesWithoutWritingSolution()
    {
        var step = Hm1();
        var coach = new CodeCoachService();

        var cue = coach.BuildExplanation(step);
        Assert.Contains("Bu adım ne öğretiyor", cue.Message);
        Assert.Contains("çözüm kodunu baştan yazmıyorum", cue.Message);
        Assert.False(cue.IsSolutionOpen);
        Assert.False(SolutionCoachService.LooksLikeFullSolution(cue.Message, step.SolutionExample));
    }

    [Fact]
    public void CodeCoach_WithAiCue_RejectsSolutionLeakAndStaysHonestOffline()
    {
        var step = Hm1();
        var coach = new CodeCoachService();
        var cue = coach.BuildHint(step, 1);

        // Çözümü baştan veren AI yanıtı reddedilir; dürüst not eklenir.
        var leaked = coach.WithAiCue(cue, step, step.SolutionExample, "Yerel AI");
        Assert.True(leaked.AiRejected);
        Assert.Null(leaked.AiHint);
        Assert.Contains(CodeCoachService.AiRejectedNote, leaked.BuildText());

        // Kısa yönlendirici ipucu eklenir ve kaynağı etiketlenir.
        var ok = coach.WithAiCue(cue, step, "Önce parametrelerin tipini kontrol et.", "Yerel AI");
        Assert.False(ok.AiRejected);
        Assert.Equal("Önce parametrelerin tipini kontrol et.", ok.AiHint);
        Assert.Contains("[Yerel AI]", ok.BuildText());

        // Çevrimdışı (null) cue'u değiştirmez — sahte AI etiketi üretilmez.
        var offline = coach.WithAiCue(cue, step, null, null);
        Assert.False(offline.AiRejected);
        Assert.Null(offline.AiHint);
        Assert.Equal(cue.Message, offline.BuildText());
        Assert.DoesNotContain("[", offline.BuildText());
    }

    [Fact]
    public async Task CodeCoachReview_UsesDryRunAndHonestBoundary()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var projects = new SoftwareProjectService(repository);
        var step = Hm1();

        var before = await repository.QueryAsync("SELECT COUNT(*) AS n FROM code_attempts;");
        var evaluation = await projects.InspectStepAsync("hesap-makinesi", "hm-1", "int x = 1;");
        var after = await repository.QueryAsync("SELECT COUNT(*) AS n FROM code_attempts;");

        // İnceleme deneme kaydı yazmaz (deneme sayısı şişirilmez).
        Assert.Equal(Convert.ToInt32(before[0].Number("n")), Convert.ToInt32(after[0].Number("n")));
        Assert.False(evaluation.Passed);

        var cue = new CodeCoachService().BuildReview(step, evaluation);
        Assert.Contains("İnceleme", cue.Message);
        Assert.Contains($"{evaluation.PassedCount}/{evaluation.TotalCount} kontrol geçti", cue.Message);
        Assert.Contains(CSharpCodeAnalyzer.BoundaryNotice, cue.Message);
        Assert.False(SolutionCoachService.LooksLikeFullSolution(cue.Message, step.SolutionExample));
    }

    // ── P20-01 + P20-02: ViewModel yüzeyi ────────────────────────────────

    [Fact]
    public async Task SoftwareLabViewModel_RouteAndCoach_WorkHonestlyOffline()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var codingModule = new ModuleViewModel(ModuleCatalog.All["coding"], repository);
        var projectService = new SoftwareProjectService(repository);
        var viewModel = new SoftwareLabViewModel(
            new SoftwareLabService(repository),
            codingModule,
            projectService,
            new SoftwareRouteService(repository, projectService),
            repository);

        await viewModel.LoadAsync();
        Assert.Null(viewModel.ErrorMessage);

        // P20-01: temel doğrulanmadan ileri ders önerilmez.
        Assert.Contains("Temel doğrulanmadı", viewModel.RouteStatusNote);
        Assert.False(viewModel.HasRouteAdvancedSuggestion);
        Assert.Null(viewModel.RouteAdvancedSuggestion);
        Assert.False(string.IsNullOrWhiteSpace(viewModel.RouteNextLesson));

        viewModel.SwitchTabCommand.Execute("projects");
        Assert.NotNull(viewModel.SelectedProject);
        Assert.NotNull(viewModel.SelectedStep);

        var step = Hm1();

        // İpucu: çözüm baştan yazılmaz; çevrimdışıyken sahte AI etiketi yoktur.
        await viewModel.AskCodeCoachCommand.ExecuteAsync("hint");
        Assert.Null(viewModel.ErrorMessage);
        Assert.False(string.IsNullOrWhiteSpace(viewModel.ProjectCoachNote));
        Assert.Contains("Önce sen dene", viewModel.ProjectCoachNote);
        Assert.False(SolutionCoachService.LooksLikeFullSolution(viewModel.ProjectCoachNote, step.SolutionExample));
        Assert.DoesNotContain("[Yerel AI]", viewModel.ProjectCoachNote);
        Assert.DoesNotContain("[Harici AI]", viewModel.ProjectCoachNote);

        // İnceleme: deterministik kontrol sonucu + dürüst sınır metni.
        await viewModel.AskCodeCoachCommand.ExecuteAsync("review");
        Assert.Null(viewModel.ErrorMessage);
        Assert.Contains("İnceleme", viewModel.ProjectCoachNote);
        Assert.Contains(CSharpCodeAnalyzer.BoundaryNotice, viewModel.ProjectCoachNote);

        // Çevrimdışı modda AI isteği yapılmadı: hiçbir etkileşim kaydı yok.
        var aiRows = await repository.QueryAsync("SELECT COUNT(*) AS n FROM ai_interactions;");
        Assert.Equal(0, Convert.ToInt32(aiRows[0].Number("n")));
    }
}
