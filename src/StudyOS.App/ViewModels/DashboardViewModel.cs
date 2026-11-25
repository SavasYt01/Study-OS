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
    [ObservableProperty] private bool hasActiveSession;
    [ObservableProperty] private long activeSessionId;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool CanToggleTask => !IsBusy;
    public bool CanManageSession => !IsBusy;
    public string SessionActionLabel => HasActiveSession ? "Oturumu bitir" : "Oturumu başlat";

    partial void OnHasActiveSessionChanged(bool value) => OnPropertyChanged(nameof(SessionActionLabel));

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanToggleTask));
        OnPropertyChanged(nameof(CanManageSession));
        ToggleTaskCommand.NotifyCanExecuteChanged();
        ToggleSessionCommand.NotifyCanExecuteChanged();
    }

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
                       COALESCE(d.priority, 'normal') AS priority,
                       COALESCE(d.planned_time, '') AS planned_time,
                       t.status
                FROM study_tasks t
                LEFT JOIN subjects s ON s.id = t.subject_id
                LEFT JOIN study_task_plan_details d ON d.task_id = t.id
                WHERE date(t.planned_start) = date('now', 'localtime')
                  AND t.status <> 'postponed'
                ORDER BY (t.status = 'done'), COALESCE(d.planned_time, '99:99'),
                         CASE COALESCE(d.priority, 'normal') WHEN 'high' THEN 0 WHEN 'normal' THEN 1 ELSE 2 END,
                         t.planned_minutes, t.id;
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
                    PriorityLabel = PriorityText(row.Text("priority")),
                    TimeLabel = string.IsNullOrWhiteSpace(row.Text("planned_time"))
                        ? "Saat belirtilmedi"
                        : row.Text("planned_time")!,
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

            var activeRows = await _entities.QueryAsync(
                "SELECT id FROM study_sessions WHERE ended_at IS NULL ORDER BY id DESC LIMIT 1;");
            ActiveSessionId = activeRows.FirstOrDefault()?.Id ?? 0;
            HasActiveSession = ActiveSessionId > 0;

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

    [RelayCommand(CanExecute = nameof(CanToggleTask))]
    private async Task ToggleTaskAsync(StudyTask? task)
    {
        if (task is null || task.Id <= 0 || IsBusy)
        {
            return;
        }

        var completed = !task.IsCompleted;
        IsBusy = true;
        try
        {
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
            var message = $"Görev durumu güncellenemedi: {exception.Message}";
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.ToggleTaskAsync");
            try
            {
                // CheckBox OneWay bağlı: görevleri veritabanından yeniden yükleyerek
                // yerel IsChecked göstergesinin eski duruma dönmesini sağla.
                await LoadAsync();
            }
            finally
            {
                // Yeniden yükleme başarısız olsa bile OneWay bağlı yerel IsChecked
                // göstergesini eski değere döndürmek için iki yönlü PropertyChanged üret.
                task.IsCompleted = completed;
                task.IsCompleted = !completed;
                // LoadAsync hata mesajını temizler; kullanıcının gördüğü neden korunur.
                ErrorMessage = message;
                IsBusy = false;
            }
        }
    }

    /// <summary>
    /// Gerçek çalışma oturumu kaydı açar/bitirir. Yerel takvim saati kullanılır;
    /// ritim kartı aynı tabloyu okuduğu için değer hemen yeniden yüklenir.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanManageSession))]
    private async Task ToggleSessionAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            if (HasActiveSession && ActiveSessionId > 0)
            {
                await FinishSessionAsync();
            }
            else
            {
                await OpenSessionAsync(null);
            }
            ErrorMessage = null;
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Çalışma oturumu güncellenemedi: {exception.Message}";
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.ToggleSessionAsync");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Açık oturumu görevle ilişkilendirir veya yeni bir oturumu doğrudan o
    /// görev için açar. İkinci oturum açılmaz; bağlantı nullable ve eklemelidir.
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanManageSession))]
    private async Task StartTaskSessionAsync(StudyTask? task)
    {
        if (IsBusy || task is null || task.Id <= 0) return;
        IsBusy = true;
        try
        {
            if (HasActiveSession && ActiveSessionId > 0)
            {
                await LinkSessionToTaskAsync(ActiveSessionId, task.Id);
            }
            else
            {
                await OpenSessionAsync(task.Id);
            }
            ErrorMessage = null;
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Görev oturumu başlatılamadı: {exception.Message}";
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.StartTaskSessionAsync");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task FinishSessionAsync()
    {
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        await _entities.ExecuteAsync(
            """
            UPDATE study_sessions
            SET ended_at = $ended,
                duration_seconds = MAX(0, CAST((julianday($ended) - julianday(started_at)) * 86400 AS INTEGER))
            WHERE id = $id AND ended_at IS NULL;
            """,
            ("$ended", now), ("$id", ActiveSessionId));
    }

    private async Task OpenSessionAsync(long? taskId)
    {
        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var id = await _entities.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = now,
            ["ended_at"] = DBNull.Value,
            ["duration_seconds"] = 0,
            ["notes"] = DBNull.Value
        });
        if (taskId.HasValue) await LinkSessionToTaskAsync(id, taskId.Value);
    }

    private async Task LinkSessionToTaskAsync(long sessionId, long taskId)
    {
        await _entities.ExecuteAsync(
            """
            INSERT INTO study_session_task_links (session_id, task_id) VALUES ($session, $task)
            ON CONFLICT(session_id) DO UPDATE SET task_id = excluded.task_id;
            """,
            ("$session", sessionId), ("$task", taskId));
    }

    private static string PriorityText(string? priority) => priority switch
    {
        "high" => "Yüksek öncelik",
        "low" => "Düşük öncelik",
        _ => "Normal öncelik"
    };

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
