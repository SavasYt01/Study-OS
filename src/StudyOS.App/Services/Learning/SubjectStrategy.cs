namespace StudyOS.App.Services.Learning;

/// <summary>
/// Konu-tipe özgü öğretim stratejisi (Faz 4). Kısım 6 kuralı: her ders aynı
/// genel akışı izler ama rota tipine göre vurgu, etiket ve yönlendirme değişir.
/// Tümü deterministik rota anahtarı eşlemesidir; "anlam analizi" iddiası yoktur.
/// </summary>
public sealed record SubjectStrategy(
    string TrackKey,
    string StrategyLabel,
    string IntroGuidance,
    string PracticeGuidance,
    string SolutionStepLabel,
    bool ShowSolutionSteps,
    bool EncouragesVocabularyReview,
    bool IsCodeOriented)
{
    public static SubjectStrategy Default { get; } = new(
        "", "Genel ders",
        "Bu dersin akışı: önce kavramın mantığı, sonra örnek, ardından uygulama ve mini test.",
        "Soruyu önce kendi cümlelerinle özetle; sonra çözmeye başla.",
        "Çözüm", true, false, false);
}

public static class SubjectStrategyCatalog
{
    private static readonly Dictionary<string, SubjectStrategy> Strategies =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["tyt-matematik"] = new(
                "tyt-matematik", "Matematik dersi",
                "Matematikte sıra şöyle: işlemin mantığını anla, adım adım çözümü yaz, sonucu kontrol et. Bir adımı atlamadan ilerle.",
                "Önce işlem sırasını yaz (parantez → üs → çarpma/bölme → toplama/çıkarma), sonra hesapla. Hesap makinesi yok: zihinden ve kâğıtta çöz.",
                "Adım adım çözüm", true, false, false),
            ["ingilizce-a1"] = new(
                "ingilizce-a1", "İngilizce dersi",
                "İngilizcede kelimeyi tek başına değil cümle içinde öğren. Önce kalıbı oku, sonra kendi cümlende kullan.",
                "Boşluğu doldurmadan önce cümlenin Türkçesini düşün; kelimeyi bir örnekle kendine tekrar et.",
                "Örnek cümle", true, true, false),
            ["csharp-baslangic"] = new(
                "csharp-baslangic", "Yazılım dersi (C#)",
                "Kod dersinde akış: kodu oku, çıktısını tahmin et, gerekçeni yaz, sonra kontrol et. Tahmin etmek okumanın kendisinden öğreticidir.",
                "Kodu satır satır oku; her satırın ne yaptığını söyle. Çalıştırmadan önce çıktıyı tahmin et; kodu panoya kopyalayıp kendi ortamında da deneyebilirsin.",
                "Beklenen çıktı ve açıklaması", true, false, true)
        };

    /// <summary>Rota anahtarına göre strateji; eşleşme yoksa genel varsayılan (uydurma yok).</summary>
    public static SubjectStrategy For(string? trackKey)
    {
        if (string.IsNullOrWhiteSpace(trackKey)) return SubjectStrategy.Default;
        return Strategies.TryGetValue(trackKey, out var strategy)
            ? strategy
            : SubjectStrategy.Default;
    }
}
