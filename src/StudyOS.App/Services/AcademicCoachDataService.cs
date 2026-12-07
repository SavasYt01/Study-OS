using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Koç ekranı için konu bazlı zayıf alan özeti.</summary>
public sealed record AcademicCoachWeakArea(
    string TopicKey,
    string Title,
    int WrongCount,
    int AttemptCount)
{
    public double Accuracy => AttemptCount <= 0 ? 0 : (double)(AttemptCount - WrongCount) / AttemptCount;
    public string AccuracyLabel => $"%{Accuracy * 100:0} doğruluk";
}

/// <summary>
/// Akademik koç için salt okunur veri toplama katmanı. Faz 1'de yalnızca
/// temel göstergeleri toplar; hiçbir tabloya yazmaz ve yorum üretmez.
/// Yetersiz veri durumunu açıkça bildirir.
/// </summary>
public sealed record AcademicCoachSnapshot(
    int StudySessionCount,
    int StudyDayCount,
    int TotalStudyMinutes,
    int CompletedTaskCount,
    int OpenReviewCount,
    int QuestionAttemptCount,
    int CorrectAttemptCount,
    int ExamCount,
    double AverageNet,
    int ActiveTopicCount,
    int LearnedTopicCount,
    IReadOnlyList<AcademicCoachWeakArea> WeakAreas)
{
    /// <summary>Yorum için en az üç çalışma günü, bir deneme veya on soru denemesi gerekir.</summary>
    public bool HasEnoughData =>
        StudyDayCount >= 3 || ExamCount > 0 || QuestionAttemptCount >= 10;

    public string InsufficientDataMessage =>
        "Koç yorumu için henüz yeterli veri yok. En az 3 çalışma günü, 1 deneme veya 10 soru denemesi gerekiyor.";

    public string StudyTimeLabel => $"{TotalStudyMinutes} dk";

    public string QuestionAccuracyLabel => QuestionAttemptCount == 0
        ? "Veri yok"
        : $"%{(double)CorrectAttemptCount / QuestionAttemptCount * 100:0}";
}

public sealed class AcademicCoachDataService(EntityRepository repository)
{
    public async Task<AcademicCoachSnapshot> GetSnapshotAsync()
    {
        var rows = await repository.QueryAsync(
            """
            SELECT
                (SELECT COUNT(*) FROM study_sessions
                  WHERE ended_at IS NOT NULL AND duration_seconds > 0) AS session_count,
                (SELECT COUNT(DISTINCT date(started_at)) FROM study_sessions
                  WHERE ended_at IS NOT NULL AND duration_seconds > 0) AS study_day_count,
                (SELECT COALESCE(SUM(duration_seconds), 0) / 60 FROM study_sessions
                  WHERE ended_at IS NOT NULL AND duration_seconds > 0) AS study_minutes,
                (SELECT COUNT(*) FROM study_tasks WHERE status = 'done') AS completed_tasks,
                (SELECT COUNT(*) FROM learning_review_items
                  WHERE COALESCE(is_mastered, 0) = 0) AS open_reviews,
                (SELECT COUNT(*) FROM question_attempts) AS attempt_count,
                (SELECT COUNT(*) FROM question_attempts WHERE is_correct = 1) AS correct_count,
                (SELECT COUNT(*) FROM exam_results) AS exam_count,
                (SELECT COALESCE(AVG(net_score), 0) FROM exam_results) AS average_net,
                (SELECT COUNT(*) FROM topic_progress WHERE status <> 'not_started') AS active_topics,
                (SELECT COUNT(*) FROM topic_progress WHERE status = 'learned') AS learned_topics;
            """);
        var row = rows[0];

        var weakRows = await repository.QueryAsync(
            """
            SELECT c.stable_key, c.title,
                   SUM(CASE WHEN a.is_correct = 0 THEN 1 ELSE 0 END) AS wrong_count,
                   COUNT(a.id) AS attempt_count
            FROM content_topics c
            JOIN lesson_quiz_map m ON m.topic_key = c.stable_key
            JOIN question_attempts a ON a.question_id = m.question_id
            GROUP BY c.stable_key, c.title
            HAVING SUM(CASE WHEN a.is_correct = 0 THEN 1 ELSE 0 END) > 0
            ORDER BY wrong_count DESC, attempt_count DESC, c.title
            LIMIT 5;
            """);

        return new AcademicCoachSnapshot(
            Convert.ToInt32(row.Number("session_count")),
            Convert.ToInt32(row.Number("study_day_count")),
            Convert.ToInt32(row.Number("study_minutes")),
            Convert.ToInt32(row.Number("completed_tasks")),
            Convert.ToInt32(row.Number("open_reviews")),
            Convert.ToInt32(row.Number("attempt_count")),
            Convert.ToInt32(row.Number("correct_count")),
            Convert.ToInt32(row.Number("exam_count")),
            (double)row.Number("average_net"),
            Convert.ToInt32(row.Number("active_topics")),
            Convert.ToInt32(row.Number("learned_topics")),
            weakRows.Select(r => new AcademicCoachWeakArea(
                r.Text("stable_key") ?? "",
                r.Text("title") ?? "",
                Convert.ToInt32(r.Number("wrong_count")),
                Convert.ToInt32(r.Number("attempt_count")))).ToList());
    }
}
