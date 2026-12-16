using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Faz 6: AI öğretmen yanıt iptali ve kaynak arama bağlantısı.
/// Ağ isteği yapılmaz; YouTube anahtarı olmadan gerçek davranış (fallback) test edilir.
/// </summary>
public class AiTutorPhase6Tests : IDisposable
{
    private readonly TempDatabase _temp = new();
    private readonly EntityRepository _repository;

    public AiTutorPhase6Tests()
    {
        DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory).GetAwaiter().GetResult();
        _repository = new EntityRepository(_temp.Context);
    }

    public void Dispose() => _temp.Dispose();

    [Fact]
    public void CancelAskCommand_NotExecutable_WhenIdle()
    {
        var vm = new AiTutorViewModel(_repository);
        Assert.False(vm.IsBusy);
        Assert.False(vm.CancelAskCommand.CanExecute(null));
    }

    [Fact]
    public async Task AskAsync_VideoSearchWithoutApiKey_FallsBackToOfflineAnswer()
    {
        var vm = new AiTutorViewModel(_repository);
        vm.Prompt = "kesirler konusu videosu ara";

        await vm.AskAsync();

        // Anahtar yok: sahte sonuç üretilmez; neden açıkça bildirilir ve
        // normal (çevrimdışı) öğretmen yanıtı üretilir.
        Assert.True(vm.ErrorMessage is null, vm.ErrorMessage ?? "hata yok");
        Assert.NotNull(vm.FallbackNotice);
        Assert.Contains("API anahtarı", vm.FallbackNotice!);
        Assert.False(vm.IsBusy);

        var rows = await _repository.QueryAsync("SELECT context_key FROM ai_interactions;");
        Assert.Single(rows); // yalnızca çevrimdışı öğretmen yanıtı kaydedildi
        Assert.Equal("offline", rows[0].Text("context_key"));
    }

    [Fact]
    public async Task AskAsync_NormalQuestion_DoesNotTriggerVideoSearch()
    {
        var vm = new AiTutorViewModel(_repository);
        vm.Prompt = "tekrar ne zaman?";

        await vm.AskAsync();

        Assert.Null(vm.FallbackNotice);
        // Faz 18: etiket artık modun kural tabanlı olduğunu da açıkça söyler.
        Assert.Contains("[Çevrimdışı kural tabanlı]", vm.History[0]);
    }
}
