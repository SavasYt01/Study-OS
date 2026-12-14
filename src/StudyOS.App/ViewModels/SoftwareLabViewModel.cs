using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public sealed partial class SoftwareLabViewModel : ObservableObject
{
    private readonly SoftwareLabService _service;
    private readonly SoftwareProjectService _projects;
    private readonly DispatcherTimer _timer;
    private IReadOnlyList<AlgorithmStep> _steps = [];
    private string? _activeModuleKey;
    private string? _activeProjectKey;

    public SoftwareLabViewModel(
        SoftwareLabService service,
        ModuleViewModel codingStepsViewModel,
        SoftwareProjectService projectService)
    {
        _service = service;
        _projects = projectService;
        CodingSteps = codingStepsViewModel;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(750) };
        _timer.Tick += (_, _) => OnTimerTick();
    }

    public ModuleViewModel CodingSteps { get; }
    public string Title => "Yazılım ve Algoritma Laboratuvarı";
    public string Description =>
        "Veri yapılarını ve sıralama/arama algoritmalarını adım adım görselleştir, C# kodunu incele, görev çöz ve proje laboratuvarında uygulamalı ilerle.";

    [ObservableProperty] private string activeTab = "lab";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    public bool CanInteract => !IsBusy;

    [ObservableProperty] private string categoryFilter = "Tümü";
    public IReadOnlyList<string> CategoryOptions { get; } = ["Tümü", "Veri Yapıları", "Algoritmalar"];
    public ObservableCollection<LabModuleSummary> Modules { get; } = [];
    [ObservableProperty] private LabModuleSummary? selectedModule;

    [ObservableProperty] private string customInputText = "38, 14, 27, 9, 42, 18";
    [ObservableProperty] private string customTargetText = "27";
    [ObservableProperty] private string playbackSpeed = "Normal";
    public IReadOnlyList<string> SpeedOptions { get; } = ["Yavaş", "Normal", "Hızlı"];

    [ObservableProperty] private int currentStepIndex;
    [ObservableProperty] private AlgorithmStep? currentStep;
    public ObservableCollection<LabVisualCell> VisualCells { get; } = [];
    [ObservableProperty] private bool isPlaying;
    [ObservableProperty] private bool showPracticeHint;
    [ObservableProperty] private string? quizFeedback;

    // ── Proje Laboratuvarı (Faz 7) ────────────────────────────────────────
    public ObservableCollection<ProjectSummary> Projects { get; } = [];
    [ObservableProperty] private ProjectSummary? selectedProject;
    public ObservableCollection<ProjectStepState> ProjectSteps { get; } = [];
    [ObservableProperty] private ProjectStepState? selectedStep;
    [ObservableProperty] private string projectCode = "";
    [ObservableProperty] private string? projectFeedback;
    [ObservableProperty] private string projectProgressLabel = "";
    [ObservableProperty] private string? projectStatusNote;
    [ObservableProperty] private bool showProjectSolution;

    public string ProjectSummaryLabel => Projects.Count == 0
        ? "Henüz proje yok"
        : $"{Projects.Count(p => p.IsCompleted)} / {Projects.Count} proje tamamlandı";
    public bool HasProjectEvaluationNote => !string.IsNullOrWhiteSpace(ProjectStatusNote);
    public string ProjectSolutionExample => FindCurrentStepDefinition()?.SolutionExample ?? "";

    public string StepCounterLabel => _steps.Count == 0
        ? "Adım 0 / 0"
        : $"Adım {CurrentStepIndex + 1} / {_steps.Count}";
    public string PlayButtonLabel => IsPlaying ? "Duraklat" : "Oynat";
    public bool CanGoPrevious => CurrentStepIndex > 0;
    public bool CanGoNext => CurrentStepIndex + 1 < _steps.Count;
    public bool HasNodeLabels => CurrentStep?.NodeLabels is { Count: > 0 };
    public bool HasPointerNote => !string.IsNullOrWhiteSpace(CurrentStep?.PointerNote);
    public string CompletedSummaryLabel =>
        $"{Modules.Count(m => m.Completed)} / {Modules.Count} modül tamamlandı";

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanInteract));
    partial void OnIsPlayingChanged(bool value) => OnPropertyChanged(nameof(PlayButtonLabel));
    partial void OnCategoryFilterChanged(string value)
    {
        if (Modules.Count > 0) _ = LoadModulesCoreAsync();
    }
    partial void OnPlaybackSpeedChanged(string value)
    {
        _timer.Interval = value switch
        {
            "Yavaş" => TimeSpan.FromMilliseconds(1250),
            "Hızlı" => TimeSpan.FromMilliseconds(350),
            _ => TimeSpan.FromMilliseconds(750)
        };
    }
    partial void OnSelectedModuleChanged(LabModuleSummary? value)
    {
        var newKey = value?.Definition.Key;
        if (string.Equals(_activeModuleKey, newKey, StringComparison.Ordinal))
        {
            return;
        }
        _activeModuleKey = newKey;
        StopPlayback();
        ShowPracticeHint = false;
        QuizFeedback = null;
        if (value is not null)
        {
            RebuildSteps(value.CurrentStep);
        }
    }

    public async Task LoadAsync()
    {
        await RunGuardedAsync(async () =>
        {
            await LoadModulesCoreAsync();
            await CodingSteps.LoadAsync();
            await LoadProjectsCoreAsync();
        }, "Yazılım laboratuvarı yüklenemedi");
    }

    private async Task LoadProjectsCoreAsync()
    {
        var projects = await _projects.ListProjectsAsync();
        var previousKey = SelectedProject?.Definition.Key;
        Projects.Clear();
        foreach (var project in projects) Projects.Add(project);

        SelectedProject = previousKey is not null
            ? Projects.FirstOrDefault(p => p.Definition.Key == previousKey) ?? Projects.FirstOrDefault()
            : Projects.FirstOrDefault();
        OnPropertyChanged(nameof(ProjectSummaryLabel));
        if (SelectedProject is { } selected)
        {
            await LoadProjectStepsCoreAsync(selected);
        }
    }

    partial void OnSelectedProjectChanged(ProjectSummary? value)
    {
        var newKey = value?.Definition.Key;
        if (string.Equals(_activeProjectKey, newKey, StringComparison.Ordinal))
        {
            return;
        }
        _activeProjectKey = newKey;
        ProjectFeedback = null;
        ShowProjectSolution = false;
        if (value is null)
        {
            ProjectSteps.Clear();
            SelectedStep = null;
            ProjectProgressLabel = "";
            return;
        }
        if (!IsBusy)
        {
            _ = RunGuardedAsync(async () => await LoadProjectStepsCoreAsync(value), "Proje adımları yüklenemedi");
        }
    }

    private async Task LoadProjectStepsCoreAsync(ProjectSummary project)
    {
        var steps = await _projects.GetStepsAsync(project.Definition.Key);
        var previousKey = SelectedStep?.Key;
        ProjectSteps.Clear();
        foreach (var step in steps) ProjectSteps.Add(step);

        SelectedStep = previousKey is not null
            ? ProjectSteps.FirstOrDefault(s => s.Key == previousKey)
              ?? ProjectSteps.FirstOrDefault(s => !s.IsDone)
              ?? ProjectSteps.FirstOrDefault()
            : ProjectSteps.FirstOrDefault(s => !s.IsDone) ?? ProjectSteps.FirstOrDefault();
        ProjectProgressLabel = $"{project.CompletedSteps} / {project.Definition.Steps.Count} adım tamamlandı";
    }

    partial void OnSelectedStepChanged(ProjectStepState? value)
    {
        ShowProjectSolution = false;
        OnPropertyChanged(nameof(ProjectSolutionExample));
        if (value is null) return;
        ProjectCode = value.StarterCode;
        if (SelectedProject is { } project)
        {
            _ = LoadLastSubmissionCodeSafeAsync(project.Definition.Key, value.Key, value.StarterCode);
        }
    }

    private async Task LoadLastSubmissionCodeSafeAsync(string projectKey, string stepKey, string fallbackStarter)
    {
        try
        {
            var latest = await _projects.GetLastSubmissionCodeAsync(projectKey, stepKey);
            if (!string.IsNullOrWhiteSpace(latest) &&
                string.Equals(SelectedProject?.Definition.Key, projectKey, StringComparison.Ordinal) &&
                string.Equals(SelectedStep?.Key, stepKey, StringComparison.Ordinal))
            {
                ProjectCode = latest;
            }
            else if (string.IsNullOrWhiteSpace(ProjectCode))
            {
                ProjectCode = fallbackStarter;
            }
        }
        catch
        {
            // İlk yüklemede gönderim geçmişi okunamazsa başlangıç kodu korunur.
        }
    }

    [RelayCommand]
    private void ResetProjectStepCode()
    {
        if (SelectedStep is null) return;
        ProjectCode = SelectedStep.StarterCode;
        ProjectFeedback = "Başlangıç kodu geri yüklendi.";
    }

    [RelayCommand]
    private void ToggleProjectSolution()
    {
        ShowProjectSolution = !ShowProjectSolution;
        OnPropertyChanged(nameof(ProjectSolutionExample));
    }

    [RelayCommand]
    private Task ToggleProjectStepManualDoneAsync() =>
        RunGuardedAsync(ToggleProjectStepManualDoneCoreAsync, "Adım durumu güncellenemedi");

    private async Task ToggleProjectStepManualDoneCoreAsync()
    {
        if (SelectedProject is null || SelectedStep is null) return;
        var nextDone = !SelectedStep.IsDone;
        await _projects.SaveStepProgressAsync(SelectedProject.Definition.Key, SelectedStep.Key, nextDone);
        ProjectFeedback = nextDone
            ? $"'{SelectedStep.Title}' manuel olarak tamamlandı işaretlendi."
            : $"'{SelectedStep.Title}' tekrar bekliyor olarak işaretlendi.";
        await RefreshCurrentProjectStateAsync();
    }

    private ProjectStepDefinition? FindCurrentStepDefinition()
    {
        if (SelectedProject is null || SelectedStep is null) return null;
        return SelectedProject.Definition.Steps.FirstOrDefault(
            s => string.Equals(s.Key, SelectedStep.Key, StringComparison.OrdinalIgnoreCase));
    }

    private async Task RefreshCurrentProjectStateAsync()
    {
        if (SelectedProject is not { } current) return;
        var refreshed = await _projects.ListProjectsAsync();
        var updated = refreshed.FirstOrDefault(p => p.Definition.Key == current.Definition.Key);
        if (updated is not null)
        {
            var index = Projects.IndexOf(current);
            if (index >= 0) Projects[index] = updated;
            SelectedProject = updated;
        }
        OnPropertyChanged(nameof(ProjectSummaryLabel));
        if (SelectedProject is not null)
        {
            await LoadProjectStepsCoreAsync(SelectedProject);
        }
    }

    [RelayCommand]
    private Task SubmitProjectStepAsync() =>
        RunGuardedAsync(SubmitProjectStepCoreAsync, "Kod gönderimi kaydedilemedi");

    private async Task SubmitProjectStepCoreAsync()
    {
        if (SelectedProject is null || SelectedStep is null)
        {
            ProjectFeedback = "Önce bir proje ve adım seç.";
            return;
        }
        if (string.IsNullOrWhiteSpace(ProjectCode))
        {
            ProjectFeedback = "Kod alanı boş. Başlangıç kodu üzerinde çalış.";
            return;
        }

        var result = await _projects.SubmitStepAsync(
            SelectedProject.Definition.Key, SelectedStep.Key, ProjectCode);

        ProjectFeedback = result.Evaluation.Passed
            ? $"✓ Doğru! {result.Evaluation.Feedback}"
            : $"✗ Henüz tamamlanmadı ({result.Evaluation.PassedCount}/{result.Evaluation.TotalCount}). {result.Evaluation.Feedback}";
        ProjectStatusNote = "Değerlendirme, kodu derlemeden/çalıştırmadan desen kontrolleriyle yapılır; " +
                            "kesin sonucu kendi bilgisayarında derleyerek doğrula.";
        OnPropertyChanged(nameof(HasProjectEvaluationNote));

        await RefreshCurrentProjectStateAsync();

        // Sıradaki tamamlanmamış adıma geç.
        if (SelectedStep?.IsDone == true)
        {
            var nextIncomplete = ProjectSteps.FirstOrDefault(s => !s.IsDone);
            if (nextIncomplete is not null)
            {
                SelectedStep = nextIncomplete;
            }
        }
    }

    private async Task LoadModulesCoreAsync()
    {
        var all = await _service.ListModulesAsync();
        var filtered = CategoryFilter == "Tümü"
            ? all
            : all.Where(m => m.Category == CategoryFilter).ToList();

        var previousKey = SelectedModule?.Definition.Key;
        Modules.Clear();
        foreach (var item in filtered) Modules.Add(item);

        SelectedModule = previousKey is not null
            ? Modules.FirstOrDefault(m => m.Definition.Key == previousKey) ?? Modules.FirstOrDefault()
            : Modules.FirstOrDefault();
        OnPropertyChanged(nameof(CompletedSummaryLabel));
    }

    [RelayCommand]
    private void SwitchTab(string tab)
    {
        if (tab != "lab") StopPlayback();
        ActiveTab = tab;
    }

    [RelayCommand]
    private void ApplyCustomInput()
    {
        if (SelectedModule is null) return;
        StopPlayback();
        RebuildSteps(0);
    }

    [RelayCommand]
    private void NextStep()
    {
        if (CurrentStepIndex + 1 >= _steps.Count) return;
        ApplyStep(CurrentStepIndex + 1);
        _ = PersistStepAsync();
    }

    [RelayCommand]
    private void PreviousStep()
    {
        if (CurrentStepIndex <= 0) return;
        ApplyStep(CurrentStepIndex - 1);
    }

    [RelayCommand]
    private void ResetSimulation()
    {
        StopPlayback();
        ApplyStep(0);
    }

    [RelayCommand]
    private void TogglePlay()
    {
        if (_steps.Count == 0) return;
        if (IsPlaying)
        {
            StopPlayback();
            return;
        }
        if (CurrentStepIndex + 1 >= _steps.Count)
        {
            ApplyStep(0);
        }
        IsPlaying = true;
        _timer.Start();
    }

    [RelayCommand]
    private void RevealPracticeHint() => ShowPracticeHint = !ShowPracticeHint;

    [RelayCommand]
    private void CopyCode()
    {
        if (SelectedModule is null) return;
        try
        {
            Clipboard.SetText(SelectedModule.Definition.CSharpCode);
            StatusMessage = "C# kodu panoya kopyalandı.";
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kod panoya kopyalanamadı: " + ex.Message;
        }
    }

    [RelayCommand]
    private Task AnswerQuizAsync(string? option) =>
        RunGuardedAsync(() => AnswerQuizCoreAsync(option), "Test cevabı kaydedilemedi");

    private async Task AnswerQuizCoreAsync(string? option)
    {
        if (SelectedModule is null || string.IsNullOrWhiteSpace(option)) return;
        var def = SelectedModule.Definition;
        var isCorrect = string.Equals(option.Trim(), def.CorrectOption, StringComparison.OrdinalIgnoreCase);

        await _service.RecordQuizAttemptAsync(def.Key, isCorrect, CurrentStepIndex);
        QuizFeedback = isCorrect
            ? $"Doğru! {def.QuizExplanation}"
            : $"Yanlış (Doğru şık: {def.CorrectOption}). {def.QuizExplanation}";
        await LoadModulesCoreAsync();
    }

    public void StopPlayback()
    {
        _timer.Stop();
        IsPlaying = false;
    }

    private void OnTimerTick()
    {
        if (CurrentStepIndex + 1 < _steps.Count)
        {
            ApplyStep(CurrentStepIndex + 1);
            if (CurrentStepIndex + 1 >= _steps.Count)
            {
                StopPlayback();
                _ = PersistStepAsync();
            }
        }
        else
        {
            StopPlayback();
        }
    }

    private void RebuildSteps(int initialStep)
    {
        if (SelectedModule is null) return;
        var parsedInput = ParseInputArray(CustomInputText);
        var parsedTarget = int.TryParse(CustomTargetText, NumberStyles.Integer, CultureInfo.InvariantCulture, out var t)
            ? t
            : AlgorithmStepGenerator.DefaultTarget;

        _steps = AlgorithmStepGenerator.Generate(SelectedModule.Definition.Key, parsedInput, parsedTarget);
        var clamped = _steps.Count == 0 ? 0 : Math.Clamp(initialStep, 0, _steps.Count - 1);
        ApplyStep(clamped);
    }

    private void ApplyStep(int index)
    {
        if (_steps.Count == 0)
        {
            CurrentStepIndex = 0;
            CurrentStep = null;
            VisualCells.Clear();
            NotifyStepState();
            return;
        }

        CurrentStepIndex = Math.Clamp(index, 0, _steps.Count - 1);
        CurrentStep = _steps[CurrentStepIndex];
        RebuildVisualCells(CurrentStep);
        NotifyStepState();
    }

    private void RebuildVisualCells(AlgorithmStep step)
    {
        VisualCells.Clear();
        if (step.Values.Count == 0) return;

        var maxVal = Math.Max(1, step.Values.Select(Math.Abs).Max());
        var highlighted = new HashSet<int>(step.HighlightedIndices);
        var sorted = new HashSet<int>(step.SortedIndices);

        for (var i = 0; i < step.Values.Count; i++)
        {
            var val = step.Values[i];
            var normalized = Math.Clamp((double)Math.Abs(val) / maxVal, 0.14, 1.0);
            var height = Math.Round(normalized * 120.0, 1);
            var state = step.FoundIndex == i
                ? "found"
                : highlighted.Contains(i)
                    ? "highlight"
                    : sorted.Contains(i)
                        ? "sorted"
                        : "normal";
            var sub = step.NodeLabels is not null && i < step.NodeLabels.Count
                ? step.NodeLabels[i]
                : $"[{i}]";
            VisualCells.Add(new LabVisualCell(i, val.ToString(CultureInfo.InvariantCulture), height, state, sub));
        }
    }

    private void NotifyStepState()
    {
        OnPropertyChanged(nameof(StepCounterLabel));
        OnPropertyChanged(nameof(CanGoPrevious));
        OnPropertyChanged(nameof(CanGoNext));
        OnPropertyChanged(nameof(HasNodeLabels));
        OnPropertyChanged(nameof(HasPointerNote));
    }

    private async Task PersistStepAsync()
    {
        if (SelectedModule is null || _steps.Count == 0) return;
        try
        {
            var reachedEnd = CurrentStepIndex >= _steps.Count - 1;
            await _service.SaveStepProgressAsync(SelectedModule.Definition.Key, CurrentStepIndex, reachedEnd);
        }
        catch
        {
            // Adım kaydı geçici olarak yazılamazsa oynatmayı kesme.
        }
    }

    private static int[]? ParseInputArray(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var numbers = new List<int>();
        foreach (var part in text.Split([',', ' ', ';'], StringSplitOptions.RemoveEmptyEntries))
        {
            if (int.TryParse(part.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var val))
            {
                numbers.Add(Math.Clamp(val, 1, 999));
            }
        }
        return numbers.Count >= 2 ? numbers.Take(12).ToArray() : null;
    }

    private async Task RunGuardedAsync(Func<Task> action, string context)
    {
        if (IsBusy) return;
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            ErrorMessage = context + ": " + ex.Message;
            try { await _service.LogErrorAsync(ex, "softwarelab.command"); }
            catch { }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
