using System.Globalization;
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
    Func<IReadOnlyDictionary<string, object?>, IReadOnlyDictionary<string, object?>>? ExtraValues = null,
    string ArchiveColumn = "",
    string ArchiveArchivedValue = "",
    string ArchiveActiveFilter = "",
    string ArchiveRestoreValue = "1",
    Func<EntityRepository, long, Task<string?>>? DeleteGuard = null,
    string DeleteLabel = "Sil",
    IReadOnlyDictionary<string, ValueRange>? Ranges = null,
    IReadOnlyList<string>? DateFields = null,
    IReadOnlyList<string>? PathOrUrlFields = null,
    IReadOnlyList<string>? DateTimeFields = null,
    string? ListSelectSql = null,
    IReadOnlyList<string>? TimeFields = null,
    string ExtraTable = "",
    IReadOnlyList<string>? ExtraFieldKeys = null,
    string ExtraKeyColumn = "task_id");

public static class ModuleCatalog
{
    private static readonly FieldChoice[] CategoryChoices =
    [
        new("school", "Okul"), new("tyt", "TYT"), new("ayt", "AYT"),
        new("english", "İngilizce"), new("coding", "Yazılım / C#")
    ];

    private static readonly FieldChoice[] ActiveChoices =
    [new("1", "Aktif"), new("0", "Pasif")];

    private static readonly FieldChoice[] WorkStatusChoices =
    [new("not_started", "Başlamadı"), new("in_progress", "Çalışılıyor"),
     new("needs_review", "Tekrar gerekiyor"), new("learned", "Öğrenildi"),
     new("unknown", "Önceki durum bilinmiyor")];

    private static readonly FieldChoice[] ConfidenceChoices =
    [new("1", "1 · Çok zayıf"), new("2", "2 · Zayıf"), new("3", "3 · Orta"),
     new("4", "4 · İyi"), new("5", "5 · Çok iyi")];

    private static readonly FieldChoice[] TaskStatusChoices =
    [new("planned", "Planlandı"), new("done", "Tamamlandı"), new("postponed", "Ertelendi")];

    private static readonly FieldChoice[] PriorityChoices =
    [new("low", "Düşük"), new("normal", "Normal"), new("high", "Yüksek")];

    private static readonly FieldChoice[] OptionChoices =
    [new("A", "A"), new("B", "B"), new("C", "C"), new("D", "D")];

    private static readonly FieldChoice[] DifficultyChoices =
    [new("easy", "Kolay"), new("normal", "Orta"), new("hard", "Zor")];

    private static readonly FieldChoice[] BinaryChoices =
    [new("1", "Evet"), new("0", "Hayır")];

    private static readonly FieldChoice[] ExamTypeChoices =
    [new("tyt", "TYT"), new("ayt", "AYT"), new("school", "Okul")];

    private static readonly FieldChoice[] LibraryKindChoices =
    [new("pdf", "PDF"), new("note", "Not"), new("link", "Bağlantı"), new("video", "Video")];

    private static readonly IReadOnlyDictionary<string, ValueRange> IdRange = new Dictionary<string, ValueRange>
    {
        ["subject_id"] = new(1, int.MaxValue),
        ["topic_id"] = new(1, int.MaxValue),
        ["parent_topic_id"] = new(1, int.MaxValue)
    };

    private static readonly IReadOnlyDictionary<string, ValueRange> MinutesRange =
        new Dictionary<string, ValueRange> { ["planned_minutes"] = new(1, 480) };

    private static readonly IReadOnlyDictionary<string, ValueRange> MasteryRange =
        new Dictionary<string, ValueRange> { ["mastery_percent"] = new(0, 100) };

    private static readonly IReadOnlyDictionary<string, ValueRange> IntervalRange =
        new Dictionary<string, ValueRange> { ["review_interval_days"] = new(1, 365) };

    private static readonly IReadOnlyDictionary<string, ValueRange> CountRange = new Dictionary<string, ValueRange>
    {
        ["correct_count"] = new(0, 1000),
        ["wrong_count"] = new(0, 1000),
        ["blank_count"] = new(0, 1000)
    };

    private static readonly IReadOnlyDictionary<string, ValueRange> SortOrderRange =
        new Dictionary<string, ValueRange> { ["sort_order"] = new(0, 10000) };

    private static readonly IReadOnlyDictionary<string, ValueRange> TopicRanges = Combine(IdRange, MasteryRange);
    private static readonly IReadOnlyDictionary<string, ValueRange> ReviewRanges = Combine(
        IdRange, IntervalRange, new Dictionary<string, ValueRange> { ["is_mastered"] = new(0, 1) });

    private static IReadOnlyDictionary<string, ValueRange> Combine(
        params IReadOnlyDictionary<string, ValueRange>[] sources)
    {
        var combined = new Dictionary<string, ValueRange>(StringComparer.Ordinal);
        foreach (var source in sources)
        {
            foreach (var (key, range) in source)
            {
                combined[key] = range;
            }
        }
        return combined;
    }

    private static string FormatWorkStatus(string? status)
    {
        var normalized = status switch { "studying" => "in_progress", "done" => "learned", _ => status };
        return WorkStatusChoices.FirstOrDefault(choice => choice.Value == normalized)?.Display ?? normalized ?? "—";
    }

    /// <summary>
    /// Aktif dersler. Düzenlenen kayıt arşivli bir derse bağlıysa mevcut değer
    /// yalnızca o kayıt için "(arşivli)" etiketiyle listeye eklenir.
    /// </summary>
    private static readonly FieldLookup SubjectLookup = new(
        "SELECT id AS value, name AS display FROM subjects WHERE is_active = 1 ORDER BY category, sort_order, name",
        IncludeCurrentSql: "SELECT id AS value, name || ' — arşivli' AS display FROM subjects WHERE id = $current");

    /// <summary>Seçili derse ait, arşivlenmemiş konular.</summary>
    private static readonly FieldLookup TopicLookup = new(
        "SELECT t.id AS value, t.name || ' — ' || COALESCE(s.name, '') AS display " +
        "FROM topics t LEFT JOIN subjects s ON s.id = t.subject_id " +
        "WHERE t.status <> 'archived' ORDER BY t.name",
        DependsOnField: "subject_id",
        FilteredSql: "SELECT t.id AS value, t.name || ' — ' || COALESCE(s.name, '') AS display " +
                     "FROM topics t LEFT JOIN subjects s ON s.id = t.subject_id " +
                     "WHERE t.status <> 'archived' AND t.subject_id = $subjectId ORDER BY t.name",
        IncludeCurrentSql: "SELECT t.id AS value, t.name || ' — arşivli' AS display " +
                           "FROM topics t WHERE t.id = $current");

    /// <summary>Eşleştirilebilir kullanıcı konuları; arşivli konular düzenlemede korunur.</summary>
    private static readonly FieldLookup MappingTopicLookup = new(
        "SELECT t.id AS value, t.name || ' — ' || COALESCE(s.name, '') AS display " +
        "FROM topics t LEFT JOIN subjects s ON s.id = t.subject_id " +
        "WHERE t.status <> 'archived' ORDER BY s.category, s.sort_order, t.name",
        IncludeCurrentSql: "SELECT t.id AS value, t.name || ' — arşivli' AS display " +
                           "FROM topics t WHERE t.id = $current");

    /// <summary>İçerik kataloğu konuları; stable_key kalıcı değer olarak yazılır.</summary>
    private static readonly FieldLookup ContentTopicLookup = new(
        "SELECT c.stable_key AS value, c.title || ' — ' || COALESCE(t.title, '') AS display " +
        "FROM content_topics c LEFT JOIN content_tracks t ON t.stable_key = c.track_key " +
        "ORDER BY t.sort_order, c.sort_order, c.title",
        IncludeCurrentSql: "SELECT stable_key AS value, title || ' — arşivli/aktif değil' AS display " +
                           "FROM content_topics WHERE stable_key = $current");

    public static readonly IReadOnlyDictionary<string, ModuleDefinition> All = Build().ToDictionary(m => m.Key);

    private static IEnumerable<ModuleDefinition> Build()
    {
        yield return new ModuleDefinition(
            "subjects", "Derslerim",
            "Ders ekle, düzenle veya arşivle. Arşivleme konularını ve ilişkili verileri silmez; geri alabilirsin.",
            "subjects", "category, sort_order, name",
            [
                new ModuleField("name", "Ders adı", "Örn. Matematik"),
                new ModuleField("category", "Kategori", "school / tyt / ayt / english / coding", "school", CategoryChoices),
                new ModuleField("sort_order", "Sıra", "1", "0"),
                new ModuleField("is_active", "Durum", "Aktif / Pasif", "1", ActiveChoices)
            ],
            r => r.Text("name") ?? "(ders)",
            r => $"{r.Text("category")} · {r.Number("topic_count"):0} konu · sıra {r.Text("sort_order")}" +
                 (r.Text("is_active") == "0" ? " · arşivli" : ""),
            ["sort_order", "is_active"], [], ["name", "category"],
            ArchiveColumn: "is_active", ArchiveArchivedValue: "0",
            ArchiveActiveFilter: "is_active = 1", ArchiveRestoreValue: "1",
            DeleteLabel: "Arşivle", Ranges: SortOrderRange,
            ListSelectSql: """
                SELECT s.*, (SELECT COUNT(*) FROM topics t WHERE t.subject_id = s.id) AS topic_count
                FROM subjects s
                """);

        yield return new ModuleDefinition(
            "learning", "Dersler ve Konular",
            "Kişisel ders ve konu listen. Bu modüldeki takip durumu, İçerik Merkezi ilerlemesinden bağımsızdır; kaynak ve notları konu detayından yönet.",
            "topics", "name",
            [
                new ModuleField("subject_id", "Ders", "Listeden seçin", "", null, SubjectLookup),
                new ModuleField("parent_topic_id", "Üst konu (isteğe bağlı)", "Listeden seçin", "", null, TopicLookup),
                new ModuleField("name", "Konu adı", "Örn. Üslü ifadeler"),
                new ModuleField("status", "Kişisel ilerleme", "Durum İçerik Merkezi'ne otomatik aktarılmaz", "not_started", WorkStatusChoices),
                new ModuleField("mastery_percent", "Ustalık %", "0–100", "0"),
                new ModuleField("confidence_level", "Güven seviyesi (1–5)", "Ne kadar iyi biliyorum?", "", ConfidenceChoices),
                new ModuleField("last_studied_at", "Son çalışma tarihi", "yyyy-aa-gg", "")
            ],
            r => r.Text("name") ?? "(konu)",
            r => $"{FormatWorkStatus(r.Text("status"))} · %{r.Number("mastery_percent"):0}" +
                 (r.Text("confidence_level") is { } conf ? $" · güven {Convert.ToInt32(r.Number("confidence_level"))}/5" : "") +
                 (r.Text("status") == "archived" ? " · arşivli" : ""),
            ["subject_id", "parent_topic_id", "mastery_percent", "confidence_level"], ["mastery_percent", "confidence_level"], ["subject_id", "name"],
            ArchiveColumn: "status", ArchiveArchivedValue: "archived",
            ArchiveActiveFilter: "status <> 'archived'", ArchiveRestoreValue: "unknown",
            DeleteGuard: ModuleDeleteGuards.TopicAsync,
            Ranges: Combine(IdRange, MasteryRange, new Dictionary<string, ValueRange> { ["confidence_level"] = new(1, 5) }),
            DateFields: ["last_studied_at"]);

        yield return new ModuleDefinition(
            "topic-map", "Konu Eşleştirme",
            "Kendi konularını İçerik Merkezi'ndeki konularla elle eşleştir. İsim benzerliğinden otomatik eşleştirme yapılmaz; bir konu birden fazla içerik konusuna bağlanabilir.",
            "topic_content_links", "topic_name, sort_order, content_title",
            [
                new ModuleField("topic_id", "Kullanıcı konusu", "Listeden seçin", "", null, MappingTopicLookup),
                new ModuleField("content_topic_key", "İçerik konusu", "Listeden seçin", "", null, ContentTopicLookup),
                new ModuleField("sort_order", "Sıra", "0", "0"),
                new ModuleField("note", "Eşleştirme notu", "İsteğe bağlı")
            ],
            r => $"{r.Text("topic_name") ?? "konu"} ↔ {r.Text("content_title") ?? "içerik"}",
            r => $"sıra {r.Number("sort_order"):0}" +
                 (string.IsNullOrWhiteSpace(r.Text("note")) ? "" : $" · {r.Text("note")}"),
            ["topic_id", "sort_order"], [], ["topic_id", "content_topic_key"],
            Ranges: Combine(IdRange, SortOrderRange),
            ListSelectSql: """
                SELECT m.*, t.name AS topic_name, c.title AS content_title
                FROM topic_content_links m
                JOIN topics t ON t.id = m.topic_id
                JOIN content_topics c ON c.stable_key = m.content_topic_key
                """);

        yield return new ModuleDefinition(
            "planner", "Çalışma Planım",
            "Görev ekle, gün/saat ve süre ver, öncelik ve durumunu güncelle. Plan gerçek SQLite kaydı olarak saklanır.",
            "study_tasks",
            "planned_start, COALESCE(d.planned_time, '99:99'), " +
            "CASE COALESCE(d.priority, 'normal') WHEN 'high' THEN 0 WHEN 'normal' THEN 1 ELSE 2 END, t.id",
            [
                new ModuleField("title", "Görev", "Örn. TGY – konu tekrarı"),
                new ModuleField("subject_id", "Ders (isteğe bağlı)", "Listeden seçin", "", null, SubjectLookup),
                new ModuleField("planned_start", "Planlanan tarih", "yyyy-MM-dd"),
                new ModuleField("planned_time", "Planlanan saat", "HH:mm (isteğe bağlı)"),
                new ModuleField("planned_minutes", "Süre (dk)", "25", "25"),
                new ModuleField("priority", "Öncelik", "Normal", "normal", PriorityChoices),
                new ModuleField("status", "Durum", "planned / done / postponed", "planned", TaskStatusChoices)
            ],
            r => r.Text("title") ?? "(görev)",
            r => $"{r.Text("planned_start") ?? "tarih yok"}" +
                 (string.IsNullOrWhiteSpace(r.Text("planned_time")) ? "" : $" {r.Text("planned_time")}") +
                 $" · {r.Text("planned_minutes") ?? "0"} dk · {r.Text("priority") ?? "normal"} · {r.Text("status")}",
            ["subject_id", "planned_minutes"], [], ["title"],
            Ranges: Combine(IdRange, MinutesRange), DateFields: ["planned_start"],
            ListSelectSql: """
                SELECT t.*, COALESCE(d.planned_time, '') AS planned_time,
                       COALESCE(d.priority, 'normal') AS priority
                FROM study_tasks t
                LEFT JOIN study_task_plan_details d ON d.task_id = t.id
                """,
            TimeFields: ["planned_time"],
            ExtraTable: "study_task_plan_details", ExtraFieldKeys: ["planned_time", "priority"]);

        yield return new ModuleDefinition(
            "questions", "Soru Merkezi",
            "Kendi sorularını, seçeneklerini ve doğru cevaplarını soru bankana kaydet. 'Yerleşik' etiketli sorular İçerik Merkezi kataloğundan gelir; bunların deneme geçmişi ve eşleşmesi korunur. Bu ekran soru düzenler; mini test sonuçları katalog sorularından tutulur.",
            "questions", "created_at DESC, id DESC",
            [
                new ModuleField("subject_id", "Ders (isteğe bağlı)", "Listeden seçin", "", null, SubjectLookup),
                new ModuleField("topic_id", "Konu (isteğe bağlı)", "Listeden seçin", "", null, TopicLookup),
                new ModuleField("prompt", "Soru metni", "Soruyu yaz"),
                new ModuleField("option_a", "A seçeneği", ""),
                new ModuleField("option_b", "B seçeneği", ""),
                new ModuleField("option_c", "C seçeneği", ""),
                new ModuleField("option_d", "D seçeneği", ""),
                new ModuleField("correct_option", "Doğru seçenek", "A / B / C / D", "A", OptionChoices),
                new ModuleField("explanation", "Açıklama (isteğe bağlı)", ""),
                new ModuleField("difficulty", "Zorluk (isteğe bağlı)", "Kolay / Orta / Zor", "", DifficultyChoices),
                new ModuleField("option_a_explanation", "A şıkkı açıklaması (isteğe bağlı)", ""),
                new ModuleField("option_b_explanation", "B şıkkı açıklaması (isteğe bağlı)", ""),
                new ModuleField("option_c_explanation", "C şıkkı açıklaması (isteğe bağlı)", ""),
                new ModuleField("option_d_explanation", "D şıkkı açıklaması (isteğe bağlı)", "")
            ],
            r => $"{r.Text("source_label") ?? "Kendi sorun"} · {r.Text("prompt") ?? "(soru)"}",
            r => $"{r.Text("source_label") ?? "Kendi sorun"} · Doğru: {r.Text("correct_option")} · " +
                 $"{r.Text("option_a")} / {r.Text("option_b")}",
            ["subject_id", "topic_id"], [], ["prompt", "option_a", "option_b", "option_c", "option_d", "correct_option"],
            DeleteGuard: ModuleDeleteGuards.QuestionAsync, Ranges: IdRange,
            ListSelectSql: """
                SELECT q.*, d.difficulty, d.option_a_explanation, d.option_b_explanation,
                       d.option_c_explanation, d.option_d_explanation,
                       CASE WHEN m.question_id IS NULL THEN 'Kendi sorun' ELSE 'Yerleşik' END AS source_label
                FROM questions q
                LEFT JOIN question_details d ON d.question_id = q.id
                LEFT JOIN lesson_quiz_map m ON m.question_id = q.id
                """,
            ExtraTable: "question_details",
            ExtraFieldKeys: ["difficulty", "option_a_explanation", "option_b_explanation", "option_c_explanation", "option_d_explanation"],
            ExtraKeyColumn: "question_id");

        yield return new ModuleDefinition(
            "wrongbook", "Yanlış Defterim",
            "Yanlış veya boş bıraktığın soruları kaydet. Doğru tekrarda aralık 1→3→7→14→30 güne açılır.",
            "question_errors", "next_review_at, id",
            [
                new ModuleField("subject_id", "Ders (isteğe bağlı)", "Listeden seçin", "", null, SubjectLookup),
                new ModuleField("topic_id", "Konu (isteğe bağlı)", "Listeden seçin", "", null, TopicLookup),
                new ModuleField("question_text", "Soru / hatırlatma", "Soruyu kısaca yaz"),
                new ModuleField("mistake_reason", "Hata nedeni", "Örn. kavram karışıklığı"),
                new ModuleField("solution_note", "Çözüm notu", ""),
                new ModuleField("next_review_at", "Sonraki tekrar", "yyyy-MM-dd"),
                new ModuleField("review_interval_days", "Aralık (gün)", "1", "1"),
                new ModuleField("is_mastered", "Ustalaşıldı", "0", "0", BinaryChoices)
            ],
            r => r.Text("question_text") ?? "(soru)",
            r => $"{r.Text("mistake_reason") ?? "neden yok"} · tekrar {r.Text("next_review_at") ?? "—"} · aralık {r.Text("review_interval_days")} gün",
            ["subject_id", "topic_id", "review_interval_days", "is_mastered"], [], ["question_text"],
            Ranges: ReviewRanges, DateFields: ["next_review_at"], DateTimeFields: ["next_review_at"]);

        yield return new ModuleDefinition(
            "exams", "Denemeler",
            "Deneme ve yazılı sonuçlarını kaydet. Net = doğru − yanlış / 4 formülü otomatik hesaplanır.",
            "exam_results", "exam_date DESC, id DESC",
            [
                new ModuleField("exam_name", "Deneme adı", "Örn. TTY 1"),
                new ModuleField("exam_type", "Tür", "tyt / ayt / school", "tyt", ExamTypeChoices),
                // UTC tarihi Türkiye'de akşam saatlerinde önceki günü gösterir;
                // varsayılan her zaman kullanıcının yerel takvim günü olur.
                new ModuleField("exam_date", "Tarih", "yyyy-MM-dd",
                    DateOnly.FromDateTime(DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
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
            },
            Ranges: CountRange, DateFields: ["exam_date"]);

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
                new ModuleField("is_mastered", "Ustalaşıldı", "0", "0", BinaryChoices)
            ],
            r => r.Text("front") ?? "(kelime)",
            r => $"{r.Text("level")} → {r.Text("back")} · tekrar {r.Text("next_review_at") ?? "—"}",
            ["review_interval_days", "is_mastered"], [], ["front", "back"],
            Ranges: ReviewRanges, DateFields: ["next_review_at"], DateTimeFields: ["next_review_at"]);

        yield return new ModuleDefinition(
            "coding", "Yazılım Öğrenimi",
            "C# rotasındaki adımları sırayla işaretle. Aynı anda tek ana dil yaklaşımı korunur.",
            "learning_steps", "sort_order, id",
            [
                new ModuleField("title", "Adım", "Örn. Değişkenler ve tipler"),
                new ModuleField("status", "Durum", "not_started / in_progress / needs_review / learned", "not_started", WorkStatusChoices),
                new ModuleField("sort_order", "Sıra", "1", "1")
            ],
            r => r.Text("title") ?? "(adım)",
            r => $"{r.Text("status")} · sıra {r.Text("sort_order")}",
            ["sort_order"], [], ["title"],
            "track = 'coding'",
            new Dictionary<string, object?> { ["track"] = "coding" },
            Ranges: SortOrderRange);

        yield return new ModuleDefinition(
            "library", "Kütüphanem",
            "PDF, not, video ve web kaynaklarını kaydet; seçili kaynağı varsayılan uygulamasında veya tarayıcıda aç.",
            "library_items", "title",
            [
                new ModuleField("title", "Başlık", "Kaynak adı"),
                new ModuleField("kind", "Tür", "pdf / note / link / video", "link", LibraryKindChoices),
                new ModuleField("path_or_url", "Dosya yolu veya bağlantı", "C:\\... veya https://..."),
                new ModuleField("subject_category", "Ders kategorisi (isteğe bağlı)", "tyt / school / coding ...")
            ],
            r => r.Text("title") ?? "(kaynak)",
            r => $"{r.Text("kind")} · {r.Text("path_or_url")}",
            [], [], ["title", "path_or_url"], PathOrUrlFields: ["path_or_url"]);
    }
}
