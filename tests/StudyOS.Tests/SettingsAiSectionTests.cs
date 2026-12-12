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
    public async Task SaveYouTubeApiKey_StoresAndClearsInput()
    {
        var settings = await CreateAsync();
        await settings.LoadAsync();

        settings.NewYouTubeApiKey = "yt-key-789";
        await settings.SaveYouTubeApiKeyCommand.ExecuteAsync(null);

        var repo = new EntityRepository(_temp.Context);
        Assert.Equal("yt-key-789", await AiSettingsStore.GetAsync(repo, "youtube_api_key"));
        Assert.Empty(settings.NewYouTubeApiKey);

        settings.NewYouTubeApiKey = "";
        await settings.SaveYouTubeApiKeyCommand.ExecuteAsync(null);
        Assert.Equal("", await AiSettingsStore.GetAsync(repo, "youtube_api_key"));
    }
}
