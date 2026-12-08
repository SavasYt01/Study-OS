using StudyOS.App.Data;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>İnteraktif zihin antrenmanı modülleri: Dual N-Back ve mental aritmetik drill.</summary>
public class InteractiveTrainingTests
{
    private static async Task<EntityRepository> InitAsync(TempDatabase temp)
    {
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        return new EntityRepository(temp.Context);
    }

    [Fact]
    public async Task NBack_TrialFlow_TracksHitsMissesAndFalseAlarms()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var vm = new DualNBackViewModel(entities) { Level = 2 };

        vm.Start();
        Assert.True(vm.IsActive);
        Assert.Equal(1, vm.TrialIndex);

        // İlk uyaran için eşleşme imkânsız: iki yanıt da yanlış alarm olur.
        vm.RespondPositionCommand.Execute(null);
        vm.RespondLetterCommand.Execute(null);
        // Aynı turda tekrar yanıt sayılmaz.
        vm.RespondPositionCommand.Execute(null);

        // 20 turu tek tek ilerlet: mekanizma çökmeden çalışmalı, sayaçlar tutarlı kalmalı.
        for (var i = 0; i < DualNBackViewModel.TrialCount + 5; i++)
        {
            if (!vm.IsActive) break;
            vm.Tick();
            if (!vm.IsActive) break;
            if (Random.Shared.Next(2) == 0) vm.RespondPositionCommand.Execute(null);
            if (Random.Shared.Next(2) == 0) vm.RespondLetterCommand.Execute(null);
        }

        Assert.False(vm.IsActive); // deneme sayısı dolunca oturum kapanır
        Assert.Contains("Doğru:", vm.Feedback, StringComparison.Ordinal);
        // Her turda en fazla 2 karar; eşleşmesiz cevapsız turlar sayılmaz (doğru ret).
        Assert.InRange(vm.Hits + vm.FalseAlarms + vm.Misses, 0, DualNBackViewModel.TrialCount * 2);
    }

    [Fact]
    public async Task NBack_SessionCompleted_AutoLogsMemoryMinutes()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var gym = new MindGymViewModel(entities);
        await gym.LoadAsync();

        // VM zaten oturum sonunu kendisi günlüğe yazar; ek abonelik yok.
        gym.NBack.Start();
        gym.NBack.Stop();

        var row = Assert.Single(await entities.QueryAsync("SELECT * FROM brain_training_logs;"));
        Assert.Equal("memory", row.Text("category"));
        Assert.True(row.Number("minutes") >= 1);
        // Özetler tazelenmiş olmalı.
        Assert.True(gym.TodayMinutes >= 1);
    }

    [Fact]
    public void MathDrill_Questions_AlwaysHaveTrueAnswers()
    {
        for (var level = 1; level <= 3; level++)
        {
            for (var i = 0; i < 200; i++)
            {
                var q = MathDrillViewModel.BuildQuestion(level);
                Assert.False(string.IsNullOrWhiteSpace(q.Prompt));
                // Prompt içindeki işlem sonucu ile cevap her zaman tutarlı (yüzde önce kontrol edilir).
                var percent = System.Text.RegularExpressions.Regex.Match(q.Prompt, @"%(\d+) × (\d+)");
                if (percent.Success)
                {
                    Assert.Equal(int.Parse(percent.Groups[2].Value) * int.Parse(percent.Groups[1].Value) / 100, q.Answer);
                }
                else if (q.Prompt.Contains('+', StringComparison.Ordinal))
                {
                    var parts = q.Prompt.Replace("= ?", "").Split('+');
                    Assert.Equal(int.Parse(parts[0]) + int.Parse(parts[1]), q.Answer);
                }
                else if (q.Prompt.Contains('×', StringComparison.Ordinal))
                {
                    var parts = q.Prompt.Replace("= ?", "").Split('×');
                    Assert.Equal(int.Parse(parts[0]) * int.Parse(parts[1]), q.Answer);
                }
                else if (q.Prompt.Contains('−', StringComparison.Ordinal))
                {
                    var parts = q.Prompt.Replace("= ?", "").Split('−');
                    Assert.Equal(int.Parse(parts[0]) - int.Parse(parts[1]), q.Answer);
                }
                else
                {
                    // Yüzde sorusu: "%P × N = ?"
                    var match = System.Text.RegularExpressions.Regex.Match(
                        q.Prompt, @"%(\d+) × (\d+)");
                    Assert.True(match.Success);
                    Assert.Equal(int.Parse(match.Groups[2].Value) * int.Parse(match.Groups[1].Value) / 100, q.Answer);
                }
            }
        }
    }

    [Fact]
    public async Task MathDrill_Session_ScoresAndAutoLogs()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var gym = new MindGymViewModel(entities);
        await gym.LoadAsync();

        gym.MathDrill.Level = "1";
        gym.MathDrill.StartCommand.Execute(null);
        Assert.True(gym.MathDrill.IsActive);

        // 10 soruyu cevapla: yarı doğru, yarı yanlış.
        for (var i = 0; i < MathDrillViewModel.QuestionCount; i++)
        {
            var question = gym.MathDrill.CurrentQuestion!;
            gym.MathDrill.AnswerInput = i % 2 == 0
                ? question.Answer.ToString()
                : (question.Answer + 1).ToString();
            gym.MathDrill.SubmitCommand.Execute(null);
        }

        Assert.False(gym.MathDrill.IsActive);
        Assert.Equal(5, gym.MathDrill.Score);
        Assert.Contains("5/10", gym.MathDrill.Feedback, StringComparison.Ordinal);
        var row = Assert.Single(await entities.QueryAsync("SELECT * FROM brain_training_logs;"));
        Assert.Equal("math", row.Text("category"));
        Assert.True(gym.TodayMinutes >= 1);
    }

    [Fact]
    public async Task MathDrill_Cancel_DoesNotLog()
    {
        using var temp = new TempDatabase();
        var entities = await InitAsync(temp);
        var gym = new MindGymViewModel(entities);
        await gym.LoadAsync();

        gym.MathDrill.StartCommand.Execute(null);
        gym.MathDrill.CancelCommand.Execute(null);
        Assert.False(gym.MathDrill.IsActive);
        Assert.Empty(await entities.QueryAsync("SELECT * FROM brain_training_logs;"));
    }
}
