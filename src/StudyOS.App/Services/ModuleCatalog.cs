using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Aşama 3–9 modüllerinin tablo/alan tanımları. Tek bir generik ekran bu
/// tanımları kullanarak her modül için gerçek CRUD sağlar.
/// </summary>
public sealed record ModuleDefinition(
    string Key,
    string Title,
    string Description,
    string Table,
    string OrderBy,
    IReadOnlyList<ModuleField> Fields,
    Func<EntityRow, string> Display,
    Func<EntityRow, string> Detail,
    IReadOnlyList<string> IntegerFields,
    IReadOnlyList<string> RealFields,
    IReadOnlyList<string> RequiredFields,
    string Where = "",
    IReadOnlyDictionary<string, object?>? FixedValues = null,
    Func<IReadOnlyDictionary<string, object?>, IReadOnlyDictionary<string, object?>>? ExtraValues = null);

public static class ModuleCatalog
{
    public static readonly IReadOnlyDictionary<string, ModuleDefinition> All = Build().ToDictionary(m => m.Key);

    private static IEnumerable<ModuleDefinition> Build()
    {
        yield return new ModuleDefinition(
            "learning", "Dersler ve Konular",
            "Seçtiğin derslere konu ekle, durum ve ustalık yüzdesini takip et. Kaynak ve notları konu detayından yönet.",
            "topics", "name",
            [
                new ModuleField("subject_id", "Ders ID", "Örn. 1"),
                new ModuleField("name", "Konu adı", "Örn. Üslü ifadeler"),
                new ModuleField("status", "Durum", "not_started / studying / done", "not_started"),
                new ModuleField("mastery_percent", "Ustalık %", "0–100", "0")
            ],
            r => r.Text("name") ?? "(konu)",
            r => $"{r.Text("status")} · %{r.Number("mastery_percent"):0}",
            ["subject_id"], ["mastery_percent"], ["subject_id", "name"]);

        yield return new ModuleDefinition(
            "planner", "Çalışma Planım",
            "Görev ekle, tarih ve süre ver, durumunu güncelle. Plan gerçek SQLite kaydı olarak saklanır.",
            "study_tasks", "planned_start, id",
            [
                new ModuleField("title", "Görev", "Örn. TGY – konu tekrarı"),
                new ModuleField("subject_id", "Ders ID (isteğe bağlı)", "Örn. 1"),
                new ModuleField("planned_start", "Planlanan tarih", "yyyy-MM-dd"),
                new ModuleField("planned_minutes", "Süre (dk)", "25", "25"),
                new ModuleField("status", "Durum", "planned / done / postponed", "planned")
            ],
            r => r.Text("title") ?? "(görev)",
            r => $"{r.Text("planned_start") ?? "tarih yok"} · {r.Text("planned_minutes") ?? "0"} dk · {r.Text("status")}",
            ["subject_id", "planned_minutes"], [], ["title"]);

        yield return new ModuleDefinition(
            "questions", "Soru Merkezi",
            "Kendi sorularını kaydet, dört seçenek ve doğru cevapla kısa test çöz. Denemeler sonuçları kaydedilir.",
            "questions", "created_at DESC, id DESC",
            [
                new ModuleField("subject_id", "Ders ID (isteğe bağlı)", "Örn. 1"),
                new ModuleField("topic_id", "Konu ID (isteğe bağlı)", "Örn. 2"),
                new ModuleField("prompt", "Soru metni", "Soruyu yaz"),
                new ModuleField("option_a", "A seçeneği", ""),
                new ModuleField("option_b", "B seçeneği", ""),
                new ModuleField("option_c", "C seçeneği", ""),
                new ModuleField("option_d", "D seçeneği", ""),
                new ModuleField("correct_option", "Doğru seçenek", "A / B / C / D", "A"),
                new ModuleField("explanation", "Açıklama (isteğe bağlı)", "")
            ],
            r => r.Text("prompt") ?? "(soru)",
            r => $"Doğru: {r.Text("correct_option")} · {r.Text("option_a")} / {r.Text("option_b")}",
            ["subject_id", "topic_id"], [], ["prompt", "option_a", "option_b", "option_c", "option_d", "correct_option"]);

        yield return new ModuleDefinition(
            "wrongbook", "Yanlış Defterim",
            "Yanlış veya boş bıraktığın soruları kaydet. Doğru tekrarda aralık 1→3→7→14→30 güne açılır.",
            "question_errors", "next_review_at, id",
            [
                new ModuleField("subject_id", "Ders ID (isteğe bağlı)", "Örn. 1"),
                new ModuleField("topic_id", "Konu ID (isteğe bağlı)", "Örn. 2"),
                new ModuleField("question_text", "Soru / hatırlatma", "Soruyu kısaca yaz"),
                new ModuleField("mistake_reason", "Hata nedeni", "Örn. kavram karışıklığı"),
                new ModuleField("solution_note", "Çözüm notu", ""),
                new ModuleField("next_review_at", "Sonraki tekrar", "yyyy-MM-dd"),
                new ModuleField("review_interval_days", "Aralık (gün)", "1", "1"),
                new ModuleField("is_mastered", "Ustalaşıldı (1/0)", "0", "0")
            ],
            r => r.Text("question_text") ?? "(soru)",
            r => $"{r.Text("mistake_reason") ?? "neden yok"} · tekrar {r.Text("next_review_at") ?? "—"} · aralık {r.Text("review_interval_days")} gün",
            ["subject_id", "topic_id", "review_interval_days", "is_mastered"], [], ["question_text"]);

        yield return new ModuleDefinition(
            "exams", "Denemeler",
            "Deneme ve yazılı sonuçlarını kaydet. Net = doğru − yanlış / 4 formülü otomatik hesaplanır.",
            "exam_results", "exam_date DESC, id DESC",
            [
                new ModuleField("exam_name", "Deneme adı", "Örn. TTY 1"),
                new ModuleField("exam_type", "Tür", "tyt / ayt / school", "tyt"),
                new ModuleField("exam_date", "Tarih", "yyyy-MM-dd", DateTime.Now.ToString("yyyy-MM-dd")),
                new ModuleField("correct_count", "Doğru", "0", "0"),
                new ModuleField("wrong_count", "Yanlış", "0", "0"),
                new ModuleField("blank_count", "Boş", "0", "0"),
                new ModuleField("notes", "Not (isteğe bağlı)", "")
            ],
            r => r.Text("exam_name") ?? "(deneme)",
            r => $"Net {r.Number("net_score"):0.##} · {r.Text("exam_date")}",
            [], ["correct_count", "wrong_count", "blank_count"], ["exam_name", "exam_type", "exam_date"],
            ExtraValues: values =>
            {
                var correct = values.TryGetValue("correct_count", out var c) ? Convert.ToDouble(c) : 0;
                var wrong = values.TryGetValue("wrong_count", out var w) ? Convert.ToDouble(w) : 0;
                return new Dictionary<string, object?> { ["net_score"] = correct - (wrong / 4d) };
            });

        yield return new ModuleDefinition(
            "english", "İngilizce",
            "Seviyene göre kelime kartları ekle. Tekrar tarihi ve aralığı gerçek veritabanında tutulur.",
            "flashcards", "next_review_at, id",
            [
                new ModuleField("level", "Seviye", "A1 / A2 / B1 ...", "A1"),
                new ModuleField("front", "Ön yüz", "word"),
                new ModuleField("back", "Arka yüz", "anlam"),
                new ModuleField("next_review_at", "Sonraki tekrar", "yyyy-MM-dd"),
                new ModuleField("review_interval_days", "Aralık (gün)", "1", "1"),
                new ModuleField("is_mastered", "Ustalaşıldı (1/0)", "0", "0")
            ],
            r => r.Text("front") ?? "(kelime)",
            r => $"{r.Text("level")} → {r.Text("back")} · tekrar {r.Text("next_review_at") ?? "—"}",
            ["review_interval_days", "is_mastered"], [], ["front", "back"]);

        yield return new ModuleDefinition(
            "coding", "Yazılım Öğrenimi",
            "C# rotasındaki adımları sırayla işaretle. Aynı anda tek ana dil yaklaşımı korunur.",
            "learning_steps", "sort_order, id",
            [
                new ModuleField("title", "Adım", "Örn. Değişkenler ve tipler"),
                new ModuleField("status", "Durum", "not_started / studying / done", "not_started"),
                new ModuleField("sort_order", "Sıra", "1", "1")
            ],
            r => r.Text("title") ?? "(adım)",
            r => $"{r.Text("status")} · sıra {r.Text("sort_order")}",
            ["sort_order"], [], ["title"],
            "track = 'coding'",
            new Dictionary<string, object?> { ["track"] = "coding" });

        yield return new ModuleDefinition(
            "library", "Kütüphanem",
            "PDF, not, video bağlantısı ve kendi kaynaklarını yalnızca yol/metadata olarak sakla.",
            "library_items", "title",
            [
                new ModuleField("title", "Başlık", "Kaynak adı"),
                new ModuleField("kind", "Tür", "pdf / note / link / video", "link"),
                new ModuleField("path_or_url", "Dosya yolu veya bağlantı", "C:\\... veya https://..."),
                new ModuleField("subject_category", "Ders kategorisi (isteğe bağlı)", "tyt / school / coding ...")
            ],
            r => r.Text("title") ?? "(kaynak)",
            r => $"{r.Text("kind")} · {r.Text("path_or_url")}",
            [], [], ["title", "path_or_url"]);
    }
}
