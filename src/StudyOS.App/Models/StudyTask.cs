using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyOS.App.Models;

public partial class StudyTask : ObservableObject
{
    public long Id { get; init; }
    public string Subject { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string DurationLabel { get; init; } = string.Empty;
    public string PriorityLabel { get; init; } = "Normal";
    public string TimeLabel { get; init; } = "Saat belirtilmedi";

    [ObservableProperty]
    private bool isCompleted;
}
