using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>Faz 7: Akademik koç sekmesi. Rapor AcademicCoachService'ten deterministik kurallarla gelir.</summary>
public sealed partial class AcademicCoachViewModel : ObservableObject
{
    private readonly AcademicCoachService _coach;

    public AcademicCoachViewModel(AcademicCoachService coach) => _coach = coach;

    public ObservableCollection<CoachCard> Cards { get; } = [];

    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private bool hasLoaded;
    [ObservableProperty] private bool hasEnoughData;
    [ObservableProperty] private string? nextStepSummary;
    [ObservableProperty] private string? errorMessage;

    public bool ShowInsufficientData => HasLoaded && !HasEnoughData;
    public bool HasNextStep => HasLoaded && HasEnoughData && !string.IsNullOrWhiteSpace(NextStepSummary);

    partial void OnIsLoadingChanged(bool value) => OnPropertyChanged(nameof(IsCoachIdle));
    partial void OnHasLoadedChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowInsufficientData));
        OnPropertyChanged(nameof(HasNextStep));
    }
    partial void OnHasEnoughDataChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowInsufficientData));
        OnPropertyChanged(nameof(HasNextStep));
    }
    partial void OnNextStepSummaryChanged(string? value) => OnPropertyChanged(nameof(HasNextStep));

    public bool IsCoachIdle => !IsLoading;

    [RelayCommand(CanExecute = nameof(IsCoachIdle))]
    public async Task LoadAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var report = await _coach.GetReportAsync();
            Cards.Clear();
            foreach (var card in report.Cards) Cards.Add(card);
            HasEnoughData = report.HasEnoughData;
            NextStepSummary = report.HasEnoughData ? report.NextStepSummary : null;
            HasLoaded = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Koç raporu yüklenemedi: " + ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }
}
