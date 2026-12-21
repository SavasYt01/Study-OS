using Microsoft.Data.Sqlite;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Harici eğitim sağlayıcılarının (örn. Sorbil) kurs metadata'sı, kullanıcı onaylı
/// müfredat eşleştirmeleri ve manuel/izinli bildirilen ilerleme olayları için genel servis.
/// Ders içeriği saklanmaz; harici kurs tamamlanması Study OS'taki yerel ustalığı
/// (mastery) asla otomatik tamamlamaz. Tüm yazımlar transaction'lıdır.
/// </summary>
public sealed class ExternalLearningService(EntityRepository repository)
{
    private const string CourseSelect = """
        SELECT c.id, c.provider_id, c.course_key, c.title, c.category, c.level, c.url, c.status,
               MAX(e.activity_date_utc) AS last_studied_at,
               COALESCE(SUM(e.duration_minutes), 0) AS total_minutes
        FROM external_courses c
        LEFT JOIN external_learning_events e ON e.course_id = c.id
        """;

    private static string UtcNow() => DateTime.UtcNow.ToString("O");

    // ------------------------------------------------------------- courses

    public async Task<long> AddCourseAsync(ExternalCourseDraft draft, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(draft);
        if (string.IsNullOrWhiteSpace(draft.ProviderId)) throw new ArgumentException("ProviderId gerekir.", nameof(draft));
        if (string.IsNullOrWhiteSpace(draft.CourseKey)) throw new ArgumentException("CourseKey gerekir.", nameof(draft));
        if (string.IsNullOrWhiteSpace(draft.Title)) throw new ArgumentException("Kurs başlığı boş olamaz.", nameof(draft));
        if (!string.IsNullOrWhiteSpace(draft.Url) && !ExternalLearningDefaults.IsValidUrl(draft.Url))
        {
            throw new ArgumentException("Kurs bağlantısı geçerli bir http/https adresi olmalı.", nameof(draft));
        }

        var now = UtcNow();
        return await repository.ExecuteInTransactionAsync(async db =>
        {
            var existing = await db.QueryAsync(
                "SELECT id FROM external_courses WHERE provider_id = $p AND course_key = $k;",
                ("$p", draft.ProviderId), ("$k", draft.CourseKey));
            if (existing.Count > 0)
            {
                // Idempotent: aynı kurs tekrar eklenmez; metadata güncellenir.
                var id = existing[0].Id;
                await db.ExecuteAsync(
                    """
                    UPDATE external_courses SET title = $t, category = $c, level = $l, url = $u, updated_at = $n
                    WHERE id = $id;
                    """,
                    ("$t", draft.Title.Trim()), ("$c", draft.Category ?? ""), ("$l", (object?)draft.Level),
                    ("$u", draft.Url?.Trim() ?? ""), ("$n", now), ("$id", id));
                return id;
            }

            return await db.InsertAsync("external_courses", new Dictionary<string, object?>
            {
                ["provider_id"] = draft.ProviderId,
                ["course_key"] = draft.CourseKey,
                ["title"] = draft.Title.Trim(),
                ["category"] = draft.Category ?? "",
                ["level"] = draft.Level,
                ["url"] = draft.Url?.Trim() ?? "",
                ["status"] = "active",
                ["created_at"] = now,
                ["updated_at"] = now
            });
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<ExternalCourseItem>> ListCoursesAsync(
        string? providerId = null, string? category = null, CancellationToken cancellationToken = default)
    {
        var sql = CourseSelect + " " + """
            WHERE ($p = '' OR c.provider_id = $p) AND ($cat = '' OR c.category = $cat)
            GROUP BY c.id ORDER BY c.id DESC;
            """;
        var rows = await repository.QueryAsync(sql,
            ("$p", providerId ?? ""), ("$cat", category ?? ""));
        return rows.Select(MapCourse).ToList();
    }

    public async Task<ExternalCourseItem?> GetCourseAsync(long id, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(CourseSelect + " WHERE c.id = $id GROUP BY c.id;",
            ("$id", id));
        return rows.Count > 0 ? MapCourse(rows[0]) : null;
    }

    public async Task<bool> RemoveCourseAsync(long id, CancellationToken cancellationToken = default)
    {
        // Kurs silindiğinde bağlı olaylar/eşleştirmeler ON DELETE CASCADE ile kalkar.
        var affected = await repository.ExecuteAsync("DELETE FROM external_courses WHERE id = $id;", ("$id", id));
        return affected > 0;
    }

    private static ExternalCourseItem MapCourse(EntityRow row) => new(
        row.Id,
        row.Text("provider_id") ?? "",
        row.Text("course_key") ?? "",
        row.Text("title") ?? "",
        row.Text("category") ?? "",
        row.Text("level"),
        row.Text("url") ?? "",
        row.Text("status") ?? "active",
        row.Text("last_studied_at"),
        Convert.ToInt32(row.Number("total_minutes")));

    // ------------------------------------------------------------- events

    public async Task<long> AddEventAsync(ExternalLearningEventDraft draft, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(draft);
        if (await GetCourseAsync(draft.CourseId, cancellationToken) is not { } course)
        {
            throw new InvalidOperationException("Etkinlik eklenecek harici kurs bulunamadı.");
        }
        if (!ExternalLearningDefaults.IsActivityType(draft.ActivityType))
        {
            throw new ArgumentException("Geçersiz etkinlik türü: " + draft.ActivityType, nameof(draft));
        }
        if (!ExternalLearningDefaults.IsDataOrigin(draft.DataOrigin))
        {
            throw new ArgumentException("Geçersiz veri kaynağı: " + draft.DataOrigin, nameof(draft));
        }
        if (draft.DurationMinutes is < 0 or > 1440)
        {
            throw new ArgumentOutOfRangeException(nameof(draft), "Çalışma süresi 0–1440 dakika arasında olmalı.");
        }
        if (!DateTimeOffset.TryParse(draft.ActivityDateUtc, out var date))
        {
            throw new ArgumentException("Geçersiz etkinlik tarihi.", nameof(draft));
        }
        if (date > DateTimeOffset.UtcNow.AddMinutes(5))
        {
            throw new ArgumentException("Gelecekteki tarih için etkinlik kaydedilemez.", nameof(draft));
        }

        var dateUtc = date.UtcDateTime.ToString("O");
        var now = UtcNow();
        return await repository.ExecuteInTransactionAsync(async db =>
        {
            if (!string.IsNullOrWhiteSpace(draft.ExternalEventId))
            {
                // Benzersiz olay kimliği varsa mükerrerlik bu kimlikle engellenir.
                // Manuel kayıtta bu, form gönderimine ait istemci tarafı anahtarıdır:
                // aynı gönderim tekrar edilirse ikinci kayıt oluşmaz; iki ayrı
                // çalışma (farklı kimlik) aynı günde de ayrı ayrı saklanır.
                var dup = await db.QueryAsync(
                    "SELECT id FROM external_learning_events WHERE provider_id = $p AND external_event_id = $e;",
                    ("$p", course.ProviderId), ("$e", draft.ExternalEventId));
                if (dup.Count > 0) return dup[0].Id;
            }
            else if (draft.DataOrigin == "manual")
            {
                // Kimliksiz manuel kayıt her zaman yeni ve benzersiz sayılır:
                // aynı gün aynı kurs/tür/süre iki ayrı çalışma da kaydedilebilir.
                // Mükerrerlik koruması istemci tarafı olay kimliğiyle sağlanır.
                draft = draft with { ExternalEventId = "manual-" + Guid.NewGuid().ToString("N") };
            }

            try
            {
                return await db.InsertAsync("external_learning_events", new Dictionary<string, object?>
                {
                    ["provider_id"] = course.ProviderId,
                    ["course_id"] = draft.CourseId,
                    ["external_event_id"] = draft.ExternalEventId,
                    ["activity_type"] = draft.ActivityType,
                    ["activity_date_utc"] = dateUtc,
                    ["duration_minutes"] = draft.DurationMinutes,
                    ["completion_status"] = string.IsNullOrWhiteSpace(draft.CompletionStatus) ? "in_progress" : draft.CompletionStatus,
                    ["topic_mapping_key"] = draft.TopicMappingKey,
                    ["user_note"] = draft.UserNote,
                    ["data_origin"] = draft.DataOrigin,
                    ["created_at"] = now,
                    ["updated_at"] = now
                });
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19 &&
                ex.SqliteExtendedErrorCode is 2067 or 1555)
            {
                // v39 UNIQUE indeks backstop'u: eşzamanlı istek zaten mevcut kaydı
                // oluşturmuşsa hata vermek yerine mevcut kayıt kimliğini iade et.
                // Farklı kimlikle aynı gün ayrı çalışma bu yola girmez.
                var existing = await db.QueryAsync(
                    "SELECT id FROM external_learning_events WHERE provider_id = $p AND external_event_id = $e;",
                    ("$p", course.ProviderId), ("$e", draft.ExternalEventId));
                if (existing.Count > 0) return existing[0].Id;
                throw;
            }
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<ExternalLearningEventItem>> ListEventsAsync(
        string? providerId = null, long? courseId = null, int take = 50, CancellationToken cancellationToken = default)
    {
        var sql = """
            SELECT e.id, e.provider_id, e.course_id, e.external_event_id, e.activity_type,
                   e.activity_date_utc, e.duration_minutes, e.completion_status,
                   e.topic_mapping_key, e.user_note, e.data_origin, c.title AS course_title
            FROM external_learning_events e
            JOIN external_courses c ON c.id = e.course_id
            WHERE ($p = '' OR e.provider_id = $p) AND ($c = 0 OR e.course_id = $c)
            ORDER BY e.activity_date_utc DESC, e.id DESC
            LIMIT $take;
            """;
        var rows = await repository.QueryAsync(sql,
            ("$p", providerId ?? ""), ("$c", courseId ?? 0), ("$take", Math.Clamp(take, 1, 500)));
        return rows.Select(row => new ExternalLearningEventItem(
            row.Id,
            row.Text("provider_id") ?? "",
            Convert.ToInt64(row.Values["course_id"]),
            row.Text("external_event_id"),
            row.Text("activity_type") ?? "",
            row.Text("activity_date_utc") ?? "",
            Convert.ToInt32(row.Number("duration_minutes")),
            row.Text("completion_status") ?? "in_progress",
            row.Text("topic_mapping_key"),
            row.Text("user_note"),
            row.Text("data_origin") ?? "manual",
            row.Text("course_title") ?? "")).ToList();
    }

    public async Task<bool> DeleteEventAsync(long id, CancellationToken cancellationToken = default)
    {
        // Yalnızca manuel kayıtlar kullanıcı tarafından silinebilir; resmî kaynak kayıtlarına dokunulmaz.
        var affected = await repository.ExecuteAsync(
            "DELETE FROM external_learning_events WHERE id = $id AND data_origin = 'manual';", ("$id", id));
        return affected > 0;
    }

    // ------------------------------------------------------------- mappings

    public async Task<long> AddMappingAsync(ExternalCourseMappingDraft draft, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(draft);
        if (await GetCourseAsync(draft.ExternalCourseId, cancellationToken) is null)
        {
            throw new InvalidOperationException("Eşleştirilecek harici kurs bulunamadı.");
        }
        if (!ExternalLearningDefaults.IsMappingType(draft.MappingType))
        {
            throw new ArgumentException("Geçersiz eşleştirme türü: " + draft.MappingType, nameof(draft));
        }
        if (string.IsNullOrWhiteSpace(draft.InternalTopicKey))
        {
            throw new ArgumentException("Eşleştirme için müfredattan bir iç konu seçilmeli.", nameof(draft));
        }

        // Konu anahtarı elle yazılamaz: müfredatta gerçekten var olmalı.
        var topicRows = await repository.QueryAsync(
            "SELECT stable_key, track_key, title FROM content_topics WHERE stable_key = $k;",
            ("$k", draft.InternalTopicKey));
        if (topicRows.Count == 0)
        {
            throw new ArgumentException(
                $"Seçili konu '{draft.InternalTopicKey}' müfredatta bulunamadı; eşleştirme kaydedilemez.",
                nameof(draft));
        }
        var topicTrack = topicRows[0].Text("track_key") ?? "";
        if (!string.IsNullOrWhiteSpace(draft.InternalTrackKey) &&
            !string.Equals(draft.InternalTrackKey, topicTrack, StringComparison.Ordinal))
        {
            throw new ArgumentException(
                $"Rota anahtarı '{draft.InternalTrackKey}' seçili konunun rotası '{topicTrack}' ile eşleşmiyor.",
                nameof(draft));
        }
        var effectiveTrackKey = topicTrack;

        return await repository.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                """
                INSERT INTO external_course_mappings
                    (external_course_id, internal_track_key, internal_topic_key, skill_key,
                     mapping_type, is_confirmed_by_user, created_at)
                VALUES ($c, $t, $k, $s, $m, $f, $n)
                ON CONFLICT(external_course_id, internal_topic_key, skill_key) DO UPDATE SET
                    mapping_type = excluded.mapping_type,
                    is_confirmed_by_user = excluded.is_confirmed_by_user;
                """,
                ("$c", draft.ExternalCourseId), ("$t", effectiveTrackKey),
                ("$k", draft.InternalTopicKey), ("$s", draft.SkillKey ?? ""),
                ("$m", draft.MappingType), ("$f", draft.IsConfirmedByUser ? 1 : 0), ("$n", UtcNow()));
            var rows = await db.QueryAsync(
                "SELECT id FROM external_course_mappings WHERE external_course_id = $c AND internal_topic_key = $k AND skill_key = $s;",
                ("$c", draft.ExternalCourseId), ("$k", draft.InternalTopicKey ?? ""), ("$s", draft.SkillKey ?? ""));
            return rows.Count > 0 ? rows[0].Id : 0;
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<ExternalCourseMappingItem>> ListMappingsAsync(
        long? courseId = null, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT id, external_course_id, internal_track_key, internal_topic_key, skill_key,
                   mapping_type, is_confirmed_by_user
            FROM external_course_mappings
            WHERE ($c = 0 OR external_course_id = $c)
            ORDER BY id DESC;
            """,
            ("$c", courseId ?? 0));
        return rows.Select(row => new ExternalCourseMappingItem(
            row.Id,
            Convert.ToInt64(row.Values["external_course_id"]),
            row.Text("internal_track_key") ?? "",
            row.Text("internal_topic_key") ?? "",
            row.Text("skill_key") ?? "",
            row.Text("mapping_type") ?? "supplementary",
            Convert.ToInt32(row.Number("is_confirmed_by_user")) == 1)).ToList();
    }

    public async Task<bool> SetMappingConfirmedAsync(long id, bool confirmed, CancellationToken cancellationToken = default)
    {
        var affected = await repository.ExecuteAsync(
            "UPDATE external_course_mappings SET is_confirmed_by_user = $f WHERE id = $id;",
            ("$f", confirmed ? 1 : 0), ("$id", id));
        return affected > 0;
    }

    public async Task<bool> RemoveMappingAsync(long id, CancellationToken cancellationToken = default)
    {
        var affected = await repository.ExecuteAsync("DELETE FROM external_course_mappings WHERE id = $id;", ("$id", id));
        return affected > 0;
    }

    // ------------------------------------------------------------- summary & settings

    public async Task<ExternalProgressSummary> GetSummaryAsync(
        string? providerId = null, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT COUNT(*) AS events, COALESCE(SUM(duration_minutes), 0) AS minutes,
                   MAX(activity_date_utc) AS last_at
            FROM external_learning_events WHERE ($p = '' OR provider_id = $p);
            """,
            ("$p", providerId ?? ""));
        var courses = await repository.QueryAsync(
            "SELECT COUNT(*) AS n FROM external_courses WHERE ($p = '' OR provider_id = $p) AND status = 'active';",
            ("$p", providerId ?? ""));
        var row = rows[0];
        return new ExternalProgressSummary(
            Convert.ToInt32(row.Number("events")),
            Convert.ToInt32(row.Number("minutes")),
            row.Text("last_at"),
            Convert.ToInt32(courses[0].Number("n")));
    }

    public async Task<string?> GetSettingAsync(string key, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            "SELECT value FROM integration_settings WHERE key = $k;", ("$k", key));
        return rows.Count > 0 ? rows[0].Text("value") : null;
    }

    public async Task SetSettingAsync(string key, string? value, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Ayar anahtarı boş olamaz.", nameof(key));
        await repository.ExecuteAsync(
            """
            INSERT INTO integration_settings (key, value, updated_at) VALUES ($k, $v, $n)
            ON CONFLICT(key) DO UPDATE SET value = excluded.value, updated_at = excluded.updated_at;
            """,
            ("$k", key), ("$v", value ?? ""), ("$n", UtcNow()));
    }

    /// <summary>
    /// Kullanıcı onaylı kurs↔konu eşleştirmelerini AI öğretmen ve planlama
    /// bağlamı için metne döker. Eşleştirme yoksa/hata olursa boş döner;
    /// yerel ustalık hesabını asla değiştirmez.
    /// </summary>
    public async Task<string> GetConfirmedMappingContextTextAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await repository.QueryAsync(
                """
                SELECT c.title AS course, m.internal_topic_key, m.mapping_type, t.title AS topic
                FROM external_course_mappings m
                JOIN external_courses c ON c.id = m.external_course_id
                LEFT JOIN content_topics t ON t.stable_key = m.internal_topic_key
                WHERE m.is_confirmed_by_user = 1
                ORDER BY m.id DESC LIMIT 10;
                """);
            if (rows.Count == 0) return string.Empty;
            var lines = rows.Select(row =>
            {
                var topic = row.Text("topic");
                var target = string.IsNullOrWhiteSpace(topic)
                    ? row.Text("internal_topic_key") ?? ""
                    : $"{topic} ({row.Text("internal_topic_key")})";
                return $"- {row.Text("course")} → {target} ({row.Text("mapping_type")})";
            });
            return "ONAYLI KURS↔KONU EŞLEŞTİRMELERİ (yalnızca referans; yerel ustalığı değiştirmez):\n" +
                   string.Join("\n", lines);
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>Study OS tarafındaki yerel çalışma süresi; harici süreden ayrı raporlanır (çift sayılmaz).</summary>
    public async Task<(int Minutes, int Sessions)> GetInternalStudyStatsAsync(CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            "SELECT COALESCE(SUM(duration_seconds), 0) AS secs, COUNT(*) AS n FROM study_sessions WHERE ended_at IS NOT NULL;");
        var row = rows[0];
        return (Convert.ToInt32(row.Number("secs") / 60.0), Convert.ToInt32(row.Number("n")));
    }

    // ------------------------------------------------------------- route modes (Phase 5)

    public const string StudyOSPrimary = "StudyOSPrimary";
    public const string SorbilPrimary = "SorbilPrimary";
    public const string Hybrid = "Hybrid";
    public const string Disabled = "Disabled";

    public static readonly IReadOnlyList<string> RouteModes = [StudyOSPrimary, SorbilPrimary, Hybrid, Disabled];

    /// <summary>
    /// Dört rota modunun anlamı (kullanıcı verileri her durumda korunur):
    /// - StudyOSPrimary: yerel ders sistemi etkin (varsayılan).
    /// - SorbilPrimary: Sorbil ana kaynak; guard'lı rotada yerel günlük ders pasif,
    ///   harici etkinlikler manuel izlenir.
    /// - Hybrid: yerel ders + Sorbil birlikte; yerel günlük ders üretimi durmaz.
    /// - Disabled: rota devre dışı/duraklatıldı; guard'lı rotada yerel günlük ders
    ///   üretimi durur, veriler korunur, İstediğiniz zaman yeniden etkinleştirilebilir.
    /// SorbilPrimary ile Disabled aynı davranış/messages değildir: ilki Sorbil'i
    /// ana kaynak seçer, ikincisi rotayı tamamen duraklatır.
    /// Diğer rotalar için bu yalnızca tercih kaydıdır (EnforcedRouteGuards'a bakın).
    /// </summary>
    public static bool SuppressesLocalDailyLesson(string mode) => mode is SorbilPrimary or Disabled;

    /// <summary>Rota tamamen duraklatılmış mı? (Disabled yalnız)</summary>
    public static bool IsRoutePaused(string mode) => mode == Disabled;

    /// <summary>Kullanıcıya gösterilecek mod davranışı açıklaması.</summary>
    public static string GetRouteModeBehaviorLabel(string mode) => mode switch
    {
        StudyOSPrimary => "Yerel ders sistemi etkin: yerel içerik üretimi birincil kaynaktır.",
        SorbilPrimary => "Sorbil ana kaynak: guard'lı rotada yerel günlük ders pasif; harici etkinlikler manuel izlenir, veriler korunur.",
        Hybrid => "Yerel ders + Sorbil birlikte: yerel günlük ders üretimi devam eder; harici etkinlikler manuel olarak birlikte izlenir.",
        Disabled => "Rota devre dışı (duraklatıldı): guard'lı rotada yerel günlük ders üretimi durur; tüm kullanıcı verileri korunur, istediğiniz zaman yeniden etkinleştirilebilir.",
        _ => mode
    };

    /// <summary>Rota bazlı kaynak modu; ayar yoksa varsayılan StudyOSPrimary (mevcut davranış değişmez).</summary>
    public async Task<string> GetRouteModeAsync(string trackKey, CancellationToken cancellationToken = default) =>
        await GetSettingAsync($"route-mode:{trackKey}", cancellationToken) ?? StudyOSPrimary;

    public Task SetRouteModeAsync(string trackKey, string mode, CancellationToken cancellationToken = default)
    {
        if (!RouteModes.Contains(mode, StringComparer.Ordinal))
        {
            throw new ArgumentException("Geçersiz rota modu: " + mode, nameof(mode));
        }
        return SetSettingAsync($"route-mode:{trackKey}", mode, cancellationToken);
    }

    /// <summary>
    /// Pasifleştirme guard'ı gerçekten kodda entegre olan rota anahtarları.
    /// Liste dışındaki rotalar için route-mode ayarı yalnızca tercih kaydıdır;
    /// yerel içerik üretimi üzerinde etkisi yoktur. Bu envanter, Sorbil Merkezi
    /// arayüzünün "çalışıyormuş gibi gösterme" kuralını destekler.
    /// </summary>
    public static readonly IReadOnlyDictionary<string, string> EnforcedRouteGuards =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["ingilizce-a1"] = "EnglishHubViewModel günlük ders üretimini pasifleştirir; kelime tekrarı/SRS ve beceri panosu etkilenmez."
        };

    /// <summary>Seçilen rota için pasifleştirme guard'ı gerçek kodda var mı?</summary>
    public static bool IsRouteGuardEnforced(string trackKey) =>
        !string.IsNullOrWhiteSpace(trackKey) && EnforcedRouteGuards.ContainsKey(trackKey);

    /// <summary>Guard'ın gerçek etkisi; entegre değilse null (kullanıcıya açıkça bildirilir).</summary>
    public static string? GetRouteGuardDescription(string trackKey) =>
        EnforcedRouteGuards.TryGetValue(trackKey, out var description) ? description : null;
}
