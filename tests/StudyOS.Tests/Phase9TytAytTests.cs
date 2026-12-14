using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

public sealed class Phase9TytAytTests
{
    [Fact]
    public async Task TytAytTracksAndTopics_SeedIdempotently_WithPrerequisitesAndQuestions()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        await new EducationContentSeedService(repository).SeedAsync();
        await new EducationContentSeedService(repository).SeedAsync();

        var service = new EducationContentService(repository);
        var tracks = await service.GetTracksAsync();

        string[] expectedTracks =
        [
            "tyt-matematik", "tyt-turkce", "tyt-geometri", "tyt-fizik",
            "tyt-kimya", "tyt-biyoloji", "tyt-tarih", "tyt-cografya", "ayt-matematik"
        ];

        foreach (var trackKey in expectedTracks)
        {
            Assert.Contains(tracks, t => t.Key == trackKey);
            var topics = await service.GetTopicsAsync(trackKey);
            Assert.True(topics.Count >= 2, $"{trackKey} konusunda yeterli içerik yok.");

            foreach (var topic in topics)
            {
                var detail = await service.GetTopicAsync(topic.Key);
                Assert.NotNull(detail);
                Assert.False(string.IsNullOrWhiteSpace(detail.Prerequisites));
                Assert.False(string.IsNullOrWhiteSpace(detail.Explanation));
                Assert.True(detail.Questions.Count >= 3);
                Assert.True(detail.Exercises.Count >= 1);
                Assert.NotEmpty(detail.Resources);
            }
        }
    }

    [Fact]
    public async Task TytAytQuizAndTeachingSession_IntegrateWithWrongBookAndLearningActivities()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();

        var content = new EducationContentService(repository);
        var physicsDetail = await content.GetTopicAsync("tyt-fiz-02");
        Assert.NotNull(physicsDetail);

        var firstQ = physicsDetail.Questions[0];
        var wrongOption = firstQ.CorrectOption == "A" ? "B" : "A";
        var result = await content.AnswerQuizAsync(firstQ.Id, wrongOption);
        Assert.False(result.IsCorrect);

        await content.RecordWrongAnswerReasonAsync(firstQ.Id, "Bilgi eksikliği");
        var wrongRows = await repository.QueryAsync("SELECT mistake_reason FROM question_errors;");
        Assert.Contains(wrongRows, r => r.Text("mistake_reason") == "Bilgi eksikliği");

        var activities = await repository.QueryAsync(
            "SELECT * FROM learning_activities WHERE source = 'content';");
        Assert.NotEmpty(activities);

        // Yeni YKS rotaları için SubjectStrategy özelleşmiş strateji döndürmeli.
        Assert.Equal("Fizik dersi", SubjectStrategyCatalog.For("tyt-fizik").StrategyLabel);
        Assert.Equal("AYT Matematik dersi", SubjectStrategyCatalog.For("ayt-matematik").StrategyLabel);
        Assert.Equal("Türkçe dersi", SubjectStrategyCatalog.For("tyt-turkce").StrategyLabel);

        // TeachingSessionService yeni bir TYT/AYT konusu üzerinde öğretim oturumu başlatabilmeli.
        var sessions = new TeachingSessionService(repository);
        var started = await sessions.StartAsync("tyt-fiz-02", "guided");
        Assert.NotNull(started.State);
        Assert.Equal("tyt-fiz-02", started.State.TopicKey);
    }
}
