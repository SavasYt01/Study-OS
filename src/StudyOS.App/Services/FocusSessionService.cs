using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Tamamlanan Pomodoro çalışma dilimlerini study_sessions tablosuna yazar.</summary>
public sealed class FocusSessionService(EntityRepository repository)
{
    public const string SessionNote = "Pomodoro";

    public async Task<long> RecordAsync(DateTime startedAt, DateTime endedAt)
    {
        var seconds = Math.Max(0, (int)(endedAt - startedAt).TotalSeconds);
        return await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = startedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["ended_at"] = endedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["duration_seconds"] = seconds,
            ["notes"] = SessionNote
        });
    }

    public async Task<int> CountTodayAsync()
    {
        var rows = await repository.QueryAsync("""
            SELECT COUNT(*) AS n FROM study_sessions
            WHERE notes = $notes AND ended_at IS NOT NULL AND date(started_at) = date('now', 'localtime');
            """, ("$notes", SessionNote));
        return rows.Count == 0 ? 0 : (int)rows[0].Number("n");
    }
}
