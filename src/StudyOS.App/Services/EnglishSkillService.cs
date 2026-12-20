using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>İngilizce becerileri; english_skill_events tablosundaki skill alanıyla aynı küme.</summary>
public static class EnglishSkills
{
    public const string Listening = "listening";
    public const string Speaking = "speaking";
    public const string Reading = "reading";
    public const string Writing = "writing";
    public const string Grammar = "grammar";
    public const string Vocabulary = "vocabulary";

    public static readonly string[] All =
        [Listening, Speaking, Reading, Writing, Grammar, Vocabulary];
}

/// <summary>Tek bir beceri olayının kaydı.</summary>
public sealed record EnglishSkillEvent(
    string Skill,
    string EventType,
    string Detail,
    string CreatedAt);

/// <summary>Bir becerinin özeti; yalnızca gerçek kayıtlardan üretilir.</summary>
public sealed record EnglishSkillSummary(
    string Skill,
    int TotalEvents,
    int Last7Days);

/// <summary>
/// İngilizce beceri olaylarını english_skill_events tablosuna kaydeder ve
/// beceri bazında özet üretir. Yeterli veri yoksa özet bunu açıkça bildirir;
/// hiçbir sayı uydurulmaz.
/// </summary>
public sealed class EnglishSkillService(EntityRepository repository)
{
    /// <summary>Beceri olayı kaydeder; eventType örn. 'writing_check', 'conversation_step'.</summary>
    public async Task<long> LogAsync(
        string skill, string eventType, string detail = "", CancellationToken cancellationToken = default)
    {
        if (!EnglishSkills.All.Contains(skill, StringComparer.Ordinal))
            throw new ArgumentException($"Bilinmeyen beceri: {skill}", nameof(skill));
        if (string.IsNullOrWhiteSpace(eventType))
            throw new InvalidOperationException("Olay türü boş olamaz.");

        var id = await repository.InsertAsync("english_skill_events", new Dictionary<string, object?>
        {
            ["skill"] = skill,
            ["event_type"] = eventType.Trim(),
            ["detail"] = detail.Length > 500 ? detail[..500] : detail
        });

        // Faz 2: İngilizce beceri olayı birleşik öğrenme akışına da yazılır.
        await new Learning.LearningActivityService(repository).RecordAsync(
            new Learning.LearningActivityRecord(
                $"english-skill:{id}", "english", "skill_" + skill,
                SubjectKey: skill,
                Detail: eventType.Trim() + (string.IsNullOrWhiteSpace(detail) ? "" : ": " + detail)));

        return id;
    }

    /// <summary>Beceri bazında olay özeti. Hiç kayıt yoksa boş liste döner.</summary>
    public async Task<IReadOnlyList<EnglishSkillSummary>> GetSummariesAsync(
        CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT skill,
                   COUNT(*) AS total,
                   SUM(CASE WHEN created_at >= datetime('now', '-7 days') THEN 1 ELSE 0 END) AS recent
            FROM english_skill_events
            GROUP BY skill
            ORDER BY total DESC;
            """);
        return rows
            .Select(r => new EnglishSkillSummary(
                r.Text("skill") ?? "",
                Convert.ToInt32(r.Number("total")),
                Convert.ToInt32(r.Number("recent"))))
            .ToList();
    }

    /// <summary>
    /// Faz 19 (P19-01) — altı becerinin tamamı, sabit sıra ve dürüst sayılarla.
    /// Olay kaydı olmayan beceri 0 gösterilir; bir becerinin olayı diğerine
    /// sayılmaz, toplamlar ayrıca uydurulmaz.
    /// </summary>
    public async Task<IReadOnlyList<EnglishSkillSummary>> GetBoardAsync(
        CancellationToken cancellationToken = default)
    {
        var summaries = await GetSummariesAsync(cancellationToken);
        var bySkill = summaries.ToDictionary(s => s.Skill, StringComparer.Ordinal);
        return EnglishSkills.All
            .Select(skill => bySkill.TryGetValue(skill, out var summary)
                ? summary
                : new EnglishSkillSummary(skill, 0, 0))
            .ToList();
    }
}
