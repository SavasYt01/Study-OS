using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Uygulama içi hatırlatma merkezi: tek seferlik/günlük/hafta içi/haftalık/
/// belirli gün hatırlatmaları; erteleme, tamamlatma ve tetiklenme kaydı.
/// Sistem başlangıcına ekleme, overlay veya tepsi balonu yapılmaz; OS
/// düzeyinde uyarı yalnızca görev çubuğu yanıp sönmesidir (WindowFlasher),
/// içerik uygulama içi bildirim şeridinde gösterilir.
/// </summary>
public sealed class ReminderService(EntityRepository repository)
{
    public Task<long> AddAsync(ReminderDraft draft, CancellationToken cancellationToken = default)
    {
        Validate(draft);
        return repository.InsertAsync("reminders", new Dictionary<string, object?>
        {
            ["title"] = draft.Title,
            ["description"] = string.IsNullOrWhiteSpace(draft.Description) ? DBNull.Value : draft.Description.Trim(),
            ["schedule_kind"] = draft.ScheduleKind,
            ["days_of_week"] = string.IsNullOrWhiteSpace(draft.DaysOfWeek) ? DBNull.Value : draft.DaysOfWeek.Trim(),
            ["remind_at"] = draft.RemindAt,
            ["start_date"] = string.IsNullOrWhiteSpace(draft.StartDate) ? DBNull.Value : draft.StartDate.Trim(),
            ["end_date"] = string.IsNullOrWhiteSpace(draft.EndDate) ? DBNull.Value : draft.EndDate.Trim(),
            ["priority"] = draft.Priority,
            ["is_active"] = 1
        });
    }

    public Task UpdateAsync(long id, ReminderDraft draft) 
    {
        Validate(draft);
        return repository.UpdateAsync("reminders", id, new Dictionary<string, object?>
        {
            ["title"] = draft.Title,
            ["description"] = string.IsNullOrWhiteSpace(draft.Description) ? DBNull.Value : draft.Description.Trim(),
            ["schedule_kind"] = draft.ScheduleKind,
            ["days_of_week"] = string.IsNullOrWhiteSpace(draft.DaysOfWeek) ? DBNull.Value : draft.DaysOfWeek.Trim(),
            ["remind_at"] = draft.RemindAt,
            ["start_date"] = string.IsNullOrWhiteSpace(draft.StartDate) ? DBNull.Value : draft.StartDate.Trim(),
            ["end_date"] = string.IsNullOrWhiteSpace(draft.EndDate) ? DBNull.Value : draft.EndDate.Trim(),
            ["priority"] = draft.Priority
        });
    }

    public Task SetActiveAsync(long id, bool isActive) =>
        repository.UpdateAsync("reminders", id, new Dictionary<string, object?> { ["is_active"] = isActive ? 1 : 0 });

    public async Task<IReadOnlyList<Reminder>> ListAsync(bool includeArchived = false)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, title, description, schedule_kind, days_of_week, remind_at, start_date, end_date,
                   priority, is_active, last_triggered_at, snoozed_until
            FROM reminders
            ORDER BY is_active DESC,
                     CASE priority WHEN 'high' THEN 0 WHEN 'normal' THEN 1 ELSE 2 END,
                     remind_at, id;
            """);
        return rows
            .Select(MapReminder)
            .Where(r => includeArchived || r.IsActive)
            .ToList();
    }

    /// <summary>Şu anda görünen hatırlatmalar: saati gelmiş, ertelenmemiş, bugün tetiklenmemiş.</summary>
    public async Task<IReadOnlyList<Reminder>> GetDueNowAsync(DateTime now)
    {
        var all = await ListAsync();
        return all.Where(r => ReminderSchedulePolicy.IsDueNow(r, now)).ToList();
    }

    /// <summary>Erteleme: en az 1 dakika, en çok 24 saat.</summary>
    public Task SnoozeAsync(long id, DateTime now, int minutes)
    {
        var clamped = Math.Clamp(minutes, 1, 24 * 60);
        return repository.UpdateAsync("reminders", id, new Dictionary<string, object?>
        {
            ["snoozed_until"] = now.AddMinutes(clamped).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        });
    }

    /// <summary>
    /// Hatırlatmayı bu tetiklenme için kapatır: 'once' pasifleşir, tekrarlılar
    /// bugün için işaretlenir (yarın yeniden gelir) ve erteleme temizlenir.
    /// </summary>
    public Task AcknowledgeAsync(long id, string scheduleKind, DateTime now) =>
        scheduleKind == ReminderScheduleKinds.Once
            ? repository.UpdateAsync("reminders", id, new Dictionary<string, object?>
            {
                ["is_active"] = 0,
                ["last_triggered_at"] = Format(now),
                ["snoozed_until"] = DBNull.Value
            })
            : repository.UpdateAsync("reminders", id, new Dictionary<string, object?>
            {
                ["last_triggered_at"] = Format(now),
                ["snoozed_until"] = DBNull.Value
            });

    public async Task DeleteAsync(long id) => await repository.DeleteAsync("reminders", id);

    private static string Format(DateTime now) => now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

    private static void Validate(ReminderDraft draft)
    {
        if (string.IsNullOrWhiteSpace(draft.Title))
        {
            throw new InvalidOperationException("Hatırlatma başlığı boş olamaz.");
        }
        if (!ReminderScheduleKinds.All.Contains(draft.ScheduleKind))
        {
            throw new InvalidOperationException("Geçersiz tekrar türü.");
        }
        if (!TimeSpan.TryParseExact(draft.RemindAt, @"hh\:mm", CultureInfo.InvariantCulture, out _))
        {
            throw new InvalidOperationException("Hatırlatma saati HH:mm biçiminde olmalı.");
        }
        if (draft.ScheduleKind is ReminderScheduleKinds.Weekly or ReminderScheduleKinds.SpecificDays
            && draft.DaysList.Count == 0)
        {
            throw new InvalidOperationException("Bu tekrar türü için en az bir gün seçilmeli.");
        }
        if (!ReminderPriorities.All.Contains(draft.Priority))
        {
            throw new InvalidOperationException("Geçersiz öncelik.");
        }
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value;

    private static Reminder MapReminder(EntityRow r) => new(
        r.Id,
        r.Text("title") ?? "(Hatırlatma)",
        Normalize(r.Text("description")),
        r.Text("schedule_kind") ?? ReminderScheduleKinds.Once,
        Normalize(r.Text("days_of_week")),
        r.Text("remind_at") ?? "09:00",
        Normalize(r.Text("start_date")),
        Normalize(r.Text("end_date")),
        r.Text("priority") ?? ReminderPriorities.Normal,
        Convert.ToInt32(r.Number("is_active")) == 1,
        Normalize(r.Text("last_triggered_at")),
        Normalize(r.Text("snoozed_until")));
}

public sealed record ReminderDraft(
    string Title,
    string? Description,
    string ScheduleKind,
    string? DaysOfWeek,
    string RemindAt,
    string? StartDate,
    string? EndDate,
    string Priority)
{
    public IReadOnlyList<int> DaysList =>
        string.IsNullOrWhiteSpace(DaysOfWeek)
            ? []
            : DaysOfWeek.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(t => int.TryParse(t, CultureInfo.InvariantCulture, out var d) ? d : 0)
                .Where(d => d is >= 1 and <= 7)
                .Distinct().OrderBy(d => d).ToList();
}
