using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

public sealed class EnglishTests
{
    [Fact]
    public async Task Seed_IsIdempotent_AndPreservesExistingFlashcardProgress()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        // Kullanıcının mevcut bir flashcard kaydı ve SRS ilerlemesi olsun.
        var existingId = await repository.InsertAsync("flashcards", new Dictionary<string, object?>
        {
            ["level"] = "A1",
            ["front"] = "morning",
            ["back"] = "özel sabah anlamım",
            ["next_review_at"] = "2030-05-01 09:00:00",
            ["review_interval_days"] = 14,
            ["is_mastered"] = 1
        });

        var service = new VocabularyService(repository);
        await service.EnsureSeededAsync();
        await new EnglishSeedService(repository).EnsureSeededAsync();

        var words = await service.ListVocabularyAsync();
        var verbs = await service.ListIrregularVerbsAsync();
        var readings = await service.ListReadingTextsAsync();

        Assert.True(words.Count >= 60);
        Assert.True(verbs.Count >= 30);
        Assert.True(readings.Count >= 4);
        Assert.Single(words, w => string.Equals(w.Front, "morning", StringComparison.OrdinalIgnoreCase));

        var preserved = words.Single(w => w.Id == existingId);
        Assert.Equal("özel sabah anlamım", preserved.Back);
        Assert.Equal(14, preserved.ReviewIntervalDays);
        Assert.True(preserved.IsMastered);
    }

    [Fact]
    public async Task VocabularyCrud_AndSrsModes_UpdateScheduleConsistently()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var service = new VocabularyService(repository);
        await service.EnsureSeededAsync();

        var id = await service.CreateWordAsync(new VocabularyDraft(
            "A2", "persistence", "azim / süreklilik", "noun", "/pəˈsɪstəns/", "pörsistıns",
            "Persistence brings steady results.", "Azim istikrarlı sonuçlar getirir.",
            "Özel not", "2026-12-07 10:00:00", 1, false));

        var created = (await service.ListVocabularyAsync("persistence")).Single();
        Assert.Equal("/pəˈsɪstəns/", created.Ipa);
        Assert.Equal("azim / süreklilik", created.Back);

        // Çalışma modlarında en fazla 12 kart üretilir ve SRS tarihini günceller.
        foreach (var mode in EnglishStudyModes.All)
        {
            var session = await service.BuildPracticeSessionAsync(mode, "Tümü", 12);
            Assert.NotEmpty(session);
            Assert.True(session.Count <= 12);
        }

        var (interval, _, mastered) = await service.RecordStudyOutcomeAsync(id, 1);
        Assert.Equal(3, interval);
        Assert.False(mastered);

        var (interval2, _, mastered2) = await service.RecordStudyOutcomeAsync(id, ReviewSchedulingService.CorrectAnswerQuality);
        Assert.True(interval2 >= 7);
        Assert.True(mastered2);

        await service.DeleteWordAsync(id);
        Assert.Empty(await service.ListVocabularyAsync("persistence"));
        Assert.Empty(await repository.QueryAsync(
            "SELECT * FROM legacy_review_schedule WHERE source_table='flashcards' AND source_id=$id;",
            ("$id", id)));
    }

    [Fact]
    public async Task ReadingPassage_TokenizesAndAddsWordToVocabularyAndQueue()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var service = new VocabularyService(repository);
        var viewModel = new EnglishHubViewModel(service, new AcceptingDeleteConfirmation());

        await viewModel.LoadAsync();
        Assert.Null(viewModel.ErrorMessage);
        Assert.NotEmpty(viewModel.Readings);
        Assert.NotEmpty(viewModel.ReadingTokens);
        Assert.NotEmpty(viewModel.ReadingQuestions);

        // Sözlükte olmayan bir kelime seçildiğinde uyarı gösterir ve anlam yazılınca eklenir.
        var unknownToken = new ReadingWordToken("weekday", "weekday", true, false);
        viewModel.SelectReadingTokenCommand.Execute(unknownToken);
        Assert.Contains("sözlükte yok", viewModel.SelectedTokenInfo, StringComparison.OrdinalIgnoreCase);

        viewModel.ReadingWordMeaning = "hafta içi";
        await viewModel.AddTokenToVocabularyCommand.ExecuteAsync(null);
        Assert.Null(viewModel.ErrorMessage);
        Assert.Contains(viewModel.Words, w => w.Front.Equals("weekday", StringComparison.OrdinalIgnoreCase));

        // Anlama sorusu doğru/yanlış geri bildirim verir.
        var q = viewModel.ReadingQuestions[0];
        q.ChooseCommand.Execute(q.Question.CorrectOption);
        Assert.True(q.IsCorrect);
        Assert.Contains("Doğru", q.FeedbackMessage, StringComparison.Ordinal);

        // Düzensiz fiil testi başlatma ve cevaplama
        await viewModel.StartVerbQuizCommand.ExecuteAsync(null);
        Assert.Equal("practice", viewModel.ActiveTab);
        Assert.NotNull(viewModel.CurrentCard);
        await viewModel.SelectChoiceCommand.ExecuteAsync(viewModel.CurrentCard!.ExpectedAnswer);
        Assert.Contains("Doğru", viewModel.PracticeFeedback, StringComparison.Ordinal);
    }

    private sealed class AcceptingDeleteConfirmation : IDeleteConfirmation
    {
        public bool Confirm(string title, string message) => true;
    }

    [Fact]
    public async Task IrregularVerbQuiz_Cards_HaveUniqueChoices()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var service = new VocabularyService(repository);
        await service.EnsureSeededAsync();
        await new EnglishSeedService(repository).EnsureSeededAsync();

        var cards = await service.BuildPracticeSessionAsync(EnglishStudyModes.IrregularVerbQuiz, maxItems: 12);

        Assert.NotEmpty(cards);
        foreach (var card in cards.Take(5))
        {
            Assert.True(card.Choices.Count >= 2);
            Assert.Equal(card.Choices.Count, card.Choices
                .Distinct(StringComparer.OrdinalIgnoreCase).Count());
            Assert.Contains(card.ExpectedAnswer, card.Choices);
        }
    }

    [Fact]
    public async Task AddOrQueueWord_ExistingMasteredCard_ResetsInterval()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        var service = new VocabularyService(repository);
        await service.EnsureSeededAsync();
        await new EnglishSeedService(repository).EnsureSeededAsync();

        var words = await service.ListVocabularyAsync();
        var word = words.First();

        // Kelimeyi tekrar ekle: kart yeniden kuyruğa alınmalı, ustalık sıfırlanmalı.
        await service.AddOrQueueWordAsync(word.Front, "test anlamı");
        var updated = (await service.ListVocabularyAsync()).Single(w =>
            string.Equals(w.Front, word.Front, StringComparison.OrdinalIgnoreCase));

        Assert.False(updated.IsMastered);
        Assert.Equal(1, updated.ReviewIntervalDays);
    }
}
