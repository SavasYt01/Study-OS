using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Kalıcı silmeden önce ilişkili kullanıcı verisini korur. Bağımlılık varsa silme
/// engellenir ve kullanıcıya açıklayıcı bir mesaj döndürülür; hiçbir satır silinmez.
/// </summary>
public static class ModuleDeleteGuards
{
    public static async Task<string?> TopicAsync(EntityRepository repository, long id)
    {
        (string Sql, string Label)[] checks =
        [
            ("SELECT COUNT(*) AS n FROM topics WHERE parent_topic_id = $id", "alt konu"),
            ("SELECT COUNT(*) AS n FROM study_tasks WHERE topic_id = $id", "çalışma görevi"),
            ("SELECT COUNT(*) AS n FROM study_sessions WHERE topic_id = $id", "çalışma oturumu"),
            ("SELECT COUNT(*) AS n FROM question_errors WHERE topic_id = $id", "yanlış defteri kaydı"),
            ("SELECT COUNT(*) AS n FROM questions WHERE topic_id = $id", "soru"),
            ("SELECT COUNT(*) AS n FROM topic_notes WHERE topic_id = $id", "konu notu"),
            ("SELECT COUNT(*) AS n FROM topic_resources WHERE topic_id = $id", "konu kaynağı"),
            ("SELECT COUNT(*) AS n FROM topic_content_links WHERE topic_id = $id", "içerik eşleştirmesi")
        ];

        var reasons = new List<string>();
        foreach (var (sql, label) in checks)
        {
            var rows = await repository.QueryAsync(sql, ("$id", id));
            var count = rows.Count == 0 ? 0 : Convert.ToInt64(rows[0].Values.First().Value);
            if (count > 0) reasons.Add($"{count} {label}");
        }

        if (reasons.Count == 0) return null;
        return "Bu konu silinemedi; bağlı veriler korundu: " + string.Join(", ", reasons) +
               ". Kalıcı silme yerine arşivleyebilirsiniz.";
    }

    /// <summary>
    /// Katalog soruları lesson_quiz_map ile işaretlidir. Soru silindiğinde
    /// question_attempts / lesson_quiz_map cascade ile kaybolacağı için bağlı
    /// veri varsa silme engellenir; kullanıcının kendi sorusu da deneme geçmişi
    /// varsa aynı korumadan yararlanır.
    /// </summary>
    public static async Task<string?> QuestionAsync(EntityRepository repository, long id)
    {
        (string Sql, string Label)[] checks =
        [
            ("SELECT COUNT(*) AS n FROM question_attempts WHERE question_id = $id", "deneme kaydı"),
            ("SELECT COUNT(*) AS n FROM lesson_quiz_map WHERE question_id = $id", "içerik eşleşmesi"),
            ("SELECT COUNT(*) AS n FROM learning_review_items WHERE question_id = $id", "tekrar kaydı")
        ];

        var reasons = new List<string>();
        foreach (var (sql, label) in checks)
        {
            var rows = await repository.QueryAsync(sql, ("$id", id));
            var count = rows.Count == 0 ? 0 : Convert.ToInt64(rows[0].Values.First().Value);
            if (count > 0) reasons.Add($"{count} {label}");
        }

        if (reasons.Count == 0) return null;
        return "Bu soru silinemedi; kullanıcı geçmişi ve katalog eşleşmesi korundu: " +
               string.Join(", ", reasons) +
               ". Yerleşik soruları kaldırmak için içerik kataloğunu değiştirin; kendi sorunu düzenlemek için Güncelle düğmesini kullan.";
    }
}
