using System.Collections.ObjectModel;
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
    [ObservableProperty] private string durationMessage = "Bir görev seçtiğinde planlanan ve gerçekleşen süre burada görünür.";

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    [RelayCommand]
    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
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

    [RelayCommand]
    private async Task PreviousWeekAsync()
    {
        WeekStart = WeekStart.AddDays(-7);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task NextWeekAsync()
    {
        WeekStart = WeekStart.AddDays(7);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task ThisWeekAsync()
    {
        WeekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Now));
        await LoadAsync();
    }

    /// <summary>Takvimdeki görev mevcut düzenleme formuna taşınır.</summary>
    [RelayCommand]
    private void SelectForEdit(WeekTaskRow? task)
    {
        if (task is null) return;
        SelectedWeekTask = task;
        var item = Module.Items.FirstOrDefault(row => row.Id == task.Id);
        if (item is not null) Module.SelectedItem = item;
    }

    partial void OnSelectedWeekTaskChanged(WeekTaskRow? value)
    {
        if (value is null)
        {
            DurationComparison = null;
            DurationMessage = "Bir görev seçtiğinde planlanan ve gerçekleşen süre burada görünür.";
            return;
        }
        _ = LoadDurationAsync(value);
    }

    private async Task LoadDurationAsync(WeekTaskRow task)
    {
        try
        {
            var comparison = await _service.GetDurationComparisonAsync(task.Id);
            DurationComparison = comparison;
            DurationMessage = comparison.SessionCount == 0
                ? "Bu göreve bağlı tamamlanmış oturum yok; gerçek süre 0 dk."
                : $"{comparison.SessionCount} bağlı oturum; tamamlanmamış oturumlar gerçek süreye dahil edilmez.";
        }
        catch (Exception exception)
        {
            DurationMessage = "Süre karşılaştırması yüklenemedi: " + exception.Message;
            await _service.LogErrorAsync(exception.ToString(), "planner.duration");
        }
    }

    /// <summary>Önizleme salt okunur; henüz hiçbir görev tarihi değişmez.</summary>
    [RelayCommand]
    private async Task PreviewReplanAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var preview = await _service.BuildReplanPreviewAsync(WeekStart);
            Suggestions.Clear();
            foreach (var suggestion in preview.Suggestions) Suggestions.Add(suggestion);
            HasSuggestions = preview.HasSuggestions;
            ReplanMessage = preview.Message;
            ShowPreview = true;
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

    [RelayCommand]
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
            Suggestions.Clear();
            HasSuggestions = false;
            ReplanMessage = changed == 0
                ? "Uygulanabilir öneri yok; görev tarihleri değişmedi."
                : $"{changed} görev onaylanan öneriye göre güncellendi.";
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

    [RelayCommand]
    private void RejectReplan()
    {
        ShowPreview = false;
        Suggestions.Clear();
        HasSuggestions = false;
        ReplanMessage = "Öneriler reddedildi; görev tarihleri değişmedi.";
    }
}
