using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>
/// Faz 34 — "Billy her yerde": öğrencinin gerçek durumunun sohbet bağlamına
/// dökümü. Dört bölüm (ilerleme, sınav/quiz, son etkinlikler + yaklaşan
/// görevler, kütüphane + notlar) bağımsız sorgulanır; bir bölüm hata verirse
/// yalnızca o bölüm atlanır, sohbet bağlamı etkilenmez. Boş veritabanında
/// sıfır/boş değerler yazılır — uydurma veri üretilmez.
/// </summary>
public sealed class StudentSnapshotService(EntityRepository repository)
{
    /// <summary>Bütçe: bağlamın kalanına (özellikle konuşma geçmişine) yer bırakır.</summary>
    public const int MaxChars = 1400;

    public async Task<string> BuildContextTextAsync(CancellationToken cancellationToken = default)
    {
        var sections = new List<string>(4);
        await AddSectionAsync(BuildProgressSectionAsync);
        await AddSectionAsync(BuildExamSectionAsync);
        await AddSectionAsync(BuildActivitySectionAsync);
        await AddSectionAsync(BuildLibrarySectionAsync);

        if (sections.Count == 0) return string.Empty;
        var joined = string.Join("\n\n", sections);
        return joined.Length <= MaxChars ? joined : joined[..MaxChars] + "…";

        async Task AddSectionAsync(Func<CancellationToken, Task<string?>> builder)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var text = await builder(cancellationToken);
                if (!string.IsNullOrWhiteSpace(text)) sections.Add(text!);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                // Bölüm bazlı hata (eski DB/eksik tablo vb.) sessizce atlanır;
                // ana sohbet bağlamı hiçbir zaman bu yüzden bozulmaz.
            }
        }
    }

    /// <summary>XP, seviye, seri, günlük hedef ve rozetler (gerçek hesap).</summary>
    private async Task<string?> BuildProgressSectionAsync(CancellationToken cancellationToken)
    {
        var snapshot = await new AchievementService(repository).GetSnapshotAsync();

        var target = 0;
        var profile = await repository.QueryAsync(
            "SELECT daily_target_minutes FROM student_profile WHERE id = 1;");
        if (profile.Count > 0)
        {
            target = Convert.ToInt32(profile[0].Number("daily_target_minutes"));
        }

        var todaySeconds = 0d;
        var sessions = await repository.QueryAsync(
            """
            SELECT COALESCE(SUM(duration_seconds), 0) AS s
            FROM study_sessions
            WHERE ended_at IS NOT NULL AND date(started_at) = date('now', 'localtime');
            """);
        if (sessions.Count > 0)
        {
            todaySeconds = sessions[0].Number("s");
        }

        var ci = CultureInfo.GetCultureInfo("tr-TR");
        var earned = snapshot.Badges.Count(b => b.IsEarned);
        return "ÖĞRENCİ İLERLEME (gerçek kayıt)\n" +
               $"• XP {snapshot.Xp.ToString("N0", ci)} · Seviye {snapshot.Level.Level} " +
               $"({snapshot.Level.XpIntoLevel}/{snapshot.Level.XpForNextLevel} XP) · " +
               $"Seri {snapshot.CurrentStreak} gün (en uzun {snapshot.LongestStreak})\n" +
               $"• Bugün {(int)(todaySeconds / 60d)}/{target} dk · " +
               $"Toplam {snapshot.TotalMinutes.ToString("N0", ci)} dk · Rozet {earned}/{snapshot.Badges.Count}\n" +
               $"• Tamamlanan görev {snapshot.CompletedTasks} · Öğrenilen konu {snapshot.LearnedTopics} · " +
               $"Doğru soru {snapshot.CorrectAnswers}";
    }

    /// <summary>Son sınavlar ve quiz/seri cevap özeti.</summary>
    private async Task<string?> BuildExamSectionAsync(CancellationToken cancellationToken)
    {
        var exams = await repository.QueryAsync(
            """
            SELECT exam_name, exam_date, net_score FROM exam_results
            ORDER BY exam_date DESC, id DESC LIMIT 3;
            """);
        var attempts = await repository.QueryAsync(
            "SELECT COUNT(*) AS n, COALESCE(SUM(is_correct), 0) AS c FROM question_attempts;");
        var answered = attempts.Count > 0 ? Convert.ToInt32(attempts[0].Number("n")) : 0;
        if (exams.Count == 0 && answered == 0) return null;

        var ci = CultureInfo.GetCultureInfo("tr-TR");
        var lines = new List<string> { "SINAV / QUIZ GEÇMİŞİ" };
        foreach (var row in exams)
        {
            var name = Cut(row.Text("exam_name"), 50);
            var date = Cut(row.Text("exam_date"), 10);
            lines.Add($"• {name} ({date}): net {row.Number("net_score").ToString("0.##", ci)}");
        }

        if (answered > 0)
        {
            var correct = Convert.ToInt32(attempts[0].Number("c"));
            var percent = correct * 100 / answered;
            lines.Add($"• Soru denemesi: {correct} doğru / {answered} (%{percent})");
        }

        return string.Join("\n", lines);
    }

    /// <summary>Birleşik etkinlik akışından son olaylar + açık görevler.</summary>
    private async Task<string?> BuildActivitySectionAsync(CancellationToken cancellationToken)
    {
        var activities = await repository.QueryAsync(
            """
            SELECT activity_type, detail, occurred_at FROM learning_activities
            ORDER BY id DESC LIMIT 5;
            """);
        var tasks = await repository.QueryAsync(
            """
            SELECT title, planned_start, planned_minutes FROM study_tasks
            WHERE status = 'planned'
            ORDER BY (planned_start IS NULL), planned_start, id
            LIMIT 5;
            """);
        if (activities.Count == 0 && tasks.Count == 0) return null;

        var lines = new List<string>(2);
        if (activities.Count > 0)
        {
            lines.Add("SON ETKİNLİKLER");
            foreach (var row in activities)
            {
                var at = row.Text("occurred_at") ?? string.Empty;
                var when = at.Length >= 10 ? at[..10] : at;
                var detail = Cut(row.Text("detail"), 40);
                lines.Add($"• {when} — {row.Text("activity_type")}" +
                          (string.IsNullOrWhiteSpace(detail) ? string.Empty : $": {detail}"));
            }
        }

        if (tasks.Count > 0)
        {
            lines.Add("YAKLAŞAN GÖREVLER");
            foreach (var row in tasks)
            {
                var due = row.Text("planned_start");
                var minutes = Convert.ToInt32(row.Number("planned_minutes"));
                lines.Add($"• {Cut(row.Text("title"), 60)} " +
                          $"({(string.IsNullOrWhiteSpace(due) ? "tarihsiz" : due)} · {minutes} dk)");
            }
        }

        return string.Join("\n", lines);
    }

    /// <summary>Kütüphane kayıtları ve kişisel notlar (adet + en yeni başlık).</summary>
    private async Task<string?> BuildLibrarySectionAsync(CancellationToken cancellationToken)
    {
        var libraryCount = await repository.QueryAsync("SELECT COUNT(*) AS n FROM library_items;");
        var libraryLast = await repository.QueryAsync(
            "SELECT title FROM library_items ORDER BY id DESC LIMIT 1;");
        var noteCount = await repository.QueryAsync("SELECT COUNT(*) AS n FROM notes;");
        var noteLast = await repository.QueryAsync(
            "SELECT title FROM notes ORDER BY updated_at DESC, id DESC LIMIT 1;");

        var libraries = libraryCount.Count > 0 ? Convert.ToInt32(libraryCount[0].Number("n")) : 0;
        var notes = noteCount.Count > 0 ? Convert.ToInt32(noteCount[0].Number("n")) : 0;
        if (libraries == 0 && notes == 0) return null;

        var lines = new List<string> { "KÜTÜPHANE VE NOTLAR" };
        if (libraries > 0)
        {
            var last = libraryLast.Count > 0 ? Cut(libraryLast[0].Text("title"), 50) : string.Empty;
            lines.Add($"• Kütüphane: {libraries} kayıt" +
                      (last.Length > 0 ? $" — son: \"{last}\"" : string.Empty));
        }

        if (notes > 0)
        {
            var last = noteLast.Count > 0 ? Cut(noteLast[0].Text("title"), 50) : string.Empty;
            lines.Add($"• Kişisel not: {notes}" +
                      (last.Length > 0 ? $" — son: \"{last}\"" : string.Empty));
        }

        return string.Join("\n", lines);
    }

    private static string Cut(string? value, int maxChars)
    {
        var text = (value ?? string.Empty).Trim();
        return text.Length <= maxChars ? text : text[..maxChars] + "…";
    }
}
