using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning;

/// <summary>Mastery durumları (Kısım 8). Yüzdeler değil, kanıta dayalı durumlar.</summary>
public enum MasteryState
{
    NotStarted,
    Attempted,
    Familiar,
    Developing,
    Proficient,
    Mastered,
    NeedsReview
}

public static class MasteryStateLabels
{
    public static string Label(MasteryState state) => state switch
    {
        MasteryState.NotStarted => "Başlanmadı",
        MasteryState.Attempted => "Denendi",
        MasteryState.Familiar => "Tanıdık",
        MasteryState.Developing => "Gelişiyor",
        MasteryState.Proficient => "Yetkin",
        MasteryState.Mastered => "Öğrenildi",
        MasteryState.NeedsReview => "Tekrar Gerekli",
        _ => "Bilinmiyor"
    };
}

/// <summary>Mastery değerlendirme sonucu: durum + gerekçesi (kullanıcıya gösterilir).</summary>
public sealed record MasteryResult(MasteryState State, string Reason);

/// <summary>Seviye doğrulama sonucu (Faz 5): kanıt kaydedildi mi + açık mesaj + güncel mastery.</summary>
public sealed record MasteryVerificationResult(bool Verified, string Message, MasteryResult Mastery);

/// <summary>
/// Ders oturumu + kanıt tabanlı mastery (Faz 1 + Faz 3 çekirdeği).
///
/// Mastery modeli (kural tabanlı, testlerle sabitlenmiştir; bilimsel iddia YOK):
///  - Doğru cevap kanıtı +1, yanlış -1, tekrar hatırlama +1 ağırlığında toplanır.
///  - 14 gün pencerisinde: ≤0 → Attempted; 1-2 → Familiar; 3-4 → Developing;
///    5-6 → Proficient; ≥7 → Mastered.
///  - Gerileme: son kanıt 21 günden eski ve durum Developing üstüyse NeedsReview
///    (mastery geri döndürülebilir — Kısım 8 kuralı).
///  - Kanıt hiç yoksa NotStarted. Zaman içinde yanlış baskınsa NeedsReview.
/// </summary>
public sealed class LessonSessionService(EntityRepository entities)
{
    public const int MasteredThreshold = 7;
    public const int ProficientThreshold = 5;
    public const int DevelopingThreshold = 3;
    public const int FamiliarThreshold = 1;
    public const int RegressionDays = 21;

    // --- Ders oturumu ---

    public async Task<long> StartSessionAsync(string topicKey, string style = "standard",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(topicKey))
            throw new InvalidOperationException("Konu anahtarı boş olamaz.");
        var normalizedStyle = style switch
        {
            "quick" or "standard" or "deep" => style,
            _ => "standard"
        };

        // Aynı konuda açık oturum varsa yenisi açılmaz; açık oturum devam eder.
        var open = await GetActiveSessionAsync(topicKey);
        if (open is not null) return open.Value;

        var sessionId = await entities.InsertAsync("learning_sessions", new Dictionary<string, object?>
        {
            ["topic_key"] = topicKey,
            ["style"] = normalizedStyle,
            ["current_step"] = 0,
            ["status"] = "active",
            ["started_at"] = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            ["completed_at"] = DBNull.Value
        });

        // Faz 2: ders başlangıcı birleşik etkinlik akışına yazılır.
        await new LearningActivityService(entities).RecordAsync(new LearningActivityRecord(
            $"lesson-start:{sessionId}", "content", "lesson_started", topicKey,
            Detail: normalizedStyle));

        return sessionId;
    }

    public async Task<long?> GetActiveSessionAsync(string topicKey)
    {
        var rows = await entities.QueryAsync(
            "SELECT id FROM learning_sessions WHERE topic_key = $topic AND status = 'active' ORDER BY id DESC LIMIT 1;",
            ("$topic", topicKey));
        return rows.Count > 0 ? rows[0].Id : null;
    }

    public async Task AdvanceSessionAsync(long sessionId, int step)
    {
        await entities.ExecuteAsync(
            "UPDATE learning_sessions SET current_step = MAX(current_step, $step) WHERE id = $id AND status = 'active';",
            ("$step", step), ("$id", sessionId));
    }

    public async Task CompleteSessionAsync(long sessionId)
    {
        var affected = await entities.ExecuteAsync(
            "UPDATE learning_sessions SET status = 'completed', completed_at = $now WHERE id = $id AND status = 'active';",
            ("$now", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
            ("$id", sessionId));

        if (affected > 0)
        {
            var topicRows = await entities.QueryAsync(
                "SELECT topic_key FROM learning_sessions WHERE id = $id;", ("$id", sessionId));
            var topicKey = topicRows.Count > 0 ? topicRows[0].Text("topic_key") : null;
            await new LearningActivityService(entities).RecordAsync(new LearningActivityRecord(
                $"lesson-complete:{sessionId}", "content", "lesson_completed", topicKey));
        }
    }

    public async Task AbandonSessionAsync(long sessionId)
    {
        // Ders yarıda bırakıldıysa suçluluk yok (kural 3.5); sadece 'abandoned' işaretlenir.
        await entities.ExecuteAsync(
            "UPDATE learning_sessions SET status = 'abandoned', completed_at = $now WHERE id = $id AND status = 'active';",
            ("$now", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)),
            ("$id", sessionId));
    }

    // --- Kanıt ---

    /// <summary>Öğrenme kanıtı kaydeder. weight pozitif olmalı (yanlış cevap da weight 1 ile 'wrong' olarak kaydedilir).</summary>
    public async Task AddEvidenceAsync(string topicKey, string eventType, string source,
        long? sessionId = null, double weight = 1.0, CancellationToken cancellationToken = default)
    {
        if (eventType is not ("correct" or "wrong" or "recall" or "regression" or "verify"))
            throw new ArgumentOutOfRangeException(nameof(eventType), "Geçersiz kanıt tipi.");
        if (source is not ("exercise" or "quiz" or "review" or "mission" or "verification"))
            throw new ArgumentOutOfRangeException(nameof(source), "Geçersiz kanıt kaynağı.");
        if (weight <= 0)
            throw new ArgumentOutOfRangeException(nameof(weight), "Kanıt ağırlığı pozitif olmalıdır.");

        await entities.InsertAsync("mastery_evidence", new Dictionary<string, object?>
        {
            ["topic_key"] = topicKey,
            ["event_type"] = eventType,
            ["weight"] = weight,
            ["source"] = source,
            ["session_id"] = sessionId ?? (object)DBNull.Value,
            ["recorded_at"] = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
        });

        // Faz 2: kanıt olayı birleşik etkinlik akışına da yazılır. Kanıt satırı
        // her zaman yeni olduğu için anahtar zaman damgasıyla benzersizleştirilir.
        var activitySource = source == "review" ? "review" : "content";
        await new LearningActivityService(entities).RecordAsync(new LearningActivityRecord(
            $"evidence:{topicKey}:{DateTime.UtcNow.Ticks}",
            activitySource,
            "evidence_" + eventType,
            topicKey,
            IsCorrect: eventType is "correct" or "recall" or "verify" ? true
                : eventType == "wrong" ? false : null,
            Detail: source));
    }

    // --- Mastery ---

    /// <summary>14 günlük pencerede kanıt puanı: correct/recall +weight, wrong −weight.</summary>
    public async Task<MasteryResult> ComputeMasteryAsync(string topicKey, DateTime? nowUtc = null)
    {
        var now = nowUtc ?? DateTime.UtcNow;
        var windowStart = now.AddDays(-14).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
        var rows = await entities.QueryAsync(
            """
            SELECT event_type, weight, recorded_at FROM mastery_evidence
            WHERE topic_key = $topic AND recorded_at >= $window
            ORDER BY recorded_at DESC;
            """,
            ("$topic", topicKey), ("$window", windowStart));

        var anyEvidence = (await entities.QueryAsync(
            "SELECT COUNT(*) AS n FROM mastery_evidence WHERE topic_key = $topic;",
            ("$topic", topicKey)));
        var totalEvidence = Convert.ToInt32(anyEvidence[0].Number("n"));
        if (totalEvidence == 0)
        {
            return new MasteryResult(MasteryState.NotStarted,
                "Bu konuda henüz öğrenme kanıtı yok.");
        }

        var score = 0.0;
        var lifetimeScore = 0.0;
        string? lastEvidenceAt = null;
        foreach (var row in rows)
        {
            var weight = row.Number("weight");
            var type = row.Text("event_type");
            score += type is "correct" or "recall" or "verify" ? weight : -weight;
            lastEvidenceAt ??= row.Text("recorded_at");
        }

        // Gerileme kararı tüm zamanların puanıyla verilir: bayat kanıt 14 günlük
        // pencerenin dışında kaldığı için pencere skoruyla karar verilemez.
        foreach (var row in await entities.QueryAsync(
            "SELECT event_type, weight FROM mastery_evidence WHERE topic_key = $topic;",
            ("$topic", topicKey)))
        {
            var weight = row.Number("weight");
            lifetimeScore += row.Text("event_type") is "correct" or "recall" or "verify" ? weight : -weight;
        }

        // Son kanıt zamanı: tüm kanıtların en yenisi (pencere dışı da sayılır).
        var latestRows = await entities.QueryAsync(
            "SELECT recorded_at FROM mastery_evidence WHERE topic_key = $topic ORDER BY recorded_at DESC LIMIT 1;",
            ("$topic", topicKey));
        var latest = latestRows.Count > 0 ? latestRows[0].Text("recorded_at") : null;

        if (score < 0)
        {
            return new MasteryResult(MasteryState.NeedsReview,
                "Son 14 gündeki yanıtların çoğu yanlış; konuya geri dönülmeli.");
        }

        // Gerileme: son kanıt 21 günden eski ve en az Developing seviyesindeydi.
        if (latest is not null && DateTimeOffset.TryParseExact(
                latest, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal, out var latestUtc))
        {
            var daysSince = (now - latestUtc.UtcDateTime).TotalDays;
            if (daysSince > RegressionDays && lifetimeScore >= DevelopingThreshold)
            {
                return new MasteryResult(MasteryState.NeedsReview,
                    $"{daysSince:0} gündür bu konuda kanıt yok; bilgi zayıflamış olabilir.");
            }
        }

        var state = score switch
        {
            >= MasteredThreshold => MasteryState.Mastered,
            >= ProficientThreshold => MasteryState.Proficient,
            >= DevelopingThreshold => MasteryState.Developing,
            >= FamiliarThreshold => MasteryState.Familiar,
            _ => MasteryState.Attempted
        };

        var reason = $"Son 14 günde {score:0} puan kanıt ({rows.Count} olay).";
        return new MasteryResult(state, reason);
    }

    /// <summary>
    /// Seviye doğrulama (Faz 5): "Tamamlamak öğrenmek değildir" kuralı.
    /// Yetkin/Öğrenildi seviyesindeki konu için ayrı bir 'verify' kanıtı kaydeder;
    /// konu ilerlemesini kanıta dayalı 'learned' durumuna taşır. Yetkin altındaki
    /// konu doğrulanamaz; eksik gerekçe kullanıcıya açıkça söylenir.
    /// </summary>
    public async Task<MasteryVerificationResult> VerifyMasteryAsync(string topicKey)
    {
        if (string.IsNullOrWhiteSpace(topicKey))
            throw new InvalidOperationException("Konu anahtarı boş olamaz.");

        var mastery = await ComputeMasteryAsync(topicKey);
        if (mastery.State is not (MasteryState.Proficient or MasteryState.Mastered))
        {
            return new MasteryVerificationResult(false,
                $"Doğrulama için en az Yetkin seviyesi gerekli; şu an {MasteryStateLabels.Label(mastery.State)}. {mastery.Reason}",
                mastery);
        }

        // Çözülmemiş yanlış varsa doğrulama kabul edilmez (SetTopicStatusAsync kuralıyla aynı).
        var openWrongBook = await entities.QueryAsync(
            """
            SELECT COUNT(DISTINCT e.id) AS n
            FROM question_errors e
            WHERE COALESCE(e.is_mastered, 0) = 0
              AND (
                EXISTS (
                    SELECT 1 FROM question_error_review_links l
                    JOIN lesson_quiz_map m ON m.question_id = l.question_id
                    WHERE l.question_error_id = e.id AND m.topic_key = $key
                )
                OR EXISTS (
                    SELECT 1 FROM question_error_review_links l
                    JOIN learning_review_items i ON i.item_key = l.review_item_key
                    WHERE l.question_error_id = e.id AND i.topic_key = $key
                )
              );
            """,
            ("$key", topicKey));
        if (openWrongBook.Count > 0 && Convert.ToInt32(openWrongBook[0].Number("n")) > 0)
        {
            return new MasteryVerificationResult(false,
                "Bu konuda çözülmemiş yanlışlar var. Önce tekrar listesindeki soruları doğru çözün; sonra doğrulamayı tekrar deneyin.",
                mastery);
        }

        await AddEvidenceAsync(topicKey, "verify", "verification");
        var updated = await ComputeMasteryAsync(topicKey);

        await entities.ExecuteAsync(
            """
            UPDATE topic_progress SET status = 'learned',
                learned_at = COALESCE(learned_at, CURRENT_TIMESTAMP),
                updated_at = CURRENT_TIMESTAMP
            WHERE topic_key = $key AND status IN ('not_started','in_progress');
            """,
            ("$key", topicKey));

        var topicExists = await entities.QueryAsync(
            "SELECT 1 FROM content_topics WHERE stable_key = $key;", ("$key", topicKey));
        if (topicExists.Count > 0)
        {
            await entities.InsertAsync("review_history", new Dictionary<string, object?>
            {
                ["topic_key"] = topicKey,
                ["action"] = "verified",
                ["note"] = $"Mastery doğrulaması geçti: {MasteryStateLabels.Label(updated.State)}"
            });
        }

        return new MasteryVerificationResult(true,
            $"Doğrulama kanıtı kaydedildi. Güncel durum: {MasteryStateLabels.Label(updated.State)}. {updated.Reason}",
            updated);
    }
}
