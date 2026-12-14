using System.Diagnostics;
using System.Text.RegularExpressions;
using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>Tek bir kontrol kuralının sonucu.</summary>
public sealed record CodeCheckResult(string Description, bool Passed, string Note);

/// <summary>
/// Bir kod değerlendirmesinin tüm sonucu. <see cref="Status"/>
/// code_attempts tablosundaki status sütunuyla aynı değerleri taşır:
/// passed / failed / error / timeout / blocked.
/// </summary>
public sealed record CodeEvaluation(
    string TaskKey,
    bool Passed,
    double Score,
    string Status,
    IReadOnlyList<CodeCheckResult> Checks,
    string Feedback,
    long AttemptId,
    int DurationMs)
{
    public int PassedCount => Checks.Count(c => c.Passed);
    public int TotalCount => Checks.Count;
}

/// <summary>
/// Faz 7 — Öğrenci kodunun görev tanımındaki desen kontrollerine göre
/// değerlendirilmesi. Bu servis kodu DERLEMEZ veya ÇALIŞTIRMAZ; kontroller
/// kaynak kod üzerinde desen araması yapar ve sınırlarını UI'da açıkça
/// belirtir. Gerçek derleme/çalıştırma ileride ayrı, izole bir runner'a
/// bırakılmıştır (bkz. docs/roadmap KOD_DEGERLENDIRME_NOTU).
/// </summary>
public sealed partial class CodeEvaluationService(EntityRepository repository)
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromMilliseconds(250);

    public async Task<CodeEvaluation> EvaluateAsync(
        string taskKey, string code, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(taskKey))
            throw new ArgumentException("Görev anahtarı boş olamaz.", nameof(taskKey));

        var stopwatch = Stopwatch.StartNew();
        var (status, checks, feedback, passed) = Inspect(taskKey, code);
        stopwatch.Stop();

        var attemptId = await repository.ExecuteInTransactionAsync(async db =>
        {
            var id = await db.InsertAsync("code_attempts", new Dictionary<string, object?>
            {
                ["task_key"] = taskKey,
                ["mode"] = "check",
                ["code"] = code ?? "",
                ["status"] = status,
                ["output"] = feedback.Length > 4000 ? feedback[..4000] : feedback,
                ["error"] = "",
                ["duration_ms"] = stopwatch.ElapsedMilliseconds
            });
            return id;
        }, cancellationToken);

        return new CodeEvaluation(taskKey, passed, checks.Count == 0 ? 0 : (double)checks.Count(c => c.Passed) / checks.Count,
            status, checks, feedback, attemptId, (int)stopwatch.ElapsedMilliseconds);
    }

    private static (string Status, IReadOnlyList<CodeCheckResult> Checks, string Feedback, bool Passed) Inspect(
        string taskKey, string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return ("error", [],
                "Kod boş. Görev açıklamasını oku ve başlangıç kodu üzerinde çalışmaya başla.", false);
        }

        if (UnbalancedBraces(code))
        {
            return ("error", [],
                "Süslü parantezler { } dengede değil. Kodun tamamını seçip parantez çiftlerini kontrol et; " +
                "çoğu düzenleyicide imleci parantez üzerine getirdiğinde çifti vurgulanır.", false);
        }

        var checks = new List<CodeCheckResult>();

        // Yerel metot adımları için katalogdan tanımı bul; bulunamazsa genel kontroller.
        var step = FindStep(taskKey);
        if (step is not null)
        {
            foreach (var check in step.Checks)
            {
                var ok = Matches(code, check.Pattern);
                checks.Add(new CodeCheckResult(check.Description, ok,
                    ok ? "Bulundu." : $"Beklenen desen kodda yok: {check.Pattern}"));
            }
        }

        // Her durumda uygulanan genel kalite kontrolleri.
        checks.Add(new CodeCheckResult("Kod sonlandırılmış (noktalı virgül sayısı > 0)",
            code.Count(c => c == ';') > 0,
            "C# ifadeleri noktalı virgülle biter."));

        var passed = checks.Count > 0 && checks.All(c => c.Passed);
        var score = checks.Count == 0 ? 0.0 : (double)checks.Count(c => c.Passed) / checks.Count;
        var failed = checks.Where(c => !c.Passed).ToList();

        string feedback;
        if (passed)
        {
            feedback = $"Görev tamamlandı: {checks.Count} kontrolün tamamı geçti. " +
                       (step?.ConceptNote ?? "Aynı deseni farklı bir problemi çözerken de kullanabilirsin.");
        }
        else if (step is not null)
        {
            feedback = $"{checks.Count - failed.Count}/{checks.Count} kontrol geçti. " +
                       $"İpucu: {step.Hint} " +
                       "Eksik kontrol(ler): " + string.Join("; ", failed.Select(c => c.Description)) + ".";
        }
        else
        {
            feedback = $"{checks.Count - failed.Count}/{checks.Count} kontrol geçti. " +
                       "Eksik kontrol(ler): " + string.Join("; ", failed.Select(c => c.Description)) + ".";
        }

        return (passed ? "passed" : "failed", checks, feedback, passed);
    }

    /// <summary>task_key biçimi "proje-adimi": hesap-makinesi:hm-1 gibi.</summary>
    private static ProjectStepDefinition? FindStep(string taskKey)
    {
        var parts = taskKey.Split(':', 2);
        if (parts.Length != 2) return null;
        var project = SoftwareProjectCatalog.Find(parts[0]);
        return project?.Steps.FirstOrDefault(s => string.Equals(s.Key, parts[1], StringComparison.OrdinalIgnoreCase));
    }

    private static bool Matches(string code, string pattern)
    {
        try
        {
            return Regex.IsMatch(code, pattern, RegexOptions.None, RegexTimeout);
        }
        catch (RegexParseException)
        {
            return false;
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }

    private static bool UnbalancedBraces(string code)
    {
        // Yazı ve karakter sabitlerinin içindeki parantezleri saymamak için
        // kaba bir temizleme: string ve char literallerini at.
        var cleaned = StripLiterals().Replace(code, string.Empty);
        var balance = 0;
        foreach (var ch in cleaned)
        {
            if (ch == '{') balance++;
            else if (ch == '}') balance--;
            if (balance < 0) return true;
        }
        return balance != 0;
    }

    [GeneratedRegex(@"""(?:\\.|[^""\\])*""|'(?:\\.|[^'\\])*'|//.*|/\*[\s\S]*?\*/")]
    private static partial Regex StripLiterals();
}
