using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Diyalog ilerleme durumu; tek satırlı kalıcı kayıt.</summary>
/// <param name="StepIndex">Kalınan adım (1 tabanlı).</param>
/// <param name="RoundCount">Tamamlanan tur sayısı.</param>
/// <param name="Level">Diyalog seviyesi (dürüst etiket).</param>
/// <param name="UpdatedAt">Son güncelleme zamanı.</param>
public sealed record EnglishDialogueState(
    int StepIndex, int RoundCount, string Level, string UpdatedAt);

/// <summary>
/// Faz 19 (P19-04) — rol yapma diyalogunun kalıcı ilerlemesi. Tek kullanıcılı
/// uygulamada <c>english_dialogue_state</c> tablosunun tek satırı (id=1)
/// tutulur; uygulama yeniden başlatıldığında diyalog sıfırdan başlamaz.
/// </summary>
public sealed class EnglishDialogueService(EntityRepository repository)
{
    private const long SingleRowId = 1;

    /// <summary>Kayıtlı durumu getirir; kayıt yoksa varsayılan (1. adım, 0 tur).</summary>
    public async Task<EnglishDialogueState> GetStateAsync()
    {
        var rows = await repository.QueryAsync(
            """
            SELECT step_index, round_count, level, updated_at
            FROM english_dialogue_state WHERE id = $id;
            """,
            ("$id", SingleRowId));
        if (rows.Count == 0)
        {
            return new EnglishDialogueState(1, 0, "A1", "");
        }

        var row = rows[0];
        return new EnglishDialogueState(
            Math.Max(1, Convert.ToInt32(row.Number("step_index"))),
            Math.Max(0, Convert.ToInt32(row.Number("round_count"))),
            row.Text("level") ?? "A1",
            row.Text("updated_at") ?? "");
    }

    /// <summary>Adımı ve tur sayısını kalıcı yazar (yinelenen yazım idempotent).</summary>
    public async Task SaveStepAsync(int stepIndex, int roundCount, string level = "A1")
    {
        if (stepIndex < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(stepIndex), "Adım 1 veya daha büyük olmalıdır.");
        }
        if (roundCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(roundCount), "Tur sayısı negatif olamaz.");
        }

        var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        await repository.ExecuteAsync(
            """
            INSERT INTO english_dialogue_state (id, step_index, round_count, level, updated_at)
            VALUES ($id, $step, $rounds, $level, $now)
            ON CONFLICT(id) DO UPDATE SET
                step_index = excluded.step_index,
                round_count = excluded.round_count,
                level = excluded.level,
                updated_at = excluded.updated_at;
            """,
            ("$id", SingleRowId),
            ("$step", stepIndex),
            ("$rounds", roundCount),
            ("$level", level),
            ("$now", now));
    }
}
