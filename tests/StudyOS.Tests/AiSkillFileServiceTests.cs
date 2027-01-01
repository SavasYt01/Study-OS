using System;
using System.IO;
using System.Threading.Tasks;
using StudyOS.App.Data;
using StudyOS.App.Models;
using StudyOS.App.Services;
using StudyOS.App.Services.Integration;
using StudyOS.App.Services.Learning;
using StudyOS.App.Services.Learning.Tutor;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// Groq/Gemini'nin ilk okuduğu öğretmen beceri dosyası (skill.md):
/// yoksa oluşturulur, düzenlenince yeni içerik kullanılır, okunamazsa
/// gömülü varsayılana dürüstçe düşülür ve sistem prompt'unun İLK bölümüdür.
/// </summary>
public sealed class AiSkillFileServiceTests : IDisposable
{
    private readonly string _dir = Path.Combine(
        Path.GetTempPath(), "StudyOS.SkillTests." + Guid.NewGuid().ToString("N"));
    private readonly string _path;

    public AiSkillFileServiceTests() => _path = Path.Combine(_dir, "skill.md");

    public void Dispose()
    {
        try { Directory.Delete(_dir, recursive: true); }
        catch (IOException) { /* geçici klasör zaten silinmiş olabilir */ }
        catch (UnauthorizedAccessException) { /* yok sayılır */ }
    }

    [Fact]
    public async Task LoadAsync_WhenFileMissing_CreatesDefaultFile()
    {
        var service = new AiSkillFileService(_path);

        var content = await service.LoadAsync();

        Assert.Equal(AiSkillFileService.DefaultContent, content);
        Assert.True(File.Exists(_path));
        var written = await File.ReadAllTextAsync(_path);
        Assert.Contains("Öğretmen", written, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LoadAsync_WhenFileEdited_ReturnsEditedContent()
    {
        Directory.CreateDirectory(_dir);
        await File.WriteAllTextAsync(_path, "Özel öğretmen kuralı: kısa yanıt ver.");
        var service = new AiSkillFileService(_path);

        var content = await service.LoadAsync();

        Assert.Equal("Özel öğretmen kuralı: kısa yanıt ver.", content);
    }

    [Fact]
    public async Task LoadAsync_WhenFileEmpty_FallsBackToDefault()
    {
        Directory.CreateDirectory(_dir);
        await File.WriteAllTextAsync(_path, "   \n  ");
        var service = new AiSkillFileService(_path);

        var content = await service.LoadAsync();

        Assert.Equal(AiSkillFileService.DefaultContent, content);
    }

    [Fact]
    public async Task LoadAsync_WhenPathUnreadable_FallsBackToDefaultWithoutThrowing()
    {
        // "Dosya" bir dizin: File.Exists true döner ama okuma başarısız olur.
        Directory.CreateDirectory(_path);
        var service = new AiSkillFileService(_path);

        var content = await service.LoadAsync();

        // İstek yine de gönderilir; içerik gömülü varsayılana düşer.
        Assert.Equal(AiSkillFileService.DefaultContent, content);
    }

    [Fact]
    public void BuildSystemPrompt_SkillIsTheFirstSection()
    {
        var prompt = TutorPromptBuilder.BuildSystemPrompt(
            "bağlam", TutorRequest.ModeGuided, "İLK OKUNACAK SKILL METNİ");

        Assert.StartsWith("İLK OKUNACAK SKILL METNİ", prompt, StringComparison.Ordinal);
        Assert.Contains("---", prompt, StringComparison.Ordinal);
        Assert.Contains("öğretmensin", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public void BuildSystemPrompt_WithoutSkill_KeepsBuiltInRulesFirst()
    {
        var prompt = TutorPromptBuilder.BuildSystemPrompt("bağlam", TutorRequest.ModeChat);

        Assert.StartsWith("Sen Study OS'ta çalışan", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Orchestrator_PutsSkillFileAtStartOfSystemPrompt()
    {
        Directory.CreateDirectory(_dir);
        await File.WriteAllTextAsync(_path, "SKILL-DOSYASI-BASLANGICI");
        var service = new AiSkillFileService(_path);

        using var temp = new TempDatabase();
        await DatabaseInitializer.InitializeAsync(temp.DatabasePath, temp.BackupDirectory);
        var repository = new EntityRepository(temp.Context);

        var capturing = new CapturingProvider();
        var manager = new AiProviderManager(_ => Task.FromResult<IAiTutorProvider>(capturing));
        var orchestrator = new TutorOrchestrator(
            repository, manager, new StudentContextService(repository),
            new EducationContentService(repository), new TeachingSessionService(repository),
            skill: service);

        var request = new TutorRequest(
            "merhaba", TutorRequest.ModeChat, GroqTutorProvider.KindName,
            new StudentContext(1, 1, 2, 3, ["Kesirler"], ["İşlem hatası"]),
            TopicKey: "tyt-mat-01");

        await orchestrator.AskAsync(request);

        Assert.NotNull(capturing.LastSystemPrompt);
        Assert.StartsWith("SKILL-DOSYASI-BASLANGICI", capturing.LastSystemPrompt,
            StringComparison.Ordinal);
    }

    private sealed class CapturingProvider : IAiTutorProvider, ITutorChatProvider
    {
        public string Kind => GroqTutorProvider.KindName;
        public string? LastSystemPrompt { get; private set; }

        public Task<(bool Available, string Message)> CheckAvailabilityAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult((true, "sahte hazır"));

        public Task<string> AnswerAsync(
            string question, StudentContext context, CancellationToken cancellationToken = default) =>
            Task.FromResult("yanıt");

        public Task<(string Text, string Model)> ChatAsync(
            string systemPrompt, IReadOnlyList<ChatTurn> turns, StudentContext context,
            CancellationToken cancellationToken = default)
        {
            LastSystemPrompt = systemPrompt;
            return Task.FromResult(("yanıt", "skill-test-model"));
        }
    }
}
