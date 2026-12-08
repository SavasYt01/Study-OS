using System.Globalization;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Zihin Antrenmanı sayfası (v18) ve İngilizce hızlı quiz / özet istatistiklerinin regresyon testleri.</summary>
public class MindGymAndQuizTests
{
    private static async Task<EntityRepository> InitAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return new EntityRepository(temp.Context);
    }

    [Fact]
    public async Task MindGym_LogAndStats_AggregatesTodayWeekAndStreak()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new MindGymViewModel(entities);
        await vm.LoadAsync();

        Assert.Equal(5, vm.PathStatuses.Count); // araştırmaya dayalı beş yol
        Assert.Equal(0, vm.TodayMinutes);

        vm.SelectedCategory = "Çalışma Belleği";
        vm.MinutesInput = "15";
        await vm.LogCommand.ExecuteAsync(null);
        Assert.Equal(string.Empty, vm.ErrorMessage);
        Assert.Equal(15, vm.TodayMinutes);
        Assert.Equal(15, vm.WeekMinutes);
        Assert.Equal(1, vm.StreakDays);
        Assert.Equal("memory", Assert.Single(
            await entities.QueryAsync("SELECT category FROM brain_training_logs;")).Text("category"));

        // Dün ve önceki gün: seri 3 güne çıkar.
        await entities.ExecuteAsync("""
            INSERT INTO brain_training_logs (category, minutes, practiced_date)
                VALUES ('logic', 10, date('now', 'localtime', '-1 day')),
                       ('math', 5, date('now', 'localtime', '-2 day'));
            """);
        await vm.LoadAsync();
        Assert.Equal(30, vm.WeekMinutes);
        Assert.Equal(3, vm.StreakDays);
    }

    [Fact]
    public async Task MindGym_LogRejectsInvalidMinutes()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new MindGymViewModel(entities);
        await vm.LoadAsync();

        vm.MinutesInput = "0";
        await vm.LogCommand.ExecuteAsync(null);
        Assert.Contains("Dakika gir", vm.ErrorMessage, StringComparison.Ordinal);
        vm.MinutesInput = "999";
        await vm.LogCommand.ExecuteAsync(null);
        Assert.Contains("Dakika gir", vm.ErrorMessage, StringComparison.Ordinal);
        Assert.Empty(await entities.QueryAsync("SELECT * FROM brain_training_logs;"));
    }

    [Fact]
    public async Task MindGym_PerPathTodayStatus_IsReal()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new MindGymViewModel(entities);
        vm.MinutesInput = "20";
        vm.SelectedCategory = "Yaşam Temelleri";
        await vm.LoadAsync();
        await vm.LogCommand.ExecuteAsync(null);

        var lifestyle = vm.PathStatuses.Single(p => p.Path.Key == "lifestyle");
        Assert.Equal(20, lifestyle.TodayMinutes);
        Assert.Contains("bugün 20 dk", lifestyle.TodayLabel, StringComparison.Ordinal);
        var memory = vm.PathStatuses.Single(p => p.Path.Key == "memory");
        Assert.Equal(0, memory.TodayMinutes);
        Assert.Contains("kayıt yok", memory.TodayLabel, StringComparison.Ordinal);
    }

    [Fact]
    public async Task English_Quiz_GeneratesFromRealWordsAndScoresAnswers()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new VocabularyService(entities);
        // Gerçek kelime havuzu: anlamı dolu 5 kelime.
        for (var i = 1; i <= 5; i++)
        {
            await service.CreateWordAsync(new VocabularyDraft(
                "A1", $"word{i}", $"anlam{i}", "noun", "", "", "", "", "",
                DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), 1, false));
        }

        var vm = new EnglishHubViewModel(service);
        await vm.LoadAsync();
        // Yerleşik seed + eklenen 5 kelime; toplam sayısı gerçek veritabanını yansıtır.
        Assert.True(vm.TotalWordCount >= 5);
        Assert.Equal(0, vm.DueTodayCount);
        Assert.Equal(0, vm.MasteredCount);
        Assert.Equal("0%", vm.MasteryPercentLabel);

        vm.StartQuizCommand.Execute(null);
        Assert.True(vm.QuizActive);
        Assert.Equal(10, vm.QuizQuestions.Count); // havuz < 10 olduğu için tekrar eden sorularla 10 soru
        Assert.All(vm.QuizQuestions, q => Assert.Equal(4, q.Options.Count));
        Assert.All(vm.QuizQuestions, q => Assert.Contains(q.Correct, q.Options));

        // Doğru cevap skor artırır, yanlış doğru cevabı gösterir.
        var first = vm.CurrentQuiz!;
        vm.AnswerQuizCommand.Execute(first.Options.First(o => o == first.Correct));
        Assert.Equal(1, vm.QuizScore);
        Assert.Contains("Doğru", vm.QuizFeedback, StringComparison.Ordinal);
        vm.NextQuizCommand.Execute(null);

        var second = vm.CurrentQuiz!;
        var wrong = second.Options.First(o => o != second.Correct);
        vm.AnswerQuizCommand.Execute(wrong);
        Assert.Equal(1, vm.QuizScore);
        Assert.Contains(second.Correct, vm.QuizFeedback, StringComparison.Ordinal);
    }

    [Fact]
    public async Task English_Quiz_StartsWithSeededWords()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var entities = new EntityRepository(temp.Context);
        var service = new VocabularyService(entities);
        var vm = new EnglishHubViewModel(service);
        await vm.LoadAsync();

        // Yerleşik seed kelimeleriyle quiz doğrudan başlar.
        vm.StartQuizCommand.Execute(null);
        Assert.True(vm.QuizActive);
        Assert.Equal(10, vm.QuizQuestions.Count);
        vm.EndQuizCommand.Execute(null);
        Assert.False(vm.QuizActive);
        Assert.False(vm.QuizFinished);
    }
}
