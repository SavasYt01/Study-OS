using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Odak odası durumu yalnızca gerçek çalışma verisinden türetilir: kayıtlı
/// çalışma oturumları (dakika), tamamlanan Pomodoro'lar, tamamlanan görevler
/// ve öğrenilmiş konular. Uygulamayı açık tutmak ödül üretmez.
/// </summary>
public sealed class FocusRoomService(EntityRepository repository)
{
    public record RoomDecoration(string Name, int RequiredLevel, string Glyph);

    public static readonly IReadOnlyList<RoomDecoration> Decorations =
    [
        new("Çalışma masası", 1, "\uE7F4"),
        new("Kitaplık", 2, "\uE8F1"),
        new("Saksı bitkisi", 3, "\uE80F"),
        new("Pencere ve gün ışığı", 4, "\uE706"),
        new("Rahat koltuk", 5, "\uE719")
    ];

    /// <summary>Seviye eşikleri (toplam kayıtlı çalışma dakikası): 0 / 120 / 480 / 1200 / 2400.</summary>
    public static readonly IReadOnlyList<int> LevelThresholdMinutes = [0, 120, 480, 1200, 2400];

    public static int LevelForMinutes(int totalMinutes)
    {
        var level = 1;
        for (var i = 1; i < LevelThresholdMinutes.Count; i++)
        {
            if (totalMinutes >= LevelThresholdMinutes[i]) level = i + 1;
        }
        return level;
    }

    public async Task<FocusRoomState> LoadAsync()
    {
        var rows = await repository.QueryAsync(
            """
            SELECT
                (SELECT COALESCE(SUM(duration_seconds), 0) FROM study_sessions
                 WHERE ended_at IS NOT NULL AND duration_seconds > 0) AS total_seconds,
                (SELECT COUNT(*) FROM study_sessions
                 WHERE ended_at IS NOT NULL AND notes = $notes) AS pomodoros,
                (SELECT COUNT(*) FROM study_tasks WHERE status = 'done') AS done_tasks,
                (SELECT COUNT(*) FROM topics WHERE status = 'learned') AS learned_topics;
            """, ("$notes", FocusSessionService.SessionNote));

        var row = rows.Count > 0 ? rows[0] : null;
        var totalMinutes = (int)Math.Round((row?.Number("total_seconds") ?? 0) / 60d);
        var level = LevelForMinutes(totalMinutes);
        var nextThreshold = LevelThresholdMinutes.FirstOrDefault(t => t > totalMinutes);

        return new FocusRoomState(
            level,
            totalMinutes,
            (int)(row?.Number("pomodoros") ?? 0),
            (int)(row?.Number("done_tasks") ?? 0),
            (int)(row?.Number("learned_topics") ?? 0),
            nextThreshold,
            Decorations.Where(d => d.RequiredLevel <= level).Select(d => d.Name).ToList());
    }
}

public sealed record FocusRoomState(
    int Level,
    int TotalMinutes,
    int Pomodoros,
    int CompletedTasks,
    int LearnedTopics,
    int NextLevelAtMinutes,
    IReadOnlyList<string> UnlockedDecorations)
{
    public string LevelLabel => Level >= 5 ? "Seviye 5 (en yüksek)" : $"Seviye {Level}";
    public string NextLevelLabel => Level >= 5
        ? "Odanın tüm dekorları açık."
        : $"Sonraki seviye için {NextLevelAtMinutes - TotalMinutes} dakika daha kayıtlı çalışma gerek.";
}
