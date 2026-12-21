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

    public string? MonthComparisonLine
    {
        get
        {
            if (MonthTrend.Count < 2) return null;
            var last = MonthTrend[^1];
            var prev = MonthTrend[^2];
            var diff = last.Minutes - prev.Minutes;
            var direction = diff > 0 ? "arttı" : diff < 0 ? "azaldı" : "aynı kaldı";
            return $"Geçen aya göre çalışma süresi {Math.Abs(diff)} dk {direction}" +
                   $" ({prev.Month}: {prev.Minutes} dk → {last.Month}: {last.Minutes} dk).";
        }
    }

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
            var contentMastery = await OptionalNumberAsync("""
                SELECT AVG((
                    CASE WHEN COALESCE(p.resource_opened, 0) <> 0 THEN 1 ELSE 0 END +
                    CASE WHEN COALESCE(p.video_watched, 0) <> 0 THEN 1 ELSE 0 END +
                    CASE WHEN COALESCE(p.quiz_solved, 0) <> 0 THEN 1 ELSE 0 END +
                    CASE WHEN COALESCE(p.exercise_solved, 0) <> 0 THEN 1 ELSE 0 END
                ) / 4.0) AS v
                FROM content_topics c
                LEFT JOIN topic_progress p ON p.topic_key = c.stable_key;
                """);
            var authoredMastery = await OptionalNumberAsync("SELECT AVG(mastery_percent) AS v FROM topics");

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
                    0, ShowBar: authoredTopics > 0));
            }
            Metrics.Add(new MetricRow("Görev tamamlama", tasks == 0 ? "—" : $"{doneTasks}/{tasks}",
                tasks == 0 ? 0 : doneTasks * 100d / tasks));
            Metrics.Add(new MetricRow("Soru doğruluğu", attempts == 0 ? "—" : $"{correct}/{attempts}",
                attempts == 0 ? 0 : correct * 100d / attempts));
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
                WeekSummaryLines =
                [
                    $"• Bloklar: {blockDone}/{blockTotal} tamamlandı",
                    $"• Süre: planlanan {plannedMin} dk, kaydedilen {recordedMin} dk",
                    $"• Soru denemesi: {attempts}",
                    exams > 0 ? $"• Deneme: {exams}" : "• Deneme: bu hafta yok"
                ];
            }
            else
            {
                WeekSummaryLines = ["Bu hafta için haftalık plan bloğu yok."];
            }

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

            // Akıllı özet: yalnızca gerçek kayıtlardan üretilir; yeterli veri yoksa
            // satır üretilmez veya açıkça "veri yok" denir (sahte istatistik yok).
            var weeklyAttempts = await CountAsync(
                "SELECT COUNT(*) AS n FROM question_attempts WHERE date(attempted_at) BETWEEN $start AND $end;",
                ("$start", start), ("$end", end));
            var weeklyCorrect = await CountAsync(
                "SELECT COUNT(*) AS n FROM question_attempts WHERE is_correct = 1 AND date(attempted_at) BETWEEN $start AND $end;",
                ("$start", start), ("$end", end));
            if (weeklyAttempts > 0)
            {
                WeekSummaryLines = [.. WeekSummaryLines,
                    $"• Bu hafta doğruluk: {weeklyCorrect}/{weeklyAttempts} (%{weeklyCorrect * 100 / weeklyAttempts})"];
                OnPropertyChanged(nameof(WeekSummaryLines));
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

            var mastery = contentTopics > 0 ? contentMastery : authoredMastery;
            var hasMasterySource = contentTopics > 0 || authoredTopics > 0;
            if (mastery.HasValue && hasMasterySource)
            {
                // B22: ortalama başlanmamış konuları da %0 olarak katar (katalog geneli);
                // metrik adı bu anlamı açıkça yansıtır ki kullanıcı yanılgısı olmasın.
                Metrics.Add(new MetricRow("Ustalık (katalog geneli)", $"%{mastery.Value:0}", mastery.Value));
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

            Notes.Add("Konu ilerlemesi İçerik Merkezi kayıtlarından, ustalık kayıtlı adımlardan gelir.");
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
