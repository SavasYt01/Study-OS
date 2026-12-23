using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning;

/// <summary>
/// Yerel veritabanında öğrenme kayıtları arasında parametreli arama yapar.
/// Hiçbir sonuç uydurulmaz; boş sorguda sonuç üretilmez.
/// </summary>
public sealed class GlobalSearchService(EntityRepository entities)
{
    public async Task<IReadOnlyList<SearchResultItem>> SearchAsync(string? query, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(query)) return [];
        var term = $"%{query.Trim()}%";
        var results = new List<SearchResultItem>();

        var tracks = await entities.QueryAsync(
            """
            SELECT stable_key, title, description
            FROM content_tracks
            WHERE title LIKE $q OR description LIKE $q
            ORDER BY title LIMIT 8;
            """, ("$q", term));
        foreach (var row in tracks)
        {
            results.Add(new SearchResultItem(
                "Eğitim", row.Text("title") ?? "Eğitim", row.Text("description") ?? string.Empty,
                "explore", TrackKey: row.Text("stable_key")));
        }

        var topics = await entities.QueryAsync(
            """
            SELECT stable_key, track_key, title, summary
            FROM content_topics
            WHERE title LIKE $q OR summary LIKE $q OR explanation LIKE $q
            ORDER BY title LIMIT 12;
            """, ("$q", term));
        foreach (var row in topics)
        {
            results.Add(new SearchResultItem(
                "Ders / konu", row.Text("title") ?? "Konu", row.Text("summary") ?? string.Empty,
                "lesson", TrackKey: row.Text("track_key"), TopicKey: row.Text("stable_key")));
        }

        var resources = await entities.QueryAsync(
            """
            SELECT id, title, description, topic
            FROM resource_catalog
            WHERE title LIKE $q OR description LIKE $q OR topic LIKE $q
            ORDER BY title LIMIT 8;
            """, ("$q", term));
        foreach (var row in resources)
        {
            results.Add(new SearchResultItem(
                "Kaynak", row.Text("title") ?? "Kaynak", row.Text("topic") ?? row.Text("description") ?? string.Empty,
                "resource-catalog", ItemId: row.Id));
        }

        var notes = await entities.QueryAsync(
            """
            SELECT id, title, body, tags
            FROM notes
            WHERE title LIKE $q OR body LIKE $q OR tags LIKE $q
            ORDER BY updated_at DESC LIMIT 8;
            """, ("$q", term));
        foreach (var row in notes)
        {
            results.Add(new SearchResultItem(
                "Not", row.Text("title") ?? "Not", row.Text("tags") ?? row.Text("body") ?? string.Empty,
                "notes", ItemId: row.Id));
        }

        var questions = await entities.QueryAsync(
            """
            SELECT id, prompt, explanation
            FROM questions
            WHERE prompt LIKE $q OR explanation LIKE $q
            ORDER BY id DESC LIMIT 8;
            """, ("$q", term));
        foreach (var row in questions)
        {
            results.Add(new SearchResultItem(
                "Soru", row.Text("prompt") ?? "Soru", row.Text("explanation") ?? string.Empty,
                "questions", ItemId: row.Id));
        }

        var activities = await entities.QueryAsync(
            """
            SELECT id, activity_type, detail, topic_key, occurred_at
            FROM learning_activities
            WHERE detail LIKE $q OR activity_type LIKE $q OR topic_key LIKE $q
            ORDER BY occurred_at DESC LIMIT 8;
            """, ("$q", term));
        foreach (var row in activities)
        {
            results.Add(new SearchResultItem(
                "Öğrenme geçmişi", row.Text("activity_type") ?? "Etkinlik",
                $"{row.Text("detail")} · {row.Text("occurred_at")}",
                "history", TopicKey: row.Text("topic_key"), ItemId: row.Id));
        }

        cancellationToken.ThrowIfCancellationRequested();
        return results
            .OrderBy(result => result.Category)
            .ThenBy(result => result.Title)
            .ToList();
    }
}
