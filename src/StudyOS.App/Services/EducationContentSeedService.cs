using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Özgün içerik ve kaynak kataloğunu idempotent olarak yükler. Mevcut içerik
/// stable_key üzerinden güncellenir; kullanıcı notları, favorileri ve ilerlemesi
/// hiçbir zaman silinmez veya sıfırlanmaz.
/// </summary>
public sealed class EducationContentSeedService(EntityRepository repository)
{
    /// <summary>Yalnızca yeni eklenen kayıt sayısıdır; güncellemeler sayılmaz.</summary>
    public async Task<int> SeedAsync()
    {
        var inserted = 0;
        foreach (var track in EducationContentCatalog.Tracks)
        {
            inserted += await UpsertAsync("content_tracks", track.Key, new Dictionary<string, object?>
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
            inserted += await UpsertAsync("resource_catalog", resource.Key, new Dictionary<string, object?>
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
            inserted += await UpsertAsync("content_topics", topic.Key, new Dictionary<string, object?>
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
                var resourceRows = await repository.QueryAsync(
                    "SELECT id FROM resource_catalog WHERE stable_key = $key;", ("$key", resourceKey));
                if (resourceRows.Count == 0)
                {
                    continue;
                }

                var resourceId = resourceRows[0].Id;
                var link = await repository.QueryAsync(
                    "SELECT resource_id FROM resource_topic_links WHERE topic_key = $key AND resource_id = $id;",
                    ("$key", topic.Key), ("$id", resourceId));
                if (link.Count == 0)
                {
                    await repository.InsertAsync("resource_topic_links", new Dictionary<string, object?>
                    {
                        ["topic_key"] = topic.Key,
                        ["resource_id"] = resourceId,
                        ["sort_order"] = resourceOrder
                    });
                    inserted++;
                }

                resourceOrder++;
            }

            foreach (var exercise in topic.Exercises)
            {
                var exists = await repository.QueryAsync(
                    "SELECT id FROM lesson_exercises WHERE topic_key = $key AND prompt = $prompt;",
                    ("$key", topic.Key), ("$prompt", exercise.Prompt));
                if (exists.Count > 0)
                {
                    continue;
                }

                await repository.InsertAsync("lesson_exercises", new Dictionary<string, object?>
                {
                    ["topic_key"] = topic.Key,
                    ["prompt"] = exercise.Prompt,
                    ["hint"] = exercise.Hint,
                    ["answer"] = exercise.Answer,
                    ["solution"] = exercise.Solution,
                    ["sort_order"] = 0
                });
                inserted++;
            }

            var order = 0;
            foreach (var question in topic.Questions)
            {
                var exists = await repository.QueryAsync(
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
                    ["topic_key"] = topic.Key,
                    ["sort_order"] = order++
                });
                inserted++;
            }
        }

        return inserted;
    }

    private async Task<int> UpsertAsync(string table, string key, IReadOnlyDictionary<string, object?> values)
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
