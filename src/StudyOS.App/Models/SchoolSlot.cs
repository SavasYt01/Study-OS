using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyOS.App.Models;

public partial class SchoolSlot : ObservableObject
{
    [ObservableProperty] private int dayOfWeek = 1;
    [ObservableProperty] private TimeSpan startTime = new(8, 0, 0);
    [ObservableProperty] private TimeSpan endTime = new(9, 0, 0);
    [ObservableProperty] private string subjectName = string.Empty;
}
