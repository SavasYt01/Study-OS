using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 21 (P21-01) — kazanım/önkoşul modeli ve konu sırası.
/// Kabul: önkoşulu karşılanmamış ileri konu önerilmez.
/// </summary>
public class Phase21PrerequisiteTests
{
    private static async Task<EntityRepository> CreateSeededRepositoryAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await new EducationContentSeedService(repository).SeedAsync();
        return repository;
    }

    /// <summary>Yalnız şema: özel rotalar katalog olmadan izole test edilir.</summary>
    private static async Task<EntityRepository> CreateSchemaOnlyRepositoryAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return new EntityRepository(temp.Context);
    }

    [Fact]
    public async Task SequentialRule_LocksNextTopic_UntilPreviousTopicIsLearned()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var content = new EducationContentService(repository);
        var prerequisites = new PrerequisiteService(repository);

        var topics = await content.GetTopicsAsync("tyt-matematik");
        Assert.True(topics.Count >= 2);

        var states = await prerequisites.ResolveTrackAsync("tyt-matematik");
        Assert.False(states[topics[0].Key].IsLocked);
        Assert.Equal(PrerequisiteService.RuleNone, states[topics[0].Key].Rule);

        var second = states[topics[1].Key];
        Assert.True(second.IsLocked);
        Assert.Equal(PrerequisiteService.RuleSequential, second.Rule);
        Assert.Equal(topics[0].Title, Assert.Single(second.UnmetTitles));

        await content.SetTopicStatusAsync(topics[0].Key, "learned");

        states = await prerequisites.ResolveTrackAsync("tyt-matematik");
        Assert.False(states[topics[1].Key].IsLocked);
        Assert.Empty(states[topics[1].Key].UnmetTitles);
    }

    [Fact]
    public async Task TextRule_UsesTopicNamedInPrerequisiteText()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        await SeedCustomTrackAsync(repository, "custom");

        var states = await new PrerequisiteService(repository).ResolveTrackAsync("custom");

        var third = states["custom-3"];
        Assert.Equal(PrerequisiteService.RuleText, third.Rule);
        Assert.Equal(new[] { "custom-1" }, third.PrerequisiteKeys);
        Assert.True(third.IsLocked);
        Assert.True(states["custom-2"].IsLocked);
        Assert.Equal(new[] { "custom-1" }, states["custom-2"].PrerequisiteKeys);

        await new EducationContentService(repository).SetTopicStatusAsync("custom-1", "learned");
        states = await new PrerequisiteService(repository).ResolveTrackAsync("custom");
        Assert.False(states["custom-2"].IsLocked);
        Assert.False(states["custom-3"].IsLocked);
    }

    [Fact]
    public async Task EmptyPrerequisiteText_ProducesNoLock()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        await SeedCustomTrackAsync(repository, "empty", emptyText: true);

        var states = await new PrerequisiteService(repository).ResolveTrackAsync("empty");

        Assert.All(new[] { "empty-1", "empty-2", "empty-3" },
            key => Assert.False(states[key].IsLocked));
        Assert.Equal(PrerequisiteService.RuleNone, states["empty-3"].Rule);
    }

    [Fact]
    public async Task Recommendation_SkipsLockedTopic_AndSuggestsFirstUnlockedOne()
    {
        using var temp = new TempDatabase();
        // Katalog seedi bilinçli olarak yapılmaz: yalnızca özel rotalar üzerinden
        // önkoşul sıçraması izole edilir.
        var repository = await CreateSchemaOnlyRepositoryAsync(temp);
        await SeedCustomTrackAsync(repository, "track-a");
        await SeedCustomTrackAsync(repository, "track-b", singleTopic: true);
        // track-a konularından ilki başlatılmış ama henüz öğrenilmemiş durumda:
        // ikinci konu kilitli olduğu için önerilmemeli.
        await repository.ExecuteAsync(
            "INSERT INTO topic_progress (topic_key, status) VALUES ('track-a-1', 'not_started');");

        var recommendation = await new RecommendationService(repository).GetRecommendationAsync();

        Assert.NotNull(recommendation);
        Assert.Equal("track-b-1", recommendation!.TopicKey);
        Assert.NotEqual("track-a-2", recommendation.TopicKey);

        await new EducationContentService(repository).SetTopicStatusAsync("track-a-1", "learned");
        recommendation = await new RecommendationService(repository).GetRecommendationAsync();

        Assert.NotNull(recommendation);
        Assert.Equal("track-a-2", recommendation!.TopicKey);
    }

    [Fact]
    public async Task LearningHub_ShowsPrerequisiteBadge_AndWarningForLockedTopic()
    {
        using var temp = new TempDatabase();
        var repository = await CreateSeededRepositoryAsync(temp);
        var viewModel = new LearningHubViewModel(new EducationContentService(repository), repository);

        await viewModel.LoadAsync();
        var track = viewModel.Tracks.First(candidate => candidate.Key == "tyt-matematik");
        await viewModel.SelectTrackCommand.ExecuteAsync(track);

        var locked = viewModel.Topics.Where(topic => topic.PrerequisiteLocked).ToList();
        Assert.NotEmpty(locked);
        Assert.All(locked, topic => Assert.StartsWith("Önkoşul: ", topic.PrerequisiteBadge));
        Assert.Equal("", viewModel.PrerequisiteWarning);

        await viewModel.SelectTopicCommand.ExecuteAsync(locked[0]);

        Assert.Contains("Önkoşul tamamlanmadı", viewModel.PrerequisiteWarning);
        Assert.Contains(locked[0].PrerequisiteLabel, viewModel.PrerequisiteWarning);
    }

    [Fact]
    public async Task TopicListItem_BadgeIsEmpty_WhenNotLocked()
    {
        var topic = new TopicListItem("k", "t", "Başlık", "Özet", "not_started", "ready", 10);
        Assert.False(topic.PrerequisiteLocked);
        Assert.Equal("", topic.PrerequisiteBadge);

        var locked = topic with { PrerequisiteLocked = true, PrerequisiteLabel = "Önceki Konu" };
        Assert.Equal("Önkoşul: Önceki Konu", locked.PrerequisiteBadge);
    }

    /// <summary>
    /// Özel rota üretir: üç konu; üçüncüsünün önkoşul metni birinci konunun
    /// başlığını adlandırır (ikincisini değil).
    /// </summary>
    private static async Task SeedCustomTrackAsync(
        EntityRepository repository, string trackKey, bool emptyText = false, bool singleTopic = false)
    {
        await repository.InsertAsync("content_tracks", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey,
            ["title"] = trackKey,
            ["description"] = "Faz 21 test rotası"
        });

        await repository.InsertAsync("content_topics", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey + "-1",
            ["track_key"] = trackKey,
            ["title"] = "Temel",
            ["prerequisites"] = "",
            ["sort_order"] = 1
        });
        if (singleTopic)
        {
            return;
        }

        await repository.InsertAsync("content_topics", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey + "-2",
            ["track_key"] = trackKey,
            ["title"] = "Orta",
            ["prerequisites"] = emptyText ? "" : "Temel konusu pekiştirilmeli.",
            ["sort_order"] = 2
        });
        await repository.InsertAsync("content_topics", new Dictionary<string, object?>
        {
            ["stable_key"] = trackKey + "-3",
            ["track_key"] = trackKey,
            ["title"] = "İleri",
            ["prerequisites"] = emptyText ? "" : "Temel",
            ["sort_order"] = 3
        });
    }
}
