using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.ViewModels;

/// <summary>
/// Genel Bakış sayfası yalnızca gerçek veritabanı kayıtlarını gösterir.
/// Görevler study_tasks; konu ilerlemesi content_topics + topic_progress;
/// çalışma ritmi study_sessions tablosundan gelir. Veri yoksa boş durum gösterilir.
/// </summary>
public partial class DashboardViewModel : ObservableObject
{
    private readonly EntityRepository _entities;

    public string DateLabel { get; } = DateTime.Now.ToString("dddd, dd MMMM yyyy", new CultureInfo("tr-TR"));

    public ObservableCollection<StudyTask> TodayTasks { get; } = [];
    public ObservableCollection<SubjectProgress> SubjectProgresses { get; } = [];

    [ObservableProperty] private bool hasTodayTasks;
    [ObservableProperty] private bool hasProgress;
    [ObservableProperty] private string rhythmLabel = "Bugün oturum yok";
    [ObservableProperty] private string rhythmDetail = "Çalışma oturumu kaydedilmedi";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public int CompletedTaskCount => TodayTasks.Count(task => task.IsCompleted);
    public int TotalTaskCount => TodayTasks.Count;
    public int RemainingTaskCount => TotalTaskCount - CompletedTaskCount;
    public double CompletionPercent => TotalTaskCount == 0 ? 0 : CompletedTaskCount * 100d / TotalTaskCount;

    public DashboardViewModel(EntityRepository entities)
    {
        _entities = entities;
    }

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var taskRows = await _entities.QueryAsync("""
                SELECT t.id,
                       COALESCE(NULLIF(TRIM(s.name), ''), 'GENEL') AS subject,
                       t.title,
                       COALESCE(t.planned_minutes, 0) AS planned_minutes,
                       t.status
                FROM study_tasks t
                LEFT JOIN subjects s ON s.id = t.subject_id
                WHERE date(t.planned_start) = date('now', 'localtime')
                ORDER BY (t.status = 'done'), t.planned_minutes, t.id;
                """);

            foreach (var task in TodayTasks)
            {
                task.PropertyChanged -= OnTaskPropertyChanged;
            }
            TodayTasks.Clear();
            foreach (var row in taskRows)
            {
                var task = new StudyTask
                {
                    Id = row.Id,
                    Subject = row.Text("subject") ?? "GENEL",
                    Title = row.Text("title") ?? string.Empty,
                    DurationLabel = $"{Convert.ToInt32(row.Number("planned_minutes"))} dk",
                    IsCompleted = string.Equals(row.Text("status"), "done", StringComparison.OrdinalIgnoreCase)
                };
                task.PropertyChanged += OnTaskPropertyChanged;
                TodayTasks.Add(task);
            }

            var progressRows = await _entities.QueryAsync("""
                SELECT t.title AS track_title,
                       COUNT(c.id) AS topic_count,
                       COALESCE(SUM(CASE WHEN p.status = 'learned' THEN 1 ELSE 0 END), 0) AS learned_count
                FROM content_tracks t
                LEFT JOIN content_topics c ON c.track_key = t.stable_key
                LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
                GROUP BY t.stable_key, t.title, t.sort_order
                HAVING COUNT(c.id) > 0
                ORDER BY t.sort_order;
                """);

            SubjectProgresses.Clear();
            foreach (var row in progressRows)
            {
                var total = Convert.ToInt32(row.Number("topic_count"));
                var learned = Convert.ToInt32(row.Number("learned_count"));
                SubjectProgresses.Add(new SubjectProgress(
                    row.Text("track_title") ?? "Öğrenme alanı",
                    $"{learned}/{total} konu öğrenildi",
                    total == 0 ? 0 : learned * 100d / total));
            }

            var sessions = await _entities.QueryAsync("""
                SELECT COUNT(*) AS session_count,
                       COALESCE(SUM(duration_seconds), 0) AS total_seconds
                FROM study_sessions
                WHERE date(started_at) = date('now', 'localtime');
                """);
            var sessionRow = sessions.FirstOrDefault();
            var sessionCount = sessionRow is null ? 0 : Convert.ToInt32(sessionRow.Number("session_count"));
            var minutes = sessionRow is null ? 0 : Convert.ToInt32(sessionRow.Number("total_seconds") / 60d);
            RhythmLabel = sessionCount == 0 ? "Bugün oturum yok" : $"Bugün {minutes} dk";
            RhythmDetail = sessionCount == 0
                ? "Çalışma oturumu kaydedilmedi"
                : $"{sessionCount} çalışma oturumu kaydedildi";

            HasTodayTasks = TodayTasks.Count > 0;
            HasProgress = SubjectProgresses.Count > 0;
            OnPropertyChanged(nameof(CompletedTaskCount));
            OnPropertyChanged(nameof(TotalTaskCount));
            OnPropertyChanged(nameof(RemainingTaskCount));
            OnPropertyChanged(nameof(CompletionPercent));
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Genel bakış verileri yüklenemedi: {exception.Message}";
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.LoadAsync");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleTaskAsync(StudyTask? task)
    {
        if (task is null || task.Id <= 0 || IsBusy)
        {
            return;
        }

        IsBusy = true;
        try
        {
            var completed = !task.IsCompleted;
            var completedAt = completed
                ? DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                : null;
            await _entities.ExecuteAsync(
                "UPDATE study_tasks SET status = $status, completed_at = $completed WHERE id = $id;",
                ("$status", completed ? "done" : "planned"),
                ("$completed", completedAt),
                ("$id", task.Id));
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Görev durumu güncellenemedi: {exception.Message}";
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.ToggleTaskAsync");
            IsBusy = false;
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
