using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.ViewModels;

/// <summary>ShowBar yalnızca gerçek bir oran/ortalama varsa çubuk çizilmesini sağlar.</summary>
public sealed record MetricRow(string Label, string Value, double Percent, bool ShowBar = true);

public sealed partial class AnalyticsViewModel : ObservableObject
{
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;
    private readonly LearningHistoryService _history;
    private readonly LearningProjectionService _projection;
    private readonly ExternalLearningService _externalLearning;
    private readonly MaterialReviewService _materialReview;

    public AcademicCoachViewModel Coach { get; }
    public ExamAnalyticsViewModel Exams { get; }
    public MaterialStudyViewModel Material { get; }

    public AnalyticsViewModel(
        EntityRepository repository,
        EducationContentService? content = null,
        AcademicCoachService? coach = null,
        ExamAnalyticsService? examAnalytics = null,
        MaterialStudyService? material = null,
        LearningHistoryService? history = null,
        LearningProjectionService? projection = null,
        ExternalLearningService? externalLearning = null,
        MaterialReviewService? materialReview = null)
    {
        _repository = repository;
        _content = content ?? new EducationContentService(repository);
        _history = history ?? new LearningHistoryService(repository);
        _projection = projection ?? new LearningProjectionService(repository);
        _externalLearning = externalLearning ?? new ExternalLearningService(repository);
        _materialReview = materialReview ?? new MaterialReviewService(repository);
        Coach = new AcademicCoachViewModel(coach ?? new AcademicCoachService(repository));
        Exams = new ExamAnalyticsViewModel(examAnalytics ?? new ExamAnalyticsService(repository));
        Material = new MaterialStudyViewModel(
            material ?? new MaterialStudyService(),
            _materialReview,
            _content);
    }

    [ObservableProperty] private string activeTab = "analysis";

    public bool IsAnalysisTab => ActiveTab == "analysis";
    public bool IsCoachTab => ActiveTab == "coach";
    public bool IsExamsTab => ActiveTab == "exams";
    public bool IsMaterialTab => ActiveTab == "material";
    public bool IsHistoryTab => ActiveTab == "history";

    [RelayCommand]
    private async Task SwitchTab(string? tab)
    {
        if (string.IsNullOrWhiteSpace(tab)) return;
        ActiveTab = tab;
        OnPropertyChanged(nameof(IsAnalysisTab));
        OnPropertyChanged(nameof(IsCoachTab));
        OnPropertyChanged(nameof(IsExamsTab));
        OnPropertyChanged(nameof(IsMaterialTab));
        OnPropertyChanged(nameof(IsHistoryTab));
        switch (tab)
        {
            case "coach":
                Coach.LoadCommand.Execute(null);
                break;
            case "exams":
                Exams.LoadCommand.Execute(null);
                break;
            case "material":
                Material.LoadDraftsCommand.Execute(null);
                break;
            case "history":
                await LoadHistoryAsync();
                break;
        }
    }

    // Faz 2: gün bazlı öğrenme geçmişi + aylık trend (gerçek kayıtlardan).
    public ObservableCollection<DayHistoryRow> HistoryDays { get; } = [];
    public ObservableCollection<MonthTrendRow> MonthTrend { get; } = [];
    public ObservableCollection<ActivitySubjectCount> ActivitySubjects { get; } = [];

    [ObservableProperty] private bool hasHistory;
    [ObservableProperty] private string historyEmptyMessage = "";
    [ObservableProperty] private string activityHeadline = "";
    [ObservableProperty] private string activityDetail = "";
    [ObservableProperty] private long? historyActivityId;
    [ObservableProperty] private HistoryActivityRow? selectedHistoryActivity;

    public bool HasSelectedHistoryActivity => SelectedHistoryActivity is not null;

    partial void OnSelectedHistoryActivityChanged(HistoryActivityRow? value) =>
        OnPropertyChanged(nameof(HasSelectedHistoryActivity));

    public string? MonthComparisonLine
    {
        get
        {
            if (MonthTrend.Count < 2) return null;
            var last = MonthTrend[^1];
            var prev = MonthTrend[^2];
            // "Geçen aya göre" etiketi yalnızca son satır cari ay VE önceki
            // satır gerçekten bir önceki takvim ayıysa anlamlıdır; aksi halde
            // karşılaştırma satırı gösterilmez (uydurma/yanlış karşılaştırma yok).
            var currentMonth = DateTime.Now.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            if (!string.Equals(last.Month, currentMonth, StringComparison.Ordinal) ||
                !IsPreviousCalendarMonth(prev.Month, last.Month))
            {
                return null;
            }
            var diff = last.Minutes - prev.Minutes;
            var direction = diff > 0 ? "arttı" : diff < 0 ? "azaldı" : "aynı kaldı";
            return $"Geçen aya göre çalışma süresi {Math.Abs(diff)} dk {direction}" +
                   $" ({prev.Month}: {prev.Minutes} dk → {last.Month}: {last.Minutes} dk).";
        }
    }

    private static bool IsPreviousCalendarMonth(string? previous, string? current) =>
        DateOnly.TryParseExact(previous, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var prevMonth) &&
        DateOnly.TryParseExact(current, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out var currentMonth) &&
        prevMonth.AddMonths(1) == currentMonth;

    private async Task LoadHistoryAsync()
    {
        if (IsLoading) return;
        ErrorMessage = null;
        IsLoading = true;
        try
        {
            var history = _history;
            var days = await history.GetRecentDaysAsync(30);
            HistoryDays.Clear();
            foreach (var day in days) HistoryDays.Add(day);
            var months = await history.GetMonthlyTrendAsync(3);
            MonthTrend.Clear();
            foreach (var month in months) MonthTrend.Add(month);
            if (HistoryActivityId is { } activityId)
            {
                SelectedHistoryActivity = await history.GetActivityAsync(activityId);
                if (SelectedHistoryActivity is null)
                    ErrorMessage = "Seçili öğrenme etkinliği bulunamadı.";
            }
            else
            {
                SelectedHistoryActivity = null;
            }
            HasHistory = HistoryDays.Count > 0 || MonthTrend.Count > 0;
            HistoryEmptyMessage = HasHistory
                ? ""
                : "Son 30 günde kayıtlı çalışma yok. Ders veya odak oturumu başlattığında geçmiş burada görünür.";
            OnPropertyChanged(nameof(MonthComparisonLine));

            // Faz 12: birleşik etkinlik içgörüsü (learning_activities, gerçek veri).
            var insight = await _projection.GetActivityInsightsAsync();
            ActivityHeadline = insight.Headline;
            ActivityDetail = insight.Total == 0
                ? "İçgörü yalnızca kayıtlı etkinliklerden üretilir; tahmin veya örnek veri kullanılmaz."
                : $"Dağılım: {string.Join(" · ", insight.BySubject.Select(s => $"{s.Subject}: {s.Count}"))}.";
            ActivitySubjects.Clear();
            foreach (var subject in insight.BySubject) ActivitySubjects.Add(subject);
        }
        catch (Exception exception)
        {
            ErrorMessage = "Öğrenme geçmişi yüklenemedi: " + exception.Message;
            await _repository.LogErrorAsync(exception.ToString(), "AnalyticsViewModel.LoadHistory");
        }
        finally
        {
            IsLoading = false;
        }
    }

    public ObservableCollection<MetricRow> Metrics { get; } = [];
    public ObservableCollection<string> Notes { get; } = [];

    /// <summary>Haftalık özet kartı satırları (LoadAsync doldurur).</summary>
    public IReadOnlyList<string> WeekSummaryLines { get; private set; } = [];

    [ObservableProperty] private bool isSparse;
    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private bool hasLoaded;
    [ObservableProperty] private string? errorMessage;

    public bool CanLoad => !IsLoading;
    public bool ShowSparseMessage => HasLoaded && IsSparse && !IsLoading;

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(CanLoad));
        OnPropertyChanged(nameof(ShowSparseMessage));
        LoadCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsSparseChanged(bool value) => OnPropertyChanged(nameof(ShowSparseMessage));
    partial void OnHasLoadedChanged(bool value) => OnPropertyChanged(nameof(ShowSparseMessage));

    [RelayCommand(CanExecute = nameof(CanLoad))]
    public async Task LoadAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var weekStart = PlannerService.StartOfWeek(DateOnly.FromDateTime(DateTime.Now));
            var start = weekStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            var end = weekStart.AddDays(6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var subjects = await CountAsync("SELECT COUNT(*) AS n FROM subjects");
            var authoredTopics = await CountAsync("SELECT COUNT(*) AS n FROM topics");
            var contentTopics = await CountAsync("SELECT COUNT(*) AS n FROM content_topics");
            var learnedContentTopics = await CountAsync("""
                SELECT COUNT(*) AS n FROM topic_progress p
                JOIN content_topics c ON c.stable_key = p.topic_key
                WHERE p.status = 'learned';
                """);
            var tasks = await CountAsync("SELECT COUNT(*) AS n FROM study_tasks");
            var doneTasks = await CountAsync("SELECT COUNT(*) AS n FROM study_tasks WHERE status = 'done'");
            var exams = await CountAsync("SELECT COUNT(*) AS n FROM exam_results");
            var attempts = await CountAsync("SELECT COUNT(*) AS n FROM question_attempts");
            var correct = await CountAsync("SELECT COUNT(*) AS n FROM question_attempts WHERE is_correct = 1");
            var pendingReviews = await _content.GetPendingReviewCountAsync();

            // İçerik merkezi birincil kaynak; kullanıcı konuları yalnızca içerik
            // konusu yoksa geri dönüş olarak gösterilir. İsim benzerliği kullanılmaz.
            var (masteryPercent, hasMasteryEvidence) = await GetCatalogMasteryPercentAsync(contentTopics);

            var weeklyPlanned = await CountAsync(
                "SELECT COUNT(*) AS n FROM study_tasks WHERE planned_start BETWEEN $start AND $end;",
                ("$start", start), ("$end", end));
            var weeklyDone = await CountAsync(
                "SELECT COUNT(*) AS n FROM study_tasks WHERE planned_start BETWEEN $start AND $end AND status = 'done';",
                ("$start", start), ("$end", end));
            var weeklyMinutes = (int)(await FirstNumberAsync(
                """
                SELECT COALESCE(SUM(CASE WHEN duration_seconds > 0 THEN duration_seconds ELSE 0 END), 0) / 60.0 AS v
                FROM study_sessions
                WHERE ended_at IS NOT NULL AND date(started_at) BETWEEN $start AND $end;
                """,
                ("$start", start), ("$end", end)));

            var weeklyAttempts = await CountAsync(
                "SELECT COUNT(*) AS n FROM question_attempts WHERE date(attempted_at) BETWEEN $start AND $end;",
                ("$start", start), ("$end", end));
            var weeklyCorrect = await CountAsync(
                "SELECT COUNT(*) AS n FROM question_attempts WHERE is_correct = 1 AND date(attempted_at) BETWEEN $start AND $end;",
                ("$start", start), ("$end", end));
            var weeklyExams = await CountAsync(
                "SELECT COUNT(*) AS n FROM exam_results WHERE date(exam_date) BETWEEN $start AND $end;",
                ("$start", start), ("$end", end));

            var linkedPlanned = (int)(await FirstNumberAsync(
                """
                SELECT COALESCE(SUM(planned_minutes), 0) AS v FROM (
                    SELECT DISTINCT t.id, COALESCE(t.planned_minutes, 0) AS planned_minutes
                    FROM study_session_task_links l
                    JOIN study_tasks t ON t.id = l.task_id
                    WHERE t.planned_start BETWEEN $start AND $end
                );
                """,
                ("$start", start), ("$end", end)));
            var linkedActual = (int)(await FirstNumberAsync(
                """
                SELECT COALESCE(SUM(CASE WHEN s.ended_at IS NOT NULL AND s.duration_seconds > 0
                                        THEN s.duration_seconds ELSE 0 END), 0) / 60.0 AS v
                FROM study_session_task_links l
                JOIN study_tasks t ON t.id = l.task_id
                LEFT JOIN study_sessions s ON s.id = l.session_id
                WHERE t.planned_start BETWEEN $start AND $end;
                """,
                ("$start", start), ("$end", end)));
            var linkedSessions = await CountAsync(
                """
                SELECT COUNT(*) AS n
                FROM study_session_task_links l
                JOIN study_tasks t ON t.id = l.task_id
                JOIN study_sessions s ON s.id = l.session_id
                WHERE s.ended_at IS NOT NULL AND t.planned_start BETWEEN $start AND $end;
                """,
                ("$start", start), ("$end", end));
            // Diğer oturum metrikleri gibi yalnızca açık haftayı kapsar; aksi halde
            // eski oturumlar haftalık toplamı yanlış şişirir.
            var unlinkedMinutes = (int)(await FirstNumberAsync(
                """
                SELECT COALESCE(SUM(CASE WHEN duration_seconds > 0 THEN duration_seconds ELSE 0 END), 0) / 60.0 AS v
                FROM study_sessions
                WHERE ended_at IS NOT NULL
                  AND date(started_at) BETWEEN $start AND $end
                  AND id NOT IN (SELECT session_id FROM study_session_task_links WHERE session_id IS NOT NULL);
                """,
                ("$start", start), ("$end", end)));

            Metrics.Clear();
            // Ham sayılar için uydurma yüzde üretilmez; yalnızca gerçek oranlar çubukla gösterilir.
            Metrics.Add(new MetricRow("Ders", subjects.ToString(), 0, ShowBar: false));
            if (contentTopics > 0)
            {
                Metrics.Add(new MetricRow("Konu", $"{learnedContentTopics}/{contentTopics}",
                    learnedContentTopics * 100d / contentTopics));
            }
            else
            {
                Metrics.Add(new MetricRow("Konu", authoredTopics == 0 ? "—" : authoredTopics.ToString(),
                    0, ShowBar: false));
            }
            Metrics.Add(new MetricRow("Görev tamamlama", tasks == 0 ? "—" : $"{doneTasks}/{tasks}",
                tasks == 0 ? 0 : doneTasks * 100d / tasks, ShowBar: tasks > 0));
            Metrics.Add(new MetricRow("Soru doğruluğu", attempts == 0 ? "—" : $"{correct}/{attempts}",
                attempts == 0 ? 0 : correct * 100d / attempts, ShowBar: attempts > 0));
            Metrics.Add(new MetricRow("Deneme", exams.ToString(), 0, ShowBar: false));
            Metrics.Add(new MetricRow("Bekleyen tekrar", pendingReviews.ToString(), 0, ShowBar: false));

            Metrics.Add(new MetricRow("Haftalık planlanan görev", weeklyPlanned.ToString(), 0, ShowBar: false));
            Metrics.Add(new MetricRow("Haftalık tamamlanan görev", weeklyDone.ToString(), 0, ShowBar: false));
            Metrics.Add(new MetricRow("Haftalık gerçek süre", $"{weeklyMinutes} dk", 0, ShowBar: false));

            // Haftalık özet kartı: bu haftanın tek bakışta görülebilen tablosu.
            // Blok verisi weekly_plan_blocks'tan, süre study_sessions'tan, netler
            // exam_results'tan gelir; eksik olan satır "—" gösterilir.
            var planSummaryRows = await FirstNumberAsync(
                "SELECT COUNT(*) AS v FROM weekly_plan_blocks WHERE week_start = $week;",
                ("$week", start));
            var weekSummary = new List<string>();
            if (planSummaryRows > 0)
            {
                var blockDone = await CountAsync(
                    "SELECT COUNT(*) AS n FROM weekly_plan_blocks WHERE week_start = $week AND is_done = 1;",
                    ("$week", start));
                var blockTotal = (int)planSummaryRows;
                var plannedMin = (int)(await FirstNumberAsync(
                    "SELECT COALESCE(SUM(CASE WHEN duration_minutes > 0 THEN duration_minutes ELSE 0 END), 0) AS v FROM weekly_plan_blocks WHERE week_start = $week;",
                    ("$week", start)));
                var recordedMin = (int)(await FirstNumberAsync(
                    """
                    SELECT COALESCE(SUM(s.duration_seconds), 0) / 60.0 AS v
                    FROM study_sessions s
                    JOIN weekly_plan_blocks b ON s.notes = 'weekly_plan:' || CAST(b.id AS TEXT)
                    WHERE b.week_start = $week;
                    """,
                    ("$week", start)));
                weekSummary.Add($"• Bloklar: {blockDone}/{blockTotal} tamamlandı");
                weekSummary.Add($"• Süre: planlanan {plannedMin} dk, kaydedilen {recordedMin} dk");
            }
            else
            {
                weekSummary.Add("• Plan bloğu: bu hafta yok");
            }

            // Plan bloğu olmasa bile gerçek hafta sayaçları kullanıcıya gösterilmeli;
            // aksi halde yalnız planlı haftalarda soru/deneme verisi kaybolur.
            weekSummary.Add($"• Soru denemesi: {weeklyAttempts}");
            weekSummary.Add(weeklyExams > 0 ? $"• Deneme: {weeklyExams}" : "• Deneme: bu hafta yok");
            if (weeklyAttempts > 0)
            {
                weekSummary.Add($"• Bu hafta doğruluk: {weeklyCorrect}/{weeklyAttempts} (%{weeklyCorrect * 100 / weeklyAttempts})");
            }
            WeekSummaryLines = weekSummary;
            OnPropertyChanged(nameof(WeekSummaryLines));
            Metrics.Add(new MetricRow(
                "Bağlı görev süre farkı",
                linkedSessions == 0 ? "— (bağlı oturum yok)" : $"{linkedActual} / {linkedPlanned} dk",
                0, ShowBar: false));
            Metrics.Add(new MetricRow("Bağlantısız oturum süresi", $"{unlinkedMinutes} dk", 0, ShowBar: false));

            // Harici öğrenme (Sorbil): yalnızca kullanıcı tarafından manuel
            // bildirilen etkinlikler. Yerel ustalık/soru doğruluğu/deneme
            // hesaplamalarına karışmaz; süreler ayrı satırlarda ve toplamda gösterilir.
            // Eski şema/hata durumunda analiz çalışmaya devam eder.
            var hasExternalLearningData = false;
            try
            {
                var external = _externalLearning;
                var externalSummary = await external.GetSummaryAsync("sorbil");
                var internalStats = await external.GetInternalStudyStatsAsync();
                hasExternalLearningData = externalSummary.TotalEvents > 0 || externalSummary.ActiveCourses > 0;
                if (hasExternalLearningData)
                {
                    Metrics.Add(new MetricRow(
                        "Harici öğrenme (manuel, Sorbil)",
                        $"{externalSummary.TotalMinutes} dk · {externalSummary.TotalEvents} etkinlik · {externalSummary.ActiveCourses} aktif kurs",
                        0, ShowBar: false));
                    Metrics.Add(new MetricRow(
                        "Yerel oturum süresi (toplam)",
                        $"{internalStats.Minutes} dk · {internalStats.Sessions} oturum",
                        0, ShowBar: false));
                    Metrics.Add(new MetricRow(
                        "Birleşik süre (harici + yerel)",
                        $"{externalSummary.TotalMinutes + internalStats.Minutes} dk",
                        0, ShowBar: false));
                }
                else
                {
                    Metrics.Add(new MetricRow("Harici öğrenme", "kayıt yok (Sorbil Merkezi'nden manuel eklenebilir)", 0, ShowBar: false));
                }
            }
            catch (Exception exception)
            {
                await _repository.LogErrorAsync(exception.ToString(), "AnalyticsViewModel.LoadExternalLearning");
            }

            var avgSeconds = await OptionalNumberAsync(
                "SELECT AVG(duration_seconds) AS v FROM question_attempts WHERE duration_seconds IS NOT NULL AND duration_seconds > 0;");
            if (avgSeconds.HasValue)
            {
                Metrics.Add(new MetricRow(
                    "Ortalama soru süresi",
                    avgSeconds.Value >= 90
                        ? $"{avgSeconds.Value / 60:0.#} dk"
                        : $"{avgSeconds.Value:0} sn",
                    0, ShowBar: false));
            }

            var hasMasterySource = contentTopics > 0;
            if (hasMasterySource)
            {
                // Yalnız kaynak/video/quiz etkileşim bayrakları ustalık sayılmaz.
                // Kanıt yoksa ComputeMasteryAsync'ın NotStarted sonucu olan %0
                // ve çubuksuz boş durum; kanıt varsa Öğrenildi konularının
                // katalogdaki gerçek payı gösterilir.
                Metrics.Add(new MetricRow(
                    "Ustalık (katalog geneli)", $"%{masteryPercent:0}", masteryPercent,
                    ShowBar: hasMasteryEvidence));
            }

            Notes.Clear();
            if (hasExternalLearningData)
            {
                Notes.Add("Harici (Sorbil) süreleri yalnızca manuel kullanıcı kayıtlarından gelir; yerel ustalık ve başarı hesaplamalarına karışmaz.");
            }
            // Eşikler metriğe göre ayrıdır; bir metrikteki eksik veri diğerlerini gizlemez.
            var insufficient = new List<string>();
            if (tasks < 5) insufficient.Add($"görev tamamlama ({tasks}/5 görev)");
            if (attempts < 10) insufficient.Add($"soru doğruluğu ({attempts}/10 deneme)");
            if (exams < 2) insufficient.Add($"deneme trendi ({exams}/2 deneme)");
            if (weeklyPlanned == 0) insufficient.Add("haftalık plan (bu hafta görev yok)");
            if (weeklyMinutes == 0) insufficient.Add("haftalık oturum süresi (tamamlanmış oturum yok)");
            if (linkedSessions == 0) insufficient.Add("planlanan/gerçek süre farkı (göreve bağlı oturum yok)");
            IsSparse = insufficient.Count > 0;
            if (IsSparse)
            {
                Notes.Add("Yeterli veri yok: " + string.Join("; ", insufficient) + ".");
            }
            else
            {
                if (pendingReviews > 0) Notes.Add($"{pendingReviews} açık tekrar kaydı bekliyor.");
                if (tasks > doneTasks) Notes.Add("Planlanan görevlerin bir kısmı henüz tamamlanmadı.");
                if (attempts > 0 && correct * 2 < attempts) Notes.Add("Soru doğruluğu düşük; konu tekrarını öne al.");
                if (Notes.Count == 0) Notes.Add("Düzenli veri akışı var. Mevcut rotayı koru.");
            }

            var weakest = await QueryWeakestTopicAsync();
            if (weakest is not null)
            {
                Notes.Add($"Zorlandığın konu: {weakest.Title} (%{weakest.Accuracy} doğru, {weakest.Attempts} deneme). Yeni konuya geçmeden önce kısa bir tekrar öneriyorum.");
            }

            Notes.Add("Ustalık metriği yalnız mastery_evidence kanıtıyla ComputeMasteryAsync sonucundan gelir; kaynak/video etkileşim bayrakları ustalık sayılmaz.");
            if (hasMasterySource && !hasMasteryEvidence)
            {
                Notes.Add("Ustalık kanıtı yok; %0 NotStarted boş durumudur, etkileşim puanı değildir ve çubuk gösterilmez.");
            }
            Notes.Add("Planlanan/gerçek süre farkı yalnızca bir göreve bağlanan tamamlanmış oturumları kullanır; bağlantısız oturumlar genel sürede kalır.");
            Notes.Add("Kullanıcı konuları ile içerik konuları yalnızca açık eşleştirme varsa ilişkilendirilir; isim benzerliğinden sonuç çıkarılmaz.");
            HasLoaded = true;
        }
        catch (Exception ex)
        {
            ErrorMessage = "Analiz yüklenemedi: " + ex.Message;
            await _repository.LogErrorAsync(ex.Message, "analytics.load");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task<(double Percent, bool HasEvidence)> GetCatalogMasteryPercentAsync(long contentTopics)
    {
        if (contentTopics <= 0) return (0, false);
        var topics = await _repository.QueryAsync("SELECT stable_key FROM content_topics;");
        if (topics.Count == 0) return (0, false);
        var topicKeys = topics
            .Select(row => row.Text("stable_key"))
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .Select(key => key!)
            .ToHashSet(StringComparer.Ordinal);

        // Kanıtsız konular NotStarted sayılır; etkileşim bayraklarından puan
        // üretilmez. Yalnız kanıtı olan konularda ComputeMasteryAsync çalışır.
        var evidenceTopics = await _repository.QueryAsync(
            "SELECT DISTINCT topic_key FROM mastery_evidence;");
        if (evidenceTopics.Count == 0) return (0, false);

        var lessonSessions = new LessonSessionService(_repository);
        var mastered = 0;
        var hasEvidence = false;
        foreach (var row in evidenceTopics)
        {
            var topicKey = row.Text("topic_key");
            if (string.IsNullOrWhiteSpace(topicKey) || !topicKeys.Contains(topicKey)) continue;
            hasEvidence = true;
            var result = await lessonSessions.ComputeMasteryAsync(topicKey);
            if (result.State == MasteryState.Mastered) mastered++;
        }
        return (mastered * 100d / topics.Count, hasEvidence);
    }

    private async Task<long> CountAsync(
        string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await _repository.QueryAsync(sql, parameters);
        return rows.Count == 0 ? 0 : Convert.ToInt64(rows[0].Values.First().Value);
    }

    private async Task<double> FirstNumberAsync(
        string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await _repository.QueryAsync(sql, parameters);
        return rows.Count == 0 ? 0 : rows[0].Number("v");
    }

    private sealed record WeakTopicInfo(string Title, int Accuracy, int Attempts);

    /// <summary>
    /// En az 5 denemesi olan en düşük doğruluklu içerik konusu; yeterli veri
    /// yoksa null döner ve öneri üretilmez.
    /// </summary>
    private async Task<WeakTopicInfo?> QueryWeakestTopicAsync()
    {
        var rows = await _repository.QueryAsync("""
            SELECT c.title AS title,
                   SUM(CASE WHEN a.is_correct = 1 THEN 1 ELSE 0 END) * 100 / COUNT(*) AS accuracy,
                   COUNT(*) AS attempts
            FROM question_attempts a
            JOIN lesson_quiz_map m ON m.question_id = a.question_id
            JOIN content_topics c ON c.stable_key = m.topic_key
            GROUP BY c.stable_key
            HAVING COUNT(*) >= 5
            ORDER BY accuracy ASC, attempts DESC
            LIMIT 1;
            """);
        if (rows.Count == 0)
        {
            return null;
        }
        return new WeakTopicInfo(
            rows[0].Text("title") ?? "Bilinmeyen konu",
            Convert.ToInt32(rows[0].Number("accuracy")),
            Convert.ToInt32(rows[0].Number("attempts")));
    }

    private async Task<double?> OptionalNumberAsync(
        string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await _repository.QueryAsync(sql, parameters);
        if (rows.Count == 0 || !rows[0].Values.TryGetValue("v", out var value) || value is null || value is DBNull)
        {
            return null;
        }
        return Convert.ToDouble(value);
    }
}
