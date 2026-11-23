using CommunityToolkit.Mvvm.ComponentModel;

namespace StudyOS.App.Models;

public partial class StudyAvailabilitySlot : ObservableObject
{
    [ObservableProperty] private int dayOfWeek = 1;
    [ObservableProperty] private TimeSpan startTime = new(19, 0, 0);
    [ObservableProperty] private TimeSpan endTime = new(21, 0, 0);
}
