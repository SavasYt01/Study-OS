using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyOS.App.Models;

public partial class StudentProfile : ObservableObject
{
    [ObservableProperty] private string displayName = string.Empty;
    [ObservableProperty] private int gradeLevel = 12;
    [ObservableProperty] private string targetProgram = string.Empty;
    [ObservableProperty] private bool scopeSchool = true;
    [ObservableProperty] private bool scopeTyt = true;
    [ObservableProperty] private bool scopeAyt;
    [ObservableProperty] private bool scopeEnglish;
    [ObservableProperty] private bool scopeCoding;
    [ObservableProperty] private string? scoreType;
    [ObservableProperty] private string englishLevel = "A1";
    [ObservableProperty] private string codingGoal = "csharp";
    [ObservableProperty] private int dailyTargetMinutes = 90;
    [ObservableProperty] private DateTime? setupCompletedAt;

    public bool HasAnyScope => ScopeSchool || ScopeTyt || ScopeAyt || ScopeEnglish || ScopeCoding;
}
