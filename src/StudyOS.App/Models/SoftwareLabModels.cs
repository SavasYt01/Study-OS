namespace StudyOS.App.Models;

public sealed record LabModuleDefinition(
    string Key,
    string Title,
    string Category,
    string SummaryTr,
    string AnalogyTr,
    string TimeComplexity,
    string SpaceComplexity,
    string CSharpCode,
    string PracticePrompt,
    string PracticeHint,
    string QuizQuestion,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    string CorrectOption,
    string QuizExplanation,
    bool SupportsCustomTarget = false)
{
    public string LanguageLabel => "C# (gelecekte Python / Java genişletmesine açık)";
}

public sealed record AlgorithmStep(
    int Index,
    string Action,
    string Description,
    IReadOnlyList<int> Values,
    IReadOnlyList<int> HighlightedIndices,
    IReadOnlyList<int> SortedIndices,
    IReadOnlyList<string>? NodeLabels = null,
    int? FoundIndex = null,
    string? PointerNote = null);

public sealed record LabVisualCell(
    int Index,
    string Label,
    double BarHeight,
    string StateKind,
    string SubLabel);

public sealed record LabModuleSummary(
    LabModuleDefinition Definition,
    int CurrentStep,
    bool Completed,
    int CorrectAttempts,
    int TotalAttempts)
{
    public string Title => Definition.Title;
    public string Category => Definition.Category;
    public string StatusLabel => Completed ? "Tamamlandı" : CurrentStep > 0 ? "Devam ediyor" : "Başlanmadı";
}
