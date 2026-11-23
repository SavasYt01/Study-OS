namespace StudyOS.App.Services;

/// <summary>
/// Kapsam seçimlerine göre başlangıç derslerini üretir. Ders adları genel müfredat
/// başlıklarıdır; telifli içerik veya platform markası içermez.
/// </summary>
public static class SubjectCatalog
{
    public static readonly IReadOnlyList<string> TytSubjects =
    [
        "Türkçe", "Matematik", "Geometri", "Fizik", "Kimya",
        "Biyoloji", "Tarih", "Coğrafya", "Felsefe", "Din Kültürü"
    ];

    public static readonly IReadOnlyList<string> SchoolSubjects =
    [
        "Türkçe", "Matematik", "Geometri", "Fizik", "Kimya",
        "Biyoloji", "Tarih", "Coğrafya", "İngilizce"
    ];

    private static readonly Dictionary<string, string[]> AytSubjects = new(StringComparer.OrdinalIgnoreCase)
    {
        ["sayisal"] = ["Matematik", "Geometri", "Fizik", "Kimya", "Biyoloji"],
        ["sozel"] = ["Türk Edebiyatı", "Tarih", "Coğrafya", "Felsefe", "Din Kültürü"],
        ["esit_agirlik"] = ["Matematik", "Türk Edebiyatı", "Tarih", "Coğrafya"],
        ["dil"] = ["Türk Edebiyatı", "İngilizce", "Dil ve Edebiyat"]
    };

    public static IEnumerable<(string Name, string Category)> Build(Models.StudentProfile profile,
        IEnumerable<Models.SchoolSlot> schoolSlots)
    {
        if (profile.ScopeSchool)
        {
            foreach (var name in SchoolSubjects)
            {
                yield return (name, "school");
            }

            foreach (var name in schoolSlots
                         .Select(s => s.SubjectName.Trim())
                         .Where(n => n.Length > 0)
                         .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                yield return (name, "school");
            }
        }

        if (profile.ScopeTyt)
        {
            foreach (var name in TytSubjects)
            {
                yield return (name, "tyt");
            }
        }

        if (profile.ScopeAyt && profile.ScoreType is { } scoreType &&
            AytSubjects.TryGetValue(scoreType, out var names))
        {
            foreach (var name in names)
            {
                yield return (name, "ayt");
            }
        }

        if (profile.ScopeEnglish)
        {
            yield return ("İngilizce", "english");
        }

        if (profile.ScopeCoding)
        {
            yield return ("Yazılım / C#", "coding");
        }
    }
}
