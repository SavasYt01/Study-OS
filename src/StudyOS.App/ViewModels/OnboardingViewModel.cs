using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public enum OnboardingResult { None, Saved, Deferred, Cancelled }

public partial class OnboardingViewModel : ObservableObject
{
    private readonly IStudentProfileRepository _repository;
    private readonly IOnboardingService _onboardingService;

    public OnboardingViewModel(IStudentProfileRepository repository, IOnboardingService onboardingService)
    {
        _repository = repository;
        _onboardingService = onboardingService;

        var timeOptions = new List<TimeSpan>();
        for (var minutes = 6 * 60; minutes <= 23 * 60 + 30; minutes += 30)
        {
            timeOptions.Add(TimeSpan.FromMinutes(minutes));
        }
        TimeOptions = timeOptions;
    }

    public OnboardingResult Result { get; private set; } = OnboardingResult.None;

    public StudentProfile Profile { get; } = new();
    public ObservableCollection<SchoolSlot> SchoolSlots { get; } = [];
    public ObservableCollection<StudyAvailabilitySlot> AvailabilitySlots { get; } = [];

    public IReadOnlyList<LookupItem> Days { get; } =
    [
        new("1", "Pazartesi"), new("2", "Salı"), new("3", "Çarşamba"), new("4", "Perşembe"),
        new("5", "Cuma"), new("6", "Cumartesi"), new("7", "Pazar")
    ];

    public IReadOnlyList<TimeSpan> TimeOptions { get; }

    public IReadOnlyList<LookupItem> Grades { get; } =
    [
        new("9", "9. sınıf"), new("10", "10. sınıf"), new("11", "11. sınıf"), new("12", "12. sınıf")
    ];

    public IReadOnlyList<LookupItem> ScoreTypes { get; } =
    [
        new("sayisal", "Sayısal"), new("sozel", "Sözel"),
        new("esit_agirlik", "Eşit Ağırlık"), new("dil", "Dil")
    ];

    public IReadOnlyList<LookupItem> EnglishLevels { get; } =
    [
        new("A1", "A1 – Başlangıç"), new("A2", "A2 – Temel"), new("B1", "B1 – Orta"),
        new("B2", "B2 – Orta üstü"), new("C1", "C1 – İleri"), new("C2", "C2 – Ustalık")
    ];

    public IReadOnlyList<LookupItem> CodingGoals { get; } =
    [
        new("csharp", "C# temelleri"), new("web", "Web geliştirme"),
        new("mobile", "Mobil geliştirme"), new("game", "Oyun geliştirme"), new("none", "Henüz yok")
    ];

    [ObservableProperty] private int stepIndex = 1;
    [ObservableProperty] private string stepLabel = "1 / 6 · Sınıf ve hedef";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool isStep1Visible = true;
    [ObservableProperty] private bool isStep2Visible;
    [ObservableProperty] private bool isStep3Visible;
    [ObservableProperty] private bool isStep4Visible;
    [ObservableProperty] private bool isStep5Visible;
    [ObservableProperty] private bool isStep6Visible;
    [ObservableProperty] private string summaryText = string.Empty;

    public bool CanGoBack => StepIndex > 1 && !IsBusy;
    public bool CanContinue => !IsBusy;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanContinue));
        NextCommand.NotifyCanExecuteChanged();
        BackCommand.NotifyCanExecuteChanged();
        SaveCommand.NotifyCanExecuteChanged();
        DeferCommand.NotifyCanExecuteChanged();
    }

    private static readonly string[] StepLabels =
    [
        "1 / 6 · Sınıf ve hedef",
        "2 / 6 · Eğitim kapsamı",
        "3 / 6 · İngilizce ve yazılım",
        "4 / 6 · Okul programı",
        "5 / 6 · Uygun çalışma blokları",
        "6 / 6 · Özet ve kaydet"
    ];

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        ErrorMessage = null;
        try
        {
            await LoadCoreAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kurulum bilgileri yüklenemedi: " + ex.Message;
        }
    }

    private async Task LoadCoreAsync(CancellationToken cancellationToken)
    {
        if (!await _repository.HasProfileAsync(cancellationToken))
        {
            return;
        }

        var profile = await _repository.LoadAsync(cancellationToken);
        if (profile is not null)
        {
            Profile.DisplayName = profile.DisplayName;
            Profile.GradeLevel = profile.GradeLevel;
            Profile.TargetProgram = profile.TargetProgram;
            Profile.ScopeSchool = profile.ScopeSchool;
            Profile.ScopeTyt = profile.ScopeTyt;
            Profile.ScopeAyt = profile.ScopeAyt;
            Profile.ScopeEnglish = profile.ScopeEnglish;
            Profile.ScopeCoding = profile.ScopeCoding;
            Profile.ScoreType = profile.ScoreType;
            Profile.EnglishLevel = profile.EnglishLevel;
            Profile.CodingGoal = profile.CodingGoal;
            Profile.DailyTargetMinutes = profile.DailyTargetMinutes;
        }

        var (schoolSlots, availabilitySlots) = await _repository.LoadSlotsAsync(cancellationToken);
        foreach (var slot in schoolSlots) SchoolSlots.Add(slot);
        foreach (var slot in availabilitySlots) AvailabilitySlots.Add(slot);
    }

    [RelayCommand(CanExecute = nameof(CanContinue))]
    private async Task NextAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        if (!ValidateCurrentStep())
        {
            return;
        }

        if (StepIndex == 6)
        {
            await SaveAsync();
            return;
        }

        StepIndex = Math.Min(6, StepIndex + 1);
        UpdateStepState();
    }

    [RelayCommand(CanExecute = nameof(CanGoBack))]
    private void Back()
    {
        ErrorMessage = null;
        StepIndex = Math.Max(1, StepIndex - 1);
        UpdateStepState();
    }

    [RelayCommand(CanExecute = nameof(CanContinue))]
    private async Task SaveAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        var errors = _onboardingService.Validate(Profile, SchoolSlots, AvailabilitySlots);
        if (errors.Count > 0)
        {
            ErrorMessage = string.Join(" ", errors);
            return;
        }

        IsBusy = true;
        try
        {
            await _onboardingService.SaveAsync(Profile, SchoolSlots, AvailabilitySlots);
            Result = OnboardingResult.Saved;
            Completed?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Kurulum kaydedilemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanContinue))]
    private async Task DeferAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            await _repository.SetDeferredAsync(true);
            Result = OnboardingResult.Deferred;
            Deferred?.Invoke();
        }
        catch (Exception ex)
        {
            ErrorMessage = "Erteleme durumu kaydedilemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void AddSchoolSlot() => SchoolSlots.Add(new SchoolSlot());

    [RelayCommand]
    private void RemoveSchoolSlot(SchoolSlot? slot)
    {
        if (slot is not null) SchoolSlots.Remove(slot);
    }

    [RelayCommand]
    private void AddAvailabilitySlot() => AvailabilitySlots.Add(new StudyAvailabilitySlot());

    [RelayCommand]
    private void RemoveAvailabilitySlot(StudyAvailabilitySlot? slot)
    {
        if (slot is not null) AvailabilitySlots.Remove(slot);
    }

    public void MarkCancelled()
    {
        if (Result == OnboardingResult.None)
        {
            Result = OnboardingResult.Cancelled;
        }
    }

    public event Action? Completed;
    public event Action? Deferred;

    private bool ValidateCurrentStep()
    {
        switch (StepIndex)
        {
            case 1:
                if (Profile.GradeLevel is < 9 or > 12)
                {
                    ErrorMessage = "Sınıf 9 ile 12 arasında olmalı.";
                    return false;
                }
                break;
            case 2:
                if (!Profile.HasAnyScope)
                {
                    ErrorMessage = "En az bir öğrenme alanı seçmelisin.";
                    return false;
                }
                if (Profile.ScopeAyt && string.IsNullOrWhiteSpace(Profile.ScoreType))
                {
                    ErrorMessage = "AYT seçildiği için puan türünü belirtmelisin.";
                    return false;
                }
                break;
            case 5:
                if (Profile.DailyTargetMinutes is < 15 or > 480)
                {
                    ErrorMessage = "Günlük hedef süre 15 ile 480 dakika arasında olmalı.";
                    return false;
                }
                break;
        }

        var errors = _onboardingService.Validate(Profile, SchoolSlots, AvailabilitySlots);
        if (errors.Count > 0)
        {
            ErrorMessage = string.Join(" ", errors);
            return false;
        }

        return true;
    }

    private void UpdateStepState()
    {
        StepLabel = StepLabels[StepIndex - 1];
        IsStep1Visible = StepIndex == 1;
        IsStep2Visible = StepIndex == 2;
        IsStep3Visible = StepIndex == 3;
        IsStep4Visible = StepIndex == 4;
        IsStep5Visible = StepIndex == 5;
        IsStep6Visible = StepIndex == 6;
        OnPropertyChanged(nameof(CanGoBack));
        BackCommand.NotifyCanExecuteChanged();
        if (StepIndex == 6)
        {
            SummaryText = BuildSummary();
        }
    }

    private string BuildSummary()
    {
        var scopes = new List<string>();
        if (Profile.ScopeSchool) scopes.Add("Okul");
        if (Profile.ScopeTyt) scopes.Add("TYT");
        if (Profile.ScopeAyt) scopes.Add("AYT");
        if (Profile.ScopeEnglish) scopes.Add("İngilizce");
        if (Profile.ScopeCoding) scopes.Add("Yazılım");

        var score = Profile.ScopeAyt
            ? ScoreTypes.FirstOrDefault(s => s.Value == Profile.ScoreType)?.Label ?? Profile.ScoreType
            : "—";

        return $"Sınıf: {Profile.GradeLevel}   ·   Kapsam: {string.Join(", ", scopes)}\n" +
               $"Puan türü: {score}   ·   İngilizce: {Profile.EnglishLevel}\n" +
               $"Yazılım: {Profile.CodingGoal}   ·   Günlük hedef: {Profile.DailyTargetMinutes} dk\n" +
               $"Okul programı: {SchoolSlots.Count} blok   ·   Uygun çalışma: {AvailabilitySlots.Count} blok";
    }
}
