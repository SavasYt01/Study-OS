using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Tamamlanan Pomodoro çalışma dilimlerini study_sessions tablosuna yazar.</summary>
public sealed class FocusSessionService(EntityRepository repository)
{
    public const string SessionNote = "Pomodoro";

    /// <summary>
    /// Pomodoro dilimini kaydeder. <paramref name="activeSeconds"/> verilirse çalışılan
    /// gerçek süre (duraklamalar hariç) bu değerdir; başlangıç/bitiş damgaları ise
    /// gerçek zamanı korur. Böylece duraklatılmış bir oturumun süresi molaları saymaz.
    /// </summary>
    public async Task<long> RecordAsync(DateTime startedAt, DateTime endedAt, int? activeSeconds = null)
    {
        var seconds = Math.Max(0, activeSeconds ?? (int)(endedAt - startedAt).TotalSeconds);
        return await repository.InsertAsync("study_sessions", new Dictionary<string, object?>
        {
            ["started_at"] = startedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["ended_at"] = endedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["duration_seconds"] = seconds,
            ["notes"] = SessionNote
        });
    }

    /// <summary>
    /// Bugün tamamlanan Pomodoro sayısı. Gece yarısını aşan oturumlar bitiş gününe
    /// sayılır; aksi hâlde 00:15'te biten dilim "dün" başladığı için kaybolurdu.
    /// </summary>
    public async Task<int> CountTodayAsync()
    {
        var rows = await repository.QueryAsync("""
            SELECT COUNT(*) AS n FROM study_sessions
            WHERE notes = $notes AND ended_at IS NOT NULL AND date(ended_at) = date('now', 'localtime');
            """, ("$notes", SessionNote));
        return rows.Count == 0 ? 0 : (int)rows[0].Number("n");
    }
}
