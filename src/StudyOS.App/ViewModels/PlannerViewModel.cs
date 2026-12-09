using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Models;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Haftalık görünüm mevcut ModuleViewModel CRUD'unun üzerine kurulur. Takvim
/// satırına tıklamak aynı kaydı düzenleme formuna taşır; ikinci bir CRUD akışı yoktur.
/// </summary>
public sealed partial class PlannerViewModel : ObservableObject
{
    private readonly PlannerService _service;

    public PlannerViewModel(ModuleViewModel module, PlannerService service)
    {
        Module = module;
        _service = service;
        weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Now));
    }

    public ModuleViewModel Module { get; }

    public ObservableCollection<WeekDayModel> Days { get; } = [];
    public ObservableCollection<ReplanSuggestion> Suggestions { get; } = [];

    [ObservableProperty] private DateOnly weekStart;
    [ObservableProperty] private string weekLabel = string.Empty;
    [ObservableProperty] private string weekMessage = string.Empty;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string? replanMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool showPreview;
    [ObservableProperty] private bool hasSuggestions;
    [ObservableProperty] private WeekTaskRow? selectedWeekTask;
    [ObservableProperty] private DurationComparison? durationComparison;

    partial void OnDurationComparisonChanged(DurationComparison? value) => OnPropertyChanged(nameof(HasDurationComparison));

    /// <summary>Süre dengesi satırının görünürlüğü için bool sinyali; BooleanToVisibilityConverter nesne kabul etmez.</summary>
    public bool HasDurationComparison => DurationComparison is not null;
    [ObservableProperty] private string durationMessage = "Bir görev seçtiğinde planlanan ve gerçekleşen süre burada görünür.";

    private long _durationLoadGeneration;
    private Task _durationLoadTask = Task.CompletedTask;

    public bool CanNavigateWeek => !IsBusy;
    public bool CanApplyReplan => !IsBusy && ShowPreview && Suggestions.Any(s => s.CanApply && s.IsSelected);
    public bool CanRejectReplan => !IsBusy && ShowPreview;

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanNavigateWeek));
        PreviousWeekCommand.NotifyCanExecuteChanged();
        NextWeekCommand.NotifyCanExecuteChanged();
        ThisWeekCommand.NotifyCanExecuteChanged();
        PreviewReplanCommand.NotifyCanExecuteChanged();
        RefreshReplanCommands();
    }

    partial void OnShowPreviewChanged(bool value)
    {
        OnPropertyChanged(nameof(CanApplyReplan));
        OnPropertyChanged(nameof(CanRejectReplan));
        ApplyReplanCommand.NotifyCanExecuteChanged();
        RejectReplanCommand.NotifyCanExecuteChanged();
    }

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    [RelayCommand]
    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        SelectedWeekTask = null;
        try
        {
            var week = await _service.LoadWeekAsync(WeekStart, cancellationToken);
            await Module.LoadAsync();
            Days.Clear();
            foreach (var day in week.Days) Days.Add(day);
            WeekLabel = week.RangeLabel;
            WeekMessage = Days.Any(day => day.HasTasks)
                ? string.Empty
                : "Bu hafta için planlanmış görev yok. Çalışma Planım formundan görev ekleyebilirsin.";
        }
        catch (Exception exception)
        {
            ErrorMessage = "Haftalık plan yüklenemedi: " + exception.Message;
            WeekMessage = "Hafta verisi alınamadı; önceki görünüm korundu.";
            await _service.LogErrorAsync(exception.ToString(), "planner.load");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanNavigateWeek))]
    private async Task PreviousWeekAsync()
    {
        InvalidatePreview("Hafta değişti; öneriler yenilenmeli.");
        WeekStart = WeekStart.AddDays(-7);
        await LoadAsync();
    }

    [RelayCommand(CanExecute = nameof(CanNavigateWeek))]
    private async Task NextWeekAsync()
    {
        InvalidatePreview("Hafta değişti; öneriler yenilenmeli.");
        WeekStart = WeekStart.AddDays(7);
        await LoadAsync();
    }

    [RelayCommand(CanExecute = nameof(CanNavigateWeek))]
    private async Task ThisWeekAsync()
    {
        InvalidatePreview("Hafta değişti; öneriler yenilenmeli.");
        WeekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Now));
        await LoadAsync();
    }

    /// <summary>Takvimdeki görev mevcut düzenleme formuna taşınır.</summary>
    [RelayCommand]
    private async Task SelectForEditAsync(WeekTaskRow? task)
    {
        if (task is null) return;
        var item = Module.Items.FirstOrDefault(row => row.Id == task.Id);
        if (item is null)
        {
            // B23: görev modül listesinde görünmüyorsa (ör. arşivli derse bağlı)
            // boş form kullanıcıyı yeni kayıt oluşturmaya yöneltmesin.
            ErrorMessage = "Bu görev düzenleme listesinde görünmüyor (arşivli ders ya da filtre nedeniyle). " +
                           "Düzenlemek için önce görünümü genişletin.";
            return;
        }
        if (!Module.TrySelectItem(item)) return;
        SelectedWeekTask = task;
        await _durationLoadTask;
    }

    partial void OnSelectedWeekTaskChanged(WeekTaskRow? value)
    {
        var generation = ++_durationLoadGeneration;
        if (value is null)
        {
            _durationLoadTask = Task.CompletedTask;
            DurationComparison = null;
            DurationMessage = "Bir görev seçtiğinde planlanan ve gerçekleşen süre burada görünür.";
            return;
        }
        DurationComparison = null;
        DurationMessage = "Seçilen görevin süre bilgisi yükleniyor…";
        _durationLoadTask = LoadDurationAsync(value, generation);
    }

    private async Task LoadDurationAsync(WeekTaskRow task, long generation)
    {
        try
        {
            var comparison = await _service.GetDurationComparisonAsync(task.Id);
            if (generation != _durationLoadGeneration || SelectedWeekTask?.Id != task.Id) return;
            DurationComparison = comparison;
            DurationMessage = comparison.SessionCount == 0
                ? "Bu göreve bağlı tamamlanmış oturum yok; gerçek süre 0 dk."
                : $"{comparison.SessionCount} bağlı oturum; tamamlanmamış oturumlar gerçek süreye dahil edilmez.";
        }
        catch (Exception exception)
        {
            if (generation != _durationLoadGeneration || SelectedWeekTask?.Id != task.Id) return;
            DurationMessage = "Süre karşılaştırması yüklenemedi: " + exception.Message;
            try
            {
                await _service.LogErrorAsync(exception.ToString(), "planner.duration");
            }
            catch
            {
                // The selection display remains informative even if error logging is unavailable.
            }
        }
    }

    /// <summary>Önizleme salt okunur; henüz hiçbir görev tarihi değişmez.</summary>
    [RelayCommand(CanExecute = nameof(CanNavigateWeek))]
    private async Task PreviewReplanAsync()
    {
        if (IsBusy) return;
        InvalidatePreview(null);
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var preview = await _service.BuildReplanPreviewAsync(WeekStart);
            foreach (var oldSuggestion in Suggestions)
                oldSuggestion.PropertyChanged -= OnSuggestionPropertyChanged;
            Suggestions.Clear();
            foreach (var suggestion in preview.Suggestions)
            {
                suggestion.PropertyChanged += OnSuggestionPropertyChanged;
                Suggestions.Add(suggestion);
            }
            HasSuggestions = preview.HasSuggestions;
            ReplanMessage = preview.Message;
            ShowPreview = true;
            RefreshReplanCommands();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Öneri önizlemesi hazırlanamadı: " + exception.Message;
            await _service.LogErrorAsync(exception.ToString(), "planner.preview");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanApplyReplan))]
    private async Task ApplyReplanAsync()
    {
        if (IsBusy) return;
        var approved = Suggestions.Where(s => s.IsSelected).ToList();
        if (approved.Count == 0)
        {
            ReplanMessage = "Hiçbir öneri seçilmedi; görev tarihleri değişmedi.";
            return;
        }
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var changed = await _service.ApplySuggestionsAsync(approved);
            ShowPreview = false;
            foreach (var suggestion in Suggestions)
                suggestion.PropertyChanged -= OnSuggestionPropertyChanged;
            Suggestions.Clear();
            HasSuggestions = false;
            ReplanMessage = changed == 0
                ? "Uygulanabilir öneri yok; görev tarihleri değişmedi."
                : $"{changed} görev onaylanan öneriye göre güncellendi.";
            // Not: IsBusy burada bırakılır çünkü LoadAsync kendi IsBusy korumasıyla
            // erken döner. Çift tetiklemeye karşı ShowPreview/HasSuggestions bayrakları
            // yukarıda temizlendi; Apply/Preview komutları artık canexecute=false.
            IsBusy = false;
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Onaylanan değişiklikler kaydedilemedi; transaction geri alındı: " + exception.Message;
            await _service.LogErrorAsync(exception.ToString(), "planner.apply");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanRejectReplan))]
    private void RejectReplan()
    {
        ShowPreview = false;
        foreach (var suggestion in Suggestions)
            suggestion.PropertyChanged -= OnSuggestionPropertyChanged;
        Suggestions.Clear();
        HasSuggestions = false;
        ReplanMessage = "Öneriler reddedildi; görev tarihleri değişmedi.";
        RefreshReplanCommands();
    }

    private void OnSuggestionPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ReplanSuggestion.IsSelected)) RefreshReplanCommands();
    }

    private void RefreshReplanCommands()
    {
        OnPropertyChanged(nameof(CanApplyReplan));
        OnPropertyChanged(nameof(CanRejectReplan));
        ApplyReplanCommand.NotifyCanExecuteChanged();
        RejectReplanCommand.NotifyCanExecuteChanged();
    }

    private void InvalidatePreview(string? message)
    {
        foreach (var suggestion in Suggestions)
            suggestion.PropertyChanged -= OnSuggestionPropertyChanged;
        Suggestions.Clear();
        HasSuggestions = false;
        ShowPreview = false;
        if (message is not null) ReplanMessage = message;
        RefreshReplanCommands();
    }
}
