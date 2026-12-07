using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Uygulama içi hatırlatma merkezi: şu an due olanlar üstte; erteleme ve
/// tamamlatma listede. Sistem başlangıcına ekleme veya overlay yapılmaz.
/// </summary>
public sealed partial class RemindersViewModel : ObservableObject
{
    private readonly ReminderService _service;

    public RemindersViewModel(ReminderService service)
    {
        _service = service;
        NewScheduleKinds = ReminderScheduleKinds.All;
        NewPriorities = ReminderPriorities.All;
    }

    public IReadOnlyList<string> NewScheduleKinds { get; }
    public IReadOnlyList<string> NewPriorities { get; }

    public ObservableCollection<Reminder> DueReminders { get; } = [];
    public ObservableCollection<Reminder> UpcomingReminders { get; } = [];

    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? statusMessage;
    [ObservableProperty] private string newTitle = "";
    [ObservableProperty] private string newDescription = "";
    [ObservableProperty] private string newScheduleKind = ReminderScheduleKinds.Once;
    [ObservableProperty] private string newRemindAt = "20:00";
    [ObservableProperty] private string newPriority = ReminderPriorities.Normal;
    [ObservableProperty] private bool isMonday = true;
    [ObservableProperty] private bool isTuesday;
    [ObservableProperty] private bool isWednesday;
    [ObservableProperty] private bool isThursday;
    [ObservableProperty] private bool isFriday;
    [ObservableProperty] private bool isSaturday;
    [ObservableProperty] private bool isSunday;

    public bool IsDaySelectionVisible => NewScheduleKind is ReminderScheduleKinds.Weekly or ReminderScheduleKinds.SpecificDays;
    public bool HasDue => DueReminders.Count > 0;
    public bool CanAdd => !IsBusy && !string.IsNullOrWhiteSpace(NewTitle);

    partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnNewTitleChanged(string value) => OnPropertyChanged(nameof(CanAdd));
    partial void OnNewScheduleKindChanged(string value) => OnPropertyChanged(nameof(IsDaySelectionVisible));
    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var now = DateTime.Now;
            var all = await _service.ListAsync();
            var dueIds = (await _service.GetDueNowAsync(now)).Select(r => r.Id).ToHashSet();

            DueReminders.Clear();
            UpcomingReminders.Clear();
            foreach (var reminder in all)
            {
                if (dueIds.Contains(reminder.Id)) DueReminders.Add(reminder);
                else UpcomingReminders.Add(reminder);
            }
            OnPropertyChanged(nameof(HasDue));
        }
        catch (Exception ex)
        {
            ErrorMessage = "Hatırlatmalar yüklenemedi: " + ex.Message;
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

        var draft = new ReminderDraft(
            NewTitle.Trim(),
            string.IsNullOrWhiteSpace(NewDescription) ? null : NewDescription.Trim(),
            NewScheduleKind,
            IsDaySelectionVisible ? days : null,
            NewRemindAt.Trim(),
            DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd"),
            null,
            NewPriority);
        try
        {
            await _service.AddAsync(draft);
            NewTitle = "";
            NewDescription = "";
            StatusMessage = "Hatırlatma eklendi.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task AcknowledgeAsync(Reminder? reminder)
    {
        if (reminder is null || IsBusy) return;
        try
        {
            await _service.AcknowledgeAsync(reminder.Id, reminder.ScheduleKind, DateTime.Now);
            StatusMessage = $"“{reminder.Title}” tamamlandı.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task SnoozeAsync(Reminder? reminder)
    {
        if (reminder is null || IsBusy) return;
        try
        {
            await _service.SnoozeAsync(reminder.Id, DateTime.Now, 10);
            StatusMessage = $"“{reminder.Title}” 10 dakika ertelendi.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private async Task DeactivateAsync(Reminder? reminder)
    {
        if (reminder is null || IsBusy) return;
        try
        {
            await _service.SetActiveAsync(reminder.Id, false);
            StatusMessage = $"“{reminder.Title}” kapatıldı.";
            await LoadAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }
}
