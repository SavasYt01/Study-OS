using System;
using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 16 — içerik kalitesi doğrulaması: katalogdaki tüm sorular
/// yapısal olarak geçerli (4 seçenek, doğru cevap aralıkta, açıklama var),
/// konuların özet/ön koşul alanları dolu ve seviye bilgisi tutarlıdır.
/// Hatalı içerik yakalanır, sessizce geçilmez.
/// </summary>
public class Phase16ContentQualityTests : IDisposable
{
    private readonly TempDatabase _temp;
    private readonly EntityRepository _repository;
    private readonly EducationContentService _content;

    public Phase16ContentQualityTests()
    {
        _temp = new TempDatabase();
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
        _content = new EducationContentService(_repository);
        new EducationContentSeedService(_repository).SeedAsync().GetAwaiter().GetResult();
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public async Task AllQuizQuestions_AreStructurallyValid()
    {
        // İçerik merkezi soruları: questions ∩ lesson_quiz_map
        var rows = await _repository.QueryAsync(
            """
            SELECT q.id, m.topic_key, q.prompt, q.option_a, q.option_b, q.option_c, q.option_d,
                   q.correct_option, q.explanation
            FROM questions q
            JOIN lesson_quiz_map m ON m.question_id = q.id;
            """);
        Assert.True(rows.Count > 0, "Katalogda soru bulunamadı; seed çalışmış olmalı.");

        var problems = new System.Collections.Generic.List<string>();
        foreach (var row in rows)
        {
            var id = row.Number("id");
            var topic = row.Text("topic_key") ?? "?";
            var correct = (row.Text("correct_option") ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(row.Text("prompt")))
                problems.Add($"#{id} ({topic}): soru metni boş");
            if (correct is not ("A" or "B" or "C" or "D"))
                problems.Add($"#{id} ({topic}): correct_option geçersiz: '{correct}'");

            foreach (var column in new[] { "option_a", "option_b", "option_c", "option_d" })
            {
                if (string.IsNullOrWhiteSpace(row.Text(column)))
                    problems.Add($"#{id} ({topic}): {column} boş");
            }

            if (string.IsNullOrWhiteSpace(row.Text("explanation")))
                problems.Add($"#{id} ({topic}): açıklama boş");
        }

        Assert.True(problems.Count == 0,
            $"Bozuk sorular ({problems.Count}):\n" + string.Join("\n", problems.Take(20)));
    }

    [Fact]
    public async Task AllTopics_HaveSummaryAndObjectives()
    {
        var rows = await _repository.QueryAsync(
            "SELECT stable_key, track_key, title, summary, objectives FROM content_topics;");
        Assert.True(rows.Count > 0);

        var problems = rows
            .Where(r => string.IsNullOrWhiteSpace(r.Text("summary")) ||
                        string.IsNullOrWhiteSpace(r.Text("objectives")))
            .Select(r => r.Text("stable_key"))
            .ToList();

        Assert.True(problems.Count == 0,
            "Özet/hedef alanı boş konular: " + string.Join(", ", problems));
    }

    [Fact]
    public async Task LanguageTracks_CarryCefrLevel_AndTurkishTracksDoNot()
    {
        var tracks = await _content.GetTracksAsync();
        Assert.NotEmpty(tracks);

        foreach (var track in tracks)
        {
            if (track.Language == "en")
            {
                Assert.False(string.IsNullOrWhiteSpace(track.CefrLevel),
                    $"{track.Key}: İngilizce rotada CEFR seviyesi eksik");
            }
        }

        // Türkçe akademik rotalar seviye taşımaz; dil rotaları taşır.
        Assert.Contains(tracks, t => t.Language == "tr" && string.IsNullOrWhiteSpace(t.CefrLevel));
        Assert.Contains(tracks, t => t.Language == "en" && !string.IsNullOrWhiteSpace(t.CefrLevel));
    }

    [Fact]
    public async Task AnswerQuiz_RejectsInvalidOption()
    {
        var topic = await _content.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(topic);
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _content.AnswerQuizAsync(topic!.Questions[0].Id, "Z"));
    }

    [Fact]
    public async Task WrongAnswer_MarksTopicNeedsReview_AndWritesWrongBook()
    {
        var topic = await _content.GetTopicAsync("tyt-mat-01");
        Assert.NotNull(topic);
        var question = topic!.Questions[0];
        var wrong = question.CorrectOption == "A" ? "B" : "A";

        var result = await _content.AnswerQuizAsync(question.Id, wrong);
        Assert.False(result.IsCorrect);
        Assert.Equal(question.CorrectOption, result.CorrectOption);

        var progress = await _repository.QueryAsync(
            "SELECT status FROM topic_progress WHERE topic_key = 'tyt-mat-01';");
        Assert.Single(progress);
        Assert.Equal("needs_review", progress[0].Text("status"));

        var wrongBook = await _repository.QueryAsync(
            """
            SELECT COUNT(*) AS n
            FROM question_error_review_links l
            JOIN question_errors e ON e.id = l.question_error_id
            WHERE l.question_id = $q;
            """, ("$q", question.Id));
        Assert.True(Convert.ToInt32(wrongBook[0].Number("n")) > 0,
            "Yanlış cevap yanlış defterine düşmeli");
    }
}
