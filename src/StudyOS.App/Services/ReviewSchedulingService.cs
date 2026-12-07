namespace StudyOS.App.Services;

/// <summary>
/// Aralıklı tekrar için tek ve deterministik algoritma. Anki benzeri bir
/// merdiven kullanır; ağ isteği, gizli durum veya rastgelelik içermez.
/// </summary>
public static class ReviewSchedulingService
{
    public static readonly int[] Ladder = [1, 3, 7, 14, 30];

    public static readonly string[] ErrorReasons =
    [
        "Bilinmiyor",
        "Bilgi eksikliği",
        "İşlem hatası",
        "Dikkat hatası",
        "Soruyu yanlış anlama",
        "Zaman yönetimi",
        "Formül unutma",
        "Çözüm yöntemini bulamadım"
    ];

    public static readonly (int Quality, string Label)[] Ratings =
    [
        (0, "Tekrar edemedim"),
        (1, "Zorlandım"),
        (2, "Hatırladım"),
        (3, "Kolay hatırladım")
    ];

    /// <summary>Doğru cevabın tek kalite değeri. SRS yazımlarının tamamı bunu kullanır.</summary>
    public const int CorrectAnswerQuality = 3;

    /// <summary>Doğru cevapların merdiveni boşlamadan geçtiği tek hesaplama yolu.</summary>
    public static (int IntervalDays, int Repetitions) ScheduleCorrectAnswer(int repetitions) =>
        Schedule(CorrectAnswerQuality, repetitions);

    /// <summary>Doğru cevap için geçmiş/olay kayıtlarında kullanılan tek etiket.</summary>
    public static string CorrectAnswerLabel =>
        Ratings.First(r => r.Quality == CorrectAnswerQuality).Label;

    /// <summary>Verilen değerlendirme ve tekrar sayısı için sonraki aralığı hesaplar.</summary>
    public static (int IntervalDays, int Repetitions) Schedule(int quality, int repetitions)
    {
        if (quality is < 0 or > 3)
        {
            throw new ArgumentOutOfRangeException(nameof(quality), "Tekrar kalitesi 0-3 arasında olmalıdır.");
        }

        var baseIndex = quality switch
        {
            0 => 0,
            1 => 1,
            2 => 2,
            _ => 3
        };
        var index = quality == 0
            ? 0
            : Math.Clamp(Math.Max(baseIndex, Math.Max(0, repetitions)), 0, Ladder.Length - 1);
        var nextRepetitions = quality == 0
            ? 0
            : Math.Min(Math.Max(0, repetitions) + 1, Ladder.Length - 1);
        return (Ladder[index], nextRepetitions);
    }

    /// <summary>Hata nedenine göre öğrenciye verilen yönlendirici çözüm notu.</summary>
    public static string Guidance(string? reason) => reason switch
    {
        "Bilgi eksikliği" => "Konu anlatımındaki öğrenme hedeflerini ve temel anlatımı baştan oku.",
        "İşlem hatası" => "Çözüm adımlarını yavaşça tekrar yap; her ara işlemi ayrıca kontrol et.",
        "Dikkat hatası" => "Soruda istenen değeri, birimleri ve 'olmayan' ifadelerini yeniden oku.",
        "Soruyu yanlış anlama" => "Soru kökündeki anahtar kelimeleri işaretle, sonra çözümü yeniden kur.",
        "Zaman yönetimi" => "Bu soru için ayrı bir süre belirle ve aynı soruyu tekrar çöz.",
        "Formül unutma" => "KURALLAR bölümündeki formülü yeniden yaz ve yerine koyarak çöz.",
        "Çözüm yöntemini bulamadım" => "Benzer çözümlü örneği inceleyip hangi adımın başlangıç noktası olduğunu işaretle.",
        _ => "Konu anlatımını ve çözümlü örneği tekrar inceleyip soruyu yeniden çöz."
    };
}
