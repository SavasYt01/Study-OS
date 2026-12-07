using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Alışkanlık listesi, bugünü işaretleme, haftalık ızgara ve esnek seri
/// istatistikleri. Seri cezalandırıcı değildir: kaçan gün geçmişi silmez.
/// </summary>
public sealed partial class HabitsViewModel : ObservableObject
{
    private readonly HabitService _service;

    public HabitsViewModel(HabitService service)
    {
        _service = service;
        NewScheduleKinds = HabitScheduleKinds.All;
    }

    public IReadOnlyList<string> NewScheduleKinds { get; }

    public ObservableCollection<HabitWithStats> Habits { get; } = [];

    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    [ObservableProperty] private string newTitle = "";
    [ObservableProperty] private string newDescription = "";
    [ObservableProperty] private string newScheduleKind = HabitScheduleKinds.Daily;
    [ObservableProperty] private bool isMonday = true;
    [ObservableProperty] private bool isTuesday;
    [ObservableProperty] private bool isWednesday;
    [ObservableProperty] private bool isThursday;
    [ObservableProperty] private bool isFriday;
    [ObservableProperty] private bool isSaturday;
    [ObservableProperty] private bool isSunday;
    [ObservableProperty] private bool showArchived;

    public bool IsSpecificDays => NewScheduleKind == HabitScheduleKinds.SpecificDays;
    public bool HasHabits => Habits.Count > 0;
    public bool IsEmpty => Habits.Count == 0;
    public bool CanAdd => !IsBusy && !string.IsNullOrWhiteSpace(NewTitle);

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnNewTitleChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnNewScheduleKindChanged(string value) => OnPropertyChanged(nameof(IsSpecificDays));
    partial void OnShowArchivedChanged(bool value) => _ = LoadAsync();
    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var habits = await _service.LoadWithStatsAsync(today);
            Habits.Clear();
            foreach (var item in habits) Habits.Add(item);
            OnPropertyChanged(nameof(HasHabits));
            OnPropertyChanged(nameof(IsEmpty));
        }
        catch (Exception ex)
        {
            ErrorMessage = "Alışkanlıklar yüklenemedi: " + ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private async Task AddAsync()
    {
        ErrorMessage = null;
        var days = string.Join(",", new[]
        {
            (IsMonday, 1), (IsTuesday, 2), (IsWednesday, 3), (IsThursday, 4),
            (IsFriday, 5), (IsSaturday, 6), (IsSunday, 7)
        }.Where(p => p.Item1).Select(p => p.Item2.ToString()));

        var draft = new HabitDraft(
            NewTitle.Trim(),
            string.IsNullOrWhiteSpace(NewDescription) ? null : NewDescription.Trim(),
            NewScheduleKind,
            IsSpecificDays ? days : null,
            null, null, null);
        try
        {
            await _service.AddAsync(draft);
            NewTitle = "";
            NewDescription = "";
            StatusMessage = "Alışkanlık eklendi.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task ToggleTodayAsync(HabitWithStats? item)
    {
        if (item is null || IsBusy) return;
        ErrorMessage = null;
        try
        {
            var completed = await _service.ToggleCompletionAsync(item.Habit.Id, DateOnly.FromDateTime(DateTime.Now));
            StatusMessage = completed
                ? $"“{item.Habit.Title}” bugün için tamamlandı."
                : $"“{item.Habit.Title}” bugün için geri alındı.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task ArchiveAsync(HabitWithStats? item)
    {
        if (item is null || IsBusy) return;
        try
        {
            await _service.SetActiveAsync(item.Habit.Id, false);
            StatusMessage = $"“{item.Habit.Title}” arşivlendi; geçmiş korunuyor.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task RestoreAsync(HabitWithStats? item)
    {
        if (item is null || IsBusy) return;
        try
        {
            await _service.SetActiveAsync(item.Habit.Id, true);
            StatusMessage = $"“{item.Habit.Title}” geri alındı.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}
