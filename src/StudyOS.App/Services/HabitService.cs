using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Alışkanlık CRUD, tamamlama işaretleri ve istatistikleri. Çift kayıt,
/// habit_completions üzerindeki UNIQUE(habit_id, completed_on) kısıtıyla ve
/// toggle akışıyla engellenir; Planner'a bağlı görevle aynı iş için iki kayıt oluşmaz.
/// </summary>
public sealed class HabitService(EntityRepository repository)
{
    public Task<long> AddAsync(HabitDraft draft, CancellationToken cancellationToken = default)
    {
        ValidateDraft(draft);
        return repository.InsertAsync("habits", new Dictionary<string, object?>
        {
            ["title"] = draft.Title,
            ["description"] = string.IsNullOrWhiteSpace(draft.Description) ? DBNull.Value : draft.Description.Trim(),
            ["schedule_kind"] = draft.ScheduleKind,
            ["days_of_week"] = string.IsNullOrWhiteSpace(draft.DaysOfWeek) ? DBNull.Value : draft.DaysOfWeek.Trim(),
            ["start_date"] = string.IsNullOrWhiteSpace(draft.StartDate) ? DBNull.Value : draft.StartDate.Trim(),
            ["end_date"] = string.IsNullOrWhiteSpace(draft.EndDate) ? DBNull.Value : draft.EndDate.Trim(),
            ["reminder_time"] = string.IsNullOrWhiteSpace(draft.ReminderTime) ? DBNull.Value : draft.ReminderTime.Trim(),
            ["is_active"] = 1
        });
    }

    public Task UpdateAsync(long id, HabitDraft draft, CancellationToken cancellationToken = default)
    {
        ValidateDraft(draft);
        return repository.UpdateAsync("habits", id, new Dictionary<string, object?>
        {
            ["title"] = draft.Title,
            ["description"] = string.IsNullOrWhiteSpace(draft.Description) ? DBNull.Value : draft.Description.Trim(),
            ["schedule_kind"] = draft.ScheduleKind,
            ["days_of_week"] = string.IsNullOrWhiteSpace(draft.DaysOfWeek) ? DBNull.Value : draft.DaysOfWeek.Trim(),
            ["start_date"] = string.IsNullOrWhiteSpace(draft.StartDate) ? DBNull.Value : draft.StartDate.Trim(),
            ["end_date"] = string.IsNullOrWhiteSpace(draft.EndDate) ? DBNull.Value : draft.EndDate.Trim(),
            ["reminder_time"] = string.IsNullOrWhiteSpace(draft.ReminderTime) ? DBNull.Value : draft.ReminderTime.Trim()
        });
    }

    /// <summary>Yumuşak arşiv: kayıt ve geçmiş korunur, listeden düşer.</summary>
    public Task SetActiveAsync(long id, bool isActive) =>
        repository.UpdateAsync("habits", id, new Dictionary<string, object?> { ["is_active"] = isActive ? 1 : 0 });

    public async Task<IReadOnlyList<Habit>> ListAsync(bool includeArchived = false, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, title, description, schedule_kind, days_of_week, start_date, end_date, reminder_time, is_active
            FROM habits
            ORDER BY is_active DESC, title, id;
            """);
        return rows
            .Select(MapHabit)
            .Where(h => includeArchived || h.IsActive)
            .ToList();
    }

    /// <summary>Bir alışkanlığı bugün (veya verilen gün) için işaretler/kaldırır.</summary>
    /// <returns>İşlem sonrası tamamlanmış mı?</returns>
    public async Task<bool> ToggleCompletionAsync(long habitId, DateOnly date, long? studyTaskId = null, string? note = null, CancellationToken cancellationToken = default)
    {
        var iso = date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var existing = await repository.QueryAsync(
            "SELECT id FROM habit_completions WHERE habit_id = $id AND completed_on = $day LIMIT 1;",
            ("$id", habitId), ("$day", iso));
        if (existing.Count > 0)
        {
            await repository.DeleteAsync("habit_completions", existing[0].Id);
            return false;
        }
        await repository.InsertAsync("habit_completions", new Dictionary<string, object?>
        {
            ["habit_id"] = habitId,
            ["completed_on"] = iso,
            ["study_task_id"] = studyTaskId,
            ["note"] = string.IsNullOrWhiteSpace(note) ? DBNull.Value : note.Trim()
        });
        return true;
    }

    /// <summary>Bağlı Planner görevi tamamlandığında alışkanlığı aynı kayıtla işaretler; çift kayıt oluşmaz.</summary>
    public Task LinkTaskCompletionAsync(long habitId, DateOnly date, long studyTaskId) =>
        repository.ExecuteAsync(
            """
            INSERT INTO habit_completions (habit_id, completed_on, study_task_id)
            VALUES ($id, $day, $taskId)
            ON CONFLICT(habit_id, completed_on) DO NOTHING;
            """,
            ("$id", habitId),
            ("$day", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            ("$taskId", studyTaskId));

    public async Task<IReadOnlyList<HabitWithStats>> LoadWithStatsAsync(DateOnly today, CancellationToken cancellationToken = default)
    {
        var habits = await ListAsync();;
        var result = new List<HabitWithStats>(habits.Count);
        foreach (var habit in habits)
        {
            var completions = await LoadCompletionSetAsync(habit.Id);
            var stats = ComputeStats(habit, completions, today);
            var week = HabitProgressPolicy.BuildWeek(habit, completions, HabitProgressPolicy.StartOfWeek(today), today);
            result.Add(new HabitWithStats(habit, stats, week));
        }
        return result;
    }

    public async Task<IReadOnlySet<DateOnly>> LoadCompletionSetAsync(long habitId, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            "SELECT completed_on FROM habit_completions WHERE habit_id = $id;",
            ("$id", habitId));
        var set = new HashSet<DateOnly>();
        foreach (var row in rows)
        {
            if (DateOnly.TryParse(row.Text("completed_on"), CultureInfo.InvariantCulture, out var date))
            {
                set.Add(date);
            }
        }
        return set;
    }

    public static HabitStats ComputeStats(Habit habit, IReadOnlySet<DateOnly> completions, DateOnly today)
    {
        var (due, completed) = HabitProgressPolicy.CountLast30(habit, completions, today);
        var isDueToday = HabitProgressPolicy.IsDueOn(habit, today);
        return new HabitStats(
            HabitProgressPolicy.CurrentStreak(habit, completions, today),
            HabitProgressPolicy.BestStreak(habit, completions, today),
            due,
            completed,
            isDueToday,
            isDueToday && completions.Contains(today));
    }

    private static void ValidateDraft(HabitDraft draft)
    {
        if (string.IsNullOrWhiteSpace(draft.Title))
        {
            throw new InvalidOperationException("Alışkanlık başlığı boş olamaz.");
        }
        if (!HabitScheduleKinds.All.Contains(draft.ScheduleKind))
        {
            throw new InvalidOperationException("Geçersiz tekrar türü.");
        }
        if (draft.ScheduleKind == HabitScheduleKinds.SpecificDays && draft.DaysList.Count == 0)
        {
            throw new InvalidOperationException("Belirli günler için en az bir gün seçilmeli.");
        }
        if (draft.StartDate is { } start && draft.EndDate is { } end && DateOnly.Parse(start) > DateOnly.Parse(end))
        {
            throw new InvalidOperationException("Bitiş tarihi başlangıçtan önce olamaz.");
        }
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private static Habit MapHabit(EntityRow r) => new(
        r.Id,
        r.Text("title") ?? "(Alışkanlık)",
        Normalize(r.Text("description")),
        r.Text("schedule_kind") ?? HabitScheduleKinds.Daily,
        Normalize(r.Text("days_of_week")),
        Normalize(r.Text("start_date")),
        Normalize(r.Text("end_date")),
        Normalize(r.Text("reminder_time")),
        Convert.ToInt32(r.Number("is_active")) == 1);
}

public sealed record HabitDraft(
    string Title,
    string? Description,
    string ScheduleKind,
    string? DaysOfWeek,
    string? StartDate,
    string? EndDate,
    string? ReminderTime)
{
    public IReadOnlyList<int> DaysList =>
        string.IsNullOrWhiteSpace(DaysOfWeek)
            ? []
            : DaysOfWeek.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(t => int.TryParse(t, CultureInfo.InvariantCulture, out var d) ? d : 0)
                .Where(d => d is >= 1 and <= 7)
                .Distinct().OrderBy(d => d).ToList();
}
