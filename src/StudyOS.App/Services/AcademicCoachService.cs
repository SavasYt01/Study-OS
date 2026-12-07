using System.Globalization;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Koç raporunun bir kartı. HasData=false ise InsufficientMessage gösterilir.</summary>
public sealed record CoachCard(
    string Title,
    string Summary,
    IReadOnlyList<string> Items,
    bool HasData,
    string? InsufficientMessage)
{
    public static CoachCard Empty(string title, string message) =>
        new(title, string.Empty, [], false, message);
}

/// <summary>Koç raporu: 7 bölüm + yetersiz veri bayrağı. Yetersiz veride NextStepSummary null'dur.</summary>
public sealed record CoachReport(
    IReadOnlyList<CoachCard> Cards,
    string? NextStepSummary,
    bool HasEnoughData)
{
    public string InsufficientMessage =>
        "Koç yorumu için henüz yeterli veri yok. En az 3 çalışma günü, 1 deneme veya 10 soru denemesi gerekiyor.";
}

/// <summary>
/// Faz 7: Akademik koç. Tüm çıktılar deterministik kurallarla ve yalnızca gerçek
/// tablo verisinden üretilir. Yetersiz veri açıkça bildirilir; hiçbir tahmin
/// kesin sonuç gibi sunulmaz (puan/sıralama tahmini hiç üretilmez).
/// </summary>
public sealed class AcademicCoachService(EntityRepository repository)
{
    private const int StaleTopicDays = 14;
    private const int MinAttemptsPerSubject = 5;

    public async Task<CoachReport> GetReportAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var todayKey = today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var weekStart = PlannerService.StartOfWeek(today);
        var weekStartDate = weekStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var weekEndDate = weekStart.AddDays(6).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        var enoughData = await HasEnoughDataAsync();

        // 1) Bugünkü durum
        var todayMinutes = (int)(await ScalarAsync(
            """
            SELECT COALESCE(SUM(CASE WHEN duration_seconds > 0 THEN duration_seconds ELSE 0 END), 0) / 60.0 AS v
            FROM study_sessions WHERE ended_at IS NOT NULL AND date(started_at) = $day;
            """, ("$day", todayKey)));
        var todayDoneTasks = await CountAsync(
            "SELECT COUNT(*) AS n FROM study_tasks WHERE completed_at IS NOT NULL AND date(completed_at, 'localtime') = $day;",
            ("$day", todayKey));
        var todayPlannedTasks = await CountAsync(
            "SELECT COUNT(*) AS n FROM study_tasks WHERE planned_start = $day;",
            ("$day", todayKey));
        var dueReviews = await CountAsync(
            "SELECT COUNT(*) AS n FROM learning_review_items WHERE is_mastered = 0 AND due_at <= $now;",
            ("$now", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)));

        var todayItems = new List<string>();
        if (todayPlannedTasks > 0) todayItems.Add($"Bugün {todayDoneTasks}/{todayPlannedTasks} görev tamamlandı.");
        if (todayMinutes > 0) todayItems.Add($"Bugün {todayMinutes} dk kayıtlı çalışma oturumu var.");
        if (dueReviews > 0) todayItems.Add($"{dueReviews} tekrar kaydı vadesini geçti.");

        var todayCard = todayPlannedTasks > 0 || todayMinutes > 0 || dueReviews > 0
            ? new CoachCard("Bugünkü durum", $"{todayMinutes} dk çalışma · {todayDoneTasks}/{todayPlannedTasks} görev", todayItems, true, null)
            : CoachCard.Empty("Bugünkü durum", "Bugün için görev, oturum veya vadesi geçmiş tekrar kaydı yok.");

        // 2+3) Güçlü / geliştirilecek alanlar — soru denemesi ders kırılımı
        var strong = await BuildSubjectAccuracyCardsAsync(weekStart);

        // 4) Yaklaşan tekrarlar
        var upcomingReviews = await repository.QueryAsync(
            """
            SELECT prompt, due_at, interval_days FROM learning_review_items
            WHERE is_mastered = 0
            ORDER BY due_at ASC LIMIT 5;
            """);
        var upcomingItems = upcomingReviews
            .Select(r => $"{TrimPrompt(r.Text("prompt"))} — vade {r.Text("due_at") ?? "?"}")
            .ToList();
        var upcomingCard = upcomingItems.Count > 0
            ? new CoachCard("Yaklaşan tekrarlar", $"{upcomingItems.Count} kayıt", upcomingItems, true, null)
            : CoachCard.Empty("Yaklaşan tekrarlar", "Vadesi gelmiş ya da yaklaşan tekrar kaydı yok (learning_review_items boş).");

        // 5) Son deneme değerlendirmesi
        var examCard = await BuildLastExamCardAsync();

        // 6) Haftalık çalışma değerlendirmesi
        var weekMinutes = (int)(await ScalarAsync(
            """
            SELECT COALESCE(SUM(CASE WHEN duration_seconds > 0 THEN duration_seconds ELSE 0 END), 0) / 60.0 AS v
            FROM study_sessions WHERE ended_at IS NOT NULL AND date(started_at) BETWEEN $s AND $e;
            """, ("$s", weekStartDate), ("$e", weekEndDate)));
        var weekPlanned = await CountAsync(
            "SELECT COUNT(*) AS n FROM study_tasks WHERE planned_start BETWEEN $s AND $e;",
            ("$s", weekStartDate), ("$e", weekEndDate));
        var weekDone = await CountAsync(
            "SELECT COUNT(*) AS n FROM study_tasks WHERE planned_start BETWEEN $s AND $e AND status = 'done';",
            ("$s", weekStartDate), ("$e", weekEndDate));
        var weeklyCard = weekPlanned > 0 || weekMinutes > 0
            ? new CoachCard("Haftalık çalışma değerlendirmesi",
                $"{weekDone}/{weekPlanned} görev · {weekMinutes} dk",
                [$"Bu hafta {weekMinutes} dk kayıtlı oturum süresi var.",
                 $"Haftalık görev tamamlama: {weekDone}/{weekPlanned}."],
                true, null)
            : CoachCard.Empty("Haftalık çalışma değerlendirmesi", "Bu hafta görev veya tamamlanmış oturum kaydı yok.");

        // 7) Önerilen sonraki adım (deterministik kural sırası).
        // Yetersiz veri varsa öneri üretilmez; boş rapor mesajıyla yetinilir.
        var nextStep = enoughData
            ? BuildNextStep((int)dueReviews, strong.WeakCard, examCard, weeklyCard, (int)weekPlanned, (int)weekDone, todayMinutes)
            : null;

        var cards = new List<CoachCard>
        {
            todayCard, strong.StrongCard, strong.WeakCard, upcomingCard, examCard, weeklyCard
        };

        return new CoachReport(cards, nextStep, enoughData);
    }

    private async Task<bool> HasEnoughDataAsync()
    {
        var studyDays = (int)await ScalarAsync(
            "SELECT COUNT(DISTINCT date(started_at)) AS v FROM study_sessions WHERE ended_at IS NOT NULL AND duration_seconds > 0;");
        var exams = await CountAsync("SELECT COUNT(*) AS n FROM exam_results;");
        var attempts = await CountAsync("SELECT COUNT(*) AS n FROM question_attempts;");
        return studyDays >= 3 || exams > 0 || attempts >= 10;
    }

    private async Task<(CoachCard StrongCard, CoachCard WeakCard)> BuildSubjectAccuracyCardsAsync(DateOnly weekStart)
    {
        var rows = await repository.QueryAsync(
            """
            SELECT s.name AS subject,
                   COUNT(*) AS attempts,
                   SUM(CASE WHEN a.is_correct = 1 THEN 1 ELSE 0 END) AS correct
            FROM question_attempts a
            JOIN questions q ON q.id = a.question_id
            LEFT JOIN subjects s ON s.id = q.subject_id
            GROUP BY s.name
            HAVING COUNT(*) >= $min
            ORDER BY (CAST(SUM(CASE WHEN a.is_correct = 1 THEN 1 ELSE 0 END) AS REAL) / COUNT(*)) DESC;
            """,
            ("$min", (object)MinAttemptsPerSubject));

        var accuracyRows = rows.Select(r =>
        {
            var attempts = (int)Convert.ToInt64(r.Values["attempts"]);
            var correct = (int)Convert.ToInt64(r.Values["correct"]);
            return new SubjectAccuracy(r.Text("subject") ?? "Ders", attempts, correct);
        }).ToList();

        if (accuracyRows.Count == 0)
        {
            return (
                CoachCard.Empty("Güçlü alanlar", $"Yeterli soru denemesi yok (ders başına en az {MinAttemptsPerSubject} deneme gerekiyor)."),
                CoachCard.Empty("Geliştirilmesi gereken alanlar", $"Yeterli soru denemesi yok (ders başına en az {MinAttemptsPerSubject} deneme gerekiyor)."));
        }

        var strong = accuracyRows.First();
        var strongItems = accuracyRows.Take(3)
            .Select(s => $"{s.Subject}: %{s.Accuracy * 100:0} doğruluk ({s.Correct}/{s.Attempts})")
            .ToList();
        var strongCard = new CoachCard("Güçlü alanlar", strong.Subject, strongItems, true, null);

        var weakList = accuracyRows.OrderBy(s => s.Accuracy).ToList();
        var weak = weakList.First();
        var weakItems = weakList.Take(3)
            .Select(s => $"{s.Subject}: %{s.Accuracy * 100:0} doğruluk ({s.Correct}/{s.Attempts})")
            .ToList();
        var weakCard = new CoachCard("Geliştirilmesi gereken alanlar", weak.Subject, weakItems, true, null);

        return (strongCard, weakCard);
    }

    private async Task<CoachCard> BuildLastExamCardAsync()
    {
        var exams = await repository.QueryAsync(
            """
            SELECT id, exam_name, exam_date, net_score FROM exam_results
            ORDER BY exam_date DESC, id DESC LIMIT 2;
            """);
        if (exams.Count == 0)
        {
            return CoachCard.Empty("Son deneme değerlendirmesi", "Henüz deneme kaydı yok. Denemeler sayfasından sonuç ekle.");
        }

        var latest = exams[0];
        var latestId = latest.Id;
        var breakdown = await repository.QueryAsync(
            """
            SELECT subject_name, net FROM exam_subject_results
            WHERE exam_result_id = $id ORDER BY net ASC;
            """,
            ("$id", latestId));

        var items = new List<string>
        {
            $"{latest.Text("exam_name")} ({latest.Text("exam_date")}): net {latest.Number("net_score"):0.##}"
        };
        if (exams.Count > 1)
        {
            var previous = exams[1];
            var diff = latest.Number("net_score") - previous.Number("net_score");
            items.Add($"Önceki denemeye göre net değişimi: {(diff >= 0 ? "+" : "")}{diff:0.##}");
        }
        foreach (var row in breakdown)
        {
            items.Add($"{row.Text("subject_name")}: net {row.Number("net"):0.##} (en düşük ders)");
        }
        if (breakdown.Count == 0)
        {
            items.Add("Bu deneme için ders kırılımı girilmemiş.");
        }

        return new CoachCard("Son deneme değerlendirmesi",
            $"Net {latest.Number("net_score"):0.##}", items, true, null);
    }

    private static string BuildNextStep(
        int dueReviews,
        CoachCard weakCard,
        CoachCard examCard,
        CoachCard weeklyCard,
        int weekPlanned,
        int weekDone,
        int todayMinutes)
    {
        // Kural sırası sabittir; ilk uyan kural öneri olur ve gerekçesi yazılır.
        if (dueReviews > 0)
        {
            return $"{dueReviews} tekrar kaydının vadesi geçti. Öneri: konu tekrarını bugünün ilk işi yap (kaynak: learning_review_items).";
        }
        if (examCard.HasData && examCard.Items.Count > 1 && examCard.Items[1].StartsWith("Önceki denemeye göre net değişimi: -"))
        {
            return $"Son denemede net düşüş var ({examCard.Items[1]}). Öneri: düşen dersin konularını tekrar planına ekle.";
        }
        if (examCard.HasData && examCard.Items.Any(i => i.Contains("ders kırılımı girilmemiş")))
        {
            return "Son denemenin ders kırılımı girilmemiş. Öneri: YKS sekmesinden kırılımı gir ki zayıf ders analizi yapılabilsin.";
        }
        if (weakCard.HasData && weakCard.Items.Count > 0)
        {
            return $"En zayıf alan {weakCard.Summary}. Öneri: bu dersten 10 soruluk kısa bir çalışma oturumu kur (kaynak: soru denemeleri).";
        }
        if (weekPlanned > 0 && weekDone < weekPlanned)
        {
            return $"Haftalık planın {weekDone}/{weekPlanned} bölümü tamamlandı. Öneri: tamamlanmamış görevlerden birini bugüne çek.";
        }
        if (weekPlanned > 0 && weekDone == weekPlanned && todayMinutes == 0)
        {
            return "Haftalık plan tamamlandı ama bugün henüz oturum yok. Öneri: kısa bir çalışma oturumu başlat.";
        }
        if (weekPlanned == 0)
        {
            return "Bu hafta planlanmış görev yok. Öneri: Planner'dan bu hafta için en az bir konu görevi ekle.";
        }
        return "Düzenli veri akışı var. Öneri: mevcut rotayı koru ve deneme takvimini sürdür.";
    }

    private static string TrimPrompt(string? prompt)
    {
        var text = prompt ?? "(boş kayıt)";
        return text.Length <= 60 ? text : text[..57] + "…";
    }

    private async Task<long> CountAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await repository.QueryAsync(sql, parameters);
        return rows.Count == 0 ? 0 : Convert.ToInt64(rows[0].Values.First().Value);
    }

    private async Task<double> ScalarAsync(string sql, params (string Name, object? Value)[] parameters)
    {
        var rows = await repository.QueryAsync(sql, parameters);
        return rows.Count == 0 || rows[0].Values.First().Value is null or DBNull
            ? 0 : Convert.ToDouble(rows[0].Values.First().Value);
    }
}

/// <summary>Ders bazında soru doğruluğu özeti (dahili).</summary>
public sealed record SubjectAccuracy(string Subject, int Attempts, int Correct)
{
    public double Accuracy => Attempts <= 0 ? 0 : (double)Correct / Attempts;
}
