using System.Security.Cryptography;
using System.Text;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Özgün içerik ve kaynak kataloğunu idempotent olarak yükler. Katalog transaction
/// öncesinde doğrulanır; tüm yazımlar tek transaction içinde yapılır ve hata
/// durumunda geri alınır. Mevcut içerik stable_key üzerinden güncellenir;
/// kullanıcı notları, favorileri ve ilerlemesi hiçbir zaman silinmez.
/// </summary>
public sealed class EducationContentSeedService(EntityRepository repository)
{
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
                    ["license_type"] = resource.LicenseType,
                    ["attribution"] = resource.Attribution,
                    ["content_mode"] = resource.ContentMode,
                    ["is_official"] = resource.IsOfficial ? 1 : 0,
                    ["last_verified_at"] = string.IsNullOrEmpty(resource.LastVerifiedAt) ? null : resource.LastVerifiedAt,
                    ["verification_status"] = resource.VerificationStatus,
                    ["notes"] = resource.Notes,
                    ["sort_order"] = resource.SortOrder
                });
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

                var resourceOrder = 0;
                foreach (var resourceKey in topic.ResourceKeys)
                {
                    var resourceRows = await scoped.QueryAsync(
                        "SELECT id FROM resource_catalog WHERE stable_key = $key;", ("$key", resourceKey));
                    if (resourceRows.Count == 0)
                    {
                        throw new InvalidOperationException(
                            $"'{topic.Key}' konusunun beklediği '{resourceKey}' kaynağı katalogda yok.");
                    }

                    var resourceId = resourceRows[0].Id;
                    var link = await scoped.QueryAsync(
                        "SELECT sort_order FROM resource_topic_links WHERE topic_key = $key AND resource_id = $id;",
                        ("$key", topic.Key), ("$id", resourceId));
                    if (link.Count == 0)
                    {
                        await scoped.InsertAsync("resource_topic_links", new Dictionary<string, object?>
                        {
                            ["topic_key"] = topic.Key,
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
                            await scoped.ExecuteAsync(
                                """
                                UPDATE resource_topic_links SET sort_order = $order
                                WHERE topic_key = $key AND resource_id = $id;
                                """,
                                ("$order", resourceOrder), ("$key", topic.Key), ("$id", resourceId));
                        }
                    }

                    resourceOrder++;
                }

                var exerciseOrder = 0;
                foreach (var exercise in topic.Exercises)
                {
                    var exists = await scoped.QueryAsync(
                        "SELECT id FROM lesson_exercises WHERE topic_key = $key AND prompt = $prompt;",
                        ("$key", topic.Key), ("$prompt", exercise.Prompt));
                    if (exists.Count > 0)
                    {
                        continue;
                    }

                    var exerciseId = await scoped.InsertAsync("lesson_exercises", new Dictionary<string, object?>
                    {
                        ["topic_key"] = topic.Key,
                        ["prompt"] = exercise.Prompt,
                        ["hint"] = exercise.Hint,
                        ["answer"] = exercise.Answer,
                        ["solution"] = exercise.Solution,
                        ["sort_order"] = 0
                    });
                    await EnsureExerciseKeyAsync(scoped, topic.Key, exerciseId, exercise.Prompt, exerciseOrder);
                    inserted++;
                    exerciseOrder++;
                }

                var order = 0;
                foreach (var question in topic.Questions)
                {
                    var exists = await scoped.QueryAsync(
                        """
                        SELECT q.id FROM questions q
                        JOIN lesson_quiz_map m ON m.question_id = q.id
                        WHERE m.topic_key = $key AND q.prompt = $prompt;
                        """,
                        ("$key", topic.Key), ("$prompt", question.Prompt));
                    if (exists.Count > 0)
                    {
                        order++;
                        continue;
                    }

                    var questionId = await scoped.InsertAsync("questions", new Dictionary<string, object?>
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
                    await scoped.InsertAsync("lesson_quiz_map", new Dictionary<string, object?>
                    {
                        ["question_id"] = questionId,
                        ["topic_key"] = topic.Key,
                        ["sort_order"] = order++
                    });
                    inserted++;
                }
            }

            await BackfillExerciseKeysAsync(scoped);
            await BackfillLegacyProgressOnceAsync(scoped);
        }, cancellationToken);

        return inserted;
    }

    /// <summary>
    /// Alıştırmaya prompt'tan türetilen kalıcı kimlik verilir. Katalog sırası
    /// değişse veya veritabanı yeniden seed edilse de aynı alıştırmanın kimliği
    /// aynı kalır; kullanıcı çözüm işareti kaybolmaz.
    /// </summary>
    private static string BuildExerciseKey(string topicKey, string prompt)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(prompt));
        return $"ex:{topicKey}:{Convert.ToHexString(hash.AsSpan(0, 8)).ToLowerInvariant()}";
    }

    private static async Task EnsureExerciseKeyAsync(
        EntityRepository repository, string topicKey, long exerciseId, string prompt, int sortOrder)
    {
        await repository.ExecuteAsync(
            """
            INSERT OR IGNORE INTO lesson_exercise_keys
                (exercise_key, topic_key, exercise_id, prompt, sort_order)
            VALUES ($key, $topic, $id, $prompt, $order);
            """,
            ("$key", BuildExerciseKey(topicKey, prompt)),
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

    private static async Task<int> UpsertAsync(
        EntityRepository repository, string table, string key, IReadOnlyDictionary<string, object?> values)
    {
        var existing = await repository.QueryAsync(
            $"SELECT id FROM {table} WHERE stable_key = $key;", ("$key", key));
        if (existing.Count == 0)
        {
            await repository.InsertAsync(table, values);
            return 1;
        }

        await repository.UpdateAsync(table, existing[0].Id, values);
        return 0;
    }
}
