using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.Services;

/// <summary>
/// Haftalık Plan sayfasının veri katmanı: günlük çalışma blokları serbest ve
/// tamamen özelleştirilebilir; Planner görevlerinden bağımsızdır. Hafta anahtarı
/// pazartesinin "yyyy-MM-dd" tarihidir (PlannerService.StartOfWeek ile aynı kural).
/// </summary>
public sealed class StudyPlanService(EntityRepository entities) : IPlanSummaryService
{
    public static readonly string[] Categories =
    [
        "Matematik", "Geometri", "Türkçe", "İngilizce", "Fizik", "Kimya",
        "Biyoloji", "Tarih", "Coğrafya", "Yazılım", "Tekrar", "Deneme",
        "Okul Dersi", "Dinlenme", "Diğer"
    ];

    public record PlanBlock(
        long Id,
        int DayOffset,
        string Title,
        string Category,
        string? StartTime,
        int? DurationMinutes,
        string Note,
        bool IsDone,
        int SortOrder,
        string? BlockKind = null,
        string? Status = null);

    /// <summary>Görev türleri; plan analizi ve AI önerisi bu türleri kullanır.</summary>
    public static readonly string[] BlockKinds =
    [
        "Yeni konu", "Konu tekrarı", "Soru çözme", "Deneme",
        "İngilizce kelime", "İngilizce dinleme", "İngilizce konuşma", "İngilizce gramer",
        "Yazılım teorisi", "Kodlama pratiği", "Proje", "PDF/Video", "Yanlış analizi"
    ];

    public static string WeekKey(DateOnly weekStart) =>
        weekStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    public Task LogErrorAsync(string message, string source) =>
        entities.LogErrorAsync(message, source);

    public async Task<IReadOnlyList<PlanBlock>> LoadWeekAsync(
        DateOnly weekStart, CancellationToken cancellationToken = default)
    {
        var rows = await entities.QueryAsync(
            """
            SELECT id, day_offset, title, category, start_time, duration_minutes, note, is_done, sort_order,
                   block_kind, status
            FROM weekly_plan_blocks
            WHERE week_start = $week
            ORDER BY day_offset, sort_order, id;
            """,
            ("$week", WeekKey(weekStart)));
        return rows.Select(Map).ToList();
    }

    private static PlanBlock Map(EntityRow row) => new(
        row.Id,
        Convert.ToInt32(row.Number("day_offset")),
        row.Text("title") ?? "",
        string.IsNullOrWhiteSpace(row.Text("category")) ? "Diğer" : row.Text("category")!,
        string.IsNullOrWhiteSpace(row.Text("start_time")) ? null : row.Text("start_time"),
        row.Number("duration_minutes") is > 0 ? Convert.ToInt32(row.Number("duration_minutes")) : null,
        row.Text("note") ?? "",
        Convert.ToInt32(row.Number("is_done")) == 1,
        Convert.ToInt32(row.Number("sort_order")),
        string.IsNullOrWhiteSpace(row.Text("block_kind")) ? null : row.Text("block_kind"),
        string.IsNullOrWhiteSpace(row.Text("status")) ? null : row.Text("status"));

    public async Task<long> AddBlockAsync(
        DateOnly weekStart, int dayOffset, string title, string category,
        string? startTime, int? durationMinutes, string note,
        CancellationToken cancellationToken = default,
        string? blockKind = null)
    {
        if (dayOffset is < 0 or > 6)
            throw new ArgumentOutOfRangeException(nameof(dayOffset));
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Blok başlığı boş olamaz.");
        if (startTime is not null && !System.Text.RegularExpressions.Regex.IsMatch(
                startTime, "^([01]?[0-9]|2[0-3]):[0-5][0-9]$"))
            throw new InvalidOperationException("Saat biçimi SS:dd olmalı (ör. 18:30).");
        if (durationMinutes is < 1 or > 600)
            throw new InvalidOperationException("Süre 1–600 dakika arasında olmalı.");

        var order = await entities.QueryAsync(
            "SELECT COALESCE(MAX(sort_order), 0) + 1 AS next FROM weekly_plan_blocks WHERE week_start = $week AND day_offset = $day;",
            ("$week", WeekKey(weekStart)), ("$day", dayOffset));
        var sortOrder = order.Count > 0 ? Convert.ToInt32(order[0].Number("next")) : 1;

        return await entities.InsertAsync("weekly_plan_blocks", new Dictionary<string, object?>
        {
            ["week_start"] = WeekKey(weekStart),
            ["day_offset"] = dayOffset,
            ["title"] = title.Trim(),
            ["category"] = string.IsNullOrWhiteSpace(category) ? "Diğer" : category.Trim(),
            ["start_time"] = string.IsNullOrWhiteSpace(startTime) ? DBNull.Value : startTime,
            ["duration_minutes"] = durationMinutes ?? (object)DBNull.Value,
            ["note"] = note?.Trim() ?? "",
            ["is_done"] = 0,
            ["sort_order"] = sortOrder,
            ["block_kind"] = string.IsNullOrWhiteSpace(blockKind) ? DBNull.Value : blockKind!.Trim()
        });
    }

    /// <summary>
    /// Yapılmayan bir bloğu aynı hafta içinde başka güne taşır. Görev
    /// başarısız sayılmaz; durum 'postponed' olarak kaydedilir.
    /// </summary>
    public async Task PostponeBlockAsync(long id, int targetDayOffset, CancellationToken cancellationToken = default)
    {
        if (targetDayOffset is < 0 or > 6)
            throw new ArgumentOutOfRangeException(nameof(targetDayOffset));

        await entities.ExecuteAsync(
            """
            UPDATE weekly_plan_blocks
               SET day_offset = $day, status = 'postponed', is_done = 0,
                   updated_at = CURRENT_TIMESTAMP
             WHERE id = $id;
            """,
            ("$id", id), ("$day", targetDayOffset));
    }

    public async Task UpdateBlockAsync(
        long id, int dayOffset, string title, string category,
        string? startTime, int? durationMinutes, string note,
        CancellationToken cancellationToken = default)
    {
        if (dayOffset is < 0 or > 6)
            throw new ArgumentOutOfRangeException(nameof(dayOffset));
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidOperationException("Blok başlığı boş olamaz.");
        if (startTime is not null && !System.Text.RegularExpressions.Regex.IsMatch(
                startTime, "^([01]?[0-9]|2[0-3]):[0-5][0-9]$"))
            throw new InvalidOperationException("Saat biçimi SS:dd olmalı (ör. 18:30).");
        if (durationMinutes is < 1 or > 600)
            throw new InvalidOperationException("Süre 1–600 dakika arasında olmalı.");

        await entities.ExecuteAsync(
            """
            UPDATE weekly_plan_blocks
               SET day_offset = $day, title = $title, category = $category,
                   start_time = $start, duration_minutes = $duration,
                   note = $note, updated_at = CURRENT_TIMESTAMP
             WHERE id = $id;
            """,
            ("$id", id), ("$day", dayOffset), ("$title", title.Trim()),
             ("$category", string.IsNullOrWhiteSpace(category) ? "Diğer" : category.Trim()),
             ("$start", string.IsNullOrWhiteSpace(startTime) ? DBNull.Value : startTime),
             ("$duration", durationMinutes ?? (object)DBNull.Value),
             ("$note", note?.Trim() ?? ""));
    }

    /// <summary>
    /// Blok tamamlama durumunu değiştirir. P2-03: tamamlama aynı transaction'da
    /// birleşik öğrenme geçmişine de yazılır (source=planner, idempotent anahtar);
    /// geri almada yalnızca bu bloğa ait projeksiyon kaydı kaldırılır — böylece
    /// gerçekleşmeyen blok geçmişte tamamlanmış görünmez.
    /// </summary>
    public async Task ToggleDoneAsync(long id, bool isDone, CancellationToken cancellationToken = default) =>
        await entities.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                "UPDATE weekly_plan_blocks SET is_done = $done, updated_at = CURRENT_TIMESTAMP WHERE id = $id;",
                ("$id", id), ("$done", isDone ? 1 : 0));

            var activityKey = $"plan-block:{id}:done";
            if (!isDone)
            {
                await db.ExecuteAsync(
                    "DELETE FROM learning_activities WHERE activity_key = $k AND source = 'planner';",
                    ("$k", activityKey));
                return;
            }

            var rows = await db.QueryAsync(
                "SELECT title, duration_minutes FROM weekly_plan_blocks WHERE id = $id;", ("$id", id));
            var minutes = rows.Count > 0 ? Convert.ToInt32(rows[0].Number("duration_minutes")) : 0;
            await new LearningActivityService(db).RecordAsync(new LearningActivityRecord(
                activityKey,
                "planner",
                "plan_block_completed",
                Detail: rows.Count > 0 ? rows[0].Text("title") ?? "" : "",
                DurationSeconds: Math.Max(0, minutes) * 60), cancellationToken);
        }, cancellationToken);

    public async Task DeleteBlockAsync(long id, CancellationToken cancellationToken = default) =>
        await entities.DeleteAsync("weekly_plan_blocks", id);

    /// <summary>
    /// Blok için çalışma oturumu açar (study_sessions, notes = "weekly_plan:{id}").
    /// started_at YEREL saat "yyyy-MM-dd HH:mm:ss" (şema standardı).
    /// </summary>
    public async Task<long> StartBlockSessionAsync(long blockId, CancellationToken cancellationToken = default)
    {
        if (blockId <= 0) throw new ArgumentOutOfRangeException(nameof(blockId));
        // Varlık kontrolü + açık oturum kontrolü + insert tek transaction'da:
        // eşzamanlı çift tıklama aynı bloğa iki açık oturum açamasın.
        return await entities.ExecuteInTransactionAsync(async db =>
        {
            var exists = await db.QueryAsync(
                "SELECT id FROM weekly_plan_blocks WHERE id = $id;", ("$id", blockId));
            if (exists.Count == 0) throw new InvalidOperationException("Blok bulunamadı.");

            var open = await db.QueryAsync(
                "SELECT id FROM study_sessions WHERE ended_at IS NULL AND notes = $notes ORDER BY id DESC LIMIT 1;",
                ("$notes", $"weekly_plan:{blockId}"));
            if (open.Count > 0) return open[0].Id;

            var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            return await db.InsertAsync("study_sessions", new Dictionary<string, object?>
            {
                ["subject_id"] = DBNull.Value,
                ["topic_id"] = DBNull.Value,
                ["started_at"] = now,
                ["ended_at"] = DBNull.Value,
                ["duration_seconds"] = 0,
                ["notes"] = $"weekly_plan:{blockId}"
            });
        }, cancellationToken);
    }

    /// <summary>
    /// Bloğun açık oturumunu kapatır: ended_at ve gerçek geçen süre yazılır.
    /// Oturum açık değilse 0 döner (idempotent). duration_seconds = 0 olan
    /// sıfır-süreli oturumlar Analytics'te sayılmaz; en az 1 sn yazılır.
    /// </summary>
    public async Task<int> StopBlockSessionAsync(long blockId, CancellationToken cancellationToken = default)
    {
        var sessionId = await GetOpenBlockSessionAsync(blockId);
        if (sessionId is null) return 0;

        var rows = await entities.QueryAsync(
            "SELECT started_at FROM study_sessions WHERE id = $id;", ("$id", sessionId.Value));
        var startedText = rows.Count > 0 ? rows[0].Text("started_at") : null;
        var elapsed = 1;
        if (DateTime.TryParseExact(startedText, "yyyy-MM-dd HH:mm:ss",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var started))
        {
            elapsed = Math.Max(1, (int)(DateTime.Now - started).TotalSeconds);
        }

        await entities.ExecuteAsync(
            "UPDATE study_sessions SET ended_at = $end, duration_seconds = $dur WHERE id = $id AND ended_at IS NULL;",
            ("$end", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
            ("$dur", elapsed),
            ("$id", sessionId.Value));
        return elapsed;
    }

    /// <summary>Bloğun açık oturumunun session id'si; yoksa null.</summary>
    public async Task<long?> GetOpenBlockSessionAsync(long blockId)
    {
        var rows = await entities.QueryAsync(
            "SELECT id FROM study_sessions WHERE ended_at IS NULL AND notes = $notes ORDER BY id DESC LIMIT 1;",
            ("$notes", $"weekly_plan:{blockId}"));
        return rows.Count > 0 ? rows[0].Id : null;
    }

    /// <summary>Bu haftanın bloklarını isimli şablon olarak kaydeder (aynı isim üzerine yazar).</summary>
    public async Task SaveTemplateAsync(DateOnly weekStart, string name, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Şablon adı boş olamaz.");
        if (name.Length > 60)
            throw new InvalidOperationException("Şablon adı en fazla 60 karakter olabilir.");

        var blocks = await LoadWeekAsync(weekStart, cancellationToken);
        if (blocks.Count == 0)
            throw new InvalidOperationException("Kaydedilecek blok yok; önce bu haftaya blok ekle.");

        await entities.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                "DELETE FROM plan_templates WHERE name = $name;",
                ("$name", name.Trim()));
            foreach (var block in blocks)
            {
                await db.InsertAsync("plan_templates", new Dictionary<string, object?>
                {
                    ["name"] = name.Trim(),
                    ["day_offset"] = block.DayOffset,
                    ["title"] = block.Title,
                    ["category"] = block.Category,
                    ["start_time"] = string.IsNullOrWhiteSpace(block.StartTime) ? DBNull.Value : block.StartTime,
                    ["duration_minutes"] = block.DurationMinutes ?? (object)DBNull.Value,
                    ["note"] = block.Note,
                    ["sort_order"] = block.SortOrder
                });
            }

            return true;
        }, cancellationToken);
    }

    /// <summary>Kayıtlı şablon adları (sıralı).</summary>
    public async Task<IReadOnlyList<string>> ListTemplatesAsync(CancellationToken cancellationToken = default)
    {
        var rows = await entities.QueryAsync(
            "SELECT DISTINCT name FROM plan_templates ORDER BY name;");
        return rows.Select(r => r.Text("name") ?? "").Where(n => n.Length > 0).ToList();
    }

    /// <summary>
    /// Şablonu bu haftaya uygular. Mevcut hafta doluysa exception verir (üzerine
    /// yazma yok — kullanıcı önce blokları temizler). Tamamlanma durumu sıfırdır.
    /// </summary>
    public async Task<int> ApplyTemplateAsync(string name, DateOnly weekStart, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Şablon seçilmedi.");

        var current = await entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM weekly_plan_blocks WHERE week_start = $week;",
            ("$week", WeekKey(weekStart)));
        if (Convert.ToInt32(current[0].Number("n")) > 0)
        {
            throw new InvalidOperationException(
                "Bu hafta zaten plan dolu; şablonu boş bir haftaya uygula.");
        }

        var rows = await entities.QueryAsync(
            "SELECT day_offset, title, category, start_time, duration_minutes, note, sort_order FROM plan_templates WHERE name = $name ORDER BY day_offset, sort_order;",
            ("$name", name.Trim()));
        if (rows.Count == 0)
            throw new InvalidOperationException("Şablon bulunamadı.");

        return await entities.ExecuteInTransactionAsync(async db =>
        {
            var applied = 0;
            foreach (var row in rows)
            {
                await db.InsertAsync("weekly_plan_blocks", new Dictionary<string, object?>
                {
                    ["week_start"] = WeekKey(weekStart),
                    ["day_offset"] = Convert.ToInt32(row.Number("day_offset")),
                    ["title"] = row.Text("title") ?? "",
                    ["category"] = row.Text("category") ?? "Diğer",
                    ["start_time"] = string.IsNullOrWhiteSpace(row.Text("start_time")) ? DBNull.Value : row.Text("start_time"),
                    ["duration_minutes"] = row.Number("duration_minutes") is > 0
                        ? Convert.ToInt32(row.Number("duration_minutes"))
                        : DBNull.Value,
                    ["note"] = row.Text("note") ?? "",
                    ["is_done"] = 0,
                    ["sort_order"] = Convert.ToInt32(row.Number("sort_order"))
                });
                applied++;
            }

            return applied;
        }, cancellationToken);
    }

    /// <summary>Açık blok oturumlarının blok id'leri (notes = "weekly_plan:{id}").</summary>
    public async Task<HashSet<long>> LoadOpenBlockSessionsAsync(CancellationToken cancellationToken = default)
    {
        var rows = await entities.QueryAsync(
            "SELECT notes FROM study_sessions WHERE ended_at IS NULL AND notes LIKE 'weekly_plan:%';");
        var result = new HashSet<long>();
        foreach (var row in rows)
        {
            var note = row.Text("notes");
            if (note is not null && long.TryParse(note["weekly_plan:".Length..], out var blockId))
            {
                result.Add(blockId);
            }
        }

        return result;
    }

    public sealed record WeekSummary(int PlannedMinutes, int RecordedMinutes, int DoneBlocks, int TotalBlocks)
    {
        public string Label =>
            TotalBlocks == 0
                ? "Bu hafta için plan yok."
                : $"{DoneBlocks}/{TotalBlocks} blok tamamlandı · planlanan {PlannedMinutes} dk, kaydedilen {RecordedMinutes} dk";
    }

    /// <summary>
    /// Haftalık özet: planlanan toplam süre vs. blok sayaçlarından gerçekten
    /// kaydedilen süre (study_sessions.duration_seconds). started_at YEREL
    /// olduğu için hafta filtresi blok üzerinden yapılır, tarihten değil.
    /// </summary>
    public async Task<WeekSummary> GetWeekSummaryAsync(DateOnly weekStart, CancellationToken cancellationToken = default)
    {
        var rows = await entities.QueryAsync(
            """
            SELECT COALESCE(SUM(CASE WHEN b.duration_minutes > 0 THEN b.duration_minutes ELSE 0 END), 0) AS planned,
                   (SELECT COALESCE(SUM(s.duration_seconds), 0)
                      FROM study_sessions s
                      JOIN weekly_plan_blocks b2 ON s.notes = 'weekly_plan:' || CAST(b2.id AS TEXT)
                     WHERE b2.week_start = $week) AS recorded,
                   SUM(CASE WHEN b.is_done = 1 THEN 1 ELSE 0 END) AS done,
                   COUNT(*) AS total
            FROM weekly_plan_blocks b
            WHERE b.week_start = $week;
            """,
            ("$week", WeekKey(weekStart)));
        var row = rows.FirstOrDefault();
        if (row is null)
        {
            return new WeekSummary(0, 0, 0, 0);
        }

        return new WeekSummary(
            Convert.ToInt32(row.Number("planned")),
            Convert.ToInt32(row.Number("recorded")) / 60,
            Convert.ToInt32(row.Number("done")),
            Convert.ToInt32(row.Number("total")));
    }

    /// <summary>Önceki haftanın bloklarını (tamamlanma durumu sıfırlanmış) bu haftaya kopyalar.</summary>
    public async Task<int> CopyPreviousWeekAsync(DateOnly weekStart, CancellationToken cancellationToken = default)
    {
        var previous = WeekKey(weekStart.AddDays(-7));
        var current = WeekKey(weekStart);
        var source = await entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM weekly_plan_blocks WHERE week_start = $week;", ("$week", current));
        if (Convert.ToInt32(source[0].Number("n")) > 0)
        {
            throw new InvalidOperationException(
                "Bu hafta zaten plan dolu; üzerine kopyalamak için önce mevcut blokları temizle.");
        }

        return await entities.ExecuteInTransactionAsync(async db =>
        {
            var rows = await db.QueryAsync(
                "SELECT day_offset, title, category, start_time, duration_minutes, note, sort_order " +
                "FROM weekly_plan_blocks WHERE week_start = $week ORDER BY day_offset, sort_order;",
                ("$week", previous));
            var copied = 0;
            foreach (var row in rows)
            {
                await db.InsertAsync("weekly_plan_blocks", new Dictionary<string, object?>
                {
                    ["week_start"] = current,
                    ["day_offset"] = Convert.ToInt32(row.Number("day_offset")),
                    ["title"] = row.Text("title") ?? "",
                    ["category"] = row.Text("category") ?? "Diğer",
                    ["start_time"] = string.IsNullOrWhiteSpace(row.Text("start_time"))
                        ? DBNull.Value
                        : row.Text("start_time"),
                    ["duration_minutes"] = row.Number("duration_minutes") is > 0
                        ? Convert.ToInt32(row.Number("duration_minutes"))
                        : DBNull.Value,
                    ["note"] = row.Text("note") ?? "",
                    ["is_done"] = 0,
                    ["sort_order"] = Convert.ToInt32(row.Number("sort_order"))
                });
                copied++;
            }

            return copied;
        }, cancellationToken);
    }
}
