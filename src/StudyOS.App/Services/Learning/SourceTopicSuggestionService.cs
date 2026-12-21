using System.Text.RegularExpressions;

namespace StudyOS.App.Services.Learning;

public sealed record SourceTopicSuggestion(
    string TrackKey,
    string TopicKey,
    string TopicTitle,
    int Score,
    string Reason);

/// <summary>
/// Kaynak başlığı/metnini mevcut içerik merkezi konularıyla eşleştirir.
/// Yeni konu uydurmaz; düşük veya belirsiz eşleşmeler öneri listesine girmez.
/// </summary>
public sealed class SourceTopicSuggestionService(EducationContentService content)
{
    public async Task<IReadOnlyList<SourceTopicSuggestion>> SuggestAsync(
        string sourceTitle,
        string? subject = null,
        string? topic = null,
        string? sourceText = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sourceTitle) && string.IsNullOrWhiteSpace(sourceText)) return [];
        var title = Normalize(sourceTitle);
        var text = Normalize(sourceText);
        var explicitTopic = Normalize(topic);
        var explicitSubject = Normalize(subject);
        var suggestions = new List<SourceTopicSuggestion>();

        foreach (var track in await content.GetTracksAsync())
        {
            cancellationToken.ThrowIfCancellationRequested();
            var trackText = Normalize(track.Title + " " + track.Description);
            foreach (var candidate in await content.GetTopicsAsync(track.Key))
            {
                var candidateTitle = Normalize(candidate.Title);
                var score = 0;
                var reasons = new List<string>();
                if (!string.IsNullOrWhiteSpace(explicitTopic))
                {
                    if (candidateTitle == explicitTopic)
                    {
                        score += 12;
                        reasons.Add("kullanıcı tarafından seçilen konu");
                    }
                    else if (candidateTitle.Contains(explicitTopic, StringComparison.Ordinal) ||
                             explicitTopic.Contains(candidateTitle, StringComparison.Ordinal))
                    {
                        score += 7;
                        reasons.Add("konu adı eşleşmesi");
                    }
                }

                if (title.Length >= 3 && candidateTitle.Length >= 3)
                {
                    if (candidateTitle.Contains(title, StringComparison.Ordinal) ||
                        title.Contains(candidateTitle, StringComparison.Ordinal))
                    {
                        score += 6;
                        reasons.Add("başlık eşleşmesi");
                    }
                    else if (SharedKeywords(title, candidateTitle) >= 2)
                    {
                        score += 3;
                        reasons.Add("ortak anahtar kelimeler");
                    }
                }

                if (text.Length >= 20 && candidateTitle.Length >= 3 &&
                    text.Contains(candidateTitle, StringComparison.Ordinal))
                {
                    score += 4;
                    reasons.Add("kaynak metninde konu adı");
                }

                if (!string.IsNullOrWhiteSpace(explicitSubject))
                {
                    if (trackText.Contains(explicitSubject, StringComparison.Ordinal) ||
                        candidateTitle.Contains(explicitSubject, StringComparison.Ordinal))
                    {
                        score += 2;
                        reasons.Add("ders eşleşmesi");
                    }
                }

                if (score >= 3)
                {
                    suggestions.Add(new SourceTopicSuggestion(
                        track.Key, candidate.Key, candidate.Title, score, string.Join(", ", reasons)));
                }
            }
        }

        return suggestions
            .GroupBy(suggestion => suggestion.TopicKey)
            .Select(group => group.OrderByDescending(suggestion => suggestion.Score).First())
            .OrderByDescending(suggestion => suggestion.Score)
            .ThenBy(suggestion => suggestion.TopicTitle, StringComparer.OrdinalIgnoreCase)
            .Take(5)
            .ToList();
    }

    private static int SharedKeywords(string left, string right)
    {
        var rightWords = Keywords(right);
        return Keywords(left).Count(word => rightWords.Contains(word));
    }

    private static HashSet<string> Keywords(string value) =>
        Regex.Matches(value, @"[\p{L}\p{Nd}]{3,}")
            .Select(match => match.Value)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    private static string Normalize(string? value) =>
        Regex.Replace(value ?? string.Empty, @"\s+", " ").Trim().ToLowerInvariant();
}
