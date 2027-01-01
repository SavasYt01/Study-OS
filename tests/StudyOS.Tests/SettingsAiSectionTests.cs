using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Faz 6: ayarlar merkezi — AI sağlayıcı ve kaynak anahtar yönetimi.</summary>
public sealed class SettingsAiSectionTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public void Dispose() => _temp.Dispose();

    private async Task<SettingsViewModel> CreateAsync(
        Func<string, Task<IAiTutorProvider>>? providerFactory = null)
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var profiles = new StudentProfileRepository(_temp.Context);
        return new SettingsViewModel(
            profiles, new BackupService(_temp.Context), repository: repo,
            providerFactory: providerFactory);
    }

    /// <summary>Bağlantı testi için ağ çağrısı yapmayan sahte sağlayıcı.</summary>
    private sealed class FakeAvailableProvider : IAiTutorProvider
    {
        public string Kind => GroqTutorProvider.KindName;

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult((true, "sahte sağlayıcı hazır"));

        public Task<string> AnswerAsync(
            string question, StudentContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult("bağlı");
    }

    [Fact]
    public async Task SaveMultiCloudAi_PersistsProviderAndEncryptedGroqKey()
    {
        var settings = await CreateAsync();
        await settings.LoadAsync();

        settings.AiProvider = "Groq";
        settings.GroqModel = "openai/gpt-oss-120b";
        settings.NewGroqApiKey = "gsk-gizli-anahtar-123";
        await settings.SaveMultiCloudAiSettingsCommand.ExecuteAsync(null);
        Assert.Null(settings.ErrorMessage);

        var repo = new EntityRepository(_temp.Context);
        var provider = await AiSettingsStore.GetAsync(repo, AiSettingsStore.ProviderKey);
        var model = await AiSettingsStore.GetAsync(repo, AiSettingsStore.GroqModelKey);
        var keyEnc = await AiSettingsStore.GetAsync(repo, AiSettingsStore.GroqKeyEncKey);

        Assert.Equal(GroqTutorProvider.KindName, provider);
        Assert.Equal("openai/gpt-oss-120b", model);
        Assert.NotEqual("gsk-gizli-anahtar-123", keyEnc);
        Assert.DoesNotContain("gsk-gizli", keyEnc);
        Assert.Equal("gsk-gizli-anahtar-123", AiSettingsStore.Unprotect(keyEnc));
        Assert.Empty(settings.NewGroqApiKey);
        Assert.Contains("şifreli", settings.GroqKeyStatus);
    }

    /// <summary>
    /// "API anahtarı alınmıyor" regresyonu: Gemini gizlilik onayı yokken tüm
    /// kayıt iptal ediliyordu; girilen anahtar artık onaydan bağımsız olarak
    /// şifrelenip saklanır.
    /// </summary>
    [Fact]
    public async Task SaveMultiCloudAi_WithoutGeminiConsent_StillSavesTypedKeys()
    {
        var settings = await CreateAsync();
        await settings.LoadAsync();

        settings.AiProvider = "Gemini";
        settings.SecondaryProvider = "Gemini";
        settings.FailoverEnabled = true; // onaysız failover → kayıt engellenir
        settings.NewGroqApiKey = "gsk-kaybolmasin-777";
        settings.NewGeminiApiKey = "AIza-kaybolmasin-888";
        await settings.SaveMultiCloudAiSettingsCommand.ExecuteAsync(null);

        Assert.NotNull(settings.ErrorMessage);

        var repo = new EntityRepository(_temp.Context);
        Assert.Equal("gsk-kaybolmasin-777",
            AiSettingsStore.Unprotect(await AiSettingsStore.GetAsync(repo, AiSettingsStore.GroqKeyEncKey)));
        Assert.Equal("AIza-kaybolmasin-888",
            AiSettingsStore.Unprotect(await AiSettingsStore.GetAsync(repo, AiSettingsStore.GeminiKeyEncKey)));
        // Onay yoksa sağlayıcı seçimi gerçekten etkinleştirilmez.
        Assert.NotEqual(GeminiTutorProvider.KindName,
            await AiSettingsStore.GetAsync(repo, AiSettingsStore.ProviderKey));
    }

    /// <summary>"Bağlantıyı test et" girilen (kaydedilmemiş) anahtarı önce saklar.</summary>
    [Fact]
    public async Task TestGroqConnection_SavesTypedKeyBeforeChecking()
    {
        var settings = await CreateAsync(_ => Task.FromResult<IAiTutorProvider>(new FakeAvailableProvider()));
        await settings.LoadAsync();

        settings.NewGroqApiKey = "gsk-test-önce-kaydet-999";
        await settings.TestGroqConnectionCommand.ExecuteAsync(null);

        var repo = new EntityRepository(_temp.Context);
        Assert.Equal("gsk-test-önce-kaydet-999",
            AiSettingsStore.Unprotect(await AiSettingsStore.GetAsync(repo, AiSettingsStore.GroqKeyEncKey)));
        Assert.Empty(settings.NewGroqApiKey);
        Assert.Contains("Bağlantı başarılı", settings.GroqKeyStatus);
        Assert.Null(settings.ErrorMessage);
    }

    [Fact]
    public async Task LoadCore_RestoresProviderSelection_WithoutExposingKey()
    {
        var settings = await CreateAsync();
        await settings.LoadAsync();

        settings.AiProvider = "Harici sağlayıcı";
        settings.ExternalEndpoint = "https://api.openai.com/v1";
        settings.NewApiKey = "sk-kalici-456";
        await settings.SaveAiSettingsCommand.ExecuteAsync(null);

        var fresh = await CreateAsync();
        await fresh.LoadAsync();

        Assert.Equal("Harici sağlayıcı", fresh.AiProvider);
        Assert.Equal("https://api.openai.com/v1", fresh.ExternalEndpoint);
        Assert.Contains("şifreli kayıtlı", fresh.ApiKeyStatus);
        Assert.DoesNotContain("sk-kalici-456", fresh.ApiKeyStatus);
    }

    [Fact]
    public async Task SaveYouTubeApiKey_StoresEncryptedAndMigratesLegacyValue()
    {
        var settings = await CreateAsync();
        await settings.LoadAsync();

        settings.NewYouTubeApiKey = "yt-key-789";
        await settings.SaveYouTubeApiKeyCommand.ExecuteAsync(null);

        var repo = new EntityRepository(_temp.Context);
        var encrypted = await AiSettingsStore.GetAsync(repo, AiSettingsStore.YouTubeApiKeyEncKey);
        Assert.NotEqual("yt-key-789", encrypted);
        Assert.Equal("yt-key-789", AiSettingsStore.Unprotect(encrypted));
        Assert.Equal("", await AiSettingsStore.GetAsync(repo, AiSettingsStore.LegacyYouTubeApiKeyKey));
        Assert.Empty(settings.NewYouTubeApiKey);

        settings.NewYouTubeApiKey = "";
        await settings.SaveYouTubeApiKeyCommand.ExecuteAsync(null);
        Assert.Equal("", await AiSettingsStore.GetAsync(repo, AiSettingsStore.YouTubeApiKeyEncKey));
        Assert.Equal("", await AiSettingsStore.GetAsync(repo, AiSettingsStore.LegacyYouTubeApiKeyKey));

        await AiSettingsStore.SetAsync(repo, AiSettingsStore.LegacyYouTubeApiKeyKey, "legacy-yt-key");
        Assert.Equal("legacy-yt-key", await AiSettingsStore.GetYouTubeApiKeyAsync(repo));
        Assert.Equal("", await AiSettingsStore.GetAsync(repo, AiSettingsStore.LegacyYouTubeApiKeyKey));
        Assert.Equal("legacy-yt-key", AiSettingsStore.Unprotect(
            await AiSettingsStore.GetAsync(repo, AiSettingsStore.YouTubeApiKeyEncKey)));
    }

    [Fact]
    public async Task GetYouTubeApiKey_UndecryptableEncryptedValue_ThrowsWithoutOverwriting()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        // Geçerli base64 ama bu kullanıcıya ait olmayan/bozuk DPAPI blob'u.
        var garbage = Convert.ToBase64String(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
        await AiSettingsStore.SetAsync(repo, AiSettingsStore.YouTubeApiKeyEncKey, garbage);
        await AiSettingsStore.SetAsync(repo, AiSettingsStore.LegacyYouTubeApiKeyKey, "legacy-korunsun");

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => AiSettingsStore.GetYouTubeApiKeyAsync(repo));

        // Sessiz "anahtar yok" davranışı veya legacy ile üzerine yazma olmasın.
        Assert.Equal("legacy-korunsun",
            await AiSettingsStore.GetAsync(repo, AiSettingsStore.LegacyYouTubeApiKeyKey));
        Assert.Equal(garbage,
            await AiSettingsStore.GetAsync(repo, AiSettingsStore.YouTubeApiKeyEncKey));
    }

    [Fact]
    public async Task LoadCore_UndecryptableYouTubeKey_ShowsReadableStatus()
    {
        var settings = await CreateAsync();
        var repo = new EntityRepository(_temp.Context);
        var garbage = Convert.ToBase64String(new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 });
        await AiSettingsStore.SetAsync(repo, AiSettingsStore.YouTubeApiKeyEncKey, garbage);

        await settings.LoadAsync();

        Assert.Contains("çözülemedi", settings.ApiKeyStatus);
    }
}
