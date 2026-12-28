using System;
using System.IO;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Services.Integration;
using StudyOS.App.ViewModels;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// P28 — Billy AI: yerel (Ollama) uç nokta allowlist'i (loopback zorunluluğu),
/// fabrika düzeyinde reddedilen uzak uç nokta ve kurulum rehberinin görünümde
/// hazır bulundurulması.
/// </summary>
public sealed class Phase28AiGuardTests
{
    // ---- ForLocalProvider: kabul ----

    [Theory]
    [InlineData("http://localhost:11434")]
    [InlineData("https://localhost:8443")]
    [InlineData("http://127.0.0.1:11434")]
    [InlineData("http://[::1]:11434")]
    [InlineData("http://localhost:11434/")]
    public void ForLocalProvider_AcceptsLoopbackEndpoints(string endpoint)
    {
        var result = AiEndpointGuard.ForLocalProvider(endpoint, "http://localhost:11434", "Ollama");

        Assert.Equal(endpoint.TrimEnd('/'), result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ForLocalProvider_EmptyFallsBackToDefault(string? endpoint)
    {
        var result = AiEndpointGuard.ForLocalProvider(endpoint, "http://localhost:11434", "Ollama");

        Assert.Equal("http://localhost:11434", result);
    }

    // ---- ForLocalProvider: red ----

    [Theory]
    [InlineData("http://evil.example")]
    [InlineData("https://api.openai.com/v1")]
    [InlineData("http://192.168.1.10:11434")]
    [InlineData("ftp://localhost:21")]
    public void ForLocalProvider_RejectsRemoteOrForeignScheme(string endpoint)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => AiEndpointGuard.ForLocalProvider(endpoint, "http://localhost:11434", "Ollama"));

        Assert.Contains("Ollama", exception.Message, StringComparison.Ordinal);
        Assert.Contains("Harici sağlayıcı", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("notaurl")]
    [InlineData("/api/generate")]
    public void ForLocalProvider_RejectsNonAbsoluteUrls(string endpoint)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => AiEndpointGuard.ForLocalProvider(endpoint, "http://localhost:11434", "Ollama"));

        Assert.Contains("absolute URL", exception.Message, StringComparison.Ordinal);
    }

    // ---- Sağlayıcı ctor'ı ----

    [Fact]
    public void OllamaProvider_RejectsRemoteEndpointAtConstruction()
    {
        Assert.Throws<ArgumentException>(
            () => new OllamaTutorProvider(endpoint: "http://evil.example"));
    }

    [Fact]
    public void OllamaProvider_AcceptsDefaultAndLocalEndpoints()
    {
        Assert.NotNull(new OllamaTutorProvider());
        Assert.NotNull(new OllamaTutorProvider(endpoint: "http://127.0.0.1:11434"));
    }

    // ---- Fabrika: kayıtlı uzak uç nokta ----

    [Fact]
    public async Task Factory_RejectsStoredRemoteOllamaEndpoint()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);
        await AiSettingsStore.SetAsync(repository, AiSettingsStore.OllamaEndpointKey, "http://evil.example");

        await Assert.ThrowsAsync<ArgumentException>(
            () => AiTutorProviderFactory.CreateAsync(repository, OllamaTutorProvider.KindName));
    }

    [Fact]
    public async Task Factory_DefaultsToLocalProviderWhenNoEndpointStored()
    {
        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        var provider = await AiTutorProviderFactory.CreateAsync(repository, OllamaTutorProvider.KindName);

        Assert.IsType<OllamaTutorProvider>(provider);
    }

    // ---- Billy VM: rehber görünürlüğü ----

    [Fact]
    public void AiTutorViewModel_IsOllamaSelected_FollowsProviderChoice()
    {
        using var temp = new TempDatabase();
        var repository = new EntityRepository(temp.Context);
        var viewModel = new AiTutorViewModel(repository);

        Assert.False(viewModel.IsOllamaSelected);

        viewModel.SelectedProvider = "Yerel AI (Ollama)";
        Assert.True(viewModel.IsOllamaSelected);

        viewModel.SelectedProvider = "Çevrimdışı öğretmen";
        Assert.False(viewModel.IsOllamaSelected);
    }

    // ---- Statik görünüm sözleşmesi ----

    [Fact]
    public void AiTutorView_HasOllamaSetupGuideWithAutomationIds()
    {
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "AiTutorView.xaml"));

        Assert.Contains("AutomationId=\"OllamaGuide\"", xaml);
        Assert.Contains("AutomationId=\"OllamaGuideStep1\"", xaml);
        Assert.Contains("AutomationId=\"OllamaGuideStep4\"", xaml);
        Assert.Contains("AutomationId=\"OllamaGuidePrivacyNote\"", xaml);
        Assert.Contains("Binding IsOllamaSelected", xaml);
        Assert.Contains("ollama.com", xaml);
        Assert.Contains("localhost:11434", xaml);
    }

    [Fact]
    public void BillyView_HasOllamaSetupGuideWithAutomationIds()
    {
        // Ana Billy sayfası BillyView'dır ("ai" anahtarı); rehber burada da bulunmalı.
        var xaml = File.ReadAllText(TestPaths.AppFile("Views", "BillyView.xaml"));

        Assert.Contains("AutomationId=\"OllamaGuide\"", xaml);
        Assert.Contains("AutomationId=\"OllamaGuideStep1\"", xaml);
        Assert.Contains("AutomationId=\"OllamaGuideStep4\"", xaml);
        Assert.Contains("AutomationId=\"OllamaGuidePrivacyNote\"", xaml);
        Assert.Contains("Binding IsOllamaSelected", xaml);
        Assert.Contains("ollama.com", xaml);
        Assert.Contains("localhost:11434", xaml);
    }
}
