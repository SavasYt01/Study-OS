using System;
using System.IO;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Yerel (Ollama) AI sağlayıcısı kaldırıldı: aktif seçenek yok, kurulum
/// rehberi kaldırıldı, eski "ollama" tercihi güvenli biçimde çevrimdışıya
/// çevrilir (sahte LLM etiketi üretilmez). Ayrıca kalan resmî uç noktası
/// koruması (`ForOfficialProvider`) korunur.
/// </summary>
public sealed class Phase28AiGuardTests
{
    private const string LegacyOllamaKind = "ollama";

    [Fact]
    public void AiProviderPreference_IsSupportedKind_RejectsOllama()
    {
        Assert.False(AiProviderPreference.IsSupportedKind(LegacyOllamaKind));
        Assert.True(AiProviderPreference.IsSupportedKind(OfflineTutorProvider.KindName));
        Assert.True(AiProviderPreference.IsSupportedKind(GroqTutorProvider.KindName));
        Assert.True(AiProviderPreference.IsSupportedKind(GeminiTutorProvider.KindName));
    }

    [Fact]
    public async Task ResolvePreferredKind_LegacyOllamaSetting_FallsBackToOffline()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await AiSettingsStore.SetAsync(repository, AiSettingsStore.ProviderKey, LegacyOllamaKind);

        var kind = await AiProviderPreference.ResolvePreferredKindAsync(repository);

        // Groq anahtarı yoksa dürüst çevrimdışı; Ollama'ya düşülmez.
        Assert.Equal(OfflineTutorProvider.KindName, kind);
    }

    [Fact]
    public async Task Factory_LegacyOllamaKind_CreatesOfflineProvider()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        var provider = await AiTutorProviderFactory.CreateAsync(repository, LegacyOllamaKind);

        Assert.IsType<OfflineTutorProvider>(provider);
    }

    [Fact]
    public void AiTutorViewModel_ProviderOptions_DoNotIncludeOllama()
    {
        using var temp = new TempDatabase();
        var repository = new EntityRepository(temp.Context);
        var viewModel = new AiTutorViewModel(repository);

        Assert.DoesNotContain(viewModel.ProviderOptions, option =>
            option.Contains("Ollama", StringComparison.OrdinalIgnoreCase));
        Assert.Contains("Groq", viewModel.ProviderOptions);
        Assert.Contains("Gemini", viewModel.ProviderOptions);
        Assert.Contains("Çevrimdışı öğretmen", viewModel.ProviderOptions);
    }

    [Fact]
    public void SettingsViewModel_AiProviderOptions_DoNotIncludeOllama()
    {
        using var temp = new TempDatabase();
        var settings = new SettingsViewModel(
            new StudentProfileRepository(temp.Context),
            new BackupService(temp.Context));

        Assert.DoesNotContain(settings.AiProviderOptions, option =>
            option.Contains("Ollama", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void AiTutorView_HasNoOllamaSetupGuide()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "AiTutorView.xaml"));

        Assert.DoesNotContain("OllamaGuide", xaml, StringComparison.Ordinal);
        Assert.DoesNotContain("IsOllamaSelected", xaml, StringComparison.Ordinal);
        Assert.DoesNotContain("ollama.com", xaml, StringComparison.Ordinal);
    }

    [Fact]
    public void BillyView_HasNoOllamaSetupGuide()
    {
        // Ana Billy sayfası BillyView'dır ("ai" anahtarı).
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "BillyView.xaml"));

        Assert.DoesNotContain("OllamaGuide", xaml, StringComparison.Ordinal);
        Assert.DoesNotContain("IsOllamaSelected", xaml, StringComparison.Ordinal);
        Assert.DoesNotContain("ollama.com", xaml, StringComparison.Ordinal);
    }

    // ---- Kalan uç noktası koruması: yalnız resmî HTTPS + varsayılan port ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("https://api.groq.com/openai/v1/")]
    public void ForOfficialProvider_AcceptsOfficialHttpsEndpoint(string? endpoint)
    {
        var result = AiEndpointGuard.ForOfficialProvider(
            endpoint, "https://api.groq.com/openai/v1", "Groq");

        Assert.Equal("https://api.groq.com/openai/v1", result);
    }

    [Theory]
    [InlineData("https://evil.example/v1")]
    [InlineData("https://api.groq.com:8443/openai/v1")]
    [InlineData("http://api.groq.com/openai/v1")]
    public void ForOfficialProvider_RejectsForeignHostPortOrScheme(string endpoint)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => AiEndpointGuard.ForOfficialProvider(endpoint, "https://api.groq.com/openai/v1", "Groq"));

        Assert.Contains("Groq", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ForOfficialProvider_RejectsNonAbsoluteUrl()
    {
        Assert.Throws<ArgumentException>(
            () => AiEndpointGuard.ForOfficialProvider("notaurl", "https://api.groq.com/openai/v1", "Groq"));
    }

    [Fact]
    public void GeminiEndpointGuard_RejectsForeignHost()
    {
        Assert.Throws<ArgumentException>(
            () => AiEndpointGuard.ForOfficialProvider(
                "https://api.openai.com/v1",
                "https://generativelanguage.googleapis.com/v1beta", "Gemini"));
    }
}
