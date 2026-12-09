using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;

namespace StudyOS.App.ViewModels;

/// <summary>Bir güne ait plan bloğu satırı (UI modeli).</summary>
public partial class PlanBlockRow : ObservableObject
{
    public long Id { get; init; }
    public int DayOffset { get; init; }
    public string Title { get; init; } = "";
    public string Category { get; init; } = "";
    public string? StartTime { get; init; }
    public int? DurationMinutes { get; init; }
    public string Note { get; init; } = "";
    public int SortOrder { get; init; }

    [ObservableProperty] private bool isDone;
    [ObservableProperty] private bool isTimerRunning;

    public string TimeLabel => StartTime is null ? "" : StartTime;
    public string DurationLabel => DurationMinutes is null ? "" : $"{DurationMinutes} dk";
    public bool HasNote => !string.IsNullOrWhiteSpace(Note);
    public bool HasTime => StartTime is not null;
    public string TimerLabel => IsTimerRunning ? "Durdur" : "Başlat";
    public string TimerGlyph => IsTimerRunning ? "\uE769" : "\uE768"; // Pause / Play

    partial void OnIsDoneChanged(bool value)
    {
        OnPropertyChanged(nameof(DoneTextOpacity));
        OnPropertyChanged(nameof(DoneTitle));
    }

    partial void OnIsTimerRunningChanged(bool value)
    {
        OnPropertyChanged(nameof(TimerLabel));
        OnPropertyChanged(nameof(TimerGlyph));
    }

    public double DoneTextOpacity => IsDone ? 0.45 : 1.0;
    public string DoneTitle => IsDone ? "Tamamlandı — geri al" : "Tamamlandı olarak işaretle";
}

/// <summary>Bir günün kart modeli.</summary>
public partial class PlanDayViewModel : ObservableObject
{
    public int DayOffset { get; init; }
    public string DayName { get; init; } = "";
    public string DateLabel { get; init; } = "";
    public bool IsToday { get; init; }

    public ObservableCollection<PlanBlockRow> Blocks { get; } = [];

    public int DoneCount => Blocks.Count(b => b.IsDone);
    public int PlannedMinutes => Blocks.Where(b => !b.IsDone).Sum(b => b.DurationMinutes ?? 0);
    public string SummaryLabel
    {
        get
        {
            if (Blocks.Count == 0) return "Plan yok";
            var remaining = Blocks.Count - DoneCount;
            return remaining == 0
                ? "Hepsi tamamlandı"
                : $"{remaining} blok kaldı · {PlannedMinutes} dk";
        }
    }

    public void RefreshSummary()
    {
        OnPropertyChanged(nameof(DoneCount));
        OnPropertyChanged(nameof(PlannedMinutes));
        OnPropertyChanged(nameof(SummaryLabel));
    }
}

/// <summary>
/// Haftalık Plan sayfası: gün bazlı, serbest ve özelleştirilebilir çalışma
/// blokları. Todo listesi mantığında çalışır; Planner'daki tarihli görevlerden
/// bağımsız bir "ne yapacağım" şablonu sunar.
/// </summary>
public partial class PlanViewModel : ObservableObject
{
    private readonly StudyPlanService _service;
    private readonly ExportService _export;

    [ObservableProperty] private DateOnly weekStart;
    [ObservableProperty] private string weekLabel = "";
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private string statusMessage = "";

    // Düzenleme formu
    [ObservableProperty] private bool hasEditor;
    [ObservableProperty] private long editingId;
    [ObservableProperty] private int editingDayOffset;
    [ObservableProperty] private string editingDayLabel = "";
    [ObservableProperty] private string editingTitle = "";
    [ObservableProperty] private string editingCategory = "Matematik";
    [ObservableProperty] private string editingStartTime = "";
    [ObservableProperty] private string editingDuration = "";
    [ObservableProperty] private string editingNote = "";
    [ObservableProperty] private long? activeTimerBlockId;
    [ObservableProperty] private string weekSummaryLabel = "";
    [ObservableProperty] private ObservableCollection<string> templateNames = [];
    [ObservableProperty] private string? selectedTemplateName;
    [ObservableProperty] private string newTemplateName = "";

    public ObservableCollection<string> CategoryOptions { get; } = new(StudyPlanService.Categories);
    public ObservableCollection<PlanDayViewModel> Days { get; } = [];
    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public PlanViewModel(EntityRepository entities)
    {
        _service = new StudyPlanService(entities);
        _export = new ExportService(entities);
        WeekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));
    }

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        if (IsBusy) return;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            WeekLabel = $"{WeekStart:dd MMMM} – {WeekStart.AddDays(6):dd MMMM yyyy}";
            var blocks = await _service.LoadWeekAsync(WeekStart, cancellationToken);
            var today = DateOnly.FromDateTime(DateTime.Today);

            Days.Clear();
            for (var offset = 0; offset < 7; offset++)
            {
                var date = WeekStart.AddDays(offset);
                var day = new PlanDayViewModel
                {
                    DayOffset = offset,
                    DayName = date.ToString("dddd", new CultureInfo("tr-TR")),
                    DateLabel = date.ToString("dd MMMM", new CultureInfo("tr-TR")),
                    IsToday = date == today
                };
                foreach (var block in blocks.Where(b => b.DayOffset == offset))
                {
                    day.Blocks.Add(ToRow(block));
                }
                day.Blocks.CollectionChanged += (_, _) => day.RefreshSummary();
                day.RefreshSummary();
                Days.Add(day);
            }

            // Açık blok sayaçlarını işaretle (uygulama yeniden açıldığında da doğru).
            var openNotes = await _service.LoadOpenBlockSessionsAsync(cancellationToken);
            ActiveTimerBlockId = null;
            foreach (var row in Days.SelectMany(d => d.Blocks))
            {
                row.IsTimerRunning = openNotes.Contains(row.Id);
                if (row.IsTimerRunning) ActiveTimerBlockId = row.Id;
            }

            var summary = await _service.GetWeekSummaryAsync(WeekStart, cancellationToken);
            WeekSummaryLabel = summary.Label;

            TemplateNames = new ObservableCollection<string>(await _service.ListTemplatesAsync(cancellationToken));
            if (SelectedTemplateName is not null && !TemplateNames.Contains(SelectedTemplateName))
            {
                SelectedTemplateName = null;
            }
        }
        catch (Exception exception)
        {
            ErrorMessage = "Haftalık plan yüklenemedi: " + exception.Message;
            try { await _service.LogErrorAsync(exception.ToString(), "plan.load"); } catch { /* sessiz */ }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private static PlanBlockRow ToRow(StudyPlanService.PlanBlock block) => new()
    {
        Id = block.Id,
        DayOffset = block.DayOffset,
        Title = block.Title,
        Category = block.Category,
        StartTime = block.StartTime,
        DurationMinutes = block.DurationMinutes,
        Note = block.Note,
        IsDone = block.IsDone,
        SortOrder = block.SortOrder
    };

    [RelayCommand]
    private async Task PreviousWeekAsync()
    {
        WeekStart = WeekStart.AddDays(-7);
        await LoadAsync();
    }

    /// <summary>Güncel haftanın planını isimli şablon olarak kaydeder (aynı isim üzerine yazar).</summary>
    [RelayCommand]
    private async Task SaveTemplateAsync()
    {
        var name = string.IsNullOrWhiteSpace(NewTemplateName) ? SelectedTemplateName : NewTemplateName;
        if (string.IsNullOrWhiteSpace(name))
        {
            ErrorMessage = "Şablon adı yaz veya listeden seç.";
            return;
        }

        try
        {
            await _service.SaveTemplateAsync(WeekStart, name);
            StatusMessage = $"'{name.Trim()}' şablonu kaydedildi.";
            NewTemplateName = "";
            ErrorMessage = null;
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Şablon kaydedilemedi: " + exception.Message;
        }
    }

    /// <summary>Seçili şablonu bu haftaya uygular (hafta boş olmalı).</summary>
    [RelayCommand]
    private async Task ApplyTemplateAsync()
    {
        if (string.IsNullOrWhiteSpace(SelectedTemplateName))
        {
            ErrorMessage = "Uygulanacak şablonu listeden seç.";
            return;
        }

        try
        {
            var applied = await _service.ApplyTemplateAsync(SelectedTemplateName, WeekStart);
            StatusMessage = $"{applied} blok şablondan uygulandı.";
            ErrorMessage = null;
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Şablon uygulanamadı: " + exception.Message;
        }
    }

    /// <summary>Güncel haftanın planını Markdown olarak Belgeler\StudyOS'a aktarır.</summary>
    [RelayCommand]
    private async Task ExportMarkdownAsync()
    {
        try
        {
            var blocks = await _service.LoadWeekAsync(WeekStart);
            var path = await _export.ExportWeeklyPlanAsync(WeekStart, blocks);
            StatusMessage = $"Markdown kaydedildi: {path}";
        }
        catch (Exception exception)
        {
            ErrorMessage = "Dışa aktarma başarısız: " + exception.Message;
            await _service.LogErrorAsync(exception.ToString(), "PlanViewModel.ExportMarkdownAsync");
        }
    }

    [RelayCommand]
    private async Task NextWeekAsync()
    {
        WeekStart = WeekStart.AddDays(7);
        await LoadAsync();
    }

    [RelayCommand]
    private async Task CurrentWeekAsync()
    {
        WeekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Today));
        await LoadAsync();
    }

    /// <summary>Klavye kısayolu (Ctrl+N): bugüne yeni blok ekler.</summary>
    public void StartNewBlockToday()
    {
        StartNewBlock(((int)DateTime.Today.DayOfWeek + 6) % 7);
    }

    [RelayCommand]
    private void StartNewBlock(int dayOffset)
    {
        var day = Days.FirstOrDefault(d => d.DayOffset == dayOffset);
        if (day is null) return;
        EditingId = 0;
        EditingDayOffset = dayOffset;
        EditingDayLabel = day.DayName;
        EditingTitle = "";
        EditingCategory = "Matematik";
        EditingStartTime = "";
        EditingDuration = "";
        EditingNote = "";
        HasEditor = true;
    }

    [RelayCommand]
    private void EditBlock(PlanBlockRow block)
    {
        EditingId = block.Id;
        EditingDayOffset = block.DayOffset;
        var day = Days.FirstOrDefault(d => d.DayOffset == block.DayOffset);
        EditingDayLabel = day?.DayName ?? "";
        EditingTitle = block.Title;
        EditingCategory = block.Category;
        EditingStartTime = block.StartTime ?? "";
        EditingDuration = block.DurationMinutes?.ToString(CultureInfo.InvariantCulture) ?? "";
        EditingNote = block.Note;
        HasEditor = true;
    }

    [RelayCommand]
    private void CancelEdit() => HasEditor = false;

    [RelayCommand]
    private async Task SaveBlockAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        StatusMessage = "";

        if (string.IsNullOrWhiteSpace(EditingTitle))
        {
            ErrorMessage = "Blok başlığı boş olamaz.";
            return;
        }
        var duration = (int?)null;
        var parsed = 0;
        if (!string.IsNullOrWhiteSpace(EditingDuration) &&
            (!int.TryParse(EditingDuration.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out parsed) ||
             parsed is < 1 or > 600))
        {
            ErrorMessage = "Süre 1–600 dakika arasında bir sayı olmalı.";
            return;
        }
        if (!string.IsNullOrWhiteSpace(EditingDuration)) duration = parsed;

        var startTime = string.IsNullOrWhiteSpace(EditingStartTime) ? null : EditingStartTime.Trim();

        IsBusy = true;
        try
        {
            if (EditingId == 0)
            {
                await _service.AddBlockAsync(WeekStart, EditingDayOffset, EditingTitle,
                    EditingCategory, startTime, duration, EditingNote);
                StatusMessage = "Blok eklendi.";
            }
            else
            {
                await _service.UpdateBlockAsync(EditingId, EditingDayOffset, EditingTitle,
                    EditingCategory, startTime, duration, EditingNote);
                StatusMessage = "Blok güncellendi.";
            }
            HasEditor = false;
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Blok kaydedilemedi: " + exception.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleBlockDoneAsync(PlanBlockRow block)
    {
        if (block.Id <= 0) return;
        try
        {
            await _service.ToggleDoneAsync(block.Id, !block.IsDone);
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Blok güncellenemedi: " + exception.Message;
        }
    }

    /// <summary>
    /// Blok çalışma zamanlayıcısı: Başlat/Durdur. Açık oturum gerçek geçen
    /// süreyiyle study_sessions'a yazılır; durdurunca blok otomatik tamamlanır.
    /// Analytics bu süreyi mevcut oturum akışından sayar.
    /// </summary>
    [RelayCommand]
    private async Task ToggleBlockTimerAsync(PlanBlockRow block)
    {
        if (block.Id <= 0) return;
        try
        {
            if (await _service.GetOpenBlockSessionAsync(block.Id) is { } openSessionId)
            {
                var elapsed = await _service.StopBlockSessionAsync(block.Id);
                ActiveTimerBlockId = null;
                StatusMessage = $"Oturum kaydedildi ({elapsed / 60.0:0.#} dk).";
                if (!block.IsDone)
                {
                    await _service.ToggleDoneAsync(block.Id, true);
                }
            }
            else
            {
                // Başka bir bloğun açık oturumu varsa önce onu kapat (tek aktif oturum).
                if (ActiveTimerBlockId is { } previous && previous != block.Id)
                {
                    var previousElapsed = await _service.StopBlockSessionAsync(previous);
                    var previousRow = Days.SelectMany(d => d.Blocks).FirstOrDefault(b => b.Id == previous);
                    if (previousRow is { IsDone: false })
                    {
                        await _service.ToggleDoneAsync(previous, true);
                    }

                    StatusMessage = $"Önceki blok kapatıldı ({previousElapsed / 60.0:0.#} dk).";
                }

                await _service.StartBlockSessionAsync(block.Id);
                ActiveTimerBlockId = block.Id;
                StatusMessage = "Blok sayacı başladı.";
            }

            ErrorMessage = null;
            await LoadAsync();
            if (ActiveTimerBlockId is { } stillOpen)
            {
                // LoadAsync satırları yeniden oluşturur; işaretçiyi güncel satıra taşı.
                var row = Days.SelectMany(d => d.Blocks).FirstOrDefault(b => b.Id == stillOpen);
                if (row is not null) row.IsTimerRunning = true;
            }
        }
        catch (Exception exception)
        {
            ErrorMessage = "Sayaç işlemi başarısız: " + exception.Message;
            await _service.LogErrorAsync(exception.ToString(), "PlanViewModel.ToggleBlockTimerAsync");
        }
    }

    [RelayCommand]
    private async Task DeleteBlockAsync(PlanBlockRow block)
    {
        if (block.Id <= 0) return;
        try
        {
            await _service.DeleteBlockAsync(block.Id);
            StatusMessage = "Blok silindi.";
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = "Blok silinemedi: " + exception.Message;
        }
    }

    [RelayCommand]
    private async Task CopyPreviousWeekAsync()
    {
        if (IsBusy) return;
        ErrorMessage = null;
        StatusMessage = "";
        try
        {
            var copied = await _service.CopyPreviousWeekAsync(WeekStart);
            StatusMessage = copied == 0
                ? "Geçen haftada kopyalanacak blok yok."
                : $"{copied} blok geçen haftadan kopyalandı; tamamlanma durumları sıfırlandı.";
            await LoadAsync();
        }
        catch (InvalidOperationException exception)
        {
            ErrorMessage = exception.Message;
        }
        catch (Exception exception)
        {
            ErrorMessage = "Kopyalama başarısız: " + exception.Message;
        }
    }
}
