using StudyOS.App.Models;

namespace StudyOS.App.Services;

/// <summary>
/// Study OS'a ait özgün Türkçe ders metinleri ve yalnızca erişim durumu doğrulanmış
/// dış kaynak bağlantıları. Hiçbir ücretli içerik, logo veya kopyalanmış metin içermez.
/// </summary>
public static class EducationContentCatalog
{
    public const string VerificationDate = "2026-11-23";

    public static readonly IReadOnlyList<TrackSeed> Tracks =
    [
        new("tyt-matematik", "TYT Matematik", "Temel matematik konuları; özgün anlatım, örnek ve mini testlerle.", "TYT", "tr", "", 0),
        new("ingilizce-a1", "İngilizce A1", "Avrupa Dil Çerçevesi A1 düzeyi; Türkçe açıklama, İngilizce pratik.", "Dil", "en", "A1", 1),
        new("csharp-baslangic", "C# Başlangıç", "C# ile programlamaya adım adım giriş; kod, açıklama ve alıştırma.", "Yazılım", "tr", "", 2)
    ];

    public static readonly IReadOnlyList<ResourceSeed> Resources =
    [
        R("mebi", "MEBİ – Bireysel Öğrenme Platformu", "Millî Eğitim Bakanlığı'nın resmî bireysel öğrenme platformu. İçeriklerin bir bölümü EBA/e-Devlet oturumu isteyebilir.",
            "Millî Eğitim Bakanlığı", "https://mebi.eba.gov.tr/", "Genel", "", "TYT,AYT", "tr", "", "Lesson", "FreeWithAccount", true,
            "Resmî kamu platformu", "MEBİ", "ExternalLink", true, VerificationDate, "Açılış sayfası doğrulandı; içerik erişimi oturum gerektirebilir",
            "Oturum açma atlanmaz; bağlantı yalnızca resmî siteyi açar.", 0),
        R("ogm-materyal", "OGM Materyal", "Millî Eğitim Bakanlığı Öğretmen Yetiştirme ve Geliştirme Genel Müdürlüğü materyal portalı.",
            "MEB ÖGM", "https://ogmmateryal.eba.gov.tr/", "Genel", "", "TYT,AYT", "tr", "", "Documentation", "FreeWithAccount", true,
            "Resmî kamu platformu", "MEB ÖGM", "ExternalLink", true, VerificationDate, "Kısmen doğrulandı",
            "Site başlığı doğrulandı; içerik listesi oturum veya tarayıcı oturumu gerektirebilir.", 1),
        R("ogm-yks", "OGM YKS Konu Anlatım", "YKS konu anlatım bölümü; resmî materyal portali üzerinde sunulur.",
            "MEB ÖGM", "https://ogmmateryal.eba.gov.tr/yks-konu-anlatim", "Matematik", "", "AYT,TYT", "tr", "", "Lesson", "FreeWithAccount", true,
            "Resmî kamu platformu", "MEB ÖGM", "ExternalLink", true, VerificationDate, "Kısmen doğrulandı",
            "Sayfa başlığı doğrulandı; içerik erişimi oturum gerektirebilir.", 2),
        R("khan-tr", "Khan Academy Türkçe", "Türkçe video ve alıştırmalar. Erişim durumu bu ortamda doğrulanamadı; ücretsiz olduğu varsayılmaz.",
            "Khan Academy", "https://www.khanacademy.org.tr/", "Genel", "", "Genel", "tr", "", "Video", "Unknown", false,
            "Bilinmiyor", "Khan Academy", "ExternalLink", false, null, "Doğrulanamadı",
            "Bağlantı bu ortamda açılamadı. Kullanıcı erişimi kendi görecek; ücretsiz etiketi verilmez.", 3),
        R("bc-free", "British Council – Free resources", "İngilizce okuma, dinleme, kelime ve dilbilgisi etkinliklerinin ücretsiz giriş sayfası.",
            "British Council", "https://learnenglish.britishcouncil.org/free-resources", "İngilizce", "", "Dil", "en", "A1-C2", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "British Council LearnEnglish", "ExternalLink", true, VerificationDate, "Doğrulandı",
            "Etkinlik sayfası ücretsiz olarak yayımlanıyor; bazı etkinlikler hesap isteyebilir. İçerik kopyalanmaz, bağlantı açılır.", 4),
        R("cambridge-activities", "Cambridge English – Activities for learners", "CEFR düzeyine göre filtrelenebilen ücretsiz İngilizce etkinlikleri (A1–C2).",
            "Cambridge English", "https://www.cambridgeenglish.org/learning-english/activities-for-learners/", "İngilizce", "", "Dil", "en", "A1-C2", "Exercise", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Cambridge English", "ExternalLink", true, VerificationDate, "Doğrulandı",
            "Etkinlik listesi ve seviye filtreleri doğrulandı. Yalnızca dış bağlantı olarak açılır.", 5),
        R("bbc-learning", "BBC Learning English", "İngilizce öğrenme içeriklerinin resmî giriş sayfası. Bu ortamda doğrulama tamamlanamadı.",
            "BBC", "https://www.bbclearningenglish.org/", "İngilizce", "", "Dil", "en", "A1-C2", "Lesson", "Unknown", false,
            "Bilinmiyor", "BBC Learning English", "ExternalLink", false, null, "Doğrulanamadı",
            "Tarayıcı doğrulaması nedeniyle içerik erişimi teyit edilemedi; ücretsiz olduğu varsayılmaz.", 6),
        R("ms-learn-csharp", "Microsoft Learn – C# ile ilk kodunuz", "C# söz dizimi ve temel programlama akışı için resmî ücretsiz öğrenme yolu.",
            "Microsoft", "https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-1/", "Yazılım", "C#", "Yazılım", "en", "", "Lesson", "Free", false,
            "Microsoft Learn kullanım koşulları", "Microsoft Learn", "ExternalLink", true, VerificationDate, "Doğrulandı",
            "Öğrenme yolu sayfası doğrulandı. İngilizce teknik belge; Study OS açıklamaları Türkçedir.", 7),
        R("ms-docs-csharp", "Microsoft C# Belgeleri", "C# dil başvurusu ve kavramsal belgeler.",
            "Microsoft", "https://learn.microsoft.com/en-us/dotnet/csharp/", "Yazılım", "C#", "Yazılım", "en", "", "Documentation", "Free", false,
            "Microsoft Learn kullanım koşulları", "Microsoft", "ExternalLink", true, VerificationDate, "Doğrulandı",
            "Belge giriş sayfası doğrulandı; içerik kopyalanmaz.", 8),
        R("mdn-web", "MDN – Web geliştirme", "HTML, CSS ve JavaScript için açık belgeler ve alıştırmalar.",
            "MDN / Mozilla", "https://developer.mozilla.org/en-US/docs/Learn_web_development", "Yazılım", "Web", "Yazılım", "en", "", "Documentation", "Free", false,
            "Creative Commons (MDN sayfasında belirtilir)", "MDN contributors", "ExternalLink", false, VerificationDate, "Doğrulandı",
            "Öğrenme bölümü ve lisans notu doğrulandı. Gelecek web rotası için kayıtlıdır.", 9),
        R("w3schools", "W3Schools – C# ve web eğitimleri", "C# dâhil birçok konuda ücretsiz eğitim ve alıştırma; gelişmiş özellikler ücretlidir.",
            "W3Schools", "https://www.w3schools.com/", "Yazılım", "", "Yazılım", "en", "", "Lesson", "Freemium", false,
            "Site kullanım koşulları", "W3Schools", "ExternalLink", false, VerificationDate, "Doğrulandı",
            "Ücretsiz eğitimler ve ücretli Plus/Campus ayrımı sayfada görüldü; ücretli kısımlar ücretsiz gösterilmez.", 10),
        R("freecodecamp", "freeCodeCamp", "İnteraktif kodlama müfredatı. Bu ortamda sayfa içeriği alınamadı; ücretsiz olduğu varsayılmaz.",
            "freeCodeCamp", "https://www.freecodecamp.org/learn/", "Yazılım", "", "Yazılım", "en", "", "Interactive", "Unknown", false,
            "Bilinmiyor", "freeCodeCamp", "ExternalLink", false, null, "Doğrulanamadı",
            "Bu ortamda sayfa içeriği alınamadı; erişim durumu kullanıcı tarafından kontrol edilmelidir.", 11)
    ];

    public static readonly IReadOnlyList<TopicSeed> Topics =
    [
        // ---------------- TYT MATEMATİK ----------------
        Topic("tyt-mat-01", "tyt-matematik", "Sayılar ve İşlemler",
            "TYT'nin temeli olan doğal, tam, rasyonel ve irrasyonel sayılar; dört işlem ve sıralama.",
            "Sayı kümelerini ayırt edersin; işlem önceliğini uygularsın; rasyonel ifadeleri sadeleştirirsin.",
            "Çarpım tablosu ve bölme işlemi.",
            "Sayılar tek bir kutu değil, iç içe kümelerdir. Doğal sayılar tam sayıların, tam sayılar rasyonel sayıların içindedir. Rasyonel olmayan sayılara irrasyonel denir; kökü tam olmayan sayılar bu gruba girer.\n\nİşlem önceliği: parantez, üs, çarpma/bölme, toplama/çıkarma. Aynı düzeyde işlemler soldan sağa yapılır.\n\nBir rasyonel ifadeyi sadeleştirmek için pay ve paydayı ortak bölenlerine bölersin; payda sıfır olamaz.",
            "Örnek 1: 3/4 + 1/6 = 9/12 + 2/12 = 11/12.\nÖrnek 2: 18 ÷ 3 × 2 = 6 × 2 = 12 (soldan sağa).\nÖrnek 3: √2 irrasyoneldir; √9 = 3 rasyoneldir.",
            "• Payda sıfır olmamalıdır.\n• (a+b)/c = a/c + b/c, ancak a/(b+c) = a/b + a/c değildir.\n• Negatif sayının çift kuvveti pozitif, tek kuvveti negatiftir.",
            "• Paydalara ortak payda bulmadan toplamak.\n• İşlem önceliğini göz ardı etmek.\n• 0/0 ifadesini tanımlı sanmak.",
            "12 ÷ (2+4) − 3 × 2 işleminin sonucunu bulunuz.", 1, 20,
            ["ogm-materyal", "mebi", "khan-tr"],
            [
                Q("3/5 + 1/4 işleminin sonucu kaçtır?", "4/9", "17/20", "7/20", "4/20", "B", "Ortak payda 20: 12/20 + 5/20 = 17/20."),
                Q("Aşağıdakilerden hangisi irrasyoneldir?", "√16", "0,25", "√7", "-3/2", "C", "7 tam kare olmadığından √7 irrasyoneldir."),
                Q("20 − 6 ÷ 3 × 2 işleminin sonucu kaçtır?", "16", "12", "9", "8", "A", "Önce 6 ÷ 3 = 2, sonra 2 × 2 = 4; 20 − 4 = 16.")
            ],
            [
                E("(2/3) ÷ (4/9) işlemini yapınız.", "Bölmeyi çarpmaya çevirin.", "3/2", "İkinci kesrin tersi alınır: 2/3 × 9/4 = 18/12 = 3/2."),
                E("-2 × (3 - 5) + 4 değerini bulunuz.", "Parantezi önce hesaplayın.", "8", "3-5=-2; -2 × -2 = 4; 4+4=8.")
            ]),

        Topic("tyt-mat-02", "tyt-matematik", "Çarpanlar ve Katlar",
            "EBOB, EKOK ve asal çarpan ayrıştırması; bölünebilme kuralları.",
            "Sayıyı asal çarpanlarına ayırırsın; EBOB/EKOK hesaplarsın; bölünebilmeyi hızlıca test edersin.",
            "Çarpma ve bölme, üs kavramı.",
            "Her doğal sayı, asal sayıların çarpımı olarak yazılabilir (1 hariç). Asal çarpan ayrıştırma için sayıyı en küçük asaldan başlayarak bölersin.\n\nEBOB, ortak asal çarpanların en küçük üslerinin; EKOK, tüm asal çarpanların en büyük üslerinin çarpımıdır.\n\nİki sayının çarpımı, EBOB × EKOK'a eşittir.",
            "Örnek: 36 = 2² × 3², 48 = 2⁴ × 3. EBOB = 2² × 3 = 12; EKOK = 2⁴ × 3² = 144. Kontrol: 36 × 48 = 1728 ve 12 × 144 = 1728.",
            "• 12'nin asal çarpanları 2 ve 3'tür; 4 asal değildir.\n• EBOB her zaman EKOK'tan küçük veya eşittir.\n• 1 hiçbir sayıya asal çarpan olarak eklenmez.",
            "• Ayrıştırmada 1'i asal sanmak.\n• EBOB yerine EKOK almak.\n• Üsleri toplamak yerine karşılaştırmak.",
            "24 ve 90 sayılarının EBOB ve EKOK'unu bulunuz.", 2, 20,
            ["ogm-materyal", "mebi", "khan-tr"],
            [
                Q("24 ve 90'ın EBOB'u kaçtır?", "3", "6", "12", "18", "B", "24=2³×3, 90=2×3²×5; ortak en küçük üsler 2×3=6."),
                Q("Aşağıdakilerden hangisi 8'e tam bölünür?", "124", "136", "142", "150", "B", "Son üç rakam 136, 8'e bölündüğünden sayı da bölünür."),
                Q("EBOB'u 6, EKOK'u 72 olan iki sayıdan biri 24 ise diğeri kaçtır?", "12", "18", "24", "36", "B", "a×b=6×72=432; 432÷24=18.")
            ],
            [
                E("180 sayısını asal çarpanlarına ayırınız.", "En küçük asal bölenle başlayın.", "2² × 3² × 5", "180=2×90=2×2×45=2²×3²×5."),
                E("15 ve 20'nin EKOK'unu bulunuz.", "Asal çarpanları yazın.", "60", "15=3×5, 20=2²×5; EKOK=2²×3×5=60.")
            ]),

        Topic("tyt-mat-03", "tyt-matematik", "Cebirsel İfadeler ve Özdeşlikler",
            "Terim, katsayı, derece; çarpım özdeşlikleri ve çarpanlara ayırma.",
            "Özdeşlikleri tanırsın; ifadeleri hızlıca genişletir ve çarpanlara ayırırsın.",
            "Tam sayılarla çarpma ve toplama.",
            "Cebirsel ifadelerde aynı değikenli terimler toplanabilir: 3x + 5x = 8x. Farklı değişkenler toplanamaz.\n\nTemel özdeşlikler: (a+b)² = a²+2ab+b², (a-b)² = a²-2ab+b², a²-b² = (a-b)(a+b).\n\nÇarpanlara ayırma, bu özdeşlikleri ters yönde kullanmaktır.",
            "Örnek: (x+3)² = x² + 6x + 9.\nÖrnek: x² - 25 = (x-5)(x+5).\nÖrnek: 2x + 4 = 2(x+2).",
            "• (a+b)² = a² + b² değildir; 2ab terimi unutulmamalı.\n• a² + b² gerçek sayılarda (a+b)(a+b) değildir.\n• Ortak çarpan paranteze alındığında içindeki terimler bölünür.",
            "• 2ab terimini atlamak.\n• Farklı değişkenleri toplamak.\n• Eksi işaretini dağıtmamak.",
            "(2x-3)² ifadesini genişletiniz.", 3, 25,
            ["ogm-yks", "ogm-materyal", "khan-tr"],
            [
                Q("(x+4)² ifadesinin açılımı nedir?", "x²+16", "x²+8x+16", "x²+4x+16", "x²+4x+8", "B", "2·x·4=8x terimi eklenir."),
                Q("x²-9 ifadesinin çarpanlara ayrılmış hâli nedir?", "(x-3)(x+3)", "(x-9)(x+1)", "(x-3)²", "(x+3)²", "A", "Fark kareleri özdeşliği uygulanır."),
                Q("5x - 15 ifadesinin çarpanlara ayrılmış hâli nedir?", "5(x-3)", "5(x-15)", "x(5-15)", "(5x)(15)", "A", "Ortak çarpan 5 paranteze alınır.")
            ],
            [
                E("(a-2b)² ifadesini genişletiniz.", "Fark karesi özdeşliğini kullanın.", "a² - 4ab + 4b²", "a² - 2·a·2b + (2b)²."),
                E("4x² - 1 ifadesini çarpanlara ayırınız.", "Fark kareleri.", "(2x-1)(2x+1)", "4x²=(2x)² ve 1=1².")
            ]),

        Topic("tyt-mat-04", "tyt-matematik", "Denklem ve Eşitsizlikler",
            "Birinci dereceden denklem, eşitsizlik ve mutlak değer temelleri.",
            "Denklem çözersin; eşitsizlikte yön kurallarını uygularsın; çözümü kontrol edersin.",
            "Cebirsel ifadeler.",
            "Denklemde iki tarafa aynı işlemi yapmak eşitliği korur. Eşitsizlikte iki tarafı negatif bir sayıyla çarpmak veya bölmek eşitsizlik yönünü değiştirir.\n\nMutlak değer, sayının sıfıra uzaklığıdır: |x| = 3 ise x = 3 veya x = -3.\n\nÇözümü bulduktan sonra yerine koyup kontrol etmek güvenli bir alışkanlıktır.",
            "Örnek: 3x - 7 = 11 → 3x = 18 → x = 6.\nÖrnek: -2x > 8 → x < -4 (yön değişti).\nÖrnek: |x-1| = 2 → x = 3 veya x = -1.",
            "• Eşitsizlikte -1 ile çarpınca yön değişir.\n• |x| ≥ 0 her zaman geçerlidir.\n• Denklemde paydaya 0 gelecek değer çözüm olamaz.",
            "• Negatifle çarparken yönü değiştirmemek.\n• Mutlak değerde tek çözümü yazmak.\n• Kontrolü atlamak.",
            "-3x + 5 ≤ 14 eşitsizliğini çözünüz.", 4, 25,
            ["ogm-yks", "mebi", "khan-tr"],
            [
                Q("4x + 6 = 22 denkleminin çözümü nedir?", "3", "4", "5", "7", "B", "4x=16 → x=4."),
                Q("-x > 5 eşitsizliğinin çözümü nedir?", "x > -5", "x < -5", "x > 5", "x < 5", "B", "-1 ile çarpınca yön değişir: x < -5."),
                Q("|x+2| = 4 denkleminin çözüm kümesi nedir?", "{2}", "{-6}", "{2, -6}", "{-2, 4}", "C", "x+2=4 → x=2; x+2=-4 → x=-6.")
            ],
            [
                E("2(x-3) = x+4 denklemini çözünüz.", "Parantezi dağıtın.", "x = 10", "2x-6=x+4 → x=10."),
                E("|2x| = 6 denklemini çözünüz.", "İki durum yazın.", "x = 3 veya x = -3", "2x=6 veya 2x=-6.")
            ]),

        Topic("tyt-mat-05", "tyt-matematik", "Oran, Yüzde ve Olasılık",
            "Oran-orantı, yüzde hesabı ve temel olasılık; TYT'nin sık kullanılan araçları.",
            "Oran kurarsın; yüzde artış/azalış hesaplarsın; basit olasılık bulursun.",
            "Kesirler ve çarpma.",
            "Oran, iki niceliğin karşılaştırmasıdır: a/b = c/d ise ad = bc (çapraz çarpım).\n\nYüzde, 100'e göre orandır. %20 artış, yeni değerin eskisinin 1,20 katıdır; %20 indirim 0,80 katıdır. Ardışık yüzdeler toplanmaz, çarpılır.\n\nOlasılık, olumlu sonuç sayısının tüm eş olası sonuç sayısına oranıdır ve 0 ile 1 arasındadır.",
            "Örnek: 3/5 = x/20 → 5x = 60 → x = 12.\nÖrnek: 200 TL'ye %15 zam → 200 × 1,15 = 230 TL.\nÖrnek: 1-6 zarla çift sayı gelme olasılığı 3/6 = 1/2.",
            "• %20 artış ardından %20 indirim başa dönmez: 1,20 × 0,80 = 0,96.\n• Olasılıklar toplamı 1'dir.\n• Oran kurarken birimler aynı sırada olmalıdır.",
            "• Ardışık yüzdeleri toplamak.\n• Çapraz çarpımı yanlış kurmak.\n• Olasılığı 100 üzerinden yazmak.",
            "Bir ürün 400 TL'ye %25 indirim gördükten sonra %20 zamlanırsa son fiyat nedir?", 5, 25,
            ["ogm-materyal", "mebi", "khan-tr"],
            [
                Q("80'in %35'i kaçtır?", "24", "28", "32", "36", "B", "80 × 0,35 = 28."),
                Q("2/3 = x/12 ise x kaçtır?", "6", "8", "9", "10", "B", "3x=24 → x=8."),
                Q("İki yazı tura atışında en az bir yazı gelme olasılığı kaçtır?", "1/4", "1/2", "3/4", "1", "C", "4 durumun 3'ünde en az bir yazı vardır.")
            ],
            [
                E("120'nin %15 fazlası kaçtır?", "Çarpanı belirleyin.", "138", "120 × 1,15 = 138."),
                E("Bir torbada 3 kırmızı, 2 mavi top var. Kırmızı çekme olasılığı nedir?", "Toplam top sayısını bulun.", "3/5", "5 topun 3'ü kırmızı.")
            ]),

        // ---------------- İNGİLİZCE A1 ----------------
        Topic("en-a1-01", "ingilizce-a1", "To Be: I am / You are",
            "İngilizcede en temel fiil olan 'to be' ile kendini tanıtma.",
            "I/am/are/is kullanımını ayırt edersin; olumlu, olumsuz ve soru cümlesi kurarsın.",
            "Yok.",
            "'To be' fiili Türkçedeki 'olmak' fiiline karşılık gelir ama çok daha sık kullanılır. Şimdiki zamanda: I am, you are, he/she/it is, we are, they are.\n\nOlumsuzluk 'not' eklenerek yapılır: I am not, he is not (isn't). Soru cümlesinde fiil özneye geçer: Are you...? Is she...?\n\nKısaltmalar günlük İngilizcede yaygındır: I'm, you're, he's, isn't.",
            "I am a student. → Ben bir öğrenciyim.\nShe is my sister. → O benim kız kardeşim.\nAre you ready? → Hazır mısın?\nThey are not here. → Burada değiller.",
            "• 'I am' kısaltması 'I'm' olur; 'I are' yanlıştır.\n• Üçüncü tekil şahısta 'is' kullanılır.\n• Sorularda yardımcı fiil cümlenin başına geçer.",
            "• 'He are' demek.\n• 'Not'u yanlış yere koymak.\n• Türkçe sıralamayı birebir kopyalamak.",
            "Aşağıdaki cümleyi İngilizceye çeviriniz: \"Ben öğretmenim, o benim arkadaşım.\"", 1, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("She ___ my friend.", "am", "is", "are", "be", "B", "Üçüncü tekil şahıs ile 'is' kullanılır."),
                Q("___ you from Turkey?", "Am", "Is", "Are", "Be", "C", "You için soru fiili 'Are'dır."),
                Q("'They are not here' cümlesinin kısaltılmışı nedir?", "They aren't here", "They isn't here", "They am not here", "They not here", "A", "Are not → aren't.")
            ],
            [
                E("\"Ben hazırım.\" cümlesini İngilizce yazınız.", "I ile başlayın.", "I am ready.", "I'm ready. kısaltması da doğrudur."),
                E("\"O bir doktor mu?\" (erkek) sorusunu yazınız.", "Soru fiili başta.", "Is he a doctor?", "Is + he + a doctor?" )
            ]),

        Topic("en-a1-02", "ingilizce-a1", "Kişi ve İyelik Zamirleri",
            "I/you/he/she/it/we/they ve my/your/his/her gibi iyelik sözcüklerinin kullanımı.",
            "Özne ve iyelik zamirlerini karıştırmazsın; basit tanıtım cümleleri yazarsın.",
            "To be fiili.",
            "Özne zamiri cümlenin yapanını gösterir: I, you, he, she, it, we, they.\nİyelik zamiri bir şeyin kime ait olduğunu gösterir: my, your, his, her, its, our, their.\n\nTürkçede 'onun' hem erkek hem kadın için kullanılır; İngilizcede his/she ayrımı vardır. Cinsiyet bilinmiyorsa 'they' kullanılabilir.",
            "This is my book. → Bu benim kitabım.\nHer name is Emma. → Onun (kadın) adı Emma.\nOur house is small. → Bizim evimiz küçük.",
            "• 'Its' iyelik zamiridir; 'it's' = it is demektir.\n• 'Your' senin, 'you're' = you are demektir.\n• Zamirlerden sonra 'to be' fiili gelir: She is...",
            "• His ve her karışıklığı.\n• Its/it's karışıklığı.\n• 'My is...' gibi yanlış yapı.",
            "\"Bu benim kalemim, o onun (kadın) defteri.\" cümlesini İngilizce yazınız.", 2, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("This is ___ pen. (Benim)", "I", "my", "me", "mine", "B", "İyelik zamiri 'my' kullanılır."),
                Q("___ name is Ali. (Erkek)", "Her", "His", "Its", "Their", "B", "Erkek için 'his'."),
                Q("'It's' ifadesinin açılımı nedir?", "It is", "Its is", "It has", "It was", "A", "It's = it is (veya it has).")
            ],
            [
                E("\"Onun (kadın) arabası\" ifadesini İngilizce yazınız.", "İyelik zamiri seçin.", "her car", "She → her."),
                E("\"Bizim öğretmenimiz\" ifadesini İngilizce yazınız.", "We için iyelik zamiri.", "our teacher", "We → our.")
            ]),

        Topic("en-a1-03", "ingilizce-a1", "Present Simple – Günlük Alışkanlıklar",
            "Rutinleri ve genel doğruları anlatan şimdiki zaman yapısı.",
            "Üçüncü tekil şahısta -s ekini uygularsın; olumsuz ve soru cümlesi kurarsın.",
            "To be ve özne zamirleri.",
            "Present Simple, alışkanlıkları ve genel gerçekleri anlatır: I work every day.\n\nHe/she/it ile fiile -s eklenir: she works. Olumsuzda doesn't + fiil, soruda does + özne + fiil kullanılır. 'Does' geldiğinde ana fiile -s eklenmez.\n\nSıklık zarfları (always, usually, often, sometimes, never) fiilden önce gelir; 'be' fiilinden sonra gelir.",
            "I live in Ankara. → Ankara'da yaşıyorum.\nShe works every morning. → Her sabah çalışır.\nDo you like tea? → Çay sever misin?\nHe doesn't play football. → Futbol oynamaz.",
            "• He/she/it + fiil-s.\n• Does ile soruda ana fiil yalın kalır: Does she like...?\n• Don't / doesn't sonrası yalın fiil.",
            "• 'Does she likes...?' demek.\n• Üçüncü şahısta -s unutmak.\n• Zarfların yerini yanlış koymak.",
            "\"O (kadın) her gün kitap okur.\" cümlesini İngilizce yazınız.", 3, 20,
            ["bc-free", "cambridge-activities"],
            [
                Q("She ___ to school every day.", "go", "goes", "going", "is go", "B", "Üçüncü tekil şahıs -s alır."),
                Q("___ you like coffee?", "Do", "Does", "Are", "Is", "A", "You için 'do' kullanılır."),
                Q("He doesn't ___ TV.", "watch", "watches", "watching", "watched", "A", "Doesn't sonrası yalın fiil.")
            ],
            [
                E("\"Ben her sabah koşarım.\" cümlesini yazınız.", "I ile başlayın.", "I run every morning.", "Rutin için Present Simple."),
                E("\"O (erkek) müzik dinlemez.\" cümlesini yazınız.", "Doesn't kullanın.", "He doesn't listen to music.", "Doesn't + yalın fiil.")
            ]),

        Topic("en-a1-04", "ingilizce-a1", "Soru Kelimeleri ve Kısa Diyalog",
            "What, where, when, who, how ile soru sorma ve cevaplama.",
            "Doğru soru kelimesini seçersin; kısa ve doğal cevaplar verirsin.",
            "Present Simple ve to be.",
            "Soru kelimesi, sorulan bilgiyi belirler: What (ne), Where (nerede), Who (kim), When (ne zaman), How (nasıl).\n\n't be ile: Where are you? / Present Simple ile: Where do you live?\n\nKısa cevaplarda tekrar eden fiil yerine yardımcı fiil kullanılır: Do you like it? – Yes, I do.",
            "What is your name? → Adın ne?\nWhere do you work? → Nerede çalışıyorsun?\nHow are you? → Nasılsın?\nWho is she? → O kim?",
            "• Where = yer, When = zaman.\n• What time = saat kaç.\n• Kısa cevapta 'Yes, I do' denir, 'Yes, I like' denmez.",
            "• Where/When karışıklığı.\n• Soru kelimesinden sonra yardımcı fiili unutmak.\n• 'What is your name?' yerine 'How is your name?' demek.",
            "\"Nerede oturuyorsun?\" sorusunu İngilizce yazınız.", 4, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ is your birthday?", "What", "Where", "When", "Who", "C", "Tarih/zaman sorulur."),
                Q("___ do you live?", "What", "Where", "Who", "How", "B", "Yer sorulur."),
                Q("'Do you like tea?' kısa olumlu cevabı:", "Yes, I like", "Yes, I do", "Yes, I am", "Yes, I does", "B", "Do ile sorulduysa 'I do'.")
            ],
            [
                E("\"Adın ne?\" sorusunu yazınız.", "What ile başlayın.", "What is your name?", "What's your name? kısaltması da doğrudur."),
                E("\"Nasıl hissediyorsun?\" sorusunu yazınız.", "How kullanın.", "How do you feel?", "How + do + you + feel?")
            ]),

        Topic("en-a1-05", "ingilizce-a1", "Sayılar, Saat ve Günlük Plan",
            "1–100 sayıları, saat söyleyişi ve basit günlük plan cümleleri.",
            "Saati İngilizce söylersin; sayıları okursun; basit bir gün anlatırsın.",
            "Present Simple ve soru kelimeleri.",
            "Sayılar: twenty-one (21), thirty (30), hundred (100). O'clock tam saat, half yarım, quarter çeyrek demektir.\n\nSaat söyleyişinde 'It is seven o'clock' (Saat yedi), 'It is half past seven' (Yedi buçuk) denir.\n\nGünlük planı anlatırken zaman zarfları kullanılır: in the morning, at noon, in the evening.",
            "It is 8 o'clock. → Saat sekiz.\nI get up at seven. → Yedide kalkarım.\nI study English in the evening. → Akşamları İngilizce çalışırım.",
            "• 'At' saatlerle, 'in' sabah/akşam ile kullanılır.\n• 21 → twenty-one ( tire ile yazılır).\n• 'Half past seven' = 07:30.",
            "• 'In seven' demek.\n• Sayılarda tire unutmak.\n• 'It's' ve 'its' karışıklığı.",
            "Saat 09:30'u İngilizce söyleyiniz.", 5, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("Saat 7:00 nasıl söylenir?", "Seven half", "Seven o'clock", "Half seven", "Seven past", "B", "Tam saatlerde o'clock kullanılır."),
                Q("'30' sayısı İngilizcede nasıl yazılır?", "thirteen", "thirty", "three", "thirtieth", "B", "30 = thirty."),
                Q("I study ___ the evening.", "at", "on", "in", "for", "C", "Sabah/akşam için 'in' kullanılır.")
            ],
            [
                E("Saat 06:15'i İngilizce söyleyiniz.", "Quarter kullanın.", "It is a quarter past six.", "Alternatif: six fifteen."),
                E("\"Sabahları kahve içerim.\" cümlesini yazınız.", "in the morning", "I drink coffee in the morning.", "Rutin için Present Simple.")
            ]),

        Topic("en-a1-06", "ingilizce-a1", "Artikeller: a / an / the",
            "a, an ve the arasındaki fark; ne zaman hangisinin kullanıldığı.",
            "Doğru artikkel seçersin; sayılabilir tekil isimlerle kullanımını uygularsın.",
            "Tekil-çoğul kavramı.",
            "a ve an belirsiz bir şeyi gösterir (Türkçedeki 'bir'): a book, an apple. An, sesli harfle başlayan kelimeden önce kullanılır.\n\nthe belirli, zaten bilinen bir şeyi gösterir: the sun, the door. Konuşan ve dinleyen hangi şey olduğu biliyorsa the kullanılır.\n\nSayılamayan veya çoğul isimler genelde artikkel almaz: water, books.",
            "a cat → bir kedi.\nan egg → bir yumurta.\nthe sky is blue. → Gökyüzü mavi (hepimizin bildiği tek gökyüzü).",
            "• Sesli harf sesiyle başlayan kelimeden önce 'an': an hour.\n• the, belirli/tek olan şeylerde kullanılır.\n• Çoğul isimde a/an kullanılmaz.",
            "• 'a apple' demek.\n• Her ismin önüne the koymak.\n• Sayılamayan isimde a kullanmak.",
            "Boşluğu doldurunuz: \"I have ___ orange and ___ orange is big.\"", 6, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ apple a day keeps the doctor away.", "A", "An", "The", "—", "B", "'Apple' sesli harfle başlar, 'an' kullanılır."),
                Q("She is ___ best student.", "a", "an", "the", "—", "C", "Sıfat ustunluk derecesinde (best) 'the' kullanılır."),
                Q("I need ___ water.", "a", "an", "the", "—", "D", "'Water' sayılamaz isimdir; artikkel almaz.")
            ],
            [
                E("\"Bir fil ve bir karınca\" ifadesini yazınız.", "Fil sesli harfle başlar.", "an elephant, an ant", "İkisi de sesli harfle başlar."),
                E("\"Ay geceyi aydınlatır\" cümlesini yazınız.", "Tek olduğu için the.", "The moon lights the night.", "the moon, the night belirli isimlerdir.")
            ]),

        Topic("en-a1-07", "ingilizce-a1", "Tekil ve Çoğul İsimler",
            "İsimleri çoğul yapma kuralları: -s, -es, -ies ve düzensiz çoğullar.",
            "Düzenli ve düzensiz çoğul formları doğru kurarsın.",
            "Artikeller.",
            "Çoğu isim -s alır: book → books. -s, -ss, -sh, -ch, -x ile bitenler -es alır: bus → buses, box → boxes.\n\nÜnsüz + y ile bitenler -y'yi atar, -ies alır: city → cities. Sesli + y bitenler sadece -s alır: boy → boys.\n\nDüzensiz çoğullar ezber gerektirir: man → men, woman → women, child → children, foot → feet, tooth → teeth.",
            "one car → two cars.\none watch → two watches.\none child → two children.",
            "• -es: s/ss/sh/ch/x sonlarında.\n• city → cities ama boy → boys.\n• men, women, children düzensizdir.",
            "• 'childs' demek.\n• 'citys' yazmak.\n• 'womans' demek.",
            "\"Bu şehirde üç kilise var\" cümlesinde geçen isimlerin çoğul hallerini yazınız.", 7, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("\"Baby\" kelimesinin çoğulu nedir?", "babys", "babies", "babyes", "baby", "B", "Ünsüz + y → -ies."),
                Q("\"Man\" kelimesinin çoğulu nedir?", "mans", "men", "mens", "manes", "B", "Düzensiz çoğul: man → men."),
                Q("Hangisi doğru?", "two boxes", "two boxs", "two boxies", "two box", "A", "-x ile bitenler -es alır.")
            ],
            [
                E("\"Kalem\" kelimesinin çoğulunu yazınız.", "-s ekle.", "pens", "pen → pens."),
                E("\"Ayak\" kelimesinin çoğulunu yazınız.", "Düzensiz.", "feet", "foot → feet.")
            ]),

        Topic("en-a1-08", "ingilizce-a1", "This / That / These / Those",
            "Yakın ve uzak işaret zamirleri ile tekil-çoğul gösterme.",
            "Bu/şu/şunlar/onlar ayrımını doğru işaret sözcüğüyle yaparsın.",
            "Tekil-çoğul isimler.",
            "this: buradaki tekil şey (bu). these: buradaki çoğul (bunlar). that: oradaki tekil (şu, o). those: oradaki çoğul (şunlar, onlar).\n\nBu sözcükler isimden önce gelir veya tek başına kullanılır: This is my pen. / This pen is mine.",
            "This is my desk. → Bu benim sıram.\nThose are birds. → Şunlar kuşlar.\nWho is that man? → O adam kim?",
            "• this/these yakın, that/those uzaktır.\n• this/that tekil, these/those çoğuldur.\n• These are... çoğul fiille kullanılır.",
            "• 'These is' demek.\n• That/those karışıklığı.\n• 'This books' gibi uyuşmazlık.",
            "\"Bu benim kitabım, şu senin kalemlerin\" cümlesini İngilizce yazınız.", 8, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ is my bag. (elimde, tek)", "This", "These", "Those", "That is", "A", "Yakın ve tekil → this."),
                Q("___ are my friends. (orada, çoğul)", "This", "That", "Those", "These", "C", "Uzak ve çoğul → those."),
                Q("___ shoes over there are new.", "This", "That", "These", "Those", "D", "'Over there' uzaklığı gösterir; shoes çoğul.")
            ],
            [
                E("\"Bunlar benim kalemlerim\" yazınız.", "Çoğul fiil kullanın.", "These are my pens.", "These + are + çoğul isim."),
                E("\"O (oradaki) bir okul\" yazınız.", "Uzak tekil.", "That is a school.", "That + is + tekil isim.")
            ]),

        Topic("en-a1-09", "ingilizce-a1", "There is / There are",
            "Bir şeyin varlığını anlatma: tekil için there is, çoğul için there are.",
            "Var/yok cümleleri kurarsın; olumsuz ve soru formlarını kullanırsın.",
            "Tekil-çoğul isimler.",
            "There is + tekil sayılabilir veya sayılamaz isim: There is a park. There are + çoğul: There are two parks.\n\nOlumsuz: There isn't a... / There aren't any... Soru: Is there...? Are there...?\n\nKısa cevap: Yes, there is. / No, there aren't.",
            "There is a cat on the sofa. → Koltukta bir kedi var.\nThere are three windows. → Üç pencere var.\nThere isn't any milk. → Süt yok.",
            "• There is tekil, there are çoğuldur.\n• Olumsuzda isn't/aren't + any kullanılır.\n• Soruda there ve fiil yer değiştirir.",
            "• 'There is three rooms' demek.\n• 'There have' demek.\n• Soruda 'Is there are...?' kurmak.",
            "\"Mutfakta iki sandalye var\" cümlesini İngilizce yazınız.", 9, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ a bank near here.", "There is", "There are", "There be", "It is", "A", "Tekil isim → there is."),
                Q("___ any apples in the basket?", "Is there", "Are there", "There is", "Have there", "B", "Çoğul isim → are there."),
                Q("There ___ any sugar in my tea.", "isn't", "aren't", "is", "aren't any", "A", "Sayılamaz isim → isn't.")
            ],
            [
                E("\"Odada bir masa var\" yazınız.", "Tekil isim.", "There is a desk in the room.", "There is + a + tekil isim."),
                E("\"Parkta insan yok\" yazınız.", "Çoğul olumsuz.", "There aren't any people in the park.", "aren't + any + çoğul isim.")
            ]),

        Topic("en-a1-10", "ingilizce-a1", "Have / Has",
            "Sahiplik anlatma: I/you/we/they have, he/she/it has.",
            "Sahiplik cümleleri kurarsın; olumsuz ve soru formunu kullanırsın.",
            "Özne zamirleri.",
            "Sahiplik için have kullanılır: I have, you have, we have, they have. Üçüncü tekil şahısta has: he has, she has, it has.\n\nOlumsuz: don't have / doesn't have. Soru: Do you have...? Does she have...?\n\nBir şeyin üzerinde/yakınında olduğunu anlatmak için have got da kullanılır (İngiliz İngilizcesi yaygın): I have got a bike.",
            "I have a brother. → Bir erkek kardeşim var.\nShe has long hair. → Uzun saçı var.\nDo you have a pen? → Kalemin var mı?",
            "• he/she/it + has.\n• Olumsuzda doesn't have (has değil!).\n• Soruda Does + have.",
            "• 'She have' demek.\n• 'He doesn't has' demek.\n• Türkçe 'var' için there is ile karıştırmak.",
            "\"Onun (erkek) iki arabası var\" cümlesini İngilizce yazınız.", 10, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("She ___ a new phone.", "have", "has", "haves", "having", "B", "Üçüncü tekil → has."),
                Q("___ you have a minute?", "Do", "Does", "Are", "Is", "A", "You için do."),
                Q("He doesn't ___ a car.", "has", "have", "haves", "having", "B", "Doesn't sonrası yalın fiil: have.")
            ],
            [
                E("\"Bizim bir bahçemiz var\" yazınız.", "We + have.", "We have a garden.", "We have + isim."),
                E("\"Onun (kadın) zamanı yok\" yazınız.", "Doesn't kullan.", "She doesn't have time.", "doesn't have + isim.")
            ]),

        Topic("en-a1-11", "ingilizce-a1", "Sıklık Zarfları: always, usually, never",
            "Her zaman, genellikle, hiçbir zaman gibi sıklık sözcüklerinin cümledeki yeri.",
            "Sıklık zarfını doğru yere koyarsın; rutinini anlatan cümleler kurarsın.",
            "Present Simple.",
            "Sıklık zarfları: always (%100), usually, often, sometimes, rarely, never (%0).\n\nYeri: ana fiilden önce — I always get up early. 'Be' fiilinden sonra — She is always late.\n\nNever zaten olumsuzdur; ek not almaz: I never smoke (yeterli).",
            "I always drink tea. → Her zaman çay içerim.\nHe often plays chess. → Sık sık satranç oynar.\nWe are never late. → Hiç gecikmeyiz.",
            "• Zarf ana fiilden önce gelir.\n• Be fiili varsa zarf ondan sonra gelir.\n• Never cümleyi olumsuz yapar.",
            "• 'I go always' demek.\n• 'She never isn't' gibi çift olumsuzluk.\n• 'I am always go' gibi yapı bozukluğu.",
            "\"O (erkek) hiç kahvaltı etmez\" cümlesini İngilizce yazınız.", 11, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("I ___ eat breakfast before school.", "always", "never am", "am always", "go always", "A", "Ana fiilden önce."),
                Q("She is ___ tired in the morning.", "never", "is never", "always is", "tired always", "A", "Be fiilinden sonra."),
                Q("Hangisi olumsuz anlam taşır?", "always", "often", "sometimes", "never", "D", "never = hiçbir zaman.")
            ],
            [
                E("\"Genelde otobüsle giderim\" yazınız.", "usually kullanın.", "I usually go by bus.", "usually + fiil."),
                E("\"Biz hiç yalan söylemeyiz\" yazınız.", "Never kullanın.", "We never tell lies.", "never zaten olumsuz; not eklenmez.")
            ]),

        Topic("en-a1-12", "ingilizce-a1", "Can / Can't",
            "Yetenek ve izin anlatma: can ile yapabildiğin şeyler.",
            "Yeteneğini anlatan olumlu, olumsuz ve soru cümleleri kurarsın.",
            "Özne zamirleri.",
            "can tüm şahıslarda aynıdır: I can, he can, they can. Sonrasına yalın fiil gelir: She can swim.\n\nOlumsuz: cannot / can't. Soru: Can you...? Kısa cevap: Yes, I can. / No, I can't.\n\nİzin istemek için de kullanılır: Can I go out?",
            "I can ride a bike. → Bisiklete sürebilirim.\nHe can't drive. → Araba kullanamaz.\nCan you help me? → Yardım eder misin?",
            "• can + yalın fiil (to'suz).\n• Üçüncü şahısta -s almaz: he can.\n• Olumsuzu can't / cannot.",
            "• 'She cans' demek.\n• 'Can to swim' demek.\n• 'He can't swims' demek.",
            "\"Ben yüzemez ama kardeşim yüzebilir\" cümlesini İngilizce yazınız.", 12, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("I ___ speak three languages.", "can", "cans", "can to", "am can", "A", "can + yalın fiil."),
                Q("___ she play the piano?", "Do", "Does", "Can", "Is", "C", "Yetenek sorusu can ile başlar."),
                Q("He ___ cook, he burns everything.", "can", "can't", "cans not", "can not to", "B", "Anlam olumsuz: can't.")
            ],
            [
                E("\"Bisiklete sürebilirim\" yazınız.", "can + fiil.", "I can ride a bike.", "can sonrası to yok."),
                E("\"Kapıyı açabilir miyim?\" yazınız.", "Can I + fiil.", "Can I open the door?", "İzin sorusu Can I ile başlar.")
            ]),

        Topic("en-a1-13", "ingilizce-a1", "Yer Edatları: in, on, under, next to",
            "Nerede olduğunu anlatan yer edatları.",
            "Eşyanın yerini doğru edatla tarif edersin.",
            "There is / there are.",
            "in: içinde — in the box. on: üzerinde — on the table. under: altında — under the chair. next to: yanında — next to the door. behind: arkasında. in front of: önünde. between: arasında.\n\nYeri tarif ederken there is/there are ile birlikte kullanılır: There is a lamp next to the bed.",
            "The keys are in the drawer. → Anahtarlar çekmecede.\nThe cat is under the table. → Kedi masanın altında.\nThe bank is between the café and the shop. → Banka kafe ile dükkânın arasında.",
            "• in kapalı alan, on yüzey demektir.\n• next to + tek isim, between iki nesne arasında.\n• behind = arka, in front of = ön.",
            "• in ve on karışıklığı.\n• 'next the door' demek (to unutmak).\n• 'under of the table' demek.",
            "\"Kitap masanın altında; lamba kitabın yanında\" cümlelerini İngilizce yazınız.", 13, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("The apple is ___ the bowl.", "in", "under", "next to", "between", "A", "Kasenin içinde → in."),
                Q("The picture is ___ the wall.", "in", "on", "under", "between", "B", "Duvardaki yüzey → on."),
                Q("The café is ___ the bank and the park.", "in", "on", "between", "under", "C", "İki şeyin arasında → between.")
            ],
            [
                E("\"Kalem kutunun içinde\" yazınız.", "in kullanın.", "The pen is in the box.", "in + the + isim."),
                E("\"Sandalye kapının yanında\" yazınız.", "next to kullanın.", "The chair is next to the door.", "next to + isim.")
            ]),

        Topic("en-a1-14", "ingilizce-a1", "Zaman Edatları: at, in, on",
            "Saat, gün ve zaman dilimleri için doğru edatı seçme.",
            "Saat, gün ve saat dilimi ifadelerinde doğru edatı kullanırsın.",
            "Sayılar ve saat.",
            "at + saat: at seven. in + zaman dilimi: in the morning, in July, in 2024. on + gün ve tarih: on Monday, on 5 May.\n\nDikkat: at night (gece), at the weekend, on Monday morning (gün + sabah birleşiminde on).",
            "I get up at seven. → Yedide kalkarım.\nWe study in the evening. → Akşamları çalışırız.\nThe exam is on Friday. → Sınav cuma günü.",
            "• Saat → at. Gün → on. Dilim → in.\n• at night istisnadır.\n• on Monday morning: gün varsa on.",
            "• 'in Monday' demek.\n• 'at the morning' demek.\n• 'on night' demek.",
            "\"Toplantı pazartesi sabah dokuzda\" cümlesini İngilizce yazınız.", 14, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("The class starts ___ nine.", "in", "on", "at", "for", "C", "Saat → at."),
                Q("My birthday is ___ April.", "at", "in", "on", "to", "B", "Ay → in."),
                Q("We meet ___ Saturday.", "in", "on", "at", "by", "B", "Gün → on.")
            ],
            [
                E("\"Gece on birde uyurum\" yazınız.", "Saat + at, gece + at.", "I sleep at eleven at night.", "Saat için at; at night sabit ifadedir."),
                E("\"Çarşamba günleri yüzme kursuna giderim\" yazınız.", "Gün → on.", "I go to swimming lessons on Wednesdays.", "on + çoğul gün = her çarşamba.")
            ]),

        Topic("en-a1-15", "ingilizce-a1", "Present Continuous – Şu An",
            "Şu anda olmakta olan eylemleri anlatma: am/is/are + fiil-ing.",
            "Şu an yapılan eylemi anlatan cümleler kurarsın; Present Simple'dan ayırt edersin.",
            "To be ve Present Simple.",
            "Yapı: am/is/are + fiil-ing. I am reading. She is reading. They are reading.\n\nŞu anda olmakta olan eylemler için kullanılır: now, at the moment, right now.\n\nOlumsuz: am not/isn't/aren't + fiil-ing. Soru: Are you reading?\n\n-ing eki: write → writing (son -e düşer), run → running (çift yazılır), play → playing.",
            "I am studying now. → Şu anda ders çalışıyorum.\nIt is raining. → Yağmur yağıyor.\nThey aren't watching TV. → Televizyon izlemiyorlar.",
            "• am/is/are + fiil-ing.\n• -e ile biten fiilde -e düşer: make → making.\n• Kısa ünlü + ünsüz: sit → sitting.",
            "• 'I am study' demek (-ing unutmak).\n• 'She is runing' yazmak.\n• Rutinler için Present Continuous kullanmak.",
            "\"Şu anda İngilizce öğreniyorum\" cümlesini İngilizce yazınız.", 15, 18,
            ["bc-free", "cambridge-activities"],
            [
                Q("Look! It ___ .", "rains", "is raining", "rain", "raining", "B", "Şu an: is + raining."),
                Q("I ___ to music at the moment.", "listen", "am listening", "listens", "is listening", "B", "I + am + fiil-ing."),
                Q("'make' fiilinin -ing hali nedir?", "makeing", "making", "makking", "makes", "B", "Son -e düşer: making.")
            ],
            [
                E("\"Şu anda kitap okuyor\" (erkek) yazınız.", "is + fiil-ing.", "He is reading a book now.", "He is + reading."),
                E("\"Biz uyumuyoruz\" yazınız.", "aren't kullanın.", "We aren't sleeping.", "aren't + fiil-ing.")
            ]),

        Topic("en-a1-16", "ingilizce-a1", "Sayılabilir / Sayılamaz: some, any",
            "Sayılabilir ve sayılamayan isimler; some ve any kullanımı.",
            "Sayılabilir/sayılamaz ayrımı yapar; some/any seçimini doğru yaparsın.",
            "Tekil-çoğul isimler ve there is/are.",
            "Sayılabilir isimler tek tek sayılabilir: an apple, two apples. Sayılamayanlar ölçüyle ifade edilir: water, bread, money, time.\n\nsome: olumlu cümlelerde — I have some money. any: olumsuz ve sorularda — Do you have any money? I don't have any money.\n\nSayılamayan isim çoğul ek almaz: 'two waters' değil; 'two glasses of water' denir.",
            "There are some eggs in the fridge. → Buzdolabında birkaç yumurta var.\nIs there any milk? → Süt var mı?\nI don't have any time. → Hiç zamanım yok.",
            "• some → olumlu, any → olumsuz/soru.\n• Sayılamayan isim -s almaz.\n• Ölçü: a glass of, a piece of.",
            "• 'I don't have some' demek.\n• 'Three breads' demek.\n• 'Any'yi olumlu cümlede kullanmak.",
            "\"Buzağılıkta birkaç elma var ama süt yok\" cümlesini İngilizce yazınız.", 16, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("I have ___ friends in Istanbul.", "some", "any", "a", "much", "A", "Olumlu cümle → some."),
                Q("Do you need ___ help?", "some", "any", "many", "a", "B", "Soru → any."),
                Q("Hangisi sayılamaz?", "apple", "book", "water", "car", "C", "Water ölçüyle ifade edilir.")
            ],
            [
                E("\"Biraz şeker ister misin?\" yazınız.", "Soru → any.", "Would you like any sugar? / Do you want any sugar?", "Teklifte some da doğrudur: Would you like some sugar?"),
                E("\"Para yok\" yazınız.", "Olumsuz → any.", "I don't have any money.", "don't have + any + sayılamaz isim.")
            ]),

        Topic("en-a1-17", "ingilizce-a1", "Emir Cümleleri",
            "Yönergeler ve istekler: fiille başlayan emir yapıları.",
            "Olumlu ve olumsuz (Don't...) emirler kurarsın.",
            "Yalın fiil bilgisi.",
            "Emir cümlesi öznesizdir ve yalın fiille başlar: Open the book. Stand up.\n\nOlumsuz emir Don't ile başlar: Don't be late. Don't open the door.\n\nKibar hali için lütfen eklenir: Please sit down. / Sit down, please.",
            "Open your books. → Kitaplarınızı açın.\nDon't worry. → Endişelenme.\nPlease listen carefully. → Lütfen dikkatle dinleyin.",
            "• Emir yalın fiille başlar.\n• Olumsuz emir Don't + fiil.\n• Please cümlenin başına ya da sonuna gelebilir.",
            "• 'You open the book' demek (özne gereksiz).\n• 'Don't to run' demek.\n• 'Not run' demek.",
            "\"Gürültü yapmayın ve yerinizi alın\" yönergesini İngilizce yazınız.", 17, 10,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ touch the wet paint.", "Not", "Don't", "No", "Doesn't", "B", "Olumsuz emir Don't ile başlar."),
                Q("___ your name here, please.", "Write", "Writes", "Writing", "To write", "A", "Emir yalın fiille başlar."),
                Q("Kibar bir istek için cümleye ne eklenir?", "must", "please", "should", "can", "B", "please kibarlaştırır.")
            ],
            [
                E("\"Kapıyı kapatmayın\" yazınız.", "Don't kullanın.", "Don't close the door.", "Don't + yalın fiil."),
                E("\"Lütfen buraya gelin\" yazınız.", "Come ile başlayın.", "Please come here.", "please başta veya sonda olabilir.")
            ]),

        Topic("en-a1-18", "ingilizce-a1", "Past Simple: was / were",
            "Geçmişte durum anlatma: was ve were.",
            "Geçmişte kim olduğunu ve nerede olduğunu anlatan cümleler kurarsın.",
            "To be (şimdiki zaman) ve zaman edatları.",
            "To be fiilinin geçmişi: I/he/she/it → was; you/we/they → were.\n\nOlumsuz: wasn't / weren't. Soru: Was he...? Were you...?\n\nZaman ifadeleri: yesterday, last night, last week, two days ago.",
            "I was at home yesterday. → Dün evdeydim.\nThey were tired last night. → Dün gece yorgundular.\nWere you at school? → Okulda mıydın?",
            "• I/he/she/it + was.\n• you/we/they + were.\n• yesterday, last week, ... ago geçmiş işaretleridir.",
            "• 'I were' demek.\n• 'She wasn't at' gibi edat atlamak.\n• Geçmişte fiilleri şimdikiyle karıştırmak.",
            "\"Dün evdeydim ama kardeşlerim okuldaydı\" cümlesini İngilizce yazınız.", 18, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("I ___ at the library yesterday.", "am", "was", "were", "is", "B", "I + was."),
                Q("They ___ very happy last week.", "was", "were", "are", "is", "B", "They + were."),
                Q("___ she at home last night?", "Was", "Were", "Is", "Did", "A", "She + was → soruda Was she?")
            ],
            [
                E("\"Dün hava güzeldi\" yazınız.", "was kullanın.", "The weather was nice yesterday.", "it + was + sıfat."),
                E("\"Sen dün neredeydin?\" yazınız.", "Soru: were başta.", "Where were you yesterday?", "were + you.")
            ]),

        // ---------------- C# BAŞLANGIÇ ----------------
        Topic("cs-01", "csharp-baslangic", "C# Nedir ve İlk Program",
            "C# dilinin temel yapısı, Program sınıfı ve ekrana yazı yazma.",
            "Bir C# programının parçalarını tanırsın; Console.WriteLine ile çıktı üretirsin.",
            "Bilgisayarda metin dosyası kavramı.",
            "C# (okunuşu: si sharp), Microsoft tarafından geliştirilen modern bir programlama dilidir. Bu rota önce konsol uygulamalarıyla temelleri öğretir.\n\nHer C# programı en az bir sınıf ve bir giriş noktası içerir. Console.WriteLine metni ekrana yazar; her satır noktalı virgülle biter.\n\nKod çalıştırma bu uygulamada yapılmaz; örnekler incelenir ve kopyalanır, gerçek çalıştırma kendi geliştirme ortamında yapılır.",
            "using System;\n\nConsole.WriteLine(\"Merhaba, Study OS!\");\nConsole.WriteLine(2 + 3);",
            "• using System; → temel kütüphaneyi kullanmamızı sağlar.\n• Console.WriteLine(...) → parantez içindeki değeri yazıp satırı bitirir.\n• Noktalı virgül ; deyimi bitirir.\n• // ile satırın geri kalanı yorum olur.",
            "• Noktalı virgülü unutmak.\n• Büyük/küçük harfi karıştırmak (Console ≠ console).\n• Metni tırnak içine almamak.",
            "Ekrana adınızı ve yaşınızı ayrı satırlarda yazan kodu yazınız.", 1, 20,
            ["ms-learn-csharp", "ms-docs-csharp", "w3schools"],
            [
                Q("C#'ta ekrana yazı yazmak için hangisi kullanılır?", "Console.WriteFile", "Console.WriteLine", "PrintLine", "Echo", "B", "Doğru yöntem Console.WriteLine'dır."),
                Q("C# deyimleri hangi işaretle biter?", ":", ";", ".", ",", "B", "Noktalı virgül deyimi bitirir."),
                Q("'using System;' satırının amacı nedir?", "Ekranı temizler", "System ad alanını kullanılabilir kılar", "Programı bitirir", "Dosya siler", "B", "using ile ad alanı içeriği doğrudan kullanılır.")
            ],
            [
                E("\"Merhaba dünya\" metnini ekrana yazan kodu yazınız.", "Console.WriteLine kullanın.", "Console.WriteLine(\"Merhaba dünya\");", "Metin çift tırnak içinde olmalı."),
                E("7 × 6 sonucunu ekrana yazan kodu yazınız.", "Hesabı parantez içine yazın.", "Console.WriteLine(7 * 6);", "Çarpma operatörü * kullanılır.")
            ]),

        Topic("cs-02", "csharp-baslangic", "Değişkenler ve Veri Tipleri",
            "int, double, string, bool; değişken tanımlama ve yazdırma.",
            "Doğru veri tipini seçersin; değişkene değer atar ve birleştirerek yazdırırsın.",
            "İlk program ve Console.WriteLine.",
            "Değişken, değer saklayan isimli bir kutudur. C#'ta tip bellidir: int tam sayı, double ondalık, string metin, bool doğru/yanlış.\n\nTanımlama: int yas = 20; Atama sonrası yas = 21; yapılabilir.\n\nMetin ve sayıyı birlikte yazdırmak için $\"...{yas}...\" (string interpolation) kullanılır.",
            "int yas = 20;\nstring ad = \"Deniz\";\ndouble ortalama = 85.5;\nbool aktif = true;\n\nConsole.WriteLine($\"{ad} {yas} yaşında, ortalaması {ortalama}\");",
            "• Değişken adı harf veya _ ile başlar.\n• string metinleri çift tırnak içinde yazılır.\n• bool değerleri true/false olur (küçük harf).\n• $ ile başlayan metinde { } içine değişken yazılır.",
            "• int değişkene metin atamak.\n• true yerine True yazmak.\n• Değişkeni tanımlamadan kullanmak.",
            "Ad, yaş ve şehir için değişkenler tanımlayıp tek satırda yazdıran kodu yazınız.", 2, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("20 sayısını tutmak için en uygun tip hangisidir?", "string", "int", "bool", "double", "B", "Tam sayı için int uygundur."),
                Q("bool değişkeni hangi değeri alabilir?", "1 veya 0", "true veya false", "evet veya hayır", "metin", "B", "C#'ta true/false kullanılır."),
                Q("$\"Yaşım {yas}\" ifadesindeki {yas} ne yapar?", "Yorum ekler", "Değişken değerini metne yerleştirir", "Hata verir", "Sayıyı siler", "B", "String interpolation değeri yerleştirir.")
            ],
            [
                E("double tipinde bir değişken tanımlayın.", "Ondalık değer kullanın.", "double sicaklik = 23.5;", "Nokta ile ondalık yazılır."),
                E("string ad = \"Ayşe\"; değişkenini ekrana yazdırın.", "Interpolation kullanın.", "Console.WriteLine($\"Merhaba {ad}\");", "Süslü parantez içinde değişken adı.")
            ]),

        Topic("cs-03", "csharp-baslangic", "Koşullar: if / else",
            "Karar verme yapıları, karşılaştırma ve mantıksal operatörler.",
            "Koşul yazarsın; else if ile çoklu durum kurarsın; yaygın hataları önlersin.",
            "Değişkenler ve bool.",
            "if anahtar kelimesi, parantez içindeki koşul doğruysa süslü parantez içindeki kodu çalıştırır.\n\nKarşılaştırma için == (eşit), != (eşit değil), <, >, <=, >= kullanılır. Atama = ile, karşılaştırma == ile yapılır.\n\nMantıksal operatörler: && (ve), || (veya), ! (değil).",
            "int not = 72;\n\nif (not >= 50)\n{\n    Console.WriteLine(\"Geçti\");\n}\nelse\n{\n    Console.WriteLine(\"Kaldı\");\n}",
            "• Koşul parantez içinde yazılır, sonuna ; konmaz.\n• Süslü parantezler kod bloğunu belirler.\n• else if ile ikinci koşul denenebilir.",
            "• = ile == karışıklığı.\n• Koşulun sonuna noktalı virgül koymak.\n• 50 <= not <= 100 gibi zincir karşılaştırma (C# buna izin vermez).",
            "Notu 50'den büyükse \"Geçti\", değilse \"Kaldı\" yazan kodu yazınız.", 3, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Eşitlik karşılaştırması için hangisi kullanılır?", "=", "==", "===", "=>", "B", "Atama =, karşılaştırma ==."),
                Q("if (yas > 18 && aktif) koşulu ne zaman doğrudur?", "Biri doğruysa", "İkisi de doğruysa", "İkisi de yanlışsa", "Her zaman", "B", "&& iki koşulun da doğru olmasını ister."),
                Q("Aşağıdakilerden hangisi geçerli bir C# koşuludur?", "if (not >= 50)", "if not >= 50", "if (not >= 50);", "if (50 <= not <= 100)", "A", "Koşul parantez içinde ve noktalı virgülsüz yazılır.")
            ],
            [
                E("sayı çiftse \"Çift\" yazan koşulu yazınız.", "Kalan operatörü %.", "if (sayi % 2 == 0) { Console.WriteLine(\"Çift\"); }", "Kalan 0 ise çifttir."),
                E("! aktif koşulunun anlamını yazınız.", "Mantıksal değil.", "aktif false ise doğrudur.", "! değeri tersler.")
            ]),

        Topic("cs-04", "csharp-baslangic", "Döngüler: for ve foreach",
            "Tekrarlayan işlemler için for ve foreach döngüleri.",
            "Belirli sayıda tekrar ve koleksiyon üzerinde gezinme kodu yazarsın.",
            "Koşullar ve değişkenler.",
            "for döngüsü üç parçadan oluşur: başlangıç, koşul, artış. Koşul doğru olduğu sürece tekrar eder.\n\nforeach döngüsü bir dizinin veya listenin her elemanını tek tek verir. İndis gerekiyorsa for, elemanın kendisi gerekiyorsa foreach uygundur.\n\nDöngü içinde continue bir yinelemeyi atlar, break döngüyü tamamen bitirir.",
            "for (int i = 1; i <= 3; i++)\n{\n    Console.WriteLine(i);\n}\n\nstring[] meyveler = [\"Elma\", \"Armut\"];\nforeach (string meyve in meyveler)\n{\n    Console.WriteLine(meyve);\n}",
            "• i++ → i'yi bir artırır.\n• Diziler sıfırdan indekslenir.\n• foreach ile dizi değiştirilemez; sadece okunur.",
            "• Sonsuz döngü (koşul hiç yanlış olmaz).\n• Dizi sınırlarının dışına çıkmak.\n• foreach içinde indis aramak.",
            "1'den 5'e kadar sayıları yazdıran for döngüsünü yazınız.", 4, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("for (int i = 0; i < 3; i++) döngüsü kaç kez çalışır?", "2", "3", "4", "Sonsuz", "B", "i = 0, 1, 2 değerleri için çalışır."),
                Q("foreach döngüsü ne yapar?", "Koşul test eder", "Koleksiyondaki her elemanı geziler", "Dosya siler", "Sadece sayar", "B", "Eleman eleman ilerler."),
                Q("Döngüyü tamamen bitiren anahtar kelime hangisidir?", "continue", "break", "return", "skip", "B", "break döngüden çıkar.")
            ],
            [
                E("1'den 10'a kadar çift sayıları yazdıran for döngüsü yazınız.", "i += 2 kullanın.", "for (int i = 2; i <= 10; i += 2) { Console.WriteLine(i); }", "İkişer artış."),
                E("string[] sehirler dizisini foreach ile yazdırın.", "Eleman tipi string.", "foreach (string sehir in sehirler) { Console.WriteLine(sehir); }", "Dizi tanımı: string[] sehirler = [\"İstanbul\", \"Ankara\"];")
            ]),

        Topic("cs-05", "csharp-baslangic", "Metotlar ve Parametreler",
            "Tekrar kullanılabilir kod blokları, parametre ve geri dönüş değeri.",
            "Kendi metodunu yazarsın; parametre geçirir ve sonuç döndürürsün.",
            "Değişkenler, koşullar ve döngüler.",
            "Metot, adlandırılmış bir kod bloğudur. İşareti: erişim belirleyici, dönüş tipi, ad ve parantez içinde parametreler.\n\nvoid dönüş değeri olmadığını gösterir. int Topla(int a, int b) ise iki sayı alıp toplamı döndürür.\n\nMetot adı Türkçe karakter içermemeli; anlamlı ve kısa olmalıdır.",
            "void Selamla(string ad)\n{\n    Console.WriteLine($\"Merhaba {ad}\");\n}\n\nint Topla(int a, int b)\n{\n    return a + b;\n}\n\nSelamla(\"Deniz\");\nConsole.WriteLine(Topla(4, 7));",
            "• Metot tanımından sonra çağrı yapılmalıdır.\n• return, metodun değerini geri verir.\n• Parametre sırası çağrıda önemlidir.",
            "• void metottan değer döndürmeye çalışmak.\n• Parametreleri yanlış sırada geçirmek.\n• return sonrasına ulaşılmaz kod yazmak.",
            "İki sayının çarpımını döndüren bir metot yazınız.", 5, 30,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("void dönüş tipi ne anlama gelir?", "Metot hiç çalışmaz", "Metot değer döndürmez", "Metot hata verir", "Metot sadece sayı döndürür", "B", "void değer döndürmeyen metot demektir."),
                Q("Bir metottan değer geri vermek için hangisi kullanılır?", "give", "return", "send", "output", "B", "return anahtar kelimesi kullanılır."),
                Q("int Topla(int a, int b) metodunu çağırmak için hangisi doğrudur?", "Topla(2)", "int x = Topla(2, 3);", "Topla()", "Topla[a,b]", "B", "İki parametre gereklidir.")
            ],
            [
                E("Yaş kontrolü yapan ve bool döndüren metot yazınız.", "bool dönüş tipi.", "bool YetiskinMi(int yas) { return yas >= 18; }", "Karşılaştırma sonucu bool döner."),
                E("Selamla metodunu \"Ayşe\" ile çağırın.", "Parametre metin.", "Selamla(\"Ayşe\");", "Metin çift tırnak içinde.")
            ]),

        Topic("cs-06", "csharp-baslangic", "Diziler (Arrays)",
            "Aynı tipte birden fazla değeri tutan diziler ve indeks mantığı.",
            "Dizi tanımlarsın; indeksle elemana erişir ve diziyi gezersin.",
            "Değişkenler ve döngüler.",
            "Dizi, aynı tipte değerlerin sıralı koleksiyonudur. Tanım: int[] sayilar = [4, 8, 15];\n\nİndeksler 0'dan başlar: sayilar[0] → 4, sayilar[2] → 15. Uzunluk: sayilar.Length → 3.\n\nDizi sınırlarının dışına erişim IndexOutOfRangeException verir. Son eleman: sayilar[^1].",
            "int[] sayilar = [4, 8, 15];\nConsole.WriteLine(sayilar[1]);      // 8\nConsole.WriteLine(sayilar.Length);  // 3\n\nforeach (int s in sayilar)\n{\n    Console.WriteLine(s);\n}",
            "• İndeks 0'dan başlar.\n• Length eleman sayısı, son indeks Length-1'dir.\n• foreach ile gezinirken indeks gerekmez.",
            "• sayilar[sayilar.Length] ile son elemana erişmeye çalışmak.\n• Tanımdan sonra boyut değiştirmeye çalışmak.\n• Boş dizide eleman okumak.",
            "Aşağıdaki kodun çıktısını yazınız: int[] a = [2, 4, 6]; Console.WriteLine(a[0] + a[2]);", 6, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("int[] a = [3, 6, 9]; a[1] değeri nedir?", "3", "6", "9", "Hata", "B", "İndeks 1 ikinci elemandır."),
                Q("int[] a = [1, 2]; Console.WriteLine(a[2]); ne olur?", "1", "2", "0", "IndexOutOfRangeException", "D", "Son indeks 1'dir; 2 sınır dışıdır."),
                Q("int[] a = [5, 10, 15]; Console.WriteLine(a[^1]); ne yazar?", "5", "10", "15", "Hata", "C", "^1 son elemandır: 15.")
            ],
            [
                E("3 elemanlı string dizisi tanımlayıp foreach ile yazdırınız.", "string[] kullanın.", "string[] isimler = [\"Ali\", \"Ayşe\", \"Mehmet\"]; foreach (string i in isimler) { Console.WriteLine(i); }", "foreach elemanları sırayla verir."),
                E("int[] a = [7, 3, 9]; dizisinin toplamını for döngüsüyle hesaplayınız.", "Toplam değişkeni tutun.", "int toplam = 0; for (int i = 0; i < a.Length; i++) { toplam += a[i]; }", "toplam = 19.")
            ]),

        Topic("cs-07", "csharp-baslangic", "Listeler (List<T>)",
            "Dinamik uzunluklu koleksiyonlar: ekleme, çıkarma, arama.",
            "List tanımlayıp eleman ekler/silersin; Count ile sayısını alırsın.",
            "Diziler.",
            "List<T> boyutu otomatik büyüyen koleksiyondur. Tanım: List<int> sayilar = [];\n\nTemel işlemler: Add (ekle), Remove (değerle sil), RemoveAt (indeksle sil), Contains (var mı), Count (eleman sayısı).\n\nDiziden farkı: eleman sayısı değişebilir. İndeksle erişim dizideki gibidir.",
            "List<string> ogrenciler = [];\nogrenciler.Add(\"Ali\");\nogrenciler.Add(\"Ayşe\");\nConsole.WriteLine(ogrenciler.Count);      // 2\nConsole.WriteLine(ogrenciler.Contains(\"Ali\")); // True\nogrenciler.Remove(\"Ali\");",
            "• Count eleman sayısıdır (dizideki Length değil).\n• Remove değere göre siler; yoksa hiçbir şey yapmaz.\n• Contains bool döndürür.",
            "• 'list.Length' demek.\n• RemoveAt ile Remove karıştırmak.\n• Silinmiş elemanı indeksle okumaya çalışmak.",
            "Aşağıdaki kodun çıktısını yazınız: List<int> l = [1, 2, 3]; l.Remove(2); Console.WriteLine(l.Count);", 7, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Listeye eleman ekleyen metot hangisidir?", "Push", "Add", "InsertOnly", "Append", "B", "List<T>.Add kullanılır."),
                Q("List<int> l = [4, 5]; l.Count değeri nedir?", "4", "5", "2", "0", "C", "Count eleman sayısıdır: 2."),
                Q("Hangisi listeden indeksle siler?", "Remove", "Delete", "RemoveAt", "Clear", "C", "RemoveAt(indeks) indeksle siler.")
            ],
            [
                E("Boş bir List<string> tanımlayıp iki şehir ekleyiniz.", "List<string> = [] kullanın.", "List<string> sehirler = []; sehirler.Add(\"Ankara\"); sehirler.Add(\"İzmir\");", "Add ile sırayla eklenir."),
                E("Listedeki tüm sayıları foreach ile yazdırınız.", "List<int> örneği.", "foreach (int s in sayilar) { Console.WriteLine(s); }", "List de foreach ile gezilir.")
            ]),

        Topic("cs-08", "csharp-baslangic", "String İşlemleri",
            "Metin uzunluğu, alt metin, bölme ve birleştirme işlemleri.",
            "string metotlarını kullanır; metinleri böler, arar ve biçimlendirirsin.",
            "Değişkenler ve metotlar.",
            "string değişmezdir (immutable); metotlar yeni metin döndürür.\n\nSık kullanılanlar: Length (uzunluk), ToUpper/ToLower, Substring (parça), Contains (içerir mi), Replace (değiştir), Split (böler), Trim (kırpır).\n\nBirleştirme: + veya string interpolation \"Merhaba {isim}\" biçiminde.",
            "string ad = \"  Ayşe  \";\nstring temiz = ad.Trim();           // \"Ayşe\"\nConsole.WriteLine(temiz.Length);    // 4\nConsole.WriteLine(temiz.ToUpper()); // AYŞE\nstring[] parcalar = \"a,b,c\".Split(','); // \"a\", \"b\", \"c\"",
            "• string değişmezdir; metot sonucu yeni değişkene atamak gerekir.\n• Length Türkçe karakterlerde de karakter sayar.\n• Split ayırıcı karakter alır.",
            "• 'ad.ToUpper();' yazıp sonucu kullanmamak.\n• Substring sınır dışına çıkmak.\n• Boş string'de hatalı erişim.",
            "Aşağıdaki kodun çıktısını yazınız: string s = \"Merhaba\"; Console.WriteLine(s.Substring(0, 3));", 8, 20,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("\"Merhaba\".Length kaçtır?", "6", "7", "8", "Hata", "B", "7 karakter vardır."),
                Q("string s = \"Kalem\"; s.Substring(0, 2) nedir?", "Kl", "Ka", "em", "Hata", "B", "0. indeksten 2 karakter: \"Ka\"."),
                Q("\"a-b-c\".Split('-') kaç eleman döndürür?", "2", "3", "4", "1", "B", "Ayırıcı 2 kez var; 3 parça.")
            ],
            [
                E("Kullanıcı adındaki boşlukları kırpıp büyük harfe çeviren kodu yazınız.", "Trim + ToUpper.", "string sonuc = giris.Trim().ToUpper();", "Metotlar zincirlenebilir."),
                E("\"ali,veli,ayşe\" metnini virgülden bölüp foreach ile yazdırınız.", "Split kullanın.", "string[] parcalar = \"ali,veli,ayşe\".Split(','); foreach (string p in parcalar) { Console.WriteLine(p); }", "3 parça oluşur.")
            ]),

        Topic("cs-09", "csharp-baslangic", "Sınıflar ve Nesneler",
            "Kendi veri tiplerini oluşturma: sınıf, alan, özellik ve nesne.",
            "Basit bir sınıf tanımlar; nesne yaratıp özelliklerine erişirsin.",
            "Değişkenler ve metotlar.",
            "Sınıf, veri ve davranışı birleştiren şablondur. class Ogrenci { public string Ad; public int Not; }\n\nNesne, sınıftan üretilen örnektir: Ogrenci o1 = new Ogrenci(); o1.Ad = \"Ali\";\n\nÖzellikler (property) kontrollü erişim sağlar: public string Ad { get; set; }. Constructor nesne kurulurken çalışır.",
            "class Ogrenci\n{\n    public string Ad { get; set; }\n    public int Not { get; set; }\n}\n\nOgrenci o1 = new Ogrenci { Ad = \"Ali\", Not = 85 };\nConsole.WriteLine(o1.Ad);",
            "• class ile tanımlanır, new ile nesne üretilir.\n• public alan/özellik dışarıdan erişilebilir.\n• Nesne başına ayrı veri saklanır.",
            "• Nesne yaratmadan sınıf üyelerini kullanmaya çalışmak.\n• 'new' yazmayı unutmak.\n• Özellik ile alan farkını karıştırmak.",
            "Kod parçasındaki hatayı bulunuz: class Kitap { public string Ad; } Console.WriteLine(k.Ad);", 9, 30,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Nesne üretmek için hangi anahtar kelime kullanılır?", "class", "new", "this", "object", "B", "new ile nesne kurulur."),
                Q("public string Ad { get; set; } yapısına ne denir?", "Alan (field)", "Özellik (property)", "Metot", "Constructor", "B", "get/set bloklu özelliktir."),
                Q("Constructor ne zaman çalışır?", "Program kapanınca", "Nesne üretilirken", "Her metot çağrısında", "Hata olunca", "B", "new çağrısıyla çalışır.")
            ],
            [
                E("Araba sınıfını Marka ve Yil özellikleriyle tanımlayıp nesne üretiniz.", "class + property.", "class Araba { public string Marka { get; set; } public int Yil { get; set; } } Araba a = new Araba { Marka = \"Togg\", Yil = 2024 };", "Nesne kurucu sözdizimi özellikleri doldurur."),
                E("Öğrenci sınıfından iki nesne üretip adlarını yazdırınız.", "Her nesne ayrıdır.", "Ogrenci o1 = new() { Ad = \"Ali\" }; Ogrenci o2 = new() { Ad = \"Ayşe\" }; Console.WriteLine(o1.Ad + \" \" + o2.Ad);", "İki ayrı nesne, iki ayrı veri.")
            ]),

        Topic("cs-10", "csharp-baslangic", "İstisnalar: try / catch",
            "Hataları güvenli yönetme: try, catch, finally ve yaygın istisna türleri.",
            "Hata üretebilecek kodu try/catch ile sarar; kullanıcıya anlamlı mesaj verirsin.",
            "Koşullar ve metotlar.",
            "Çalışma anında hata istisna (exception) fırlatır. try bloğu korunacak kodu, catch bloğu hatayı yakalar.\n\nSık türler: FormatException (sayıya çevrilemeyen metin), IndexOutOfRangeException (sınır dışı), DivideByZeroException (tamsayıda sıfıra bölme), NullReferenceException (boş nesneye erişim).\n\nfinally her durumda çalışır.",
            "try\n{\n    int sayi = int.Parse(giris);\n    Console.WriteLine(10 / sayi);\n}\ncatch (FormatException)\n{\n    Console.WriteLine(\"Geçerli sayı girin.\");\n}\ncatch (DivideByZeroException)\n{\n    Console.WriteLine(\"Sıfıra bölme olmaz.\");\n}\nfinally\n{\n    Console.WriteLine(\"Bitti.\");\n}",
            "• Catch blokları özel türden genele sıralanır.\n• Hata mesajını kullanıcıya açıkça göster; sessizce yutma.\n• finally hata olsa da olmasa da çalışır.",
            "• Boş catch (hatayı yutmak).\n• int.Parse'da FormatException beklememek.\n• catch(Exception) ile her hatayı tek tip geçiştirmek.",
            "int.Parse(\"abc\") hangi istisnayı fırlatır?", 10, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("int.Parse(\"abc\") ne fırlatır?", "NullReferenceException", "FormatException", "IndexOutOfRangeException", "DivideByZeroException", "B", "Metin sayıya çevrilemez: FormatException."),
                Q("try bloğunda hata olursa ne olur?", "Program kapanır", "catch bloğu çalışır", "finally çalışmaz", "Kod yeniden çalışır", "B", "Uygun catch bloğu çalışır."),
                Q("finally bloğu ne zaman çalışır?", "Sadece hata olursa", "Sadece hata olmazsa", "Her durumda", "Hiçbir zaman", "C", "finally her durumda çalışır.")
            ],
            [
                E("Kullanıcı girdisini int'e çeviren ve FormatException'ı yakalayan kod yazınız.", "try + int.Parse.", "try { int sayi = int.Parse(giris); } catch (FormatException) { Console.WriteLine(\"Sayı girin.\"); }", "Kullanıcıya anlamlı mesaj verilir."),
                E("Bölme işleminde sıfıra bölmeyi yakalayan kod yazınız.", "DivideByZeroException.", "try { Console.WriteLine(a / b); } catch (DivideByZeroException) { Console.WriteLine(\"b sıfır olamaz.\"); }", "Tamsayı bölmesinde sıfır hata verir.")
            ]),

        Topic("cs-11", "csharp-baslangic", "Kod Okuma ve Hata Bulma",
            "Başkasının kodunu okuma, çıktıyı tahmin etme ve mantık hatasını bulma.",
            "Kısa kod parçasının çıktısını önceden tahmin eder; mantık hatasını bulursun.",
            "Değişkenler, koşullar, döngüler.",
            "Kodu okurken sırayı takip et: 1) Değişkenlerin başlangıç değeri, 2) Satır satır yürütme, 3) Döngüde her yinelemede değer değişimi, 4) Koşulların hangi dallara girdiği.\n\nYaygın mantık hataları: = ile == karışıklığı, döngü sınırı (<= mı < mi), değişkeni yanlış yerde güncelleme.",
            "int toplam = 0;\nfor (int i = 1; i <= 3; i++)\n{\n    toplam += i;\n}\nConsole.WriteLine(toplam); // 6 (1+2+3)\n\n// Hatalı: i < 3 yazsaydı toplam 3 olurdu.",
            "• Kodu zihinde satır satır çalıştır.\n• Döngü değişkenini her adımda yeniden yaz.\n• = atama, == karşılaştırmadır.",
            "• Döngünün son değerini unutmak.\n• Koşulun sınırını (eşitlik) atlamak.\n• Değişkenin eski değeriyle hesap yapmak.",
            "Aşağıdaki kodun çıktısını yazınız: int x = 5; x = x + 2; x = x * 2; Console.WriteLine(x);", 11, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("int x = 3; x += 4; x değeri nedir?", "3", "4", "7", "12", "C", "+= 4, x'i 4 artırır: 7."),
                Q("for (int i = 0; i < 4; i++) kaç kez çalışır?", "3", "4", "5", "Sonsuz", "B", "i = 0, 1, 2, 3 → 4 kez."),
                Q("if (x = 5) yazımındaki hata nedir?", "Parantez eksik", "= yerine == olmalı", "if geri döner", "Noktalı virgül", "B", "Atama == karşılaştırma değildir."),
                Q("int toplam = 0; foreach (int s in [2, 3]) toplam += s; sonrası toplam?", "2", "3", "5", "6", "C", "2+3 = 5.")
            ],
            [
                E("1'den 100'e kadar sayıların toplamını hesaplayan kod yazınız.", "Döngü sınırına dikkat.", "int toplam = 0; for (int i = 1; i <= 100; i++) { toplam += i; } Console.WriteLine(toplam);", "Sonuç 5050."),
                E("Hatayı bulunuz ve düzeltiniz: for (int i = 1; i < 5; i++) { Console.WriteLine(i); } — 1'den 5'e kadar yazdırmak isteniyor.", "Sınır operatörü.", "for (int i = 1; i <= 5; i++) { Console.WriteLine(i); }", "< yerine <= kullanılmalı.")
            ]),

        Topic("cs-12", "csharp-baslangic", "Mini Proje: Hesap Makinesi",
            "Öğrendiğin her şeyi birleştir: kullanıcıdan girdi al, doğrula, işlem yap, sonucu göster.",
            "Konsolda çalışan dört işlemli bir hesap makinesini parça parça kurarsın.",
            "Değişkenler, koşullar, döngüler, metotlar, try/catch.",
            "Projeyi adımlarla kur: 1) Kullanıcıdan iki sayı al (double.Parse + try/catch), 2) İşlem seç (+, -, *, /), 3) switch ile doğru işlemi uygula, 4) Bölmede sıfır kontrolü yap, 5) Sonucu yaz, 6) Kullanıcı 'çık' yazana kadar döngüde devam et.\n\nHer adımı ayrı metot yap: SayiAl(), Hesapla(); Main içinde döngü.",
            "static double Hesapla(double a, double b, string islem)\n{\n    return islem switch\n    {\n        \"+\" => a + b,\n        \"-\" => a - b,\n        \"*\" => a * b,\n        \"/\" => b == 0 ? 0 : a / b,\n        _ => 0\n    };\n}",
            "• Girdiyi her zaman doğrula (try/catch).\n• Sıfıra bölmeyi kontrol et.\n• Tek büyük kod yerine küçük metotlar yaz.",
            "• Girdi doğrulamayı atlamak.\n• Tüm mantığı Main'e yığmak.\n• Sonucu hiç göstermemek.",
            "Proje adımı: kullanıcıdan iki sayı alıp toplamını yazan kodu yazınız.", 12, 40,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Hesap makinesinde kullanıcı girdisini hangi kontrolle almalı?", "Direkt int.Parse", "try/catch ile", "if ile", "while ile", "B", "FormatException yakalanmalı."),
                Q("Bölme işleminde hangi durum kontrol edilmeli?", "Sayının büyüklüğü", "Bölenin sıfır olması", "Sonucun negatifi", "Hiçbiri", "B", "Sıfıra bölme hatası verir."),
                Q("Programın sürekli çalışması için ne kullanılır?", "if", "for", "while döngüsü", "switch", "C", "Kullanıcı çıkana kadar while uygundur.")
            ],
            [
                E("İki sayının ortalamasını döndüren metot yazınız.", "(a + b) / 2.", "double Ortalama(double a, double b) { return (a + b) / 2; }", "Metot + dönüş tipi bilgisi kullanılır."),
                E("Kullanıcı 'çık' yazana kadar sayı soran döngü iskeletini yazınız.", "while + break.", "while (true) { string g = Console.ReadLine(); if (g == \"çık\") break; }", "Kullanıcı çıkışı kontrol edebilir.")
            ])

    ];

    private static ResourceSeed R(
        string key, string title, string description, string provider, string url,
        string subject, string topic, string examType, string language, string cefr,
        string resourceType, string accessType, bool requiresLogin, string licenseType,
        string attribution, string contentMode, bool isOfficial, string? lastVerifiedAt,
        string verificationStatus, string notes, int sortOrder)
        => new(key, title, description, provider, url, subject, topic, examType, language,
            cefr, resourceType, accessType, requiresLogin, licenseType, attribution,
            contentMode, isOfficial, lastVerifiedAt ?? "", verificationStatus, notes, sortOrder);

    private static QuizSeed Q(
        string prompt, string a, string b, string c, string d, string correct, string explanation)
        => new(prompt, a, b, c, d, correct, explanation);

    private static ExerciseSeed E(
        string prompt, string hint, string answer, string solution)
        => new(prompt, hint, answer, solution);

    private static TopicSeed Topic(
        string key, string track, string title, string summary, string objectives,
        string prerequisites, string explanation, string examples, string rules,
        string mistakes, string exercise, int sortOrder, int minutes,
        IReadOnlyList<string> resourceKeys, IReadOnlyList<QuizSeed> questions,
        IReadOnlyList<ExerciseSeed> exercises, string contentStatus = "ready")
        => new(key, track, title, summary, objectives, prerequisites, explanation,
            examples, rules, mistakes, exercise, sortOrder, minutes, questions,
            exercises, resourceKeys, contentStatus);
}
