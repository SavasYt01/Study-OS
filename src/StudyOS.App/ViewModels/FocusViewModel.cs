using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

public enum FocusPhase
{
    Work,
    ShortBreak,
    LongBreak
}

/// <summary>
/// Pomodoro sayacı. Yalnızca doğal olarak biten çalışma dilimleri study_sessions'a
/// yazılır; molalar ve yarıda bırakılan dilimler kaydedilmez. Odak sayfası aynı
/// zamanda odak odası, alışkanlıklar ve hatırlatıcı merkezinin sekmelerini barındırır.
/// </summary>
public sealed partial class FocusViewModel : ObservableObject
{
    public const int WorkMinutes = 25;
    public const int ShortBreakMinutes = 5;
    public const int LongBreakMinutes = 15;
    public const int PomodorosPerLongBreak = 4;

    private readonly EntityRepository _repository;
    private readonly FocusSessionService _sessions;
    private readonly DispatcherTimer _timer;
    private DateTime? _endsAt;

    // Duraklat/devam et _endsAt'i yeniden kurduğu için çalışma diliminin gerçek
    // başlangıcı ayrıca tutulur. Kayıt süresi ise molaları saymadan tam dilimdir.
    private DateTime? _workStartedAt;

    public FocusViewModel(
        EntityRepository repository,
        FocusSessionService? sessions = null,
        HabitService? habitService = null,
        ReminderService? reminderService = null,
        FocusRoomService? roomService = null)
    {
        _repository = repository;
        _sessions = sessions ?? new FocusSessionService(repository);
        Habits = new HabitsViewModel(habitService ?? new HabitService(repository));
        Reminders = new RemindersViewModel(reminderService ?? new ReminderService(repository));
        _roomService = roomService ?? new FocusRoomService(repository);
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        _timer.Tick += OnTimerTick;
        remainingSeconds = PhaseSeconds(FocusPhase.Work);
    }

    public HabitsViewModel Habits { get; }
    public RemindersViewModel Reminders { get; }
    private readonly FocusRoomService _roomService;

    [ObservableProperty] private FocusPhase phase = FocusPhase.Work;
    [ObservableProperty] private int remainingSeconds;
    [ObservableProperty] private bool isRunning;
    [ObservableProperty] private int completedInCycle;
    [ObservableProperty] private int completedToday;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string activeTab = "focus";
    [ObservableProperty] private FocusRoomState? roomState;
    [ObservableProperty] private string? roomMessage;

    public bool IsFocusTab => ActiveTab == "focus";
    public bool IsHabitsTab => ActiveTab == "habits";
    public bool IsRemindersTab => ActiveTab == "reminders";

    public string TimeLabel => $"{RemainingSeconds / 60:00}:{RemainingSeconds % 60:00}";
    public double ProgressPercent => 100d * (PhaseSeconds(Phase) - RemainingSeconds) / PhaseSeconds(Phase);
    public string PhaseLabel => Phase switch
    {
        FocusPhase.Work => "Odaklanma",
        FocusPhase.ShortBreak => "Kısa mola",
        _ => "Uzun mola"
    };
    public string StartPauseLabel => IsRunning ? "Duraklat" : RemainingSeconds < PhaseSeconds(Phase) ? "Devam et" : "Başlat";
    public string StartPauseGlyph => IsRunning ? "\uE769" : "\uE768";
    public string CycleLabel => $"Döngü: {CompletedInCycle} / {PomodorosPerLongBreak}";
    public bool IsWorkPhase => Phase == FocusPhase.Work;

    public static int PhaseSeconds(FocusPhase phase) => phase switch
    {
        FocusPhase.Work => WorkMinutes * 60,
        FocusPhase.ShortBreak => ShortBreakMinutes * 60,
        _ => LongBreakMinutes * 60
    };

    partial void OnRemainingSecondsChanged(int value)
    {
        OnPropertyChanged(nameof(TimeLabel));
        OnPropertyChanged(nameof(ProgressPercent));
        OnPropertyChanged(nameof(StartPauseLabel));
    }

    partial void OnPhaseChanged(FocusPhase value)
    {
        OnPropertyChanged(nameof(PhaseLabel));
        OnPropertyChanged(nameof(ProgressPercent));
        OnPropertyChanged(nameof(StartPauseLabel));
        OnPropertyChanged(nameof(IsWorkPhase));
    }

    partial void OnIsRunningChanged(bool value)
    {
        OnPropertyChanged(nameof(StartPauseLabel));
        OnPropertyChanged(nameof(StartPauseGlyph));
    }

    partial void OnCompletedInCycleChanged(int value) => OnPropertyChanged(nameof(CycleLabel));

    public async Task LoadAsync()
    {
        try
        {
            CompletedToday = await _sessions.CountTodayAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Odak oturumları okunamadı: {exception.Message}";
            await _repository.LogErrorAsync(exception.ToString(), "FocusViewModel.LoadAsync");
        }
    }

    public async Task LoadRoomAsync()
    {
        try
        {
            RoomState = await _roomService.LoadAsync();
            RoomMessage = null;
        }
        catch (Exception exception)
        {
            RoomMessage = "Odak odası yüklenemedi: " + exception.Message;
            await _repository.LogErrorAsync(exception.ToString(), "FocusViewModel.LoadRoomAsync");
        }
    }

    [RelayCommand]
    private void SwitchTab(string? tab)
    {
        if (string.IsNullOrWhiteSpace(tab)) return;
        ActiveTab = tab;
        OnPropertyChanged(nameof(IsFocusTab));
        OnPropertyChanged(nameof(IsHabitsTab));
        OnPropertyChanged(nameof(IsRemindersTab));
        switch (tab)
        {
            case "habits":
                _ = Habits.LoadAsync();
                break;
            case "reminders":
                _ = Reminders.LoadAsync();
                break;
            default:
                _ = LoadAsync();
                _ = LoadRoomAsync();
                break;
        }
    }

    [RelayCommand]
    private async Task RefreshRoomAsync() => await LoadRoomAsync();

    [RelayCommand]
    private void StartPause()
    {
        if (IsRunning)
        {
            // Duraklatma: gerçek başlangıç damgası korunur.
            _timer.Stop();
            _endsAt = null;
            IsRunning = false;
            return;
        }

        var now = DateTime.Now;
        if (Phase == FocusPhase.Work && _workStartedAt is null)
        {
            _workStartedAt = now;
        }

        _endsAt = now.AddSeconds(RemainingSeconds);
        IsRunning = true;
        _timer.Start();
    }

    [RelayCommand]
    private void Reset()
    {
        Stop();
        RemainingSeconds = PhaseSeconds(Phase);
    }

    [RelayCommand]
    private void Skip()
    {
        Stop();
        MoveToNextPhase(countWork: false);
    }

    [RelayCommand]
    private void SelectPhase(string? key)
    {
        if (!Enum.TryParse<FocusPhase>(key, ignoreCase: true, out var target)) return;
        Stop();
        Phase = target;
        RemainingSeconds = PhaseSeconds(target);
    }

    /// <summary>Saat tabanlı geri sayım; zamanlayıcı gecikse de süre kaymaz.</summary>
    public async Task TickAsync(DateTime now)
    {
        if (!IsRunning || _endsAt is not { } endsAt) return;
        if (_tickInFlight) return; // 250ms tick'i, uzun süren DB işleminin üstüne binmesin
        _tickInFlight = true;
        try
        {
            await TickCoreAsync(now);
        }
        finally
        {
            _tickInFlight = false;
        }
    }

    private bool _tickInFlight;

    private void OnTimerTick(object? sender, EventArgs e) => _ = TickAsync(DateTime.Now);

    private async Task TickCoreAsync(DateTime now)
    {
        if (!IsRunning || _endsAt is not { } endsAt) return;
        var remaining = (int)Math.Ceiling((endsAt - now).TotalSeconds);
        if (remaining > 0)
        {
            RemainingSeconds = remaining;
            return;
        }

        var finishedPhase = Phase;
        var startedAt = _workStartedAt;
        Stop();
        RemainingSeconds = 0;
        if (finishedPhase == FocusPhase.Work)
        {
            try
            {
                // Başlangıç gerçek başlangıçtır; süre tam çalışma dilimidir (molalar hariç).
                var started = startedAt ?? endsAt.AddSeconds(-PhaseSeconds(FocusPhase.Work));
                await _sessions.RecordAsync(started, endsAt, PhaseSeconds(FocusPhase.Work));
                CompletedToday++;
            }
            catch (Exception exception)
            {
                ErrorMessage = $"Pomodoro kaydedilemedi: {exception.Message}";
                await _repository.LogErrorAsync(exception.ToString(), "FocusViewModel.TickAsync");
            }
        }

        MoveToNextPhase(countWork: finishedPhase == FocusPhase.Work);
        System.Media.SystemSounds.Asterisk.Play();
    }

    private void Stop()
    {
        _timer.Stop();
        _endsAt = null;
        IsRunning = false;
        _workStartedAt = null;
    }

    private void MoveToNextPhase(bool countWork)
    {
        if (Phase == FocusPhase.Work)
        {
            if (countWork) CompletedInCycle++;
            Phase = CompletedInCycle >= PomodorosPerLongBreak ? FocusPhase.LongBreak : FocusPhase.ShortBreak;
        }
        else
        {
            if (Phase == FocusPhase.LongBreak) CompletedInCycle = 0;
            Phase = FocusPhase.Work;
        }

        RemainingSeconds = PhaseSeconds(Phase);
    }
}
