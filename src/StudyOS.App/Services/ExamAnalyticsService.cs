using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>exam_targets tablosunun bir satırı: TYT/AYT hedefi.</summary>
public sealed record ExamTargetRow(
    long Id,
    string ExamType,
    int? ExamYear,
    DateOnly? TargetDate,
    double? TargetNet,
    string? TargetDepartment,
    string? TargetUniversity,
    string? Notes)
{
    public string TypeLabel => ExamType == "ayt" ? "AYT" : "TYT";

    /// <summary>Hedef tarihi girildiyse kalan gün. Girilmediyse null — uydurma tarih üretilmez.</summary>
    public int? DaysRemaining => TargetDate is { } date
        ? (int)(date.DayNumber - DateOnly.FromDateTime(DateTime.Today).DayNumber)
        : null;

    public string CountdownLabel => DaysRemaining is { } days
        ? days == 0 ? "Bugün!" : days > 0 ? $"{days} gün kaldı" : $"-{Math.Abs(days)} gün (tarih geçti)"
        : "Tarih girilmedi";
}

/// <summary>Denemenin toplam özeti.</summary>
public sealed record ExamSummaryRow(
    long Id,
    string ExamName,
    string ExamType,
    string ExamDate,
    double Net,
    double Correct,
    double Wrong,
    double Blank,
    string? Notes);

/// <summary>Denemenin ders kırılımı (exam_subject_results).</summary>
public sealed record ExamSubjectResultRow(long Id, string SubjectName, double Correct, double Wrong, double Blank, double Net);

/// <summary>Net trendi noktası.</summary>
public sealed record ExamNetTrendPoint(long ExamId, string ExamName, string ExamDate, double Net);

/// <summary>Ders bazında trend: son iki deneme arasındaki net değişimi.</summary>
public sealed record SubjectNetTrendRow(
    string SubjectName,
    double LatestNet,
    double? PreviousNet)
{
    public double? Change => PreviousNet is { } prev ? LatestNet - prev : null;
    public bool IsDeclining => Change is { } change && change < 0;
    public string ChangeLabel => Change is not { } change ? "—"
        : change > 0 ? $"+{change:0.##}" : change < 0 ? $"{change:0.##}" : "0";

    /// <summary>Düşüş varsa ek etiket (Run içinde Visibility kullanılamadığı için metin olarak verilir).</summary>
    public string TrendNote => IsDeclining ? " (düşüyor)" : "";
}

/// <summary>Yeni deneme kaydı için ders kırılımı girdisi.</summary>
public sealed record ExamSubjectInput(string SubjectName, double Correct, double Wrong, double Blank)
{
    public double Net => Correct - Wrong / 4.0;
}

/// <summary>
/// Faz 7: YKS veri katmanı. exam_results / exam_subject_results tablolarını
/// (şu ana kadar okunmayan) kullanıma açar; exam_targets ve weekly_goals CRUD.
/// Hiçbir puan/sıralama tahmini üretmez; yalnızca gerçek kayıtları gösterir.
/// </summary>
public sealed class ExamAnalyticsService(EntityRepository repository)
{
    private static string WeekKey(DateOnly date) =>
        PlannerService.StartOfWeek(date).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    // ---- exam_targets ----

    public async Task<List<ExamTargetRow>> GetTargetsAsync()
    {
        var rows = await repository.QueryAsync(
            "SELECT id, exam_type, exam_year, target_date, target_net, target_department, target_university, notes FROM exam_targets ORDER BY exam_type, exam_year");
        return rows.Select(MapTarget).ToList();
    }

    public async Task<long> SaveTargetAsync(
        string examType, int? examYear, DateOnly? targetDate, double? targetNet,
        string? department, string? university, string? notes)
    {
        var type = examType?.Trim().ToLowerInvariant() == "ayt" ? "ayt" : "tyt";
        var values = new Dictionary<string, object?>
        {
            ["exam_type"] = type,
            ["exam_year"] = examYear is { } year && year > 2000 && year < 2100 ? year : null,
            ["target_date"] = targetDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["target_net"] = targetNet,
            ["target_department"] = string.IsNullOrWhiteSpace(department) ? null : department.Trim(),
            ["target_university"] = string.IsNullOrWhiteSpace(university) ? null : university.Trim(),
            ["notes"] = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
        };
        return await repository.InsertAsync("exam_targets", values);
    }

    public async Task UpdateTargetAsync(
        long id, string examType, int? examYear, DateOnly? targetDate, double? targetNet,
        string? department, string? university, string? notes)
    {
        var type = examType?.Trim().ToLowerInvariant() == "ayt" ? "ayt" : "tyt";
        var values = new Dictionary<string, object?>
        {
            ["exam_type"] = type,
            ["exam_year"] = examYear is { } year && year > 2000 && year < 2100 ? year : null,
            ["target_date"] = targetDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ["target_net"] = targetNet,
            ["target_department"] = string.IsNullOrWhiteSpace(department) ? null : department.Trim(),
            ["target_university"] = string.IsNullOrWhiteSpace(university) ? null : university.Trim(),
            ["notes"] = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
        };
        await repository.UpdateAsync("exam_targets", id, values);
    }

    public async Task DeleteTargetAsync(long id) => await repository.DeleteAsync("exam_targets", id);

    private static ExamTargetRow MapTarget(EntityRow row)
    {
        DateOnly? targetDate = null;
        var raw = row.Text("target_date");
        if (raw is not null && DateOnly.TryParse(raw, CultureInfo.InvariantCulture, out var parsed))
        {
            targetDate = parsed;
        }
        var yearValue = row.Values.TryGetValue("exam_year", out var y) && y is not null && y is not DBNull
            ? Convert.ToInt32(y) : (int?)null;
        var net = row.Values.TryGetValue("target_net", out var n) && n is not null && n is not DBNull
            ? Convert.ToDouble(n) : (double?)null;
        return new ExamTargetRow(
            row.Id,
            row.Text("exam_type") ?? "tyt",
            yearValue,
            targetDate,
            net,
            row.Text("target_department"),
            row.Text("target_university"),
            row.Text("notes"));
    }

    // ---- exam_results / exam_subject_results ----

    public async Task<List<ExamSummaryRow>> GetExamListAsync(int limit = 20)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, exam_name, exam_type, exam_date, net_score, correct_count, wrong_count, blank_count, notes
            FROM exam_results ORDER BY exam_date DESC, id DESC LIMIT $limit;
            """,
            ("$limit", limit));
        return rows.Select(r => new ExamSummaryRow(
            r.Id, r.Text("exam_name") ?? "Deneme", r.Text("exam_type") ?? "tyt",
            r.Text("exam_date") ?? "—", r.Number("net_score"), r.Number("correct_count"),
            r.Number("wrong_count"), r.Number("blank_count"), r.Text("notes"))).ToList();
    }

    public async Task<List<ExamSubjectResultRow>> GetSubjectBreakdownAsync(long examId)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, subject_name, correct, wrong, blank, net
            FROM exam_subject_results WHERE exam_result_id = $id ORDER BY net DESC;
            """,
            ("$id", examId));
        return rows.Select(r => new ExamSubjectResultRow(
            r.Id, r.Text("subject_name") ?? "Ders", r.Number("correct"), r.Number("wrong"),
            r.Number("blank"), r.Number("net"))).ToList();
    }

    public async Task<List<ExamNetTrendPoint>> GetNetTrendAsync(int limit = 10)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, exam_name, exam_date, net_score FROM exam_results
            ORDER BY exam_date DESC, id DESC LIMIT $limit;
            """,
            ("$limit", limit));
        // Son N denemeyi seç, grafiği yine kronolojik (en eski → en yeni) göster.
        return rows.AsEnumerable().Reverse().Select(r => new ExamNetTrendPoint(
            r.Id, r.Text("exam_name") ?? "Deneme", r.Text("exam_date") ?? "—", r.Number("net_score"))).ToList();
    }

    /// <summary>Ders bazında son iki denemenin kırılımı; düşen dersleri tespit eder.</summary>
    public async Task<List<SubjectNetTrendRow>> GetSubjectTrendsAsync()
    {
        var exams = await GetExamListAsync(2);
        if (exams.Count == 0) return [];

        var latest = await GetSubjectBreakdownAsync(exams[0].Id);
        var previous = exams.Count > 1 ? await GetSubjectBreakdownAsync(exams[1].Id) : [];

        var previousBySubject = previous
            .GroupBy(s => s.SubjectName, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.Average(s => s.Net), StringComparer.OrdinalIgnoreCase);

        return latest
            .GroupBy(s => s.SubjectName, StringComparer.OrdinalIgnoreCase)
            .Select(g => new SubjectNetTrendRow(
                g.Key, g.Average(s => s.Net),
                previousBySubject.TryGetValue(g.Key, out var prev) ? prev : null))
            .OrderByDescending(r => r.IsDeclining)
            .ThenBy(r => r.SubjectName)
            .ToList();
    }

    /// <summary>Deneme + ders kırılımı kaydı. Kırılım varsa toplam sayılar ve net,
    /// ders satırlarının toplamından türetilir. Arayüzün 0/boş toplam alanları
    /// "kırılımdan türet" anlamına gelir; sıfırdan farklı toplam girilirse kırılımla
    /// tam olarak eşleşmek zorundadır, aksi halde açık argüman hatası verilir.</summary>
    public async Task<long> AddExamAsync(
        string examName, string examType, DateOnly examDate,
        double correct, double wrong, double blank,
        IReadOnlyList<ExamSubjectInput>? subjectInputs)
    {
        if (!IsValidCount(correct) || !IsValidCount(wrong) || !IsValidCount(blank))
            throw new ArgumentOutOfRangeException(nameof(correct), "Deneme sayıları 0 veya daha büyük sonlu değerler olmalı.");
        if (subjectInputs is not null && subjectInputs.Any(subject =>
                !IsValidCount(subject.Correct) || !IsValidCount(subject.Wrong) || !IsValidCount(subject.Blank)))
            throw new ArgumentOutOfRangeException(nameof(subjectInputs), "Ders kırılımı sayıları 0 veya daha büyük sonlu değerler olmalı.");

        var name = string.IsNullOrWhiteSpace(examName) ? "Deneme" : examName.Trim();
        var type = examType?.Trim().ToLowerInvariant() == "ayt" ? "ayt" : "tyt";
        var validSubjects = subjectInputs?
            .Where(subject => !string.IsNullOrWhiteSpace(subject.SubjectName))
            .ToList() ?? [];
        var hasSubjects = validSubjects.Count > 0;
        var subjectCorrect = validSubjects.Sum(s => s.Correct);
        var subjectWrong = validSubjects.Sum(s => s.Wrong);
        var subjectBlank = validSubjects.Sum(s => s.Blank);
        if (hasSubjects && (!IsValidCount(subjectCorrect) || !IsValidCount(subjectWrong) || !IsValidCount(subjectBlank)))
        {
            throw new ArgumentOutOfRangeException(nameof(subjectInputs), "Ders kırılımı toplamları sonlu değerler olmalı.");
        }

        // UI kırılım satırlarını 0 toplam alanlarıyla kullanır; bunu açık bir
        // türetme durumu sayıyoruz. Çağırıcı sıfırdan farklı toplam verirse
        // sessizce üzerine yazmak yerine tutarlılık kontrolü yapılır.
        var totalsUnspecified = correct == 0 && wrong == 0 && blank == 0;
        if (hasSubjects && !totalsUnspecified &&
            (!SameCount(correct, subjectCorrect) || !SameCount(wrong, subjectWrong) || !SameCount(blank, subjectBlank)))
        {
            throw new ArgumentException(
                "Deneme toplamları, ders kırılımının doğru/yanlış/boş toplamlarıyla eşleşmeli.",
                nameof(subjectInputs));
        }

        var effectiveCorrect = hasSubjects ? subjectCorrect : correct;
        var effectiveWrong = hasSubjects ? subjectWrong : wrong;
        var effectiveBlank = hasSubjects ? subjectBlank : blank;
        var net = effectiveCorrect - effectiveWrong / 4.0;

        // Deneme + ders kırılımı tek transaction'da yazılır; kırılım yarıda kalırsa
        // kırılımsız deneme kaydı kalmaz.
        return await repository.ExecuteInTransactionAsync(async db =>
        {
            var examId = await db.InsertAsync("exam_results", new Dictionary<string, object?>
            {
                ["exam_name"] = name,
                ["exam_type"] = type,
                ["exam_date"] = examDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["correct_count"] = effectiveCorrect,
                ["wrong_count"] = effectiveWrong,
                ["blank_count"] = effectiveBlank,
                ["net_score"] = net,
            });

            if (hasSubjects)
            {
                foreach (var subject in validSubjects)
                {
                    if (string.IsNullOrWhiteSpace(subject.SubjectName)) continue;
                    await db.InsertAsync("exam_subject_results", new Dictionary<string, object?>
                    {
                        ["exam_result_id"] = examId,
                        ["subject_name"] = subject.SubjectName.Trim(),
                        ["correct"] = subject.Correct,
                        ["wrong"] = subject.Wrong,
                        ["blank"] = subject.Blank,
                        ["net"] = subject.Net,
                    });
                }
            }

            return examId;
        });
    }

    // ---- weekly_goals ----

    public async Task<List<WeeklyGoalRow>> GetGoalsForWeekAsync(DateOnly weekStart)
    {
        var key = WeekKey(weekStart);
        var rows = await repository.QueryAsync(
            """
            SELECT id, week_start, title, target_minutes, target_count, notes
            FROM weekly_goals WHERE week_start = $week ORDER BY id;
            """,
            ("$week", key));
        return rows.Select(MapGoal).ToList();
    }

    /// <summary>Haftalık hedef ilerlemesi: gerçek study_sessions ve study_tasks verisinden hesaplanır.</summary>
    public async Task<double> GetActualMinutesForWeekAsync(DateOnly weekStart)
    {
        var start = weekStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var end = weekStart.AddDays(6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var rows = await repository.QueryAsync(
            """
            SELECT COALESCE(SUM(CASE WHEN duration_seconds > 0 THEN duration_seconds ELSE 0 END), 0) / 60.0 AS v
            FROM study_sessions
            WHERE ended_at IS NOT NULL AND date(started_at) BETWEEN $start AND $end;
            """,
            ("$start", start), ("$end", end));
        return rows.Count == 0 ? 0 : rows[0].Number("v");
    }

    public async Task<int> GetDoneTaskCountForWeekAsync(DateOnly weekStart)
    {
        var start = weekStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var end = weekStart.AddDays(6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var rows = await repository.QueryAsync(
            """
            SELECT COUNT(*) AS n FROM study_tasks
            WHERE planned_start BETWEEN $start AND $end AND status = 'done';
            """,
            ("$start", start), ("$end", end));
        return rows.Count == 0 ? 0 : (int)Convert.ToInt64(rows[0].Values.First().Value);
    }

    public async Task<long> SaveGoalAsync(DateOnly weekStart, string title, int? targetMinutes, int? targetCount, string? notes)
    {
        var cleanTitle = string.IsNullOrWhiteSpace(title) ? "Haftalık hedef" : title.Trim();
        return await repository.InsertAsync("weekly_goals", new Dictionary<string, object?>
        {
            ["week_start"] = WeekKey(weekStart),
            ["title"] = cleanTitle,
            ["target_minutes"] = targetMinutes is { } minutes && minutes > 0 ? minutes : null,
            ["target_count"] = targetCount is { } count && count > 0 ? count : null,
            ["notes"] = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
        });
    }

    public async Task DeleteGoalAsync(long id) => await repository.DeleteAsync("weekly_goals", id);

    private static bool IsValidCount(double value) => double.IsFinite(value) && value >= 0;

    private static bool SameCount(double left, double right) => Math.Abs(left - right) < 0.000001;

    private static WeeklyGoalRow MapGoal(EntityRow row)
    {
        DateOnly week = default;
        var raw = row.Text("week_start");
        if (raw is not null && DateOnly.TryParse(raw, CultureInfo.InvariantCulture, out var parsed))
        {
            week = parsed;
        }
        return new WeeklyGoalRow(
            row.Id,
            week,
            row.Text("title") ?? "Haftalık hedef",
            row.Values.TryGetValue("target_minutes", out var m) && m is not null && m is not DBNull ? Convert.ToInt32(m) : null,
            row.Values.TryGetValue("target_count", out var c) && c is not null && c is not DBNull ? Convert.ToInt32(c) : null,
            row.Text("notes"));
    }
}

/// <summary>weekly_goals tablosunun bir satırı.</summary>
public sealed record WeeklyGoalRow(
    long Id,
    DateOnly WeekStart,
    string Title,
    int? TargetMinutes,
    int? TargetCount,
    string? Notes);
