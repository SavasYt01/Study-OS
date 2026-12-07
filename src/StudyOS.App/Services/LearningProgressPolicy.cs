namespace StudyOS.App.Services;

/// <summary>
/// Kullanıcıya gösterilen beş öğrenme durumu. Veritabanına yeni bir durum
/// yazılmaz; mevcut topic_progress.status değeri, deneme istatistikleri ve
/// alıştırma kanıtlarından türetilir.
/// </summary>
public enum LearningStage
{
    NotStarted,
    Learning,
    NeedsReview,
    Improving,
    WellLearned
}

/// <summary>
/// Öğrenme durumu türetiminin tek kaynağı. Saf fonksiyon olduğu için UI'dan
/// bağımsız test edilir; şema değişikliği gerektirmez.
/// </summary>
public static class LearningProgressPolicy
{
    public const string NotStartedKey = "not_started";
    public const string LearningKey = "learning";
    public const string NeedsReviewKey = "needs_review";
    public const string ImprovingKey = "improving";
    public const string WellLearnedKey = "well_learned";

    /// <summary>
    /// Mevcut verilerden beş durumdan birini seçer. Açık yanlış/tekrar kaydı
    /// varsa "Tekrar gerekli", öğrenildi işareti varsa "İyi öğrenildi" önceliklidir.
    /// </summary>
    public static LearningStage Derive(
        string? status,
        bool hasActivity,
        bool quizSolved,
        int correctQuizAttempts,
        int totalQuizAttempts,
        int solvedExercises,
        int totalExercises,
        bool videoWatched)
    {
        var normalized = string.IsNullOrWhiteSpace(status)
            ? NotStartedKey
            : status.Trim().ToLowerInvariant();

        if (normalized == "needs_review")
        {
            return LearningStage.NeedsReview;
        }

        if (normalized == "learned")
        {
            return LearningStage.WellLearned;
        }

        var started = normalized == "in_progress" ||
                      hasActivity ||
                      quizSolved ||
                      solvedExercises > 0 ||
                      videoWatched;
        if (!started)
        {
            return LearningStage.NotStarted;
        }

        var accuracy = totalQuizAttempts > 0
            ? (double)correctQuizAttempts / totalQuizAttempts
            : 0;
        var allExercisesSolved = totalExercises > 0 && solvedExercises >= totalExercises;
        var quizEvidence = totalQuizAttempts > 0 && accuracy >= 0.6;
        var videoEvidence = videoWatched && quizSolved;

        return quizEvidence || allExercisesSolved || videoEvidence
            ? LearningStage.Improving
            : LearningStage.Learning;
    }

    public static string Label(LearningStage stage) => stage switch
    {
        LearningStage.Learning => "Öğreniliyor",
        LearningStage.NeedsReview => "Tekrar gerekli",
        LearningStage.Improving => "Gelişiyor",
        LearningStage.WellLearned => "İyi öğrenildi",
        _ => "Başlanmadı"
    };

    public static string Key(LearningStage stage) => stage switch
    {
        LearningStage.Learning => LearningKey,
        LearningStage.NeedsReview => NeedsReviewKey,
        LearningStage.Improving => ImprovingKey,
        LearningStage.WellLearned => WellLearnedKey,
        _ => NotStartedKey
    };

    public static string Description(LearningStage stage) => stage switch
    {
        LearningStage.Learning =>
            "Konuya başladın. Kavram, anlatım ve örnekleri tamamlayarak ilerle.",
        LearningStage.NeedsReview =>
            "Açık yanlışlar var. Tekrar listesindeki soruları doğru çözmeden konu öğrenildi sayılmaz.",
        LearningStage.Improving =>
            "Doğru yanıt veya çözülen alıştırma kanıtı var. Mini testi ve durum güncellemesini tamamla.",
        LearningStage.WellLearned =>
            "Konu öğrenildi olarak işaretlendi. Tekrar aralığıyla bilgiyi koru.",
        _ => "Henüz bu konuda bir çalışma kaydı yok. Giriş adımıyla başla."
    };

    /// <summary>Sonuç adımında gösterilen tek cümlelik öneri.</summary>
    public static string NextAction(LearningStage stage) => stage switch
    {
        LearningStage.Learning =>
            "Sıradaki adım: anlatımı okuyup örnekleri incele.",
        LearningStage.NeedsReview =>
            "Sıradaki adım: tekrar listesindeki açık yanlışları çöz.",
        LearningStage.Improving =>
            "Sıradaki adım: mini testi tamamla ve durumunu güncelle.",
        LearningStage.WellLearned =>
            "Sıradaki adım: sonraki tekrar tarihini takip et.",
        _ => "Sıradaki adım: giriş adımıyla konuya başla."
    };
}

/// <summary>
/// Mini test sorularına şema değişikliği olmadan seviye etiketi verir.
/// Etiket içerikteki soru sırasına göre belirlenir; ilk soru kolay, son soru zordur.
/// </summary>
public static class QuizLevelPolicy
{
    public static string For(int index, int count)
    {
        if (count <= 1)
        {
            return "Orta";
        }

        if (index <= 0)
        {
            return "Kolay";
        }

        return index >= count - 1 ? "Zor" : "Orta";
    }
}
