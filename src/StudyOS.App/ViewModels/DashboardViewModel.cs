using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

/// <summary>Bugünün tekrar listesindeki tek satır: vadesi gelen tekrar veya açık yanlış.</summary>
public sealed record DashboardReviewRow(string Source, string Title, string Reason, string DueLabel);

/// <summary>Unutulan konu satırı: güven seviyesi düşük ve uzun süredir çalışılmamış konu.</summary>
public sealed record DashboardFadingTopicRow(string Subject, string Topic, int Confidence, string LastStudiedLabel)
{
    public string ConfidenceLabel => $"güven {Confidence}/5";
}

/// <summary>
/// Genel Bakış haftalık grafiğinin tek günü: study_sessions'tan gelen gerçek
/// dakikalar. <see cref="BarHeight"/> piksel değil, grafik içi orandır (0..96);
/// gün etiketi ve bugün bayrağı sunum tarafında kullanılır.
/// </summary>
public sealed record WeeklyDayBar(
    string DayLabel,
    int Minutes,
    string MinutesLabel,
    double BarHeight,
    bool IsToday);

/// <summary>
/// Genel Bakış sayfası yalnızca gerçek veritabanı kayıtlarını gösterir.
/// Görevler study_tasks; konu ilerlemesi content_topics + topic_progress;
/// çalışma ritmi study_sessions tablosundan gelir. Veri yoksa boş durum gösterilir.
/// </summary>
public partial class DashboardViewModel : ObservableObject
{
    private const string StatusBeforeDoneKey = "task_status_before_done:";

    private readonly EntityRepository _entities;
    private readonly AcademicCoachService? _coach;
    private readonly MissionService _missions;
    private readonly AchievementService _achievements;
    private readonly ExternalLearningService _externalLearning;
    private readonly DispatcherTimer _sessionTimer;

    // study_sessions.started_at saniye hassasiyetinde yazılıyor. VM zamanını
    // aynı hassasiyete indirgemeden, aynı saniyede açılan oturum kendi
    // açılışından önce başlamış sayılıyor ve yanlışlıkla "kurtarıldı" işaretleniyor.
    private readonly DateTime _viewModelCreatedAt = TruncateToSecond(DateTime.Now);
    private DateTime? _activeSessionStartedAt;

    public string GreetingLabel { get; private set; } = BuildGreeting(DateTime.Now);

    public string DateLabel { get; private set; } =
        DateTime.Now.ToString("dddd, dd MMMM yyyy", new CultureInfo("tr-TR"));

    private static string BuildGreeting(DateTime now) => now.Hour switch
    {
        < 6 => "İyi geceler",
        < 12 => "Günaydın",
        < 18 => "İyi günler",
        _ => "İyi akşamlar"
    };

    private void RefreshGreeting()
    {
        GreetingLabel = BuildGreeting(DateTime.Now);
        OnPropertyChanged(nameof(GreetingLabel));
        DateLabel = DateTime.Now.ToString("dddd, dd MMMM yyyy", new CultureInfo("tr-TR"));
        OnPropertyChanged(nameof(DateLabel));
    }

    public ObservableCollection<StudyTask> TodayTasks { get; } = [];
    public ObservableCollection<SubjectProgress> SubjectProgresses { get; } = [];
    public ObservableCollection<DashboardReviewRow> TodayReviews { get; } = [];
    public ObservableCollection<DashboardFadingTopicRow> FadingTopics { get; } = [];

    [ObservableProperty] private bool hasTodayTasks;
    [ObservableProperty] private bool hasProgress;
    [ObservableProperty] private bool hasContinueLearning;
    [ObservableProperty] private string continueLearningLabel = "";
    [ObservableProperty] private string continueLearningDetail = "";
    [ObservableProperty] private bool hasReviewNeeded;
    [ObservableProperty] private string reviewNeededLabel = "";
    [ObservableProperty] private bool hasTodayReviews;
    [ObservableProperty] private bool hasFadingTopics;
    [ObservableProperty] private string todaySuggestionLabel = "";
    [ObservableProperty] private string rhythmLabel = "Bugün oturum yok";
    [ObservableProperty] private string rhythmDetail = "Çalışma oturumu kaydedilmedi";
    [ObservableProperty] private string? errorMessage;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private bool hasActiveSession;
    [ObservableProperty] private long activeSessionId;
    [ObservableProperty] private bool hasRecoveredSession;

    // Faz 7: akademik koç özeti (gerçek veriden; yetersiz veride kart gizli).
    [ObservableProperty] private string? coachNextStep;
    [ObservableProperty] private bool hasCoachSummary;

    // Faz 5 (PLOS): üç ana öğrenme alanı — İngilizce, Yazılım, haftalık plan özeti.
    // Tümü gerçek kayıtlardan okunur; eksik veri "yok" olarak açıkça bildirilir.
    [ObservableProperty] private int englishDueCount;
    [ObservableProperty] private int englishWeeklyEvents;
    [ObservableProperty] private string softwareStatusLabel = "";
    [ObservableProperty] private string weeklyPlanSummaryLabel = "";

    public string EnglishAreaLabel => EnglishDueCount == 0
        ? "Tekrar zamanı gelen kelime yok"
        : $"{EnglishDueCount} kelimenin tekrar zamanı geldi";

    public string EnglishAreaDetail => EnglishWeeklyEvents == 0
        ? "Son 7 günde beceri pratiği kaydı yok"
        : $"Son 7 günde {EnglishWeeklyEvents} beceri pratiği kaydedildi";

    public string WeeklyPlanHeading => HasWeeklyPlan
        ? $"{WeeklyDoneBlocks}/{WeeklyTotalBlocks} blok tamamlandı"
        : "Bu hafta için planlı çalışma bloğu yok";

    [ObservableProperty] private int weeklyPlannedMinutes;
    [ObservableProperty] private int weeklyRecordedMinutes;
    [ObservableProperty] private int weeklyDoneBlocks;
    [ObservableProperty] private int weeklyTotalBlocks;

    // Sorbil / harici öğrenme kartı: yalnızca gerçek manuel kayıtlar varsa gösterilir.
    // Harici süre yerel süreden ayrıdır; ikisi toplanırken çift sayılmaz ve
    // harici etkinlikler yerel ustalık/başarı hesaplamalarına karışmaz.
    [ObservableProperty] private bool hasExternalLearning;
    [ObservableProperty] private int externalMinutes;
    [ObservableProperty] private int externalEventCount;
    [ObservableProperty] private int externalActiveCourses;
    [ObservableProperty] private string externalLastLabel = "";
    [ObservableProperty] private int internalTotalMinutes;
    [ObservableProperty] private int combinedTotalMinutes;

    public string ExternalSummaryLabel =>
        $"Harici (manuel): {ExternalMinutes} dk · {ExternalEventCount} etkinlik · {ExternalActiveCourses} aktif kurs";

    public string ExternalInternalLabel =>
        $"Yerel toplam: {InternalTotalMinutes} dk · Birleşik: {CombinedTotalMinutes} dk (harici + yerel)";

    partial void OnExternalMinutesChanged(int value) => OnPropertyChanged(nameof(ExternalSummaryLabel));
    partial void OnExternalEventCountChanged(int value) => OnPropertyChanged(nameof(ExternalSummaryLabel));
    partial void OnExternalActiveCoursesChanged(int value) => OnPropertyChanged(nameof(ExternalSummaryLabel));
    partial void OnInternalTotalMinutesChanged(int value) => OnPropertyChanged(nameof(ExternalInternalLabel));
    partial void OnCombinedTotalMinutesChanged(int value) => OnPropertyChanged(nameof(ExternalInternalLabel));

    public bool HasWeeklyPlan => WeeklyTotalBlocks > 0;

    partial void OnEnglishDueCountChanged(int value) => OnPropertyChanged(nameof(EnglishAreaLabel));
    partial void OnEnglishWeeklyEventsChanged(int value) => OnPropertyChanged(nameof(EnglishAreaDetail));
    partial void OnWeeklyTotalBlocksChanged(int value) => OnPropertyChanged(nameof(WeeklyPlanHeading));
    partial void OnWeeklyDoneBlocksChanged(int value) => OnPropertyChanged(nameof(WeeklyPlanHeading));

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);
    public bool CanToggleTask => !IsBusy;
    public bool CanManageSession => !IsBusy;
    public bool CanResetRecoveredSession => HasRecoveredSession && !IsBusy;
    public string SessionActionLabel => HasActiveSession ? "Oturumu bitir" : "Oturumu başlat";

    partial void OnHasActiveSessionChanged(bool value)
    {
        OnPropertyChanged(nameof(SessionActionLabel));
        ResetRecoveredSessionCommand.NotifyCanExecuteChanged();
        // Aktif oturum başka ekranda kapatıldıysa saniyelik timer'ı boşa çalıştırma.
        if (!value) _sessionTimer.Stop();
    }

    partial void OnHasRecoveredSessionChanged(bool value)
    {
        OnPropertyChanged(nameof(CanResetRecoveredSession));
        ResetRecoveredSessionCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsBusyChanged(bool value)
    {
        OnPropertyChanged(nameof(CanToggleTask));
        OnPropertyChanged(nameof(CanManageSession));
        OnPropertyChanged(nameof(CanResetRecoveredSession));
        ToggleTaskCommand.NotifyCanExecuteChanged();
        ToggleSessionCommand.NotifyCanExecuteChanged();
        StartTaskSessionCommand.NotifyCanExecuteChanged();
        ResetRecoveredSessionCommand.NotifyCanExecuteChanged();
    }

    public int CompletedTaskCount => TodayTasks.Count(task => task.IsCompleted);
    public int TotalTaskCount => TodayTasks.Count;
    public int RemainingTaskCount => TotalTaskCount - CompletedTaskCount;
    public double CompletionPercent => TotalTaskCount == 0 ? 0 : CompletedTaskCount * 100d / TotalTaskCount;

    public DashboardViewModel(
        EntityRepository entities,
        AcademicCoachService? coach = null,
        MissionService? missions = null,
        AchievementService? achievements = null,
        ExternalLearningService? externalLearning = null)
    {
        _entities = entities;
        _coach = coach;
        _missions = missions ?? new MissionService(entities);
        _achievements = achievements ?? new AchievementService(entities);
        _externalLearning = externalLearning ?? new ExternalLearningService(entities);
        _sessionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _sessionTimer.Tick += (_, _) => RefreshActiveSessionDetail();
    }

    partial void OnErrorMessageChanged(string? value) => OnPropertyChanged(nameof(HasError));

    // Faz 3: günlük görev kartı. Görevler MissionService'ten gelir; ceza yok,
    // atlanan gün kaybolmaz (kural 3.5: cezalandırıcı gamification yasak).
    public ObservableCollection<DailyMissionRow> DailyMissions { get; } = [];

    // Faz 27: son 7 günün gerçek çalışma süresi (gün gün bar grafiği).
    public ObservableCollection<WeeklyDayBar> WeeklyBars { get; } = [];
    [ObservableProperty] private string weeklyChartSummary = "";
    [ObservableProperty] private bool hasWeeklyActivity;

    /// <summary>Bar grafiğinin azami yüksekliği (piksel); tek kaynak, XAML'de tekrarlanmaz.</summary>
    private const double ChartBarMaxHeight = 96;

    private static readonly string[] DayAbbreviations = ["Paz", "Pzt", "Sal", "Çar", "Per", "Cum", "Cmt"];

    [ObservableProperty] private bool hasDailyMissions;

    private async Task LoadDailyMissionsAsync(CancellationToken cancellationToken)
    {
        try
        {
            var missions = _missions;
            var rows = await missions.EnsureTodayMissionsAsync(cancellationToken);
            DailyMissions.Clear();
            foreach (var mission in rows)
            {
                DailyMissions.Add(mission);
            }
            HasDailyMissions = DailyMissions.Count > 0;
        }
        catch (Exception exception)
        {
            // Görev üretimi başarısızsa pano çalışmaya devam eder; hata artık
            // merkezi kayıt defterine de yazılır (P1-04: sessiz catch kalmadı).
            HasDailyMissions = false;
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.LoadDailyMissionsAsync");
        }
    }

    [ObservableProperty] private int streakDays;
    [ObservableProperty] private int level = 1;

    public string StreakPillLabel => StreakDays == 0 ? "Seri başlat" : $"{StreakDays} günlük seri";
    public string LevelPillLabel => $"Seviye {Level}";

    partial void OnStreakDaysChanged(int value) => OnPropertyChanged(nameof(StreakPillLabel));
    partial void OnLevelChanged(int value) => OnPropertyChanged(nameof(LevelPillLabel));

    /// <summary>
    /// Faz 5 (PLOS): İngilizce, Yazılım ve haftalık plan alanlarının gerçek veri
    /// özetini yükler. Eksik veri "yok" olarak bildirilir; hiçbir sayı uydurulmaz.
    /// </summary>
    private async Task LoadLearningAreasAsync(CancellationToken cancellationToken)
    {
        // İngilizce: tekrar zamanı gelen açık kartlar + son 7 günlük beceri olayı.
        var dueRows = await _entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM flashcards WHERE COALESCE(is_mastered, 0) = 0 " +
            "AND date(next_review_at) <= date('now', 'localtime');");
        EnglishDueCount = dueRows.Count > 0 ? Convert.ToInt32(dueRows[0].Number("n")) : 0;

        var eventRows = await _entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM english_skill_events WHERE created_at >= datetime('now', '-7 days');");
        EnglishWeeklyEvents = eventRows.Count > 0 ? Convert.ToInt32(eventRows[0].Number("n")) : 0;

        // Yazılım: C# başlangıç akışında süren konu; yoksa sıradaki başlanmamış; hepsi öğrenildiyse bunu bildir.
        var swRows = await _entities.QueryAsync(
            """
            SELECT c.title AS title, p.status AS status
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.track_key = 'csharp-baslangic'
            ORDER BY c.sort_order, c.id;
            """);
        var inProgress = swRows.FirstOrDefault(r => r.Text("status") == "in_progress");
        var notStarted = swRows.FirstOrDefault(r => r.Text("status") is null or "not_started");
        if (inProgress is not null)
        {
            SoftwareStatusLabel = $"Sürüyor: {inProgress.Text("title")}";
        }
        else if (notStarted is not null)
        {
            SoftwareStatusLabel = $"Sıradaki konu: {notStarted.Text("title")}";
        }
        else if (swRows.Count > 0)
        {
            SoftwareStatusLabel = "Akıştaki tüm konular öğrenildi; yeni konular İçerik Merkezi'nde.";
        }
        else
        {
            SoftwareStatusLabel = "Yazılım akışı kaydı yok; İçerik Merkezi'nden C# Başlangıç akışını aç.";
        }

        // Haftalık özet: StudyPlanService.GetWeekSummaryAsync ile aynı SQL kuralı.
        var todayOffset = ((int)DateTime.Today.DayOfWeek + 6) % 7;
        var monday = DateTime.Today.AddDays(-todayOffset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var summaryRows = await _entities.QueryAsync(
            """
            SELECT COALESCE(SUM(CASE WHEN b.duration_minutes > 0 THEN b.duration_minutes ELSE 0 END), 0) AS planned,
                   (SELECT COALESCE(SUM(s.duration_seconds), 0)
                      FROM study_sessions s
                      JOIN weekly_plan_blocks b2 ON s.notes = 'weekly_plan:' || CAST(b2.id AS TEXT)
                     WHERE b2.week_start = $week) AS recorded,
                   SUM(CASE WHEN b.is_done = 1 THEN 1 ELSE 0 END) AS done,
                   COUNT(*) AS total
            FROM weekly_plan_blocks b
            WHERE b.week_start = $week;
            """,
            ("$week", monday));
        if (summaryRows.Count > 0 && Convert.ToInt32(summaryRows[0].Number("total")) > 0)
        {
            WeeklyPlannedMinutes = Convert.ToInt32(summaryRows[0].Number("planned"));
            WeeklyRecordedMinutes = Convert.ToInt32(summaryRows[0].Number("recorded")) / 60;
            WeeklyDoneBlocks = Convert.ToInt32(summaryRows[0].Number("done"));
            WeeklyTotalBlocks = Convert.ToInt32(summaryRows[0].Number("total"));
        }
        else
        {
            WeeklyPlannedMinutes = 0;
            WeeklyRecordedMinutes = 0;
            WeeklyDoneBlocks = 0;
            WeeklyTotalBlocks = 0;
        }

        // Harici öğrenme (Sorbil): manuel bildirilen etkinlikler. Eski şema
        // veya hata durumunda pano çalışmaya devam etsin; kart gizli kalır.
        try
        {
            var external = _externalLearning;
            var externalSummary = await external.GetSummaryAsync("sorbil", cancellationToken);
            var internalStats = await external.GetInternalStudyStatsAsync(cancellationToken);
            InternalTotalMinutes = internalStats.Minutes;
            HasExternalLearning = externalSummary.TotalEvents > 0 || externalSummary.ActiveCourses > 0;
            if (HasExternalLearning)
            {
                ExternalMinutes = externalSummary.TotalMinutes;
                ExternalEventCount = externalSummary.TotalEvents;
                ExternalActiveCourses = externalSummary.ActiveCourses;
                CombinedTotalMinutes = externalSummary.TotalMinutes + internalStats.Minutes;
                ExternalLastLabel = string.IsNullOrWhiteSpace(externalSummary.LastActivityAt)
                    ? "Son harici çalışma zamanı bilinmiyor"
                    : $"Son harici çalışma: {externalSummary.LastActivityAt} (UTC)";
            }
        }
        catch (Exception exception)
        {
            HasExternalLearning = false;
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.LoadExternalLearningAsync");
        }
    }

    /// <summary>
    /// Son 7 günün (bugün dahil) gerçek çalışma süresi: study_sessions
    /// tablosundan gün gün toplanır. Kayıt olmayan gün sıfır bar gösterir;
    /// hiç veri yoksa özet metni boş durumu bildirir.
    /// </summary>
    private async Task LoadWeeklyChartAsync(CancellationToken cancellationToken)
    {
        var rows = await _entities.QueryAsync("""
            SELECT date(started_at) AS day, COALESCE(SUM(duration_seconds), 0) AS seconds
            FROM study_sessions
            WHERE date(started_at) >= date('now', '-6 days')
            GROUP BY date(started_at);
            """);
        cancellationToken.ThrowIfCancellationRequested();

        var secondsByDay = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            if (row.Text("day") is { } day)
            {
                secondsByDay[day] = Convert.ToInt32(row.Number("seconds"));
            }
        }

        var today = DateTime.Today;
        var entries = new List<(DateTime Date, int Seconds)>(7);
        var totalSeconds = 0;
        var maxSeconds = 1;
        for (var offset = 6; offset >= 0; offset--)
        {
            var date = today.AddDays(-offset);
            secondsByDay.TryGetValue(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), out var seconds);
            entries.Add((date, seconds));
            totalSeconds += seconds;
            maxSeconds = Math.Max(maxSeconds, seconds);
        }

        WeeklyBars.Clear();
        foreach (var (date, seconds) in entries)
        {
            var minutes = seconds / 60;
            var height = seconds == 0
                ? 0d
                : Math.Max(4d, Math.Round(seconds * ChartBarMaxHeight / maxSeconds, 1));
            WeeklyBars.Add(new WeeklyDayBar(
                DayAbbreviations[(int)date.DayOfWeek],
                minutes,
                minutes > 0 ? $"{minutes} dk" : "—",
                height,
                date == today));
        }

        HasWeeklyActivity = totalSeconds > 0;
        if (totalSeconds == 0)
        {
            WeeklyChartSummary = "Son 7 gün: kayıtlı çalışma oturumu yok.";
            return;
        }

        var busiest = entries.OrderByDescending(e => e.Seconds).First();
        WeeklyChartSummary =
            $"Son 7 gün: {totalSeconds / 60} dk · en yoğun gün {busiest.Date:dd.MM} ({busiest.Seconds / 60} dk).";
    }

    public async Task LoadAsync(CancellationToken cancellationToken = default)
    {
        RefreshGreeting(); // gece yarısı açık kalan uygulamada tarih/karşılama güncel kalsın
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
                       COALESCE(SUM(CASE WHEN ended_at IS NOT NULL THEN duration_seconds ELSE 0 END), 0) AS total_seconds,
                       COALESCE(SUM(CASE WHEN ended_at IS NULL THEN 1 ELSE 0 END), 0) AS active_count
                FROM study_sessions
                WHERE date(started_at) = date('now', 'localtime');
                """);
            var sessionRow = sessions.FirstOrDefault();
            var sessionCount = sessionRow is null ? 0 : Convert.ToInt32(sessionRow.Number("session_count"));
            var minutes = sessionRow is null ? 0 : Convert.ToInt32(sessionRow.Number("total_seconds") / 60d);
            var activeCount = sessionRow is null ? 0 : Convert.ToInt32(sessionRow.Number("active_count"));

            var activeRows = await _entities.QueryAsync(
                "SELECT id, started_at FROM study_sessions WHERE ended_at IS NULL ORDER BY id DESC LIMIT 1;");
            ActiveSessionId = activeRows.FirstOrDefault()?.Id ?? 0;
            HasActiveSession = ActiveSessionId > 0;
            _activeSessionStartedAt = activeRows.FirstOrDefault()?.Text("started_at") is { } startedText &&
                                      DateTime.TryParseExact(startedText, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                                          DateTimeStyles.AssumeLocal, out var startedAt)
                ? startedAt
                : null;
            HasRecoveredSession = HasActiveSession && _activeSessionStartedAt is { } startedAtValue &&
                                  startedAtValue < _viewModelCreatedAt;
            if (HasActiveSession) _sessionTimer.Start(); else _sessionTimer.Stop();
            activeCount = Math.Max(activeCount, HasActiveSession ? 1 : 0);
            RhythmLabel = sessionCount == 0 && !HasActiveSession
                ? "Bugün oturum yok"
                : $"Bugün {minutes} dk tamamlandı";
            RefreshActiveSessionDetail(sessionCount, activeCount);

            HasTodayTasks = TodayTasks.Count > 0;
            HasProgress = SubjectProgresses.Count > 0;

            // Faz 3: günlük görevler (gerçek veriden; hedefe ulaşınca otomatik tamamlanır).
            await LoadDailyMissionsAsync(cancellationToken);

            // Faz 5 (PLOS): üç ana öğrenme alanının gerçek veri özeti.
            await LoadLearningAreasAsync(cancellationToken);

            // Faz 27: son 7 günün gün gün çalışma süresi (grafik).
            await LoadWeeklyChartAsync(cancellationToken);

            // Son çalışılan ders/konu: kullanıcı kaldığı yerden devam edebilsin.
            var lastStudy = await _entities.QueryAsync("""
                SELECT ss.started_at,
                       COALESCE(NULLIF(TRIM(s.name), ''), 'Genel') AS subject,
                       COALESCE(NULLIF(TRIM(t.name), ''), '') AS topic
                FROM study_sessions ss
                LEFT JOIN subjects s ON s.id = ss.subject_id
                LEFT JOIN topics t ON t.id = ss.topic_id
                ORDER BY ss.id DESC LIMIT 1;
                """);
            var lastRow2 = lastStudy.FirstOrDefault();
            HasContinueLearning = lastRow2 is not null;
            if (lastRow2 is not null)
            {
                var subjectName = lastRow2.Text("subject") ?? "Genel";
                var topicName = lastRow2.Text("topic") ?? "";
                ContinueLearningLabel = string.IsNullOrEmpty(topicName)
                    ? subjectName
                    : $"{subjectName} · {topicName}";
                ContinueLearningDetail = DateTime.TryParse(lastRow2.Text("started_at"), out var last)
                    ? $"Son çalışma: {last:dd.MM.yyyy HH:mm}"
                    : "Son çalışma zamanı bilinmiyor";
            }
            else
            {
                ContinueLearningLabel = "";
                ContinueLearningDetail = "";
            }

            // Tekrar ihtiyacı: yalnızca gerçek açık kayıtlar (tahmin yok).
            var reviewRows = await _entities.QueryAsync("""
                SELECT (SELECT COUNT(*) FROM question_errors WHERE is_mastered = 0) AS open_errors,
                       (SELECT COUNT(*) FROM learning_review_items
                        WHERE is_mastered = 0 AND due_at <= datetime('now')) AS due_items,
                       (SELECT COUNT(*) FROM flashcards
                        WHERE COALESCE(is_mastered, 0) = 0
                          AND date(next_review_at) <= date('now', 'localtime')) AS due_words;
                """);
            var reviewRow = reviewRows.FirstOrDefault();
            var openErrors = reviewRow is null ? 0 : Convert.ToInt32(reviewRow.Number("open_errors"));
            var dueItems = reviewRow is null ? 0 : Convert.ToInt32(reviewRow.Number("due_items"));
            var dueWords = reviewRow is null ? 0 : Convert.ToInt32(reviewRow.Number("due_words"));
            HasReviewNeeded = openErrors > 0 || dueItems > 0 || dueWords > 0;
            ReviewNeededLabel = HasReviewNeeded
                ? $"{openErrors} açık yanlış · {dueItems} vadesi gelen tekrar · {dueWords} tekrar zamanı gelen kelime"
                : "";

            // Bugünün tekrar listesi: vadesi gelen tekrarlar + tekrar zamanı gelen
            // açık yanlışlar + tekrar zamanı gelen İngilizce kelimeler (Tekrar
            // Merkezi: üç kuyruk tek ekranda). Zaman standartları şema yorumuna
            // göre okunur: learning_review_items.due_at UTC;
            // question_errors.next_review_at YEREL; flashcards.next_review_at YEREL.
            TodayReviews.Clear();
            var reviewItems = await _entities.QueryAsync("""
                SELECT 'Tekrar' AS source,
                       prompt AS title,
                       error_reason AS reason,
                       due_at AS due
                  FROM learning_review_items
                 WHERE is_mastered = 0 AND due_at <= datetime('now')
                UNION ALL
                SELECT 'Yanlış',
                       COALESCE(NULLIF(TRIM(question_text), ''), 'Yanlış kaydı'),
                       COALESCE(NULLIF(TRIM(mistake_reason), ''), 'Bilinmiyor'),
                       COALESCE(next_review_at, '')
                  FROM question_errors
                 WHERE is_mastered = 0
                   AND (next_review_at IS NULL
                        OR next_review_at <= datetime('now', 'localtime'))
                UNION ALL
                SELECT 'Kelime',
                       front,
                       back,
                       COALESCE(next_review_at, '')
                  FROM flashcards
                 WHERE COALESCE(is_mastered, 0) = 0
                   AND date(next_review_at) <= date('now', 'localtime')
                 ORDER BY due
                 LIMIT 8;
                """);
            var today = DateTime.Today;
            foreach (var item in reviewItems)
            {
                var dueText = item.Text("due");
                var dueLabel = string.IsNullOrWhiteSpace(dueText)
                    ? "Tekrar tarihi yok"
                    : DateOnly.TryParse(dueText, out var dueDate) && dueDate == DateOnly.FromDateTime(today)
                        ? "Bugün"
                        : dueText!.Length >= 10 ? dueText[..10] : dueText!;
                TodayReviews.Add(new DashboardReviewRow(
                    item.Text("source") ?? "Tekrar",
                    item.Text("title") ?? "",
                    item.Text("reason") ?? "Bilinmiyor",
                    dueLabel));
            }

            HasTodayReviews = TodayReviews.Count > 0;

            // Bugünün önerisi: bugünün planındaki ilk tamamlanmamış blok + tekrar özeti.
            var todayOffset = ((int)DateTime.Today.DayOfWeek + 6) % 7;
            var monday = DateTime.Today.AddDays(-todayOffset).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var suggestionRows = await _entities.QueryAsync(
                """
                SELECT title FROM weekly_plan_blocks
                 WHERE week_start = $week AND day_offset = $day AND is_done = 0
                 ORDER BY COALESCE(NULLIF(start_time, ''), '99:99'), sort_order, id
                 LIMIT 1;
                """,
                ("$week", monday), ("$day", todayOffset));
            var nextBlock = suggestionRows.Count > 0 ? suggestionRows[0].Text("title") : null;
            TodaySuggestionLabel = nextBlock is null
                ? (dueItems > 0
                    ? $"Bugün plan bloğu yok; {dueItems} tekrar bekliyor."
                    : "")
                : dueItems > 0
                    ? $"Sıradaki: {nextBlock} · ayrıca {dueItems} tekrar bekliyor."
                    : $"Sıradaki: {nextBlock}";

            // Unutulan konular: güven 1-2 ve 14 gündür çalışılmamış (veya hiç çalışılmamış).
            // last_studied_at YEREL saat standardındadır.
            FadingTopics.Clear();
            var fadingRows = await _entities.QueryAsync(
                """
                SELECT COALESCE(s.name, 'Ders yok') AS subject, t.name AS topic,
                       t.confidence_level, t.last_studied_at
                FROM topics t
                LEFT JOIN subjects s ON s.id = t.subject_id
                WHERE t.status <> 'archived'
                  AND t.confidence_level BETWEEN 1 AND 2
                  AND (t.last_studied_at IS NULL
                       OR t.last_studied_at <= datetime('now', 'localtime', '-14 days'))
                ORDER BY t.last_studied_at, t.confidence_level
                LIMIT 6;
                """);
            foreach (var row in fadingRows)
            {
                var last = row.Text("last_studied_at");
                var lastLabel = string.IsNullOrWhiteSpace(last)
                    ? "hiç çalışılmadı"
                    : last!.Length >= 10 ? $"son {last[..10]}" : $"son {last}";
                FadingTopics.Add(new DashboardFadingTopicRow(
                    row.Text("subject") ?? "Ders yok",
                    row.Text("topic") ?? "",
                    Convert.ToInt32(row.Number("confidence_level")),
                    lastLabel));
            }

            HasFadingTopics = FadingTopics.Count > 0;

            OnPropertyChanged(nameof(CompletedTaskCount));
            OnPropertyChanged(nameof(TotalTaskCount));
            OnPropertyChanged(nameof(RemainingTaskCount));
            OnPropertyChanged(nameof(CompletionPercent));

            var achievements = await _achievements.GetSnapshotAsync();
            StreakDays = achievements.CurrentStreak;
            Level = achievements.Level.Level;

            // Faz 7: koç özeti. Veri yoksa kart gösterilmez; yetersiz veri mesajı
            // koç sekmesinde ayrıntılıdır.
            if (_coach is not null)
            {
                var report = await _coach.GetReportAsync();
                CoachNextStep = report.HasEnoughData ? report.NextStepSummary : null;
                HasCoachSummary = !string.IsNullOrWhiteSpace(CoachNextStep);
            }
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

    private void RefreshActiveSessionDetail(int? sessionCount = null, int? activeCount = null)
    {
        if (!HasActiveSession || _activeSessionStartedAt is null)
        {
            if (!HasActiveSession && sessionCount.GetValueOrDefault() == 0)
                RhythmDetail = "Çalışma oturumu kaydedilmedi";
            else if (sessionCount.HasValue)
                RhythmDetail = $"{sessionCount.Value} oturum kaydı; {activeCount.GetValueOrDefault()} oturum sürüyor.";
            return;
        }

        var elapsed = DateTime.Now - _activeSessionStartedAt.Value;
        if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
        var elapsedLabel = $"{(int)elapsed.TotalHours:00}:{elapsed.Minutes:00}:{elapsed.Seconds:00}";
        RhythmDetail = HasRecoveredSession
            ? $"Önceki açılıştan kalan oturum: {elapsedLabel}. Uygulama kapalıyken geçen zaman da sayılıyor; istersen kaydı sıfırla."
            : $"Aktif oturum: {elapsedLabel}. Bitirince süre kaydedilir.";
    }

    [RelayCommand(CanExecute = nameof(CanResetRecoveredSession))]
    private async Task ResetRecoveredSessionAsync()
    {
        if (!HasRecoveredSession || ActiveSessionId <= 0) return;
        IsBusy = true;
        try
        {
            await _entities.ExecuteAsync(
                "UPDATE study_sessions SET ended_at = started_at, duration_seconds = 0 WHERE id = $id AND ended_at IS NULL;",
                ("$id", ActiveSessionId));
            await LoadAsync();
        }
        catch (Exception exception)
        {
            ErrorMessage = $"Önceki oturum sıfırlanamadı: {exception.Message}";
            await _entities.LogErrorAsync(exception.ToString(), "DashboardViewModel.ResetRecoveredSessionAsync");
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// "Tamamlandı" işaretlerken önceki durumu app_settings içinde saklar; böylece
    /// işareti kaldıran kullanıcı görevin "tamamlanmadı" niyetini, önceki
    /// planned/postponed durumunu koruyarak geri alır. Şema değişikliği gerekmez.
    /// </summary>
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
        // B18: durum okuma/yazma ve görev güncellemesi tek transaction'da;
        // başka sekmeden gelen eşzamanlı planner yazımıyla tutarsızlık oluşamaz.
        await _entities.ExecuteInTransactionAsync(async db =>
        {
            string statusToWrite;
            if (completed)
            {
                var rows = await db.QueryAsync(
                    "SELECT COALESCE(status, 'planned') AS status FROM study_tasks WHERE id = $id;",
                    ("$id", task.Id));
                var current = rows.FirstOrDefault()?.Text("status");
                if (current is "planned" or "postponed")
                {
                    await db.ExecuteAsync(
                        """
                        INSERT INTO app_settings (key, value) VALUES ($key, $value)
                        ON CONFLICT(key) DO UPDATE SET value = excluded.value, updated_at = CURRENT_TIMESTAMP;
                        """,
                        ("$key", StatusBeforeDoneKey + task.Id.ToString(CultureInfo.InvariantCulture)),
                        ("$value", current));
                }
                statusToWrite = "done";
            }
            else
            {
                // Geri alma da aynı transaction'da; db bağlantısı transaction'a bağlı.
                var key = StatusBeforeDoneKey + task.Id.ToString(CultureInfo.InvariantCulture);
                var saved = await db.QueryAsync(
                    "SELECT value FROM app_settings WHERE key = $key;", ("$key", key));
                var value = saved.FirstOrDefault()?.Text("value");
                await db.ExecuteAsync("DELETE FROM app_settings WHERE key = $key;", ("$key", key));
                // Başka ekranda tamamlanan görevler için kayıt yoksa güvenli varsayılan "planned".
                statusToWrite = value is "planned" or "postponed" ? value! : "planned";
            }

            // Haftalık blok tamamlamayla aynı idempotent projeksiyon kuralı:
            // tamamlamada tek etkinlik, geri almada aynı anahtarlı kayıt kaldırılır.
            var activityKey = $"task:{task.Id}:done";
            if (!completed)
            {
                await db.ExecuteAsync(
                    "DELETE FROM learning_activities WHERE activity_key = $key AND source = 'planner';",
                    ("$key", activityKey));
            }
            else
            {
                var activityRows = await db.QueryAsync(
                    "SELECT title, planned_minutes FROM study_tasks WHERE id = $id;", ("$id", task.Id));
                if (activityRows.Count > 0)
                {
                    var activityRow = activityRows[0];
                    var minutes = activityRow.Number("planned_minutes") is > 0
                        ? Convert.ToInt32(activityRow.Number("planned_minutes"))
                        : 0;
                    await new LearningActivityService(db).RecordAsync(new LearningActivityRecord(
                        activityKey,
                        "planner",
                        "task_completed",
                        Detail: activityRow.Text("title") ?? "",
                        DurationSeconds: Math.Max(0, minutes) * 60,
                        OccurredAtUtc: DateTime.UtcNow));
                }
            }

            await db.ExecuteAsync(
                "UPDATE study_tasks SET status = $status, completed_at = $completed WHERE id = $id;",
                ("$status", statusToWrite),
                ("$completed", completedAt),
                ("$id", task.Id));
        });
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
                var existing = await _entities.QueryAsync(
                    "SELECT task_id FROM study_session_task_links WHERE session_id = $session LIMIT 1;",
                    ("$session", ActiveSessionId));
                if (existing.Count > 0 && existing[0].Values["task_id"] is not null &&
                    Convert.ToInt64(existing[0].Values["task_id"]) != task.Id)
                {
                    RhythmDetail = "Devam eden oturum başka bir göreve bağlı. Önce oturumu bitir; yeni görev için ayrı oturum başlat.";
                    return;
                }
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

    private static DateTime TruncateToSecond(DateTime value) =>
        value.AddTicks(-(value.Ticks % TimeSpan.TicksPerSecond));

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
