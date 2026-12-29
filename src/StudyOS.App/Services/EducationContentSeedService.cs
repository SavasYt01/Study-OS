using System.Security.Cryptography;
using System.Text;
using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Özgün içerik ve kaynak kataloğunu idempotent olarak yükler. Katalog transaction
/// öncesinde doğrulanır; tüm yazımlar tek transaction içinde yapılır ve hata
/// durumunda geri alınır. Mevcut içerik stable_key üzerinden güncellenir;
/// kullanıcı notları, favorileri ve ilerlemesi hiçbir zaman silinmez.
/// Alıştırmalar kalıcı exercise_key / (topic_key, prompt) ikilisiyle, quiz soruları
/// (topic_key, prompt) eşleşmesiyle güncellenir; kimlik ve kullanıcı geçmişi korunur.
/// </summary>
public sealed class EducationContentSeedService(EntityRepository repository)
{
    /// <summary>Katalog dışında kalan bağlantılar kullanıcı eklemiş olabileceği için silinmez; raporlanır.</summary>
    public List<string> Warnings { get; } = [];

    /// <summary>Yalnızca yeni eklenen kayıt sayısıdır; güncellemeler sayılmaz.</summary>
    public async Task<int> SeedAsync(CancellationToken cancellationToken = default)
    {
        ValidateCatalog();

        var inserted = 0;
        await repository.ExecuteInTransactionAsync(async scoped =>
        {
            foreach (var track in EducationContentCatalog.Tracks)
            {
                inserted += await UpsertAsync(scoped, "content_tracks", track.Key, new Dictionary<string, object?>
                {
                    ["stable_key"] = track.Key,
                    ["title"] = track.Title,
                    ["description"] = track.Description,
                    ["exam_type"] = track.ExamType,
                    ["language"] = track.Language,
                    ["cefr_level"] = track.CefrLevel,
                    ["sort_order"] = track.SortOrder
                });
            }

            foreach (var resource in EducationContentCatalog.Resources)
            {
                inserted += await UpsertAsync(scoped, "resource_catalog", resource.Key, new Dictionary<string, object?>
                {
                    ["stable_key"] = resource.Key,
                    ["title"] = resource.Title,
                    ["description"] = resource.Description,
                    ["provider"] = resource.Provider,
                    ["url"] = resource.Url,
                    ["subject"] = resource.Subject,
                    ["topic"] = resource.Topic,
                    ["exam_type"] = resource.ExamType,
                    ["language"] = resource.Language,
                    ["cefr_level"] = resource.CefrLevel,
                    ["resource_type"] = resource.ResourceType,
                    ["access_type"] = resource.AccessType,
                    ["requires_login"] = resource.RequiresLogin ? 1 : 0,
                    ["license_type"] = SourceLicensePolicy.NormalizeLicenseType(resource.LicenseType),
                    ["attribution"] = resource.Attribution,
                    ["content_mode"] = resource.ContentMode,
                    ["is_official"] = resource.IsOfficial ? 1 : 0,
                    ["last_verified_at"] = string.IsNullOrEmpty(resource.LastVerifiedAt) ? null : resource.LastVerifiedAt,
                    ["verification_status"] = resource.VerificationStatus,
                    ["notes"] = resource.Notes,
                    ["sort_order"] = resource.SortOrder,
                    ["license_url"] = string.Empty,
                    ["content_hash"] = string.Empty,
                    ["storage_allowed"] = 0,
                    ["redistribution_allowed"] = 0,
                    ["provider_id"] = resource.Provider,
                    ["capabilities"] = CapabilitiesFor(resource.ContentMode).ToString(),
                    ["license_confirmed_at"] = null
                }, preserveOnUpdate: [
                    "license_url", "content_hash", "storage_allowed", "redistribution_allowed",
                    "provider_id", "capabilities", "license_confirmed_at"
                ]);
            }

            foreach (var topic in EducationContentCatalog.Topics)
            {
                inserted += await UpsertAsync(scoped, "content_topics", topic.Key, new Dictionary<string, object?>
                {
                    ["stable_key"] = topic.Key,
                    ["track_key"] = topic.TrackKey,
                    ["title"] = topic.Title,
                    ["summary"] = topic.Summary,
                    ["objectives"] = topic.Objectives,
                    ["prerequisites"] = topic.Prerequisites,
                    ["explanation"] = topic.Explanation,
                    ["examples"] = topic.Examples,
                    ["rules"] = topic.Rules,
                    ["common_mistakes"] = topic.CommonMistakes,
                    ["exercise"] = topic.Exercise,
                    ["content_status"] = topic.ContentStatus,
                    ["sort_order"] = topic.SortOrder,
                    ["estimated_minutes"] = topic.EstimatedMinutes
                });

                inserted += await SyncResourceLinksAsync(scoped, topic.Key, topic.ResourceKeys, Warnings);
                inserted += await UpsertExercisesAsync(scoped, topic.Key, topic.Exercises);
                inserted += await UpsertQuestionsAsync(scoped, topic.Key, topic.Questions);
            }

            inserted += await SeedQuestionDetailsAsync(scoped);

            foreach (var step in EducationStepContentCatalog.StepContents)
            {
                inserted += await InsertStepContentIfMissingAsync(scoped, step);
            }

            await BackfillExerciseKeysAsync(scoped);
            await BackfillLegacyProgressOnceAsync(scoped);
        }, cancellationToken);

        return inserted;
    }

    /// <summary>
    /// Katalog konularına eksik kaynak bağlantılarını ekler. Katalog dışında kalan
    /// bağlantılar kullanıcı tarafından eklenmiş olabilir; otomatik silinmez,
    /// yalnızca uyarı olarak raporlanır. Kullanıcı konularının bağlantıları, notlar,
    /// favoriler ve izleme kayıtları dokunulmaz.
    /// </summary>
    private static async Task<int> SyncResourceLinksAsync(
        EntityRepository repository, string topicKey, IReadOnlyList<string> resourceKeys, List<string> warnings)
    {
        var inserted = 0;
        var expectedIds = new HashSet<long>();
        var resourceOrder = 0;
        foreach (var resourceKey in resourceKeys)
        {
            var resourceRows = await repository.QueryAsync(
                "SELECT id FROM resource_catalog WHERE stable_key = $key;", ("$key", resourceKey));
            if (resourceRows.Count == 0)
            {
                throw new InvalidOperationException(
                    $"'{topicKey}' konusunun beklediği '{resourceKey}' kaynağı katalogda yok.");
            }

            var resourceId = resourceRows[0].Id;
            expectedIds.Add(resourceId);
            var link = await repository.QueryAsync(
                "SELECT sort_order FROM resource_topic_links WHERE topic_key = $key AND resource_id = $id;",
                ("$key", topicKey), ("$id", resourceId));
            if (link.Count == 0)
            {
                await repository.InsertAsync("resource_topic_links", new Dictionary<string, object?>
                {
                    ["topic_key"] = topicKey,
                    ["resource_id"] = resourceId,
                    ["sort_order"] = resourceOrder
                });
                inserted++;
            }
            else
            {
                var currentOrder = link[0].Values.TryGetValue("sort_order", out var value)
                    ? Convert.ToInt32(value)
                    : -1;
                if (currentOrder != resourceOrder)
                {
                    await repository.ExecuteAsync(
                        """
                        UPDATE resource_topic_links SET sort_order = $order
                        WHERE topic_key = $key AND resource_id = $id;
                        """,
                        ("$order", resourceOrder), ("$key", topicKey), ("$id", resourceId));
                }
            }

            resourceOrder++;
        }

        var existing = await repository.QueryAsync(
            "SELECT resource_id FROM resource_topic_links WHERE topic_key = $key;", ("$key", topicKey));
        var unexpectedResourceIds = new List<long>();
        foreach (var row in existing)
        {
            var resourceId = Convert.ToInt64(row.Values["resource_id"]);
            if (expectedIds.Contains(resourceId))
            {
                continue;
            }

            unexpectedResourceIds.Add(resourceId);
        }

        if (unexpectedResourceIds.Count > 0)
        {
            warnings.Add($"'{topicKey}' konusunda katalog dışında {unexpectedResourceIds.Count} kaynak bağlantısı var " +
                         $"(resource_id: {string.Join(", ", unexpectedResourceIds)}). " +
                         "Kullanıcı verisi olabileceği için silinmedi; elle inceleyin.");
        }

        return inserted;
    }

    /// <summary>
    /// Alıştırmaları stabil kimlikle günceller. Önce (topic_key, prompt) tam
    /// eşleşmesi aranır; bulunamazsa yalnızca tek ve daha önce kullanılmamış bir
    /// sıra adayı kimliği devralır. Birden fazla aday varsa birleştirme yapılmaz,
    /// yeni alıştırma eklenir. exercise_key hiçbir zaman yeniden üretilmez;
    /// lesson_exercise_progress aynı kimliğe bağlı kalır.
    /// </summary>
    private static async Task<int> UpsertExercisesAsync(
        EntityRepository repository, string topicKey, IReadOnlyList<ExerciseSeed> exercises)
    {
        var inserted = 0;
        var rows = await repository.QueryAsync(
            """
            SELECT e.id, e.prompt, e.sort_order AS exercise_sort,
                   k.exercise_key, k.sort_order AS key_sort
            FROM lesson_exercises e
            LEFT JOIN lesson_exercise_keys k ON k.exercise_id = e.id
            WHERE e.topic_key = $topic;
            """, ("$topic", topicKey));

        var matched = new Dictionary<int, EntityRow>();
        var used = new HashSet<long>();

        for (var index = 0; index < exercises.Count; index++)
        {
            var prompt = exercises[index].Prompt;
            var exact = rows.FirstOrDefault(row =>
                !used.Contains(row.Id) &&
                string.Equals(row.Text("prompt"), prompt, StringComparison.Ordinal));
            if (exact is not null)
            {
                matched[index] = exact;
                used.Add(exact.Id);
            }
        }

        for (var index = 0; index < exercises.Count; index++)
        {
            if (matched.ContainsKey(index))
            {
                continue;
            }

            var candidates = rows
                .Where(row => !used.Contains(row.Id) && ExerciseSlot(row) == index)
                .ToList();
            if (candidates.Count == 1)
            {
                matched[index] = candidates[0];
                used.Add(candidates[0].Id);
            }
        }

        foreach (var index in matched.Keys.OrderBy(key => key))
        {
            var row = matched[index];
            var exercise = exercises[index];
            await repository.UpdateAsync("lesson_exercises", row.Id, new Dictionary<string, object?>
            {
                ["prompt"] = exercise.Prompt,
                ["hint"] = exercise.Hint,
                ["answer"] = exercise.Answer,
                ["solution"] = exercise.Solution,
                ["sort_order"] = index
            });

            var key = row.Text("exercise_key");
            if (string.IsNullOrEmpty(key))
            {
                await EnsureExerciseKeyAsync(repository, topicKey, row.Id, exercise.Prompt, index);
            }
            else
            {
                await repository.ExecuteAsync(
                    """
                    UPDATE lesson_exercise_keys SET prompt = $prompt, sort_order = $order
                    WHERE exercise_key = $key;
                    """,
                    ("$prompt", exercise.Prompt), ("$order", index), ("$key", key));
            }
        }

        for (var index = 0; index < exercises.Count; index++)
        {
            if (matched.ContainsKey(index))
            {
                continue;
            }

            var exercise = exercises[index];
            var exerciseId = await repository.InsertAsync("lesson_exercises", new Dictionary<string, object?>
            {
                ["topic_key"] = topicKey,
                ["prompt"] = exercise.Prompt,
                ["hint"] = exercise.Hint,
                ["answer"] = exercise.Answer,
                ["solution"] = exercise.Solution,
                ["sort_order"] = index
            });
            await EnsureExerciseKeyAsync(repository, topicKey, exerciseId, exercise.Prompt, index);
            inserted++;
        }

        return inserted;
    }

    private static int ExerciseSlot(EntityRow row) =>
        row.Values.TryGetValue("key_sort", out var value) && value is not null
            ? Convert.ToInt32(value)
            : Convert.ToInt32(row.Number("exercise_sort"));

    /// <summary>
    /// Quiz sorularını (topic_key, prompt) eşleşmesinden bulur; aynı sorunun id'sini
    /// ve lesson_quiz_map kaydını koruyup sort_order'ı katalog sırasına çeker.
    /// Denemeler, wrongbook ve SRS kayıtları question_id'ye bağlı olduğu için
    /// dokunulmaz. Birden fazla eşleşme varsa otomatik birleştirme yapılmaz.
    /// </summary>
    private static async Task<int> UpsertQuestionsAsync(
        EntityRepository repository, string topicKey, IReadOnlyList<QuizSeed> questions)
    {
        var inserted = 0;
        var maps = await repository.QueryAsync(
            """
            SELECT q.id, q.prompt, m.sort_order
            FROM lesson_quiz_map m
            JOIN questions q ON q.id = m.question_id
            WHERE m.topic_key = $topic;
            """, ("$topic", topicKey));

        var used = new HashSet<long>();
        for (var index = 0; index < questions.Count; index++)
        {
            var question = questions[index];
            var candidates = maps.Where(row =>
                !used.Contains(row.Id) &&
                string.Equals(row.Text("prompt"), question.Prompt, StringComparison.Ordinal)).ToList();
            if (candidates.Count == 1)
            {
                var row = candidates[0];
                used.Add(row.Id);
                await repository.ExecuteAsync(
                    """
                    UPDATE lesson_quiz_map SET sort_order = $order
                    WHERE topic_key = $topic AND question_id = $id;
                    """,
                    ("$order", index), ("$topic", topicKey), ("$id", row.Id));
                await repository.UpdateAsync("questions", row.Id, new Dictionary<string, object?>
                {
                    ["option_a"] = question.OptionA,
                    ["option_b"] = question.OptionB,
                    ["option_c"] = question.OptionC,
                    ["option_d"] = question.OptionD,
                    ["correct_option"] = question.CorrectOption,
                    ["explanation"] = question.Explanation
                });
                continue;
            }

            var questionId = await repository.InsertAsync("questions", new Dictionary<string, object?>
            {
                ["subject_id"] = null,
                ["topic_id"] = null,
                ["prompt"] = question.Prompt,
                ["option_a"] = question.OptionA,
                ["option_b"] = question.OptionB,
                ["option_c"] = question.OptionC,
                ["option_d"] = question.OptionD,
                ["correct_option"] = question.CorrectOption,
                ["explanation"] = question.Explanation
            });
            await repository.InsertAsync("lesson_quiz_map", new Dictionary<string, object?>
            {
                ["question_id"] = questionId,
                ["topic_key"] = topicKey,
                ["sort_order"] = index
            });
            inserted++;
        }

        return inserted;
    }

    /// <summary>
    /// Alıştırmaya prompt'tan türetilen kalıcı kimlik verilir. Yeni prompt için
    /// üretilen anahtar başka bir alıştırmada kullanılmışsa ayırıcı eklenir.
    /// Mevcut kimlik korunur; prompt değişse de kullanıcı işareti kaybolmaz.
    /// </summary>
    private static string BuildExerciseKey(string topicKey, string prompt)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(prompt));
        return $"ex:{topicKey}:{Convert.ToHexString(hash.AsSpan(0, 8)).ToLowerInvariant()}";
    }

    private static async Task EnsureExerciseKeyAsync(
        EntityRepository repository, string topicKey, long exerciseId, string prompt, int sortOrder)
    {
        var baseKey = BuildExerciseKey(topicKey, prompt);
        var key = baseKey;
        var suffix = 0;
        while (true)
        {
            var owner = await repository.QueryAsync(
                "SELECT exercise_id FROM lesson_exercise_keys WHERE exercise_key = $key;", ("$key", key));
            if (owner.Count == 0 || Convert.ToInt64(owner[0].Values["exercise_id"]) == exerciseId)
            {
                break;
            }

            suffix++;
            key = $"{baseKey}:{suffix}";
        }

        await repository.ExecuteAsync(
            """
            INSERT INTO lesson_exercise_keys
                (exercise_key, topic_key, exercise_id, prompt, sort_order)
            VALUES ($key, $topic, $id, $prompt, $order)
            ON CONFLICT(exercise_id) DO UPDATE SET
                topic_key = excluded.topic_key,
                prompt = excluded.prompt,
                sort_order = excluded.sort_order;
            """,
            ("$key", key),
            ("$topic", topicKey),
            ("$id", exerciseId),
            ("$prompt", prompt),
            ("$order", sortOrder));
    }

    /// <summary>v7 öncesinden kalan alıştırmaları da kalıcı kimliğe kavuşturur.</summary>
    private static async Task BackfillExerciseKeysAsync(EntityRepository repository)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT e.id, e.topic_key, e.prompt, e.sort_order
            FROM lesson_exercises e
            LEFT JOIN lesson_exercise_keys k ON k.exercise_id = e.id
            WHERE k.exercise_key IS NULL;
            """);
        foreach (var row in rows)
        {
            await EnsureExerciseKeyAsync(
                repository,
                row.Text("topic_key") ?? "",
                row.Id,
                row.Text("prompt") ?? "",
                Convert.ToInt32(row.Number("sort_order")));
        }
    }

    /// <summary>
    /// Eski konu bazlı bayraklar tek seferlik olarak yeni kayıtlara taşınır.
    /// topic_progress hiçbir zaman değiştirilmez/ silinmez; eşleşme yoksa veri
    /// olduğu gibi kalır. İşaret kaldırıldıktan sonra yeniden taşıma yapılmaz,
    /// böylece kullanıcının sonradan verdiği kararlar geri gelmez.
    /// </summary>
    private static async Task BackfillLegacyProgressOnceAsync(EntityRepository repository)
    {
        // Taşınacak eski bayrak yoksa işaret bırakılmaz; daha sonradan geri
        // yüklenen bir v6 veritabanındaki bayraklar ilk açılışta taşınabilir.
        var candidates = await repository.QueryAsync(
            "SELECT 1 FROM topic_progress WHERE exercise_solved = 1 OR video_watched = 1 LIMIT 1;");
        if (candidates.Count == 0)
        {
            return;
        }

        const string marker = "v7_legacy_progress_backfill";
        var done = await repository.QueryAsync(
            "SELECT key FROM app_settings WHERE key = $key;", ("$key", marker));
        if (done.Count > 0)
        {
            return;
        }

        await repository.ExecuteAsync(
            """
            INSERT OR IGNORE INTO lesson_exercise_progress (exercise_key, is_solved)
            SELECT k.exercise_key, 1
            FROM topic_progress p
            JOIN lesson_exercise_keys k ON k.topic_key = p.topic_key
            WHERE p.exercise_solved = 1;
            """);

        await repository.ExecuteAsync(
            """
            INSERT OR IGNORE INTO resource_watch_progress (resource_id, is_watched, topic_key)
            SELECT r.id, 1, p.topic_key
            FROM topic_progress p
            JOIN resource_topic_links l ON l.topic_key = p.topic_key
            JOIN resource_catalog r ON r.id = l.resource_id
            WHERE p.video_watched = 1 AND r.resource_type = 'Video';
            """);

        await repository.InsertAsync("app_settings", new Dictionary<string, object?>
        {
            ["key"] = marker,
            ["value"] = "1"
        });
    }

    /// <summary>Katalogun kendi iç tutarlılığını yazmaya başlamadan doğrular.</summary>
    public static void ValidateCatalog()
    {
        var trackKeys = EducationContentCatalog.Tracks.Select(t => t.Key).ToList();
        EnsureUnique(trackKeys, "track");

        var resourceKeys = EducationContentCatalog.Resources.Select(r => r.Key).ToList();
        EnsureUnique(resourceKeys, "kaynak");
        foreach (var resource in EducationContentCatalog.Resources)
        {
            if (!EducationLinkOpener.IsAllowedUrl(resource.Url))
            {
                throw new InvalidOperationException(
                    $"'{resource.Key}' kaynağının URL'si yalnızca http/https olmalıdır: {resource.Url}");
            }
        }

        var topicKeys = EducationContentCatalog.Topics.Select(t => t.Key).ToList();
        EnsureUnique(topicKeys, "konu");
        var trackSet = new HashSet<string>(trackKeys, StringComparer.Ordinal);
        var resourceSet = new HashSet<string>(resourceKeys, StringComparer.Ordinal);
        foreach (var topic in EducationContentCatalog.Topics)
        {
            if (!trackSet.Contains(topic.TrackKey))
            {
                throw new InvalidOperationException($"'{topic.Key}' konusu bilinmeyen '{topic.TrackKey}' rotasına bağlı.");
            }
            if (string.IsNullOrWhiteSpace(topic.Title) || string.IsNullOrWhiteSpace(topic.Summary) ||
                string.IsNullOrWhiteSpace(topic.Objectives) || string.IsNullOrWhiteSpace(topic.Prerequisites))
            {
                throw new InvalidOperationException(
                    $"'{topic.Key}' konusunun başlık, özet, hedef veya ön koşul alanı boş; İçerik Merkezi boş kart gösterir.");
            }
            EnsureUnique(topic.ResourceKeys, $"{topic.Key} kaynak bağlantısı");
            foreach (var resourceKey in topic.ResourceKeys)
            {
                if (!resourceSet.Contains(resourceKey))
                {
                    throw new InvalidOperationException(
                        $"'{topic.Key}' konusu bilinmeyen '{resourceKey}' kaynağına bağlı.");
                }
            }
            EnsureUnique(topic.Exercises.Select(e => e.Prompt), $"{topic.Key} alıştırma");
            EnsureUnique(topic.Questions.Select(q => q.Prompt), $"{topic.Key} soru");
            foreach (var question in topic.Questions)
            {
                if (!"ABCD".Contains(question.CorrectOption, StringComparison.Ordinal))
                {
                    throw new InvalidOperationException($"'{topic.Key}' konusunda geçersiz doğru seçenek.");
                }
            }
        }

        ValidateStepContentCatalog(topicKeys);
        ValidateQuestionDetailCatalog();
    }

    private static void ValidateQuestionDetailCatalog()
    {
        var topics = EducationContentCatalog.Topics.ToDictionary(topic => topic.Key, StringComparer.Ordinal);
        EnsureUnique(
            EducationQuestionFeedbackCatalog.Details.Select(detail => $"{detail.TopicKey}|{detail.Prompt}"),
            "soru metadata'sı");

        foreach (var detail in EducationQuestionFeedbackCatalog.Details)
        {
            if (!topics.TryGetValue(detail.TopicKey, out var topic))
            {
                throw new InvalidOperationException($"'{detail.TopicKey}' metadata'sı bilinmeyen konuya bağlı.");
            }
            if (topic.Questions.Count(question => string.Equals(question.Prompt, detail.Prompt, StringComparison.Ordinal)) != 1)
            {
                throw new InvalidOperationException($"'{detail.TopicKey}' metadata'sı eşleşen tek soru bulamadı: {detail.Prompt}");
            }
            if (detail.Difficulty is not (null or "easy" or "normal" or "hard"))
            {
                throw new InvalidOperationException($"'{detail.TopicKey}' sorusunda geçersiz zorluk: {detail.Difficulty}");
            }
            if (string.IsNullOrWhiteSpace(detail.OptionAExplanation) ||
                string.IsNullOrWhiteSpace(detail.OptionBExplanation) ||
                string.IsNullOrWhiteSpace(detail.OptionCExplanation) ||
                string.IsNullOrWhiteSpace(detail.OptionDExplanation))
            {
                throw new InvalidOperationException($"'{detail.TopicKey}' sorusunun dört şık açıklaması da dolu olmalı.");
            }
        }
    }

    private static void ValidateStepContentCatalog(IReadOnlyCollection<string> topicKeys)
    {
        var topicSet = new HashSet<string>(topicKeys, StringComparer.Ordinal);
        var stepSet = new HashSet<string>(EducationStepContentCatalog.StepKeys, StringComparer.Ordinal);
        EnsureUnique(
            EducationStepContentCatalog.StepContents.Select(step => $"{step.TopicKey}|{step.StepKey}"),
            "ders adımı");
        EnsureUnique(
            EducationStepContentCatalog.StepContents.Select(step => $"{step.TopicKey}|{step.SortOrder}"),
            "ders adımı sırası");

        foreach (var step in EducationStepContentCatalog.StepContents)
        {
            if (!topicSet.Contains(step.TopicKey))
            {
                throw new InvalidOperationException($"'{step.TopicKey}' adım metni bilinmeyen konuya bağlı.");
            }
            if (!stepSet.Contains(step.StepKey))
            {
                throw new InvalidOperationException($"'{step.TopicKey}' için bilinmeyen adım anahtarı: {step.StepKey}");
            }
            if (string.IsNullOrWhiteSpace(step.Title) || string.IsNullOrWhiteSpace(step.Content))
            {
                throw new InvalidOperationException($"'{step.TopicKey}/{step.StepKey}' adım metni boş olamaz.");
            }
        }
    }

    /// <summary>
    /// Onaylanan metadata'yı yalnızca tek eşleşen mevcut soruya ekler.
    /// Mevcut detay satırı veya kullanıcı tarafından değiştirilmiş metadata ezilmez.
    /// </summary>
    private static async Task<int> SeedQuestionDetailsAsync(EntityRepository repository)
    {
        var inserted = 0;
        foreach (var detail in EducationQuestionFeedbackCatalog.Details)
        {
            var matches = await repository.QueryAsync(
                """
                SELECT q.id
                FROM lesson_quiz_map m
                JOIN questions q ON q.id = m.question_id
                WHERE m.topic_key = $topic AND q.prompt = $prompt;
                """,
                ("$topic", detail.TopicKey), ("$prompt", detail.Prompt));
            if (matches.Count != 1) continue;

            inserted += await repository.ExecuteAsync(
                """
                INSERT INTO question_details (
                    question_id, difficulty,
                    option_a_explanation, option_b_explanation,
                    option_c_explanation, option_d_explanation)
                VALUES ($question_id, $difficulty,
                    $option_a_explanation, $option_b_explanation,
                    $option_c_explanation, $option_d_explanation)
                ON CONFLICT(question_id) DO NOTHING;
                """,
                ("$question_id", matches[0].Id),
                ("$difficulty", detail.Difficulty),
                ("$option_a_explanation", detail.OptionAExplanation),
                ("$option_b_explanation", detail.OptionBExplanation),
                ("$option_c_explanation", detail.OptionCExplanation),
                ("$option_d_explanation", detail.OptionDExplanation));
        }
        return inserted;
    }

    private static void EnsureUnique(IEnumerable<string> values, string label)
    {
        var duplicates = values
            .GroupBy(value => value, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToList();
        if (duplicates.Count > 0)
        {
            throw new InvalidOperationException($"{label} kataloğunda yinelenen anahtar: {string.Join(", ", duplicates)}");
        }
    }

    private static SourceCapabilities CapabilitiesFor(string contentMode) => contentMode switch
    {
        "OpenLicensedContent" => SourceCapabilities.OpenLicensedContent | SourceCapabilities.MetadataOnly,
        "UserFileImport" => SourceCapabilities.UserFileImport | SourceCapabilities.PermissionRequired,
        "OfficialEmbed" => SourceCapabilities.OfficialEmbed | SourceCapabilities.MetadataOnly,
        _ => SourceCapabilities.LinkOnly | SourceCapabilities.MetadataOnly
    };

    private static async Task<int> InsertStepContentIfMissingAsync(
        EntityRepository repository,
        TopicStepContentSeed step)
    {
        var existing = await repository.QueryAsync(
            "SELECT id FROM topic_step_contents WHERE topic_key = $topic AND step_key = $step;",
            ("$topic", step.TopicKey), ("$step", step.StepKey));
        if (existing.Count > 0) return 0;

        await repository.InsertAsync("topic_step_contents", new Dictionary<string, object?>
        {
            ["topic_key"] = step.TopicKey,
            ["step_key"] = step.StepKey,
            ["title"] = step.Title,
            ["content_text"] = step.Content,
            ["sort_order"] = step.SortOrder
        });
        return 1;
    }

    private static async Task<int> UpsertAsync(
        EntityRepository repository,
        string table,
        string key,
        IReadOnlyDictionary<string, object?> values,
        IReadOnlyCollection<string>? preserveOnUpdate = null)
    {
        var existing = await repository.QueryAsync(
            $"SELECT id FROM {table} WHERE stable_key = $key;", ("$key", key));
        if (existing.Count == 0)
        {
            await repository.InsertAsync(table, values);
            return 1;
        }

        var updateValues = preserveOnUpdate is null
            ? values
            : values.Where(pair => !preserveOnUpdate.Contains(pair.Key))
                .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal);
        await repository.UpdateAsync(table, existing[0].Id, updateValues);
        return 0;
    }
}
