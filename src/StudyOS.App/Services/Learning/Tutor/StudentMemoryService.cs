using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>
/// Faz 18-C — Öğrenci hafızası. Her notun bir kaynağı vardır: gerçek bir
/// değerlendirme/etkinlik olayı veya öğrencinin kendisi ("user"). Kaynaksız
/// not üretilemez; kullanıcı notları listeleyip silebilir.
/// </summary>
public sealed class StudentMemoryService(EntityRepository repository)
{
    public const string SourceEvaluation = "evaluation";
    public const string SourceActivity = "activity";
    public const string SourceUser = "user";

    private static readonly string[] NoteTypes = ["mistake", "preference", "goal", "fact"];
    private static readonly string[] SourceTypes = [SourceEvaluation, SourceActivity, SourceUser];

    /// <summary>Notları konu filtresiyle okur (yeni → eski).</summary>
    public async Task<IReadOnlyList<MemoryNote>> GetAsync(string? topicKey = null, int take = 50)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, note_type, topic_key, note_text, source_type, source_ref, created_at
            FROM student_memory_notes
            WHERE ($topic IS NULL OR topic_key = $topic)
            ORDER BY id DESC
            LIMIT $take;
            """,
            ("$topic", string.IsNullOrWhiteSpace(topicKey) ? null : topicKey),
            ("$take", Math.Clamp(take, 1, 200)));
        return rows.Select(Map).ToList();
    }

    /// <summary>
    /// Not ekler. Geçersiz tür/kaynak veya kaynaksız (evaluation/activity)
    /// notta <see cref="ArgumentException"/> fırlatılır — uydurma öğrenci
    /// bilgisi üretilemez.
    /// </summary>
    public async Task<long> AddAsync(
        string text, string noteType, string? topicKey, string sourceType, string? sourceRef = null)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Not metni boş olamaz.", nameof(text));
        if (!NoteTypes.Contains(noteType, StringComparer.Ordinal))
            throw new ArgumentException("Geçersiz not türü: " + noteType, nameof(noteType));
        if (!SourceTypes.Contains(sourceType, StringComparer.Ordinal))
            throw new ArgumentException("Geçersiz kaynak türü: " + sourceType, nameof(sourceType));
        if (sourceType != SourceUser && string.IsNullOrWhiteSpace(sourceRef))
            throw new ArgumentException(
                "Olay kaynaklı not için kaynak referansı zorunlu (kaynaksız not üretilemez).",
                nameof(sourceRef));

        return await repository.InsertAsync("student_memory_notes", new Dictionary<string, object?>
        {
            ["note_type"] = noteType,
            ["topic_key"] = string.IsNullOrWhiteSpace(topicKey) ? null : topicKey,
            ["note_text"] = text.Trim(),
            ["source_type"] = sourceType,
            ["source_ref"] = sourceRef ?? string.Empty,
            ["created_at"] = Now()
        });
    }

    /// <summary>Kullanıcı onayıyla notu siler.</summary>
    public async Task<bool> DeleteAsync(long noteId)
    {
        var affected = await repository.ExecuteAsync(
            "DELETE FROM student_memory_notes WHERE id = $id;", ("$id", noteId));
        return affected > 0;
    }

    private static MemoryNote Map(EntityRow row) => new(
        Convert.ToInt64(row.Number("id")),
        row.Text("note_type") ?? "",
        row.Text("topic_key"),
        row.Text("note_text") ?? "",
        row.Text("source_type") ?? "",
        row.Text("source_ref") ?? "",
        row.Text("created_at") ?? "");

    private static string Now() =>
        DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
