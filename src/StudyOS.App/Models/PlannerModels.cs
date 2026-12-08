using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyOS.App.Models;

/// <summary>Haftalık takvimdeki tek görev. Saat yoksa uydurulmaz, açıkça belirtilir.</summary>
public sealed record WeekTaskRow(
    long Id,
    string Title,
    string SubjectName,
    DateOnly Date,
    string? PlannedTime,
    int PlannedMinutes,
    string Priority,
    string Status)
{
    public string TimeLabel => string.IsNullOrWhiteSpace(PlannedTime) ? "Saat belirtilmedi" : PlannedTime!;

    public string PriorityLabel => Priority switch
    {
        "high" => "Yüksek",
        "low" => "Düşük",
        _ => "Normal"
    };

    public string StatusLabel => Status switch
    {
        "done" => "Tamamlandı",
        "postponed" => "Ertelendi",
        _ => "Planlandı"
    };

    public bool IsDone => Status == "done";

    public bool IsPostponed => Status == "postponed";

    public string DetailLabel => $"{TimeLabel} · {PlannedMinutes} dk · {PriorityLabel} öncelik · {StatusLabel}";
}

public sealed class WeekDayModel
{
    public WeekDayModel(DateOnly date, bool isToday)
    {
        Date = date;
        IsToday = isToday;
        Header = date.ToString("dddd, d MMMM", new CultureInfo("tr-TR"));
    }

    public DateOnly Date { get; }
    public bool IsToday { get; }
    public string Header { get; }
    public ObservableCollection<WeekTaskRow> Tasks { get; } = [];
    public bool HasTasks => Tasks.Count > 0;
    public string EmptyMessage => IsToday
        ? "Bugün için görev yok."
        : "Bu gün için görev yok.";
}

public sealed record PlannerWeekModel(
    DateOnly Start,
    IReadOnlyList<WeekDayModel> Days,
    string? ErrorMessage = null)
{
    public string RangeLabel =>
        $"{Start.ToString("d MMMM yyyy", new CultureInfo("tr-TR"))} – " +
        $"{Start.AddDays(6).ToString("d MMMM yyyy", new CultureInfo("tr-TR"))}";
}

/// <summary>Kullanıcıya gösterilen tek yeniden planlama önerisi.</summary>
public sealed partial class ReplanSuggestion : ObservableObject
{
    public ReplanSuggestion(long taskId, string title, DateOnly weekStart, string previewFingerprint,
        DateOnly oldDate, string? oldTime,
        int oldMinutes, string oldPriority, string oldStatus, DateOnly? newDate, string? newTime,
        string reason, bool canApply, bool wasPostponed = false)
    {
        TaskId = taskId;
        Title = title;
        WeekStart = weekStart;
        PreviewFingerprint = previewFingerprint;
        OldDate = oldDate;
        OldTime = oldTime;
        OldMinutes = oldMinutes;
        OldPriority = oldPriority;
        OldStatus = oldStatus;
        NewDate = newDate;
        NewTime = newTime;
        Reason = reason;
        CanApply = canApply;
        WasPostponed = wasPostponed;
        // Varsayılan seçim yok: kullanıcı öneriyi inceleyip açıkça işaretler.
        IsSelected = false;
    }

    public long TaskId { get; }
    public string Title { get; }
    public DateOnly WeekStart { get; }
    public string PreviewFingerprint { get; }
    public DateOnly OldDate { get; }
    public string? OldTime { get; }
    public int OldMinutes { get; }
    public string OldPriority { get; }
    public string OldStatus { get; }
    public DateOnly? NewDate { get; }
    public string? NewTime { get; }
    public string Reason { get; }
    public bool CanApply { get; }
    public bool WasPostponed { get; }

    [ObservableProperty] private bool isSelected;

    public string OldLabel => $"{OldDate:yyyy-MM-dd} {OldTimeLabel}";

    public string NewLabel => NewDate is null || string.IsNullOrWhiteSpace(NewTime)
        ? "Uygun zaman bulunamadı"
        : $"{NewDate:yyyy-MM-dd} {NewTime}";

    public string OldTimeLabel => string.IsNullOrWhiteSpace(OldTime) ? "saat yok" : OldTime!;
}

public sealed record ReplanPreviewModel(
    IReadOnlyList<ReplanSuggestion> Suggestions,
    string Message,
    bool HasSuggestions)
{
    public bool HasApplicableSuggestions => Suggestions.Any(s => s.CanApply);
}

/// <summary>Planlanan ve gerçekleşen süre; açık oturum gerçek süreye dahil edilmez.</summary>
public sealed record DurationComparison(
    long TaskId,
    int PlannedMinutes,
    int ActualMinutes,
    int SessionCount,
    int ActiveSessionCount)
{
    public string ActualLabel => $"{ActualMinutes} dk" +
        (ActiveSessionCount > 0 ? $" + {ActiveSessionCount} açık oturum" : "");

    public string DifferenceLabel => ActualMinutes - PlannedMinutes == 0
        ? "Fark yok"
        : $"{(ActualMinutes - PlannedMinutes > 0 ? "+" : "")}{ActualMinutes - PlannedMinutes} dk";
}
