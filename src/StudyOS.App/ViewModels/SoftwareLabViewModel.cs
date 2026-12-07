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
    private readonly DispatcherTimer _timer;
    private IReadOnlyList<AlgorithmStep> _steps = [];
    private string? _activeModuleKey;

    public SoftwareLabViewModel(SoftwareLabService service, ModuleViewModel codingStepsViewModel)
    {
        _service = service;
        CodingSteps = codingStepsViewModel;
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(750) };
        _timer.Tick += (_, _) => OnTimerTick();
    }

    public ModuleViewModel CodingSteps { get; }
    public string Title => "Yazılım ve Algoritma Laboratuvarı";
    public string Description =>
        "Veri yapılarını ve sıralama/arama algoritmalarını adım adım görselleştir, C# kodunu incele ve öğrenme adımlarını takip et.";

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
        }, "Yazılım laboratuvarı yüklenemedi");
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
