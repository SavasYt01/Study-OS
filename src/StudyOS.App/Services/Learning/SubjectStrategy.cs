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
            ["tyt-geometri"] = new(
                "tyt-geometri", "Geometri dersi",
                "Geometride önce şekli temiz çiz, verilen açı/uzunlukları şekil üzerine işle, sonra yardımcı doğru gerekiyorsa ekle.",
                "Verilen bütün açıları ve eşitlikleri şekil üzerine işaretlemeden işleme başlama.",
                "Şekil ve kural adımı", true, false, false),
            ["ayt-matematik"] = new(
                "ayt-matematik", "AYT Matematik dersi",
                "AYT'de tanım aralığı, işaret tablosu ve grafik yorumunu birlikte düşün. Her formülün geçerlilik şartını kontrol et.",
                "Denklem köklerini veya logaritma/limit sonucunu bulduktan sonra mutlaka tanım aralığına uygun mu diye test et.",
                "Analitik çözüm adımı", true, false, false),
            ["tyt-turkce"] = new(
                "tyt-turkce", "Türkçe dersi",
                "Türkçede önce soru kökünü oku, ardından metindeki anahtar ifadeleri bağlam içinde değerlendir.",
                "Kendi yorumunu değil metnin açıkça söylediğini temel al; şıkları eleyerek ilerle.",
                "Bağlam gerekçesi", true, false, false),
            ["tyt-fizik"] = new(
                "tyt-fizik", "Fizik dersi",
                "Fizikte önce olayı zihninde canlandır, verilen büyüklüklerin birimlerini yaz, sonra uygun yasayı uygula.",
                "Skaler/vektörel yönü ve birim tutarlılığını kontrol etmeyi unutma.",
                "Yasa ve birim çözümü", true, false, false),
            ["tyt-kimya"] = new(
                "tyt-kimya", "Kimya dersi",
                "Kimyada atom/tür yapısını belirlemeden bağ veya özellik yorumu yapma; istisnaları not al.",
                "Periyodik eğilimlerde ve bağ türlerinde önce atom numarasından katman/tür sınıfını belirle.",
                "Kavramsal gerekçe", true, false, false),
            ["tyt-biyoloji"] = new(
                "tyt-biyoloji", "Biyoloji dersi",
                "Biyolojide yapıyı görevle ilişkilendir; kavram haritası mantığıyla benzer sistemleri karşılaştır.",
                "Organel/molekül sorularında önce prokaryot-ökaryot veya organik-inorganik ayrımını yap.",
                "Biyolojik gerekçe", true, false, false),
            ["tyt-tarih"] = new(
                "tyt-tarih", "Tarih dersi",
                "Tarihte olayları yer, zaman ve neden-sonuç zinciri içinde, dönemin kendi şartlarıyla değerlendir.",
                "Kronolojik sırayı ve değişen kurumların amacını birlikte düşün.",
                "Neden-sonuç açıklaması", true, false, false),
            ["tyt-cografya"] = new(
                "tyt-cografya", "Coğrafya dersi",
                "Coğrafyada dağılış ilkesini ve mutlak-göreceli konum farkını harita üzerinde hayal ederek çalış.",
                "Enlem etkisiyle yükselti/denizellik etkisini birbirinden ayır.",
                "Harita ve konum yorumu", true, false, false),
            ["ingilizce-a1"] = new(
                "ingilizce-a1", "İngilizce dersi",
                "İngilizcede kelimeyi tek başına değil cümle içinde öğren. Önce kalıbı oku, sonra kendi cümlende kullan.",
                "Boşluğu doldurmadan önce cümlenin Türkçesini düşün; kelimeyi bir örnekle kendine tekrar et.",
                "Örnek cümle", true, true, false),
            ["ingilizce-a2"] = new(
                "ingilizce-a2", "İngilizce A2 dersi",
                "A2'de zaman kiplerini ve bağlaçları cümle içinde karşılaştırarak öğren; okuma ve dinlemeyle pekiştir.",
                "Zaman zarflarını (yesterday, already, going to) kontrol ederek doğru yapıyı seç.",
                "Örnek cümle", true, true, false),
            ["csharp-baslangic"] = new(
                "csharp-baslangic", "Yazılım dersi (C#)",
                "Kod dersinde akış: kodu oku, çıktısını tahmin et, gerekçeni yaz, sonra kontrol et. Tahmin etmek okumanın kendisinden öğreticidir.",
                "Kodu satır satır oku; her satırın ne yaptığını söyle. Çalıştırmadan önce çıktıyı tahmin et; kodu panoya kopyalayıp kendi ortamında da deneyebilirsin.",
                "Beklenen çıktı ve açıklaması", true, false, true),
            ["web-temelleri"] = new(
                "web-temelleri", "Web Geliştirme dersi",
                "HTML iskeleti, CSS görünümü ve JavaScript etkileşimi olarak üç katmanı ayırarak öğren.",
                "Her etiketin/seçicinin sayfada nasıl sonuç ürettiğini tahmin ederek ilerle.",
                "Örnek kod ve çıktı", true, false, true),
            ["tyt-felsefe"] = new(
                "tyt-felsefe", "Felsefe dersi",
                "Felsefede önce kavramı tanımla, ardından savunulan tezi ve gerekçesini ayır.",
                "Tezin öncül ve sonucu arasında mantık ilişkisi kur; karşıt görüşü de dikkate al.",
                "Tez-gerekçe analizi", true, false, false),
            ["tyt-din-kulturu"] = new(
                "tyt-din-kulturu", "Din Kültürü dersi",
                "Din Kültürü dersinde önce kavramı ve bağlamını öğren, sonra ibadet veya kural ile günlük yaşam arasındaki ilişkiyi kur.",
                "Kavramı kendi cümlelerinle açıkla; istisna ve ayrıntıları not et.",
                "Kavram ve bağlam açıklaması", true, false, false),
            ["ayt-fizik"] = new(
                "ayt-fizik", "AYT Fizik dersi",
                "AYT fizik sorularında verilenleri vektörel büyüklük ve birimleriyle yaz, sonra uygun yasayı seç.",
                "Sonucu birim ve işaret açısından kontrol et; ara adımlarda varsayımları yaz.",
                "Yasa ve vektör çözümü", true, false, false),
            ["ayt-kimya"] = new(
                "ayt-kimya", "AYT Kimya dersi",
                "AYT kimyada türün yapısını ve bağ etkileşimini belirlemeden hesap veya özellik yorumu yapma.",
                "Birimleri ve mol oranlarını yaz; seyreltme ve denge sorularında korunan niceliği kontrol et.",
                "Mol ve denge çözümü", true, false, false),
            ["ayt-biyoloji"] = new(
                "ayt-biyoloji", "AYT Biyoloji dersi",
                "AYT biyolojide yapı-görev ilişkisini kur; süreçleri adım adım sırala.",
                "Kalıtım sorularında genotip ve fenotip ayrımını olasılıklarla birlikte yaz.",
                "Biyolojik süreç çözümü", true, false, false),
            ["ayt-edebiyat"] = new(
                "ayt-edebiyat", "AYT Edebiyat dersi",
                "AYT edebiyat metinlerinde önce tür ve bakış açısını belirle, sonra unsuru metindeki karşılığıyla göster.",
                "Kafiye, redif veya bakış açısı gibi unsurları metinden örnekle kanıtla.",
                "Metin kanıtı", true, false, false),
            ["python-temel"] = new(
                "python-temel", "Python dersi",
                "Python dersinde kodu satır satır oku, çıktısını tahmin et, sonra gerekçeni yaz.",
                "Girintileme, tür dönüşümü ve döngü koşullarını ayrı ayrı kontrol et; kodu kendi ortamında da deneyebilirsin.",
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
