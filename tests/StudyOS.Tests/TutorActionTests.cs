using System;
using System.Linq;
using StudyOS.App.Services.Learning.Tutor;
using Xunit;

namespace StudyOS.Tests;

/// <summary>
/// AI uygulama işlemi protokolü: JSON ayrıştırma, beyaz liste ve
/// prompt'ta işlem şeması + tarih bulunması.
/// </summary>
public sealed class TutorActionTests
{
    [Fact]
    public void TryParse_ReadsWhitelistedActions()
    {
        var raw = """
        {"answer":"Yarın tekrar edelim","actions":[
            {"type":"add_task","title":"Matematik tekrarı","due":"2026-12-31","minutes":45},
            {"type":"add_plan_block","title":"Deneme çöz","minutes":90},
            {"type":"add_word","title":"journey","translation":"yolculuk"},
            {"type":"add_memory_note","title":"Negatif sayılarda zorlanıyor"}
        ]}
        """;

        var parsed = TutorResponseParser.TryParse(raw);

        Assert.NotNull(parsed);
        // Üst sınır 3 işlem: dördüncü eylem bu turda düşer (yine de beyaz liste).
        Assert.Equal(3, parsed!.Actions.Count);
        Assert.Equal(TutorAction.TypeAddTask, parsed.Actions[0].Type);
        Assert.Equal("2026-12-31", parsed.Actions[0].DueDate);
        Assert.Equal(45, parsed.Actions[0].Minutes);
        Assert.Equal(TutorAction.TypeAddPlanBlock, parsed.Actions[1].Type);
        Assert.Equal(TutorAction.TypeAddWord, parsed.Actions[2].Type);
        Assert.Equal("yolculuk", parsed.Actions[2].Translation);
        Assert.All(parsed.Actions, a => Assert.True(TutorAction.IsSupportedType(a.Type)));
    }

    [Fact]
    public void TryParse_SkipsUnknownTypeEmptyTitleAndOversizedList()
    {
        var raw = """
        {"answer":"ok","actions":[
            {"type":"delete_everything","title":"hepsini sil"},
            {"type":"add_task","title":"   "},
            {"type":"add_task","title":"1"},
            {"type":"add_task","title":"2"},
            {"type":"add_task","title":"3"},
            {"type":"add_task","title":"4"}
        ]}
        """;

        var parsed = TutorResponseParser.TryParse(raw);

        Assert.NotNull(parsed);
        // Bilinmeyen tip ve boş başlık atlanır; üst sınır 3 işlem.
        Assert.Equal(3, parsed!.Actions.Count);
        Assert.Equal(new[] { "1", "2", "3" }, parsed.Actions.Select(a => a.Title).ToArray());
        Assert.All(parsed.Actions, a => Assert.True(TutorAction.IsSupportedType(a.Type)));
    }

    [Fact]
    public void TryParse_WithoutActions_ReturnsEmptyActionList()
    {
        var parsed = TutorResponseParser.TryParse("""{"answer":"kısa yanıt"}""");

        Assert.NotNull(parsed);
        Assert.Empty(parsed!.Actions);
    }

    [Fact]
    public void TryParse_WithMalformedActions_KeepsAnswerAndDropsActions()
    {
        var parsed = TutorResponseParser.TryParse(
            """{"answer":"yanıt","actions":"bozuk"}""");

        Assert.NotNull(parsed);
        Assert.Equal("yanıt", parsed!.Answer);
        Assert.Empty(parsed.Actions);
    }

    [Fact]
    public void StructuredTutorFields_LegacyCtor_HasNoActions()
    {
        var fields = new StructuredTutorFields("a", null, null, "continue", "medium");

        Assert.Empty(fields.Actions);
    }

    [Fact]
    public void SystemPrompt_IncludesDateAndActionSchema_OnlyWhenAllowed()
    {
        var today = new DateTime(2026, 12, 30);
        var withActions = TutorPromptBuilder.BuildSystemPrompt(
            "bağlam", TutorRequest.ModeChat, skillText: null, today: today, allowActions: true);
        var withoutActions = TutorPromptBuilder.BuildSystemPrompt(
            "bağlam", TutorRequest.ModeChat, skillText: null, today: today, allowActions: false);

        Assert.Contains("BUGÜN: 2026-12-30", withActions, StringComparison.Ordinal);
        Assert.Contains("add_plan_block", withActions, StringComparison.Ordinal);
        Assert.Contains("\"actions\"", withActions, StringComparison.Ordinal);

        Assert.Contains("BUGÜN: 2026-12-30", withoutActions, StringComparison.Ordinal);
        Assert.DoesNotContain("UYGULAMA İŞLEMLERİ", withoutActions, StringComparison.Ordinal);
    }
}
