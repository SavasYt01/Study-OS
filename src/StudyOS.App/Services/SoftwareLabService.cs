using StudyOS.App.Data;
using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Yazılım laboratuvarı modül ilerlemesini ve quiz denemelerini ayrı
/// yan tablolarda saklar; learning_steps kayıtlarını çift saymaz.
/// </summary>
public sealed class SoftwareLabService(EntityRepository repository)
{
    public Task LogErrorAsync(Exception exception, string source) =>
        repository.LogErrorAsync(exception.Message, source);

    public async Task<IReadOnlyList<LabModuleSummary>> ListModulesAsync(
        CancellationToken cancellationToken = default)
    {
        var progressRows = await repository.QueryAsync(
            "SELECT module_key, current_step, completed FROM lab_progress;");
        var progressMap = progressRows.ToDictionary(
            r => r.Text("module_key") ?? "",
            r => (Step: Convert.ToInt32(r.Number("current_step")), Completed: r.Text("completed") == "1"),
            StringComparer.OrdinalIgnoreCase);

        var attemptRows = await repository.QueryAsync(
            "SELECT module_key, COUNT(*) AS total, SUM(CASE WHEN is_correct = 1 THEN 1 ELSE 0 END) AS ok FROM lab_attempts GROUP BY module_key;");
        var attemptMap = attemptRows.ToDictionary(
            r => r.Text("module_key") ?? "",
            r => (Total: Convert.ToInt32(r.Number("total")), Ok: Convert.ToInt32(r.Number("ok"))),
            StringComparer.OrdinalIgnoreCase);

        return AlgorithmLabCatalog.All.Select(def =>
        {
            progressMap.TryGetValue(def.Key, out var prog);
            attemptMap.TryGetValue(def.Key, out var att);
            return new LabModuleSummary(def, prog.Step, prog.Completed, att.Ok, att.Total);
        }).ToList();
    }

    public Task SaveStepProgressAsync(
        string moduleKey, int currentStep, bool completed, CancellationToken cancellationToken = default) =>
        repository.ExecuteAsync(
            """
            INSERT INTO lab_progress (module_key, current_step, completed, updated_at)
            VALUES ($key, $step, $done, CURRENT_TIMESTAMP)
            ON CONFLICT(module_key) DO UPDATE SET
                current_step = excluded.current_step,
                completed = CASE WHEN lab_progress.completed = 1 OR excluded.completed = 1 THEN 1 ELSE 0 END,
                updated_at = CURRENT_TIMESTAMP;
            """,
            ("$key", moduleKey),
            ("$step", Math.Max(0, currentStep)),
            ("$done", completed ? 1 : 0));

    public async Task RecordQuizAttemptAsync(
        string moduleKey, bool isCorrect, int currentStep, CancellationToken cancellationToken = default)
    {
        await repository.ExecuteInTransactionAsync(async db =>
        {
            var attemptId = await db.InsertAsync("lab_attempts", new Dictionary<string, object?>
            {
                ["module_key"] = moduleKey,
                ["is_correct"] = isCorrect ? 1 : 0
            });
            await db.ExecuteAsync(
                """
                INSERT INTO lab_progress (module_key, current_step, completed, updated_at)
                VALUES ($key, $step, $done, CURRENT_TIMESTAMP)
                ON CONFLICT(module_key) DO UPDATE SET
                    current_step = excluded.current_step,
                    completed = CASE WHEN lab_progress.completed = 1 OR excluded.completed = 1 THEN 1 ELSE 0 END,
                    updated_at = CURRENT_TIMESTAMP;
                """,
                ("$key", moduleKey),
                ("$step", Math.Max(0, currentStep)),
                ("$done", isCorrect ? 1 : 0));

            // Faz 2: laboratuvar denemesi birleşik öğrenme akışına yazılır.
            await new Learning.LearningActivityService(db).RecordAsync(
                new Learning.LearningActivityRecord(
                    $"lab-attempt:{attemptId}", "software", "lab_quiz_answered",
                    SubjectKey: moduleKey, IsCorrect: isCorrect,
                    Detail: "adım " + Math.Max(0, currentStep)));
        }, cancellationToken);
    }
}
