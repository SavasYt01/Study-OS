using StudyOS.App.Models;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>
/// Faz 18-A — Öğretmenin tek giriş noktası. Serbest sohbet, adım
/// zenginleştirmesi ve cevap koçluğu buradan yönetilir; oturum, bağlam,
/// sağlayıcı seçimi, kayıt ve fallback servis katmanındadır.
///
/// Sınırlar: kesin doğruluk/mastery kararı bu arayüzün dışına verilmez;
/// quiz doğruluğu deterministik TeachingSessionService'te kalır.
/// </summary>
public interface ITutorOrchestrator
{
    /// <summary>Çok turlu öğretmen sohbeti. Oturum yoksa oluşturur, bağlamı kurar, yanıtı kaydeder.</summary>
    Task<TutorResponse> AskAsync(TutorRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Rehberli ders adımını öğrencinin seviyesine göre yeniden anlatır.
    /// Quiz/cevap bekleyen adımlarda ve LLM kullanılamadığında null döner
    /// (deterministik adım metni korunur; sahte AI üretilmez).
    /// </summary>
    Task<TutorStepEnrichment?> EnrichStepAsync(
        string topicKey, TeachingStep step, string preferredProvider, CancellationToken cancellationToken = default);

    /// <summary>
    /// Serbest cevap için "neden yanlış / doğru yaklaşım / sonraki adım" koçluğu üretir.
    /// Quiz adımında ve LLM kullanılamadığında null döner — quiz kararına karışmaz.
    /// Dönen koçluk yalnızca açıklayıcıdır; kayıt/karar TeachingSessionService'tedir.
    /// </summary>
    Task<TutorAnswerReview?> ReviewAnswerAsync(
        string topicKey, TeachingStep step, string studentAnswer,
        TeachingEvaluation evaluation, string preferredProvider,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Faz 21 (P21-03) — adım adım çözüm koçu için isteğe bağlı LLM yönlendirmesi.
    /// Yalnızca sıradaki ara adımın ipucunu üretir; çözümü baştan vermesi
    /// prompt'ta yasaklanır ve <see cref="SolutionCoachService.LooksLikeFullSolution"/>
    /// ile deterministik olarak reddedilir. Çevrimdışı sağlayıcıda null döner —
    /// bu durumda deterministik SolutionCoachService ipucu kullanılır.
    /// </summary>
    Task<TutorExerciseCoach?> CoachExerciseAsync(
        string topicKey, LessonExerciseItem exercise, int revealLevel,
        string preferredProvider, CancellationToken cancellationToken = default);

    /// <summary>
    /// Faz 20 (P20-02) — kod koçu için isteğe bağlı LLM yönlendirmesi.
    /// İpucu/açıklama/inceleme modlarında kısa yönlendirme üretir; örnek
    /// çözümü baştan vermesi prompt'ta yasaklanır ve
    /// <see cref="SolutionCoachService.LooksLikeFullSolution"/> ile
    /// deterministik olarak reddedilir. Çevrimdışı sağlayıcıda null döner —
    /// bu durumda deterministik CodeCoachService mesajı kullanılır (sahte AI üretilmez).
    /// </summary>
    Task<TutorExerciseCoach?> CoachCodeStepAsync(
        ProjectStepDefinition step, string mode, string studentCode, int revealLevel,
        string preferredProvider, CancellationToken cancellationToken = default);

    /// <summary>Açık (veya en son açık) sohbet oturumunu bulur; yoksa yeni oluşturur.</summary>
    Task<TutorChatSession> GetOrCreateActiveSessionAsync(
        string? topicKey, string mode, string providerPreference);

    /// <summary>Oturumu kullanıcı isteğiyle kapatır ("Yeni sohbet").</summary>
    Task EndSessionAsync(long sessionId);

    /// <summary>Şeffaflık: öğretmenin yanıtı hangi bilgilere göre verdiğinin kısa özeti.</summary>
    Task<string> BuildContextSummaryAsync(string? topicKey, int recentTurnCount);
}
