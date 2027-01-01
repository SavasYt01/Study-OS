using System.Text;
using StudyOS.App.Services.Learning;

namespace StudyOS.App.Services.Learning.Tutor;

/// <summary>Faz 18-B — Context Builder girdisi (servis katmanında hazırlanır).</summary>
public sealed record TutorContextInput(
    string Mode,
    StudentContext Student,
    string? TopicTitle = null,
    string? TopicContextText = null,
    string? TeachingPackText = null,
    string? ActiveStepText = null,
    IReadOnlyList<MisconceptionSummary>? TopicMisconceptions = null,
    IReadOnlyList<ChatTurn>? RecentTurns = null,
    string? StudentGoalNote = null,
    string? StudentSnapshotText = null,
    string? ScreenLabel = null);

/// <summary>
/// Faz 18-B — Modelle/kural motoruyla paylaşılacak bağlamı üretir.
///
/// Kurallar:
/// • Bağlam seçimi konuya ve işe göre önceliklidir; bütün veritabanı gönderilmez.
/// • Sert karakter bütçesi vardır; aşımda deterministik kırpma yapılır.
/// • Yalnızca beyaz alanlar girer: API anahtarı, ham hata yığını, PII asla yoktur.
/// </summary>
public static class TutorContextBuilder
{
    public const int MaxContextChars = 8000;
    public const int MaxRecentTurns = 10;

    public static string Build(TutorContextInput input)
    {
        var sections = new List<(int Priority, string Text)>();

        if (!string.IsNullOrWhiteSpace(input.TopicTitle))
        {
            sections.Add((1, "AKTİF KONU\n" + input.TopicTitle));
        }

        if (!string.IsNullOrWhiteSpace(input.TopicContextText))
        {
            sections.Add((2, "KONU İÇERİĞİ (kaynak)\n" + input.TopicContextText));
        }

        if (!string.IsNullOrWhiteSpace(input.TeachingPackText))
        {
            sections.Add((3, "ÖĞRETİM PAKETİ\n" + input.TeachingPackText));
        }

        if (!string.IsNullOrWhiteSpace(input.ActiveStepText))
        {
            sections.Add((4, "AKTİF DERS ADIMI\n" + input.ActiveStepText));
        }

        if (input.TopicMisconceptions is { Count: > 0 } misconceptions)
        {
            var lines = misconceptions.Take(5)
                .Select(m => $"• {m.Label} (x{m.Count})");
            sections.Add((5, "BU KONUDA GÖZLENEN HATALAR\n" + string.Join("\n", lines)));
        }

        // Faz 34 — Billy her yerde: yanıtın bağlanacağı ekran.
        if (!string.IsNullOrWhiteSpace(input.ScreenLabel))
        {
            sections.Add((6, "EKRAN BAĞLAMI\nÖğrenci şu an bu ekranda: " + input.ScreenLabel +
                "; yanıtını bu ekranın işine göre uyarla."));
        }

        // Faz 34 — gerçek ilerleme snapshot'ı (kendi başlığıyla gelir).
        if (!string.IsNullOrWhiteSpace(input.StudentSnapshotText))
        {
            sections.Add((7, input.StudentSnapshotText));
        }

        sections.Add((8, "ÖĞRENCİ DURUMU\n" + BuildStudentLine(input.Student, input.StudentGoalNote)));

        var turns = (input.RecentTurns ?? []).TakeLast(MaxRecentTurns).ToList();
        if (turns.Count > 0)
        {
            var transcript = string.Join("\n", turns.Select(t =>
                (t.Role == "user" ? "Öğrenci: " : "Öğretmen: ") + t.Content));
            sections.Add((9, "SON KONUŞMA\n" + transcript));
        }

        return ComposeWithBudget(sections, MaxContextChars);
    }

    /// <summary>Öğrencinin hedef/öncelik bilgisi (düzenlenebilir profil verisinden).</summary>
    public static string BuildStudentLine(StudentContext student, string? goalNote = null)
    {
        var parts = new List<string>
        {
            $"Bekleyen tekrar: {student.PendingReviews}",
            $"Açık görev: {student.OpenTasks}",
            $"Ustalaşmamış kart: {student.UnmasteredCards}"
        };
        if (student.WeakTopics.Count > 0)
        {
            parts.Add("Zayıf konular: " + string.Join(", ", student.WeakTopics.Take(5)));
        }
        if (!string.IsNullOrWhiteSpace(goalNote))
        {
            parts.Add("Hedef: " + goalNote);
        }
        return string.Join(" · ", parts);
    }

    /// <summary>
    /// Bölümleri öncelik sırasıyla birleştirir; bütçe aşılırsa kalan alanı
    /// keser ve alt öncelikli bölümleri atlar (deterministik kırpma).
    /// </summary>
    public static string ComposeWithBudget(IReadOnlyList<(int Priority, string Text)> sections, int maxChars)
    {
        var sb = new StringBuilder();
        foreach (var section in sections.OrderBy(s => s.Priority))
        {
            var separator = sb.Length == 0 ? "" : "\n\n";
            var remaining = maxChars - sb.Length - separator.Length;
            if (remaining <= 0) break;

            var text = section.Text;
            if (text.Length > remaining)
            {
                // Bölüm bütçeye sığmıyorsa kesilir; sonraki (alt öncelikli) bölümler atlanır.
                sb.Append(separator);
                sb.Append(text, 0, Math.Max(0, remaining - 1));
                sb.Append('…');
                break;
            }

            sb.Append(separator);
            sb.Append(text);
        }

        return sb.ToString();
    }
}
