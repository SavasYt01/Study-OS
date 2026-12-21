using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>Faz 6: ayarlar merkezi — AI sağlayıcı ve kaynak anahtar yönetimi.</summary>
public sealed class SettingsAiSectionTests : IDisposable
{
    private readonly TempDatabase _temp = new();

    public void Dispose() => _temp.Dispose();

    private async Task<SettingsViewModel> CreateAsync()
    {
        await DatabaseInitializer.InitializeAsync(_temp.DatabasePath, _temp.BackupDirectory);
        var repo = new EntityRepository(_temp.Context);
        var profiles = new StudentProfileRepository(_temp.Context);
        return new SettingsViewModel(
            profiles, new BackupService(_temp.Context), repository: repo);
    }

    [Fact]
    public async Task SaveAiSettings_PersistsProviderAndEncryptedKey()
    {
        var settings = await CreateAsync();
        await settings.LoadAsync();

        settings.AiProvider = "Yerel AI (Ollama)";
        settings.OllamaEndpoint = "http://localhost:11434";
        settings.OllamaModel = "llama3.2:3b";
        settings.NewApiKey = "sk-gizli-anahtar-123";
        await settings.SaveAiSettingsCommand.ExecuteAsync(null);
        Assert.Null(settings.ErrorMessage);

        var repo = new EntityRepository(_temp.Context);
        var provider = await AiSettingsStore.GetAsync(repo, AiSettingsStore.ProviderKey);
        var endpoint = await AiSettingsStore.GetAsync(repo, AiSettingsStore.OllamaEndpointKey);
        var keyEnc = await AiSettingsStore.GetAsync(repo, AiSettingsStore.ExternalKeyEncKey);

        Assert.Equal(OllamaTutorProvider.KindName, provider);
        Assert.Equal("http://localhost:11434", endpoint);
        Assert.NotEqual("sk-gizli-anahtar-123", keyEnc);
        Assert.DoesNotContain("sk-gizli", keyEnc);
        Assert.Equal("sk-gizli-anahtar-123", AiSettingsStore.Unprotect(keyEnc));
        Assert.Empty(settings.NewApiKey);
        Assert.Contains("şifreli", settings.ApiKeyStatus);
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
