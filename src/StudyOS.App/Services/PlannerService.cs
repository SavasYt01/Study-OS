using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Haftalık plan okuma, planlanan/gerçekleşen süre karşılaştırması ve kullanıcı
/// onayına bağlı yeniden planlama. Önizleme hiçbir zaman veritabanına yazmaz.
/// </summary>
public sealed class PlannerService
{
    private const string DateFormat = "yyyy-MM-dd";
    private static readonly TimeSpan SlotStep = TimeSpan.FromMinutes(15);

    private readonly EntityRepository _entities;
    private readonly IStudentProfileRepository _profiles;
    private readonly TimeProvider _timeProvider;

    public PlannerService(
        EntityRepository entities,
        IStudentProfileRepository profiles,
        TimeProvider? timeProvider = null)
    {
        _entities = entities;
        _profiles = profiles;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    public static DateOnly StartOfWeek(DateOnly date) =>
        date.AddDays(-(((int)date.DayOfWeek + 6) % 7));

    public Task LogErrorAsync(string message, string source) =>
        _entities.LogErrorAsync(message, source);

    public async Task<PlannerWeekModel> LoadWeekAsync(
        DateOnly weekStart, CancellationToken cancellationToken = default)
    {
        var rows = await _entities.QueryAsync(
            """
            SELECT t.id, t.title, COALESCE(NULLIF(TRIM(s.name), ''), 'GENEL') AS subject_name,
                   t.planned_start, COALESCE(d.planned_time, '') AS planned_time,
                   COALESCE(t.planned_minutes, 0) AS planned_minutes,
                   COALESCE(d.priority, 'normal') AS priority, t.status
            FROM study_tasks t
            LEFT JOIN subjects s ON s.id = t.subject_id
            LEFT JOIN study_task_plan_details d ON d.task_id = t.id
            WHERE t.planned_start BETWEEN $start AND $end
            ORDER BY t.planned_start, COALESCE(d.planned_time, '99:99'),
                     CASE COALESCE(d.priority, 'normal') WHEN 'high' THEN 0 WHEN 'normal' THEN 1 ELSE 2 END,
                     t.planned_minutes, t.id;
            """,
            ("$start", weekStart.ToString(DateFormat, CultureInfo.InvariantCulture)),
            ("$end", weekStart.AddDays(6).ToString(DateFormat, CultureInfo.InvariantCulture)));

        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
        var days = Enumerable.Range(0, 7)
            .Select(offset => new WeekDayModel(weekStart.AddDays(offset), weekStart.AddDays(offset) == today))
            .ToList();
        var byDate = days.ToDictionary(d => d.Date);

        foreach (var row in rows)
        {
            if (!DateOnly.TryParseExact(row.Text("planned_start"), DateFormat,
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ||
                !byDate.TryGetValue(date, out var day))
            {
                continue;
            }

            day.Tasks.Add(new WeekTaskRow(
                row.Id,
                row.Text("title") ?? "(görev)",
                row.Text("subject_name") ?? "GENEL",
                date,
                string.IsNullOrWhiteSpace(row.Text("planned_time")) ? null : row.Text("planned_time"),
                Convert.ToInt32(row.Number("planned_minutes")),
                row.Text("priority") ?? "normal",
                row.Text("status") ?? "planned"));
        }

        return new PlannerWeekModel(weekStart, days);
    }

    public async Task<DurationComparison> GetDurationComparisonAsync(
        long taskId, CancellationToken cancellationToken = default)
    {
        var rows = await _entities.QueryAsync(
            """
            SELECT COALESCE(t.planned_minutes, 0) AS planned_minutes,
                   COALESCE(SUM(CASE WHEN s.ended_at IS NOT NULL
                                     THEN CASE WHEN s.duration_seconds > 0 THEN s.duration_seconds ELSE 0 END
                                     ELSE 0 END), 0) AS actual_seconds,
                   COUNT(s.id) AS session_count,
                   COALESCE(SUM(CASE WHEN s.ended_at IS NULL THEN 1 ELSE 0 END), 0) AS active_count
            FROM study_tasks t
            LEFT JOIN study_session_task_links l ON l.task_id = t.id
            LEFT JOIN study_sessions s ON s.id = l.session_id
            WHERE t.id = $id
            GROUP BY t.id;
            """,
            ("$id", taskId));
        var row = rows.FirstOrDefault();
        if (row is null)
        {
            return new DurationComparison(taskId, 0, 0, 0, 0);
        }

        return new DurationComparison(
            taskId,
            Convert.ToInt32(row.Number("planned_minutes")),
            Convert.ToInt32(row.Number("actual_seconds") / 60d),
            Convert.ToInt32(row.Number("session_count")),
            Convert.ToInt32(row.Number("active_count")));
    }

    public async Task<int> GetUnlinkedSessionMinutesAsync(CancellationToken cancellationToken = default)
    {
        var rows = await _entities.QueryAsync(
            """
            SELECT COALESCE(SUM(CASE WHEN duration_seconds > 0 THEN duration_seconds ELSE 0 END), 0) AS seconds
            FROM study_sessions
            WHERE ended_at IS NOT NULL
              AND id NOT IN (SELECT session_id FROM study_session_task_links WHERE session_id IS NOT NULL);
            """);
        return rows.Count == 0 ? 0 : Convert.ToInt32(rows[0].Number("seconds") / 60d);
    }

    /// <summary>Öneri hesabı tamamen salt okunur; çağıran onaylayana kadar DB değişmez.</summary>
    public async Task<ReplanPreviewModel> BuildReplanPreviewAsync(
        DateOnly weekStart, CancellationToken cancellationToken = default)
    {
        var week = await LoadWeekAsync(weekStart, cancellationToken);
        var previewFingerprint = CreateFingerprint(week.Days.SelectMany(day => day.Tasks));
        var profile = await _profiles.LoadAsync(cancellationToken);
        var slots = await _profiles.LoadSlotsAsync(cancellationToken);
        var dailyTarget = profile?.DailyTargetMinutes ?? 90;
        var tasks = week.Days.SelectMany(day => day.Tasks)
            .Where(task => !string.Equals(task.Status, "done", StringComparison.OrdinalIgnoreCase))
            .ToList();

        var needsChange = new Dictionary<long, string>();
        foreach (var task in tasks)
        {
            var reason = FindReason(task, tasks, slots.SchoolSlots, slots.AvailabilitySlots);
            if (reason is not null) needsChange[task.Id] = reason;
        }

        if (dailyTarget <= 0)
        {
            return new ReplanPreviewModel([], "Günlük hedef sıfır; öneri üretmek için profil hedefini güncelleyin.", false);
        }

        var fixedIntervals = tasks
            .Where(task => !needsChange.ContainsKey(task.Id) && TryInterval(task, out _))
            .GroupBy(task => task.Date)
            .ToDictionary(
                group => group.Key,
                group => group.Select(task => ToInterval(task)).ToList());
        var usedMinutes = tasks
            .Where(task => !needsChange.ContainsKey(task.Id))
            .GroupBy(task => task.Date)
            .ToDictionary(group => group.Key, group => group.Sum(task => task.PlannedMinutes));

        var candidates = tasks.Where(task => needsChange.ContainsKey(task.Id))
            .OrderByDescending(task => task.Priority == "high" ? 2 : task.Priority == "normal" ? 1 : 0)
            .ThenBy(task => task.Date)
            .ThenBy(task => task.PlannedTime ?? "99:99")
            .ThenBy(task => task.Id)
            .ToList();
        var today = DateOnly.FromDateTime(_timeProvider.GetLocalNow().DateTime);
        var pastCandidates = candidates.Where(task => task.Date < today).ToList();
        var weekIsPast = week.Days.Count > 0 && week.Days.All(day => day.Date < today);

        var suggestions = new List<ReplanSuggestion>();
        var weekDates = week.Days.Select(day => day.Date).ToList();
        foreach (var task in candidates)
        {
            var reason = needsChange[task.Id];
            var placement = FindPlacement(
                task, weekDates, slots.SchoolSlots, slots.AvailabilitySlots,
                fixedIntervals, usedMinutes, dailyTarget);

            if (placement is null)
            {
                suggestions.Add(new ReplanSuggestion(
                    task.Id, task.Title, weekStart, previewFingerprint, task.Date, task.PlannedTime,
                    task.PlannedMinutes, task.Priority, task.Status, null, null,
                    reason + (task.Date < today
                        ? ". Geçmiş gün için açık haftada uygun zaman bulunamadı; ileri bir hafta seçebilirsin."
                        : ". Bu haftada uygun zaman bulunamadı; tarih ve saat değiştirilmedi."),
                    false, WasPostponed(task)));
                continue;
            }

            var (newDate, start) = placement.Value;
            var interval = new TimeRange(start, start.Add(TimeSpan.FromMinutes(task.PlannedMinutes)));
            if (!fixedIntervals.TryGetValue(newDate, out var existing))
            {
                existing = [];
                fixedIntervals[newDate] = existing;
            }
            existing.Add(interval);
            usedMinutes[newDate] = (usedMinutes.TryGetValue(newDate, out var used) ? used : 0) + task.PlannedMinutes;
            suggestions.Add(new ReplanSuggestion(
                task.Id, task.Title, weekStart, previewFingerprint, task.Date, task.PlannedTime,
                task.PlannedMinutes, task.Priority, task.Status, newDate,
                start.ToString(@"hh\:mm", CultureInfo.InvariantCulture),
                newDate == task.Date
                    ? reason
                    : reason + $". Aynı günde uygun saat yok; {newDate:yyyy-MM-dd} gününe önerildi.",
                true, WasPostponed(task)));
        }

        var message = suggestions.Count == 0
            ? "Bu hafta için çakışma veya ertelenmiş görev bulunmadı."
            : suggestions.Any(s => s.CanApply)
                ? "Öneriler yalnızca önizlemedir. Uygulamak için istediklerini işaretleyip onayla; değişiklikler tek transaction'da yazılır."
                : "Uygun zaman bulunamadı. Hiçbir görev tarihi değiştirilmedi.";
        if (weekIsPast && suggestions.Count > 0)
        {
            message += " Bu haftanın tamamı geçmişte; öneri almak için ileri bir hafta seç.";
        }
        else if (pastCandidates.Count > 0 && suggestions.Count > 0)
        {
            message += " Geçmiş gün görevleri yalnızca açık haftanın ileri günlerine önerilebilir.";
        }
        return new ReplanPreviewModel(suggestions, message, suggestions.Count > 0);
    }

    /// <summary>Yalnızca kullanıcı onayladığı önerileri tek transaction içinde yazar.</summary>
    public async Task<int> ApplySuggestionsAsync(
        IReadOnlyList<ReplanSuggestion> approved, CancellationToken cancellationToken = default)
    {
        // IsSelected ikinci bir güvenlik katmanıdır: çağıran tüm önerileri
        // geçirse bile yalnızca kullanıcının işaretlediği satırlar yazılır.
        var accepted = approved.Where(s => s.IsSelected && s.CanApply && s.NewDate.HasValue &&
                                           !string.IsNullOrWhiteSpace(s.NewTime)).ToList();
        if (accepted.Count == 0) return 0;
        var expectedPreview = accepted[0];
        if (accepted.Any(s => s.WeekStart != expectedPreview.WeekStart ||
                              !string.Equals(s.PreviewFingerprint, expectedPreview.PreviewFingerprint, StringComparison.Ordinal)))
        {
            throw new InvalidOperationException("Farklı plan önizlemeleri birlikte uygulanamaz. Yeni bir önizleme hazırlayın.");
        }

        await _entities.ExecuteInTransactionAsync(async db =>
        {
            var currentWeekRows = await db.QueryAsync(
                "SELECT t.id, t.title, t.planned_start, COALESCE(d.planned_time, '') AS planned_time, " +
                "COALESCE(t.planned_minutes, 0) AS planned_minutes, COALESCE(d.priority, 'normal') AS priority, t.status " +
                "FROM study_tasks t LEFT JOIN study_task_plan_details d ON d.task_id = t.id " +
                "WHERE t.planned_start BETWEEN $start AND $end ORDER BY t.id;",
                ("$start", expectedPreview.WeekStart.ToString(DateFormat, CultureInfo.InvariantCulture)),
                ("$end", expectedPreview.WeekStart.AddDays(6).ToString(DateFormat, CultureInfo.InvariantCulture)));
            var currentSnapshot = currentWeekRows.Select(row =>
            {
                if (!DateOnly.TryParseExact(row.Text("planned_start"), DateFormat,
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                    throw new InvalidOperationException("Haftalık görev tarihleri okunamadı; öneriyi yeniden hazırlayın.");
                var time = row.Text("planned_time");
                return new WeekTaskRow(row.Id, row.Text("title") ?? "", "", date,
                    string.IsNullOrWhiteSpace(time) ? null : time,
                    Convert.ToInt32(row.Number("planned_minutes")), row.Text("priority") ?? "normal",
                    row.Text("status") ?? "planned");
            });
            if (!string.Equals(CreateFingerprint(currentSnapshot), expectedPreview.PreviewFingerprint, StringComparison.Ordinal))
                throw new InvalidOperationException("Bu haftanın görevleri önizlemeden sonra değişti. Yeni bir önizleme hazırlayıp kontrol edin.");

            foreach (var suggestion in accepted)
            {
                var currentRows = await db.QueryAsync(
                    "SELECT planned_start, status, COALESCE(planned_minutes, 0) AS planned_minutes, " +
                    "COALESCE((SELECT planned_time FROM study_task_plan_details WHERE task_id = study_tasks.id), '') AS planned_time " +
                    ", COALESCE((SELECT priority FROM study_task_plan_details WHERE task_id = study_tasks.id), 'normal') AS priority " +
                    "FROM study_tasks WHERE id = $id;",
                    ("$id", suggestion.TaskId));
                var current = currentRows.FirstOrDefault();
                var expectedDate = suggestion.OldDate.ToString(DateFormat, CultureInfo.InvariantCulture);
                var expectedTime = suggestion.OldTime ?? string.Empty;
                if (current is null ||
                    !string.Equals(current.Text("planned_start"), expectedDate, StringComparison.Ordinal) ||
                    !string.Equals(current.Text("planned_time") ?? string.Empty, expectedTime, StringComparison.Ordinal) ||
                    !string.Equals(current.Text("priority") ?? "normal", suggestion.OldPriority, StringComparison.OrdinalIgnoreCase) ||
                    !string.Equals(current.Text("status") ?? string.Empty, suggestion.OldStatus, StringComparison.OrdinalIgnoreCase) ||
                    Convert.ToInt32(current.Number("planned_minutes")) != suggestion.OldMinutes)
                {
                    throw new InvalidOperationException(
                        $"'{suggestion.Title}' görevi önizlemeden sonra değişti. Öneriyi yeniden hazırlayıp kontrol edin.");
                }

                // Onaylanan ertelenmiş görev artık planlanmış sayılır; aynı
                // transaction içinde yazılır. Başka bir durum (done/planned)
                // korunur, yalnızca önizlemede ertelenmiş olanlar değişir.
                await db.ExecuteAsync(
                    """
                    UPDATE study_tasks
                       SET planned_start = $date,
                           status = CASE WHEN $wasPostponed = 1
                                          AND LOWER(COALESCE(status, '')) = 'postponed'
                                         THEN 'planned' ELSE status END
                     WHERE id = $id;
                    """,
                    ("$date", suggestion.NewDate!.Value.ToString(DateFormat, CultureInfo.InvariantCulture)),
                    ("$wasPostponed", suggestion.WasPostponed ? 1 : 0),
                    ("$id", suggestion.TaskId));
                await db.ExecuteAsync(
                    """
                    INSERT INTO study_task_plan_details (task_id, planned_time, priority)
                    VALUES ($id, $time, $priority)
                    ON CONFLICT(task_id) DO UPDATE SET
                        planned_time = excluded.planned_time,
                        priority = excluded.priority,
                        updated_at = CURRENT_TIMESTAMP;
                    """,
                    ("$id", suggestion.TaskId), ("$time", suggestion.NewTime!), ("$priority", suggestion.OldPriority));
            }
        }, cancellationToken);
        return accepted.Count;
    }

    private static bool WasPostponed(WeekTaskRow task) =>
        string.Equals(task.Status, "postponed", StringComparison.OrdinalIgnoreCase);

    private static string CreateFingerprint(IEnumerable<WeekTaskRow> tasks)
    {
        var snapshot = string.Join("\n", tasks.OrderBy(task => task.Id).Select(task => string.Join("\u001f",
            task.Id.ToString(CultureInfo.InvariantCulture), task.Title,
            task.Date.ToString(DateFormat, CultureInfo.InvariantCulture), task.PlannedTime ?? "",
            task.PlannedMinutes.ToString(CultureInfo.InvariantCulture), task.Priority, task.Status)));
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(snapshot)));
    }

    /// <summary>
    /// Önce kendi gününü, uygun saat yoksa gösterilen haftanın diğer günlerini
    /// yakınlığa göre dener. Okul/uygunluk blokları, günlük hedef ve önceden
    /// yerleştirilmiş öneriler tüm günlerde aynı kurallarla uygulanır.
    /// </summary>
    private (DateOnly Date, TimeSpan Start)? FindPlacement(
        WeekTaskRow task,
        IReadOnlyList<DateOnly> weekDates,
        IReadOnlyList<SchoolSlot> school,
        IReadOnlyList<StudyAvailabilitySlot> availability,
        Dictionary<DateOnly, List<TimeRange>> fixedIntervals,
        Dictionary<DateOnly, int> usedMinutes,
        int dailyTarget)
    {
        if (task.PlannedMinutes <= 0) return null;
        var localNow = _timeProvider.GetLocalNow().DateTime;
        var today = DateOnly.FromDateTime(localNow);
        var now = localNow.TimeOfDay;
        var earliestToday = TimeSpan.FromTicks(
            ((now.Ticks + SlotStep.Ticks - 1) / SlotStep.Ticks) * SlotStep.Ticks);

        var dates = new[] { task.Date }
            .Concat(weekDates
                .Where(date => date != task.Date && date >= today)
                .OrderBy(date => Math.Abs(date.DayNumber - task.Date.DayNumber))
                .ThenBy(date => date))
            .ToList();

        foreach (var date in dates)
        {
            if (date < today) continue;
            var windows = FreeWindows(date, school, availability);
            if (date == today)
            {
                windows = windows
                    .Where(window => window.End > earliestToday)
                    .Select(window => window.Start < earliestToday
                        ? new TimeRange(earliestToday, window.End)
                        : window)
                    .ToList();
            }
            if (windows.Count == 0) continue;

            var occupied = fixedIntervals.TryGetValue(date, out var list) ? list : [];
            var used = usedMinutes.TryGetValue(date, out var minutes) ? minutes : 0;
            var selected = FindSlot(windows, task.PlannedMinutes, occupied, dailyTarget, used);
            if (selected is not null) return (date, selected.Value);
        }

        return null;
    }

    private static string? FindReason(
        WeekTaskRow task,
        IReadOnlyList<WeekTaskRow> tasks,
        IReadOnlyList<SchoolSlot> school,
        IReadOnlyList<StudyAvailabilitySlot> availability)
    {
        if (string.Equals(task.Status, "postponed", StringComparison.OrdinalIgnoreCase))
            return "Görev ertelendi";
        if (string.IsNullOrWhiteSpace(task.PlannedTime))
            return "Planlanan saat belirtilmedi";
        if (!TimeSpan.TryParseExact(task.PlannedTime, @"hh\:mm", CultureInfo.InvariantCulture, out var start))
            return "Planlanan saat geçersiz";
        if (task.PlannedMinutes <= 0)
            return "Görev süresi geçersiz";

        var interval = new TimeRange(start, start.Add(TimeSpan.FromMinutes(task.PlannedMinutes)));
        if (interval.End > TimeSpan.FromHours(24))
            return "Görev süresi gün sınırını aşıyor";

        var windows = FreeWindows(task.Date, school, availability);
        if (windows.Count == 0)
            return "Bu gün için uygunluk saati tanımlanmadı";
        if (!windows.Any(window => window.Contains(interval)))
            return "Saat aralığı okul veya uygunluk bloklarıyla çakışıyor";

        if (tasks.Any(other => other.Id != task.Id && other.Date == task.Date &&
                               !string.Equals(other.Status, "done", StringComparison.OrdinalIgnoreCase) &&
                               TryInterval(other, out var otherInterval) && interval.Overlaps(otherInterval)))
        {
            return "Aynı günde başka bir görevle zaman çakışıyor";
        }

        return null;
    }

    private static TimeSpan? FindSlot(
        IReadOnlyList<TimeRange> windows,
        int minutes,
        IReadOnlyList<TimeRange> occupied,
        int dailyTarget,
        int usedMinutes)
    {
        var duration = TimeSpan.FromMinutes(minutes);
        if (usedMinutes + minutes > dailyTarget) return null;

        foreach (var window in windows)
        {
            for (var cursor = window.Start; cursor + duration <= window.End; cursor += SlotStep)
            {
                var candidate = new TimeRange(cursor, cursor + duration);
                if (!occupied.Any(range => range.Overlaps(candidate))) return cursor;
            }
        }
        return null;
    }

    private static IReadOnlyList<TimeRange> FreeWindows(
        DateOnly date,
        IReadOnlyList<SchoolSlot> school,
        IReadOnlyList<StudyAvailabilitySlot> availability)
    {
        var day = ((int)date.DayOfWeek + 6) % 7 + 1;
        var windows = availability
            .Where(slot => slot.DayOfWeek == day && slot.EndTime > slot.StartTime)
            .Select(slot => new TimeRange(slot.StartTime, slot.EndTime))
            .ToList();
        if (windows.Count == 0) return [];

        foreach (var block in school.Where(slot => slot.DayOfWeek == day && slot.EndTime > slot.StartTime))
        {
            var busy = new TimeRange(block.StartTime, block.EndTime);
            windows = windows.SelectMany(window => Subtract(window, busy)).ToList();
        }
        return windows.Where(window => window.End > window.Start).OrderBy(window => window.Start).ToList();
    }

    private static IReadOnlyList<TimeRange> Subtract(TimeRange window, TimeRange busy)
    {
        if (!window.Overlaps(busy)) return [window];
        var pieces = new List<TimeRange>();
        if (window.Start < busy.Start) pieces.Add(new TimeRange(window.Start, busy.Start));
        if (busy.End < window.End) pieces.Add(new TimeRange(busy.End, window.End));
        return pieces;
    }

    private static bool TryInterval(WeekTaskRow task, out TimeRange interval)
    {
        if (!string.IsNullOrWhiteSpace(task.PlannedTime) &&
            TimeSpan.TryParseExact(task.PlannedTime, @"hh\:mm", CultureInfo.InvariantCulture, out var start) &&
            task.PlannedMinutes > 0)
        {
            interval = new TimeRange(start, start.Add(TimeSpan.FromMinutes(task.PlannedMinutes)));
            return true;
        }
        interval = default;
        return false;
    }

    private static TimeRange ToInterval(WeekTaskRow task) => TryInterval(task, out var interval)
        ? interval
        : new TimeRange(TimeSpan.Zero, TimeSpan.Zero);

    private readonly record struct TimeRange(TimeSpan Start, TimeSpan End)
    {
        public bool Overlaps(TimeRange other) => Start < other.End && other.Start < End;
        public bool Contains(TimeRange other) => Start <= other.Start && other.End <= End;
    }
}
