namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>Modelle paylaşılacak bir sohbet turu. Rol: "user" veya "assistant".</summary>
public sealed record ChatTurn(string Role, string Content)
{
    public static ChatTurn User(string content) => new("user", content);
    public static ChatTurn Assistant(string content) => new("assistant", content);
}

/// <summary>
/// Faz 18-A — Öğretmen orkestratörüne giden yapılandırılmış istek.
/// Tüm alanlar servis katmanında hazırlanır; ViewModel yalnızca UI durumu taşır.
/// </summary>
public enum LocalTeacherIntent
{
    Chat,
    ExplainTopic,
    ShowExample,
    CreateMiniQuiz,
    EvaluateAnswer,
    // Faz 32: ders ekranındaki hızlı aksiyonlar (Billy paneli).
    SimplifyTopic,
    CreateExercise
}

/// <summary>Çevrimdışı deterministik öğretmen için yapılandırılmış istek bağlamı.</summary>
public sealed record LocalTeacherContext(
    string UserMessage,
    string? TopicKey,
    TeachingStep? ActiveStep,
    long? TeachingSessionId,
    LocalTeacherIntent Intent);

public sealed record TutorRequest(
    string UserMessage,
    string Mode,
    string PreferredProvider,
    StudentContext Student,
    string? TopicKey = null,
    long? SessionId = null,
    TeachingStep? ActiveStep = null,
    LocalTeacherIntent Intent = LocalTeacherIntent.Chat,
    long? TeachingSessionId = null,
    string? Screen = null)
{
    public const string ModeChat = "chat";
    public const string ModeGuided = "guided";
    public const string ModeReview = "review";

    /// <summary>Billy her yerde: isteğin gönderildiği ekran (ekran bağlamı önceliği).</summary>
    public const string ScreenAi = "ai";
    public const string ScreenLearning = "learning";
    public const string ScreenEnglish = "english";
    public const string ScreenSoftware = "software";
    public const string ScreenPlan = "plan";
}

/// <summary>
/// Öğretmenin yapılandırılmış yanıtı. <see cref="ProviderKind"/> hangi katmanın
/// yanıtladığını dürüstçe bildirir ("offline" = kural tabanlı rehber, LLM değil).
/// </summary>
public sealed record TutorResponse(
    string Text,
    string ProviderKind,
    long SessionId,
    string ContextSummary,
    string? FallbackReason = null,
    string? Model = null,
    string? FollowUp = null,
    string? Misconception = null,
    string NextAction = "continue",
    string ConfidenceLabel = "medium",
    IReadOnlyList<string>? AppliedActions = null)
{
    public bool IsRuleBased => ProviderKind == "offline";
    public string ProviderLabel => ProviderKind switch
    {
        "ollama" => "[Yerel AI]",
        "external" => "[Harici AI]",
        "groq" => string.IsNullOrWhiteSpace(Model) ? "[Groq]" : $"[Groq · {Model}]",
        "gemini" => string.IsNullOrWhiteSpace(Model) ? "[Gemini]" : $"[Gemini · {Model}]",
        _ => "[Çevrimdışı kural tabanlı]"
    };
}

/// <summary>Rehberli ders adımı için LLM zenginleştirmesi (isteğe bağlı).</summary>
public sealed record TutorStepEnrichment(string Text, string ProviderKind, string? Model);

/// <summary>
/// Faz 21 (P21-03) — çözüm koçu için LLM yönlendirmesi. Yalnızca sıradaki
/// ara adımın ipucunu taşır; çözüm metni veya cevap içermez (içeriyorsa
/// servis katmanında reddedilir).
/// </summary>
public sealed record TutorExerciseCoach(string Hint, string ProviderKind, string? Model);

/// <summary>
/// Serbest cevap için koçluk geri bildirimi. Kesin doğruluk kararı VERMEZ;
/// deterministik değerlendirme korunur, bu sınıf yalnızca açıklama/ipucu taşır.
/// </summary>
public sealed record TutorAnswerReview(
    string Explanation,
    string ProviderKind,
    string? FollowUp = null,
    string? Misconception = null,
    string NextAction = "retry",
    string ConfidenceLabel = "low");

/// <summary>
/// Modelin isteyebileceği, izin verilen uygulama işlemi (eylem).
/// Yalnız beyaz liste tipleri vardır; doğrulama ve yürütme
/// <see cref="TutorActionExecutor"/>'dadır. Yıkıcı işlem (silme) yoktur.
/// </summary>
public sealed record TutorAction(
    string Type,
    string Title,
    string? DueDate = null,
    int? Minutes = null,
    string? Detail = null,
    string? Translation = null)
{
    public const string TypeAddTask = "add_task";
    public const string TypeAddPlanBlock = "add_plan_block";
    public const string TypeAddMemoryNote = "add_memory_note";
    public const string TypeAddWord = "add_word";

    public static bool IsSupportedType(string? type) => type is
        TypeAddTask or TypeAddPlanBlock or TypeAddMemoryNote or TypeAddWord;
}

/// <summary>Modelin yapılandırılmış (JSON) çıktısından ayrıştırılan alanlar.</summary>
public sealed record StructuredTutorFields(
    string? Answer,
    string? FollowUp,
    string? Misconception,
    string NextAction,
    string ConfidenceLabel,
    IReadOnlyList<TutorAction> Actions)
{
    public StructuredTutorFields(
        string? Answer, string? FollowUp, string? Misconception,
        string NextAction, string ConfidenceLabel)
        : this(Answer, FollowUp, Misconception, NextAction, ConfidenceLabel, [])
    {
    }
}

/// <summary>Soğuk (kalıcı) sohbet oturumu bilgisi.</summary>
public sealed record TutorChatSession(
    long Id,
    string SessionKey,
    string? TopicKey,
    string Mode,
    string Status,
    string ProviderPreference,
    string StartedAt);

/// <summary>Öğrenci hafızası notu (kaynağı zorunlu).</summary>
public sealed record MemoryNote(
    long Id,
    string NoteType,
    string? TopicKey,
    string Text,
    string SourceType,
    string SourceRef,
    string CreatedAt);
