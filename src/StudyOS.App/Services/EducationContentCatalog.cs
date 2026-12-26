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
        new("csharp-baslangic", "C# Başlangıç", "C# ile programlamaya adım adım giriş; kod, açıklama ve alıştırma.", "Yazılım", "tr", "", 2),
        new("ingilizce-a2", "İngilizce A2", "CEFR A2 düzeyi; A1 temelinin üstünde geçmiş zaman, karşılaştırma ve Present Perfect.", "Dil", "en", "A2", 0),
        new("web-temelleri", "Web Temelleri", "HTML, CSS ve JavaScript ile sıfırdan web sayfası yapımı; uygulamalı konular.", "Yazılım", "tr", "", 0),
        new("tyt-turkce", "TYT Türkçe", "Anlam bilgisi, paragraf, yazım ve noktalama kuralları; MEB/OGM müfredatına uyumlu özgün anlatım.", "TYT", "tr", "", 3),
        new("tyt-geometri", "TYT Geometri", "Üçgenler, benzerlik, alan ve çokgenler; adım adım şekil okuma ve kural uygulamaları.", "TYT", "tr", "", 4),
        new("tyt-fizik", "TYT Fizik", "Fizik bilimi, madde, hareket, kuvvet ve enerji; temel yasa ve birim analizleri.", "TYT", "tr", "", 5),
        new("tyt-kimya", "TYT Kimya", "Atom yapısı, periyodik sistem, kimyasal türler ve maddenin hâlleri.", "TYT", "tr", "", 6),
        new("tyt-biyoloji", "TYT Biyoloji", "Canlıların temel bileşenleri, hücre organelleri ve sınıflandırma.", "TYT", "tr", "", 7),
        new("tyt-tarih", "TYT Tarih", "Tarih bilimi, ilk uygarlıklar ve Türk-İslam tarihi; neden-sonuç ilişkileri.", "TYT", "tr", "", 8),
        new("tyt-cografya", "TYT Coğrafya", "Coğrafi konum, harita bilgisi ve iklim elemanları.", "TYT", "tr", "", 9),
        new("ayt-matematik", "AYT Matematik", "Polinomlar, ikinci derece denklemler, parabol, logaritma, diziler ve limit temelleri.", "AYT", "tr", "", 10),
        new("tyt-felsefe", "TYT Felsefe", "Felsefenin konusu ve yöntemi, bilgi ile varlık felsefesi; kavram analizi ve akıl yürütme.", "TYT", "tr", "", 11),
        new("tyt-din-kulturu", "TYT Din Kültürü", "İslam'da ibadetlerin temeli, Kur'an ve Sünnet, Hz. Muhammed'in hayatı ve tebliği.", "TYT", "tr", "", 12),
        new("ayt-fizik", "AYT Fizik", "Vektörler ve kuvvet, iş-enerji ilişkisi, elektrik alan ve potansiyel; adım adım problem çözme.", "AYT", "tr", "", 13),
        new("ayt-kimya", "AYT Kimya", "Kimyasal bağlar, çözeltiler ve derişim, asit-baz dengesi.", "AYT", "tr", "", 14),
        new("ayt-biyoloji", "AYT Biyoloji", "Hücre zarı ve madde taşınması, protein sentezi, kalıtımın temelleri.", "AYT", "tr", "", 15),
        new("ayt-edebiyat", "AYT Edebiyat", "Şiir inceleme, roman ve hikâye unsurları, tiyatro unsurları.", "AYT", "tr", "", 16),
        new("python-temel", "Python Başlangıç", "Python ile değişkenler ve veri tipleri, koşullar ve döngüler, fonksiyonlar ve modüller.", "Yazılım", "tr", "", 17),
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
        R("bbc-learning", "BBC Learning English", "BBC'nin resmî İngilizce öğrenme sitesi; dinleme ve telaffuz etkinlikleri.",
            "BBC", "https://www.bbc.co.uk/learningenglish", "İngilizce", "Listening / Pronunciation", "Dil", "en", "A1-C2", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "BBC Learning English", "ExternalLink", true, null, "Alan adı resmî BBC adresine düzeltildi; sayfa içeriği bu oturumda doğrulanamadı",
            "Yalnızca resmî bağlantı; içerik kopyalanmaz.", 6),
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
        R("freecodecamp", "freeCodeCamp", "İnteraktif kodlama müfredatı. Curriculum GraphQL API'sinden yalnızca süper blok metaverisi alınır; ders içeriği indirilmez.",
            "freeCodeCamp", "https://www.freecodecamp.org/learn/", "Yazılım", "Programlama", "Yazılım", "en", "", "Interactive", "Free", false,
            "CC BY-NC-SA 4.0 (yalnızca metadata/bağlantı)", "freeCodeCamp", "ExternalLink", true, VerificationDate, "Curriculum GraphQL metadata API'si ve şeması doğrulandı (alfa; şema/endpoint değişebilir)",
            "Metadata sağlayıcısı 'freecodecamp-curriculum' ile çalışır; lisans URL: https://creativecommons.org/licenses/by-nc-sa/4.0/", 11),
        R("eba", "EBA – Eğitim Bilişim Ağı", "Millî Eğitim Bakanlığı'nın resmî dijital eğitim platformu; ders içerikleri ve canlı dersler.",
            "Millî Eğitim Bakanlığı", "https://www.eba.gov.tr/", "Genel", "", "TYT,AYT", "tr", "", "Lesson", "FreeWithAccount", true,
            "Resmî kamu platformu", "MEB", "ExternalLink", true, null, "Resmî alan adı; içerik erişimi oturum gerektirebilir",
            "Yalnızca resmî siteyi açar; içerik kopyalanmaz.", 12),
        R("meb-aol", "MEB Açık Öğretim Lisesi", "Açık öğretim lisesi resmî ders materyalleri ve duyuruları.",
            "Millî Eğitim Bakanlığı", "https://aol.meb.gov.tr/", "Genel", "", "Genel", "tr", "", "Documentation", "Free", false,
            "Resmî kamu platformu", "MEB AÖL", "ExternalLink", true, null, "Resmî alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Yalnızca resmî bağlantı; içerik kopyalanmaz.", 13),
        R("btk-akademi", "BTK Akademi", "BTK'nın resmî uzaktan eğitim portalı; C#, Python ve İngilizce dahil ücretsiz kurslar.",
            "BTK Akademi", "https://www.btkakademi.gov.tr/", "Yazılım", "C# / Python", "Yazılım", "tr", "", "Lesson", "Free", false,
            "Resmî kamu platformu", "BTK Akademi", "ExternalLink", true, null, "Resmî alan adı; kurs listesi bu oturumda doğrulanamadı",
            "İngilizce A1 kursları için de resmî bağlantı; içerik kopyalanmaz.", 14),
        R("gelecegiyazanlar", "Turkcell Geleceği Yazanlar", "Turkcell'in resmî yazılım eğitim programı; C# ve Python yolları.",
            "Turkcell", "https://gelecegiyazanlar.turkcell.com.tr/", "Yazılım", "C# / Python", "Yazılım", "tr", "", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Turkcell Geleceği Yazanlar", "ExternalLink", false, null, "Bilinen resmî alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Bazı programlar başvuru/onay gerektirebilir.", 15),
        R("patika", "Patika.dev", "Türkçe yazılım öğrenme yolları ve bootcamp'ler.",
            "Patika.dev", "https://www.patika.dev/", "Yazılım", "", "Yazılım", "tr", "", "Lesson", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Patika.dev", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Ücretsiz ve ücretli yollar sayfada ayrılır; ücretli içerik ücretsiz gösterilmez.", 16),
        R("datacamp", "DataCamp", "Veri bilimi ve Python etkileşimli dersleri.",
            "DataCamp", "https://www.datacamp.com/", "Yazılım", "Python", "Yazılım", "en", "", "Interactive", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "DataCamp", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Ücretsiz önizleme ve abonelik ayrımı sayfadadır.", 17),
        R("sololearn", "SoloLearn", "C# ve Python dâhil mobil yazılım dersleri.",
            "SoloLearn", "https://www.sololearn.com/", "Yazılım", "C# / Python", "Yazılım", "en", "", "Lesson", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "SoloLearn", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Ücretsiz ve premium içerik ayrımı sayfadadır.", 18),
        R("yazbel", "YazBel Python Belgeleri", "Kapsamlı Türkçe Python belgelendirmesi (GitHub deposu). CC BY-NC-SA 3.0 lisansı nedeniyle yalnızca bağlantı verilir.",
            "YazBel", "https://github.com/yazbel/python", "Yazılım", "Python", "Yazılım", "tr", "", "Documentation", "Free", false,
            "CC BY-NC-SA 3.0 (yalnızca bağlantı; yeniden dağıtım yok)", "YazBel", "ExternalLink", true, VerificationDate, "Depo ve lisans doğrulandı (web araması)",
            "İçerik Study OS içinde yeniden yayımlanmaz; resmî depoya bağlantı açılır. Lisans URL: https://creativecommons.org/licenses/by-nc-sa/3.0/", 19),
        R("voa-learning", "VOA Learning English", "VOA'nın resmî İngilizce öğrenme sitesi; A1–B1 dinleme ve okuma etkinlikleri.",
            "VOA", "https://learningenglish.voanews.com/", "İngilizce", "Listening / Reading", "Dil", "en", "A1", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "VOA Learning English", "ExternalLink", true, null, "Resmî alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Başlangıç seviyesi dinleme için resmî bağlantı.", 20),
        R("test-english", "Test-English", "Gramer ve kelime testleri; A1 konularına yönelik ücretsiz pratik.",
            "Test-English", "https://www.test-english.com/", "İngilizce", "Grammar / Vocabulary", "Dil", "en", "A1", "Exercise", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Test-English", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Örneğin 'am/is/are' dersinden sonra aynı konuya yönelik pratik bağlantısı olarak önerilebilir.", 21),
        R("duolingo", "Duolingo", "Oyunlaştırmalı dil öğrenme uygulaması ve web sitesi.",
            "Duolingo", "https://www.duolingo.com/", "İngilizce", "Speaking / Writing", "Dil", "en", "A1", "Lesson", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Duolingo", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Ücretsiz ve abonelikli içerik ayrımı sayfadadır.", 22),
        R("busuu", "Busuu", "Günlük dersler ve konuşma pratikleri.",
            "Busuu", "https://www.busuu.com/", "İngilizce", "Speaking / Listening", "Dil", "en", "A1", "Lesson", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Busuu", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Bazı konuşma özellikleri hesap/abonelik gerektirebilir.", 23),
        R("quizlet", "Quizlet", "Kelime kartı ve çalışma setleri; kullanıcı kendi setlerini de oluşturabilir.",
            "Quizlet", "https://quizlet.com/", "İngilizce", "Vocabulary", "Dil", "en", "", "Tool", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Quizlet", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Başka kullanıcıların setlerini Study OS'a aktarmaz; yalnızca bağlantı.", 24),
        R("wordwall", "Wordwall", "Etkileşimli kelime ve gramer etkinlikleri üretme platformu.",
            "Wordwall", "https://wordwall.net/", "İngilizce", "Vocabulary / Grammar", "Dil", "en", "", "Exercise", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Wordwall", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "Yalnızca resmî etkinlik sayfasına bağlantı.", 25),
        R("anki", "Anki (kişisel öğrenme kartı sistemi)", "Kullanıcının kendi CSV/TSV kartlarıyla çalıştığı açık kaynaklı kart sistemi; AnkiWeb eşitleme.",
            "Anki", "https://apps.ankiweb.net/", "İngilizce", "Vocabulary", "Dil", "en", "", "Tool", "Free", false,
            "Açık kaynak masaüstü uygulaması; kart içeriği kullanıcıya aittir", "Anki", "ExternalLink", true, null, "Resmî alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "AnkiConnect yerel entegrasyonu henüz geliştirilmedi; başka sitelerin kartlarını çekmez.", 26),
        R("loecsen", "Loecsen", "Kelime ve telaffuz odaklı başlangıç İngilizce dersleri.",
            "Loecsen", "https://www.loecsen.com/", "İngilizce", "Vocabulary / Pronunciation", "Dil", "en", "A1", "Lesson", "Freemium", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Loecsen", "ExternalLink", false, null, "Bilinen alan adı; sayfa içeriği bu oturumda doğrulanamadı",
            "A1 başlangıç için resmî bağlantı.", 27),
        R("bikifi", "Bikifi", "Ücretsiz ve güncel lise ders notları ve video içerikleri.",
            "Bikifi", "https://bikifi.com/", "Genel", "", "TYT,AYT", "tr", "", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Bikifi", "ExternalLink", false, VerificationDate, "Alan adı ve içerik başlığı web aramasıyla doğrulandı",
            "Yalnızca resmî siteye bağlantı; içerik kopyalanmaz.", 28),
        R("alonot", "Alonot", "Lise ders notları, çalışma dosyaları ve eğitim kaynakları.",
            "Alonot", "https://alonot.com/", "Genel", "", "TYT,AYT", "tr", "", "Documentation", "Unknown", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Alonot", "ExternalLink", false, VerificationDate, "Alan adı ve içerik başlığı web aramasıyla doğrulandı",
            "Ücretlendirme sayfadan kontrol edilmeli; yalnızca bağlantı.", 29),
        R("sorubak", "Sorubak", "Yazılı ve sınav dokümanları ile lise eğitim kaynakları.",
            "Sorubak", "https://www.sorubak.com/", "Genel", "", "TYT,AYT", "tr", "", "Documentation", "Unknown", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Sorubak", "ExternalLink", false, VerificationDate, "Alan adı ve site başlığı web aramasıyla doğrulandı",
            "Tekil dosyaların kullanım hakları ayrıca değerlendirilmeden içerik alınmaz; yalnızca bağlantı.", 30),
        R("tonguc-akademi", "Tonguç Akademi", "Lise ve sınav hazırlık online eğitim platformu.",
            "Tonguç Akademi", "https://www.tongucakademi.com/", "Genel", "", "TYT,AYT", "tr", "", "Lesson", "Unknown", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Tonguç Akademi", "ExternalLink", false, VerificationDate, "Alan adı web aramasıyla doğrulandı",
            "Ücretlendirme sayfadan kontrol edilmeli; yalnızca bağlantı.", 31),
        R("doping-hafiza", "Doping Hafıza", "YKS, TYT, AYT, LGS hazırlık dijital öğrenme platformu.",
            "Doping Hafıza", "https://www.dopinghafiza.com/", "Genel", "", "TYT,AYT", "tr", "", "Lesson", "Paid", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Doping Hafıza", "ExternalLink", false, VerificationDate, "Alan adı ve ücretli paket sayfaları web aramasıyla doğrulandı",
            "Ücretli eğitim paketleri sunar; Study OS yalnızca resmî bağlantı verir.", 32),
        R("limon-ders", "Limon Ders", "Online lise ve sınav hazırlık eğitim sitesi.",
            "Limon Ders", "https://limonders.com/", "Genel", "", "TYT,AYT", "tr", "", "Lesson", "Unknown", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Limon Ders", "ExternalLink", false, VerificationDate, "Alan adı ve site başlığı web aramasıyla doğrulandı",
            "Ücretlendirme sayfadan kontrol edilmeli; yalnızca bağlantı.", 33),
        R("furkan-morova", "Furkan Morova – Online Yazılım Eğitimleri", "C# ve Python odaklı online yazılım eğitimleri.",
            "Furkan Morova", "https://furkanmorova.com/", "Yazılım", "C# / Python", "Yazılım", "tr", "", "Lesson", "Unknown", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Furkan Morova", "ExternalLink", false, VerificationDate, "Alan adı ve eğitim başlığı web aramasıyla doğrulandı",
            "Yalnızca resmî bağlantı; içerik kopyalanmaz.", 34),
        R("coddy", "Coddy.tech", "Python, JavaScript ve programlama için ücretsiz etkileşimli kodlama kursları.",
            "Coddy", "https://coddy.tech/", "Yazılım", "Python / Programlama", "Yazılım", "en", "", "Interactive", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Coddy.tech", "ExternalLink", false, VerificationDate, "Alan adı ve ücretsiz kurs içerikleri web aramasıyla doğrulandı",
            "Yalnızca resmî bağlantı; alıştırma içeriği Study OS'a alınmaz.", 35),
        R("tolgahan", "Tolgahan.dev – Ücretsiz Programlama Kursları", "Java, Python, JavaScript, Spring Boot ve Docker için ücretsiz programlama kursları.",
            "Tolgahan.dev", "https://tolgahan.dev/", "Yazılım", "Python / Programlama", "Yazılım", "tr", "", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Tolgahan.dev", "ExternalLink", false, VerificationDate, "Gerçek adres ve ücretsiz kurs içerikleri web aramasıyla doğrulandı; önceki bağlantı eşleşme hatası giderildi",
            "Yalnızca resmî bağlantı; içerik kopyalanmaz.", 36),
        R("dersimiz-ingilizce", "Dersimiz İngilizce", "Ücretsiz İngilizce gramer konu anlatımları, kelime listeleri ve testler.",
            "Dersimiz İngilizce", "https://dersimizingilizce.com/", "İngilizce", "Grammar / Vocabulary", "Dil", "tr", "", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Dersimiz İngilizce", "ExternalLink", false, VerificationDate, "Alan adı ve ücretsiz içerik başlığı web aramasıyla doğrulandı",
            "Türkçe anlatımlı gramer desteği için resmî bağlantı.", 37),
        R("yaman-ingilizce", "Yaman İngilizce", "A1–C2 seviyelerinde Türkçe anlatımlı ücretsiz İngilizce öğrenme sitesi.",
            "Yaman İngilizce", "https://yamaningilizce.com/", "İngilizce", "Grammar / Vocabulary", "Dil", "tr", "A1-C2", "Lesson", "Free", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Yaman İngilizce", "ExternalLink", false, VerificationDate, "Alan adı ve A1–C2 ücretsiz içerik başlığı web aramasıyla doğrulandı",
            "Türkçe gramer desteği için resmî bağlantı.", 38),
        R("temelden-ingilizce", "Temelden İngilizce", "Online genel/temel İngilizce eğitim platformu.",
            "Temelden İngilizce", "https://www.temeldeningilizce.com/", "İngilizce", "Grammar", "Dil", "tr", "A1", "Lesson", "Unknown", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Temelden İngilizce", "ExternalLink", false, VerificationDate, "Alan adı web aramasıyla doğrulandı",
            "Ücretlendirme sayfadan kontrol edilmeli; yalnızca bağlantı.", 39),
        R("dil-kutusu", "Dil Kutusu", "Birebir online/yüz yüze İngilizce özel ders platformu.",
            "Dil Kutusu", "https://dilkutusu.com.tr/", "İngilizce", "Speaking", "Dil", "tr", "", "Lesson", "Paid", false,
            "Yayımcı sitesi; yeniden kullanım izni alınmadı", "Dil Kutusu", "ExternalLink", false, VerificationDate, "Alan adı ve özel ders hizmeti web aramasıyla doğrulandı",
            "Ücretli özel ders hizmeti; Study OS yalnızca resmî bağlantı verir.", 40)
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
            ["ogm-materyal", "mebi", "khan-tr", "eba", "bikifi", "alonot"],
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

        Topic("tyt-mat-06", "tyt-matematik", "Üslü Sayılar",
            "Üs alma işleminin kuralları; aynı tabanlı üslü sayıların işlemleri.",
            "Üs kurallarını (çarpma, bölme, kuvvet) uygularsın; negatif ve sıfır üssü yorumlarsın.",
            "Sayılar ve İşlemler.",
            "Üs, bir sayının kaç kez kendisiyle çarpıldığını gösterir. Aynı tabanlı üslü sayılarda çarpma üsleri toplar: a^m · a^n = a^(m+n). Bölmede üsler çıkarılır.\n\n(a^m)^n = a^(m·n) kuraldır. Negatif üs tersine çevirir: a^(-n) = 1/a^n. Sıfırdan farklı her sayının 0. kuvveti 1'dir.\n\nTaban negatifse çift üs pozitif, tek üs negatif sonuç verir.",
            "2^3 · 2^2 = 2^5 = 32. (3^2)^2 = 3^4 = 81. 5^(-2) = 1/25.",
            "• a^m · a^n = a^(m+n); a^m / a^n = a^(m-n).\n• a^0 = 1 (a ≠ 0).\n• a^(-n) = 1/a^n.",
            "• Üsleri tabanla çarpmak (2^3 · 2^2 = 4^5 değil).\n• Negatif üssü negatif sayı sanmak.\n• (-2)^2 ile -2^2 karıştırmak.",
            "2^5 · 4^2 işleminin sonucunu 2'nin kuvveti olarak yazınız.", 6, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("2^3 · 2^2 işleminin sonucu kaçtır?", "16", "32", "64", "8", "B", "Aynı tabanda çarpmada üsler toplanır: 2^5 = 32."),
                Q("3^0 + 2^(-1) işleminin sonucu kaçtır?", "3/2", "1/2", "2", "5/2", "A", "3^0 = 1, 2^(-1) = 1/2; toplam 3/2."),
                Q("(2^3)^2 işleminin sonucu kaçtır?", "64", "32", "12", "128", "A", "Üsler çarpılır: 2^6 = 64."),
            ],
            [
                E("2^5 · 4^2 sonucunu 2'nin kuvveti olarak yazınız.", "4'ü 2^2 olarak yaz.", "2^9", "4^2 = 2^4; 2^5 · 2^4 = 2^9 = 512."),
            ]),

        Topic("tyt-mat-07", "tyt-matematik", "Köklü Sayılar",
            "Karekök alma kuralları; kök içinden çarpan çıkarma ve kök altına girme.",
            "Karekökün özelliklerini uygularsın; köklü ifadeleri sadeleştirirsin.",
            "Üslü Sayılar.",
            "Karekök, karesi verilen sayıyı bulma işlemidir. Çarpımın kökü köklerin çarpımıdır: √(a·b) = √a · √b. Bu kural kök içini sadeleştirmek için kullanılır.\n\n√(a/b) = √a / √b. Kök içinden çarpan çıkarırken tam kare bölenleri ararsın: √72 = √(36·2) = 6√2.\n\nNegatif sayının gerçek sayılarda karekökü yoktur; √(a^2) = |a|.",
            "√50 = √(25·2) = 5√2. √8 + √18 = 2√2 + 3√2 = 5√2. √16 = 4.",
            "• √(a·b) = √a · √b (a, b ≥ 0).\n• √(a/b) = √a / √b (b > 0).\n• Kök içindeki tam kareler dışarı çıkar.",
            "• √(a+b) = √a + √b sanmak (yanlıştır).\n• Tam kare böleni gözden kaçırmak.\n• √(a^2) = a yazıp mutlak değeri unutmak.",
            "√12 + √27 ifadesini sadeleştirip toplayınız.", 7, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("√32 ifadesinin en sade hâli nedir?", "2√8", "4√2", "8√2", "2√4", "B", "√32 = √(16·2) = 4√2."),
                Q("√3 · √12 işleminin sonucu kaçtır?", "6", "36", "√15", "9", "A", "√36 = 6."),
                Q("√2 + √8 toplamı nedir?", "3√2", "√10", "2√4", "4", "A", "√8 = 2√2; √2 + 2√2 = 3√2."),
            ],
            [
                E("√12 + √27 toplamını sadeleştiriniz.", "Tam kare bölenleri ara: 12 = 4·3, 27 = 9·3.", "5√3", "√12 = 2√3; √27 = 3√3; toplam 5√3."),
            ]),

        Topic("tyt-mat-08", "tyt-matematik", "Mutlak Değer",
            "Mutlak değerin anlamı; denklemlerde ve ifadelerde kullanımı.",
            "Mutlak değeri uzaklık olarak yorumlarsın; basit mutlak değerli denklemleri çözüp ifadeleri sadeleştirirsin.",
            "Sayılar ve İşlemler.",
            "Mutlak değer bir sayının sıfıra uzaklığıdır; her zaman negatif olmayan değerdir: |5| = 5, |-5| = 5.\n\n|a| = a ifadesi a ≥ 0 için a, a < 0 için -a olur. Mutlak değerli denklem çözümünde iki durum ayrılır: |x - 3| = 2 ise x - 3 = 2 veya x - 3 = -2, yani x = 5 veya x = 1.\n\nToplama işleminde |a + b| ≤ |a| + |b|; eşitlik a ve b aynı işaretliyken sağlanır.",
            "|-7| = 7. |x - 3| = 2 → x = 5 veya x = 1. |(-3) + 5| = 2 < 8 = |-3| + |5|.",
            "• |a| ≥ 0 her zaman.\n• |a·b| = |a| · |b|.\n• |a + b| ≤ |a| + |b|.",
            "• Mutlak değerin sonucu negatif sanmak.\n• İki durumu (pozitif/negatif) yazmayı unutmak.\n• |a| = -a ifadesini a pozitifken kullanmak.",
            "|2x - 4| = 6 denklemini sağlayan x değerlerini bulunuz.", 8, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("|-4| + |3| işleminin sonucu kaçtır?", "1", "7", "-7", "-1", "B", "|-4| = 4, |3| = 3; toplam 7."),
                Q("|x - 2| = 5 denklemini sağlayan x değerleri toplamı kaçtır?", "4", "10", "-4", "0", "A", "x = 7 veya x = -3; toplam 4."),
                Q("|a·b| = 12 ve |a| = 3 ise |b| kaçtır?", "4", "9", "36", "-4", "A", "|a·b| = |a|·|b| → 12 = 3·|b| → |b| = 4."),
            ],
            [
                E("|2x - 4| = 6 denklemini çözünüz.", "İki durum yaz: içerideki pozitif ve negatif.", "x = 5 veya x = -1", "2x - 4 = 6 → x = 5; 2x - 4 = -6 → x = -1."),
            ]),

        Topic("tyt-mat-09", "tyt-matematik", "Bölme ve Bölünebilme",
            "Bölme işlemi terimleri; 2, 3, 4, 5, 6, 9, 10 kuralına bölünebilme kuralları.",
            "Bölünebilme kurallarını uygulayıp bölme işleminin pay, bölen, bölüm ve kalan ilişkisini kurarsın.",
            "Sayılar ve İşlemler.",
            "Bölmede bölünen = bölen × bölüm + kalan; kalan bölenin mutlak değerinden küçüktür.\n\nBölünebilme kuralları: 2 → son rakam çift; 3 → rakamlar toplamı 3'ün katı; 4 → son iki rakam 4'ün katı; 5 → son rakam 0 veya 5; 6 → 2 ve 3 kuralları birlikte; 9 → rakamlar toplamı 9'un katı; 10 → son rakam 0.\n\nBu kurallar büyük sayıları hızla elemede kullanılır.",
            "735 sayısı 3'e bölünür (7+3+5=15). 1248 sayısının 4'e bölünmesi: son iki rakam 48. Bölünen = bölen×bölüm+kalan.",
            "• bölünen = bölen × bölüm + kalan.\n• 0 ≤ kalan < bölen.\n• 3 ve 9 kuralı rakamlar toplamına bakar.",
            "• Kalanı bölenin üstünde değer olarak kullanmak.\n• 6 kuralında 3 kuralını tek başına yetmiş saymak.\n• 4 kuralında son rakama bakmak (son iki rakam bakılır).",
            "4 basamaklı 2A7B sayısının 3 ile bölünebilmesi için A + B toplamının alabileceği en küçük değeri bulunuz (A ve B birer rakam).", 9, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("4537 sayısı hangisiyle kesin bölünmez?", "2", "Toplam 19 olduğu için", "3", "Yukarıdakilerden hiçbiri", "A", "Son rakam 7 tek; 2'ye bölünmez."),
                Q("3A5 sayısı 9 ile bölünüyorsa A kaçtır?", "1", "3", "9", "0", "A", "3+A+5 = 8+A 9'un katı olmalı → A = 1."),
                Q("Bir bölme işleminde bölen 6, kalan en fazla kaç olabilir?", "6", "5", "7", "0", "B", "Kalan bölenin altında: en fazla 5."),
            ],
            [
                E("Rakamları farklı en büyük 3 basamaklı sayının 9 ile bölümünden kalanı bulunuz.", "Rakamlar toplamına bak.", "kalan 9", "En büyük sayı 987; 9+8+7 = 24; 24 = 9·2+6 → kalan 6."),
            ]),

        Topic("tyt-mat-10", "tyt-matematik", "EBOB ve EKOK",
            "En büyük ortak bölen ve en küçük ortak kat; asal çarpanlarla hesaplama.",
            "EBOB-EKOK'u asal çarpanlara ayırarak bulursun; problemlerde hangisinin gerektiğini ayırt edersin.",
            "Bölme ve Bölünebilme.",
            "EBOB iki sayıyı ortak bölenlerin en büyüğüdür; asal çarpanlarda ortak tabanların en küçük üsleri alınır. EKOK ortak katların en küçüğüdür; tüm tabanların en büyük üsleri alınır.\n\nİki sayı için EBOB × EKOK = sayıların çarpımı.\n\nProblem ipuçları: aynı anda bölünen en büyük değer EBOB; aynı anda katı olan en küçük değer EKOK.",
            "EBOB(12, 18) = 6; EKOK(12, 18) = 36; 6 × 36 = 12 × 18 = 216.",
            "• Ortak asal bölenlerin en küçük üsleri → EBOB.\n• Tüm asal bölenlerin en büyük üsleri → EKOK.\n• EBOB × EKOK = a × b.",
            "• EBOB ile EKOK'un problem türünü karıştırmak.\n• En büyük üssü EBOB'da kullanmak.\n• 1'in asal sayı sanmak.",
            "İki şerit 36 cm ve 48 cm uzunlukta; en uzun kaç cm'lik parçalara hiç artmadan kesilebilir?", 10, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("EKOK(8, 12) kaçtır?", "24", "96", "4", "48", "A", "2^3 ve 2^2·3 → EKOK 2^3·3 = 24."),
                Q("EBOB(16, 24) kaçtır?", "8", "48", "4", "2", "A", "Ortak bölümler 2^3 = 8."),
                Q("Aynı anda çalan iki zil 9 ve 12 dakikada bir çalıyor; ilk birlikte çaldıktan sonra tekrar kaç dakikada bir birlikte çalar?", "3", "36", "21", "108", "B", "EKOK(9, 12) = 36."),
            ],
            [
                E("36 ve 48 cm'lik şeritler eşit ve en uzun parçalara kesilecek; parça kaç cm olur?", "Hiç artma → ortak bölen.", "12 cm", "EBOB(36, 48) = 12 cm; her şerit tam bölünür."),
            ]),

        Topic("tyt-mat-11", "tyt-matematik", "Basit Eşitsizlikler",
            "Eşitsizlik çözümü; işaret değişimi kuralı ve aralık gösterimi.",
            "Birinci dereceden eşitsizliği çözer; her iki tarafı negatifle çarparken eşitsizliğin yönünü çevirirsin.",
            "Denklem ve Eşitsizlikler.",
            "Eşitsizlik denklemler gibi çözülür; tek fark: her iki tarafı negatif bir sayıyla çarpar veya bölersen yön değişir. Örnek: -2x > 6 ise x < -3.\n\nToplama ve çıkarmada yön değişmez. Aralık gösteriminde açık uç (kesirli parantez) eşitliği dışlar; köşeli parantez içerir.\n\nTam sayı istenirse aralıktaki tam sayılar sayılır.",
            "-3x > 9 → x < -3. 2 ≤ x < 5 aralığındaki tam sayılar: 2, 3, 4.",
            "• Negatifle çarpma/bölmede yön çevrilir.\n• Toplama/çıkarmada yön değişmez.\n• Sınırların dahil olup olmadığı ayrı kontrol edilir.",
            "• Negatifle bölmeyi unutup yönü korumak.\n• Aralık sınırını yanlış dahil etmek.\n• Tam sayı istenirken tüm reelleri saymak.",
            "-3x + 5 < 14 eşitsizliğini çözünüz.", 11, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("-2x > 6 ise x için doğru olan nedir?", "x > -3", "x < -3", "x > 3", "x < 3", "B", "Negatifle bölünce yön çevrilir: x < -3."),
                Q("1 < x ≤ 4 aralığındaki tam sayıların toplamı kaçtır?", "6", "10", "9", "5", "C", "Tam sayılar 2, 3, 4; toplam 9."),
                Q("x + 5 < 8 ve x tam sayı ise x'in en büyük değeri kaçtır?", "2", "3", "4", "-3", "A", "x < 3; en büyük tam sayı 2."),
            ],
            [
                E("-3x + 5 < 14 eşitsizliğini çözünüz.", "Önce 5'i çıkarıp negatifle böl.", "x > -3", "-3x < 9 → x > -3 (yön çevrilir)."),
            ]),

        Topic("tyt-mat-12", "tyt-matematik", "Kümeler",
            "Küme gösterimi, alt küme ve eleman sayısı; iki kümenin birleşim ve kesişimi.",
            "Kümeleri eleman sayısıyla ilişkilendirir; alt küme sayısını hesaplar; Venn problemlerini kurarsın.",
            "Temel kavramlar.",
            "Küme, iyi tanımlanmış nesneler topluluğudur. s(A) eleman sayısını gösterir. n elemanlı kümenin alt küme sayısı 2^n; gerçek alt küme sayısı 2^n - 1'dir.\n\nBirleşim ve kesişimde eleman sayısı: s(A∪B) = s(A) + s(B) - s(A∩B).\n\nVenn şeması üç kümeli problemlerde de aynı mantıkla çalışır; merkezden dışa doğru doldurulur.",
            "s(A) = 3 ise alt küme sayısı 8. s(A) = 5, s(B) = 7, s(A∩B) = 2 → s(A∪B) = 10.",
            "• s(A∪B) = s(A) + s(B) - s(A∩B).\n• n elemanlı kümenin alt küme sayısı 2^n.\n• ∅ boş kümedir; s(∅) = 0.",
            "• Birleşimde kesişimi iki kez saymak.\n• Alt küme formülünü n yerine 2n yazmak.\n• Boş kümeyi elemanlı sanmak.",
            "Sınıfta 28 öğrencinin 18'i matematik, 15'i fizik kulübünde; ikisinde de bulunan 10 ise ikisinde de bulunmayan kaç öğrenci vardır?", 12, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("s(A) = 4 ise A'nın alt küme sayısı kaçtır?", "8", "16", "4", "15", "B", "2^4 = 16."),
                Q("s(A∪B) = 20, s(A) = 12, s(B) = 11 ise s(A∩B) kaçtır?", "3", "2", "4", "1", "A", "12 + 11 - s = 20 → s = 3."),
                Q("s(A) = 0 ise A hangi kümedir?", "Tek elemanlı", "Boş küme", "Evrensel küme", "Tanımsız", "B", "Elemanı olmayan küme boş kümedir."),
            ],
            [
                E("28 öğrencinin 18'i matematik, 15'i fizik kulübünde, 10'u ikisinde de; ikisinde de bulunmayan kaçtır?", "Birleşim formülünü kullan.", "5", "s(A∪B) = 18+15-10 = 23; 28-23 = 5 öğrenci."),
            ]),

        Topic("tyt-mat-13", "tyt-matematik", "Fonksiyonlar (Temel)",
            "Fonksiyon kavramı; değer hesaplama ve doğrusal fonksiyon grafiği.",
            "Fonksiyonun girdi-çıktı ilişkisini kurar; f(x) değerini hesaplar; doğrusal fonksiyonun eğimini yorumlar.",
            "Denklem ve Eşitsizlikler.",
            "Fonksiyon her girdiye tam bir çıktı eşleyen kuraldır. f(x) = 2x + 1 fonksiyonunda x = 3 için f(3) = 7.\n\nDoğrusal fonksiyon f(x) = ax + b biçimindedir; a eğim (artış hızı), b y eksenini kestiği noktadır. a pozitifse artan, negatifse azalandır.\n\nHer fonksiyon denklemdir ama her denklem fonksiyon değildir; bir girdiye iki çıktı eşlenemez.",
            "f(x) = 3x - 2 için f(4) = 10. f(x) = -x + 5 azalandır. f(x) = 2x doğrudan orantıdır.",
            "• f(a) hesabı: x yerine a yazılır.\n• f(x) = ax + b'de a eğimdir.\n• a > 0 artan, a < 0 azalan.",
            "• f(x+1) hesabında x + 1 yerine yazmayı unutmak.\n• Eğimi b ile karıştırmak.\n• Aynı girdiye iki çıktıyı fonksiyon saymak.",
            "f(x) = 2x + 3 ise f(f(1)) değerini bulunuz.", 13, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("f(x) = 3x - 2 ise f(4) kaçtır?", "10", "6", "14", "8", "A", "3·4 - 2 = 10."),
                Q("f(x) = 5 - x fonksiyonu için hangisi doğrudur?", "Artandır", "Azalandır", "Sabit", "Tanımsız", "B", "Eğim -1 negatif; azalandır."),
                Q("f(x) = x^2 ve f(3) + f(2) kaçtır?", "13", "25", "10", "36", "A", "9 + 4 = 13."),
            ],
            [
                E("f(x) = 2x + 3 ise f(f(1)) değerini bulunuz.", "Önce içteki hesabı yap.", "11", "f(1) = 5; f(5) = 2·5 + 3 = 11."),
            ]),

        Topic("tyt-mat-14", "tyt-matematik", "Problemler: Sayı ve Kesir",
            "Sayı, kesir ve yaş problemlerinde denklem kurma.",
            "Problem metnini denkleme çevirir; kontrol ederek çözümün problemle uyumunu doğrularsın.",
            "Denklem ve Eşitsizlikler.",
            "Problem çözümünde bilinmeyen seçilir, koşullar denkleme yazılır, çözüm kontrol edilir.\n\nSayı problemi örneği: 'İki sayının toplamı 48, farkı 12' → x + y = 48, x - y = 12 → x = 30, y = 18.\n\nYaş problemlerinde geçmiş ve gelecek tüm kişilere aynı yıl sayısı eklenir; orantı yıllara göre kurulur.",
            "Toplamı 48 ve farkı 12 olan sayılar 30 ve 18'dir. '5 yıl sonra yaşları toplamı 40' → bugünkü toplam 30.",
            "• Bilinmeyeni x seç ve koşulları yaz.\n• Yaş problemlerinde herkese aynı yıl eklenir.\n• Çözümü problemle kontrol et.",
            "• '5 yıl sonra' bilgisini yalnızca birine eklemek.\n• Çözümü kontrol etmeden bitirmek.\n• Kesir probleminde bütün belirsizse oran kurmak.",
            "İki sayının toplamı 60, küçük sayının 3 katı büyük sayıya eşittir; sayıları bulunuz.", 14, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Toplamı 36 ve farkı 8 olan sayıların büyüğü kaçtır?", "22", "14", "28", "20", "A", "x+y=36, x-y=8 → x=22."),
                Q("Ali bugün 12 yaşında; 6 yıl sonra kaç yaşında olur?", "17", "18", "16", "6", "B", "12+6 = 18."),
                Q("Bir sayının 1/4'ü 6 ise sayı kaçtır?", "24", "12", "10", "18", "A", "x/4 = 6 → x = 24."),
            ],
            [
                E("Toplamı 60; küçük sayının 3 katı büyük sayı. Sayıları bulunuz.", "Küçük sayıyı x seç.", "15 ve 45", "x + 3x = 60 → x = 15; büyük sayı 45."),
            ]),

        Topic("tyt-mat-15", "tyt-matematik", "Problemler: Yüzde, Kâr-Zarar ve İskonto",
            "Yüzde hesapları; kâr-zarar yüzdesi ve iskonto uygulamaları.",
            "Yüzdeyi kesir veya oran olarak kullanır; kâr-zarar ve iskonto problemlerinde temel değeri doğru seçersin.",
            "Oran, Yüzde ve Olasılık.",
            "Yüzde, paydası 100 olan kesirdir: %25 = 1/4 = 0,25. Bir değerin yüzde p'si = değer × p/100.\n\nKâr-zarar, alış fiyatına göre hesaplanır: kâr yüzdesi = (satış - alış)/alış × 100. İskonto etiket fiyatından yapılır; iskontolu fiyat = etiket × (1 - iskonto).\n\nArt arda yüzde değişimlerinde ikinci yüzde önceki yeni değere uygulanır; yüzdeler toplanmaz.",
            "200 TL'lik ürün %20 iskonto → 160 TL. 100 TL alış, 125 TL satış → %25 kâr. %20 artış ardından %20 azalış → %4 net azalış.",
            "• Kâr yüzdesi alış fiyatına göredir.\n• İskonto etiket fiyatından hesaplanır.\n• Art arda yüzdeler çarpılarak birleşir.",
            "• Kârı satış fiyatına göre hesaplamak.\n• Yüzdeleri art arda toplamak.\n• İskontoyu satış fiyatından indirmek.",
            "Alış fiyatı 400 TL olan ürün %25 kârla satılırsa satış fiyatı kaç TL olur?", 15, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("%30 iskonto ile 250 TL'ye düşen ürünün etiket fiyatı kaç TL'dir?", "325", "357", "280", "175", "B", "Etiket × 0,7 = 250 → etiket ≈ 357 TL."),
                Q("120 TL alış, 90 TL satış → zarar yüzdesi kaçtır?", "%25", "%30", "%20", "%15", "A", "30/120 = %25 zarar."),
                Q("Bir fiyat önce %10 artırılıp sonra %10 indirilirse net değişim nedir?", "%1 azalış", "Değişmez", "%1 artış", "%10 azalış", "A", "1,1 × 0,9 = 0,99 → %1 azalış."),
            ],
            [
                E("Alışı 400 TL olan ürün %25 kârla satılırsa satış fiyatı kaçtır?", "Kâr alışa göredir.", "500 TL", "Kâr 400 × 0,25 = 100 TL; satış 500 TL."),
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
            ["bc-free", "cambridge-activities", "test-english", "bbc-learning", "voa-learning"],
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

        Topic("en-a2-01", "ingilizce-a2", "Past Simple: Regular and Irregular Verbs",
            "Geçmişte tamamlanmış eylemleri -ed ve düzensiz fiillerle anlatma.",
            "Düzenli fiillere -ed ekler; yaygın düzensiz fiillerin 2. hâlini doğru kullanırsın; olumsuz ve soru kurarsın.",
            "To be: was / were.",
            "Past Simple geçmişte başlayıp biten eylemleri anlatır. Düzenli fiiller -ed alır: work → worked. Yaygın fiiller düzensizdir: go → went, see → saw, have → had.\n\nOlumsuz ve soru didn't/did ile kurulur; ana fiil yalın kalır: I didn't go, Did you see?\n\nZaman ifadeleri: yesterday, last week, two days ago, in 2019.",
            "I watched a film yesterday. She went to Ankara last week. Did you call him? We didn't stay long.",
            "• Düzenli fiil + -ed.\n• Olumsuz/soru: did/didn't + yalın fiil.\n• 'did' kullanınca fiile -ed eklenmez.",
            "• 'Did you went' demek (did varken -ed yok).\n• Düzensiz fiilleri -ed ile çekmek (goed değil, went).\n• Zaman ifadesi unutmak.",
            "Dün okula yürüdüm cümlesini İngilizce yazınız.", 1, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("I ___ to school yesterday. (go)", "goed", "went", "gone", "goes", "B", "go fiilinin geçmişi went."),
                Q("___ you ___ the film last night? (see)", "Did / saw", "Did / see", "Do / saw", "Was / see", "B", "did + yalın fiil: Did you see."),
                Q("They ___ tennis two days ago. (play)", "play", "plays", "played", "playing", "C", "Düzenli fiil + -ed: played."),
            ],
            [
                E("\"Dün okula yürüdüm.\" yazınız.", "walk geçmiş hâli: walked.", "I walked to school yesterday.", "Zaman: yesterday."),
            ]),

        Topic("en-a2-02", "ingilizce-a2", "Past Continuous",
            "Geçmişte bir anda sürmekte olan eylemleri was/were + -ing ile anlatma.",
            "Sürekli geçmiş eylemi kurarsın; kesilen eylemi when/while ile birleştirirsin.",
            "Past Simple.",
            "Past Continuous geçmişte belirli bir anda devam eden eylemi anlatır: I was studying at 8 pm.\n\nWhile ile kesintisiz eylem, when ile kesen kısa eylem kullanılır: While I was reading, the phone rang.\n\nKural: was/were + fiil-ing. Olumsuz: wasn't/weren't.",
            "They were playing football at 5 pm. While she was cooking, he arrived. What were you doing at midnight?",
            "• was/were + fiil-ing.\n• While + sürekli eylem.\n• When + kesen kısa eylem (Past Simple).",
            "• 'While the phone rang' karışıklığı.\n• -ing eklerken yazım kuralını atlamak (run → running).\n• was/were eşleşmesini bozmak.",
            "Ben yürürken yağmur başladı cümlesini İngilizce yazınız.", 2, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("While I ___, the phone rang.", "cooked", "was cooking", "cook", "am cooking", "B", "While + past continuous."),
                Q("They ___ TV at 9 pm yesterday.", "watched", "were watching", "are watching", "watch", "B", "Belirli geçmiş anda süreklilik."),
                Q("He ___ when I called him.", "slept", "is sleeping", "was sleeping", "sleeps", "C", "Kesen eylem when + short action; süren was sleeping."),
            ],
            [
                E("\"Ben yürürken yağmur başladı.\" yazınız.", "Sürekli: was walking; kesen: started.", "It started raining while I was walking.", "While + past continuous kullanılabilir."),
            ]),

        Topic("en-a2-03", "ingilizce-a2", "Comparatives and Superlatives",
            "Karşılaştırma dereceleri: -er/-est ve more/most kullanımı.",
            "Kısa ve uzun sıfatları doğru biçimde karşılaştırır; than ve the ile kullanımı ayırt edersin.",
            "Sıfatlar (A1).",
            "Kısa sıfatlar -er/-est alır: tall → taller → the tallest. Uzun sıfatlar more/most alır: expensive → more expensive → the most expensive.\n\nKarşılaştırmada than, üstünlükte the kullanılır. -y biten sıfatlar -ier olur: happy → happier. Düzensizler: good → better → best; bad → worse → worst.\n\nEşitlikte as ... as kullanılır: as fast as.",
            "Ankara is bigger than Eskişehir. This is the most expensive hotel. She is as tall as her brother.",
            "• Kısa sıfat: -er/than, -est/the.\n• Uzun sıfat: more/than, most/the.\n• Düzensizler: better, worse, best, worst.",
            "• 'more taller' demek (çifte karşılaştırma).\n• -y bitenlerde -yer yazmak (happier doğru).\n• Superlativethe unutmak.",
            "Matematik, tarihten daha kolay cümlesini İngilizce yazınız.", 3, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("This book is ___ than that one.", "interesting", "more interesting", "most interesting", "interestinger", "B", "Uzun sıfat: more + sıfat."),
                Q("She is ___ student in the class.", "the best", "better", "the better", "goodest", "A", "Düzensiz üstünlük: the best."),
                Q("My bag is ___ yours.", "heavy than", "heavier than", "heaviest", "more heavy", "B", "Kısa sıfat -y → -ier + than."),
            ],
            [
                E("\"Matematik, tarihten daha kolay.\" yazınız.", "easy → easier + than.", "Math is easier than history.", "easy kısa sıfattır; -ier."),
            ]),

        Topic("en-a2-04", "ingilizce-a2", "Future: Will and Going to",
            "Gelecek planları ve tahminleri will ile be going to arasında seçim.",
            "Anlık karar ve tahminlerde will; önceden yapılan planlarda be going to kullanırsın.",
            "Present Continuous (A1).",
            "Will anlık karar, tahmin ve vaatlerde kullanılır: I'll help you. Be going to önceden kurulmuş plan ve kanıtlı tahminlerde kullanılır: I'm going to study medicine.\n\nKural: will + yalın fiil; am/is/are + going to + yalın fiil.\n\nZaman ifadeleri: tomorrow, next week, soon, later.",
            "It will rain tomorrow (tahmin). I'm going to visit my grandmother next week (plan). I'll answer the phone (anlık karar).",
            "• will + yalın fiil.\n• am/is/are going to + yalın fiil.\n• Plan → going to; anlık karar → will.",
            "• Planlarda will kullanıp niyeti kaybetmek.\n• 'will to go' yazmak.\n• Tahminlerde anlamı ayırt etmemek.",
            "Gelecek hafta sınav için çalışacağım cümlesini going to ile yazınız.", 4, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Look at the clouds! It ___ rain.", "will", "is going to", "goes to", "shall", "B", "Kanıtlı tahmin: going to."),
                Q("I think she ___ pass the exam.", "is going to", "will", "goes to", "will to", "B", "Görüş/tahmin: will."),
                Q("We ___ move to Ankara next month. (plan)", "will", "are going to", "go to", "will going", "B", "Önceden plan: going to."),
            ],
            [
                E("\"Gelecek hafta sınav için çalışacağım.\" yazınız.", "Plan → going to.", "I am going to study for the exam next week.", "Zaman ifadesi: next week."),
            ]),

        Topic("en-a2-05", "ingilizce-a2", "Countable, Uncountable and Quantifiers",
            "Sayılabilir ve sayılamayan isimler; some, any, much, many kullanımı.",
            "Sayılamayan isimleri tanır; miktar belirteçlerini isim türüne göre doğru seçersin.",
            "Some / Any (A1).",
            "Sayılabilir isimler tekil/çoğul olur: apple/apples. Sayılamayanlar tekildir: water, money, information.\n\nOlumlu cümlede some, soru ve olumsuzda any kullanılır. many + sayılabilir çoğul; much + sayılamayan. a lot of ikisiyle de kullanılır.\n\nSayılamayanlarla a piece of, a glass of gibi ölçü birimleri kullanılır: a glass of water.",
            "How much money? How many books? I don't have any time. There is some milk in the fridge.",
            "• many + çoğul sayılabilir.\n• much + sayılamayan.\n• a lot of + her ikisi.",
            "• 'many water' demek.\n• Sayılamayan ismi çoğul yapmak (informations değil).\n• Olumsuzda some kullanmak.",
            "Buzdolabında biraz süt var cümlesini İngilizce yazınız.", 5, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("How ___ sugar do you need?", "many", "much", "some", "few", "B", "sugar sayılamayan → much."),
                Q("There are ___ chairs in the room.", "much", "some", "a little", "any", "B", "Sayılabilir çoğul olumlu → some."),
                Q("I don't have ___ money.", "some", "much of", "any", "many", "C", "Olumsuz cümle → any."),
            ],
            [
                E("\"Buzdolabında biraz süt var.\" yazınız.", "Olumlu → some.", "There is some milk in the fridge.", "milk sayılamayan; there is."),
            ]),

        Topic("en-a2-06", "ingilizce-a2", "Present Perfect (Basit)",
            "Have/has + V3 ile geçmişte başlayıp etkisi süren eylemleri anlatma.",
            "Present Perfect kurar; since/for, just, already, yet ile kullanımı ayırt edersin.",
            "Past Simple.",
            "Present Perfect geçmişi bugüne bağlar: I have finished my homework (şimdi hazır). Kural: have/has + fiilin 3. hâli.\n\nSince bir başlangıç noktası (since 2019), for bir süre (for three years) gerektirir.\n\njust (az önce), already (çoktan), yet (olumsuz/soru; henüz) yaygın zarflardır: I have already eaten. Have you finished yet?",
            "She has lived here since 2020. We have known each other for years. I've just seen him.",
            "• have/has + V3.\n• since + nokta, for + süre.\n• yet olumsuz ve soruda kullanılır.",
            "• Belli geçmiş zamanla karıştırmak (yesterday ile have gone yazılmaz).\n• Düzensiz V3 hataları (goed değil gone).\n• since ile for karıştırmak.",
            "2019'dan beri bu şehirde yaşıyorum cümlesini İngilizce yazınız.", 6, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("I ___ my keys. I can't open the door.", "lose", "lost", "have lost", "am losing", "C", "Etkisi şimdi süren geçmiş → present perfect."),
                Q("She has worked here ___ 2019.", "for", "since", "from", "at", "B", "Başlangıç noktası → since."),
                Q("We have lived here ___ five years.", "since", "for", "during", "from", "B", "Süre → for."),
            ],
            [
                E("\"2019'dan beri bu şehirde yaşıyorum.\" yazınız.", "since + başlangıç yılı.", "I have lived in this city since 2019.", "have/has + V3 + since."),
            ]),

        Topic("en-a2-07", "ingilizce-a2", "Modals: Should, Must, Have to",
            "Tavsiye ve zorunluluk kiplerini ayırt etme.",
            "Tavsiyede should, güçlü zorunlulukta must, dışsal zorunlulukta have to kullanırsın.",
            "Can / Can't (A1).",
            "Should tavsiye verir: You should rest. Must konuşmacının güçlü zorunluluğu veya kural: I must finish today. Have to dışsal zorunluluk: I have to wear a uniform at school.\n\nMustn't yasaklar (yapmamalısın); don't have to gerekmez anlamındadır. İkisi tam zıt değildir.\n\nModal sonrası fiil yalındır: must go, should try.",
            "You should drink more water. Students mustn't cheat. I don't have to get up early on Sunday.",
            "• should + yalın fiil (tavsiye).\n• mustn't = yasak; don't have to = gerek yok.\n• Modal sonrası to kullanılmaz (have to hariç).",
            "• mustn't ile don't have to karıştırmak.\n• Modal sonrası to eklemek (should to go değil).\n• Tavsiye ile zorunluluğu karıştırmak.",
            "Çok yorgunsun, dinlenmelisin cümlesini İngilizce yazınız.", 7, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("You look tired. You ___ rest.", "must to", "should", "should to", "have", "B", "Tavsiye → should + yalın fiil."),
                Q("You ___ smoke here. It's forbidden.", "don't have to", "mustn't", "shouldn't to", "haven't to", "B", "Yasak → mustn't."),
                Q("It's Sunday, so I ___ get up early.", "mustn't", "don't have to", "shouldn't", "can't", "B", "Gerek yok → don't have to."),
            ],
            [
                E("\"Çok yorgunsun, dinlenmelisin.\" yazınız.", "Tavsiye → should.", "You are very tired; you should rest.", "should + yalın fiil."),
            ]),

        Topic("en-a2-08", "ingilizce-a2", "Adverbs and Comparing Actions",
            "Zarflar: sıfatlardan -ly ile türetme; eylemleri karşılaştırma.",
            "Sıfatı zarfa çevirir; eylem karşılaştırmalarında more ... than yapısını kullanırsın.",
            "Comparatives.",
            "Zarf eylemi niteler; çoğu sıfattan -ly ile üretilir: quick → quickly, careful → carefully. Düzensizler: good → well, fast → fast.\n\nEylemleri karşılaştırırken more + zarf + than kullanılır: She runs more quickly than me.\n\nZarf çoğunlukla fiilden sonra veya cümle sonunda yer alır.",
            "He drives carefully. She sings beautifully. I work harder than before.",
            "• Sıfat + -ly → zarf (yazım kurallarına dikkat).\n• good → well (düzensiz).\n• Eylem karşılaştırması: more + zarf + than.",
            "• Sıfatla zarfı karıştırmak (He runs quick değil quickly).\n• well ile good karıştırmak.\n• -y bitenlerde -lly yazmak (carefully: -y düşer).",
            "O çok hızlı koşar cümlesini İngilizce yazınız.", 8, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("She sings ___.", "beautiful", "beautifully", "beauty", "more beautiful", "B", "Eylemi niteleyen zarf."),
                Q("He is a ___ driver.", "carefully", "careful", "care", "carefuly", "B", "İsimi niteleyen sıfat."),
                Q("I work ___ than last year.", "hard", "harder", "hardly", "more hard", "B", "hard hem sıfat hem zarf; karşılaştırma -er."),
            ],
            [
                E("\"O çok hızlı koşar.\" yazınız.", "Koşmak → zarf gerekir.", "He runs very fast.", "fast düzensiz; -ly eklenmez."),
            ]),

        Topic("web-01", "web-temelleri", "HTML Yapısı ve Temel Etiketler",
            "HTML belgesinin iskeleti; başlık, paragraf, bağlantı ve görsel etiketleri.",
            "Boş bir HTML belgesi kurar; başlık, paragraf, bağlantı ve görsel ekler; semantic etiketleri tanırsın.",
            "Yok.",
            "HTML sayfanın yapısını tanımlar. Her belge <!DOCTYPE html> ile başlar; html, head ve body bölümlerinden oluşur. head'de başlık ve meta, body'de görünen içerik bulunur.\n\nTemel etiketler: <h1>-<h6> başlıklar, <p> paragraf, <a href> bağlantı, <img src alt> görsel, <ul>/<ol>/<li> listeler.\n\nSemantic etiketler (<header>, <nav>, <main>, <footer>) sayfanın bölümlerini anlamlandırr; arama motorları ve ekran okuyucular bunları kullanır.",
            "<h1>Hoş geldin</h1> başlık yazar. <a href=\"https://example.com\">Bağlantı</a>. <img src=\"kedi.jpg\" alt=\"Bir kedi\">.",
            "• Etiketler çoğunlukla çift: <p>...</p>.\n• <img> kendi kendine kapanır; alt zorunlu sayılır.\n• Başlık hiyerarşisi h1'den h6'ya azalır.",
            "• Etiketi kapatmamak.\n• Görselde alt vermeyi atlamak.\n• Başlıkları kalınlaştırmak için kullanmak (h1 görsel değil yapısal araçtır).",
            "Bir başlık, bir paragraf ve bir bağlantı içeren en küçük HTML belgesini yazınız.", 1, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Sayfanın görünen içeriği hangi etiketin içine yazılır?", "<head>", "<body>", "<title>", "<meta>", "B", "Görünen içerik body içindedir."),
                Q("Bağlantı oluşturan etiket hangisidir?", "<link>", "<a>", "<href>", "<url>", "B", "<a href=\"...\"> bağlantı kurar."),
                Q("<img> etiketinde erişilebilirlik için zorunlu sayılan öznitelik hangisidir?", "title", "alt", "name", "desc", "B", "alt metni ekran okuyucular için gereklidir."),
            ],
            [
                E("Başlık, paragraf ve bağlantı içeren minimal HTML belgesi yazınız.", "DOCTYPE + html + head + body.", "<!DOCTYPE html><html><head><title>Deneme</title></head><body><h1>Başlık</h1><p>Paragraf.</p><a href=\"https://example.com\">Bağlantı</a></body></html>", "Görünen içerik body içinde olmalı."),
            ]),

        Topic("web-02", "web-temelleri", "HTML Formları ve Tablolar",
            "Form etiketleri ve giriş türleri; basit tablo yapısı.",
            "Form kurar; input türlerini seçer; label ile alan ilişkilendirir; tabloda satır/hücre yazar.",
            "HTML Yapısı.",
            "Form kullanıcıdan veri toplar. <form action method> kapsayıcıdır; <input type> metin, şifre, e-posta, sayı ve gönderi düğmeleri sağlar. Her input'a <label for> ile erişilebilir etiket bağlanır.\n\n<select> açılır liste, <textarea> çok satırlı metin sağlar.\n\nTablo <table>, satır <tr>, hücre <td>, başlık hücresi <th> ile kurulur. Tablo veri göstermek içindir; sayfa yerleşimi için kullanılmaz.",
            "<input type=\"email\" id=\"mail\"> ve <label for=\"mail\">E-posta</label>. <table><tr><th>Ad</th></tr><tr><td>Ayşe</td></tr></table>.",
            "• label for = input id eşleşmesi.\n• type doğru seçilirse tarayıcı doğrulaması çalışır.\n• Tabloda başlık hücresi <th>.",
            "• label without for bağlantısız bırakmak.\n• Yerleşim için tablo kullanmak.\n• form'un action/method alanlarını atlamak.",
            "Ad ve e-posta alanlı, gönder düğmeli bir form yazınız.", 2, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Çok satırlı metin girişi hangi etiketle sağlanır?", "<input type=\"text\">", "<textarea>", "<text>", "<input type=\"long\">", "B", "textarea çok satırlıdır."),
                Q("E-posta formatını tarayıcıda doğrulayan input türü hangisidir?", "type=\"text\"", "type=\"email\"", "type=\"mail\"", "type=\"check\"", "B", "email türü tarayıcı doğrulaması sağlar."),
                Q("Tabloda başlık hücresi hangi etikettir?", "<td>", "<th>", "<thead>", "<tr>", "B", "th başlık hücresidir."),
            ],
            [
                E("Ad ve e-posta alanlı form yazınız.", "Her alan için label + input eşleştir.", "<form action=\"/kaydet\" method=\"post\"><label for=\"ad\">Ad</label><input id=\"ad\" name=\"ad\" type=\"text\"><label for=\"eposta\">E-posta</label><input id=\"eposta\" name=\"eposta\" type=\"email\"><button type=\"submit\">Gönder</button></form>", "for/id eşleşmesi erişilebilirlik için gerekli."),
            ]),

        Topic("web-03", "web-temelleri", "CSS Seçiciler ve Renkler",
            "CSS yazım kuralı; element, sınıf ve kimlik seçicileri; renk birimleri.",
            "Üç seçici türünü ayırt eder; stil önceliğini (specificity) yorumlar; renkleri hex/rgb ile yazar.",
            "HTML Yapısı.",
            "CSS görünümü tanımlar. Kural yapısı: seçici { özellik: değer; }. Element seçici (p), sınıf seçici (.kart) ve kimlik seçici (#baslik) en yaygın üç türdür.\n\nÖncelik: kimlik > sınıf > element. Aynı öncelikte son yazılan kazanır.\n\nRenkler isim, hex (#8B7CFF) veya rgb(139, 124, 255) biçiminde verilir.",
            "p { color: gray; } tüm paragrafları boya. .kart { border-radius: 8px; } sınıfı uygula. #baslik { color: #22D3EE; }.",
            "• Sınıf seçici nokta ile başlar.\n• Kimlik seçici diyez ile başlar ve sayfada tekil olmalıdır.\n• Öncelik: id > class > element.",
            "• Sayfada aynı id'yi çok kez kullanmak.\n• Önceliği unutup sonucu karıştırmak.\n• Hex renkte # yazmayı atlamak.",
            "Bir kart sınıfına yuvarlak köşe ve açık zemin rengi veren CSS kuralını yazınız.", 3, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Sınıf seçici nasıl yazılır?", "#kart", ".kart", "kart", "*kart", "B", "Sınıf seçici nokta ile başlar."),
                Q("Aynı özelliği hem element hem id seçicisi verdiyse hangisi kazanır?", "element", "id", "Son yazılan element kuralı", "Rastgele", "B", "id önceliği elementten yüksektir."),
                Q("Hangi renk biçimi geçerlidir?", "color: #22D3EE;", "color: 22D3EE;", "color: (34,211,238);", "color: hex22D3EE;", "A", "Hex değer başında # ile yazılır."),
            ],
            [
                E(".kart sınıfına border-radius: 8px ve background veren kural yazınız.", "Sınıf seçici nokta ile başlar.", ".kart { border-radius: 8px; background: #1B2136; }", "Kural süslü parantez içinde yazılır."),
            ]),

        Topic("web-04", "web-temelleri", "Box Model",
            "İçerik, padding, border ve margin katmanları.",
            "Dört katmanı ayırt eder; toplam genişliği hesaplar; box-sizing etkisini açıklar.",
            "CSS Seçiciler.",
            "Her HTML öğesi kutudur: içerik, padding (iç boşluk), border (çerçeve) ve margin (dış boşluk).\n\nVarsayılan olarak genişlik yalnızca içeriği ölçer; padding ve border eklenir. box-sizing: border-box ile genişliğe dahil olur; yerleşim hesapları için tercih edilir.\n\nMargin üst üste binerek birleşebilir (margin collapse); padding birleşmez.",
            "width: 200px; padding: 10px; border: 2px → toplam 224px (varsayılan). border-box ile toplam 200px.",
            "• padding içeride, margin dışarıda.\n• border-box ile width tüm kutuyu kapsar.\n• Dikey margin'ler birleşebilir.",
            "• Padding ile margin karıştırmak.\n• Genişlik hesabında border'ı unutmak.\n• box-sizing'i bütün elemanlara kurmadan yerleşimle boğuşmak.",
            "Genişliği 300px, padding'i 20px olan kutunun border-box ile gerçek genişliğini açıklayınız.", 4, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("İçerik ile çerçeve arasındaki boşluk hangisidir?", "margin", "padding", "gap", "offset", "B", "padding iç boşluktur."),
                Q("box-sizing: border-box ne yapar?", "Kenarlığı kaldırır", "Padding ve border'ı genişliğe dahil eder", "Genişliği artırır", "Boşluğu sıfırlar", "B", "Genişlik tüm kutuyu kapsar."),
                Q("İki bitişik kutunun dikey margin'leri için ne olur?", "Toplanır", "Büyüğü geçerli olur", "Yok sayılır", "Çarpılır", "B", "Margin collapse: büyük değer kazanır."),
            ],
            [
                E("width: 300px; padding: 20px; box-sizing: border-box → içerik alanı kaç px'tir?", "Genişliğin içine padding girer.", "260 px", "300 - 2×20 = 260 px içerik alanı kalır."),
            ]),

        Topic("web-05", "web-temelleri", "Flexbox ile Yerleşim",
            "Esnek kutu yerleşimi: eksen, hizalama ve boşluk dağıtımı.",
            "display: flex kurar; justify-content ve align-items farkını uygular; gap ile boşluk verir.",
            "Box Model.",
            "display: flex bir öğenin çocuklarını esnek kutulara çevirir. Ana eksen flex-direction ile belirlenir (satır veya sütun). justify-content ana eksende, align-items çapraz eksende hizalar.\n\njustify-content değerleri: flex-start, center, space-between, space-around. gap çocuklar arasına sabit boşluk koyar.\n\nflex: 1 ile bir çocuk kalan alanı doldurur.",
            "justify-content: space-between → uçlara yaslar. align-items: center → dikey ortalar. flex: 1 → kalan alanı paylaşır.",
            "• justify-content ana eksen.\n• align-items çapraz eksen.\n• gap çocuklar arası boşluk.",
            "• İki hizalama özelliğini karıştırmak.\n• Yön değiştirince eksenleri yeniden düşünmemek.\n• gap yerine margin hack'i kullanmak.",
            "Yatayda ortalanmış, öğeler arasında eşit boşluk olan bir menü CSS'i yazınız.", 5, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Çocukları dikey ortalamak için hangisi kullanılır (satır yönü)?", "justify-content: center", "align-items: center", "text-align: center", "gap: center", "B", "Çapraz eksen hizalaması align-items."),
                Q("Öğeleri iki uca yaslamak için hangisi kullanılır?", "space-between", "center", "flex-end", "stretch", "A", "space-between uçlara yaslar."),
                Q("flex: 1 ne yapar?", "Öğeyi gizler", "Kalan alanı doldurur", "Sırayı değiştirir", "Büyüklüğü sabitler", "B", "Kalan alanı paylaşır."),
            ],
            [
                E("Yatay ortalanmış ve aralarında eşit boşluk olan bir menü kuralı yazınız.", "display: flex + justify-content.", ".menu { display: flex; justify-content: space-evenly; align-items: center; gap: 8px; }", "space-evenly eşit boşluk verir."),
            ]),

        Topic("web-06", "web-temelleri", "Responsive Tasarım ve Media Queries",
            "Ekran boyutuna uyan yerleşim; yüzde, max-width ve media query.",
            "Sabit piksel yerine oransal genişlik kullanır; media query ile küçük ekrana uyarlanır.",
            "Flexbox.",
            "Responsive tasarım tek kodla farklı ekranlara uymaktır. Temel araçlar: yüzde ve max-width genişlikler, flexbox esnekliği ve media queries.\n\n@media (max-width: 600px) { ... } kuralı yalnızca 600 pikselden dar ekranlarda uygulanır.\n\nMobil öncelikli yaklaşım: önce dar ekranı tasarlayıp genişleyerek geliştirmek daha az kural üretir.",
            "img { max-width: 100%; } görseli taşırır. @media (max-width: 600px) { .menu { flex-direction: column; } }.",
            "• max-width: 100% görselleri korur.\n• Media query ekran şartına göre uygulanır.\n• Mobil öncelikli çalışmak daha az kural demektir.",
            "• Geniş ekranı tasarlayıp dar ekranda kırılmayı onarmaya çalışmak.\n• Media query'leri art arda çelişkili yazmak.\n• Sabit piksel genişliklerle kutu taşırma.",
            "Dar ekranda menüyü dikey yapan media query yazınız.", 6, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("600 pikselden dar ekranlarda uygulanan koşul hangisidir?", "(min-width: 600px)", "(max-width: 600px)", "(width: 600px)", "(screen: small)", "B", "max-width üst sınırı belirler."),
                Q("Görselin kabından taşmaması için hangisi kullanılır?", "width: 100vw", "max-width: 100%", "height: auto only", "overflow: hidden", "B", "max-width: 100% standardıdır."),
                Q("Mobil öncelikli yaklaşım neyi önerir?", "Önce geniş ekran", "Önce dar ekran tasarlanır", "Yalnızca masaüstü", "Media query kullanmamak", "B", "Dar ekrandan başlanır, min-width ile genişletilir."),
            ],
            [
                E("600px altında menüyü dikey yapan media query yazınız.", "flex-direction değiştirilir.", "@media (max-width: 600px) { .menu { flex-direction: column; } }", "Kural yalnızca dar ekranda geçerli olur."),
            ]),

        Topic("web-07", "web-temelleri", "JavaScript: Değişkenler, Koşullar ve Döngüler",
            "let/const, veri türleri, if/else ve döngüler.",
            "Değişken tanımlar; koşul ve döngülerle akışı yönetir; == ile === farkını bilir.",
            "Web Temelleri rota konuları.",
            "JavaScript sayfayı davranışlı kılar. Değişkenler let (değişebilir) ve const (sabit) ile tanımlanır; var eski kullanımdır.\n\nKoşullar if/else ile kurulur. === hem değer hem türü karşılaştırır; == tür dönüşümü yapar, bu yüzden === tercih edilir.\n\nDöngüler: for (let i = 0; i < 5; i++) ve for...of diziler için. break döngüyü bitirir, continue adımı atlar.",
            "const sayi = 5; if (sayi > 3) { ... }. for (let i = 0; i < 3; i++) console.log(i). 1 === '1' false; 1 == '1' true.",
            "• const mümkünse tercih edilir.\n• === güvenli karşılaştırmadır.\n• for...of dizi elemanlarını gezer.",
            "• == kullanıp tür sürprizine düşmek.\n• const'a yeniden atamak.\n• Döngü sınırında <= / < karıştırmak.",
            "1'den 10'a kadar çift sayıları ekrana yazan döngüyü yazınız.", 7, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Sabit (değişmeyen) tanım için hangisi kullanılır?", "let", "const", "var", "static", "B", "const sabit tanımlar."),
                Q("'5' === 5 sonucu nedir?", "true", "false", "Hata", "Tanımsız", "B", "=== türü de kontrol eder; string ≠ number."),
                Q("for (let i = 0; i < 3; i++) kaç kez çalışır?", "2", "3", "4", "Sonsuz", "B", "i = 0, 1, 2 → 3 kez."),
            ],
            [
                E("1-10 arası çift sayıları yazan döngüyü yazınız.", "i % 2 === 0 kontrolü kullan.", "for (let i = 2; i <= 10; i += 2) { console.log(i); }", "2'ser artmak mod kontrolünden sade."),
            ]),

        Topic("web-08", "web-temelleri", "JavaScript DOM ve Olaylar",
            "Sayfayı JS ile değiştirme: element seçme, içerik güncelleme, olay dinleme.",
            "querySelector ile element seçer; addEventListener ile tıklamaya yanıt verir; içeriği günceller.",
            "JavaScript Temelleri.",
            "DOM, sayfanın JS'den görülen ağacıdır. document.querySelector('.kart') ilk eşleşen öğeyi getirir; textContent metni değiştirir; classList ile sınıf eklenir/çıkarılır.\n\nOlaylar addEventListener ile dinlenir: btn.addEventListener('click', () => { ... }).\n\nKüçük projelerde akış: seç → dinle → güncelle. Bu üç adım hemen hemen tüm etkileşimin özüdür.",
            "const btn = document.querySelector('#goster'); btn.addEventListener('click', () => { baslik.textContent = 'Merhaba'; });",
            "• querySelector CSS seçicisiyle çalışır.\n• textContent güvenli metin değişimidir.\n• classList.add/remove ile görünüm değişir.",
            "• Elementi seçmeden kullanmak (null hatası).\n• Script'i head'de çalıştırıp öğeleri bulamamak.\n• innerHTML ile kullanıcı verisini güvene almadan koymak.",
            "Düğmeye tıklayınca paragraf metnini değiştiren kodu yazınız.", 8, 30,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("İlk eşleşen öğeyi seçen yöntem hangisidir?", "document.get('#id')", "document.querySelector('#id')", "document.find('#id')", "querySelectorAll('#id')", "B", "querySelector ilk eşleşmeyi getirir."),
                Q("Tıklama olayını dinlemek için hangisi kullanılır?", "onClick=add()", "addEventListener('click', fn)", "listen('click')", "on('click')", "B", "addEventListener standart yöntemdir."),
                Q("Bir öğenin metnini değiştirmek için hangisi uygundur?", "innerHTML = kullanıcı girdisi", "textContent = 'metin'", "text = 'metin'", "value = 'metin'", "B", "textContent güvenli ve yeterlidir."),
            ],
            [
                E("Tıklamada paragraf metnini değiştiren kodu yazınız.", "Seç → dinle → güncelle.", "const p = document.querySelector('#mesaj'); const btn = document.querySelector('#btn'); btn.addEventListener('click', () => { p.textContent = 'Tıklandı!'; });", "Script body sonunda olmalı ya da defer kullanılmalı."),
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
            ]),

        // ---------------- TYT TÜRKÇE ----------------
        Topic("tyt-tr-01", "tyt-turkce", "Sözcükte Anlam",
            "Gerçek, mecaz, terim anlam; eş/zıt anlam ve deyimler.",
            "Bağlama göre sözcüğün kazandığı anlamı ayırt edersin; deyim ve kalıp ifadeleri doğru yorumlarsın.",
            "Temel okuma anlama.",
            "Bir sözcüğün tek başına anlamı değil, cümle içindeki görevi belirleyicidir. Akla ilk gelen sözlük anlamı gerçek, somut anlamdan uzaklaşıp yeni bir anlam kazanması mecaz, bilim/sanat dalına özgü kullanımı ise terim anlamdır.",
            "Örnek: 'Soğuk su' gerçek, 'Soğuk bakış' mecaz anlamdır. 'Üçgenin iç açısı' cümlesindeki 'açı' terim anlamlıdır.",
            "• Önce cümlenin tamamını oku, tek kelimeye odaklanma.\n• Somutlaşma/soyutlaşma bağlama göre değişir.",
            "• Sözcüğü cümleden bağımsız değerlendirmek.\n• Mecaz ile yan anlamı karıştırmak.",
            "'Ağır' sözcüğünü bir cümlede gerçek, bir cümlede mecaz anlamda kullanınız.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Bu ağır sözleri hak etmedim' cümlesinde 'ağır' hangi anlamdadır?", "Gerçek", "Mecaz", "Terim", "Eş sesli", "B", "Kırıcı, incitici anlamıyla mecazdır."),
                Q("'Şiirde redif ve uyak kullanılmış' cümlesindeki altı çizili terimler hangi alana aittir?", "Fizik", "Edebiyat", "Matematik", "Coğrafya", "B", "Redif ve uyak edebiyat terimleridir."),
                Q("Hangi cümlede 'açık' sözcüğü mecaz anlamlıdır?", "Pencere açık kaldı", "Açık mavi gömlek giydi", "Açık sözlü bir insandır", "Mağaza saat dokuzda açık", "C", "Dürüst, içten anlamıyla mecazdır.")
            ],
            [
                E("'Kırmak' fiili için bir mecaz anlamlı cümle yazınız.", "Duygusal etki düşünün.", "Arkadaşının kalbini kırdı.", "Fiziksel değil duygusal incitme mecazdır."),
                E("Terim anlamlı bir Türkçe cümlesi yazınız.", "Bir bilim/sanat terimi seçin.", "Cümlenin yüklemi sonda yer alır.", "Yüklem dilbilgisi terimidir.")
            ]),

        Topic("tyt-tr-02", "tyt-turkce", "Cümlede Anlam",
            "Neden-sonuç, amaç-sonuç, koşul, öznel-nesnel yargı ve cümle tamamlama.",
            "İki yargı arasındaki mantık bağını kurarsın; öznel ve nesnel anlatımı ayırırsın.",
            "Sözcükte anlam.",
            "Neden-sonuç cümlelerinde eylem gerçekleşmiştir ve sebebi bellidir ('yağmur yağdığı için ıslandık'). Amaç-sonuçta ise hedef henüz kesinleşmemiştir ('başarmak için çok çalıştı'). Kanıtlanabilen yargılar nesnel, kişisel beğeni/yorum içerenler özneldir.",
            "Örnek: 'Roman 320 sayfadır' nesnel; 'Roman çok sürükleyicidir' özneldir.",
            "• Amaç cümlesinde '-mek için / diye' testini uygula.\n• Koşul cümlesinde '-se/-sa' veya 'yeter ki' bağlacını ara.",
            "• Neden-sonuç ile amaç-sonuç cümlelerini karıştırmak.\n• Kişisel değerlendirme içeren sıfatları nesnel sanmak.",
            "Bir amaç-sonuç, bir de neden-sonuç cümlesi kurunuz.", 2, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Sınavı kazanmak amacıyla düzenli çalıştı' cümlesinde hangi anlam ilişkisi vardır?", "Neden-sonuç", "Amaç-sonuç", "Koşul", "Karşılaştırma", "B", "Kazanmak henüz gerçekleşmemiş bir hedeftir."),
                Q("Hangisi nesnel bir yargıdır?", "Film yılın en iyi yapımıydı", "Yazar bu eserde sade bir dil kullanmış", "Türkiye'nin başkenti Ankara'dır", "Müzik insana huzur verir", "C", "Herkesçe doğrulanabilen olgudur."),
                Q("'Düzenli tekrar yaparsan kalıcılık artar' cümlesi hangi ilişkiyi kurar?", "Koşul-sonuç", "Abartma", "Benzetme", "Varsayım", "A", "'-sa' koşul eki sonuçla bağ kurar.")
            ],
            [
                E("'Hava soğuduğu için mont giydim' cümlesinin türünü yazınız.", "Sebep gerçekleşmiş mi?", "Neden-sonuç", "Havanın soğuması gerçekleşmiş bir nedendir."),
                E("Öznel bir cümleyi nesnel hâle çeviriniz.", "Yorum yerine ölçülebilir bilgi koyun.", "Kitap 240 sayfadan oluşuyor.", "Sayfa sayısı kanıtlanabilir.")
            ]),

        Topic("tyt-tr-03", "tyt-turkce", "Paragrafta Ana Düşünce ve Yapı",
            "Konu, ana düşünce, yardımcı düşünceler ve paragraf akışı.",
            "Paragrafın temel mesajını tek cümlede özetlersin; akışı bozan cümleyi bulursun.",
            "Cümlede anlam.",
            "Paragrafta 'yazar neyden söz ediyor?' sorusu konuyu, 'yazarın asıl vermek istediği mesaj nedir?' sorusu ana düşünceyi verir. Giriş cümlesi kendinden önceki cümleye bağlı bağlaçlarla ('bu nedenle', 'oysa') başlamaz.",
            "Örnek: Başta genel yargı, ortada örnekler, sonda 'kısacası / sonuç olarak' ile özetlenen cümle genelde ana düşüncedir.",
            "• Önce soru kökünü, sonra paragrafı oku.\n• 'Değinilmemiştir' sorularında şıkları metinden ele.",
            "• Metinde olmayan kendi yorumunu doğru şık sanmak.\n• Yardımcı düşünceyi ana düşünce sanmak.",
            "Kısa bir paragraf okuyup 1 cümlelik ana düşüncesini çıkarınız.", 3, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisi bir paragrafın giriş cümlesi olamaz?", "Kitap okumak zihni geliştirir.", "Bu yüzden her gün düzenli okumalıyız.", "İnsanlık tarihi boyunca iletişim gelişmiştir.", "Dil, kültürün en önemli taşıyıcısıdır.", "B", "'Bu yüzden' ifadesi önceki bir yargıya gönderme yapar."),
                Q("Paragrafta ana düşünceyi bulmak için hangi soru sorulur?", "Kim yazmış?", "Yazarın asıl vurgulamak istediği mesaj nedir?", "Kaç sözcük var?", "Metin kaç yılında yazılmış?", "B", "Ana düşünce yazarın okura iletmek istediği temel fikirdir."),
                Q("'Değinilmemiştir' tipi sorularda en güvenli strateji nedir?", "Sadece ilk cümleyi okumak", "Metindeki bilgileri seçeneklerle tek tek eşleştirmek", "En uzun şıkkı seçmek", "Tahmin etmek", "B", "Olumsuz soru köklerinde eleme yöntemi hatayı önler.")
            ],
            [
                E("Paragrafın konusunu ve ana düşüncesini ayıran farkı yazınız.", "Soru kalıbını düşünün.", "Konu 'ne anlatılıyor?', ana düşünce 'ne mesaj veriliyor?' sorusunun yanıtıdır.", "Konu dar, ana düşünce yargı bildirir."),
                E("Akışı bozan cümleyi nasıl tespit edersin?", "Konu bütünlüğü ve zamir/bağlaç takibi.", "Aynı konudan kopan veya önceki/sonraki cümleyle bağ kurmayan cümle elenir.", "Bağlantısız cümle akışı bozar.")
            ]),

        Topic("tyt-tr-04", "tyt-turkce", "Yazım Kuralları ve Noktalama",
            "Büyük harfler, de/ki/mi yazımı, sayıların yazımı ve temel noktalama.",
            "Bağlaç ile ek olan de/ki'yi ayırırsın; virgül ve noktalı virgülü doğru kullanırsın.",
            "Cümlede anlam.",
            "Bağlaç olan 'de/da' cümleden çıkarıldığında anlam bozulmaz ve ayrı yazılır; bulunma eki '-de/-da' bitişik yazılır. Soru eki 'mi' her zaman ayrı yazılır. Özel adlar büyük harfle başlar.",
            "Örnek: 'Sen de gel' (bağlaç, ayrı) vs 'Evde kimse yok' (ek, bitişik). 'Geliyor musun?' (ayrı).",
            "• '-ki'ye '-ler' eki getir: anlamlıysa bitişik ('evdekiler'), anlamsızsa ayrı bağlaç ('duydum ki').\n• Özne ile yüklem arasına gereksiz noktalama konmaz; sıralı cümlede virgül kullanılır.",
            "• Bağlaç 'de'yi '-te/-ta' şeklinde sertleştirmek.\n• Tırnak içindeki cümlenin sonuna nokta koymamak.",
            "'ki' ve 'de' için birer bitişik, birer ayrı örnek yazınız.", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Hangi cümlede 'de/da'nın yazımı yanlıştır?", "Sende bizimle gel.", "Masada iki kitap var.", "Ben de aynı fikirdeyim.", "Yarın okulda tören var.", "A", "Bağlaç olan 'de' ayrı yazılmalıdır: 'Sen de'."),
                Q("Hangisinde 'ki' bitişik yazılmalıdır?", "Bil ki çalışmadan olmaz", "Dışarıdaki sesler kesildi", "Öyle yoruldum ki uyudum", "Madem ki geldin otur", "B", "'Dışarıdakiler' anlamlı olduğu için sıfat yapan -ki bitişiktir."),
                Q("Soru eki 'mi' ile ilgili hangisi doğrudur?", "Sözcüğe bitişik yazılır", "Kendisinden önceki sözcükten ayrı, sonraki ekle bitişik yazılır", "Yalnızca cümle sonunda bulunur", "Hiçbir zaman çekim eki almaz", "B", "Örn. 'Okuyor musun?' şeklinde yazılır.")
            ],
            [
                E("'Geldi mi?' ifadesi neden ayrı yazılır?", "Soru eki kuralı.", "Soru eki mi/mı/mu/mü her zaman kendinden önceki kelimeden ayrı yazılır.", "Ek olmasına rağmen ayrı yazım kuralına tabidir."),
                E("'Bende kalem var' ile 'Ben de geldim' farkını açıklayınız.", "Cümleden çıkararak test edin.", "İlkinde bulunma eki (bitişik), ikincisinde bağlaç (ayrı).", "Çıkarınca ilk cümle bozulur.")
            ]),

        Topic("tyt-tr-05", "tyt-turkce", "Ses Bilgisi",
            "Ünsüz yumuşaması, ünsüz benzeşmesi, ünlülerin ünsüzleri etkisi ve ses olayları.",
            "Kelime köklerindeki ses olaylarını tanırsın; yazımda doğru kalıbı seçersin.",
            "Yazım Kuralları ve Noktalama.",
            "Türkçe'de ünsüzler sert (f, s, t, k, ç, ş, h, p) ve yumuşak (c, d, g, ğ, l, m, n, r, v, y, z) olarak ikiye ayrılır. Sert ünsüzlerden sonra gelen sert ünsüz, ünsüz benzeşmesiyle değişir: 'kitap+çı' → 'kitapçı'.\n\nÜnsüz yumuşaması: sert ünsüzden sonra yumuşak ünsüz gelir; k, ç, p, t ünsüzleri g, c, b, d olur: 'ek+ler' → 'ekler' ama 'uç+lar' → 'uçlar' değil, 'uçmak' kökünde k yumuşamaz; 'köpük+çü' → 'köpükcü' değil 'köpükcü' yazılır çünkü p zaten serttir. Temel kural: yumuşak ünsüzden sonra sert ünsüz gelmez.\n\nÜnlü uyumu: Türkçede ünlü sesler kalın (a, ı, o, u) ve ince (e, i, ö, ü) olarak ikiye ayrılır. Ekler köke uyum sağlar: 'yaz+mak' (kalın), 'göz+lemek' (ince).",
            "Örnek 1: 'uçak' → 'uçakçı' (k → ç benzeşmesi).\nÖrnek 2: 'göz+ük' → 'gözlük' (s → l yumuşaması).\nÖrnek 3: 'yaz+mak' ünlü uyumu: a ı ile uyumlu.",
            "• Sert ünsüzden sonra yumuşak ünsüz gelmez (k → ğ olmaz: 'kitap' → 'kitaplık' değil).\n• Ünsüz benzeşmesi yalnızca eklerde olur, kökte olmaz.\n• Ünlü uyumunda kalın eki ince köke getiremezsin.",
            "• 'uçak' kelimesinin kökündeki k'yi eklerken yumuşatmak.\n• 'gözlük' yazarken sert-sert çakışmasını göz ardı etmek.\n• Ses olayını yazımda değil, telaffuzda sanmak.",
            "'kitapçı' ve 'gözlük' kelimelerindeki ses olaylarını açıklayınız.", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisinde ünsüz benzeşmesi vardır?", "yaz+lık", "kitap+çı", "göz+lük", "araba+lar", "B", "p + ç → kitapçı (sert ünsüz benzeşmesi)."),
                Q("'Gözlük' kelimesinde hangi ses olayı vardır?", "Ünsüz benzeşmesi", "Ünsüz yumuşaması", "Ünlü düşmesi", "Ses eksilmesi", "B", "s → l: gözlük (yumuşama)."),
                Q("Hangi ekleme ünlü uyumuna aykırıdır?", "yaz+mak", "göz+lemek", "ev+de", "kapı+ya", "C", "'ev' kalın ünlülü, '-de' ince ünlülü ek olup uymaz; 'evde' yazılırken e uyumu bozulmaz ama kural olarak '-da' beklenir — en aykırısı budur.")
            ],
            [
                E("'köpük+çü' → köpükcü mü köpükçü mü? Doğru yazımı seçiniz.", "Sert ünsüz kuralını hatırlayın.", "köpükcü", "p sert ünsüz olduğu için ç ile benzeşmez; köpükçü değil köpükcü yazılır."),
                E("Ünsüz yumuşamasına bir örnek yazınız.", "Sert ünsüz → yumuşak dönüşümü.", "kök → köğ (ör. 'gök' değil, 'dip → dib')", "'dip' → 'dibi': p → b yumuşaması.")
            ]),

        Topic("tyt-tr-06", "tyt-turkce", "Söz Sanatları",
            "Benzetme, teşhis, istiare, kinaye, abartma ve karşıtlık gibi sanatların tanınması.",
            "Metindeki söz sanatını adlandırır ve amacını açıklarsın.",
            "Sözcükte Anlam; Cümlede Anlam.",
            "Benzetme (teşbih): iki şey arasındaki benzerlik 'gibi, sanki, tıpkı' gibi bağlaçlarla kurulur: 'Yüzü güller gibi açıldı.'\n\nTeşhis: bir kavramın karşılığı verilir; 'olmak, dedim' yapısıyla tanınır: 'Öğrenmek güçtür, öğrenmek gereklidir.' İstiare: teşhisin bir üstüdür, benzetme yapılmadan doğrudan çağrışım kastedilir: 'Kırk yıllık Kâni' (bilge kişi).\n\nKinaye: iki anlam taşıyan söz; amaç ikinci anlamdadır: 'Ağzı var dili yok' (ses çıkarmayan masa). Abartma (mübalağa): etkiyi artırmak için abartılır: 'Gözlerinin feri sönmüştü.'",
            "Örnek 1: 'Sesi bülbül gibiydi' → benzetme.\nÖrnek 2: 'Bu iş bitti' → kinaye (gerçekten bitmedi).\nÖrnek 3: 'Dağları deliyor' → abartma.",
            "• Benzetmede 'gibi/sanki' bağlacı, teşhiste ise 'olmak' eylemi aranır.\n• Kinayedeki ikinci anlam bağlamdan çıkarılır.\n• İstiarede benzetme nesnesi hiç söylenmez.",
            "• Teşhisi benzetme ile karıştırmak.\n• Kinayede ilk aklı gelen anlamı seçmek.\n• Söz sanatını bulup 'nedir' demekle yetinip amacı açıklamamak.",
            "Aşağıdaki cümlelerdeki söz sanatlarını adlandırınız.", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Gözleri elmas gibiydi' cümlesindeki söz sanatı hangisidir?", "Teşhis", "Benzetme", "Kinaye", "İstiare", "B", "'gibi' bağlacıyla iki şey karşılaştırılmıştır."),
                Q("'Kırk yıllık Kâni' ifadesinde hangi sanat vardır?", "Abartma", "Kinaye", "İstiare", "Karşıtlık", "C", "Benzetme yapılmadan 'bilge kişi' çağrışımla kastedilmiştir (istiare)."),
                Q("Hangisinde kinaye vardır?", "Dağları deliyor.", "Bu iş bitti.", "Yüreği ateşten kor gibiydi.", "Sesi bülbül gibi ötüyordu.", "B", "'Bu iş bitti' ile aslında bitmediği ima edilir; iki anlam taşır.")
            ],
            [
                E("'Ağzı var dili yok' deyimindeki sanatı açıklayınız.", "İkinci anlamı arayın.", "Kinaye: masa için söylenmiştir, masa gerçekten konuşmaz.", "Söz hem masa hem sessiz kalan kişi için kullanılır; asıl kastedilen ikincisidir."),
                E("Benzetme ile istiareyi bir cümleyle ayırınız.", "'gibi/sanki' var mı diye bakın.", "'Gözleri karanlık gibiydi' benzetme; 'Karanlıklar içinde kayboldu' istiare.", "Benzetmede benzetme nesnesi söylenir, istiarede söylenmez.")
            ]),

        Topic("tyt-tr-07", "tyt-turkce", "Sözcük Türleri",
            "İsim, sıfat, zamir, fiil, edat, bağlaç ve ünlemin cümledeki görevleri.",
            "Sözcük türlerini görevlerine göre ayırt edersin.",
            "Ses Bilgisi; Sözcükte Anlam.",
            "İsim: kişi, yer, varlık bildirir; tekil/çoğul, özel/genel olur. Sıfat: isimleri niteleyen sözcük ('kırmızı kitap'). Zamir: ismin yerini tutar ('o, bu, ben'). Fiil: iş, oluş bildirir; yargı bildiriyorsa yüklem olur.\n\nEdat: sözcükleri birbirine bağlar, cümlede görev kazandırır ('için, ile, kadar'); tek başına cümle tamamlamaz. Bağlaç: cümle ve cümleciği bağlar ('ve, ama, çünkü'). Ünlem: duygu bildirir ('oh, eyvah').\n\nÖnemli ayrım: 'gibi, için, kadar, ile' edattır; 've, ama, fakat' bağlaçtır. Edat her zaman başka bir sözcüğe bağlanır, bağlaç iki eş görevli parçayı bağlar.",
            "Örnek 1: 'Kitabı okudum' → 'kitap' isim, 'okudum' yüklem.\nÖrnek 2: 'Senin için geldim' → 'için' edat.\nÖrnek 3: 'Geldi ama gitmedi' → 'ama' bağlaç.",
            "• Edat cümlede tek başına görev yapamaz, isim/zaamirle birlikte kullanılır.\n• 'gibi' edattır, benzetme bağlacı olsa bile.\n• Fiil yüklem ise yargı bildirir; sıfat ise ismi niteleyip yargı bildirmez.",
            "• Edat ile bağlaç karıştırmak ('gibi'yi bağlaç sanmak).\n• Niteleyen sözcüğü sıfat sanmak ('çok güzel' → 'çok' zarf).\n• Yüklemi yalnızca fiil sanmak (isim yüklem de olabilir).",
            "Verilen cümlelerdeki sözcüklerin türlerini belirleyiniz.", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Güzel bir gün için geldik' cümlesinde 'için' hangi sözcük türündedir?", "Bağlaç", "Edat", "Zarf", "Sıfat", "B", "'gün için' birleşimi edat görevindedir; cümle tamamlamaz."),
                Q("Hangi cümlede bağlaç vardır?", "Seninle birlikte geldim.", "Geldi ama gitmedi.", "Kitabı masaya koydu.", "Öğrenciler sınavda.", "B", "'ama' iki cümleciği bağlar."),
                Q("'Bu kitap çok güzel' cümlesinde 'güzel' hangi türdedir?", "Sıfat", "Zarf", "İsim", "Zamir", "A", "'kitap' ismini niteler; yargı bildirmez.")
            ],
            [
                E("'Onunla geldim' cümlesindeki '-la/-le' hangi sözcük türündedir?", "İsimle birleşip görev alan sözcükleri düşünün.", "Edat (yapısal edat)", "'ile' ekinin kısaltmasıdır; isimle birleşerek görev alır."),
                E("İsimle fiili ayıran temel farkı yazınız.", "Yargı var mı diye bakın.", "Fiil yargı bildirir (ek alıp özne-yüklem ilişkisi kurar), isim bildirir.", "'geldi' → eylem bildirir; 'geliş' isimdir ama aynı köktendir.")
            ]),

        Topic("tyt-tr-08", "tyt-turkce", "Cümle Bilgisi ve Fiilimsi",
            "Cümle türleri, fiilimsiler, edilgen çatı ve yargı/nitelik ilişkisi.",
            "Cümleleri yargı ve yapılarına göre ayırır, fiilimsileri tanır.",
            "Sözcük Türleri; Cümlede Anlam.",
            "Cümle, yargı bildiren en küçük anlamlı sözcük grubudur. Fiilimsi, fiilden türeyen ama cümlede isim/sıfat/zarf görevinde kullanılan sözcüklerdir: mastar (-mek), sıfat-fiil (-dık/-acak), zarf-fiil (-ken, -erek), orta-fiil (-dığı, -ecek).\n\nEdilgen çatı: öznenin işi kendisine yaptırmasıdır; '-il/-ın/-un/-ün' eki veya 'yapıldı, yazıldı' biçimiyle tanınır: 'Kitap okundu.' Edilgen cümlede 'kim yaptı' belirsizdir.\n\nCümle türleri: olumlu/olumsuz (yokluk eki 'ma/me'), süregelen/geçmiş/gelecek zaman, basit/karmaşık cümle.",
            "Örnek 1: 'Okumayı seviyorum' → 'okumayı' mastar görevinde isim.\nÖrnek 2: 'Geldiğinde ararım' → 'geldiğinde' sıfat-fiil.\nÖrnek 3: 'Ev temizlendi' → edilgen çatı.",
            "• Fiilimsi cümlede yargı bildirmez; kendi başına cümle olamaz.\n• Edilgen cümlede işi yapan özne yoktur veya sonradan gelir.\n• '-dık' sıfat-fiil, '-ken' zarf-fiildir.",
            "• Fiilimsiyi fiil sanıp yargı aramak.\n• Edilgen ile edilgen olmayanı karıştırmak ('yazdı' vs 'yazıldı').\n• Mastarı ('yemek, gelmek') isim sanmamak — mastar aynı zamanda fiilimsidir.",
            "Verilen sözcüklerin fiilimsi türlerini belirleyiniz.", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Okuduğum kitabı beğendim' cümlesinde 'okuduğum' hangi fiilimsidir?", "Mastar", "Sıfat-fiil", "Zarf-fiil", "Orta-fiil", "B", "'kitap'ı niteler; sıfat görevindedir."),
                Q("Hangi cümle edilgen çatıdadır?", "Öğrenciler soruyu çözdü.", "Soru çözüldü.", "Soruyu çözeceğim.", "Soru çözmeyi seviyorum.", "B", "'çözüldü' işin özneye yaptırıldığını gösterir; işi yapan belirsizdir."),
                Q("'Geldiğinde seni arayacağım' cümlesinde 'geldiğinde' hangi türdür?", "Zarf-fiil", "Sıfat-fiil", "Mastar", "Orta-fiil", "B", "'seni arayacağım' eylemini niteler; zaman bildirir.")
            ],
            [
                E("'Yazılmamış kitap yoktur' cümlesinde edilgenliği gösteren eki bulunuz.", "Ekleri tarayın.", "-ılmamış (yaz+ıl+ma+mış)", "İşin özneye yaptırıldığı '-ıl' eki ve olumsuzluk eki ile edilgenlik korunmuştur."),
                E("Fiilimsinin cümlede yargı bildirip bildirmediğini açıklayınız.", "Nitelik/yüklem ilişkisini inceleyin.", "Bildirmez; isim/sıfat/zarf gibi görev alır, yargı cümleye yüklenir.", "'Okuduğum' tek başına yargı vermez; 'kitabı beğendim' yargıyı verir.")
            ]),

        // ---------------- TYT GEOMETRİ ----------------
        Topic("tyt-geo-01", "tyt-geometri", "Doğruda ve Üçgende Açılar",
            "Tümler/bütünler, yöndeş/iç ters açılar ve üçgende iç/dış açı özellikleri.",
            "Paralel doğrularda açı taşırsın; üçgende iki iç açının toplamının komşu olmayan dış açıya eşitliğini kullanırsın.",
            "Temel denklem çözme.",
            "Bir üçgenin iç açıları toplamı 180°, dış açıları toplamı 360°'dir. Bir dış açı, kendisine komşu olmayan iki iç açının toplamına eşittir. Paralel iki doğrunun keseniyle oluşan Z kuralında iç ters açılar eşittir.",
            "Örnek: İki iç açısı 45° ve 65° olan üçgende üçüncü iç açı 180 - 110 = 70°'dir; dış açısı 110° olur.",
            "• İkizkenar üçgende eşit kenarların karşısındaki açılar eşittir.\n• Eşkenar üçgenin her iç açısı 60°'dir.",
            "• Dış açıyı hesaplarken 180° yerine 360°'den çıkarmak.\n• İkizkenarlıkta tepe açısıyla taban açısını karıştırmak.",
            "Taban açılarından biri 50° olan ikizkenar üçgenin tepe açısını bulunuz.", 1, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Bir üçgenin iç açıları 50° ve 60° ise üçüncü açı kaç derecedir?", "60°", "70°", "80°", "90°", "B", "180 - (50 + 60) = 70°."),
                Q("İç açıları 40° ve 75° olan üçgenin üçüncü köşesindeki dış açı kaç derecedir?", "65°", "105°", "115°", "140°", "C", "Komşu olmayan iki iç açının toplamı 40 + 75 = 115°."),
                Q("Tümler iki açıdan biri diğerinin 2 katıysa küçük açı kaç derecedir?", "20°", "30°", "45°", "60°", "B", "x + 2x = 90 → x = 30°.")
            ],
            [
                E("Bütünler iki açıdan biri 125° ise diğeri kaç derecedir?", "Toplam 180°.", "55°", "180 - 125 = 55°."),
                E("Tepe açısı 40° olan ikizkenar üçgenin taban açısı kaç derecedir?", "(180 - 40) / 2.", "70°", "Taban açıları eşittir: 140 / 2 = 70°.")
            ]),

        Topic("tyt-geo-04", "tyt-geometri", "Çember ve Daire",
            "Yay, merkez açı, çevre açı, teğet-kiriş açıları; çemberin uzunluğu ve daire alanı.",
            "Merkez/çevre açı ilişkisini uygular, daire ve yay ölçümlerini hesaplarsın.",
            "Doğruda ve Üçgende Açılar.",
            "Çemberin merkezinden geçen kiriş çaptır; çap = 2 × yarıçap. Merkez açı, gördüğü yayın uzunluğuna eşittir; çevre açı ise gördüğü yayın yarısıdır. Yani merkez açı = 2 × çevre açı.\n\nTeğet, çemberi yalnızca bir noktada keser ve yarıçapa diktir. Teğet-kiriş açısı, gördüğü yayın yarısına eşittir.\n\nÇember uzunluğu C = 2πr (π ≈ 3,14), daire alanı A = πr². Yay uzunluğu, gördüğü açının merkez açısı oranıyla orantılıdır: (α/360) × 2πr.",
            "Örnek 1: Çapı 10 olan çemberde r = 5; C = 10π ≈ 31,4.\nÖrnek 2: Merkez açısı 80° olan yayın gördüğü çevre açı 40°.\nÖrnek 3: r = 3 dairede alan = 9π ≈ 28,26.",
            "• Merkez açı her zaman çevre açının 2 katıdır.\n• Teğet ile yarıçap dik kesişir (90°).\n• Alan hesabında r², çevrede r kullanılır.",
            "• Yarıçapı çap sanmak.\n• Çevre açıyı merkez açı sanmak.\n• Yay uzunluğunda 360 yerine 180 kullanmak.",
            "Merkez açısı 120° olan çemberde görülen çevre açıyı ve r=6 için yay uzunluğunu bulunuz.", 4, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Çevre açısı 35° olan yay gördüğü merkez açı kaç derecedir?", "35°", "70°", "17,5°", "140°", "B", "Merkez açı = 2 × çevre açı = 70°."),
                Q("Yarıçapı 5 cm olan dairenin alanı kaç cm²'dir? (π alınız)", "10π", "25π", "50π", "100π", "B", "A = πr² = π × 25 = 25π."),
                Q("Merkez açısı 60° olan yayın uzunluğu çemberin kaçıdır?", "1/6", "1/4", "1/3", "1/12", "A", "60/360 = 1/6.")
            ],
            [
                E("Çapı 12 cm olan çemberin çevresini bulunuz.", "Çap = 2r.", "12π ≈ 37,68 cm", "C = 2πr = π × çap = 12π."),
                E("Merkez açısı 90° olan yay, dairenin kaçta kaçını oluşturur?", "360'a bölün.", "1/4", "90/360 = 1/4.")
            ]),

        Topic("tyt-geo-05", "tyt-geometri", "Katı Cisimler",
            "Küp, dikdörtgenler prizması, piramit, silindir ve kürenin hacim/yüzey alanları.",
            "Katı cisimlerin hacim ve yüzey alanlarını formülleriyle hesaplarsın.",
            "Çokgenler ve Dörtgenler; Çember ve Daire.",
            "Küp: kenar a ise hacim a³, yüzey alanı 6a². Dikdörtgenler prizması: V = taban alanı × yükseklik = a·b·h.\n\nSilindir: V = πr²h, yan alan = 2πrh, toplam alan = 2πr(r+h). Küre: V = (4/3)πr³, alan = 4πr².\n\nPiramit (kare tabanlı): V = (1/3) × taban alanı × yükseklik. Piramidin hacmi, aynı tabana ve yüksekliğe sahip prizmanın üçte biridir.",
            "Örnek 1: a = 3 küp → V = 27, alan = 54.\nÖrnek 2: 4×5×6 prizma → V = 120.\nÖrnek 3: r = 3, h = 5 silindir → V = 45π, yan alan = 30π.",
            "• Piramit hacminde 1/3 çarpanı unutulmaz.\n• Yüzey alanda taban + yan yüzler toplanır.\n• Küpün yüzey alanı 6a²'dir (6 eş kare).",
            "• Yüksekliği yarıçap sanmak.\n• Piramitte prizma formülünü kullanmak.\n• Silindirde toplam alanı yalnızca yan alan sanmak.",
            "Kenarı 4 cm olan küpün hacmini ve yüzey alanını bulunuz.", 5, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Kenarı 3 cm olan küpün yüzey alanı kaç cm²'dir?", "9", "18", "27", "54", "D", "6a² = 6 × 9 = 54."),
                Q("Taban alanı 20 cm², yüksekliği 9 cm olan piramidin hacmi kaç cm³'tür?", "60", "180", "540", "1800", "A", "V = (1/3) × 20 × 9 = 60."),
                Q("Yarıçapı 2 cm, yüksekliği 7 cm olan silindirin hacmi kaçtır? (π alınız)", "14π", "28π", "42π", "56π", "B", "V = πr²h = π × 4 × 7 = 28π.")
            ],
            [
                E("4 × 5 × 6 dikdörtgenler prizmasının hacmini bulunuz.", "Kenarları çarpın.", "120", "4 × 5 × 6 = 120."),
                E("Yarıçapı 3 cm olan kürenin yüzey alanını bulunuz.", "4πr² formülünü kullanın.", "36π ≈ 113,04 cm²", "4π × 9 = 36π.")
            ]),

        Topic("tyt-geo-06", "tyt-geometri", "Analitik Geometriye Giriş",
            "Dik koordinat sistemi, doğru denklemi, iki nokta arası uzaklık ve doğruların konumu.",
            "Nokta koordinatlarını okur, uzaklık ve doğru denklemlerini kullanırsın.",
            "Çokgenler ve Dörtgenler.",
            "İki nokta arasındaki uzaklık: d = √((x₂-x₁)² + (y₂-y₁)²). Orta nokta: ((x₁+x₂)/2, (y₁+y₂)/2).\n\nDoğru denklemi en yalın hâli y = mx + n'dir: m eğim (açının tanjantı), n doğrunun y eksenini kestiği nokta. x eksenini kestiği nokta: y=0 yazılır.\n\nİki doğru: paralelse eğimleri eşittir (m₁ = m₂), dikse m₁ × m₂ = -1 olur. Doğrunun orijine uzaklığı: |n| / √(1+m²).",
            "Örnek 1: (0,0) ile (3,4) → d = √(9+16) = 5.\nÖrnek 2: y = 2x - 4 doğrusu; x = 0 → y = -4 (y eksenini -4'te keser).\nÖrnek 3: y = 3x+1 ile y = 3x-2 paraleldir (eğimler eşit).",
            "• Eğim, birim yatay hareketteki dikey değişimdir.\n• Dik doğrularda eğimlerin çarpımı -1'dir.\n• Uzaklık formülünde karekök tüm farkların karelerini kapsar.",
            "• Koordinatları karıştırıp (y₂-y₁) yerine (x₂-y₁) yazmak.\n• Eğimi m = Δy/Δx yerine Δx/Δy almak.\n• Diklik koşulunu unutmak.",
            "(1,2) ve (4,6) noktaları arasındaki uzaklığı bulunuz.", 6, 25,
            ["mebi", "ogm-yks"],
            [
                Q("(0,0) ve (6,8) arasındaki uzaklık kaçtır?", "6", "8", "10", "14", "C", "√(36+64) = √100 = 10."),
                Q("y = 2x - 6 doğrusunun y eksenini kestiği nokta hangisidir?", "(0, 6)", "(0, -6)", "(3, 0)", "(-6, 0)", "B", "x = 0 için y = -6."),
                Q("y = 3x + 2 doğrusuna dik olan doğrunun eğimi kaçtır?", "3", "-3", "1/3", "-1/3", "D", "m₁ × m₂ = -1 → m₂ = -1/3.")
            ],
            [
                E("(2,3) ile (5,7) arasındaki uzaklığı hesaplayınız.", "Farkların karelerini toplayın.", "5", "√((5-2)² + (7-3)²) = √(9+16) = 5."),
                E("y = -2x + 5 doğrusunun eğimini ve y eksenini kestiği noktayı yazınız.", "y = mx + n kalıbını karşılaştırın.", "Eğim -2, nokta (0,5).", "m = -2, n = 5.")
            ]),

        Topic("tyt-geo-07", "tyt-geometri", "Dönüşüm Geometrisi",
            "Simetri, öteleme, yansıma ve dönme ile noktanın görüntü noktalarını bulma.",
            "Verilen dönüşümü uygular, görüntü noktanın koordinatını yazarsın.",
            "Analitik Geometriye Giriş.",
            "Öteleme: nokta sabit bir vektör kadar kaydırılır; (x,y) → (x+a, y+b).\n\nYansıma: x eksenine göre → (x, -y); y eksenine göre → (-x, y); orijine göre → (-x, -y); y = x doğrusuna göre → (y, x).\n\nDönme: merkezi orijin olmak üzere 90° saat yönünün tersinde → (-y, x); 180° → (-x, -y). Simetri: bir şeklin bir doğruya göre ayna görüntüsü; simetrik şekillerde karşılıklı noktalar eksenin iki yanında eşit uzaklıktadır.",
            "Örnek 1: A(2,3), y eksenine göre → (-2,3).\nÖrnek 2: (1,2) noktası (+3,-1) ötelemeyle → (4,1).\nÖrnek 3: (5,-2), y = x'e göre → (-2,5).",
            "• Yansımada işaret değişimi yansıma doğruyunun hangi eksen olduğuyla belirlenir.\n• Ötelemede her iki koordinata da vektör eklenir.\n• 180° dönme, orijine göre yansımayla aynıdır.",
            "• Yansıma ile öteleme karıştırmak.\n• 90° dönüşte koordinat sırasını karıştırmak (x,y → -y,x).\n• y = x yansımasında sırayı değiştirmeyi unutmak.",
            "A(3,-4) noktasının x eksenine ve y eksenine göre yansımasını bulunuz.", 7, 25,
            ["mebi", "ogm-yks"],
            [
                Q("(4,-5) noktasının y eksenine göre yansıması hangisidir?", "(-4,-5)", "(4,5)", "(-4,5)", "(5,4)", "A", "Y eksenine göre x değişir: (-4,-5)."),
                Q("(2,3) noktası (x+4, y-1) ötelemeyle hangi noktaya gider?", "(6,2)", "(4,4)", "(2,2)", "(6,4)", "A", "2+4=6, 3-1=2 → (6,2)."),
                Q("(1,2) noktasının y = x doğrusuna göre yansıması hangisidir?", "(1,2)", "(2,1)", "(-1,-2)", "(2,-1)", "B", "Koordinatlar yer değiştirir: (2,1).")
            ],
            [
                E("A(0,5) noktasının orijine göre simetriğini bulunuz.", "İki koordinatın işaretini değiştirin.", "(0,-5)", "(-0,-5) = (0,-5)."),
                E("(3,7) noktası 90° saat yönünün tersine döndürülürse hangi nokta olur?", "(-y, x) kuralını uygulayın.", "(-7,3)", "x = -y, y = x kuralıyla (-7,3).")
            ]),

        Topic("tyt-geo-08", "tyt-geometri", "Ölçme ve Birimler",
            "Uzunluk, alan, hacim ve zaman ölçme birimleri; birim dönüşümleri ve ölçme aracı okuma.",
            "Birimleri dönüştürür, çevre-alan-hacim problemlerini ölçme verisiyle çözersin.",
            "Çember ve Daire; Katı Cisimler.",
            "Uzunluk: 1 km = 1000 m, 1 m = 100 cm, 1 cm = 10 mm. Alan: 1 m² = 10.000 cm², 1 hektar = 10.000 m². Hacim: 1 m³ = 1000 litre, 1 litre = 1000 cm³ (ml).\n\nBirim dönüşümünde büyükten küçüğe çarpma, küçüğe bölme yapılır. Alan birimlerinde dönüşüm katsayısının karesi, hacimde küpü kullanılır: 1 m = 100 cm ise 1 m² = 10.000 cm², 1 m³ = 1.000.000 cm³.\n\nÖlçme problemlerinde önce birim eşitlenir, sonra formül uygulanır. Çevre = 2(a+b), alan = a×b dikdörtgende.",
            "Örnek 1: 2,5 km = 2500 m.\nÖrnek 2: 3 m² = 30.000 cm².\nÖrnek 3: Çevresi 24, alanı 32 olan dikdörtgen: a+b=12, ab=32 → kenarlar 8 ve 4.",
            "• Alan dönüşümünde kare, hacimde küp katsayısı kullanılır.\n• Önce birim eşitlenir, sonra işlem yapılır.\n• Çevre ile alan karıştırılmaz (birimi cm vs cm²).",
            "• m² → cm² dönüşümünde 100 ile çarpmak (10.000 olmalı).\n• Hacimde 1000 ile çarpmak (1.000.000 olmalı).\n• Çevre problemlerinde alanı kullanmak.",
            "Bir kenarı 7 cm olan karenin çevresini ve alanını bulunuz.", 8, 25,
            ["mebi", "ogm-yks"],
            [
                Q("1,5 km kaç metredir?", "15", "150", "1500", "15000", "C", "1,5 × 1000 = 1500 m."),
                Q("2 m² kaç cm²'dir?", "200", "2000", "20.000", "200.000", "C", "1 m² = 10.000 cm² → 2 × 10.000 = 20.000."),
                Q("Çevresi 20 cm olan karenin alanı kaç cm²'dir?", "16", "25", "40", "100", "B", "Kenar = 20/4 = 5; alan = 5² = 25.")
            ],
            [
                E("5000 cm² kaç m²'dir?", "Küçüğe bölme: 10.000'e bölün.", "0,5 m²", "5000 / 10.000 = 0,5."),
                E("Çevresi 24, alanı 32 olan dikdörtgenin kenarlarını bulunuz.", "a+b=12 ve ab=32 denklemlerini çözün.", "8 ve 4", "x²-12x+32=0 → kökler 8 ve 4.")
            ]),

        Topic("tyt-geo-02", "tyt-geometri", "Üçgenlerde Benzerlik ve Alan",
            "Açı-Açı benzerliği, Tales teoremi ve üçgen alanı hesaplama.",
            "Benzerlik oranından kenar bulursun; alan oranının benzerlik oranının karesi olduğunu uygularsın.",
            "Doğruda ve üçgende açılar.",
            "İki üçgenin karşılıklı iki açısı eşitse Açı-Açı (AA) benzerliği vardır ve karşılıklı kenarlar orantılıdır. Benzerlik oranı k ise çevre oranı k, alan oranı k²'dir. Üçgen alanı = (taban × yükseklik) / 2.",
            "Örnek: Benzerlik oranı 2/3 olan iki üçgenin alanları oranı (2/3)² = 4/9 olur.",
            "• Paralel kesende küçük üçgenin kenarının büyük üçgenin tüm kenarına oranını al.\n• Aynı yüksekliğe sahip üçgenlerin alanları oranı tabanları oranına eşittir.",
            "• Alan oranını k² yerine k almak.\n• Tabana ait olmayan yüksekliği alan hesabında kullanmak.",
            "Tabanı 10 cm, bu tabana ait yüksekliği 6 cm olan üçgenin alanını bulunuz.", 2, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Benzerlik oranı 1/3 olan iki üçgenin alanları oranı kaçtır?", "1/3", "1/6", "1/9", "2/3", "C", "Alan oranı benzerlik oranının karesidir: (1/3)² = 1/9."),
                Q("Tabanı 12 cm, yüksekliği 5 cm olan üçgenin alanı kaç cm²'dir?", "17", "30", "45", "60", "B", "(12 × 5) / 2 = 30."),
                Q("Dik kenarları 6 ve 8 cm olan dik üçgende hipotenüs kaç cm'dir?", "9", "10", "12", "14", "B", "6-8-10 özel dik üçgeni (6² + 8² = 100).")
            ],
            [
                E("Benzer iki üçgenden birinin çevresi 12, diğerinin 36 ise alan oranı nedir?", "k = 1/3.", "1/9", "Benzerlik oranı 1/3, alan oranı 1/9."),
                E("Dik kenarları 5 ve 12 olan dik üçgenin hipotenüsü ve alanı nedir?", "5-12-13 üçgeni.", "Hipotenüs 13, alan 30", "(5×12)/2 = 30.")
            ]),

        Topic("tyt-geo-03", "tyt-geometri", "Çokgenler ve Dörtgenler",
            "İç/dış açı toplamı, paralelkenar, dikdörtgen, eşkenar dörtgen ve kare.",
            "n kenarlı çokgenin açı toplamını bulursun; özel dörtgenlerin köşegen özelliklerini kullanırsın.",
            "Üçgenlerde benzerlik ve alan.",
            "n kenarlı konveks çokgenin iç açıları toplamı (n-2)×180°, dış açıları toplamı 360°'dir. Dikdörtgende köşegenler eşittir ve birbirini ortalar; kare ve eşkenar dörtgende köşegenler ayrıca dik kesişir.",
            "Örnek: Düzgün altıgenin bir dış açısı 360/6 = 60°, bir iç açısı 180 - 60 = 120°'dir.",
            "• Düzgün çokgende önce dış açıyı (360/n) bulmak çok hızlıdır.\n• Kare aynı zamanda bir dikdörtgen ve eşkenar dörtgendir.",
            "• Dış açıyı (n-2)×180 ile karıştırmak.\n• Paralelkenarda köşegenleri eşit sanmak.",
            "Düzgün sekizgenin bir dış açısını ve bir iç açısını bulunuz.", 3, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Beşgenin iç açıları toplamı kaç derecedir?", "360°", "540°", "720°", "900°", "B", "(5 - 2) × 180 = 540°."),
                Q("Düzgün bir beşgenin bir dış açısı kaç derecedir?", "60°", "72°", "90°", "108°", "B", "360 / 5 = 72°."),
                Q("Hangi dörtgenin köşegenleri her zaman hem eşit hem dik kesişir?", "Paralelkenar", "Dikdörtgen", "Kare", "Yamuk", "C", "Karede köşegenler eşit uzunlukta ve diktir.")
            ],
            [
                E("Bir dış açısı 45° olan düzgün çokgen kaç kenarlıdır?", "360 / 45.", "8", "360 / 45 = 8 kenarlı."),
                E("Çevresi 36 cm olan karenin alanı kaç cm²'dir?", "Bir kenar 9 cm.", "81", "9 × 9 = 81 cm².")
            ]),

        // ---------------- TYT FİZİK ----------------
        Topic("tyt-fiz-01", "tyt-fizik", "Fizik Bilimine Giriş ve Madde",
            "Fizik alt dalları, skaler-vektörel büyüklükler ve özkütle.",
            "Temel ve türetilmiş büyüklükleri ayırırsın; d = m/V ile özkütle hesaplarsın.",
            "Oran-orantı ve birim dönüşümü.",
            "Fizikte temel büyüklükler (KISA MUZ: Kütle, Işık şiddeti, Sıcaklık, Akım, Madde miktarı, Uzunluk, Zaman) doğrudan ölçülür. Yönü olmayan büyüklükler skaler, yönlü olanlar vektöreldir. Sabit sıcaklıkta özkütle d = m / V ile bulunur ve ayırt edici özelliktir.",
            "Örnek: Kütlesi 200 g, hacmi 50 cm³ olan cismin özkütlesi d = 200 / 50 = 4 g/cm³'tür.",
            "• Kütle (kg) sabitken ağırlık (N) yerçekimine göre değişir.\n• Özkütle sabit sıcaklık ve basınçta madde miktarına bağlı değildir.",
            "• Kütle ile ağırlığı aynı kavram sanmak.\n• Sıcaklık değiştiğinde özkütleyi sabit kabul etmek.",
            "Özkütlesi 2,5 g/cm³ olan maddeden 40 cm³ alınırsa kütlesi kaç gram olur?", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisi temel ve skaler bir büyüklüktür?", "Kuvvet", "Hız", "Kütle", "İvme", "C", "Kütle temel ve yönü olmayan skaler büyüklüktür."),
                Q("Kütlesi 150 g, hacmi 30 cm³ olan cismin özkütlesi kaç g/cm³'tür?", "3", "4", "5", "6", "C", "d = 150 / 30 = 5 g/cm³."),
                Q("Ağırlığın SI birim sistemindeki birimi nedir?", "Kilogram", "Newton", "Joule", "Watt", "B", "Ağırlık bir kuvvettir ve birimi Newton'dur.")
            ],
            [
                E("m = 300 g, d = 1,5 g/cm³ ise hacim V kaç cm³'tür?", "V = m / d.", "200 cm³", "300 / 1,5 = 200 cm³."),
                E("İki vektörel büyüklük örneği yazınız.", "Yön gerektiren büyüklükler.", "Kuvvet ve hız", "Her ikisi de büyüklük + yön içerir.")
            ]),

        Topic("tyt-fiz-02", "tyt-fizik", "Hareket ve Kuvvet",
            "Konum, yer değiştirme, sürat-hız ve Newton'un hareket yasaları.",
            "Alınan yol ile yer değiştirmeyi ayırırsın; F_net = m · a uygularsın.",
            "Fizik bilimine giriş ve denklem çözme.",
            "Alınan yol tüm yörüngenin uzunluğudur (skaler); yer değiştirme ilk konumdan son konuma çizilen en kısa yönlü doğrudur (vektörel). Newton'un II. yasasına göre cisme net kuvvet etki ederse ivme kazanır: F_net = m · a.",
            "Örnek: Doğuya 30 m, kuzeye 40 m yürüyen kişinin aldığı yol 70 m, yer değiştirmesi 50 m'dir.",
            "• Net kuvvet sıfırsa cisim duruyorsa durmaya, hareketliyse sabit hızlı hareketine devam eder (eylemsizlik).\n• Sürtünme kuvveti harekete veya hareket eğilimine zıt yöndedir.",
            "• Sabit hızlı harekette net kuvvet var sanmak.\n• Alınan yol ile yer değiştirmeyi eşit saymak.",
            "Kütlesi 4 kg olan cisme 20 N net kuvvet etki ederse ivmesi kaç m/s² olur?", 2, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Başladığı noktaya geri dönen bir koşucunun yer değiştirmesi kaç metredir?", "Alınan yola eşit", "Sıfır", "Yolun yarısı", "Negatif", "B", "İlk ve son konum aynı olduğu için Δx = 0."),
                Q("5 kg kütleli cisme 15 N net kuvvet uygulanırsa ivmesi kaç m/s² olur?", "2", "3", "5", "10", "B", "a = F_net / m = 15 / 5 = 3 m/s²."),
                Q("Net kuvvet sıfır iken hareket hâlindeki cisim ne yapar?", "Hemen durur", "Sabit hızla hareketini sürdürür", "Sürekli hızlanır", "Yön değiştirir", "B", "Newton'un I. yasası (Eylemsizlik) gereği sabit hız korunur.")
            ],
            [
                E("Sabit 20 m/s hızla 5 saniye giden araç kaç metre yol alır?", "x = v · t.", "100 m", "20 × 5 = 100 m."),
                E("2 kg'lık cisme aynı yönde 10 N ve 6 N kuvvet uygulanırsa ivmesi kaçtır?", "F_net = 16 N.", "8 m/s²", "a = 16 / 2 = 8 m/s².")
            ]),

        Topic("tyt-fiz-03", "tyt-fizik", "İş, Güç ve Enerji",
            "Fiziksel iş, kinetik enerji, potansiyel enerji ve enerji korunumu.",
            "W = F · Δx ile işi hesaplarsın; mekanik enerji korunumu sorularını çözersin.",
            "Hareket ve kuvvet.",
            "Fiziksel anlamda iş yapılabilmesi için kuvvetin doğrultusunda yer değiştirme olmalıdır: W = F · Δx (birim Joule). Hareket enerjisi E_k = ½mv², yerçekimi potansiyel enerjisi E_p = mgh'dir. Sürtünmesiz ortamda toplam mekanik enerji korunur.",
            "Örnek: 10 N kuvvetle cismi aynı yönde 4 m itersek W = 10 × 4 = 40 J iş yapılır. Güç P = W / t (Watt).",
            "• Kuvvet yer değiştirmeye dikse o kuvvet iş yapmaz.\n• Güç birim zamanda yapılan iştir.",
            "• Çantayı yatayda sabit hızla taşırken yerçekimine karşı iş yapıldığını sanmak.",
            "2 kg kütleli cisim yerden 5 m yükseklikte iken potansiyel enerjisi kaç J'dür (g = 10 m/s²)?", 3, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("20 N kuvvetle doğrultusunda 3 m yol aldırılan cisme kaç J iş yapılır?", "23 J", "40 J", "60 J", "120 J", "C", "W = 20 × 3 = 60 J."),
                Q("2 kg kütleli cismin 4 m/s hızdaki kinetik enerjisi kaç J'dür?", "8 J", "16 J", "32 J", "64 J", "B", "E_k = ½ × 2 × 4² = 16 J."),
                Q("Güç birimi aşağıdakilerden hangisidir?", "Newton", "Joule", "Watt", "Pascal", "C", "Güç birimi Watt (J/s)'tır.")
            ],
            [
                E("120 J iş 6 saniyede yapılırsa güç kaç Watt olur?", "P = W / t.", "20 W", "120 / 6 = 20 W."),
                E("Sürtünmesiz ortamda serbest bırakılan cismin potansiyel enerjisi azalırken ne artar?", "Enerji dönüşümü.", "Kinetik enerjisi artar", "Toplam mekanik enerji korunur.")
            ]),

        Topic("tyt-fiz-04", "tyt-fizik", "Isı, Sıcaklık ve Hâl Değişimi",
            "Isı alışverişi, öz ısı, sıcaklık değişimleri ve hâl değişimi enerjileri.",
            "q = mcΔT ile ısıyı hesaplarsın; erime/buharlaşma enerjilerini uygularsın.",
            "İş, Güç ve Enerji.",
            "Isı, sıcaklık farkı olan iki ortam arasında aktarılan enerjidir; sıcaklık cisme özgü değildir. Öz ısı c = Q/(m·ΔT) özelliği, aynı maddenin kütlesiyle orantısız ısı almasını sağlar: suyun öz ısısı 4200 J/(kg·°C) olduğundan ısıyı iyi taşır.\n\nSıcaklık değişimi için Q = m·c·ΔT kullanılır. Hâl değişimi sırasında sıcaklık artmaz: erime ve buharlaşma sırasıyla erime ve buharlaşma gizli ısılarını gerektirir; donma ters süreçtir.\n\nIsı alışverişi üç yolla olur: iletme (katı), taşınım (sıvı/gaz), ışıma (boşlukta). Duyarlı ısı sensör değil, ölçülen enerji miktarıdır.",
            "Örnek 1: 0,5 kg suyu 20 °C artırma → Q = 0,5 × 4200 × 20 = 42.000 J.\nÖrnek 2: Buz 0 °C'de erirken sıcaklığı değişmez, yalnızca erime ısısı alır.\nÖrnek 3: Güneşten gelen ısı boşluktan ışıma ile gelir.",
            "• Hâl değişimi sırasında sıcaklık sabit kalır.\n• Öz ısı birim: J/(kg·°C).\n• Isı sıcaklıkla aynı şey değildir; ısı enerji, sıcaklık durum ölçüsüdür.",
            "• Hâl değişiminde sıcaklığın da arttığını sanmak.\n• Q = mcΔT'de ΔT'yi yerine eski sıcaklığı koymak.",
            "1 kg suyun sıcaklığını 10 °C artırmak için gereken ısıyı bulunuz (c = 4200 J/(kg·°C)).", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("0 °C'deki 2 kg buz erimek için hangi koşulu sağlar?", "Sıcaklığı artar", "Sıcaklığı 0 °C'de sabit kalır", "Sıcaklığı -10 °C'ye düşer", "Buharlaşır", "B", "Hâl değişimi sırasında sıcaklık sabit kalır; erime ısısı alınır."),
                Q("Aşağıdakilerden hangisi ısı taşınım yoluyla yayılır?", "Güneşten gelen ısı", "Bakır çubuktaki ısı", "Su ve hava akıntıları", "Mikrodalga", "C", "Sıvı ve gaz hareketleri taşınımı sağlar."),
                Q("2 kg suyun sıcaklığını 5 °C artırmak için kaç joule ısı gerekir? (c = 4200)", "4200", "21.000", "42.000", "84.000", "C", "Q = 2 × 4200 × 5 = 42.000 J.")
            ],
            [
                E("Öz ısı nedir ve birimini yazınız.", "Kütleye göre ısı alımını düşünün.", "Bir kütlenin 1 °C artış için aldığı ısı; J/(kg·°C).", "c = Q/(mΔT); su için 4200 J/(kg·°C)."),
                E("Buharlaşma neden soğutucu etki yapar?", "Enerji yönünü düşünün.", "Sıvı hâlden gaz hâle geçerken çevreden gizli ısı alır.", "Buharlaşma ısısı çevreden çekildiğinden yüzey soğur.")
            ]),

        Topic("tyt-fiz-05", "tyt-fizik", "Basınç ve Kaldırma Kuvveti",
            "Katı ve sıvı basıncı, Pascal yasası ve Archimedes kaldırma kuvveti.",
            "P = F/A ve P = ρgh ile basıncı; kaldırma kuvvetini hesaplarsın.",
            "Isı, Sıcaklık ve Hâl Değişimi.",
            "Katı basıncı P = F/A (birim Pa = N/m²) ile bulunur; aynı kuvvet daha küçük alana uygulanırsa basınç artar (bıçak keskinliği).\n\nSıvı basıncı yalnızca derinlik ve öz kütleye bağlıdır: P = ρ·g·h. Sıvıların ilettiği basınç her yöne eşittir (Pascal yasası); hidrolik sistemler bu ilkeyi kullanır.\n\nArchimedes yasası: sıvıya batırılan cisme, cismin yer değiştirdiği sıvının ağırlığınca yukarı bir kuvvet etkir: F_k = ρ_sıvı · g · V. Kaldırma kuvveti cismin ağırlığından büyükse cisim yüzerek, küçükse batar.",
            "Örnek 1: 200 N kuvvet, 0,5 m² alanda → P = 400 Pa.\nÖrnek 2: 2 m derinlikte su (ρ=1000, g=10) → P = 20.000 Pa.\nÖrnek 3: 0,01 m³ suya batırılan cisim → F_k = 1000 × 10 × 0,01 = 100 N.",
            "• Sıvı basıncı kütleye değil derinliğe bağlıdır.\n• Kaldırma kuvveti yer değiştirdiği sıvının ağırlığına eşittir.\n• Basınç alanla ters orantılıdır.",
            "• Basınçta alanı toplamak yerine bölmek.\n• Sıvı basıncında kütleyi kullanmak.\n• Kaldırma kuvvetini cismin ağırlığı sanmak.",
            "0,2 m² alana 600 N kuvvet uygulanırsa basınç kaç Pa olur?", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("0,04 m² alana 200 N kuvvet uygulanan yüzeydeki basınç kaç Pa'dır?", "500", "2000", "5000", "8000", "C", "P = F/A = 200 / 0,04 = 5000 Pa."),
                Q("Aynı derinlikte tuzlu su ile tatlı su için basınç nasıl değişir?", "Tuzlu suda daha azdır", "Tuzlu suda daha çoktur", "Eştir", "Öz kütleye bağlı değildir", "B", "P = ρgh; tuzlu suyun öz kütlesi büyük olduğundan basınç artar."),
                Q("Yer değiştirdiği sıvının ağırlığı kadar yukarı kuvvet veren yasa hangisidir?", "Pascal", "Archimedes", "Newton", "Ohm", "B", "Archimedes yasası: F_k = ρ·g·V.")
            ],
            [
                E("Bıçak neden keskin oldukça daha iyi keser?", "Basınç ile alanı ilişkilendirin.", "Aynı kuvvet daha küçük alanda uygulanınca basınç artar.", "P = F/A; A küçüldükçe P büyür."),
                E("Hacmi 0,005 m³ olan bir cismin suya tamamen batırıldığında aldığı kaldırma kuvvetini bulunuz.", "ρ_su = 1000 kg/m³, g = 10.", "50 N", "F_k = 1000 × 10 × 0,005 = 50 N.")
            ]),

        Topic("tyt-fiz-06", "tyt-fizik", "Elektrik ve Manyetizma",
            "Elektrik akımı, direnç, Ohm yasası, manyetizma ve mıknatısların özellikleri.",
            "Ohm yasasıyla akım/gerilim/direnç ilişkisini kurar, temel mıknatıs olaylarını açıklarsın.",
            "Basınç ve Kaldırma Kuvveti.",
            "Elektrik akımı I = Q/t (birim Amper), gerilim V = W/q (Volt), direnç V = I·R ile Ohm yasasında birleşir: V = I·R. Seri bağlantıda dirençler toplanır, paralelde tersleri toplanır; seri devrede akım eşit, gerilim paylaşılır.\n\nMıknatısın kutupları (kuzey-güney) zıt kutuplar çeker, aynı kutuplar iter. Yer manyetizması pusulanın kuzeyi gösterir. İletken tel manyetik alan oluşturur (elektromıknatıs ilkesi); alan gücü akımla artar.\n\nMıknatıslarda manyetik alan çizgileri kuzey kutbundan çıkıp güney kutbundan girer; manyetik alanla manyetik alan çizgileri birbirini iter.",
            "Örnek 1: 12 V, 4 Ω → I = 3 A.\nÖrnek 2: Seri 2Ω + 3Ω → R = 5 Ω.\nÖrnek 3: Manyetik alan çizgisi kuzeyden güneye gider.",
            "• Ohm yasasında birimler: V = A × Ω.\n• Seri dirençler toplanır, paralelde tersleri.\n• Mıknatıs alan çizgileri kapalı eğrilerdir.",
            "• Akımı gerilimle karıştırmak.\n• Paralel dirençte toplamayı tersine yapmak.",
            "6 V gerilim uygulanan 3 Ω'lık teldeki akım kaç Amper'dir?", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("10 V gerilim, 5 Ω dirençli devrede akım kaç Amper'dir?", "0,5", "2", "5", "50", "B", "I = V/R = 10/5 = 2 A."),
                Q("2 Ω ve 3 Ω dirençlerin seri bağlı hâlinde toplam direnç kaçtır?", "1", "2,5", "5", "6", "C", "Seri: R = 2 + 3 = 5 Ω."),
                Q("Mıknatıslarla ilgili hangisi doğrudur?", "Aynı kutuplar çeker", "Zıt kutuplar iter", "Zıt kutuplar çeker", "Alan çizgileri kesintisizdir ama yönü yoktur", "C", "Zıt kutuplar çeker; aynı kutuplar iter.")
            ],
            [
                E("8 Ω'lık bir dirençten geçen akım 0,5 A ise gerilim kaç voltur?", "V = I·R.", "4 V", "0,5 × 8 = 4 V."),
                E("Seri bağlı 4 Ω ve 12 Ω dirençlerin toplamını ve paralel eşdeğerini bulunuz.", "Seri topla, paralelde tersleri topla.", "Seri 16 Ω; paralel 3 Ω", "Seri: 16; paralel: 1/(1/4+1/12) = 3 Ω.")
            ]),

        Topic("tyt-fiz-07", "tyt-fizik", "Dalga Hareketleri",
            "Dalga türleri, periyot-frekans-dalga boyu ilişkisi ve ses dalgalarının özellikleri.",
            "v = λ·f ve T = 1/f ile dalga sorularını çözersin.",
            "Elektrik ve Manyetizma.",
            "Dalgalar enerji taşır, madde taşımaz. Boyuna dalgalarda titreşim yayılma yönüyle aynı, enine dalgalarda dikttir (ışık eninedir, ses boyunadır).\n\nİlişkiler: v = λ·f (hız = dalga boyu × frekans), T = 1/f (periyot), v = λ/T. Sesin hızı ortama bağlıdır: havada 340 m/s (yaklaşık), suda daha hızlıdır; boşlukta yayılmaz.\n\nSesin periyodu kısaldıkça (frekans arttıkça) tizleşir, genliği arttıkça şiddetlenir. Frekansı 20 Hz altı (infrasound) ve 20.000 Hz üstü (ultrasound) insan kulağı duymaz.",
            "Örnek 1: 170 Hz ses, havada → λ = 340/170 = 2 m.\nÖrnek 2: f = 50 Hz → T = 0,02 s.\nÖrnek 3: Gölgede kalan cisim, dalga engeli aşabildiğinden yayılma gösterir.",
            "• Frekans ile periyot ters orantılıdır.\n• Ses hızı ortama bağlıdır, frekana değil.\n• Dalga boyu ile genlik aynı şey değildir.",
            "• Frekansı periyot sanmak (T = 1/f tersi).\n• Sesin boşlukta yayıldığını düşünmek.",
            "200 Hz frekanslı bir dalganın periyotunu bulunuz.", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Frekansı 50 Hz olan dalganın periyodu kaç saniyedir?", "0,02", "0,2", "5", "50", "A", "T = 1/f = 1/50 = 0,02 s."),
                Q("Hızı 340 m/s olan sesin 170 Hz'teki dalga boyu kaç metredir?", "0,5", "2", "170", "340", "B", "λ = v/f = 340/170 = 2 m."),
                Q("Ses dalgaları için hangisi doğrudur?", "Boşlukta yayılır", "Enine dalgadır", "Boyuna dalgadır", "Hızı frekansla değişir", "C", "Ses madde ortamında boyuna yayılır; boşlukta yayılmaz.")
            ],
            [
                E("Bir dalganın dalga boyu 4 m, hızı 20 m/s ise frekansını bulunuz.", "f = v/λ.", "5 Hz", "20/4 = 5 Hz."),
                E("İnfrasound ile ultrasound'u frekans aralıklarıyla ayırınız.", "20 Hz sınırını düşünün.", "İnfrasound < 20 Hz, ultrasound > 20.000 Hz; insan kulağı 20-20.000 Hz aralığını duyar.", "Kulağın işitme sınırı aralığının altı ve üstüdür.")
            ]),

        Topic("tyt-fiz-08", "tyt-fizik", "Optik",
            "Işığın düz yayılması, yansıma, kırılma, gölge ve merceklerin temel özellikleri.",
            "Yansıma/kırılma yasalarını uygular, düz ve çukur merceğin görüntü özelliklerini belirlersin.",
            "Dalga Hareketleri.",
            "Işık düz yayılır; gölgenin oluşumunu açıklar. Yansımada gelme açısı = yansıma açısı. Kırılmada ışık bir ortamdan diğerine geçerken yön değiştirir: suda daha yavaş, havaya girince kırılma normalinden uzaklaşır (kalın ortamdan inceye geçerken normalden uzaklaşır).\n\nDüz mercek odak noktasında gelen ışıkları birleştirir (odak uzaklığı f), görüntü her zaman gerçek ve ters olur (kamera, göz). Çukur mercek ışığı yayar, görüntü sanal ve düz olabilir (büyüteç).\n\nRefraktör (ışık hızını değiştiren ortam) kavramı: ışık hızı ortama göre değişir, frekansı sabit kalır.",
            "Örnek 1: Ayna önünde 40° ile gelen ışık 40° ile yansır.\nÖrnek 2: Çukur mercekte cisim odak noktasının dışındaysa görüntü ters ve küçüktür.\nÖrnek 3: Gölge, ışığın düz yayılmasıyla oluşur.",
            "• Yansımada açılar normalden ölçülür.\n• Düz mercek görüntüyü ters verir; çukur mercek sanal.\n• Kırılmada ışık hızı değişir, frekans sabit kalır.",
            "• Açıyı yüzeyden ölçmek (normalden ölçülür).\n• Düz merceği çukurla karıştırmak.",
            "Yüzeye 30° ile gelen ışığın yansıma açısını bulunuz.", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Bir aynaya normalden 25° ile gelen ışığın yansıma açısı kaç derecedir?", "25°", "50°", "65°", "125°", "A", "Gelme = yansıma açısı: 25°."),
                Q("Düz mercekle oluşturulan görüntü için hangisi doğrudur?", "Her zaman sanal ve diktir", "Gerçek ve ters olabilir", "Her zaman küçük olur", "Odak noktasında oluşur", "B", "Düz mercek, odak dışındaki cisimler için gerçek ve ters görüntü verir."),
                Q("Işığın sudan havaya çıkarken kırılması nasıl olur?", "Normalden uzaklaşır", "Normalden yaklaşır", "Yön değiştirmez", "Yansır", "A", "Kalın ortamdan inceye geçerken normalden uzaklaşır.")
            ],
            [
                E("Gölgenin oluşumunu optik olayla açıklayınız.", "Işığın yayılma yönünü düşünün.", "Işık düz yayıldığından opak cismin arkasında ışık ulaşmaz; gölge oluşur.", "Düz yayılma + opaklık = gölge."),
                E("F = 10 cm olan düz mercekte 20 cm ötedeki cismin görüntüsü nasıl oluşur?", "2f kuralı: 20 cm = 2f sınırında.", "Gerçek, ters ve boyutu eşittir (2f'de görüntü boyutu eşittir).", "cisim > f: gerçek; cisim = 2f: ters ve eşit boyutlu.")
            ]),

        // ---------------- TYT KİMYA ----------------
        Topic("tyt-kim-01", "tyt-kimya", "Atom ve Periyodik Sistem",
            "Atom altı parçacıklar, izotop, katman dizilimi ve periyodik tablo grupları.",
            "Proton/nötron/elektron sayılarını bulursun; katman dizilimiyle periyot ve grup belirlersin.",
            "Temel dört işlem.",
            "Nötr bir atomda proton sayısı = elektron sayısıdır. Kütle numarası = proton + nötron sayısıdır. İlk 20 elementte katman sayısı periyodu, son katmandaki değerlik elektron sayısı (Helyum hariç) A grubu numarasını verir.",
            "Örnek: ₁₁Na → 2) 8) 1) → 3. periyot 1A grubu (metal).",
            "• Proton sayısı elementin kimliğini belirler.\n• ₂He son katmanında 2 elektron olmasına rağmen soygazdır (8A).",
            "• Helyumu 2A grubu sanmak.\n• Katyon oluşurken proton sayısının değiştiğini sanmak (elektron verilir).",
            "₁₇Cl elementinin periyodik sistemdeki yerini bulunuz.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Proton sayısı 12, nötron sayısı 12 olan atomun kütle numarası kaçtır?", "12", "24", "36", "0", "B", "Kütle numarası = proton + nötron = 24."),
                Q("Katman dizilimi 2) 8) 6) olan nötr element hangi gruptadır?", "2A", "4A", "6A", "8A", "C", "Son katmandaki 6 elektron nedeniyle 6A grubudur."),
                Q("Aynı elementin farklı nötron sayılı atomlarına ne ad verilir?", "İzoton", "İzobar", "İzotop", "Allotrop", "C", "Protonları aynı, nötronları farklı atomlar izotoptur.")
            ],
            [
                E("₁₃Al elementinin katman dizilimini ve periyot/grubunu yazınız.", "2) 8) 3).", "3. periyot 3A", "3 katman = 3. periyot, 3 değerlik elektronu = 3A."),
                E("Nötr X atomu 2 elektron verirse yükü ne olur?", "Elektron eksi yüklüdür.", "+2", "2 elektron verilince +2 yüklü katyon olur.")
            ]),

        Topic("tyt-kim-02", "tyt-kimya", "Kimyasal Türler Arası Etkileşimler",
            "İyonik bağ, kovalent bağ ve zayıf etkileşimler (Hidrojen bağı, Van der Waals).",
            "Metal-ametal ile ametal-ametal bağlarını ayırırsın; polar/apolar yapıyı tanırsın.",
            "Atom ve periyodik sistem.",
            "Güçlü etkileşimler (kimyasal bağlar) iyonik, kovalent ve metalik bağdır. Metal + ametal elektron alışverişiyle iyonik bağ, ametal + ametal elektron ortaklaşmasıyla kovalent bağ kurar. H atomunun F, O, N atomlarından birine doğrudan bağlı olduğu moleküller arasında hidrojen bağı görülür.",
            "Örnek: NaCl iyonik, H₂O polar kovalenttir ve molekülleri arasında hidrojen bağı vardır.",
            "• Aynı ametal atomları arası bağ apolar kovalenttir (O₂, N₂).\n• Zayıf etkileşimler fiziksel hâl değişimlerinde kopar.",
            "• HCl içinde hidrojen bağı olduğunu sanmak (Cl, F-O-N grubunda değildir).",
            "CO₂ ve NH₃ bileşiklerinin bağ türünü belirleyiniz.", 2, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Metal ve ametal atomları arasında elektron alışverişiyle hangi bağ oluşur?", "Kovalent", "İyonik", "Hidrojen", "Metalik", "B", "Elektron alışverişi iyonik bağ oluşturur."),
                Q("Aşağıdakilerden hangisinde moleküller arası hidrojen bağı vardır?", "CH₄", "HCl", "H₂O", "CO₂", "C", "H, O'ya doğrudan bağlı olduğu için H₂O molekülleri arası hidrojen bağı içerir."),
                Q("Ametaller arasında elektron ortaklaşmasıyla kurulan bağ hangisidir?", "İyonik bağ", "Kovalent bağ", "Dipol-dipol", "London", "B", "Ortaklaşa elektron kullanımı kovalent bağdır.")
            ],
            [
                E("MgO bileşiğindeki güçlü etkileşim türü nedir?", "Mg metal, O ametal.", "İyonik bağ", "Metal-ametal elektron alışverişi."),
                E("Hidrojen bağı için H hangi üç atomdan birine bağlı olmalıdır?", "FON kuralı.", "F, O veya N", "Flor, Oksijen veya Azot.")
            ]),

        Topic("tyt-kim-03", "tyt-kimya", "Maddenin Hâlleri",
            "Katı, sıvı, gaz, plazma; buhar basıncı, kaynama noktası ve viskozite.",
            "Hâl değişimlerini ve kaynama noktası-buhar basıncı ilişkisini açıklarsın.",
            "Kimyasal türler arası etkileşimler.",
            "Moleküller arası çekim kuvveti arttıkça sıvının viskozitesi ve kaynama noktası artar, aynı sıcaklıkta buhar basıncı azalır. Kaynama, sıvının buhar basıncının dış basınca eşit olduğu anda başlar.",
            "Örnek: Dağ tepesinde dış basınç düşük olduğundan su 100°C'nin altında kaynar.",
            "• Buharlaşma her sıcaklıkta yüzeyde, kaynama belirli sıcaklıkta sıvının her yerinde olur.\n• Sıcaklık arttıkça sıvının viskozitesi azalır.",
            "• Kaynama sırasında saf sıvının sıcaklığının artmaya devam ettiğini sanmak.",
            "Aynı sıcaklıkta gliserin sudan daha akışkan değilse hangisinin viskozitesi büyüktür?", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sıvıların akmaya karşı gösterdiği dirence ne ad verilir?", "Özkütle", "Viskozite", "Buhar basıncı", "Esneklik", "B", "Akmaya karşı direnç viskozitedir."),
                Q("Dış basınç azaldığında saf bir sıvının kaynama noktası nasıl değişir?", "Artar", "Azalır", "Değişmez", "Sıfır olur", "B", "Daha düşük buhar basıncı yeterli olacağından kaynama noktası düşer."),
                Q("Buharlaşma için hangisi doğrudur?", "Sadece 100°C'de olur", "Sıvının yüzeyinde her sıcaklıkta gerçekleşir", "Dış basınca hiç bağlı değildir", "Kimyasal değişimdir", "B", "Buharlaşma her sıcaklıkta sıvı yüzeyinde gerçekleşir.")
            ],
            [
                E("Katıdan doğrudan gaza geçişe ne ad verilir?", "Örn. naftalin.", "Süblimleşme", "Sıvı faza uğramadan gaza geçiş."),
                E("Moleküller arası çekim kuvveti büyük olan sıvının kaynama noktası nasıl olur?", "Daha fazla enerji gerekir.", "Yüksek olur", "Bağları koparmak için yüksek sıcaklık gerekir.")
            ]),

        Topic("tyt-kim-04", "tyt-kimya", "Kimyasal Denklemler ve Tepkime Türleri",
            "Denklem denkleştirme, tepkime türleri ve basit stokiyometrik oranlar.",
            "Kimyasal denklemi denkleştirir, tepkime türlerini ayırt edersin.",
            "Maddenin Hâlleri.",
            "Kimyasal denklemde atom sayısı korunur; önce metal, sonra oksijen, en sonda hidrojen denkleştirilir (HOCIO kuralı: hidrojen, oksijen, klor, iyonlar, diğerleri). Denklemde katsayılar mol oranını verir.\n\nTepkime türleri: birleşme (A + B → AB), ayrışma (AB → A + B), yer değiştirme (A + BC → AC + B), oksidasyon-redüksiyon (elektron alışverişi). Sönmeme tepkimesi (asit + metal karbonat → tuz + su + karbondioksit) tipik bir ayrışma/yer değiştirme örneğidir.\n\nDenklemdeki katsayılar aynı zamanda kütle oranını da verir; mol oranı = katsayı oranı.",
            "Örnek 1: 2H₂ + O₂ → 2H₂O (2 mol H₂, 1 mol O₂ ile 2 mol H₂O).\nÖrnek 2: Fe + CuSO₄ → FeSO₄ + Cu (yer değiştirme).\nÖrnek 3: CaCO₃ → CaO + CO₂ (ayrışma, ısı ile).",
            "• Denklemde atom sayısı iki tarafta eşittir.\n• Katsayılar mol oranını gösterir; alt indirgenler korunur.\n • Tepkime öncesi kütlen toplamı tepkime sonrası eşittir.",
            "• Denklemi denkleştirirken alt indirgenleri değiştirmek.\n• Katsayıları mol ile karıştırmak (H₂O'daki 2, H atomu sayısıdır, katsayı değil).",
            "4 g hidrojen, 32 g oksijenle tam tepkime verirse kaç gram su oluşur?", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("2H₂ + O₂ → 2H₂O denkleminde H₂ ile O₂ mol oranı kaçtır?", "1:1", "2:1", "1:2", "4:1", "B", "Katsayılar 2 ve 1 → oran 2:1."),
                Q("Aşağıdakilerden hangisi yer değiştirme tepkimesidir?", "2H₂ + O₂ → 2H₂O", "CaCO₃ → CaO + CO₂", "Fe + CuSO₄ → FeSO₄ + Cu", "H₂O → H₂ + O₂", "C", "Serbest metal, tuzdaki metali yerinden iter."),
                Q("CaCO₃ kireçtaşının ısıtılması hangi tepkime türüdür?", "Birleşme", "Ayrışma", "Yer değiştirme", "Nötrleşme", "B", "Tek madde iki ürüne ayrılır.")
            ],
            [
                E("Aşağıdaki denklemi denkleştiriniz: __Fe + __O₂ → __Fe₃O₄", "Önce Fe, sonra O.", "3Fe + 2O₂ → Fe₃O₄", "Fe sayısı3, O sayısı 4 → 2 O₂ ile dört oksijen sağlanır."),
                E("Nötrleşme tepkimesinin tipik örnek kalıbını yazınız.", "Asit + baz.", "Asit + baz → tuz + su (ör. HCl + NaOH → NaCl + H₂O).", "İyon alışverişiyle su ve tuz oluşur.")
            ]),

        Topic("tyt-kim-05", "tyt-kimya", "Karışımlar ve Derişim",
            "Homojen/karma karışımlar, saf maddeler ve kütle-hacimce derişim hesapları.",
            "Karışımları ayırır, derişim hesaplarını çözümlersin.",
            "Kimyasal Denklemler ve Tepkime Türleri.",
            "Saf madde tek cinsten atom/molekülden oluşur (altın, su). Karışım iki veya daha fazla maddenin kimyasal değişim olmadan birleşimidir. Homojen karışım (çözelti) her yerde aynıdır (tuzlu su); karmejen her yerde farklıdır (salata).\n\nAyrılma yöntemleri: eleme (katı-katı), damıtma (sıvı-sıvı, kaynama farkı), manyetik ayırma (manyetik olmayan), süzme (katı-sıvı), kromatografya (renkli bileşenler).\n\nKütlece derişim = (çözünen kütlesi / çözelti kütlesi) × 100. Hacimce derişim = (çözünen hacmi / çözelti hacmi) × 100. Çözelti hazırlarken kütle korunur: 10 g tuz + 90 g su = 100 g %10 çözelti.",
            "Örnek 1: 10 g tuz, 90 g suda → %10 kütlece derişim.\nÖrnek 2: Hava homojen karışımdır; yağ ile suyun karışımı karmejen örnektir.\nÖrnek 3: Manyetik demir tozunu kumdan ayırma: mıknatıs.",
            "• Derişim paydası çözeltinin kütlesidir (çözünen + çözücü).\n• Homojen karışım her noktasında aynı örnektir.\n• Ayrılma yöntemi maddenin fiziksel özelliğine göre seçilir.",
            "• Paydada yalnızca çözücüyü almak.\n• Karışımı saf madde sanmak.",
            "50 g suda 10 g şeker eritilirse çözeltinin kütlece derişimi kaçtır?", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("10 g tuz, 90 g suda eritilirse çözeltinin kütlece derişimi kaçtır?", "%5", "%10", "%11", "%90", "B", "(10 / 100) × 100 = %10."),
                Q("Aşağıdakilerden hangisi karmejen karışımdır?", "Tuzlu su", "Hava", "Çelik alaşımı", "Salata", "D", "Her noktasında farklı görünür ve fazlara ayrılabilir."),
                Q("Sıvı-sıvı karışımların ayrılmasında en sık kullanılan yöntem hangisidir?", "Eleme", "Damıtma", "Manyetik ayırma", "Süzme", "B", "Kaynama noktası farkı damıtmada kullanılır.")
            ],
            [
                E("40 g suda 10 g şeker eritilirse derişimi bulunuz.", "Çözelti kütlesi = 40 + 10.", "%20", "(10/50) × 100 = %20."),
                E("Damıtma yöntemini hangi karışıma uygularsınız ve neden?", "Kaynama noktasını düşünün.", "Sıvı-sıvı karışıma; kaynama noktaları farklı olduğundan buharlaştırıp soğutulur.", "Örn. su + alkol karışımı.")
            ]),

        Topic("tyt-kim-06", "tyt-kimya", "Asitler, Bazlar ve Tuzlar",
            "Asit/baz özellikleri, pH ölçeği, nötrleşme ve günlük hayattaki örnekleri.",
            "Asit-baz özelliklerini, pH değerini ve nötrleşmeyi açıklarsın.",
            "Karışımlar ve Derişim.",
            "Asitler mavi turnusolu kırmızıya çevirir, tadı ekşidir, metallerle hidrojen gazı verir. Bazlar kırmızıyı maviye çevirir, sabunludur, yağları çözer. İkisi de pH ölçerle ölçülen asitlik/bazlık derecesi verir.\n\npH = -log[H⁺]; pH < 7 asidik, = 7 nötr, > 7 baziktir. Güçlü asitler tam iyonlaşır (HCl), zayıflar kısmen (sirke asetiği). Nötrleşme: asit + baz → tuz + su; çıkan tuz nötr olabilir (NaCl) veya hidrolizle asidik/bazik olabilir.\n\nGünlük hayat: limon (sitrik asit), süt (laktik asit), diş macunu (bikarbonat), amonyaklı temizlik (baz).",
            "Örnek 1: pH 3 çözelti [H⁺] = 10⁻³ M'dir.\nÖrnek 2: HCl + NaOH → NaCl + H₂O.\nÖrnek 3: Muz ekşidir çünkü organik asit içerir.",
            "• pH 7 nötrün noktası, 0'a yakın güçlü asit, 14'e yakın güçlü baz.\n• Nötrleşmede asit ve baz eşit molda birleşir.\n• Asit metalin üzerinde hidrojen kabarcığı verir (metal reaktif olmalı).",
            "• pH'ı asit/baz miktarıyla karıştırmak (derişim de etkiler ama pH ölçütü iyon derişimidir).\n• Nötrleşmede tuzun asidik/bazik olduğunu unutmak.",
            "pH değeri 4 olan bir çözelti için hangisi doğrudur?", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("pH değeri 4 olan çözelti için hangisi doğrudur?", "Nötrdür", "Asidiktir", "Baziktir", "Tuz çözeltilerinin tümü pH 7'dir", "B", "pH < 7 asidiktir."),
                Q("Aşağıdakilerden hangisi baz örneğidir?", "Sirke", "Limon suyu", "Amonyak", "Karbonik asit", "C", "Amonyak (NH₃) baziktir; mavi turnusolu kırmızıya çevirir."),
                Q("HCl + NaOH tepkimesinin ürünleri nelerdir?", "H₂ + NaClO", "NaCl + H₂O", "NaH + ClOH", "H₂O + Cl₂", "B", "Nötrleşme: tuz (NaCl) ve su oluşur.")
            ],
            [
                E("Asitlerin metal üzerindeki ortak özelliğini yazınız.", "Hidrojen düşünün.", "Hidrojen gazı kabarcıkları verirler (aktif metallerde).", "Örn. Zn + 2HCl → ZnCl₂ + H₂."),
                E("pH 9 ve pH 12 çözeltilerinden hangisi daha güçlü bazdır?", "pH arttıkça bazlık artar.", "pH 12", "Bazlık [OH⁻] ile artar; pH 12 daha baziktir.")
            ]),

        Topic("tyt-kim-07", "tyt-kimya", "Doğal Kaynaklar ve Çevre Kimyası",
            "Hava kirliliği, asit yağmuru, sera etkisi, ozon tabakası ve su kirliliği.",
            "Çevre sorunlarının kimyasal nedenlerini ve sonuçlarını açıklarsın.",
            "Asitler, Bazlar ve Tuzlar.",
            "Hava kirleticileri: SO₂ ve NOₓ asit yağmuru oluşturur (H₂SO₄, HNO₃), binaları ve ormanları aşındırır. CO ve VOC'ler insan sağlığını etkiler. Asit yağmuru pH'sı normal yağmurdan (5,6) düşüktür.\n\nSera etkisi: CO₂, CH₄ ve su buharı ısıyı hapseder; fosil yakıt yakımı artışıyla güçlenir, küresel ısınmaya yol açar. Ozon (O₃) tabakası UV'yi tutar; CFC'ler ozonu parçalar (ozon delinmesi).\n\nSu kirliliği: deterjanlardaki fosfatlar ötrofikasyona (alg patlaması) yol açar; ağır metaller biyobirikim yapar. Çözümler: arıtma, yenilenebilir enerji, azaltma- yeniden kullanım-geri dönüşüm.",
            "Örnek 1: SO₂ + H₂O → H₂SO₃ (asit yağmuru kaynağı).\nÖrnek 2: CO₂ artışı sera etkisini güçlendirir.\nÖrnek 3: CFC'ler ozon molekülünü parçalar.",
            "• Asit yağmuru SO₂/NOₓ kaynaklıdır, kirletici gazların kendisi değil.\n• Sera etkisi doğal olarak vardır; sorun dengenin bozulmasıdır.",
            "• Ozon delinmesi ile sera etkisini karıştırmak.\n• Asit yağmurunu yalnızca asit sıvısı sanmak (gazların suyla reaksiyonu sonucudur).",
            "Asit yağmurunun oluşumunda rol oynayan iki gazı yazınız.", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Asit yağmurunun oluşumuna neden olan gazlar hangileridir?", "CO₂ ve O₂", "SO₂ ve NOₓ", "CH₄ ve N₂", "H₂ ve He", "B", "Kükürt ve azot oksitleri suyla birleşip asit oluşturur."),
                Q("Ozon tabakasını incelten madde hangisidir?", "Karbon dioksit", "Amonyak", "CFC'ler", "Oksijen", "C", "Kloroflorokarbonlar ozonu parçalar."),
                Q("Sera etkisinin güçlenmesiyle beklenen sonuç nedir?", "Küresel ısınma", "Ozon delinmesi", "Asit yağmuru", "Su kirliliği", "A", "Isının hapsedilmesi sıcaklık artışına yol açar.")
            ],
            [
                E("Ötrofikasyonun nedir ve neden olur?", "Fosfat/azot düşünün.", "Suyun besin maddesi zenginleşip alg patlaması yaşaması; fosfatlı atıklardan.", "Algler oksijeni tüketir, canlılar ölür."),
                E("Asit yağmuruna karşı alınabilecek iki önlemi yazınız.", "Kaynak ve teknoloji.", "Fosil yakıt kullanımını azaltmak, baca gazı arıtımı (desülfürizasyon).", "Kaynağında SO₂/NOₓ tutulması etkilidir.")
            ]),

        Topic("tyt-kim-08", "tyt-kimya", "Kimya Bilimi ve Laboratuvar Güvenliği",
            "Kimyasal simgeler, laboratuvar ölçü aletleri, güvenlik kuralları ve atık yönetimi.",
            "Simge/denklem okur, ölçme aletini doğru kullanır, güvenlik kurallarını uygularsın.",
            "Doğal Kaynaklar ve Çevre Kimyası.",
            "Kimyasal simge: element simgeleri Latincedir (Na = natrium, K = kalium); alt indirgen altta yazılır (CO₂, H₂O). Mol, 6,02×10²³ parçacık (Avogadro sayısı) demektir ve kütle-atom sayısı köprüsüdür.\n\nÖlçme aletleri: dereceli silindir (hacim, ±0,1 mL), beher (karıştırma, ısıtmaya uygun değil), balon oranı (derinlikli ölçüm), terazi (kütle), pipet (hassas hacim). Okumada göz seviyesi alınır; menisküsün alt kenarı okunur.\n\nGüvenlik: gözlük + önlük zorunlu, koklanacak madde avuçla üflenir, bilinmeyen madde tadılmaz, asit suya değil su aside eklenir (ısınma), atıklar ayrılır (organik/asidik/kimyasal), olay anında duş-göz yıkama kullanılır.",
            "Örnek 1: 0,1 M çözelti hazırlarken mol = derişim × hacim (L).\nÖrnek 2: Asit eklerken su asidin içine eklenir; tersi sıçramaya neden olur.\nÖrnek 3: Menisküs altından okunur.",
            "• Sıvı ölçümünde menisküs alt kenarı okunur.\n• Asit-su sırası güvenlik kuralıdır (ısı açığa çıkar).\n• Mol kavramı parçacık sayısını ifade eder.",
            "• Aleti okurken göz hizasını kaçırmak (gözlem hatası).\n• Asidi suya değil suyu aside eklemek.",
            "Dereceli silindirde sıvı okumada hangi nokta alınır?", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Dereceli silindirden hacim okurken hangi nokta alınır?", "Sıvının üst yüzeyi", "Sıvının alt yüzeyi (menisküs alt kenarı)", "Silindirin dibi", "Sıvının ortası", "B", "Çukur menisküste alt kenar okunur."),
                Q("Sulu bir asit hazırlanırken doğru sıra nedir?", "Su aside eklenir", "Asit suya eklenir", "Önemli değildir", "İkisi aynı anda eklenir", "B", "Isı açığa çıktığından suya az miktarda asit eklenir; kural: asit suya."),
                Q("1 mol maddedeki parçacık sayısı kaçtır?", "3,14×10⁸", "6,02×10²³", "1,6×10⁻¹⁹", "9,8×10²", "B", "Avogadro sayısı: 6,02×10²³.")
            ],
            [
                E("Laboratuvar önlüğü ve gözlüğünün amacını yazınız.", "Güvenlik.", "Sıçramalara ve buhar temasına karşı koruma sağlar.", "Özellikle asit-baz işlemlerinde zorunludur."),
                E("0,5 litre 2 M çözeltideki çözünen maddenin molünü bulunuz.", "n = M × V.", "1 mol", "2 × 0,5 = 1 mol.")
            ]),

        // ---------------- TYT BİYOLOJİ ----------------
        Topic("tyt-bio-01", "tyt-biyoloji", "Yaşam Bilimi Biyoloji ve Temel Bileşenler",
            "Canlıların ortak özellikleri, inorganik ve organik bileşikler (karbonhidrat, yağ, protein, enzim).",
            "Canlılık özelliklerini sayarsın; organik besinlerin yapı taşlarını ve enzim etkisini açıklarsın.",
            "Temel fen bilgisi.",
            "Canlılar hücresel yapı, metabolizma, homeostazi, üreme ve adaptasyon gibi ortak özellikler taşır. Karbonhidratların yapı taşı monosakkarit, proteinlerin amino asit, trigliseritlerin yağ asidi + gliseroldür. Enzimler aktivasyon enerjisini düşüren biyolojik katalizörlerdir.",
            "Örnek: Yüksek sıcaklık enzimlerin protein yapısını bozar (denatürasyon).",
            "• İnorganik bileşikler (su, mineraller) enerji vermez, düzenleyicidir.\n• Enzimler tepkimeden değişmeden çıkar ve tekrar kullanılır.",
            "• Enzimlerin tepkimeyi başlattığını sanmak (başlatmaz, hızlandırır).\n• Minerallerin enerji verdiğini sanmak.",
            "Karbonhidrat, protein ve yağların sindirim sonu yapı taşlarını eşleştiriniz.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Proteinlerin yapı taşı aşağıdakilerden hangisidir?", "Glikoz", "Amino asit", "Yağ asidi", "Nükleotit", "B", "Proteinler amino asitlerin peptit bağıyla birleşmesinden oluşur."),
                Q("Aşağıdakilerden hangisi enerji verici değildir?", "Glikoz", "Yağ asidi", "Vitamin", "Amino asit", "C", "Vitamin ve mineraller enerji vermez, düzenleyicidir."),
                Q("Enzimler kimyasal tepkimeleri nasıl hızlandırır?", "Sıcaklığı artırarak", "Aktivasyon enerjisini düşürerek", "Tepkimede harcanarak", "pH'ı sıfırlayarak", "B", "Katalizör olarak eşik (aktivasyon) enerjisini düşürürler.")
            ],
            [
                E("İç dengenin korunmasına biyolojide ne ad verilir?", "Sabit iç ortam.", "Homeostazi", "Vücut sıcaklığı ve pH dengesi buna örnektir."),
                E("DNA ve RNA'nın yapı birimi nedir?", "Şeker + baz + fosfat.", "Nükleotit", "Nükleik asitler nükleotitlerden oluşur.")
            ]),

        Topic("tyt-bio-02", "tyt-biyoloji", "Hücre Yapısı ve Organeller",
            "Prokaryot-ökaryot farkı, hücre zarı geçişleri ve organel görevleri.",
            "Zardan madde geçişlerini (difüzyon/ozmoz/aktif taşıma) ve temel organelleri ayırırsın.",
            "Temel bileşenler.",
            "Prokaryotlarda zarlı organel ve çekirdek zarı yoktur (bakteri/arkeler); tüm canlılarda ribozom ortaktır. Küçük maddelerin çok yoğundan az yoğuna geçişi pasif taşımadır (ATP harcanmaz); azdan çoğa geçiş aktif taşımadır (ATP harcanır).",
            "Örnek: Mitokondri ATP üretir; kloroplast fotosentez yapar; ribozom protein sentezler.",
            "• Aktif taşıma yalnızca canlı hücrelerde gerçekleşir.\n• Bitki hücresinde hücre duvarı, hayvan hücresinde sentrozom bulunur.",
            "• Ozmozda ATP harcandığını sanmak.\n• Prokaryotlarda ribozom olmadığını sanmak.",
            "ATP harcanan ve harcanmayan madde geçişi örnekleri yazınız.", 2, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Prokaryot ve ökaryot tüm hücrelerde ortak bulunan organel hangisidir?", "Mitokondri", "Ribozom", "Golgi", "Lizozom", "B", "Protein sentezi için tüm hücrelerde ribozom vardır."),
                Q("Az yoğun ortamdan çok yoğun ortama madde geçişi hangisidir?", "Difüzyon", "Ozmoz", "Aktif taşıma", "Diyaliz", "C", "Yoğunluk farkına karşı geçiş aktif taşımadır ve ATP gerektirir."),
                Q("Hücre içi sindirimden sorumlu organel hangisidir?", "Lizozom", "Ribozom", "Sentrozom", "Kofullar", "A", "Lizozom sindirim enzimleri taşır.")
            ],
            [
                E("Suyun seçici geçirgen zardan geçişine ne denir?", "Pasif su geçişi.", "Ozmoz", "Çok su → az su yönünde ATP'siz geçer."),
                E("Oksijenli solunumla ATP üreten organel hangisidir?", "Çift zarlı organel.", "Mitokondri", "Hücrenin enerji merkezidir.")
            ]),

        Topic("tyt-bio-03", "tyt-biyoloji", "Canlıların Sınıflandırılması",
            "Taksonomi basamakları, ikili adlandırma ve 6 âlem.",
            "Âlemden türe basamakları sıralarsın; ikili adlandırmada cins ve tür adını okursun.",
            "Hücre yapısı.",
            "Sınıflandırma basamakları büyükten küçüğe: Âlem – Şube – Sınıf – Takım – Aile – Cins – Tür ('Türkiye Cumhuriyeti Futbol Takımı Sahada Şut Attı' tersinden). Türden âleme gidildikçe çeşitlilik artar, ortak özellik azalır. İkili adlandırmada ilk kelime cins adı (büyük harf), ikincisi tanımlayıcı addır.",
            "Örnek: Felis leo (Aslan) ve Felis tigris (Kaplan) aynı cins (Felis) içindedir.",
            "• Aynı türden verimli döller oluşur.\n• Virüsler hücresel yapı göstermediğinden âlemler içinde yer almaz.",
            "• İkili adlandırmada ikinci kelimenin tek başına akrabalık gösterdiğini sanmak.",
            "Pinus nigra ve Pinus sylvestris türlerinin yakınlık nedenini açıklayınız.", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdaki sınıflandırma birimlerinden hangisinde ortak gen sayısı en fazladır?", "Âlem", "Şube", "Sınıf", "Tür", "D", "En küçük birim olan türde benzerlik ve ortak gen en fazladır."),
                Q("Canis lupus ve Canis familiaris için hangisi kesinlikle doğrudur?", "Aynı türdürler", "Aynı cins ve aynı üst basamaklardadırlar", "Hiç ortak özellikleri yoktur", "Bitkidirler", "B", "İlk kelime olan 'Canis' aynı cinste olduklarını gösterir."),
                Q("Aşağıdakilerden hangisi ökaryot tek hücrelileri de içeren âlemdir?", "Bakteriler", "Arkeler", "Protista", "Virüsler", "C", "Protista (amip, öglena, paramesyum) ökaryottur.")
            ],
            [
                E("Sınıflandırma basamaklarını küçükten büyüğe yazınız.", "Tür ile başla.", "Tür - Cins - Aile - Takım - Sınıf - Şube - Âlem", "Türden âleme kapsam büyür."),
                E("İki canlının aynı tür sayılması için temel koşul nedir?", "Çiftleşme ve nesil.", "Doğal ortamda çiftleşip verimli (kısır olmayan) döl verebilmeleri.", "At ve eşek aynı tür değildir çünkü katır kısırdır.")
            ]),

        Topic("tyt-bio-04", "tyt-biyoloji", "Hücre Bölünmeleri: Mitoz ve Mayoz",
            "Mitoz ve mayoz evreleri, sonuçları ve döllenmeyle ilişkisi.",
            "Bölünme evrelerini sıralar, mayozun kalıtımdaki rolünü açıklarsın.",
            "Hücre Yapısı ve Organeller.",
            "Mitoz, büyüme/onarım için eşit bölünmedir: 2n → 2n. Evreleri profaz-metafaz-anafaz-telofaz + sitokinez; metafazda kromozomlar ekvatora dizilir, anafazda kardeş kromozomlar ayrılır.\n\nMayoz, gamet üretimindedir: 2n → n. İki bölünme olur; birincisinde homolog kromozomlar ayrılır (bağımsızlık), ikincisinde kardeş kromozomlar ayrılır. Sonuç 4 haploit hücredir. Mayoz, kalıtımdaki çeşitliliğin kaynağıdır (crossing-over + bağımsız dağılım).\n\nDöllenme: iki haploit gamet birleşir → 2n zigot; böylece tür sayısı korunur. Mitoz ile mayoz arasındaki temel fark, homolog kromozomların birincisinde ayrılıp ayrılmamasıdır.",
            "Örnek 1: İnsanda somatik hücre 46 kromozomludur (2n); gamet 23 (n).\nÖrnek 2: Mitoz sonucu iki hücre de ana hücreyle aynıdır.\nÖrnek 3: Mayoz sonucu 4 hücre, genetik olarak farklıdır.",
            "• Mitozda kardeş kromozomlar, mayoz-1'de homologlar ayrılır.\n• Mayoz sonucu 4, mitoz sonucu 2 hücre oluşur.\n• Döllenme mayozla eşitlenecek sayıyı geri kazandırır.",
            "• Mitoz ile mayozun evre adlarını karıştırmak.\n• Mayozun canlılığı artıracağını sanmak (çeşitlilik artırır, sayı azalır).",
            "Mayoz sonucu oluşan hücre sayısı ve kromozom durumunu yazınız.", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Mitoz bölünmesinin sonucunda kaç hücre oluşur ve kromozom sayısı nasıl olur?", "2 hücre, 2n", "4 hücre, n", "2 hücre, n", "4 hücre, 2n", "A", "Mitoz eşit bölünmedir: 2n → 2n."),
                Q("Mayozun birinci bölümünde ne ayrılır?", "Kardeş kromozomlar", "Homolog kromozom çiftleri", "Kromatitler", "Sitoplazma", "B", "Mayoz-1'de homologlar ayrılır; kardeşler mayoz-2'de ayrılır."),
                Q("Kalıtlıktaki çeşitliliğin başlıca kaynağı hangisidir?", "Mitoz", "Mayoz", "Büyüme", "Onarım", "B", "Crossing-over ve bağımsız dağılım mayozda gerçekleşir.")
            ],
            [
                E("Mitoz ile mayozu üç farkla karşılaştırınız.", "Sayı, homologlar, sonuç.", "Mitoz: eşit, 2 hücre, aynı; mayoz: farklı, 4 hücre, haploit.", "Mayoz homologları ayırır ve çeşitlilik üretir."),
                E("İnsan bir somatik hücrede kaç kromozom bulundurur?", "2n sayısı.", "46 (23 çift)", "Diploit sayı 2n = 46; gametler 23tür.")
            ]),

        Topic("tyt-bio-05", "tyt-biyoloji", "Kalıtımın Temelleri",
            "Mendel ilkeleri, monojenital damgalanma, baskın-çekinik ve gruplama problemleri.",
            "Çaprazlama sonuçlarını Punnett karesiyle hesaplarsın.",
            "Hücre Bölünmeleri: Mitoz ve Mayoz.",
            "Baskın-çekinik: Baskın alel (B) tek başına ifade olur; çekinik (b) yalnızca homozigot (bb) durumda görünür. Heterozigot (Bb) fenotip olarak baskındır.\n\nMendel'in ilkeleri: 1) Ayrılma ilkesi — homolog aleller gametlere ayrılırken birbirinden bağımsızdır. 2) Bağımsız dağılım — farklı genler için aleller bağımsız dağılır.\n\nMonohibrit çaprazlama (Bb × Bb): genotip oranı 1 BB : 2 Bb : 1 bb, fenotip 3 baskın : 1 çekiniktir. Gruplama problemlerinde fenotipten geriye gidilir: çekinik fenotip (bb) görüldüyse ebeveynlerin ikisi de taşıyıcıdır.",
            "Örnek 1: Bb × Bb → %25 BB, %50 Bb, %25 bb.\nÖrnek 2: Beyaz göz (b) çekinikdir; kahverengi ebeveyn (Bb) taşıyıcı olabilir.\nÖrnek 3: Genotip, alel harfinin kendisi; fenotip, görülen özelliktir.",
            "• Çekinik fenotip görüldüyse her iki ebeveyn de taşıyıcıdır.",
            "• Fenotip ile genotipi karıştırmak.\n• Baskın aleli heterozigotta kaybetmek (Bb yine baskındır).",
            "Bb × Bb çaprazlamasında çekinik fenotipli birey olasılığı kaçtır?", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Bb × Bb çaprazlamasında baskın fenotip oranı kaçtır?", "%25", "%50", "%75", "%100", "C", "3/4 baskın: BB, Bb, Bb."),
                Q("Çekinik bir özelliğin görülmesi için hangi genotip gerekir?", "BB", "Bb", "bb", "B veya b", "C", "Çekinik yalnızca homozigot çekinikde görünür."),
                Q("Çaprazlamada hangi ilke homolog alellerin ayrılmasını açıklar?", "Baskın ilkesi", "Ayrılma ilkesi", "Bağımsız dağılım", "Uyum", "B", "Ayrılma ilkesi homologların ayrılmasını tanımlar.")
            ],
            [
                E("Kahverengi gözlü (Bb) iki ebeveynin beyaz gözlü çocuk olasılığını hesaplayınız.", "bb için çift taşıyıcı çaprazlaması.", "%25", "Bb × Bb → 1/4 bb."),
                E("Fenotip ile genotipi birer örnekle ayırınız.", "Görünen vs alel yazımı.", "Fenotip: kahverengi göz; genotip: BB veya Bb.", "Fenotip dıştan, genotip alel düzeyindedir.")
            ]),

        Topic("tyt-bio-06", "tyt-biyoloji", "Fotosentez ve Solunum",
            "Fotosentez ve solunum denklemleri, girdi-çıktı ilişkileri ve karşılaştırmaları.",
            "Organik madde üretimi ve tüketimini denklemle açıklarsın.",
            "Kalıtımın Temelleri.",
            "Fotosentez: 6CO₂ + 6H₂O + ışık enerjisi → C₆H₁₂O₆ + 6O₂. Kloroplastta gerçekleşir; klorofil ışığı soğurur. Koyu yeşil yapraklarda fotosentez oranı daha yüksektir.\n\nSolunum: C₆H₁₂O₆ + 6O₂ → 6CO₂ + 6H₂O + enerji (ATP). Sitoplazma ve mitokondride gerçekleşir. Fotosentez solunumu besler; solunum fotosenteze CO₂ verir — döngü tamamlanır.\n\nKaranlıkta fotosentez durur (ışık gerekli), solunum sürer. Bitki gün boyu solunum yapar; net gaz değişimi = fotosentez - solunum. Gündüz O₂ salımı, gece CO₂ salımı gözlenir.",
            "Örnek 1: 6 g CO₂ ile 6 g H₂O'dan 1 g glikoz + 6 g O₂.\nÖrnek 2: Yaprağın altındaki stomalar gaz alışverişini sağlar.\nÖrnek 3: Solunum her zaman gerçekleşir, fotosentez yalnızca ışıkta.",
            "• Fotosentez ister, solunum verir (gaz yönü).\n• Glikozun enerjisi ATP'de saklanır.",
            "• O₂ yönünü karıştırmak (fotosentez O₂ verir, alır değil).",
            "Karanlıkta bir bitkinin verdiği gaz hangisidir?", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Fotosentezde girdi olan gaz hangisidir?", "Oksijen", "Karbon dioksit", "Azot", "Su buharı", "B", "CO₂ alınır, O₂ verilir."),
                Q("Solunum hangi organelde yoğunlaşır?", "Kloroplast", "Mitokondri", "Çekirdek", "Ribozom", "B", "ATP üretimi mitokondride gerçekleşir."),
                Q("Fotosentezin gerçekleşebilmesi için zorunlu olan faktör hangisidir?", "Su", "Işık", "Protein", "Mineral", "B", "Klorofil ışık enerjisiyle CO₂ ve H₂O'yu glikoza çevirir.")
            ],
            [
                E("Fotosentez ile solunumu gaz yönüyle karşılaştırınız.", "Alma/verme.", "Fotosentez CO₂ alır O₂ verir; solunum tersidir.", "İkisi birbirinin ürünlerini kullanır."),
                E("Bir bitki gece hangi gazı dışarı verir?", "Solunum sürer, fotosentez durur.", "Karbon dioksit (CO₂)", "Işık olmadığından fotosentez durur, solunum CO₂ verir.")
            ]),

        Topic("tyt-bio-07", "tyt-biyoloji", "Ekosistem Ekolojisi",
            "Besin zinciri, enerji aktarımı, trofik seviyeler ve popülasyon dinamikleri.",
            "Besin zincirini kurar, enerjinin aktarımını açıklarsın.",
            "Fotosentez ve Solunum.",
            "Ekosistemde üreticiler (bitkiler) kendi gıdasını yapar, tüketiciler (otçul, etçil, hepçil) besin alır, ayrıştırıcılar (mantar, bakteri) madde döngüsünü tamamlar.\n\nEnerji aktarımı %10 kuralına uyar: bir trofik seviyeden bir sonrakine yalnızca yaklaşık %10 enerji geçer; bu yüzden besin zinciri genellikle 3-4 halkada biter. Madde ise döngüdür, enerji akıştır.\n\nPopülasyon etkileşimleri: rekabet, predasyon, simbiyoz (mutualizm, kommensalizm, parazitlik). Ortam faktörleri (ısı, ışık, su) popülasyonu sınırlar; taşıma kapasitesi (K) aşılırsa gerileme başlar.",
            "Örnek 1: Ot → tavşan → tilki → kartal.\nÖrnek 2: 1000 J ot → 100 J tavşan → 10 J tilki.\nÖrnek 3: Böceklerin ağaçlarla ilişkisi kommensalizm olabilir.",
            "• Enerji %10 ile azalır, madde döngüdür.",
            "• Besin zincirinde ayrıştırıcıyı üretici sanmak.\n• Enerjinin geri döndüğünü düşünmek (akış tek yönlüdür).",
            "Beş halkalı besin zincirinde 4. trofik seviyedeki bireyin alacağı enerji kabaca nedir?", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Enerji aktarımında bir sonraki trofik seviyeye geçen enerji oranı yaklaşık kaçtır?", "%1", "%10", "%50", "%90", "B", "%10 kuralı."),
                Q("Aşağıdakilerden hangisi üreticidir?", "Aslan", "Kurt", "Bütün bitkiler", "Kurbağa", "C", "Üreticiler kendi gıdasını yapan ototroflardır."),
                Q("Mantar ve bakterilerin ekosistemdeki rolü nedir?", "Üretici", "Tüketici", "Ayrıştırıcı", "Otoclaz", "C", "Atıkları çözerek madde döngüsünü tamamlarlar.")
            ],
            [
                E("Bir besin zincirinde enerjinin neden azaldığını açıklayınız.", "%10 kuralı ve metabolizma.", "Her seviyede enerjinin bir kısmı ısı ve metabolik faaliyetle kaybolur.", "Bu yüzden zincir uzun olamaz."),
                E("Simbiyozun üç biçimini örnekleriyle yazınız.", "Ortak yaşam türleri.", "Mutualizm (balık-temizlikçi), kommensalism (ağaç-kuş yuvası), parazitlik (pulumbu- bitki).", "İkisi kazanır / biri kazanır / biri kazanır diğeri kaybeder.")
            ]),

        Topic("tyt-bio-08", "tyt-biyoloji", "İnsan ve Çevre, Biyolojik Çeşitlilik",
            "Çevre sorunları, biyolojik çeşitliliğin önemi, koruma stratejileri ve insan sağlığı.",
            "Çevre sorunlarının biyolojik etkilerini ve koruma yöntemlerini açıklarsın.",
            "Ekosistem Ekolojisi.",
            "Biyolojik çeşitlilik üç düzeydedir: gen, tür, ekosistem. Tür kaybı geri dönülmezdir; habitat kaybı en büyük tehdittir. Koruma biçimleri: doğal parklar, rehber üretim (zoopark/botanik bahçe), tohum bankaları, yasal koruma.\n\nİnsan kaynaklı çevre sorunları: ormansızlaşma, aşırı avlanma, kirlilik, iklim değişikliği. Bunlar besin zincirlerini bozar (üst basamak türlerin sayısı azalır → alt basamak patlaması).\n\nSağlık: bulaşıcı hastalıklar patojenlerle yayılır; kişisel hijyen, aşı ve karantina yayılımı azaltır. Antibiyotik direnci, aşırı kullanımıyla gelişir — virüslere antibiyotik işe yaramaz.",
            "Örnek 1: Kurbağa-popülasyonu düşerse sivrisinek artışı beklenir.\nÖrnek 2: Tohum bankası gen çeşitliliğini korur.\nÖrnek 3: Aşı bağışıklık kazandırır, antibiyotik bakterileri öldürür.",
            "• Tür kaybı geri dönülmezdir; habitat koruması en etkilidir.",
            "• Virüslere antibiyotik kullanmak.\n• Biyolojik çeşitliliği yalnızca tür sayısı sanmak.",
            "Antibiyotik direncinin en yaygın gelişim nedenini yazınız.", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Biyolojik çeşitliliğin en küçük düzeyi hangisidir?", "Ekosistem", "Tür", "Gen", "Popülasyon", "C", "Gen çeşitliliği en alt düzeydir."),
                Q("Antibiyotikler aşağıdaki patojenlerden hangisine etkilidir?", "Virüsler", "Bakteriler", "Mantarlar (tümü)", "Protozorlar", "B", "Antibiyotik bakteri yapılarını hedefler."),
                Q("Tür kaybının en büyük nedeni hangisidir?", "Habitat kaybı", "Aşırı yağış", "Deprem", "Mevsim değişikliği", "A", "Ormansızlaşma ve yer değiştirmeler habitatı yok eder.")
            ],
            [
                E("Aşırı avlanmanın ekosisteme etkisini besin zinciriyle açıklayınız.", "Trofik seviyeleri düşünün.", "Üst basamak azalır; alt basamakların avcısı azalıp popülasyonları patlar.", "Örn. kartal kaybı → kemirgen patlaması."),
                E("Tohum bankasının amacını yazınız.", "Gen çeşitliliği.", "Gen havuzunu uzun süre koruyarak türün geleceğini güvenceye alır.", "Çeşitliliğin yok olmasını önler.")
            ]),

        // ---------------- TYT TARİH ----------------
        Topic("tyt-tar-01", "tyt-tarih", "Tarih Bilimi ve İlk Uygarlıklar",
            "Tarihin kaynakları, çağlar ve Mezopotamya-Anadolu uygarlıkları.",
            "Birincil ve ikincil kaynakları ayırırsın; Sümer, Hitit ve Lidya katkılarının farkını söylersin.",
            "Okuduğunu anlama.",
            "Tarih geçmişi yer ve zaman göstererek neden-sonuç ilişkisiyle inceler; deney ve gözlem yapılmaz. Olay döneminden kalan belgeler (kitabe, para, ferman) birincil kaynaktır. Sümerler çivi yazısını, Fenikeliler alfabeyi, Lidyalılar parayı bulmuştur.",
            "Örnek: Hititlerde 'Anal' adı verilen yıllıklar objektif tarih yazıcılığının ilk örneklerindendir.",
            "• Yeni bulunan bir belge mevcut tarih bilgisini değiştirebilir.\n• Tarihî olaylar kendi döneminin koşullarıyla değerlendirilir.",
            "• Tarihte deney yapılabildiğini sanmak.\n• Bugünün değer yargılarıyla geçmişi yorumlamak.",
            "Birincil kaynağa iki örnek veriniz.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Yazıyı icat ederek tarihî çağları başlatan uygarlık hangisidir?", "Lidyalılar", "Sümerler", "Mısırlılar", "İyonlar", "B", "Sümerler MÖ 3200 civarında çivi yazısını bulmuştur."),
                Q("Aşağıdakilerden hangisi tarih biliminin özelliklerinden biri değildir?", "Neden-sonuç ilişkisi kurar", "Yer ve zaman belirtir", "Deney ve gözleme dayanır", "Belgelere dayanır", "C", "Geçmiş tekrar edilemediği için deney ve gözlem yapılamaz."),
                Q("Parayı icat ederek takas ekonomisini sonlandıran Anadolu uygarlığı hangisidir?", "Urartular", "Frigler", "Lidyalılar", "Hititler", "C", "Lidyalılar ilk madeni parayı basmıştır.")
            ],
            [
                E("Tarih öncesi çağları tarihî çağlardan ayıran temel buluş nedir?", "Okuma/yazma.", "Yazının icadı", "Yazıyla birlikte yazılı belge dönemi başlar."),
                E("Orhun Kitabeleri kaçıncı el kaynaktır?", "Olay döneminden kalma.", "Birincil kaynak", "Döneminden doğrudan günümüze ulaşmıştır.")
            ]),

        Topic("tyt-tar-02", "tyt-tarih", "İslam Tarihi ve Türk-İslam Devletleri",
            "Karahanlılar, Gazneliler, Büyük Selçuklu ve kültür-medeniyet.",
            "Türk-İslam sentezinin yönetim, hukuk ve bilim alanındaki etkilerini özetlersin.",
            "Tarih bilimi ve ilk uygarlıklar.",
            "Türklerin İslamiyet'i kabulüyle Karahanlılar ilk Müslüman Türk devletlerinden biri olmuş, Türkçe resmî dil kalmıştır. Büyük Selçuklu döneminde Nizamiye Medreseleri ve İkta sistemi gelişmiştir.",
            "Örnek: Kutadgu Bilig (Yusuf Has Hacib) ve Divânu Lugâti't-Türk (Kaşgarlı Mahmud) Karahanlı dönemindendir.",
            "• İkta sistemi hem üretimi sürdürmüş hem maaş yükünü azaltıp asker yetiştirmiştir.\n• Medreseler yükseköğretim kurumlarıdır.",
            "• İkta sistemini yalnızca vergi toplama sanmak.",
            "İkta sisteminin devlete sağladığı iki faydayı yazınız.", 2, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Türkçe sözlük niteliğindeki Divânu Lugâti't-Türk kimin eseridir?", "Nizamülmülk", "Kaşgarlı Mahmud", "Farabi", "Edip Ahmet", "B", "Kaşgarlı Mahmud Türkçenin zenginliğini göstermek için yazmıştır."),
                Q("Büyük Selçuklu'da toprak gelirine karşılık asker beslenen sistem hangisidir?", "İkta", "İltizam", "Malikâne", "Lonca", "A", "İkta sistemi tımar sisteminin öncüsüdür."),
                Q("Nizamiye Medreseleri hangi devlet döneminde kurulmuştur?", "Karahanlılar", "Gazneliler", "Büyük Selçuklu", "Uygurlar", "C", "Vezir Nizamülmülk tarafından Büyük Selçuklu'da kurulmuştur.")
            ],
            [
                E("Kutadgu Bilig'in anlamı nedir?", "Mutluluk veren bilgi.", "Mutluluk veren bilgi (Siyasetname)", "Yusuf Has Hacib tarafından yazılmıştır."),
                E("Sultan unvanını kullanan ilk Türk hükümdarı kimdir?", "Gazneli dönemi.", "Gazneli Mahmud", "Tarihte 'Sultan' unvanını kullanan ilk Türk hükümdarıdır.")
            ]),

        Topic("tyt-tar-03", "tyt-tarih", "Osmanlı Devleti Kuruluş Dönemi",
            "Osman Bey'den I. Murad'a Osmanlı'nın kuruluşu, fethin nedenleri ve ilk düzenlemeler.",
            "Kuruluş olaylarını kronolojik sıralar, fethin stratejik nedenlerini açıklarsın.",
            "İslam Tarihi ve Türk-İslam Devletleri.",
            "Osmanlı Devleti, Oğuz Boyları'nın Söğüt çevresinde Bizans sınırında kuruldu. Osman Bey dönemiyle devletleşme başladı; Bursa'nın fethi (1326) Orhan Bey ile başkent oldu. I. Murad döneminde Rumeli'ye geçiş yapıldı ve Kosova Savaşı (1389) kazanıldı.\n\nFethin nedenleri: Bizans'ın zayıflaması, Balkan halklarının Osmanlı'dan yardım istemesi, yeni topraklarla kaynak sağlama, stratejik geçiş noktalarını ele geçirme. Dörtlü sistemin (tımar, devşirme, ulufe) fethi besleyen ekonomik temeli oluşturdu.\n\nKuruluş dönemini diğer beyliklerden ayıran özellik, fetih temposunun kesintisiz olması ve Bizans'ın payitahtına (İstanbul) yaklaşıldıkça merkezî otoritenin güçlenmesidir.",
            "Örnek 1: Söğüt → Bursa (1326) → Edirne → İstanbul (1453).\nÖrnek 2: Kosova (1389) ile Balkanlarda kalıcı hâkimiyet.\nÖrnek 3: Devşirme sistemi yeni kadrolar yetiştirdi.",
            "• Bursa ilk başkenttir (1326).\n• Rumeli'ye geçiş I. Murad döneminde oldu.\n• Tımar sistemi asker besleyen ekonomik temeldir.",
            "• Kuruluşu İstanbul'un fethiyle başlatmak.\n• Kosova ile Varna'yı karıştırmak (Varna 1444, Orhan Çelebi zamanı değil — II. Murad dönemi).",
            "Osmanlı Devleti'nin ilk başkenti hangi şehirdir?", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Osmanlı Devleti'nin ilk başkenti hangisidir?", "Söğüt", "Bursa", "Edirne", "İstanbul", "B", "1326'da fethedilen Bursa ilk başkent oldu."),
                Q("Kosova Savaşı hangi padişah döneminde kazanılmıştır?", "Osman Bey", "Orhan Bey", "I. Murad", "Yıldırım Bayezid", "C", "1389 Kosova I. Murad dönemindedir."),
                Q("Fethin nedenleri arasında hangisi yer alır?", "Üretim köleliği", "Bizans'ın zayıflaması", "Haçlı birliği", "Ticaret yolu kapanması", "B", "Bizans'ın zayıf yapısı fetih için elverişli zemin hazırladı.")
            ],
            [
                E("Bursa'nın fethinin önemini yazınız.", "Başkent ve strateji.", "Osmanlı'nın ilk başkenti oldu; Marmara'ya ulaşım sağlandı.", "Orhan Bey döneminde 1326'da fethedildi."),
                E("Tımar sisteminin fethe katkısını açıklayınız.", "Ekonomi-asker ilişkisi.", "Toprak geliri karşılığı asker beslendi; fetih ekonomisi kalıcı hale geldi.", "Devleti büyük ordu beslemekten kurtardı.")
            ]),

        Topic("tyt-tar-04", "tyt-tarih", "Osmanlı Yükseliş Dönemi",
            "Fatih'ten Kanuni'ye Osmanlı'nın zirvesi; büyük fethler, imparatorluklaşmaya geçiş.",
            "Yükseliş dönemi padişahlarını ve olaylarını kronolojik bağlar.",
            "Osmanlı Devleti Kuruluş Dönemi.",
            "Fatih Sultan Mehmed İstanbul'u fethederek (1453) Orta Çağ'ı kapatıp Yeni Çağ'ı açtı; İstanbul başkent oldu, fetih kanunlarıyla yönetim düzenlendi. II. Bayezid döneminde devlet ilk kez toprak kaybetti (Otranto, Çaldıran yenilgisi).\n\nYavuz Sultan Selim Mısır'ı alarak (1517) halifeliği Osmanlı'ya taşıdı; sınırlar Kızıldeniz'e kadar genişledi. Kanuni döneminde imparatorluk zirveye çıktı: Mohaç (1526) ile Macaristan, denizcilikle Akdeniz hâkimiyeti (Piri Reis, Barbaros).\n\nYükselişin koşulları: güçlü merkez otoritesi, devşirme kadroları, fetih ekonomisi, denizcilik yatırımları ve hukuk düzeni (Kanunname).",
            "Örnek 1:1453 İstanbul →1517 halifelik →1526 Mohaç.\nÖrnek 2: Piri Reis'in Kitab-ı Bahriyesi (denizcilik).\nÖrnek 3: Kanuni'nin ölümü (1566) yükselişin sonu sayılır.",
            "• İstanbul'un fethi yeni çağın başlangıcıdır.\n• Halifelik 1517'de Osmanlı'ya geçti.\n• Yavuz, Kanuni'nin babasıdır.",
            "• Halifeliğin İstanbul'un fethiyle geçtiğini sanmak (1517, Mısır'ın fethiyle).\n• Yavuz ile Kanuni'nin dönemlerini karıştırmak.",
            "Halifeliğin Osmanlı'ya geçtiği yıl hangisidir?", 4, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("İstanbul'u fetheden padişah kimdir?", "Orhan Bey", "I. Murad", "Fatih Sultan Mehmed", "Yavuz Sultan Selim", "C", "1453'te Fatih İstanbul'u fethetti."),
                Q("Halifelik hangi padişah döneminde Osmanlı'ya geçmiştir?", "Fatih", "II. Bayezid", "Yavuz Sultan Selim", "Kanuni", "C", "1517 Mısır'ın fethiyle halifelik Osmanlı'ya geçti."),
                Q("Mohaç Savaşı hangi padişah döneminde kazanılmıştır?", "Yavuz", "Kanuni", "III. Murad", "II. Selim", "B", "1526'da Kanuni döneminde Macaristan'a son verildi.")
            ],
            [
                E("İstanbul'un fethinin tarihsel önemini iki yönüyle yazınız.", "Yeni Çağ + strateji.", "Orta Çağ'ı kapatıp Yeni Çağ'ı açtı; Ticaret yolları Osmanlı'nın denetimine geçti.", "1453 sonrası İstanbul başkent oldu."),
                E("Yavuz Sultan Selim'in iki büyük başarısını yazınız.", "Mısır + halifelik.", "Mısır'ı fethetti (1517) ve halifeliği Osmanlı'ya kazandırdı.", "Kızıldeniz sınırlara girdi.")
            ]),

        Topic("tyt-tar-05", "tyt-tarih", "Osmanlı Kültür ve Medeniyeti",
            "Osmanlı mimarisi, vakıf kurumu, edebiyatı ve bilim insanları.",
            "Kültür ürünlerini eser sahipleriyle eşleştirir, vakfın işlevini açıklarsın.",
            "Osmanlı Yükseliş Dönemi.",
            "Mimaride Osmanlı üslubunun zirvesi Mimar Sinan'dır: Şehzade Camii (ilk eser), Süleymaniye Camii (İstanbul), Selimiye Camii (Edirne — ustalık eseri). Külliye yapısı cami, medrese, imaret, hamam ve darüşşifayı bir araya getirir.\n\nVakıf kurumu, geliri eser ve hizmet için bağlanan kalıcı malların yönetimiydi. Cami, yol, köprü ve su yapılarının finansmanını sağladı; vakıf geliri kesintisiz hizmet üretilmesini garantiledi.\n\nEdebiyat: Divan edebiyatı, gazel, kaside, mesnevi formları; Fuzuli, Baki, Nedim. Bilim: Takiyüddin astronomi rasathanesi (1577), Piri Reis'in haritaları, Şeyh Vefa tıbbı. Eğitim medreselerde verilirdi.",
            "Örnek 1: Selimiye, Sinan'ın ustalık eseridir.\nÖrnek 2: Süleymaniye Külliyesi sosyal hizmet merkezidir.\nÖrnek 3: Kitab-ı Bahriye denizcilik haritasıdır.",
            "• Mimar Sinan'ın ustalık eseri Selimiye'dir.\n• Vakıf geliri kesintisiz hizmet sağlar.\n• Külliye sosyal yapı bütünüdür.",
            "• Süleymaniye ile Selimiye'yi karıştırmak.\n• Vakfı bağış (bir defalık) sanmak.",
            "Mimar Sinan'ın ustalık eseri sayılan yapı hangisidir?", 5, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Mimar Sinan'ın ustalık eseri hangisidir?", "Şehzade Camii", "Süleymaniye Camii", "Selimiye Camii", "Fatih Camii", "C", "Sinan kendisi Selimiye'yi ustalık eseri olarak tanımlamıştır."),
                Q("Vakfın temel işlevi nedir?", "Askere maaş vermek", "Geliri hizmet için kalıcı bağlamak", "Vergi toplamak", "Sınırları korumak", "B", "Vakıf, geliri kesintisiz hizmet için bağlanan kurumdur."),
                Q("Divan edebiyatında gazelin ustası olarak tanınan şair kimdir?", "Fuzuli", "Piri Reis", "Takiyüddin", "Evliya Çelebi", "A", "Fuzuli gazel dalında öncüdür.")
            ],
            [
                E("Külliye yapısında yer alan yapıları listeleyiniz.", "Sosyal hizmet.", "Cami, medrese, imaret, hamam, darüşşifa, kervansaray.", "Farklı ihtiyaçları tek yapıda toplar."),
                E("Vakıf sisteminin ekonomik katkısını yazınız.", "Kalıcılık.", "Gelir kaynaki bağlanarak cami, yol ve su yapıları kesintisiz finanse edildi.", "Devlet bütçesinin yükünü azalttı.")
            ]),

        Topic("tyt-tar-06", "tyt-tarih", "Kurtuluş Savaşı: Hazırlık Dönemi",
            "Mondros Ateşkesi'nden TBMM'e kadar millî mücadelenin örgütlenmesi.",
            "Hazırlık dönemi kongre ve kararlarını kronolojik bağlar, Amasya Tamiri'ni değerlendirirsin.",
            "Osmanlı Kültür ve Medeniyeti.",
            "Mondros Ateşkesi (10 Kasım 1918) ile ordular dağıtıldı, topraklar işgal edilmeye başlandı. Mustafa Kemal Paşa Amasya'da yayınladığı genelgeyle (22 Haziran 1919) millî egemenliği ve kurtuluşun milletçe sağlanacağını ilan etti — bu Amasya Tamiri'dir.\n\nKongreler: Erzurum Kongresi (Temmuz 1919) millî sınırları ve manda reddini belirledi; Sivas Kongresi (Eylül 1919) tüm yurdu tek çatı altında topladı ve Heyet-i Temsiliye'yi görevlendirdi. Ankara, millî mücadelenin merkezi oldu.\n\nTBMM, 23 Nisan 1920'de Ankara'da açıldı; millî egemenlik esas alındı. Böylece hükümet (İstanbul'daki) ile millî irade ayrıştı.",
            "Örnek 1: Amasya (Haziran 1919) → Erzurum (Temmuz) → Sivas (Eylül).\nÖrnek 2: Heyet-i Temsiliye, Sivas'ta kuruldu.\nÖrnek 3: TBMM 23 Nisan 1920'de açıldı.",
            "• Amasya Tamiri millî egemenliği ilk kez ortaya koydu.\n• Kongreler bölge değil tüm yurdu temsil etti.\n• TBMM'nin açılışı iki hükümet dönemini başlatır.",
            "• Kongre tarihlerini sıralamada karıştırmak.\n• Amasya'yı genelge değil kongre sanmak.",
            "Millî mücadelenin merkezi neden Ankara seçilmiştir?", 6, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Amasya Tamiri'nin ilan tarihi ne zaman?", "22 Haziran 1919", "23 Nisan 1920", "10 Kasım 1918", "9 Eylül 1922", "A", "Mustafa Kemal'in Amasya genelgesi Haziran 1919'da yayımlandı."),
                Q("Sivas Kongresi'nde kurulan organ hangisidir?", "Heyet-i Temsiliye", "TBMM", "İcra Vekilleri", "Millî Meclis", "A", "Heyet-i Temsiliye tüm yurdu temsilen görevlendirildi."),
                Q("TBMM hangi tarihte açılmıştır?", "23 Nisan 1920", "29 Ekim 1923", "1 Kasım 1922", "11 Ekim 1922", "A", "TBMM 23 Nisan 1920'de Ankara'da açıldı.")
            ],
            [
                E("Amasya Tamiri'nin iki önemli kararını yazınız.", "Millî egemenlik + kurtuluş yolu.", "Sorunun milletçe çözüleceği ve millî egemenliğin esas olduğu belirtildi.", "Kurtuluşun halkın katılımıyla olacağı ilan edildi."),
                E("Erzurum Kongresi'nin belirlediği millî sınırı yazınız.", "Doğu sınırı.", "Doğuda Erzurum, Batı'da Sivas, Kuzey'de Karadeniz, Güney'de Antep-Maras-Urfa sınırları.", "İtilaf devletlerinin mandasına da karşı çıkıldı.")
            ]),

        Topic("tyt-tar-07", "tyt-tarih", "Kurtuluş Savaşı: Cephe Dönemi",
            "İnönü'den Mudanya'ya kadar cepheler, barış görüşmeleri ve zafer.",
            "Cephe olaylarını sıralar, Sakarya ve Büyük Taarruz'un sonuçlarını açıklarsın.",
            "Kurtuluş Savaşı: Hazırlık Dönemi.",
            "Batı cephesi: I. İnönü Savaşı (Ocak 1921) ilk savunma zaferi; II. İnönü (Mart 1921) düşman taarruzunu püskürttü. Sakarya Savaşı (Ağustos-Eylül 1921) sonrası Mustafa Kemal'e Gâzilik ve Mareşallik verildi. Doğu cephesinde Ermenilerle Gümrük Antlaşması (1920) imzalandı.\n\nBüyük Taarruz (26 Ağustos 1922) ve Başkumandanlık Meydan Muharebesi ile Yunan ordusu bozguna uğratıldı; İzmir'in kurtuluşu (9 Eylül 1922) ile Batı Anadolu temizlendi. Mudanya Ateşkesi (11 Ekim 1922) ile askerî sonuç kesinleşti.\n\nLozan Barış Antlaşması (24 Temmuz 1923) tam bağımsızlığı uluslararası alanda tescilledi; kapitülasyonlar kaldırıldı, Boğazlar rejimi düzenlendi.",
            "Örnek 1: İnönü (1921) → Sakarya (1921) → Büyük Taarruz (1922).\nÖrnek 2: Sakarya sonrası Gâzilik unvanı.\nÖrnek 3: Lozan 24 Temmuz 1923.",
            "• Sakarya'da savunma zaferi kazanıldı, Büyük Taarruz'da karşı saldırı.\n• Mudanya ateşkes, Lozan barış öncesi.",
            "• Sakarya ile Büyük Taarruz'u karıştırmak.\n• Lozan'ı savaşın sonu değil, barışın başlangıcı sanmak.",
            "Sakarya Savaşı sonrası Mustafa Kemal'e verilen unvanlar nelerdir?", 7, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sakarya Savaşı sonrası verilen unvanlar hangileridir?", "Gâzilik ve Mareşallik", "Halifelik ve Gâzilik", "Başbakanlık", "Feriklik", "A", "TBMM, Sakarya zaferi sonrası bu unvanları verdi."),
                Q("İzmir'in kurtuluş tarihi hangisidir?", "9 Eylül 1922", "26 Ağustos 1922", "11 Ekim 1922", "30 Ağustos 1921", "A", "9 Eylül 1922'de İzmir kurtarıldı."),
                Q("Lozan Barış Antlaşması hangi tarihte imzalanmıştır?", "24 Temmuz 1923", "10 Kasım 1918", "23 Nisan 1920", "29 Ekim 1923", "A", "24 Temmuz 1923'te Lozan'da imzalandı.")
            ],
            [
                E("Büyük Taarruz'un amacını yazınız.", "Karşı saldırı.", "Yunan ordusunu tamamen ülkeden çıkarmak ve barışı zorlamak.", "Başkumandanlık Meydan Muharebesi ile sonuçlandı."),
                E("Lozan'ın Türkiye açısından önemini üç maddeyle yazınız.", "Bağımsızlık.", "Tam bağımsızlık tescillendi, kapitülasyonlar kaldırıldı, sınırlar belirlendi.", "Yeni devlet uluslararası tanınma kazandı.")
            ]),

        Topic("tyt-tar-08", "tyt-tarih", "İnkılaplar ve Atatürk İlkeleri",
            "Saltanat-halifelik kaldırılışı, reformlar ve Altı Ok'un açıklaması.",
            "İnkılapları tarihleriyle sıralar, Altı Ok'u örneklerle açıklarsın.",
            "Kurtuluş Savaşı: Cephe Dönemi.",
            "İnkılapların temeli, cumhuriyetin korunması ve çağdaşlaşmadır. Saltanat kaldırıldı (1 Kasım 1922), halifelik kaldırıldı (3 Mart 1924), Saltanat Hükümeti lağvedildi. Şapka Kanunu (1925), Tevhid-i Tedrisat (1924 — eğitim birliği), Medeni Kanun (1926 — kadın hakları), Harf İnkılabı (1928), Soyadı Kanunu (1934) izledi.\n\nAtatürkçülüğün temel ilkeleri Altı Ok'tur: Cumhuriyetçilik, Milliyetçilik, Halkçılık, Devletçilik, Laiklik, İnkılapçılık. Her ilke bir inkılabın karşıladığı ihtiyacı ifade eder: laiklik din-dışişleri ayrımı, inkılapçılık değişime açıklıktır.\n\nİnkılaplar geriye dönük değildir: devletin çağdaş hukuka geçmesini, birey haklarını ve birliği sağlamıştır.",
            "Örnek 1: Saltanat 1922, halifelik 1924.\nÖrnek 2: Medeni Kanun 1926'da kabul edildi.\nÖrnek 3: Harf İnkılabı 1928, okuma-yayma hızlandı.",
            "• Halifelik saltanattan önce değil, sonra kaldırıldı (1924).\n• Tevhid-i Tedrisat eğitim birliğidir.\n• Altı Ok, inkıpların dayandığı ilkelerdir.",
            "• Tarihleri karıştırmak (1922 saltanat, 1924 halifelik).\n• Laikliği din karşıtlığı sanmak.",
            "Aşağıdakilerden hangisi en önce gerçekleşmiştir?", 8, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisi en önce gerçekleşmiştir?", "Harf İnkılabı", "Halifeliğin kaldırılması", "Saltanatın kaldırılması", "Soyadı Kanunu", "C", "Saltanat 1 Kasım 1922'de kaldırıldı; halifelik 1924'te."),
                Q("Tevhid-i Tedrisat neyi sağlar?", "Harf birliğini", "Eğitim birliğini", "Sağlık reformunu", "Askerî reformu", "B", "Tevhid-i Tedrisat, eğitim-öğretimi bir çatı altında toplar (1924)."),
                Q("Altı Ok'ta olmayan ilke hangisidir?", "Cumhuriyetçilik", "Milliyetçilik", "Demokrasi", "İnkılapçılık", "C", "Altı Ok: Cumhuriyetçilik, Milliyetçilik, Halkçılık, Devletçilik, Laiklik, İnkılapçılık.")
            ],
            [
                E("Saltanatın kaldırılması ile halifeliğin kaldırılmasını tarihleriyle ayırınız.", "1922 vs 1924.", "Saltanat 1 Kasım 1922'de, halifelik 3 Mart 1924'te kaldırıldı.", "Saltanat, hükümet şekli; halifelik dini-siyasi unvandır."),
                E("Laikliğin inkılabın amacı olduğunu iki örnekle açıklayınız.", "Din-dışişleri.", "Şer'iye ve Evkaf Vekaleti kaldırıldı; eğitim devlet denetimine alındı.", "Din, bireysel inanç alanı olarak korundu.")
            ]),

        // ---------------- TYT COĞRAFYA ----------------
        Topic("tyt-cog-01", "tyt-cografya", "Doğa, İnsan ve Coğrafi Konum",
            "Coğrafyanın bölümleri, paralel-meridyen, Türkiye'nin mutlak ve göreceli konumu.",
            "Enlem ve boylam etkilerini ayırırsın; Türkiye'nin matematik konumunu yazarsın.",
            "Temel harita okuma.",
            "Mutlak (matematik) konum ekvator ve başlangıç meridyenine göre belirlenir: Türkiye 36°–42° Kuzey paralelleri, 26°–45° Doğu meridyenleri arasındadır. İki meridyen arası zaman farkı her yerde 4 dakikadır.",
            "Örnek: Türkiye'nin en doğusu (45° D) ile en batısı (26° D) arasında 19 × 4 = 76 dakika yerel saat farkı vardır.",
            "• Enleme bağlı değişimler (sıcaklık, gece-gündüz süresi) matematik konumdur.\n• Yükselti, denizellik ve dağların uzanışı göreceli (özel) konumdur.",
            "• Yükseltiye bağlı soğumayı enlem (matematik konum) sanmak.",
            "Türkiye'nin doğusu ile batısı arasındaki 76 dakikalık saat farkını hesaplayınız.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Ardışık iki meridyen arasındaki yerel saat farkı kaç dakikadır?", "2", "4", "15", "60", "B", "Dünya 360°'yi 24 saatte (1440 dk) döndüğü için 1° = 4 dk."),
                Q("Hangisi Türkiye'nin göreceli (özel) konumunun sonucudur?", "Dört mevsimin yaşanması", "Doğuya doğru yükseltinin ve karasallığın artması", "Kuzey yarım kürede bulunması", "Yerel saatin doğuda ileri olması", "B", "Yükselti ve yer şekilleri özel konum sonucudur."),
                Q("Türkiye hangi paraleller arasında yer alır?", "36°-42° Güney", "36°-42° Kuzey", "26°-45° Kuzey", "0°-15° Kuzey", "B", "Türkiye 36°-42° Kuzey paralellerindedir.")
            ],
            [
                E("15° boylam farkı kaç saat yerel saat farkına karşılık gelir?", "15 × 4 dakika.", "1 saat (60 dakika)", "Her 15° = 1 saat."),
                E("Antalya'nın aynı enlemdeki başka yerlere göre daha ılıman olmasının sebebi nedir?", "Denizellik ve Toroslar.", "Göreceli (özel) konum", "Denize kıyısı ve dağların konumu özel konumdur.")
            ]),

        Topic("tyt-cog-02", "tyt-cografya", "Harita Bilgisi ve İklim Elemanları",
            "Ölçek, izohipsler, sıcaklık, basınç ve rüzgâr.",
            "Harita ölçeğiyle gerçek uzunluk hesaplarsın; izohipslerde vadi, sırt ve eğimi okursun.",
            "Doğa, insan ve coğrafi konum.",
            "Harita ölçeği küçültme oranıdır: payda büyüdükçe harita küçülür, ayrıntı azalır. İzohips (eş yükselti) eğrilerinin sıklaştığı yerde eğim fazladır. Yükseldikçe sıcaklık her 200 metrede yaklaşık 1°C azalır.",
            "Örnek: 1/500.000 ölçekli haritada 4 cm gelen yol gerçekte 4 × 5 km = 20 km'dir.",
            "• Rüzgâr yüksek basınçtan alçak basınca doğru eser.\n• Kıyı çizgisi her zaman 0 metre izohipsidir.",
            "• Paydası büyük ölçeği 'büyük ölçekli harita' sanmak (tam tersi, 1/1.000.000 küçüktür).",
            "1/200.000 ölçekli haritada 6 cm gösterilen yol gerçekte kaç km'dir?", 2, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("İzohips eğrilerinin birbirine çok yaklaştığı bir yerde aşağıdakilerden hangisi artar?", "Yükselti azalır", "Eğim ve akarsu akış hızı artar", "Harita büyür", "Sıcaklık her zaman artar", "B", "Eş yükselti eğrileri sıklaştıkça yamaç dikleşir."),
                Q("Aşağıdaki ölçeklerden hangisi en ayrıntılı (en büyük ölçekli) haritayı verir?", "1/1.000.000", "1/500.000", "1/100.000", "1/2.000.000", "C", "Paydası en küçük olan 1/100.000 en az küçültme yaptığı için en büyük ölçeklidir."),
                Q("Yüksekten alçak basınca doğru oluşan yatay hava hareketine ne denir?", "Nem", "Rüzgâr", "Bulut", "Yağış", "B", "Basınç farkı rüzgâr oluşturur.")
            ],
            [
                E("Deniz seviyesinde 20°C olan hava 1000 m yükseklikte yaklaşık kaç °C olur?", "Her 200 m'de 1°C düşer.", "15°C", "1000 / 200 = 5°C azalır; 20 - 5 = 15°C."),
                E("1/300.000 ölçeğinde 1 cm gerçekte kaç km'dir?", "5 sıfır silinir.", "3 km", "300.000 cm = 3 km.")
            ]),

        Topic("tyt-cog-03", "tyt-cografya", "İklim Türleri ve Türkiye'de İklim",
            "İklim türlerinin dağılış nedenleri, Türkiye'nin iklim bölgeleri ve özellikleri.",
            "İklim türlerini ayırır, Türkiye'nin iklim bölgelerini açıklarsın.",
            "Harita Bilgisi ve İklim Elemanları.",
            "İklim türleri kuşak konumuna göre belirlenir: Ekvatoral (her ay 25°C üstü, bol yağış), Çöl (gece-gündüz aşırı fark, yıllık yağış az), Akdeniz (kışın yağışlı, yaz kurak), Karasal (iç ve doğu kesimler, karlı-soğuk kış), Okyanusal (Batı Avrupa, ılıman ve nemli), Tundra ve Buzul.\\n\\nTürkiye'de üç iklim bölgesi görülür: Akdeniz iklimi kıyı şeridinde (yağmur kışın düşer, yaz kurak), Karasal iklim iç kesimlerde (sıcaklık farkı büyük, kar yağışlı kış), Karadeniz iklimi kuzey kıyısında (her mevsim yağışlı, yaz da nemli). Geçiş iklimleri kıyıda yükseklikle de değişir.",
            "Örnek 1: Antalya Akdeniz iklimindedir: yaz kurak, kış ılıman ve yağışlı.\\nÖrnek 2: Erzurum karasaldır: kışın -20°C'yi görür.\\nÖrnek 3: Trabzon Karadeniz iklimindedir: yazın bile yağış alır.",
            "• İklimi belirleyen en önemli faktör kuşak (enlem) konumudur.\\n• Akdeniz'de yağış kışın, Karadeniz'de her mevsim düşer.\\n• Karasal iklimde yıllık sıcaklık farkı en büyüktür.",
            "• Karadeniz iklimini Akdeniz ile karıştırmak (Karadeniz yazın da yağışlıdır).\\n• İklim ile hava olayını karıştırmak (iklim uzun yıllık ortalamadır).",
            "Türkiye'de kışın en çok kar yağan bölgesi hangisidir?", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Akdeniz ikliminin temel özelliği nedir?", "Yazın kışın da yağışlıdır", "Kışın yağışlı, yaz kuraktır", "Her mevsim kuraktır", "Yıl boyu bol yağışlıdır", "B", "Akdeniz ikliminde yağış kış aylarında düşer, yaz kurak geçer."),
                Q("Karadeniz iklimi nerede görülür?", "İç Anadolu", "Doğu Anadolu", "Kuzey kıyı şeridi", "Güneydoğu Anadolu", "C", "Karadeniz kıyısı boyunca her mevsim yağışlı iklim hâkimdir."),
                Q("İklim türünün belirlenmesinde en önemli faktör hangisidir?", "Yükselti", "Kuşak (enlem) konumu", "Toprak yapısı", "Nüfus yoğunluğu", "B", "Kuşak konumu sıcaklık ve yağış rejimini temel belirler.")
            ],
            [
                E("Akdeniz ile Karadeniz iklimini iki farkla karşılaştırınız.", "Yağış rejimi ve yaz.", "Akdeniz: yaz kurak, kış yağışlı; Karadeniz: her mevsim yağışlı.", "Karadeniz nemli ve ılıman, Akdeniz'de yaz kuraklığı belirgindir."),
                E("Karasal iklimin iki özelliğini yazınız.", "Sıcaklık farkı ve kar.", "Yıllık sıcaklık farkı büyüktür; kışın kar yağışlı ve soğuktur.", "İç kesimlerde gece-gündüz farkı da yüksektir.")
            ]),

        Topic("tyt-cog-04", "tyt-cografya", "Türkiye'nin Yer Şekilleri ve Akarsuları",
            "Dağlar, platolar, ovalar, akarsu rejimleri ve yer altı suları.",
            "Türkiye'nin yer şekillerini ve akarsu özelliklerini açıklarsın.",
            "İklim Türleri ve Türkiye'de İklim.",
            "Türkiye'nin yer şekilleri üç ana bölümdedir: Kuzeyde Karadeniz Dağları (Doğu Karadeniz en yüksek, yayla kültürü), batı ve güneyde Toroslar (Akdeniz kıyısını sınırlar, Toros geçitleri), iç kesimde Anadolu Platoları. En büyük ovalar Çukurova, Konya, Bursa ovalarıdır.\\n\\nAkarsular: Kızılırmak en uzun (1355 km), Fırat ve Dicle akar dışına çıkar. Karadeniz akarsuları kısa ve dik akışlıdır; Torosların kuzeyinden çıkanlar Akdeniz'e dökülür. Akarsu rejimleri yağış rejimine bağlıdır: Karadeniz'de debi yıl boyu yüksek, İç Anadolu'da bahar taşkınları görülür.\\n\\nYer altı suları kireçtaşlarında oluşur; magaralar ve buzul gölleri yer şekillerinin mirasidir.",
            "Örnek 1: Kızılırmak, Karadeniz'e dökülmez (iç drenajla Tuz Gölü'ne yakındır).\\nÖrnek 2: Dicle ve Fırat, Dicle'nin Irak topraklarında Basra Körfezi'ne dökülmesi.\\nÖrnek 3: Kapadokya'daki peribacaları tüf oluşumudur.",
            "• Karadeniz akarsuları kısa, dik ve debisi yüksektir.\\n• En uzun akarsu Kızılırmak'tır.\\n• Ovalar tarımın ve nüfusun yoğunlaştığı alanlardır.",
            "• Kızılırmak'ı Fırat sanmak.\\n• Akdeniz kıyısındaki ovaları Karadeniz akarsularının oluşturduğunu düşünmek.",
            "Türkiye'nin en uzun akarsuyu hangisidir?", 4, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Türkiye'nin en uzun akarsuyu hangisidir?", "Fırat", "Dicle", "Kızılırmak", "Sakarya", "C", "Kızılırmak yaklaşık 1355 km ile Türkiye'nin en uzun akarsuyudur."),
                Q("Doğu Karadeniz akarsularının özelliği nedir?", "Uzun ve yavaş akar", "Kısa, dik ve debisi yüksek akar", "Tamamen kurak mevsim geçirir", "Buharlaşır", "B", "Dar kıyı şeridi ve dik yamaçlar kısa, hızlı akış sağlar."),
                Q("En büyük ovalarımızdan Çukurova hangi bölgededir?", "Karadeniz", "Ege", "Akdeniz (Çukurova)", "Doğu Anadolu", "C", "Çukurova, Toroslar ile Akdeniz arasında yer alır.")
            ],
            [
                E("Kızılırmak ile Fırat'ı döküldükleri yer açısından ayırınız.", "İç vs dış drenaj.", "Kızılırmak büyük ölçüde iç drenaja sahiptir; Fırat Basra Körfezi'ne (denize) dökülür.", "Fırat-Tigris havzası dış akışlıdır."),
                E("Karadeniz kıyısındaki yaylaların oluşumunu açıklayınız.", "Yükseklik ve iklim.", "Karadeniz Dağları'nın yükseklik kuşakları serin yayla iklimi oluşturur.", "Yayla, yükseklikle ılımanlaşan yer şeklidir.")
            ]),

        Topic("tyt-cog-05", "tyt-cografya", "Doğal Afetler ve Çevre Sorunları",
            "Deprem, sel, erozyon, çığ ve iklim değişikliğinin nedenleri, önlemleri.",
            "Afet türlerini nedenleriyle ayırır, önleme yollarını önerirsin.",
            "Türkiye'nin Yer Şekilleri ve Akarsuları.",
            "Deprem, yer kabuğundaki fay hareketleriyle oluşur; Türkiye deprem kuşağındadır (Kuzey Anadolu ve Doğu Anadolu fayları). Önlem: sağlam zemin, depreme dayanıklı yapı, tahliye planı.\\n\\nSel, yoğun yağış veya hızlı erime sonucu akarsu yataklarının taşmasıdır; erozyon toprak kaybıdır (rüzgâr, su, aşırı otlatma). Çığ, dik yamaçlarda kar kütlelerinin kaymasıdır.\\n\\nÇevre sorunları: hava kirliliği, orman yangınları, iklim değişikliği (sera gazları), çölleşme. Önlemler: erozyona karşı teraslama ve ağaçlandırma, orman yangınına karşı gözetleme, yenilenebilir enerji kullanımı.",
            "Örnek 1: 1999 Marmara depremi Kuzey Anadolu fay hattı üzerindedir.\\nÖrnek 2: Toroslar'daki orman yangınları yaz kuraklığıyla artar.\\nÖrnek 3: Aşırı otlatma erozyonu hızlandırır.",
            "• Deprem afet değil, doğa olayıdır; kayıptan sorumlu yapıdır.\\n• Erozyonun üç nedeni: su, rüzgâr, insan etkisi.\\n• İklim değişikliğinin başlıca nedeni sera gazı salımıdır.",
            "• Depremi doğal afet sayıp tek nedenini fay sanmak (zemin ve yapı da etkilidir).\\n• Erozyonu yalnızca su kaynaklı sanmak.",
            "Deprem riskini azaltmak için yapılar nasıl olmalıdır?", 5, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Doğal afetlerden hangisi yer kabuğu hareketleriyle oluşur?", "Sel", "Deprem", "Çığ", "Erozyon", "B", "Deprem, fay hareketleriyle enerjinin boşalması sonucudur."),
                Q("Toprak kaybına en çok katkı sağlayan insan etkisi hangisidir?", "Ağaç dikimi", "Aşırı otlatma ve ormansızlaşma", "Sürüm", "Sulama", "B", "Bitki örtüsü azalınca kök tutunumu kaybolur."),
                Q("Sera gazlarının artışının temel sonucu nedir?", "Ozon delinmesi", "Küresel ısınma", "Asit yağmuru", "Çölleşme", "B", "Isının hapsedilmesi sıcaklık artışına yol açar.")
            ],
            [
                E("Erozyonu önleyecek üç önlem yazınız.", "Bitki örtüsü ve teras.", "Ağaçlandırma, teraslama, aşırı otlatmayı önleme.", "Kökler toprağı tutar, teras suyu yavaşlatır."),
                E("Deprem anında yapılması gereken ilk üç davranışı yazınız.", "Güvenlik.", "Sağlam masa altına sığın, asansör kullanma, elektrik-üçlü kapatma.", "Sarsıntı bitince binayı terk et.")
            ]),

        Topic("tyt-cog-06", "tyt-cografya", "Nüfus ve Yerleşme",
            "Nüfus artış hızı, göç, nüfus piramidi ve yerleşme türleri.",
            "Nüfus verilerini yorumlar, göç nedenlerini açıklarsın.",
            "Doğal Afetler ve Çevre Sorunları.",
            "Nüfus artışı doğurganlık ve ölüm hızına bağlıdır: gelişmiş ülkelerde artış yavaş (Almanya, Japonya), gelişmekte olanlarda hızlıdır. Türkiye'nin nüfus artışı düşmekle birlikte hâlâ pozitiftir.\\n\\nGöç: kırsaldan kente (iç göç) ve yurtdışına (dış göç). İç göçün nedenleri iş, eğitim, hizmet; sonuçları kentleşme, gecekondulaşma, trafik. Nüfus piramidinde geniş taban genç nüfusu, dar taban yaşlı nüfusu gösterir.\\n\\nYerleşme türleri: kırsal (köy, yayla) ve kentsel (şehir, metropol). Yerleşimleri belirleyen faktörler: su, ulaşım, iklim, kaynaklar.",
            "Örnek 1: Almanya'da yaşlı nüfus oranı yüksektir (dar tabanlı piramit).\\nÖrnek 2: Doğu'dan Batı'ya iç göç en yoğun dönem 1950-1970'dir.\\nÖrnek 3: Sanayi ve hizmet, kentleşmenin itici gücüdür.",
            "• Nüfus artış hızı, doğurganlık - ölüm hızı farkıdır.\\n• İç göç, kırsaldan kentsel alandaki harekettir.\\n• Geniş tabanlı piramit, genç nüfusun çok olduğunu gösterir.",
            "• Göç ile nüfus artışını karıştırmak.\\n• Piramitte geniş tabanı yaşlı nüfus sanmak.",
            "Geniş tabanlı nüfus piramidi neyi gösterir?", 6, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Geniş tabanlı nüfus piramidi hangi özelliği gösterir?", "Yaşlı nüfus fazladır", "Genç nüfus fazladır", "Nüfus azalmıştır", "Göç almamıştır", "B", "Geniş alt bant, yüksek doğum oranını (genç nüfus) gösterir."),
                Q("İç göçün başlıca nedeni hangisidir?", "Doğal afet", "İş ve eğitim olanakları", "İklim değişikliği", "Sınır kapanması", "B", "Kırsaldaki yetersizlikler kente çeker."),
                Q("Aşağıdakilerden hangisi kentleşmenin sonuçlarından biri değildir?", "Gecekondulaşma", "Trafik yoğunluğu", "Nüfus piramidinin genişlemesi", "Kent hizmetlerinde yoğunluk", "C", "Kentleşme piramidi değil, nüfusun dağılımını etkiler.")
            ],
            [
                E("İç göçün iki nedenini ve iki sonucunu yazınız.", "Neden-sonuç.", "Neden: iş, eğitim, hizmet; sonuç: kentleşme, gecekondulaşma.", "Kent nüfusu artar, kırsal boşalır."),
                E("Türkiye'nin nüfus artış hızının düşme nedenini yazınız.", "Doğurganlık.", "Kadınların eğitimi, şehirleşme ve doğum kontrolüyle doğurganlık azalmıştır.", "Ölüm hızı da düşmekle birlikte fark kapanmaktadır.")
            ]),

        Topic("tyt-cog-07", "tyt-cografya", "Türkiye'de Ekonomik Faaliyetler",
            "Tarım, madencilik, sanayi ve turizmin dağılışı; dış ticaret.",
            "Ekonomik faaliyetleri kaynak ve konumla ilişkilendirirsin.",
            "Nüfus ve Yerleşme.",
            "Tarım: buğday İç Anadolu'da, pamuk Çukurova'da, fındık Karadeniz'de, zeytin Ege'de yetişir. Sulama sorunu güneydoğuda önemlidir. Türkiye tarımda kendi kendine yeterlidir ama kuraklık riski taşır.\\n\\nMadencilik: linyit (Afyon, Soma), demir (Divriği), bakır (Maden), krom (Eskişehir). Sanayi: Marmara'da yoğunlaşmıştır (İstanbul, Kocaeli, Bursa); enerji ihtiyacının bir kısmı ithal petrol ve doğal gazla karşılanır.\\n\\nTurizm: kıyı turizmi (Akdeniz-Ege), kültür turizmi (Kapadokya, Efes), kış turizmi (Erzurum, Uludağ). Dış ticarette ithalat-ihracat dengesizliği ve enerji bağımlılığı sorunları öne çıkar.",
            "Örnek 1: Fındık, Karadeniz'in iklimine bağlıdır (sertifika: Giresun).\\nÖrnek 2: Soma ve Afyon linyit havzalarıdır.\\nÖrnek 3: Kocaeli sanayi ve liman kentidir.",
            "• Tarımsal ürün dağılımı iklim ve toprakla belirlenir.\\n• Sanayi Marmara'da yoğunlaşmıştır.\\n• Enerji ithalatı dış ticaret açığını büyütür.",
            "• Her ürünü her bölgede yetiştirmek (yanlış ürün-bölge eşleşmesi).\\n• Sanayinin her yere eşit dağıldığını sanmak.",
            "Fındık üretiminde öncü bölge hangisidir?", 7, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Fındık üretimi en çok hangi bölgededir?", "Akdeniz", "Karadeniz", "İç Anadolu", "Doğu Anadolu", "B", "Karadeniz'in nemli ve serin iklimi fındığa uygundur."),
                Q("Türkiye'nin en yoğun sanayi bölgesi neresidir?", "Marmara", "Ege", "Karadeniz", "Güneydoğu", "A", "İstanbul, Kocaeli ve Bursa sanayinin merkezidir."),
                Q("Dış ticaret açığının başlıca nedeni nedir?", "Turizm geliri", "Enerji (petrol-doğalgaz) ithalatı", "Tarım ihracatı", "Hizmet ihracatı", "B", "Enerji bağımlılığı ithalatı artırır.")
            ],
            [
                E("Bir tarım ürününü yetiştirmek için gereken iki doğal koşulu yazınız.", "İklim ve toprak.", "Uygun sıcaklık-yağış rejimi ve verimli toprak.", "Ürün, koşullara göre seçilir."),
                E("Marmara'da sanayinin yoğunlaşmasının iki nedenini yazınız.", "Ulaşım ve pazar.", "Liman/ulaşım avantajı ve büyük tüketim pazarı.", "Tarihî sanayi birikimi de etkilidir.")
            ]),

        Topic("tyt-cog-08", "tyt-cografya", "Küresel Bağlantılar ve Çevre Bilinci",
            "Küreselleşme, ulaşım ağları, uluslararası iş birliği ve sürdürülebilirlik.",
            "Küresel ilişkileri ve çevre bilincini örneklerle açıklarsın.",
            "Türkiye'de Ekonomik Faaliyetler.",
            "Küreselleşme, ülkelerin ekonomik-siyasi-kültürel olarak birbirine bağlı olmasını ifade eder. Ulaşım ağları (İpek Yolu, Kuzey-Güney Koridoru, hava hatları) ve iletişim teknolojileri bu bağı güçlendirir.\\n\\nUluslararası iş birliği: BM, NATO, AB, OECD, İİT. Türkiye'nin üyelikleri ve komşuluk ilişkileri jeopolitik önem taşır.\\n\\nSürdürülebilir kalkınma, bugünün ihtiyacını gelecek nesillerin hakkından çalmadan karşılamaktır. Çevre bilinci: yenilenebilir enerji, geri dönüşüm, karbon ayak izi, yeşil binalar. İklim değişikliğiyle mücadelede bireysel ve toplumsal sorumluluk ortaktır.",
            "Örnek 1: Konteyner gemileri ve hava kargo, küresel ticareti taşır.\\nÖrnek 2: Paris Anlaşması, karbon salımını azaltmayı hedefler.\\nÖrnek 3: Geri dönüşüm, kaynak tüketimini düşürür.",
            "• Küreselleşme yalnızca ekonomik değildir (kültürel-siyasi).\\n• Sürdürülebilirlik, kaynakları gelecek nesillere de bırakmaktır.\\n• Ulaşım teknolojisi, uzaklığı ekonomik olarak kısaltır.",
            "• Sürdürülebilirliği kalkınma karşıtı sanmak.\\n• Küreselleşmeyi yalnızca internetle sınırlamak.",
            "Sürdürülebilir kalkınmanın temel ilkesi nedir?", 8, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sürdürülebilir kalkınmanın temel ilkesi nedir?", "Bugünün ihtiyacını gelecek nesillerin hakkından çalmadan karşılamak", "Kaynakları hızla tüketmek", "Yalnızca sanayiyi büyütmek", "Göçü durdurmak", "A", "WCED tanımı: gelecek nesillerin ihtiyacı korunur."),
                Q("Küreselleşmenin en güçlü taşıyıcısı hangisidir?", "Ulaşım ve iletişim teknolojileri", "Sınır duvarları", "Yerel pazarlar", "Kırsal nüfus", "A", "Hızlı taşıma ve internet bağımlılığı güçlendirir."),
                Q("Aşağıdakilerden hangisi çevre bilinci davranışlarından biridir?", "Tek kullanımlık plastik", "Geri dönüşüm", "Kömür yakımı", "Aşırı otlatma", "B", "Geri dönüşüm kaynak tüketimini ve atığı azaltır.")
            ],
            [
                E("Küreselleşmenin iki olumlu ve bir olumsuz etkisini yazınız.", "Fırsat ve risk.", "Olumlu: ticaret, teknoloji transferi; olumsuz: yerel kültürün kaybı.", "Ekonomik bağımlılık da risktir."),
                E("Birey olarak karbon ayak izini azaltacak iki davranış yazınız.", "Enerji ve ulaşım.", "Toplu taşıma kullanımı, enerji tasarrufu (LED, sıcaklık ayarı).", "Geri dönüşüm ve yerel ürün tüketimi de katkı sağlar.")
            ]),

        // ---------------- AYT MATEMATİK ----------------
        Topic("ayt-mat-01", "ayt-matematik", "Polinomlar ve İkinci Dereceden Denklemler",
            "Polinom bölmesi, kalan teoremi, diskriminant (Δ) ve kök-katsayı ilişkisi.",
            "P(a) ile kalanı hızlıca bulursun; Δ = b² - 4ac ile kök varlığını incelersin.",
            "Cebirsel ifadeler ve denklemler.",
            "P(x) polinomunun (x - a) ile bölümünden kalan P(a)'dır. ax² + bx + c = 0 denkleminde Δ = b² - 4ac > 0 ise iki farklı reel kök, Δ = 0 ise çakışık iki kök, Δ < 0 ise reel kök yoktur. Kökler toplamı x₁+x₂ = -b/a, çarpımı x₁·x₂ = c/a'dır.",
            "Örnek: x² - 5x + 6 = 0 denkleminde x₁+x₂ = 5, x₁·x₂ = 6 (kökler 2 ve 3).",
            "• Polinomda üsler mutlaka doğal sayı (0, 1, 2, ...) olmalıdır.\n• Çift katlı kökte Δ = 0'dır.",
            "• x⁻¹ veya √x içeren ifadeyi polinom sanmak.\n• Kökler toplamındaki eksi işaretini (-b/a) unutmak.",
            "P(x) = x³ - 2x + 4 polinomunun (x - 2) ile bölümünden kalanı bulunuz.", 1, 30,
            ["mebi", "ogm-yks"],
            [
                Q("P(x) = x² + 3x - 5 polinomunun (x - 1) ile bölümünden kalan kaçtır?", "-1", "1", "3", "9", "A", "P(1) = 1 + 3 - 5 = -1."),
                Q("x² - 7x + 10 = 0 denkleminin kökler toplamı kaçtır?", "-7", "7", "10", "-10", "B", "x₁ + x₂ = -(-7)/1 = 7."),
                Q("ax² + bx + c = 0 denkleminin reel kökü olmaması için koşul nedir?", "Δ > 0", "Δ = 0", "Δ < 0", "a = 0", "C", "Diskriminant sıfırdan küçükse reel kök yoktur.")
            ],
            [
                E("2x² - 8x + 6 = 0 denkleminin kökler çarpımını bulunuz.", "c / a.", "3", "6 / 2 = 3."),
                E("x² - 4x + k = 0 denkleminin çakışık kökü varsa k kaçtır?", "Δ = 0.", "4", "16 - 4k = 0 → k = 4.")
            ]),

        Topic("ayt-mat-02", "ayt-matematik", "Parabol ve Fonksiyon Uygulamaları",
            "Tepe noktası T(r, k), simetri ekseni ve parabolün en büyük/en küçük değeri.",
            "r = -b/(2a) ile tepe noktasını bulursun; grafik yönünü ve eksen kesimlerini yorumlarsın.",
            "Polinomlar ve ikinci dereceden denklemler.",
            "f(x) = ax² + bx + c parabolünde a > 0 ise kollar yukarı (en küçük değer k), a < 0 ise kollar aşağıdır (en büyük değer k). Simetri ekseni x = r = -b/(2a) doğrusudur ve tepe noktası T(r, f(r))'dir.",
            "Örnek: f(x) = x² - 6x + 11 için r = 6/2 = 3, k = f(3) = 9 - 18 + 11 = 2; en küçük değer 2'dir.",
            "• f(0) = c her zaman y eksenini kestiği noktadır.\n• Simetri eksenine eşit uzaklıktaki değerlerin görüntüleri eşittir.",
            "• r = -b/a ile -b/(2a)'yı karıştırmak.\n• a < 0 iken tepe noktasını minimum sanmak.",
            "f(x) = -x² + 4x + 5 parabolünün alabileceği en büyük değeri bulunuz.", 2, 30,
            ["mebi", "ogm-yks"],
            [
                Q("f(x) = x² - 4x + 7 parabolünün tepe noktasının apsisi (r) kaçtır?", "-2", "2", "4", "7", "B", "r = -(-4)/(2·1) = 2."),
                Q("f(x) = x² - 4x + 7 fonksiyonunun alabileceği en küçük değer kaçtır?", "2", "3", "5", "7", "B", "f(2) = 4 - 8 + 7 = 3."),
                Q("y = -2x² + 5x + 1 parabolünün kolları ne yöndedir?", "Yukarı", "Aşağı", "Sağa", "Sola", "B", "Baş katsayı a = -2 < 0 olduğu için kollar aşağıdır.")
            ],
            [
                E("f(x) = x² + 2x - 8 parabolünün y eksenini kestiği noktayı bulunuz.", "x = 0 yaz.", "(0, -8)", "f(0) = -8."),
                E("Tepe noktası T(1, 4) olan f(x) = a(x-1)² + 4 için f(1) kaçtır?", "x = 1 yerine koy.", "4", "Tepe noktasının ordinatı f(1)=4.")
            ]),

        Topic("ayt-mat-03", "ayt-matematik", "Logaritma ve Üstel Fonksiyonlar",
            "Üstel-logaritma dönüşümü, tanım aralığı ve temel logaritma kuralları.",
            "a^x = b ⇔ log_a(b) = x dönüşümünü yaparsın; logaritma özellikleriyle sadeleştirirsin.",
            "Üslü sayılar ve parabol.",
            "a > 0, a ≠ 1 ve b > 0 olmak üzere y = log_a(b) tanımlıdır. Temel kurallar: log_a(x·y) = log_a(x) + log_a(y), log_a(x/y) = log_a(x) - log_a(y), log_a(x^n) = n·log_a(x), log_a(1) = 0 ve log_a(a) = 1.",
            "Örnek: log₂(8) = log₂(2³) = 3. log₃(27) + log₃(3) = 3 + 1 = 4.",
            "• Taban 1 olamaz ve 0'dan büyük olmalıdır.\n• Logaritması alınan ifade daima pozitif (> 0) olmalıdır.",
            "• log(a + b) = log(a) + log(b) sanmak.\n• Tanım aralığını kontrol etmeden kök kabul etmek.",
            "log₂(x - 3) = 4 denklemini sağlayan x değerini bulunuz.", 3, 30,
            ["mebi", "ogm-yks"],
            [
                Q("log₂(32) ifadesinin değeri kaçtır?", "4", "5", "6", "16", "B", "32 = 2⁵ olduğu için log₂(32) = 5."),
                Q("log₅(1) + log₅(5) toplamı kaçtır?", "0", "1", "2", "5", "B", "0 + 1 = 1."),
                Q("log₃(x - 2) ifadesinin en geniş tanım kümesi nedir?", "x > 0", "x ≥ 2", "x > 2", "Tüm reel sayılar", "C", "Logaritma içi sıfırdan büyük olmalıdır: x - 2 > 0 → x > 2.")
            ],
            [
                E("log₁₀(1000) değerini bulunuz.", "1000 = 10³.", "3", "log₁₀(10³) = 3."),
                E("2^x = 16 ise logaritma biçiminde yazınız.", "a^x = b → x = log_a(b).", "x = log₂(16) = 4", "Üs 4'tür.")
            ]),

        Topic("ayt-mat-04", "ayt-matematik", "Diziler ve Limit Temelleri",
            "Aritmetik/geometrik diziler, genel terim ve bir noktada limitin anlamı.",
            "Aritmetik/geometrik dizi terimlerini bulursun; sağdan-soldan limit eşitliğini kontrol edersin.",
            "Fonksiyonlar ve logaritma.",
            "Dizi tanım kümesi pozitif tam sayılar (Z⁺) olan fonksiyondur. Aritmetik dizide ardışık fark d sabittir: a_n = a₁ + (n-1)d. Limitte x bir a değerine sağdan ve soldan yaklaşırken fonksiyon aynı L değerine yaklaşıyorsa lim(x→a) f(x) = L olur.",
            "Örnek: a_n = 3n + 1 dizisinin 5. terimi a₅ = 3·5 + 1 = 16'dır. lim(x→2) (x² + 1) = 5.",
            "• Dizi indisi n ≥ 1 doğal sayıdır.\n• Bir noktada limitin varlığı için sağdan ve soldan limit eşit olmalıdır.",
            "• Sağdan limit ile soldan limit farklıyken limit var sanmak.\n• 0/0 belirsizliğinde çarpanlara ayırıp sadeleştirmeyi unutmak.",
            "İlk terimi 4, ortak farkı 3 olan aritmetik dizinin 10. terimini bulunuz.", 4, 30,
            ["mebi", "ogm-yks"],
            [
                Q("a_n = 2n + 5 dizisinin 4. terimi kaçtır?", "9", "11", "13", "15", "C", "a₄ = 2·4 + 5 = 13."),
                Q("lim(x→3) (x² - 9) / (x - 3) değeri kaçtır?", "0", "3", "6", "Tanımsız", "C", "(x-3)(x+3)/(x-3) sadeleşir; x+3 → 3+3 = 6."),
                Q("Bir noktada limitin var olması için temel şart nedir?", "Fonksiyon o noktada tanımlı olmalı", "Sağdan ve soldan limit değerleri eşit olmalı", "Değer sıfır olmalı", "Grafik doğrusal olmalı", "B", "Sağ limit = Sol limit ise limit vardır.")
            ],
            [
                E("İlk terimi 2, ortak çarpanı 3 olan geometrik dizinin 3. terimi kaçtır?", "a₃ = a₁ · r².", "18", "2 × 3² = 18."),
                E("lim(x→4) (3x - 2) değerini bulunuz.", "Polinomda doğrudan yerine yaz.", "10", "3·4 - 2 = 10.")
            ]),

        Topic("ayt-mat-05", "ayt-matematik", "Trigonometri",
            "Birim çember, trigonometrik fonksiyonlar, toplam-fark ve iki kat açı formülleri.",
            "Trigonometrik ifadeleri dönüştürür, denklemleri çözürsün.",
            "Diziler ve Limit Temelleri.",
            "Birim çemberde açı α için sin α = karşı kenar / hipotenüs, cos α = komşu / hipotenüs, tan α = sin α / cos α olarak tanımlanır. Birim çemberde nokta (cos α, sin α) biçimindedir; buradan sin²α + cos²α = 1 kimliği çıkar.\\n\\nToplam-fark formülleri: sin(a±b) = sin a·cos b ± cos a·sin b; cos(a±b) = cos a·cos b ∓ sin a·sin b. İki kat açı: sin 2a = 2 sin a·cos a, cos 2a = cos²a - sin²a.\\n\\nTrigonometrik denklemler, formüllerle tek değişkene indirgenerek çözülür; çözüm kümesi genellikle periyodiktir (2π eklenir). Yükseklik ve uzaklık problemlerinde eğim açısı, tanjant ile ilişkilendirilir.",
            "Örnek 1: sin 30° = 1/2, cos 60° = 1/2.\\nÖrnek 2: sin(a+b) = sin a cos b + cos a sin b.\\nÖrnek 3: sin 2a = 2 sin a cos a; cos 0 = 1.",
            "• sin² + cos² = 1 kimliği her yerde geçerlidir.\\n• Toplam formülünde işaretler: cos toplamında işaret tersidir (∓).\\n• Tanjant, sinin kosinüse oranıdır.",
            "• cos(a+b) formülünde işaretleri aynı tutmak.\\n• sin 2a ile 2 sin a'yı eşitlemek.",
            "cos(π/3) değeri kaçtır?", 5, 30,
            ["mebi", "ogm-yks"],
            [
                Q("sin²α + cos²α eşitliği nedir?", "0", "1", "2", "sin 2α", "B", "Pisagor kimliği: her açı için 1'e eşittir."),
                Q("cos(a + b) formülü hangisidir?", "cos a·cos b + sin a·sin b", "cos a·cos b - sin a·sin b", "sin a·cos b + cos a·sin b", "sin a·cos b - cos a·sin b", "B", "Kosinüs toplamında işaret eksi olur."),
                Q("sin 2a eşitliği hangisidir?", "2 sin a", "sin a·cos a", "2 sin a·cos a", "sin²a - cos²a", "C", "İki kat açı: sin 2a = 2 sin a cos a.")
            ],
            [
                E("cos(π/3) değerini birim çemberden bulunuz.", "60° cos'unu düşünün.", "1/2", "cos 60° = 1/2 (birim çemberde x koordinatı)."),
                E("sin(a - b) formülünü yazınız.", "İşaretlere dikkat.", "sin a·cos b - cos a·sin b", "Fark formülünde ikinci terim eksi ile çarpılır.")
            ]),

        Topic("ayt-mat-06", "ayt-matematik", "Analitik Geometri",
            "Doğru denklemleri, uzaklık, çember ve parabolün analitik incelenmesi.",
            "Doğru-çember-parabol ilişkilerini denklemle kurarsın.",
            "Trigonometri.",
            "Doğru: y = mx + n; eğim, iki noktadan m = (y₂-y₁)/(x₂-x₁) ile bulunur. İki doğrunun eşitliği: paralelde m₁ = m₂, dikte m₁·m₂ = -1. Nokta-dogru uzaklığı: d = |Ax₀+By₀+C| / √(A²+B²).\\n\\nÇember: (x-a)² + (y-b)² = r²; merkez (a,b), yarıçap r. Merkezden uzaklık, teğet koşulu (d = r) ve kiriş-teğet açıları sorularda yer alır.\\n\\nParabol: y = ax² + bx + c; tepe noktası x = -b/(2a). Genişlik ve derinlik, parabolün yatay kesitlerinden bulunur. Koordinat geometrisinde şekillerin kesişimi, denklem sistemlerinin çözümüdür.",
            "Örnek 1: y = 2x + 3 doğrusunun eğimi 2'dir.\\nÖrnek 2: x² + y² = 25 çemberinin merkezi orindir, r = 5.\\nÖrnek 3: y = x² - 4x + 3 parabolünün tepe noktası (2, -1).",
            "• Eğim, birim yatay ilerlemedeki dikey değişimdir.\\n• Çember denklemi, merkez-yarıçap biçiminde yazılır.\\n• Tepe noktası x = -b/2a formülüyle bulunur.",
            "• Uzaklık formülünde karekökü atlamak.\\n• Diklik koşulunda çarpımı +1 sanmak (−1 olur).",
            "y = 2x - 4 doğrusunun eğimi kaçtır?", 6, 30,
            ["mebi", "ogm-yks"],
            [
                Q("y = 3x + 5 doğrusunun eğimi kaçtır?", "3", "5", "1/3", "-3", "A", "y = mx + n biçiminde m = 3."),
                Q("x² + y² = 49 çemberinin yarıçapı kaçtır?", "49", "7", "24,5", "9,5", "B", "r² = 49 → r = 7."),
                Q("Paralel iki doğrunun eğimleri için ne söylenebilir?", "Çarpımları -1'dir", "Eşittir", "Toplamları sıfırdır", "Ters orantılıdır", "B", "Paralellikte eğimler eşittir.")
            ],
            [
                E("(0,0) ile (6,8) arasındaki uzaklığı bulunuz.", "Pisagor.", "10", "√(36+64) = 10."),
                E("y = x² - 4x + 3 parabolünün tepe noktasını bulunuz.", "x = -b/2a.", "(2, -1)", "x = 4/2 = 2; y = 4 - 8 + 3 = -1.")
            ]),

        Topic("ayt-mat-07", "ayt-matematik", "Türev",
            "Türev kuralları, tepe noktaları, artan-azalan aralıklar ve maksimum-minimum problemleri.",
            "Fonksiyonun türevini alır, tepe ve kritik noktaları belirlersin.",
            "Analitik Geometri.",
            "Türev, bir fonksiyonun anlık değişim hızıdır: f'(x) = lim(h→0) (f(x+h)-f(x))/h. Kurallar: (xⁿ)' = n·xⁿ⁻¹; (c·f)' = c·f'; toplam-fark türevi terim terim alınır. Çarpım: (f·g)' = f'g + fg'; bölüm: (f/g)' = (f'g - fg')/g².\\n\\nf'(x) = 0 olan noktalar kritik noktalardır: burada tepe/çukur, artan-azalan değişir. f' > 0 ise fonksiyon artar, f' < 0 ise azalır. İkinci türev f''(x) > 0 ise çukur (minimum), < 0 ise tepe (maksimum) noktasıdır.\\n\\nUygulamalar: en büyük-küçük değer problemleri, eğim, hız ve optimizasyon.",
            "Örnek 1: f(x) = x³ → f'(x) = 3x².\\nÖrnek 2: f(x) = x² - 4x → f'(x) = 2x - 4 = 0 → x = 2 (kritik nokta).\\nÖrnek 3: f''(2) = 2 > 0 → minimum.",
            "• Türev, anlık değişim hızıdır.\\n• f' = 0 tek başına tepe demek değildir; ikinci türev ile kontrol edilir.\\n• Polinomda üs aşağı iner, üs 1 azalır.",
            "• xⁿ türevinde üssü çarpan yapmayı unutmak.\\n• Negatif türevi artan sanmak.",
            "f(x) = x² türevi nedir?", 7, 30,
            ["mebi", "ogm-yks"],
            [
                Q("f(x) = 3x² + 2x türevi nedir?", "6x + 2", "3x + 2", "6x + 1", "3x²", "A", "Kural: 3·2x + 2 = 6x + 2."),
                Q("f'(x) = 0 olan noktaya ne denir?", "Asimptot", "Kritik nokta", "Kök", "Türevsizlik", "B", "Kritik nokta tepe/çukur adayıdır."),
                Q("f''(x) > 0 olan noktada fonksiyon nasıldır?", "Tepe", "Çukur (minimum)", "Sabit", "Tanımsız", "B", "İkinci türev pozitifse çukur (minimum) vardır.")
            ],
            [
                E("f(x) = x³ - 3x türevini ve kritik noktalarını bulunuz.", "f' = 3x² - 3 = 0.", "f'(x) = 3x² - 3; x = ±1", "3x² = 3 → x² = 1 → x = 1 ve x = -1."),
                E("f(x) = x² fonksiyonunun türevini yorumlayınız.", "Değişim hızı.", "f'(x) = 2x; x > 0'da artan, x < 0'da azalan.", "x = 0'da en küçük değer vardır.")
            ]),

        Topic("ayt-mat-08", "ayt-matematik", "İntegral",
            "Belirsiz ve belirli integral, temel kurallar ve alan hesapları.",
            "Temel fonksiyonların integralini alır, belirli integralle alan hesaplarsın.",
            "Türev.",
            "İntegral, türevin tersidir: F'(x) = f(x) ise ∫f(x)dx = F(x) + c. Temel kurallar: ∫xⁿdx = xⁿ⁺¹/(n+1) + c (n ≠ -1); ∫c dx = cx + c; toplam-fark terim terim integralenir.\\n\\nBelirli integral: ∫[a,b] f(x)dx = F(b) - F(a). Geometrik anlamı, fonksiyonun grafiği, x ekseni ve x = a, x = b doğruları arasında kalan alandır (eksen altı kesimler işaretle dikkate alınır).\\n\\nUygulamalar: birikimli değişim, ortalama değer, alan ve hacim problemleri.",
            "Örnek 1: ∫2x dx = x² + c.\\nÖrnek 2: ∫[0,2] 2x dx = F(2) - F(0) = 4.\\nÖrnek 3: ∫x² dx = x³/3 + c.",
            "• İntegral, türevin tersidir; sabit unutulmaz (+c).\\n• Belirli integralde alt ve üst sınırlar F(üst) - F(alt) biçimindedir.\\n• Alan, eksen altındaki kesimlerde negatif işaretlenir.",
            "• xⁿ integralinde üssü 1 artırmayı unutmak.\\n• Belirli integralde sınır değişimini karıştırmak.",
            "∫3x² dx ifadesinin integrali nedir?", 8, 30,
            ["mebi", "ogm-yks"],
            [
                Q("∫x² dx ifadesi nedir?", "x³/3 + c", "2x + c", "x³ + c", "3x + c", "A", "Üs 1 artırılır ve yeni üsse bölünür."),
                Q("∫[0,3] 2x dx değeri kaçtır?", "3", "6", "9", "12", "C", "F(x) = x²; F(3) - F(0) = 9."),
                Q("Belirli integralin geometrik anlamı nedir?", "Eğimin değeri", "Grafikle ekseni arasında kalan alan", "Tepe noktası", "Türevin değeri", "B", "Alan, sınırlar arasındaki birikimdir.")
            ],
            [
                E("∫(2x + 1) dx ifadesini hesaplayınız.", "Terim terim integral.", "x² + x + c", "∫2x dx = x², ∫1 dx = x."),
                E("∫[1,4] 2x dx değerini bulunuz.", "F(4) - F(1).", "15", "16 - 1 = 15.")
            ]),

        // ---------------- TYT FELSEFE ----------------
        Topic("tyt-fel-01", "tyt-felsefe", "Felsefenin Konusu ve Yöntemi",
            "Felsefenin neyi incelediği, soruların niteliği ve akıl yürütme yöntemi.",
            "Felsefi soruyu gündelik sorudan ayırt edersin; argümanın öncül ve sonucunu bulursun.",
            "Mantık ve temel okuma becerisi.",
            "Felsefe, varlık, bilgi, değer ve akıl hakkında temellendirilmiş sorular sorar. Gündelik soru 'ne yapmalıyım?' derken felsefi soru 'niçin ve hangi gerekçeyle?' diye devam eder.\n\nBir argümanda öncüller iddiayı destekler; sonuç bu öncüllerden çıkar. Öncülleri olmayan veya çelişen argüman zayıftır.",
            "Örnek: 'Her canlı ölür; insan canlıdır; o hâlde insan da ölür' geçerli bir tümdengelimdir.\nÖrnek: 'Bu kalem mavi' gündelik bir gözlem cümlesidir, tek başına felsefi argüman değildir.",
            "• Felsefi soru gerekçe ister.\n• Argümanda öncül → sonuç ilişkisi aranır.\n• Kavramlar tanımlandığında tartışma netleşir.",
            "• Gündelik merak cümlesini felsefi argüman sanmak.\n• Öncül vermeden sonuç yazmak.\n• Kavramları tanımdan bağımsız kullanmak.",
            "'Her insan ölümlüdür' önermesinin gerekçesini ve sonucunu argüman hâline getiriniz.", 1, 20,
            ["ogm-materyal", "khan-tr", "eba"],
            [
                Q("Aşağıdakilerden hangisi felsefi bir soruya örnektir?", "Yarın hava nasıl olacak?", "İyi bir yaşam nedir?", "Bugün kaç sayfa okudun?", "Yemeğin tuzu yeterli mi?", "B", "İyi yaşam, gerekçelendirilmesi gereken bir değer yargısıdır."),
                Q("'Bütün metaller iletkendir; bakır metaldir' argümanının sonucu nedir?", "Bakır da iletkendir", "Bakır değerlidir", "Metaller saydamdır", "Bakır katıdır", "A", "Bütün metaller iletken ve bakır metal olduğuna göre bakır da iletkendir.")
            ],
            [
                E("'İnsan düşünen bir varlıktır' önermesinde kavram tanımının tartışmaya katkısını yazınız.", "Tartışmanın kavram üzerinde yoğunlaşıp yoğunlaşmadığını düşünün.", "Ortak kavram tanımı tartışmayı netleştirir.", "Tartışma 'düşünme' kavramının sınırları üzerinde yoğunlaşır; tanım ortaklaşınca akıl yürütme izlenebilir hâle gelir.")
            ]),

        Topic("tyt-fel-02", "tyt-felsefe", "Bilgi Felsefesi",
            "Bilginin kaynağı, doğruluğu ve sınırları; akıl, deneyim ve sezginin rolü.",
            "Bilgi kuramlarının temel yaklaşımlarını ayırt edersin; doğru bilginin ölçütünü değerlendirirsin.",
            "Felsefenin konusu ve argüman yapısı.",
            "Bilgi felsefesi, 'ne bilebiliriz ve bunu nasıl biliriz?' sorusunu sorar. Akılcılar bilginin aklın apaçık ilkelerine dayandığını, deneyciler ise duyum ve deneyime dayandığını savunur.\n\nDoğru bilgi, çelişmezlik ve gerekçelendirilebilirlik ölçütleriyle değerlendirilir; her kanaat bilgi sayılmaz.",
            "Örnek: 'İki kere iki dört eder' akıl yürütmeyle doğrulanabilir.\nÖrnek: Duyumla algıladığımız nesnenin her koşulda aynı olduğu iddia edilemez; bu nedenle bilgi göreli hâle gelebilir.",
            "• Bilgi, yalnızca inançtan ibaret değildir.\n• Doğruluk, gerekçeyle desteklenmelidir.\n• Akıl ve deneyim birlikte çalışır.",
            "• Bilgiyi yalnızca otoriteye dayandırmak.\n• Duyumun her koşulda yanılmaz olduğunu sanmak.\n• Öznel kanaati nesnel bilgi sanmak.",
            "Akılcı ve deneyci yaklaşımların bilgi kaynağına bakışını karşılaştırınız.", 2, 20,
            ["ogm-materyal", "khan-tr"],
            [
                Q("Bilginin akla dayandığını savunan yaklaşım hangisidir?", "Deneycilik", "Akılcılık", "Öznelcilik", "Relativizm", "B", "Akılcılık, apaçık akıl ilkelerine dayanır."),
                Q("Aşağıdakilerden hangisi bilgi için gerekli ölçütlerden değildir?", "Çelişmezlik", "Gerekçelendirilebilirlik", "Herkesin aynı fikirde olması", "Tutarlılık", "C", "Fikir birliği değil, gerekçe ve tutarlılık esastır.")
            ],
            [
                E("'Ben böyle inanıyorum, o hâlde doğrudur' ifadesindeki hatayı açıklayınız.", "İnanç ile gerekçe arasındaki farkı düşünün.", "İnanç tek başına doğruluk ölçütü değildir.", "Kanaat ancak çelişmezlik ve gerekçeyle desteklendiğinde bilgi iddiası hâline gelir.")
            ]),

        Topic("tyt-fel-03", "tyt-felsefe", "Varlık Felsefesi ve Ahlak",
            "Varlığın temel yapısı, özgürlük ve ahlaki sorumluluk; temel kavramlar.",
            "Varlık ile ahlak arasındaki ilişkiyi kurarsın; özgür iradenin sorumluluk doğurduğunu açıklarsın.",
            "Bilgi felsefesi ve kavram analizi.",
            "Varlık felsefesi, 'ne vardır ve nasıl vardır?' sorusunu inceler. Ahlak felsefesi ise doğru-yanlış ve sorumluluk sorularına odaklanır.\n\nÖzgür irade, seçim yapabilme gücüdür; seçim, sonuçlarıyla birlikte sorumluluk doğurur.",
            "Örnek: 'Var olan her şey maddedir' maddeci bir görüştür.\nÖrnek: Bir eylemin sonucunu öngörebilen özne, o sonuçtan sorumludur.",
            "• Varlık tek bir başlıkta toplanamaz.\n• Sorumluluk, seçim özgürlüğüyle ilişkilidir.\n• Değer yargıları gerekçe ister.",
            "• Varlığı yalnızca maddeyle sınırlamak.\n• Sorumluluğu iradeden bağımsız sanmak.\n• Ahlaki yargıyı kanıtsız kabul etmek.",
            "Özgür irade ile ahlaki sorumluluk arasındaki ilişkiyi açıklayınız.", 3, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Ahlak felsefesinin temel ilgi alanı hangisidir?", "Maddenin yapısı", "Doğru ve yanlış ile sorumluluk", "Gök cisimlerinin hareketi", "Sayıların özellikleri", "B", "Ahlak felsefesi değer ve sorumluluk yargılarını inceler."),
                Q("Özgür iradenin doğal sonucu hangisidir?", "Sorumluluktan muafiyet", "Seçim ve sonuç sorumluluğu", "Zorunlu itaat", "Değişmez kader", "B", "Seçim yapabilen özne, seçiminin sonuçlarından sorumludur.")
            ],
            [
                E("'Her şey maddeden ibarettir' görüşünün temel iddiasını yazınız.", "Maddecilik yaklaşımını hatırlayın.", "Var olan her şeyin maddi olduğu iddiası.", "Bu görüş varlığı yalnızca maddi unsurlarla açıklar; diğer yaklaşımlarla tartışmaya açıktır.")
            ]),

        Topic("tyt-fel-04", "tyt-felsefe", "Mantık ve Argüman Analizi",
            "Hükmün yapısı, koşullu cümleler, geçerli akıl yürütme ve yaygın mantık hataları.",
            "Önermeleri çözümleştirir, geçerli-geçersiz akıl yürütmeleri ayırırsın.",
            "Varlık Felsefesi ve Ahlak.",
            "Hüküm, doğru ya da yanlış olabilen ifadedir. Bileşik hükümler: 've' (ikisi de doğruysa doğru), 'veya' (en az biri doğruysa doğru), 'eğer-öyledir' (koşullu). Koşullu cümlede 'P ise Q' için P ön koşul, Q sonuçtur.\\n\\nAkıl yürütme, hükümlerden yeni hüküm çıkarmaktır. Geçerlilik: biçim doğruysa sonuç, ön koşullar doğru olduğunda kaçınılmazdır. Örneğin modus ponens: 'Eğer P ise Q; P; dolayısıyla Q.'\\n\\nYaygın hatalar: kişiliğe saldırma, dairesel akıl yürütme (kanıtı kendisi kanıt sanma), yanlış ikilem (sanki iki seçenek varmış gibi sunma), örneklerle genelleme yapma.",
            "Örnek 1: 'Yaşlıdır, dolayısıyla yanlıştır' — kişiliğe saldırı.\\nÖrnek 2: 'Kitap doğrudur çünkü yazarı doğrudur; yazarı doğrudur çünkü kitabı doğrudur' — dairesel.\\nÖrnek 3: 'Ya sınavı kazan ya da sınıfta kal; kazanmadın; sınıfta kaldın' — yanlış ikilem her zaman geçerli değildir.",
            "• Geçerlilik, sonuç gerçekten doğru demek değildir; biçimle ilgilidir.\\n• Koşulluda tersini çıkarmak geçersizdir: 'P ise Q'dan 'P değilse Q değil' çıkar.\\n• İddia, gerekçeyle desteklenmediğinde argüman eksiktir.",
            "• 'Eğer P ise Q'yu 'P değilse Q değil' diye okumak.\\n• Tek örnekle genel kural çıkarmak.\\n• Karşı argümanı dinlemeden savunmaya geçmek.",
            "'Ya kazan ya da kaybet; kazanmadı, demek ki kaybetti.' argümanını değerlendiriniz.", 4, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Aşağıdakilerden hangisi dairesel akıl yürütme örneğidir?", "Kanıtı kendisi kanıt olarak sunmak", "Tek bir örnek vermek", "Karşı görüşü çürütmek", "Sonucu özetlemek", "A", "Dairesel akıl, tezini kanıtı olarak kullanır."),
                Q("'Eğer yağmur yağarsa ıslanırız; yağmadı, ıslanmadık.' akıl yürütmesi nasıldır?", "Geçerli modus ponens", "Geçersiz (yanlış kılıf)", "Dairesel", "Kişiliğe saldırı", "B", "'P ise Q, P değilse Q değil' geçersiz formdur."),
                Q("Aşağıdakilerden hangisi yanlış ikilemdir?", "İki seçenek varmış gibi sunmak", "Sonucu özetlemek", "Tanım vermek", "Örnek sıralamak", "A", "Oysa daha seçenekler arasında başkaları olabilir.")
            ],
            [
                E("Modus ponens biçimini yazınız.", "'Eğer P ise Q'.", "P ise Q; P; dolayısıyla Q.", "Ön koşul doğrulanınca sonuç zorunludur."),
                E("Bir argümanda gerekçenin işlevini yazınız.", "İddia-gerekçe ilişkisi.", "İddiyi destekleyen kanıt ya da mantıksal dayanaktır.", "Gerekçe yoksa iddia kanıtsız kalır.")
            ]),

        Topic("tyt-fel-05", "tyt-felsefe", "Sanat Felsefesi",
            "Güzellik kavramı, sanatın tanımı, estetik yargı ve sanatın işlevleri.",
            "Sanat ve güzelliği tanımlar, estetik yargıların özelliklerini açıklarsın.",
            "Mantık ve Argüman Analizi.",
            "Sanat felsefesi 'sanat nedir, güzel nedir?' sorularını inceler. Güzellik, nesnenin özelliginde (simetri, uyum) aranmış (nesnelci) ya da izleyicinin beğenisinde (öznelci) görülmüştür.\\n\\nSanat tanımı tartışmalıdır: sanat eseri, bir niyetle üretilmiş, çağrışımlar uyandıran ifade ürünümüdür. Platon'a göre sanat taklittir; Kant'a göre güzel, amaca bağlı olmayan hoşa gitmedir (öznel-neyse de genel geçerlik iddiası taşır).\\n\\nEstetik yargı, 'güzel'/'çirkin' yargılarıdır; keyfi değil, gerekçe ister. Sanatın işlevleri: duyguları ifade etmek, toplumsal belleği taşımak, eleştiri ve düşüncenin dili olmak.",
            "Örnek 1: Platon: sanat, gerçeğin gölgesinin taklididir.\\nÖrnek 2: Kant: güzel, kendisi için beğenilir.\\nÖrnek 3: Bir tabloya 'güzel' derken gerekçe sunarız (renk uyumu, kompozisyon).",
            "• Güzellik hem nesnel hem öznel boyutta tartışılmıştır.\\n• Estetik yargı, gerekçeli olmalıdır.\\n• Sanat yalnızca süs değildir; anlama aracıdır.",
            "• Sanatı yalnızca zevk meselesi sanmak.\\n• Her beğeniyi estetik yargı sanmak (bireysel hoşlanma ile yargı farklıdır).",
            "Kant'a göre güzel olanın temel özelliği nedir?", 5, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Sanat felsefesinin temel sorusu hangisidir?", "Sanat nedir, güzel nedir?", "Dünya kaç yaşındadır?", "Sayılar nasıl sayılır?", "Hukuk nasıl yazılır?", "A", "Sanat ve güzelliğin tanımı merkezdedir."),
                Q("Güzelliği nesnede arayan görüş hangisidir?", "Öznelcilik", "Nesnelcilik", "Varoluşçuluk", "Aydınlanmacılık", "B", "Nesnelcilik güzelliği nesnenin yapısında (uyum, simetri) görür."),
                Q("Estetik yargı için hangisi doğrudur?", "Tamamen keyfidir", "Gerekçe ister", "Yalnızca bilimcidir", "Ölçülemez ve tartışılmaz", "B", "'Güzel' derken gerekçe sunulur; keyfi beğeni değildir.")
            ],
            [
                E("Sanatın iki toplumsal işlevini yazınız.", "İfade ve bellek.", "Duyguları ifade etmek, toplumsal belleği ve eleştiriyi taşımak.", "Sanat, kültürün aktarım aracıdır."),
                E("'Bu eser güzeldir' yargısında aranan gerekçeye iki örnek yazınız.", "Uyum ve kompozisyon.", "Renk uyumu, oran-simetri, özgün anlatım.", "Gerekçe, yargıyı savunulabilir kılar.")
            ]),

        Topic("tyt-fel-06", "tyt-felsefe", "Din Felsefesi",
            "İnanç, dinin kaynağı, dinsel deneyim ve kötülük sorunu gibi klasik tartışmalar.",
            "Din felsefesi sorularını tanımlar, farklı görüşleri karşılaştırırsın.",
            "Sanat Felsefesi.",
            "Din felsefesi, dini inançları felsefi yöntemle inceler: Din nedir? İnanç, kanıt gerektirir mi? Dinsel deneyim kişisel mi ortak mıdır?\\n\\nKlasik tartışmalar: Tanrı'nın varlığı argümanları (kosmolojik, teleolojik/amaçlılık), kötülük sorunu (Tanrı varsa kötülük neden vardır?), din ve bilim ilişkisi (çatışma mı alan ayrımı mı?).\\n\\nİnanç, kanıt olmadan kabul etmek anlamına gelmez; dinsel inançlar için anlam, güven ve yaşam rehberliği boyutları öne çıkar. Felsefi tutum, inançları yargılamak kadar inanmayanın konumunu da anlamayı kapsar; hoşgörü ve karşılıklı anlama esastır.",
            "Örnek 1: Kötülük sorunu: kötülük, kötülüğün olmadığı bir dünya mümkünken neden vardır?\\nÖrnek 2: Teleolojik argüman: evrendeki amaçlılık, bir amaç sahibini işaret eder (tartışmalı).\\nÖrnek 3: Din-bilim ilişkisi için 'alan ayrımı' tezi: biri nasıl, diğeri neden sorusunu sorar.",
            "• Din felsefesi inanç savunuculuğu değil, soru sorma disiplinidir.\\n• Kötülük sorunu, hem teistik hem ateistik yanıtlanır.\\n• Dinsel deneyim, kişisel olduğu kadar kültürle de biçimlenir.",
            "• Felsefi soruyu inanç sınavına çevirmek.\\n• Karşı görüşü dinlemeden özetlemek.",
            "Din felsefesinin 'kötülük sorunu' neyi sorgular?", 6, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Din felsefesinin temel sorularından biri hangisidir?", "İnanç ve kötülük sorunu", "Fonksiyonların grafiği", "Cümle türleri", "Paranın değeri", "A", "İnanç, dinsel deneyim ve kötülük sorunu klasik tartışmalardır."),
                Q("Kötülük sorunu neyi sorgular?", "Evrenin yaşını", "İyiliğe inanan bir varlık varken kötülüğün nedenini", "Sayıların özelliğini", "Hukukun kaynağını", "B", "İyiliğe inanan (Tanrı) ve kötülüğün varlığı arasındaki gerilim."),
                Q("Din ile bilim ilişkisi için 'alan ayrımı' tezi ne der?", "İkisi aynı soruyu sorar", "Biri nasıl, diğeri neden sorusunu sorar", "İkisi de yalnızca deneye dayanır", "Bilim dini reddeder", "B", "Alan ayrımı, soru tiplerinin farklılığını vurgular.")
            ],
            [
                E("Din felsefesinin üç temel sorusunu yazınız.", "Tanım.", "Din nedir? İnanç kanıt ister mi? Kötülük neden vardır?", "Sorular, felsefi yöntemi kullanır."),
                E("Din-bilim ilişkisinde 'çatışma' ile 'alan ayrımı' görüşlerini ayırınız.", "İlişki türü.", "Çatışma: aynı konuda karşıt iddialar; alan ayrımı: farklı soru alanları.", "Çatışma tezi daha tartışmalıdır.")
            ]),

        Topic("tyt-fel-07", "tyt-felsefe", "Siyaset Felsefesi",
            "Adalet, özgürlük, devletin meşruiyeti, toplum sözleşmesi ve demokrasi.",
            "Adalet-özgürlük ilişkisini kurar, devlet meşruiyetini açıklarsın.",
            "Din Felsefesi.",
            "Siyaset felsefesi, birlikte yaşamın kurallarını sorgular: Adalet nedir? Özgürlük sınırsız mıdır? Devlet neden meşrudur?\\n\\nPlaton adaleti, herkesin işini yapması (düzen) olarak görür. Aristoteles adaleti dağıtım (orantı) ve düzeltici adalet olarak ayırır. Liberalizm bireysel özgürlüğü öne çıkarır; toplumcu görüşler eşitliği önceler.\\n\\nToplum sözleşmesi (Hobbes, Locke, Rousseau): bireyler, doğal durumdaki güvensizliği aşmak için haklarından bir kısmını devlete devreder. Meşruiyet, rıza ve adil yönetimle kazanılır. Demokrasi, seçim ve katılım yoluyla yönetimin halkın iradesine dayanmasıdır.",
            "Örnek 1: Locke'ta devlet, bireyin haklarını (yaşam, özgürlük, mülkiyet) korumak için vardır.\\nÖrnek 2: Hobbes'ta güçlü devlet, savaş durumunu sonlandırır.\\nÖrnek 3: Aristotle'e göre adalet, eşit olan eşit, eşit olmayana farklı davranmaktır.",
            "• Özgürlük, başkasının özgürlüğüyle sınırlıdır.\\n• Devletin meşruiyeti, yalnızca güçten değil rızadan doğar.\\n• Adalet, hem dağıtımda hem düzeltmede aranır.",
            "• Adaleti eşitlikle tamamen eşitlemek (orantı da adalettir).\\n• Özgürlüğü sorumsuzluk sanmak.",
            "Toplum sözleşmesi kuramının temel iddiası nedir?", 7, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Toplum sözleşmesi kuramına göre devletin meşruiyeti nereden gelir?", "Güçten", "Bireylerin rızasından", "Soydan", "Gelenekten", "B", "Bireyler haklarının bir kısmını devreder; rıza meşruiyeti kurar."),
                Q("Aristoteles'e göre adalet ne demektir?", "Herkese aynı davranmak", "Eşit olana eşit, eşit olmayana farklı davranmak", "Güçlüyü korumak", "Kuralları hiçe saymak", "B", "Orantılı adalet, farkları adil biçimde gözetir."),
                Q("Liberalizmin öncelikli değeri nedir?", "Bireysel özgürlük", "Devlet yönetimi", "Soy eşitliği", "Gelenek", "A", "Liberalizm bireyin özgürlüğünü temel alır.")
            ],
            [
                E("Özgürlüğün iki sınırını yazınız.", "Hak ve zarar.", "Başkasının özgürlüğü ve başkasına zarar vermemek.", "Sınırsız özgürlük çatışma yaratır."),
                E("Demokrasinin iki temel özelliğini yazınız.", "Seçim ve katılım.", "Yönetim, seçimlerle halkın iradesine dayanır; katılım hakkı tanınır.", "Hesap verebilirlik de esastır.")
            ]),

        Topic("tyt-fel-08", "tyt-felsefe", "Bilim ve Teknoloji Felsefesi",
            "Bilimsel yöntem, bilimin sınırları, paradigma değişimleri ve teknolojinin toplumsal etkisi.",
            "Bilimsel yöntemi tanımlar, teknolojinin etkilerini değerlendirirsin.",
            "Siyaset Felsefesi.",
            "Bilim, gözlem ve deneye dayalı, sınanabilir açıklamalar üreten sistematik bilgi etkinliğidir. Yöntem: soru → gözlem → hipotez → deney → teori. Popper'e göre bilim, yanlışlanabilirlikle ayırt edilir; tek bir karşıt örnek kuramı çökertir.\\n\\nParadigma (Kuhn): bilim, kabul görmüş çerçeveler içinde ilerler; kriz dönemlerinde paradigmalar değişir. Bilimin sınırları: bilim değeri yargılarını, anlam sorularını tek başına çözemez.\\n\\nTeknoloji: bilginin uygulaması; iş kolaylaştırır, iletişimi hızlandırır ama bağımlılık, gizlilik kaybı ve işsizlik gibi sorunlar da doğurur. Etik ilke: teknoloji, insan onuruna ve çevreye saygılı olmalıdır.",
            "Örnek 1: Yanlışlanabilirlik: 'Bütün kuşlar uçar' tek penguenle çökertilir.\\nÖrnek 2: Kuhn'un paradigmaları: Newton'dan Einstein'e geçiş.\\nÖrnek 3: Sosyal medya: iletişim hızlandı, gizlilik riski arttı.",
            "• Bilim, sınanabilir ve yanlışı düzeltilebilir bir etkinliktir.\\n• Bilim, tek başına anlam ve değer sorununu çözemez.\\n• Teknoloji, araçtır; etkisi kullanımına bağlıdır.",
            "• Bilimi mutlak doğruluk sanmak.\\n• Teknolojiyi yalnızca faydalı sanmak (etik boyutu göz ardı edilmemeli).",
            "Popper'e göre bilimselliği belirleyen özellik nedir?", 8, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Popper'e göre bir kuramın bilimsel olmasının ölçütü nedir?", "Yanlışlanabilir olması", "Her zaman doğru olması", "Karmaşık olması", "Eski olması", "A", "Yanlışı gösterilebilen kuram bilimseldir."),
                Q("Bilimsel yöntemin ilk adımı genellikle nedir?", "Sonucu ilan etmek", "Soru ve gözlem", "Teoriyi çürütmek", "Makale yazmak", "B", "Soru, gözlem ve hipotezle başlar."),
                Q("Aşağıdakilerden hangisi teknolojinin olumsuz etkilerinden biridir?", "İletişimin hızlanması", "Gizlilik kaybı ve bağımlılık", "İş kolaylığı", "Bilgiye erişim", "B", "Gizlilik, bağımlılık ve işsizlik riskleri etik değerlendirme gerektirir.")
            ],
            [
                E("Bilimsel yöntemin dört adımını sıralayınız.", "Sıralama.", "Soru → gözlem → hipotez → deney → teori.", "Adımlar döngüsel de tekrarlanabilir."),
                E("Teknolojinin iki faydasını ve bir riskini yazınız.", "Fayda-risk.", "Fayda: hız, erişim; risk: gizlilik kaybı veya bağımlılık.", "Risk, etik ilkelerle yönetilebilir.")
            ]),

        // ---------------- TYT DİN KÜLTÜRÜ ----------------
        Topic("tyt-din-01", "tyt-din-kulturu", "İbadetlerin Temeli: Namaz ve Oruç",
            "Namazın şartları ve orucun anlamı; ibadetin birey ve toplum üzerindeki etkisi.",
            "Namaz ve orucun temel hükümlerini açıklarsın; ibadetin amaçlarını ilişkilendirirsin.",
            "İslam dininin temel kavramları.",
            "Namaz, İslam'ın temel ibadetlerinden biridir; abdest, vakit ve niyet gibi şartlarla yerine getirilir. Oruç ise belirlenen vakitte yeme içmeden uzak durmaktır.\n\nİbadetler yalnızca biçimsel kurallardan ibaret değildir; sabır, disiplin ve paylaşma bilincini geliştirmeyi amaçlar.",
            "Örnek: Namazda abdestin geçerliliği, ibadetin sıhhati için temel şarttır.\nÖrnek: Oruç, açlık duygusunu hatırlatarak paylaşma bilincini güçlendirir.",
            "• Namazın şartları ibadetin geçerliliğini belirler.\n• Oruç belirli zaman diliminde tutulur.\n• İbadetin amacı ahlaki gelişimdir.",
            "• Şartları karıştırmak.\n• İbadeti yalnızca ritüel sanmak.\n• Zaman şartını göz ardı etmek.",
            "Namaz ve orucun ortak ahlaki amacını yazınız.", 1, 20,
            ["ogm-materyal", "eba", "meb-aol"],
            [
                Q("Orucun temel amacı aşağıdakilerden hangisiyle en iyi ilişkilendirilir?", "Yalnızca aç kalmak", "Sabır ve paylaşma bilinci", "Hızlı yemek", "Uyku düzeni", "B", "Oruç, irade ve empati bilincini geliştirmeyi amaçlar."),
                Q("Namazın geçerliliği için temel şartlardan biri hangisidir?", "Abdest", "Hızlı okuma", "Yüksek ses", "Uzun süre", "A", "Abdest, namazın sıhhat şartlarındandır.")
            ],
            [
                E("İbadetlerin bireysel disipline katkısını iki cümle ile açıklayınız.", "Düzen ve irade kavramlarını kullanın.", "Düzen ve irade bilinci kazandırır.", "Belirli vakitlere uymak disiplin; nefsini kontrol etmek irade bilinci kazandırır.")
            ]),

        Topic("tyt-din-02", "tyt-din-kulturu", "Kur'an ve Sünnet",
            "Kur'an'ın kaynağı, Sünnet'in rolü ve ikisinin birlikte değerlendirilmesi.",
            "Kur'an ve Sünnet kavramlarını ayırt edersin; birlikte nasıl başvurulduğunu açıklarsın.",
            "İslam dininin temel kaynakları hakkında ön bilgi.",
            "Kur'an, İslam inancına göre Allah'ın sözlerini içeren kutsal kitaptır. Sünnet, Hz. Muhammed'in söz, fiil ve onaylarını ifade eder.\n\nMüslümanlar ibadet ve ahlak hükümlerinde bu iki kaynağa birlikte başvurur; Sünnet, Kur'an'daki genel ilkelerin uygulanmasını açıklar.",
            "Örnek: Namazın nasıl kılınacağı Sünnet ile ayrıntılanır.\nÖrnek: Kur'an'da geçen genel ahlak ilkeleri günlük hayata Sünnet örnekleriyle aktarılır.",
            "• Kur'an temel kaynaktır.\n• Sünnet, uygulamanın örneğidir.\n• İki kaynak birlikte değerlendirilir.",
            "• Kur'an ve Sünneti birbirinin yerine kullanmak.\n• Sünneti keyfi yorumlamak.\n• Kaynakları tarih bağlamından koparmak.",
            "Kur'an ile Sünnet arasındaki ilişkiyi örnekle açıklayınız.", 2, 20,
            ["ogm-materyal", "meb-aol"],
            [
                Q("Hz. Muhammed'in söz ve fiilleri hangi kavrama karşılık gelir?", "Sünnet", "Kur'an", "Tecvit", "Fıkıh", "A", "Söz, fiil ve onayları Sünnet kavramıyla ifade edilir."),
                Q("İbadet hükümlerinde temel başvuru kaynakları hangileridir?", "Yalnızca gelenek", "Kur'an ve Sünnet", "Yalnızca örf", "Yalnızca akıl", "B", "Temel başvurular Kur'an ve Sünnet'tir.")
            ],
            [
                E("Sünnetin ibadetlerdeki rolünü bir cümle ile yazınız.", "Uygulama örneği kavramını kullanın.", "Genel ilkeleri somut uygulama ile açıklar.", "Sünnet, Kur'an'daki genel ilkelerin nasıl uygulanacağını gösterir.")
            ]),

        Topic("tyt-din-03", "tyt-din-kulturu", "Hz. Muhammed'in Hayatı ve Tebliği",
            "Peygamberlik görevi, Mekke ve Medine dönemi; tebliğ yöntemi ve ahlaki örneklik.",
            "Peygamberlik görevini ve tebliğ sürecinin temel aşamalarını sıralarsın.",
            "Temel İslam tarihi kavramları.",
            "Hz. Muhammed, İslam inancına göre son peygamberdir; tebliğ görevi Mekke ve Medine dönemlerinde farklı koşullar altında yürütülmüştür.\n\nTebliğde sabır, dürüstlük ve ahlaki örneklik ön plandadır; Mekke'de baskıya rağmen mesaj korunmuş, Medine'de toplumsal düzen kurulmuştur.",
            "Örnek: Mekke dönemi daha çok inanç ve ahlak mücadelesi ile anılır.\nÖrnek: Medine dönemi toplumsal sözleşme ve düzenli ibadetlerle ilişkilendirilir.",
            "• Tebliğ sabır ve dürüstlükle yürütülmüştür.\n• Mekke ve Medine dönemleri farklı koşullara sahiptir.\n• Ahlaki örneklik merkezdedir.",
            "• Dönemleri karıştırmak.\n• Tebliği yalnızca savaşla açıklamak.\n• Ahlaki örnekliği göz ardı etmek.",
            "Mekke ve Medine dönemlerinin tebliğ açısından temel farkını yazınız.", 3, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Peygamberlik görevinin temel amacı hangisidir?", "Sadece kurallar koymak", "İnanç ve ahlakı tebliğ etmek", "Siyasi güç kazanmak", "Ticaret yapmak", "B", "Tebliğ, inanç ve ahlakın aktarılmasıdır."),
                Q("Medine dönemiyle en çok ilişkilendirilen gelişme hangisidir?", "Toplumsal düzen ve sözleşmeler", "Yalnızca ticaret", "Yazının icadı", "Takvim değişikliği", "A", "Medine'de toplumsal düzen ve sözleşmeler ön plana çıkar.")
            ],
            [
                E("Tebliğde ahlaki örnekliğin önemini açıklayınız.", "Söz ile davranış arasındaki uyumu düşünün.", "Davranış, sözün inandırıcılığını artırır.", "Peygamberin dürüst ve sabırlı tutumu, tebliğ edilen mesajın kabulünü güçlendirmiştir.")
            ]),

        Topic("tyt-din-04", "tyt-din-kulturu", "İnanç Esasları ve Düşünce",
            "İman esasları, akıl-ölçü ilişkisi ve inanç kavramlarının açıklaması.",
            "İnanç esaslarını kavramlarıyla açıklar, akıl ile inanç ilişkisini değerlendirirsin.",
            "Hz. Muhammed'in Hayatı ve Tebliği.",
            "İslam düşüncesinde inanç esasları; tevhid (tek ilahlık), peygamberlik, kitaplar, melekler, ahiret ve kader gibi temel kavramları içerir. Tevhid, diğer esasların temelidir.\\n\\nAkıl ile inanç ilişkisi tartışmalıdır: akıl, inancın kaynağı değil anlamlandırıcısı olarak görülür; inanç ise hayatı anlamlandıran bir tercih ve güven alanıdır. Felsefi sorgulama, inancın sorgulanmasıyla değil, inancın gerekçelerinin anlaşılmasıyla ilgilidir.\\n\\nKader ve irade ilişkisi de düşünce tarihinde tartışılmıştır: insan sorumludur; sorumluluk, seçim yapabilme kabiliyetine dayanır.",
            "Örnek 1: Tevhid, bütün inanç sistemini bir merkezde toplar.\\nÖrnek 2: Ahiret inancı, dünya yaşamına sorumluluk ve anlam kazandırır.\\nÖrnek 3: İnanç kavramları, günlük dilde ve felsefede farklı anlamlarda kullanılır (kavram analizi).",
            "• Tevhid, İslam inancının temelidir.\\n• İnanç kavramları tanımlanabilir ve tartışılabilir.\\n• Sorumluluk, seçim kabiliyetiyle ilişkilidir.",
            "• İmanı yalnızca duyguya indirgemek.\\n• Akıl ile inancı birbirinin düşmanı sanmak.",
            "İslam inancının temel ilkesi olan tevhid neyi ifade eder?", 4, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Tevhid kavramının temel anlamı nedir?", "İbadet çeşitliliği", "Tek ilahlık", "Toplumsal düzen", "Ahlak kuralları", "B", "Tevhid, Allah'ın birliğini ifade eder."),
                Q("İnanç esasları arasında yer almayan kavram hangisidir?", "Ahiret", "Peygamberlik", "Kitaplar", "Ticaret kuralları", "D", "Ticaret kuralları fıkıh/ahlak alanındadır, inanç esası değildir."),
                Q("İman ile akıl ilişkisi için hangisi söylenebilir?", "Akıl, inancı anlamlandırmada araçtır", "İkisi tamamen çelişir", "Akıl, inancın yerine geçer", "İnanç, akıl dışıdır", "A", "Akıl, inancın gerekçelerini kavramada rol oynar.")
            ],
            [
                E("İman esaslarını dört maddeyle yazınız.", "Hatırlama.", "Tevhid, peygamberlik, kitaplar, melekler, ahiret, kader.", "Esaslar bir bütün olarak ele alınır."),
                E("Sorumluluk kavramı ile seçim kabiliyeti arasındaki ilişkiyi açıklayınız.", "İrade.", "Seçim yapabilen kişi, seçiminin sonuçlarından sorumludur.", "Sorumluluk, özgür iradeye dayanır.")
            ]),

        Topic("tyt-din-05", "tyt-din-kulturu", "İbadetler ve Hayattaki Yeri",
            "Namaz, oruç, zekat ve hac; ibadetin birey ve toplum üzerindeki işlevi.",
            "İbadetleri amaçlarıyla ilişkilendirir, ibadetin hayat katkısını açıklarsın.",
            "İnanç Esasları ve Düşünce.",
            "İbadetler, inancın günlük hayattaki karşılığıdır. Namaz, düzenli ibadetle bireyin zaman ve disiplin kazanmasını sağlar. Oruç, kendini denetleme ve empati duygusunu güçlendirir. Zekat, servetin dolaşımını ve toplumsal dayanışmayı sağlar. Hac, farklı kültürlerden insanları eşitlik duygusuyla birleştirir.\\n\\nİbadetin işlevleri: bireysel boyutta huzur, öz disiplin ve manevi doyum; toplumsal boyutta dayanışma, adalet ve ortak kimlik. İbadet, yalnızca tören değil, ahlaki davranışların da kaynağıdır (dürüstlük, yardımlaşma).",
            "Örnek 1: Zekat, zorunlu bir paylaşım biçimidir; yoksulluğu azaltır.\\nÖrnek 2: Oruçta tutulma, başkasının açlığını anlama fırsatı verir.\\nÖrnek 3: Hac, tüm ibadetlerin en görsel toplumsal buluşmasıdır.",
            "• İbadet, inancın günlük hayattaki pratiğidir.\\n• Zekat, bireysel değil toplumsal bir sorumluluktur.\\n• İbadetin hem bireysel hem toplumsal işlevi vardır.",
            "• İbadetleri yalnızca tören olarak görmek.\\n• Zekatı sıradan bağışla eşitlemek (miktar ve kuralı farklıdır).",
            "Zekatın toplumsal işlevi nedir?", 5, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Oruç ibadetinin bireysel katkısı en çok hangisidir?", "Servet artışı", "Öz denetim ve empati", "Siyasi güç", "Bilimsel bilgi", "B", "Açlığı deneyimleme, kendini denetleme ve başkasını anlama sağlar."),
                Q("Zekatın temel toplumsal işlevi nedir?", "Servetin dolaşımı ve dayanışma", "Eğitim", "Sağlık", "Ulaşım", "A", "Zekat, zenginlikten paylaştırarak yoksulluğu azaltır ve adaleti destekler."),
                Q("Hac ibadetinin öne çıkan özelliği nedir?", "Yalnızca bireysel olması", "Farklı kültürlerden insanların eşit buluşması", "Sadece yerel olması", "Tamamen ekonomik olması", "B", "Hac, farklı milletlerden insanları eşitlik duygusuyla bir araya getirir.")
            ],
            [
                E("İbadetin bireysel ve toplumsal iki işlevini yazınız.", "İki boyut.", "Bireysel: huzur, disiplin; toplumsal: dayanışma, adalet.", "İbadet, inancın günlük yaşama yansımasıdır."),
                E("Zekat ile bağış arasındaki iki farkı yazınız.", "Kural ve amaç.", "Zekat kurallı ve zorunludur; bağış gönüllüdür. Zekat servetten verilir.", "Zekat, adaleti güvenceye alır.")
            ]),

        Topic("tyt-din-06", "tyt-din-kulturu", "Ahlak ve Toplumsal İlişkiler",
            "İyilik-kötülük, dürüstlük, komşuluk, adalet ve toplumsal sorumluluk kavramları.",
            "Ahlaki değerleri örneklerle açıklar, toplumsal sorumluluğu değerlendirirsin.",
            "İbadetler ve Hayattaki Yeri.",
            "Ahlak, insan davranışlarının iyilik-kötülük açısından değerlendirilmesidir. Dürüstlük, adalet, merhamet, sabır ve yardımlaşma, toplumsal yaşamın temel değerleridir.\\n\\nToplumsal ilişkilerde komşuluk hakları, yetim ve yoksula yardım, kul hakkı ve emanet koruma gibi ilkeler öne çıkar. Adalet, herkese hakkını vermek; merhamet, acıları hafifletmeye çalışmaktır.\\n\\nAhlaki eğitim, yalnızca kural öğretimi değil, doğru davranışı seçen bir karakterin oluşumunu amaçlar. Sorumluluk bilinci, bireyin topluma karşı yükümlülüklerini de kapsar (çevre, kaynaklar, gelecek nesiller).",
            "Örnek 1: Dürüstlük, ticarette ve günlük ilişkide güveni korur.\\nÖrnek 2: Komşuya yardım, toplumsal dayanışmanın en yakın alanıdır.\\nÖrnek 3: Emanet, verilen görevin korunup geri teslim edilmesidir.",
            "• Ahlak, yalnızca bireysel değil toplumsal bir meseledir.\\n• Adalet ile merhamet birbirini tamamlar.\\n• Sorumluluk, gelecek nesillere karşı da vardır.",
            "• Ahlaki kuralı, davranışın gerekçesiz kopyası sanmak.\\n• Yardımı yalnızca para olarak görmek.",
            "Toplumsal dayanışmayı güçlendiren temel ahlaki değerlerden ikisini yazınız.", 6, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Ahlakın temel konusu nedir?", "Doğru ve yanlış davranışların değerlendirilmesi", "Sayıların özellikleri", "Doğa olayları", "Tarihsel olaylar", "A", "Ahlak, iyilik-kötülük açısından davranışı inceler."),
                Q("Komşuluk hakları hangi amacı taşır?", "Toplumsal dayanışmayı güçlendirmek", "Vergi toplamak", "Eğitim vermek", "Sınır korumak", "A", "Yakın çevreye yardım, güven ve dayanışma sağlar."),
                Q("Emanet kavramının anlamı nedir?", "Bir şeyi geçici olarak alıp korumak ve geri vermek", "Bağış yapmak", "Vergi ödemek", "Alışveriş yapmak", "A", "Emanet, verilen görevin sorumluluğunu taşımaktır.")
            ],
            [
                E("Adalet ile merhametin ilişkisini açıklayınız.", "Tamamlayıcılık.", "Adalet hakkı korur, merhamet acıyı hafifletir; ikisi birlikte adil toplumu kurar.", "Yalnızca adalet sert, yalnızca merhamet düzensiz olabilir."),
                E("Bireyin topluma karşı iki sorumluluğunu yazınız.", "Sorumluluk.", "Çevreyi ve kaynakları korumak, gelecek nesilleri düşünmek.", "Sorumluluk, yalnızca bugünü değil yarını da kapsar.")
            ]),

        Topic("tyt-din-07", "tyt-din-kulturu", "Din ve Hayat",
            "Dinin günlük hayat, aile, çalışma ve anlam arayışındaki rolü; din-ahlak ilişkisi.",
            "Dinin hayatı nasıl anlamlandırdığını örneklerle açıklarsın.",
            "Ahlak ve Toplumsal İlişkiler.",
            "Din, bireyin hayatına anlam, yön ve değer kazandırır: doğum-ölüm gibi eşik olayları, aile hayatı, çalışma etiği ve toplumsal kimlik din ile ilişkilendirilir.\\n\\nDin ile ahlak ilişkisi tartışılmıştır: bir görüşe göre ahlak dinin kaynağıdır, diğerine göre din ahlakı pekiştirir. Her iki görüşte de ortak nokta, iyi davranışın toplumsal hayatta korunmasıdır.\\n\\nÇağdaş tartışmalar: gelenek ile modernlik, dinin kamu alanındaki yeri, dindar bireyin bilim ve demokrasiyle ilişkisi. Hoşgörü, farklı inanç ve yaşam biçimlerine saygı duymayı; diyalog, ortak değerler üzerinden anlayışı geliştirme çabasını ifade eder.",
            "Örnek 1: Ailedeki emanet ve saygı, dinin günlük hayattaki yansımasıdır.\\nÖrnek 2: Çalışma etiğinde dürüstlük, hem dinsel hem ahlaki bir değerdir.\\nÖrnek 3: Hoşgörü, farklılığı tehdit olarak görmemektir.",
            "• Din, yalnızca ibadet değil hayat anlamıdır.\\n• Hoşgörü, farklılığı kabul etme erdemidir.\\n• Din-ahlak ilişkisi, karşılıklı güçlendirici olabilir.",
            "• Dini, yalnızca ibadethane ile sınırlamak.\\n• Hoşgörüyü kayıtsızlık sanmak.",
            "Hoşgörü kavramının temel anlamı nedir?", 7, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Dinin günlük hayattaki rolü en iyi nasıl tanımlanır?", "Yalnızca camide ibadet", "Hayata anlam, yön ve değer kazandırmak", "Sadece bayramlarda hatırlanmak", "Ekonomik kurallar koymak", "B", "Din; aile, çalışma, ahlak ve anlam arayışını kuşatır."),
                Q("Din ile ahlak ilişkisi için hangisi söylenebilir?", "İkisi birbirini güçlendirici olabilir", "Hiç ilişkileri yoktur", "Ahlak dini tamamen yok eder", "Din ahlaksızlığı doğurur", "A", "Ortak nokta, iyi davranışın korunmasıdır."),
                Q("Hoşgörü ile ilgili hangisi doğrudur?", "Farklılığı tehdit olarak görmemek", "Kayıtsız kalmak", "Kuralları kaldırmak", "Her şeye razı olmak", "A", "Hoşgörü, farklı inanca saygı duymayı; kayıtsızlık değildir.")
            ],
            [
                E("Dinin aile hayatındaki iki yansımasını yazınız.", "Aile ve değerler.", "Emanet, saygı, büyüklerin hürmeti; çocukların sorumluluğu.", "Aile, değerlerin ilk aktarım alanıdır."),
                E("Diyaloğun topluma katkısını açıklayınız.", "Anlayış.", "Ortak değerler üzerinden farklı gruplar arasında güven ve anlayış gelişir.", "Diyalog, çatışmayı azaltır.")
            ]),

        Topic("tyt-din-08", "tyt-din-kulturu", "Dinler ve Hoşgörü Kültürü",
            "Diğer dinlerin temel özellikleri, dinler arası diyalog ve hoşgörü kültürü.",
            "Başka dinleri temel özellikleriyle tanır, hoşgörü kültürünü değerlendirirsin.",
            "Din ve Hayat.",
            "Dinler tarihi, farklı inanç sistemlerinin ortak ve ayrışan yönlerini ortaya koyar. Hristiyanlık, Yahudilik ve İslam gibi monoteist dinler ortak kökenlere sahiptir; ibadet, ahlak ve ahiret gibi konularda benzerlikler ve farklılıklar bulunur.\\n\\nDinler arası diyalog, karşılıklı anlama ve ortak değerler (adalet, merhamet, dürüstlük) üzerinden yürütülür. Hoşgörü kültürü, inanç özgürlüğünü ve farklı yaşam biçimlerine saygıyı korur; nefret söylemi ve ayrımcılıkla mücadele eder.\\n\\nOrtak insanlık değeri, tüm dinlerin paylaştığı evrensel ilkeleri vurgular: insan onuru, çevre sorumluluğu, yardımlaşma. Dinler arası yanlış anlaşımlar, genelleme ve ön yargıdan kaynaklanır; doğru bilgi ve yüz yüze temas bunları azaltır.",
            "Örnek 1: Monoteist dinler tek ilahlık inancını paylaşır.\\nÖrnek 2: Ortak değerler üzerinden diyalog kurulur (adalet, merhamet).\\nÖrnek 3: Hoşgörü, inanç özgürlüğünün korunmasıdır.",
            "• Dinler arasında hem benzerlik hem farklılık vardır.\\n• Hoşgörü, kayıtsızlık değil saygılı anlayıştır.\\n• Yanlış anlama, genelleme ve ön yargıdan doğar.",
            "• Farklı dinleri birbirinin kopyası sanmak.\\n• Hoşgörüyü her şeye razı olmakla karıştırmak.",
            "Dinler arası diyaloğun temel dayanağı nedir?", 8, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Monoteist dinlerin ortak özelliği nedir?", "Tek ilahlığa inanmak", "Aynı ibadet biçimini kullanmak", "Aynı dili konuşmak", "Aynı tarihi paylaşmak", "A", "Monoteizm, tek bir Allah'a inanmayı ifade eder."),
                Q("Dinler arası diyaloğun temel dayanağı nedir?", "Ortak insanlık değerleri", "Siyasi anlaşma", "Ekonomik iş birliği", "Aynı gelenek", "A", "Adalet, merhamet, dürüstlük gibi ortak değerler diyalogu taşır."),
                Q("Hoşgörü kültürü ile ilgili hangisi doğrudur?", "İnanç özgürlüğünü ve saygıyı korur", "Tüm kuralları kaldırır", "Farklılığı görmezden gelir", "Yalnızca kendi inancını kabul eder", "A", "Hoşgörü, farklı inanç ve yaşam biçimlerine saygıdır.")
            ],
            [
                E("Başka dinleri tanırken dikkat edilecek iki ilkeyi yazınız.", "Saygı ve doğru bilgi.", "Ön yargıdan kaçınmak, doğru bilgi edinmek.", "Yüz yüze temas yanlış anlaşımları azaltır."),
                E("Ortak insanlık değerlerine iki örnek yazınız.", "Evrensel.", "İnsan onuru, çevre sorumluluğu, yardımlaşma.", "Bu değerler dinlerin çoğunda paylaşılır.")
            ]),

        // ---------------- AYT FİZİK ----------------
        Topic("ayt-fiz-01", "ayt-fizik", "Vektörler ve Kuvvet",
            "Vektörel büyüklükler, bileşke kuvvet ve denge; adım adım kuvvet analizi.",
            "Vektörleri bileşenlerine ayırırsın; bileşke kuvveti hesaplarsın.",
            "TYT fizik: kuvvet ve hareket temel bilgileri.",
            "Kuvvet vektörel bir büyüklüktür; yönü ve doğrultusu vardır. Bileşenlerine ayırmak için cos ve sin kullanılır.\n\nBirden fazla kuvvetin bileşkesi, vektörlerin toplamıdır; denge durumunda bileşke sıfırdır.",
            "Örnek: 3 N doğu ve 4 N kuzey kuvvetinin bileşkesi 5 N'dir (3-4-5 üçgeni).\nÖrnek: Aynı noktaya zıt yönlü eşit kuvvetler denge hâli oluşturur.",
            "• Vektör toplamı skaler toplam değildir.\n• Bileşenler cos/sin ile bulunur.\n• Denge için bileşke sıfırdır.",
            "• Yönü dikkate almadan toplamak.\n• Bileşenlerde cos/sin karıştırmak.\n• Birimi ihmal etmek.",
            "5 N kuzey ve 5 N doğu kuvvetinin bileşkesini bulunuz.", 1, 25,
            ["ogm-yks", "khan-tr", "eba"],
            [
                Q("3 N ve 4 N dik kuvvetlerin bileşkesinin büyüklüğü kaç N'dir?", "5", "7", "1", "12", "A", "Pisagor: √(3²+4²)=5."),
                Q("Dengede olan bir cisme etki eden bileşke kuvvet kaçtır?", "Sıfır", "Ağırlık", "Sürtünme", "Bir", "A", "Denge, bileşkenin sıfır olması demektir.")
            ],
            [
                E("6 N doğu ve 8 N kuzey kuvvetinin bileşkesini bulunuz.", "Dik bileşenleri düşünün.", "10 N", "√(6²+8²)=√100=10 N.")
            ]),

        Topic("ayt-fiz-02", "ayt-fizik", "İş ve Enerji",
            "İş, kinetik ve potansiyel enerji; enerji korunumu.",
            "İş-enerji teoremini uygularsın; enerji dönüşümlerini açıklarsın.",
            "Kuvvet ve hareket; temel enerji kavramları.",
            "İş, kuvvetin yer değiştirme doğrultusundaki bileşeniyle yapılan büyüklüktür: W = F·x·cosα. Kinetik enerji hareketle, potansiyel enerji konumla ilişkilidir.\n\nSürtünmesiz sistemlerde toplam mekanik enerji korunur; sürtünme varsa mekanik enerji ısıya dönüşür.",
            "Örnek: 2 kg cisim 5 m/s hızla hareket ediyorsa kinetik enerji 25 J'dir.\nÖrnek: h yüksekliğindeki cismin potansiyel enerjisi mgh'dir.",
            "• İş skaler büyüklüktür.\n• Enerji yoktan var edilemez, dönüşür.\n• Sürtünme mekanik enerjiyi azaltır.",
            "• cosα'yı ihmal etmek.\n• Enerjiyi birim olmadan yazmak.\n• Kinetik ve potansiyeli karıştırmak.",
            "10 kg cisim 3 m yükseklikten bırakıldığında potansiyel enerjisini hesaplayınız (g=10).", 2, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("2 kg cismin 5 m/s hızı için kinetik enerjisi kaç J'dir?", "25", "50", "10", "100", "A", "½·2·5²=25 J."),
                Q("Sürtünmesiz sistemde toplam mekanik enerji için ne doğrudur?", "Korunur", "Her zaman artar", "Her zaman azalır", "Sıfırdır", "A", "Sürtünme yoksa mekanik enerji korunur.")
            ],
            [
                E("1 kg cisim 4 m yükseklikteyken potansiyel enerjisini hesaplayınız (g=10).", "mgh formülünü kullanın.", "40 J", "1·10·4=40 J.")
            ]),

        Topic("ayt-fiz-03", "ayt-fizik", "Elektrik Alan ve Potansiyel",
            "Noktasal yüklerin alanı, potansiyel ve iş ilişkisi.",
            "Elektrik alan şiddetini ve potansiyel farkını hesaplarsın.",
            "Temel elektrik yükü ve kuvvet bilgisi.",
            "Noktasal yük çevresinde elektrik alan, birim yüke etki eden kuvvettir: E = k·Q/r². Elektrik potansiyeli ise birim yük başına potansiyel enerjidir.\n\nEş potansiyel yüzeylerde potansiyel sabittir; alan çizgileri yüksek potansiyelden düşük potansiyele doğrudur.",
            "Örnek: r uzaklığı iki katına çıkarsa alan şiddeti dörtte birine iner.\nÖrnek: Pozitif yük alan çizgileri dışa doğrudur.",
            "• Alan vektörel, potansiyel skaler büyüklüktür.\n• Uzaklık karesiyle ters orantı vardır.\n• Potansiyel referansa göre ölçülür.",
            "• Uzaklığı kare almamak.\n• Alan ve potansiyeli karıştırmak.\n• İşaretleri ihmal etmek.",
            "Noktasal yükten 2r uzaklıktaki alan şiddeti, r uzaklığındaki değerin kaçta kaçı olur?", 3, 25,
            ["ogm-yks", "eba"],
            [
                Q("Yükten uzaklık iki katına çıktığında elektrik alan şiddeti nasıl değişir?", "Dörtte bire iner", "İki katına çıkar", "Değişmez", "Yarıya iner", "A", "E ~ 1/r² olduğundan 2²=4 kat azalır."),
                Q("Eş potansiyel yüzeylerde değişmeyen büyüklük hangisidir?", "Potansiyel", "Alan şiddeti", "Yük", "Masa", "A", "Eş potansiyel yüzeyde potansiyel sabittir.")
            ],
            [
                E("Noktasal yükten 3r uzaklıktaki alanın r'deki alana oranını yazınız.", "1/r² kuralını uygulayın.", "1/9", "E(3r)/E(r) = r²/(3r)² = 1/9.")
            ]),

        Topic("ayt-fiz-04", "ayt-fizik", "Basınç, Akışkanlar ve Gazlar",
            "Sıvı basıncı, akışkan hareketi, ideal gaz yasası ve gaz dönüşümleri.",
            "Basınç ve gaz denklemlerini uygular, akışkan olaylarını açıklarsın.",
            "Elektrik Alan ve Potansiyel.",
            "Sıvı basıncı P = ρgh ile derinliğe bağlıdır; kapalı kaptaki basınç her yöne eşit iletilir (Pascal). Akışkanlarda hız arttıkça basınç azalır (Bernoulli): boru daralınca akış hızı artar, basınç düşer — uçak kaldırma kuvveti bu ilkeyle açıklanır.\\n\\nİdeal gaz yasası: PV = nRT. Sabit hacimde basınç sıcaklıkla (Kelvin) orantılıdır; sabit basınçta hacim sıcaklıkla orantılıdır (Charles). Sıcaklık mutlak ölçekte (K = °C + 273) alınır.\\n\\nHâl değişimi: ısı eklenince sıcaklık artar (mcΔT), hâl değişiminde sıcaklık sabit kalır (gizli ısı). Soğutucu sistemler buharlaştırma-condensation döngüsüyle çalışır.",
            "Örnek 1: 5 m derinlikte su → P = 1000·10·5 = 50.000 Pa.\\nÖrnek 2: PV = nRT'de T sabitken P ile V ters orantılıdır (Boyle).\\nÖrnek 3: Kanat üzerinde hava hızı artar → basınç düşer → kaldırma kuvveti doğar.",
            "• Sıcaklık Kelvin ölçekte alınır (°C + 273).\\n• Bernoulli'de hız artınca basınç azalır.\\n• Hâl değişiminde sıcaklık sabit kalır.",
            "• Basınçta derinliği değil kütleyi kullanmak.\\n• PV = nRT'de °C'yi doğrudan koymak.",
            "10 m derinlikteki suyun basıncı kaç Pa olur? (ρ = 1000, g = 10)", 4, 25,
            ["ogm-yks", "eba"],
            [
                Q("Sıvı basıncı hangi büyüklüklere bağlıdır?", "Kütle ve hız", "Derinlik ve öz kütle", "Yüzey alanı ve sıcaklık", "Hacim ve renk", "B", "P = ρgh; derinlik ve öz kütle belirleyicidir."),
                Q("Sabit sıcaklıkta bir gazın hacmi iki katına çıkarsa basıncı nasıl olur?", "Aynı kalır", "Yarıya iner", "İki katına çıkar", "Dört katına çıkar", "B", "Boyle yasası: PV = sabit → V iki kat, P yarı."),
                Q("Bir akışkanda hız arttığında basınç için ne söylenebilir?", "Artar", "Azalır", "Değişmez", "Sıfırlanır", "B", "Bernoulli ilkesi: hız arttıkça basınç azalır.")
            ],
            [
                E("İdeal gaz yasasını yazınız ve birimi belirtiniz.", "PV = nRT.", "PV = nRT (P: Pa, V: m³, n: mol, R: 8,314, T: Kelvin).", "Sıcaklık mutlak ölçekte olmalıdır."),
                E("Uçakların kaldırma kuvvetini Bernoulli ile açıklayınız.", "Kanat biçimi.", "Kanadın üstünde hava yolu uzun, hız yüksek → basınç düşük; altta basınç yüksek → yukarı kuvvet doğar.", "Fark, kaldırma kuvvetini oluşturur.")
            ]),

        Topic("ayt-fiz-05", "ayt-fizik", "Basit Harmonik Hareket ve Dalgalar",
            "Yay-sarkaç sistemi, periyot-frekans, dalga denklemi ve enerji aktarımı.",
            "Periyot formülleriyle SHO sorularını, dalga büyüklüklerini hesaplarsın.",
            "Basınç, Akışkanlar ve Gazlar.",
            "Basit harmonik hareket (SHO), geri itme kuvveti F = -k·x ile gerçekleşir: merkez konumuna doğru kuvvet, uzaklıkla orantılıdır. Yayda periyot T = 2π√(m/k), sarkaçta T = 2π√(L/g) ile bulunur. Hareket sinusoiddir; hız merkezde en büyük, uçlarda sıfırdır.\\n\\nDalgalar enerji taşır, madde taşımaz. Boyuna dalgalarda titreşim yayılma yönüyle aynıdır (ses), enine dalgalarda dikttir (ışık). İlişkiler: v = λ·f, T = 1/f. Yansıma, kırılma, girişim ve soğulma olayları görülür.\\n\\nSHO'da toplam enerji kinetik + potansiyel = sabittir; en uçta potansiyel enerji maksimum, merkezde kinetik maksimumdur.",
            "Örnek 1: m = 0,5 kg, k = 50 N/m → T = 2π√(0,5/50) ≈ 0,63 s.\\nÖrnek 2: v = 340 m/s, f = 170 Hz → λ = 2 m.\\nÖrnek 3: Sarkaç uzunluğu 4 katlanırsa periyot 2 katına çıkar.",
            "• T = 2π√(m/k): kütle artarsa periyot artar, yay sertleşirse azalır.\\n• Enerji, SHO'da kinetik-potansiyel arasında sürekli dönüşür.\\n• Dalga boyu, bir periyottaki yatay mesafedir.",
            "• Periyot formülünde k ile m'yi karıştırmak.\\n• Dalganın madde taşıdığını sanmak.",
            "Yay sabiti k olan bir yayda kütle iki katına çıkarsa periyot nasıl değişir?", 5, 25,
            ["ogm-yks", "eba"],
            [
                Q("Yay periyodu T = 2π√(m/k) ise k artırılırsa periyot nasıl değişir?", "Artar", "Azalır", "Değişmez", "Karekök artar", "B", "Paydada olduğu için periyot azalır."),
                Q("Basit harmonik hareketin en yüksek hızı hangi noktadır?", "En uç noktada", "Merkez konumunda", "Her yerde eşit", "Sıfır noktasında", "B", "Merkezde potansiyel enerji sıfır, kinetik maksimumdur."),
                Q("Hızı 340 m/s, frekansı 170 Hz olan dalganın boyu kaç metredir?", "0,5", "2", "170", "340", "B", "λ = v/f = 340/170 = 2 m.")
            ],
            [
                E("Yay periyodu formülünü ve bağımlılıklarını yazınız.", "T = 2π√(m/k).", "T = 2π√(m/k); kütle ile artar, yay sabitiyle azalır.", "Sarkaçta T = 2π√(L/g)."),
                E("Boyna ve enine dalgayı bir örnekle ayırınız.", "Yön.", "Ses boyuna (yayılma yönüyle aynı), ışık enine (dikeydir).", "Su dalgası yüzeyde enine karışık davranır.")
            ]),

        Topic("ayt-fiz-06", "ayt-fizik", "Optik: Mercekler, Aynalar ve Dalga Optiği",
            "İnce mercek formülleri, ayna görüntüleri, kırılma ve girişim olayları.",
            "Mercek/ayna formülleriyle görüntü konumunu, girişim koşullarını hesaplarsın.",
            "Basit Harmonik Hareket ve Dalgalar.",
            "İnce mercek: 1/f = 1/a + 1/g (f odak uzaklığı, a cisim, g görüntü). Düz mercek odak dışı cisimler için gerçek-ters görüntü verir; odak noktasının içine (f'ye yakın) koyulan cisim için sanal-düzdür (büyüteç). Çukur mercekte görüntü sanal olabilir.\\n\\nAyna: düz ayna sanal-düzdür ve boyut eşittir; küresel aynada 1/f = 1/a + 1/g geçerli, aynalarda f = R/2. Dik ayna, tersine doğru görüntü oluşturur.\\n\\nDalga optiği: girişim (aynı fazda güçlenme, ters fazda sönme), tek ve çift yarık deneyi, ince filmde renk oluşumu. Kırılmada Snell yasası: n₁·sinθ₁ = n₂·sinθ₂. Tam yansıma, sıkı ortamdan inceye geçerken sınır açısı aşılınca oluşur.",
            "Örnek 1: f = 10 cm, a = 30 cm → 1/g = 1/10 - 1/30 → g = 15 cm.\\nÖrnek 2: Düz aynada görüntü, cismin arkasında eşit uzaklıktadır.\\nÖrnek 3: Tam yansıma, fiber optik kablolarda kullanılır.",
            "• Mercek formülünde f, a ve g işaretli alınabilir (sanal görüntü için g < 0).\\n• Kırılmada ışık sıkı ortama girince normale yaklaşır.\\n• Girişimde yol farkı tam dalga ise güçlenme olur.",
            "• 1/f = 1/a + 1/g'de terimleri karıştırmak.\\n• Tam yansımayı her yüzeyde sanmak.",
            "f = 10 cm olan düz mercekte 30 cm ötedeki cismin görüntüsü kaç cm'dir?", 6, 25,
            ["ogm-yks", "eba"],
            [
                Q("f = 10 cm, a = 30 cm olan düz mercekte görüntü uzaklığı kaç cm'dir?", "5", "15", "20", "40", "B", "1/g = 1/10 - 1/30 = 2/30 → g = 15 cm."),
                Q("Düz ayna için hangisi doğrudur?", "Gerçek ve ters görüntü", "Sanal ve düz görüntü", "Ters görüntü verir", "Boyutu değiştirir", "B", "Düz ayna sanal, düz ve boyutu eşittir."),
                Q("Tam yansıma hangi koşulda gerçekleşir?", "Her yüzeyde", "Sıkı ortamdan inceye geçerken sınır aşılırsa", "Yalnızca havada", "Sadece aynada", "B", "Sınır açısının aşılması gerekir.")
            ],
            [
                E("İnce mercek formülünü yazınız.", "1/f = 1/a + 1/g.", "1/f = 1/a + 1/g (f odak, a cisim uzaklığı, g görüntü).", "Sanal görüntüde g negatif alınır."),
                E("Snell yasasını yazınız.", "Kırılma.", "n₁·sinθ₁ = n₂·sinθ₂", "Kırılma indeksi, ışığın hızını belirler.")
            ]),

        Topic("ayt-fiz-07", "ayt-fizik", "Modern Fizik: Kuantum ve Atom",
            "Fotoelektrik olayı, Planck sabiti, deneysel atom modelleri ve radyoaktiflik.",
            "Enerji-quantum ilişkisini ve modern fizik deneylerini açıklarsın.",
            "Optik: Mercek, Aynalar ve Dalga Optiği.",
            "Planck, ışığın enerjisinin paketler (kantonlar) hâlinde taşındığını öne sürdü: E = h·f. Fotoelektrik olayda, frekansı eşik değerinin üstünde olan ışık elektron koparır; elektronların kinetik enerjisi frekansla artar, ışık şiddetiyle değil — bu, ışığın dalga modelini aşan bir sonuçtur.\\n\\nAtom modelleri: Thomson (şeftali), Rutherford (çekirdekli), Bohr (kademeli enerji seviyeleri). Bohr'da elektron belirli yörüngelerdedir; enerji seviyesi değişince ışık soğurur/yayar (H spektrum serisi).\\n\\nRadyoaktiflik: α, β, ışınları; bozunma yasası N = N₀·e^(-λt), yarı ömür T½ = ln2/λ. Kütle-enerji eşdeğerliği E = mc²; füzyon ve fisyon enerji kaynağıdır.",
            "Örnek 1: E = h·f; h = 6,63×10⁻³⁴ J·s.\\nÖrnek 2: Yüksek frekanslı mor ötesi, elektron koparabilir.\\nÖrnek 3: Karbon-14 yarı ömrü ~5730 yıl, tarihlemede kullanılır.",
            "• Fotoelektrikte kinetik enerji frekansa bağlıdır (şiddete değil).\\n• Bohr modelinde elektron yalnızca belirli yörüngelerdedir.\\n• Yarı ömür, kalan miktarın yarıya inmesi süresidir.",
            "• Enerjiyi frekansla değil şiddetle ilişkilendirmek.\\n• Yarı ömrü tam bozunma sanmak.",
            "Eşik frekansının altında bir ışıkla fotoelektrik olay gerçekleşir mi?", 7, 25,
            ["ogm-yks", "eba"],
            [
                Q("Fotoelektrik olayda elektronun kopması için hangi koşul gerekir?", "Işık şiddeti yeterince yüksek olmalı", "Frekans eşik değerinin üstünde olmalı", "Işık kırmızı olmalı", "Ortam cam olmalı", "B", "E = h·f, eşik enerjisini aşmalıdır."),
                Q("Bohr atom modelinde elektronlar nasıldır?", "Her yerde serbest", "Belirli enerji seviyelerinde yörüngelerdedir", "Çekirdekte bulunur", "Protonlarla çevrilidir", "B", "Kademeli seviyeler, spektrum çizgilerini açıklar."),
                Q("Radyoaktif bozunmada yarı ömür neyi ifade eder?", "Tamamen bitmeyi", "Kalan miktarın yarıya inmesini", "Enerjinin ikiye katlanmasını", "Yeni atom oluşumunu", "B", "T½ sonunda N = N₀/2 olur.")
            ],
            [
                E("Fotoelektrik olayın dalga modelini neden aşdığını yazınız.", "Şiddet-frekans ayrımı.", "Kinetik enerji şiddetten değil frekanstan artar; dalga modeli bunu açıklayamaz.", "Kuantum, ışığın paketlerini gerektirir."),
                E("E = mc² denkleminin anlamını yazınız.", "Kütle-enerji eşdeğerliği.", "Kütle, enerjiye çevrilebilir; ışık hızının karesi dönüşüm katsayısıdır.", "Füzyon-fisyon bu ilkeyle enerji verir.")
            ]),

        Topic("ayt-fiz-08", "ayt-fizik", "Manyetizma ve İndüksiyon",
            "Manyetik alan, manyetik kuvvet, elektromanyetik indüksiyon ve transformatör.",
            "Manyetik kuvvet ve endüksiyon formüllerini uygular, transformatörü açıklarsın.",
            "Modern Fizik: Kuantum ve Atom.",
            "Hareketli yük, manyetik alan içinde kuvvet görür: F = q·v·B·sinθ. Akım geçen tel üzerindeki kuvvet F = B·I·L·sinθ'dur; bu ilke motorların çalışma temelidir. İndüksiyon bobini manyetik akı değiştiğinde emk üretir: ε = -N·ΔΦ/Δt (Lenz yasası, işaret yönü değişime karşıdır).\\n\\nFaraday yasası, jeneratörün ilkesidir: dönme ile manyetik akı değişir, akım oluşur. Transformatörde V₁/V₂ = N₁/N₂; yükselticide voltaj artar, akım azalır (enerji korunumu: P = VI).\\n\\nAlternatif akım, transformatörle uzak iletimde kayıpları azaltır. Mıknatısın alan çizgileri kapalı eğrilerdir; manyetik alan, elektrik alanla birlikte elektromanyetik dalga oluşturur.",
            "Örnek 1: B = 0,5 T, I = 2 A, L = 0,4 m → F = 0,4 N.\\nÖrnek 2: 100 dönüşlü transformatörde 220 V → 22 V.\\nÖrnek 3: Emk, akı değişimiyle doğru, bobin sayısıyla orantılıdır.",
            "• F = BIL·sinθ; tel ile alan dikse maksimum kuvvet.\\n• Transformatörde voltaj oranı sarım oranına eşittir.\\n• Lenz yasası, değişime karşıdır (enerji korunumu).",
            "• Manyetik kuvveti Newton yasasıyla karıştırmak.\\n• Transformatörde akım oranını voltaj oranıyla sanmak.",
            "B = 0,5 T manyetik alana dik 2 A akımlı 0,4 m telin kuvveti kaç N olur?", 8, 25,
            ["ogm-yks", "eba"],
            [
                Q("Manyetik alan içindeki akımlı tele etki eden kuvvet formülü hangisidir?", "F = qvB", "F = BIL", "F = ma", "F = kqQ/r²", "B", "Tel üzerinde F = B·I·L·sinθ."),
                Q("Transformatörde V₁/V₂ oranı neye eşittir?", "Akım oranına", "Sarım (devir) oranına", "Güç oranına", "Direncin oranına", "B", "V₁/V₂ = N₁/N₂."),
                Q("Lenz yasası neyi belirtir?", "Emkinin sıfır olduğunu", "İndüksiyon akımının değişime karşı olduğunu", "Akımın her zaman sabit olduğunu", "Mıknatısın eridiğini", "B", "Değişimi önlemeye çalışan yön seçilir.")
            ],
            [
                E("Elektromanyetik indüksiyon yasasını yazınız.", "Faraday.", "ε = -N·ΔΦ/Δt", "Emk, manyetik akı değişim hızı ile orantılıdır."),
                E("Transformatörün enerji korunumunu açıklayınız.", "P = VI.", "V artarsa akım azalır (idealde P₁ = P₂); kayıplar ısıdır.", "Uzak iletimde yüksek voltaj kayıpları düşürür.")
            ]),

        // ---------------- AYT KİMYA ----------------
        Topic("ayt-kim-01", "ayt-kimya", "Kimyasal Bağlar",
            "İyonik, kovalent ve metalik bağların oluşumu; elektron paylaşımı.",
            "Bağ türlerini elektron diziliminden tahmin edersin.",
            "Atom yapısı ve periyodik sistem.",
            "İyonik bağda elektron aktarımı ile metal-ametal arasında gerçekleşir; kovalent bağda elektron ortaklaşması ile ametal-ametal arasında görülür.\n\nBağların kutupluğu, elektronegatiflik farkıyla ilişkilidir; aynı atomlar arasında apolar kovalent bağ oluşur.",
            "Örnek: NaCl iyonik bağlıdır; elektron aktarımı vardır.\nÖrnek: H₂ molekülünde elektronlar eşit paylaşılır, bağ apolar kovalenttir.",
            "• İyonik bağ elektron aktarımıyla oluşur.\n• Kovalent bağ ortaklaşmayla oluşur.\n• Elektronegatiflik farkı kutupluğu belirler.",
            "• Bağ türlerini yalnızca formülden tahmin etmek.\n• Elektron paylaşımını ihmal etmek.\n• Metal-metali iyonik sanmak.",
            "HCl molekülündeki bağın türünü ve kutuplu olup olmadığını açıklayınız.", 1, 25,
            ["ogm-yks", "khan-tr", "eba"],
            [
                Q("Na ve Cl arasında oluşan bağın türü hangisidir?", "İyonik", "Metallik", "Apolar kovalent", "Hidrojen", "A", "Metal-ametal elektron aktarımı ile iyonik bağ oluşur."),
                Q("Aynı ametaller arasındaki kovalent bağ için ne doğrudur?", "Apolar olabilir", "Her zaman iyoniktir", "Elektron aktarılır", "Bağ oluşmaz", "A", "Aynı atomlar elektronu eşit paylaştığından apolar kovalent bağ oluşur.")
            ],
            [
                E("O₂ molekülündeki bağın türünü yazınız.", "Aynı atomları düşünün.", "Apolar kovalent", "Aynı ametaller elektronu eşit paylaştığından apolar kovalent bağ oluşur.")
            ]),

        Topic("ayt-kim-02", "ayt-kimya", "Çözeltiler ve Derişim",
            "Çözünme, derişim birimleri ve seyreltme; molarite temelleri.",
            "Derişimi hesaplarsın; seyreltme ile yeni derişimi bulursun.",
            "Temel kimya ve birim dönüşümü.",
            "Çözelti, çözünen ve çözücünün homojen karışımıdır. Molarite, çözünenin mol sayısının çözücünün litresine oranıdır: M = n/V.\n\nSeyreltme sırasında çözünen mol sayısı değişmez; M₁V₁ = M₂V₂ bağıntısı kullanılır.",
            "Örnek: 1 mol NaCl içeren 2 L çözelti 0,5 M'dir.\nÖrnek: Su eklemek derişimi azaltır, mol sayısını değiştirmez.",
            "• Molarite mol/litre ile ölçülür.\n• Seyreltmede mol sayısı korunur.\n• Hacim litre cinsinden olmalıdır.",
            "• Hacmi ml ile kullanmak.\n• Seyreltmede mol sayısını artırmak.\n• Çözücü ile çözüneni karıştırmak.",
            "0,5 mol çözünen içeren 2 L çözelti derişimini hesaplayınız.", 2, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("1 mol çözünen içeren 2 L çözelti derişimi kaç M'dir?", "0,5", "2", "1", "0,25", "A", "M = n/V = 1/2 = 0,5 M."),
                Q("Seyreltme sırasında değişmeyen nicelik hangisidir?", "Çözünen mol sayısı", "Hacim", "Derişim", "Renk", "A", "Yalnızca çözücü eklendiğinden mol sayısı sabit kalır.")
            ],
            [
                E("2 mol çözünen içeren 4 L çözelti derişimini bulunuz.", "M = n/V.", "0,5 M", "2/4 = 0,5 M.")
            ]),

        Topic("ayt-kim-03", "ayt-kimya", "Asit-Baz Dengesi",
            "Asit ve bazların özellikleri, pH ve nötralleşme.",
            "Asit-baz çiftlerini ayırt edersin; pH yorumu yaparsın.",
            "Temel asit-baz kavramları.",
            "Asitler proton (H⁺) veren, bazlar proton alan maddelerdir. pH, hidrojen iyonu derişiminin negatif logaritmasıdır; pH 7'nin altı asidik, üstü bazik ortamı gösterir.\n\nNötralleşmede asit ve baz tepkimeye girerek tuz ve su oluşturur.",
            "Örnek: pH 3 asidik, pH 11 bazik çözeltidir.\nÖrnek: HCl + NaOH → NaCl + H₂O nötralleşme tepkimesidir.",
            "• pH logaritmik ölçekte çalışır.\n• Asit proton verir, baz alır.\n• Nötralleşme tuz ve su oluşturur.",
            "• pH'ı doğrusal sanmak.\n• Asit-baz rollerini karıştırmak.\n• Nötralleşmede gaz çıktığını varsaymak.",
            "pH 5 olan bir çözeltinin asidik mi bazik mi olduğunu açıklayınız.", 3, 25,
            ["ogm-yks", "eba"],
            [
                Q("pH 3 olan çözelti için ne söylenebilir?", "Asidiktir", "Baziktir", "Nötrdür", "Tuzludur", "A", "pH 7'den küçük değerler asidik ortamı gösterir."),
                Q("Asit ve bazın nötralleşme tepkimesi genellikle ne oluşturur?", "Tuz ve su", "Yalnızca gaz", "Yalnızca ısı", "Yalnızca çökelti", "A", "Nötralleşme tuz ve su ile sonuçlanır.")
            ],
            [
                E("pH 11 olan çözeltinin özelliğini yazınız.", "pH ölçeğini hatırlayın.", "Baziktir", "pH 7'den büyük olduğundan çözelti baziktir.")
            ]),

        Topic("ayt-kim-04", "ayt-kimya", "Kimyasal Tepkimelerde Hız ve Denge",
            "Tepkime hızı, hız yasası, denge kurulumu ve Le Chatelier ilkesi.",
            "Hız ve denge koşullarını yorumlar, dengenin yönünü tahmin edersin.",
            "Asit-Baz Dengesi.",
            "Tepkime hızı, birim zamanda derişim değişimidir. Hızı etkileyen faktörler: sıcaklık (çarpışma enerjisi artar), derişim, katalizör (enerji bariyerini düşürür, dengeyi değiştirmez) ve yüzey alanı. Hız yasası: hız = k·[A]^m·[B]^n (katsayılar deneyle bulunur, denklem katsayılarından okunmaz).\\n\\nDenge, ileri ve geri tepkime hızlarının eşit olduğu andır: Kc = [ürün]/[hammadde]. Le Chatelier ilkesi: dengeyi etkileyen bir değişim (derişim, sıcaklık, basınç) sistemi, etkiye karşı dengeyi kaydırarak karşılar.\\n\\nSıcaklığın etkisi, tepkimenin ısılı olup olmadığına bağlıdır: ekzotermik tepkimede ısıtma dengeyi geriye kaydırır. Katalizör yalnızca dengeye ulaşma süresini kısaltır.",
            "Örnek 1: N₂ + 3H₂ ⇌ 2NH₃; basınç artırılırsa denge sağa kayar (gaz mol sayısı azalır).\\nÖrnek 2: Ekzotermik tepkimede sıcaklık artırılırsa ürün azalır.\\nÖrnek 3: Katalizör, K değerini değiştirmez.",
            "• Hız katsayıları, denklem katsayılarından türetilmez.\\n• Katalizör denge konumunu değiştirmez.\\n• Le Chatelier, etkiye karşı kaymadır.",
            "• Denklem katsayısını hız katsayısı sanmak.\\n• Basınç etkisini yalnızca molekül sayısına bakmadan tahmin etmek.",
            "N₂ + 3H₂ ⇌ 2NH₃ dengesinde basınç artırılırsa denge nasıl kayar?", 4, 25,
            ["ogm-yks", "eba"],
            [
                Q("Katalizör tepkime hızını nasıl etkiler?", "Yavaşlatır", "Hızlandırır, dengeyi kaydırır", "Hızlandırır, dengeyi değiştirmez", "Hiç etkisi yoktur", "C", "Enerji bariyeri düşer, denge konumu sabit kalır."),
                Q("Le Chatelier ilkesine göre bir dengeye etki edildiğinde ne olur?", "Denge durur", "Sistem etkiye karşı dengeyi kaydırır", "K değeri değişir", "Tepkime durur", "B", "Sistem, değişimi kısmen telafi etmeye çalışır."),
                Q("Sıcaklık artırıldığında ekzotermik bir tepkimenin dengesi nasıl kayar?", "İleri yöne", "Geri yöne", "Değişmez", "Yok olur", "B", "Isı ürün olarak eklendiği için geriye kayar.")
            ],
            [
                E("Tepkime hızını etkileyen dört faktörü yazınız.", "Hız faktörleri.", "Sıcaklık, derişim, katalizör, yüzey alanı.", "Sıcaklık, çarpışma sıklığını ve enerjisini artırır."),
                E("Katalizörün dengeye etkisini açıklayınız.", "Hız vs konum.", "Dengeye ulaşma süresini kısaltır ama K değerini ve denge konumunu değiştirmez.", "Yalnızca hızlandırıcıdır.")
            ]),

        Topic("ayt-kim-05", "ayt-kimya", "Kimyasal Tepkimelerde Enerji",
            "İç enerji, entalpi değişimi, tepkime ısıları ve Hess yasası.",
            "Isıl denklemleri dengeler, Hess yasasıyla entalpi değişimi hesaplarsın.",
            "Kimyasal Tepkimelerde Hız ve Denge.",
            "Tepkimelerde enerji alışverişi ısı olarak gözlenir. Entalpi (H), sistemin ısıl enerjisidir; ΔH < 0 ise ekzotermik (ısı verir), ΔH > 0 ise endotermik (ısı alır). Standart tepkime ısısı, denkleştirilmiş tepkimedeki mol başına değişikliktir.\\n\\nHess yasası: tepkime ısısı, yol bağımsızdır; toplam değişim, ara basamakların toplamıdır. Bond (bağ) enerjileri kullanıldığında: ΔH = bağ enerjileri (hammadde) - bağ enerjileri (ürün).\\n\\nIsıl denklemler, katsayılarla birlikte yazılır; ısı, denklemde ürün gibi ele alınır (ekzotermikte yazılır). Ayrışma, birleşme, yanma ısıları birbirleriyle ilişkilidir.",
            "Örnek 1: C(s) + O₂(g) → CO₂(g), ΔH = -393 kJ/mol (ekzotermik).\\nÖrnek 2: ΔH(toplam) = ΔH₁ + ΔH₂ (Hess).\\nÖrnek 3: Bağ koparmak enerji ister, bağ oluşturmak enerji verir.",
            "• ΔH negatifse ısı üretilir (ekzotermik).\\n• Isıl denklemde katsayılar ısı miktarını da ölçekler.\\n• Hess yasasında yollar toplanabilir.",
            "• Isı ile entalpiyi karıştırmak.\\n• Bağ enerjilerinde işaretleri ters almak.",
            "Ekzotermik bir tepkime için ΔH'nin işareti nedir?", 5, 25,
            ["ogm-yks", "eba"],
            [
                Q("Ekzotermik tepkimede ΔH nasıldır?", "Pozitif", "Negatif", "Sıfır", "Değişkendir", "B", "Isı verildiği için sistem enerji kaybeder."),
                Q("Hess yasasına göre toplam entalpi değişimi nedir?", "Yol bağımsızdır, ara basamakların toplamıdır", "Yalnızca ilk basamağa bağlıdır", "Her yolda farklıdır", "Sıfırdır", "A", "Entalpi, durum fonksiyonudur."),
                Q("Aşağıdakilerden hangisi endotermik tepkime örneğidir?", "Yanma", "Fotosentez", "Sönümleme", "Çökelti oluşumu", "B", "Fotosentez ışık enerjisi alır.")
            ],
            [
                E("Ekzotermik ile endotermik tepkimeyi ΔH açısından ayırınız.", "İşaret.", "Ekzotermik: ΔH < 0 (ısı verir); endotermik: ΔH > 0 (ısı alır).", "İşaret, sistemin enerji yönünü gösterir."),
                E("Hess yasasının pratik avantajını yazınız.", "Yol bağımsızlığı.", "Ölçülmesi zor tepkime ısısı, ölçülebilir ara basamaklardan hesaplanır.", "Entalpi, durum fonksiyonu olduğundan toplanabilir.")
            ]),

        Topic("ayt-kim-06", "ayt-kimya", "Elektrokimya: Redoks ve Pil",
            "Oksidasyon-redüksiyon, yarı reaksiyonlar, galvanik pil ve elektroliz.",
            "Yarı reaksiyonları dengeler, pil ve elektroliz olaylarını açıklarsın.",
            "Kimyasal Tepkimelerde Enerji.",
            "Redoks: oksidasyon elektron kaybı, redüksiyon elektron kazancıdır; elektron kaybı = kazanç (denklik). Yarı reaksiyonlar ayrı yazılır ve elektron sayıları eşitlenerek toplanır.\\n\\nGalvanik pil: kimyasal enerjiyi elektrik enerjisine çevirir. Anotta oksidasyon (elektronlar dış devreye akar), katotta redüksiyon gerçekleşir; indirgenme potansiyeli büyük olan madde katota gelir. Yükselme potansiyelleri toplanarak emk bulunur (E > 0 ise tepkime kendiliğinden ilerler).\\n\\nElektroliz: elektrik enerjisiyle ters tepkime zorlanır; elektrotlarda iyon boşalması olur. Klor-alkali elektrolizi, suyun elektrolizi ve metal çıkarma uygulamaları vardır. Paslanmaz çelik, kaplama ve pil teknolojisi elektrokimidir.",
            "Örnek 1: Zn + Cu²⁺ → Zn²⁺ + Cu; Zn anottur.\\nÖrnek 2: 2NaCl → 2Na + Cl₂ (erimiş tuz elektrolizi).\\nÖrnek 3: Oksidasyon sayısı artan madde oksitlenir.",
            "• Anotta oksidasyon, katotta redüksiyon olur.\\n• Elektronlar anottan katota akar (dış devrede).\\n• Elektroliz, enerji girdisi gerektirir.",
            "• Anot-katot rollerini karıştırmak.\\n• Elektron akış yönünü ters düşünmek.",
            "Galvanik pilde elektronlar hangi elektrottan dışarı akar?", 6, 25,
            ["ogm-yks", "eba"],
            [
                Q("Oksidasyon ne demektir?", "Elektron alma", "Elektron verme", "Proton verme", "Proton alma", "B", "Oksidasyon = elektron kaybı."),
                Q("Galvanik pilde anotta ne gerçekleşir?", "Redüksiyon", "Oksidasyon", "Yalnızca iletkenlik", "Çökelti oluşumu", "B", "Anot, elektronların kaynağıdır (oksitlenir)."),
                Q("Elektroliz için hangisi doğrudur?", "Kendiliğinden olur", "Elektrik enerjisi gerektirir", "Sadece ısıyla olur", "Katalizörle olur", "B", "Ters tepkime enerji ile zorlanır.")
            ],
            [
                E("Redoks tepkimesini iki yarı reaksiyonla yazıp denkleyiniz.", "Elektron eşitleme.", "Örn. Zn → Zn²⁺ + 2e⁻; Cu²⁺ + 2e⁻ → Cu; toplam Zn + Cu²⁺ → Zn²⁺ + Cu.", "Elektron sayıları eşitlenince toplanır."),
                E("Galvanik pil ile elektrolizi ayırınız.", "Enerji yönü.", "Pil: kimyasal → elektrik; elektroliz: elektrik → kimyasal.", "Biri üretir, diğeri tüketir.")
            ]),

        Topic("ayt-kim-07", "ayt-kimya", "Karbon Kimyasına Giriş",
            "Organik bileşikler, fonksiyonel gruplar, hidrokarbonlar ve isimlendirme.",
            "Fonksiyonel grupları tanır, basit organik tepkimeleri açıklarsın.",
            "Elektrokimya: Redoks ve Pil.",
            "Karbon, dört bağ yapabilen ve zincir/halka oluşturabilen elementtir. Hidrokarbonlar: alkanlar (dolu bağ, CₙH₂ₙ₊₂), alkenler (çift bağ, CₙH₂ₙ), alkinler (üçlü bağ, CₙH₂ₙ₋₂). İsimlendirme: en uzun zincir numaralanır, yan grupların konumu en küçük sayıdan yazılır.\\n\\nFonksiyonel gruplar: alkol (-OH), aldehit (-CHO), keton (>C=O), karboksilik asit (-COOH), eter (C-O-C), ester (-COO-). Her grup kendine özgü tepkimeler verir: alkol oksidasyonu aldehide, aldehit karboksilik asite.\\n\\nZararlı/organik kirleticiler, çözücü kullanımı ve doğada parçalanma süreleri çevre kimyasının konusudur. Polimerler ve organik sentez, günlük hayatta ilaç, plastik ve gıda katkı maddeleri olarak yer alır.",
            "Örnek 1: Etanol (C₂H₅OH) aldehit (etanal), sonra asetik asite oksitlenir.\\nÖrnek 2: Etil asetat, ester kokusudur (meyve).\\nÖrnek 3: Alkende çift bağ, addition tepkimelerine olanak tanır.",
            "• Alkanlarda doymuş, alkenlerde doymamış bağ vardır.\\n• Fonksiyonel grup, maddenin kimyasal karakterini belirler.\\n• Numaralandırmada en küçük sayı kuralı uygulanır.",
            "• Alkol ile aldehidi karıştırmak.\\n• Alkane-alken formüllerini karıştırmak.",
            "Alkolün oksidasyonu ilk aşamada hangi grubu oluşturur?", 7, 25,
            ["ogm-yks", "eba"],
            [
                Q("Alkanların genel formülü nedir?", "CₙH₂ₙ", "CₙH₂ₙ₊₂", "CₙH₂ₙ₋₂", "CₙHₙ", "B", "Dolu bağ içerir: CnH2n+2."),
                Q("Bir maddede -OH grubu varsa hangi sınıf olur?", "Aldehit", "Alkol", "Ester", "Eter", "B", "Hidroksil grubu alkolü tanımlar."),
                Q("Alkende bulunan bağ türü nedir?", "Tekli", "Çift", "Üçlü", "Aromatik (yalnız)", "B", "Alkenlerde karbon-karbon çift bağı vardır.")
            ],
            [
                E("Alkan, alken ve alkinin bağ farkını yazınız.", "Bağ türü.", "Alkan tekli, alken çift, alkin üçlü bağ içerir.", "Doygunluk bu bağlarla artar."),
                E("Aldehit ile karboksilik asit arasındaki ilişkiyi açıklayınız.", "Oksidasyon kademesi.", "Aldehit, oksidasyonla karboksilik asite dönüşür (-CHO → -COOH).", "Alkolden aldehide, oradan asite ilerlenir.")
            ]),

        Topic("ayt-kim-08", "ayt-kimya", "Polimerler ve Günlük Hayatta Kimya",
            "Polimerleşme, sentetik-doğal polimerler, gıda katkıları ve çevre etkileri.",
            "Polimer türlerini ayırır, kimyasal ürünlerin günlük hayattaki rolünü değerlendirirsin.",
            "Karbon Kimyasına Giriş.",
            "Polimerler, monomerlerin tekrarlanmasıyla oluşan büyük moleküllerdir. Addition polimerizasyonunda çift bağ açılır (etilen → polietilen); kondensasyonda yan ürün çıkar (nylon, polyester). Sentetik polimerler: plastik, kauçuk, naylon; doğal polimerler: selüloz, protein, DNA.\\n\\nGünlük hayatta kimya: gıda katkı maddeleri (koruyucu, renk verici, kabartıcı), temizlik ürünleri (yüzey aktif maddeler), ilaçlar (aktif madde + yardımcı madde). Etiket okuma, katkı maddelerinin işlevini anlamada temel beceridir.\\n\\nÇevre boyutu: plastikler doğada yüzlerce yıl kalır; geri dönüşüm, biyobozunur malzeme ve azaltma-stratejisi önemlidir. Bilinçli kullanım, hem sağlığı hem çevreyi korur.",
            "Örnek 1: PET şişe, tereftalik asit + etilen glikol kondensasyonuyla oluşur.\\nÖrnek 2: Ksantan gamı, gıda kıvamlaştırıcısıdır.\\nÖrnek 3: Geri dönüşüm, ham madde tüketimini ve atığı azaltır.",
            "• Polimer = tekrar eden monomer birimleri.\\n• Addition ile kondensasyon polimerizasyonu farkı, yan ürün çıkıp çıkmamasıdır.\\n• Doğada kalma süresi, atık yönetiminin merkezindedir.",
            "• Doğal polimer ile sentetiği karıştırmak.\\n• Geri dönüşümü yok etme sanmak.",
            "Aşağıdakilerden hangisi doğal polimerdir?", 8, 25,
            ["ogm-yks", "eba"],
            [
                Q("Aşağıdakilerden hangisi sentetik polimer örneğidir?", "Selüloz", "Protein", "Polietilen", "DNA", "C", "Polietilen, petrokimyasal kaynaklı sentetik bir polimerdir."),
                Q("Kondensasyon polimerizasyonunun özelliği nedir?", "Yan ürün çıkar", "Çift bağ açılır", "Yan ürün çıkmaz", "Sadece ısıtılır", "A", "Su gibi küçük bir molekül açığa çıkar."),
                Q("Plastiğin çevre için temel sorunu nedir?", "Hızlı parçalanması", "Doğada uzun süre kalması", "Geri dönüştürülmemesi hiç", "Suda çözünmesi", "B", "Yüzlerce yıl kalır; azaltma-geri dönüşüm gerekir.")
            ],
            [
                E("Addition ile kondensasyon polimerizasyonunu ayırınız.", "Yan ürün.", "Additionda çift bağ açılır, yan ürün yok; kondensasyonda yan ürün (su) çıkar.", "Nylon kondensasyon, polietilen addition örneğidir."),
                E("Gıda etiketinde bir katkı maddesinin işlevini nasıl anlarsınız?", "Etiket okuma.", "Koruyucu, renk verici, kabartıcı gibi gruplandırmalar işlevi açıklar.", "Bilinçli tüketim için etiket okunmalıdır.")
            ]),

        // ---------------- AYT BİYOLOJİ ----------------
        Topic("ayt-biy-01", "ayt-biyoloji", "Hücre Zarı ve Madde Taşınması",
            "Pasif ve aktif taşıma; difüzyon, ozmoz ve pompa mekanizmaları.",
            "Madde taşınma biçimlerini ayırt edersin; enerji gereksinimini açıklarsın.",
            "Hücre yapısı ve zarın bileşenleri.",
            "Hücre zarı seçici geçirgen bir yapıdır. Difüzyon ve ozmoz enerji harcamadan yoğunluk farkıyla gerçekleşir; aktif taşımada ATP harcanır ve maddeler az yoğun ortamdan çok yoğun ortama taşınabilir.\n\nZardaki proteinler taşıma ve iletişimde görev alır.",
            "Örnek: Oksijenin hücre içine difüzyonu pasif taşımadır.\nÖrnek: Sodyum-potasyum pompasının çalışması ATP gerektirir.",
            "• Pasif taşıma enerji harcamaz.\n• Aktif taşıma ATP kullanır.\n• Ozmoz suyun seçici geçişidir.",
            "• Pasif ve aktif taşımayı karıştırmak.\n• Ozmozu yalnızca suda düşünmek.\n• Zar proteinlerini ihmal etmek.",
            "Aktif taşımada neden ATP harcandığını açıklayınız.", 1, 25,
            ["ogm-yks", "khan-tr", "eba"],
            [
                Q("Difüzyon için hangisi doğrudur?", "Enerji harcanmaz", "ATP gereklidir", "Her zaman aktif taşımadır", "Zar proteinsiz çalışır", "A", "Difüzyon yoğunluk farkıyla kendiliğinden gerçekleşir."),
                Q("Aktif taşımada doğrudan harcanan enerji hangisidir?", "ATP", "Isı", "Işık", "Basınç", "A", "Aktif taşıma ATP enerjisiyle çalışır.")
            ],
            [
                E("Difüzyon ile aktif taşıma arasındaki temel farkı yazınız.", "Enerji gereksinimini düşünün.", "Aktif taşımada ATP harcanır.", "Difüzyon enerji harcamadan, aktif taşıma ATP harcayarak gerçekleşir.")
            ]),

        Topic("ayt-biy-02", "ayt-biyoloji", "Protein Sentezi",
            "Transkripsiyon ve translasyon; DNA, RNA ve ribozom ilişkisi.",
            "Protein sentezinin aşamalarını sıralarsın; nükleik asit rollerini açıklarsın.",
            "Hücre yapısı ve nükleik asitler.",
            "Protein sentezi transkripsiyon ile başlar: DNA'daki bilgi mRNA'ya aktarılır. Translasyonda ribozom, mRNA'daki kodonları okuyarak amino asitleri birleştirir.\n\ntRNA, amino asitleri ribozoma taşır; kodon-antikodon eşleşmesi ile doğru amino asit seçilir.",
            "Örnek: DNA → mRNA transkripsiyondur.\nÖrnek: mRNA → protein translasyonudur.",
            "• Transkripsiyon çekirdekte, translasyon ribozomda gerçekleşir.\n• Kodonlar üçlü nükleotit gruplarıdır.\n• tRNA amino asit taşır.",
            "• Transkripsiyon ve translasyonu karıştırmak.\n• Kodon sayısını tek nükleotit sanmak.\n• tRNA'yı ihmal etmek.",
            "Transkripsiyon ile translasyon arasındaki farkı yazınız.", 2, 25,
            ["ogm-yks", "eba"],
            [
                Q("DNA'dan mRNA sentezi hangi olaydır?", "Transkripsiyon", "Translasyon", "Replikasyon", "Fermantasyon", "A", "DNA bilgisinin mRNA'ya aktarımı transkripsiyondur."),
                Q("Protein sentezinde amino asitleri taşıyan molekül hangisidir?", "tRNA", "mRNA", "DNA", "Ribozom", "A", "tRNA amino asitleri ribozoma taşır.")
            ],
            [
                E("Kodon nedir ve ne işe yarar?", "Üçlü nükleotit grubunu düşünün.", "mRNA'daki üçlü şifre birimidir.", "Kodon, ribozomda okunan ve amino asit seçimini belirleyen üçlü nükleotit dizisidir.")
            ]),

        Topic("ayt-biy-03", "ayt-biyoloji", "Kalıtımın Temelleri",
            "Gen, alel, dominant ve resesif; basit çaprazlamalar.",
            "Dominant ve resesif alelleri ayırt edersin; basit kalıtım oranlarını hesaplarsın.",
            "Hücre bölünmesi ve DNA yapısı.",
            "Kalıtım, karakterlerin genlerle nesilden nesile aktarılmasıdır. Dominant alel fenotipte baskın çıkar; resesif alelin etkisi ancak homozigot hâlinde görülür.\n\nBasit monohibrit çaprazlamada genotip ve fenotip oranları Punnett karesiyle bulunur.",
            "Örnek: Aa × Aa çaprazlamasında 1/4 aa (resesif fenotip) beklenir.\nÖrnek: AA ve aa bireylerin çaprazında tüm döller Aa'dır.",
            "• Dominant alel her zaman görülür.\n• Resesif özellik homozigotta görünür.\n• Genotip ile fenotipi karıştırmamak gerekir.",
            "• Dominant ve resesifi karıştırmak.\n• Fenotip oranını genotip sanmak.\n• Çaprazlamayı eksik yapmak.",
            "Aa × aa çaprazlamasında resesif fenotip oranı nedir?", 3, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Aa × Aa çaprazlamasında resesif fenotip oranı nedir?", "1/4", "1/2", "3/4", "0", "A", "Yalnızca aa genotipi resesif fenotip verir: 1/4."),
                Q("AA ile aa çaprazlamasının tüm dölleri için ne doğrudur?", "Hepsi Aa'dır", "Hepsi AA'dır", "Hepsi aa'dır", "Yarı Aa yarı aa", "A", "Her döle bir A ve bir a aleli geçer.")
            ],
            [
                E("Aa × aa çaprazlamasında genotip oranlarını yazınız.", "Punnett karesi çizin.", "1/2 Aa, 1/2 aa", "Olasılıklar: Aa ve aa eşit orandadır.")
            ]),

        Topic("ayt-biy-04", "ayt-biyoloji", "Sinir Sistemi ve Duyu Organları",
            "Nöron yapısı, sinaps, refleks ve duyu organlarının algı mekanizması.",
            "Sinaps ve refleks kavramlarını açıklar, duyu organlarının işleyişini tanırsın.",
            "Kalıtımın Temelleri.",
            "Sinir sistemi, uyaranları elektrik sinyalleriyle iletir. Duyusal nöron bilgiyi merkeze taşır, motor nöron komutu kaslara iletir; aralarda bağlantı sinapslarla sağlanır. Sinapsta iletim kimyasaldır: kesecikten nörotransmitter salınır, karşı membran depolarize olur.\\n\\nRefleks kemik iliğiyle yapılan istemsiz, hızlı yanıttır (uyaran → duyusal nöron → motor nöron → kas). Bilişsel süreçler (bellek, öğrenme) beyin korteksinde gerçekleşir; korteks hasarı farklı yetenekleri etkiler.\\n\\nDuyu organları: gözde ışık retinadaki çubuk-koni hücreleriyle algılanır; kulakta ses dalgası kulak zarını titreştirir, işitme kıllarına iletilir; dilde tat, burunda koku reseptörleri yer alır. Algı, sinyalin beyinde yorumlanmasıdır.",
            "Örnek 1: Diz kapağı refleksi sıradan bir istemli yanıttır.\\nÖrnek 2: Nörotransmitter, sinaps boşluğuna salınır.\\nÖrnek 3: Görme, ışığın kimyasal sinyale dönüştürülmesidir.",
            "• İletim nöron içinde elektrik, sinapsta kimyasaldır.\\n• Refleks, merkezi sinir sistemi beklenmeden gerçekleşir.\\n• Duyu, reseptör + beyin yorumu bütünüdür.",
            "• Refleksi istemli sanmak.\\n• Sinapsta elektrik iletim olduğunu düşünmek.",
            "Sinaps boşluğunda iletimi sağlayan madde nedir?", 4, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Sinaps boşluğunda sinyal nasıl iletilir?", "Elektrik akımıyla", "Nörotransmitter maddelerle", "Kan dolaşımıyla", "Doğrudan basınçla", "B", "Kesecikten salınan kimyasal, karşı membranı uyarır."),
                Q("Refleksin temel özelliği nedir?", "İstemsiz ve hızlı olması", "Yavaş olması", "Bellekle olması", "Kortekse bağlı olması", "A", "Refleks, omurilik üzerinden hızlı yanıt verir."),
                Q("Gözde ışığı algılayan hücreler hangileridir?", "Keratina hücreleri", "Çubuk ve koni hücreleri", "Tat tomurcukları", "İşitme kılları", "B", "Retinadaki çubuk-koni hücreleri ışığı algılar.")
            ],
            [
                E("Duyusal, entegre ve motor nöronların görevlerini ayırınız.", "Sinyal yolu.", "Duyusal: algı → merkez; entegrasyon: yorum; motor: komut → kas.", "Yol tek yönlüdür."),
                E("Refleksin hayati önemindeki avantajı nedir?", "Hız.", "Tehlike anında beyin işlemi beklemeden kas hareketi başlar.", "Koruyucu bir yanıttır.")
            ]),

        Topic("ayt-biy-05", "ayt-biyoloji", "Endokrin Sistem ve Homeostaz",
            "Hormonlar, bezler, geri besleme mekanizmaları ve iç denge.",
            "Hormonların işleyişini ve homeostazdaki rollerini açıklarsın.",
            "Sinir Sistemi ve Duyu Organları.",
            "Endokrin sistem, hormonları kana salan bezlerden oluşur; iletim kimyasal ve yavaş, etkisi kalıcıdır. Hipotalamus, hipofiz, tiroid, adrenal, pankreas ve gonadlar başlıca bezlerdir. Hipofiz, ana bez olarak diğer bezleri yönetir.\\n\\nGeri besleme (feedback): ürün miktarı fazlaysa üretim durdurulur (negatif geri besleme = denge korur). Örneğin kandaki glikoz artınca pankreas insülin salgılar, glikoz hücrelere girince insülin düşer. Tiroksin, sıcaklık düzenlemesinde negatif geri beslemeyle çalışır.\\n\\nHomeostaz, iç ortamın sabit tutulmasıdır: sıcaklık, glikoz, su-tuz dengesi. Bozulması hastalık belirtisidir (diyabet = insülin eksikliği).",
            "Örnek 1: Açlıkta glukagon glikozu artırır, toklukta insülin azaltır.\\nÖrnek 2: Aşırı terleme, ısı dengesinin örneğidir.\\nÖrnek 3: Adrenalin, tehlike anında kalp atışını hızlandırır.",
            "• Hormonlar kana salınır, sinir sinyali gibi hızlı değildir.\\n• Negatif geri besleme dengeyi korur.\\n• Homeostaz, iç ortamın sabitliğidir.",
            "• Hormon ile nörotransmitteri karıştırmak.\\n• Pozitif geri beslemeyi denge sanmak.",
            "Kan şekeri yükseldiğinde insülin salınması hangi mekanizmanın örneğidir?", 5, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Aşağıdakilerden hangisi endokrin bezlerden biridir?", "Tükürük bezi", "Tiroid", "Karaciğer", "Ter bezi", "B", "Tiroid, hormon salgılayan endokrin bezdir."),
                Q("Negatif geri beslemenin işlevi nedir?", "Sürekli arttırmak", "Dengeyi korumak", "Sistemi kapatmak", "Hormonu yok etmek", "B", "Fazla ürün, üretimi frenler; denge korunur."),
                Q("İnsülin hangi durumda salgılanır?", "Kan şekeri düştüğünde", "Kan şekeri yükseldiğinde", "Açlıkta", "Uykuda", "B", "İnsülin, glikozun hücrelere girişini sağlar.")
            ],
            [
                E("Homeostaz kavramını örneklerle açıklayınız.", "İç denge.", "Vücut sıcaklığı, glikoz ve su-tuz dengesinin sabit tutulması.", "Bozulması hastalık habercisidir."),
                E("Sinir sistemi ile endokrin sistemi karşılaştırınız.", "İletim türü.", "Sinir: hızlı, elektrik+kimyasal, kısa süreli; endokrin: yavaş, kimyasal, kalıcı.", "İkisi birlikte düzeni sağlar.")
            ]),

        Topic("ayt-biy-06", "ayt-biyoloji", "Üreme, Büyüme ve Gelişim",
            "Eşeyli üreme, döllenme, embriyonik bölünmeler ve gelişim evreleri.",
            "Üreme olaylarını ve gelişim basamaklarını sıralarsın.",
            "Endokrin Sistem ve Homeostaz.",
            "Eşeyli üreme, gametlerin birleşmesiyle çeşitlilik üretir: dişi ve erkek gametler (yumurta-sperm) döllenir, zigot oluşur. Döllenme, tüplerde gerçekleşir; zigot bölünmelerle (segmentasyon) morula, blastula, gastrula evrelerini izler.\\n\\nGelişim, genetik program ile çevrenin etkileşimidir: aynı genom farklı hücre tiplerinefarklılaşma (diferansiyasyon) ile ulaşır. İmplantasyon, plasenta ve organ oluşumu sırasıyla gerçekleşir.\\n\\nBitkilerde eşeysiz üreme (çoğalma) ve tohum oluşumu; hayvanlarda tomurcuklanma, rejenerasyon örnekleri vardır. Üreme stratejileri, türün çevreye uyumunu yansıtır.",
            "Örnek 1: Blastula, içi boş hücre kütlesidir (blastosist).\\nÖrnek 2: Döllenme ile cinsiyet belirlenir (X veya Y sperm).\\nÖrnek 3: Bitkilerde tohum, tohum taslağının olgunlaşmasıdır.",
            "• Döllenme sonucu diploid zigot oluşur.\\n• Bölünmeler, hücre sayısı artarken hacim artmaz.\\n• Gelişim, diferansiyasyonla sonuçlanır.",
            "• Morula ile blastulayı karıştırmak.\\n• Bölünmede hücrenin büyüdüğünü sanmak.",
            "Zigotun ilk bölünmeleriyle oluşan evre sırası nedir?", 6, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Döllenme sonucunda oluşan hücre nedir?", "Gamet", "Zigot", "Blastula", "Gametopfit", "B", "İki haploit gamet birleşir → diploid zigot."),
                Q("Blastula evresinin özelliği nedir?", "İçi boş hücre kütlesi", "Katı hücre topu", "Organların oluşması", "Göç başlangıcı", "A", "Blastosit, iç boşluk (blastosol) taşır."),
                Q("Aşağıdakilerden hangisi eşeysiz üreme örneğidir?", "Döllenme", "Tomurcuklanma", "Yumurta döllenmesi", "Sperm birleşimi", "B", "Tomurcuklanma, tek bireyden yeni birey üretir.")
            ],
            [
                E("Morula ve blastula arasındaki farkı yazınız.", "Yapı.", "Morula katı hücre topudur; blastula içi boş kütledir (blastosit).", "Ardından gastrula gelir."),
                E("Eşeyli üremenin kalıtsal avantajını yazınız.", "Çeşitlilik.", "Gametlerin birleşmesi yeni kombinasyonlar üretir.", "Çevre değişimlerine uyum sağlar.")
            ]),

        Topic("ayt-biy-07", "ayt-biyoloji", "Popülasyon Biyolojisi ve Evrim",
            "Popülasyon dinamikleri, doğal seçilim, varyasyon ve evrim kanıtları.",
            "Seçilim türlerini ayırt eder, evrimi verilerle açıklarsın.",
            "Üreme, Büyüme ve Gelişim.",
            "Popülasyon, aynı tür bireylerin bulunduğu alandır; gen havuzu, evrimin gerçekleştiği düzeydir. Büyüme eğrisi, kaynaklar sınırına dayanınca yavaşlar (S eğrisi); rekabet, predasyon ve hastalık popülasyonu sınırlar.\\n\\nDoğal seçilim, varyasyon + kalıtım + seçici baskı ile gerçekleşir. Türler: pozitif (avantajlı özellik yayılır), negatif (zararlı ayıklanır), daimi (varyasyon korunur). Uyum (adaptasyon), ortamla uyumlu özelliğin yaygınlaşmasıdır.\\n\\nEvrim kanıtları: fosiller (geçiş formları), karşılaştırmalı anatomi (homolog organlar), embriyoloji, dağılış ve DNA benzerlikleri. Coğrafi ayrışma (allopatrik speciation), yeni tür oluşumunun başlıca yoludur.",
            "Örnek 1: Antibiyotik direnci, negatif seçilim ve daimi seçilim örneğidir.\\nÖrnek 2: Gepardın hızı, av-avcı seçilimidir.\\nÖrnek 3: İnsan-şempanze DNA'sı büyük benzerlik taşır.",
            "• Seçilim, bireyler üzerinde değil popülasyon düzeyinde sonuç verir.\\n• Varyasyon, seçilimin ham maddesidir.\\n• Adaptasyon, kalıtsal ve avantajlıdır.",
            "• Seçilimi bireyin kazanımı sanmak.\\n• Varyasyonsuz seçilim olduğunu düşünmek.",
            "Doğal seçilimin gerçekleşmesi için ilk koşul nedir?", 7, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Doğal seçilimin temel girdisi nedir?", "Varyasyon", "Mutasyon her zaman", "Tek birey", "Fosil", "A", "Farklı özellikler olmadan seçilecek varyasyon yoktur."),
                Q("Zararlı özelliklerin elenmesine ne denir?", "Pozitif seçilim", "Negatif seçilim", "Daimi seçilim", "Yapay seçilim", "B", "Dezavantajlı bireylerin ayrılmasıdır."),
                Q("Evrimin en güçlü kanıtlarından biri hangisidir?", "Fosiller", "Güneş", "Mevsim", "Yağış", "A", "Fosiller, geçiş formlarını ve zamanı gösterir.")
            ],
            [
                E("Pozitif ile negatif seçilimi birer örnekle ayırınız.", "Yön.", "Pozitif: avantajlı özellik yayılır (gepardın hızı); negatif: zararlı ayıklanır (kamufle olamayan tür).", "İkisi de popülasyonu şekillendirir."),
                E("Homolog organların evrim kanıtı olduğunu nasıl savunursunuz?", "Ortak atı.", "Yapı benzer, işlev farklıysa ortak atadan türediği anlatılır (insan kolu-yarasa kanadı).", "Farklı işlev, aynı iskelet düzenidir.")
            ]),

        Topic("ayt-biy-08", "ayt-biyoloji", "Canlılarda Enerji Dönüşümleri",
            "ATP, fotosentez ve solunumun detaylı enerji bilançosu, metabolizma.",
            "Enerji dönüşümlerini ATP üzerinden kavrar, denklemleri yorumlarsın.",
            "Popülasyon Biyolojisi ve Evrim.",
            "Canlılar enerjiyi ATP biçiminde taşır: adenosin trifosfat, fosfat bağlarında saklı kimyasal enerjidir. Hidrolizle ATP → ADP + Pᵢ + enerji açığa çıkar; hücre tüm işlerini bu enerjiyle yürütür.\\n\\nFotosentez, ışık enerjisini glikoza bağlar: ışığa bağlı reaksiyonlarda O₂ ve ATP, Calvin döngüsünde glikoz oluşur. Solunum, glikozun oksijenle parçalanmasıdır: glikoliz (sitoplazma), Krebs döngüsü ve elektron taşıma zinciri (mitokondri) ile ~36-38 ATP üretilir.\\n\\nMetabolizma, tüm tepkimelerin bütünüdür: anabolizma (küçük → büyük, enerji ister), katabolizma (büyük → küçük, enerji verir). Enerji dönüşümünde verimlilik, ısı kaybıyla sınırlıdır; ilk yasaya göre enerji yoktan var olmaz.",
            "Örnek 1: Glikoz +6O₂ → 6CO₂ + 6H₂O + enerji (~36 ATP).\\nÖrnek 2: Fotosentezde girdi CO₂ + H₂O, ürün glikoz + O₂.\\nÖrnek 3: ATP-ADP döngüsü, hücrenin enerji para birimidir.",
            "• ATP, enerji taşır ama depo değildir (hızlı döner).\\n• Solunumda glikoz tam olarak oksitlenir.\\n• Enerji dönüşümlerinde verim %100 değildir.",
            "• ATP'yi depo sanmak.\\n• Anabolizma ile katabolizmayı karıştırmak.",
            "Solunumun ana ürünlerinden biri olan ATP ne işe yarar?", 8, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("ATP'nin hücredeki görevi nedir?", "Depo maddesi olmak", "Enerji taşıyıcısı olmak", "Yapı taşıyıcısı olmak", "Enzim olmak", "B", "Hidrolizle enerjiyi işe çevirir."),
                Q("Glikoliz nerede gerçekleşir?", "Mitozide", "Sitoplazmada", "Çekirdekte", "Çekirdekçikte", "B", "İlk basamak sitoplazmada, oksijensizdir."),
                Q("Anabolizma için hangisi doğrudur?", "Enerji harcar, sentez yapar", "Enerji verir, parçalar", "Sabit kalır", "Yalnızca fotosentezdir", "A", "Küçük birimlerden büyük molekül kurulur.")
            ],
            [
                E("ATP-ADP döngüsünü açıklayınız.", "Enerji döngüsü.", "ATP hidrolizle ADP + enerji verir; enerjiyle ADP tekrar ATP'ye yüklenir.", "Hücrenin enerji para birimidir."),
                E("Fotosentez ile solunumu girdi-çıktı açısından karşılaştırınız.", "Ters süreç.", "Fotosentez: CO₂ + H₂O + ışık → glikoz + O₂; solunum: glikoz + O₂ → CO₂ + H₂O + ATP.", "Enerji akışı tek yönlüdür: ışık → kimyasal → iş.")
            ]),

        // ---------------- AYT EDEBİYAT ----------------
        Topic("ayt-edeb-01", "ayt-edebiyat", "Şiir İnceleme: Ölçü ve Uyak",
            "Hece ve aruz ölçüsü, kafiye ve redif; şiir çözümleme.",
            "Şiirdeki ölçü ve uyak unsurlarını bulursun.",
            "Temel edebiyat terimleri.",
            "Şiir incelemede hece sayısı, kafiye ve redif temel unsurlardır. Hece ölçüsü dizelerdeki hece sayısına, aruz ise hece kalıplarına dayanır.\n\nKafiye, dizelerin sonundaki ses benzerliğidir; redif ise aynı görevli ek veya kelimelerin tekrarıdır.",
            "Örnek: 'geldi-gider' gibi ek tekrarları redif oluşturabilir.\nÖrnek: Dize sonlarındaki '-ar' ses benzerliği kafiyedir.",
            "• Kafiye ses benzerliğidir.\n• Redif aynı görevli tekrarlardır.\n• Hece ölçüsü hece sayısıyla ilişkilidir.",
            "• Kafiye ve redifi karıştırmak.\n• Hece sayısını sözcük sayısı sanmak.\n• Aruz ve heceyi birbirine karıştırmak.",
            "Kafiye ile redif arasındaki farkı örnekle açıklayınız.", 1, 20,
            ["ogm-yks", "eba"],
            [
                Q("Dize sonlarındaki aynı görevli eklerin tekrarı hangi unsurdur?", "Redif", "Kafiye", "Ölçü", "Nazım", "A", "Aynı görevli ek/kelime tekrarı rediftir."),
                Q("Hece ölçüsünde temel alınan hangisidir?", "Dizedeki hece sayısı", "Sözcük sayısı", "Harf sayısı", "Sayfa düzeni", "A", "Hece ölçüsü hece sayısına dayanır.")
            ],
            [
                E("Bir dizede redif ve kafiyeyi ayrı ayrı gösteriniz.", "Ses benzerliği ve ek tekrarını ayırın.", "Kafiye ses, redif ek/kelime tekrarıdır.", "Dize sonundaki ses benzerliği kafiye; aynı görevli eklerin yinelemesi rediftir.")
            ]),

        Topic("ayt-edeb-02", "ayt-edebiyat", "Roman ve Hikâye Unsurları",
            "Olay örgüsü, kişi, zaman ve mekân; anlatıcı bakış açısı.",
            "Roman/hikâye unsurlarını metinde bulursun; bakış açısını değerlendirirsin.",
            "Temel anlatı kavramları.",
            "Roman ve hikâyede olay örgüsü, kişiler, zaman ve mekân temel unsurlardır. Anlatıcı bakış açısı, olayın kim tarafından ve nasıl aktarıldığını belirler.\n\nBirinci tekil anlatıcı ile üçüncü tekil anlatıcı farklı bilgi sınırlarına sahiptir.",
            "Örnek: 'Ben' diyen anlatıcı birinci tekil bakıştır.\nÖrnek: 'O' diyen ve her şeyi bilen anlatıcı üçüncü tekil, ilahi bakıştır.",
            "• Olay örgüsü bağlantılı olaylar dizisidir.\n• Bakış açısı anlatıcının bilgi sınırını belirler.\n• Mekân olayların geçtiği yerdir.",
            "• Bakış açısını yalnızca zamana indirgemek.\n• Olay örgüsünü tek olay sanmak.\n• Anlatıcıyı yazarla karıştırmak.",
            "Bir metinde üçüncü tekil ilahi bakış açısını nasıl tanırsınız?", 2, 20,
            ["ogm-yks", "khan-tr"],
            [
                Q("Anlatıcının 'ben' dediği bakış açısı hangisidir?", "Birinci tekil", "İkinci tekil", "İlahi", "Gözlemci", "A", "'Ben' birinci tekil anlatıcıyı gösterir."),
                Q("Her şeyi bilen ve her yere girebilen anlatıcı hangi bakış açısıdır?", "İlahi (üçüncü tekil)", "Birinci tekil", "Gözlemci", "İkinci tekil", "A", "Her şeyi bilen anlatıcı ilahi bakıştır.")
            ],
            [
                E("Birinci tekil ve ilahi bakış açısının bilgi sınırını karşılaştırınız.", "Anlatıcının bildiği ve görmediği şeyleri düşünün.", "Birinci tekil sınırlı, ilahi her şeyi bilir.", "Birinci tekil yalnızca kendi yaşantısını, ilahi ise her karakterin duygu ve düşüncesini bilir.")
            ]),

        Topic("ayt-edeb-03", "ayt-edebiyat", "Tiyatro Unsurları",
            "Diyalog, sahne, çatışma ve dekor; tiyatro metninin çözümlenmesi.",
            "Tiyatro metnindeki diyalog ve sahne unsurlarını ayırt edersin.",
            "Temel edebiyat terimleri.",
            "Tiyatro metni diyalog ve monologlarla ilerler; sahne talimatları dekor, kostüm ve hareketi belirler. Çatışma, karakterler arasındaki karşıtlık üzerine kurulur.\n\nTiyatroda olaylar sahnede canlandırılır; metin yalnızca okunacak metin değildir.",
            "Örnek: Karakterlerin karşılıklı konuşması diyalogdur.\nÖrnek: 'Sahne: oda, akşam' ibaresi sahne talimatıdır.",
            "• Diyalog karşılıklı konuşmadır.\n• Sahne talimatları sahne düzenini belirler.\n• Çatışma tiyatronun motorudur.",
            "• Diyalog ve monologu karıştırmak.\n• Sahne talimatını olay örgüsü sanmak.\n• Çatışmayı ihmal etmek.",
            "Diyalog ile monolog arasındaki farkı yazınız.", 3, 20,
            ["ogm-yks", "eba"],
            [
                Q("Karakterlerin karşılıklı konuşması hangi unsurdur?", "Diyalog", "Monolog", "Dekor", "Prolog", "A", "Karşılıklı konuşma diyalogdur."),
                Q("Sahnedeki eşya ve düzeni belirten talimatlar nasıl adlandırılır?", "Sahne talimatları", "Diyalog", "Kafiye", "Redif", "A", "Dekor ve düzen sahne talimatlarında verilir.")
            ],
            [
                E("Tiyatro metninde çatışmanın rolünü açıklayınız.", "Karakterler arası karşıtlığı düşünün.", "Olayı ve gerilimi taşır.", "Çatışma, karakterler arasındaki karşıtlıkla olayın ilerlemesini ve gerilimi sağlar.")
            ]),

        Topic("ayt-edeb-04", "ayt-edebiyat", "Halk Edebiyatı ve İslamiyet Öncesi Türk Edebiyatı",
            "Kutadgu Bilig, Divânu Lugâti't-Türk, koşma-koşuk, deyiş ve ağıt türleri.",
            "İslamiyet öncesi ve halk ürünlerini türü ve eseriyle eşleştirirsin.",
            "Tiyatro Unsurları.",
            "İslamiyet öncesi Türk edebiyatında yazı dili ve destan geleneği vardır; Dede Korkut Hikâyeleri, Oğuz Kağan Destanı başlıca eserlerdir. İslamiyet öncesi Türkçenin yazılı örnekleri: Kutadgu Bilig (Yusuf Has Hâcib), Divânu Lugâti't-Türk (Kaşgarlı Mahmud), Atabetü'l-Hakayık (Edip Ahmet Yükneki), Kötebigü (Ahmed Yesevî).\\n\\nHalk edebiyatı sözlü gelenekte yaşar: koşma (beyit dizisi, hece ölçüsü, kafiye düzeni a-a-b-a), koşuk (destansı, serbest), deyiş (bir dörtlük), ağıt, mani, ninni, semai. Âşık geleneğinde saz eşliğinde söylenir: Pir Sultan Abdal, Karacaoğlan, Dadaloğlu.\\n\\nDivan ve halk edebiyatı, hece ölçüsü vs. aruz, yazılı vs. sözlü, alfabetik vs. hece nazm ayrımıyla karşılaştırılır.",
            "Örnek 1: Dede Korkut Hikâyeleri, Oğuzların kahramanlıklarını anlatır.\\nÖrnek 2: Koşmada genelde a-a-b-a kafiye düzeni görülür.\\nÖrnek 3: Dadaloğlu, aşık edebiyatının önde gelen isimlerindendir.",
            "• İslamiyet öncesi en bilinen eserler: Dede Korkut, Kutadgu Bilig.\\n• Halk edebiyatı sözlü ve hece ölçülüdür.\\n• Koşma, dörtlüklerle kurulur.",
            "• Divan ile halk edebiyatını karıştırmak.\\n• Koşma ile kasideyi aynı sanmak.",
            "Divânu Lugâti't-Türk'ün eser sahibi kimdir?", 4, 20,
            ["ogm-yks", "eba"],
            [
                Q("Kutadgu Bilig'i kim yazmıştır?", "Kaşgarlı Mahmud", "Yusuf Has Hâcib", "Edip Ahmet", "Ali Şir Nevâi", "B", "11. yüzyılda Yusuf Has Hâcib tarafından yazılmıştır."),
                Q("Aşağıdakilerden hangisi halk edebiyatı türlerinden biridir?", "Gazel", "Kaside", "Koşma", "Mesnevi", "C", "Koşma, halk edebiyatının sözlü geleneğinde yaygındır."),
                Q("Dede Korkut Hikâyeleri hangi dönemin ürünüdür?", "İslamiyet öncesi Türk edebiyatı", "Tanzimat", "Cumhuriyet", "Servet-i Fünun", "A", "Oğuzların destansı hikâyeleridir.")
            ],
            [
                E("İslamiyet öncesi Türk edebiyatının iki yazılı eserini yazınız.", "Eser-sahip.", "Kutadgu Bilig (Yusuf Has Hâcib), Divânu Lugâti't-Türk (Kaşgarlı Mahmud).", "İkisi de 11. yüzyıl ürünleridir."),
                E("Koşma ile maninin farkını yazınız.", "Dörtlük sayısı.", "Koşma birkaç dörtlükten oluşur; mani tek dörtlüktür.", "İkisi de hece ölçülü halk türüdür.")
            ]),

        Topic("ayt-edeb-05", "ayt-edebiyat", "Divan Edebiyatı",
            "Gazel, kaside, mesnevi, beyit-kıta ve aruz ölçüsü; edebî sanatlar.",
            "Divan türlerini ayırt eder, edebî sanatları metinde tanırsın.",
            "Halk Edebiyatı ve İslamiyet Öncesi Türk Edebiyatı.",
            "Divan edebiyatı, aruz ölçüsü ve yükle son sözcük kuralıyla yazılır. Nazım türleri: beyit (en küçük birim), kıta (beyit tekrarı olmayan dörtlük), gazel (5-15 beyit, konu aşk, son beyitte şair adı - müstesna), kaside (methiye, mersiye, nasihat), mesnevi (çift kafiye, hikâye edici), rubai, terci-i bend, sone.\\n\\nİslamiyet öncesi yerine Divan edebiyatında konular aşk, tasavvuf, doğa, içki etrafında döner. Klasik dönem: Fuzûlî, Bâkî, Nedim. Osmanlı Divanında divan-ı kebir, nazm-ı hafif gibi adlandırmalar vardır.\\n\\nEdebî sanatlar: teşbih (benzetme), istiare (benzetme yoluyla anlatım), kinaye (çift anlam), mecaz, cinas (ses benzerliği), tekrar, hüsn-i ta'lil (gerçeğe uydurma açıklama). Söz sanatları, metnin katmanlı anlamını oluşturur.",
            "Örnek 1: 'Aşk gibi benden sana bir eser kalmadı' (Nedim) — cinas.\\nÖrnek 2: Gazelde son beyitte mahlas (şair adı) bulunur.\\nÖrnek 3: Mesnevide beyitler çift kafiyeyle bağlanır.",
            "• Aruz, ölçülü hece değil, vurguya dayalıdır.\\n• Gazel, aşk konulu ve son beyidi mahlaslıdır.\\n• Kinaye, aynı sesle iki anlam taşır.",
            "• Gazel ile rubaiyi karıştırmak (rubai dörtlüktür).\\n• Teşbih ile istiareyi aynı sanmak.",
            "Gazelin son beyitinde hangi öğe bulunur?", 5, 20,
            ["ogm-yks", "eba"],
            [
                Q("Gazelin son beyitinde genellikle ne vardır?", "Şairin adı (mahlas)", "Tarih", "Yer adı", "Konu özeti", "A", "Mahlas, gazelin imza beytidir."),
                Q("Çift kafiyeyle yazılan, hikâye edici nazım türü hangisidir?", "Gazel", "Kaside", "Mesnevi", "Rubai", "C", "Mesnevi, çift kafiyeyle uzun anlatımlar kurar."),
                Q("Aşağıdakilerden hangisi edebî sanatlardan biridir?", "Teşbih", "Paragraf", "Makale", "Haber metni", "A", "Teşbih, benzetme sanatıdır.")
            ],
            [
                E("Gazel ile rubaiyi şekil bakımından ayırınız.", "Beyit sayısı.", "Gazel 5-15 beyit; rubai tek dörtlüktür.", "İkisinde de kafiye düzeni olabilir."),
                E("Kinaye sanatını bir örnekle açıklayınız.", "Çift anlam.", "Aynı ses, iki anlam taşır (ör. 'gül' çiçek ve gülümseme).", "Anlam katmanı, metni zenginleştirir.")
            ]),

        Topic("ayt-edeb-06", "ayt-edebiyat", "Tanzimat ve Servet-i Fünun Edebiyatı",
            "Şinasi, Namık Kemal, Abdülhak Hamit; Halit Ziya ve Servet-i Fünun dönemi özellikleri.",
            "Dönemleri yazar-eser eşleşmesiyle ayırt edersin.",
            "Divan Edebiyatı.",
            "Tanzimat I. Dönem: Şinasi (tercüme-ilk makale, Şair ve Şarkı), Namık Kemal (Vatan Yahut Silistre - tiyatro, şiirde serbest müstakil nazım, roman ve makale), Recaizade Mahmud Ekrem (küçük hikâye). Amaç: toplumu uyandırmak, batılılaşma.\\n\\nTanzimat II. Dönem: Abdülhak Hamit Tarhan (şiirde serbest nazım), Sami Paşazade Sezai (küçük hikâye/realizm), Emile Zola etkisi. Servet-i Fünun: halke şairleri; şiirde musiki, renk, heyecan; romanda psikolojik derinlik: Halit Ziya (Aşk-ı Memnu, Mai ve Siyah, Fırtına), Mehmet Rauf (Eylül), Hüseyin Cahit Yalçın, Cenap Şahabettin, Tevfik Fikret (Şiir ve Hayat).\\n\\nServet-i Fünun dergisi etrafında toplanan topluluk, edebiyatta sanat anlayışını öne çıkarır; batı tesirinin en yoğun yaşandığı dönemdir.",
            "Örnek 1: Namık Kemal, 'Vatan Yahut Silistre' ile tiyatroyu tanıttı.\\nÖrnek 2: Halit Ziya, psikolojik romanın ustasıdır.\\nÖrnek 3: Fikret, Servet-i Fünun'un güçlü şiir ustasıdır.",
            "• Tanzimat amaççıdır (uyandırma), Servet-i Fünun sanatçıdır (estetik).\\n• Serbest müstakil nazım, Namık Kemal ile şiirimize girmiştir.\\n• Servet-i Fünun, dergi adıyla anılır.",
            "• Dönemleri yazarlarla karıştırmak.\\n• Servet-i Fünun'u Tanzimat sanmak.",
            "'Aşk-ı Memnu' romanının yazarı kimdir?", 6, 20,
            ["ogm-yks", "eba"],
            [
                Q("'Aşk-ı Memnu' romanını kim yazmıştır?", "Mehmet Rauf", "Halit Ziya", "Namık Kemal", "Recâizâde", "B", "Halit Ziya, Servet-i Fünun dönemi roman ustasıdır."),
                Q("Serbest müstakil nazım hangi dönem şiirimizde görülür?", "Tanzimat", "İslamiyet öncesi", "Cumhuriyet (öncesi Halk edebiyatı)", "Divan (klasik)", "A", "Tanzimat'ta Namık Kemal ile serbest nazım başlar."),
                Q("Servet-i Fünun edebiyatının öncelikli yönelimi nedir?", "Toplumu uyandırmak", "Sanat ve estetik", "Sözlü gelenek", "Dini anlatı", "B", "Bu dönem, sanat anlayışını öne çıkarır.")
            ],
            [
                E("Tanzimat ile Servet-i Fünun'u iki farkla karşılaştırınız.", "Amaç-sanat.", "Tanzimat: toplumsal fayda; Servet-i Fünun: sanat ve estetik.", "İkisi de batı etkisindedir."),
                E("Namık Kemal'in edebiyatımıza katkısını iki maddeyle yazınız.", "Katkı.", "Serbest müstakil nazım ve tiyatro (Vatan Yahut Silistre).", "Ayrıca roman ve makalede de öncüdür.")
            ]),

        Topic("ayt-edeb-07", "ayt-edebiyat", "Millî Edebiyat ve Cumhuriyet Dönemi Edebiyatı",
            "Mehmet Âkif, Yahya Kemal, Nâzım Hikmet, Orhan Veli; Cumhuriyet dönemi türleri.",
            "Cumhuriyet dönemi yazarlarını eserleriyle eşleştirirsin.",
            "Tanzimat ve Servet-i Fünun Edebiyatı.",
            "Millî Edebiyat: Mehmet Âkif Ersoy (Safahat - millet ve iman temaları), Yahya Kemal Beyatlı (Açık Deniz, Süleymaniye'de Bayram Sabahı - kalın ülkü, tarihsel bilinç), Ali Suavi, Emin Belkıs. Şiirde hece ölçüsü ve millî söylem öne çıkar.\\n\\nCumhuriyet dönemi: Nâzım Hikmet (yeni bir şiir dili, toplumcu içerik, serbest ölçü), Orhan Veli (Garip Akımı - sade dil, gündelik hayat, İkinci Yeni'ye zemin), Attilâ İlhan, Fazıl Hüsnü Dağlarca, Cahit Külebi. Romanda: Yakup Kadri (Kara Bir Gün), Halide Edib (Ateşten Gömlek), Reşat Nuri Güntekin (Çalıkuşu).\\n\\nTürk tiyatrosunda Muhsin Ertuğrul, Ahmet Kutsi Tecer; edebiyat dergileri ve topluluklar dönemin yönünü belirler.",
            "Örnek 1: Safahat, Mehmet Âkif'in şiir kitabıdır.\\nÖrnek 2: Orhan Veli, Garip manifestosunun şairlerindendir.\\nÖrnek 3: Nâzım Hikmet, serbest ölçüyle toplumcu şiir kurdu.",
            "• Mehmet Âkif = Safahat; Yahya Kemal = kalın ülkü.\\n• Garip Akımı: Orhan Veli, Oktay Rifat, Melih Cevdet.\\n• Cumhuriyet romanında toplumsal konular işlenir.",
            "• Dönemleri yazarlarla karıştırmak.\\n• Safahat'ı romana sanmak.",
            "Safahat'ın şairi kimdir?", 7, 20,
            ["ogm-yks", "eba"],
            [
                Q("'Safahat' adlı eserin şairi kimdir?", "Yahya Kemal", "Mehmet Âkif Ersoy", "Nâzım Hikmet", "Orhan Veli", "B", "Mehmet Âkif, Safahat ile millî konuları işledi."),
                Q("Garip Akımı'nın önde gelen şairi hangisidir?", "Attilâ İlhan", "Orhan Veli", "Cahit Külebi", "Fazıl Hüsnü Dağlarca", "B", "Orhan Veli, sade dil ve gündelik hayatla öne çıktı."),
                Q("Yahya Kemal'in şiirinde öne çıkan temel hangisidir?", "Gündelik mizah", "Kalın ülkü ve tarihsel bilinç", "Toplumculuk", "Serbest çocuk dili", "B", "Kalın ülkü, Yahya Kemal'in şiirinin merkezindedir.")
            ],
            [
                E("Mehmet Âkif ile Nâzım Hikmet'i tema açısından ayırınız.", "Konu.", "Âkif: iman-millet; Nâzım: toplum ve yeni şiir dili.", "İkisi de millî/bağımsızlık duygusunu taşır."),
                E("Orhan Veli'nin şiir anlayışını iki özellikle yazınız.", "Garip.", "Sade dil, gündelik hayatın konusu olması.", "Edebî şiiri gündelikle buluşturdu.")
            ]),

        Topic("ayt-edeb-08", "ayt-edebiyat", "Metin Çözümleme ve Edebî Sanatlar",
            "Anlatım biçimleri, söz sanatları, metin türleri ve çözümleme adımları.",
            "Metni türü, anlatımı ve sanatlarıyla bütün olarak çözümilersin.",
            "Millî Edebiyat ve Cumhuriyet Dönemi Edebiyatı.",
            "Metin çözümleme, metni türüne göre okuma becerisidir: anlatım biçimi (açıklayıcı, tartışmacı, öyküleyici, betimleyici), bakış açısı (birinci-üçüncü kişi), olay örgüsü, tema ve dil özellikleri belirlenir.\\n\\nEdebî sanatlar: teşbih (benzetme), istiare (benzetme yoluyla anlatım), kinaye (çift anlam), mecaz, cinas (ses benzerliği), kişileştirme (teşhis), abartma (mübalağa), tekrar. Söz sanatları, metne katmanlı anlam kazandırır.\\n\\nAnlatım bozuklukları: öge eksikliği, gereksiz tekrar, sıralama hatası, özne-yüklem uyuşmazlığı. Paragrafta ana düşünce ile yardımcı düşünceler ayırt edilir; giriş-gelişme-sonuç yapısı okunur.",
            "Örnek 1: 'Yollar yoruldu' — kişileştirme (teşhis).\\nÖrnek 2: Açıklayıcı metinde amaç bilgi vermektir.\\nÖrnek 3: Üçüncü kişi anlatıcı, olayları dışarıdan aktarır.",
            "• Söz sanatları, anlam katmanını artırır.\\n• Anlatım biçimi, metnin amacını gösterir.\\n• Çözümleme, kanıtla ilerler (metinden örnek).",
            "• Teşbih ile istiareyi karıştırmak.\\n• Ana düşünceyi yardımcı düşünce sanmak.",
            "Aşağıdakilerden hangisi abartma (mübalağa) sanatının örneğidir?", 8, 20,
            ["ogm-yks", "eba"],
            [
                Q("'Gözler deniz, kaşları yay' benzetmesinde hangi sanat vardır?", "Teşbih", "Kinaye", "Mübalağa", "İstiare", "A", "Deniz ve yay benzetme araçlarıdır."),
                Q("Üçüncü kişi anlatıcının özelliği nedir?", "Olayları kendi yaşar", "Olayları dışarıdan aktarır", "Sadece konuşur", "Şiir okur", "B", "Anlatıcı, karakterlerin iç dünyasını aktarabilir."),
                Q("Ana düşünce nedir?", "Yardımcı düşünce", "Paragrafın taşıdığı temel yargı", "Örnek", "Bağlaç", "B", "Paragrafın savunduğu temel düşüncedir.")
            ],
            [
                E("Teşbih ile istiarenin farkını yazınız.", "Araç kullanımı.", "Teşbihte benzetme açıkça vardır (gibi, sanki); istiaredes sanılan öğe doğrudan söylenir.", "'Dilimdeki diken' istiaredir."),
                E("Bir metni çözümleme adımlarını sıralayınız.", "Sıra.", "Tür → anlatım biçimi → olay/düşünce → dil özellikleri → yorum.", "Her adım metinden kanıtla desteklenir.")
            ]),

        // ---------------- PYTHON ----------------
        Topic("py-tem-01", "python-temel", "Değişkenler ve Veri Tipleri",
            "Python'da değişken tanımlama, sayısal ve metinsel veri tipleri; tür dönüşümü.",
            "Değişkenlere değer atarsın; int, float, str ve bool tiplerini kullanırsın.",
            "Programlama temel kavramları; daha önce varsa C# değişken bilgileri yardımcı olur.",
            "Python'da değişkenlere değer atamak için = operatörü kullanılır; tür bildirimi gerekmez. int tam sayıyı, float ondalıklı sayıyı, str metni, bool doğruluk değerini temsil eder.\n\nTür dönüşümü için int(), float(), str() fonksiyonları kullanılır; uygun olmayan dönüşüm hata verir.",
            "Örnek: yas = 17 satırı yas değişkenine 17 tam sayısını atar.\nÖrnek: ad = \"Barış\" metin değişkeni oluşturur.",
            "• = atama, == karşılaştırma operatörüdür.\n• Python'da tür bildirimi zorunlu değildir.\n• int() ve str() tür dönüşümü sağlar.",
            "• = ve == operatörlerini karıştırmak.\n• Metin ile sayı arasında dönüşüm yapmadan işlem denemek.\n• Girintilemeyi ihmal etmek.",
            "Yaş bilgisini kullanarak bir sonraki yıla ait yaşı hesaplayan kısa kod yazınız.", 1, 25,
            ["yazbel", "w3schools", "btk-akademi"],
            [
                Q("Python'da tam sayı tipi hangisidir?", "int", "float", "str", "bool", "A", "Tam sayılar int tipi ile temsil edilir."),
                Q("= ve == operatörleri için ne doğrudur?", "= atama, == karşılaştırmadır", "Her ikisi de atamadır", "Her ikisi de karşılaştırmadır", "= karşılaştırma, == atamadır", "A", "Python'da = atama, == eşitlik karşılaştırmasıdır.")
            ],
            [
                E("str(5) ile 5 sayısını metne çevirdiğinde ortaya çıkan değerin tipini yazınız.", "Tür dönüşümü sonucunu düşünün.", "str", "str() fonksiyonu değeri metin (str) tipine çevirir.")
            ]),

        Topic("py-tem-02", "python-temel", "Koşullar ve Döngüler",
            "if/elif/else koşulları, for ve while döngüleri; girintileme.",
            "Koşullara göre karar veren ve tekrar eden kod yazarsın.",
            "Değişkenler ve veri tipleri; karşılaştırma operatörleri.",
            "Python'da kod blokları girintileme ile belirlenir. if/elif/else ile koşullar değerlendirilir; for koleksiyon üzerinde, while koşul sağlandığı sürece tekrar eder.\n\nbreak döngüyü bitirir, continue mevcut turu atlar.",
            "Örnek: for i in range(3): bloğu üç kez çalışır.\nÖrnek: if yas >= 18: koşulu yaşın 18 ve üzeri olduğunu denetler.",
            "• Girintileme kod bloğunu belirler.\n• for belirli yineleme, while koşullu yineleme sağlar.",
            "• Girintilemeyi karıştırmak.\n• while döngüsünde koşul güncellemeyi unutmak.",
            "1'den 5'e kadar sayıları yazdıran bir for döngüsü yazınız.", 2, 25,
            ["yazbel", "w3schools"],
            [
                Q("Python'da kod bloğunu belirleyen unsur hangisidir?", "Girintileme", "Noktalı virgül", "Parantez", "Tırnak", "A", "Python'da bloklar girintileme ile oluşturulur."),
                Q("Koşul sağlandığı sürece çalışan döngü hangisidir?", "while", "for", "if", "range", "A", "while döngüsü koşul doğru olduğu sürece çalışır.")
            ],
            [
                E("for i in range(3): bloğu kaç kez çalışır?", "range(3) değerlerini düşünün.", "3 kez", "range(3) 0,1,2 değerlerini üretir; blok 3 kez çalışır.")
            ]),

        Topic("py-tem-03", "python-temel", "Fonksiyonlar ve Modüller",
            "def ile fonksiyon tanımlama, parametre ve return; modül import etme.",
            "Yeniden kullanılabilir fonksiyonlar tanımlarsın; hazır modülleri kullanırsın.",
            "Koşullar ve döngüler; temel fonksiyon kavramı.",
            "Fonksiyonlar def anahtar sözcüğüyle tanımlanır; parametreler dışarıdan değer alır, return ile sonuç döndürür. Modüller import ile programa eklenir; math gibi standart modüller hazır hesaplamalar sunar.",
            "Örnek: def topla(a, b): return a + b fonksiyonu iki sayıyı toplar.\nÖrnek: import math satırı math modülünü programa ekler.",
            "• Fonksiyonlar def ile başlar.\n• return sonuç döndürür.\n• Modüller import ile yüklenir.",
            "• return değerini ihmal etmek.\n• Parametre sırasını karıştırmak.\n• Modülü import etmeden kullanmak.",
            "İki sayının ortalamasını döndüren bir fonksiyon yazınız.", 3, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Python'da fonksiyon tanımlamak için kullanılan anahtar sözcük hangisidir?", "def", "function", "func", "define", "A", "Python'da fonksiyon def ile tanımlanır."),
                Q("Fonksiyondan sonuç döndürmek için kullanılan ifade hangisidir?", "return", "print", "echo", "yield tek başına", "A", "return fonksiyonun sonucunu döndürür.")
            ],
            [
                E("return ile print arasındaki farkı yazınız.", "Çıktı ile döndürülen değeri ayırın.", "print ekrana yazar, return değeri döndürür.", "print sonucu ekrana basar; return ise değeri fonksiyonun çağırdığı yere verir.")
            ]),

        Topic("py-tem-04", "python-temel", "Listeler ve Demetler",
            "Liste oluşturma, indeksleme, dilimleme, liste metotları ve demetler.",
            "Liste işlemleri yapar, liste ile demeti ayırırsın.",
            "Fonksiyonlar ve Modüller.",
            "Liste, sıralı ve değiştirilebilir bir koleksiyondur: [1, 2, 3]. İndeks 0'dan başlar; eksi indeksler sondan sayar. Dilimleme ile alt liste alınır: liste[1:3]. Sık kullanılan metotlar: append (sona ekler), insert, remove, pop, sort, len.\\n\\nDemet (tuple), değiştirilemez: (1, 2, 3). Sabit veriler (koordinat, renk) için kullanılır; liste metotlarının çoğu uygulanamaz. Tek elemanlı demet virgülle ayrılır: (5,).\\n\\nListeler iç içe geçebilir (çok boyutlu) ve for döngüsüyle gezilir. append, listeyi yerinde değiştirir; + ile birleştirme, * ile çoğaltma yapılır.",
            "Örnek: nums = [10, 20, 30]; nums[0] → 10; nums.append(40) → [10, 20, 30, 40].\\nÖrnek: nums[-1] son elemanı verir (40).\\nÖrnek: (1, 2) + (3,) → (1, 2, 3).",
            "• İndeks 0'dan başlar.\\n• Liste değiştirilebilir, demet değiştirilemez.\\n• append tek bir eleman ekler.",
            "• İndeksi 1'den sanmak.\\n• Demete eleman eklemeye çalışmak (TypeError).",
            "[3, 1, 2] listesinde sort() sonrası sıra ne olur?", 4, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Python'da listenin ilk elemanının indeksi kaçtır?", "0", "1", "-1", "2", "A", "Python'da indeksleme 0'dan başlar."),
                Q("Listenin sonuna eleman eklemek için hangi metot kullanılır?", "add", "append", "insert", "push", "B", "append, listenin sonuna tek eleman ekler."),
                Q("Demet (tuple) için hangisi doğrudur?", "Değiştirilebilir", "Değiştirilemez", "Sırasızdır", "Her zaman boştur", "B", "Demette eleman değiştirilemez.")
            ],
            [
                E("nums = [5, 10] listesine 15 ekleyip yazdırınız.", "append.", "[5, 10, 15]", "nums.append(15) listeyi yerinde değiştirir."),
                E("Liste ile demeti iki farkla ayırınız.", "Değişebilirlik.", "Liste değişebilir (append vb.), demet değişmez; sözdizimi [] ve ().", "Demet sabit veri için tercih edilir.")
            ]),

        Topic("py-tem-05", "python-temel", "Sözlükler ve Kümeler",
            "Sözlük (dict) oluşturma, erişim, döngü; kümeler (set) ve işlemleri.",
            "Sözlükte veri saklar, küme işlemlerini yaparsın.",
            "Listeler ve Demetler.",
            "Sözlük, anahtar-değer çiftlerinden oluşur: {'ad': 'Ayşe', 'yaş': 15}. Anahtara erişim: d['ad'] veya d.get('ad', varsayılan). Anahtar tekrar edemez; değer değiştirilebilir. items(), keys(), values() metotlarıyla gezilir.\\n\\nKüme (set), benzersiz elemanlar tutar: {1, 2, 3}. Birleşim (|), kesişim (&), fark (-) işlemleri yapılır; tekrarları otomatik temizler. Sıralı değildir.\\n\\nSözlük, yapılandırılmış veri saklamada (JSON benzeri), küme ise tekil topluluklarda kullanılır. Döngüyle anahtarlar gezilebilir: for k in d:.",
            "Örnek: d = {'x': 1}; d['x'] → 1; d['y'] = 2 sözlüğe ekler.\\nÖrnek: {1, 2, 2, 3} → {1, 2, 3}.\\nÖrnek: {1,2} & {2,3} → {2}.",
            "• Anahtar benzersizdir, değer serbesttir.\\n• Küme tekrarları barındırmaz.\\n• d.get(), eksik anahtarda hata vermez.",
            "• Anahtar ile değeri karıştırmak.\\n• Kümeyi sıralı sanmak.",
            "Bir sözlükte anahtar 'ad' olan değere erişmek için hangi ifade kullanılır?", 5, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Sözlükte anahtar-değer ilişkisi nasıl tanımlanır?", "Süslü parantezlerle: {anahtar: değer}", "Köşeli parantezlerle", "Parantezlerle", "Noktalı virgülle", "A", "dict literal süslü parantezle yazılır."),
                Q("Küme (set) için hangisi doğrudur?", "Benzer olmayan eleman tutar", "Sıralıdır", "Anahtar-değer tutar", "Değiştirilemez", "A", "set, tekil elemanları saklar."),
                Q("Sözlükten eksik anahtar için güvenli erişim hangisidir?", "d[anahtar] her zaman", "d.get(anahtar, varsayılan)", "d.add()", "d.popitem()", "B", "get, varsayılan değerle hata vermez.")
            ],
            [
                E("Bir sözlüğe yeni kayıt ekleyip okuma biçimini yazınız.", "Erişim.", "d['yeni'] = 10; print(d['yeni']).", "Anahtar yoksa d.get ile varsayılan verilir."),
                E("Küme birleşimi ile kesişimini örnek gösteriniz.", "Operatörler.", "{1,2} | {2,3} → {1,2,3}; {1,2} & {2,3} → {2}.", "Birleşim tümü, kesişim ortak elemanları verir.")
            ]),

        Topic("py-tem-06", "python-temel", "Dosya İşlemleri",
            "Dosya açma, okuma-yazma, satır satır işleme ve with bloğu.",
            "Dosyalara veri yazar, okur; kaynakları güvenle kapatırsın.",
            "Sözlükler ve Kümeler.",
            "Dosya, open() ile açılır: open('veri.txt', 'r') okuma, 'w' yazma (dosyayı siler), 'a' ekleme modudur. read() tüm içeriği, readline() tek satır, for döngüsü satır satır okur.\\n\\nwith bloğu, dosyayı blok sonunda otomatik kapatır: with open('f.txt', encoding='utf-8') as f: — kaynak sızıntısını önler. Yazma: f.write('metin'), f.writelines([...]).\\n\\nCSV ve JSON işlemleri için csv ve json modülleri kullanılır: json.load ile okuma, json.dump ile yazma. Kodlamada utf-8, Türkçe karakterler için önerilir.",
            "Örnek: with open('notlar.txt', 'w', encoding='utf-8') as f: f.write('Merhaba').\\nÖrnek: satırlar = f.readlines() satırları liste olarak verir.\\nÖrnek: json.dump(veri, f) nesneyi JSON'a çevirip yazar.",
            "• with bloğu dosyayı otomatik kapatır.\\n• 'w' modu dosyayı silip yeniden oluşturur.\\n• encoding='utf-8' Türkçe karakterler için gereklidir.",
            "• Dosyayı kapatmayı unutmak.\\n• 'w' ile ekleme sanmak ('a' ekleme modudur).",
            "Dosyaya satırlar eklemek için hangi mod kullanılır?", 6, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Dosyayı okumak için hangi mod kullanılır?", "w", "r", "a", "x", "B", "r (read) okuma modudur."),
                Q("with open() bloğunun avantajı nedir?", "Dosyayı otomatik kapatması", "Dosyayı silmesi", "Hızı artırması", "Çevrimdışı çalışması", "A", "Blok sonunda kaynak serbest bırakılır."),
                Q("Dosyanın sonuna ek yapmak için hangi mod kullanılır?", "r", "w", "a", "b", "C", "a (append) sona ekler, dosyayı silmez.")
            ],
            [
                E("Bir dosyayı güvenli okuma biçimini yazınız.", "with + encoding.", "with open('f.txt', encoding='utf-8') as f: icerik = f.read().", "with, kapatmayı garanti eder."),
                E("w ile a modunu ayırınız.", "Davranış.", "w dosyayı silip yeniden yazar, a sonuna ekler.", "Mevcut veriyi korumak isteyen a kullanır.")
            ]),

        Topic("py-tem-07", "python-temel", "Hata Yönetimi ve Hata Ayıklama",
            "try/except blokları, yaygın hata türleri ve hata ayıklama yöntemleri.",
            "Hataları yakalar, anlaşılır hata mesajları üretirsin.",
            "Dosya İşlemleri.",
            "Python hataları exceptions olarak fırlatılır: SyntaxError (yazım), ValueError (değer uyuşmazlığı, int('abc')), IndexError (liste sınırı), KeyError (sözlük anahtarı), TypeError (tür uyuşmazlığı), FileNotFoundError.\\n\\ntry/except ile yakalanır: try kod except ValueError as hata: işleyiş. finally her koşulda çalışır (kapatma, temizlik). Hata yutmak yerine anlaşılır mesaj üretmek veya yeniden fırlatmak (raise) gerekir.\\n\\nHata ayıklama: print ile ara değer, assert ile koşul denetimi, pdb veya IDE breakpoint. İyi hata yönetimi, programın çökmesini önler ve kullanıcının anlayacağı geri bildirim sağlar.",
            "Örnek: try: n = int(girdi) except ValueError: print('Sayı giriniz').\\nÖrnek: assert x > 0, 'Pozitif olmalı'.\\nÖrnek: finally, dosyayı her durumda kapatır.",
            "• Hata, programı durdurmak zorunda değildir.\\n• finally her koşulda çalışır.\\n• AssertionError, koşul ihlalinde fırlatılır.",
            "• Hataları tamamen yutup gizlemek.\\n• Tüm hataları aynı except ile geçiştirmek.",
            "Bir sayıyı int'e çevirmekte hata olursa hangi istisna fırlatılır?", 7, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("int('abc') çağrısında hangi hata oluşur?", "SyntaxError", "ValueError", "FileNotFoundError", "KeyError", "B", "Dönüştürülemeyen metin ValueError fırlatır."),
                Q("try/except bloğunda finally ne zaman çalışır?", "Hata olduğunda", "Hata olmadığında", "Her koşulda", "Hiç çalışmadan", "C", "finally temizlik işleri için garanti bloktur."),
                Q("Koşul sağlanmadığında denetim için hangi ifade kullanılır?", "assert", "print", "input", "pass", "A", "assert, koşul ihlalinde AssertionError fırlatır.")
            ],
            [
                E("try-except-finally yapısını örnek kodla yazınız.", "Yapı.", "try: işlem except Hata: mesaj finally: kapat.", "finally, kaynak güvenliği için kullanılır."),
                E("Bir programda hata ayıklama için iki yöntem yazınız.", "Araçlar.", "print ile ara değer, assert ile koşul denetimi (veya IDE breakpoint).", "Hata kaynağını daraltmak esastır.")
            ]),

        Topic("py-tem-08", "python-temel", "Sınıflar ve Nesne Yönelimli Programlama",
            "class, __init__, metotlar, nesne oluşturma ve basit kalıtım.",
            "Sınıf tanımlar, nesnelerle çalışır, kalıtımı uygularsın.",
            "Hata Yönetimi ve Hata Ayıklama.",
            "Sınıf, nesneler için şablondur: class Ogrenci: içinde __init__ kurucu metodu attributları başlatır. self, nesnenin kendisidir; metotlarda ilk parametredir. Nesne: og = Ogrenci('Ali', 100).\\n\\nMetotlar, sınıfın davranışını tanımlar (not_ortalamasi()). Encapsulation için tek alt çizgi ile korunan alanlar (_alan) ve property kullanılır.\\n\\nKalıtım: class Burslu(Ogrenci): yeni sınıf mevcut sınıfı genişletir; super() ile üst sınıf kurucusu çağrılır. Polimorfizm, aynı metot adının farklı sınıflarda farklı davranmasıdır. OOP, kodun yeniden kullanılabilirliğini ve düzenini artırır.",
            "Örnek: class Kedi: def ses(self): return 'miyav'.\\nÖrnek: class Kopek(Kedi): pass — Kopek, Kedi'nin özelliğini miras alır.\\nÖrnek: super().__init__(...) üst kurucuyu çağırır.",
            "• self, nesnenin kendisidir.\\n• __init__, nesne oluşturulurken çalışır.\\n• Kalıtım, miras ile kod tekrarını azaltır.",
            "• self parametresini atlamak.\\n• Sınıfı nesneyle karıştırmak (şablon vs örnek).",
            "Python'da sınıf kurucusu olarak kullanılan metot hangisidir?", 8, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Python'da sınıf kurucusu (constructor) hangisidir?", "__init__", "__main__", "init", "start", "A", "__init__ nesne oluşturulurken otomatik çağrılır."),
                Q("Bir metotta 'self' neyi temsil eder?", "Sınıfı", "Nesnenin kendisini", "Modülü", "Dosyayı", "B", "self, çağrılan nesneye referanstır."),
                Q("Kalıtım için hangi sözdizimi kullanılır?", "class B(A):", "B inherits A", "class B <- A", "import B(A)", "A", "Üst sınıf, parantez içinde yazılır.")
            ],
            [
                E("Bir sınıf tanımlayıp bir nesne oluşturunuz.", "class + __init__.", "class Ogrenci: def __init__(self, ad): self.ad = ad → og = Ogrenci('Ali').", "self parametresi zorunludur."),
                E("Kalıtımın sağladığı iki avantajı yazınız.", "Yeniden kullanım.", "Kod tekrarının azalması ve davranışların genişletilebilmesi.", "Alt sınıf, üst sınıfın metotlarını kullanır.")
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
