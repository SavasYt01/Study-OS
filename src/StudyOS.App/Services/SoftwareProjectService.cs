using StudyOS.App.Data;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.Services;

/// <summary>Proje adımının mevcut durumu (UI listesi için).</summary>
public sealed record ProjectStepState(
    string Key,
    string Title,
    string Description,
    string Hint,
    string StarterCode,
    bool IsDone);

/// <summary>Proje özeti: tanım + tamamlanan adım sayısı + toplam deneme.</summary>
public sealed record ProjectSummary(
    SoftwareProjectDefinition Definition,
    int CompletedSteps,
    int AttemptCount)
{
    public double Progress => Definition.Steps.Count == 0
        ? 0
        : (double)CompletedSteps / Definition.Steps.Count;
    public bool IsCompleted => CompletedSteps >= Definition.Steps.Count && Definition.Steps.Count > 0;
}

/// <summary>Bir adım gönderiminin sonucu.</summary>
public sealed record ProjectSubmissionResult(
    long SubmissionId,
    CodeEvaluation Evaluation,
    bool StepCompleted,
    int CompletedSteps,
    int TotalSteps);

/// <summary>
/// Faz 7 — Proje laboratuvarı: proje listesi, adım ilerlemesi ve kod
/// gönderimleri. code_attempts / project_step_progress / project_submissions
/// tablolarını (şema v29) kullanır; her geçerli gönderim birleşik öğrenme
/// geçmişine tek satır yazar (source = software, type = project_step).
/// </summary>
public sealed class SoftwareProjectService(EntityRepository repository)
{
    /// <summary>Bütün projeleri ilerleme bilgisiyle döndürür.</summary>
    public async Task<IReadOnlyList<ProjectSummary>> ListProjectsAsync(
        CancellationToken cancellationToken = default)
    {
        var progressRows = await repository.QueryAsync(
            "SELECT project_key, COUNT(*) AS total FROM project_step_progress WHERE done = 1 GROUP BY project_key;");
        var progressMap = progressRows.ToDictionary(
            r => r.Text("project_key") ?? "",
            r => Convert.ToInt32(r.Number("total")),
            StringComparer.OrdinalIgnoreCase);

        var attemptRows = await repository.QueryAsync(
            "SELECT task_key, COUNT(*) AS total FROM code_attempts WHERE mode = 'check' GROUP BY task_key;");
        var attemptMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in attemptRows)
        {
            var taskKey = row.Text("task_key") ?? "";
            var projectKey = taskKey.Split(':', 2)[0];
            attemptMap[projectKey] = attemptMap.GetValueOrDefault(projectKey) + Convert.ToInt32(row.Number("total"));
        }

        return SoftwareProjectCatalog.All.Select(def => new ProjectSummary(
            def,
            progressMap.GetValueOrDefault(def.Key),
            attemptMap.GetValueOrDefault(def.Key))).ToList();
    }

    /// <summary>Tek projenin adımlarını durumlarıyla döndürür.</summary>
    public async Task<IReadOnlyList<ProjectStepState>> GetStepsAsync(
        string projectKey, CancellationToken cancellationToken = default)
    {
        var project = SoftwareProjectCatalog.Find(projectKey)
            ?? throw new ArgumentException("Bilinmeyen proje: " + projectKey, nameof(projectKey));

        var doneRows = await repository.QueryAsync(
            """
            SELECT step_key FROM project_step_progress
            WHERE project_key = $key AND done = 1;
            """,
            ("$key", projectKey));
        var doneSet = doneRows.Select(r => r.Text("step_key") ?? "").ToHashSet(StringComparer.OrdinalIgnoreCase);

        return project.Steps
            .Select(s => new ProjectStepState(s.Key, s.Title, s.Description, s.Hint, s.StarterCode, doneSet.Contains(s.Key)))
            .ToList();
    }

    /// <summary>Öğrencinin gönderdiği kodu değerlendirir ve kaydeder.</summary>
    public async Task<ProjectSubmissionResult> SubmitStepAsync(
        string projectKey, string stepKey, string code,
        CancellationToken cancellationToken = default)
    {
        var project = SoftwareProjectCatalog.Find(projectKey)
            ?? throw new ArgumentException("Bilinmeyen proje: " + projectKey, nameof(projectKey));
        var step = project.Steps.FirstOrDefault(s => string.Equals(s.Key, stepKey, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Bilinmeyen adım: " + stepKey, nameof(stepKey));

        var evaluator = new CodeEvaluationService(repository);
        var evaluation = await evaluator.EvaluateAsync($"{project.Key}:{step.Key}", code, cancellationToken);

        long submissionId = 0;
        var completed = 0;
        await repository.ExecuteInTransactionAsync(async db =>
        {
            submissionId = await db.InsertAsync("project_submissions", new Dictionary<string, object?>
            {
                ["project_key"] = project.Key,
                ["step_key"] = step.Key,
                ["code"] = code ?? "",
                ["status"] = evaluation.Status,
                ["output"] = evaluation.Feedback.Length > 4000 ? evaluation.Feedback[..4000] : evaluation.Feedback
            });

            if (evaluation.Passed)
            {
                await db.ExecuteAsync(
                    """
                    INSERT INTO project_step_progress (project_key, step_key, done, notes, updated_at)
                    VALUES ($project, $step, 1, $notes, CURRENT_TIMESTAMP)
                    ON CONFLICT(project_key, step_key) DO UPDATE SET
                        done = 1,
                        notes = excluded.notes,
                        updated_at = CURRENT_TIMESTAMP;
                    """,
                    ("$project", project.Key),
                    ("$step", step.Key),
                    ("$notes", "gönderim #" + submissionId));
            }

            // Faz 2: her gönderim birleşik öğrenme geçmişine yazılır.
            await new LearningActivityService(db).RecordAsync(
                new LearningActivityRecord(
                    $"project-submission:{submissionId}",
                    "software",
                    "project_step",
                    SubjectKey: project.Key,
                    IsCorrect: evaluation.Passed,
                    Score: evaluation.Score,
                    Detail: $"{step.Key}: {evaluation.PassedCount}/{evaluation.TotalCount} kontrol"),
                cancellationToken);

            var doneRows = await db.QueryAsync(
                "SELECT COUNT(*) AS n FROM project_step_progress WHERE project_key = $project AND done = 1;",
                ("$project", project.Key));
            completed = Convert.ToInt32(doneRows[0].Number("n"));
            return submissionId;
        }, cancellationToken);

        return new ProjectSubmissionResult(
            submissionId, evaluation, evaluation.Passed, completed, project.Steps.Count);
    }

    /// <summary>
    /// Kodu kaydetmeden değerlendirir (Faz 20, P20-02 koç "incele" modu).
    /// <c>code_attempts</c> ve öğrenme geçmişi yazılmaz; inceleme deneme
    /// sayısını şişirmez.
    /// </summary>
    public async Task<CodeEvaluation> InspectStepAsync(
        string projectKey, string stepKey, string code,
        CancellationToken cancellationToken = default)
    {
        var project = SoftwareProjectCatalog.Find(projectKey)
            ?? throw new ArgumentException("Bilinmeyen proje: " + projectKey, nameof(projectKey));
        var step = project.Steps.FirstOrDefault(s => string.Equals(s.Key, stepKey, StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException("Bilinmeyen adım: " + stepKey, nameof(stepKey));

        var evaluator = new CodeEvaluationService(repository);
        return await evaluator.EvaluateAsync(
            $"{project.Key}:{step.Key}", code, cancellationToken, persist: false);
    }

    /// <summary>Adım için en son gönderilen kodu döndürür; yoksa null.</summary>
    public async Task<string?> GetLastSubmissionCodeAsync(
        string projectKey, string stepKey, CancellationToken cancellationToken = default)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT code FROM project_submissions
            WHERE project_key = $project AND step_key = $step
            ORDER BY id DESC LIMIT 1;
            """,
            ("$project", projectKey),
            ("$step", stepKey));
        return rows.Count > 0 ? rows[0].Text("code") : null;
    }

    /// <summary>Adımı manuel tamamlandı/işaretler (öğrenci kendi çözümünü App dışında yaptıysa).</summary>
    public async Task SaveStepProgressAsync(
        string projectKey, string stepKey, bool done, CancellationToken cancellationToken = default)
    {
        await repository.ExecuteInTransactionAsync(async db =>
        {
            await db.ExecuteAsync(
                """
                INSERT INTO project_step_progress (project_key, step_key, done, notes, updated_at)
                VALUES ($project, $step, $done, 'manuel', CURRENT_TIMESTAMP)
                ON CONFLICT(project_key, step_key) DO UPDATE SET
                    done = $done,
                    updated_at = CURRENT_TIMESTAMP;
                """,
                ("$project", projectKey),
                ("$step", stepKey),
                ("$done", done ? 1 : 0));

            if (done)
            {
                await new LearningActivityService(db).RecordAsync(
                    new LearningActivityRecord(
                        $"project-manual:{projectKey}:{stepKey}",
                        "software",
                        "project_step",
                        SubjectKey: projectKey,
                        IsCorrect: true,
                        Score: 1.0,
                        Detail: $"{stepKey}: manuel tamamlandı"),
                    cancellationToken);
            }
        }, cancellationToken);
    }
}
