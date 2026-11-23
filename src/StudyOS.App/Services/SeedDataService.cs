using StudyOS.App.Data;

namespace StudyOS.App.Services;

/// <summary>
/// Ders/konu ve öğrenme rotası başlangıç verileri. WHERE NOT EXISTS ile
/// idempotenttir; her açılışta çalıştırılabilir, kopya oluşturmaz.
/// </summary>
public sealed class SeedDataService(EntityRepository repository)
{
    private static readonly string[] TopicTemplates = ["Temel kavramlar", "Uygulama ve alıştırma", "Tekrar ve pekiştirme"];

    private static readonly string[] CodingSteps =
    [
        "C# temelleri: değişkenler ve tipler",
        "Karar yapıları ve döngüler",
        "Metotlar ve parametreler",
        "Sınıflar ve nesneler",
        "Koleksiyonlar ve LINQ",
        "Mini proje: görev takipçisi"
    ];

    private static readonly string[] EnglishSteps =
    [
        "A1: temel selamlaşma ve tanışma",
        "A1: sayılar, zaman ve günlük rutin",
        "A2: kısa okuma ve anlama",
        "A2: geçmiş zaman alıştırmaları"
    ];

    public async Task<int> SeedAsync()
    {
        var inserted = 0;
        var subjects = await repository.QueryAsync("SELECT id FROM subjects ORDER BY id");
        foreach (var subject in subjects)
        {
            foreach (var name in TopicTemplates)
            {
                inserted += await repository.ExecuteAsync(
                    """
                    INSERT INTO topics (subject_id, name, status, mastery_percent)
                    SELECT $subject, $name, 'not_started', 0
                    WHERE NOT EXISTS (
                        SELECT 1 FROM topics WHERE subject_id = $subject AND name = $name
                    );
                    """,
                    ("$subject", subject.Id), ("$name", name));
            }
        }

        inserted += await SeedStepsAsync("coding", CodingSteps);
        inserted += await SeedStepsAsync("english", EnglishSteps);
        return inserted;
    }

    private async Task<int> SeedStepsAsync(string track, IEnumerable<string> titles)
    {
        var inserted = 0;
        var order = 1;
        foreach (var title in titles)
        {
            inserted += await repository.ExecuteAsync(
                """
                INSERT INTO learning_steps (track, title, status, sort_order)
                SELECT $track, $title, 'not_started', $order
                WHERE NOT EXISTS (
                    SELECT 1 FROM learning_steps WHERE track = $track AND title = $title
                );
                """,
                ("$track", track), ("$title", title), ("$order", order++));
        }
        return inserted;
    }
}
