using System.Collections.ObjectModel;
using System.Globalization;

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
public sealed record ReplanSuggestion(
    long TaskId,
    string Title,
    DateOnly OldDate,
    string? OldTime,
    DateOnly? NewDate,
    string? NewTime,
    string Reason,
    bool CanApply,
    bool WasPostponed = false)
{
    public bool IsSelected { get; set; } = CanApply;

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
