using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using StudyOS.App.Models;

namespace StudyOS.App.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    public string DateLabel { get; } = DateTime.Now.ToString("dddd, dd MMMM yyyy", new CultureInfo("tr-TR"));

    public ObservableCollection<StudyTask> TodayTasks { get; } = new()
    {
        new StudyTask { Subject = "TYT MATEMATİK", Title = "Üslü ifadeler – temel tekrar", DurationLabel = "25 dk", IsCompleted = true },
        new StudyTask { Subject = "TYT MATEMATİK", Title = "Köklü ifadeler – konu çalışması", DurationLabel = "35 dk" },
        new StudyTask { Subject = "İNGİLİZCE", Title = "Am / is / are – kısa alıştırma", DurationLabel = "20 dk" },
        new StudyTask { Subject = "YAZILIM", Title = "C# temelleri – değişkenler", DurationLabel = "30 dk" }
    };

    public ObservableCollection<SubjectProgress> SubjectProgresses { get; } = new()
    {
        new SubjectProgress("TYT Matematik", "Bu haftaki örnek ilerleme", 42),
        new SubjectProgress("İngilizce", "Temel seviye", 28),
        new SubjectProgress("Yazılım", "C# öğrenme rotası", 18)
    };

    public int CompletedTaskCount => TodayTasks.Count(task => task.IsCompleted);
    public int TotalTaskCount => TodayTasks.Count;
    public int RemainingTaskCount => TotalTaskCount - CompletedTaskCount;
    public double CompletionPercent => TotalTaskCount == 0 ? 0 : CompletedTaskCount * 100d / TotalTaskCount;

    public DashboardViewModel()
    {
        foreach (var task in TodayTasks)
        {
            task.PropertyChanged += OnTaskPropertyChanged;
        }
    }

    private void OnTaskPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(StudyTask.IsCompleted))
        {
            OnPropertyChanged(nameof(CompletedTaskCount));
            OnPropertyChanged(nameof(RemainingTaskCount));
            OnPropertyChanged(nameof(CompletionPercent));
        }
    }
}
