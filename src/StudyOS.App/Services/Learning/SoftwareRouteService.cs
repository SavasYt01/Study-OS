using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>Yazılım rotasındaki bir temel konunun durumu (P20-01).</summary>
public sealed record SoftwareRouteTopic(
    string Key,
    string Title,
    bool IsCompleted,
    bool IsLocked,
    IReadOnlyList<string> UnmetTitles);

/// <summary>
/// Yazılım rotası durumu (P20-01). Kabul: temel doğrulanmadan ileri ders
/// önerilmez — <see cref="AdvancedSuggestion"/> yalnızca bütün temel konular
/// "learned" olduğunda üretilir; <see cref="StatusNote"/> bunu dürüstçe anlatır.
/// </summary>
public sealed record SoftwareRouteState(
    string TrackKey,
    string TrackTitle,
    IReadOnlyList<SoftwareRouteTopic> Topics,
    int CompletedCount,
    int LockedRemaining,
    bool FundamentalsVerified,
    string? NextLessonKey,
    string? NextLessonTitle,
    string? NextLessonLockNote,
    string? AdvancedSuggestion,
    string StatusNote);

/// <summary>
/// Faz 20 (P20-01) — C# başlangıç rotası + önkoşul katmanı.
///
/// Mevcut <c>content_tracks</c>/<c>content_topics</c>/<c>topic_progress</c>
/// verisi üzerinde çalışır; rota dışı yeni içerik üretilmez, veri silinmez.
/// Sıradaki ders önerisi önkoşul kilitlerine uyar; ileri seviye öneri
/// yalnızca temel doğrulandığında (bütün konular learned) verilir.
/// </summary>
public sealed class SoftwareRouteService(EntityRepository entities, SoftwareProjectService projects)
{
    /// <summary>Yazılım rotasının çapası: mevcut C# başlangıç müfredatı.</summary>
    public const string TrackKey = "csharp-baslangic";

    /// <summary>Rota durumunu hesaplar (deterministik; LLM içermez).</summary>
    public async Task<SoftwareRouteState> GetStateAsync(CancellationToken cancellationToken = default)
    {
        var titleRows = await entities.QueryAsync(
            "SELECT title FROM content_tracks WHERE stable_key = $key;",
            ("$key", TrackKey));
        var trackTitle = titleRows.Count > 0
            ? titleRows[0].Text("title") ?? TrackKey
            : TrackKey;

        var rows = await entities.QueryAsync(
            """
            SELECT c.stable_key, c.title, COALESCE(p.status, 'not_started') AS status
            FROM content_topics c
            LEFT JOIN topic_progress p ON p.topic_key = c.stable_key
            WHERE c.track_key = $track
            ORDER BY c.sort_order, c.id;
            """,
            ("$track", TrackKey));

        var prerequisiteStates = await new PrerequisiteService(entities).ResolveTrackAsync(TrackKey);
        var topics = rows.Select(row =>
        {
            var key = row.Text("stable_key") ?? "";
            prerequisiteStates.TryGetValue(key, out var state);
            return new SoftwareRouteTopic(
                key,
                row.Text("title") ?? "",
                string.Equals(row.Text("status"), "learned", StringComparison.Ordinal),
                state?.IsLocked ?? false,
                state?.UnmetTitles ?? []);
        }).ToList();

        var completed = topics.Count(t => t.IsCompleted);
        var verified = topics.Count > 0 && topics.All(t => t.IsCompleted);
        var lockedRemaining = topics.Count(t => !t.IsCompleted && t.IsLocked);

        // Sıradaki ders: ilk tamamlanmamış konu; önkoşulu karşılanmamışsa
        // öneri verilmez, kilit nedeni dürüstçe yazılır.
        string? nextKey = null;
        string? nextTitle = null;
        string? lockNote = null;
        var candidate = topics.FirstOrDefault(t => !t.IsCompleted);
        if (candidate is not null)
        {
            if (candidate.IsLocked)
            {
                lockNote = "Sıradaki konu kilitli; önce şu temel konuları tamamla: " +
                           string.Join(", ", candidate.UnmetTitles) + ".";
            }
            else
            {
                nextKey = candidate.Key;
                nextTitle = candidate.Title;
            }
        }

        // İleri seviye öneri: yalnızca temel doğrulandıysa. Önce tamamlanmamış
        // ileri (Başlangıç dışı) proje aranır; yoksa açık kalan başlangıç
        // projesi önerilir; hepsi bittiyse öneri üretilmez.
        string? advanced = null;
        if (verified)
        {
            var open = await projects.ListProjectsAsync(cancellationToken);
            var suggestion = open.FirstOrDefault(p => !p.IsCompleted && p.Definition.Level != "Başlangıç")
                             ?? open.FirstOrDefault(p => !p.IsCompleted);
            advanced = suggestion is null
                ? null
                : $"{suggestion.Definition.Title} ({suggestion.Definition.Level})";
        }

        var statusNote = BuildStatusNote(topics.Count, completed, lockedRemaining, verified, advanced, lockNote);
        return new SoftwareRouteState(
            TrackKey, trackTitle, topics, completed, lockedRemaining, verified,
            nextKey, nextTitle, lockNote, advanced, statusNote);
    }

    /// <summary>Dürüst durum metni: doğrulanmamış temel için ileri öneri yoktur.</summary>
    private static string BuildStatusNote(
        int total, int completed, int lockedRemaining, bool verified, string? advanced, string? lockNote)
    {
        if (total == 0)
        {
            return "Yazılım rotası içeriği bulunamadı; ileri ders önerilmez.";
        }

        if (!verified)
        {
            var note = $"Temel doğrulanmadı ({completed}/{total} konu). " +
                       "İleri seviye ders/proje önerilmiyor; önce temel konuları tamamla.";
            if (lockedRemaining > 0)
            {
                note += $" {lockedRemaining} konu önkoşul nedeniyle kilitli; sırayla ilerle.";
            }

            return lockNote is null ? note : note + " " + lockNote;
        }

        return advanced is null
            ? $"Temel doğrulandı ({completed}/{total} konu). Bütün projeler tamamlandı; " +
              "ileri içerik hazır olduğunda önerilecek — hazır olmayan içerik için öneri üretilmiyor."
            : $"Temel doğrulandı ({completed}/{total} konu). Sıradaki ileri seviye öneri: {advanced}.";
    }
}
