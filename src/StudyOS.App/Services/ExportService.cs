using System.Globalization;
using System.IO;
using System.Text;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Veri dışa aktarma: yanlış defteri ve haftalık planı CSV veya Markdown olarak
/// kullanıcının seçtiği (varsayılan Belgeler\StudyOS) klasörüne yazar.
/// Yalnızca okuma yapar; veritabanına yazma işlemi içermez. Offline-first korunur.
/// </summary>
public sealed class ExportService(EntityRepository entities)
{
    public static string DefaultDirectory
    {
        get
        {
            var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(string.IsNullOrWhiteSpace(documents) ? "." : documents, "StudyOS");
        }
    }

    /// <summary>Dışa aktarma klasörü: app_settings'teki 'export_directory' anahtarı; yoksa Belgeler\StudyOS.</summary>
    public async Task<string> ResolveDirectoryAsync(string? explicitDirectory = null)
    {
        if (!string.IsNullOrWhiteSpace(explicitDirectory)) return explicitDirectory;
        var rows = await entities.QueryAsync(
            "SELECT value FROM app_settings WHERE key = 'export_directory';");
        var configured = rows.Count > 0 ? rows[0].Text("value") : null;
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured!;
        }

        return DefaultDirectory;
    }

    /// <summary>Dışa aktarma klasörü ayarını kaydeder (boş değerde ayar silinir → varsayılana döner).</summary>
    public async Task SetDirectoryAsync(string? directory)
    {
        if (string.IsNullOrWhiteSpace(directory))
        {
            await entities.ExecuteAsync("DELETE FROM app_settings WHERE key = 'export_directory';");
            return;
        }

        await entities.ExecuteAsync(
            """
            INSERT INTO app_settings (key, value, updated_at) VALUES ('export_directory', $value, CURRENT_TIMESTAMP)
            ON CONFLICT(key) DO UPDATE SET value = excluded.value, updated_at = CURRENT_TIMESTAMP;
            """,
            ("$value", directory.Trim()));
    }

    /// <summary>Açık + üstlenilmiş bütün yanlış kayıtlarını dışa aktarır.</summary>
    public async Task<string> ExportWrongBookAsync(string? directory = null, CancellationToken cancellationToken = default)
    {
        directory = await ResolveDirectoryAsync(directory);
        Directory.CreateDirectory(directory);
        // Aynı dakikadaki iki dışa aktarma birbirinin üzerine yazmasın.
        var path = Path.Combine(directory,
            $"yanlis_defteri_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.csv");

        var rows = await entities.QueryAsync(
            """
            SELECT e.id, e.question_text, e.mistake_reason, e.solution_note,
                   COALESCE(d.difficulty, '') AS difficulty,
                   e.is_mastered, e.next_review_at, e.created_at,
                   COALESCE(t.name, '') AS topic_name, COALESCE(s.name, '') AS subject_name
            FROM question_errors e
            LEFT JOIN question_error_details d ON d.error_id = e.id
            LEFT JOIN topics t ON t.id = e.topic_id
            LEFT JOIN subjects s ON s.id = e.subject_id
            ORDER BY e.id;
            """);
        string DifficultyLabel(string? value) => value switch
        {
            "easy" => "Kolay",
            "hard" => "Zor",
            "normal" => "Orta",
            "" => "",
            _ => value!
        };

        var sb = new StringBuilder();
        sb.AppendLine("Id;Ders;Konu;Soru;Hata Nedeni;Cözüm Notu;Zorluk;Durum;Tekrar Tarihi;Kayit");
        foreach (var row in rows)
        {
            sb.AppendLine(string.Join(";",
                Csv(row.Id.ToString(CultureInfo.InvariantCulture)),
                Csv(row.Text("subject_name")),
                Csv(row.Text("topic_name")),
                Csv(row.Text("question_text")),
                Csv(row.Text("mistake_reason")),
                Csv(row.Text("solution_note")),
                Csv(DifficultyLabel(row.Text("difficulty"))),
                Convert.ToInt32(row.Number("is_mastered")) == 1 ? "Çözüldü" : "Açık",
                Csv(row.Text("next_review_at")),
                Csv(row.Text("created_at"))));
        }

        await File.WriteAllTextAsync(path, sb.ToString(), new UTF8Encoding(true), cancellationToken);
        return path;
    }

    /// <summary>Haftalık planı Markdown tablosu olarak dışa aktarır.</summary>
    public async Task<string> ExportWeeklyPlanAsync(
        DateOnly weekStart, IReadOnlyList<StudyPlanService.PlanBlock> blocks,
        string? directory = null, CancellationToken cancellationToken = default)
    {
        directory = await ResolveDirectoryAsync(directory);
        Directory.CreateDirectory(directory);
        // Aynı hafta için ikinci dışa aktarma önceki dosyayı ezmesin:
        // dosya adına zaman damgası + GUID eklenir (yanlış defteri ile aynı kural).
        var path = Path.Combine(directory,
            $"haftalik_plan_{StudyPlanService.WeekKey(weekStart)}_{DateTime.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.md");

        var sb = new StringBuilder();
        sb.AppendLine($"# Haftalık Plan — {weekStart:dd.MM.yyyy} – {weekStart.AddDays(6):dd.MM.yyyy}");
        sb.AppendLine();
        sb.AppendLine("| Gün | Saat | Süre | Kategori | Başlık | Not | Durum |");
        sb.AppendLine("|---|---|---|---|---|---|---|");
        string[] dayNames = ["Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi", "Pazar"];
        foreach (var group in blocks.OrderBy(b => b.DayOffset).ThenBy(b => b.SortOrder).GroupBy(b => b.DayOffset))
        {
            foreach (var block in group)
            {
                var day = group.Key >= 0 && group.Key <= 6 ? dayNames[group.Key] : group.Key.ToString();
                sb.AppendLine(
                    $"| {Md(day)} | {Md(block.StartTime ?? "—")} | {(block.DurationMinutes is { } m ? $"{m} dk" : "—")} | " +
                    $"{Md(block.Category)} | {Md(block.Title)} | {Md(string.IsNullOrWhiteSpace(block.Note) ? "" : block.Note)} | " +
                    $"{(block.IsDone ? "✅" : "☐")} |");
            }
        }

        await File.WriteAllTextAsync(path, sb.ToString(), new UTF8Encoding(true), cancellationToken);
        return path;
    }

    private static string Csv(string? value)
    {
        value ??= "";
        // Excel/CSV açılışında formül olarak çalıştırılabilecek ön ekleri
        // apostrof ile nötralize et; kullanıcı metni korunur. Boşluk/sekme
        // DIŞINDA CR/LF de atlanır: "\\r\\n=2+2" gibi satır başıyla gelen
        // formül yükleri de nötralize edilir.
        var firstSignificant = 0;
        while (firstSignificant < value.Length && value[firstSignificant] is ' ' or '\t' or '\r' or '\n')
        {
            firstSignificant++;
        }
        if (firstSignificant < value.Length && value[firstSignificant] is '=' or '+' or '-' or '@')
        {
            value = "'" + value;
        }
        var needsQuotes = value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r');
        return needsQuotes ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
    }

    private static string Md(string value) => value.Replace("|", "\\|").Replace("\n", " ");
}
