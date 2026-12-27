using System.Linq;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 3 — eğitim içerik ekosistemi: yeni TYT/AYT branşları ve Python rotası.
/// Her yeni rotada özgün konu, en az 2 quiz sorusu ve 1 alıştırma bulunur;
/// kaynak ve rota anahtarları katalogla tutarlıdır.
/// </summary>
public sealed class Phase3ContentEcosystemTests
{
    private static readonly string[] NewTrackKeys =
    [
        "tyt-felsefe", "tyt-din-kulturu", "ayt-fizik", "ayt-kimya",
        "ayt-biyoloji", "ayt-edebiyat", "python-temel"
    ];

    [Fact]
    public void Catalog_ContainsNewTracks_AndKeysAreUnique()
    {
        Assert.All(NewTrackKeys, key =>
            Assert.Contains(EducationContentCatalog.Tracks, t => t.Key == key));

        Assert.Equal(EducationContentCatalog.Tracks.Count,
            EducationContentCatalog.Tracks.Select(t => t.Key).Distinct().Count());
        Assert.Equal(EducationContentCatalog.Topics.Count,
            EducationContentCatalog.Topics.Select(t => t.Key).Distinct().Count());
        Assert.Equal(EducationContentCatalog.Resources.Count,
            EducationContentCatalog.Resources.Select(r => r.Key).Distinct().Count());
    }

    [Fact]
    public void NewTopics_HaveRequiredFields_AndValidQuizAndExercises()
    {
        var topics = EducationContentCatalog.Topics
            .Where(t => NewTrackKeys.Contains(t.TrackKey)).ToList();

        // İçerik genişletmesi (2026-12): her yeni rota en az 12 konuya çıktı.
        // Eşik, konu eklemeye devam ederken bozulmaz; asıl amaç her rotanın
        // dolu olduğunu ve alan/quiz/alıştırma bütünlüğünü korumaktır.
        Assert.All(NewTrackKeys, key =>
            Assert.True(topics.Count(t => t.TrackKey == key) >= 12,
                $"{key} rotasında en az 12 konu bekleniyor."));

        foreach (var topic in topics)
        {
            Assert.False(string.IsNullOrWhiteSpace(topic.Summary), topic.Key);
            Assert.False(string.IsNullOrWhiteSpace(topic.Objectives), topic.Key);
            Assert.False(string.IsNullOrWhiteSpace(topic.Prerequisites), topic.Key);
            Assert.False(string.IsNullOrWhiteSpace(topic.Explanation), topic.Key);
            Assert.True(topic.Questions.Count >= 2, topic.Key);
            Assert.True(topic.Exercises.Count >= 1, topic.Key);
            Assert.NotEmpty(topic.ResourceKeys);

            foreach (var q in topic.Questions)
            {
                Assert.False(string.IsNullOrWhiteSpace(q.Prompt), topic.Key);
                Assert.Contains(q.CorrectOption, new[] { "A", "B", "C", "D" });
                Assert.False(string.IsNullOrWhiteSpace(q.OptionA), topic.Key);
                Assert.False(string.IsNullOrWhiteSpace(q.OptionB), topic.Key);
                Assert.False(string.IsNullOrWhiteSpace(q.OptionC), topic.Key);
                Assert.False(string.IsNullOrWhiteSpace(q.OptionD), topic.Key);
                Assert.False(string.IsNullOrWhiteSpace(q.Explanation), topic.Key);
            }

            foreach (var e in topic.Exercises)
            {
                Assert.False(string.IsNullOrWhiteSpace(e.Prompt), topic.Key);
                Assert.False(string.IsNullOrWhiteSpace(e.Answer), topic.Key);
                Assert.False(string.IsNullOrWhiteSpace(e.Solution), topic.Key);
            }
        }
    }

    [Fact]
    public void CatalogTopics_ReferenceOnlyExistingTracksAndResources()
    {
        var resourceKeys = EducationContentCatalog.Resources.Select(r => r.Key).ToHashSet();
        var trackKeys = EducationContentCatalog.Tracks.Select(t => t.Key).ToHashSet();

        foreach (var topic in EducationContentCatalog.Topics)
        {
            Assert.True(trackKeys.Contains(topic.TrackKey), $"{topic.Key}: bilinmeyen rota {topic.TrackKey}");
            foreach (var resourceKey in topic.ResourceKeys)
            {
                Assert.True(resourceKeys.Contains(resourceKey),
                    $"{topic.Key}: bilinmeyen kaynak {resourceKey}");
            }
        }
    }

    [Fact]
    public async Task NewTracks_SeedIdempotently_AndServeThroughService()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        var seed = new EducationContentSeedService(repository);
        await seed.SeedAsync();
        await seed.SeedAsync();

        var service = new EducationContentService(repository);
        foreach (var trackKey in NewTrackKeys)
        {
            var topics = await service.GetTopicsAsync(trackKey);
            Assert.True(topics.Count >= 12,
                $"{trackKey} rotasına en az 12 konu eklenmeli (seed).");

            var detail = await service.GetTopicAsync(topics[0].Key);
            Assert.NotNull(detail);
            Assert.True(detail!.Questions.Count >= 2);
            Assert.True(detail.Exercises.Count >= 1);
            Assert.NotEmpty(detail.Resources);
        }
    }

    [Fact]
    public void NewTracks_HaveSpecificSubjectStrategies()
    {
        foreach (var key in NewTrackKeys)
        {
            var strategy = SubjectStrategyCatalog.For(key);
            Assert.Equal(key, strategy.TrackKey);
            Assert.NotEqual(SubjectStrategy.Default.StrategyLabel, strategy.StrategyLabel);
        }
    }
}
