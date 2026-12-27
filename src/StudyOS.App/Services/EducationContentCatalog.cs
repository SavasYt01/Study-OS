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
            "Sayılar tek bir kutu değil, iç içe kümelerdir. Doğal sayılar tam sayıların, tam sayılar rasyonel sayıların içindedir. Rasyonel olmayan sayılara irrasyonel denir; kökü tam olmayan sayılar bu gruba girer.\n\nİşlem önceliği: parantez, üs, çarpma/bölme, toplama/çıkarma. Aynı düzeyde işlemler soldan sağa yapılır.\n\nBir rasyonel ifadeyi sadeleştirmek için pay ve paydayı ortak bölenlerine bölersin; payda sıfır olamaz.\n\nDoğal sayılar sıfır ve pozitif tam sayılardır; tam sayılar doğal sayılar ile negatifleri kapsar. Basamak değeri: 345 = 3·10² + 4·10¹ + 5·10⁰. İşlem önceliği: parantez, üs, çarpma-bölme, toplama-çıkarma. Çarpanlara ayırma: ortak çarpan parantez alma ve iki kare farkı (a² - b² = (a - b)(a + b)). Bölünebilme kuralları: 2 ile son rakam çift, 3 ve 9 ile rakamlar toplamı, 4 ile son iki basamak, 5 ile son rakam 0 veya 5.",
            "Örnek 1: 3/4 + 1/6 = 9/12 + 2/12 = 11/12.\nÖrnek 2: 18 ÷ 3 × 2 = 6 × 2 = 12 (soldan sağa).\nÖrnek 3: √2 irrasyoneldir; √9 = 3 rasyoneldir.",
            "• Payda sıfır olmamalıdır.\n• (a+b)/c = a/c + b/c, ancak a/(b+c) = a/b + a/c değildir.\n• Negatif sayının çift kuvveti pozitif, tek kuvveti negatiftir.\n• İşlem önceliğinde önce parantez, sonra üs çözülür; kalan ve bölüm ayrı kavramlardır.",
            "• Paydalara ortak payda bulmadan toplamak.\n• İşlem önceliğini göz ardı etmek.\n• 0/0 ifadesini tanımlı sanmak.",
            "12 ÷ (2+4) − 3 × 2 işleminin sonucunu bulunuz.", 1, 20,
            ["ogm-materyal", "mebi", "khan-tr", "eba", "bikifi", "alonot"],
            [
                Q("3/5 + 1/4 işleminin sonucu kaçtır?", "4/9", "17/20", "7/20", "4/20", "B", "Ortak payda 20: 12/20 + 5/20 = 17/20."),
                Q("Aşağıdakilerden hangisi irrasyoneldir?", "√16", "0,25", "√7", "-3/2", "C", "7 tam kare olmadığından √7 irrasyoneldir."),
                Q("20 − 6 ÷ 3 × 2 işleminin sonucu kaçtır?", "16", "12", "9", "8", "A", "Önce 6 ÷ 3 = 2, sonra 2 × 2 = 4; 20 − 4 = 16."),
                Q("126 sayısının 3'e bölümünde kalan kaçtır?", "0", "1", "2", "3", "A", "Rakamlar toplamı 1 + 2 + 6 = 9, 3'e tam bölünür.")
            ],
            [
                E("(2/3) ÷ (4/9) işlemini yapınız.", "Bölmeyi çarpmaya çevirin.", "3/2", "İkinci kesrin tersi alınır: 2/3 × 9/4 = 18/12 = 3/2."),
                E("-2 × (3 - 5) + 4 değerini bulunuz.", "Parantezi önce hesaplayın.", "8", "3-5=-2; -2 × -2 = 4; 4+4=8."),
                E("64 - 16 ifadesini iki kare farkı ile çarpanlara ayırınız.", "a² - b² kuralı.", "64 - 16 = 8² - 4² = (8 - 4)(8 + 4) = 4 · 12 = 48.", "Çarpanlara ayırma, işlemi kısaltır.")
            ]),

        Topic("tyt-mat-02", "tyt-matematik", "Çarpanlar ve Katlar",
            "EBOB, EKOK ve asal çarpan ayrıştırması; bölünebilme kuralları.",
            "Sayıyı asal çarpanlarına ayırırsın; EBOB/EKOK hesaplarsın; bölünebilmeyi hızlıca test edersin.",
            "Çarpma ve bölme, üs kavramı.",
            "Her doğal sayı, asal sayıların çarpımı olarak yazılabilir (1 hariç). Asal çarpan ayrıştırma için sayıyı en küçük asaldan başlayarak bölersin.\n\nEBOB, ortak asal çarpanların en küçük üslerinin; EKOK, tüm asal çarpanların en büyük üslerinin çarpımıdır.\n\nİki sayının çarpımı, EBOB × EKOK'a eşittir.\n\nBir sayının bölenleri, o sayıya kalansız bölünen pozitif sayılardır; 12 sayısının bölenleri 1, 2, 3, 4, 6 ve 12 olur. Sayı asal çarpanlarına ayrılırken asal sayıların çarpımı olarak yazılır: 60 = 2² · 3 · 5. Bölen sayısı, asal çarpanların üslerinin bir fazlasının çarpımıyla bulunur; 60 için (2+1)(1+1)(1+1) = 12 bölen vardır.",
            "Örnek: 36 = 2² × 3², 48 = 2⁴ × 3. EBOB = 2² × 3 = 12; EKOK = 2⁴ × 3² = 144. Kontrol: 36 × 48 = 1728 ve 12 × 144 = 1728.",
            "• 12'nin asal çarpanları 2 ve 3'tür; 4 asal değildir.\n• EBOB her zaman EKOK'tan küçük veya eşittir.\n• 1 hiçbir sayıya asal çarpan olarak eklenmez.\n• Asal çarpanların üslerinin bir fazlasını çarp; çıkan sonuç o sayının toplam bölen sayısıdır.",
            "• Ayrıştırmada 1'i asal sanmak.\n• EBOB yerine EKOK almak.\n• Üsleri toplamak yerine karşılaştırmak.",
            "24 ve 90 sayılarının EBOB ve EKOK'unu bulunuz.", 2, 20,
            ["ogm-materyal", "mebi", "khan-tr"],
            [
                Q("24 ve 90'ın EBOB'u kaçtır?", "3", "6", "12", "18", "B", "24=2³×3, 90=2×3²×5; ortak en küçük üsler 2×3=6."),
                Q("Aşağıdakilerden hangisi 8'e tam bölünür?", "124", "136", "142", "150", "B", "Son üç rakam 136, 8'e bölündüğünden sayı da bölünür."),
                Q("EBOB'u 6, EKOK'u 72 olan iki sayıdan biri 24 ise diğeri kaçtır?", "12", "18", "24", "36", "B", "a×b=6×72=432; 432÷24=18."),
                Q("12 sayısının toplam bölen sayısı kaçtır?", "4", "6", "8", "12", "B", "12 = 2² · 3 olduğundan bölen sayısı (2+1)(1+1) = 6 olur: 1, 2, 3, 4, 6, 12.")
            ],
            [
                E("180 sayısını asal çarpanlarına ayırınız.", "En küçük asal bölenle başlayın.", "2² × 3² × 5", "180=2×90=2×2×45=2²×3²×5."),
                E("15 ve 20'nin EKOK'unu bulunuz.", "Asal çarpanları yazın.", "60", "15=3×5, 20=2²×5; EKOK=2²×3×5=60."),
                E("90 sayısını asal çarpanlarına ayırıp bölen sayısını bulunuz.", "Önce 90ı 2, 3 ve 5e sırayla böl.", "2 · 3² · 5; 12 bölen", "90 = 2 · 45 = 2 · 3 · 15 = 2 · 3² · 5 yazılır; bölen sayısı (1+1)(2+1)(1+1) = 12 olur.")
            ]),

        Topic("tyt-mat-03", "tyt-matematik", "Cebirsel İfadeler ve Özdeşlikler",
            "Terim, katsayı, derece; çarpım özdeşlikleri ve çarpanlara ayırma.",
            "Özdeşlikleri tanırsın; ifadeleri hızlıca genişletir ve çarpanlara ayırırsın.",
            "Tam sayılarla çarpma ve toplama.",
            "Cebirsel ifadelerde aynı değikenli terimler toplanabilir: 3x + 5x = 8x. Farklı değişkenler toplanamaz.\n\nTemel özdeşlikler: (a+b)² = a²+2ab+b², (a-b)² = a²-2ab+b², a²-b² = (a-b)(a+b).\n\nÇarpanlara ayırma, bu özdeşlikleri ters yönde kullanmaktır.\n\nCebirsel ifadelerde çarpanlar, ortak çarpan çıkararak ya da özdeşliklerle elde edilir. (x+a)(x+b) çarpımı x² + (a+b)x + ab biçiminde açılır; böylece iki terimli bir ifade köklerine ayrılır. Toplamın ve farkın kareleri özdeşlikleri, a² + 2ab + b² = (a+b)² ve a² - b² = (a-b)(a+b) kalıplarıyla çalışmayı kısaltır.",
            "Örnek: (x+3)² = x² + 6x + 9.\nÖrnek: x² - 25 = (x-5)(x+5).\nÖrnek: 2x + 4 = 2(x+2).",
            "• (a+b)² = a² + b² değildir; 2ab terimi unutulmamalı.\n• a² + b² gerçek sayılarda (a+b)(a+b) değildir.\n• Ortak çarpan paranteze alındığında içindeki terimler bölünür.\n• İki terimli bir çarpımı açarken her terimi diğer terimin her terimiyle çarpan; özdeşlikleri ezberlemeden türet.",
            "• 2ab terimini atlamak.\n• Farklı değişkenleri toplamak.\n• Eksi işaretini dağıtmamak.",
            "(2x-3)² ifadesini genişletiniz.", 3, 25,
            ["ogm-yks", "ogm-materyal", "khan-tr"],
            [
                Q("(x+4)² ifadesinin açılımı nedir?", "x²+16", "x²+8x+16", "x²+4x+16", "x²+4x+8", "B", "2·x·4=8x terimi eklenir."),
                Q("x²-9 ifadesinin çarpanlara ayrılmış hâli nedir?", "(x-3)(x+3)", "(x-9)(x+1)", "(x-3)²", "(x+3)²", "A", "Fark kareleri özdeşliği uygulanır."),
                Q("5x - 15 ifadesinin çarpanlara ayrılmış hâli nedir?", "5(x-3)", "5(x-15)", "x(5-15)", "(5x)(15)", "A", "Ortak çarpan 5 paranteze alınır."),
                Q("(x+3)(x-5) çarpımının açılımı hangisidir?", "x² - 2x - 15", "x² + 2x - 15", "x² - 8x - 15", "x² - 2x + 15", "A", "Orta terim 3 + (-5) = -2, son terim 3 · (-5) = -15 olduğundan açılım x² - 2x - 15 olur.")
            ],
            [
                E("(a-2b)² ifadesini genişletiniz.", "Fark karesi özdeşliğini kullanın.", "a² - 4ab + 4b²", "a² - 2·a·2b + (2b)²."),
                E("4x² - 1 ifadesini çarpanlara ayırınız.", "Fark kareleri.", "(2x-1)(2x+1)", "4x²=(2x)² ve 1=1²."),
                E("x² + 7x + 12 ifadesini çarpanlara ayırınız.", "Çarpımları 12, toplamları 7 olan iki sayıyı ara.", "(x+3)(x+4)", "3 · 4 = 12 ve 3 + 4 = 7 olduğundan ifade (x+3)(x+4) biçiminde yazılır.")
            ]),

        Topic("tyt-mat-04", "tyt-matematik", "Denklem ve Eşitsizlikler",
            "Birinci dereceden denklem, eşitsizlik ve mutlak değer temelleri.",
            "Denklem çözersin; eşitsizlikte yön kurallarını uygularsın; çözümü kontrol edersin.",
            "Cebirsel ifadeler.",
            "Denklemde iki tarafa aynı işlemi yapmak eşitliği korur. Eşitsizlikte iki tarafı negatif bir sayıyla çarpmak veya bölmek eşitsizlik yönünü değiştirir.\n\nMutlak değer, sayının sıfıra uzaklığıdır: |x| = 3 ise x = 3 veya x = -3.\n\nÇözümü bulduktan sonra yerine koyup kontrol etmek güvenli bir alışkanlıktır.\n\nDenklemlerde bilinmeyeni bulmak için iki tarafa aynı işlem uygulanır; parantezler açılır, benzer terimler toplanır ve bilinmeyen tek tarafta toplanır. Eşitsizliklerde ise negatif bir sayıyla çarpma veya bölme sırasında eşitsizlik yön değiştirir. Çözüm kümesi, eşitsizliği sağlayan tüm değerlerin kümesi olarak aralık biçiminde yazılır.",
            "Örnek: 3x - 7 = 11 → 3x = 18 → x = 6.\nÖrnek: -2x > 8 → x < -4 (yön değişti).\nÖrnek: |x-1| = 2 → x = 3 veya x = -1.",
            "• Eşitsizlikte -1 ile çarpınca yön değişir.\n• |x| ≥ 0 her zaman geçerlidir.\n• Denklemde paydaya 0 gelecek değer çözüm olamaz.\n• Eşitsizliği çözerken negatif bir sayıyla çarptığında veya böldüğünde eşitsizlik yönünü çevir.",
            "• Negatifle çarparken yönü değiştirmemek.\n• Mutlak değerde tek çözümü yazmak.\n• Kontrolü atlamak.",
            "-3x + 5 ≤ 14 eşitsizliğini çözünüz.", 4, 25,
            ["ogm-yks", "mebi", "khan-tr"],
            [
                Q("4x + 6 = 22 denkleminin çözümü nedir?", "3", "4", "5", "7", "B", "4x=16 → x=4."),
                Q("-x > 5 eşitsizliğinin çözümü nedir?", "x > -5", "x < -5", "x > 5", "x < 5", "B", "-1 ile çarpınca yön değişir: x < -5."),
                Q("|x+2| = 4 denkleminin çözüm kümesi nedir?", "{2}", "{-6}", "{2, -6}", "{-2, 4}", "C", "x+2=4 → x=2; x+2=-4 → x=-6."),
                Q("x² = 49 denklemini sağlayan x değerlerinin toplamı kaçtır?", "-14", "0", "7", "14", "B", "x = 7 ve x = -7 olmak üzere iki çözüm vardır; toplamları 7 + (-7) = 0 olur.")
            ],
            [
                E("2(x-3) = x+4 denklemini çözünüz.", "Parantezi dağıtın.", "x = 10", "2x-6=x+4 → x=10."),
                E("|2x| = 6 denklemini çözünüz.", "İki durum yazın.", "x = 3 veya x = -3", "2x=6 veya 2x=-6."),
                E("-4x + 3 ≤ 15 eşitsizliğini çözünüz.", "Önce 3ü diğer tarafa taşı, sonra -4 ile böl.", "x ≥ -3", "3 taşınır: -4x ≤ 12. Negatif sayıyla bölünce yön değişir: x ≥ -3.")
            ]),

        Topic("tyt-mat-05", "tyt-matematik", "Oran, Yüzde ve Olasılık",
            "Oran-orantı, yüzde hesabı ve temel olasılık; TYT'nin sık kullanılan araçları.",
            "Oran kurarsın; yüzde artış/azalış hesaplarsın; basit olasılık bulursun.",
            "Kesirler ve çarpma.",
            "Oran, iki niceliğin karşılaştırmasıdır: a/b = c/d ise ad = bc (çapraz çarpım).\n\nYüzde, 100'e göre orandır. %20 artış, yeni değerin eskisinin 1,20 katıdır; %20 indirim 0,80 katıdır. Ardışık yüzdeler toplanmaz, çarpılır.\n\nOlasılık, olumlu sonuç sayısının tüm eş olası sonuç sayısına oranıdır ve 0 ile 1 arasındadır.\n\nYüzde, bir sayının yüz bölünmüş hâlindeki karşılığıdır; %20 değeri 0,2 ya da 1/5 demektir. Bir sayının yüzdesini bulmak için sayı ile oran çarpılır, verilen yüzde ve sonuçtan sayı ters işlemle bulunur. Olasılık, elverişli durum sayısının tüm durumlara oranıdır ve daima 0 ile 1 arasındadır.",
            "Örnek: 3/5 = x/20 → 5x = 60 → x = 12.\nÖrnek: 200 TL'ye %15 zam → 200 × 1,15 = 230 TL.\nÖrnek: 1-6 zarla çift sayı gelme olasılığı 3/6 = 1/2.",
            "• %20 artış ardından %20 indirim başa dönmez: 1,20 × 0,80 = 0,96.\n• Olasılıklar toplamı 1'dir.\n• Oran kurarken birimler aynı sırada olmalıdır.\n• Yüzdesi verilen sayıyı ters işlemle bul: sonucu yüze böl, oranla çarp.",
            "• Ardışık yüzdeleri toplamak.\n• Çapraz çarpımı yanlış kurmak.\n• Olasılığı 100 üzerinden yazmak.",
            "Bir ürün 400 TL'ye %25 indirim gördükten sonra %20 zamlanırsa son fiyat nedir?", 5, 25,
            ["ogm-materyal", "mebi", "khan-tr"],
            [
                Q("80'in %35'i kaçtır?", "24", "28", "32", "36", "B", "80 × 0,35 = 28."),
                Q("2/3 = x/12 ise x kaçtır?", "6", "8", "9", "10", "B", "3x=24 → x=8."),
                Q("İki yazı tura atışında en az bir yazı gelme olasılığı kaçtır?", "1/4", "1/2", "3/4", "1", "C", "4 durumun 3'ünde en az bir yazı vardır."),
                Q("Bir sayının %25i 40 ise sayı kaçtır?", "100", "160", "200", "640", "B", "x · 0,25 = 40 denkleminden x = 40 / 0,25 = 160 bulunur.")
            ],
            [
                E("120'nin %15 fazlası kaçtır?", "Çarpanı belirleyin.", "138", "120 × 1,15 = 138."),
                E("Bir torbada 3 kırmızı, 2 mavi top var. Kırmızı çekme olasılığı nedir?", "Toplam top sayısını bulun.", "3/5", "5 topun 3'ü kırmızı."),
                E("Bir zar atıldığında asal sayı gelme olasılığı kaçtır?", "Zarın 6 eşit yüzü olduğunu unutma.", "1/2", "Asal yüzler 2, 3 ve 5tir; elverişli 3, tüm 6 olduğundan olasılık 3/6 = 1/2 olur.")
            ]),

        Topic("tyt-mat-06", "tyt-matematik", "Üslü Sayılar",
            "Üs alma işleminin kuralları; aynı tabanlı üslü sayıların işlemleri.",
            "Üs kurallarını (çarpma, bölme, kuvvet) uygularsın; negatif ve sıfır üssü yorumlarsın.",
            "Sayılar ve İşlemler.",
            "Üs, bir sayının kaç kez kendisiyle çarpıldığını gösterir. Aynı tabanlı üslü sayılarda çarpma üsleri toplar: a^m · a^n = a^(m+n). Bölmede üsler çıkarılır.\n\n(a^m)^n = a^(m·n) kuraldır. Negatif üs tersine çevirir: a^(-n) = 1/a^n. Sıfırdan farklı her sayının 0. kuvveti 1'dir.\n\nTaban negatifse çift üs pozitif, tek üs negatif sonuç verir.\n\nÜs, bir sayının kaç kez kendisiyle çarpıldığını gösterir. Aynı tabanda çarpanlarda üsler toplanır, bölmede çıkarılır ve üslü sayının üssü üsler çarpılır. Negatif üs tersine çevirir: a^(-n) = 1/a^n; sıfırdan farklı her sayının 0. kuvveti 1dir. Kesirli üs kök anlamı taşır: a^(m/n) ifadesinde önce ninci kök alınır, sonra minci kuvvete yükseltilir.",
            "2^3 · 2^2 = 2^5 = 32. (3^2)^2 = 3^4 = 81. 5^(-2) = 1/25.",
            "• a^m · a^n = a^(m+n); a^m / a^n = a^(m-n).\n• a^0 = 1 (a ≠ 0).\n• a^(-n) = 1/a^n.\n• Kesirli üste önce paydadaki kökü al, sonra paydaki güce yükselt; negatif üssün tersini almayı unutma.",
            "• Üsleri tabanla çarpmak (2^3 · 2^2 = 4^5 değil).\n• Negatif üssü negatif sayı sanmak.\n• (-2)^2 ile -2^2 karıştırmak.",
            "2^5 · 4^2 işleminin sonucunu 2'nin kuvveti olarak yazınız.", 6, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("2^3 · 2^2 işleminin sonucu kaçtır?", "16", "32", "64", "8", "B", "Aynı tabanda çarpmada üsler toplanır: 2^5 = 32."),
                Q("3^0 + 2^(-1) işleminin sonucu kaçtır?", "3/2", "1/2", "2", "5/2", "A", "3^0 = 1, 2^(-1) = 1/2; toplam 3/2."),
                Q("(2^3)^2 işleminin sonucu kaçtır?", "64", "32", "12", "128", "A", "Üsler çarpılır: 2^6 = 64."),
                Q("8 üssü 2/3 kaçtır?", "2", "4", "16", "64", "B", "Önce 8in küpkökü alınır: 8^(1/3) = 2, sonra karesi alınır: 2² = 4 olur.")
            ],
            [
                E("2^5 · 4^2 sonucunu 2'nin kuvveti olarak yazınız.", "4'ü 2^2 olarak yaz.", "2^9", "4^2 = 2^4; 2^5 · 2^4 = 2^9 = 512."),
                E("27 üssü 2/3 ifadesini hesaplayınız.", "Önce 27nin küpkökünü al, sonra karesini bul.", "9", "27^(1/3) = 3 ve 3² = 9 olduğundan sonuç 9dur.")
            ]),

        Topic("tyt-mat-07", "tyt-matematik", "Köklü Sayılar",
            "Karekök alma kuralları; kök içinden çarpan çıkarma ve kök altına girme.",
            "Karekökün özelliklerini uygularsın; köklü ifadeleri sadeleştirirsin.",
            "Üslü Sayılar.",
            "Karekök, karesi verilen sayıyı bulma işlemidir. Çarpımın kökü köklerin çarpımıdır: √(a·b) = √a · √b. Bu kural kök içini sadeleştirmek için kullanılır.\n\n√(a/b) = √a / √b. Kök içinden çarpan çıkarırken tam kare bölenleri ararsın: √72 = √(36·2) = 6√2.\n\nNegatif sayının gerçek sayılarda karekökü yoktur; √(a^2) = |a|.\n\nKarekök, karesi verilen sayıyı bulma işleminin tersidir ve kök içindeki sayı tam kare çarpanlarına ayrılıp kök dışına çıkarılır: √50 = √(25 · 2) = 5√2. Köklü ifadeler katsayı ve kök olmak üzere iki parçaya ayrılır; aynı köklü terimler katsayıları toplanarak birleştirilir. Çarpmada kök içleri birleştirilir: √a · √b = √(ab).",
            "√50 = √(25·2) = 5√2. √8 + √18 = 2√2 + 3√2 = 5√2. √16 = 4.",
            "• √(a·b) = √a · √b (a, b ≥ 0).\n• √(a/b) = √a / √b (b > 0).\n• Kök içindeki tam kareler dışarı çıkar.\n• Kök içindeki sayıyı tam kare çarpanlarına ayır; kök dışına çıkan katsayıyla kök içinde kalanı çarpmayı unutma.",
            "• √(a+b) = √a + √b sanmak (yanlıştır).\n• Tam kare böleni gözden kaçırmak.\n• √(a^2) = a yazıp mutlak değeri unutmak.",
            "√12 + √27 ifadesini sadeleştirip toplayınız.", 7, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("√32 ifadesinin en sade hâli nedir?", "2√8", "4√2", "8√2", "2√4", "B", "√32 = √(16·2) = 4√2."),
                Q("√3 · √12 işleminin sonucu kaçtır?", "6", "36", "√15", "9", "A", "√36 = 6."),
                Q("√2 + √8 toplamı nedir?", "3√2", "√10", "2√4", "4", "A", "√8 = 2√2; √2 + 2√2 = 3√2."),
                Q("(√5 + √3)(√5 - √3) işleminin sonucu kaçtır?", "2", "8", "√5 - √3", "16", "A", "Farkın kareleri özdeşliğiyle (√5)² - (√3)² = 5 - 3 = 2 bulunur.")
            ],
            [
                E("√12 + √27 toplamını sadeleştiriniz.", "Tam kare bölenleri ara: 12 = 4·3, 27 = 9·3.", "5√3", "√12 = 2√3; √27 = 3√3; toplam 5√3."),
                E("√72 ifadesini sadeleştirip √8 ile toplayınız.", "72yi 36 · 2 olarak ayır.", "8√2", "√72 = √(36 · 2) = 6√2 ve √8 = √(4 · 2) = 2√2 olduğundan toplam 6√2 + 2√2 = 8√2 olur.")
            ]),

        Topic("tyt-mat-08", "tyt-matematik", "Mutlak Değer",
            "Mutlak değerin anlamı; denklemlerde ve ifadelerde kullanımı.",
            "Mutlak değeri uzaklık olarak yorumlarsın; basit mutlak değerli denklemleri çözüp ifadeleri sadeleştirirsin.",
            "Sayılar ve İşlemler.",
            "Mutlak değer bir sayının sıfıra uzaklığıdır; her zaman negatif olmayan değerdir: |5| = 5, |-5| = 5.\n\n|a| = a ifadesi a ≥ 0 için a, a < 0 için -a olur. Mutlak değerli denklem çözümünde iki durum ayrılır: |x - 3| = 2 ise x - 3 = 2 veya x - 3 = -2, yani x = 5 veya x = 1.\n\nToplama işleminde |a + b| ≤ |a| + |b|; eşitlik a ve b aynı işaretliyken sağlanır.\n\nMutlak değer, bir sayının sıfıra olan uzaklığını gösterir ve daima sıfır ya da pozitiftir. |x − a| ifadesi, x in sayı doğrusunda a noktasına uzaklığını verir; bu nedenle |x − a| = k denkleminde x, a noktasının iki yönünde k birim uzaklıkta aranır. Eşitsizliklerde ifade, sayı doğrusunda bir aralık olarak yorumlanır.",
            "|-7| = 7. |x - 3| = 2 → x = 5 veya x = 1. |(-3) + 5| = 2 < 8 = |-3| + |5|.",
            "• |a| ≥ 0 her zaman.\n• |a·b| = |a| · |b|.\n• |a + b| ≤ |a| + |b|.\n• Mutlak değeri olan denklemin iki olası durumunu da yaz; eşitsizlikleri sayı doğrusunda aralık olarak göster.",
            "• Mutlak değerin sonucu negatif sanmak.\n• İki durumu (pozitif/negatif) yazmayı unutmak.\n• |a| = -a ifadesini a pozitifken kullanmak.",
            "|2x - 4| = 6 denklemini sağlayan x değerlerini bulunuz.", 8, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("|-4| + |3| işleminin sonucu kaçtır?", "1", "7", "-7", "-1", "B", "|-4| = 4, |3| = 3; toplam 7."),
                Q("|x - 2| = 5 denklemini sağlayan x değerleri toplamı kaçtır?", "4", "10", "-4", "0", "A", "x = 7 veya x = -3; toplam 4."),
                Q("|a·b| = 12 ve |a| = 3 ise |b| kaçtır?", "4", "9", "36", "-4", "A", "|a·b| = |a|·|b| → 12 = 3·|b| → |b| = 4."),
                Q("|x| > 2 eşitsizliğini sağlayan x için doğru olan hangisidir?", "x > 2 veya x < -2", "-2 < x < 2", "x > -2", "0 < x < 2", "A", "Mutlak değeri 2den büyük olan sayılar 2nin sağında veya solundadır: x > 2 veya x < -2 olur.")
            ],
            [
                E("|2x - 4| = 6 denklemini çözünüz.", "İki durum yaz: içerideki pozitif ve negatif.", "x = 5 veya x = -1", "2x - 4 = 6 → x = 5; 2x - 4 = -6 → x = -1."),
                E("|x - 5| < 3 eşitsizliğini sağlayan tam sayı x değerlerini yazınız.", "5ten 3 birim uzaktaki iki ucu bul.", "3, 4, 5, 6, 7", "2 < x < 8 aralığı bulunur; bu aralıktaki tam sayılar 3, 4, 5, 6 ve 7dir.")
            ]),

        Topic("tyt-mat-09", "tyt-matematik", "Bölme ve Bölünebilme",
            "Bölme işlemi terimleri; 2, 3, 4, 5, 6, 9, 10 kuralına bölünebilme kuralları.",
            "Bölünebilme kurallarını uygulayıp bölme işleminin pay, bölen, bölüm ve kalan ilişkisini kurarsın.",
            "Sayılar ve İşlemler.",
            "Bölmede bölünen = bölen × bölüm + kalan; kalan bölenin mutlak değerinden küçüktür.\n\nBölünebilme kuralları: 2 → son rakam çift; 3 → rakamlar toplamı 3'ün katı; 4 → son iki rakam 4'ün katı; 5 → son rakam 0 veya 5; 6 → 2 ve 3 kuralları birlikte; 9 → rakamlar toplamı 9'un katı; 10 → son rakam 0.\n\nBu kurallar büyük sayıları hızla elemede kullanılır.\n\nBölme işleminde bölünen, bölen, bölüm ve kalansız bölmede kalan sıfırdır: bölünen = bölen × bölüm + kalan. Bölünebilme kuralları kalana bakmadan sonucu tahmin etmeyi sağlar: 2 ile son rakam çift, 3 ile rakamlar toplamı 3ün katı, 4 ile son iki basamak 4ün katı, 5 ile son rakam 0 veya 5, 9 ile rakamlar toplamı 9un katı olmalıdır. 6 ile bölünebilme için hem 2 hem 3 koşulu birlikte sağlanmalıdır.",
            "735 sayısı 3'e bölünür (7+3+5=15). 1248 sayısının 4'e bölünmesi: son iki rakam 48. Bölünen = bölen×bölüm+kalan.",
            "• bölünen = bölen × bölüm + kalan.\n• 0 ≤ kalan < bölen.\n• 3 ve 9 kuralı rakamlar toplamına bakar.\n• 4 ile bölünebilmede yalnız son iki basamağa, 6 ile bölünebilmede hem 2 hem 3 koşuluna bak.",
            "• Kalanı bölenin üstünde değer olarak kullanmak.\n• 6 kuralında 3 kuralını tek başına yetmiş saymak.\n• 4 kuralında son rakama bakmak (son iki rakam bakılır).",
            "4 basamaklı 2A7B sayısının 3 ile bölünebilmesi için A + B toplamının alabileceği en küçük değeri bulunuz (A ve B birer rakam).", 9, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("4537 sayısı hangisiyle kesin bölünmez?", "2", "Toplam 19 olduğu için", "3", "Yukarıdakilerden hiçbiri", "A", "Son rakam 7 tek; 2'ye bölünmez."),
                Q("3A5 sayısı 9 ile bölünüyorsa A kaçtır?", "1", "3", "9", "0", "A", "3+A+5 = 8+A 9'un katı olmalı → A = 1."),
                Q("Bir bölme işleminde bölen 6, kalan en fazla kaç olabilir?", "6", "5", "7", "0", "B", "Kalan bölenin altında: en fazla 5."),
                Q("Aşağıdakilerden hangisi 6 ile tam bölünür?", "123", "125", "127", "129", "A", "6 ile bölünme için hem son rakam çift (2 koşulu) hem rakamlar toplamı 3ün katı (3 koşulu) gerekir; 1 + 2 + 3 = 6 olduğundan 123 uygundur.")
            ],
            [
                E("Rakamları farklı en büyük 3 basamaklı sayının 9 ile bölümünden kalanı bulunuz.", "Rakamlar toplamına bak.", "kalan 9", "En büyük sayı 987; 9+8+7 = 24; 24 = 9·2+6 → kalan 6."),
                E("12345 sayısının 4 ile bölümünde kalanı bulunuz.", "4 ile bölmede yalnız son iki basamağa bakılır.", "1", "Son iki basamak 45tir: 45 = 4 · 11 + 1 olduğundan kalan 1 olur.")
            ]),

        Topic("tyt-mat-10", "tyt-matematik", "EBOB ve EKOK",
            "En büyük ortak bölen ve en küçük ortak kat; asal çarpanlarla hesaplama.",
            "EBOB-EKOK'u asal çarpanlara ayırarak bulursun; problemlerde hangisinin gerektiğini ayırt edersin.",
            "Bölme ve Bölünebilme.",
            "EBOB iki sayıyı ortak bölenlerin en büyüğüdür; asal çarpanlarda ortak tabanların en küçük üsleri alınır. EKOK ortak katların en küçüğüdür; tüm tabanların en büyük üsleri alınır.\n\nİki sayı için EBOB × EKOK = sayıların çarpımı.\n\nProblem ipuçları: aynı anda bölünen en büyük değer EBOB; aynı anda katı olan en küçük değer EKOK.\n\nEBOB, iki veya daha çok sayının ortak bölenlerinin en büyüğüdür; EKOK ise ortak katların en küçüğüdür. Asal çarpan ayrımlarında EBOB için ortak asalların en küçük üsleri, EKOK için tüm asalların en büyük üsleri alınır. İki sayı için EBOB ile EKOK çarpımları, o sayıların çarpımına eşittir; bu ilişki birçok soruyu tek işlemle çözdürür.",
            "EBOB(12, 18) = 6; EKOK(12, 18) = 36; 6 × 36 = 12 × 18 = 216.",
            "• Ortak asal bölenlerin en küçük üsleri → EBOB.\n• Tüm asal bölenlerin en büyük üsleri → EKOK.\n• EBOB × EKOK = a × b.\n• İki sayının çarpımı, EBOB ile EKOK çarpımına eşittir.",
            "• EBOB ile EKOK'un problem türünü karıştırmak.\n• En büyük üssü EBOB'da kullanmak.\n• 1'in asal sayı sanmak.",
            "İki şerit 36 cm ve 48 cm uzunlukta; en uzun kaç cm'lik parçalara hiç artmadan kesilebilir?", 10, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("EKOK(8, 12) kaçtır?", "24", "96", "4", "48", "A", "2^3 ve 2^2·3 → EKOK 2^3·3 = 24."),
                Q("EBOB(16, 24) kaçtır?", "8", "48", "4", "2", "A", "Ortak bölümler 2^3 = 8."),
                Q("Aynı anda çalan iki zil 9 ve 12 dakikada bir çalıyor; ilk birlikte çaldıktan sonra tekrar kaç dakikada bir birlikte çalar?", "3", "36", "21", "108", "B", "EKOK(9, 12) = 36."),
                Q("İki sayının çarpımı 288 ve EBOBları 12 ise EKOKları kaçtır?", "12", "24", "36", "48", "B", "EKOK = çarpım / EBOB = 288 / 12 = 24 bulunur.")
            ],
            [
                E("36 ve 48 cm'lik şeritler eşit ve en uzun parçalara kesilecek; parça kaç cm olur?", "Hiç artma → ortak bölen.", "12 cm", "EBOB(36, 48) = 12 cm; her şerit tam bölünür."),
                E("4 ve 6 sayılarının EBOB ve EKOK değerlerini çarpıp sonuçları karşılaştırınız.", "Önce 4 = 2², 6 = 2 · 3 ayırması yap.", "EBOB 2, EKOK 12; çarpım 24 = 4 · 6", "EBOB = 2, EKOK = 12 bulunur; 2 · 12 = 24 ve 4 · 6 = 24 olduğundan iki sonuç eşittir.")
            ]),

        Topic("tyt-mat-11", "tyt-matematik", "Basit Eşitsizlikler",
            "Eşitsizlik çözümü; işaret değişimi kuralı ve aralık gösterimi.",
            "Birinci dereceden eşitsizliği çözer; her iki tarafı negatifle çarparken eşitsizliğin yönünü çevirirsin.",
            "Denklem ve Eşitsizlikler.",
            "Eşitsizlik denklemler gibi çözülür; tek fark: her iki tarafı negatif bir sayıyla çarpar veya bölersen yön değişir. Örnek: -2x > 6 ise x < -3.\n\nToplama ve çıkarmada yön değişmez. Aralık gösteriminde açık uç (kesirli parantez) eşitliği dışlar; köşeli parantez içerir.\n\nTam sayı istenirse aralıktaki tam sayılar sayılır.\n\nEşitsizlikler, çözümü bir aralık veya kümeler hâlinde olan ifadelerdir. Her iki tarafa aynı sayı ekleme veya çıkarma çözümü değiştirmez; negatif sayıyla çarpma veya bölmede eşitsizlik yön değişir. Birden fazla eşitsizlik aynı anda verildiğinde her biri ayrı ayrı çözülür ve çözümlerin kesişimi alınır.",
            "-3x > 9 → x < -3. 2 ≤ x < 5 aralığındaki tam sayılar: 2, 3, 4.",
            "• Negatifle çarpma/bölmede yön çevrilir.\n• Toplama/çıkarmada yön değişmez.\n• Sınırların dahil olup olmadığı ayrı kontrol edilir.\n• Aynı anda sağlanan iki eşitsizlik için ayrı ayrı çözümlerin kesişimini al.",
            "• Negatifle bölmeyi unutup yönü korumak.\n• Aralık sınırını yanlış dahil etmek.\n• Tam sayı istenirken tüm reelleri saymak.",
            "-3x + 5 < 14 eşitsizliğini çözünüz.", 11, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("-2x > 6 ise x için doğru olan nedir?", "x > -3", "x < -3", "x > 3", "x < 3", "B", "Negatifle bölünce yön çevrilir: x < -3."),
                Q("1 < x ≤ 4 aralığındaki tam sayıların toplamı kaçtır?", "6", "10", "9", "5", "C", "Tam sayılar 2, 3, 4; toplam 9."),
                Q("x + 5 < 8 ve x tam sayı ise x'in en büyük değeri kaçtır?", "2", "3", "4", "-3", "A", "x < 3; en büyük tam sayı 2."),
                Q("x - 4 > 1 ve 2x < 14 eşitsizliklerini aynı sağlayan tam sayı x kaçtır?", "Yalnız 6", "5 ve 6", "5, 6 ve 7", "4, 5 ve 6", "A", "İlk eşitsizlikten x > 5, ikinciden x < 7 bulunur; aradaki tek tam sayı 6dır.")
            ],
            [
                E("-3x + 5 < 14 eşitsizliğini çözünüz.", "Önce 5'i çıkarıp negatifle böl.", "x > -3", "-3x < 9 → x > -3 (yön çevrilir)."),
                E("x + 2 ≥ 0 ve 3x < 12 eşitsizliklerini aynı sağlayan tam sayıları yazınız.", "Her iki eşitsizliği ayrı çöz, sonra kesişimi al.", "-2, -1, 0, 1, 2, 3", "x ≥ -2 ve x < 4 bulunur; bu aralıktaki tam sayılar -2, -1, 0, 1, 2 ve 3tür.")
            ]),

        Topic("tyt-mat-12", "tyt-matematik", "Kümeler",
            "Küme gösterimi, alt küme ve eleman sayısı; iki kümenin birleşim ve kesişimi.",
            "Kümeleri eleman sayısıyla ilişkilendirir; alt küme sayısını hesaplar; Venn problemlerini kurarsın.",
            "Temel kavramlar.",
            "Küme, iyi tanımlanmış nesneler topluluğudur. s(A) eleman sayısını gösterir. n elemanlı kümenin alt küme sayısı 2^n; gerçek alt küme sayısı 2^n - 1'dir.\n\nBirleşim ve kesişimde eleman sayısı: s(A∪B) = s(A) + s(B) - s(A∩B).\n\nVenn şeması üç kümeli problemlerde de aynı mantıkla çalışır; merkezden dışa doğru doldurulur.\n\nKümeler, ortak özellik taşıyan nesneler topluluğudur. Birleşim tüm elemanları, kesişim yalnızca ortak elemanları, fark ise bir kümede olup diğerinde olmayan elemanları içerir. Evrensel küme içinde o kümede bulunmayan elemanların oluşturduğu kümeye tamamlayıcı küme denir. n elemanlı bir kümenin toplam alt küme sayısı 2^n formülüyle bulunur.",
            "s(A) = 3 ise alt küme sayısı 8. s(A) = 5, s(B) = 7, s(A∩B) = 2 → s(A∪B) = 10.",
            "• s(A∪B) = s(A) + s(B) - s(A∩B).\n• n elemanlı kümenin alt küme sayısı 2^n.\n• ∅ boş kümedir; s(∅) = 0.\n• Kesişimdeki elemanı birleşimde iki kez saymadan bir kez düşür; tamamlayıcı küme için evrenselden çıkar.",
            "• Birleşimde kesişimi iki kez saymak.\n• Alt küme formülünü n yerine 2n yazmak.\n• Boş kümeyi elemanlı sanmak.",
            "Sınıfta 28 öğrencinin 18'i matematik, 15'i fizik kulübünde; ikisinde de bulunan 10 ise ikisinde de bulunmayan kaç öğrenci vardır?", 12, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("s(A) = 4 ise A'nın alt küme sayısı kaçtır?", "8", "16", "4", "15", "B", "2^4 = 16."),
                Q("s(A∪B) = 20, s(A) = 12, s(B) = 11 ise s(A∩B) kaçtır?", "3", "2", "4", "1", "A", "12 + 11 - s = 20 → s = 3."),
                Q("s(A) = 0 ise A hangi kümedir?", "Tek elemanlı", "Boş küme", "Evrensel küme", "Tanımsız", "B", "Elemanı olmayan küme boş kümedir."),
                Q("Evrensel küme E = {1, 2, 3, 4, 5, 6} ve A = {2, 4} olduğunda Anın tamamlayıcısı kaç elemanlıdır?", "2", "4", "6", "8", "B", "Ade olup Ede olmayan elemanlar 1, 3, 5 ve 7dir; tamamlayıcı 4 elemanlıdır.")
            ],
            [
                E("28 öğrencinin 18'i matematik, 15'i fizik kulübünde, 10'u ikisinde de; ikisinde de bulunmayan kaçtır?", "Birleşim formülünü kullan.", "5", "s(A∪B) = 18+15-10 = 23; 28-23 = 5 öğrenci."),
                E("n(A) = 5, n(B) = 3 ve n(A ∩ B) = 1 ise n(A ∪ B) kaçtır?", "Birleşim formülünü uygula.", "7", "n(A ∪ B) = n(A) + n(B) - n(A ∩ B) = 5 + 3 - 1 = 7 olur.")
            ]),

        Topic("tyt-mat-13", "tyt-matematik", "Fonksiyonlar (Temel)",
            "Fonksiyon kavramı; değer hesaplama ve doğrusal fonksiyon grafiği.",
            "Fonksiyonun girdi-çıktı ilişkisini kurar; f(x) değerini hesaplar; doğrusal fonksiyonun eğimini yorumlar.",
            "Denklem ve Eşitsizlikler.",
            "Fonksiyon her girdiye tam bir çıktı eşleyen kuraldır. f(x) = 2x + 1 fonksiyonunda x = 3 için f(3) = 7.\n\nDoğrusal fonksiyon f(x) = ax + b biçimindedir; a eğim (artış hızı), b y eksenini kestiği noktadır. a pozitifse artan, negatifse azalandır.\n\nHer fonksiyon denklemdir ama her denklem fonksiyon değildir; bir girdiye iki çıktı eşlenemez.\n\nFonksiyon, her elemanı yalnız bir çıktıya eşleyen ilişkidir. Fonksiyon bağıntısında x değeri yerine konularak görüntü bulunur; verilen görüntüden x değeri ters işlemle bulunabilir. Tanım kümesi girilebilecek x değerlerini, görüntü kümesi ise elde edilebilecek f(x) değerlerini gösterir. Bir fonksiyonun grafiği, x ile f(x) eşleşmelerini koordinat sisteminde gösterir.",
            "f(x) = 3x - 2 için f(4) = 10. f(x) = -x + 5 azalandır. f(x) = 2x doğrudan orantıdır.",
            "• f(a) hesabı: x yerine a yazılır.\n• f(x) = ax + b'de a eğimdir.\n• a > 0 artan, a < 0 azalan.\n• Verilen f(x) değerinden x i bulmak için denklemi kurup ters işlemleri uygula.",
            "• f(x+1) hesabında x + 1 yerine yazmayı unutmak.\n• Eğimi b ile karıştırmak.\n• Aynı girdiye iki çıktıyı fonksiyon saymak.",
            "f(x) = 2x + 3 ise f(f(1)) değerini bulunuz.", 13, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("f(x) = 3x - 2 ise f(4) kaçtır?", "10", "6", "14", "8", "A", "3·4 - 2 = 10."),
                Q("f(x) = 5 - x fonksiyonu için hangisi doğrudur?", "Artandır", "Azalandır", "Sabit", "Tanımsız", "B", "Eğim -1 negatif; azalandır."),
                Q("f(x) = x^2 ve f(3) + f(2) kaçtır?", "13", "25", "10", "36", "A", "9 + 4 = 13."),
                Q("f(x) = 3x + 6 olduğunda f(x) = 0 ise x kaçtır?", "-2", "0", "2", "6", "A", "3x + 6 = 0 denkleminden 3x = -6, x = -2 bulunur.")
            ],
            [
                E("f(x) = 2x + 3 ise f(f(1)) değerini bulunuz.", "Önce içteki hesabı yap.", "11", "f(1) = 5; f(5) = 2·5 + 3 = 11."),
                E("f(x) = 4x - 8 olduğunda f(x) = 12 ise x kaçtır.", "4x - 8 = 12 denklemini çöz.", "x = 5", "4x = 20 bulunur; x = 20 / 4 = 5 olur.")
            ]),

        Topic("tyt-mat-14", "tyt-matematik", "Problemler: Sayı ve Kesir",
            "Sayı, kesir ve yaş problemlerinde denklem kurma.",
            "Problem metnini denkleme çevirir; kontrol ederek çözümün problemle uyumunu doğrularsın.",
            "Denklem ve Eşitsizlikler.",
            "Problem çözümünde bilinmeyen seçilir, koşullar denkleme yazılır, çözüm kontrol edilir.\n\nSayı problemi örneği: 'İki sayının toplamı 48, farkı 12' → x + y = 48, x - y = 12 → x = 30, y = 18.\n\nYaş problemlerinde geçmiş ve gelecek tüm kişilere aynı yıl sayısı eklenir; orantı yıllara göre kurulur.\n\nSayı problemlerinde bilinmeyen bir değişkenle ifade edilir, sonra verilen koşul denklem hâline getirilir. Toplamı ve farkı verilen iki sayı, toplam-fark ilişkisiyle; oranı verilen sayılar kat olarak yazılarak çözülür. Kesir problemlerinde verilen kesir, aranan sayının çarpımıyla eşitlenir; sonucun problem bağlamında anlamı kontrol edilmelidir.",
            "Toplamı 48 ve farkı 12 olan sayılar 30 ve 18'dir. '5 yıl sonra yaşları toplamı 40' → bugünkü toplam 30.",
            "• Bilinmeyeni x seç ve koşulları yaz.\n• Yaş problemlerinde herkese aynı yıl eklenir.\n• Çözümü problemle kontrol et.\n• Problemi yazıya dök, bilinmeyeni x koyup koşulu denklem olarak yaz ve çözümü bağlama sor.",
            "• '5 yıl sonra' bilgisini yalnızca birine eklemek.\n• Çözümü kontrol etmeden bitirmek.\n• Kesir probleminde bütün belirsizse oran kurmak.",
            "İki sayının toplamı 60, küçük sayının 3 katı büyük sayıya eşittir; sayıları bulunuz.", 14, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Toplamı 36 ve farkı 8 olan sayıların büyüğü kaçtır?", "22", "14", "28", "20", "A", "x+y=36, x-y=8 → x=22."),
                Q("Ali bugün 12 yaşında; 6 yıl sonra kaç yaşında olur?", "17", "18", "16", "6", "B", "12+6 = 18."),
                Q("Bir sayının 1/4'ü 6 ise sayı kaçtır?", "24", "12", "10", "18", "A", "x/4 = 6 → x = 24."),
                Q("Bir sayının yarısı ile üçte birinin toplamı 10 ise sayı kaçtır?", "10", "12", "15", "18", "B", "x/2 + x/3 = 10 denkleminden 5x/6 = 10, x = 12 bulunur.")
            ],
            [
                E("Toplamı 60; küçük sayının 3 katı büyük sayı. Sayıları bulunuz.", "Küçük sayıyı x seç.", "15 ve 45", "x + 3x = 60 → x = 15; büyük sayı 45."),
                E("Bir sayının 5 ile bölümünden 3 çıkarılırsa sonuç 7 ise sayı kaçtır?", "İşlemi tersinden geriye doğru yaz.", "50", "Sonuç 7 ise bölüm 10dur; 10 · 5 = 50 olduğundan sayı 50dir.")
            ]),

        Topic("tyt-mat-15", "tyt-matematik", "Problemler: Yüzde, Kâr-Zarar ve İskonto",
            "Yüzde hesapları; kâr-zarar yüzdesi ve iskonto uygulamaları.",
            "Yüzdeyi kesir veya oran olarak kullanır; kâr-zarar ve iskonto problemlerinde temel değeri doğru seçersin.",
            "Oran, Yüzde ve Olasılık.",
            "Yüzde, paydası 100 olan kesirdir: %25 = 1/4 = 0,25. Bir değerin yüzde p'si = değer × p/100.\n\nKâr-zarar, alış fiyatına göre hesaplanır: kâr yüzdesi = (satış - alış)/alış × 100. İskonto etiket fiyatından yapılır; iskontolu fiyat = etiket × (1 - iskonto).\n\nArt arda yüzde değişimlerinde ikinci yüzde önceki yeni değere uygulanır; yüzdeler toplanmaz.\n\nYüzde artış ve azalışlarda taban değer her adımda değiştiğinden art arda eşit yüzdeler birbirini götürmez; %10 artış sonrası %10 indirim net kayıp doğurur. Kâr, satış fiyatı ile alış fiyatının farkıdır ve kâr yüzdesi alış fiyatına oranlanır. İskonto, etiket üzerinden yapılan indirimdir; verilen satış fiyatından etiket fiyatı ters yüzdeyle bulunur. KDV ise satış fiyatına eklenen vergi oranıdır.",
            "200 TL'lik ürün %20 iskonto → 160 TL. 100 TL alış, 125 TL satış → %25 kâr. %20 artış ardından %20 azalış → %4 net azalış.",
            "• Kâr yüzdesi alış fiyatına göredir.\n• İskonto etiket fiyatından hesaplanır.\n• Art arda yüzdeler çarpılarak birleşir.\n• Yüzde değişimde her adımda yeni tabanı al; kâr yüzdesini alışa, iskontoyu etikete oranla.",
            "• Kârı satış fiyatına göre hesaplamak.\n• Yüzdeleri art arda toplamak.\n• İskontoyu satış fiyatından indirmek.",
            "Alış fiyatı 400 TL olan ürün %25 kârla satılırsa satış fiyatı kaç TL olur?", 15, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("%30 iskonto ile 250 TL'ye düşen ürünün etiket fiyatı kaç TL'dir?", "325", "357", "280", "175", "B", "Etiket × 0,7 = 250 → etiket ≈ 357 TL."),
                Q("120 TL alış, 90 TL satış → zarar yüzdesi kaçtır?", "%25", "%30", "%20", "%15", "A", "30/120 = %25 zarar."),
                Q("Bir fiyat önce %10 artırılıp sonra %10 indirilirse net değişim nedir?", "%1 azalış", "Değişmez", "%1 artış", "%10 azalış", "A", "1,1 × 0,9 = 0,99 → %1 azalış."),
                Q("Etiketi 240 TL olan ürüne %25 iskonto uygulanırsa satış fiyatı kaç TL olur?", "180", "192", "210", "300", "A", "İndirim 240 · 0,25 = 60 TL olur; 240 - 60 = 180 TL satış fiyatı bulunur.")
            ],
            [
                E("Alışı 400 TL olan ürün %25 kârla satılırsa satış fiyatı kaçtır?", "Kâr alışa göredir.", "500 TL", "Kâr 400 × 0,25 = 100 TL; satış 500 TL."),
                E("80 TL değerindeki ürüne %20 KDV eklenirse vergili fiyat kaç TL olur?", "KDVyi hesaplayıp ana fiyata ekle.", "96 TL", "KDV 80 · 0,20 = 16 TL olur; vergili fiyat 80 + 16 = 96 TL olur.")
            ]),

        // ---------------- İNGİLİZCE A1 ----------------
        Topic("en-a1-01", "ingilizce-a1", "To Be: I am / You are",
            "İngilizcede en temel fiil olan 'to be' ile kendini tanıtma.",
            "I/am/are/is kullanımını ayırt edersin; olumlu, olumsuz ve soru cümlesi kurarsın.",
            "Yok.",
            "'To be' fiili Türkçedeki 'olmak' fiiline karşılık gelir ama çok daha sık kullanılır. Şimdiki zamanda: I am, you are, he/she/it is, we are, they are.\n\nOlumsuzluk 'not' eklenerek yapılır: I am not, he is not (isn't). Soru cümlesinde fiil özneye geçer: Are you...? Is she...?\n\nKısaltmalar günlük İngilizcede yaygındır: I'm, you're, he's, isn't.\n\nTo be fiili (am, is, are) cümlenin yüklemidir ve öznenin durumunu bildirir. Kural: I am, he/she/it is, you/we/they are. Olumsuz: I'm not, he isn't, they aren't. Soru: Am I...? Is he...? Are they...? Kısa cevaplar: Yes, I am. / No, she isn't. Özne ile fiil uyumu, İngilizce'deki ilk kuraldır; 'I are' veya 'he am' gibi hatalar bu uyumsuzluktan doğar. Varlık bildiren yapı: there is / there are.",
            "I am a student. → Ben bir öğrenciyim.\nShe is my sister. → O benim kız kardeşim.\nAre you ready? → Hazır mısın?\nThey are not here. → Burada değiller.",
            "• 'I am' kısaltması 'I'm' olur; 'I are' yanlıştır.\n• Üçüncü tekil şahısta 'is' kullanılır.\n• Sorularda yardımcı fiil cümlenin başına geçer.\n• Özne + to be uyumunu ezberle: I am, he is, you are, they are.",
            "• 'He are' demek.\n• 'Not'u yanlış yere koymak.\n• Türkçe sıralamayı birebir kopyalamak.",
            "Aşağıdaki cümleyi İngilizceye çeviriniz: \"Ben öğretmenim, o benim arkadaşım.\"", 1, 15,
            ["bc-free", "cambridge-activities", "test-english", "bbc-learning", "voa-learning"],
            [
                Q("She ___ my friend.", "am", "is", "are", "be", "B", "Üçüncü tekil şahıs ile 'is' kullanılır."),
                Q("___ you from Turkey?", "Am", "Is", "Are", "Be", "C", "You için soru fiili 'Are'dır."),
                Q("'They are not here' cümlesinin kısaltılmışı nedir?", "They aren't here", "They isn't here", "They am not here", "They not here", "A", "Are not → aren't."),
                Q("They ___ students.", "am", "is", "are", "be", "C", "Özne 'they' olduğu için 'are' kullanılır.")
            ],
            [
                E("\"Ben hazırım.\" cümlesini İngilizce yazınız.", "I ile başlayın.", "I am ready.", "I'm ready. kısaltması da doğrudur."),
                E("\"O bir doktor mu?\" (erkek) sorusunu yazınız.", "Soru fiili başta.", "Is he a doctor?", "Is + he + a doctor?" ),
                E("'Ben öğrenciyim.' cümlesini kurunuz.", "I + am.", "I am a student. (I'm a student.)", "Kısa biçim günlük konuşmada yaygındır.")
            ]),

        Topic("en-a1-02", "ingilizce-a1", "Kişi ve İyelik Zamirleri",
            "I/you/he/she/it/we/they ve my/your/his/her gibi iyelik sözcüklerinin kullanımı.",
            "Özne ve iyelik zamirlerini karıştırmazsın; basit tanıtım cümleleri yazarsın.",
            "To be fiili.",
            "Özne zamiri cümlenin yapanını gösterir: I, you, he, she, it, we, they.\nİyelik zamiri bir şeyin kime ait olduğunu gösterir: my, your, his, her, its, our, their.\n\nTürkçede 'onun' hem erkek hem kadın için kullanılır; İngilizcede his/she ayrımı vardır. Cinsiyet bilinmiyorsa 'they' kullanılabilir.\n\nİyelik zamiri bir şeyin kime ait olduğunu belirtir ve ismin hemen önüne gelir: my book, your pen, his car, her bag. Zamir zamiri ise tek başına kullanılır: This book is mine. Türkçede sahiplik eki isimle birleşirken İngilizcede ayrı bir sözcüktür; çoğul sahiplikte my yerine our veya their kullanılır.",
            "This is my book. → Bu benim kitabım.\nHer name is Emma. → Onun (kadın) adı Emma.\nOur house is small. → Bizim evimiz küçük.",
            "• 'Its' iyelik zamiridir; 'it's' = it is demektir.\n• 'Your' senin, 'you're' = you are demektir.\n• Zamirlerden sonra 'to be' fiili gelir: She is...\n• İyelik zamirini ismin önüne koy; sahiplik zamirini tek başına kullan.",
            "• His ve her karışıklığı.\n• Its/it's karışıklığı.\n• 'My is...' gibi yanlış yapı.",
            "\"Bu benim kalemim, o onun (kadın) defteri.\" cümlesini İngilizce yazınız.", 2, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("This is ___ pen. (Benim)", "I", "my", "me", "mine", "B", "İyelik zamiri 'my' kullanılır."),
                Q("___ name is Ali. (Erkek)", "Her", "His", "Its", "Their", "B", "Erkek için 'his'."),
                Q("'It's' ifadesinin açılımı nedir?", "It is", "Its is", "It has", "It was", "A", "It's = it is (veya it has)."),
                Q("___ book is on the desk. (senin)", "You", "Your", "Yours", "Youre", "B", "İyelik zamiri your ismin önüne gelir: Your book.")
            ],
            [
                E("\"Onun (kadın) arabası\" ifadesini İngilizce yazınız.", "İyelik zamiri seçin.", "her car", "She → her."),
                E("\"Bizim öğretmenimiz\" ifadesini İngilizce yazınız.", "We için iyelik zamiri.", "our teacher", "We → our."),
                E("Onun (erkek) babası ifadesini İngilizce yazınız.", "Erkek için iyelik zamiri.", "his father", "He için iyelik zamiri hisdir; his father yazılır.")
            ]),

        Topic("en-a1-03", "ingilizce-a1", "Present Simple – Günlük Alışkanlıklar",
            "Rutinleri ve genel doğruları anlatan şimdiki zaman yapısı.",
            "Üçüncü tekil şahısta -s ekini uygularsın; olumsuz ve soru cümlesi kurarsın.",
            "To be ve özne zamirleri.",
            "Present Simple, alışkanlıkları ve genel gerçekleri anlatır: I work every day.\n\nHe/she/it ile fiile -s eklenir: she works. Olumsuzda doesn't + fiil, soruda does + özne + fiil kullanılır. 'Does' geldiğinde ana fiile -s eklenmez.\n\nSıklık zarfları (always, usually, often, sometimes, never) fiilden önce gelir; 'be' fiilinden sonra gelir.\n\nPresent Simple, alışkanlıkları ve genel gerçekleri anlatır. Özne I, you, we, they olduğunda fiil yalın hâlde kalır; he, she, it için fiile -s eklenir: I work, she works. Olumsuz cümlede yardımcı fiil don/does kullanılır ve ana fiil yalın hâlde kalır: He does not work.",
            "I live in Ankara. → Ankara'da yaşıyorum.\nShe works every morning. → Her sabah çalışır.\nDo you like tea? → Çay sever misin?\nHe doesn't play football. → Futbol oynamaz.",
            "• He/she/it + fiil-s.\n• Does ile soruda ana fiil yalın kalır: Does she like...?\n• Don't / doesn't sonrası yalın fiil.\n• He, she, it öznesinde fiile -s ekle; olumsuz ve soruda don/does kullan, fiili yalın bırak.",
            "• 'Does she likes...?' demek.\n• Üçüncü şahısta -s unutmak.\n• Zarfların yerini yanlış koymak.",
            "\"O (kadın) her gün kitap okur.\" cümlesini İngilizce yazınız.", 3, 20,
            ["bc-free", "cambridge-activities"],
            [
                Q("She ___ to school every day.", "go", "goes", "going", "is go", "B", "Üçüncü tekil şahıs -s alır."),
                Q("___ you like coffee?", "Do", "Does", "Are", "Is", "A", "You için 'do' kullanılır."),
                Q("He doesn't ___ TV.", "watch", "watches", "watching", "watched", "A", "Doesn't sonrası yalın fiil."),
                Q("My sister ___ tea every morning.", "drink", "drinks", "drinking", "is drink", "B", "Özne üçüncü tekil (my sister) olduğundan fiile -s eklenir: drinks.")
            ],
            [
                E("\"Ben her sabah koşarım.\" cümlesini yazınız.", "I ile başlayın.", "I run every morning.", "Rutin için Present Simple."),
                E("\"O (erkek) müzik dinlemez.\" cümlesini yazınız.", "Doesn't kullanın.", "He doesn't listen to music.", "Doesn't + yalın fiil."),
                E("Onlar her gün İngilizce çalışır cümlesini yazınız.", "Özne they için fiil yalın kalır.", "They study English every day.", "They öznesinde fiile -s eklenmez; study yalın hâlde yazılır.")
            ]),

        Topic("en-a1-04", "ingilizce-a1", "Soru Kelimeleri ve Kısa Diyalog",
            "What, where, when, who, how ile soru sorma ve cevaplama.",
            "Doğru soru kelimesini seçersin; kısa ve doğal cevaplar verirsin.",
            "Present Simple ve to be.",
            "Soru kelimesi, sorulan bilgiyi belirler: What (ne), Where (nerede), Who (kim), When (ne zaman), How (nasıl).\n\n't be ile: Where are you? / Present Simple ile: Where do you live?\n\nKısa cevaplarda tekrar eden fiil yerine yardımcı fiil kullanılır: Do you like it? – Yes, I do.\n\nSoru kelimesi cümlenin hangi bilgiyi istediğini belirler: what ne, where nerede, when ne zaman, who kim, how nasıl. Wh sorularında soru kelimesi cümlenin başına gelir, ardından özne ve yardımcı fiil sıralanır. Kısa olumlu cevaplar yardımcı fiille verilir: Do you like tea? Yes, I do.",
            "What is your name? → Adın ne?\nWhere do you work? → Nerede çalışıyorsun?\nHow are you? → Nasılsın?\nWho is she? → O kim?",
            "• Where = yer, When = zaman.\n• What time = saat kaç.\n• Kısa cevapta 'Yes, I do' denir, 'Yes, I like' denmez.\n• Wh sorusunda soru kelimesini başına yaz, ardından özne ve yardımcı fiili getir.",
            "• Where/When karışıklığı.\n• Soru kelimesinden sonra yardımcı fiili unutmak.\n• 'What is your name?' yerine 'How is your name?' demek.",
            "\"Nerede oturuyorsun?\" sorusunu İngilizce yazınız.", 4, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ is your birthday?", "What", "Where", "When", "Who", "C", "Tarih/zaman sorulur."),
                Q("___ do you live?", "What", "Where", "Who", "How", "B", "Yer sorulur."),
                Q("'Do you like tea?' kısa olumlu cevabı:", "Yes, I like", "Yes, I do", "Yes, I am", "Yes, I does", "B", "Do ile sorulduysa 'I do'."),
                Q("___ are you from? I am from Ankara.", "What", "Where", "When", "Who", "B", "Nereden olduğunu soran where kullanılır: Where are you from?")
            ],
            [
                E("\"Adın ne?\" sorusunu yazınız.", "What ile başlayın.", "What is your name?", "What's your name? kısaltması da doğrudur."),
                E("\"Nasıl hissediyorsun?\" sorusunu yazınız.", "How kullanın.", "How do you feel?", "How + do + you + feel?"),
                E("Saat kaç? sorusunu İngilizce yazınız.", "Saat sorusu için kullanılan kalıbı hatırlayın.", "What time is it?", "Saat sorusu What time is it? kalıbıyla kurulur.")
            ]),

        Topic("en-a1-05", "ingilizce-a1", "Sayılar, Saat ve Günlük Plan",
            "1–100 sayıları, saat söyleyişi ve basit günlük plan cümleleri.",
            "Saati İngilizce söylersin; sayıları okursun; basit bir gün anlatırsın.",
            "Present Simple ve soru kelimeleri.",
            "Sayılar: twenty-one (21), thirty (30), hundred (100). O'clock tam saat, half yarım, quarter çeyrek demektir.\n\nSaat söyleyişinde 'It is seven o'clock' (Saat yedi), 'It is half past seven' (Yedi buçuk) denir.\n\nGünlük planı anlatırken zaman zarfları kullanılır: in the morning, at noon, in the evening.\n\nİngilizce saat söylemede dakika 1-30 arasında ise past, 31-59 arasında ise to kullanılır: 7:15 seven fifteen veya quarter past seven, 8:45 eight forty-five veya quarter to nine. Yarım saat için half past kalıbı kullanılır. Gün adlarıyla on, aylarla in, saat bilgisiyle at edatı birlikte kullanılır.",
            "It is 8 o'clock. → Saat sekiz.\nI get up at seven. → Yedide kalkarım.\nI study English in the evening. → Akşamları İngilizce çalışırım.",
            "• 'At' saatlerle, 'in' sabah/akşam ile kullanılır.\n• 21 → twenty-one ( tire ile yazılır).\n• 'Half past seven' = 07:30.\n• Dakika 30dan küçükse past, büyükse to de; yarım saat için half past kullan.",
            "• 'In seven' demek.\n• Sayılarda tire unutmak.\n• 'It's' ve 'its' karışıklığı.",
            "Saat 09:30'u İngilizce söyleyiniz.", 5, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("Saat 7:00 nasıl söylenir?", "Seven half", "Seven o'clock", "Half seven", "Seven past", "B", "Tam saatlerde o'clock kullanılır."),
                Q("'30' sayısı İngilizcede nasıl yazılır?", "thirteen", "thirty", "three", "thirtieth", "B", "30 = thirty."),
                Q("I study ___ the evening.", "at", "on", "in", "for", "C", "Sabah/akşam için 'in' kullanılır."),
                Q("Saat 8:45 İngilizce nasıl söylenir?", "quarter past nine", "quarter to nine", "half past eight", "eight past nine", "B", "45 dakika geçtiğinden dokuzu çeyrek kala yani quarter to nine denir.")
            ],
            [
                E("Saat 06:15'i İngilizce söyleyiniz.", "Quarter kullanın.", "It is a quarter past six.", "Alternatif: six fifteen."),
                E("\"Sabahları kahve içerim.\" cümlesini yazınız.", "in the morning", "I drink coffee in the morning.", "Rutin için Present Simple."),
                E("Saat 09:30u İngilizce söyleyiniz.", "Yarım saat için kullanılan kalıp.", "half past nine", "30 dakika geçmiş olduğundan half past nine söylenir.")
            ]),

        Topic("en-a1-06", "ingilizce-a1", "Artikeller: a / an / the",
            "a, an ve the arasındaki fark; ne zaman hangisinin kullanıldığı.",
            "Doğru artikkel seçersin; sayılabilir tekil isimlerle kullanımını uygularsın.",
            "Tekil-çoğul kavramı.",
            "a ve an belirsiz bir şeyi gösterir (Türkçedeki 'bir'): a book, an apple. An, sesli harfle başlayan kelimeden önce kullanılır.\n\nthe belirli, zaten bilinen bir şeyi gösterir: the sun, the door. Konuşan ve dinleyen hangi şey olduğu biliyorsa the kullanılır.\n\nSayılamayan veya çoğul isimler genelde artikkel almaz: water, books.\n\nArtikeller belirsizliği veya belirliyi gösterir. Sesli harfle başlayan kelimelerden önce an, sessiz harfle başlayanlardan önce a kullanılır: an apple, a book. Belirli bir nesneden bahsediliyorsa veya sıfatla en derecesi kullanılıyorsa the gelir: the best student. Sayılamaz isimler ve genel anlama gelen çoğul isimler sıfırsız artikelle kullanılabilir.",
            "a cat → bir kedi.\nan egg → bir yumurta.\nthe sky is blue. → Gökyüzü mavi (hepimizin bildiği tek gökyüzü).",
            "• Sesli harf sesiyle başlayan kelimeden önce 'an': an hour.\n• the, belirli/tek olan şeylerde kullanılır.\n• Çoğul isimde a/an kullanılmaz.\n• Sesli harfle başlıyorsa an, sessiz harfle başlıyorsa a kullan; belirli nesnede the yaz.",
            "• 'a apple' demek.\n• Her ismin önüne the koymak.\n• Sayılamayan isimde a kullanmak.",
            "Boşluğu doldurunuz: \"I have ___ orange and ___ orange is big.\"", 6, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ apple a day keeps the doctor away.", "A", "An", "The", "—", "B", "'Apple' sesli harfle başlar, 'an' kullanılır."),
                Q("She is ___ best student.", "a", "an", "the", "—", "C", "Sıfat ustunluk derecesinde (best) 'the' kullanılır."),
                Q("I need ___ water.", "a", "an", "the", "—", "D", "'Water' sayılamaz isimdir; artikkel almaz."),
                Q("I saw ___ elephant at the zoo yesterday.", "a", "an", "the", "some", "B", "Elephant sesli harf e ile başladığı için artikelle an kullanılır.")
            ],
            [
                E("\"Bir fil ve bir karınca\" ifadesini yazınız.", "Fil sesli harfle başlar.", "an elephant, an ant", "İkisi de sesli harfle başlar."),
                E("\"Ay geceyi aydınlatır\" cümlesini yazınız.", "Tek olduğu için the.", "The moon lights the night.", "the moon, the night belirli isimlerdir."),
                E("Güneş doğudan doğar cümlesini yazınız.", "Belirli ve tek olan gök cismi için artikelle.", "The sun rises in the east.", "Güneş belirli tek bir cisim olduğundan the sun yazılır.")
            ]),

        Topic("en-a1-07", "ingilizce-a1", "Tekil ve Çoğul İsimler",
            "İsimleri çoğul yapma kuralları: -s, -es, -ies ve düzensiz çoğullar.",
            "Düzenli ve düzensiz çoğul formları doğru kurarsın.",
            "Artikeller.",
            "Çoğu isim -s alır: book → books. -s, -ss, -sh, -ch, -x ile bitenler -es alır: bus → buses, box → boxes.\n\nÜnsüz + y ile bitenler -y'yi atar, -ies alır: city → cities. Sesli + y bitenler sadece -s alır: boy → boys.\n\nDüzensiz çoğullar ezber gerektirir: man → men, woman → women, child → children, foot → feet, tooth → teeth.\n\nİsimler tekilden çoğağa çoğunlukla -s ekiyle gider: book/books, pen/pens. Bazı düzensiz isimler biçim değiştirir: man/men, child/children, tooth/teeth, foot/feet. -s, -ss, -sh, -ch ile biten kelimelerin çoğulu -es eklenerek yapılır: box/boxes, watch/watches. Sessiz harfle biten bazı kelimelerde ünsüz benzeşmesi olur: knife/knives.",
            "one car → two cars.\none watch → two watches.\none child → two children.",
            "• -es: s/ss/sh/ch/x sonlarında.\n• city → cities ama boy → boys.\n• men, women, children düzensizdir.\n• Çoğul için genelde -s ekle; -s, -ss, -sh, -ch bitişlerinde -es, düzensiz isimlerde biçimi değiştir.",
            "• 'childs' demek.\n• 'citys' yazmak.\n• 'womans' demek.",
            "\"Bu şehirde üç kilise var\" cümlesinde geçen isimlerin çoğul hallerini yazınız.", 7, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("\"Baby\" kelimesinin çoğulu nedir?", "babys", "babies", "babyes", "baby", "B", "Ünsüz + y → -ies."),
                Q("\"Man\" kelimesinin çoğulu nedir?", "mans", "men", "mens", "manes", "B", "Düzensiz çoğul: man → men."),
                Q("Hangisi doğru?", "two boxes", "two boxs", "two boxies", "two box", "A", "-x ile bitenler -es alır."),
                Q("Aşağıdakilerden hangisi doğru çoğul formudur?", "childs", "childrens", "children", "childes", "C", "Child isiminde çoğul düzensizdir: child → children.")
            ],
            [
                E("\"Kalem\" kelimesinin çoğulunu yazınız.", "-s ekle.", "pens", "pen → pens."),
                E("\"Ayak\" kelimesinin çoğulunu yazınız.", "Düzensiz.", "feet", "foot → feet."),
                E("Diş kelimesinin çoğulunu yazınız.", "Düzensiz isimlerden biri.", "teeth", "Tooth isminin çoğulu düzensiz olarak teethtir.")
            ]),

        Topic("en-a1-08", "ingilizce-a1", "This / That / These / Those",
            "Yakın ve uzak işaret zamirleri ile tekil-çoğul gösterme.",
            "Bu/şu/şunlar/onlar ayrımını doğru işaret sözcüğüyle yaparsın.",
            "Tekil-çoğul isimler.",
            "this: buradaki tekil şey (bu). these: buradaki çoğul (bunlar). that: oradaki tekil (şu, o). those: oradaki çoğul (şunlar, onlar).\n\nBu sözcükler isimden önce gelir veya tek başına kullanılır: This is my pen. / This pen is mine.\n\nThis ve that tekil gösterme sözcükleridir: this yakın, that uzak olanı gösterir. These ve those çoğul gösterme sözcükleridir: these yakın çoğulu, those uzak çoğulu gösterir. Gösterme sözcükleri ismin önüne gelir: this book, those shoes; tek başına da kullanılabilir: This is my bag.",
            "This is my desk. → Bu benim sıram.\nThose are birds. → Şunlar kuşlar.\nWho is that man? → O adam kim?",
            "• this/these yakın, that/those uzaktır.\n• this/that tekil, these/those çoğuldur.\n• These are... çoğul fiille kullanılır.\n• Yakın tekil this, uzak tekil that, yakın çoğul these, uzak çoğul those yaz.",
            "• 'These is' demek.\n• That/those karışıklığı.\n• 'This books' gibi uyuşmazlık.",
            "\"Bu benim kitabım, şu senin kalemlerin\" cümlesini İngilizce yazınız.", 8, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ is my bag. (elimde, tek)", "This", "These", "Those", "That is", "A", "Yakın ve tekil → this."),
                Q("___ are my friends. (orada, çoğul)", "This", "That", "Those", "These", "C", "Uzak ve çoğul → those."),
                Q("___ shoes over there are new.", "This", "That", "These", "Those", "D", "'Over there' uzaklığı gösterir; shoes çoğul."),
                Q("___ keys are on the table. (burada, çoğul)", "This", "That", "These", "It", "C", "Burada ve çoğul olan nesneler için these kullanılır: These keys.")
            ],
            [
                E("\"Bunlar benim kalemlerim\" yazınız.", "Çoğul fiil kullanın.", "These are my pens.", "These + are + çoğul isim."),
                E("\"O (oradaki) bir okul\" yazınız.", "Uzak tekil.", "That is a school.", "That + is + tekil isim."),
                E("Bu, burada tek olan, benim kardeşim cümlesini yazınız.", "Yakın ve tekil gösterme sözcüğü.", "This is my brother.", "Yakın tekil nesne için this kullanılır: This is my brother.")
            ]),

        Topic("en-a1-09", "ingilizce-a1", "There is / There are",
            "Bir şeyin varlığını anlatma: tekil için there is, çoğul için there are.",
            "Var/yok cümleleri kurarsın; olumsuz ve soru formlarını kullanırsın.",
            "Tekil-çoğul isimler.",
            "There is + tekil sayılabilir veya sayılamaz isim: There is a park. There are + çoğul: There are two parks.\n\nOlumsuz: There isn't a... / There aren't any... Soru: Is there...? Are there...?\n\nKısa cevap: Yes, there is. / No, there aren't.\n\nThere is ve there are, bir yerde bir şeyin olup olmadığını söylemek için kullanılır. Tekil ve sayılamaz isimlerle there is, çoğul isimlerle there are kullanılır. Olumsuzlukta isimlerin kendisi değişmez: There is not any sugar. Soruda there fiili öne gelir: Are there any apples?",
            "There is a cat on the sofa. → Koltukta bir kedi var.\nThere are three windows. → Üç pencere var.\nThere isn't any milk. → Süt yok.",
            "• There is tekil, there are çoğuldur.\n• Olumsuzda isn't/aren't + any kullanılır.\n• Soruda there ve fiil yer değiştirir.\n• Tekil ve sayılamazda there is, çoğulda there are kullan.",
            "• 'There is three rooms' demek.\n• 'There have' demek.\n• Soruda 'Is there are...?' kurmak.",
            "\"Mutfakta iki sandalye var\" cümlesini İngilizce yazınız.", 9, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ a bank near here.", "There is", "There are", "There be", "It is", "A", "Tekil isim → there is."),
                Q("___ any apples in the basket?", "Is there", "Are there", "There is", "Have there", "B", "Çoğul isim → are there."),
                Q("There ___ any sugar in my tea.", "isn't", "aren't", "is", "aren't any", "A", "Sayılamaz isim → isn't."),
                Q("___ five students in the classroom.", "There is", "There are", "It is", "They is", "B", "Beş öğrenci çoğul olduğundan there are kullanılır.")
            ],
            [
                E("\"Odada bir masa var\" yazınız.", "Tekil isim.", "There is a desk in the room.", "There is + a + tekil isim."),
                E("\"Parkta insan yok\" yazınız.", "Çoğul olumsuz.", "There aren't any people in the park.", "aren't + any + çoğul isim."),
                E("Bahçede iki ağaç var cümlesini yazınız.", "Çoğul isim için kullanılan yapı.", "There are two trees in the garden.", "İki ağaç çoğul olduğundan there are ile başlanır.")
            ]),

        Topic("en-a1-10", "ingilizce-a1", "Have / Has",
            "Sahiplik anlatma: I/you/we/they have, he/she/it has.",
            "Sahiplik cümleleri kurarsın; olumsuz ve soru formunu kullanırsın.",
            "Özne zamirleri.",
            "Sahiplik için have kullanılır: I have, you have, we have, they have. Üçüncü tekil şahısta has: he has, she has, it has.\n\nOlumsuz: don't have / doesn't have. Soru: Do you have...? Does she have...?\n\nBir şeyin üzerinde/yakınında olduğunu anlatmak için have got da kullanılır (İngiliz İngilizcesi yaygın): I have got a bike.\n\nHave ve has, sahiplik anlamı veren fiillerdir. I, you, we, they ile have, he, she, it ile has kullanılır. Olumsuz ve soruda yardımcı fiil olarak do/does devreye girer ve ana fiil yalın hâlde kalır: She has a car, He does not have a car. Kısaltılmış biçimler: havent, hasnt.",
            "I have a brother. → Bir erkek kardeşim var.\nShe has long hair. → Uzun saçı var.\nDo you have a pen? → Kalemin var mı?",
            "• he/she/it + has.\n• Olumsuzda doesn't have (has değil!).\n• Soruda Does + have.\n• I, you, we, they ile have, he, she, it ile has kullan.",
            "• 'She have' demek.\n• 'He doesn't has' demek.\n• Türkçe 'var' için there is ile karıştırmak.",
            "\"Onun (erkek) iki arabası var\" cümlesini İngilizce yazınız.", 10, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("She ___ a new phone.", "have", "has", "haves", "having", "B", "Üçüncü tekil → has."),
                Q("___ you have a minute?", "Do", "Does", "Are", "Is", "A", "You için do."),
                Q("He doesn't ___ a car.", "has", "have", "haves", "having", "B", "Doesn't sonrası yalın fiil: have."),
                Q("My parents ___ a big house.", "has", "have", "having", "haves", "B", "My parents çoğul özne olduğundan have kullanılır.")
            ],
            [
                E("\"Bizim bir bahçemiz var\" yazınız.", "We + have.", "We have a garden.", "We have + isim."),
                E("\"Onun (kadın) zamanı yok\" yazınız.", "Doesn't kullan.", "She doesn't have time.", "doesn't have + isim."),
                E("Onun (erkek) iki kardeşi var cümlesini yazınız.", "He öznesi için sahiplik fiili.", "He has two brothers.", "He öznesiyle sahiplik fiili has kullanılır.")
            ]),

        Topic("en-a1-11", "ingilizce-a1", "Sıklık Zarfları: always, usually, never",
            "Her zaman, genellikle, hiçbir zaman gibi sıklık sözcüklerinin cümledeki yeri.",
            "Sıklık zarfını doğru yere koyarsın; rutinini anlatan cümleler kurarsın.",
            "Present Simple.",
            "Sıklık zarfları: always (%100), usually, often, sometimes, rarely, never (%0).\n\nYeri: ana fiilden önce — I always get up early. 'Be' fiilinden sonra — She is always late.\n\nNever zaten olumsuzdur; ek not almaz: I never smoke (yeterli).\n\nSıklık zarfları eylemin ne sıklıkla gerçekleştiğini gösterir: always her zaman, usually genellikle, often sık, sometimes bazen, rarely nadiren, never hiçbir zaman. Bu zarflar genellikle ana fiilden önce, to be fiilinden sonra gelir: I usually walk; She is always late. Olumsuz anlam veren never tek başına olumsuzluk yaratır, ayrıca not gerekmez.",
            "I always drink tea. → Her zaman çay içerim.\nHe often plays chess. → Sık sık satranç oynar.\nWe are never late. → Hiç gecikmeyiz.",
            "• Zarf ana fiilden önce gelir.\n• Be fiili varsa zarf ondan sonra gelir.\n• Never cümleyi olumsuz yapar.\n• Sıklık zarfını ana fiilden önce, to be fiilinden sonra koy.",
            "• 'I go always' demek.\n• 'She never isn't' gibi çift olumsuzluk.\n• 'I am always go' gibi yapı bozukluğu.",
            "\"O (erkek) hiç kahvaltı etmez\" cümlesini İngilizce yazınız.", 11, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("I ___ eat breakfast before school.", "always", "never am", "am always", "go always", "A", "Ana fiilden önce."),
                Q("She is ___ tired in the morning.", "never", "is never", "always is", "tired always", "A", "Be fiilinden sonra."),
                Q("Hangisi olumsuz anlam taşır?", "always", "often", "sometimes", "never", "D", "never = hiçbir zaman."),
                Q("I ___ late for school. (hiçbir zaman geç kalmam)", "never am", "am never", "never is", "am not never", "B", "To be fiilinden sonra sıklık zarfı gelir: I am never late.")
            ],
            [
                E("\"Genelde otobüsle giderim\" yazınız.", "usually kullanın.", "I usually go by bus.", "usually + fiil."),
                E("\"Biz hiç yalan söylemeyiz\" yazınız.", "Never kullanın.", "We never tell lies.", "never zaten olumsuz; not eklenmez."),
                E("Ben genellikle yürüyerek okula giderim cümlesini yazınız.", "Sıklık zarfı fiilden önce gelir.", "I usually walk to school.", "Usually zarfı ana fiilden önce yazılır: I usually walk to school.")
            ]),

        Topic("en-a1-12", "ingilizce-a1", "Can / Can't",
            "Yetenek ve izin anlatma: can ile yapabildiğin şeyler.",
            "Yeteneğini anlatan olumlu, olumsuz ve soru cümleleri kurarsın.",
            "Özne zamirleri.",
            "can tüm şahıslarda aynıdır: I can, he can, they can. Sonrasına yalın fiil gelir: She can swim.\n\nOlumsuz: cannot / can't. Soru: Can you...? Kısa cevap: Yes, I can. / No, I can't.\n\nİzin istemek için de kullanılır: Can I go out?\n\nCan, yetenek ve izin anlamında kullanılan bir modal fiildir. Canın ardından yalın fiil gelir: I can swim. Olumsuzluk cannt ile, soru canın özne önüne alınmasıyla kurulur: Can she swim? Geçmişteki yetenek için could kullanılır. Can tek başına isim veya to be ile birlikte kullanılmaz.",
            "I can ride a bike. → Bisiklete sürebilirim.\nHe can't drive. → Araba kullanamaz.\nCan you help me? → Yardım eder misin?",
            "• can + yalın fiil (to'suz).\n• Üçüncü şahısta -s almaz: he can.\n• Olumsuzu can't / cannot.\n• Candan sonra yalın fiil yaz; olumsuzlukta cannt, soruda canı öne al.",
            "• 'She cans' demek.\n• 'Can to swim' demek.\n• 'He can't swims' demek.",
            "\"Ben yüzemez ama kardeşim yüzebilir\" cümlesini İngilizce yazınız.", 12, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("I ___ speak three languages.", "can", "cans", "can to", "am can", "A", "can + yalın fiil."),
                Q("___ she play the piano?", "Do", "Does", "Can", "Is", "C", "Yetenek sorusu can ile başlar."),
                Q("He ___ cook, he burns everything.", "can", "can't", "cans not", "can not to", "B", "Anlam olumsuz: can't."),
                Q("___ swim? Yes, I can.", "Do you", "Can you", "Are you", "Can she", "B", "Cevap I can olduğundan soru can ile kurulur: Can you swim?")
            ],
            [
                E("\"Bisiklete sürebilirim\" yazınız.", "can + fiil.", "I can ride a bike.", "can sonrası to yok."),
                E("\"Kapıyı açabilir miyim?\" yazınız.", "Can I + fiil.", "Can I open the door?", "İzin sorusu Can I ile başlar."),
                E("Bu çayı içebilir miyim? cümlesini İngilizce yazınız.", "İzin istemek için kullanılan modal.", "Can I drink this tea?", "İzin istemek için can özne önüne alınır: Can I drink this tea?")
            ]),

        Topic("en-a1-13", "ingilizce-a1", "Yer Edatları: in, on, under, next to",
            "Nerede olduğunu anlatan yer edatları.",
            "Eşyanın yerini doğru edatla tarif edersin.",
            "There is / there are.",
            "in: içinde — in the box. on: üzerinde — on the table. under: altında — under the chair. next to: yanında — next to the door. behind: arkasında. in front of: önünde. between: arasında.\n\nYeri tarif ederken there is/there are ile birlikte kullanılır: There is a lamp next to the bed.\n\nYer edatları nesnenin konumunu belirtir: in içinde, on üzerinde, under altında, next to yanında, between ikisi arasında, in front of önünde. Büyük yerlerle in, sınırlı yüzeylerle on kullanılır: in the room, on the table. Edattan sonra isim ya da zamir gelir ve cümlede konum bilgisi tamamlanır.",
            "The keys are in the drawer. → Anahtarlar çekmecede.\nThe cat is under the table. → Kedi masanın altında.\nThe bank is between the café and the shop. → Banka kafe ile dükkânın arasında.",
            "• in kapalı alan, on yüzey demektir.\n• next to + tek isim, between iki nesne arasında.\n• behind = arka, in front of = ön.\n• Konum için uygun edatı seç; edattan sonra isim ya da zamir getir.",
            "• in ve on karışıklığı.\n• 'next the door' demek (to unutmak).\n• 'under of the table' demek.",
            "\"Kitap masanın altında; lamba kitabın yanında\" cümlelerini İngilizce yazınız.", 13, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("The apple is ___ the bowl.", "in", "under", "next to", "between", "A", "Kasenin içinde → in."),
                Q("The picture is ___ the wall.", "in", "on", "under", "between", "B", "Duvardaki yüzey → on."),
                Q("The café is ___ the bank and the park.", "in", "on", "between", "under", "C", "İki şeyin arasında → between."),
                Q("The cat is ___ the table. (altında)", "on", "in", "under", "at", "C", "Masa altında anlamı için under edatı kullanılır.")
            ],
            [
                E("\"Kalem kutunun içinde\" yazınız.", "in kullanın.", "The pen is in the box.", "in + the + isim."),
                E("\"Sandalye kapının yanında\" yazınız.", "next to kullanın.", "The chair is next to the door.", "next to + isim."),
                E("Köpek kapının önünde cümlesini yazınız.", "Ön için kullanılan edat.", "The dog is in front of the door.", "Ön anlamı için in front of edatı kullanılır: The dog is in front of the door.")
            ]),

        Topic("en-a1-14", "ingilizce-a1", "Zaman Edatları: at, in, on",
            "Saat, gün ve zaman dilimleri için doğru edatı seçme.",
            "Saat, gün ve saat dilimi ifadelerinde doğru edatı kullanırsın.",
            "Sayılar ve saat.",
            "at + saat: at seven. in + zaman dilimi: in the morning, in July, in 2024. on + gün ve tarih: on Monday, on 5 May.\n\nDikkat: at night (gece), at the weekend, on Monday morning (gün + sabah birleşiminde on).\n\nZaman edatları üç temel kurala bağlanır: saat bilgilerinde at (at seven), gün ve tarihlerde on (on Monday), aylar, yıllar ve mevsimlerde in (in April, in 2010, in summer). Belirli bir sabah veya akşam ifadesinde de on kullanılır: on Monday morning. Gün adları tekil yazılsa bile on ile kullanılır.",
            "I get up at seven. → Yedide kalkarım.\nWe study in the evening. → Akşamları çalışırız.\nThe exam is on Friday. → Sınav cuma günü.",
            "• Saat → at. Gün → on. Dilim → in.\n• at night istisnadır.\n• on Monday morning: gün varsa on.\n• Saatte at, günde on, ay ve yılda in kullan.",
            "• 'in Monday' demek.\n• 'at the morning' demek.\n• 'on night' demek.",
            "\"Toplantı pazartesi sabah dokuzda\" cümlesini İngilizce yazınız.", 14, 12,
            ["bc-free", "cambridge-activities"],
            [
                Q("The class starts ___ nine.", "in", "on", "at", "for", "C", "Saat → at."),
                Q("My birthday is ___ April.", "at", "in", "on", "to", "B", "Ay → in."),
                Q("We meet ___ Saturday.", "in", "on", "at", "by", "B", "Gün → on."),
                Q("He was born ___ 2010.", "at", "on", "in", "to", "C", "Yıl bilgilerinde zaman edatı olarak in kullanılır: in 2010.")
            ],
            [
                E("\"Gece on birde uyurum\" yazınız.", "Saat + at, gece + at.", "I sleep at eleven at night.", "Saat için at; at night sabit ifadedir."),
                E("\"Çarşamba günleri yüzme kursuna giderim\" yazınız.", "Gün → on.", "I go to swimming lessons on Wednesdays.", "on + çoğul gün = her çarşamba."),
                E("Ocak ayında kar yağar cümlesini yazınız.", "Ay adları için kullanılan edat.", "It snows in January.", "Aylarla zaman edatı olarak in kullanılır: in January.")
            ]),

        Topic("en-a1-15", "ingilizce-a1", "Present Continuous – Şu An",
            "Şu anda olmakta olan eylemleri anlatma: am/is/are + fiil-ing.",
            "Şu an yapılan eylemi anlatan cümleler kurarsın; Present Simple'dan ayırt edersin.",
            "To be ve Present Simple.",
            "Yapı: am/is/are + fiil-ing. I am reading. She is reading. They are reading.\n\nŞu anda olmakta olan eylemler için kullanılır: now, at the moment, right now.\n\nOlumsuz: am not/isn't/aren't + fiil-ing. Soru: Are you reading?\n\n-ing eki: write → writing (son -e düşer), run → running (çift yazılır), play → playing.\n\nPresent Continuous, o anda devam eden eylemleri anlatır ve to be + fiil -ing biçiminde kurulur: I am reading, They are playing. Olumsuzlukta not to be fiilinin arasına girer: He is not sleeping. Soruda to be fiili öne alınır: Are you listening? Şimdi, şu anda, at the moment gibi ifadeler bu zamanı işaret eder.",
            "I am studying now. → Şu anda ders çalışıyorum.\nIt is raining. → Yağmur yağıyor.\nThey aren't watching TV. → Televizyon izlemiyorlar.",
            "• am/is/are + fiil-ing.\n• -e ile biten fiilde -e düşer: make → making.\n• Kısa ünlü + ünsüz: sit → sitting.\n• to be ile fiilin -ing biçimini birleştir; olumsuzlukta notu arasına koy.",
            "• 'I am study' demek (-ing unutmak).\n• 'She is runing' yazmak.\n• Rutinler için Present Continuous kullanmak.",
            "\"Şu anda İngilizce öğreniyorum\" cümlesini İngilizce yazınız.", 15, 18,
            ["bc-free", "cambridge-activities"],
            [
                Q("Look! It ___ .", "rains", "is raining", "rain", "raining", "B", "Şu an: is + raining."),
                Q("I ___ to music at the moment.", "listen", "am listening", "listens", "is listening", "B", "I + am + fiil-ing."),
                Q("'make' fiilinin -ing hali nedir?", "makeing", "making", "makking", "makes", "B", "Son -e düşer: making."),
                Q("Be quiet! The baby ___ .", "sleep", "sleeps", "is sleeping", "sleeping", "C", "O anda devam eden eylem için Present Continuous kullanılır: is sleeping.")
            ],
            [
                E("\"Şu anda kitap okuyor\" (erkek) yazınız.", "is + fiil-ing.", "He is reading a book now.", "He is + reading."),
                E("\"Biz uyumuyoruz\" yazınız.", "aren't kullanın.", "We aren't sleeping.", "aren't + fiil-ing."),
                E("Onlar şu anda resim çiziyor cümlesini yazınız.", "Şu anda anlamı için zaman.", "They are drawing a picture now.", "They + are + drawing -ing biçimindedir; now eylemin şu anda olduğunu gösterir.")
            ]),

        Topic("en-a1-16", "ingilizce-a1", "Sayılabilir / Sayılamaz: some, any",
            "Sayılabilir ve sayılamayan isimler; some ve any kullanımı.",
            "Sayılabilir/sayılamaz ayrımı yapar; some/any seçimini doğru yaparsın.",
            "Tekil-çoğul isimler ve there is/are.",
            "Sayılabilir isimler tek tek sayılabilir: an apple, two apples. Sayılamayanlar ölçüyle ifade edilir: water, bread, money, time.\n\nsome: olumlu cümlelerde — I have some money. any: olumsuz ve sorularda — Do you have any money? I don't have any money.\n\nSayılamayan isim çoğul ek almaz: 'two waters' değil; 'two glasses of water' denir.\n\nSome genellikle olumlu cümlelerde ve tekliflerde, any ise soru ve olumsuz cümlelerde kullanılır: There is some water; There is not any water; Is there any water? Sayılamaz isimlerle many yerine much, çoğul sayılamaz isimlerle few yerine few değil a few kullanılır. some, olumlu cümlede çoğul sayılamaz isimle de kullanılabilir.",
            "There are some eggs in the fridge. → Buzdolabında birkaç yumurta var.\nIs there any milk? → Süt var mı?\nI don't have any time. → Hiç zamanım yok.",
            "• some → olumlu, any → olumsuz/soru.\n• Sayılamayan isim -s almaz.\n• Ölçü: a glass of, a piece of.\n• Olumlu cümlede some, soru ve olumsuz cümlede any kullan.",
            "• 'I don't have some' demek.\n• 'Three breads' demek.\n• 'Any'yi olumlu cümlede kullanmak.",
            "\"Buzağılıkta birkaç elma var ama süt yok\" cümlesini İngilizce yazınız.", 16, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("I have ___ friends in Istanbul.", "some", "any", "a", "much", "A", "Olumlu cümle → some."),
                Q("Do you need ___ help?", "some", "any", "many", "a", "B", "Soru → any."),
                Q("Hangisi sayılamaz?", "apple", "book", "water", "car", "C", "Water ölçüyle ifade edilir."),
                Q("There are not ___ apples left.", "some", "any", "much", "a", "B", "Olumsuz cümlede belirsizlik için any kullanılır: are not any apples.")
            ],
            [
                E("\"Biraz şeker ister misin?\" yazınız.", "Soru → any.", "Would you like any sugar? / Do you want any sugar?", "Teklifte some da doğrudur: Would you like some sugar?"),
                E("\"Para yok\" yazınız.", "Olumsuz → any.", "I don't have any money.", "don't have + any + sayılamaz isim."),
                E("Masada birkaç kalem var cümlesini yazınız.", "Olumlu cümlede kullanılan belirsiz artikel.", "There are some pens on the table.", "Olumlu cümlede çoğul isimle some kullanılır.")
            ]),

        Topic("en-a1-17", "ingilizce-a1", "Emir Cümleleri",
            "Yönergeler ve istekler: fiille başlayan emir yapıları.",
            "Olumlu ve olumsuz (Don't...) emirler kurarsın.",
            "Yalın fiil bilgisi.",
            "Emir cümlesi öznesizdir ve yalın fiille başlar: Open the book. Stand up.\n\nOlumsuz emir Don't ile başlar: Don't be late. Don't open the door.\n\nKibar hali için lütfen eklenir: Please sit down. / Sit down, please.\n\nEmir cümleleri fiilin yalın hâliyle başlar: Sit down, Open your door. Olumsuz emirde don veya does not fiilden önce gelir ve ana fiil yalın kalır: Do not touch, Do not be late. Kibar bir istek için cümlenin sonuna please eklenir veya cümleye Would you mind? yapısıyla başlanır.",
            "Open your books. → Kitaplarınızı açın.\nDon't worry. → Endişelenme.\nPlease listen carefully. → Lütfen dikkatle dinleyin.",
            "• Emir yalın fiille başlar.\n• Olumsuz emir Don't + fiil.\n• Please cümlenin başına ya da sonuna gelebilir.\n• Olumsuz emirde don + yalın fiil yaz; kibarlık için sona please ekle.",
            "• 'You open the book' demek (özne gereksiz).\n• 'Don't to run' demek.\n• 'Not run' demek.",
            "\"Gürültü yapmayın ve yerinizi alın\" yönergesini İngilizce yazınız.", 17, 10,
            ["bc-free", "cambridge-activities"],
            [
                Q("___ touch the wet paint.", "Not", "Don't", "No", "Doesn't", "B", "Olumsuz emir Don't ile başlar."),
                Q("___ your name here, please.", "Write", "Writes", "Writing", "To write", "A", "Emir yalın fiille başlar."),
                Q("Kibar bir istek için cümleye ne eklenir?", "must", "please", "should", "can", "B", "please kibarlaştırır."),
                Q("___ late for the lesson!", "Dont", "Not be", "Dont be", "Arent", "C", "Olumsuz emir cümlesinde dont + fiil yalın hâlde kullanılır: Dont be late.")
            ],
            [
                E("\"Kapıyı kapatmayın\" yazınız.", "Don't kullanın.", "Don't close the door.", "Don't + yalın fiil."),
                E("\"Lütfen buraya gelin\" yazınız.", "Come ile başlayın.", "Please come here.", "please başta veya sonda olabilir."),
                E("Sessiz olunuz cümlesini yazınız.", "Kibar emir için please eklenir.", "Be quiet, please.", "Emir fiili be ile kurulur; kibarlık için sona please eklenir.")
            ]),

        Topic("en-a1-18", "ingilizce-a1", "Past Simple: was / were",
            "Geçmişte durum anlatma: was ve were.",
            "Geçmişte kim olduğunu ve nerede olduğunu anlatan cümleler kurarsın.",
            "To be (şimdiki zaman) ve zaman edatları.",
            "To be fiilinin geçmişi: I/he/she/it → was; you/we/they → were.\n\nOlumsuz: wasn't / weren't. Soru: Was he...? Were you...?\n\nZaman ifadeleri: yesterday, last night, last week, two days ago.\n\nPresent Simple ile anlatılan alışkanlıklar geçmişte kaldıysa Past Simple kullanılır: I worked, She went. Düzensiz fiiller biçim değiştirir: go/went, see/saw, take/took. Olumsuzlukta did not ve yalın fiil, soruda ise did özne önüne alınarak fiil yalın hâle döner: Did you go? Zaman belirtici olarak yesterday, last week, ago kullanılır.",
            "I was at home yesterday. → Dün evdeydim.\nThey were tired last night. → Dün gece yorgundular.\nWere you at school? → Okulda mıydın?",
            "• I/he/she/it + was.\n• you/we/they + were.\n• yesterday, last week, ... ago geçmiş işaretleridir.\n• Düzensiz fiilin geçmiş biçimini ezberle; olumsuz ve soruda did + yalın fiil kullan.",
            "• 'I were' demek.\n• 'She wasn't at' gibi edat atlamak.\n• Geçmişte fiilleri şimdikiyle karıştırmak.",
            "\"Dün evdeydim ama kardeşlerim okuldaydı\" cümlesini İngilizce yazınız.", 18, 15,
            ["bc-free", "cambridge-activities"],
            [
                Q("I ___ at the library yesterday.", "am", "was", "were", "is", "B", "I + was."),
                Q("They ___ very happy last week.", "was", "were", "are", "is", "B", "They + were."),
                Q("___ she at home last night?", "Was", "Were", "Is", "Did", "A", "She + was → soruda Was she?"),
                Q("She ___ a lot of photos last summer.", "take", "took", "taked", "takes", "B", "Take fiilinin Past Simple biçimi düzensiz olarak tookdur.")
            ],
            [
                E("\"Dün hava güzeldi\" yazınız.", "was kullanın.", "The weather was nice yesterday.", "it + was + sıfat."),
                E("\"Sen dün neredeydin?\" yazınız.", "Soru: were başta.", "Where were you yesterday?", "were + you."),
                E("Dün akşam televizyon izledim cümlesini yazınız.", "Dün anlamını veren ifadeyle geçmiş zaman.", "I watched TV last evening.", "Düzenli fiil watch, -ed eklenerek watched yapılır; last evening zamanı belirtir.")
            ]),

        Topic("en-a2-01", "ingilizce-a2", "Past Simple: Regular and Irregular Verbs",
            "Geçmişte tamamlanmış eylemleri -ed ve düzensiz fiillerle anlatma.",
            "Düzenli fiillere -ed ekler; yaygın düzensiz fiillerin 2. hâlini doğru kullanırsın; olumsuz ve soru kurarsın.",
            "To be: was / were.",
            "Past Simple geçmişte başlayıp biten eylemleri anlatır. Düzenli fiiller -ed alır: work → worked. Yaygın fiiller düzensizdir: go → went, see → saw, have → had.\n\nOlumsuz ve soru didn't/did ile kurulur; ana fiil yalın kalır: I didn't go, Did you see?\n\nZaman ifadeleri: yesterday, last week, two days ago, in 2019.\n\nPast simple, bitmiş geçmiş olayları anlatır: düzenli fiillere -ed eklenir (walk → walked), düzensiz fiiller ayrı öğrenilir (go → went, see → saw). Olumsuz yapı: did not + fiilin yalın hali (I didn't go). Soru: Did + özne + fiil? Zaman ifadeleri: yesterday, last night, ... ago, in 2019. Yazım kuralları: study → studied (-y düşer), stop → stopped (çift t).",
            "I watched a film yesterday. She went to Ankara last week. Did you call him? We didn't stay long.",
            "• Düzenli fiil + -ed.\n• Olumsuz/soru: did/didn't + yalın fiil.\n• 'did' kullanınca fiile -ed eklenmez.\n• Did'ten sonra fiil yalın kalır: 'didn't went' değil, 'didn't go'.",
            "• 'Did you went' demek (did varken -ed yok).\n• Düzensiz fiilleri -ed ile çekmek (goed değil, went).\n• Zaman ifadesi unutmak.",
            "Dün okula yürüdüm cümlesini İngilizce yazınız.", 1, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("I ___ to school yesterday. (go)", "goed", "went", "gone", "goes", "B", "go fiilinin geçmişi went."),
                Q("___ you ___ the film last night? (see)", "Did / saw", "Did / see", "Do / saw", "Was / see", "B", "did + yalın fiil: Did you see."),
                Q("They ___ tennis two days ago. (play)", "play", "plays", "played", "playing", "C", "Düzenli fiil + -ed: played."),
                Q("She ___ to school yesterday.", "go", "went", "gone", "goes", "B", "Zaman ifadesi (yesterday) olduğundan past simple kullanılır.")
            ],
            [
                E("\"Dün okula yürüdüm.\" yazınız.", "walk geçmiş hâli: walked.", "I walked to school yesterday.", "Zaman: yesterday."),
                E("'Geçen gece film izledim.' cümlesini yazınız.", "Zaman ifadesi + past simple.", "I watched a film last night.", "watch → watched; düzenli fiilde -ed eklenir.")
            ]),

        Topic("en-a2-02", "ingilizce-a2", "Past Continuous",
            "Geçmişte bir anda sürmekte olan eylemleri was/were + -ing ile anlatma.",
            "Sürekli geçmiş eylemi kurarsın; kesilen eylemi when/while ile birleştirirsin.",
            "Past Simple.",
            "Past Continuous geçmişte belirli bir anda devam eden eylemi anlatır: I was studying at 8 pm.\n\nWhile ile kesintisiz eylem, when ile kesen kısa eylem kullanılır: While I was reading, the phone rang.\n\nKural: was/were + fiil-ing. Olumsuz: wasn't/weren't.\n\nPast Continuous, belirli bir anda devam eden eylemleri anlatır ve to be (was/were) + fiil -ing biçiminde kurulur: I was reading, They were playing. Bir eylem sürerken diğerinin gerçekleşmesi durumunda kısa eylem Past Simple, uzun eylem Past Continuous ile yazılır: While I was walking, it started to rain.",
            "They were playing football at 5 pm. While she was cooking, he arrived. What were you doing at midnight?",
            "• was/were + fiil-ing.\n• While + sürekli eylem.\n• When + kesen kısa eylem (Past Simple).\n• Kesintiye uğrayan uzun eylemi Past Continuous, araya giren kısa eylemi Past Simple ile yaz.",
            "• 'While the phone rang' karışıklığı.\n• -ing eklerken yazım kuralını atlamak (run → running).\n• was/were eşleşmesini bozmak.",
            "Ben yürürken yağmur başladı cümlesini İngilizce yazınız.", 2, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("While I ___, the phone rang.", "cooked", "was cooking", "cook", "am cooking", "B", "While + past continuous."),
                Q("They ___ TV at 9 pm yesterday.", "watched", "were watching", "are watching", "watch", "B", "Belirli geçmiş anda süreklilik."),
                Q("He ___ when I called him.", "slept", "is sleeping", "was sleeping", "sleeps", "C", "Kesen eylem when + short action; süren was sleeping."),
                Q("This time yesterday, I ___ a book in the library.", "read", "was reading", "am reading", "have read", "B", "Dün bu saatte sürüyordu: was reading + -ing biçimindedir.")
            ],
            [
                E("\"Ben yürürken yağmur başladı.\" yazınız.", "Sürekli: was walking; kesen: started.", "It started raining while I was walking.", "While + past continuous kullanılabilir."),
                E("Dün gece 9da televizyon izliyorduk cümlesini yazınız.", "O anda devam eden eylem için geçmiş sürekli zaman.", "We were watching TV at 9 pm yesterday.", "Çoğul özne ile were kullanılır: were watching -ing biçimindedir.")
            ]),

        Topic("en-a2-03", "ingilizce-a2", "Comparatives and Superlatives",
            "Karşılaştırma dereceleri: -er/-est ve more/most kullanımı.",
            "Kısa ve uzun sıfatları doğru biçimde karşılaştırır; than ve the ile kullanımı ayırt edersin.",
            "Sıfatlar (A1).",
            "Kısa sıfatlar -er/-est alır: tall → taller → the tallest. Uzun sıfatlar more/most alır: expensive → more expensive → the most expensive.\n\nKarşılaştırmada than, üstünlükte the kullanılır. -y biten sıfatlar -ier olur: happy → happier. Düzensizler: good → better → best; bad → worse → worst.\n\nEşitlikte as ... as kullanılır: as fast as.\n\nKarşılaştırma yapmak için sıfatın sonuna -er eklenir ve ardından than gelir: cheaper than, faster than. Çok heceli sıfatlarla more kullanılır: more difficult than. En derecesi için the + sıfat + -est veya the most + sıfat kullanılır: the best, the most beautiful. Düzensiz biçimler good/better/best, bad/worse/worst şeklindedir.",
            "Ankara is bigger than Eskişehir. This is the most expensive hotel. She is as tall as her brother.",
            "• Kısa sıfat: -er/than, -est/the.\n• Uzun sıfat: more/than, most/the.\n• Düzensizler: better, worse, best, worst.\n• Kısa sıfatlarda -er + than, uzun sıfatlarda more + than, en derecede the + est kullan.",
            "• 'more taller' demek (çifte karşılaştırma).\n• -y bitenlerde -yer yazmak (happier doğru).\n• Superlativethe unutmak.",
            "Matematik, tarihten daha kolay cümlesini İngilizce yazınız.", 3, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("This book is ___ than that one.", "interesting", "more interesting", "most interesting", "interestinger", "B", "Uzun sıfat: more + sıfat."),
                Q("She is ___ student in the class.", "the best", "better", "the better", "goodest", "A", "Düzensiz üstünlük: the best."),
                Q("My bag is ___ yours.", "heavy than", "heavier than", "heaviest", "more heavy", "B", "Kısa sıfat -y → -ier + than."),
                Q("This is ___ story I have ever read.", "the most interesting", "more interesting", "the interestingest", "most interesting", "A", "En derecesi için the most + sıfat kullanılır: the most interesting.")
            ],
            [
                E("\"Matematik, tarihten daha kolay.\" yazınız.", "easy → easier + than.", "Math is easier than history.", "easy kısa sıfattır; -ier."),
                E("İstanbul, Ankaradan daha kalabalık cümlesini yazınız.", "Karşılaştırma için sıfat kalıbı.", "Istanbul is more populous than Ankara.", "Çok heceli sıfat populous ile more + than kullanılır.")
            ]),

        Topic("en-a2-04", "ingilizce-a2", "Future: Will and Going to",
            "Gelecek planları ve tahminleri will ile be going to arasında seçim.",
            "Anlık karar ve tahminlerde will; önceden yapılan planlarda be going to kullanırsın.",
            "Present Continuous (A1).",
            "Will anlık karar, tahmin ve vaatlerde kullanılır: I'll help you. Be going to önceden kurulmuş plan ve kanıtlı tahminlerde kullanılır: I'm going to study medicine.\n\nKural: will + yalın fiil; am/is/are + going to + yalın fiil.\n\nZaman ifadeleri: tomorrow, next week, soon, later.\n\nGelecek anlatımında will, anlık karar ve tahminlerde; be going to, önceden planlanmış niyet ve gözlemlenen belirtilerde kullanılır: It will rain (tahmin), It is going to rain (bulutlar görünüyor). Willden sonra yalın fiil gelir; olumsuzlukta will not (wont), soruda will özne önüne alınır.",
            "It will rain tomorrow (tahmin). I'm going to visit my grandmother next week (plan). I'll answer the phone (anlık karar).",
            "• will + yalın fiil.\n• am/is/are going to + yalın fiil.\n• Plan → going to; anlık karar → will.\n• Anlık karar ve tahmin için will, önceden plan ve gözlem için be going to kullan.",
            "• Planlarda will kullanıp niyeti kaybetmek.\n• 'will to go' yazmak.\n• Tahminlerde anlamı ayırt etmemek.",
            "Gelecek hafta sınav için çalışacağım cümlesini going to ile yazınız.", 4, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Look at the clouds! It ___ rain.", "will", "is going to", "goes to", "shall", "B", "Kanıtlı tahmin: going to."),
                Q("I think she ___ pass the exam.", "is going to", "will", "goes to", "will to", "B", "Görüş/tahmin: will."),
                Q("We ___ move to Ankara next month. (plan)", "will", "are going to", "go to", "will going", "B", "Önceden plan: going to."),
                Q("Look at the sky! It ___ snow soon.", "will", "is going to", "would", "shall", "B", "Gözlemlenen belirti (gökyüzü) olduğundan be going to kullanılır.")
            ],
            [
                E("\"Gelecek hafta sınav için çalışacağım.\" yazınız.", "Plan → going to.", "I am going to study for the exam next week.", "Zaman ifadesi: next week."),
                E("Yarın arkadaşımı arayacağım cümlesini yazınız.", "Önceden planlanmış niyet.", "I am going to call my friend tomorrow.", "Planlı niyet için be going to kullanılır: am going to call.")
            ]),

        Topic("en-a2-05", "ingilizce-a2", "Countable, Uncountable and Quantifiers",
            "Sayılabilir ve sayılamayan isimler; some, any, much, many kullanımı.",
            "Sayılamayan isimleri tanır; miktar belirteçlerini isim türüne göre doğru seçersin.",
            "Some / Any (A1).",
            "Sayılabilir isimler tekil/çoğul olur: apple/apples. Sayılamayanlar tekildir: water, money, information.\n\nOlumlu cümlede some, soru ve olumsuzda any kullanılır. many + sayılabilir çoğul; much + sayılamayan. a lot of ikisiyle de kullanılır.\n\nSayılamayanlarla a piece of, a glass of gibi ölçü birimleri kullanılır: a glass of water.\n\nSayılabilir isimler tekil ve çoğul alınabilir: two chairs, an apple. Sayılamaz isimler tek başına çoğul yapılamaz: water, sugar, money. some olumlu cümlede, any soru ve olumsuz cümlede kullanılır. how much sayılamaz, how many sayılabilir isimlerle birlikte sorulur: How much sugar? How many chairs?",
            "How much money? How many books? I don't have any time. There is some milk in the fridge.",
            "• many + çoğul sayılabilir.\n• much + sayılamayan.\n• a lot of + her ikisi.\n• Sayılamaz isimle how much, sayılabilir isimle how many sor.",
            "• 'many water' demek.\n• Sayılamayan ismi çoğul yapmak (informations değil).\n• Olumsuzda some kullanmak.",
            "Buzdolabında biraz süt var cümlesini İngilizce yazınız.", 5, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("How ___ sugar do you need?", "many", "much", "some", "few", "B", "sugar sayılamayan → much."),
                Q("There are ___ chairs in the room.", "much", "some", "a little", "any", "B", "Sayılabilir çoğul olumlu → some."),
                Q("I don't have ___ money.", "some", "much of", "any", "many", "C", "Olumsuz cümle → any."),
                Q("___ chairs do we need for the party?", "How much", "How many", "How old", "How long", "B", "Chairs sayılabilir çoğul isim olduğundan how many ile sorulur.")
            ],
            [
                E("\"Buzdolabında biraz süt var.\" yazınız.", "Olumlu → some.", "There is some milk in the fridge.", "milk sayılamayan; there is."),
                E("Çantada hiç para yok cümlesini yazınız.", "Olumsuz cümlede kullanılan belirsiz artikel.", "There is no money in my bag.", "Sayılamaz isim money ile olumsuzlukta no veya not any kullanılır.")
            ]),

        Topic("en-a2-06", "ingilizce-a2", "Present Perfect (Basit)",
            "Have/has + V3 ile geçmişte başlayıp etkisi süren eylemleri anlatma.",
            "Present Perfect kurar; since/for, just, already, yet ile kullanımı ayırt edersin.",
            "Past Simple.",
            "Present Perfect geçmişi bugüne bağlar: I have finished my homework (şimdi hazır). Kural: have/has + fiilin 3. hâli.\n\nSince bir başlangıç noktası (since 2019), for bir süre (for three years) gerektirir.\n\njust (az önce), already (çoktan), yet (olumsuz/soru; henüz) yaygın zarflardır: I have already eaten. Have you finished yet?\n\nPresent Perfect, geçmişte başlayıp etkisi şimdi süren olayları anlatır: I have lost my keys (henüz bulamadım). Yapı have/has + fiilin üçüncü hâlidir. since ile başlangıç noktası, for ile süre bildirilir: since 2019, for five years. Just, already, yet bu zamanın sık kullanılan zarflarıdır.",
            "She has lived here since 2020. We have known each other for years. I've just seen him.",
            "• have/has + V3.\n• since + nokta, for + süre.\n• yet olumsuz ve soruda kullanılır.\n• Sonuçları şimdi süren olayda have/has + üçüncü hâl yaz; süre için for, nokta için since kullan.",
            "• Belli geçmiş zamanla karıştırmak (yesterday ile have gone yazılmaz).\n• Düzensiz V3 hataları (goed değil gone).\n• since ile for karıştırmak.",
            "2019'dan beri bu şehirde yaşıyorum cümlesini İngilizce yazınız.", 6, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("I ___ my keys. I can't open the door.", "lose", "lost", "have lost", "am losing", "C", "Etkisi şimdi süren geçmiş → present perfect."),
                Q("She has worked here ___ 2019.", "for", "since", "from", "at", "B", "Başlangıç noktası → since."),
                Q("We have lived here ___ five years.", "since", "for", "during", "from", "B", "Süre → for."),
                Q("I ___ my wallet; I cannot pay the bill.", "lose", "lost", "have lost", "am losing", "C", "Kaybolma gerçekleşti ama etkisi (ödeyememe) sürüyordur: Present Perfect have lost kullanılır.")
            ],
            [
                E("\"2019'dan beri bu şehirde yaşıyorum.\" yazınız.", "since + başlangıç yılı.", "I have lived in this city since 2019.", "have/has + V3 + since."),
                E("İki saattir burada bekliyorum cümlesini yazınız.", "Süreyi bildiren for yapısı.", "I have been waiting here for two hours.", "Süre için for two hours kullanılır; have been waiting Present Perfect Continuousdur.")
            ]),

        Topic("en-a2-07", "ingilizce-a2", "Modals: Should, Must, Have to",
            "Tavsiye ve zorunluluk kiplerini ayırt etme.",
            "Tavsiyede should, güçlü zorunlulukta must, dışsal zorunlulukta have to kullanırsın.",
            "Can / Can't (A1).",
            "Should tavsiye verir: You should rest. Must konuşmacının güçlü zorunluluğu veya kural: I must finish today. Have to dışsal zorunluluk: I have to wear a uniform at school.\n\nMustn't yasaklar (yapmamalısın); don't have to gerekmez anlamındadır. İkisi tam zıt değildir.\n\nModal sonrası fiil yalındır: must go, should try.\n\nShould tavsiye, must zorunluluk ve güçlü gereklilik, have to ise dış koşullardan doğan zorunluluk bildirir: You should rest, You must not smoke here, I have to work. Olumsuzlukta shouldnt, mustnt ve dont have to kullanılır. Mustnought ile yapmak yasaktır; dont have to yapmak zorunda değilsin anlamına gelir.",
            "You should drink more water. Students mustn't cheat. I don't have to get up early on Sunday.",
            "• should + yalın fiil (tavsiye).\n• mustn't = yasak; don't have to = gerek yok.\n• Modal sonrası to kullanılmaz (have to hariç).\n• Tavsiyede should, güçlü yasakta mustnt, dış zorunlulukta have to kullan.",
            "• mustn't ile don't have to karıştırmak.\n• Modal sonrası to eklemek (should to go değil).\n• Tavsiye ile zorunluluğu karıştırmak.",
            "Çok yorgunsun, dinlenmelisin cümlesini İngilizce yazınız.", 7, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("You look tired. You ___ rest.", "must to", "should", "should to", "have", "B", "Tavsiye → should + yalın fiil."),
                Q("You ___ smoke here. It's forbidden.", "don't have to", "mustn't", "shouldn't to", "haven't to", "B", "Yasak → mustn't."),
                Q("It's Sunday, so I ___ get up early.", "mustn't", "don't have to", "shouldn't", "can't", "B", "Gerek yok → don't have to."),
                Q("You ___ eat junk food; it is bad for your health.", "should not", "must not", "do not have to", "cannot", "A", "Sağlık için tavsiye verildiğinden should not (shouldnt) kullanılır.")
            ],
            [
                E("\"Çok yorgunsun, dinlenmelisin.\" yazınız.", "Tavsiye → should.", "You are very tired; you should rest.", "should + yalın fiil."),
                E("Bu raporu bugün teslim etmelisin cümlesini yazınız.", "Güçlü gereklilik bildiren modal.", "You must hand in this report today.", "Zorunluluk için must + yalın fiil kullanılır: must hand in.")
            ]),

        Topic("en-a2-08", "ingilizce-a2", "Adverbs and Comparing Actions",
            "Zarflar: sıfatlardan -ly ile türetme; eylemleri karşılaştırma.",
            "Sıfatı zarfa çevirir; eylem karşılaştırmalarında more ... than yapısını kullanırsın.",
            "Comparatives.",
            "Zarf eylemi niteler; çoğu sıfattan -ly ile üretilir: quick → quickly, careful → carefully. Düzensizler: good → well, fast → fast.\n\nEylemleri karşılaştırırken more + zarf + than kullanılır: She runs more quickly than me.\n\nZarf çoğunlukla fiilden sonra veya cümle sonunda yer alır.\n\nZarflar eylemin nasıl gerçekleştiğini belirtir: quickly hızlı, carefully dikkatle, hardly neredeyse hiç. Zarflar genellikle ana fiilden sonra, cümle başında veya sonunda bulunur. Karşılaştırmada zarflar da -er veya more ile karşılaştırılır: faster than, more carefully than. Hızlı zarflar son eylemden önce konumlanabilir: He always drives fast.",
            "He drives carefully. She sings beautifully. I work harder than before.",
            "• Sıfat + -ly → zarf (yazım kurallarına dikkat).\n• good → well (düzensiz).\n• Eylem karşılaştırması: more + zarf + than.\n• Zarfları fiilden sonra koy; karşılaştırmada sıfat gibi -er veya more ile kullan.",
            "• Sıfatla zarfı karıştırmak (He runs quick değil quickly).\n• well ile good karıştırmak.\n• -y bitenlerde -lly yazmak (carefully: -y düşer).",
            "O çok hızlı koşar cümlesini İngilizce yazınız.", 8, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("She sings ___.", "beautiful", "beautifully", "beauty", "more beautiful", "B", "Eylemi niteleyen zarf."),
                Q("He is a ___ driver.", "carefully", "careful", "care", "carefuly", "B", "İsimi niteleyen sıfat."),
                Q("I work ___ than last year.", "hard", "harder", "hardly", "more hard", "B", "hard hem sıfat hem zarf; karşılaştırma -er."),
                Q("She speaks English more ___ than I do.", "fluent", "fluently", "fluency", "fluentness", "B", "Eylemi nitelendiren zarf karşılaştırılır: more fluently.")
            ],
            [
                E("\"O çok hızlı koşar.\" yazınız.", "Koşmak → zarf gerekir.", "He runs very fast.", "fast düzensiz; -ly eklenmez."),
                E("O dikkatlice notlar alır cümlesini yazınız.", "Eylemin nasıl olduğunu belirten zarf.", "She takes notes carefully.", "Zarf carefully eylemden sonra kullanılır.")
            ]),

        Topic("web-01", "web-temelleri", "HTML Yapısı ve Temel Etiketler",
            "HTML belgesinin iskeleti; başlık, paragraf, bağlantı ve görsel etiketleri.",
            "Boş bir HTML belgesi kurar; başlık, paragraf, bağlantı ve görsel ekler; semantic etiketleri tanırsın.",
            "Yok.",
            "HTML sayfanın yapısını tanımlar. Her belge <!DOCTYPE html> ile başlar; html, head ve body bölümlerinden oluşur. head'de başlık ve meta, body'de görünen içerik bulunur.\n\nTemel etiketler: <h1>-<h6> başlıklar, <p> paragraf, <a href> bağlantı, <img src alt> görsel, <ul>/<ol>/<li> listeler.\n\nSemantic etiketler (<header>, <nav>, <main>, <footer>) sayfanın bölümlerini anlamlandırr; arama motorları ve ekran okuyucular bunları kullanır.\n\nHTML belgesi semantic iskeletle kurulur: <!DOCTYPE html>, ardından html başlığı içinde head ve body bulunur. head; charset, viewport, title ve meta bilgilerini taşır; body görünür içeriği. Başlık hiyerarşisi h1'den h6'ya mantıklı sıra izler; bağlantı <a href>, görsel <img src alt>, liste ul/ol/li ile yazılır. Semantic etiketler (header, nav, main, section, footer) içeriği anlamlandırır; erişilebilirlik ve arama motorları için kritiktir.",
            "<h1>Hoş geldin</h1> başlık yazar. <a href=\"https://example.com\">Bağlantı</a>. <img src=\"kedi.jpg\" alt=\"Bir kedi\">.",
            "• Etiketler çoğunlukla çift: <p>...</p>.\n• <img> kendi kendine kapanır; alt zorunlu sayılır.\n• Başlık hiyerarşisi h1'den h6'ya azalır.\n• Her görselde alt metin (alt) bulunmalı; başlık sırası atlanmamalıdır.",
            "• Etiketi kapatmamak.\n• Görselde alt vermeyi atlamak.\n• Başlıkları kalınlaştırmak için kullanmak (h1 görsel değil yapısal araçtır).",
            "Bir başlık, bir paragraf ve bir bağlantı içeren en küçük HTML belgesini yazınız.", 1, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Sayfanın görünen içeriği hangi etiketin içine yazılır?", "<head>", "<body>", "<title>", "<meta>", "B", "Görünen içerik body içindedir."),
                Q("Bağlantı oluşturan etiket hangisidir?", "<link>", "<a>", "<href>", "<url>", "B", "<a href=\"...\"> bağlantı kurar."),
                Q("<img> etiketinde erişilebilirlik için zorunlu sayılan öznitelik hangisidir?", "title", "alt", "name", "desc", "B", "alt metni ekran okuyucular için gereklidir."),
                Q("Sayfanın tarayıcı sekmesindeki başlık nerede tanımlanır?", "<body>", "<head> içindeki <title>", "<h1>", "<meta>", "B", "Tarayıcı başlığı, head bölümündeki title etiketindedir.")
            ],
            [
                E("Başlık, paragraf ve bağlantı içeren minimal HTML belgesi yazınız.", "DOCTYPE + html + head + body.", "<!DOCTYPE html><html><head><title>Deneme</title></head><body><h1>Başlık</h1><p>Paragraf.</p><a href=\"https://example.com\">Bağlantı</a></body></html>", "Görünen içerik body içinde olmalı."),
                E("Temel HTML iskeletini yazınız.", "DOCTYPE + html + head + body.", "<!DOCTYPE html><html><head><meta charset='utf-8'><title>Başlık</title></head><body>...</body></html>", "Türkçe karakterler için charset='utf-8' zorunludur.")
            ]),

        Topic("web-02", "web-temelleri", "HTML Formları ve Tablolar",
            "Form etiketleri ve giriş türleri; basit tablo yapısı.",
            "Form kurar; input türlerini seçer; label ile alan ilişkilendirir; tabloda satır/hücre yazar.",
            "HTML Yapısı.",
            "Form kullanıcıdan veri toplar. <form action method> kapsayıcıdır; <input type> metin, şifre, e-posta, sayı ve gönderi düğmeleri sağlar. Her input'a <label for> ile erişilebilir etiket bağlanır.\n\n<select> açılır liste, <textarea> çok satırlı metin sağlar.\n\nTablo <table>, satır <tr>, hücre <td>, başlık hücresi <th> ile kurulur. Tablo veri göstermek içindir; sayfa yerleşimi için kullanılmaz.\n\nHTML formu, kullanıcıdan veri toplamak için alanları ve gönderim ayarlarını içerir. Zorunlu olan alanlar öznitelikle işaretlenir, böylece boş bırakılanlar gönderimden önce uyarılır. Seçim yapılan alanlar gruplandığında yalnızca biri seçilebilir. Tablolarda bir hücrenin birden fazla sütunu kaplaması için genişletme özniteliği kullanılır.",
            "<input type=\"email\" id=\"mail\"> ve <label for=\"mail\">E-posta</label>. <table><tr><th>Ad</th></tr><tr><td>Ayşe</td></tr></table>.",
            "• label for = input id eşleşmesi.\n• type doğru seçilirse tarayıcı doğrulaması çalışır.\n• Tabloda başlık hücresi <th>.\n• Bir form alanını doldurulması zorunlu kılmak için required özniteliği kullanılır.",
            "• label without for bağlantısız bırakmak.\n• Yerleşim için tablo kullanmak.\n• form'un action/method alanlarını atlamak.",
            "Ad ve e-posta alanlı, gönder düğmeli bir form yazınız.", 2, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Çok satırlı metin girişi hangi etiketle sağlanır?", "<input type=\"text\">", "<textarea>", "<text>", "<input type=\"long\">", "B", "textarea çok satırlıdır."),
                Q("E-posta formatını tarayıcıda doğrulayan input türü hangisidir?", "type=\"text\"", "type=\"email\"", "type=\"mail\"", "type=\"check\"", "B", "email türü tarayıcı doğrulaması sağlar."),
                Q("Tabloda başlık hücresi hangi etikettir?", "<td>", "<th>", "<thead>", "<tr>", "B", "th başlık hücresidir."),
                Q("Form alanının gönderilmeden önce doldurulmasını zorunlu kılmak için hangi öznitelik kullanılır?", "checked", "required", "disabled", "readonly", "B", "required özniteliği olan alan boş bırakılırsa tarayıcı formun gönderilmesini engeller ve uyarı gösterir. checked işaretli seçim, readonly yalnızca okunur alan, disabled ise pasif alandır.")
            ],
            [
                E("Ad ve e-posta alanlı form yazınız.", "Her alan için label + input eşleştir.", "<form action=\"/kaydet\" method=\"post\"><label for=\"ad\">Ad</label><input id=\"ad\" name=\"ad\" type=\"text\"><label for=\"eposta\">E-posta</label><input id=\"eposta\" name=\"eposta\" type=\"email\"><button type=\"submit\">Gönder</button></form>", "for/id eşleşmesi erişilebilirlik için gerekli."),
                E("Başlık satırı bulunan bir tabloda ilk hücrenin iki sütunu kapladığı örneği yazınız.", "th etiketi ile colspan özniteliğini birlikte düşünün.", "colspan=2 özniteliği verilmiş ilk hücre", "1) table etiketiyle tabloyu açın, 2) thead bölümüne th ile başlıkları yazın, 3) ilk satırdaki hücreye colspan=2 vererek iki sütunu birleştirin, 4) kalan hücreleri sütun sayısına göre tamamlayın.")
            ]),

        Topic("web-03", "web-temelleri", "CSS Seçiciler ve Renkler",
            "CSS yazım kuralı; element, sınıf ve kimlik seçicileri; renk birimleri.",
            "Üç seçici türünü ayırt eder; stil önceliğini (specificity) yorumlar; renkleri hex/rgb ile yazar.",
            "HTML Yapısı.",
            "CSS görünümü tanımlar. Kural yapısı: seçici { özellik: değer; }. Element seçici (p), sınıf seçici (.kart) ve kimlik seçici (#baslik) en yaygın üç türdür.\n\nÖncelik: kimlik > sınıf > element. Aynı öncelikte son yazılan kazanır.\n\nRenkler isim, hex (#8B7CFF) veya rgb(139, 124, 255) biçiminde verilir.\n\nCSS seçiciler, kuralların hangi HTML öğelerine uygulanacağını belirler. Öğe, sınıf ve kimlik seçicilerinin yanında durum seçicileri de vardır. Durum seçicileri ile bir öğenin farklı anlardaki görünümleri tanımlanır. Renk değerlerine alfa kanalı eklenerek saydamlık sağlanabilir.",
            "p { color: gray; } tüm paragrafları boya. .kart { border-radius: 8px; } sınıfı uygula. #baslik { color: #22D3EE; }.",
            "• Sınıf seçici nokta ile başlar.\n• Kimlik seçici diyez ile başlar ve sayfada tekil olmalıdır.\n• Öncelik: id > class > element.\n• Durum seçicileri, bir öğenin fare üzerine gelme veya odaklanma gibi anlardaki görünümünü tanımlar.",
            "• Sayfada aynı id'yi çok kez kullanmak.\n• Önceliği unutup sonucu karıştırmak.\n• Hex renkte # yazmayı atlamak.",
            "Bir kart sınıfına yuvarlak köşe ve açık zemin rengi veren CSS kuralını yazınız.", 3, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Sınıf seçici nasıl yazılır?", "#kart", ".kart", "kart", "*kart", "B", "Sınıf seçici nokta ile başlar."),
                Q("Aynı özelliği hem element hem id seçicisi verdiyse hangisi kazanır?", "element", "id", "Son yazılan element kuralı", "Rastgele", "B", "id önceliği elementten yüksektir."),
                Q("Hangi renk biçimi geçerlidir?", "color: #22D3EE;", "color: 22D3EE;", "color: (34,211,238);", "color: hex22D3EE;", "A", "Hex değer başında # ile yazılır."),
                Q("Fare imleci bir bağlantının üzerine geldiğinde uygulanacak görünüm hangi seçiciyle tanımlanır?", "a:visited", "a::before", "a:hover", "a:first-child", "C", "hover durum seçicisi imleç öğenin üzerindeyken geçerli olan kuralları uygular; visited ziyaret edilmiş, first-child ise ilk çocuk öğeyi seçer.")
            ],
            [
                E(".kart sınıfına border-radius: 8px ve background veren kural yazınız.", "Sınıf seçici nokta ile başlar.", ".kart { border-radius: 8px; background: #1B2136; }", "Kural süslü parantez içinde yazılır."),
                E("Bir bağlantının normal, fare üzerine gelme ve ziyaret edilmiş durumları için üç ayrı kural yazınız.", "Durum seçicilerini iki nokta işaretiyle yazın.", "a, a:hover ve a:visited için üç kural", "1) a seçicisiyle bağlantının normal rengini verin, 2) a:hover ile imleç üzerindeyken rengi değiştirin, 3) a:visited ile ziyaret edilmiş bağlantıları farklı renkte gösterin.")
            ]),

        Topic("web-04", "web-temelleri", "Box Model",
            "İçerik, padding, border ve margin katmanları.",
            "Dört katmanı ayırt eder; toplam genişliği hesaplar; box-sizing etkisini açıklar.",
            "CSS Seçiciler.",
            "Her HTML öğesi kutudur: içerik, padding (iç boşluk), border (çerçeve) ve margin (dış boşluk).\n\nVarsayılan olarak genişlik yalnızca içeriği ölçer; padding ve border eklenir. box-sizing: border-box ile genişliğe dahil olur; yerleşim hesapları için tercih edilir.\n\nMargin üst üste binerek birleşebilir (margin collapse); padding birleşmez.\n\nHer CSS kutusu içerik, iç boşluk, kenarlık ve dış boşluk katmanlarından oluşur. İç boşluk ile dış boşluk farklı amaçlar taşır: biri içeriği çerçeveden ayırır, diğeri kutuyu komşularından ayırır. Kısa yazım değerleri birden fazla yöne tek seferde uygulanır. Çerçeveye benzeyen outline, öğenin ölçüleri hesaplanırken dikkate alınmaz.",
            "width: 200px; padding: 10px; border: 2px → toplam 224px (varsayılan). border-box ile toplam 200px.",
            "• padding içeride, margin dışarıda.\n• border-box ile width tüm kutuyu kapsar.\n• Dikey margin'ler birleşebilir.\n• Dış boşluk, kutunun komşu öğeler arasındaki mesafesini belirler.",
            "• Padding ile margin karıştırmak.\n• Genişlik hesabında border'ı unutmak.\n• box-sizing'i bütün elemanlara kurmadan yerleşimle boğuşmak.",
            "Genişliği 300px, padding'i 20px olan kutunun border-box ile gerçek genişliğini açıklayınız.", 4, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("İçerik ile çerçeve arasındaki boşluk hangisidir?", "margin", "padding", "gap", "offset", "B", "padding iç boşluktur."),
                Q("box-sizing: border-box ne yapar?", "Kenarlığı kaldırır", "Padding ve border'ı genişliğe dahil eder", "Genişliği artırır", "Boşluğu sıfırlar", "B", "Genişlik tüm kutuyu kapsar."),
                Q("İki bitişik kutunun dikey margin'leri için ne olur?", "Toplanır", "Büyüğü geçerli olur", "Yok sayılır", "Çarpılır", "B", "Margin collapse: büyük değer kazanır."),
                Q("Bir öğe ile komşusu arasındaki mesafeyi belirleyen dış boşluk hangi özelliktir?", "margin", "padding", "border", "outline", "A", "margin kutunun dışındaki boşluktur ve komşular arasındaki mesafeyi ayarlar; padding ise içerik ile çerçeve arasındadır. border kenarlığı, outline ise boyutu etkilemeyen dış çizgiyi belirler.")
            ],
            [
                E("width: 300px; padding: 20px; box-sizing: border-box → içerik alanı kaç px'tir?", "Genişliğin içine padding girer.", "260 px", "300 - 2×20 = 260 px içerik alanı kalır."),
                E("margin: 12px 16px 20px 8px; kuralının dört yönlü karşılığını açıklayınız.", "Kısa yazım sırası üst, sağ, alt, soldur.", "Üst 12px, sağ 16px, alt 20px, sol 8px", "1) Değerleri sırayla üst, sağ, alt, sol yönleriyle eşleştirin, 2) İlk değeri üst kenara, ikinciyi sağ kenara, üçüncüyü alt kenara, sonuncuyu sol kenara uygulayın, 3) Sonucu tarayıcı önizlemesinde kontrol edin.")
            ]),

        Topic("web-05", "web-temelleri", "Flexbox ile Yerleşim",
            "Esnek kutu yerleşimi: eksen, hizalama ve boşluk dağıtımı.",
            "display: flex kurar; justify-content ve align-items farkını uygular; gap ile boşluk verir.",
            "Box Model.",
            "display: flex bir öğenin çocuklarını esnek kutulara çevirir. Ana eksen flex-direction ile belirlenir (satır veya sütun). justify-content ana eksende, align-items çapraz eksende hizalar.\n\njustify-content değerleri: flex-start, center, space-between, space-around. gap çocuklar arasına sabit boşluk koyar.\n\nflex: 1 ile bir çocuk kalan alanı doldurur.\n\nFlex kutusu, öğeleri satır veya sütun yönünde hizalamak için güçlü araçlar sunar. Ana eksen boyunca sıralama ve aralık ayrı bir özellikle, yardımcı eksende hizalama başka bir özellikle yönetilir. Satıra sığmayan öğelerin taşması sarmalama ile çözülür. Öğeler arasına boşluk bırakmak için marj yerine gap özelliği tercih edilir.",
            "justify-content: space-between → uçlara yaslar. align-items: center → dikey ortalar. flex: 1 → kalan alanı paylaşır.",
            "• justify-content ana eksen.\n• align-items çapraz eksen.\n• gap çocuklar arası boşluk.\n• Flex kapsayıcısında ana ekseni flex-direction, öğeler arasındaki boşluğu gap belirler.",
            "• İki hizalama özelliğini karıştırmak.\n• Yön değiştirince eksenleri yeniden düşünmemek.\n• gap yerine margin hack'i kullanmak.",
            "Yatayda ortalanmış, öğeler arasında eşit boşluk olan bir menü CSS'i yazınız.", 5, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Çocukları dikey ortalamak için hangisi kullanılır (satır yönü)?", "justify-content: center", "align-items: center", "text-align: center", "gap: center", "B", "Çapraz eksen hizalaması align-items."),
                Q("Öğeleri iki uca yaslamak için hangisi kullanılır?", "space-between", "center", "flex-end", "stretch", "A", "space-between uçlara yaslar."),
                Q("flex: 1 ne yapar?", "Öğeyi gizler", "Kalan alanı doldurur", "Sırayı değiştirir", "Büyüklüğü sabitler", "B", "Kalan alanı paylaşır."),
                Q("flex-direction: column; uygulanan bir flex kapsayıcıda öğeler nasıl dizilir?", "Yatayda soldan sağa", "Her öğe kendi satırına taşarak", "Sağdan sola ters sırayla", "Dikeyde yukarıdan aşağıya", "D", "column değeri ana ekseni dikey yapar, böylece öğeler yukarıdan aşağıya sıralanır. Ters sıralama için row-reverse veya column-reverse kullanılır.")
            ],
            [
                E("Yatay ortalanmış ve aralarında eşit boşluk olan bir menü kuralı yazınız.", "display: flex + justify-content.", ".menu { display: flex; justify-content: space-evenly; align-items: center; gap: 8px; }", "space-evenly eşit boşluk verir."),
                E("Öğeleri alt alta dizip sola yaslayan ve aralarında 16px boşluk bulunan bir flex kuralı yazınız.", "Ana ekseni dikey yapan değeri, hizalamayı ve gap özelliğini birlikte kullanın.", "flex-direction: column; align-items: flex-start; gap: 16px", "1) Kapsayıcıya display: flex verin, 2) flex-direction: column ile sıralamayı dikey yapın, 3) align-items: flex-start ile öğeleri sola yaslayın, 4) gap: 16px ile öğeler arasındaki boşluğu ayarlayın.")
            ]),

        Topic("web-06", "web-temelleri", "Responsive Tasarım ve Media Queries",
            "Ekran boyutuna uyan yerleşim; yüzde, max-width ve media query.",
            "Sabit piksel yerine oransal genişlik kullanır; media query ile küçük ekrana uyarlanır.",
            "Flexbox.",
            "Responsive tasarım tek kodla farklı ekranlara uymaktır. Temel araçlar: yüzde ve max-width genişlikler, flexbox esnekliği ve media queries.\n\n@media (max-width: 600px) { ... } kuralı yalnızca 600 pikselden dar ekranlarda uygulanır.\n\nMobil öncelikli yaklaşım: önce dar ekranı tasarlayıp genişleyerek geliştirmek daha az kural üretir.\n\nDuyarlı tasarım, sayfanın farklı ekran genişliklerine uyum sağlamasını hedefler. Genişlik koşulları media sorgularıyla belirlenir ve temel stiller küçük ekranlar için yazılır. Mobil cihazlarda doğru görüntüleme için sayfanın viewport ayarının yapılması gerekir. Yazı boyutları sabit piksel yerine akışkan değerlerle tanımlanabilir.",
            "img { max-width: 100%; } görseli taşırır. @media (max-width: 600px) { .menu { flex-direction: column; } }.",
            "• max-width: 100% görselleri korur.\n• Media query ekran şartına göre uygulanır.\n• Mobil öncelikli çalışmak daha az kural demektir.\n• Media sorgusunda min-width koşulu, belirtilen genişliğin üzerindeki tüm ekranlara uygulanır.",
            "• Geniş ekranı tasarlayıp dar ekranda kırılmayı onarmaya çalışmak.\n• Media query'leri art arda çelişkili yazmak.\n• Sabit piksel genişliklerle kutu taşırma.",
            "Dar ekranda menüyü dikey yapan media query yazınız.", 6, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("600 pikselden dar ekranlarda uygulanan koşul hangisidir?", "(min-width: 600px)", "(max-width: 600px)", "(width: 600px)", "(screen: small)", "B", "max-width üst sınırı belirler."),
                Q("Görselin kabından taşmaması için hangisi kullanılır?", "width: 100vw", "max-width: 100%", "height: auto only", "overflow: hidden", "B", "max-width: 100% standardıdır."),
                Q("Mobil öncelikli yaklaşım neyi önerir?", "Önce geniş ekran", "Önce dar ekran tasarlanır", "Yalnızca masaüstü", "Media query kullanmamak", "B", "Dar ekrandan başlanır, min-width ile genişletilir."),
                Q("Mobil cihazlarda sayfanın cihaz genişliğine göre ölçeklenmesini sağlayan meta etiketi hangisidir?", "charset", "viewport", "description", "referrer", "B", "viewport meta etiketi tarayıcıya sayfanın cihaz genişliğinde gösterileceğini bildirir; charset karakter setini, description ise sayfa özetini tanımlar.")
            ],
            [
                E("600px altında menüyü dikey yapan media query yazınız.", "flex-direction değiştirilir.", "@media (max-width: 600px) { .menu { flex-direction: column; } }", "Kural yalnızca dar ekranda geçerli olur."),
                E("Bir başlık için 16px ile 40px arasında değişen akışkan yazı boyutu kuralını yazınız.", "clamp ile en küçük, tercih edilen ve en büyük değeri sırayla yazın.", "font-size: clamp(16px, 5vw, 40px);", "1) En küçük boyutu 16px olarak yazın, 2) Orta değeri ekran genişliğiyle orantılı 5vw yapın, 3) En büyük boyutu 40px verin, 4) Değerleri clamp sarmalayıcısında birleştirin.")
            ]),

        Topic("web-07", "web-temelleri", "JavaScript: Değişkenler, Koşullar ve Döngüler",
            "let/const, veri türleri, if/else ve döngüler.",
            "Değişken tanımlar; koşul ve döngülerle akışı yönetir; == ile === farkını bilir.",
            "Web Temelleri rota konuları.",
            "JavaScript sayfayı davranışlı kılar. Değişkenler let (değişebilir) ve const (sabit) ile tanımlanır; var eski kullanımdır.\n\nKoşullar if/else ile kurulur. === hem değer hem türü karşılaştırır; == tür dönüşümü yapar, bu yüzden === tercih edilir.\n\nDöngüler: for (let i = 0; i < 5; i++) ve for...of diziler için. break döngüyü bitirir, continue adımı atlar.\n\nJavaScript değişkenleri tanımlandıkları bloğa göre bir yaşam süresine sahiptir. Koşul ifadeleri farklı değerleri değerlendirerek dallanmayı sağlar. Döngüler tekrar eden işleri blok içindeki kodla otomatikleştirir. Seçim yapılarında her durumun sonlanması için özel bir deyim gerekir.",
            "const sayi = 5; if (sayi > 3) { ... }. for (let i = 0; i < 3; i++) console.log(i). 1 === '1' false; 1 == '1' true.",
            "• const mümkünse tercih edilir.\n• === güvenli karşılaştırmadır.\n• for...of dizi elemanlarını gezer.\n• let ile tanımlanan bir değişken yalnızca tanımlandığı blok içinde erişilebilir.",
            "• == kullanıp tür sürprizine düşmek.\n• const'a yeniden atamak.\n• Döngü sınırında <= / < karıştırmak.",
            "1'den 10'a kadar çift sayıları ekrana yazan döngüyü yazınız.", 7, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Sabit (değişmeyen) tanım için hangisi kullanılır?", "let", "const", "var", "static", "B", "const sabit tanımlar."),
                Q("'5' === 5 sonucu nedir?", "true", "false", "Hata", "Tanımsız", "B", "=== türü de kontrol eder; string ≠ number."),
                Q("for (let i = 0; i < 3; i++) kaç kez çalışır?", "2", "3", "4", "Sonsuz", "B", "i = 0, 1, 2 → 3 kez."),
                Q("Bir blok içine let ile tanımlanan değişken hakkında hangisi doğrudur?", "Tüm sayfada her yerden okunabilir", "Otomatik olarak sabit hale gelir", "Yalnız tanımlandığı blok içinde erişilebilir", "Fonksiyon çağrıları arasında silinmez", "C", "let blok kapsamı sağlar; değişkenin tanımlandığı süslü parantez dışına çıkıldığında ona erişmek hata verir. var ile tanımlanan değişken ise kapsamsızdır.")
            ],
            [
                E("1-10 arası çift sayıları yazan döngüyü yazınız.", "i % 2 === 0 kontrolü kullan.", "for (let i = 2; i <= 10; i += 2) { console.log(i); }", "2'ser artmak mod kontrolünden sade."),
                E("0-100 arası bir notu harf notuna çeviren koşul yapısını yazınız. 90 ve üzeri A, 80 ve üzeri B, 70 ve üzeri C, 60 ve üzeri D, kalanı F olsun.", "if ve else if sıralamasını büyükten küçüğe yapın.", "if ve else if zinciri ile belirlenen harf notu", "1) Notu tutan değişkeni kontrol edin, 2) 90, 80, 70 ve 60 eşiklerini büyükten küçüğe sıralayın, 3) Her eşik için ayrı bir koşul yazın, 4) Hiçbiri tutmazsa F harfini verin.")
            ]),

        Topic("web-08", "web-temelleri", "JavaScript DOM ve Olaylar",
            "Sayfayı JS ile değiştirme: element seçme, içerik güncelleme, olay dinleme.",
            "querySelector ile element seçer; addEventListener ile tıklamaya yanıt verir; içeriği günceller.",
            "JavaScript Temelleri.",
            "DOM, sayfanın JS'den görülen ağacıdır. document.querySelector('.kart') ilk eşleşen öğeyi getirir; textContent metni değiştirir; classList ile sınıf eklenir/çıkarılır.\n\nOlaylar addEventListener ile dinlenir: btn.addEventListener('click', () => { ... }).\n\nKüçük projelerde akış: seç → dinle → güncelle. Bu üç adım hemen hemen tüm etkileşimin özüdür.\n\nDOM, sayfanın öğelerini ağaç yapısında temsil eder ve JavaScript bu ağaca erişerek değişiklik yapar. Olay dinleyicileri kullanıcı davranışlarını kod bloklarıyla ilişkilendirir. Dinleyiciler doğrudan öğeye değil kapsayıcıya da eklenebilir. Tarayıcının varsayılan davranışları programatik olarak durdurulabilir.",
            "const btn = document.querySelector('#goster'); btn.addEventListener('click', () => { baslik.textContent = 'Merhaba'; });",
            "• querySelector CSS seçicisiyle çalışır.\n• textContent güvenli metin değişimidir.\n• classList.add/remove ile görünüm değişir.\n• Olay yayılımı, dinleyiciyi hedef öğeye değil kapsayıcıya ekleyerek çalışır.",
            "• Elementi seçmeden kullanmak (null hatası).\n• Script'i head'de çalıştırıp öğeleri bulamamak.\n• innerHTML ile kullanıcı verisini güvene almadan koymak.",
            "Düğmeye tıklayınca paragraf metnini değiştiren kodu yazınız.", 8, 30,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("İlk eşleşen öğeyi seçen yöntem hangisidir?", "document.get('#id')", "document.querySelector('#id')", "document.find('#id')", "querySelectorAll('#id')", "B", "querySelector ilk eşleşmeyi getirir."),
                Q("Tıklama olayını dinlemek için hangisi kullanılır?", "onClick=add()", "addEventListener('click', fn)", "listen('click')", "on('click')", "B", "addEventListener standart yöntemdir."),
                Q("Bir öğenin metnini değiştirmek için hangisi uygundur?", "innerHTML = kullanıcı girdisi", "textContent = 'metin'", "text = 'metin'", "value = 'metin'", "B", "textContent güvenli ve yeterlidir."),
                Q("Bir form gönderildiğinde sayfanın yeniden yüklenmesini engellemek için hangi yöntem çağrılır?", "preventDefault", "stopPropagation", "reload", "cancel", "A", "preventDefault olayın varsayılan davranışını durdurur, böylece form gönderiminde sayfa yeniden yüklenmez. stopPropagation ise olayın üst öğelere yayılmasını engeller.")
            ],
            [
                E("Tıklamada paragraf metnini değiştiren kodu yazınız.", "Seç → dinle → güncelle.", "const p = document.querySelector('#mesaj'); const btn = document.querySelector('#btn'); btn.addEventListener('click', () => { p.textContent = 'Tıklandı!'; });", "Script body sonunda olmalı ya da defer kullanılmalı."),
                E("Bir butona tıklandığında gizli sınıfını ekleyip çıkaran kodu yazınız.", "classList.toggle metodu tek başına yeterlidir.", "buton.addEventListener ile çağrılan toggle", "1) Buton öğesini seçin, 2) Tıklama olayı için dinleyici ekleyin, 3) Dinleyici içinde gizli sınıfını toggle ile değiştirin, 4) Sınıfın eklendiğini ve çıkarıldığını test edin.")
            ]),

        // ---------------- C# BAŞLANGIÇ ----------------
        Topic("cs-01", "csharp-baslangic", "C# Nedir ve İlk Program",
            "C# dilinin temel yapısı, Program sınıfı ve ekrana yazı yazma.",
            "Bir C# programının parçalarını tanırsın; Console.WriteLine ile çıktı üretirsin.",
            "Bilgisayarda metin dosyası kavramı.",
            "C# (okunuşu: si sharp), Microsoft tarafından geliştirilen modern bir programlama dilidir. Bu rota önce konsol uygulamalarıyla temelleri öğretir.\n\nHer C# programı en az bir sınıf ve bir giriş noktası içerir. Console.WriteLine metni ekrana yazar; her satır noktalı virgülle biter.\n\nKod çalıştırma bu uygulamada yapılmaz; örnekler incelenir ve kopyalanır, gerçek çalıştırma kendi geliştirme ortamında yapılır.\n\nC#, Microsoft'un .NET platformu üzerinde çalışan, nesne yönelimli ve tip güvenli bir dildir. İlk program, using yönergeleri, sınıf tanımı ve Main metodu ile kurulur: Console.WriteLine(...) ekrana yazar. Değişkenler tip belirtilerek tanımlanır (int sayi = 5). Derleme sırasında kod MSIL ara koduna dönüşür, çalışma zamanında JIT ile makine koduna çevrilir. Kod yapısı: ad alanı (namespace) → sınıf → metot → ifade.",
            "using System;\n\nConsole.WriteLine(\"Merhaba, Study OS!\");\nConsole.WriteLine(2 + 3);",
            "• using System; → temel kütüphaneyi kullanmamızı sağlar.\n• Console.WriteLine(...) → parantez içindeki değeri yazıp satırı bitirir.\n• Noktalı virgül ; deyimi bitirir.\n• // ile satırın geri kalanı yorum olur.\n• C#'ta noktalı virgül ifade sonudur; büyük-küçük harf duyarlılığı vardır.",
            "• Noktalı virgülü unutmak.\n• Büyük/küçük harfi karıştırmak (Console ≠ console).\n• Metni tırnak içine almamak.",
            "Ekrana adınızı ve yaşınızı ayrı satırlarda yazan kodu yazınız.", 1, 20,
            ["ms-learn-csharp", "ms-docs-csharp", "w3schools"],
            [
                Q("C#'ta ekrana yazı yazmak için hangisi kullanılır?", "Console.WriteFile", "Console.WriteLine", "PrintLine", "Echo", "B", "Doğru yöntem Console.WriteLine'dır."),
                Q("C# deyimleri hangi işaretle biter?", ":", ";", ".", ",", "B", "Noktalı virgül deyimi bitirir."),
                Q("'using System;' satırının amacı nedir?", "Ekranı temizler", "System ad alanını kullanılabilir kılar", "Programı bitirir", "Dosya siler", "B", "using ile ad alanı içeriği doğrudan kullanılır."),
                Q("Ekrana yazı yazan C# metodu hangisidir?", "print()", "Console.WriteLine()", "echo", "System.out", "B", "Console sınıfının WriteLine metodu kullanılır.")
            ],
            [
                E("\"Merhaba dünya\" metnini ekrana yazan kodu yazınız.", "Console.WriteLine kullanın.", "Console.WriteLine(\"Merhaba dünya\");", "Metin çift tırnak içinde olmalı."),
                E("7 × 6 sonucunu ekrana yazan kodu yazınız.", "Hesabı parantez içine yazın.", "Console.WriteLine(7 * 6);", "Çarpma operatörü * kullanılır."),
                E("'Merhaba' yazan tek satırlık kodu yazınız.", "Console.WriteLine.", "Console.WriteLine('Merhaba');", "Satır sonu için noktalı virgül zorunludur.")
            ]),

        Topic("cs-02", "csharp-baslangic", "Değişkenler ve Veri Tipleri",
            "int, double, string, bool; değişken tanımlama ve yazdırma.",
            "Doğru veri tipini seçersin; değişkene değer atar ve birleştirerek yazdırırsın.",
            "İlk program ve Console.WriteLine.",
            "Değişken, değer saklayan isimli bir kutudur. C#'ta tip bellidir: int tam sayı, double ondalık, string metin, bool doğru/yanlış.\n\nTanımlama: int yas = 20; Atama sonrası yas = 21; yapılabilir.\n\nMetin ve sayıyı birlikte yazdırmak için $\"...{yas}...\" (string interpolation) kullanılır.\n\nDeğişken tanımlarken tipi açıkça yazmak yerine var anahtar kelimesi de kullanılabilir. var yalnızca tipi yazımdan gizler, değişkenin gerçekte bir tipi vardır. Örneğin var sonuc = 5 + 3 ifadesinde sonuc her zaman int olur. Değiştirilmesi gerekmeyen sabit değerler için const anahtar kelimesi tercih edilir.",
            "int yas = 20;\nstring ad = \"Deniz\";\ndouble ortalama = 85.5;\nbool aktif = true;\n\nConsole.WriteLine($\"{ad} {yas} yaşında, ortalaması {ortalama}\");",
            "• Değişken adı harf veya _ ile başlar.\n• string metinleri çift tırnak içinde yazılır.\n• bool değerleri true/false olur (küçük harf).\n• $ ile başlayan metinde { } içine değişken yazılır.\n• var ile tanımlanan değişkenin tipi, atanan değere göre derleyici tarafından belirlenir.",
            "• int değişkene metin atamak.\n• true yerine True yazmak.\n• Değişkeni tanımlamadan kullanmak.",
            "Ad, yaş ve şehir için değişkenler tanımlayıp tek satırda yazdıran kodu yazınız.", 2, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("20 sayısını tutmak için en uygun tip hangisidir?", "string", "int", "bool", "double", "B", "Tam sayı için int uygundur."),
                Q("bool değişkeni hangi değeri alabilir?", "1 veya 0", "true veya false", "evet veya hayır", "metin", "B", "C#'ta true/false kullanılır."),
                Q("$\"Yaşım {yas}\" ifadesindeki {yas} ne yapar?", "Yorum ekler", "Değişken değerini metne yerleştirir", "Hata verir", "Sayıyı siler", "B", "String interpolation değeri yerleştirir."),
                Q("var yas = 25; ifadesinde yas değişkeninin tipi nedir?", "string", "int", "bool", "double", "B", "25 tamsayı olduğu için tip int olur; var sadece tipi elle yazmaktan kurtarır.")
            ],
            [
                E("double tipinde bir değişken tanımlayın.", "Ondalık değer kullanın.", "double sicaklik = 23.5;", "Nokta ile ondalık yazılır."),
                E("string ad = \"Ayşe\"; değişkenini ekrana yazdırın.", "Interpolation kullanın.", "Console.WriteLine($\"Merhaba {ad}\");", "Süslü parantez içinde değişken adı."),
                E("var ile 3.5 değerini alan bir değişken tanımlayıp tipini ekrana yazdırınız.", "var anahtar kelimesi değere göre tip çıkarır, tipi görmek için tipin adını yazdırın.", "var pi = 3.5; Console.WriteLine(pi.GetType());", "pi değişkeni var ile tanımlanır ve 3.5 ondalıklı olduğu için tipi double olur; GetType metodu değişkenin tipini döndürür.")
            ]),

        Topic("cs-03", "csharp-baslangic", "Koşullar: if / else",
            "Karar verme yapıları, karşılaştırma ve mantıksal operatörler.",
            "Koşul yazarsın; else if ile çoklu durum kurarsın; yaygın hataları önlersin.",
            "Değişkenler ve bool.",
            "if anahtar kelimesi, parantez içindeki koşul doğruysa süslü parantez içindeki kodu çalıştırır.\n\nKarşılaştırma için == (eşit), != (eşit değil), <, >, <=, >= kullanılır. Atama = ile, karşılaştırma == ile yapılır.\n\nMantıksal operatörler: && (ve), || (veya), ! (değil).\n\nBir koşulda birden fazla kontrol yan yana yazılabilir. || operatörü bağlanan koşullardan herhangi biri doğruysa ifadeyi doğrudur yapar. && operatörü ise tüm koşulların doğru olmasını bekler. != operatörü ise değerlerin eşit olmadığını kontrol eder.",
            "int not = 72;\n\nif (not >= 50)\n{\n    Console.WriteLine(\"Geçti\");\n}\nelse\n{\n    Console.WriteLine(\"Kaldı\");\n}",
            "• Koşul parantez içinde yazılır, sonuna ; konmaz.\n• Süslü parantezler kod bloğunu belirler.\n• else if ile ikinci koşul denenebilir.\n• || operatörü, bağlanan koşullardan en az biri doğru olduğunda koşulu doğrudur yapar.",
            "• = ile == karışıklığı.\n• Koşulun sonuna noktalı virgül koymak.\n• 50 <= not <= 100 gibi zincir karşılaştırma (C# buna izin vermez).",
            "Notu 50'den büyükse \"Geçti\", değilse \"Kaldı\" yazan kodu yazınız.", 3, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Eşitlik karşılaştırması için hangisi kullanılır?", "=", "==", "===", "=>", "B", "Atama =, karşılaştırma ==."),
                Q("if (yas > 18 && aktif) koşulu ne zaman doğrudur?", "Biri doğruysa", "İkisi de doğruysa", "İkisi de yanlışsa", "Her zaman", "B", "&& iki koşulun da doğru olmasını ister."),
                Q("Aşağıdakilerden hangisi geçerli bir C# koşuludur?", "if (not >= 50)", "if not >= 50", "if (not >= 50);", "if (50 <= not <= 100)", "A", "Koşul parantez içinde ve noktalı virgülsüz yazılır."),
                Q("int x = 7; koşulunda if (x == 3 || x > 5) ne zaman doğrudur?", "yalnızca x 3 ise", "yalnızca x 5 ten büyükse", "x 3 ise veya x 5 ten büyükse", "hiçbir durumda", "C", "x 3 olmadığı halde 5 ten büyük olduğu için ikinci kontrol doğru olur ve koşul genel olarak doğru kabul edilir.")
            ],
            [
                E("sayı çiftse \"Çift\" yazan koşulu yazınız.", "Kalan operatörü %.", "if (sayi % 2 == 0) { Console.WriteLine(\"Çift\"); }", "Kalan 0 ise çifttir."),
                E("! aktif koşulunun anlamını yazınız.", "Mantıksal değil.", "aktif false ise doğrudur.", "! değeri tersler."),
                E("Kullanıcının yaşı 18 den büyükse veya öğrenci ise giriş izni veren koşulu yazınız.", "İki kontrol || operatörüyle bağlanır ve koşul ifadesi parantez içinde yazılır.", "if (yas > 18 || ogrenci)", "yas 18 den büyük olduğunda veya ogrenci değişkeni doğru olduğunda koşul doğru olur; || bağlacı tek başına doğru olan kontrolün yeterli olmasını sağlar.")
            ]),

        Topic("cs-04", "csharp-baslangic", "Döngüler: for ve foreach",
            "Tekrarlayan işlemler için for ve foreach döngüleri.",
            "Belirli sayıda tekrar ve koleksiyon üzerinde gezinme kodu yazarsın.",
            "Koşullar ve değişkenler.",
            "for döngüsü üç parçadan oluşur: başlangıç, koşul, artış. Koşul doğru olduğu sürece tekrar eder.\n\nforeach döngüsü bir dizinin veya listenin her elemanını tek tek verir. İndis gerekiyorsa for, elemanın kendisi gerekiyorsa foreach uygundur.\n\nDöngü içinde continue bir yinelemeyi atlar, break döngüyü tamamen bitirir.\n\nwhile döngüsü koşul doğru olduğu sürece bloğunu tekrar eder. Sayaç kontrol edilmediğinde koşul hiç değişmez ve döngü sonsuza kadar sürer. continue anahtar kelimesi kalan gövdeyi atlayıp doğrudan koşul kontrolüne döner. Sayaç artışını gövde sonuna yazmak bu tür hataları önler.",
            "for (int i = 1; i <= 3; i++)\n{\n    Console.WriteLine(i);\n}\n\nstring[] meyveler = [\"Elma\", \"Armut\"];\nforeach (string meyve in meyveler)\n{\n    Console.WriteLine(meyve);\n}",
            "• i++ → i'yi bir artırır.\n• Diziler sıfırdan indekslenir.\n• foreach ile dizi değiştirilemez; sadece okunur.\n• while döngüsü, koşul doğru kaldığı sürece gövdesini tekrar eder.",
            "• Sonsuz döngü (koşul hiç yanlış olmaz).\n• Dizi sınırlarının dışına çıkmak.\n• foreach içinde indis aramak.",
            "1'den 5'e kadar sayıları yazdıran for döngüsünü yazınız.", 4, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("for (int i = 0; i < 3; i++) döngüsü kaç kez çalışır?", "2", "3", "4", "Sonsuz", "B", "i = 0, 1, 2 değerleri için çalışır."),
                Q("foreach döngüsü ne yapar?", "Koşul test eder", "Koleksiyondaki her elemanı geziler", "Dosya siler", "Sadece sayar", "B", "Eleman eleman ilerler."),
                Q("Döngüyü tamamen bitiren anahtar kelime hangisidir?", "continue", "break", "return", "skip", "B", "break döngüden çıkar."),
                Q("int k = 3; iken while (k > 0) döngüsü ne zaman çalışır?", "k sıfır olana dek", "k sıfır olduğunda", "her koşulda", "hiç çalışmaz", "A", "Koşul k > 0 olduğu sürece gövde tekrar eder, k sıfıra indiğinde döngü biter.")
            ],
            [
                E("1'den 10'a kadar çift sayıları yazdıran for döngüsü yazınız.", "i += 2 kullanın.", "for (int i = 2; i <= 10; i += 2) { Console.WriteLine(i); }", "İkişer artış."),
                E("string[] sehirler dizisini foreach ile yazdırın.", "Eleman tipi string.", "foreach (string sehir in sehirler) { Console.WriteLine(sehir); }", "Dizi tanımı: string[] sehirler = [\"İstanbul\", \"Ankara\"];"),
                E("int k = 3; değişkeniyle ekrana 3, 2, 1 sırasıyla yazan while döngüsünü yazınız.", "Her turda sayacı bir azaltın ve koşulu sıfırdan büyük olarak tutun.", "while (k > 0) { Console.WriteLine(k); k--; }", "Koşul k > 0 olduğu sürece yazdırma devam eder, k-- ifadesi sayacı her turda bir azaltarak döngünün sonlanmasını sağlar.")
            ]),

        Topic("cs-05", "csharp-baslangic", "Metotlar ve Parametreler",
            "Tekrar kullanılabilir kod blokları, parametre ve geri dönüş değeri.",
            "Kendi metodunu yazarsın; parametre geçirir ve sonuç döndürürsün.",
            "Değişkenler, koşullar ve döngüler.",
            "Metot, adlandırılmış bir kod bloğudur. İşareti: erişim belirleyici, dönüş tipi, ad ve parantez içinde parametreler.\n\nvoid dönüş değeri olmadığını gösterir. int Topla(int a, int b) ise iki sayı alıp toplamı döndürür.\n\nMetot adı Türkçe karakter içermemeli; anlamlı ve kısa olmalıdır.\n\nBir metoda tanımlanırken parametrenin sağına değer yazılabilir, buna varsayılan değer denir. Çağrıda o parametre atlanırsa varsayılan değeri kullanılır. Varsayılan değerli parametreler, kendinden sonraki parametrelerden önce yazılamaz. Metottan geri verilen değer return anahtarı ile belirtilir.",
            "void Selamla(string ad)\n{\n    Console.WriteLine($\"Merhaba {ad}\");\n}\n\nint Topla(int a, int b)\n{\n    return a + b;\n}\n\nSelamla(\"Deniz\");\nConsole.WriteLine(Topla(4, 7));",
            "• Metot tanımından sonra çağrı yapılmalıdır.\n• return, metodun değerini geri verir.\n• Parametre sırası çağrıda önemlidir.\n• Çağrıda argüman verilmeyen parametre, tanımdaki varsayılan değerini kullanır.",
            "• void metottan değer döndürmeye çalışmak.\n• Parametreleri yanlış sırada geçirmek.\n• return sonrasına ulaşılmaz kod yazmak.",
            "İki sayının çarpımını döndüren bir metot yazınız.", 5, 30,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("void dönüş tipi ne anlama gelir?", "Metot hiç çalışmaz", "Metot değer döndürmez", "Metot hata verir", "Metot sadece sayı döndürür", "B", "void değer döndürmeyen metot demektir."),
                Q("Bir metottan değer geri vermek için hangisi kullanılır?", "give", "return", "send", "output", "B", "return anahtar kelimesi kullanılır."),
                Q("int Topla(int a, int b) metodunu çağırmak için hangisi doğrudur?", "Topla(2)", "int x = Topla(2, 3);", "Topla()", "Topla[a,b]", "B", "İki parametre gereklidir."),
                Q("int Topla(int a, int b = 5) metodu Topla(3) ile çağrılırsa sonuç nedir?", "3", "5", "8", "derleme hatası", "C", "b parametresi çağrıda verilmediği için varsayılan 5 değeri kullanılır ve 3 artı 5 eşittir 8 sonucu döner.")
            ],
            [
                E("Yaş kontrolü yapan ve bool döndüren metot yazınız.", "bool dönüş tipi.", "bool YetiskinMi(int yas) { return yas >= 18; }", "Karşılaştırma sonucu bool döner."),
                E("Selamla metodunu \"Ayşe\" ile çağırın.", "Parametre metin.", "Selamla(\"Ayşe\");", "Metin çift tırnak içinde."),
                E("İki sayıyı toplayan ve ikinci parametresi varsayılan 10 olan metodu yazıp Topla(4) çağrısının sonucunu bulunuz.", "Parametrenin sağında eşit işaretiyle varsayılan değer yazılır, eksik kalan parametre bu değeri alır.", "static int Topla(int a, int b = 10) { return a + b; } sonuc 14", "Topla(4) çağrısında b parametresi verilmediği için varsayılan 10 değeri kullanılır ve 4 artı 10 eşittir 14 sonucu döner.")
            ]),

        Topic("cs-06", "csharp-baslangic", "Diziler (Arrays)",
            "Aynı tipte birden fazla değeri tutan diziler ve indeks mantığı.",
            "Dizi tanımlarsın; indeksle elemana erişir ve diziyi gezersin.",
            "Değişkenler ve döngüler.",
            "Dizi, aynı tipte değerlerin sıralı koleksiyonudur. Tanım: int[] sayilar = [4, 8, 15];\n\nİndeksler 0'dan başlar: sayilar[0] → 4, sayilar[2] → 15. Uzunluk: sayilar.Length → 3.\n\nDizi sınırlarının dışına erişim IndexOutOfRangeException verir. Son eleman: sayilar[^1].\n\nDizinin eleman sayısını öğrenmek için Length özelliği kullanılır. Bu değer dizi oluşturulduğunda belirlenir ve program sırasında değiştirilemez. Dizilerde ilk elemanın indeksi 0 olduğu için son elemanın indeksi bir eksiğidir. Döngü sınırı genellikle Length değeri ile yazılır.",
            "int[] sayilar = [4, 8, 15];\nConsole.WriteLine(sayilar[1]);      // 8\nConsole.WriteLine(sayilar.Length);  // 3\n\nforeach (int s in sayilar)\n{\n    Console.WriteLine(s);\n}",
            "• İndeks 0'dan başlar.\n• Length eleman sayısı, son indeks Length-1'dir.\n• foreach ile gezinirken indeks gerekmez.\n• Bir dizinin eleman sayısı, Length özelliği ile öğrenilir.",
            "• sayilar[sayilar.Length] ile son elemana erişmeye çalışmak.\n• Tanımdan sonra boyut değiştirmeye çalışmak.\n• Boş dizide eleman okumak.",
            "Aşağıdaki kodun çıktısını yazınız: int[] a = [2, 4, 6]; Console.WriteLine(a[0] + a[2]);", 6, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("int[] a = [3, 6, 9]; a[1] değeri nedir?", "3", "6", "9", "Hata", "B", "İndeks 1 ikinci elemandır."),
                Q("int[] a = [1, 2]; Console.WriteLine(a[2]); ne olur?", "1", "2", "0", "IndexOutOfRangeException", "D", "Son indeks 1'dir; 2 sınır dışıdır."),
                Q("int[] a = [5, 10, 15]; Console.WriteLine(a[^1]); ne yazar?", "5", "10", "15", "Hata", "C", "^1 son elemandır: 15."),
                Q("int[] a = [4, 8, 15]; ifadesinde a.Length değeri nedir?", "2", "3", "4", "15", "B", "Dizide üç eleman olduğu için Length değeri 3 tür; bu değer elemanların indeksleriyle değil adediyle ilgilidir.")
            ],
            [
                E("3 elemanlı string dizisi tanımlayıp foreach ile yazdırınız.", "string[] kullanın.", "string[] isimler = [\"Ali\", \"Ayşe\", \"Mehmet\"]; foreach (string i in isimler) { Console.WriteLine(i); }", "foreach elemanları sırayla verir."),
                E("int[] a = [7, 3, 9]; dizisinin toplamını for döngüsüyle hesaplayınız.", "Toplam değişkeni tutun.", "int toplam = 0; for (int i = 0; i < a.Length; i++) { toplam += a[i]; }", "toplam = 19."),
                E("int[] sayilar = [9, 4, 7]; dizisindeki en büyük sayıyı bulan for döngüsünü yazınız.", "İlk elemanı en büyük kabul edip her turda daha büyük bir değerle karşılaştırın.", "int enBuyuk = sayilar[0]; for (int i = 1; i < sayilar.Length; i++) { if (sayilar[i] > enBuyuk) enBuyuk = sayilar[i]; }", "Döngü ikinci elemandan başlar, her turda güncel eleman enBuyuk değerinden büyükse güncellenir; döngü sonunda enBuyuk en büyük değeri tutar.")
            ]),

        Topic("cs-07", "csharp-baslangic", "Listeler (List<T>)",
            "Dinamik uzunluklu koleksiyonlar: ekleme, çıkarma, arama.",
            "List tanımlayıp eleman ekler/silersin; Count ile sayısını alırsın.",
            "Diziler.",
            "List<T> boyutu otomatik büyüyen koleksiyondur. Tanım: List<int> sayilar = [];\n\nTemel işlemler: Add (ekle), Remove (değerle sil), RemoveAt (indeksle sil), Contains (var mı), Count (eleman sayısı).\n\nDiziden farkı: eleman sayısı değişebilir. İndeksle erişim dizideki gibidir.\n\nListede eleman aramak için Contains, değeri silmek için Remove, sıralamak için Sort metotları kullanılır. Remove metodu indeksle değil aranan değerle çalışır. Listeye verilen sırayı koruyarak eklemek için Insert tercih edilir. Listede eleman sayısını Count özelliği verir.",
            "List<string> ogrenciler = [];\nogrenciler.Add(\"Ali\");\nogrenciler.Add(\"Ayşe\");\nConsole.WriteLine(ogrenciler.Count);      // 2\nConsole.WriteLine(ogrenciler.Contains(\"Ali\")); // True\nogrenciler.Remove(\"Ali\");",
            "• Count eleman sayısıdır (dizideki Length değil).\n• Remove değere göre siler; yoksa hiçbir şey yapmaz.\n• Contains bool döndürür.\n• Sort metodu, listedeki elemanları varsayılan olarak küçükten büyüğe sıralar.",
            "• 'list.Length' demek.\n• RemoveAt ile Remove karıştırmak.\n• Silinmiş elemanı indeksle okumaya çalışmak.",
            "Aşağıdaki kodun çıktısını yazınız: List<int> l = [1, 2, 3]; l.Remove(2); Console.WriteLine(l.Count);", 7, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Listeye eleman ekleyen metot hangisidir?", "Push", "Add", "InsertOnly", "Append", "B", "List<T>.Add kullanılır."),
                Q("List<int> l = [4, 5]; l.Count değeri nedir?", "4", "5", "2", "0", "C", "Count eleman sayısıdır: 2."),
                Q("Hangisi listeden indeksle siler?", "Remove", "Delete", "RemoveAt", "Clear", "C", "RemoveAt(indeks) indeksle siler."),
                Q("List<int> l = [3, 1, 2]; l.Sort(); çalıştıktan sonra l[0] değeri nedir?", "3", "1", "2", "hata fırlatır", "B", "Sort metodu elemanları küçükten büyüğe sıraladığı için en küçük değer 1 ilk sıraya geçer.")
            ],
            [
                E("Boş bir List<string> tanımlayıp iki şehir ekleyiniz.", "List<string> = [] kullanın.", "List<string> sehirler = []; sehirler.Add(\"Ankara\"); sehirler.Add(\"İzmir\");", "Add ile sırayla eklenir."),
                E("Listedeki tüm sayıları foreach ile yazdırınız.", "List<int> örneği.", "foreach (int s in sayilar) { Console.WriteLine(s); }", "List de foreach ile gezilir."),
                E("List<int> sayilar listesinde 5 değerinin olup olmadığını kontrol eden kodu yazınız.", "Contains metodu aranan değeri alır ve eleman varsa doğru döndürür.", "bool varMi = sayilar.Contains(5);", "Contains metodu listede aranan değeri tarar, 5 listede varsa true yoksa false değeri döndürür.")
            ]),

        Topic("cs-08", "csharp-baslangic", "String İşlemleri",
            "Metin uzunluğu, alt metin, bölme ve birleştirme işlemleri.",
            "string metotlarını kullanır; metinleri böler, arar ve biçimlendirirsin.",
            "Değişkenler ve metotlar.",
            "string değişmezdir (immutable); metotlar yeni metin döndürür.\n\nSık kullanılanlar: Length (uzunluk), ToUpper/ToLower, Substring (parça), Contains (içerir mi), Replace (değiştir), Split (böler), Trim (kırpır).\n\nBirleştirme: + veya string interpolation \"Merhaba {isim}\" biçiminde.\n\nMetin içinde arama yapmak için Contains, belirli bir parçayı değiştirmek için Replace, harf büyütmek için ToUpper kullanılır. Bu metotlar metnin kendisini değiştirmez, yeni bir metin döndürür. Dönen değeri saklamak için sonucu bir değişkene atamak gerekir. Parçalamak için Split metodu kullanılır.",
            "string ad = \"  Ayşe  \";\nstring temiz = ad.Trim();           // \"Ayşe\"\nConsole.WriteLine(temiz.Length);    // 4\nConsole.WriteLine(temiz.ToUpper()); // AYŞE\nstring[] parcalar = \"a,b,c\".Split(','); // \"a\", \"b\", \"c\"",
            "• string değişmezdir; metot sonucu yeni değişkene atamak gerekir.\n• Length Türkçe karakterlerde de karakter sayar.\n• Split ayırıcı karakter alır.\n• ToUpper metodu, metindeki küçük harfleri büyük harfe çevirerek yeni bir metin döndürür.",
            "• 'ad.ToUpper();' yazıp sonucu kullanmamak.\n• Substring sınır dışına çıkmak.\n• Boş string'de hatalı erişim.",
            "Aşağıdaki kodun çıktısını yazınız: string s = \"Merhaba\"; Console.WriteLine(s.Substring(0, 3));", 8, 20,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("\"Merhaba\".Length kaçtır?", "6", "7", "8", "Hata", "B", "7 karakter vardır."),
                Q("string s = \"Kalem\"; s.Substring(0, 2) nedir?", "Kl", "Ka", "em", "Hata", "B", "0. indeksten 2 karakter: \"Ka\"."),
                Q("\"a-b-c\".Split('-') kaç eleman döndürür?", "2", "3", "4", "1", "B", "Ayırıcı 2 kez var; 3 parça."),
                Q("Bir metnin içinde başka bir metin olup olmadığını öğrenmek için hangi metot kullanılır?", "Length", "Contains", "ToUpper", "Substring", "B", "Contains metodu aranan parçayı metinde bulursa doğru, bulamazsa yanlış değeri döndürür.")
            ],
            [
                E("Kullanıcı adındaki boşlukları kırpıp büyük harfe çeviren kodu yazınız.", "Trim + ToUpper.", "string sonuc = giris.Trim().ToUpper();", "Metotlar zincirlenebilir."),
                E("\"ali,veli,ayşe\" metnini virgülden bölüp foreach ile yazdırınız.", "Split kullanın.", "string[] parcalar = \"ali,veli,ayşe\".Split(','); foreach (string p in parcalar) { Console.WriteLine(p); }", "3 parça oluşur."),
                E("Bir metindeki ilk karakteri büyük harfe çeviren kodu yazınız.", "char.ToUpper metodu karakteri alır, metin dizisi ilk karaktere 0 indeksiyle erişir.", "char ilkHarf = char.ToUpper(metin[0]);", "metin[0] ifadesi metnin ilk karakterini verir, char.ToUpper bu karakteri büyük harfe çevirir ve sonuç ilkHarf değişkenine atanır.")
            ]),

        Topic("cs-09", "csharp-baslangic", "Sınıflar ve Nesneler",
            "Kendi veri tiplerini oluşturma: sınıf, alan, özellik ve nesne.",
            "Basit bir sınıf tanımlar; nesne yaratıp özelliklerine erişirsin.",
            "Değişkenler ve metotlar.",
            "Sınıf, veri ve davranışı birleştiren şablondur. class Ogrenci { public string Ad; public int Not; }\n\nNesne, sınıftan üretilen örnektir: Ogrenci o1 = new Ogrenci(); o1.Ad = \"Ali\";\n\nÖzellikler (property) kontrollü erişim sağlar: public string Ad { get; set; }. Constructor nesne kurulurken çalışır.\n\nBir sınıfın üyeleri varsayılan olarak dışarıdan değiştirilemez. private anahtar kelimesi üyeye yalnızca tanımlandığı sınıfın içinde erişilmesini sağlar. public anahtar kelimesi ise herkesin erişmesine izin verir. Dışarıdan değer okuyup yazmak için genellikle public özellikler tercih edilir.",
            "class Ogrenci\n{\n    public string Ad { get; set; }\n    public int Not { get; set; }\n}\n\nOgrenci o1 = new Ogrenci { Ad = \"Ali\", Not = 85 };\nConsole.WriteLine(o1.Ad);",
            "• class ile tanımlanır, new ile nesne üretilir.\n• public alan/özellik dışarıdan erişilebilir.\n• Nesne başına ayrı veri saklanır.\n• private bir üye, yalnızca tanımlandığı sınıfın içinden okunabilir ve değiştirilebilir.",
            "• Nesne yaratmadan sınıf üyelerini kullanmaya çalışmak.\n• 'new' yazmayı unutmak.\n• Özellik ile alan farkını karıştırmak.",
            "Kod parçasındaki hatayı bulunuz: class Kitap { public string Ad; } Console.WriteLine(k.Ad);", 9, 30,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Nesne üretmek için hangi anahtar kelime kullanılır?", "class", "new", "this", "object", "B", "new ile nesne kurulur."),
                Q("public string Ad { get; set; } yapısına ne denir?", "Alan (field)", "Özellik (property)", "Metot", "Constructor", "B", "get/set bloklu özelliktir."),
                Q("Constructor ne zaman çalışır?", "Program kapanınca", "Nesne üretilirken", "Her metot çağrısında", "Hata olunca", "B", "new çağrısıyla çalışır."),
                Q("private int yas; üyesine nereden erişilebilir?", "her yerden", "yalnızca sınıfın içinden", "yalnızca miras alan sınıftan", "hiçbir yerden", "B", "private erişim belirleyicisi üyeye yalnızca tanımlandığı sınıfın içinden ulaşılmasını sağlar.")
            ],
            [
                E("Araba sınıfını Marka ve Yil özellikleriyle tanımlayıp nesne üretiniz.", "class + property.", "class Araba { public string Marka { get; set; } public int Yil { get; set; } } Araba a = new Araba { Marka = \"Togg\", Yil = 2024 };", "Nesne kurucu sözdizimi özellikleri doldurur."),
                E("Öğrenci sınıfından iki nesne üretip adlarını yazdırınız.", "Her nesne ayrıdır.", "Ogrenci o1 = new() { Ad = \"Ali\" }; Ogrenci o2 = new() { Ad = \"Ayşe\" }; Console.WriteLine(o1.Ad + \" \" + o2.Ad);", "İki ayrı nesne, iki ayrı veri."),
                E("Ogrenci sınıfında private olan ad üyesine dışarıdan okuyup yazmak için public bir özellik tanımlayınız.", "get ve set erişimcileri olan bir özellik yazın, gövdede private üyeyi kullanın.", "public string Ad { get { return ad; } set { ad = value; } }", "Özellik hem okuma hem yazma izni verdiği için get ve set blokları birlikte yazılır, set içinde value anahtar kelimesi dışarıdan gelen değeri temsil eder.")
            ]),

        Topic("cs-10", "csharp-baslangic", "İstisnalar: try / catch",
            "Hataları güvenli yönetme: try, catch, finally ve yaygın istisna türleri.",
            "Hata üretebilecek kodu try/catch ile sarar; kullanıcıya anlamlı mesaj verirsin.",
            "Koşullar ve metotlar.",
            "Çalışma anında hata istisna (exception) fırlatır. try bloğu korunacak kodu, catch bloğu hatayı yakalar.\n\nSık türler: FormatException (sayıya çevrilemeyen metin), IndexOutOfRangeException (sınır dışı), DivideByZeroException (tamsayıda sıfıra bölme), NullReferenceException (boş nesneye erişim).\n\nfinally her durumda çalışır.\n\nProgram kendi hata koşullarını da istisna fırlatarak bildirebilir. throw anahtar kelimesi belirtilen hata nesnesini oluşturur ve yürütülmeyi doğrudan catch bloğuna taşır. Fırlatılan hatayı çağıran taraf yakalamazsa program durur. Hata türüne göre ayrı catch blokları yazılabilir.",
            "try\n{\n    int sayi = int.Parse(giris);\n    Console.WriteLine(10 / sayi);\n}\ncatch (FormatException)\n{\n    Console.WriteLine(\"Geçerli sayı girin.\");\n}\ncatch (DivideByZeroException)\n{\n    Console.WriteLine(\"Sıfıra bölme olmaz.\");\n}\nfinally\n{\n    Console.WriteLine(\"Bitti.\");\n}",
            "• Catch blokları özel türden genele sıralanır.\n• Hata mesajını kullanıcıya açıkça göster; sessizce yutma.\n• finally hata olsa da olmasa da çalışır.\n• throw anahtar kelimesi, belirtilen istisnayı oluşturur ve yürütülmeyi en yakın catch bloğuna taşır.",
            "• Boş catch (hatayı yutmak).\n• int.Parse'da FormatException beklememek.\n• catch(Exception) ile her hatayı tek tip geçiştirmek.",
            "int.Parse(\"abc\") hangi istisnayı fırlatır?", 10, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("int.Parse(\"abc\") ne fırlatır?", "NullReferenceException", "FormatException", "IndexOutOfRangeException", "DivideByZeroException", "B", "Metin sayıya çevrilemez: FormatException."),
                Q("try bloğunda hata olursa ne olur?", "Program kapanır", "catch bloğu çalışır", "finally çalışmaz", "Kod yeniden çalışır", "B", "Uygun catch bloğu çalışır."),
                Q("finally bloğu ne zaman çalışır?", "Sadece hata olursa", "Sadece hata olmazsa", "Her durumda", "Hiçbir zaman", "C", "finally her durumda çalışır."),
                Q("Geçersiz bir değer geldiğinde hatayı hangi anahtar kelimeyle fırlatırız?", "catch", "throw", "finally", "using", "B", "throw yeni bir istisna nesnesi oluşturur ve akışı en yakın catch bloğuna taşır.")
            ],
            [
                E("Kullanıcı girdisini int'e çeviren ve FormatException'ı yakalayan kod yazınız.", "try + int.Parse.", "try { int sayi = int.Parse(giris); } catch (FormatException) { Console.WriteLine(\"Sayı girin.\"); }", "Kullanıcıya anlamlı mesaj verilir."),
                E("Bölme işleminde sıfıra bölmeyi yakalayan kod yazınız.", "DivideByZeroException.", "try { Console.WriteLine(a / b); } catch (DivideByZeroException) { Console.WriteLine(\"b sıfır olamaz.\"); }", "Tamsayı bölmesinde sıfır hata verir."),
                E("Yaşı negatif bir değerse hata fırlatan kontrol bloğunu yazınız.", "Koşulu if ile yazın, hata oluşturmak için throw ve new anahtar kelimelerini birlikte kullanın.", "if (yas < 0) throw new ArgumentException();", "Yaş değeri önce kontrol edilir, koşul doğruysa throw yeni bir hata nesnesi oluşturur ve metotun çalışmasını durdurur.")
            ]),

        Topic("cs-11", "csharp-baslangic", "Kod Okuma ve Hata Bulma",
            "Başkasının kodunu okuma, çıktıyı tahmin etme ve mantık hatasını bulma.",
            "Kısa kod parçasının çıktısını önceden tahmin eder; mantık hatasını bulursun.",
            "Değişkenler, koşullar, döngüler.",
            "Kodu okurken sırayı takip et: 1) Değişkenlerin başlangıç değeri, 2) Satır satır yürütme, 3) Döngüde her yinelemede değer değişimi, 4) Koşulların hangi dallara girdiği.\n\nYaygın mantık hataları: = ile == karışıklığı, döngü sınırı (<= mı < mi), değişkeni yanlış yerde güncelleme.\n\nDöngü gövdesinde sayaç değiştirilmediğinde koşul her turda aynı kalır ve döngü hiç bitmez. Sonsuz döngü, programın o kısmının donmasına neden olur. Üçüncü bölüm boş bırakıldıysa artış işlemini gövde sonuna yazmak gerekir. Koşul sınırının da istenen sayıya kadar olup olmadığını kontrol etmek önemlidir.",
            "int toplam = 0;\nfor (int i = 1; i <= 3; i++)\n{\n    toplam += i;\n}\nConsole.WriteLine(toplam); // 6 (1+2+3)\n\n// Hatalı: i < 3 yazsaydı toplam 3 olurdu.",
            "• Kodu zihinde satır satır çalıştır.\n• Döngü değişkenini her adımda yeniden yaz.\n• = atama, == karşılaştırmadır.\n• Döngüde sayaç güncellenmediğinde koşul değişmez ve döngü sonsuza kadar çalışır.",
            "• Döngünün son değerini unutmak.\n• Koşulun sınırını (eşitlik) atlamak.\n• Değişkenin eski değeriyle hesap yapmak.",
            "Aşağıdaki kodun çıktısını yazınız: int x = 5; x = x + 2; x = x * 2; Console.WriteLine(x);", 11, 25,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("int x = 3; x += 4; x değeri nedir?", "3", "4", "7", "12", "C", "+= 4, x'i 4 artırır: 7."),
                Q("for (int i = 0; i < 4; i++) kaç kez çalışır?", "3", "4", "5", "Sonsuz", "B", "i = 0, 1, 2, 3 → 4 kez."),
                Q("if (x = 5) yazımındaki hata nedir?", "Parantez eksik", "= yerine == olmalı", "if geri döner", "Noktalı virgül", "B", "Atama == karşılaştırma değildir."),
                Q("int toplam = 0; foreach (int s in [2, 3]) toplam += s; sonrası toplam?", "2", "3", "5", "6", "C", "2+3 = 5."),
                Q("for (int i = 0; i < 3;) { Console.WriteLine(i); } döngüsü için hangisi doğrudur?", "üç kez çalışır", "sonsuz döngüye girer", "hiç çalışmaz", "derleme hatası verir", "B", "Üçüncü bölüm boş bırakıldığı için i hiç artmaz, koşul her turda doğru kalır ve döngü sonsuza kadar devam eder.")
            ],
            [
                E("1'den 100'e kadar sayıların toplamını hesaplayan kod yazınız.", "Döngü sınırına dikkat.", "int toplam = 0; for (int i = 1; i <= 100; i++) { toplam += i; } Console.WriteLine(toplam);", "Sonuç 5050."),
                E("Hatayı bulunuz ve düzeltiniz: for (int i = 1; i < 5; i++) { Console.WriteLine(i); } — 1'den 5'e kadar yazdırmak isteniyor.", "Sınır operatörü.", "for (int i = 1; i <= 5; i++) { Console.WriteLine(i); }", "< yerine <= kullanılmalı."),
                E("for (int i = 0; i < 5;) yazımındaki hatayı bulup düzeltiniz.", "Döngüde i değişkeni hiç artmıyor, artırma işlemini üçüncü bölüme ekleyin.", "for (int i = 0; i < 5; i++)", "Üçüncü bölüm boş bırakıldığı için i hiç artmaz ve koşul hep doğru kalır; i++ eklenerek döngünün beş kez çalışması sağlanır.")
            ]),

        Topic("cs-12", "csharp-baslangic", "Mini Proje: Hesap Makinesi",
            "Öğrendiğin her şeyi birleştir: kullanıcıdan girdi al, doğrula, işlem yap, sonucu göster.",
            "Konsolda çalışan dört işlemli bir hesap makinesini parça parça kurarsın.",
            "Değişkenler, koşullar, döngüler, metotlar, try/catch.",
            "Projeyi adımlarla kur: 1) Kullanıcıdan iki sayı al (double.Parse + try/catch), 2) İşlem seç (+, -, *, /), 3) switch ile doğru işlemi uygula, 4) Bölmede sıfır kontrolü yap, 5) Sonucu yaz, 6) Kullanıcı 'çık' yazana kadar döngüde devam et.\n\nHer adımı ayrı metot yap: SayiAl(), Hesapla(); Main içinde döngü.\n\nHesap makinesinde kullanıcıya seçenek sunulur ve seçim bir değişkende tutulur. Seçime göre işlem belirlemek için switch ifadesi okunaklı bir çözüm sağlar. Geçersiz bir seçim gelirse varsayılan durum kullanıcıya uyarı gösterip seçimi tekrar sorar. Her işlem için ayrı bir metot yazmak kodu düzenli tutar.",
            "static double Hesapla(double a, double b, string islem)\n{\n    return islem switch\n    {\n        \"+\" => a + b,\n        \"-\" => a - b,\n        \"*\" => a * b,\n        \"/\" => b == 0 ? 0 : a / b,\n        _ => 0\n    };\n}",
            "• Girdiyi her zaman doğrula (try/catch).\n• Sıfıra bölmeyi kontrol et.\n• Tek büyük kod yerine küçük metotlar yaz.\n• switch ifadesi, bir değişkenin farklı değerlerine göre ayrı ayrı bloklar çalıştırılmasına izin verir.",
            "• Girdi doğrulamayı atlamak.\n• Tüm mantığı Main'e yığmak.\n• Sonucu hiç göstermemek.",
            "Proje adımı: kullanıcıdan iki sayı alıp toplamını yazan kodu yazınız.", 12, 40,
            ["ms-learn-csharp", "ms-docs-csharp"],
            [
                Q("Hesap makinesinde kullanıcı girdisini hangi kontrolle almalı?", "Direkt int.Parse", "try/catch ile", "if ile", "while ile", "B", "FormatException yakalanmalı."),
                Q("Bölme işleminde hangi durum kontrol edilmeli?", "Sayının büyüklüğü", "Bölenin sıfır olması", "Sonucun negatifi", "Hiçbiri", "B", "Sıfıra bölme hatası verir."),
                Q("Programın sürekli çalışması için ne kullanılır?", "if", "for", "while döngüsü", "switch", "C", "Kullanıcı çıkana kadar while uygundur."),
                Q("Kullanıcının seçimine göre işlem ayırmak için en uygun yapı hangisidir?", "for döngüsü", "switch ifadesi", "dizi tanımı", "try bloğu", "B", "switch ifadesi bir değişkenin farklı değerlerini tek tek kontrol edip uygun bloğu çalıştırdığı için seçim menüleri için uygundur.")
            ],
            [
                E("İki sayının ortalamasını döndüren metot yazınız.", "(a + b) / 2.", "double Ortalama(double a, double b) { return (a + b) / 2; }", "Metot + dönüş tipi bilgisi kullanılır."),
                E("Kullanıcı 'çık' yazana kadar sayı soran döngü iskeletini yazınız.", "while + break.", "while (true) { string g = Console.ReadLine(); if (g == \"çık\") break; }", "Kullanıcı çıkışı kontrol edebilir."),
                E("Kullanıcının 1 ile 4 arasındaki seçimine göre dört işlemi ayıran switch iskeletini yazınız.", "Seçim değişkenini switch ile karşılaştırın, her durumda break ile kapatın.", "switch (secim) { case 1: topla(); break; case 2: cikar(); break; case 3: carpan(); break; case 4: bol(); break; }", "Her case kendi bloğunu çalıştırır ve break ile switchten çıkar, varsayılan durumda geçersiz bir seçim için uyarı verilip yeniden sorulur.")
            ]),

        // ---------------- TYT TÜRKÇE ----------------
        Topic("tyt-tr-01", "tyt-turkce", "Sözcükte Anlam",
            "Gerçek, mecaz, terim anlam; eş/zıt anlam ve deyimler.",
            "Bağlama göre sözcüğün kazandığı anlamı ayırt edersin; deyim ve kalıp ifadeleri doğru yorumlarsın.",
            "Temel okuma anlama.",
            "Bir sözcüğün tek başına anlamı değil, cümle içindeki görevi belirleyicidir. Akla ilk gelen sözlük anlamı gerçek, somut anlamdan uzaklaşıp yeni bir anlam kazanması mecaz, bilim/sanat dalına özgü kullanımı ise terim anlamdır.\n\nSözcükte anlam üç düzeyde incelenir: gerçek anlam (sözlükteki ilk anlam), mecaz anlam (bağlamda yeni anlam: kalbi kırık) ve terim anlam (bilim dalındaki özel anlam: kök, matematikte sayı tabanı). Ayrıca eş anlamlı (cetvel = pergel), zıt anlamlı (çıplak = giyimli) sözcükler ve deyim gibi kalıplar bulunur. Sözcüğün anlamı yalnızca sözlükten değil, cümleden ve kültürel birikimden çıkarılır; tek başına sözlük anlamı her zaman yetmez.",
            "Örnek: 'Soğuk su' gerçek, 'Soğuk bakış' mecaz anlamdır. 'Üçgenin iç açısı' cümlesindeki 'açı' terim anlamlıdır.",
            "• Önce cümlenin tamamını oku, tek kelimeye odaklanma.\n• Somutlaşma/soyutlaşma bağlama göre değişir.\n• Mecaz anlam, bağlam olmadan tanınmaz; sözcüğü cümleden ayırıp yorumlamak yanıltıcıdır.",
            "• Sözcüğü cümleden bağımsız değerlendirmek.\n• Mecaz ile yan anlamı karıştırmak.",
            "'Ağır' sözcüğünü bir cümlede gerçek, bir cümlede mecaz anlamda kullanınız.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Bu ağır sözleri hak etmedim' cümlesinde 'ağır' hangi anlamdadır?", "Gerçek", "Mecaz", "Terim", "Eş sesli", "B", "Kırıcı, incitici anlamıyla mecazdır."),
                Q("'Şiirde redif ve uyak kullanılmış' cümlesindeki altı çizili terimler hangi alana aittir?", "Fizik", "Edebiyat", "Matematik", "Coğrafya", "B", "Redif ve uyak edebiyat terimleridir."),
                Q("Hangi cümlede 'açık' sözcüğü mecaz anlamlıdır?", "Pencere açık kaldı", "Açık mavi gömlek giydi", "Açık sözlü bir insandır", "Mağaza saat dokuzda açık", "C", "Dürüst, içten anlamıyla mecazdır."),
                Q("Hangisinde 'kök' sözcüğü terim anlamımda kullanılmıştır?", "Ağacın kökü kazıldı.", "Sayının kökü 3'tür.", "Kök hücreler araştırılıyor.", "Sarayı kökten yıktılar.", "B", "Matematikte kök, sayının tabanı demektir; diğerleri gerçek veya mecaz anlamdadır.")
            ],
            [
                E("'Kırmak' fiili için bir mecaz anlamlı cümle yazınız.", "Duygusal etki düşünün.", "Arkadaşının kalbini kırdı.", "Fiziksel değil duygusal incitme mecazdır."),
                E("Terim anlamlı bir Türkçe cümlesi yazınız.", "Bir bilim/sanat terimi seçin.", "Cümlenin yüklemi sonda yer alır.", "Yüklem dilbilgisi terimidir."),
                E("'Kalbi kırık' ifadesindeki anlam türünü açıklayınız.", "Gerçek mi mecaz mı?", "Mecaz anlam: duygusal üzüntü anlatılır, fiziksel kırılma değildir.", "Bağlam, mecazın anlamını belirler.")
            ]),

        Topic("tyt-tr-02", "tyt-turkce", "Cümlede Anlam",
            "Neden-sonuç, amaç-sonuç, koşul, öznel-nesnel yargı ve cümle tamamlama.",
            "İki yargı arasındaki mantık bağını kurarsın; öznel ve nesnel anlatımı ayırırsın.",
            "Sözcükte anlam.",
            "Neden-sonuç cümlelerinde eylem gerçekleşmiştir ve sebebi bellidir ('yağmur yağdığı için ıslandık'). Amaç-sonuçta ise hedef henüz kesinleşmemiştir ('başarmak için çok çalıştı'). Kanıtlanabilen yargılar nesnel, kişisel beğeni/yorum içerenler özneldir.\n\nCümlede anlam, sözcüklerin tek başına taşıdıkları anlamın cümle içindeki yere ve kurulan ilişkiye göre değişmesidir. Bir cümledeki bağlaç ve yapıya bakılarak cümleler arasındaki amaç, neden, koşul ve zıtlık ilişkileri ayırt edilir. Koşul ilişkisinde sonuç ancak belirtilen durum gerçekleştiğinde ortaya çıkar. Zıtlık bağlacı ise iki yargı arasındaki karşıtlığı gösterir.",
            "Örnek: 'Roman 320 sayfadır' nesnel; 'Roman çok sürükleyicidir' özneldir.",
            "• Amaç cümlesinde '-mek için / diye' testini uygula.\n• Koşul cümlesinde '-se/-sa' veya 'yeter ki' bağlacını ara.\n• Amaç, neden, koşul ve zıtlık ilişkilerini bağlacın taşıdığı anlama göre ayır.",
            "• Neden-sonuç ile amaç-sonuç cümlelerini karıştırmak.\n• Kişisel değerlendirme içeren sıfatları nesnel sanmak.",
            "Bir amaç-sonuç, bir de neden-sonuç cümlesi kurunuz.", 2, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Sınavı kazanmak amacıyla düzenli çalıştı' cümlesinde hangi anlam ilişkisi vardır?", "Neden-sonuç", "Amaç-sonuç", "Koşul", "Karşılaştırma", "B", "Kazanmak henüz gerçekleşmemiş bir hedeftir."),
                Q("Hangisi nesnel bir yargıdır?", "Film yılın en iyi yapımıydı", "Yazar bu eserde sade bir dil kullanmış", "Türkiye'nin başkenti Ankara'dır", "Müzik insana huzur verir", "C", "Herkesçe doğrulanabilen olgudur."),
                Q("'Düzenli tekrar yaparsan kalıcılık artar' cümlesi hangi ilişkiyi kurar?", "Koşul-sonuç", "Abartma", "Benzetme", "Varsayım", "A", "'-sa' koşul eki sonuçla bağ kurar."),
                Q("Aşağıdakilerden hangisinde koşul ilişkisi kurulmuştur?", "Yağmur yağarsa maç ertelenir", "Sınavı kazandığı için çok mutlu oldu", "Hem şarkı söyledi hem dans etti", "Ne yazık ki gelemiyorum", "A", "Yağmur yağarsa ifadesi bir koşul bildirir, maçın ertelenmesi ise bu koşulun sonucudur; diğer şıklarda sırasıyla neden, birliktelik ve üzüntü bildirilir.")
            ],
            [
                E("'Hava soğuduğu için mont giydim' cümlesinin türünü yazınız.", "Sebep gerçekleşmiş mi?", "Neden-sonuç", "Havanın soğuması gerçekleşmiş bir nedendir."),
                E("Öznel bir cümleyi nesnel hâle çeviriniz.", "Yorum yerine ölçülebilir bilgi koyun.", "Kitap 240 sayfadan oluşuyor.", "Sayfa sayısı kanıtlanabilir."),
                E("Koşul anlamı taşıyan bir cümle yazınız.", "Eğer sözcüğünü ya da -sak eki gibi araçları kullanarak durum ile sonucu birleştirmeyi deneyiniz.", "Eğer derslere düzenli çalışırsak sınavı rahatça kazanırız.", "Eğer derslere düzenli çalışırsak kısmı koşulu, sınavı rahatça kazanırız kısmı ise koşul gerçekleştiğinde ortaya çıkacak sonucu bildirir.")
            ]),

        Topic("tyt-tr-03", "tyt-turkce", "Paragrafta Ana Düşünce ve Yapı",
            "Konu, ana düşünce, yardımcı düşünceler ve paragraf akışı.",
            "Paragrafın temel mesajını tek cümlede özetlersin; akışı bozan cümleyi bulursun.",
            "Cümlede anlam.",
            "Paragrafta 'yazar neyden söz ediyor?' sorusu konuyu, 'yazarın asıl vermek istediği mesaj nedir?' sorusu ana düşünceyi verir. Giriş cümlesi kendinden önceki cümleye bağlı bağlaçlarla ('bu nedenle', 'oysa') başlamaz.\n\nParagraf, ana düşünceyi destekleyen giriş, gelişme ve sonuç bölümlerinden oluşur. Giriş bölümü okuyucuyu konuya hazırlar, gelişme bölümü ana düşünceyi örnek ve kanıtlarla genişletir, sonuç ise yargıyı toparlar. Konu paragrafın üzerinde durduğu alan, ana düşünce ise bu alan hakkında ortaya konulan hükümdür. Yardımcı düşünceler her zaman ana düşünceye hizmet eder.",
            "Örnek: Başta genel yargı, ortada örnekler, sonda 'kısacası / sonuç olarak' ile özetlenen cümle genelde ana düşüncedir.",
            "• Önce soru kökünü, sonra paragrafı oku.\n• 'Değinilmemiştir' sorularında şıkları metinden ele.\n• Bir cümleyi gelişme cümlesi yapan, ana düşünceyi örnek ve kanıtla genişletip genişletmediğidir.",
            "• Metinde olmayan kendi yorumunu doğru şık sanmak.\n• Yardımcı düşünceyi ana düşünce sanmak.",
            "Kısa bir paragraf okuyup 1 cümlelik ana düşüncesini çıkarınız.", 3, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisi bir paragrafın giriş cümlesi olamaz?", "Kitap okumak zihni geliştirir.", "Bu yüzden her gün düzenli okumalıyız.", "İnsanlık tarihi boyunca iletişim gelişmiştir.", "Dil, kültürün en önemli taşıyıcısıdır.", "B", "'Bu yüzden' ifadesi önceki bir yargıya gönderme yapar."),
                Q("Paragrafta ana düşünceyi bulmak için hangi soru sorulur?", "Kim yazmış?", "Yazarın asıl vurgulamak istediği mesaj nedir?", "Kaç sözcük var?", "Metin kaç yılında yazılmış?", "B", "Ana düşünce yazarın okura iletmek istediği temel fikirdir."),
                Q("'Değinilmemiştir' tipi sorularda en güvenli strateji nedir?", "Sadece ilk cümleyi okumak", "Metindeki bilgileri seçeneklerle tek tek eşleştirmek", "En uzun şıkkı seçmek", "Tahmin etmek", "B", "Olumsuz soru köklerinde eleme yöntemi hatayı önler."),
                Q("Gelişme cümlesinin başlıca işlevi nedir?", "Ana düşünceyi örnek ve kanıtlarla desteklemek", "Paragrafı konu cümlesiyle başlatmak", "Okuyucuya ana duyguyu hissettirmek", "Metni sonuç cümlesiyle bitirmek", "A", "Gelişme bölümü ana düşünceyi örnek, açıklama ve kanıtlarla genişletir; diğer şıklar sırasıyla giriş, duygu ve sonuç bölümünün işlevleridir.")
            ],
            [
                E("Paragrafın konusunu ve ana düşüncesini ayıran farkı yazınız.", "Soru kalıbını düşünün.", "Konu 'ne anlatılıyor?', ana düşünce 'ne mesaj veriliyor?' sorusunun yanıtıdır.", "Konu dar, ana düşünce yargı bildirir."),
                E("Akışı bozan cümleyi nasıl tespit edersin?", "Konu bütünlüğü ve zamir/bağlaç takibi.", "Aynı konudan kopan veya önceki/sonraki cümleyle bağ kurmayan cümle elenir.", "Bağlantısız cümle akışı bozar."),
                E("Ana düşünceyi destekleyen iki yardımcı düşünce cümlesi yazınız.", "Önce ana düşünceyi belirleyip her cümlenin onu nasıl desteklediğini düşününüz.", "Düzenli çalışmak başarıyı artırır çünkü bilgi kalıcı olur, ayrıca tekrar yapmak eksikleri görmenizi sağlar.", "İlk cümle kalıcılık yönünden, ikinci cümle ise eksikleri görme yönünden aynı ana düşünceyi farklı kanıtlarla destekler.")
            ]),

        Topic("tyt-tr-04", "tyt-turkce", "Yazım Kuralları ve Noktalama",
            "Büyük harfler, de/ki/mi yazımı, sayıların yazımı ve temel noktalama.",
            "Bağlaç ile ek olan de/ki'yi ayırırsın; virgül ve noktalı virgülü doğru kullanırsın.",
            "Cümlede anlam.",
            "Bağlaç olan 'de/da' cümleden çıkarıldığında anlam bozulmaz ve ayrı yazılır; bulunma eki '-de/-da' bitişik yazılır. Soru eki 'mi' her zaman ayrı yazılır. Özel adlar büyük harfle başlar.\n\nYazım kuralları sözcüklerin doğru biçimde yazılmasını, noktalama ise anlamın anlaşılır olmasını sağlar. Ünlü düşmesi görülen sözcükler, düşen ünlünün yerine yan çizgi alarak yazılır. İki nokta sıralanan ögelerden ya da açıklanacak bir bilgiden önce kullanılır. Virgül ise eş görevli ögeleri ve cümleleri ayırmak için gereklidir.",
            "Örnek: 'Sen de gel' (bağlaç, ayrı) vs 'Evde kimse yok' (ek, bitişik). 'Geliyor musun?' (ayrı).",
            "• '-ki'ye '-ler' eki getir: anlamlıysa bitişik ('evdekiler'), anlamsızsa ayrı bağlaç ('duydum ki').\n• Özne ile yüklem arasına gereksiz noktalama konmaz; sıralı cümlede virgül kullanılır.\n• Ünlü düşmesi olan sözcüğü yan çizgiyle, sıralanan ögelerden önceki işareti iki nokta ile yaz.",
            "• Bağlaç 'de'yi '-te/-ta' şeklinde sertleştirmek.\n• Tırnak içindeki cümlenin sonuna nokta koymamak.",
            "'ki' ve 'de' için birer bitişik, birer ayrı örnek yazınız.", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Hangi cümlede 'de/da'nın yazımı yanlıştır?", "Sende bizimle gel.", "Masada iki kitap var.", "Ben de aynı fikirdeyim.", "Yarın okulda tören var.", "A", "Bağlaç olan 'de' ayrı yazılmalıdır: 'Sen de'."),
                Q("Hangisinde 'ki' bitişik yazılmalıdır?", "Bil ki çalışmadan olmaz", "Dışarıdaki sesler kesildi", "Öyle yoruldum ki uyudum", "Madem ki geldin otur", "B", "'Dışarıdakiler' anlamlı olduğu için sıfat yapan -ki bitişiktir."),
                Q("Soru eki 'mi' ile ilgili hangisi doğrudur?", "Sözcüğe bitişik yazılır", "Kendisinden önceki sözcükten ayrı, sonraki ekle bitişik yazılır", "Yalnızca cümle sonunda bulunur", "Hiçbir zaman çekim eki almaz", "B", "Örn. 'Okuyor musun?' şeklinde yazılır."),
                Q("Aşağıdakilerden hangisi ünlü düşmesi nedeniyle yan çizgi almış sözcüktür?", "Kâtip", "Okul", "Güzel", "Kalem", "A", "Kaletipi sözcüğünün zamanla kâtip biçimine dönüşmesinde ünlülerden biri düşmüştür, bu yüzden yan çizgi kullanılmıştır; diğer şıklarda ünlü düşmesi yoktur.")
            ],
            [
                E("'Geldi mi?' ifadesi neden ayrı yazılır?", "Soru eki kuralı.", "Soru eki mi/mı/mu/mü her zaman kendinden önceki kelimeden ayrı yazılır.", "Ek olmasına rağmen ayrı yazım kuralına tabidir."),
                E("'Bende kalem var' ile 'Ben de geldim' farkını açıklayınız.", "Cümleden çıkararak test edin.", "İlkinde bulunma eki (bitişik), ikincisinde bağlaç (ayrı).", "Çıkarınca ilk cümle bozulur."),
                E("Sıralanan ögelerden sonra iki nokta kullanılacak bir cümle kendiniz yazınız.", "Alışveriş listesi ya da günün programı gibi sıralanabilir bir bilgi seçiniz.", "Yarın matematik, Türkçe ve fen dersleri var: sabah sınav, öğlen etüt, akşam tekrar.", "Sıralanan derslerden sonra iki nokta konur, iki noktadan sonra gelen günün programı açıklanmış olur.")
            ]),

        Topic("tyt-tr-05", "tyt-turkce", "Ses Bilgisi",
            "Ünsüz yumuşaması, ünsüz benzeşmesi, ünlülerin ünsüzleri etkisi ve ses olayları.",
            "Kelime köklerindeki ses olaylarını tanırsın; yazımda doğru kalıbı seçersin.",
            "Yazım Kuralları ve Noktalama.",
            "Türkçe'de ünsüzler sert (f, s, t, k, ç, ş, h, p) ve yumuşak (c, d, g, ğ, l, m, n, r, v, y, z) olarak ikiye ayrılır. Sert ünsüzlerden sonra gelen sert ünsüz, ünsüz benzeşmesiyle değişir: 'kitap+çı' → 'kitapçı'.\n\nÜnsüz yumuşaması: sert ünsüzden sonra yumuşak ünsüz gelir; k, ç, p, t ünsüzleri g, c, b, d olur: 'ek+ler' → 'ekler' ama 'uç+lar' → 'uçlar' değil, 'uçmak' kökünde k yumuşamaz; 'köpük+çü' → 'köpükcü' değil 'köpükcü' yazılır çünkü p zaten serttir. Temel kural: yumuşak ünsüzden sonra sert ünsüz gelmez.\n\nÜnlü uyumu: Türkçede ünlü sesler kalın (a, ı, o, u) ve ince (e, i, ö, ü) olarak ikiye ayrılır. Ekler köke uyum sağlar: 'yaz+mak' (kalın), 'göz+lemek' (ince).\n\nSes bilgisi, sözcüklerin oluşumunda ve eklenmesinde seslerin uğradığı değişiklikleri inceler. Ünlü kaynaşmasında yan yana gelen iki ünlü tek bir ünlü gibi söylenerek sözcük yeniden şekillenir. Ses türemesi ise sözcüğe yeni bir ünlü eklenerek onun Türkçeye tam uyarlanmasıdır. Bu ses olaylarını bilen öğrenci hem doğru telaffuzu hem de doğru yazımı kolayca çözer.",
            "Örnek 1: 'uçak' → 'uçakçı' (k → ç benzeşmesi).\nÖrnek 2: 'göz+ük' → 'gözlük' (s → l yumuşaması).\nÖrnek 3: 'yaz+mak' ünlü uyumu: a ı ile uyumlu.",
            "• Sert ünsüzden sonra yumuşak ünsüz gelmez (k → ğ olmaz: 'kitap' → 'kitaplık' değil).\n• Ünsüz benzeşmesi yalnızca eklerde olur, kökte olmaz.\n• Ünlü uyumunda kalın eki ince köke getiremezsin.\n• İki ünlünün birleştiği kaynaşma ile sözcüğe ünlü eklenen türemeyi örnekleriyle ayır.",
            "• 'uçak' kelimesinin kökündeki k'yi eklerken yumuşatmak.\n• 'gözlük' yazarken sert-sert çakışmasını göz ardı etmek.\n• Ses olayını yazımda değil, telaffuzda sanmak.",
            "'kitapçı' ve 'gözlük' kelimelerindeki ses olaylarını açıklayınız.", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisinde ünsüz benzeşmesi vardır?", "yaz+lık", "kitap+çı", "göz+lük", "araba+lar", "B", "p + ç → kitapçı (sert ünsüz benzeşmesi)."),
                Q("'Gözlük' kelimesinde hangi ses olayı vardır?", "Ünsüz benzeşmesi", "Ünsüz yumuşaması", "Ünlü düşmesi", "Ses eksilmesi", "B", "s → l: gözlük (yumuşama)."),
                Q("Hangi ekleme ünlü uyumuna aykırıdır?", "yaz+mak", "göz+lemek", "ev+de", "kapı+ya", "C", "'ev' kalın ünlülü, '-de' ince ünlülü ek olup uymaz; 'evde' yazılırken e uyumu bozulmaz ama kural olarak '-da' beklenir — en aykırısı budur."),
                Q("Aşağıdakilerden hangisi ünlü kaynaşması sonucu oluşmuştur?", "kahvaltı", "hastane", "fikir", "kitap", "A", "Kahve altı sözcüklerinin birleşmesinde yan yana gelen ünlüler kaynaşarak kahvaltı biçimini vermiştir; diğer şıklar sırasıyla h düşmesi, ünlü türemesi ve değişmeyen sözcüktür.")
            ],
            [
                E("'köpük+çü' → köpükcü mü köpükçü mü? Doğru yazımı seçiniz.", "Sert ünsüz kuralını hatırlayın.", "köpükcü", "p sert ünsüz olduğu için ç ile benzeşmez; köpükçü değil köpükcü yazılır."),
                E("Ünsüz yumuşamasına bir örnek yazınız.", "Sert ünsüz → yumuşak dönüşümü.", "kök → köğ (ör. 'gök' değil, 'dip → dib')", "'dip' → 'dibi': p → b yumuşaması."),
                E("Ünlü kaynaşması meydana gelen bir örnek yazıp oluşumunu açıklayınız.", "Ünlü ile biten bir sözcüğün ünlü ile başlayan başka bir sözcükle birleştiğini düşününüz.", "Hasta idi sözcükleri birleşince hastaydı biçimini alır.", "Sonu ünlüyle biten hasta sözcüğü ile ünlüyle başlayan id sözcüğü birleştiğinde iki ünlü kaynaşarak tek bir ünlü gibi söylenir.")
            ]),

        Topic("tyt-tr-06", "tyt-turkce", "Söz Sanatları",
            "Benzetme, teşhis, istiare, kinaye, abartma ve karşıtlık gibi sanatların tanınması.",
            "Metindeki söz sanatını adlandırır ve amacını açıklarsın.",
            "Sözcükte Anlam; Cümlede Anlam.",
            "Benzetme (teşbih): iki şey arasındaki benzerlik 'gibi, sanki, tıpkı' gibi bağlaçlarla kurulur: 'Yüzü güller gibi açıldı.'\n\nTeşhis: bir kavramın karşılığı verilir; 'olmak, dedim' yapısıyla tanınır: 'Öğrenmek güçtür, öğrenmek gereklidir.' İstiare: teşhisin bir üstüdür, benzetme yapılmadan doğrudan çağrışım kastedilir: 'Kırk yıllık Kâni' (bilge kişi).\n\nKinaye: iki anlam taşıyan söz; amaç ikinci anlamdadır: 'Ağzı var dili yok' (ses çıkarmayan masa). Abartma (mübalağa): etkiyi artırmak için abartılır: 'Gözlerinin feri sönmüştü.'\n\nSöz sanatları, dilin anlamı süsleyen ve düşünceye güç katan kullanımlarıdır. Mübalala, olayların veya durumların abartılarak anlatıldığı sanattır. Temsilde ise insanla nitelenmeyen varlıklara insan niteliği kazandırılır. Bu sanatları ayırt etmek için cümlenin gerçek mi abartılı mı olduğu ve varlıklara insan özelliği verilip verilmediği kontrol edilir.",
            "Örnek 1: 'Sesi bülbül gibiydi' → benzetme.\nÖrnek 2: 'Bu iş bitti' → kinaye (gerçekten bitmedi).\nÖrnek 3: 'Dağları deliyor' → abartma.",
            "• Benzetmede 'gibi/sanki' bağlacı, teşhiste ise 'olmak' eylemi aranır.\n• Kinayedeki ikinci anlam bağlamdan çıkarılır.\n• İstiarede benzetme nesnesi hiç söylenmez.\n• Abartılı ifadeyi mübalalaya, insan dışı varlıklara insan niteliği kazandırmayı temsile ver.",
            "• Teşhisi benzetme ile karıştırmak.\n• Kinayede ilk aklı gelen anlamı seçmek.\n• Söz sanatını bulup 'nedir' demekle yetinip amacı açıklamamak.",
            "Aşağıdaki cümlelerdeki söz sanatlarını adlandırınız.", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Gözleri elmas gibiydi' cümlesindeki söz sanatı hangisidir?", "Teşhis", "Benzetme", "Kinaye", "İstiare", "B", "'gibi' bağlacıyla iki şey karşılaştırılmıştır."),
                Q("'Kırk yıllık Kâni' ifadesinde hangi sanat vardır?", "Abartma", "Kinaye", "İstiare", "Karşıtlık", "C", "Benzetme yapılmadan 'bilge kişi' çağrışımla kastedilmiştir (istiare)."),
                Q("Hangisinde kinaye vardır?", "Dağları deliyor.", "Bu iş bitti.", "Yüreği ateşten kor gibiydi.", "Sesi bülbül gibi ötüyordu.", "B", "'Bu iş bitti' ile aslında bitmediği ima edilir; iki anlam taşır."),
                Q("Aşağıdakilerden hangisinde mübalala sanatı vardır?", "Eve vardığında yorgunluktan yıkılıp kalmıştı", "Rüzgâr ağaçların dallarını sallayarak onlara veda etti", "Ağzı var dili yoktur", "Bu kitap benim en yakın dostumdur", "A", "Yıkılıp kalmış ifadesi yorgunluğun abartılarak anlatıldığı için mübalaladır; diğer şıklar sırasıyla temsil, deyim ve teşhis örnekleridir.")
            ],
            [
                E("'Ağzı var dili yok' deyimindeki sanatı açıklayınız.", "İkinci anlamı arayın.", "Kinaye: masa için söylenmiştir, masa gerçekten konuşmaz.", "Söz hem masa hem sessiz kalan kişi için kullanılır; asıl kastedilen ikincisidir."),
                E("Benzetme ile istiareyi bir cümleyle ayırınız.", "'gibi/sanki' var mı diye bakın.", "'Gözleri karanlık gibiydi' benzetme; 'Karanlıklar içinde kayboldu' istiare.", "Benzetmede benzetme nesnesi söylenir, istiarede söylenmez."),
                E("Bir doğa olayını temsil sanatını kullanarak anlatan cümle yazınız.", "Yağmur, rüzgâr veya şimşek gibi olaylara insan davranışı yüklemeyi deneyiniz.", "Yağmur bulutları boşalırken gökyüzü gözyaşlarını döktü.", "Gökyüzüne gözyaşları yüklendiği için olay insan niteliğiyle anlatılmış ve böylece temsil sanatı kullanılmıştır.")
            ]),

        Topic("tyt-tr-07", "tyt-turkce", "Sözcük Türleri",
            "İsim, sıfat, zamir, fiil, edat, bağlaç ve ünlemin cümledeki görevleri.",
            "Sözcük türlerini görevlerine göre ayırt edersin.",
            "Ses Bilgisi; Sözcükte Anlam.",
            "İsim: kişi, yer, varlık bildirir; tekil/çoğul, özel/genel olur. Sıfat: isimleri niteleyen sözcük ('kırmızı kitap'). Zamir: ismin yerini tutar ('o, bu, ben'). Fiil: iş, oluş bildirir; yargı bildiriyorsa yüklem olur.\n\nEdat: sözcükleri birbirine bağlar, cümlede görev kazandırır ('için, ile, kadar'); tek başına cümle tamamlamaz. Bağlaç: cümle ve cümleciği bağlar ('ve, ama, çünkü'). Ünlem: duygu bildirir ('oh, eyvah').\n\nÖnemli ayrım: 'gibi, için, kadar, ile' edattır; 've, ama, fakat' bağlaçtır. Edat her zaman başka bir sözcüğe bağlanır, bağlaç iki eş görevli parçayı bağlar.\n\nSözcük türleri, sözcüklerin cümle içindeki görevlerine göre ad, fiil, sıfat, zarf, zamir, bağlaç, edat, unvan ve interjeksiyon olarak gruplanır. Edat her zaman bir ad ögesiyle birlikte cümlede yeni bir ilişki kurar. Bağlaç ise cümleleri ya da eş görevli ögeleri birbirine bağlar. Zamirler adların yerini tutar ve cümlede gereksiz tekrarı önler.",
            "Örnek 1: 'Kitabı okudum' → 'kitap' isim, 'okudum' yüklem.\nÖrnek 2: 'Senin için geldim' → 'için' edat.\nÖrnek 3: 'Geldi ama gitmedi' → 'ama' bağlaç.",
            "• Edat cümlede tek başına görev yapamaz, isim/zaamirle birlikte kullanılır.\n• 'gibi' edattır, benzetme bağlacı olsa bile.\n• Fiil yüklem ise yargı bildirir; sıfat ise ismi niteleyip yargı bildirmez.\n• Edatı kurduğu ad ilişkisine, bağlacı birleştirdiği ögelere bakarak ayır.",
            "• Edat ile bağlaç karıştırmak ('gibi'yi bağlaç sanmak).\n• Niteleyen sözcüğü sıfat sanmak ('çok güzel' → 'çok' zarf).\n• Yüklemi yalnızca fiil sanmak (isim yüklem de olabilir).",
            "Verilen cümlelerdeki sözcüklerin türlerini belirleyiniz.", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Güzel bir gün için geldik' cümlesinde 'için' hangi sözcük türündedir?", "Bağlaç", "Edat", "Zarf", "Sıfat", "B", "'gün için' birleşimi edat görevindedir; cümle tamamlamaz."),
                Q("Hangi cümlede bağlaç vardır?", "Seninle birlikte geldim.", "Geldi ama gitmedi.", "Kitabı masaya koydu.", "Öğrenciler sınavda.", "B", "'ama' iki cümleciği bağlar."),
                Q("'Bu kitap çok güzel' cümlesinde 'güzel' hangi türdedir?", "Sıfat", "Zarf", "İsim", "Zamir", "A", "'kitap' ismini niteler; yargı bildirmez."),
                Q("Aşağıdakilerden hangisinde edat vardır?", "Hava durumuna göre giyinmeliyiz", "Geldiğinde seni arayacağım", "Kitabı masaya bıraktı", "Ağzı var dili yoktur", "A", "Göre sözcüğü araya girdiği adla cümledeki başka bir öge arasında ilişki kurduğu için edattır; diğer şıklarda edat bulunmaz.")
            ],
            [
                E("'Onunla geldim' cümlesindeki '-la/-le' hangi sözcük türündedir?", "İsimle birleşip görev alan sözcükleri düşünün.", "Edat (yapısal edat)", "'ile' ekinin kısaltmasıdır; isimle birleşerek görev alır."),
                E("İsimle fiili ayıran temel farkı yazınız.", "Yargı var mı diye bakın.", "Fiil yargı bildirir (ek alıp özne-yüklem ilişkisi kurar), isim bildirir.", "'geldi' → eylem bildirir; 'geliş' isimdir ama aynı köktendir."),
                E("Edat ile bağlacı ayıran temel farkı bir örnekle açıklayınız.", "Edat ile kurulan ad ilişkisini ve bağlaç ile birleştirilen ögeleri ayrı ayrı düşününüz.", "Edat cümle içinde ad ögesiyle ilişki kurar, bağlaç ise cümleleri birbirine bağlar; ve sözcüğü sıralı cümleleri birleştirir.", "İlk bölüm edatın adla ilişkisini, ikinci bölüm ise bağlacın cümleleri bağlama işlevini örnek üzerinden gösterir.")
            ]),

        Topic("tyt-tr-08", "tyt-turkce", "Cümle Bilgisi ve Fiilimsi",
            "Cümle türleri, fiilimsiler, edilgen çatı ve yargı/nitelik ilişkisi.",
            "Cümleleri yargı ve yapılarına göre ayırır, fiilimsileri tanır.",
            "Sözcük Türleri; Cümlede Anlam.",
            "Cümle, yargı bildiren en küçük anlamlı sözcük grubudur. Fiilimsi, fiilden türeyen ama cümlede isim/sıfat/zarf görevinde kullanılan sözcüklerdir: mastar (-mek), sıfat-fiil (-dık/-acak), zarf-fiil (-ken, -erek), orta-fiil (-dığı, -ecek).\n\nEdilgen çatı: öznenin işi kendisine yaptırmasıdır; '-il/-ın/-un/-ün' eki veya 'yapıldı, yazıldı' biçimiyle tanınır: 'Kitap okundu.' Edilgen cümlede 'kim yaptı' belirsizdir.\n\nCümle türleri: olumlu/olumsuz (yokluk eki 'ma/me'), süregelen/geçmiş/gelecek zaman, basit/karmaşık cümle.\n\nCümle, yargı bildiren en küçük dil birimidir ve özne ile yüklemden oluşur. Yüklem, cümlenin tamamlayan, yargı bildiren temel öğesidir. Özne ise bu yargıda konu alınan kişi ya da şeydir. Bazı cümlelerde özne sözcük olarak yazılmaz, anlamı durumdan anlaşılır.",
            "Örnek 1: 'Okumayı seviyorum' → 'okumayı' mastar görevinde isim.\nÖrnek 2: 'Geldiğinde ararım' → 'geldiğinde' sıfat-fiil.\nÖrnek 3: 'Ev temizlendi' → edilgen çatı.",
            "• Fiilimsi cümlede yargı bildirmez; kendi başına cümle olamaz.\n• Edilgen cümlede işi yapan özne yoktur veya sonradan gelir.\n• '-dık' sıfat-fiil, '-ken' zarf-fiildir.\n• Cümleyi tamamlayan öğeyi yüklem, yargıdaki konuyu özne olarak belirle.",
            "• Fiilimsiyi fiil sanıp yargı aramak.\n• Edilgen ile edilgen olmayanı karıştırmak ('yazdı' vs 'yazıldı').\n• Mastarı ('yemek, gelmek') isim sanmamak — mastar aynı zamanda fiilimsidir.",
            "Verilen sözcüklerin fiilimsi türlerini belirleyiniz.", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("'Okuduğum kitabı beğendim' cümlesinde 'okuduğum' hangi fiilimsidir?", "Mastar", "Sıfat-fiil", "Zarf-fiil", "Orta-fiil", "B", "'kitap'ı niteler; sıfat görevindedir."),
                Q("Hangi cümle edilgen çatıdadır?", "Öğrenciler soruyu çözdü.", "Soru çözüldü.", "Soruyu çözeceğim.", "Soru çözmeyi seviyorum.", "B", "'çözüldü' işin özneye yaptırıldığını gösterir; işi yapan belirsizdir."),
                Q("'Geldiğinde seni arayacağım' cümlesinde 'geldiğinde' hangi türdür?", "Zarf-fiil", "Sıfat-fiil", "Mastar", "Orta-fiil", "B", "'seni arayacağım' eylemini niteler; zaman bildirir."),
                Q("Aşağıdakilerden hangisinde özne cümleye yazılmamıştır?", "Akşam oldu", "Öğrenciler sınıfa girdi", "Kardeşim resim yapıyor", "Bu kitabı ben okudum", "A", "Akşam oldu cümlesinde özne belirtilmemiştir, oluşan durum yalnızca yüklemlen anlatılmıştır; diğer cümlelerde özne açıktır.")
            ],
            [
                E("'Yazılmamış kitap yoktur' cümlesinde edilgenliği gösteren eki bulunuz.", "Ekleri tarayın.", "-ılmamış (yaz+ıl+ma+mış)", "İşin özneye yaptırıldığı '-ıl' eki ve olumsuzluk eki ile edilgenlik korunmuştur."),
                E("Fiilimsinin cümlede yargı bildirip bildirmediğini açıklayınız.", "Nitelik/yüklem ilişkisini inceleyin.", "Bildirmez; isim/sıfat/zarf gibi görev alır, yargı cümleye yüklenir.", "'Okuduğum' tek başına yargı vermez; 'kitabı beğendim' yargıyı verir."),
                E("Aşağıdaki cümlede özne ile yüklemi bulunuz: Çocuklar bahçede top oynuyor.", "Önce cümleyi tamamlayan yargıya, sonra da bu yargıda özne olarak düşünülen kişi ya da şeye bakınız.", "Özne çocuklar, yüklem oynuyor.", "Bahçede top oynuyor bilgisi yükleme bağlanan tümleçlerdir, yargı bildiren temel öğe oynuyor fiilidir.")
            ]),

        // ---------------- TYT GEOMETRİ ----------------
        Topic("tyt-geo-01", "tyt-geometri", "Doğruda ve Üçgende Açılar",
            "Tümler/bütünler, yöndeş/iç ters açılar ve üçgende iç/dış açı özellikleri.",
            "Paralel doğrularda açı taşırsın; üçgende iki iç açının toplamının komşu olmayan dış açıya eşitliğini kullanırsın.",
            "Temel denklem çözme.",
            "Bir üçgenin iç açıları toplamı 180°, dış açıları toplamı 360°'dir. Bir dış açı, kendisine komşu olmayan iki iç açının toplamına eşittir. Paralel iki doğrunun keseniyle oluşan Z kuralında iç ters açılar eşittir.\n\nDoğru üzerindeki komşu açılar toplamı 180°, karşılıklı açılar eşittir. Üçgenin iç açıları toplamı 180°, dış açıları toplamı 360°'dir; bir dış açı, kendisine komşu olmayan iki iç açının toplamına eşittir. Paralel iki doğruyu kesen doğru, eşleşen açıları eşit, iç yan açıları 180° yapar. Dik açı 90°, doğru açı 180°'dir; açı, derece (°) ile ölçülür.",
            "Örnek: İki iç açısı 45° ve 65° olan üçgende üçüncü iç açı 180 - 110 = 70°'dir; dış açısı 110° olur.",
            "• İkizkenar üçgende eşit kenarların karşısındaki açılar eşittir.\n• Eşkenar üçgenin her iç açısı 60°'dir.\n• Paralel çizgilerde eş açıları bulmak, iç açı toplamlarından daha hızlı çözülür.",
            "• Dış açıyı hesaplarken 180° yerine 360°'den çıkarmak.\n• İkizkenarlıkta tepe açısıyla taban açısını karıştırmak.",
            "Taban açılarından biri 50° olan ikizkenar üçgenin tepe açısını bulunuz.", 1, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Bir üçgenin iç açıları 50° ve 60° ise üçüncü açı kaç derecedir?", "60°", "70°", "80°", "90°", "B", "180 - (50 + 60) = 70°."),
                Q("İç açıları 40° ve 75° olan üçgenin üçüncü köşesindeki dış açı kaç derecedir?", "65°", "105°", "115°", "140°", "C", "Komşu olmayan iki iç açının toplamı 40 + 75 = 115°."),
                Q("Tümler iki açıdan biri diğerinin 2 katıysa küçük açı kaç derecedir?", "20°", "30°", "45°", "60°", "B", "x + 2x = 90 → x = 30°."),
                Q("Bir üçgenin dış açıları toplamı kaç derecedir?", "180", "240", "300", "360", "D", "Her üçgende dış açıların toplamı 360°'dir.")
            ],
            [
                E("Bütünler iki açıdan biri 125° ise diğeri kaç derecedir?", "Toplam 180°.", "55°", "180 - 125 = 55°."),
                E("Tepe açısı 40° olan ikizkenar üçgenin taban açısı kaç derecedir?", "(180 - 40) / 2.", "70°", "Taban açıları eşittir: 140 / 2 = 70°."),
                E("Kesişen iki doğrunun komşu açıları için ne söylenebilir?", "Toplam ve eşitlik.", "Komşu açılar toplamı 180°, karşılıklı açılar eşittir.", "Kesişimde oluşan sekiz açı bu iki kuralla çözülür.")
            ]),

        Topic("tyt-geo-04", "tyt-geometri", "Çember ve Daire",
            "Yay, merkez açı, çevre açı, teğet-kiriş açıları; çemberin uzunluğu ve daire alanı.",
            "Merkez/çevre açı ilişkisini uygular, daire ve yay ölçümlerini hesaplarsın.",
            "Doğruda ve Üçgende Açılar.",
            "Çemberin merkezinden geçen kiriş çaptır; çap = 2 × yarıçap. Merkez açı, gördüğü yayın uzunluğuna eşittir; çevre açı ise gördüğü yayın yarısıdır. Yani merkez açı = 2 × çevre açı.\n\nTeğet, çemberi yalnızca bir noktada keser ve yarıçapa diktir. Teğet-kiriş açısı, gördüğü yayın yarısına eşittir.\n\nÇember uzunluğu C = 2πr (π ≈ 3,14), daire alanı A = πr². Yay uzunluğu, gördüğü açının merkez açısı oranıyla orantılıdır: (α/360) × 2πr.\n\nÇemberin çevresi 2πr, alanı πr² formülleriyle bulunur; r yarıçaptır. Verilen alandan yarıçap bulmak için alanın πye bölünüp sonucun karekökü alınır: A = 49π ise r = 7. Merkez açısı, gördüğü yayın uzunluğunu ve çevre açının iki katını belirler; 360 derecelik tam daire için tüm bu oranlar korunur.",
            "Örnek 1: Çapı 10 olan çemberde r = 5; C = 10π ≈ 31,4.\nÖrnek 2: Merkez açısı 80° olan yayın gördüğü çevre açı 40°.\nÖrnek 3: r = 3 dairede alan = 9π ≈ 28,26.",
            "• Merkez açı her zaman çevre açının 2 katıdır.\n• Teğet ile yarıçap dik kesişir (90°).\n• Alan hesabında r², çevrede r kullanılır.\n• Alan verilmişse πye böl ve karekök al; çevre için 2πr uygula.",
            "• Yarıçapı çap sanmak.\n• Çevre açıyı merkez açı sanmak.\n• Yay uzunluğunda 360 yerine 180 kullanmak.",
            "Merkez açısı 120° olan çemberde görülen çevre açıyı ve r=6 için yay uzunluğunu bulunuz.", 4, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Çevre açısı 35° olan yay gördüğü merkez açı kaç derecedir?", "35°", "70°", "17,5°", "140°", "B", "Merkez açı = 2 × çevre açı = 70°."),
                Q("Yarıçapı 5 cm olan dairenin alanı kaç cm²'dir? (π alınız)", "10π", "25π", "50π", "100π", "B", "A = πr² = π × 25 = 25π."),
                Q("Merkez açısı 60° olan yayın uzunluğu çemberin kaçıdır?", "1/6", "1/4", "1/3", "1/12", "A", "60/360 = 1/6."),
                Q("Alanı 49π cm² olan dairenin çevresi kaç cm'dir?", "7π", "14π", "49π", "98π", "B", "πr² = 49π olduğundan r = 7 cm; çevre = 2πr = 2π · 7 = 14π cm olur.")
            ],
            [
                E("Çapı 12 cm olan çemberin çevresini bulunuz.", "Çap = 2r.", "12π ≈ 37,68 cm", "C = 2πr = π × çap = 12π."),
                E("Merkez açısı 90° olan yay, dairenin kaçta kaçını oluşturur?", "360'a bölün.", "1/4", "90/360 = 1/4."),
                E("Yarıçapı 6 cm olan dairenin alanını bulunuz.", "A = πr² formülünü uygula.", "36π cm²", "A = π · 6² = 36π cm² bulunur.")
            ]),

        Topic("tyt-geo-05", "tyt-geometri", "Katı Cisimler",
            "Küp, dikdörtgenler prizması, piramit, silindir ve kürenin hacim/yüzey alanları.",
            "Katı cisimlerin hacim ve yüzey alanlarını formülleriyle hesaplarsın.",
            "Çokgenler ve Dörtgenler; Çember ve Daire.",
            "Küp: kenar a ise hacim a³, yüzey alanı 6a². Dikdörtgenler prizması: V = taban alanı × yükseklik = a·b·h.\n\nSilindir: V = πr²h, yan alan = 2πrh, toplam alan = 2πr(r+h). Küre: V = (4/3)πr³, alan = 4πr².\n\nPiramit (kare tabanlı): V = (1/3) × taban alanı × yükseklik. Piramidin hacmi, aynı tabana ve yüksekliğe sahip prizmanın üçte biridir.\n\nKüpün tüm kenarları eşittir; yüzey alanı 6a², hacmi a³ olur. Küpün hacmi 216 cm³ olduğunda a = 6 cm bulunur ve yüzey alanı 6 × 36 = 216 cm² olur. Küre için yüzey alanı 4πr², hacim (4/3)πr³ kullanılır; silindir için alan πr² + 2πrh, hacim πr²h bulunur.",
            "Örnek 1: a = 3 küp → V = 27, alan = 54.\nÖrnek 2: 4×5×6 prizma → V = 120.\nÖrnek 3: r = 3, h = 5 silindir → V = 45π, yan alan = 30π.",
            "• Piramit hacminde 1/3 çarpanı unutulmaz.\n• Yüzey alanda taban + yan yüzler toplanır.\n• Küpün yüzey alanı 6a²'dir (6 eş kare).\n• Küpün hacminden kökü alıp kenarı bul, ardından yüzey alanı 6a² ile hesapla.",
            "• Yüksekliği yarıçap sanmak.\n• Piramitte prizma formülünü kullanmak.\n• Silindirde toplam alanı yalnızca yan alan sanmak.",
            "Kenarı 4 cm olan küpün hacmini ve yüzey alanını bulunuz.", 5, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Kenarı 3 cm olan küpün yüzey alanı kaç cm²'dir?", "9", "18", "27", "54", "D", "6a² = 6 × 9 = 54."),
                Q("Taban alanı 20 cm², yüksekliği 9 cm olan piramidin hacmi kaç cm³'tür?", "60", "180", "540", "1800", "A", "V = (1/3) × 20 × 9 = 60."),
                Q("Yarıçapı 2 cm, yüksekliği 7 cm olan silindirin hacmi kaçtır? (π alınız)", "14π", "28π", "42π", "56π", "B", "V = πr²h = π × 4 × 7 = 28π."),
                Q("Hacmi 216 cm³ olan küpün yüzey alanı kaç cm²'dir?", "108", "144", "216", "648", "C", "Kenar a = ³√216 = 6 cm; yüzey alanı 6a² = 6 × 36 = 216 cm² olur.")
            ],
            [
                E("4 × 5 × 6 dikdörtgenler prizmasının hacmini bulunuz.", "Kenarları çarpın.", "120", "4 × 5 × 6 = 120."),
                E("Yarıçapı 3 cm olan kürenin yüzey alanını bulunuz.", "4πr² formülünü kullanın.", "36π ≈ 113,04 cm²", "4π × 9 = 36π."),
                E("Yarıçapı 3 cm olan kürenin hacmini bulunuz.", "Hacim (4/3)πr³ formülü.", "36π cm³", "Hacim = (4/3)π · 3³ = (4/3)π · 27 = 36π cm³ bulunur.")
            ]),

        Topic("tyt-geo-06", "tyt-geometri", "Analitik Geometriye Giriş",
            "Dik koordinat sistemi, doğru denklemi, iki nokta arası uzaklık ve doğruların konumu.",
            "Nokta koordinatlarını okur, uzaklık ve doğru denklemlerini kullanırsın.",
            "Çokgenler ve Dörtgenler.",
            "İki nokta arasındaki uzaklık: d = √((x₂-x₁)² + (y₂-y₁)²). Orta nokta: ((x₁+x₂)/2, (y₁+y₂)/2).\n\nDoğru denklemi en yalın hâli y = mx + n'dir: m eğim (açının tanjantı), n doğrunun y eksenini kestiği nokta. x eksenini kestiği nokta: y=0 yazılır.\n\nİki doğru: paralelse eğimleri eşittir (m₁ = m₂), dikse m₁ × m₂ = -1 olur. Doğrunun orijine uzaklığı: |n| / √(1+m²).\n\nAnalitik düzlemde iki nokta arasındaki uzaklık Pisagor bağıntısıyla bulunur: d = √((x₂ - x₁)² + (y₂ - y₁)²). Doğrunun eğimi, iki noktanın y farkının x farkına oranıdır. Doğrunun x eksenini kestiği noktada y değeri sıfırdır; y = 0 yazılarak x bulunur. Y eksenini kestiğimizde ise x = 0 alınır.",
            "Örnek 1: (0,0) ile (3,4) → d = √(9+16) = 5.\nÖrnek 2: y = 2x - 4 doğrusu; x = 0 → y = -4 (y eksenini -4'te keser).\nÖrnek 3: y = 3x+1 ile y = 3x-2 paraleldir (eğimler eşit).",
            "• Eğim, birim yatay hareketteki dikey değişimdir.\n• Dik doğrularda eğimlerin çarpımı -1'dir.\n• Uzaklık formülünde karekök tüm farkların karelerini kapsar.\n• x eksenini kesimde y = 0 yaz; uzaklık için Pisagor bağıntısını uygula.",
            "• Koordinatları karıştırıp (y₂-y₁) yerine (x₂-y₁) yazmak.\n• Eğimi m = Δy/Δx yerine Δx/Δy almak.\n• Diklik koşulunu unutmak.",
            "(1,2) ve (4,6) noktaları arasındaki uzaklığı bulunuz.", 6, 25,
            ["mebi", "ogm-yks"],
            [
                Q("(0,0) ve (6,8) arasındaki uzaklık kaçtır?", "6", "8", "10", "14", "C", "√(36+64) = √100 = 10."),
                Q("y = 2x - 6 doğrusunun y eksenini kestiği nokta hangisidir?", "(0, 6)", "(0, -6)", "(3, 0)", "(-6, 0)", "B", "x = 0 için y = -6."),
                Q("y = 3x + 2 doğrusuna dik olan doğrunun eğimi kaçtır?", "3", "-3", "1/3", "-1/3", "D", "m₁ × m₂ = -1 → m₂ = -1/3."),
                Q("y = 2x - 6 doğrusu x eksenini hangi noktada keser?", "(0, -6)", "(3, 0)", "(-3, 0)", "(6, 0)", "B", "x ekseninde y = 0dır; 0 = 2x - 6 denkleminden x = 3 bulunur: (3, 0).")
            ],
            [
                E("(2,3) ile (5,7) arasındaki uzaklığı hesaplayınız.", "Farkların karelerini toplayın.", "5", "√((5-2)² + (7-3)²) = √(9+16) = 5."),
                E("y = -2x + 5 doğrusunun eğimini ve y eksenini kestiği noktayı yazınız.", "y = mx + n kalıbını karşılaştırın.", "Eğim -2, nokta (0,5).", "m = -2, n = 5."),
                E("y = -3x + 9 doğrusunun x eksenini kestiği noktayı bulunuz.", "x ekseninde y sıfırdır.", "(3, 0)", "0 = -3x + 9 denkleminden 3x = 9, x = 3 bulunur: nokta (3, 0).")
            ]),

        Topic("tyt-geo-07", "tyt-geometri", "Dönüşüm Geometrisi",
            "Simetri, öteleme, yansıma ve dönme ile noktanın görüntü noktalarını bulma.",
            "Verilen dönüşümü uygular, görüntü noktanın koordinatını yazarsın.",
            "Analitik Geometriye Giriş.",
            "Öteleme: nokta sabit bir vektör kadar kaydırılır; (x,y) → (x+a, y+b).\n\nYansıma: x eksenine göre → (x, -y); y eksenine göre → (-x, y); orijine göre → (-x, -y); y = x doğrusuna göre → (y, x).\n\nDönme: merkezi orijin olmak üzere 90° saat yönünün tersinde → (-y, x); 180° → (-x, -y). Simetri: bir şeklin bir doğruya göre ayna görüntüsü; simetrik şekillerde karşılıklı noktalar eksenin iki yanında eşit uzaklıktadır.\n\nDönüşüm geometrisinde nokta öteleme, yansıma ve döndürme ile taşınır. Yansıma simetri eksenine göre yapılır: x eksenine göre yansımada x değişmez, y işaret değiştirir; y ekseninde tersi olur. Ötelemede her iki koordinat kaydırılır: (x + a, y + b). Döndürmede koordinatlar açıyla birlikte yeniden hesaplanır.",
            "Örnek 1: A(2,3), y eksenine göre → (-2,3).\nÖrnek 2: (1,2) noktası (+3,-1) ötelemeyle → (4,1).\nÖrnek 3: (5,-2), y = x'e göre → (-2,5).",
            "• Yansımada işaret değişimi yansıma doğruyunun hangi eksen olduğuyla belirlenir.\n• Ötelemede her iki koordinata da vektör eklenir.\n• 180° dönme, orijine göre yansımayla aynıdır.\n• x eksenine yansıtmada x sabit, y ters işaretli yaz.",
            "• Yansıma ile öteleme karıştırmak.\n• 90° dönüşte koordinat sırasını karıştırmak (x,y → -y,x).\n• y = x yansımasında sırayı değiştirmeyi unutmak.",
            "A(3,-4) noktasının x eksenine ve y eksenine göre yansımasını bulunuz.", 7, 25,
            ["mebi", "ogm-yks"],
            [
                Q("(4,-5) noktasının y eksenine göre yansıması hangisidir?", "(-4,-5)", "(4,5)", "(-4,5)", "(5,4)", "A", "Y eksenine göre x değişir: (-4,-5)."),
                Q("(2,3) noktası (x+4, y-1) ötelemeyle hangi noktaya gider?", "(6,2)", "(4,4)", "(2,2)", "(6,4)", "A", "2+4=6, 3-1=2 → (6,2)."),
                Q("(1,2) noktasının y = x doğrusuna göre yansıması hangisidir?", "(1,2)", "(2,1)", "(-1,-2)", "(2,-1)", "B", "Koordinatlar yer değiştirir: (2,1)."),
                Q("(4, -5) noktasının x eksenine göre yansıması hangisidir?", "(-4, 5)", "(4, 5)", "(5, -4)", "(-4, -5)", "B", "x eksenine göre yansımada x değişmez, y işaret değiştirir: (4, 5) olur.")
            ],
            [
                E("A(0,5) noktasının orijine göre simetriğini bulunuz.", "İki koordinatın işaretini değiştirin.", "(0,-5)", "(-0,-5) = (0,-5)."),
                E("(3,7) noktası 90° saat yönünün tersine döndürülürse hangi nokta olur?", "(-y, x) kuralını uygulayın.", "(-7,3)", "x = -y, y = x kuralıyla (-7,3)."),
                E("(-3, 2) noktasının y eksenine göre simetriğini bulunuz.", "y ekseninde x ters işaretlidir.", "(3, 2)", "y eksenine göre yansımada x işaret değiştirir, y aynı kalır: (3, 2) olur.")
            ]),

        Topic("tyt-geo-08", "tyt-geometri", "Ölçme ve Birimler",
            "Uzunluk, alan, hacim ve zaman ölçme birimleri; birim dönüşümleri ve ölçme aracı okuma.",
            "Birimleri dönüştürür, çevre-alan-hacim problemlerini ölçme verisiyle çözersin.",
            "Çember ve Daire; Katı Cisimler.",
            "Uzunluk: 1 km = 1000 m, 1 m = 100 cm, 1 cm = 10 mm. Alan: 1 m² = 10.000 cm², 1 hektar = 10.000 m². Hacim: 1 m³ = 1000 litre, 1 litre = 1000 cm³ (ml).\n\nBirim dönüşümünde büyükten küçüğe çarpma, küçüğe bölme yapılır. Alan birimlerinde dönüşüm katsayısının karesi, hacimde küpü kullanılır: 1 m = 100 cm ise 1 m² = 10.000 cm², 1 m³ = 1.000.000 cm³.\n\nÖlçme problemlerinde önce birim eşitlenir, sonra formül uygulanır. Çevre = 2(a+b), alan = a×b dikdörtgende.\n\nUzunluk birimlerinde 1 km = 1000 m, 1 m = 100 cm, 1 cm = 10 mm kullanılır. Alan birimlerinde karekök alındığı için 1 m² = 10.000 cm², 1 m³ = 1.000.000 cm³ olur. Büyük birimden küçüğe geçerken çarpma, küçükten büyüğe bölme yapılır. Hacim ve alan dönüşümlerinde uzunluk dönüşümünün karesi veya küpü alınır.",
            "Örnek 1: 2,5 km = 2500 m.\nÖrnek 2: 3 m² = 30.000 cm².\nÖrnek 3: Çevresi 24, alanı 32 olan dikdörtgen: a+b=12, ab=32 → kenarlar 8 ve 4.",
            "• Alan dönüşümünde kare, hacimde küp katsayısı kullanılır.\n• Önce birim eşitlenir, sonra işlem yapılır.\n• Çevre ile alan karıştırılmaz (birimi cm vs cm²).\n• Alan dönüşümünde uzunluk katsayısının karesini, hacimde küpünü al.",
            "• m² → cm² dönüşümünde 100 ile çarpmak (10.000 olmalı).\n• Hacimde 1000 ile çarpmak (1.000.000 olmalı).\n• Çevre problemlerinde alanı kullanmak.",
            "Bir kenarı 7 cm olan karenin çevresini ve alanını bulunuz.", 8, 25,
            ["mebi", "ogm-yks"],
            [
                Q("1,5 km kaç metredir?", "15", "150", "1500", "15000", "C", "1,5 × 1000 = 1500 m."),
                Q("2 m² kaç cm²'dir?", "200", "2000", "20.000", "200.000", "C", "1 m² = 10.000 cm² → 2 × 10.000 = 20.000."),
                Q("Çevresi 20 cm olan karenin alanı kaç cm²'dir?", "16", "25", "40", "100", "B", "Kenar = 20/4 = 5; alan = 5² = 25."),
                Q("1 m³ kaç cm³'tür?", "100", "1.000", "10.000", "1.000.000", "D", "Uzunlukta 1 m = 100 cm olduğundan hacimde 100³ = 1.000.000 cm³ bulunur.")
            ],
            [
                E("5000 cm² kaç m²'dir?", "Küçüğe bölme: 10.000'e bölün.", "0,5 m²", "5000 / 10.000 = 0,5."),
                E("Çevresi 24, alanı 32 olan dikdörtgenin kenarlarını bulunuz.", "a+b=12 ve ab=32 denklemlerini çözün.", "8 ve 4", "x²-12x+32=0 → kökler 8 ve 4."),
                E("Bir karenin alanı 81 cm² ise çevresi kaç cm'dir?", "Önce kenar uzunluğunu bul.", "36 cm", "Kenar = √81 = 9 cm; çevre = 4 × 9 = 36 cm bulunur.")
            ]),

        Topic("tyt-geo-02", "tyt-geometri", "Üçgenlerde Benzerlik ve Alan",
            "Açı-Açı benzerliği, Tales teoremi ve üçgen alanı hesaplama.",
            "Benzerlik oranından kenar bulursun; alan oranının benzerlik oranının karesi olduğunu uygularsın.",
            "Doğruda ve üçgende açılar.",
            "İki üçgenin karşılıklı iki açısı eşitse Açı-Açı (AA) benzerliği vardır ve karşılıklı kenarlar orantılıdır. Benzerlik oranı k ise çevre oranı k, alan oranı k²'dir. Üçgen alanı = (taban × yükseklik) / 2.\n\nBir üçgenin alanı, bir taban ile o tabana ait yüksekliğin çarpımının yarısıdır: A = (taban × yükseklik) / 2. Yükseklik her zaman tabana dik çizilen uzunluktur ve üçgenin dışında da kalabilir. Verilen alandan yükseklik bulmak için işlem tersine çevrilir: yükseklik = (2 × alan) / taban.",
            "Örnek: Benzerlik oranı 2/3 olan iki üçgenin alanları oranı (2/3)² = 4/9 olur.",
            "• Paralel kesende küçük üçgenin kenarının büyük üçgenin tüm kenarına oranını al.\n• Aynı yüksekliğe sahip üçgenlerin alanları oranı tabanları oranına eşittir.\n• Alanı bulmak için taban ile o tabana ait yüksekliği çarp, ikiye böl; yükseklik için tersini uygula.",
            "• Alan oranını k² yerine k almak.\n• Tabana ait olmayan yüksekliği alan hesabında kullanmak.",
            "Tabanı 10 cm, bu tabana ait yüksekliği 6 cm olan üçgenin alanını bulunuz.", 2, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Benzerlik oranı 1/3 olan iki üçgenin alanları oranı kaçtır?", "1/3", "1/6", "1/9", "2/3", "C", "Alan oranı benzerlik oranının karesidir: (1/3)² = 1/9."),
                Q("Tabanı 12 cm, yüksekliği 5 cm olan üçgenin alanı kaç cm²'dir?", "17", "30", "45", "60", "B", "(12 × 5) / 2 = 30."),
                Q("Dik kenarları 6 ve 8 cm olan dik üçgende hipotenüs kaç cm'dir?", "9", "10", "12", "14", "B", "6-8-10 özel dik üçgeni (6² + 8² = 100)."),
                Q("Alanı 48 cm² olan üçgenin tabanı 12 cm ise bu tabana ait yükseklik kaç cm?", "3", "4", "6", "8", "B", "Yükseklik = (2 × 48) / 12 = 96 / 12 = 4 cm bulunur.")
            ],
            [
                E("Benzer iki üçgenden birinin çevresi 12, diğerinin 36 ise alan oranı nedir?", "k = 1/3.", "1/9", "Benzerlik oranı 1/3, alan oranı 1/9."),
                E("Dik kenarları 5 ve 12 olan dik üçgenin hipotenüsü ve alanı nedir?", "5-12-13 üçgeni.", "Hipotenüs 13, alan 30", "(5×12)/2 = 30."),
                E("Tabanı 9 cm, yüksekliği 6 cm olan üçgenin alanını bulunuz.", "A = taban × yükseklik / 2 formülünü uygula.", "27 cm²", "A = (9 × 6) / 2 = 54 / 2 = 27 cm² bulunur.")
            ]),

        Topic("tyt-geo-03", "tyt-geometri", "Çokgenler ve Dörtgenler",
            "İç/dış açı toplamı, paralelkenar, dikdörtgen, eşkenar dörtgen ve kare.",
            "n kenarlı çokgenin açı toplamını bulursun; özel dörtgenlerin köşegen özelliklerini kullanırsın.",
            "Üçgenlerde benzerlik ve alan.",
            "n kenarlı konveks çokgenin iç açıları toplamı (n-2)×180°, dış açıları toplamı 360°'dir. Dikdörtgende köşegenler eşittir ve birbirini ortalar; kare ve eşkenar dörtgende köşegenler ayrıca dik kesişir.\n\nDüzgün çokgenlerde tüm kenarlar ve açılar eşittir. İç açılar toplamı (n - 2) × 180 formülüyle, bir dış açı ise 360 / n ile bulunur. Düzgün bir altıgenin bir iç açısı (6 - 2) × 180 / 6 = 120 derecedir. Dikdörtgende köşegenler eşit uzunlukta ve birbirini dik keser; eşit ve dik kesen köşegenler kareye özgüdür.",
            "Örnek: Düzgün altıgenin bir dış açısı 360/6 = 60°, bir iç açısı 180 - 60 = 120°'dir.",
            "• Düzgün çokgende önce dış açıyı (360/n) bulmak çok hızlıdır.\n• Kare aynı zamanda bir dikdörtgen ve eşkenar dörtgendir.\n• İç açı toplamı için (n - 2) × 180, düzgün çokgende bir dış açı için 360 / n kullan.",
            "• Dış açıyı (n-2)×180 ile karıştırmak.\n• Paralelkenarda köşegenleri eşit sanmak.",
            "Düzgün sekizgenin bir dış açısını ve bir iç açısını bulunuz.", 3, 25,
            ["mebi", "ogm-yks"],
            [
                Q("Beşgenin iç açıları toplamı kaç derecedir?", "360°", "540°", "720°", "900°", "B", "(5 - 2) × 180 = 540°."),
                Q("Düzgün bir beşgenin bir dış açısı kaç derecedir?", "60°", "72°", "90°", "108°", "B", "360 / 5 = 72°."),
                Q("Hangi dörtgenin köşegenleri her zaman hem eşit hem dik kesişir?", "Paralelkenar", "Dikdörtgen", "Kare", "Yamuk", "C", "Karede köşegenler eşit uzunlukta ve diktir."),
                Q("Düzgün bir altıgenin bir iç açısı kaç derecedir?", "108", "120", "135", "144", "B", "İç açılar toplamı (6 - 2) × 180 = 720dir; altı eşit açıdan her biri 720 / 6 = 120 derece olur.")
            ],
            [
                E("Bir dış açısı 45° olan düzgün çokgen kaç kenarlıdır?", "360 / 45.", "8", "360 / 45 = 8 kenarlı."),
                E("Çevresi 36 cm olan karenin alanı kaç cm²'dir?", "Bir kenar 9 cm.", "81", "9 × 9 = 81 cm²."),
                E("Bir paralelkenarın tabanı 10 cm, yüksekliği 4 cm ise alanı kaç cm²'dir?", "Paralelkenarda alan taban ile yüksekliğin çarpımıdır.", "40 cm²", "Paralelkenarda yükseklik tabana dik olduğundan alan = taban × yükseklik = 10 × 4 = 40 cm² olur.")
            ]),

        // ---------------- TYT FİZİK ----------------
        Topic("tyt-fiz-01", "tyt-fizik", "Fizik Bilimine Giriş ve Madde",
            "Fizik alt dalları, skaler-vektörel büyüklükler ve özkütle.",
            "Temel ve türetilmiş büyüklükleri ayırırsın; d = m/V ile özkütle hesaplarsın.",
            "Oran-orantı ve birim dönüşümü.",
            "Fizikte temel büyüklükler (KISA MUZ: Kütle, Işık şiddeti, Sıcaklık, Akım, Madde miktarı, Uzunluk, Zaman) doğrudan ölçülür. Yönü olmayan büyüklükler skaler, yönlü olanlar vektöreldir. Sabit sıcaklıkta özkütle d = m / V ile bulunur ve ayırt edici özelliktir.\n\nFizik, madde ve enerjinin temelini, hareketi, kuvveti ve enerjiyi inceler. Saf madde tek tür tanecikten oluşur (altın, saf su), karışım iki veya daha fazla maddenin fiziksel yolla birleşimidir (hava, tuzlu su). Ölçümde SI birimleri kullanılır: uzunluk metre (m), kütle kilogram (kg), zaman saniye (s), sıcaklık Kelvin (K). Ölçüm belirsizliği ± ile belirtilir; sayısal sonuç, belirsizlikle birlikte anlam taşır.",
            "Örnek: Kütlesi 200 g, hacmi 50 cm³ olan cismin özkütlesi d = 200 / 50 = 4 g/cm³'tür.",
            "• Kütle (kg) sabitken ağırlık (N) yerçekimine göre değişir.\n• Özkütle sabit sıcaklık ve basınçta madde miktarına bağlı değildir.\n• Ölçümde önce birimleri eşitle; belirsizliksiz sonuç kesin sanılmamalıdır.",
            "• Kütle ile ağırlığı aynı kavram sanmak.\n• Sıcaklık değiştiğinde özkütleyi sabit kabul etmek.",
            "Özkütlesi 2,5 g/cm³ olan maddeden 40 cm³ alınırsa kütlesi kaç gram olur?", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisi temel ve skaler bir büyüklüktür?", "Kuvvet", "Hız", "Kütle", "İvme", "C", "Kütle temel ve yönü olmayan skaler büyüklüktür."),
                Q("Kütlesi 150 g, hacmi 30 cm³ olan cismin özkütlesi kaç g/cm³'tür?", "3", "4", "5", "6", "C", "d = 150 / 30 = 5 g/cm³."),
                Q("Ağırlığın SI birim sistemindeki birimi nedir?", "Kilogram", "Newton", "Joule", "Watt", "B", "Ağırlık bir kuvvettir ve birimi Newton'dur."),
                Q("Aşağıdakilerden hangisi saf maddedir?", "Hava", "Tuzlu su", "Altın", "Deniz suyu", "C", "Altın, tek tür atomdan oluşur; diğerleri karışımdır.")
            ],
            [
                E("m = 300 g, d = 1,5 g/cm³ ise hacim V kaç cm³'tür?", "V = m / d.", "200 cm³", "300 / 1,5 = 200 cm³."),
                E("İki vektörel büyüklük örneği yazınız.", "Yön gerektiren büyüklükler.", "Kuvvet ve hız", "Her ikisi de büyüklük + yön içerir."),
                E("SI'da kütle ve zaman birimlerini yazınız.", "Birimler.", "Kütle: kilogram (kg); zaman: saniye (s).", "Birim standartlığı, ölçümleri karşılaştırılabilir kılar.")
            ]),

        Topic("tyt-fiz-02", "tyt-fizik", "Hareket ve Kuvvet",
            "Konum, yer değiştirme, sürat-hız ve Newton'un hareket yasaları.",
            "Alınan yol ile yer değiştirmeyi ayırırsın; F_net = m · a uygularsın.",
            "Fizik bilimine giriş ve denklem çözme.",
            "Alınan yol tüm yörüngenin uzunluğudur (skaler); yer değiştirme ilk konumdan son konuma çizilen en kısa yönlü doğrudur (vektörel). Newton'un II. yasasına göre cisme net kuvvet etki ederse ivme kazanır: F_net = m · a.\n\nHareket hâlindeki cisimlerin konumu zamanla değişir ve bu değişim hız ile ifade edilir. Hızın zaman içindeki değişimi ise ivmeyi verir. İvme, net kuvvetin kütleye oranı olduğundan kuvvet uygulanan cismin hızı sürekli değişir. Sürtünme kuvveti ise hareketin yönüne zıt etki eder.",
            "Örnek: Doğuya 30 m, kuzeye 40 m yürüyen kişinin aldığı yol 70 m, yer değiştirmesi 50 m'dir.",
            "• Net kuvvet sıfırsa cisim duruyorsa durmaya, hareketliyse sabit hızlı hareketine devam eder (eylemsizlik).\n• Sürtünme kuvveti harekete veya hareket eğilimine zıt yöndedir.\n• İvme, hızın zaman içindeki değişimidir ve net kuvvetin kütleye oranına eşittir.",
            "• Sabit hızlı harekette net kuvvet var sanmak.\n• Alınan yol ile yer değiştirmeyi eşit saymak.",
            "Kütlesi 4 kg olan cisme 20 N net kuvvet etki ederse ivmesi kaç m/s² olur?", 2, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Başladığı noktaya geri dönen bir koşucunun yer değiştirmesi kaç metredir?", "Alınan yola eşit", "Sıfır", "Yolun yarısı", "Negatif", "B", "İlk ve son konum aynı olduğu için Δx = 0."),
                Q("5 kg kütleli cisme 15 N net kuvvet uygulanırsa ivmesi kaç m/s² olur?", "2", "3", "5", "10", "B", "a = F_net / m = 15 / 5 = 3 m/s²."),
                Q("Net kuvvet sıfır iken hareket hâlindeki cisim ne yapar?", "Hemen durur", "Sabit hızla hareketini sürdürür", "Sürekli hızlanır", "Yön değiştirir", "B", "Newton'un I. yasası (Eylemsizlik) gereği sabit hız korunur."),
                Q("10 saniyede hızı 20 m/s'den 50 m/s'ye artan bir otomobilin ivmesi kaç m/s² olur?", "2", "5", "3", "15", "C", "İvme, hızdaki değişimin geçen süreye oranıdır: (50 - 20) / 10 = 3 m/s² olduğundan doğru cevap C'dir.")
            ],
            [
                E("Sabit 20 m/s hızla 5 saniye giden araç kaç metre yol alır?", "x = v · t.", "100 m", "20 × 5 = 100 m."),
                E("2 kg'lık cisme aynı yönde 10 N ve 6 N kuvvet uygulanırsa ivmesi kaçtır?", "F_net = 16 N.", "8 m/s²", "a = 16 / 2 = 8 m/s²."),
                E("Bir kutuyu masa üzerinde yatay çektiğimizde sürtünme kuvveti hangi yönde etki eder?", "Sürtünme kuvveti her zaman hareketin veya hareket eğiliminin yönüne zettir.", "Hareket yönünün tersine etki eder.", "Cisim masa üzerinde sağa doğru hareket ediyorsa sürtünme kuvveti sola doğru etki eder; çünkü sürtünme yüzeylerin pürüzlülüğü nedeniyle hareketi engellemeye çalışır.")
            ]),

        Topic("tyt-fiz-03", "tyt-fizik", "İş, Güç ve Enerji",
            "Fiziksel iş, kinetik enerji, potansiyel enerji ve enerji korunumu.",
            "W = F · Δx ile işi hesaplarsın; mekanik enerji korunumu sorularını çözersin.",
            "Hareket ve kuvvet.",
            "Fiziksel anlamda iş yapılabilmesi için kuvvetin doğrultusunda yer değiştirme olmalıdır: W = F · Δx (birim Joule). Hareket enerjisi E_k = ½mv², yerçekimi potansiyel enerjisi E_p = mgh'dir. Sürtünmesiz ortamda toplam mekanik enerji korunur.\n\nBir kuvvet cismin yer değiştirmesi yönünde etki ediyorsa iş yapılmıştır. İş, kuvvet ile yer değiştirmenin çarpımı olarak hesaplanır. Cisimlerin hareket enerjisi ile konum enerjisi arasındaki dönüşüm, toplam mekanik enerjinin korunmasını sağlar. Güç ise birim zamanda yapılan işi gösterir.",
            "Örnek: 10 N kuvvetle cismi aynı yönde 4 m itersek W = 10 × 4 = 40 J iş yapılır. Güç P = W / t (Watt).",
            "• Kuvvet yer değiştirmeye dikse o kuvvet iş yapmaz.\n• Güç birim zamanda yapılan iştir.\n• İş, kuvvet ile yer değiştirmenin çarpımıdır ve sürtünmesiz sistemlerde mekanik enerji korunur.",
            "• Çantayı yatayda sabit hızla taşırken yerçekimine karşı iş yapıldığını sanmak.",
            "2 kg kütleli cisim yerden 5 m yükseklikte iken potansiyel enerjisi kaç J'dür (g = 10 m/s²)?", 3, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("20 N kuvvetle doğrultusunda 3 m yol aldırılan cisme kaç J iş yapılır?", "23 J", "40 J", "60 J", "120 J", "C", "W = 20 × 3 = 60 J."),
                Q("2 kg kütleli cismin 4 m/s hızdaki kinetik enerjisi kaç J'dür?", "8 J", "16 J", "32 J", "64 J", "B", "E_k = ½ × 2 × 4² = 16 J."),
                Q("Güç birimi aşağıdakilerden hangisidir?", "Newton", "Joule", "Watt", "Pascal", "C", "Güç birimi Watt (J/s)'tır."),
                Q("Kinetik enerjisi 200 J olan 4 kg kütleli cismin hızı kaç m/s'tir?", "10", "20", "5", "50", "A", "Kinetik enerji E = m · v² / 2 olduğundan v = karekök(2E / m) = karekök(400 / 4) = 10 m/s bulunur. Doğru cevap A'dir.")
            ],
            [
                E("120 J iş 6 saniyede yapılırsa güç kaç Watt olur?", "P = W / t.", "20 W", "120 / 6 = 20 W."),
                E("Sürtünmesiz ortamda serbest bırakılan cismin potansiyel enerjisi azalırken ne artar?", "Enerji dönüşümü.", "Kinetik enerjisi artar", "Toplam mekanik enerji korunur."),
                E("Bir elektrikli ısıtıcı elektrik enerjisini hangi enerjiye dönüştürür? Bir örnek vererek açıklayınız.", "Enerji dönüşümlerinde enerji yok olmaz, yalnızca biçim değiştirir.", "Elektrik enerjisini ısı enerjisine dönüştürür.", "Isıtıcı çalıştırıldığında elektrik enerjisi tüketilir ve telin ısınmasıyla ortama ısı enerjisi verilir; aynı şekilde bir fan elektrik enerjisini hareket enerjisine dönüştürür.")
            ]),

        Topic("tyt-fiz-04", "tyt-fizik", "Isı, Sıcaklık ve Hâl Değişimi",
            "Isı alışverişi, öz ısı, sıcaklık değişimleri ve hâl değişimi enerjileri.",
            "q = mcΔT ile ısıyı hesaplarsın; erime/buharlaşma enerjilerini uygularsın.",
            "İş, Güç ve Enerji.",
            "Isı, sıcaklık farkı olan iki ortam arasında aktarılan enerjidir; sıcaklık cisme özgü değildir. Öz ısı c = Q/(m·ΔT) özelliği, aynı maddenin kütlesiyle orantısız ısı almasını sağlar: suyun öz ısısı 4200 J/(kg·°C) olduğundan ısıyı iyi taşır.\n\nSıcaklık değişimi için Q = m·c·ΔT kullanılır. Hâl değişimi sırasında sıcaklık artmaz: erime ve buharlaşma sırasıyla erime ve buharlaşma gizli ısılarını gerektirir; donma ters süreçtir.\n\nIsı alışverişi üç yolla olur: iletme (katı), taşınım (sıvı/gaz), ışıma (boşlukta). Duyarlı ısı sensör değil, ölçülen enerji miktarıdır.\n\nSıcaklık, cisimlerin ortalama kinetik enerjisini gösterir. Isı ise sıcaklık farkı olan iki cisim arasında aktarılan enerjidir. Madde hâl değiştirirken aldığı veya verdiği ısıya rağmen sıcaklığı sabit kalır. Öz ısı, bir maddenin sıcaklığını 1 °C artırmak için gereken ısı miktarını ifade eder.",
            "Örnek 1: 0,5 kg suyu 20 °C artırma → Q = 0,5 × 4200 × 20 = 42.000 J.\nÖrnek 2: Buz 0 °C'de erirken sıcaklığı değişmez, yalnızca erime ısısı alır.\nÖrnek 3: Güneşten gelen ısı boşluktan ışıma ile gelir.",
            "• Hâl değişimi sırasında sıcaklık sabit kalır.\n• Öz ısı birim: J/(kg·°C).\n• Isı sıcaklıkla aynı şey değildir; ısı enerji, sıcaklık durum ölçüsüdür.\n• Hâl değişimi sırasında madde ısı alsa veya verse bile sıcaklığı sabit kalır.",
            "• Hâl değişiminde sıcaklığın da arttığını sanmak.\n• Q = mcΔT'de ΔT'yi yerine eski sıcaklığı koymak.",
            "1 kg suyun sıcaklığını 10 °C artırmak için gereken ısıyı bulunuz (c = 4200 J/(kg·°C)).", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("0 °C'deki 2 kg buz erimek için hangi koşulu sağlar?", "Sıcaklığı artar", "Sıcaklığı 0 °C'de sabit kalır", "Sıcaklığı -10 °C'ye düşer", "Buharlaşır", "B", "Hâl değişimi sırasında sıcaklık sabit kalır; erime ısısı alınır."),
                Q("Aşağıdakilerden hangisi ısı taşınım yoluyla yayılır?", "Güneşten gelen ısı", "Bakır çubuktaki ısı", "Su ve hava akıntıları", "Mikrodalga", "C", "Sıvı ve gaz hareketleri taşınımı sağlar."),
                Q("2 kg suyun sıcaklığını 5 °C artırmak için kaç joule ısı gerekir? (c = 4200)", "4200", "21.000", "42.000", "84.000", "C", "Q = 2 × 4200 × 5 = 42.000 J."),
                Q("Öz ısı değeri 840 J/(kg·°C) olan cisim sıcaklığını 30 °C azaltarak 25200 J ısı vermektedir. Cismin kütlesi kaç kg'dır?", "10", "1", "2", "84", "B", "Isı bağıntısı Q = m · c · Δt olduğundan m = Q / (c · Δt) = 25200 / (840 · 30) = 1 kg bulunur. Doğru cevap B'dir.")
            ],
            [
                E("Öz ısı nedir ve birimini yazınız.", "Kütleye göre ısı alımını düşünün.", "Bir kütlenin 1 °C artış için aldığı ısı; J/(kg·°C).", "c = Q/(mΔT); su için 4200 J/(kg·°C)."),
                E("Buharlaşma neden soğutucu etki yapar?", "Enerji yönünü düşünün.", "Sıvı hâlden gaz hâle geçerken çevreden gizli ısı alır.", "Buharlaşma ısısı çevreden çekildiğinden yüzey soğur."),
                E("Bir madde 0 °C'de erirken veya donarken sıcaklığı neden değişmez?", "Hâl değişimlerinde enerji tanecikler arasındaki bağları çözmek veya oluşturmak için harcanır.", "Hâl değişimi sırasında madde çevresiyle ısı alışverişi yapar fakat sıcaklığı sabit kalır.", "Erme ve donma sırasında eklenen veya çekilen ısı, madde taneciklerinin düzenini değiştirmeye harcanır; bu yüzden sıcaklık artmaz veya azalmaz.")
            ]),

        Topic("tyt-fiz-05", "tyt-fizik", "Basınç ve Kaldırma Kuvveti",
            "Katı ve sıvı basıncı, Pascal yasası ve Archimedes kaldırma kuvveti.",
            "P = F/A ve P = ρgh ile basıncı; kaldırma kuvvetini hesaplarsın.",
            "Isı, Sıcaklık ve Hâl Değişimi.",
            "Katı basıncı P = F/A (birim Pa = N/m²) ile bulunur; aynı kuvvet daha küçük alana uygulanırsa basınç artar (bıçak keskinliği).\n\nSıvı basıncı yalnızca derinlik ve öz kütleye bağlıdır: P = ρ·g·h. Sıvıların ilettiği basınç her yöne eşittir (Pascal yasası); hidrolik sistemler bu ilkeyi kullanır.\n\nArchimedes yasası: sıvıya batırılan cisme, cismin yer değiştirdiği sıvının ağırlığınca yukarı bir kuvvet etkir: F_k = ρ_sıvı · g · V. Kaldırma kuvveti cismin ağırlığından büyükse cisim yüzerek, küçükse batar.\n\nBasınç, birim yüzeye etki eden kuvvettir. Aynı kuvvet daha küçük bir yüzeye uygulandığında basınç artar. Sıvılarda basınç derinlikle doğru orantılı olarak büyür. Yer değiştirdiği sıvının ağırlığından daha büyük bir kuvvet almasına ise kaldırma kuvveti denir.",
            "Örnek 1: 200 N kuvvet, 0,5 m² alanda → P = 400 Pa.\nÖrnek 2: 2 m derinlikte su (ρ=1000, g=10) → P = 20.000 Pa.\nÖrnek 3: 0,01 m³ suya batırılan cisim → F_k = 1000 × 10 × 0,01 = 100 N.",
            "• Sıvı basıncı kütleye değil derinliğe bağlıdır.\n• Kaldırma kuvveti yer değiştirdiği sıvının ağırlığına eşittir.\n• Basınç alanla ters orantılıdır.\n• Basınç, kuvvetin yüzeye oranıdır ve sıvı içinde derinlik arttıkça büyür.",
            "• Basınçta alanı toplamak yerine bölmek.\n• Sıvı basıncında kütleyi kullanmak.\n• Kaldırma kuvvetini cismin ağırlığı sanmak.",
            "0,2 m² alana 600 N kuvvet uygulanırsa basınç kaç Pa olur?", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("0,04 m² alana 200 N kuvvet uygulanan yüzeydeki basınç kaç Pa'dır?", "500", "2000", "5000", "8000", "C", "P = F/A = 200 / 0,04 = 5000 Pa."),
                Q("Aynı derinlikte tuzlu su ile tatlı su için basınç nasıl değişir?", "Tuzlu suda daha azdır", "Tuzlu suda daha çoktur", "Eştir", "Öz kütleye bağlı değildir", "B", "P = ρgh; tuzlu suyun öz kütlesi büyük olduğundan basınç artar."),
                Q("Yer değiştirdiği sıvının ağırlığı kadar yukarı kuvvet veren yasa hangisidir?", "Pascal", "Archimedes", "Newton", "Ohm", "B", "Archimedes yasası: F_k = ρ·g·V."),
                Q("Bir yüzeyle zemin arasındaki kuvvet iki katına çıkarılıp yüzey alanı dört katına çıkarılsa basınç nasıl değişir?", "Değişmez", "İki katına çıkar", "Yarıya iner", "Dört katına çıkar", "C", "Basınç, kuvvetin yüzeye oranıdır; kuvvet iki katına çıkarılıp alan dört katına çıkarılsa basınç 2 / 4 = 1 / 2 katına yani yarıya iner. Doğru cevap C'dir.")
            ],
            [
                E("Bıçak neden keskin oldukça daha iyi keser?", "Basınç ile alanı ilişkilendirin.", "Aynı kuvvet daha küçük alanda uygulanınca basınç artar.", "P = F/A; A küçüldükçe P büyür."),
                E("Hacmi 0,005 m³ olan bir cismin suya tamamen batırıldığında aldığı kaldırma kuvvetini bulunuz.", "ρ_su = 1000 kg/m³, g = 10.", "50 N", "F_k = 1000 × 10 × 0,005 = 50 N."),
                E("Geniş tabanlı kar botları neden kar üzerine daha az batmamızı sağlar?", "Basınç hesabında yüzey alanı ile kuvvetin ilişkisini düşünün.", "Uygulanan basınç azaldığı için.", "Ağırlığımız aynı kalsa da geniş taban bu ağırlığı daha büyük bir alana yayar; basınç kuvvetin yüzeye oranı olduğu için uygulanan basınç düşer ve kar üzerine daha az batarız.")
            ]),

        Topic("tyt-fiz-06", "tyt-fizik", "Elektrik ve Manyetizma",
            "Elektrik akımı, direnç, Ohm yasası, manyetizma ve mıknatısların özellikleri.",
            "Ohm yasasıyla akım/gerilim/direnç ilişkisini kurar, temel mıknatıs olaylarını açıklarsın.",
            "Basınç ve Kaldırma Kuvveti.",
            "Elektrik akımı I = Q/t (birim Amper), gerilim V = W/q (Volt), direnç V = I·R ile Ohm yasasında birleşir: V = I·R. Seri bağlantıda dirençler toplanır, paralelde tersleri toplanır; seri devrede akım eşit, gerilim paylaşılır.\n\nMıknatısın kutupları (kuzey-güney) zıt kutuplar çeker, aynı kutuplar iter. Yer manyetizması pusulanın kuzeyi gösterir. İletken tel manyetik alan oluşturur (elektromıknatıs ilkesi); alan gücü akımla artar.\n\nMıknatıslarda manyetik alan çizgileri kuzey kutbundan çıkıp güney kutbundan girer; manyetik alanla manyetik alan çizgileri birbirini iter.\n\nMıknatıslar manyetik alan oluşturan cisimlerdir. Manyetik alan, manyetik kuvvetin etki ettiği bölgeyi ifade eder. İğneli pusulanın ucu, yer küresinin manyetik alanı nedeniyle kuzeyi gösterir. Üzerinden akım geçen telin çevresinde de manyetik alan oluşur.",
            "Örnek 1: 12 V, 4 Ω → I = 3 A.\nÖrnek 2: Seri 2Ω + 3Ω → R = 5 Ω.\nÖrnek 3: Manyetik alan çizgisi kuzeyden güneye gider.",
            "• Ohm yasasında birimler: V = A × Ω.\n• Seri dirençler toplanır, paralelde tersleri.\n• Mıknatıs alan çizgileri kapalı eğrilerdir.\n• Akım geçen telin çevresinde manyetik alan oluşur ve akım büyüdükçe alan güçlenir.",
            "• Akımı gerilimle karıştırmak.\n• Paralel dirençte toplamayı tersine yapmak.",
            "6 V gerilim uygulanan 3 Ω'lık teldeki akım kaç Amper'dir?", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("10 V gerilim, 5 Ω dirençli devrede akım kaç Amper'dir?", "0,5", "2", "5", "50", "B", "I = V/R = 10/5 = 2 A."),
                Q("2 Ω ve 3 Ω dirençlerin seri bağlı hâlinde toplam direnç kaçtır?", "1", "2,5", "5", "6", "C", "Seri: R = 2 + 3 = 5 Ω."),
                Q("Mıknatıslarla ilgili hangisi doğrudur?", "Aynı kutuplar çeker", "Zıt kutuplar iter", "Zıt kutuplar çeker", "Alan çizgileri kesintisizdir ama yönü yoktur", "C", "Zıt kutuplar çeker; aynı kutuplar iter."),
                Q("Üzerinden geçen akım büyütülen bir iletken telin etrafındaki manyetik alan nasıl değişir?", "Güçlenir", "Değişmez", "Sönümlenir", "Zayıflar", "A", "Tel çevresindeki manyetik alanın gücü üzerinden geçen akımla doğru orantılıdır; akım artırıldığında alan güçlenir. Doğru cevap A'dir.")
            ],
            [
                E("8 Ω'lık bir dirençten geçen akım 0,5 A ise gerilim kaç voltur?", "V = I·R.", "4 V", "0,5 × 8 = 4 V."),
                E("Seri bağlı 4 Ω ve 12 Ω dirençlerin toplamını ve paralel eşdeğerini bulunuz.", "Seri topla, paralelde tersleri topla.", "Seri 16 Ω; paralel 3 Ω", "Seri: 16; paralel: 1/(1/4+1/12) = 3 Ω."),
                E("İğneli pusulanın ucu neden kuzeyi gösterir?", "Yer küresinin de büyük bir mıknatıs gibi manyetik alanı olduğunu unutmayın.", "Yer küresinin manyetik alanı sayesinde.", "Yer manyetik alanının manyetik güney kutbu coğrafik kuzey kutbuna yakın olduğundan serbest dönebilen pusula iğnesi bu alana yönelir ve ucu coğrafi kuzeyi gösterir.")
            ]),

        Topic("tyt-fiz-07", "tyt-fizik", "Dalga Hareketleri",
            "Dalga türleri, periyot-frekans-dalga boyu ilişkisi ve ses dalgalarının özellikleri.",
            "v = λ·f ve T = 1/f ile dalga sorularını çözersin.",
            "Elektrik ve Manyetizma.",
            "Dalgalar enerji taşır, madde taşımaz. Boyuna dalgalarda titreşim yayılma yönüyle aynı, enine dalgalarda dikttir (ışık eninedir, ses boyunadır).\n\nİlişkiler: v = λ·f (hız = dalga boyu × frekans), T = 1/f (periyot), v = λ/T. Sesin hızı ortama bağlıdır: havada 340 m/s (yaklaşık), suda daha hızlıdır; boşlukta yayılmaz.\n\nSesin periyodu kısaldıkça (frekans arttıkça) tizleşir, genliği arttıkça şiddetlenir. Frekansı 20 Hz altı (infrasound) ve 20.000 Hz üstü (ultrasound) insan kulağı duymaz.\n\nDalgalar enerjiyi maddeyi yer değiştirmeden bir noktadan başka bir noktaya taşır. Dalga boyu, tekrar eden iki tepe noktası arasındaki uzaklıktır. Ses dalgaları yayılma ortamı gerektirdiği için boşlukta ilerleyemez. Bir ortamdan diğerine geçen dalganın frekansı sabit kalır.",
            "Örnek 1: 170 Hz ses, havada → λ = 340/170 = 2 m.\nÖrnek 2: f = 50 Hz → T = 0,02 s.\nÖrnek 3: Gölgede kalan cisim, dalga engeli aşabildiğinden yayılma gösterir.",
            "• Frekans ile periyot ters orantılıdır.\n• Ses hızı ortama bağlıdır, frekana değil.\n• Dalga boyu ile genlik aynı şey değildir.\n• Bir ortamdan diğerine geçen dalganın frekansı değişmez, yalnızca hızı ve dalga boyu değişir.",
            "• Frekansı periyot sanmak (T = 1/f tersi).\n• Sesin boşlukta yayıldığını düşünmek.",
            "200 Hz frekanslı bir dalganın periyotunu bulunuz.", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Frekansı 50 Hz olan dalganın periyodu kaç saniyedir?", "0,02", "0,2", "5", "50", "A", "T = 1/f = 1/50 = 0,02 s."),
                Q("Hızı 340 m/s olan sesin 170 Hz'teki dalga boyu kaç metredir?", "0,5", "2", "170", "340", "B", "λ = v/f = 340/170 = 2 m."),
                Q("Ses dalgaları için hangisi doğrudur?", "Boşlukta yayılır", "Enine dalgadır", "Boyuna dalgadır", "Hızı frekansla değişir", "C", "Ses madde ortamında boyuna yayılır; boşlukta yayılmaz."),
                Q("Sudan havaya geçen bir dalganın frekansı nasıl değişir?", "Sabit kalır", "Artar", "Azalır", "Önce artıp sonra sıfırlanır", "A", "Frekans dalganın kaynağına ait bir özelliktir; ortam değişse bile sabit kalır. Suda havaya geçerken hız arttığı için dalga boyu uzar, frekans değişmez. Doğru cevap A'dir.")
            ],
            [
                E("Bir dalganın dalga boyu 4 m, hızı 20 m/s ise frekansını bulunuz.", "f = v/λ.", "5 Hz", "20/4 = 5 Hz."),
                E("İnfrasound ile ultrasound'u frekans aralıklarıyla ayırınız.", "20 Hz sınırını düşünün.", "İnfrasound < 20 Hz, ultrasound > 20.000 Hz; insan kulağı 20-20.000 Hz aralığını duyar.", "Kulağın işitme sınırı aralığının altı ve üstüdür."),
                E("Ses dalgaları ile su dalgalarının yayılma ortamı açısından farkını iki cümleyle açıklayınız.", "Ses dalgalarının madde taneciklerine ihtiyaç duyduğunu hatırlayın.", "Ses dalgaları katı, sıvı ve gazlarda yayılır, boşlukta yayılmaz; su dalgaları ise sıvının yüzeyinde yayılır.", "Ses dalgaları titreşen taneciklerle ilerlediği için tanecik içeren her ortamda yol alabilir. Su dalgaları ise yüzeydeki taneciklerin hareketiyle oluşur.")
            ]),

        Topic("tyt-fiz-08", "tyt-fizik", "Optik",
            "Işığın düz yayılması, yansıma, kırılma, gölge ve merceklerin temel özellikleri.",
            "Yansıma/kırılma yasalarını uygular, düz ve çukur merceğin görüntü özelliklerini belirlersin.",
            "Dalga Hareketleri.",
            "Işık düz yayılır; gölgenin oluşumunu açıklar. Yansımada gelme açısı = yansıma açısı. Kırılmada ışık bir ortamdan diğerine geçerken yön değiştirir: suda daha yavaş, havaya girince kırılma normalinden uzaklaşır (kalın ortamdan inceye geçerken normalden uzaklaşır).\n\nDüz mercek odak noktasında gelen ışıkları birleştirir (odak uzaklığı f), görüntü her zaman gerçek ve ters olur (kamera, göz). Çukur mercek ışığı yayar, görüntü sanal ve düz olabilir (büyüteç).\n\nRefraktör (ışık hızını değiştiren ortam) kavramı: ışık hızı ortama göre değişir, frekansı sabit kalır.\n\nIşık bir enerji türüdür ve bir ortamdan diğerine geçerken hızı değişebilir. Düzlem aynada oluşan görüntü diktir, sanaldır ve cisimle aynı büyüklüktedir. Yansıma sırasında ışığın geldiği ortam ile gittiği ortam aynı kalır. Beyaz ışık, farklı renklerin birleşiminden oluşur.",
            "Örnek 1: Ayna önünde 40° ile gelen ışık 40° ile yansır.\nÖrnek 2: Çukur mercekte cisim odak noktasının dışındaysa görüntü ters ve küçüktür.\nÖrnek 3: Gölge, ışığın düz yayılmasıyla oluşur.",
            "• Yansımada açılar normalden ölçülür.\n• Düz mercek görüntüyü ters verir; çukur mercek sanal.\n• Kırılmada ışık hızı değişir, frekans sabit kalır.\n• Düzlem aynada oluşan görüntü diktir, sanaldır ve cisimle aynı büyüklüktedir.",
            "• Açıyı yüzeyden ölçmek (normalden ölçülür).\n• Düz merceği çukurla karıştırmak.",
            "Yüzeye 30° ile gelen ışığın yansıma açısını bulunuz.", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Bir aynaya normalden 25° ile gelen ışığın yansıma açısı kaç derecedir?", "25°", "50°", "65°", "125°", "A", "Gelme = yansıma açısı: 25°."),
                Q("Düz mercekle oluşturulan görüntü için hangisi doğrudur?", "Her zaman sanal ve diktir", "Gerçek ve ters olabilir", "Her zaman küçük olur", "Odak noktasında oluşur", "B", "Düz mercek, odak dışındaki cisimler için gerçek ve ters görüntü verir."),
                Q("Işığın sudan havaya çıkarken kırılması nasıl olur?", "Normalden uzaklaşır", "Normalden yaklaşır", "Yön değiştirmez", "Yansır", "A", "Kalın ortamdan inceye geçerken normalden uzaklaşır."),
                Q("Düzlem aynada oluşan görüntü için hangisi doğrudur?", "Diktir, sanaldır ve cisimle aynı büyüklüktedir", "Diktir ve gerçektir", "Ters ve sanal görüntüdür", "Cismin daima küçüğüdür", "A", "Düzlem aynada görüntü aynanın arkasında sanal olarak oluşur, diktir ve cisimle aynı büyüklüktedir. Doğru cevap A'dir.")
            ],
            [
                E("Gölgenin oluşumunu optik olayla açıklayınız.", "Işığın yayılma yönünü düşünün.", "Işık düz yayıldığından opak cismin arkasında ışık ulaşmaz; gölge oluşur.", "Düz yayılma + opaklık = gölge."),
                E("F = 10 cm olan düz mercekte 20 cm ötedeki cismin görüntüsü nasıl oluşur?", "2f kuralı: 20 cm = 2f sınırında.", "Gerçek, ters ve boyutu eşittir (2f'de görüntü boyutu eşittir).", "cisim > f: gerçek; cisim = 2f: ters ve eşit boyutlu."),
                E("Kırmızı ışık ile mavi ışık sudan geçerken hangisi daha çok kırılır? Neden?", "Kırılma miktarının dalga boyu ile ilişkisini hatırlayın.", "Mavi ışık daha çok kırılır.", "Mavi ışığın dalga boyu kırmızıdan daha kısadır ve frekansı daha yüksektir; kırılma indeksi frekansla arttığı için mavi ışık yolundan daha çok sapar.")
            ]),

        // ---------------- TYT KİMYA ----------------
        Topic("tyt-kim-01", "tyt-kimya", "Atom ve Periyodik Sistem",
            "Atom altı parçacıklar, izotop, katman dizilimi ve periyodik tablo grupları.",
            "Proton/nötron/elektron sayılarını bulursun; katman dizilimiyle periyot ve grup belirlersin.",
            "Temel dört işlem.",
            "Nötr bir atomda proton sayısı = elektron sayısıdır. Kütle numarası = proton + nötron sayısıdır. İlk 20 elementte katman sayısı periyodu, son katmandaki değerlik elektron sayısı (Helyum hariç) A grubu numarasını verir.\n\nAtom; proton (+), nötron (0) ve elektrondan (-) oluşur. Periyodik sistem atom numarasına göre düzenlenir: periyotlar elektron katmanı sayısını, gruplar son katman (valans) elektronunu gösterir. Grup I A alkali metaller, VII A halojenler, VIII A soy gazlardır. Aynı grupta tepkime özellikleri benzerdir; periyotta soldan sağa elektronegatiflik artar. Periyodik yasa, elementlerin özelliklerinin atom numarasının periyodik fonksiyonu olduğunu söyler.",
            "Örnek: ₁₁Na → 2) 8) 1) → 3. periyot 1A grubu (metal).",
            "• Proton sayısı elementin kimliğini belirler.\n• ₂He son katmanında 2 elektron olmasına rağmen soygazdır (8A).\n• Grup numarası valans elektronunu, periyot numarası katman sayısını verir.",
            "• Helyumu 2A grubu sanmak.\n• Katyon oluşurken proton sayısının değiştiğini sanmak (elektron verilir).",
            "₁₇Cl elementinin periyodik sistemdeki yerini bulunuz.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Proton sayısı 12, nötron sayısı 12 olan atomun kütle numarası kaçtır?", "12", "24", "36", "0", "B", "Kütle numarası = proton + nötron = 24."),
                Q("Katman dizilimi 2) 8) 6) olan nötr element hangi gruptadır?", "2A", "4A", "6A", "8A", "C", "Son katmandaki 6 elektron nedeniyle 6A grubudur."),
                Q("Aynı elementin farklı nötron sayılı atomlarına ne ad verilir?", "İzoton", "İzobar", "İzotop", "Allotrop", "C", "Protonları aynı, nötronları farklı atomlar izotoptur."),
                Q("Periyodik tabloda aynı grupta bulunan elementlerin ortak özelliği nedir?", "Aynı kütle", "Benzer tepkime davranışı", "Aynı renk", "Aynı erime noktası", "B", "Valans elektronu sayısı aynı olduğu için tepkimeler benzerdir.")
            ],
            [
                E("₁₃Al elementinin katman dizilimini ve periyot/grubunu yazınız.", "2) 8) 3).", "3. periyot 3A", "3 katman = 3. periyot, 3 değerlik elektronu = 3A."),
                E("Nötr X atomu 2 elektron verirse yükü ne olur?", "Elektron eksi yüklüdür.", "+2", "2 elektron verilince +2 yüklü katyon olur."),
                E("17 numaralı elementin grubunu ve beklenen davranışını yazınız.", "Grup VII A.", "Klor, VII A (halojen) grubundadır; elektron alarak tepkimeye girer.", "Grup numarası, tepkime davranışının tahminini sağlar.")
            ]),

        Topic("tyt-kim-02", "tyt-kimya", "Kimyasal Türler Arası Etkileşimler",
            "İyonik bağ, kovalent bağ ve zayıf etkileşimler (Hidrojen bağı, Van der Waals).",
            "Metal-ametal ile ametal-ametal bağlarını ayırırsın; polar/apolar yapıyı tanırsın.",
            "Atom ve periyodik sistem.",
            "Güçlü etkileşimler (kimyasal bağlar) iyonik, kovalent ve metalik bağdır. Metal + ametal elektron alışverişiyle iyonik bağ, ametal + ametal elektron ortaklaşmasıyla kovalent bağ kurar. H atomunun F, O, N atomlarından birine doğrudan bağlı olduğu moleküller arasında hidrojen bağı görülür.\n\nİyonik bağ, metal ile ametel arasında elektron alışverişiyle oluşur ve sonuçta elektron alışverişi sonucu oluşan iyonlar zıt yüklerle çekilir. Kovalent bağ ise ametaller arasında elektronların ortaklaşılmasıyla kurulur. Metalik bağda ise metaller arasında serbest elektronlar (elektron denizi) bulunur ve bu elektronlar tüm metal yapısında serbestçe dolaşır; bu yüzden metaller elektriği ve ısıyı iyi iletir.",
            "Örnek: NaCl iyonik, H₂O polar kovalenttir ve molekülleri arasında hidrojen bağı vardır.",
            "• Aynı ametal atomları arası bağ apolar kovalenttir (O₂, N₂).\n• Zayıf etkileşimler fiziksel hâl değişimlerinde kopar.\n• İki metal arasındaki bağ metaliktir; serbest elektronlar iletimi sağlar.",
            "• HCl içinde hidrojen bağı olduğunu sanmak (Cl, F-O-N grubunda değildir).",
            "CO₂ ve NH₃ bileşiklerinin bağ türünü belirleyiniz.", 2, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Metal ve ametal atomları arasında elektron alışverişiyle hangi bağ oluşur?", "Kovalent", "İyonik", "Hidrojen", "Metalik", "B", "Elektron alışverişi iyonik bağ oluşturur."),
                Q("Aşağıdakilerden hangisinde moleküller arası hidrojen bağı vardır?", "CH₄", "HCl", "H₂O", "CO₂", "C", "H, O'ya doğrudan bağlı olduğu için H₂O molekülleri arası hidrojen bağı içerir."),
                Q("Ametaller arasında elektron ortaklaşmasıyla kurulan bağ hangisidir?", "İyonik bağ", "Kovalent bağ", "Dipol-dipol", "London", "B", "Ortaklaşa elektron kullanımı kovalent bağdır."),
                Q("Aşağıdakilerden hangisi metalik bağ örneğidir?", "NaCl kristali", "Su molekülü", "Bakır telindeki bağ", "Metan gazındaki bağ", "C", "Bakır gibi bir metalde atomlar arasında serbest elektronlar paylaşıldığından metalik bağ vardır.")
            ],
            [
                E("MgO bileşiğindeki güçlü etkileşim türü nedir?", "Mg metal, O ametal.", "İyonik bağ", "Metal-ametal elektron alışverişi."),
                E("Hidrojen bağı için H hangi üç atomdan birine bağlı olmalıdır?", "FON kuralı.", "F, O veya N", "Flor, Oksijen veya Azot."),
                E("Metallerin elektriği iletmesinin bağla ilişkisini açıklayınız.", "Serbest elektronların rolünü anlat.", "Metalik bağdaki serbest elektronlar yükü taşır.", "Metalik bağda serbest elektronlar bulunduğundan uygulanan gerilimde yük taşınır ve elektrik iletir.")
            ]),

        Topic("tyt-kim-03", "tyt-kimya", "Maddenin Hâlleri",
            "Katı, sıvı, gaz, plazma; buhar basıncı, kaynama noktası ve viskozite.",
            "Hâl değişimlerini ve kaynama noktası-buhar basıncı ilişkisini açıklarsın.",
            "Kimyasal türler arası etkileşimler.",
            "Moleküller arası çekim kuvveti arttıkça sıvının viskozitesi ve kaynama noktası artar, aynı sıcaklıkta buhar basıncı azalır. Kaynama, sıvının buhar basıncının dış basınca eşit olduğu anda başlar.\n\nKatıdan sıvıya geçiş erime, sıvıdan gaza geçiş buharlaşma, katıdan doğrudan gaza geçiş süblimleşmedir. Erime ve kaynama gibi hâl değişimlerinde sıcaklık sabit kalır; sıcaklık yükselirken madde hâl değiştirir ve enerji harcanır. Moleküller arası çekim kuvveti ne kadar güçlüyse erime ve kaynama noktası o kadar yüksek olur.",
            "Örnek: Dağ tepesinde dış basınç düşük olduğundan su 100°C'nin altında kaynar.",
            "• Buharlaşma her sıcaklıkta yüzeyde, kaynama belirli sıcaklıkta sıvının her yerinde olur.\n• Sıcaklık arttıkça sıvının viskozitesi azalır.\n• Hâl değişim sırasında sıcaklık sabit kalır; sıcaklık değişimi yalnızca tek hâlde görülür.",
            "• Kaynama sırasında saf sıvının sıcaklığının artmaya devam ettiğini sanmak.",
            "Aynı sıcaklıkta gliserin sudan daha akışkan değilse hangisinin viskozitesi büyüktür?", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sıvıların akmaya karşı gösterdiği dirence ne ad verilir?", "Özkütle", "Viskozite", "Buhar basıncı", "Esneklik", "B", "Akmaya karşı direnç viskozitedir."),
                Q("Dış basınç azaldığında saf bir sıvının kaynama noktası nasıl değişir?", "Artar", "Azalır", "Değişmez", "Sıfır olur", "B", "Daha düşük buhar basıncı yeterli olacağından kaynama noktası düşer."),
                Q("Buharlaşma için hangisi doğrudur?", "Sadece 100°C'de olur", "Sıvının yüzeyinde her sıcaklıkta gerçekleşir", "Dış basınca hiç bağlı değildir", "Kimyasal değişimdir", "B", "Buharlaşma her sıcaklıkta sıvı yüzeyinde gerçekleşir."),
                Q("Buz 0 °Cde erirken sıcaklık nasıl değişir?", "Sürekli yükselir", "Sürekli düşer", "Sabit kalır", "Önce yükselir sonra düşer", "C", "Erime bir hâl değişimdir; bu sırada harcanan enerji bağları çözer, sıcaklık sabit kalır.")
            ],
            [
                E("Katıdan doğrudan gaza geçişe ne ad verilir?", "Örn. naftalin.", "Süblimleşme", "Sıvı faza uğramadan gaza geçiş."),
                E("Moleküller arası çekim kuvveti büyük olan sıvının kaynama noktası nasıl olur?", "Daha fazla enerji gerekir.", "Yüksek olur", "Bağları koparmak için yüksek sıcaklık gerekir."),
                E("Suyun 100 °Cde buharlaşırken sıcaklığının neden sabit kaldığını açıklayınız.", "Hâl değişiminde enerjinin rolünü anlat.", "Enerji bağları çözmeye harcanır.", "Buharlaşma için harcanan enerji moleküller arasındaki bağları çözer; bu yüzden sıcaklık artmaz, sabit kalır.")
            ]),

        Topic("tyt-kim-04", "tyt-kimya", "Kimyasal Denklemler ve Tepkime Türleri",
            "Denklem denkleştirme, tepkime türleri ve basit stokiyometrik oranlar.",
            "Kimyasal denklemi denkleştirir, tepkime türlerini ayırt edersin.",
            "Maddenin Hâlleri.",
            "Kimyasal denklemde atom sayısı korunur; önce metal, sonra oksijen, en sonda hidrojen denkleştirilir (HOCIO kuralı: hidrojen, oksijen, klor, iyonlar, diğerleri). Denklemde katsayılar mol oranını verir.\n\nTepkime türleri: birleşme (A + B → AB), ayrışma (AB → A + B), yer değiştirme (A + BC → AC + B), oksidasyon-redüksiyon (elektron alışverişi). Sönmeme tepkimesi (asit + metal karbonat → tuz + su + karbondioksit) tipik bir ayrışma/yer değiştirme örneğidir.\n\nDenklemdeki katsayılar aynı zamanda kütle oranını da verir; mol oranı = katsayı oranı.\n\nKimyasal tepkimeler türlerine ayrılır: birleşme, ayrışma, yer değiştirme ve çift yer değiştirme. Birleşmede iki veya daha fazla madde birleşip tek bir ürün verir: 2Mg + O₂ → 2MgO. Ayrışmada tek madde parçalanır, yer değiştirmede bir element diğerinin yerini alır. Denklem denkleştirirken atom sayıları her iki tarafta eşitlenir.",
            "Örnek 1: 2H₂ + O₂ → 2H₂O (2 mol H₂, 1 mol O₂ ile 2 mol H₂O).\nÖrnek 2: Fe + CuSO₄ → FeSO₄ + Cu (yer değiştirme).\nÖrnek 3: CaCO₃ → CaO + CO₂ (ayrışma, ısı ile).",
            "• Denklemde atom sayısı iki tarafta eşittir.\n• Katsayılar mol oranını gösterir; alt indirgenler korunur.\n • Tepkime öncesi kütlen toplamı tepkime sonrası eşittir.\n• Reaktan ve ürünlerdeki atom sayılarını eşitle; birleşmede birden çok madde tek ürün verir.",
            "• Denklemi denkleştirirken alt indirgenleri değiştirmek.\n• Katsayıları mol ile karıştırmak (H₂O'daki 2, H atomu sayısıdır, katsayı değil).",
            "4 g hidrojen, 32 g oksijenle tam tepkime verirse kaç gram su oluşur?", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("2H₂ + O₂ → 2H₂O denkleminde H₂ ile O₂ mol oranı kaçtır?", "1:1", "2:1", "1:2", "4:1", "B", "Katsayılar 2 ve 1 → oran 2:1."),
                Q("Aşağıdakilerden hangisi yer değiştirme tepkimesidir?", "2H₂ + O₂ → 2H₂O", "CaCO₃ → CaO + CO₂", "Fe + CuSO₄ → FeSO₄ + Cu", "H₂O → H₂ + O₂", "C", "Serbest metal, tuzdaki metali yerinden iter."),
                Q("CaCO₃ kireçtaşının ısıtılması hangi tepkime türüdür?", "Birleşme", "Ayrışma", "Yer değiştirme", "Nötrleşme", "B", "Tek madde iki ürüne ayrılır."),
                Q("2Mg + O₂ → 2MgO tepkimesi hangi türdendir?", "Ayrışma", "Yer değiştirme", "Birleşme", "Çift yer değiştirme", "C", "İki ayrı madde birleşerek tek bir ürün oluşturduğundan birleşme tepkimesidir.")
            ],
            [
                E("Aşağıdaki denklemi denkleştiriniz: __Fe + __O₂ → __Fe₃O₄", "Önce Fe, sonra O.", "3Fe + 2O₂ → Fe₃O₄", "Fe sayısı3, O sayısı 4 → 2 O₂ ile dört oksijen sağlanır."),
                E("Nötrleşme tepkimesinin tipik örnek kalıbını yazınız.", "Asit + baz.", "Asit + baz → tuz + su (ör. HCl + NaOH → NaCl + H₂O).", "İyon alışverişiyle su ve tuz oluşur."),
                E("3Fe + 2O₂ → Fe₃O₄ tepkimesinin türünü yazıp açıklama yapınız.", "Reaktan sayısına bak.", "Birleşme tepkimesidir.", "İki reaktan birleşerek tek ürün verdiği için bu tepkime birleşmedir.")
            ]),

        Topic("tyt-kim-05", "tyt-kimya", "Karışımlar ve Derişim",
            "Homojen/karma karışımlar, saf maddeler ve kütle-hacimce derişim hesapları.",
            "Karışımları ayırır, derişim hesaplarını çözümlersin.",
            "Kimyasal Denklemler ve Tepkime Türleri.",
            "Saf madde tek cinsten atom/molekülden oluşur (altın, su). Karışım iki veya daha fazla maddenin kimyasal değişim olmadan birleşimidir. Homojen karışım (çözelti) her yerde aynıdır (tuzlu su); karmejen her yerde farklıdır (salata).\n\nAyrılma yöntemleri: eleme (katı-katı), damıtma (sıvı-sıvı, kaynama farkı), manyetik ayırma (manyetik olmayan), süzme (katı-sıvı), kromatografya (renkli bileşenler).\n\nKütlece derişim = (çözünen kütlesi / çözelti kütlesi) × 100. Hacimce derişim = (çözünen hacmi / çözelti hacmi) × 100. Çözelti hazırlarken kütle korunur: 10 g tuz + 90 g su = 100 g %10 çözelti.\n\nDerişim, bir çözeltide çözünenin miktarının tüm çözeltiye oranını gösterir. Kütlece derişim çözünen kütlesinin çözelti kütlesine oranıdır ve yüzdeyle ifade edilir. Mol kesri ise çözünenin mol sayısının tüm çözeltinin mol sayısına oranıdır: mol kesri = çözünen mol / (çözünen mol + çözücü mol). İki ölçüm de çözeltinin konsantrasyonunu farklı yönlerden tanımlar.",
            "Örnek 1: 10 g tuz, 90 g suda → %10 kütlece derişim.\nÖrnek 2: Hava homojen karışımdır; yağ ile suyun karışımı karmejen örnektir.\nÖrnek 3: Manyetik demir tozunu kumdan ayırma: mıknatıs.",
            "• Derişim paydası çözeltinin kütlesidir (çözünen + çözücü).\n• Homojen karışım her noktasında aynı örnektir.\n• Ayrılma yöntemi maddenin fiziksel özelliğine göre seçilir.\n• Mol kesri için çözüneni tüm mola böl; kütlece derişimde ise çözüneni çözeltinin tüm kütlesine böl.",
            "• Paydada yalnızca çözücüyü almak.\n• Karışımı saf madde sanmak.",
            "50 g suda 10 g şeker eritilirse çözeltinin kütlece derişimi kaçtır?", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("10 g tuz, 90 g suda eritilirse çözeltinin kütlece derişimi kaçtır?", "%5", "%10", "%11", "%90", "B", "(10 / 100) × 100 = %10."),
                Q("Aşağıdakilerden hangisi karmejen karışımdır?", "Tuzlu su", "Hava", "Çelik alaşımı", "Salata", "D", "Her noktasında farklı görünür ve fazlara ayrılabilir."),
                Q("Sıvı-sıvı karışımların ayrılmasında en sık kullanılan yöntem hangisidir?", "Eleme", "Damıtma", "Manyetik ayırma", "Süzme", "B", "Kaynama noktası farkı damıtmada kullanılır."),
                Q("Çözücü 20 mol, çözünen 5 mol olan çözeltinin mol kesri kaçtır?", "0,1", "0,2", "0,25", "4", "B", "Mol kesri = 5 / (5 + 20) = 5 / 25 = 0,2 bulunur.")
            ],
            [
                E("40 g suda 10 g şeker eritilirse derişimi bulunuz.", "Çözelti kütlesi = 40 + 10.", "%20", "(10/50) × 100 = %20."),
                E("Damıtma yöntemini hangi karışıma uygularsınız ve neden?", "Kaynama noktasını düşünün.", "Sıvı-sıvı karışıma; kaynama noktaları farklı olduğundan buharlaştırıp soğutulur.", "Örn. su + alkol karışımı."),
                E("Çözünen 3 mol, çözücü 12 mol olan çözeltinin mol kesrini hesaplayınız.", "Çözüneni tüm mola böl.", "0,2", "Toplam mol = 3 + 12 = 15; mol kesri = 3 / 15 = 0,2 bulunur.")
            ]),

        Topic("tyt-kim-06", "tyt-kimya", "Asitler, Bazlar ve Tuzlar",
            "Asit/baz özellikleri, pH ölçeği, nötrleşme ve günlük hayattaki örnekleri.",
            "Asit-baz özelliklerini, pH değerini ve nötrleşmeyi açıklarsın.",
            "Karışımlar ve Derişim.",
            "Asitler mavi turnusolu kırmızıya çevirir, tadı ekşidir, metallerle hidrojen gazı verir. Bazlar kırmızıyı maviye çevirir, sabunludur, yağları çözer. İkisi de pH ölçerle ölçülen asitlik/bazlık derecesi verir.\n\npH = -log[H⁺]; pH < 7 asidik, = 7 nötr, > 7 baziktir. Güçlü asitler tam iyonlaşır (HCl), zayıflar kısmen (sirke asetiği). Nötrleşme: asit + baz → tuz + su; çıkan tuz nötr olabilir (NaCl) veya hidrolizle asidik/bazik olabilir.\n\nGünlük hayat: limon (sitrik asit), süt (laktik asit), diş macunu (bikarbonat), amonyaklı temizlik (baz).\n\nAsitler suda H⁺ iyonu, bazlar OH⁻ iyonu verir. pH ölçeği 0 ile 14 arasında değişir; 7 nötr, 7den küçük asitik, 7den büyük baziktir. Asit-baz göstergeleri ortamın pHına göre renk değiştirir: fenol ftaleyi bazik ortamda pembe, asitik ortamda renksiz kalır. Nötrleşmede asit ve baz tepkimeye girip tuz ve su oluşturur.",
            "Örnek 1: pH 3 çözelti [H⁺] = 10⁻³ M'dir.\nÖrnek 2: HCl + NaOH → NaCl + H₂O.\nÖrnek 3: Muz ekşidir çünkü organik asit içerir.",
            "• pH 7 nötrün noktası, 0'a yakın güçlü asit, 14'e yakın güçlü baz.\n• Nötrleşmede asit ve baz eşit molda birleşir.\n• Asit metalin üzerinde hidrojen kabarcığı verir (metal reaktif olmalı).\n• pH 7nin altında asitik, üstünde baziktir; gösterge renk değiştirerek pHı işaret eder.",
            "• pH'ı asit/baz miktarıyla karıştırmak (derişim de etkiler ama pH ölçütü iyon derişimidir).\n• Nötrleşmede tuzun asidik/bazik olduğunu unutmak.",
            "pH değeri 4 olan bir çözelti için hangisi doğrudur?", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("pH değeri 4 olan çözelti için hangisi doğrudur?", "Nötrdür", "Asidiktir", "Baziktir", "Tuz çözeltilerinin tümü pH 7'dir", "B", "pH < 7 asidiktir."),
                Q("Aşağıdakilerden hangisi baz örneğidir?", "Sirke", "Limon suyu", "Amonyak", "Karbonik asit", "C", "Amonyak (NH₃) baziktir; mavi turnusolu kırmızıya çevirir."),
                Q("HCl + NaOH tepkimesinin ürünleri nelerdir?", "H₂ + NaClO", "NaCl + H₂O", "NaH + ClOH", "H₂O + Cl₂", "B", "Nötrleşme: tuz (NaCl) ve su oluşur."),
                Q("Fenol ftaleyi asitik bir çözeltide hangi renkte görünür?", "Pembe", "Mavi", "Sarı", "Renksiz", "D", "Fenol ftaleyi yalnız bazik ortamda pembe renk alır; asitik çözeltide renksizdir.")
            ],
            [
                E("Asitlerin metal üzerindeki ortak özelliğini yazınız.", "Hidrojen düşünün.", "Hidrojen gazı kabarcıkları verirler (aktif metallerde).", "Örn. Zn + 2HCl → ZnCl₂ + H₂."),
                E("pH 9 ve pH 12 çözeltilerinden hangisi daha güçlü bazdır?", "pH arttıkça bazlık artar.", "pH 12", "Bazlık [OH⁻] ile artar; pH 12 daha baziktir."),
                E("pH değeri 3 olan bir çözelti için asit mi baz mı olduğunu gerekçesiyle yazınız.", "pH ölçeğinde 7 sınırı.", "Asittir; pH 7den küçüktür.", "pH 7den küçük tüm çözeltiler asitiktir; bu çözüm asittir.")
            ]),

        Topic("tyt-kim-07", "tyt-kimya", "Doğal Kaynaklar ve Çevre Kimyası",
            "Hava kirliliği, asit yağmuru, sera etkisi, ozon tabakası ve su kirliliği.",
            "Çevre sorunlarının kimyasal nedenlerini ve sonuçlarını açıklarsın.",
            "Asitler, Bazlar ve Tuzlar.",
            "Hava kirleticileri: SO₂ ve NOₓ asit yağmuru oluşturur (H₂SO₄, HNO₃), binaları ve ormanları aşındırır. CO ve VOC'ler insan sağlığını etkiler. Asit yağmuru pH'sı normal yağmurdan (5,6) düşüktür.\n\nSera etkisi: CO₂, CH₄ ve su buharı ısıyı hapseder; fosil yakıt yakımı artışıyla güçlenir, küresel ısınmaya yol açar. Ozon (O₃) tabakası UV'yi tutar; CFC'ler ozonu parçalar (ozon delinmesi).\n\nSu kirliliği: deterjanlardaki fosfatlar ötrofikasyona (alg patlaması) yol açar; ağır metaller biyobirikim yapar. Çözümler: arıtma, yenilenebilir enerji, azaltma- yeniden kullanım-geri dönüşüm.\n\nSu kirliliği biyolojik, kimyasal ve fiziksel olmak üzere üç türlüdür. Biyolojik kirlilik, mikroorganizma içeren atık suların su kaynaklarına boşaltılmasıyla oluşur ve hastalık taşır. Kimyasal kirlilik sanayi atıkları ve zirai ilaçlarla, fiziksel kirlilik ise çöp ve tortularla ortaya çıkar. Kirliliği önlemek için arıtma tesisleri ve düzenli atık kontrolü şarttır.",
            "Örnek 1: SO₂ + H₂O → H₂SO₃ (asit yağmuru kaynağı).\nÖrnek 2: CO₂ artışı sera etkisini güçlendirir.\nÖrnek 3: CFC'ler ozon molekülünü parçalar.",
            "• Asit yağmuru SO₂/NOₓ kaynaklıdır, kirletici gazların kendisi değil.\n• Sera etkisi doğal olarak vardır; sorun dengenin bozulmasıdır.\n• Atık suların boşaltılmasıyla oluşan kirlilik biyolojiktir; hastalık mikroorganizmalarla taşınır.",
            "• Ozon delinmesi ile sera etkisini karıştırmak.\n• Asit yağmurunu yalnızca asit sıvısı sanmak (gazların suyla reaksiyonu sonucudur).",
            "Asit yağmurunun oluşumunda rol oynayan iki gazı yazınız.", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Asit yağmurunun oluşumuna neden olan gazlar hangileridir?", "CO₂ ve O₂", "SO₂ ve NOₓ", "CH₄ ve N₂", "H₂ ve He", "B", "Kükürt ve azot oksitleri suyla birleşip asit oluşturur."),
                Q("Ozon tabakasını incelten madde hangisidir?", "Karbon dioksit", "Amonyak", "CFC'ler", "Oksijen", "C", "Kloroflorokarbonlar ozonu parçalar."),
                Q("Sera etkisinin güçlenmesiyle beklenen sonuç nedir?", "Küresel ısınma", "Ozon delinmesi", "Asit yağmuru", "Su kirliliği", "A", "Isının hapsedilmesi sıcaklık artışına yol açar."),
                Q("Aşağıdakilerden hangisi biyolojik su kirliliğine örnektir?", "Fabrika atığının dereye boşaltılması", "Arıtma çamurunun tarlaya serilmesi", "Atık suların kaynak suyuna verilmesi", "Plastiğin denize atılması", "C", "İçerisinde mikroorganizma bulunan atık suların su kaynakına verilmesi biyolojik kirlilik yapar.")
            ],
            [
                E("Ötrofikasyonun nedir ve neden olur?", "Fosfat/azot düşünün.", "Suyun besin maddesi zenginleşip alg patlaması yaşaması; fosfatlı atıklardan.", "Algler oksijeni tüketir, canlılar ölür."),
                E("Asit yağmuruna karşı alınabilecek iki önlemi yazınız.", "Kaynak ve teknoloji.", "Fosil yakıt kullanımını azaltmak, baca gazı arıtımı (desülfürizasyon).", "Kaynağında SO₂/NOₓ tutulması etkilidir."),
                E("Su kirliliğini önlemek için uygulanan iki önlemi yazınız.", "Arıtma ve denetim üzerinden düşün.", "Atık suları arıtmak, denetimleri sıkılaştırmak.", "Atık sular arıtma tesislerinden geçirilir ve deşarj noktaları düzenli olarak denetlenir.")
            ]),

        Topic("tyt-kim-08", "tyt-kimya", "Kimya Bilimi ve Laboratuvar Güvenliği",
            "Kimyasal simgeler, laboratuvar ölçü aletleri, güvenlik kuralları ve atık yönetimi.",
            "Simge/denklem okur, ölçme aletini doğru kullanır, güvenlik kurallarını uygularsın.",
            "Doğal Kaynaklar ve Çevre Kimyası.",
            "Kimyasal simge: element simgeleri Latincedir (Na = natrium, K = kalium); alt indirgen altta yazılır (CO₂, H₂O). Mol, 6,02×10²³ parçacık (Avogadro sayısı) demektir ve kütle-atom sayısı köprüsüdür.\n\nÖlçme aletleri: dereceli silindir (hacim, ±0,1 mL), beher (karıştırma, ısıtmaya uygun değil), balon oranı (derinlikli ölçüm), terazi (kütle), pipet (hassas hacim). Okumada göz seviyesi alınır; menisküsün alt kenarı okunur.\n\nGüvenlik: gözlük + önlük zorunlu, koklanacak madde avuçla üflenir, bilinmeyen madde tadılmaz, asit suya değil su aside eklenir (ısınma), atıklar ayrılır (organik/asidik/kimyasal), olay anında duş-göz yıkama kullanılır.\n\nLaboratuvarda sıvıların hacmi dereceli silindir, kütlesi terazi, sıcaklığı termometre ile ölçülür. Ölçü aletleri doğru okumak için göz hizasında bulunmalı ve sıvıların okuma noktası alttaki çukur (menisküs) noktasından alınmalıdır. Deneylerde güvenlik için gözlük ve önlük takılır, bilinmeyen maddeler tadılmaz.",
            "Örnek 1: 0,1 M çözelti hazırlarken mol = derişim × hacim (L).\nÖrnek 2: Asit eklerken su asidin içine eklenir; tersi sıçramaya neden olur.\nÖrnek 3: Menisküs altından okunur.",
            "• Sıvı ölçümünde menisküs alt kenarı okunur.\n• Asit-su sırası güvenlik kuralıdır (ısı açığa çıkar).\n• Mol kavramı parçacık sayısını ifade eder.\n• Sıvı sıcaklığını termometreyle, kütleyi teraziyle ölç; okumayı menisküsten yap.",
            "• Aleti okurken göz hizasını kaçırmak (gözlem hatası).\n• Asidi suya değil suyu aside eklemek.",
            "Dereceli silindirde sıvı okumada hangi nokta alınır?", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Dereceli silindirden hacim okurken hangi nokta alınır?", "Sıvının üst yüzeyi", "Sıvının alt yüzeyi (menisküs alt kenarı)", "Silindirin dibi", "Sıvının ortası", "B", "Çukur menisküste alt kenar okunur."),
                Q("Sulu bir asit hazırlanırken doğru sıra nedir?", "Su aside eklenir", "Asit suya eklenir", "Önemli değildir", "İkisi aynı anda eklenir", "B", "Isı açığa çıktığından suya az miktarda asit eklenir; kural: asit suya."),
                Q("1 mol maddedeki parçacık sayısı kaçtır?", "3,14×10⁸", "6,02×10²³", "1,6×10⁻¹⁹", "9,8×10²", "B", "Avogadro sayısı: 6,02×10²³."),
                Q("Laboratuvarda bir sıvının sıcaklığını ölçmek için hangi alet kullanılır?", "Dereceli silindir", "Termometre", "Beher", "Pipet", "B", "Sıcaklık ölçümü termometre ile yapılır; dereceli silindir hacim ölçer.")
            ],
            [
                E("Laboratuvar önlüğü ve gözlüğünün amacını yazınız.", "Güvenlik.", "Sıçramalara ve buhar temasına karşı koruma sağlar.", "Özellikle asit-baz işlemlerinde zorunludur."),
                E("0,5 litre 2 M çözeltideki çözünen maddenin molünü bulunuz.", "n = M × V.", "1 mol", "2 × 0,5 = 1 mol."),
                E("Bir sıvı kütlesini laboratuvarda hangi aletle ve nasıl ölçeceğinizi yazınız.", "Kütle ölçüm aleti.", "Terazi ile tartılır.", "Sıvı, kabıyla birlikte terazide tartılıp boş kabın kütlesi çıkarılarak sıvının kütlesi bulunur.")
            ]),

        // ---------------- TYT BİYOLOJİ ----------------
        Topic("tyt-bio-01", "tyt-biyoloji", "Yaşam Bilimi Biyoloji ve Temel Bileşenler",
            "Canlıların ortak özellikleri, inorganik ve organik bileşikler (karbonhidrat, yağ, protein, enzim).",
            "Canlılık özelliklerini sayarsın; organik besinlerin yapı taşlarını ve enzim etkisini açıklarsın.",
            "Temel fen bilgisi.",
            "Canlılar hücresel yapı, metabolizma, homeostazi, üreme ve adaptasyon gibi ortak özellikler taşır. Karbonhidratların yapı taşı monosakkarit, proteinlerin amino asit, trigliseritlerin yağ asidi + gliseroldür. Enzimler aktivasyon enerjisini düşüren biyolojik katalizörlerdir.\n\nCanlıların ortak özellikleri: hücresel yapı, beslenme, solunum, büyüme, üreme, uyaranlara tepki ve kalıtım. Temel organik bileşenler: karbonhidrat (enerji), protein (yapı ve enzim), yağ (depo ve enerji), vitamin (düzenleyici), su ve mineraller. Hücre, canlılığın temel birimidir; prokaryot (çekirdek zarı yok) ve ökaryot (çekirdek var) olarak ayrılır. Organik bileşenlerde karbon bulunur; enzimler protein yapısındadır ve her biri belirli bir tepkimeye özgüdür.",
            "Örnek: Yüksek sıcaklık enzimlerin protein yapısını bozar (denatürasyon).",
            "• İnorganik bileşikler (su, mineraller) enerji vermez, düzenleyicidir.\n• Enzimler tepkimeden değişmeden çıkar ve tekrar kullanılır.\n• Hücre, tüm canlıların ortak birimidir; virüsler hücreli yapı taşımadığı için bu kuralın dışındadır.",
            "• Enzimlerin tepkimeyi başlattığını sanmak (başlatmaz, hızlandırır).\n• Minerallerin enerji verdiğini sanmak.",
            "Karbonhidrat, protein ve yağların sindirim sonu yapı taşlarını eşleştiriniz.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Proteinlerin yapı taşı aşağıdakilerden hangisidir?", "Glikoz", "Amino asit", "Yağ asidi", "Nükleotit", "B", "Proteinler amino asitlerin peptit bağıyla birleşmesinden oluşur."),
                Q("Aşağıdakilerden hangisi enerji verici değildir?", "Glikoz", "Yağ asidi", "Vitamin", "Amino asit", "C", "Vitamin ve mineraller enerji vermez, düzenleyicidir."),
                Q("Enzimler kimyasal tepkimeleri nasıl hızlandırır?", "Sıcaklığı artırarak", "Aktivasyon enerjisini düşürerek", "Tepkimede harcanarak", "pH'ı sıfırlayarak", "B", "Katalizör olarak eşik (aktivasyon) enerjisini düşürürler."),
                Q("Aşağıdakilerden hangisi proteinin görevlerinden biridir?", "Enerji depolamak", "Yapı ve enzim görevi", "Vitamin depolamak", "Sindirimi tamamen bitirmek", "B", "Protein, yapısal bileşen ve enzimlerin yapısını oluşturur.")
            ],
            [
                E("İç dengenin korunmasına biyolojide ne ad verilir?", "Sabit iç ortam.", "Homeostazi", "Vücut sıcaklığı ve pH dengesi buna örnektir."),
                E("DNA ve RNA'nın yapı birimi nedir?", "Şeker + baz + fosfat.", "Nükleotit", "Nükleik asitler nükleotitlerden oluşur."),
                E("Prokaryot ile ökaryot hücreyi bir farkla ayırınız.", "Çekirdek zarı.", "Prokaryotta çekirdek zarı yoktur, ökaryotta vardır.", "Bakteri prokaryot; bitki ve hayvan hücreleri ökaryottur.")
            ]),

        Topic("tyt-bio-02", "tyt-biyoloji", "Hücre Yapısı ve Organeller",
            "Prokaryot-ökaryot farkı, hücre zarı geçişleri ve organel görevleri.",
            "Zardan madde geçişlerini (difüzyon/ozmoz/aktif taşıma) ve temel organelleri ayırırsın.",
            "Temel bileşenler.",
            "Prokaryotlarda zarlı organel ve çekirdek zarı yoktur (bakteri/arkeler); tüm canlılarda ribozom ortaktır. Küçük maddelerin çok yoğundan az yoğuna geçişi pasif taşımadır (ATP harcanmaz); azdan çoğa geçiş aktif taşımadır (ATP harcanır).\n\nHücre zarının içindeki sitoplazmada görevli organeller madde akışında farklı roller üstlenir. Golgi cisimciği, süzülen maddeleri sıralar, paketler ve hedefine gönderir. Granülsüz endoplazmik retikulum ise lipit ve steroid sentezinde görev alır. Bu organellerin birlikte çalışması hücre içindeki üretimi ve taşımayı düzenler.",
            "Örnek: Mitokondri ATP üretir; kloroplast fotosentez yapar; ribozom protein sentezler.",
            "• Aktif taşıma yalnızca canlı hücrelerde gerçekleşir.\n• Bitki hücresinde hücre duvarı, hayvan hücresinde sentrozom bulunur.\n• Golgi cisimciği maddeleri sıralar ve paketler, granülsüz endoplazmik retikulum ise lipit sentezler.",
            "• Ozmozda ATP harcandığını sanmak.\n• Prokaryotlarda ribozom olmadığını sanmak.",
            "ATP harcanan ve harcanmayan madde geçişi örnekleri yazınız.", 2, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Prokaryot ve ökaryot tüm hücrelerde ortak bulunan organel hangisidir?", "Mitokondri", "Ribozom", "Golgi", "Lizozom", "B", "Protein sentezi için tüm hücrelerde ribozom vardır."),
                Q("Az yoğun ortamdan çok yoğun ortama madde geçişi hangisidir?", "Difüzyon", "Ozmoz", "Aktif taşıma", "Diyaliz", "C", "Yoğunluk farkına karşı geçiş aktif taşımadır ve ATP gerektirir."),
                Q("Hücre içi sindirimden sorumlu organel hangisidir?", "Lizozom", "Ribozom", "Sentrozom", "Kofullar", "A", "Lizozom sindirim enzimleri taşır."),
                Q("Golgi cisimciğinin temel görevi aşağıdakilerden hangisidir?", "Lipit ve steroid sentezlemek", "Süzdüğü maddeleri sıralamak ve paketlemek", "Hücre içinde sindirim enzimleri üretmek", "Oksijenli solunumla enerji sağlamak", "B", "Golgi cisimciği süzülen maddeleri sıralar, paketleyip hedefine gönderir; sentez görevi granülsüz endoplazmik retikulumun, sindirim lizozomun, enerji sağlaması ise mitokondrinin görevidir.")
            ],
            [
                E("Suyun seçici geçirgen zardan geçişine ne denir?", "Pasif su geçişi.", "Ozmoz", "Çok su → az su yönünde ATP'siz geçer."),
                E("Oksijenli solunumla ATP üreten organel hangisidir?", "Çift zarlı organel.", "Mitokondri", "Hücrenin enerji merkezidir."),
                E("Granülsüz endoplazmik retikulumun görevini bir örnekle açıklayınız.", "Hücre zarının yapı taşlarını ve hormonları düşünün.", "Lipit ve steroid sentezlemek", "Granülsüz endoplazmik retikulum, hücre zarının yapı taşları olan lipitleri ve steroid hormonları sentezler; bu maddeler paketlenip hücre içinde veya dışında kullanım yerine gönderilir.")
            ]),

        Topic("tyt-bio-03", "tyt-biyoloji", "Canlıların Sınıflandırılması",
            "Taksonomi basamakları, ikili adlandırma ve 6 âlem.",
            "Âlemden türe basamakları sıralarsın; ikili adlandırmada cins ve tür adını okursun.",
            "Hücre yapısı.",
            "Sınıflandırma basamakları büyükten küçüğe: Âlem – Şube – Sınıf – Takım – Aile – Cins – Tür ('Türkiye Cumhuriyeti Futbol Takımı Sahada Şut Attı' tersinden). Türden âleme gidildikçe çeşitlilik artar, ortak özellik azalır. İkili adlandırmada ilk kelime cins adı (büyük harf), ikincisi tanımlayıcı addır.\n\nCanlıların sınıflandırılması ortak özelliklere dayanır ve basamaklar hiyerarşik olarak sıralanır. İki aşamalı adlandırma kuralına göre bir türün bilimsel adı cins adı ile tür epitetinden oluşur. Bu yöntem tüm dünyada aynı canlının aynı adla anılmasını sağlar. Sınıflandırmada ortak ataya dayalı benzerlikler de dikkate alınır.",
            "Örnek: Felis leo (Aslan) ve Felis tigris (Kaplan) aynı cins (Felis) içindedir.",
            "• Aynı türden verimli döller oluşur.\n• Virüsler hücresel yapı göstermediğinden âlemler içinde yer almaz.\n• Bir türün bilimsel adı, cins adı ile tür epitetinin birleşiminden oluşur.",
            "• İkili adlandırmada ikinci kelimenin tek başına akrabalık gösterdiğini sanmak.",
            "Pinus nigra ve Pinus sylvestris türlerinin yakınlık nedenini açıklayınız.", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdaki sınıflandırma birimlerinden hangisinde ortak gen sayısı en fazladır?", "Âlem", "Şube", "Sınıf", "Tür", "D", "En küçük birim olan türde benzerlik ve ortak gen en fazladır."),
                Q("Canis lupus ve Canis familiaris için hangisi kesinlikle doğrudur?", "Aynı türdürler", "Aynı cins ve aynı üst basamaklardadırlar", "Hiç ortak özellikleri yoktur", "Bitkidirler", "B", "İlk kelime olan 'Canis' aynı cinste olduklarını gösterir."),
                Q("Aşağıdakilerden hangisi ökaryot tek hücrelileri de içeren âlemdir?", "Bakteriler", "Arkeler", "Protista", "Virüsler", "C", "Protista (amip, öglena, paramesyum) ökaryottur."),
                Q("İki aşamalı adlandırma kuralına göre bir canlının bilimsel adı nasıl yazılır?", "Cins adından önce tür epiteti yazılır", "Cins adı ve tür epiteti aynı büyük harfle yazılır", "Cins adı büyük harfle, tür epiteti küçük harfle yazılır", "Canlının günlük adı tür adıyla değiştirilir", "C", "Bilimsel adın ilk kelimesi cins adını büyük harfle, ikinci kelime olan tür epitetini küçük harfle yazar; örneğin Rosa canina adında Rosa cinsi, canina tür epitetidir.")
            ],
            [
                E("Sınıflandırma basamaklarını küçükten büyüğe yazınız.", "Tür ile başla.", "Tür - Cins - Aile - Takım - Sınıf - Şube - Âlem", "Türden âleme kapsam büyür."),
                E("İki canlının aynı tür sayılması için temel koşul nedir?", "Çiftleşme ve nesil.", "Doğal ortamda çiftleşip verimli (kısır olmayan) döl verebilmeleri.", "At ve eşek aynı tür değildir çünkü katır kısırdır."),
                E("Bir soy ağacında aynı dalı paylaşan iki canlının ortak atasını nasıl belirlersiniz?", "Dalların birleştiği noktalara bakınız.", "Dalların birleştiği noktanın yakınlığı", "Soy ağacında dallar ne kadar kısa sürede birleşiyorsa ortak ata o kadar yakındır; aynı daldaki canlılar daha kısa sürede birleştiği için alt gruplarda ortak ata daha yakın olan gruplardır.")
            ]),

        Topic("tyt-bio-04", "tyt-biyoloji", "Hücre Bölünmeleri: Mitoz ve Mayoz",
            "Mitoz ve mayoz evreleri, sonuçları ve döllenmeyle ilişkisi.",
            "Bölünme evrelerini sıralar, mayozun kalıtımdaki rolünü açıklarsın.",
            "Hücre Yapısı ve Organeller.",
            "Mitoz, büyüme/onarım için eşit bölünmedir: 2n → 2n. Evreleri profaz-metafaz-anafaz-telofaz + sitokinez; metafazda kromozomlar ekvatora dizilir, anafazda kardeş kromozomlar ayrılır.\n\nMayoz, gamet üretimindedir: 2n → n. İki bölünme olur; birincisinde homolog kromozomlar ayrılır (bağımsızlık), ikincisinde kardeş kromozomlar ayrılır. Sonuç 4 haploit hücredir. Mayoz, kalıtımdaki çeşitliliğin kaynağıdır (crossing-over + bağımsız dağılım).\n\nDöllenme: iki haploit gamet birleşir → 2n zigot; böylece tür sayısı korunur. Mitoz ile mayoz arasındaki temel fark, homolog kromozomların birincisinde ayrılıp ayrılmamasıdır.\n\nMitoz ve mayoz, kromozomların hücreler arasında düzenli biçimde dağıtılmasını sağlar. Mitozla oluşan hücreler diploittir ve genetik olarak özdeştir; bu sayede büyüme ve onarım gerçekleşir. Mayoz sonucunda kromozom sayısı yarıya inen gametler oluşur. Bölünmeler sırasında kromozomların doğru hareket etmesi kalıtsal bütünlüğü korur.",
            "Örnek 1: İnsanda somatik hücre 46 kromozomludur (2n); gamet 23 (n).\nÖrnek 2: Mitoz sonucu iki hücre de ana hücreyle aynıdır.\nÖrnek 3: Mayoz sonucu 4 hücre, genetik olarak farklıdır.",
            "• Mitozda kardeş kromozomlar, mayoz-1'de homologlar ayrılır.\n• Mayoz sonucu 4, mitoz sonucu 2 hücre oluşur.\n• Döllenme mayozla eşitlenecek sayıyı geri kazandırır.\n• Mitoz büyüme ve onarımı sağlarken mayoz haploit gametler oluşturur.",
            "• Mitoz ile mayozun evre adlarını karıştırmak.\n• Mayozun canlılığı artıracağını sanmak (çeşitlilik artırır, sayı azalır).",
            "Mayoz sonucu oluşan hücre sayısı ve kromozom durumunu yazınız.", 4, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Mitoz bölünmesinin sonucunda kaç hücre oluşur ve kromozom sayısı nasıl olur?", "2 hücre, 2n", "4 hücre, n", "2 hücre, n", "4 hücre, 2n", "A", "Mitoz eşit bölünmedir: 2n → 2n."),
                Q("Mayozun birinci bölümünde ne ayrılır?", "Kardeş kromozomlar", "Homolog kromozom çiftleri", "Kromatitler", "Sitoplazma", "B", "Mayoz-1'de homologlar ayrılır; kardeşler mayoz-2'de ayrılır."),
                Q("Kalıtlıktaki çeşitliliğin başlıca kaynağı hangisidir?", "Mitoz", "Mayoz", "Büyüme", "Onarım", "B", "Crossing-over ve bağımsız dağılım mayozda gerçekleşir."),
                Q("Mayoz bölünmesinin ikinci bölümünün sonunda kaç hücre oluşur ve bu hücrelerin kromozom sayısı nasıldır?", "İki hücre ve kromozom sayısı diploittir", "Dört hücre ve kromozom sayısı haploittir", "Dört hücre ve kromozom sayısı diploittir", "Tek hücre ve kromozom sayısı haploittir", "B", "Mayoz birinci bölümünde homolog kromozomlar ayrılır, ikinci bölümünde kardeş kromatidler ayrılır ve sonuçta dört haploit gamet oluşur.")
            ],
            [
                E("Mitoz ile mayozu üç farkla karşılaştırınız.", "Sayı, homologlar, sonuç.", "Mitoz: eşit, 2 hücre, aynı; mayoz: farklı, 4 hücre, haploit.", "Mayoz homologları ayırır ve çeşitlilik üretir."),
                E("İnsan bir somatik hücrede kaç kromozom bulundurur?", "2n sayısı.", "46 (23 çift)", "Diploit sayı 2n = 46; gametler 23tür."),
                E("Mitoz bölünmesi hangi süreçlerde görev alır, iki örnek yazınız.", "Vücut hücrelerinin çoğalmasını düşünün.", "Büyüme ve doku onarımı", "Mitozla aynı genetik yapıya sahip iki diploid hücre oluşur; embriyonun büyümesi ile deri, kemik gibi dokuların yenilenmesi bu yolla gerçekleşir.")
            ]),

        Topic("tyt-bio-05", "tyt-biyoloji", "Kalıtımın Temelleri",
            "Mendel ilkeleri, monojenital damgalanma, baskın-çekinik ve gruplama problemleri.",
            "Çaprazlama sonuçlarını Punnett karesiyle hesaplarsın.",
            "Hücre Bölünmeleri: Mitoz ve Mayoz.",
            "Baskın-çekinik: Baskın alel (B) tek başına ifade olur; çekinik (b) yalnızca homozigot (bb) durumda görünür. Heterozigot (Bb) fenotip olarak baskındır.\n\nMendel'in ilkeleri: 1) Ayrılma ilkesi — homolog aleller gametlere ayrılırken birbirinden bağımsızdır. 2) Bağımsız dağılım — farklı genler için aleller bağımsız dağılır.\n\nMonohibrit çaprazlama (Bb × Bb): genotip oranı 1 BB : 2 Bb : 1 bb, fenotip 3 baskın : 1 çekiniktir. Gruplama problemlerinde fenotipten geriye gidilir: çekinik fenotip (bb) görüldüyse ebeveynlerin ikisi de taşıyıcıdır.\n\nKalıtsal özellikler genler aracılığıyla ebeveynlerden yavrulara aktarılır. Her bireydeki genlerin biri anneden, diğeri babadan gelir. Çaprazlama sonuçları Punnett karesiyle olasılık hesaplarıyla önceden tahmin edilebilir. Bazı genler cinsiyet belirleyici kromozomlar üzerinde taşınır.",
            "Örnek 1: Bb × Bb → %25 BB, %50 Bb, %25 bb.\nÖrnek 2: Beyaz göz (b) çekinikdir; kahverengi ebeveyn (Bb) taşıyıcı olabilir.\nÖrnek 3: Genotip, alel harfinin kendisi; fenotip, görülen özelliktir.",
            "• Çekinik fenotip görüldüyse her iki ebeveyn de taşıyıcıdır.\n• X kromozomuna bağlı çekinik bir özellik, taşıyıcı annenin oğullarında daha sık görülür.",
            "• Fenotip ile genotipi karıştırmak.\n• Baskın aleli heterozigotta kaybetmek (Bb yine baskındır).",
            "Bb × Bb çaprazlamasında çekinik fenotipli birey olasılığı kaçtır?", 5, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Bb × Bb çaprazlamasında baskın fenotip oranı kaçtır?", "%25", "%50", "%75", "%100", "C", "3/4 baskın: BB, Bb, Bb."),
                Q("Çekinik bir özelliğin görülmesi için hangi genotip gerekir?", "BB", "Bb", "bb", "B veya b", "C", "Çekinik yalnızca homozigot çekinikde görünür."),
                Q("Çaprazlamada hangi ilke homolog alellerin ayrılmasını açıklar?", "Baskın ilkesi", "Ayrılma ilkesi", "Bağımsız dağılım", "Uyum", "B", "Ayrılma ilkesi homologların ayrılmasını tanımlar."),
                Q("X kromozomuna bağlı çekinik bir özellik olan hemofili aşağıdakilerden hangisiyle açıklanır?", "Hastalık yalnızca babadan oğula geçer", "Taşıyıcı annenin bazı oğulları hastalığı gösterir", "Hem annede hem babada hastalık geni bulunmalıdır", "Kız çocuklarında hiç görülmez", "B", "Erkek yavrunun X kromozomu annesinden gelir; annesi taşıyıcıysa bazı oğulları hastalığı gösterir. Baba oğluna X kromozomu vermediği için özellik doğrudan babadan oğula geçemez.")
            ],
            [
                E("Kahverengi gözlü (Bb) iki ebeveynin beyaz gözlü çocuk olasılığını hesaplayınız.", "bb için çift taşıyıcı çaprazlaması.", "%25", "Bb × Bb → 1/4 bb."),
                E("Fenotip ile genotipi birer örnekle ayırınız.", "Görünen vs alel yazımı.", "Fenotip: kahverengi göz; genotip: BB veya Bb.", "Fenotip dıştan, genotip alel düzeyindedir."),
                E("Bb genotipli bir birey ile bb genotipli bir bireyin çaprazlamasında baskın ve çekinik fenotip oranını hesaplayınız.", "Punnett karesine her satıra bir gameti yazınız.", "1 : 1", "B birinci birey B ve b gametleri, ikinci birey yalnızca b gameti üretir. Oluşan genotipler Bb ve bb eşit olasılıkta olduğundan fenotip oranı 1 : 1 olur.")
            ]),

        Topic("tyt-bio-06", "tyt-biyoloji", "Fotosentez ve Solunum",
            "Fotosentez ve solunum denklemleri, girdi-çıktı ilişkileri ve karşılaştırmaları.",
            "Organik madde üretimi ve tüketimini denklemle açıklarsın.",
            "Kalıtımın Temelleri.",
            "Fotosentez: 6CO₂ + 6H₂O + ışık enerjisi → C₆H₁₂O₆ + 6O₂. Kloroplastta gerçekleşir; klorofil ışığı soğurur. Koyu yeşil yapraklarda fotosentez oranı daha yüksektir.\n\nSolunum: C₆H₁₂O₆ + 6O₂ → 6CO₂ + 6H₂O + enerji (ATP). Sitoplazma ve mitokondride gerçekleşir. Fotosentez solunumu besler; solunum fotosenteze CO₂ verir — döngü tamamlanır.\n\nKaranlıkta fotosentez durur (ışık gerekli), solunum sürer. Bitki gün boyu solunum yapar; net gaz değişimi = fotosentez - solunum. Gündüz O₂ salımı, gece CO₂ salımı gözlenir.\n\nFotosentez ışık enerjisinin kimyasal enerjiye dönüştürüldüğü bir süreçtir. Klorofil molekülleri ışığı soğurur ve bu enerji karbondioksit ile suyun glikoze dönüşümünde kullanılır. Fotosentez sonucunda açığa çıkan oksijen bitkilerden ortama verilir. Gaz alışverişi yaprak üzerindeki gözeneklerden gerçekleşir.",
            "Örnek 1: 6 g CO₂ ile 6 g H₂O'dan 1 g glikoz + 6 g O₂.\nÖrnek 2: Yaprağın altındaki stomalar gaz alışverişini sağlar.\nÖrnek 3: Solunum her zaman gerçekleşir, fotosentez yalnızca ışıkta.",
            "• Fotosentez ister, solunum verir (gaz yönü).\n• Glikozun enerjisi ATP'de saklanır.\n• Klorofil ışık enerjisini soğurur ve bu enerji fotosentezde kullanılır.",
            "• O₂ yönünü karıştırmak (fotosentez O₂ verir, alır değil).",
            "Karanlıkta bir bitkinin verdiği gaz hangisidir?", 6, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Fotosentezde girdi olan gaz hangisidir?", "Oksijen", "Karbon dioksit", "Azot", "Su buharı", "B", "CO₂ alınır, O₂ verilir."),
                Q("Solunum hangi organelde yoğunlaşır?", "Kloroplast", "Mitokondri", "Çekirdek", "Ribozom", "B", "ATP üretimi mitokondride gerçekleşir."),
                Q("Fotosentezin gerçekleşebilmesi için zorunlu olan faktör hangisidir?", "Su", "Işık", "Protein", "Mineral", "B", "Klorofil ışık enerjisiyle CO₂ ve H₂O'yu glikoza çevirir."),
                Q("Klorofilin fotosentezdeki görevi aşağıdakilerden hangisidir?", "Karbondioksiti glikoza dönüştürmek", "Işık enerjisini soğurmak", "Glikozu parçalayıp enerji açığa çıkarmak", "Oksijeni karbondioksit yapmak", "B", "Klorofil ışığı soğurur; soğurulan enerji karbondioksit ve sudan glikoz sentezinde kullanılır. Glikozun parçalanması solunumun, oksijenden karbondioksit üretilmesi ise solunumun işlevidir.")
            ],
            [
                E("Fotosentez ile solunumu gaz yönüyle karşılaştırınız.", "Alma/verme.", "Fotosentez CO₂ alır O₂ verir; solunum tersidir.", "İkisi birbirinin ürünlerini kullanır."),
                E("Bir bitki gece hangi gazı dışarı verir?", "Solunum sürer, fotosentez durur.", "Karbon dioksit (CO₂)", "Işık olmadığından fotosentez durur, solunum CO₂ verir."),
                E("Yaprakta gaz alışverişini sağlayan yapının adını ve işlevini yazınız.", "Yaprağın altında bulunan küçük delikleri düşünün.", "Stomalar", "Stomalar gaz alışverişini sağlar; fotosentez için gereken karbondioksitin hücreye girmesini ve oksijenin çıkmasını kolaylaştırır, ayrıca su kaybını dengeleyecek biçimde koşullara göre açılıp kapanır.")
            ]),

        Topic("tyt-bio-07", "tyt-biyoloji", "Ekosistem Ekolojisi",
            "Besin zinciri, enerji aktarımı, trofik seviyeler ve popülasyon dinamikleri.",
            "Besin zincirini kurar, enerjinin aktarımını açıklarsın.",
            "Fotosentez ve Solunum.",
            "Ekosistemde üreticiler (bitkiler) kendi gıdasını yapar, tüketiciler (otçul, etçil, hepçil) besin alır, ayrıştırıcılar (mantar, bakteri) madde döngüsünü tamamlar.\n\nEnerji aktarımı %10 kuralına uyar: bir trofik seviyeden bir sonrakine yalnızca yaklaşık %10 enerji geçer; bu yüzden besin zinciri genellikle 3-4 halkada biter. Madde ise döngüdür, enerji akıştır.\n\nPopülasyon etkileşimleri: rekabet, predasyon, simbiyoz (mutualizm, kommensalizm, parazitlik). Ortam faktörleri (ısı, ışık, su) popülasyonu sınırlar; taşıma kapasitesi (K) aşılırsa gerileme başlar.\n\nEkosistemde enerji tek yönlü akar ve her basamakta bir kısmı ısı olarak kaybolur. Madde ise canlılar ile çevre arasında sürekli döngüye girer. Bitkiler karbondioksiti bağlayarak maddeyi besin zincirine kazandırır. Bu döngü karbon, azot ve su gibi elementlerin yeniden kullanılmasını sağlar.",
            "Örnek 1: Ot → tavşan → tilki → kartal.\nÖrnek 2: 1000 J ot → 100 J tavşan → 10 J tilki.\nÖrnek 3: Böceklerin ağaçlarla ilişkisi kommensalizm olabilir.",
            "• Enerji %10 ile azalır, madde döngüdür.\n• Enerji ekosistemde tek yönlü akar, madde ise sürekli döngüye girer.",
            "• Besin zincirinde ayrıştırıcıyı üretici sanmak.\n• Enerjinin geri döndüğünü düşünmek (akış tek yönlüdür).",
            "Beş halkalı besin zincirinde 4. trofik seviyedeki bireyin alacağı enerji kabaca nedir?", 7, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Enerji aktarımında bir sonraki trofik seviyeye geçen enerji oranı yaklaşık kaçtır?", "%1", "%10", "%50", "%90", "B", "%10 kuralı."),
                Q("Aşağıdakilerden hangisi üreticidir?", "Aslan", "Kurt", "Bütün bitkiler", "Kurbağa", "C", "Üreticiler kendi gıdasını yapan ototroflardır."),
                Q("Mantar ve bakterilerin ekosistemdeki rolü nedir?", "Üretici", "Tüketici", "Ayrıştırıcı", "Otoclaz", "C", "Atıkları çözerek madde döngüsünü tamamlarlar."),
                Q("Enerji akışı ile madde döngüsü arasındaki temel fark nedir?", "İkisi de ekosistemde tekrar tekrar kullanılır", "Enerji tek yönlü akar, madde döngüye girer", "Madde tek yönlü akar, enerji döngüye girer", "İkisi de yalnızca üreticiler arasında dolaşır", "B", "Enerji ışık olarak gelir, besin zincirinde dönüşerek ısıya çevrilir ve geri kazanılamaz; madde ise canlıların artıklarıyla ortama dönüp yeniden üretilerek döngüye girer.")
            ],
            [
                E("Bir besin zincirinde enerjinin neden azaldığını açıklayınız.", "%10 kuralı ve metabolizma.", "Her seviyede enerjinin bir kısmı ısı ve metabolik faaliyetle kaybolur.", "Bu yüzden zincir uzun olamaz."),
                E("Simbiyozun üç biçimini örnekleriyle yazınız.", "Ortak yaşam türleri.", "Mutualizm (balık-temizlikçi), kommensalism (ağaç-kuş yuvası), parazitlik (pulumbu- bitki).", "İkisi kazanır / biri kazanır / biri kazanır diğeri kaybeder."),
                E("Karbon döngüsünde karbondioksiti ortamdan bağlayan canlı grubunu ve maddeyi yeniden ortama veren süreçleri yazınız.", "Fotosentez ile solunumu düşünün.", "Üreticiler ile solunum ve ayrıştırma", "Üreticiler fotosentezle karbondioksiti bağlar; canlıların solunumu, yanma olayları ve artıkların ayrıştırılmasıyla karbon yeniden ortama döner.")
            ]),

        Topic("tyt-bio-08", "tyt-biyoloji", "İnsan ve Çevre, Biyolojik Çeşitlilik",
            "Çevre sorunları, biyolojik çeşitliliğin önemi, koruma stratejileri ve insan sağlığı.",
            "Çevre sorunlarının biyolojik etkilerini ve koruma yöntemlerini açıklarsın.",
            "Ekosistem Ekolojisi.",
            "Biyolojik çeşitlilik üç düzeydedir: gen, tür, ekosistem. Tür kaybı geri dönülmezdir; habitat kaybı en büyük tehdittir. Koruma biçimleri: doğal parklar, rehber üretim (zoopark/botanik bahçe), tohum bankaları, yasal koruma.\n\nİnsan kaynaklı çevre sorunları: ormansızlaşma, aşırı avlanma, kirlilik, iklim değişikliği. Bunlar besin zincirlerini bozar (üst basamak türlerin sayısı azalır → alt basamak patlaması).\n\nSağlık: bulaşıcı hastalıklar patojenlerle yayılır; kişisel hijyen, aşı ve karantina yayılımı azaltır. Antibiyotik direnci, aşırı kullanımıyla gelişir — virüslere antibiyotik işe yaramaz.\n\nBiyolojik çeşitlilik tür, gen ve ekosistem düzeylerinde incelenir. Türlerin yaşadığı alanların daralması kaybı hızlandırır. Nesli tehlike altındaki türler uluslararası listelerde izlenir. Koruma çalışmalarında türlerin doğal ortamları ve genetik materyalleri saklanır.",
            "Örnek 1: Kurbağa-popülasyonu düşerse sivrisinek artışı beklenir.\nÖrnek 2: Tohum bankası gen çeşitliliğini korur.\nÖrnek 3: Aşı bağışıklık kazandırır, antibiyotik bakterileri öldürür.",
            "• Tür kaybı geri dönülmezdir; habitat koruması en etkilidir.\n• Yalnızca belirli bir bölgede yaşayan endemik türlerin korunması için doğal alanların bütünlüğü korunmalıdır.",
            "• Virüslere antibiyotik kullanmak.\n• Biyolojik çeşitliliği yalnızca tür sayısı sanmak.",
            "Antibiyotik direncinin en yaygın gelişim nedenini yazınız.", 8, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Biyolojik çeşitliliğin en küçük düzeyi hangisidir?", "Ekosistem", "Tür", "Gen", "Popülasyon", "C", "Gen çeşitliliği en alt düzeydir."),
                Q("Antibiyotikler aşağıdaki patojenlerden hangisine etkilidir?", "Virüsler", "Bakteriler", "Mantarlar (tümü)", "Protozorlar", "B", "Antibiyotik bakteri yapılarını hedefler."),
                Q("Tür kaybının en büyük nedeni hangisidir?", "Habitat kaybı", "Aşırı yağış", "Deprem", "Mevsim değişikliği", "A", "Ormansızlaşma ve yer değiştirmeler habitatı yok eder."),
                Q("Yalnızca belirli bir bölgede doğal olarak bulunan, başka yerlerde karşılığı olmayan türe ne ad verilir?", "Endemik tür", "Göçmen tür", "Yabancı tür", "Tükenmiş tür", "A", "Endemik tür yalnızca dar bir coğrafyada bulunduğu için o alanın bozulması tümünü tehlikeye atar. Göçmen tür yer değiştirir, yabancı tür başka bir alana taşınır, tükenmiş tür ise doğal olarak yaşamaz.")
            ],
            [
                E("Aşırı avlanmanın ekosisteme etkisini besin zinciriyle açıklayınız.", "Trofik seviyeleri düşünün.", "Üst basamak azalır; alt basamakların avcısı azalıp popülasyonları patlar.", "Örn. kartal kaybı → kemirgen patlaması."),
                E("Tohum bankasının amacını yazınız.", "Gen çeşitliliği.", "Gen havuzunu uzun süre koruyarak türün geleceğini güvenceye alır.", "Çeşitliliğin yok olmasını önler."),
                E("Tohum bankasından farklı olarak gen bankasında saklanan materyalleri ve amacı yazınız.", "Doku kültürleri ve buz içinde saklanan örnekleri düşünün.", "Doku, embriyo ve hayvan spermi gibi genetik materyaller", "Gen bankaları türlerin genetik çeşitliliğini uzun süre korur; tohum bankası yalnızca tohumları saklarken gen bankası doku, embriyo ve spermi de kapsar.")
            ]),

        // ---------------- TYT TARİH ----------------
        Topic("tyt-tar-01", "tyt-tarih", "Tarih Bilimi ve İlk Uygarlıklar",
            "Tarihin kaynakları, çağlar ve Mezopotamya-Anadolu uygarlıkları.",
            "Birincil ve ikincil kaynakları ayırırsın; Sümer, Hitit ve Lidya katkılarının farkını söylersin.",
            "Okuduğunu anlama.",
            "Tarih geçmişi yer ve zaman göstererek neden-sonuç ilişkisiyle inceler; deney ve gözlem yapılmaz. Olay döneminden kalan belgeler (kitabe, para, ferman) birincil kaynaktır. Sümerler çivi yazısını, Fenikeliler alfabeyi, Lidyalılar parayı bulmuştur.\n\nTarih, yazılı kaynaklarla geçmişteki olayları zaman sırasına göre inceleyen bilim dalıdır. Kaynaklar birincil (o dönemden belge ve eserler) ve ikincil (sonradan yapılan incelemeler) olarak ayrılır; eleştirel yöntem, kaynağın kim tarafından, ne zaman ve niçin yazıldığını sorgular. İlk uygarlıklar: Mezopotamya (Sümerler: yazı ve çömlek çarkı), Mısır (hiyeroglif ve piramit), Çin ve Hint uygarlıkları. Uygarlığın ölçütleri: yazı, kent, kalıcı yapılar, tarım ve sosyal örgütlenme.",
            "Örnek: Hititlerde 'Anal' adı verilen yıllıklar objektif tarih yazıcılığının ilk örneklerindendir.",
            "• Yeni bulunan bir belge mevcut tarih bilgisini değiştirebilir.\n• Tarihî olaylar kendi döneminin koşullarıyla değerlendirilir.\n• Kaynağı sorgulamadan tarihî yargı kurulmaz; belgesiz iddia tarih bilgisi değildir.",
            "• Tarihte deney yapılabildiğini sanmak.\n• Bugünün değer yargılarıyla geçmişi yorumlamak.",
            "Birincil kaynağa iki örnek veriniz.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Yazıyı icat ederek tarihî çağları başlatan uygarlık hangisidir?", "Lidyalılar", "Sümerler", "Mısırlılar", "İyonlar", "B", "Sümerler MÖ 3200 civarında çivi yazısını bulmuştur."),
                Q("Aşağıdakilerden hangisi tarih biliminin özelliklerinden biri değildir?", "Neden-sonuç ilişkisi kurar", "Yer ve zaman belirtir", "Deney ve gözleme dayanır", "Belgelere dayanır", "C", "Geçmiş tekrar edilemediği için deney ve gözlem yapılamaz."),
                Q("Parayı icat ederek takas ekonomisini sonlandıran Anadolu uygarlığı hangisidir?", "Urartular", "Frigler", "Lidyalılar", "Hititler", "C", "Lidyalılar ilk madeni parayı basmıştır."),
                Q("Tarihin temel kaynağı hangisidir?", "İnternet haberleri", "Yazılı belgeler ve arkeolojik eserler", "Söylentiler", "Sözlü anlatılar her zaman", "B", "Belge ve eser, eleştirel yöntemle incelenir.")
            ],
            [
                E("Tarih öncesi çağları tarihî çağlardan ayıran temel buluş nedir?", "Okuma/yazma.", "Yazının icadı", "Yazıyla birlikte yazılı belge dönemi başlar."),
                E("Orhun Kitabeleri kaçıncı el kaynaktır?", "Olay döneminden kalma.", "Birincil kaynak", "Döneminden doğrudan günümüze ulaşmıştır."),
                E("Birincil kaynak ile ikincil kaynağı birer örnekle ayırınız.", "Döneme göre.", "Birincil: o dönemden antlaşma veya mektup; ikincil: sonraki bir tarihçinin incelemesi.", "Birincil kaynak, olayın doğrudan izini taşır.")
            ]),

        Topic("tyt-tar-02", "tyt-tarih", "İslam Tarihi ve Türk-İslam Devletleri",
            "Karahanlılar, Gazneliler, Büyük Selçuklu ve kültür-medeniyet.",
            "Türk-İslam sentezinin yönetim, hukuk ve bilim alanındaki etkilerini özetlersin.",
            "Tarih bilimi ve ilk uygarlıklar.",
            "Türklerin İslamiyet'i kabulüyle Karahanlılar ilk Müslüman Türk devletlerinden biri olmuş, Türkçe resmî dil kalmıştır. Büyük Selçuklu döneminde Nizamiye Medreseleri ve İkta sistemi gelişmiştir.\n\nİslamiyetin kabulünden sonra Türkler yeni bir devlet ve kültür anlayışı geliştirdiler. Karahanlılar, Gazneliler ve Büyük Selçuklular gibi Türk-İslam devletleri fetihlerini İslami değerlerle birleştirdi. Medrese, vakıf ve ordu teşkilatı güçlü bir merkezî yönetim yapısını destekledi.",
            "Örnek: Kutadgu Bilig (Yusuf Has Hacib) ve Divânu Lugâti't-Türk (Kaşgarlı Mahmud) Karahanlı dönemindendir.",
            "• İkta sistemi hem üretimi sürdürmüş hem maaş yükünü azaltıp asker yetiştirmiştir.\n• Medreseler yükseköğretim kurumlarıdır.\n• İslamiyeti kabul eden ilk Türk devleti Karahanlılardır.",
            "• İkta sistemini yalnızca vergi toplama sanmak.",
            "İkta sisteminin devlete sağladığı iki faydayı yazınız.", 2, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Türkçe sözlük niteliğindeki Divânu Lugâti't-Türk kimin eseridir?", "Nizamülmülk", "Kaşgarlı Mahmud", "Farabi", "Edip Ahmet", "B", "Kaşgarlı Mahmud Türkçenin zenginliğini göstermek için yazmıştır."),
                Q("Büyük Selçuklu'da toprak gelirine karşılık asker beslenen sistem hangisidir?", "İkta", "İltizam", "Malikâne", "Lonca", "A", "İkta sistemi tımar sisteminin öncüsüdür."),
                Q("Nizamiye Medreseleri hangi devlet döneminde kurulmuştur?", "Karahanlılar", "Gazneliler", "Büyük Selçuklu", "Uygurlar", "C", "Vezir Nizamülmülk tarafından Büyük Selçuklu'da kurulmuştur."),
                Q("1040 yılında Selçukluların Gaznelilere karşı kazandığı ve Horasan'ı ele geçirdiği savaş hangisidir?", "Dandanakan Savaşı", "Pasinler Savaşı", "Başoderesi Savaşı", "Köse Dağı Savaşı", "A", "1040 Dandanakan Savaşı'nda Selçuklular Gaznelileri yenerek Horasan'ı ele geçirdiler ve Büyük Selçuklu Devleti kuruldu.")
            ],
            [
                E("Kutadgu Bilig'in anlamı nedir?", "Mutluluk veren bilgi.", "Mutluluk veren bilgi (Siyasetname)", "Yusuf Has Hacib tarafından yazılmıştır."),
                E("Sultan unvanını kullanan ilk Türk hükümdarı kimdir?", "Gazneli dönemi.", "Gazneli Mahmud", "Tarihte 'Sultan' unvanını kullanan ilk Türk hükümdarıdır."),
                E("İslamiyeti kabul eden ilk Türk devletinin adını ve kabul yılını yazınız.", "Satuk Buğra Han döneminde kabul edilmiştir.", "Karahanlılar, 960", "Türklerin Müslüman oluşuyla kurulan ilk devlet Karahanlılardır. Satuk Buğra Han döneminde İslamiyet resmî olarak kabul edilmiş, böylece Türk-İslam devletleri dönemi başlamıştır.")
            ]),

        Topic("tyt-tar-03", "tyt-tarih", "Osmanlı Devleti Kuruluş Dönemi",
            "Osman Bey'den I. Murad'a Osmanlı'nın kuruluşu, fethin nedenleri ve ilk düzenlemeler.",
            "Kuruluş olaylarını kronolojik sıralar, fethin stratejik nedenlerini açıklarsın.",
            "İslam Tarihi ve Türk-İslam Devletleri.",
            "Osmanlı Devleti, Oğuz Boyları'nın Söğüt çevresinde Bizans sınırında kuruldu. Osman Bey dönemiyle devletleşme başladı; Bursa'nın fethi (1326) Orhan Bey ile başkent oldu. I. Murad döneminde Rumeli'ye geçiş yapıldı ve Kosova Savaşı (1389) kazanıldı.\n\nFethin nedenleri: Bizans'ın zayıflaması, Balkan halklarının Osmanlı'dan yardım istemesi, yeni topraklarla kaynak sağlama, stratejik geçiş noktalarını ele geçirme. Dörtlü sistemin (tımar, devşirme, ulufe) fethi besleyen ekonomik temeli oluşturdu.\n\nKuruluş dönemini diğer beyliklerden ayıran özellik, fetih temposunun kesintisiz olması ve Bizans'ın payitahtına (İstanbul) yaklaşıldıkça merkezî otoritenin güçlenmesidir.\n\nOsmanlı Devleti, Osman Bey döneminde küçük bir beylikten çıkarak Bursa merkezli bir devlet hâline geldi. Rumeliye geçişle Balkanlarda kalıcı hâkimiyet kuran Osmanlı, fethedilen yerlere Türk boylarını yerleştirip tımar sistemini uyguladı. I. Murat döneminde Kosova Savaşı sonrası Balkanlardaki üstünlük güçlendi.",
            "Örnek 1: Söğüt → Bursa (1326) → Edirne → İstanbul (1453).\nÖrnek 2: Kosova (1389) ile Balkanlarda kalıcı hâkimiyet.\nÖrnek 3: Devşirme sistemi yeni kadrolar yetiştirdi.",
            "• Bursa ilk başkenttir (1326).\n• Rumeli'ye geçiş I. Murad döneminde oldu.\n• Tımar sistemi asker besleyen ekonomik temeldir.\n• Rumeliye geçiş, Balkanlarda kalıcı hâkimiyet kurulmasını sağlamıştır.",
            "• Kuruluşu İstanbul'un fethiyle başlatmak.\n• Kosova ile Varna'yı karıştırmak (Varna 1444, Orhan Çelebi zamanı değil — II. Murad dönemi).",
            "Osmanlı Devleti'nin ilk başkenti hangi şehirdir?", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Osmanlı Devleti'nin ilk başkenti hangisidir?", "Söğüt", "Bursa", "Edirne", "İstanbul", "B", "1326'da fethedilen Bursa ilk başkent oldu."),
                Q("Kosova Savaşı hangi padişah döneminde kazanılmıştır?", "Osman Bey", "Orhan Bey", "I. Murad", "Yıldırım Bayezid", "C", "1389 Kosova I. Murad dönemindedir."),
                Q("Fethin nedenleri arasında hangisi yer alır?", "Üretim köleliği", "Bizans'ın zayıflaması", "Haçlı birliği", "Ticaret yolu kapanması", "B", "Bizans'ın zayıf yapısı fetih için elverişli zemin hazırladı."),
                Q("Osmanlı'nın Avrupa yakasındaki ilk toprağı sayılan Çimpe Kalesi hangi padişah döneminde fethedilmiştir?", "Orhan Gazi", "Osman Bey", "I. Murat", "II. Murat", "A", "Çimpe Kalesi 1354 yılında Orhan Gazi döneminde alınmış, böylece Osmanlı'nın Rumelideki ilk toprağı olmuştur.")
            ],
            [
                E("Bursa'nın fethinin önemini yazınız.", "Başkent ve strateji.", "Osmanlı'nın ilk başkenti oldu; Marmara'ya ulaşım sağlandı.", "Orhan Bey döneminde 1326'da fethedildi."),
                E("Tımar sisteminin fethe katkısını açıklayınız.", "Ekonomi-asker ilişkisi.", "Toprak geliri karşılığı asker beslendi; fetih ekonomisi kalıcı hale geldi.", "Devleti büyük ordu beslemekten kurtardı."),
                E("Devşirme sisteminin Osmanlı devletine sağladığı en önemli kazanımı yazınız.", "Devşirme ile yetişenler yeniçeri ocağında görev almıştır.", "Yeniçeri ordusunun ve devlet adamı kaynağının oluşturulması", "Devşirme ile alınan çocuklar İslamlaştırılıp Enderun okulunda eğitim görürdü. İyi yetişenler asker veya devlet adamı olurdu. Böylece sürekli bir ordu ile yetişmiş memur kadrosu elde edildi.")
            ]),

        Topic("tyt-tar-04", "tyt-tarih", "Osmanlı Yükseliş Dönemi",
            "Fatih'ten Kanuni'ye Osmanlı'nın zirvesi; büyük fethler, imparatorluklaşmaya geçiş.",
            "Yükseliş dönemi padişahlarını ve olaylarını kronolojik bağlar.",
            "Osmanlı Devleti Kuruluş Dönemi.",
            "Fatih Sultan Mehmed İstanbul'u fethederek (1453) Orta Çağ'ı kapatıp Yeni Çağ'ı açtı; İstanbul başkent oldu, fetih kanunlarıyla yönetim düzenlendi. II. Bayezid döneminde devlet ilk kez toprak kaybetti (Otranto, Çaldıran yenilgisi).\n\nYavuz Sultan Selim Mısır'ı alarak (1517) halifeliği Osmanlı'ya taşıdı; sınırlar Kızıldeniz'e kadar genişledi. Kanuni döneminde imparatorluk zirveye çıktı: Mohaç (1526) ile Macaristan, denizcilikle Akdeniz hâkimiyeti (Piri Reis, Barbaros).\n\nYükselişin koşulları: güçlü merkez otoritesi, devşirme kadroları, fetih ekonomisi, denizcilik yatırımları ve hukuk düzeni (Kanunname).\n\nYükseliş dönemi, İstanbul'un fethiyle başlayan ve Kanuni Sultan Süleyman ile zirveye ulaşan bir güç dönemidir. Osmanlı üç kıtada geniş topraklar elde ederek Akdeniz ve Karadeniz'de hâkimiyet kurdu. Kanuni döneminde hukuk, mimarlık ve devlet teşkilatı en olgun hâline ulaştı.",
            "Örnek 1:1453 İstanbul →1517 halifelik →1526 Mohaç.\nÖrnek 2: Piri Reis'in Kitab-ı Bahriyesi (denizcilik).\nÖrnek 3: Kanuni'nin ölümü (1566) yükselişin sonu sayılır.",
            "• İstanbul'un fethi yeni çağın başlangıcıdır.\n• Halifelik 1517'de Osmanlı'ya geçti.\n• Yavuz, Kanuni'nin babasıdır.\n• Kanuni Sultan Süleyman döneminde Osmanlı Devleti en geniş sınırlara ulaşmıştır.",
            "• Halifeliğin İstanbul'un fethiyle geçtiğini sanmak (1517, Mısır'ın fethiyle).\n• Yavuz ile Kanuni'nin dönemlerini karıştırmak.",
            "Halifeliğin Osmanlı'ya geçtiği yıl hangisidir?", 4, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("İstanbul'u fetheden padişah kimdir?", "Orhan Bey", "I. Murad", "Fatih Sultan Mehmed", "Yavuz Sultan Selim", "C", "1453'te Fatih İstanbul'u fethetti."),
                Q("Halifelik hangi padişah döneminde Osmanlı'ya geçmiştir?", "Fatih", "II. Bayezid", "Yavuz Sultan Selim", "Kanuni", "C", "1517 Mısır'ın fethiyle halifelik Osmanlı'ya geçti."),
                Q("Mohaç Savaşı hangi padişah döneminde kazanılmıştır?", "Yavuz", "Kanuni", "III. Murad", "II. Selim", "B", "1526'da Kanuni döneminde Macaristan'a son verildi."),
                Q("Kanuni Sultan Süleyman'ın hayatını kaybettiği son sefer hangisidir?", "Zigetvar Seferi", "Mohaç Seferi", "Ridaniye Seferi", "İran Seferi", "A", "Kanuni 1566 yılında Macaristan'daki Zigetvar Seferi sırasında hayatını kaybetmiştir.")
            ],
            [
                E("İstanbul'un fethinin tarihsel önemini iki yönüyle yazınız.", "Yeni Çağ + strateji.", "Orta Çağ'ı kapatıp Yeni Çağ'ı açtı; Ticaret yolları Osmanlı'nın denetimine geçti.", "1453 sonrası İstanbul başkent oldu."),
                E("Yavuz Sultan Selim'in iki büyük başarısını yazınız.", "Mısır + halifelik.", "Mısır'ı fethetti (1517) ve halifeliği Osmanlı'ya kazandırdı.", "Kızıldeniz sınırlara girdi."),
                E("Preveze Deniz Savaşı'nın Osmanlı denizcilik tarihindeki önemini yazınız.", "1538 yılında Barbaros Hayreddin Paşa komutasında kazanılmıştır.", "Akdeniz'de Osmanlı hâkimiyetini sağlamlaştırmıştır.", "İspanya, Venedik ve Papalık donanmaları birleşerek Osmanlı'yı hedef aldı. 1538 Preveze Deniz Savaşı Barbaros'un komutasında kazanıldı. Sonuçta Akdeniz güvenli hâle geldi ve deniz yolları Osmanlı denetimine geçti.")
            ]),

        Topic("tyt-tar-05", "tyt-tarih", "Osmanlı Kültür ve Medeniyeti",
            "Osmanlı mimarisi, vakıf kurumu, edebiyatı ve bilim insanları.",
            "Kültür ürünlerini eser sahipleriyle eşleştirir, vakfın işlevini açıklarsın.",
            "Osmanlı Yükseliş Dönemi.",
            "Mimaride Osmanlı üslubunun zirvesi Mimar Sinan'dır: Şehzade Camii (ilk eser), Süleymaniye Camii (İstanbul), Selimiye Camii (Edirne — ustalık eseri). Külliye yapısı cami, medrese, imaret, hamam ve darüşşifayı bir araya getirir.\n\nVakıf kurumu, geliri eser ve hizmet için bağlanan kalıcı malların yönetimiydi. Cami, yol, köprü ve su yapılarının finansmanını sağladı; vakıf geliri kesintisiz hizmet üretilmesini garantiledi.\n\nEdebiyat: Divan edebiyatı, gazel, kaside, mesnevi formları; Fuzuli, Baki, Nedim. Bilim: Takiyüddin astronomi rasathanesi (1577), Piri Reis'in haritaları, Şeyh Vefa tıbbı. Eğitim medreselerde verilirdi.\n\nOsmanlı kültür ve medeniyeti, Türk-İslam geleneği ile Anadolu unsurlarını birleştirerek kendine özgü bir sanat ve edebiyat anlayışı oluşturdu. Cami, medrese ve külliyelerden oluşan vakıf eserleri hem ibadet hem de sosyal hayatın merkezi oldu. Divan edebiyatı, halk edebiyatı ve minyatür bu dönemin önemli kültür alanlarıdır.",
            "Örnek 1: Selimiye, Sinan'ın ustalık eseridir.\nÖrnek 2: Süleymaniye Külliyesi sosyal hizmet merkezidir.\nÖrnek 3: Kitab-ı Bahriye denizcilik haritasıdır.",
            "• Mimar Sinan'ın ustalık eseri Selimiye'dir.\n• Vakıf geliri kesintisiz hizmet sağlar.\n• Külliye sosyal yapı bütünüdür.\n• Vakıf sistemi, sosyal ve kültürel hizmetlerin finansmanını sağlamıştır.",
            "• Süleymaniye ile Selimiye'yi karıştırmak.\n• Vakfı bağış (bir defalık) sanmak.",
            "Mimar Sinan'ın ustalık eseri sayılan yapı hangisidir?", 5, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Mimar Sinan'ın ustalık eseri hangisidir?", "Şehzade Camii", "Süleymaniye Camii", "Selimiye Camii", "Fatih Camii", "C", "Sinan kendisi Selimiye'yi ustalık eseri olarak tanımlamıştır."),
                Q("Vakfın temel işlevi nedir?", "Askere maaş vermek", "Geliri hizmet için kalıcı bağlamak", "Vergi toplamak", "Sınırları korumak", "B", "Vakıf, geliri kesintisiz hizmet için bağlanan kurumdur."),
                Q("Divan edebiyatında gazelin ustası olarak tanınan şair kimdir?", "Fuzuli", "Piri Reis", "Takiyüddin", "Evliya Çelebi", "A", "Fuzuli gazel dalında öncüdür."),
                Q("Osmanlı Devleti'nde ilk Türkçe matbaayı kuran kişi kimdir?", "İbrahim Müteferrika", "Katip Çelebi", "Evliya Çelebi", "Nedim", "A", "İbrahim Müteferrika 1727 yılında ilk matbaayı kurmuş ve ilk Türkçe eserleri basmıştır.")
            ],
            [
                E("Külliye yapısında yer alan yapıları listeleyiniz.", "Sosyal hizmet.", "Cami, medrese, imaret, hamam, darüşşifa, kervansaray.", "Farklı ihtiyaçları tek yapıda toplar."),
                E("Vakıf sisteminin ekonomik katkısını yazınız.", "Kalıcılık.", "Gelir kaynaki bağlanarak cami, yol ve su yapıları kesintisiz finanse edildi.", "Devlet bütçesinin yükünü azalttı."),
                E("Leylâ ile Mecnun adlı eserin sahibi olan şairi ve dönemini yazınız.", "16. yüzyılda Azerbaycan Türkçesiyle eser vermiştir.", "Fuzuli, 16. yüzyıl", "Fuzuli 16. yüzyılda yaşamış bir divan şairidir. Leylâ ile Mecnun mesnevisini yazmış, eserleri Azerbaycan Türkçesi, Farsça ve Arapçadır.")
            ]),

        Topic("tyt-tar-06", "tyt-tarih", "Kurtuluş Savaşı: Hazırlık Dönemi",
            "Mondros Ateşkesi'nden TBMM'e kadar millî mücadelenin örgütlenmesi.",
            "Hazırlık dönemi kongre ve kararlarını kronolojik bağlar, Amasya Tamiri'ni değerlendirirsin.",
            "Osmanlı Kültür ve Medeniyeti.",
            "Mondros Ateşkesi (10 Kasım 1918) ile ordular dağıtıldı, topraklar işgal edilmeye başlandı. Mustafa Kemal Paşa Amasya'da yayınladığı genelgeyle (22 Haziran 1919) millî egemenliği ve kurtuluşun milletçe sağlanacağını ilan etti — bu Amasya Tamiri'dir.\n\nKongreler: Erzurum Kongresi (Temmuz 1919) millî sınırları ve manda reddini belirledi; Sivas Kongresi (Eylül 1919) tüm yurdu tek çatı altında topladı ve Heyet-i Temsiliye'yi görevlendirdi. Ankara, millî mücadelenin merkezi oldu.\n\nTBMM, 23 Nisan 1920'de Ankara'da açıldı; millî egemenlik esas alındı. Böylece hükümet (İstanbul'daki) ile millî irade ayrıştı.\n\nMillî Mücadele, millî iradenin esas alındığını ilan eden bir kurtuluş harekâtıdır. Mustafa Kemal Paşa'nın Samsun'a çıkmasıyla başlayan süreç, Erzurum ve Sivas kongreleriyle örgütlendi. Ankara, TBMM'nin açılmasıyla millî egemenliğin merkezî hâline geldi.",
            "Örnek 1: Amasya (Haziran 1919) → Erzurum (Temmuz) → Sivas (Eylül).\nÖrnek 2: Heyet-i Temsiliye, Sivas'ta kuruldu.\nÖrnek 3: TBMM 23 Nisan 1920'de açıldı.",
            "• Amasya Tamiri millî egemenliği ilk kez ortaya koydu.\n• Kongreler bölge değil tüm yurdu temsil etti.\n• TBMM'nin açılışı iki hükümet dönemini başlatır.\n• Amasya Tamiri, millî egemenlik fikrinin ilk resmî ilanı olarak kabul edilmiştir.",
            "• Kongre tarihlerini sıralamada karıştırmak.\n• Amasya'yı genelge değil kongre sanmak.",
            "Millî mücadelenin merkezi neden Ankara seçilmiştir?", 6, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Amasya Tamiri'nin ilan tarihi ne zaman?", "22 Haziran 1919", "23 Nisan 1920", "10 Kasım 1918", "9 Eylül 1922", "A", "Mustafa Kemal'in Amasya genelgesi Haziran 1919'da yayımlandı."),
                Q("Sivas Kongresi'nde kurulan organ hangisidir?", "Heyet-i Temsiliye", "TBMM", "İcra Vekilleri", "Millî Meclis", "A", "Heyet-i Temsiliye tüm yurdu temsilen görevlendirildi."),
                Q("TBMM hangi tarihte açılmıştır?", "23 Nisan 1920", "29 Ekim 1923", "1 Kasım 1922", "11 Ekim 1922", "A", "TBMM 23 Nisan 1920'de Ankara'da açıldı."),
                Q("Mustafa Kemal Paşa'nın Samsun'a çıkarak Millî Mücadele'yi başlattığı tarih hangisidir?", "19 Mayıs 1919", "23 Nisan 1920", "30 Ağustos 1922", "29 Ekim 1923", "A", "Mustafa Kemal Paşa 19 Mayıs 1919'da Samsun'a çıkmış, böylece Millî Mücadele fiilen başlamıştır.")
            ],
            [
                E("Amasya Tamiri'nin iki önemli kararını yazınız.", "Millî egemenlik + kurtuluş yolu.", "Sorunun milletçe çözüleceği ve millî egemenliğin esas olduğu belirtildi.", "Kurtuluşun halkın katılımıyla olacağı ilan edildi."),
                E("Erzurum Kongresi'nin belirlediği millî sınırı yazınız.", "Doğu sınırı.", "Doğuda Erzurum, Batı'da Sivas, Kuzey'de Karadeniz, Güney'de Antep-Maras-Urfa sınırları.", "İtilaf devletlerinin mandasına da karşı çıkıldı."),
                E("Misak-ı Millî'nin kabul edildiği tarihi ve belirlediği millî sınırı yazınız.", "Son Osmanlı Mebusan Meclisi'nde kabul edilmiştir.", "28 Ocak 1920; Irak'ın kuzeyi, Suriye ve Batı Trakya", "Misak-ı Millî 28 Ocak 1920'de kabul edildi. Belirlenen sınır Irak'ın kuzeyi, Suriye, İran ve Batı Trakya'yı kapsıyordu. Bu kararlar Misak-ı Millî fikrinin temelini oluşturdu.")
            ]),

        Topic("tyt-tar-07", "tyt-tarih", "Kurtuluş Savaşı: Cephe Dönemi",
            "İnönü'den Mudanya'ya kadar cepheler, barış görüşmeleri ve zafer.",
            "Cephe olaylarını sıralar, Sakarya ve Büyük Taarruz'un sonuçlarını açıklarsın.",
            "Kurtuluş Savaşı: Hazırlık Dönemi.",
            "Batı cephesi: I. İnönü Savaşı (Ocak 1921) ilk savunma zaferi; II. İnönü (Mart 1921) düşman taarruzunu püskürttü. Sakarya Savaşı (Ağustos-Eylül 1921) sonrası Mustafa Kemal'e Gâzilik ve Mareşallik verildi. Doğu cephesinde Ermenilerle Gümrük Antlaşması (1920) imzalandı.\n\nBüyük Taarruz (26 Ağustos 1922) ve Başkumandanlık Meydan Muharebesi ile Yunan ordusu bozguna uğratıldı; İzmir'in kurtuluşu (9 Eylül 1922) ile Batı Anadolu temizlendi. Mudanya Ateşkesi (11 Ekim 1922) ile askerî sonuç kesinleşti.\n\nLozan Barış Antlaşması (24 Temmuz 1923) tam bağımsızlığı uluslararası alanda tescilledi; kapitülasyonlar kaldırıldı, Boğazlar rejimi düzenlendi.\n\nKurtuluş Savaşı cephe dönemi, düzenli ordunun kurulmasıyla I. ve II. İnönü savaşlarında sınırın korunduğu bir aşamadır. Sakarya ve Büyük Taarruz sonrası düşman Anadolu'dan çıkarılmış, Mudanya ile ateşkes sağlanmıştır. Doğu Cephesi'nde ise Kazım Karabekir Paşa barışçı antlaşmalarla güvenliği sağlamıştır.",
            "Örnek 1: İnönü (1921) → Sakarya (1921) → Büyük Taarruz (1922).\nÖrnek 2: Sakarya sonrası Gâzilik unvanı.\nÖrnek 3: Lozan 24 Temmuz 1923.",
            "• Sakarya'da savunma zaferi kazanıldı, Büyük Taarruz'da karşı saldırı.\n• Mudanya ateşkes, Lozan barış öncesi.\n• Büyük Taarruz sonrası düşman Anadolu dışına çıkarılmış, Mudanya ile ateşkes sağlanmıştır.",
            "• Sakarya ile Büyük Taarruz'u karıştırmak.\n• Lozan'ı savaşın sonu değil, barışın başlangıcı sanmak.",
            "Sakarya Savaşı sonrası Mustafa Kemal'e verilen unvanlar nelerdir?", 7, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sakarya Savaşı sonrası verilen unvanlar hangileridir?", "Gâzilik ve Mareşallik", "Halifelik ve Gâzilik", "Başbakanlık", "Feriklik", "A", "TBMM, Sakarya zaferi sonrası bu unvanları verdi."),
                Q("İzmir'in kurtuluş tarihi hangisidir?", "9 Eylül 1922", "26 Ağustos 1922", "11 Ekim 1922", "30 Ağustos 1921", "A", "9 Eylül 1922'de İzmir kurtarıldı."),
                Q("Lozan Barış Antlaşması hangi tarihte imzalanmıştır?", "24 Temmuz 1923", "10 Kasım 1918", "23 Nisan 1920", "29 Ekim 1923", "A", "24 Temmuz 1923'te Lozan'da imzalandı."),
                Q("Yunan ordusunun Anadolu'dan çekilmesini öngören Mudanya Ateşkes Antlaşması hangi tarihte imzalanmıştır?", "11 Ekim 1922", "20 Ekim 1921", "24 Temmuz 1923", "30 Ağustos 1922", "A", "Mudanya Ateşkes Antlaşması 11 Ekim 1922'de imzalanmış, Yunan ordusunun Anadolu'dan çekilmesi kararlaştırılmıştır.")
            ],
            [
                E("Büyük Taarruz'un amacını yazınız.", "Karşı saldırı.", "Yunan ordusunu tamamen ülkeden çıkarmak ve barışı zorlamak.", "Başkumandanlık Meydan Muharebesi ile sonuçlandı."),
                E("Lozan'ın Türkiye açısından önemini üç maddeyle yazınız.", "Bağımsızlık.", "Tam bağımsızlık tescillendi, kapitülasyonlar kaldırıldı, sınırlar belirlendi.", "Yeni devlet uluslararası tanınma kazandı."),
                E("Fransa ile imzalanan Ankara Antlaşması'nın tarihini ve Türkiye'ye sağladığı iki kazanımı yazınız.", "Güney sınırını belirleyen bu antlaşma Fransa ile imzalanmıştır.", "20 Ekim 1921; güney sınırının güvenliğe kavuşması ve İtilaf bloğunun parçalanması", "Ankara Antlaşması 20 Ekim 1921'de Fransa ile imzalandı. Fransa ile sınır çizildi ve askerler bölgeden çekildi. Böylece güney sınırı güvenliğe kavuştu ve İtilaf Devletleri bloğu parçalandı.")
            ]),

        Topic("tyt-tar-08", "tyt-tarih", "İnkılaplar ve Atatürk İlkeleri",
            "Saltanat-halifelik kaldırılışı, reformlar ve Altı Ok'un açıklaması.",
            "İnkılapları tarihleriyle sıralar, Altı Ok'u örneklerle açıklarsın.",
            "Kurtuluş Savaşı: Cephe Dönemi.",
            "İnkılapların temeli, cumhuriyetin korunması ve çağdaşlaşmadır. Saltanat kaldırıldı (1 Kasım 1922), halifelik kaldırıldı (3 Mart 1924), Saltanat Hükümeti lağvedildi. Şapka Kanunu (1925), Tevhid-i Tedrisat (1924 — eğitim birliği), Medeni Kanun (1926 — kadın hakları), Harf İnkılabı (1928), Soyadı Kanunu (1934) izledi.\n\nAtatürkçülüğün temel ilkeleri Altı Ok'tur: Cumhuriyetçilik, Milliyetçilik, Halkçılık, Devletçilik, Laiklik, İnkılapçılık. Her ilke bir inkılabın karşıladığı ihtiyacı ifade eder: laiklik din-dışişleri ayrımı, inkılapçılık değişime açıklıktır.\n\nİnkılaplar geriye dönük değildir: devletin çağdaş hukuka geçmesini, birey haklarını ve birliği sağlamıştır.\n\nİnkılaplar, Türk devletinin çağdaş, laik ve hukuk temelli bir yapıya kavuşmasını sağlayan köklü değişimlerdir. Saltanat ve halifelik kaldırılarak egemenlik millete geçmiştir. Eğitimden hukuka, kadın haklarından alfabe kadar yapılan değişiklikler toplumun yeniden şekillenmesini sağlamıştır.",
            "Örnek 1: Saltanat 1922, halifelik 1924.\nÖrnek 2: Medeni Kanun 1926'da kabul edildi.\nÖrnek 3: Harf İnkılabı 1928, okuma-yayma hızlandı.",
            "• Halifelik saltanattan önce değil, sonra kaldırıldı (1924).\n• Tevhid-i Tedrisat eğitim birliğidir.\n• Altı Ok, inkıpların dayandığı ilkelerdir.\n• İnkılapların amacı, Türk devletini çağdaş ve laik bir hukuk devleti hâline getirmektir.",
            "• Tarihleri karıştırmak (1922 saltanat, 1924 halifelik).\n• Laikliği din karşıtlığı sanmak.",
            "Aşağıdakilerden hangisi en önce gerçekleşmiştir?", 8, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisi en önce gerçekleşmiştir?", "Harf İnkılabı", "Halifeliğin kaldırılması", "Saltanatın kaldırılması", "Soyadı Kanunu", "C", "Saltanat 1 Kasım 1922'de kaldırıldı; halifelik 1924'te."),
                Q("Tevhid-i Tedrisat neyi sağlar?", "Harf birliğini", "Eğitim birliğini", "Sağlık reformunu", "Askerî reformu", "B", "Tevhid-i Tedrisat, eğitim-öğretimi bir çatı altında toplar (1924)."),
                Q("Altı Ok'ta olmayan ilke hangisidir?", "Cumhuriyetçilik", "Milliyetçilik", "Demokrasi", "İnkılapçılık", "C", "Altı Ok: Cumhuriyetçilik, Milliyetçilik, Halkçılık, Devletçilik, Laiklik, İnkılapçılık."),
                Q("Türk kadınlara milletvekili seçme ve seçilme hakkı hangi yıl verilmiştir?", "1934", "1930", "1926", "1935", "A", "5 Aralık 1934'da kabul edilen yasa ile kadınlar milletvekili seçme ve seçilme hakkını kazanmıştır.")
            ],
            [
                E("Saltanatın kaldırılması ile halifeliğin kaldırılmasını tarihleriyle ayırınız.", "1922 vs 1924.", "Saltanat 1 Kasım 1922'de, halifelik 3 Mart 1924'te kaldırıldı.", "Saltanat, hükümet şekli; halifelik dini-siyasi unvandır."),
                E("Laikliğin inkılabın amacı olduğunu iki örnekle açıklayınız.", "Din-dışişleri.", "Şer'iye ve Evkaf Vekaleti kaldırıldı; eğitim devlet denetimine alındı.", "Din, bireysel inanç alanı olarak korundu."),
                E("Türk Medeni Kanunu'nun kabul yılını ve getirdiği yeniliklerden ikisini yazınız.", "İsviçre Medeni Kanunu esas alınarak hazırlanmıştır.", "1926; kadın-erkek eşitliği ve mirasta eşitlik", "Türk Medeni Kanunu 1926 yılında kabul edildi. Bu kanunla medeni evlilik, kadın-erkek eşitliği ve mirasta eşitlik getirildi. Böylece Osmanlı'dan kalan çok eşlilik ve kadının kısıtlı hakları ortadan kalktı.")
            ]),

        // ---------------- TYT COĞRAFYA ----------------
        Topic("tyt-cog-01", "tyt-cografya", "Doğa, İnsan ve Coğrafi Konum",
            "Coğrafyanın bölümleri, paralel-meridyen, Türkiye'nin mutlak ve göreceli konumu.",
            "Enlem ve boylam etkilerini ayırırsın; Türkiye'nin matematik konumunu yazarsın.",
            "Temel harita okuma.",
            "Mutlak (matematik) konum ekvator ve başlangıç meridyenine göre belirlenir: Türkiye 36°–42° Kuzey paralelleri, 26°–45° Doğu meridyenleri arasındadır. İki meridyen arası zaman farkı her yerde 4 dakikadır.\n\nCoğrafi konum, bir yerin enlem-boylam ile belirlenen mutlak konumu ya da çevresine göre göreli konumudur. İklim, yıllar boyunca ölçülen hava durumu ortalamasıdır; hava ise kısa süreli olaydır. Coğrafi faktörler: iklim, yer şekilleri, su, toprak ve bitki örtüsü. İnsan bu faktörlerle etkileşim içindedir: yerleşim, tarım ve ulaşım koşullarını büyük ölçüde coğrafi çevre belirler.",
            "Örnek: Türkiye'nin en doğusu (45° D) ile en batısı (26° D) arasında 19 × 4 = 76 dakika yerel saat farkı vardır.",
            "• Enleme bağlı değişimler (sıcaklık, gece-gündüz süresi) matematik konumdur.\n• Yükselti, denizellik ve dağların uzanışı göreceli (özel) konumdur.\n• İklim uzun süreli ortalamalardan, hava ise günlük olaylardan oluşur; ikisi karıştırılmamalıdır.",
            "• Yükseltiye bağlı soğumayı enlem (matematik konum) sanmak.",
            "Türkiye'nin doğusu ile batısı arasındaki 76 dakikalık saat farkını hesaplayınız.", 1, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Ardışık iki meridyen arasındaki yerel saat farkı kaç dakikadır?", "2", "4", "15", "60", "B", "Dünya 360°'yi 24 saatte (1440 dk) döndüğü için 1° = 4 dk."),
                Q("Hangisi Türkiye'nin göreceli (özel) konumunun sonucudur?", "Dört mevsimin yaşanması", "Doğuya doğru yükseltinin ve karasallığın artması", "Kuzey yarım kürede bulunması", "Yerel saatin doğuda ileri olması", "B", "Yükselti ve yer şekilleri özel konum sonucudur."),
                Q("Türkiye hangi paraleller arasında yer alır?", "36°-42° Güney", "36°-42° Kuzey", "26°-45° Kuzey", "0°-15° Kuzey", "B", "Türkiye 36°-42° Kuzey paralellerindedir."),
                Q("Hava durumu ile iklim arasındaki fark nedir?", "İkisi de aynı şeydir", "İklim uzun yıllık ortalamalardır, hava kısa süreli durumdur", "Hava uzun süreli, ikim kısa sürelidir", "Hava yalnızca sıcaklıktır", "B", "İklim istatistiksel ortalamadır; hava olayı değişkendir.")
            ],
            [
                E("15° boylam farkı kaç saat yerel saat farkına karşılık gelir?", "15 × 4 dakika.", "1 saat (60 dakika)", "Her 15° = 1 saat."),
                E("Antalya'nın aynı enlemdeki başka yerlere göre daha ılıman olmasının sebebi nedir?", "Denizellik ve Toroslar.", "Göreceli (özel) konum", "Denize kıyısı ve dağların konumu özel konumdur."),
                E("Bir şehrin göreli konumunu nasıl tarif edersiniz?", "Çevresine göre.", "Örnek: Ankara, İç Anadolu'da, Kızılırmak Nehri'nin batısındadır.", "Göreli konum, çevre yerlerle ilişkidir.")
            ]),

        Topic("tyt-cog-02", "tyt-cografya", "Harita Bilgisi ve İklim Elemanları",
            "Ölçek, izohipsler, sıcaklık, basınç ve rüzgâr.",
            "Harita ölçeğiyle gerçek uzunluk hesaplarsın; izohipslerde vadi, sırt ve eğimi okursun.",
            "Doğa, insan ve coğrafi konum.",
            "Harita ölçeği küçültme oranıdır: payda büyüdükçe harita küçülür, ayrıntı azalır. İzohips (eş yükselti) eğrilerinin sıklaştığı yerde eğim fazladır. Yükseldikçe sıcaklık her 200 metrede yaklaşık 1°C azalır.\n\nHarita bilgisi, bir bölgeyi yüzeyde anlayabilmek için yön, ölçek, yükseklik ve iklim verilerini birlikte okumayı gerektirir. İklim elemanları sıcaklık, yağış, nem, rüzgâr ve basınç gibi ölçülen değerlerdir; bu veriler iklim grafiğinde bir arada sunulur. Yerel saat farkı boylamla, iklim değişimi ise genellikle denizellikle yakınlıkla ilişkilidir. Pusula ile yön belirlerken manyetik kuzeyin gerçek kuzeyden ayrıldığı unutulmamalıdır.",
            "Örnek: 1/500.000 ölçekli haritada 4 cm gelen yol gerçekte 4 × 5 km = 20 km'dir.",
            "• Rüzgâr yüksek basınçtan alçak basınca doğru eser.\n• Kıyı çizgisi her zaman 0 metre izohipsidir.\n• Yön için manyetik sapmayı, iklim için iklim grafiğindeki sıcaklık ve yağış birlikteliğini dikkate al.",
            "• Paydası büyük ölçeği 'büyük ölçekli harita' sanmak (tam tersi, 1/1.000.000 küçüktür).",
            "1/200.000 ölçekli haritada 6 cm gösterilen yol gerçekte kaç km'dir?", 2, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("İzohips eğrilerinin birbirine çok yaklaştığı bir yerde aşağıdakilerden hangisi artar?", "Yükselti azalır", "Eğim ve akarsu akış hızı artar", "Harita büyür", "Sıcaklık her zaman artar", "B", "Eş yükselti eğrileri sıklaştıkça yamaç dikleşir."),
                Q("Aşağıdaki ölçeklerden hangisi en ayrıntılı (en büyük ölçekli) haritayı verir?", "1/1.000.000", "1/500.000", "1/100.000", "1/2.000.000", "C", "Paydası en küçük olan 1/100.000 en az küçültme yaptığı için en büyük ölçeklidir."),
                Q("Yüksekten alçak basınca doğru oluşan yatay hava hareketine ne denir?", "Nem", "Rüzgâr", "Bulut", "Yağış", "B", "Basınç farkı rüzgâr oluşturur."),
                Q("Pusulanın gösterdiği manyetik kuzey ile coğrafi kuzey arasındaki açıya ne denir?", "Eğim açısı", "Manyetik sapma", "Yerel saat farkı", "Enlem farkı", "B", "Pusula iğnesi manyetik kuzey kutbunu gösterir; coğrafi kuzeyden ayrıldığı için aradaki açı manyetik sapma olarak adlandırılır.")
            ],
            [
                E("Deniz seviyesinde 20°C olan hava 1000 m yükseklikte yaklaşık kaç °C olur?", "Her 200 m'de 1°C düşer.", "15°C", "1000 / 200 = 5°C azalır; 20 - 5 = 15°C."),
                E("1/300.000 ölçeğinde 1 cm gerçekte kaç km'dir?", "5 sıfır silinir.", "3 km", "300.000 cm = 3 km."),
                E("Bir ülkenin iklimini tanımak için sıcaklık ve yağış verilerini birlikte gösteren grafiğin adını yazınız.", "Sıcaklık eğrisi ile yağış sütunları aynı grafikte okunur.", "İklim grafiği", "İklim grafiğinde sıcaklık eğrisi ve yağış sütunları birlikte yorumlanır; böylece mevsimlere göre sıcaklık ile yağış rejimi aynı anda görülebilir.")
            ]),

        Topic("tyt-cog-03", "tyt-cografya", "İklim Türleri ve Türkiye'de İklim",
            "İklim türlerinin dağılış nedenleri, Türkiye'nin iklim bölgeleri ve özellikleri.",
            "İklim türlerini ayırır, Türkiye'nin iklim bölgelerini açıklarsın.",
            "Harita Bilgisi ve İklim Elemanları.",
            "İklim türleri kuşak konumuna göre belirlenir: Ekvatoral (her ay 25°C üstü, bol yağış), Çöl (gece-gündüz aşırı fark, yıllık yağış az), Akdeniz (kışın yağışlı, yaz kurak), Karasal (iç ve doğu kesimler, karlı-soğuk kış), Okyanusal (Batı Avrupa, ılıman ve nemli), Tundra ve Buzul.\\n\\nTürkiye'de üç iklim bölgesi görülür: Akdeniz iklimi kıyı şeridinde (yağmur kışın düşer, yaz kurak), Karasal iklim iç kesimlerde (sıcaklık farkı büyük, kar yağışlı kış), Karadeniz iklimi kuzey kıyısında (her mevsim yağışlı, yaz da nemli). Geçiş iklimleri kıyıda yükseklikle de değişir.\n\nİklim türleri, yıllık sıcaklık rejimi ile yağış rejiminin birlikte değerlendirilmesine göre adlandırılır. Akdeniz ikliminde yazlar sıcak ve kurak, kışlar ılık ve yağışlıdır; Karadeniz ikliminde her mevsim yağışlıdır. Karasal iklimde yıllık sıcaklık farkı büyük, yağış azdır ve karasallık arttıkça iklim sertleşir. İklimin belirlenmesinde en etkili faktör konumla birlikte yükseltidir.",
            "Örnek 1: Antalya Akdeniz iklimindedir: yaz kurak, kış ılıman ve yağışlı.\\nÖrnek 2: Erzurum karasaldır: kışın -20°C'yi görür.\\nÖrnek 3: Trabzon Karadeniz iklimindedir: yazın bile yağış alır.",
            "• İklimi belirleyen en önemli faktör kuşak (enlem) konumudur.\\n• Akdeniz'de yağış kışın, Karadeniz'de her mevsim düşer.\\n• Karasal iklimde yıllık sıcaklık farkı en büyüktür.\n• Yağışın hangi mevsimde düştüğüne ve sıcaklık farkının büyüklüğüne bakarak iklim türünü belirle.",
            "• Karadeniz iklimini Akdeniz ile karıştırmak (Karadeniz yazın da yağışlıdır).\\n• İklim ile hava olayını karıştırmak (iklim uzun yıllık ortalamadır).",
            "Türkiye'de kışın en çok kar yağan bölgesi hangisidir?", 3, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Akdeniz ikliminin temel özelliği nedir?", "Yazın kışın da yağışlıdır", "Kışın yağışlı, yaz kuraktır", "Her mevsim kuraktır", "Yıl boyu bol yağışlıdır", "B", "Akdeniz ikliminde yağış kış aylarında düşer, yaz kurak geçer."),
                Q("Karadeniz iklimi nerede görülür?", "İç Anadolu", "Doğu Anadolu", "Kuzey kıyı şeridi", "Güneydoğu Anadolu", "C", "Karadeniz kıyısı boyunca her mevsim yağışlı iklim hâkimdir."),
                Q("İklim türünün belirlenmesinde en önemli faktör hangisidir?", "Yükselti", "Kuşak (enlem) konumu", "Toprak yapısı", "Nüfus yoğunluğu", "B", "Kuşak konumu sıcaklık ve yağış rejimini temel belirler."),
                Q("Akdeniz ikliminde yağışların büyük bölümü hangi mevsimde düşer?", "İlkbaharda", "Yazın", "Kışın", "Sonbaharda", "C", "Akdeniz ikliminde yazlar yüksek basınç etkisiyle kurak, kışlar alçak basınçla yağışlı geçer; yıllık yağışın çoğu kış aylarında düşer.")
            ],
            [
                E("Akdeniz ile Karadeniz iklimini iki farkla karşılaştırınız.", "Yağış rejimi ve yaz.", "Akdeniz: yaz kurak, kış yağışlı; Karadeniz: her mevsim yağışlı.", "Karadeniz nemli ve ılıman, Akdeniz'de yaz kuraklığı belirgindir."),
                E("Karasal iklimin iki özelliğini yazınız.", "Sıcaklık farkı ve kar.", "Yıllık sıcaklık farkı büyüktür; kışın kar yağışlı ve soğuktur.", "İç kesimlerde gece-gündüz farkı da yüksektir."),
                E("Okyanus (batı kıyı) iklimi ile karasal iklim arasında sıcaklık yönünden iki fark yazınız.", "Okyanus etkisi sıcaklığı dengeler, karasallık sıcaklığı uçlaştırır.", "Okyanus ikliminde yıllık sıcaklık farkı azdır ve kışlar ılıktır; karasal iklimde yıllık fark büyük ve kışlar çok soğuktur.", "Okyanus ikliminde deniz etkisi sıcaklığı yumuşatır: yaz serin, kış ılık geçer. Karasal iklimde deniz etkisi olmadığından yazlar sıcak, kışlar çok soğuk olur ve yıllık sıcaklık farkı büyür.")
            ]),

        Topic("tyt-cog-04", "tyt-cografya", "Türkiye'nin Yer Şekilleri ve Akarsuları",
            "Dağlar, platolar, ovalar, akarsu rejimleri ve yer altı suları.",
            "Türkiye'nin yer şekillerini ve akarsu özelliklerini açıklarsın.",
            "İklim Türleri ve Türkiye'de İklim.",
            "Türkiye'nin yer şekilleri üç ana bölümdedir: Kuzeyde Karadeniz Dağları (Doğu Karadeniz en yüksek, yayla kültürü), batı ve güneyde Toroslar (Akdeniz kıyısını sınırlar, Toros geçitleri), iç kesimde Anadolu Platoları. En büyük ovalar Çukurova, Konya, Bursa ovalarıdır.\\n\\nAkarsular: Kızılırmak en uzun (1355 km), Fırat ve Dicle akar dışına çıkar. Karadeniz akarsuları kısa ve dik akışlıdır; Torosların kuzeyinden çıkanlar Akdeniz'e dökülür. Akarsu rejimleri yağış rejimine bağlıdır: Karadeniz'de debi yıl boyu yüksek, İç Anadolu'da bahar taşkınları görülür.\\n\\nYer altı suları kireçtaşlarında oluşur; magaralar ve buzul gölleri yer şekillerinin mirasidir.\n\nTürkiye yer şekilleri bakımından genç ve yüksek dağlarla çevrili, iç kesimlerde platoların, kıyılarda ovaların bulunduğu bir ülkedir. Akarsularımızın rejimi beslenme kaynaklarına göre şekillenir: Karadeniz akarsuları yıl boyu düzenli, Akdeniz akarsuları ise yazın kuruyan rejime sahiptir. Büyük ovalarımız nehirlerin taşıdığı alüvyonların birikmesiyle oluşur. Yeraltı suları ile mağaralar kalkerli alanlarda daha sık görülür.",
            "Örnek 1: Kızılırmak, Karadeniz'e dökülmez (iç drenajla Tuz Gölü'ne yakındır).\\nÖrnek 2: Dicle ve Fırat, Dicle'nin Irak topraklarında Basra Körfezi'ne dökülmesi.\\nÖrnek 3: Kapadokya'daki peribacaları tüf oluşumudur.",
            "• Karadeniz akarsuları kısa, dik ve debisi yüksektir.\\n• En uzun akarsu Kızılırmak'tır.\\n• Ovalar tarımın ve nüfusun yoğunlaştığı alanlardır.\n• Akarsunun rejimini beslenme kaynağına, ovanın oluşumunu ise alüvyon birikimine bağla.",
            "• Kızılırmak'ı Fırat sanmak.\\n• Akdeniz kıyısındaki ovaları Karadeniz akarsularının oluşturduğunu düşünmek.",
            "Türkiye'nin en uzun akarsuyu hangisidir?", 4, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Türkiye'nin en uzun akarsuyu hangisidir?", "Fırat", "Dicle", "Kızılırmak", "Sakarya", "C", "Kızılırmak yaklaşık 1355 km ile Türkiye'nin en uzun akarsuyudur."),
                Q("Doğu Karadeniz akarsularının özelliği nedir?", "Uzun ve yavaş akar", "Kısa, dik ve debisi yüksek akar", "Tamamen kurak mevsim geçirir", "Buharlaşır", "B", "Dar kıyı şeridi ve dik yamaçlar kısa, hızlı akış sağlar."),
                Q("En büyük ovalarımızdan Çukurova hangi bölgededir?", "Karadeniz", "Ege", "Akdeniz (Çukurova)", "Doğu Anadolu", "C", "Çukurova, Toroslar ile Akdeniz arasında yer alır."),
                Q("Türkiye'nin en büyük gölü ve tuzlu suya sahip olan göl hangisidir?", "Tuz Gölü", "Van Gölü", "Beyşehir Gölü", "Eğirdir Gölü", "B", "Van Gölü, yaklaşık 3.700 km² yüzey alanıyla Türkiye'nin en büyük gölüdür ve kapalı havza özelliği nedeniyle tuzludur.")
            ],
            [
                E("Kızılırmak ile Fırat'ı döküldükleri yer açısından ayırınız.", "İç vs dış drenaj.", "Kızılırmak büyük ölçüde iç drenaja sahiptir; Fırat Basra Körfezi'ne (denize) dökülür.", "Fırat-Tigris havzası dış akışlıdır."),
                E("Karadeniz kıyısındaki yaylaların oluşumunu açıklayınız.", "Yükseklik ve iklim.", "Karadeniz Dağları'nın yükseklik kuşakları serin yayla iklimi oluşturur.", "Yayla, yükseklikle ılımanlaşan yer şeklidir."),
                E("Akarsuların denize döküldüğü ağızlarda biriken alüvyonla oluşan ovanın adını yazınız.", "Akarsu, taşıdığı malzemeyi ağızda yavaşlamasına bağlı olarak bırakır.", "Delta ovası", "Akarsu taşıdığı alüvyonu denize döküldüğü yerde akış hızı azaldığı için bırakır. Bu birikim zamanla genişler ve delta ovasını oluşturur.")
            ]),

        Topic("tyt-cog-05", "tyt-cografya", "Doğal Afetler ve Çevre Sorunları",
            "Deprem, sel, erozyon, çığ ve iklim değişikliğinin nedenleri, önlemleri.",
            "Afet türlerini nedenleriyle ayırır, önleme yollarını önerirsin.",
            "Türkiye'nin Yer Şekilleri ve Akarsuları.",
            "Deprem, yer kabuğundaki fay hareketleriyle oluşur; Türkiye deprem kuşağındadır (Kuzey Anadolu ve Doğu Anadolu fayları). Önlem: sağlam zemin, depreme dayanıklı yapı, tahliye planı.\\n\\nSel, yoğun yağış veya hızlı erime sonucu akarsu yataklarının taşmasıdır; erozyon toprak kaybıdır (rüzgâr, su, aşırı otlatma). Çığ, dik yamaçlarda kar kütlelerinin kaymasıdır.\\n\\nÇevre sorunları: hava kirliliği, orman yangınları, iklim değişikliği (sera gazları), çölleşme. Önlemler: erozyona karşı teraslama ve ağaçlandırma, orman yangınına karşı gözetleme, yenilenebilir enerji kullanımı.\n\nDoğal afetler oluşum kaynaklarına göre jeolojik, atmosferik ve hidrolojik afetler olarak gruplanır. Deprem, heyelan ve volkanik patlama yer kabuğu hareketleriyle; kasırga, dolu ve fırtına ise atmosfer olaylarıyla oluşur. Afetlerin yıkıcı etkisi önlem ve hazırlık çalışmalarıyla azaltılabilir. Çevre sorunlarından erozyon hem doğal hem de insan kaynaklı nedenlerle toprak kaybına yol açar.",
            "Örnek 1: 1999 Marmara depremi Kuzey Anadolu fay hattı üzerindedir.\\nÖrnek 2: Toroslar'daki orman yangınları yaz kuraklığıyla artar.\\nÖrnek 3: Aşırı otlatma erozyonu hızlandırır.",
            "• Deprem afet değil, doğa olayıdır; kayıptan sorumlu yapıdır.\\n• Erozyonun üç nedeni: su, rüzgâr, insan etkisi.\\n• İklim değişikliğinin başlıca nedeni sera gazı salımıdır.\n• Afetlerin kaynağını belirle: yer kabuğu ise jeolojik, atmosfer ise meteorolojik afetlerdendir.",
            "• Depremi doğal afet sayıp tek nedenini fay sanmak (zemin ve yapı da etkilidir).\\n• Erozyonu yalnızca su kaynaklı sanmak.",
            "Deprem riskini azaltmak için yapılar nasıl olmalıdır?", 5, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Doğal afetlerden hangisi yer kabuğu hareketleriyle oluşur?", "Sel", "Deprem", "Çığ", "Erozyon", "B", "Deprem, fay hareketleriyle enerjinin boşalması sonucudur."),
                Q("Toprak kaybına en çok katkı sağlayan insan etkisi hangisidir?", "Ağaç dikimi", "Aşırı otlatma ve ormansızlaşma", "Sürüm", "Sulama", "B", "Bitki örtüsü azalınca kök tutunumu kaybolur."),
                Q("Sera gazlarının artışının temel sonucu nedir?", "Ozon delinmesi", "Küresel ısınma", "Asit yağmuru", "Çölleşme", "B", "Isının hapsedilmesi sıcaklık artışına yol açar."),
                Q("Aşağıdakilerden hangisi atmosfer olaylarının neden olduğu doğal afetlerden biridir?", "Deprem", "Kasırga", "Heyelan", "Volkanik patlama", "B", "Kasırga, yüksek basınçlı sistemlerle oluşan güçlü rüzgâr ve yağış olaylarıdır; yer kabuğu hareketleriyle değil atmosfer olaylarıyla meydana gelir.")
            ],
            [
                E("Erozyonu önleyecek üç önlem yazınız.", "Bitki örtüsü ve teras.", "Ağaçlandırma, teraslama, aşırı otlatmayı önleme.", "Kökler toprağı tutar, teras suyu yavaşlatır."),
                E("Deprem anında yapılması gereken ilk üç davranışı yazınız.", "Güvenlik.", "Sağlam masa altına sığın, asansör kullanma, elektrik-üçlü kapatma.", "Sarsıntı bitince binayı terk et."),
                E("Depremde can kaybını azaltmak için binalarda uygulanan iki mühendislik önlemi yazınız.", "Zemin ve taşıyıcı sistem birlikte değerlendirilmelidir.", "Zemin etüdüne uygun güçlendirilmiş temel yapılması ve dayanıklı betonarme taşıyıcı sistemin kullanılması.", "Önce zemin etüdü ile taşıma gücü belirlenir, buna göre temel ve perde duvarlar tasarlanır. Ardından deprem yönetmeliğine uygun betonarme taşıyıcı sistem kullanılarak binanın sağlamlığı artırılır.")
            ]),

        Topic("tyt-cog-06", "tyt-cografya", "Nüfus ve Yerleşme",
            "Nüfus artış hızı, göç, nüfus piramidi ve yerleşme türleri.",
            "Nüfus verilerini yorumlar, göç nedenlerini açıklarsın.",
            "Doğal Afetler ve Çevre Sorunları.",
            "Nüfus artışı doğurganlık ve ölüm hızına bağlıdır: gelişmiş ülkelerde artış yavaş (Almanya, Japonya), gelişmekte olanlarda hızlıdır. Türkiye'nin nüfus artışı düşmekle birlikte hâlâ pozitiftir.\\n\\nGöç: kırsaldan kente (iç göç) ve yurtdışına (dış göç). İç göçün nedenleri iş, eğitim, hizmet; sonuçları kentleşme, gecekondulaşma, trafik. Nüfus piramidinde geniş taban genç nüfusu, dar taban yaşlı nüfusu gösterir.\\n\\nYerleşme türleri: kırsal (köy, yayla) ve kentsel (şehir, metropol). Yerleşimleri belirleyen faktörler: su, ulaşım, iklim, kaynaklar.\n\nNüfusun büyüklüğü ve dağılışı doğal artış ile göç hareketleriyle sürekli değişir. Nüfus piramidi, yaş ve cinsiyet kırılımındaki nüfusun yapısını gösterir; geniş tabanlı piramit genç nüfusun çok olduğunu, dar tabanlı piramit ise doğum oranının düşük olduğunu gösterir. Kentleşme ve iç göç, nüfusun kırsaldan kentlere kaymasına neden olur. Nüfusun yoğun olduğu yerlerde yerleşim biçimi ve hizmet ihtiyacı farklılaşır.",
            "Örnek 1: Almanya'da yaşlı nüfus oranı yüksektir (dar tabanlı piramit).\\nÖrnek 2: Doğu'dan Batı'ya iç göç en yoğun dönem 1950-1970'dir.\\nÖrnek 3: Sanayi ve hizmet, kentleşmenin itici gücüdür.",
            "• Nüfus artış hızı, doğurganlık - ölüm hızı farkıdır.\\n• İç göç, kırsaldan kentsel alandaki harekettir.\\n• Geniş tabanlı piramit, genç nüfusun çok olduğunu gösterir.\n• Piramidin tabanına bak: genişse genç nüfus fazla, dar ise doğum oranı düşük ve yaşlanma başlamıştır.",
            "• Göç ile nüfus artışını karıştırmak.\\n• Piramitte geniş tabanı yaşlı nüfus sanmak.",
            "Geniş tabanlı nüfus piramidi neyi gösterir?", 6, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Geniş tabanlı nüfus piramidi hangi özelliği gösterir?", "Yaşlı nüfus fazladır", "Genç nüfus fazladır", "Nüfus azalmıştır", "Göç almamıştır", "B", "Geniş alt bant, yüksek doğum oranını (genç nüfus) gösterir."),
                Q("İç göçün başlıca nedeni hangisidir?", "Doğal afet", "İş ve eğitim olanakları", "İklim değişikliği", "Sınır kapanması", "B", "Kırsaldaki yetersizlikler kente çeker."),
                Q("Aşağıdakilerden hangisi kentleşmenin sonuçlarından biri değildir?", "Gecekondulaşma", "Trafik yoğunluğu", "Nüfus piramidinin genişlemesi", "Kent hizmetlerinde yoğunluk", "C", "Kentleşme piramidi değil, nüfusun dağılımını etkiler."),
                Q("Bir ülkede belirli bir dönemde doğum sayısından ölüm sayısı çıkarıldığında elde edilen farka ne denir?", "Doğal artış", "Göç fazlası", "Nüfus yoğunluğu", "Kentleşme oranı", "A", "Doğum sayısı ile ölüm sayısı arasındaki fark doğal artışı verir; göçün etkisi ayrı hesaplanır.")
            ],
            [
                E("İç göçün iki nedenini ve iki sonucunu yazınız.", "Neden-sonuç.", "Neden: iş, eğitim, hizmet; sonuç: kentleşme, gecekondulaşma.", "Kent nüfusu artar, kırsal boşalır."),
                E("Türkiye'nin nüfus artış hızının düşme nedenini yazınız.", "Doğurganlık.", "Kadınların eğitimi, şehirleşme ve doğum kontrolüyle doğurganlık azalmıştır.", "Ölüm hızı da düşmekle birlikte fark kapanmaktadır."),
                E("Nüfus piramidinin dar tabanlı olması hangi durumu gösterir? Açıklayınız.", "Piramidin tabanı 0-14 yaş grubunu temsil eder.", "Doğum oranının düşük olması ve toplumun yaşlanmaya başlaması.", "Taban daraldığında doğan bebek sayısı azalır; alttaki kuşak üsttekini geçmediği için nüfus oranı düşer ve yaşlı nüfusun payı artar.")
            ]),

        Topic("tyt-cog-07", "tyt-cografya", "Türkiye'de Ekonomik Faaliyetler",
            "Tarım, madencilik, sanayi ve turizmin dağılışı; dış ticaret.",
            "Ekonomik faaliyetleri kaynak ve konumla ilişkilendirirsin.",
            "Nüfus ve Yerleşme.",
            "Tarım: buğday İç Anadolu'da, pamuk Çukurova'da, fındık Karadeniz'de, zeytin Ege'de yetişir. Sulama sorunu güneydoğuda önemlidir. Türkiye tarımda kendi kendine yeterlidir ama kuraklık riski taşır.\\n\\nMadencilik: linyit (Afyon, Soma), demir (Divriği), bakır (Maden), krom (Eskişehir). Sanayi: Marmara'da yoğunlaşmıştır (İstanbul, Kocaeli, Bursa); enerji ihtiyacının bir kısmı ithal petrol ve doğal gazla karşılanır.\\n\\nTurizm: kıyı turizmi (Akdeniz-Ege), kültür turizmi (Kapadokya, Efes), kış turizmi (Erzurum, Uludağ). Dış ticarette ithalat-ihracat dengesizliği ve enerji bağımlılığı sorunları öne çıkar.\n\nEkonomik faaliyetler birincil (tarım, madencilik), ikincil (sanayi) ve üçüncül (hizmet) sektör olarak sınıflanır. Türkiye'de tarım hâlâ geniş istihdam sağlar, ancak işletmeler genellikle küçük ölçeklidir. Sanayi yoğunluğu ulaşım, enerji ve iş gücü gibi altyapı koşullarına bağlıdır. Dış ticarette ithalatın ihracattan fazla olması açığa, fazla olması fazlaya yol açar.",
            "Örnek 1: Fındık, Karadeniz'in iklimine bağlıdır (sertifika: Giresun).\\nÖrnek 2: Soma ve Afyon linyit havzalarıdır.\\nÖrnek 3: Kocaeli sanayi ve liman kentidir.",
            "• Tarımsal ürün dağılımı iklim ve toprakla belirlenir.\\n• Sanayi Marmara'da yoğunlaşmıştır.\\n• Enerji ithalatı dış ticaret açığını büyütür.\n• Sektör sırasını aklında tut: tarım birincil, sanayi ikincil, hizmet üçüncül sektördür.",
            "• Her ürünü her bölgede yetiştirmek (yanlış ürün-bölge eşleşmesi).\\n• Sanayinin her yere eşit dağıldığını sanmak.",
            "Fındık üretiminde öncü bölge hangisidir?", 7, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Fındık üretimi en çok hangi bölgededir?", "Akdeniz", "Karadeniz", "İç Anadolu", "Doğu Anadolu", "B", "Karadeniz'in nemli ve serin iklimi fındığa uygundur."),
                Q("Türkiye'nin en yoğun sanayi bölgesi neresidir?", "Marmara", "Ege", "Karadeniz", "Güneydoğu", "A", "İstanbul, Kocaeli ve Bursa sanayinin merkezidir."),
                Q("Dış ticaret açığının başlıca nedeni nedir?", "Turizm geliri", "Enerji (petrol-doğalgaz) ithalatı", "Tarım ihracatı", "Hizmet ihracatı", "B", "Enerji bağımlılığı ithalatı artırır."),
                Q("Türkiye'de tarımsal üretimin en yaygın biçimi hangisidir?", "Sanayi tipi tarım", "Aile işletmeciliğine dayalı küçük ölçekli üretim", "Devlet çiftliklerinde üretim", "Yalnızca büyük holdinglerin üretimi", "B", "Mirascılık ve arazi parçalanması nedeniyle tarım üretimi çoğunlukla aile işletmelerinde küçük ölçekte yapılır.")
            ],
            [
                E("Bir tarım ürününü yetiştirmek için gereken iki doğal koşulu yazınız.", "İklim ve toprak.", "Uygun sıcaklık-yağış rejimi ve verimli toprak.", "Ürün, koşullara göre seçilir."),
                E("Marmara'da sanayinin yoğunlaşmasının iki nedenini yazınız.", "Ulaşım ve pazar.", "Liman/ulaşım avantajı ve büyük tüketim pazarı.", "Tarihî sanayi birikimi de etkilidir."),
                E("Bir bölgede sanayi tesislerinin kurulabilmesi için gereken iki altyapı koşulunu yazınız.", "Enerji, ulaşım ve iş gücü seçeneklerinden yararlanınız.", "Yeterli enerji arzı ve gelişmiş ulaşım altyapısı.", "Fabrikanın çalışması için sürekli enerji gerekir; hammadde ve ürünün pazarına ulaşımı sağlamak için de yol, liman veya demiryolu gibi ulaşım olanakları bulunmalıdır.")
            ]),

        Topic("tyt-cog-08", "tyt-cografya", "Küresel Bağlantılar ve Çevre Bilinci",
            "Küreselleşme, ulaşım ağları, uluslararası iş birliği ve sürdürülebilirlik.",
            "Küresel ilişkileri ve çevre bilincini örneklerle açıklarsın.",
            "Türkiye'de Ekonomik Faaliyetler.",
            "Küreselleşme, ülkelerin ekonomik-siyasi-kültürel olarak birbirine bağlı olmasını ifade eder. Ulaşım ağları (İpek Yolu, Kuzey-Güney Koridoru, hava hatları) ve iletişim teknolojileri bu bağı güçlendirir.\\n\\nUluslararası iş birliği: BM, NATO, AB, OECD, İİT. Türkiye'nin üyelikleri ve komşuluk ilişkileri jeopolitik önem taşır.\\n\\nSürdürülebilir kalkınma, bugünün ihtiyacını gelecek nesillerin hakkından çalmadan karşılamaktır. Çevre bilinci: yenilenebilir enerji, geri dönüşüm, karbon ayak izi, yeşil binalar. İklim değişikliğiyle mücadelede bireysel ve toplumsal sorumluluk ortaktır.\n\nKüreselleşme, ülkeler arasındaki ekonomik, kültürel ve teknolojik bağların güçlenmesidir. Uluslararası iş bölümü sayesinde mal ve hizmetler sınırlar ötesinde dolaşır, rekabet artar. Bu süreç yerel kültürleri zayıflatırken bilgiye erişimi de kolaylaştırır. Çevre bilinci ise doğal kaynakların sürdürülebilir kullanılması için bireysel ve toplumsal davranışları kapsar.",
            "Örnek 1: Konteyner gemileri ve hava kargo, küresel ticareti taşır.\\nÖrnek 2: Paris Anlaşması, karbon salımını azaltmayı hedefler.\\nÖrnek 3: Geri dönüşüm, kaynak tüketimini düşürür.",
            "• Küreselleşme yalnızca ekonomik değildir (kültürel-siyasi).\\n• Sürdürülebilirlik, kaynakları gelecek nesillere de bırakmaktır.\\n• Ulaşım teknolojisi, uzaklığı ekonomik olarak kısaltır.\n• Küreselleşmeyi ekonomik bağların güçlenmesi, çevre bilincini ise kaynakların bilinçli kullanımı olarak tanımla.",
            "• Sürdürülebilirliği kalkınma karşıtı sanmak.\\n• Küreselleşmeyi yalnızca internetle sınırlamak.",
            "Sürdürülebilir kalkınmanın temel ilkesi nedir?", 8, 20,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sürdürülebilir kalkınmanın temel ilkesi nedir?", "Bugünün ihtiyacını gelecek nesillerin hakkından çalmadan karşılamak", "Kaynakları hızla tüketmek", "Yalnızca sanayiyi büyütmek", "Göçü durdurmak", "A", "WCED tanımı: gelecek nesillerin ihtiyacı korunur."),
                Q("Küreselleşmenin en güçlü taşıyıcısı hangisidir?", "Ulaşım ve iletişim teknolojileri", "Sınır duvarları", "Yerel pazarlar", "Kırsal nüfus", "A", "Hızlı taşıma ve internet bağımlılığı güçlendirir."),
                Q("Aşağıdakilerden hangisi çevre bilinci davranışlarından biridir?", "Tek kullanımlık plastik", "Geri dönüşüm", "Kömür yakımı", "Aşırı otlatma", "B", "Geri dönüşüm kaynak tüketimini ve atığı azaltır."),
                Q("Küreselleşmenin ekonomiye en belirgin katkısı hangisidir?", "Mal ve hizmetlerin sınırlar ötesi serbest dolaşımı", "Yerel kültürlerin hızla yok olması", "İşsizliğin tüm ülkelerde artması", "Tarımsal üretimin tamamen durması", "A", "Küreselleşmeyle ticaret ve yatırım engelleri azalır; mal, hizmet ve sermaye ülkeler arasında serbestçe dolaşır.")
            ],
            [
                E("Küreselleşmenin iki olumlu ve bir olumsuz etkisini yazınız.", "Fırsat ve risk.", "Olumlu: ticaret, teknoloji transferi; olumsuz: yerel kültürün kaybı.", "Ekonomik bağımlılık da risktir."),
                E("Birey olarak karbon ayak izini azaltacak iki davranış yazınız.", "Enerji ve ulaşım.", "Toplu taşıma kullanımı, enerji tasarrufu (LED, sıcaklık ayarı).", "Geri dönüşüm ve yerel ürün tüketimi de katkı sağlar."),
                E("Bir giysisinin hammaddeden tüketiciye ulaşana kadar geçtiği aşamaları sıralayınız.", "Üretim, taşıma ve satış aşamalarını düşününüz.", "Hammaddenin üretilmesi, işlenmesi, taşınması ve satılması.", "Önce pamuk gibi hammadde üretilir, kumaşa ve giysiye işlenir; sonra farklı ülkelere taşınır ve satış noktalarında tüketiciye ulaşır. Bu zincir küresel tedarik zinciridir.")
            ]),

        // ---------------- AYT MATEMATİK ----------------
        Topic("ayt-mat-01", "ayt-matematik", "Polinomlar ve İkinci Dereceden Denklemler",
            "Polinom bölmesi, kalan teoremi, diskriminant (Δ) ve kök-katsayı ilişkisi.",
            "P(a) ile kalanı hızlıca bulursun; Δ = b² - 4ac ile kök varlığını incelersin.",
            "Cebirsel ifadeler ve denklemler.",
            "P(x) polinomunun (x - a) ile bölümünden kalan P(a)'dır. ax² + bx + c = 0 denkleminde Δ = b² - 4ac > 0 ise iki farklı reel kök, Δ = 0 ise çakışık iki kök, Δ < 0 ise reel kök yoktur. Kökler toplamı x₁+x₂ = -b/a, çarpımı x₁·x₂ = c/a'dır.\n\nPolinomun derecesi en yüksek üslü terimin üssüdür; kök, polinomu sıfır yapan değerdir. İkinci dereceden ax² + bx + c = 0 denkleminde diskriminant Δ = b² - 4ac köklerin sayısını belirler: Δ > 0 iki farklı gerçek kök, Δ = 0 çakışık kök, Δ < 0 gerçek kök yoktur. Kökler toplamı -b/a, çarpımı c/a'dır (Viète bağıntıları). Tam kareye tamamlama: x² + bx = (x + b/2)² - (b/2)²; parabolün tepe noktası x = -b/2a'dadır.",
            "Örnek: x² - 5x + 6 = 0 denkleminde x₁+x₂ = 5, x₁·x₂ = 6 (kökler 2 ve 3).",
            "• Polinomda üsler mutlaka doğal sayı (0, 1, 2, ...) olmalıdır.\n• Çift katlı kökte Δ = 0'dır.\n• Kök sayısı diskriminantın işaretinden okunur; Viète bağıntıları kökleri bulmadan denklem kurmaya yarar.",
            "• x⁻¹ veya √x içeren ifadeyi polinom sanmak.\n• Kökler toplamındaki eksi işaretini (-b/a) unutmak.",
            "P(x) = x³ - 2x + 4 polinomunun (x - 2) ile bölümünden kalanı bulunuz.", 1, 30,
            ["mebi", "ogm-yks"],
            [
                Q("P(x) = x² + 3x - 5 polinomunun (x - 1) ile bölümünden kalan kaçtır?", "-1", "1", "3", "9", "A", "P(1) = 1 + 3 - 5 = -1."),
                Q("x² - 7x + 10 = 0 denkleminin kökler toplamı kaçtır?", "-7", "7", "10", "-10", "B", "x₁ + x₂ = -(-7)/1 = 7."),
                Q("ax² + bx + c = 0 denkleminin reel kökü olmaması için koşul nedir?", "Δ > 0", "Δ = 0", "Δ < 0", "a = 0", "C", "Diskriminant sıfırdan küçükse reel kök yoktur."),
                Q("x² - 5x + 6 = 0 denkleminin kökleri hangileridir?", "1 ve 6", "2 ve 3", "-2 ve -3", "5 ve 6", "B", "Kökler toplamı 5, çarpımı 6 olan çift 2 ve 3'tür.")
            ],
            [
                E("2x² - 8x + 6 = 0 denkleminin kökler çarpımını bulunuz.", "c / a.", "3", "6 / 2 = 3."),
                E("x² - 4x + k = 0 denkleminin çakışık kökü varsa k kaçtır?", "Δ = 0.", "4", "16 - 4k = 0 → k = 4."),
                E("Δ = b² - 4ac için Δ < 0 durumunu yorumlayınız.", "İşaret.", "Gerçek kök yoktur; parabol x eksenini kesmez.", "Δ = 0'da parabol tepe noktasından x eksenine değen noktada kök vardır.")
            ]),

        Topic("ayt-mat-02", "ayt-matematik", "Parabol ve Fonksiyon Uygulamaları",
            "Tepe noktası T(r, k), simetri ekseni ve parabolün en büyük/en küçük değeri.",
            "r = -b/(2a) ile tepe noktasını bulursun; grafik yönünü ve eksen kesimlerini yorumlarsın.",
            "Polinomlar ve ikinci dereceden denklemler.",
            "f(x) = ax² + bx + c parabolünde a > 0 ise kollar yukarı (en küçük değer k), a < 0 ise kollar aşağıdır (en büyük değer k). Simetri ekseni x = r = -b/(2a) doğrusudur ve tepe noktası T(r, f(r))'dir.\n\nParabolün tepe noktası, simetri ekseni ve yönü katsayılardan okunur. y = a(x - h)² + k biçiminde yazıldığında tepe T(h, k) olur; a pozitifse kollar yukarı, negatifse aşağı yönlüdür. Simetri ekseni x = h doğrusudur ve parabol bu doğrunun iki tarafında ayna simetrisi gösterir. Fonksiyonun en küçük değeri k (a > 0), en büyük değeri k (a < 0) olur.",
            "Örnek: f(x) = x² - 6x + 11 için r = 6/2 = 3, k = f(3) = 9 - 18 + 11 = 2; en küçük değer 2'dir.",
            "• f(0) = c her zaman y eksenini kestiği noktadır.\n• Simetri eksenine eşit uzaklıktaki değerlerin görüntüleri eşittir.\n• Tepe biçiminde yazda h apsis, k ordinatı verir; simetri ekseni x = h olur.",
            "• r = -b/a ile -b/(2a)'yı karıştırmak.\n• a < 0 iken tepe noktasını minimum sanmak.",
            "f(x) = -x² + 4x + 5 parabolünün alabileceği en büyük değeri bulunuz.", 2, 30,
            ["mebi", "ogm-yks"],
            [
                Q("f(x) = x² - 4x + 7 parabolünün tepe noktasının apsisi (r) kaçtır?", "-2", "2", "4", "7", "B", "r = -(-4)/(2·1) = 2."),
                Q("f(x) = x² - 4x + 7 fonksiyonunun alabileceği en küçük değer kaçtır?", "2", "3", "5", "7", "B", "f(2) = 4 - 8 + 7 = 3."),
                Q("y = -2x² + 5x + 1 parabolünün kolları ne yöndedir?", "Yukarı", "Aşağı", "Sağa", "Sola", "B", "Baş katsayı a = -2 < 0 olduğu için kollar aşağıdır."),
                Q("f(x) = 2(x - 3)² + 5 parabolünün simetri ekseni hangisidir?", "x = -3", "x = 3", "x = 5", "y = 5", "B", "Tepe biçiminde (x - h)² olduğundan h = 3; simetri ekseni x = 3 doğrusudur.")
            ],
            [
                E("f(x) = x² + 2x - 8 parabolünün y eksenini kestiği noktayı bulunuz.", "x = 0 yaz.", "(0, -8)", "f(0) = -8."),
                E("Tepe noktası T(1, 4) olan f(x) = a(x-1)² + 4 için f(1) kaçtır?", "x = 1 yerine koy.", "4", "Tepe noktasının ordinatı f(1)=4."),
                E("Tepe noktası T(-2, 1) olan parabolün simetri eksenini ve apsisini yazınız.", "Tepe biçiminde h ve kyı oku.", "x = -2, apsis -2.", "T(h, k) = T(-2, 1) olduğundan h = -2; simetri ekseni x = -2 doğrusudur.")
            ]),

        Topic("ayt-mat-03", "ayt-matematik", "Logaritma ve Üstel Fonksiyonlar",
            "Üstel-logaritma dönüşümü, tanım aralığı ve temel logaritma kuralları.",
            "a^x = b ⇔ log_a(b) = x dönüşümünü yaparsın; logaritma özellikleriyle sadeleştirirsin.",
            "Üslü sayılar ve parabol.",
            "a > 0, a ≠ 1 ve b > 0 olmak üzere y = log_a(b) tanımlıdır. Temel kurallar: log_a(x·y) = log_a(x) + log_a(y), log_a(x/y) = log_a(x) - log_a(y), log_a(x^n) = n·log_a(x), log_a(1) = 0 ve log_a(a) = 1.\n\nLogaritma, üstel fonksiyonun tersidir: log_b(x) = y eşiti b^y = x demektir. Temel kurallar: log_b(1) = 0, log_b(b) = 1, log_b(x·y) = log_b(x) + log_b(y), log_b(x/y) = log_b(x) - log_b(y). Taban 10 için onluk, taban e için doğal logaritma kullanılır. Tanım kümesinde logaritmanın argümanı daima pozitif olmalıdır.",
            "Örnek: log₂(8) = log₂(2³) = 3. log₃(27) + log₃(3) = 3 + 1 = 4.",
            "• Taban 1 olamaz ve 0'dan büyük olmalıdır.\n• Logaritması alınan ifade daima pozitif (> 0) olmalıdır.\n• Çarpımın logaritması logların toplamı, bölünmenin logaritması logların farkıdır; argüman pozitif olmalı.",
            "• log(a + b) = log(a) + log(b) sanmak.\n• Tanım aralığını kontrol etmeden kök kabul etmek.",
            "log₂(x - 3) = 4 denklemini sağlayan x değerini bulunuz.", 3, 30,
            ["mebi", "ogm-yks"],
            [
                Q("log₂(32) ifadesinin değeri kaçtır?", "4", "5", "6", "16", "B", "32 = 2⁵ olduğu için log₂(32) = 5."),
                Q("log₅(1) + log₅(5) toplamı kaçtır?", "0", "1", "2", "5", "B", "0 + 1 = 1."),
                Q("log₃(x - 2) ifadesinin en geniş tanım kümesi nedir?", "x > 0", "x ≥ 2", "x > 2", "Tüm reel sayılar", "C", "Logaritma içi sıfırdan büyük olmalıdır: x - 2 > 0 → x > 2."),
                Q("log₂(8) + log₂(4) ifadesinin değeri kaçtır?", "4", "5", "6", "7", "B", "log₂(8) = 3 ve log₂(4) = 2 olduğundan toplam 3 + 2 = 5 bulunur.")
            ],
            [
                E("log₁₀(1000) değerini bulunuz.", "1000 = 10³.", "3", "log₁₀(10³) = 3."),
                E("2^x = 16 ise logaritma biçiminde yazınız.", "a^x = b → x = log_a(b).", "x = log₂(16) = 4", "Üs 4'tür."),
                E("log₃(27) - log₃(3) ifadesini hesaplayınız.", "Her iki logaritmayı ayrı ayrı değerlendir.", "2", "log₃(27) = 3 ve log₃(3) = 1 olduğundan fark 3 - 1 = 2 bulunur.")
            ]),

        Topic("ayt-mat-04", "ayt-matematik", "Diziler ve Limit Temelleri",
            "Aritmetik/geometrik diziler, genel terim ve bir noktada limitin anlamı.",
            "Aritmetik/geometrik dizi terimlerini bulursun; sağdan-soldan limit eşitliğini kontrol edersin.",
            "Fonksiyonlar ve logaritma.",
            "Dizi tanım kümesi pozitif tam sayılar (Z⁺) olan fonksiyondur. Aritmetik dizide ardışık fark d sabittir: a_n = a₁ + (n-1)d. Limitte x bir a değerine sağdan ve soldan yaklaşırken fonksiyon aynı L değerine yaklaşıyorsa lim(x→a) f(x) = L olur.\n\nx sonsuza giderken polinomların limiti, en yüksek dereceli terimin davranışıyla belirlenir. Pay ve paydaya aynı en yüksek dereceli terim paydaysa bölünür; paydaysa limit sonsuz veya negatif sonsuz olur. Dizilerde ise ardışık terimlerin oranı sabitse geometrik, farkı sabitse aritmetik diziden söz edilir ve limit davranışları bu sabitlere bağlanır.",
            "Örnek: a_n = 3n + 1 dizisinin 5. terimi a₅ = 3·5 + 1 = 16'dır. lim(x→2) (x² + 1) = 5.",
            "• Dizi indisi n ≥ 1 doğal sayıdır.\n• Bir noktada limitin varlığı için sağdan ve soldan limit eşit olmalıdır.\n• x sonsuza giderken en yüksek dereceli terimleri pay ve paydada bırakıp sadeleştir.",
            "• Sağdan limit ile soldan limit farklıyken limit var sanmak.\n• 0/0 belirsizliğinde çarpanlara ayırıp sadeleştirmeyi unutmak.",
            "İlk terimi 4, ortak farkı 3 olan aritmetik dizinin 10. terimini bulunuz.", 4, 30,
            ["mebi", "ogm-yks"],
            [
                Q("a_n = 2n + 5 dizisinin 4. terimi kaçtır?", "9", "11", "13", "15", "C", "a₄ = 2·4 + 5 = 13."),
                Q("lim(x→3) (x² - 9) / (x - 3) değeri kaçtır?", "0", "3", "6", "Tanımsız", "C", "(x-3)(x+3)/(x-3) sadeleşir; x+3 → 3+3 = 6."),
                Q("Bir noktada limitin var olması için temel şart nedir?", "Fonksiyon o noktada tanımlı olmalı", "Sağdan ve soldan limit değerleri eşit olmalı", "Değer sıfır olmalı", "Grafik doğrusal olmalı", "B", "Sağ limit = Sol limit ise limit vardır."),
                Q("lim(x→∞) (2x² + 5x) / (x² - 1) değeri kaçtır?", "0", "1", "2", "Sonsuz", "C", "En yüksek dereceli terimler x² olduğundan oran 2x² / x² = 2 limiti verir.")
            ],
            [
                E("İlk terimi 2, ortak çarpanı 3 olan geometrik dizinin 3. terimi kaçtır?", "a₃ = a₁ · r².", "18", "2 × 3² = 18."),
                E("lim(x→4) (3x - 2) değerini bulunuz.", "Polinomda doğrudan yerine yaz.", "10", "3·4 - 2 = 10."),
                E("lim(x→∞) (3x² - x) / (x² + 4) sınırını hesaplayınız.", "En yüksek dereceli terimleri bırak.", "3", "Pay ve paydadaki x² terimleri oranında 3x² / x² = 3 olduğundan limit 3tür.")
            ]),

        Topic("ayt-mat-05", "ayt-matematik", "Trigonometri",
            "Birim çember, trigonometrik fonksiyonlar, toplam-fark ve iki kat açı formülleri.",
            "Trigonometrik ifadeleri dönüştürür, denklemleri çözürsün.",
            "Diziler ve Limit Temelleri.",
            "Birim çemberde açı α için sin α = karşı kenar / hipotenüs, cos α = komşu / hipotenüs, tan α = sin α / cos α olarak tanımlanır. Birim çemberde nokta (cos α, sin α) biçimindedir; buradan sin²α + cos²α = 1 kimliği çıkar.\\n\\nToplam-fark formülleri: sin(a±b) = sin a·cos b ± cos a·sin b; cos(a±b) = cos a·cos b ∓ sin a·sin b. İki kat açı: sin 2a = 2 sin a·cos a, cos 2a = cos²a - sin²a.\\n\\nTrigonometrik denklemler, formüllerle tek değişkene indirgenerek çözülür; çözüm kümesi genellikle periyodiktir (2π eklenir). Yükseklik ve uzaklık problemlerinde eğim açısı, tanjant ile ilişkilendirilir.\n\nTrigonometrik fonksiyonlar dik üçgende oran olarak tanımlanır: sin karşı kenarın hipotenüse, cos komşu kenarın hipotenüse oranıdır. Temel eşitlik sin²α + cos²α = 1dir ve tüm açılar için geçerlidir. İkinci dereceden denklem olan 2sinα - 1 = 0 gibi denklemlerde sinα bulunur, ardından birim çemberden açılar okunur.",
            "Örnek 1: sin 30° = 1/2, cos 60° = 1/2.\\nÖrnek 2: sin(a+b) = sin a cos b + cos a sin b.\\nÖrnek 3: sin 2a = 2 sin a cos a; cos 0 = 1.",
            "• sin² + cos² = 1 kimliği her yerde geçerlidir.\\n• Toplam formülünde işaretler: cos toplamında işaret tersidir (∓).\\n• Tanjant, sinin kosinüse oranıdır.\n• sin²α + cos²α = 1 her açıda geçerlidir; trigonometrik denklemde önce trigonometrik oranı bul.",
            "• cos(a+b) formülünde işaretleri aynı tutmak.\\n• sin 2a ile 2 sin a'yı eşitlemek.",
            "cos(π/3) değeri kaçtır?", 5, 30,
            ["mebi", "ogm-yks"],
            [
                Q("sin²α + cos²α eşitliği nedir?", "0", "1", "2", "sin 2α", "B", "Pisagor kimliği: her açı için 1'e eşittir."),
                Q("cos(a + b) formülü hangisidir?", "cos a·cos b + sin a·sin b", "cos a·cos b - sin a·sin b", "sin a·cos b + cos a·sin b", "sin a·cos b - cos a·sin b", "B", "Kosinüs toplamında işaret eksi olur."),
                Q("sin 2a eşitliği hangisidir?", "2 sin a", "sin a·cos a", "2 sin a·cos a", "sin²a - cos²a", "C", "İki kat açı: sin 2a = 2 sin a cos a."),
                Q("2sinα - 1 = 0 denklemini sağlayan α için sinα kaçtır?", "1/2", "-1/2", "2", "1", "A", "2sinα = 1 olduğundan sinα = 1/2 bulunur; açılar 30° ve 150°dir.")
            ],
            [
                E("cos(π/3) değerini birim çemberden bulunuz.", "60° cos'unu düşünün.", "1/2", "cos 60° = 1/2 (birim çemberde x koordinatı)."),
                E("sin(a - b) formülünü yazınız.", "İşaretlere dikkat.", "sin a·cos b - cos a·sin b", "Fark formülünde ikinci terim eksi ile çarpılır."),
                E("cosα = 1/2 ise 0° ile 360° arası α değerlerini birim çemberden yazınız.", "Birim çemberde cos pozitif olan yarımküreleri hatırla.", "60° ve 300°", "Cos pozitifken I. ve IV. bölgededir; cos60° = 1/2 olduğundan α = 60° ve α = 300° bulunur.")
            ]),

        Topic("ayt-mat-06", "ayt-matematik", "Analitik Geometri",
            "Doğru denklemleri, uzaklık, çember ve parabolün analitik incelenmesi.",
            "Doğru-çember-parabol ilişkilerini denklemle kurarsın.",
            "Trigonometri.",
            "Doğru: y = mx + n; eğim, iki noktadan m = (y₂-y₁)/(x₂-x₁) ile bulunur. İki doğrunun eşitliği: paralelde m₁ = m₂, dikte m₁·m₂ = -1. Nokta-dogru uzaklığı: d = |Ax₀+By₀+C| / √(A²+B²).\\n\\nÇember: (x-a)² + (y-b)² = r²; merkez (a,b), yarıçap r. Merkezden uzaklık, teğet koşulu (d = r) ve kiriş-teğet açıları sorularda yer alır.\\n\\nParabol: y = ax² + bx + c; tepe noktası x = -b/(2a). Genişlik ve derinlik, parabolün yatay kesitlerinden bulunur. Koordinat geometrisinde şekillerin kesişimi, denklem sistemlerinin çözümüdür.\n\nAnalitik düzlemde iki doğrunun birbirine dik olması için eğimlerin çarpımının -1 olması gerekir: m₁ · m₂ = -1. Paralel doğrularda ise eğimler eşittir. Doğrunun eğimi verildiğinde dik olanın eğimi -1/m oranıyla bulunur; bu ilişki diklik koşullarının temelini oluşturur.",
            "Örnek 1: y = 2x + 3 doğrusunun eğimi 2'dir.\\nÖrnek 2: x² + y² = 25 çemberinin merkezi orindir, r = 5.\\nÖrnek 3: y = x² - 4x + 3 parabolünün tepe noktası (2, -1).",
            "• Eğim, birim yatay ilerlemedeki dikey değişimdir.\\n• Çember denklemi, merkez-yarıçap biçiminde yazılır.\\n• Tepe noktası x = -b/2a formülüyle bulunur.\n• Dik doğrularda eğimlerin çarpımı -1dir; paralel doğrularda eğimler eşittir.",
            "• Uzaklık formülünde karekökü atlamak.\\n• Diklik koşulunda çarpımı +1 sanmak (−1 olur).",
            "y = 2x - 4 doğrusunun eğimi kaçtır?", 6, 30,
            ["mebi", "ogm-yks"],
            [
                Q("y = 3x + 5 doğrusunun eğimi kaçtır?", "3", "5", "1/3", "-3", "A", "y = mx + n biçiminde m = 3."),
                Q("x² + y² = 49 çemberinin yarıçapı kaçtır?", "49", "7", "24,5", "9,5", "B", "r² = 49 → r = 7."),
                Q("Paralel iki doğrunun eğimleri için ne söylenebilir?", "Çarpımları -1'dir", "Eşittir", "Toplamları sıfırdır", "Ters orantılıdır", "B", "Paralellikte eğimler eşittir."),
                Q("y = 4x + 2 doğrusuna dik olan doğrunun eğimi kaçtır?", "4", "-4", "1/4", "-1/4", "D", "Diklik için m₁ · m₂ = -1 olduğundan m₂ = -1 / 4 = -1/4 bulunur.")
            ],
            [
                E("(0,0) ile (6,8) arasındaki uzaklığı bulunuz.", "Pisagor.", "10", "√(36+64) = 10."),
                E("y = x² - 4x + 3 parabolünün tepe noktasını bulunuz.", "x = -b/2a.", "(2, -1)", "x = 4/2 = 2; y = 4 - 8 + 3 = -1."),
                E("(1, 2) ve (3, 8) noktalarından geçen doğrunun x eksenini kestiği noktayı bulunuz.", "Önce eğimi bul, sonra y = 0 koşulunu uygula.", "(1/3, 0)", "Eğim = (8 - 2) / (3 - 1) = 3 bulunur; 2 = 3 · 1 + b den b = -1, y = 3x - 1 olur. y = 0 için x = 1/3, nokta (1/3, 0)dir.")
            ]),

        Topic("ayt-mat-07", "ayt-matematik", "Türev",
            "Türev kuralları, tepe noktaları, artan-azalan aralıklar ve maksimum-minimum problemleri.",
            "Fonksiyonun türevini alır, tepe ve kritik noktaları belirlersin.",
            "Analitik Geometri.",
            "Türev, bir fonksiyonun anlık değişim hızıdır: f'(x) = lim(h→0) (f(x+h)-f(x))/h. Kurallar: (xⁿ)' = n·xⁿ⁻¹; (c·f)' = c·f'; toplam-fark türevi terim terim alınır. Çarpım: (f·g)' = f'g + fg'; bölüm: (f/g)' = (f'g - fg')/g².\\n\\nf'(x) = 0 olan noktalar kritik noktalardır: burada tepe/çukur, artan-azalan değişir. f' > 0 ise fonksiyon artar, f' < 0 ise azalır. İkinci türev f''(x) > 0 ise çukur (minimum), < 0 ise tepe (maksimum) noktasıdır.\\n\\nUygulamalar: en büyük-küçük değer problemleri, eğim, hız ve optimizasyon.\n\nTürev, bir fonksiyonun o andaki değişim hızını ve grafiğinin teğetinin eğimini verir. f(x) = x² ise f'(x) = 2x olur; türevin pozitif olduğu aralıkta fonksiyon artan, negatif olduğu aralıkta azalandır. Türevin sıfır olduğu kritik noktalar tepe veya dip adaylarıdır ve ikinci türevin işareti bu noktaların türünü belirler.",
            "Örnek 1: f(x) = x³ → f'(x) = 3x².\\nÖrnek 2: f(x) = x² - 4x → f'(x) = 2x - 4 = 0 → x = 2 (kritik nokta).\\nÖrnek 3: f''(2) = 2 > 0 → minimum.",
            "• Türev, anlık değişim hızıdır.\\n• f' = 0 tek başına tepe demek değildir; ikinci türev ile kontrol edilir.\\n• Polinomda üs aşağı iner, üs 1 azalır.\n• f'(x) > 0 ise fonksiyon artar, f'(x) < 0 ise azalır; sıfır olduğu noktalar kritik noktadır.",
            "• xⁿ türevinde üssü çarpan yapmayı unutmak.\\n• Negatif türevi artan sanmak.",
            "f(x) = x² türevi nedir?", 7, 30,
            ["mebi", "ogm-yks"],
            [
                Q("f(x) = 3x² + 2x türevi nedir?", "6x + 2", "3x + 2", "6x + 1", "3x²", "A", "Kural: 3·2x + 2 = 6x + 2."),
                Q("f'(x) = 0 olan noktaya ne denir?", "Asimptot", "Kritik nokta", "Kök", "Türevsizlik", "B", "Kritik nokta tepe/çukur adayıdır."),
                Q("f''(x) > 0 olan noktada fonksiyon nasıldır?", "Tepe", "Çukur (minimum)", "Sabit", "Tanımsız", "B", "İkinci türev pozitifse çukur (minimum) vardır."),
                Q("f(x) = x² - 6x + 5 fonksiyonu hangi aralıkta azalır?", "x < 3", "x > 3", "x < 6", "Her yerde", "A", "f'(x) = 2x - 6 olduğundan f'(x) < 0 için x < 3; fonksiyon bu aralıkta azalır.")
            ],
            [
                E("f(x) = x³ - 3x türevini ve kritik noktalarını bulunuz.", "f' = 3x² - 3 = 0.", "f'(x) = 3x² - 3; x = ±1", "3x² = 3 → x² = 1 → x = 1 ve x = -1."),
                E("f(x) = x² fonksiyonunun türevini yorumlayınız.", "Değişim hızı.", "f'(x) = 2x; x > 0'da artan, x < 0'da azalan.", "x = 0'da en küçük değer vardır."),
                E("f(x) = x³ fonksiyonunun türevini alıp x = 2deki değişimi yorumlayınız.", "Güç kuralını uygula.", "f'(2) = 12", "f'(x) = 3x² olduğundan f'(2) = 3 · 4 = 12; x = 2 noktasında fonksiyonun artış hızı 12dir.")
            ]),

        Topic("ayt-mat-08", "ayt-matematik", "İntegral",
            "Belirsiz ve belirli integral, temel kurallar ve alan hesapları.",
            "Temel fonksiyonların integralini alır, belirli integralle alan hesaplarsın.",
            "Türev.",
            "İntegral, türevin tersidir: F'(x) = f(x) ise ∫f(x)dx = F(x) + c. Temel kurallar: ∫xⁿdx = xⁿ⁺¹/(n+1) + c (n ≠ -1); ∫c dx = cx + c; toplam-fark terim terim integralenir.\\n\\nBelirli integral: ∫[a,b] f(x)dx = F(b) - F(a). Geometrik anlamı, fonksiyonun grafiği, x ekseni ve x = a, x = b doğruları arasında kalan alandır (eksen altı kesimler işaretle dikkate alınır).\\n\\nUygulamalar: birikimli değişim, ortalama değer, alan ve hacim problemleri.\n\nBelirli integral, fonksiyonun verilen aralıktaki net alanını ifade eder. ∫[a,b] f(x) dx ifadesinde a alt sınır, b üst sınırdır ve sınırlar değiştirilirse işaret değişir: ∫[b,a] = -∫[a,b]. Sabit bir fonksiyonun integrali, dikdörtgen alanı olarak x uzunluğu ile sabitin çarpımıdır; yani ∫[a,b] c dx = c · (b - a) olur.",
            "Örnek 1: ∫2x dx = x² + c.\\nÖrnek 2: ∫[0,2] 2x dx = F(2) - F(0) = 4.\\nÖrnek 3: ∫x² dx = x³/3 + c.",
            "• İntegral, türevin tersidir; sabit unutulmaz (+c).\\n• Belirli integralde alt ve üst sınırlar F(üst) - F(alt) biçimindedir.\\n• Alan, eksen altındaki kesimlerde negatif işaretlenir.\n• Sabit fonksiyonun belirli integrali sabit × (üst sınır - alt sınırdır; sınırlar terslenirse işaret değişir.",
            "• xⁿ integralinde üssü 1 artırmayı unutmak.\\n• Belirli integralde sınır değişimini karıştırmak.",
            "∫3x² dx ifadesinin integrali nedir?", 8, 30,
            ["mebi", "ogm-yks"],
            [
                Q("∫x² dx ifadesi nedir?", "x³/3 + c", "2x + c", "x³ + c", "3x + c", "A", "Üs 1 artırılır ve yeni üsse bölünür."),
                Q("∫[0,3] 2x dx değeri kaçtır?", "3", "6", "9", "12", "C", "F(x) = x²; F(3) - F(0) = 9."),
                Q("Belirli integralin geometrik anlamı nedir?", "Eğimin değeri", "Grafikle ekseni arasında kalan alan", "Tepe noktası", "Türevin değeri", "B", "Alan, sınırlar arasındaki birikimdir."),
                Q("∫[2,5] 3 dx ifadesinin değeri kaçtır?", "3", "9", "15", "6", "B", "Sabit 3, üst sınır eksi alt sınır 5 - 2 = 3 ile çarpılır: 3 · 3 = 9 bulunur.")
            ],
            [
                E("∫(2x + 1) dx ifadesini hesaplayınız.", "Terim terim integral.", "x² + x + c", "∫2x dx = x², ∫1 dx = x."),
                E("∫[1,4] 2x dx değerini bulunuz.", "F(4) - F(1).", "15", "16 - 1 = 15."),
                E("∫[1,4] 2 dx integralini geometrik yaklaşımla hesaplayınız.", "Sabit fonksiyonun alanı dikdörtgendir.", "6", "2 sabiti 4 - 1 = 3 uzunluğuyla çarpılır: 2 · 3 = 6 bulunur.")
            ]),

        // ---------------- TYT FELSEFE ----------------
        Topic("tyt-fel-01", "tyt-felsefe", "Felsefenin Konusu ve Yöntemi",
            "Felsefenin neyi incelediği, soruların niteliği ve akıl yürütme yöntemi.",
            "Felsefi soruyu gündelik sorudan ayırt edersin; argümanın öncül ve sonucunu bulursun.",
            "Mantık ve temel okuma becerisi.",
            "Felsefe, varlık, bilgi, değer ve akıl hakkında temellendirilmiş sorular sorar. Gündelik soru 'ne yapmalıyım?' derken felsefi soru 'niçin ve hangi gerekçeyle?' diye devam eder.\n\nBir argümanda öncüller iddiayı destekler; sonuç bu öncüllerden çıkar. Öncülleri olmayan veya çelişen argüman zayıftır.\n\nFelsefe; varoluş, bilgi, ahlak, sanat, din ve dil gibi temel soruları akılla araştırır. Yöntemler: mantıksal analiz (tutarlılık denetimi), diyalektik (karşıtlıkların birliği), eleştiri (varsayımları sorgulama), fenomenoloji (deneyimin incelenmesi) ve hermenötik (yorum). Felsefi sorular, deneyle tam olarak kanıtlanamaz; iyi bir felsefi soru, net bir tez ve savunulabilir gerekçelerle cevaplanır. Felsefe hazır cevaplar değil, geçerli gerekçeler üretir.",
            "Örnek: 'Her canlı ölür; insan canlıdır; o hâlde insan da ölür' geçerli bir tümdengelimdir.\nÖrnek: 'Bu kalem mavi' gündelik bir gözlem cümlesidir, tek başına felsefi argüman değildir.",
            "• Felsefi soru gerekçe ister.\n• Argümanda öncül → sonuç ilişkisi aranır.\n• Kavramlar tanımlandığında tartışma netleşir.\n• Felsefi tez gerekçesiz kalamaz; iddia ile gerekçe birbirinden ayrılmalıdır.",
            "• Gündelik merak cümlesini felsefi argüman sanmak.\n• Öncül vermeden sonuç yazmak.\n• Kavramları tanımdan bağımsız kullanmak.",
            "'Her insan ölümlüdür' önermesinin gerekçesini ve sonucunu argüman hâline getiriniz.", 1, 20,
            ["ogm-materyal", "khan-tr", "eba"],
            [
                Q("Aşağıdakilerden hangisi felsefi bir soruya örnektir?", "Yarın hava nasıl olacak?", "İyi bir yaşam nedir?", "Bugün kaç sayfa okudun?", "Yemeğin tuzu yeterli mi?", "B", "İyi yaşam, gerekçelendirilmesi gereken bir değer yargısıdır."),
                Q("'Bütün metaller iletkendir; bakır metaldir' argümanının sonucu nedir?", "Bakır da iletkendir", "Bakır değerlidir", "Metaller saydamdır", "Bakır katıdır", "A", "Bütün metaller iletken ve bakır metal olduğuna göre bakır da iletkendir."),
                Q("Felsefenin temel yöntemlerinden biri hangisidir?", "Deney tüpü", "Mantıksal analiz ve eleştiri", "Ameliyat", "Harita çizimi", "B", "Felsefe, akıl ve sorgulama ile çalışır.")
            ],
            [
                E("'İnsan düşünen bir varlıktır' önermesinde kavram tanımının tartışmaya katkısını yazınız.", "Tartışmanın kavram üzerinde yoğunlaşıp yoğunlaşmadığını düşünün.", "Ortak kavram tanımı tartışmayı netleştirir.", "Tartışma 'düşünme' kavramının sınırları üzerinde yoğunlaşır; tanım ortaklaşınca akıl yürütme izlenebilir hâle gelir."),
                E("Bir felsefi soruya iyi bir cevabın iki özelliğini yazınız.", "Netlik ve gerekçe.", "Soruya doğrudan yanıt veren ve savunulabilir gerekçelerle desteklenmiş olmak.", "Gerekçesiz kabul, felsefi değildir.")
            ]),

        Topic("tyt-fel-02", "tyt-felsefe", "Bilgi Felsefesi",
            "Bilginin kaynağı, doğruluğu ve sınırları; akıl, deneyim ve sezginin rolü.",
            "Bilgi kuramlarının temel yaklaşımlarını ayırt edersin; doğru bilginin ölçütünü değerlendirirsin.",
            "Felsefenin konusu ve argüman yapısı.",
            "Bilgi felsefesi, 'ne bilebiliriz ve bunu nasıl biliriz?' sorusunu sorar. Akılcılar bilginin aklın apaçık ilkelerine dayandığını, deneyciler ise duyum ve deneyime dayandığını savunur.\n\nDoğru bilgi, çelişmezlik ve gerekçelendirilebilirlik ölçütleriyle değerlendirilir; her kanaat bilgi sayılmaz.\n\nBilgi felsefesi, bilginin kaynağını, doğruluğunu ve sınırlarını sorgular. Rasyonalizm bilginin akla dayandığını savunurken, empirizm deney ve gözlemi esas alır. Doğruluk için tutarlılık, denenebilirlik ve kanıtlanabilirlik gibi ölçütler aranır; inanmak tek başına bilgi için yeterli bir ölçüt değildir.",
            "Örnek: 'İki kere iki dört eder' akıl yürütmeyle doğrulanabilir.\nÖrnek: Duyumla algıladığımız nesnenin her koşulda aynı olduğu iddia edilemez; bu nedenle bilgi göreli hâle gelebilir.",
            "• Bilgi, yalnızca inançtan ibaret değildir.\n• Doğruluk, gerekçeyle desteklenmelidir.\n• Akıl ve deneyim birlikte çalışır.\n• İnanç bilgi değildir; bilgi için kanıt ve doğruluk ölçütü gerekir.",
            "• Bilgiyi yalnızca otoriteye dayandırmak.\n• Duyumun her koşulda yanılmaz olduğunu sanmak.\n• Öznel kanaati nesnel bilgi sanmak.",
            "Akılcı ve deneyci yaklaşımların bilgi kaynağına bakışını karşılaştırınız.", 2, 20,
            ["ogm-materyal", "khan-tr"],
            [
                Q("Bilginin akla dayandığını savunan yaklaşım hangisidir?", "Deneycilik", "Akılcılık", "Öznelcilik", "Relativizm", "B", "Akılcılık, apaçık akıl ilkelerine dayanır."),
                Q("Aşağıdakilerden hangisi bilgi için gerekli ölçütlerden değildir?", "Çelişmezlik", "Gerekçelendirilebilirlik", "Herkesin aynı fikirde olması", "Tutarlılık", "C", "Fikir birliği değil, gerekçe ve tutarlılık esastır."),
                Q("Bilginin duyularla kazanıldığını savunan yaklaşım hangisidir?", "Rasyonalizm", "Empirizm", "İdealizm", "Varoluşçuluk", "B", "Empirizme göre bilginin temel kaynağı deney ve gözlemdir; duyusal deneyim önceliklidir.")
            ],
            [
                E("'Ben böyle inanıyorum, o hâlde doğrudur' ifadesindeki hatayı açıklayınız.", "İnanç ile gerekçe arasındaki farkı düşünün.", "İnanç tek başına doğruluk ölçütü değildir.", "Kanaat ancak çelişmezlik ve gerekçeyle desteklendiğinde bilgi iddiası hâline gelir."),
                E("Bir bilgi iddiasının doğruluğunu sınamak için kullanılabilecek iki ölçütü yazınız.", "Kanıt ve tutarlılık üzerinden düşün.", "Kanıtlanabilirlik ve tutarlılık.", "İddia başka kanıtlarla desteklenmeli ve çelişkisiz olmalıdır; ayrıca sınanabilir özelliği aranır.")
            ]),

        Topic("tyt-fel-03", "tyt-felsefe", "Varlık Felsefesi ve Ahlak",
            "Varlığın temel yapısı, özgürlük ve ahlaki sorumluluk; temel kavramlar.",
            "Varlık ile ahlak arasındaki ilişkiyi kurarsın; özgür iradenin sorumluluk doğurduğunu açıklarsın.",
            "Bilgi felsefesi ve kavram analizi.",
            "Varlık felsefesi, 'ne vardır ve nasıl vardır?' sorusunu inceler. Ahlak felsefesi ise doğru-yanlış ve sorumluluk sorularına odaklanır.\n\nÖzgür irade, seçim yapabilme gücüdür; seçim, sonuçlarıyla birlikte sorumluluk doğurur.\n\nVarlık felsefesi varlığın ne olduğunu, ahlak felsefesi ise iyi ve kötüyü, doğru ve yanlışı araştırır. Ahlak felsefesinde özgür irade sorumluluğun koşulu sayılır; birey seçimlerinden sorumlu tutulabildiği için ahlaki yargı kurulabilir. Öte yandan her şeyin maddeden ibaret olduğunu savunan görüş materyalizm olarak adlandırılır.",
            "Örnek: 'Var olan her şey maddedir' maddeci bir görüştür.\nÖrnek: Bir eylemin sonucunu öngörebilen özne, o sonuçtan sorumludur.",
            "• Varlık tek bir başlıkta toplanamaz.\n• Sorumluluk, seçim özgürlüğüyle ilişkilidir.\n• Değer yargıları gerekçe ister.\n• Sorumluluk için özgür irade gerekir; ahlaki yargı ancak seçim yapılabildiğinde anlamlıdır.",
            "• Varlığı yalnızca maddeyle sınırlamak.\n• Sorumluluğu iradeden bağımsız sanmak.\n• Ahlaki yargıyı kanıtsız kabul etmek.",
            "Özgür irade ile ahlaki sorumluluk arasındaki ilişkiyi açıklayınız.", 3, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Ahlak felsefesinin temel ilgi alanı hangisidir?", "Maddenin yapısı", "Doğru ve yanlış ile sorumluluk", "Gök cisimlerinin hareketi", "Sayıların özellikleri", "B", "Ahlak felsefesi değer ve sorumluluk yargılarını inceler."),
                Q("Özgür iradenin doğal sonucu hangisidir?", "Sorumluluktan muafiyet", "Seçim ve sonuç sorumluluğu", "Zorunlu itaat", "Değişmez kader", "B", "Seçim yapabilen özne, seçiminin sonuçlarından sorumludur."),
                Q("Her şeyin maddeden ibaret olduğunu savunan görüş hangisidir?", "İdealizm", "Materyalizm", "Pozitivizm", "Pragmatizm", "B", "Varlığın temelinde maddeyi gören görüş materyalizmdir; zihin ve ruhu maddenin ürünü sayar.")
            ],
            [
                E("'Her şey maddeden ibarettir' görüşünün temel iddiasını yazınız.", "Maddecilik yaklaşımını hatırlayın.", "Var olan her şeyin maddi olduğu iddiası.", "Bu görüş varlığı yalnızca maddi unsurlarla açıklar; diğer yaklaşımlarla tartışmaya açıktır."),
                E("Özgür iradenin varlığını savunan bir görüşün gerekçesini iki cümleyle açıklayınız.", "Seçim ve sorumluluk ilişkisini anlat.", "Birey seçim yapabildiği için sorumludur.", "Özgür irade, bireyin alternatifler arasında seçim yapabilmesini ifade eder; bu yetenek ahlaki sorumluluğu mümkün kılar.")
            ]),

        Topic("tyt-fel-04", "tyt-felsefe", "Mantık ve Argüman Analizi",
            "Hükmün yapısı, koşullu cümleler, geçerli akıl yürütme ve yaygın mantık hataları.",
            "Önermeleri çözümleştirir, geçerli-geçersiz akıl yürütmeleri ayırırsın.",
            "Varlık Felsefesi ve Ahlak.",
            "Hüküm, doğru ya da yanlış olabilen ifadedir. Bileşik hükümler: 've' (ikisi de doğruysa doğru), 'veya' (en az biri doğruysa doğru), 'eğer-öyledir' (koşullu). Koşullu cümlede 'P ise Q' için P ön koşul, Q sonuçtur.\\n\\nAkıl yürütme, hükümlerden yeni hüküm çıkarmaktır. Geçerlilik: biçim doğruysa sonuç, ön koşullar doğru olduğunda kaçınılmazdır. Örneğin modus ponens: 'Eğer P ise Q; P; dolayısıyla Q.'\\n\\nYaygın hatalar: kişiliğe saldırma, dairesel akıl yürütme (kanıtı kendisi kanıt sanma), yanlış ikilem (sanki iki seçenek varmış gibi sunma), örneklerle genelleme yapma.\n\nGeçerli bir akıl yürütmede sonuç, öncüllerden mantıksal olarak doğar. Modus ponens biçiminde P ise Q; P doğrudur; o hâlde Q doğrudur yazılır. Dairesel akıl yürütmese sonuç öncül olarak kullanılır, yanlış ikilem ise iki seçenek varmış gibi gösterir. Karşıt-olumsuzlama ise geçerli bir biçimdir: P ise Q; Q değildir; o hâlde P değildir.",
            "Örnek 1: 'Yaşlıdır, dolayısıyla yanlıştır' — kişiliğe saldırı.\\nÖrnek 2: 'Kitap doğrudur çünkü yazarı doğrudur; yazarı doğrudur çünkü kitabı doğrudur' — dairesel.\\nÖrnek 3: 'Ya sınavı kazan ya da sınıfta kal; kazanmadın; sınıfta kaldın' — yanlış ikilem her zaman geçerli değildir.",
            "• Geçerlilik, sonuç gerçekten doğru demek değildir; biçimle ilgilidir.\\n• Koşulluda tersini çıkarmak geçersizdir: 'P ise Q'dan 'P değilse Q değil' çıkar.\\n• İddia, gerekçeyle desteklenmediğinde argüman eksiktir.\n• Sadece P ise Q; Q yoksa P yoktur biçimini geçerli sayma, bu yanlış çıkarımdır.",
            "• 'Eğer P ise Q'yu 'P değilse Q değil' diye okumak.\\n• Tek örnekle genel kural çıkarmak.\\n• Karşı argümanı dinlemeden savunmaya geçmek.",
            "'Ya kazan ya da kaybet; kazanmadı, demek ki kaybetti.' argümanını değerlendiriniz.", 4, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Aşağıdakilerden hangisi dairesel akıl yürütme örneğidir?", "Kanıtı kendisi kanıt olarak sunmak", "Tek bir örnek vermek", "Karşı görüşü çürütmek", "Sonucu özetlemek", "A", "Dairesel akıl, tezini kanıtı olarak kullanır."),
                Q("'Eğer yağmur yağarsa ıslanırız; yağmadı, ıslanmadık.' akıl yürütmesi nasıldır?", "Geçerli modus ponens", "Geçersiz (yanlış kılıf)", "Dairesel", "Kişiliğe saldırı", "B", "'P ise Q, P değilse Q değil' geçersiz formdur."),
                Q("Aşağıdakilerden hangisi yanlış ikilemdir?", "İki seçenek varmış gibi sunmak", "Sonucu özetlemek", "Tanım vermek", "Örnek sıralamak", "A", "Oysa daha seçenekler arasında başkaları olabilir."),
                Q("Aşağıdakilerden hangisi geçersiz bir akıl yürütmedir?", "P ise Q, P doğru, o hâlde Q", "P ise Q, Q yanlış, o hâlde P yanlış", "P veya Q, P yanlış, o hâlde Q doğru", "P ise Q, P doğru, Q yanlış", "D", "P ise Q verildiğinde P doğru iken Qnun yanlış olması çelişki oluşturur; bu sonuç öncüllerden çıkarılamaz.")
            ],
            [
                E("Modus ponens biçimini yazınız.", "'Eğer P ise Q'.", "P ise Q; P; dolayısıyla Q.", "Ön koşul doğrulanınca sonuç zorunludur."),
                E("Bir argümanda gerekçenin işlevini yazınız.", "İddia-gerekçe ilişkisi.", "İddiyi destekleyen kanıt ya da mantıksal dayanaktır.", "Gerekçe yoksa iddia kanıtsız kalır."),
                E("Yanlış ikilem ile doğru ikilemi bir örnekle ayırınız.", "İki seçenek sunumuna dikkat et.", "Yanlış ikilemde aslında üçüncü seçenek vardır.", "Örneğin ya benimsin ya düşmanım diyen ifade üçüncü bir olasılığı (tarafsızlık) dışlar; gerçek ikilem ise tüm seçenekleri kapsar.")
            ]),

        Topic("tyt-fel-05", "tyt-felsefe", "Sanat Felsefesi",
            "Güzellik kavramı, sanatın tanımı, estetik yargı ve sanatın işlevleri.",
            "Sanat ve güzelliği tanımlar, estetik yargıların özelliklerini açıklarsın.",
            "Mantık ve Argüman Analizi.",
            "Sanat felsefesi 'sanat nedir, güzel nedir?' sorularını inceler. Güzellik, nesnenin özelliginde (simetri, uyum) aranmış (nesnelci) ya da izleyicinin beğenisinde (öznelci) görülmüştür.\\n\\nSanat tanımı tartışmalıdır: sanat eseri, bir niyetle üretilmiş, çağrışımlar uyandıran ifade ürünümüdür. Platon'a göre sanat taklittir; Kant'a göre güzel, amaca bağlı olmayan hoşa gitmedir (öznel-neyse de genel geçerlik iddiası taşır).\\n\\nEstetik yargı, 'güzel'/'çirkin' yargılarıdır; keyfi değil, gerekçe ister. Sanatın işlevleri: duyguları ifade etmek, toplumsal belleği taşımak, eleştiri ve düşüncenin dili olmak.\n\nSanat felsefesi sanatın ne olduğunu, güzelin kaynağını ve eserin anlamını sorar. Güzelliği nesnede arayan anlayış nesnelcilik, izleyicide arayan öznelcilik olarak ayrılır. Estetik yargı keyfi değil, gerekçelendirilmiş bir değer yargıdır; sanat eseri hem biçimi hem bağlamıyla yorumlanır.",
            "Örnek 1: Platon: sanat, gerçeğin gölgesinin taklididir.\\nÖrnek 2: Kant: güzel, kendisi için beğenilir.\\nÖrnek 3: Bir tabloya 'güzel' derken gerekçe sunarız (renk uyumu, kompozisyon).",
            "• Güzellik hem nesnel hem öznel boyutta tartışılmıştır.\\n• Estetik yargı, gerekçeli olmalıdır.\\n• Sanat yalnızca süs değildir; anlama aracıdır.\n• Estetik yargı gerekçelendirilir; yalnız zevk bildirimi değil, savunulabilir bir değer iddiasıdır.",
            "• Sanatı yalnızca zevk meselesi sanmak.\\n• Her beğeniyi estetik yargı sanmak (bireysel hoşlanma ile yargı farklıdır).",
            "Kant'a göre güzel olanın temel özelliği nedir?", 5, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Sanat felsefesinin temel sorusu hangisidir?", "Sanat nedir, güzel nedir?", "Dünya kaç yaşındadır?", "Sayılar nasıl sayılır?", "Hukuk nasıl yazılır?", "A", "Sanat ve güzelliğin tanımı merkezdedir."),
                Q("Güzelliği nesnede arayan görüş hangisidir?", "Öznelcilik", "Nesnelcilik", "Varoluşçuluk", "Aydınlanmacılık", "B", "Nesnelcilik güzelliği nesnenin yapısında (uyum, simetri) görür."),
                Q("Estetik yargı için hangisi doğrudur?", "Tamamen keyfidir", "Gerekçe ister", "Yalnızca bilimcidir", "Ölçülemez ve tartışılmaz", "B", "'Güzel' derken gerekçe sunulur; keyfi beğeni değildir."),
                Q("Güzelliği izleyicinin beğenisinde arayan görüş hangisidir?", "Nesnelcilik", "Öznelcilik", "Klasikçilik", "Biçimcilik", "B", "Öznelcilige göre güzellik, nesnenin kendisinde değil, onu değerlendiren öznenin beğenisindedir.")
            ],
            [
                E("Sanatın iki toplumsal işlevini yazınız.", "İfade ve bellek.", "Duyguları ifade etmek, toplumsal belleği ve eleştiriyi taşımak.", "Sanat, kültürün aktarım aracıdır."),
                E("'Bu eser güzeldir' yargısında aranan gerekçeye iki örnek yazınız.", "Uyum ve kompozisyon.", "Renk uyumu, oran-simetri, özgün anlatım.", "Gerekçe, yargıyı savunulabilir kılar."),
                E("Bir müzik eseri hakkında estetik yargı kurarken gerekçe olarak kullanılabilecek iki ölçütü yazınız.", "Biçim ve bağlamı düşün.", "Melodi uyumu ve kültürel bağlam.", "Eserdeki ritim, harmoni gibi biçimsel öğeler ya da eserin tarihsel bağlamı yargıya gerekçe olabilir.")
            ]),

        Topic("tyt-fel-06", "tyt-felsefe", "Din Felsefesi",
            "İnanç, dinin kaynağı, dinsel deneyim ve kötülük sorunu gibi klasik tartışmalar.",
            "Din felsefesi sorularını tanımlar, farklı görüşleri karşılaştırırsın.",
            "Sanat Felsefesi.",
            "Din felsefesi, dini inançları felsefi yöntemle inceler: Din nedir? İnanç, kanıt gerektirir mi? Dinsel deneyim kişisel mi ortak mıdır?\\n\\nKlasik tartışmalar: Tanrı'nın varlığı argümanları (kosmolojik, teleolojik/amaçlılık), kötülük sorunu (Tanrı varsa kötülük neden vardır?), din ve bilim ilişkisi (çatışma mı alan ayrımı mı?).\\n\\nİnanç, kanıt olmadan kabul etmek anlamına gelmez; dinsel inançlar için anlam, güven ve yaşam rehberliği boyutları öne çıkar. Felsefi tutum, inançları yargılamak kadar inanmayanın konumunu da anlamayı kapsar; hoşgörü ve karşılıklı anlama esastır.\n\nDin felsefesi dinin kaynağını, özgünlüğünü ve evrensel olup olmadığını sorgular. Kötülük sorunu, iyiyi yaratan bir Tanının varlığıyla kötülüğün nasıl var olabileceğini tartışır. Din ile bilim ilişkisinde alan ayrımı tezi, dinin anlam sorularını bilimin ise olgusal soruları ele aldığını savunur; çatışma tezi ise ikisi arasındaki gerilimi öne çıkarır.",
            "Örnek 1: Kötülük sorunu: kötülük, kötülüğün olmadığı bir dünya mümkünken neden vardır?\\nÖrnek 2: Teleolojik argüman: evrendeki amaçlılık, bir amaç sahibini işaret eder (tartışmalı).\\nÖrnek 3: Din-bilim ilişkisi için 'alan ayrımı' tezi: biri nasıl, diğeri neden sorusunu sorar.",
            "• Din felsefesi inanç savunuculuğu değil, soru sorma disiplinidir.\\n• Kötülük sorunu, hem teistik hem ateistik yanıtlanır.\\n• Dinsel deneyim, kişisel olduğu kadar kültürle de biçimlenir.\n• Alan ayrımına göre din anlam, bilim olgu sorularını ele alır; ikisi farklı soru alanlarına sahiptir.",
            "• Felsefi soruyu inanç sınavına çevirmek.\\n• Karşı görüşü dinlemeden özetlemek.",
            "Din felsefesinin 'kötülük sorunu' neyi sorgular?", 6, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Din felsefesinin temel sorularından biri hangisidir?", "İnanç ve kötülük sorunu", "Fonksiyonların grafiği", "Cümle türleri", "Paranın değeri", "A", "İnanç, dinsel deneyim ve kötülük sorunu klasik tartışmalardır."),
                Q("Kötülük sorunu neyi sorgular?", "Evrenin yaşını", "İyiliğe inanan bir varlık varken kötülüğün nedenini", "Sayıların özelliğini", "Hukukun kaynağını", "B", "İyiliğe inanan (Tanrı) ve kötülüğün varlığı arasındaki gerilim."),
                Q("Din ile bilim ilişkisi için 'alan ayrımı' tezi ne der?", "İkisi aynı soruyu sorar", "Biri nasıl, diğeri neden sorusunu sorar", "İkisi de yalnızca deneye dayanır", "Bilim dini reddeder", "B", "Alan ayrımı, soru tiplerinin farklılığını vurgular."),
                Q("Kötülük sorunu temel olarak neyi sorgular?", "Ölüm sonrası hayatı", "İyiyi yaratan Tanının varlığıyla kötülüğün birlikteliğini", "İbadetlerin anlamını", "Dinin toplumsal işlevini", "B", "Kötülük sorunu, her şeyi yaratan iyilik sahibi bir Tanı varken kötülüğün nasıl açıklanacağını tartışır.")
            ],
            [
                E("Din felsefesinin üç temel sorusunu yazınız.", "Tanım.", "Din nedir? İnanç kanıt ister mi? Kötülük neden vardır?", "Sorular, felsefi yöntemi kullanır."),
                E("Din-bilim ilişkisinde 'çatışma' ile 'alan ayrımı' görüşlerini ayırınız.", "İlişki türü.", "Çatışma: aynı konuda karşıt iddialar; alan ayrımı: farklı soru alanları.", "Çatışma tezi daha tartışmalıdır."),
                E("Din ile bilim arasındaki ilişkiden çatışma tezini iki cümleyle açıklayınız.", "İki alanın iddialarını düşün.", "İkisi aynı olgular için farklı açıklama yaptığında çatışır.", "Çatışma tezine göre din ve bilim aynı gerçeklik hakkında birbirinden farklı iddialar ortaya koyduğunda birbirleriyle çakışır.")
            ]),

        Topic("tyt-fel-07", "tyt-felsefe", "Siyaset Felsefesi",
            "Adalet, özgürlük, devletin meşruiyeti, toplum sözleşmesi ve demokrasi.",
            "Adalet-özgürlük ilişkisini kurar, devlet meşruiyetini açıklarsın.",
            "Din Felsefesi.",
            "Siyaset felsefesi, birlikte yaşamın kurallarını sorgular: Adalet nedir? Özgürlük sınırsız mıdır? Devlet neden meşrudur?\\n\\nPlaton adaleti, herkesin işini yapması (düzen) olarak görür. Aristoteles adaleti dağıtım (orantı) ve düzeltici adalet olarak ayırır. Liberalizm bireysel özgürlüğü öne çıkarır; toplumcu görüşler eşitliği önceler.\\n\\nToplum sözleşmesi (Hobbes, Locke, Rousseau): bireyler, doğal durumdaki güvensizliği aşmak için haklarından bir kısmını devlete devreder. Meşruiyet, rıza ve adil yönetimle kazanılır. Demokrasi, seçim ve katılım yoluyla yönetimin halkın iradesine dayanmasıdır.\n\nSiyaset felsefesi iktidarın meşruiyetini, özgürlüğün sınırını ve adaletin dağılımını tartışır. Toplum sözleşmesine göre devletin yetkisi, bireylerin rızasıyla kurulan sözleşmeden gelir. Liberalizm öncelikle bireysel özgürlüğü korurken, adalet anlayışları eşitlikçi ve hak temelli biçimlerde ayrışır; özgürlük başkasının özgürlüğüyle sınırlandığında anlam kazanır.",
            "Örnek 1: Locke'ta devlet, bireyin haklarını (yaşam, özgürlük, mülkiyet) korumak için vardır.\\nÖrnek 2: Hobbes'ta güçlü devlet, savaş durumunu sonlandırır.\\nÖrnek 3: Aristotle'e göre adalet, eşit olan eşit, eşit olmayana farklı davranmaktır.",
            "• Özgürlük, başkasının özgürlüğüyle sınırlıdır.\\n• Devletin meşruiyeti, yalnızca güçten değil rızadan doğar.\\n• Adalet, hem dağıtımda hem düzeltmede aranır.\n• Devletin meşruiyeti bireylerin rızasından gelir; özgürlük başkasının haklarıyla sınırlıdır.",
            "• Adaleti eşitlikle tamamen eşitlemek (orantı da adalettir).\\n• Özgürlüğü sorumsuzluk sanmak.",
            "Toplum sözleşmesi kuramının temel iddiası nedir?", 7, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Toplum sözleşmesi kuramına göre devletin meşruiyeti nereden gelir?", "Güçten", "Bireylerin rızasından", "Soydan", "Gelenekten", "B", "Bireyler haklarının bir kısmını devreder; rıza meşruiyeti kurar."),
                Q("Aristoteles'e göre adalet ne demektir?", "Herkese aynı davranmak", "Eşit olana eşit, eşit olmayana farklı davranmak", "Güçlüyü korumak", "Kuralları hiçe saymak", "B", "Orantılı adalet, farkları adil biçimde gözetir."),
                Q("Liberalizmin öncelikli değeri nedir?", "Bireysel özgürlük", "Devlet yönetimi", "Soy eşitliği", "Gelenek", "A", "Liberalizm bireyin özgürlüğünü temel alır."),
                Q("Liberalizmin öncelikli olarak korumaya çalıştığı değer nedir?", "Eşitlik", "Bireysel özgürlük", "Dayanışma", "Otorite", "B", "Liberalizmin temel önceliği, bireyin devlet müdahalesinden korunan özgürlüğüdür.")
            ],
            [
                E("Özgürlüğün iki sınırını yazınız.", "Hak ve zarar.", "Başkasının özgürlüğü ve başkasına zarar vermemek.", "Sınırsız özgürlük çatışma yaratır."),
                E("Demokrasinin iki temel özelliğini yazınız.", "Seçim ve katılım.", "Yönetim, seçimlerle halkın iradesine dayanır; katılım hakkı tanınır.", "Hesap verebilirlik de esastır."),
                E("Bireysel özgürlüğün toplumsal sınırını belirleyen iki ilkeyi yazınız.", "Başkasının hakkı ve kamu düzeni.", "Başkasının özgürlüğü ve kamu yararı.", "Bireyin özgürlüğü, başkalarının özgürlüğüne zarar vermediği ve kamusal düzeni bozmadığı ölçüde tanınır.")
            ]),

        Topic("tyt-fel-08", "tyt-felsefe", "Bilim ve Teknoloji Felsefesi",
            "Bilimsel yöntem, bilimin sınırları, paradigma değişimleri ve teknolojinin toplumsal etkisi.",
            "Bilimsel yöntemi tanımlar, teknolojinin etkilerini değerlendirirsin.",
            "Siyaset Felsefesi.",
            "Bilim, gözlem ve deneye dayalı, sınanabilir açıklamalar üreten sistematik bilgi etkinliğidir. Yöntem: soru → gözlem → hipotez → deney → teori. Popper'e göre bilim, yanlışlanabilirlikle ayırt edilir; tek bir karşıt örnek kuramı çökertir.\\n\\nParadigma (Kuhn): bilim, kabul görmüş çerçeveler içinde ilerler; kriz dönemlerinde paradigmalar değişir. Bilimin sınırları: bilim değeri yargılarını, anlam sorularını tek başına çözemez.\\n\\nTeknoloji: bilginin uygulaması; iş kolaylaştırır, iletişimi hızlandırır ama bağımlılık, gizlilik kaybı ve işsizlik gibi sorunlar da doğurur. Etik ilke: teknoloji, insan onuruna ve çevreye saygılı olmalıdır.\n\nBilimsel yöntem gözlem, hipotez, deney ve sonuç adımlarıyla ilerler. Popper, bilimsel bir kuramın yanlışlanabilir olması gerektiğini savunur; deneylerle çürütülemez iddialar bilim dışıdır. Teknoloji hayat kolaylaştırırken görsel, işitsel ve zihinsel bağımlılıklar gibi yeni sorunlar da üretir; bu yüzden bilinçli kullanım gerekir.",
            "Örnek 1: Yanlışlanabilirlik: 'Bütün kuşlar uçar' tek penguenle çökertilir.\\nÖrnek 2: Kuhn'un paradigmaları: Newton'dan Einstein'e geçiş.\\nÖrnek 3: Sosyal medya: iletişim hızlandı, gizlilik riski arttı.",
            "• Bilim, sınanabilir ve yanlışı düzeltilebilir bir etkinliktir.\\n• Bilim, tek başına anlam ve değer sorununu çözemez.\\n• Teknoloji, araçtır; etkisi kullanımına bağlıdır.\n• Bilimsel kuram yanlışlanabilir olmalıdır; çürütülemez iddialar bilime dahil değildir.",
            "• Bilimi mutlak doğruluk sanmak.\\n• Teknolojiyi yalnızca faydalı sanmak (etik boyutu göz ardı edilmemeli).",
            "Popper'e göre bilimselliği belirleyen özellik nedir?", 8, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Popper'e göre bir kuramın bilimsel olmasının ölçütü nedir?", "Yanlışlanabilir olması", "Her zaman doğru olması", "Karmaşık olması", "Eski olması", "A", "Yanlışı gösterilebilen kuram bilimseldir."),
                Q("Bilimsel yöntemin ilk adımı genellikle nedir?", "Sonucu ilan etmek", "Soru ve gözlem", "Teoriyi çürütmek", "Makale yazmak", "B", "Soru, gözlem ve hipotezle başlar."),
                Q("Aşağıdakilerden hangisi teknolojinin olumsuz etkilerinden biridir?", "İletişimin hızlanması", "Gizlilik kaybı ve bağımlılık", "İş kolaylığı", "Bilgiye erişim", "B", "Gizlilik, bağımlılık ve işsizlik riskleri etik değerlendirme gerektirir."),
                Q("Poppere göre bir kuramın bilimsel olmasının koşulu nedir?", "Her zaman doğru olması", "Yanlışlanabilir olması", "Kesin kanıtlanması", "Herkes tarafından kabul edilmesi", "B", "Popper, kuramların deneylerle çürütülebilir olması gerektiğini; aksi hâlde bilimsel sayılamayacağını savunur.")
            ],
            [
                E("Bilimsel yöntemin dört adımını sıralayınız.", "Sıralama.", "Soru → gözlem → hipotez → deney → teori.", "Adımlar döngüsel de tekrarlanabilir."),
                E("Teknolojinin iki faydasını ve bir riskini yazınız.", "Fayda-risk.", "Fayda: hız, erişim; risk: gizlilik kaybı veya bağımlılık.", "Risk, etik ilkelerle yönetilebilir."),
                E("Bilimsel yöntemde hipotezin rolünü ve sınanışını iki cümleyle açıklayınız.", "Tahmin ve deney ilişkisini anlat.", "Hipotez, gözlemlenebilir tahminler sunar ve deneylerle sınanır.", "Hipotez, olguları açıklayan geçici bir açıklamadır; deney sonuçlarıyla desteklenirse kurama, çürütülürse revize edilir.")
            ]),

        // ---------------- TYT DİN KÜLTÜRÜ ----------------
        Topic("tyt-din-01", "tyt-din-kulturu", "İbadetlerin Temeli: Namaz ve Oruç",
            "Namazın şartları ve orucun anlamı; ibadetin birey ve toplum üzerindeki etkisi.",
            "Namaz ve orucun temel hükümlerini açıklarsın; ibadetin amaçlarını ilişkilendirirsin.",
            "İslam dininin temel kavramları.",
            "Namaz, İslam'ın temel ibadetlerinden biridir; abdest, vakit ve niyet gibi şartlarla yerine getirilir. Oruç ise belirlenen vakitte yeme içmeden uzak durmaktır.\n\nİbadetler yalnızca biçimsel kurallardan ibaret değildir; sabır, disiplin ve paylaşma bilincini geliştirmeyi amaçlar.\n\nİbadet, insan ile Yüce Allah arasındaki bağlılığın ifadesidir. Namazın şartları: abdest, kıbleye yönelmek, niyet, vakit ve rükû ile secdede duruş. Oruç; Ramazan ayında niyetle tan yerinde (şafakta) iftara kadar yeme-içmeyi bırakmaktır; hastalık, yolculuk ve gebelik gibi mazeretler ibadeti erteler. İbadetlerin hikmeti: kişisel disiplin, merhamet, şükür ve toplumsal dayanışma (zekât ve fitre aynı döngünün parçalarıdır).",
            "Örnek: Namazda abdestin geçerliliği, ibadetin sıhhati için temel şarttır.\nÖrnek: Oruç, açlık duygusunu hatırlatarak paylaşma bilincini güçlendirir.",
            "• Namazın şartları ibadetin geçerliliğini belirler.\n• Oruç belirli zaman diliminde tutulur.\n• İbadetin amacı ahlaki gelişimdir.\n• İbadetlerde niyet esastır; geçici mazeret ibadeti iptal etmez, erteler.",
            "• Şartları karıştırmak.\n• İbadeti yalnızca ritüel sanmak.\n• Zaman şartını göz ardı etmek.",
            "Namaz ve orucun ortak ahlaki amacını yazınız.", 1, 20,
            ["ogm-materyal", "eba", "meb-aol"],
            [
                Q("Orucun temel amacı aşağıdakilerden hangisiyle en iyi ilişkilendirilir?", "Yalnızca aç kalmak", "Sabır ve paylaşma bilinci", "Hızlı yemek", "Uyku düzeni", "B", "Oruç, irade ve empati bilincini geliştirmeyi amaçlar."),
                Q("Namazın geçerliliği için temel şartlardan biri hangisidir?", "Abdest", "Hızlı okuma", "Yüksek ses", "Uzun süre", "A", "Abdest, namazın sıhhat şartlarındandır."),
                Q("Ramazan orucunu tutamayan birinin yapması gereken nedir?", "Oruç bir daha tutulmaz", "Mazeret bitince kaza etmek", "Yalnızca fitre vermek yeterlidir", "Oruç düşer, gerekmez", "B", "Geçici mazeretlerde ibadet, kaza ile yerine getirilir.")
            ],
            [
                E("İbadetlerin bireysel disipline katkısını iki cümle ile açıklayınız.", "Düzen ve irade kavramlarını kullanın.", "Düzen ve irade bilinci kazandırır.", "Belirli vakitlere uymak disiplin; nefsini kontrol etmek irade bilinci kazandırır."),
                E("Namazın dört şartını yazınız.", "Şartlar.", "Abdest, kıbleye yönelme, niyet ve vaktin girmesi.", "Şartlardan biri olmadan namaz sahih olmaz.")
            ]),

        Topic("tyt-din-02", "tyt-din-kulturu", "Kur'an ve Sünnet",
            "Kur'an'ın kaynağı, Sünnet'in rolü ve ikisinin birlikte değerlendirilmesi.",
            "Kur'an ve Sünnet kavramlarını ayırt edersin; birlikte nasıl başvurulduğunu açıklarsın.",
            "İslam dininin temel kaynakları hakkında ön bilgi.",
            "Kur'an, İslam inancına göre Allah'ın sözlerini içeren kutsal kitaptır. Sünnet, Hz. Muhammed'in söz, fiil ve onaylarını ifade eder.\n\nMüslümanlar ibadet ve ahlak hükümlerinde bu iki kaynağa birlikte başvurur; Sünnet, Kur'an'daki genel ilkelerin uygulanmasını açıklar.\n\nKur'an, İslam inancının temel ve birincil kaynağıdır; Sünnet ise Hz. Muhammedin söz, fiil ve tasviplerinden oluşur ve Kur'anı açıklayan ikinci kaynaktır. İbadet hükümlerinde önce Kur'an, ardından Sünnet esas alınır, icma ve kıyas ise sonraki dönemlerde yardımcı kaynaklar olmuştur. Sünnet, hükümlerin pratikte nasıl uygulanacağını gösterir.",
            "Örnek: Namazın nasıl kılınacağı Sünnet ile ayrıntılanır.\nÖrnek: Kur'an'da geçen genel ahlak ilkeleri günlük hayata Sünnet örnekleriyle aktarılır.",
            "• Kur'an temel kaynaktır.\n• Sünnet, uygulamanın örneğidir.\n• İki kaynak birlikte değerlendirilir.\n• Hükümde önce Kur ana, sonra Sünnet esas alınır; Sünnet Kur anı açıklayan uygulama örneğidir.",
            "• Kur'an ve Sünneti birbirinin yerine kullanmak.\n• Sünneti keyfi yorumlamak.\n• Kaynakları tarih bağlamından koparmak.",
            "Kur'an ile Sünnet arasındaki ilişkiyi örnekle açıklayınız.", 2, 20,
            ["ogm-materyal", "meb-aol"],
            [
                Q("Hz. Muhammed'in söz ve fiilleri hangi kavrama karşılık gelir?", "Sünnet", "Kur'an", "Tecvit", "Fıkıh", "A", "Söz, fiil ve onayları Sünnet kavramıyla ifade edilir."),
                Q("İbadet hükümlerinde temel başvuru kaynakları hangileridir?", "Yalnızca gelenek", "Kur'an ve Sünnet", "Yalnızca örf", "Yalnızca akıl", "B", "Temel başvurular Kur'an ve Sünnet'tir."),
                Q("İslam hukukunda Sünnetin görevi nedir?", "Kur anın hükümlerini açıklamak ve uygulamak", "Yeni bir din kurmak", "Yalnız tarihsel bilgi vermek", "İbadetleri kaldırmak", "A", "Sünnet, Kur andaki hükümlerin Hz. Muhammed tarafından nasıl uygulandığını gösterir ve açıklar.")
            ],
            [
                E("Sünnetin ibadetlerdeki rolünü bir cümle ile yazınız.", "Uygulama örneği kavramını kullanın.", "Genel ilkeleri somut uygulama ile açıklar.", "Sünnet, Kur'an'daki genel ilkelerin nasıl uygulanacağını gösterir."),
                E("Kur anın bir konuyu açıklamada Sünnetten önce gelmesinin nedenini yazınız.", "Öncelik sırasını düşün.", "Kur ana birincil kaynaktır.", "Kur an, İslamın temel ve vahiy kaynaklığı taşıyan birinci kaynağıdır; Sünnet bu kaynağı uygulama boyutunda tamamlar.")
            ]),

        Topic("tyt-din-03", "tyt-din-kulturu", "Hz. Muhammed'in Hayatı ve Tebliği",
            "Peygamberlik görevi, Mekke ve Medine dönemi; tebliğ yöntemi ve ahlaki örneklik.",
            "Peygamberlik görevini ve tebliğ sürecinin temel aşamalarını sıralarsın.",
            "Temel İslam tarihi kavramları.",
            "Hz. Muhammed, İslam inancına göre son peygamberdir; tebliğ görevi Mekke ve Medine dönemlerinde farklı koşullar altında yürütülmüştür.\n\nTebliğde sabır, dürüstlük ve ahlaki örneklik ön plandadır; Mekke'de baskıya rağmen mesaj korunmuş, Medine'de toplumsal düzen kurulmuştur.\n\nPeygamberlik görevinin temel amacı insanları hak dine, ahlaklı yaşamaya ve Allahın emirlerine çağırmaktır; peygamberler aynı zamanda topluma örnek olmuşlardır. Medine dönemi, Müslüman toplumun ilk kez kurumsal bir yapıya kavuştuğu, kardeşlik ve adalet ilkelerinin pratikte uygulandığı dönemdir; Medine Sözleşmesi bu dönemin önemli bir belgesidir.",
            "Örnek: Mekke dönemi daha çok inanç ve ahlak mücadelesi ile anılır.\nÖrnek: Medine dönemi toplumsal sözleşme ve düzenli ibadetlerle ilişkilendirilir.",
            "• Tebliğ sabır ve dürüstlükle yürütülmüştür.\n• Mekke ve Medine dönemleri farklı koşullara sahiptir.\n• Ahlaki örneklik merkezdedir.\n• Peygamberliğin amacı insanları hakka çağırmak ve ahlaki örnekliftir; Medine dönemi ilk Müslüman toplumun kuruluşudur.",
            "• Dönemleri karıştırmak.\n• Tebliği yalnızca savaşla açıklamak.\n• Ahlaki örnekliği göz ardı etmek.",
            "Mekke ve Medine dönemlerinin tebliğ açısından temel farkını yazınız.", 3, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Peygamberlik görevinin temel amacı hangisidir?", "Sadece kurallar koymak", "İnanç ve ahlakı tebliğ etmek", "Siyasi güç kazanmak", "Ticaret yapmak", "B", "Tebliğ, inanç ve ahlakın aktarılmasıdır."),
                Q("Medine dönemiyle en çok ilişkilendirilen gelişme hangisidir?", "Toplumsal düzen ve sözleşmeler", "Yalnızca ticaret", "Yazının icadı", "Takvim değişikliği", "A", "Medine'de toplumsal düzen ve sözleşmeler ön plana çıkar."),
                Q("Medine dönemi ile en çok ilişkilendirilen gelişme hangisidir?", "İlk Müslüman toplumun kurulması", "Mekkenin fethi", "İlk vahyin gelmesi", "Hicretin gerçekleşmemesi", "A", "Hz. Muhammedin Medinede kurduğu toplum, ilk Müslüman toplumsal düzenin kuruluşunu simgeler.")
            ],
            [
                E("Tebliğde ahlaki örnekliğin önemini açıklayınız.", "Söz ile davranış arasındaki uyumu düşünün.", "Davranış, sözün inandırıcılığını artırır.", "Peygamberin dürüst ve sabırlı tutumu, tebliğ edilen mesajın kabulünü güçlendirmiştir."),
                E("Peygamberlerin topluma örnek oluşunun önemini iki cümleyle açıklayınız.", "Örneklik ve güven ilişkisini anlat.", "Söz ve fiili tutarlılığı güven oluşturur.", "Peygamberler söylediklerini yaşayarak gösterdiklerinde toplum onlara güvenir; böylece öğütler davranışa dönüşür.")
            ]),

        Topic("tyt-din-04", "tyt-din-kulturu", "İnanç Esasları ve Düşünce",
            "İman esasları, akıl-ölçü ilişkisi ve inanç kavramlarının açıklaması.",
            "İnanç esaslarını kavramlarıyla açıklar, akıl ile inanç ilişkisini değerlendirirsin.",
            "Hz. Muhammed'in Hayatı ve Tebliği.",
            "İslam düşüncesinde inanç esasları; tevhid (tek ilahlık), peygamberlik, kitaplar, melekler, ahiret ve kader gibi temel kavramları içerir. Tevhid, diğer esasların temelidir.\\n\\nAkıl ile inanç ilişkisi tartışmalıdır: akıl, inancın kaynağı değil anlamlandırıcısı olarak görülür; inanç ise hayatı anlamlandıran bir tercih ve güven alanıdır. Felsefi sorgulama, inancın sorgulanmasıyla değil, inancın gerekçelerinin anlaşılmasıyla ilgilidir.\\n\\nKader ve irade ilişkisi de düşünce tarihinde tartışılmıştır: insan sorumludur; sorumluluk, seçim yapabilme kabiliyetine dayanır.\n\nTevhid, Allahın birliği ve benzerliğinin olmadığını ifade eder; İslam inancının en temel ilkesidir. İman esasları arasında Allahın varlığı ve birliği, melekler, kitaplar, pegamberler, ahiret ve kaza-kader yer alır. İman ile akıl ilişkisinde akıl, insanı doğruyu ve yanlışı ayırt etmeye; inancın gerekçelerini kavramaya yardımcı olan bir araçtır.",
            "Örnek 1: Tevhid, bütün inanç sistemini bir merkezde toplar.\\nÖrnek 2: Ahiret inancı, dünya yaşamına sorumluluk ve anlam kazandırır.\\nÖrnek 3: İnanç kavramları, günlük dilde ve felsefede farklı anlamlarda kullanılır (kavram analizi).",
            "• Tevhid, İslam inancının temelidir.\\n• İnanç kavramları tanımlanabilir ve tartışılabilir.\\n• Sorumluluk, seçim kabiliyetiyle ilişkilidir.\n• Tevhid, Allahın bir olduğuna inanmaktır; akıl, imanın anlamlandırılmasına yardımcı bir araçtır.",
            "• İmanı yalnızca duyguya indirgemek.\\n• Akıl ile inancı birbirinin düşmanı sanmak.",
            "İslam inancının temel ilkesi olan tevhid neyi ifade eder?", 4, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Tevhid kavramının temel anlamı nedir?", "İbadet çeşitliliği", "Tek ilahlık", "Toplumsal düzen", "Ahlak kuralları", "B", "Tevhid, Allah'ın birliğini ifade eder."),
                Q("İnanç esasları arasında yer almayan kavram hangisidir?", "Ahiret", "Peygamberlik", "Kitaplar", "Ticaret kuralları", "D", "Ticaret kuralları fıkıh/ahlak alanındadır, inanç esası değildir."),
                Q("İman ile akıl ilişkisi için hangisi söylenebilir?", "Akıl, inancı anlamlandırmada araçtır", "İkisi tamamen çelişir", "Akıl, inancın yerine geçer", "İnanç, akıl dışıdır", "A", "Akıl, inancın gerekçelerini kavramada rol oynar."),
                Q("Tevhid inancının İslam dinindeki yeri nedir?", "İman esaslarının en temelidir", "Yalnız ibadetle ilgilidir", "Sonradan eklenmiştir", "Yalnız ahlakla ilgilidir", "A", "Tevhid, Allahın birliği ve benzerliğinin olmayışıdır; İslam inancının en temel ilkesidir.")
            ],
            [
                E("İman esaslarını dört maddeyle yazınız.", "Hatırlama.", "Tevhid, peygamberlik, kitaplar, melekler, ahiret, kader.", "Esaslar bir bütün olarak ele alınır."),
                E("Sorumluluk kavramı ile seçim kabiliyeti arasındaki ilişkiyi açıklayınız.", "İrade.", "Seçim yapabilen kişi, seçiminin sonuçlarından sorumludur.", "Sorumluluk, özgür iradeye dayanır."),
                E("İman ile akıl arasındaki ilişkiyi bir örnekle açıklayınız.", "Akıl ve inancın işbirliğini düşün.", "Akıl, varlıkta düzeni görerek imana yöneltebilir.", "Doğada gözlemlenen düzen ve neden-sonuç ilişkileri aklı düşündürür; kişi bu düşüncelerle imanın gerekçelerini kavrar.")
            ]),

        Topic("tyt-din-05", "tyt-din-kulturu", "İbadetler ve Hayattaki Yeri",
            "Namaz, oruç, zekat ve hac; ibadetin birey ve toplum üzerindeki işlevi.",
            "İbadetleri amaçlarıyla ilişkilendirir, ibadetin hayat katkısını açıklarsın.",
            "İnanç Esasları ve Düşünce.",
            "İbadetler, inancın günlük hayattaki karşılığıdır. Namaz, düzenli ibadetle bireyin zaman ve disiplin kazanmasını sağlar. Oruç, kendini denetleme ve empati duygusunu güçlendirir. Zekat, servetin dolaşımını ve toplumsal dayanışmayı sağlar. Hac, farklı kültürlerden insanları eşitlik duygusuyla birleştirir.\\n\\nİbadetin işlevleri: bireysel boyutta huzur, öz disiplin ve manevi doyum; toplumsal boyutta dayanışma, adalet ve ortak kimlik. İbadet, yalnızca tören değil, ahlaki davranışların da kaynağıdır (dürüstlük, yardımlaşma).\n\nİbadetler hem bireyi hem toplumu güçlendirir: namaz ve oruç bireysel disiplini, zekat ve hac ise dayanışmayı ve kaynaşmayı artırır. Zekatın temel toplumsal işlevi servetin dolaşımını sağlamak ve ihtiyacı olanların yüzünü güldürmektir. Hac, tüm Müslümanların bir araya gelip eşitliği deneyimlediği evrensel bir ibadettir.",
            "Örnek 1: Zekat, zorunlu bir paylaşım biçimidir; yoksulluğu azaltır.\\nÖrnek 2: Oruçta tutulma, başkasının açlığını anlama fırsatı verir.\\nÖrnek 3: Hac, tüm ibadetlerin en görsel toplumsal buluşmasıdır.",
            "• İbadet, inancın günlük hayattaki pratiğidir.\\n• Zekat, bireysel değil toplumsal bir sorumluluktur.\\n• İbadetin hem bireysel hem toplumsal işlevi vardır.\n• Zekat serveti dolaştırır, hac eşitliği yaşatır; ibadetler birey ve toplumu birlikte güçlendirir.",
            "• İbadetleri yalnızca tören olarak görmek.\\n• Zekatı sıradan bağışla eşitlemek (miktar ve kuralı farklıdır).",
            "Zekatın toplumsal işlevi nedir?", 5, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Oruç ibadetinin bireysel katkısı en çok hangisidir?", "Servet artışı", "Öz denetim ve empati", "Siyasi güç", "Bilimsel bilgi", "B", "Açlığı deneyimleme, kendini denetleme ve başkasını anlama sağlar."),
                Q("Zekatın temel toplumsal işlevi nedir?", "Servetin dolaşımı ve dayanışma", "Eğitim", "Sağlık", "Ulaşım", "A", "Zekat, zenginlikten paylaştırarak yoksulluğu azaltır ve adaleti destekler."),
                Q("Hac ibadetinin öne çıkan özelliği nedir?", "Yalnızca bireysel olması", "Farklı kültürlerden insanların eşit buluşması", "Sadece yerel olması", "Tamamen ekonomik olması", "B", "Hac, farklı milletlerden insanları eşitlik duygusuyla bir araya getirir."),
                Q("Haccı diğer ibadetlerden ayırt eden özellik nedir?", "Yalnız Mekkede yapılması", "Her gün yapılması", "Yılda belirli günlerde ve Kâbede yapılması", "Sadece bireysel yapılması", "C", "Hac, yılda belirli günlerde, Kâbede ve maddi imkânı olan Müslümanlara farz olan bir ibadettir.")
            ],
            [
                E("İbadetin bireysel ve toplumsal iki işlevini yazınız.", "İki boyut.", "Bireysel: huzur, disiplin; toplumsal: dayanışma, adalet.", "İbadet, inancın günlük yaşama yansımasıdır."),
                E("Zekat ile bağış arasındaki iki farkı yazınız.", "Kural ve amaç.", "Zekat kurallı ve zorunludur; bağış gönüllüdür. Zekat servetten verilir.", "Zekat, adaleti güvenceye alır."),
                E("Zekat ile sıradan bağış arasındaki iki farkı yazınız.", "Şart ve amacı karşılaştır.", "Zekat farzdır, bağış isteğe bağlıdır.", "Zekat İslamın belirlediği oran ve koşullarla farz bir ibadettir; bağış ise kişinin isteğine bağlı gönüllü yardımdır.")
            ]),

        Topic("tyt-din-06", "tyt-din-kulturu", "Ahlak ve Toplumsal İlişkiler",
            "İyilik-kötülük, dürüstlük, komşuluk, adalet ve toplumsal sorumluluk kavramları.",
            "Ahlaki değerleri örneklerle açıklar, toplumsal sorumluluğu değerlendirirsin.",
            "İbadetler ve Hayattaki Yeri.",
            "Ahlak, insan davranışlarının iyilik-kötülük açısından değerlendirilmesidir. Dürüstlük, adalet, merhamet, sabır ve yardımlaşma, toplumsal yaşamın temel değerleridir.\\n\\nToplumsal ilişkilerde komşuluk hakları, yetim ve yoksula yardım, kul hakkı ve emanet koruma gibi ilkeler öne çıkar. Adalet, herkese hakkını vermek; merhamet, acıları hafifletmeye çalışmaktır.\\n\\nAhlaki eğitim, yalnızca kural öğretimi değil, doğru davranışı seçen bir karakterin oluşumunu amaçlar. Sorumluluk bilinci, bireyin topluma karşı yükümlülüklerini de kapsar (çevre, kaynaklar, gelecek nesiller).\n\nAhlakın temel konusu insanın iyi ve kötü davranışlarını, doğru ve yanlış kararlarını belirlemektir. İslam ahlakında adalet, herkese hakkını vermeyi; merhamet ise hak sahibine ekstra iyilikte bulunmayı ifade eder. Emanet, bir başkasının emanetini koruyup hakkını gözetmektir; komşuluk hakları da bu sorumluluğun en yakın çevredeki yansımasıdır.",
            "Örnek 1: Dürüstlük, ticarette ve günlük ilişkide güveni korur.\\nÖrnek 2: Komşuya yardım, toplumsal dayanışmanın en yakın alanıdır.\\nÖrnek 3: Emanet, verilen görevin korunup geri teslim edilmesidir.",
            "• Ahlak, yalnızca bireysel değil toplumsal bir meseledir.\\n• Adalet ile merhamet birbirini tamamlar.\\n• Sorumluluk, gelecek nesillere karşı da vardır.\n• Adalet hakkı vermeyi, merhamet hakkı aşan iyiliği gerektirir; emanet korunacak bir güvendir.",
            "• Ahlaki kuralı, davranışın gerekçesiz kopyası sanmak.\\n• Yardımı yalnızca para olarak görmek.",
            "Toplumsal dayanışmayı güçlendiren temel ahlaki değerlerden ikisini yazınız.", 6, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Ahlakın temel konusu nedir?", "Doğru ve yanlış davranışların değerlendirilmesi", "Sayıların özellikleri", "Doğa olayları", "Tarihsel olaylar", "A", "Ahlak, iyilik-kötülük açısından davranışı inceler."),
                Q("Komşuluk hakları hangi amacı taşır?", "Toplumsal dayanışmayı güçlendirmek", "Vergi toplamak", "Eğitim vermek", "Sınır korumak", "A", "Yakın çevreye yardım, güven ve dayanışma sağlar."),
                Q("Emanet kavramının anlamı nedir?", "Bir şeyi geçici olarak alıp korumak ve geri vermek", "Bağış yapmak", "Vergi ödemek", "Alışveriş yapmak", "A", "Emanet, verilen görevin sorumluluğunu taşımaktır."),
                Q("Aşağıdakilerden hangisi emanete örnektir?", "Arkadaşın eşyasını koruyup geri vermek", "Kendi eşyasını paylaşmak", "İzin olmadan başkasının eşyasına bakmak", "Ödünç alıp geri vermemek", "A", "Emanet, başkasına ait olan bir şeyi sorumlulukla koruyup sahibine geri vermektir.")
            ],
            [
                E("Adalet ile merhametin ilişkisini açıklayınız.", "Tamamlayıcılık.", "Adalet hakkı korur, merhamet acıyı hafifletir; ikisi birlikte adil toplumu kurar.", "Yalnızca adalet sert, yalnızca merhamet düzensiz olabilir."),
                E("Bireyin topluma karşı iki sorumluluğunu yazınız.", "Sorumluluk.", "Çevreyi ve kaynakları korumak, gelecek nesilleri düşünmek.", "Sorumluluk, yalnızca bugünü değil yarını da kapsar."),
                E("Adalet ile merhametin birbirini tamamlayışını günlük bir örnekle açıklayınız.", "Hak ve fazladan iyilik ilişkisini düşün.", "İşçinin hakkı zamanında ödenir, zorlana ekstra destek verilir.", "Adalet, işçinin ücretini zamanında ödemeyi şart koşar; merhamet ise zor durumda olanın yükünü hafifletmeyi önerir ve ikisi birlikte sağlıklı bir toplum oluşturur.")
            ]),

        Topic("tyt-din-07", "tyt-din-kulturu", "Din ve Hayat",
            "Dinin günlük hayat, aile, çalışma ve anlam arayışındaki rolü; din-ahlak ilişkisi.",
            "Dinin hayatı nasıl anlamlandırdığını örneklerle açıklarsın.",
            "Ahlak ve Toplumsal İlişkiler.",
            "Din, bireyin hayatına anlam, yön ve değer kazandırır: doğum-ölüm gibi eşik olayları, aile hayatı, çalışma etiği ve toplumsal kimlik din ile ilişkilendirilir.\\n\\nDin ile ahlak ilişkisi tartışılmıştır: bir görüşe göre ahlak dinin kaynağıdır, diğerine göre din ahlakı pekiştirir. Her iki görüşte de ortak nokta, iyi davranışın toplumsal hayatta korunmasıdır.\\n\\nÇağdaş tartışmalar: gelenek ile modernlik, dinin kamu alanındaki yeri, dindar bireyin bilim ve demokrasiyle ilişkisi. Hoşgörü, farklı inanç ve yaşam biçimlerine saygı duymayı; diyalog, ortak değerler üzerinden anlayışı geliştirme çabasını ifade eder.\n\nDin, insanın günlük hayatına yön veren inanç, ibadet ve ahlak bütünüdür; yalnız ibadethaneyle sınırlı değildir. Din ile ahlak ilişkisinde din, ahlakın ölçütlerini ve motivasyonunu sağlar; ahlak ise dinin toplumsal görünümüdür. Hoşgörü, başkalarının inanç ve düşüncesine saygı göstermeyi amaçlar ve diyalogu mümkün kılar.",
            "Örnek 1: Ailedeki emanet ve saygı, dinin günlük hayattaki yansımasıdır.\\nÖrnek 2: Çalışma etiğinde dürüstlük, hem dinsel hem ahlaki bir değerdir.\\nÖrnek 3: Hoşgörü, farklılığı tehdit olarak görmemektir.",
            "• Din, yalnızca ibadet değil hayat anlamıdır.\\n• Hoşgörü, farklılığı kabul etme erdemidir.\\n• Din-ahlak ilişkisi, karşılıklı güçlendirici olabilir.\n• Hoşgörü, farklı inanca saygıyla diyalogu korur; din, ahlakın kaynağı ve yön vericisidir.",
            "• Dini, yalnızca ibadethane ile sınırlamak.\\n• Hoşgörüyü kayıtsızlık sanmak.",
            "Hoşgörü kavramının temel anlamı nedir?", 7, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Dinin günlük hayattaki rolü en iyi nasıl tanımlanır?", "Yalnızca camide ibadet", "Hayata anlam, yön ve değer kazandırmak", "Sadece bayramlarda hatırlanmak", "Ekonomik kurallar koymak", "B", "Din; aile, çalışma, ahlak ve anlam arayışını kuşatır."),
                Q("Din ile ahlak ilişkisi için hangisi söylenebilir?", "İkisi birbirini güçlendirici olabilir", "Hiç ilişkileri yoktur", "Ahlak dini tamamen yok eder", "Din ahlaksızlığı doğurur", "A", "Ortak nokta, iyi davranışın korunmasıdır."),
                Q("Hoşgörü ile ilgili hangisi doğrudur?", "Farklılığı tehdit olarak görmemek", "Kayıtsız kalmak", "Kuralları kaldırmak", "Her şeye razı olmak", "A", "Hoşgörü, farklı inanca saygı duymayı; kayıtsızlık değildir."),
                Q("Hoşgörü ile kayıtsızlık arasındaki fark nedir?", "Hoşgörü saygı ister, kayıtsızlık umursamazlıktır", "İkisi de aynıdır", "Kayıtsızlık saygı gerektirir", "Hoşgörü farkı görmemektir", "A", "Hoşgörü farklı inanca saygı duymayı gerektirir; kayıtsızlık ise konuyla ilgilenmemek demektir ve bir değer değildir.")
            ],
            [
                E("Dinin aile hayatındaki iki yansımasını yazınız.", "Aile ve değerler.", "Emanet, saygı, büyüklerin hürmeti; çocukların sorumluluğu.", "Aile, değerlerin ilk aktarım alanıdır."),
                E("Diyaloğun topluma katkısını açıklayınız.", "Anlayış.", "Ortak değerler üzerinden farklı gruplar arasında güven ve anlayış gelişir.", "Diyalog, çatışmayı azaltır."),
                E("Aile içinde dinin yaşam bulduğu iki yansımayı yazınız.", "Günlük aile düzenini düşün.", "Dua ve bereket payı, doğruyu yanlışı öğütlemek.", "Ailede birlikte yapılan dualar ve yemeğin bereketi, dinin günlük hayatta paylaşılan pratiklerindendir.")
            ]),

        Topic("tyt-din-08", "tyt-din-kulturu", "Dinler ve Hoşgörü Kültürü",
            "Diğer dinlerin temel özellikleri, dinler arası diyalog ve hoşgörü kültürü.",
            "Başka dinleri temel özellikleriyle tanır, hoşgörü kültürünü değerlendirirsin.",
            "Din ve Hayat.",
            "Dinler tarihi, farklı inanç sistemlerinin ortak ve ayrışan yönlerini ortaya koyar. Hristiyanlık, Yahudilik ve İslam gibi monoteist dinler ortak kökenlere sahiptir; ibadet, ahlak ve ahiret gibi konularda benzerlikler ve farklılıklar bulunur.\\n\\nDinler arası diyalog, karşılıklı anlama ve ortak değerler (adalet, merhamet, dürüstlük) üzerinden yürütülür. Hoşgörü kültürü, inanç özgürlüğünü ve farklı yaşam biçimlerine saygıyı korur; nefret söylemi ve ayrımcılıkla mücadele eder.\\n\\nOrtak insanlık değeri, tüm dinlerin paylaştığı evrensel ilkeleri vurgular: insan onuru, çevre sorumluluğu, yardımlaşma. Dinler arası yanlış anlaşımlar, genelleme ve ön yargıdan kaynaklanır; doğru bilgi ve yüz yüze temas bunları azaltır.\n\nMonoteist dinler, tek bir Allah inancını paylaşır; bu ortak zemin diyalogu kolaylaştırır. Dinler arası diyaloğun temel dayanağı, insanlığın ortak değerleri ve aynı ilahi kaynaktan beslenen inanç paylaşımlarıdır. Hoşgörü kültürü, farklılıklara saygı ile birlikte yaşamayı kültürün bir parçası hâline getirmeyi amaçlar.",
            "Örnek 1: Monoteist dinler tek ilahlık inancını paylaşır.\\nÖrnek 2: Ortak değerler üzerinden diyalog kurulur (adalet, merhamet).\\nÖrnek 3: Hoşgörü, inanç özgürlüğünün korunmasıdır.",
            "• Dinler arasında hem benzerlik hem farklılık vardır.\\n• Hoşgörü, kayıtsızlık değil saygılı anlayıştır.\\n• Yanlış anlama, genelleme ve ön yargıdan doğar.\n• Tek tanrılı dinlerin ortak inancı diyalogun zeminidir; hoşgörü farklılığa saygıyla yerleşir.",
            "• Farklı dinleri birbirinin kopyası sanmak.\\n• Hoşgörüyü her şeye razı olmakla karıştırmak.",
            "Dinler arası diyaloğun temel dayanağı nedir?", 8, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Monoteist dinlerin ortak özelliği nedir?", "Tek ilahlığa inanmak", "Aynı ibadet biçimini kullanmak", "Aynı dili konuşmak", "Aynı tarihi paylaşmak", "A", "Monoteizm, tek bir Allah'a inanmayı ifade eder."),
                Q("Dinler arası diyaloğun temel dayanağı nedir?", "Ortak insanlık değerleri", "Siyasi anlaşma", "Ekonomik iş birliği", "Aynı gelenek", "A", "Adalet, merhamet, dürüstlük gibi ortak değerler diyalogu taşır."),
                Q("Hoşgörü kültürü ile ilgili hangisi doğrudur?", "İnanç özgürlüğünü ve saygıyı korur", "Tüm kuralları kaldırır", "Farklılığı görmezden gelir", "Yalnızca kendi inancını kabul eder", "A", "Hoşgörü, farklı inanç ve yaşam biçimlerine saygıdır."),
                Q("Dinler arası diyalogda öncelikle kaçınılması gereken nedir?", "Önyargı ve aşağılama", "Soru sormak", "Karşı görüşü dinlemek", "Ortak değerleri aramak", "A", "Önyargı ve aşağılama diyalogu engeller; hoşgörü ise farklılıkları saygıyla karşılayıp ortak zemin kurulmasını sağlar.")
            ],
            [
                E("Başka dinleri tanırken dikkat edilecek iki ilkeyi yazınız.", "Saygı ve doğru bilgi.", "Ön yargıdan kaçınmak, doğru bilgi edinmek.", "Yüz yüze temas yanlış anlaşımları azaltır."),
                E("Ortak insanlık değerlerine iki örnek yazınız.", "Evrensel.", "İnsan onuru, çevre sorumluluğu, yardımlaşma.", "Bu değerler dinlerin çoğunda paylaşılır."),
                E("Başka bir dini tanırken dikkat edilecek iki ilkeyi yazınız.", "Saygı ve doğru bilgi.", "Saygılı olmak ve önyargıdan kaçınmak.", "Karşı tarafı dinlemek ve önyargısız yaklaşmak, tanımaya olanak verir; hakaret ve küçümsemeden kaçınılırsa diyalog sürer.")
            ]),

        // ---------------- AYT FİZİK ----------------
        Topic("ayt-fiz-01", "ayt-fizik", "Vektörler ve Kuvvet",
            "Vektörel büyüklükler, bileşke kuvvet ve denge; adım adım kuvvet analizi.",
            "Vektörleri bileşenlerine ayırırsın; bileşke kuvveti hesaplarsın.",
            "TYT fizik: kuvvet ve hareket temel bilgileri.",
            "Kuvvet vektörel bir büyüklüktür; yönü ve doğrultusu vardır. Bileşenlerine ayırmak için cos ve sin kullanılır.\n\nBirden fazla kuvvetin bileşkesi, vektörlerin toplamıdır; denge durumunda bileşke sıfırdır.\n\nVektör, büyüklük ve yön taşır; toplama dikdörtgenler kuralı ya da bileşenlerle yapılır. Kuvvet, itki değişimidir (F = m·a) ve birimi newton (N)'dur. Net kuvvet cismin ivmesini belirler: ΣF = 0 ise hız sabittir (duran ya da düzgün hareket). Sürtünme kuvveti, yüzeye dik basınçla orantılıdır (F = μ·N) ve harekete zıttır. Serbest cisim diyagramında cisme etkiyen tüm kuvvetler çizilir; vektörel toplamda yön işaretine dikkat edilir.",
            "Örnek: 3 N doğu ve 4 N kuzey kuvvetinin bileşkesi 5 N'dir (3-4-5 üçgeni).\nÖrnek: Aynı noktaya zıt yönlü eşit kuvvetler denge hâli oluşturur.",
            "• Vektör toplamı skaler toplam değildir.\n• Bileşenler cos/sin ile bulunur.\n• Denge için bileşke sıfırdır.\n• Vektörlerde yön yoksa sayısal işlem yanıltar; toplamadan önce eksenlere ayır.",
            "• Yönü dikkate almadan toplamak.\n• Bileşenlerde cos/sin karıştırmak.\n• Birimi ihmal etmek.",
            "5 N kuzey ve 5 N doğu kuvvetinin bileşkesini bulunuz.", 1, 25,
            ["ogm-yks", "khan-tr", "eba"],
            [
                Q("3 N ve 4 N dik kuvvetlerin bileşkesinin büyüklüğü kaç N'dir?", "5", "7", "1", "12", "A", "Pisagor: √(3²+4²)=5."),
                Q("Dengede olan bir cisme etki eden bileşke kuvvet kaçtır?", "Sıfır", "Ağırlık", "Sürtünme", "Bir", "A", "Denge, bileşkenin sıfır olması demektir."),
                Q("Sabit hızla düzgün hareket eden bir cisme etkiyen net kuvvet kaçtır?", "Sonsuz", "Sıfır", "Pozitif", "Hızla eşit", "B", "Newton'un birinci yasasına göre net kuvvet sıfırsa ivme sıfırdır.")
            ],
            [
                E("6 N doğu ve 8 N kuzey kuvvetinin bileşkesini bulunuz.", "Dik bileşenleri düşünün.", "10 N", "√(6²+8²)=√100=10 N."),
                E("4 N doğuya ve 3 N kuzeye etkiyen kuvvetlerin bileşkesini bulunuz.", "Pisagor.", "5 N, kuzeydoğu yönünde.", "√(4² + 3²) = 5; yön, iki vektörün açısıyla belirlenir.")
            ]),

        Topic("ayt-fiz-02", "ayt-fizik", "İş ve Enerji",
            "İş, kinetik ve potansiyel enerji; enerji korunumu.",
            "İş-enerji teoremini uygularsın; enerji dönüşümlerini açıklarsın.",
            "Kuvvet ve hareket; temel enerji kavramları.",
            "İş, kuvvetin yer değiştirme doğrultusundaki bileşeniyle yapılan büyüklüktür: W = F·x·cosα. Kinetik enerji hareketle, potansiyel enerji konumla ilişkilidir.\n\nSürtünmesiz sistemlerde toplam mekanik enerji korunur; sürtünme varsa mekanik enerji ısıya dönüşür.\n\nMekanik enerji, kinetik ve potansiyel enerjinin toplamıdır. Kinetik enerji Eₖ = mv²/2 formülüyle, yerçekimi potansiyel enerjisi Eₚ = mgh ile hesaplanır. Sürtünmesiz bir sistemde toplam mekanik enerji korunur; cisim yükselirken kinetik enerji potansiyel enerjiye, alçalırken potansiyel enerji kinetik enerjiye dönüşür.",
            "Örnek: 2 kg cisim 5 m/s hızla hareket ediyorsa kinetik enerji 25 J'dir.\nÖrnek: h yüksekliğindeki cismin potansiyel enerjisi mgh'dir.",
            "• İş skaler büyüklüktür.\n• Enerji yoktan var edilemez, dönüşür.\n• Sürtünme mekanik enerjiyi azaltır.\n• Toplam mekanik enerji Eₖ + Eₚ olarak yaz; sürtünmesiz sistemde bu toplam sabittir.",
            "• cosα'yı ihmal etmek.\n• Enerjiyi birim olmadan yazmak.\n• Kinetik ve potansiyeli karıştırmak.",
            "10 kg cisim 3 m yükseklikten bırakıldığında potansiyel enerjisini hesaplayınız (g=10).", 2, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("2 kg cismin 5 m/s hızı için kinetik enerjisi kaç J'dir?", "25", "50", "10", "100", "A", "½·2·5²=25 J."),
                Q("Sürtünmesiz sistemde toplam mekanik enerji için ne doğrudur?", "Korunur", "Her zaman artar", "Her zaman azalır", "Sıfırdır", "A", "Sürtünme yoksa mekanik enerji korunur."),
                Q("Sürtünmesiz bir sistemde cisim en yüksek noktadayken hangi enerji türü en büyüktür?", "Kinetik enerji", "Potansiyel enerji", "Ses enerjisi", "Isı enerjisi", "B", "En yüksek noktada hız sıfıra yakın olduğundan kinetik enerji minimum, potansiyel enerji maksimumdur.")
            ],
            [
                E("1 kg cisim 4 m yükseklikteyken potansiyel enerjisini hesaplayınız (g=10).", "mgh formülünü kullanın.", "40 J", "1·10·4=40 J."),
                E("2 kg lık bir cisim 10 m yükseklikteyken potansiyel enerjisini hesaplayınız.", "g = 10 m/s² alınız.", "200 J", "Eₚ = mgh = 2 · 10 · 10 = 200 J bulunur.")
            ]),

        Topic("ayt-fiz-03", "ayt-fizik", "Elektrik Alan ve Potansiyel",
            "Noktasal yüklerin alanı, potansiyel ve iş ilişkisi.",
            "Elektrik alan şiddetini ve potansiyel farkını hesaplarsın.",
            "Temel elektrik yükü ve kuvvet bilgisi.",
            "Noktasal yük çevresinde elektrik alan, birim yüke etki eden kuvvettir: E = k·Q/r². Elektrik potansiyeli ise birim yük başına potansiyel enerjidir.\n\nEş potansiyel yüzeylerde potansiyel sabittir; alan çizgileri yüksek potansiyelden düşük potansiyele doğrudur.\n\nElektrik alan şiddeti, noktasal yükten uzaklıkla ters kare ilişkisinde azalır: E = kQ/r². İki kat uzaklığa çıkıldığında alan dörtte bire düşer. Eş potansiyel yüzeylerde değişmeyen büyüklük elektrik potansiyeldir; bu yüzeylerde yükü taşıyan cismin potansiyel enerjisi de sabittir.",
            "Örnek: r uzaklığı iki katına çıkarsa alan şiddeti dörtte birine iner.\nÖrnek: Pozitif yük alan çizgileri dışa doğrudur.",
            "• Alan vektörel, potansiyel skaler büyüklüktür.\n• Uzaklık karesiyle ters orantı vardır.\n• Potansiyel referansa göre ölçülür.\n• Elektrik alan uzaklığın karesiyle ters orantılıdır; eş potansiyel yüzeyde potansiyel sabittir.",
            "• Uzaklığı kare almamak.\n• Alan ve potansiyeli karıştırmak.\n• İşaretleri ihmal etmek.",
            "Noktasal yükten 2r uzaklıktaki alan şiddeti, r uzaklığındaki değerin kaçta kaçı olur?", 3, 25,
            ["ogm-yks", "eba"],
            [
                Q("Yükten uzaklık iki katına çıktığında elektrik alan şiddeti nasıl değişir?", "Dörtte bire iner", "İki katına çıkar", "Değişmez", "Yarıya iner", "A", "E ~ 1/r² olduğundan 2²=4 kat azalır."),
                Q("Eş potansiyel yüzeylerde değişmeyen büyüklük hangisidir?", "Potansiyel", "Alan şiddeti", "Yük", "Masa", "A", "Eş potansiyel yüzeyde potansiyel sabittir."),
                Q("Bir noktasal yükten 2r uzaklıktaki elektrik alan şiddeti, r uzaklıktakine göre nasıl değişir?", "2 katına çıkar", "Yarıya iner", "Dörde iner", "4 katına çıkar", "C", "E = kQ/r² olduğundan r iki katına çıkınca alan 1/4 katına iner.")
            ],
            [
                E("Noktasal yükten 3r uzaklıktaki alanın r'deki alana oranını yazınız.", "1/r² kuralını uygulayın.", "1/9", "Alan uzaklığın karesiyle ters orantılı olduğundan 3r için oran 1/3² = 1/9 bulunur."),
                E("Noktasal yükten 4r uzaklıktaki alanın, r uzaklıktakine oranını bulunuz.", "Ters kare kuralını uygula.", "1/16", "E ~ 1/r² olduğundan 4r için oran 1/4² = 1/16 bulunur.")
            ]),

        Topic("ayt-fiz-04", "ayt-fizik", "Basınç, Akışkanlar ve Gazlar",
            "Sıvı basıncı, akışkan hareketi, ideal gaz yasası ve gaz dönüşümleri.",
            "Basınç ve gaz denklemlerini uygular, akışkan olaylarını açıklarsın.",
            "Elektrik Alan ve Potansiyel.",
            "Sıvı basıncı P = ρgh ile derinliğe bağlıdır; kapalı kaptaki basınç her yöne eşit iletilir (Pascal). Akışkanlarda hız arttıkça basınç azalır (Bernoulli): boru daralınca akış hızı artar, basınç düşer — uçak kaldırma kuvveti bu ilkeyle açıklanır.\\n\\nİdeal gaz yasası: PV = nRT. Sabit hacimde basınç sıcaklıkla (Kelvin) orantılıdır; sabit basınçta hacim sıcaklıkla orantılıdır (Charles). Sıcaklık mutlak ölçekte (K = °C + 273) alınır.\\n\\nHâl değişimi: ısı eklenince sıcaklık artar (mcΔT), hâl değişiminde sıcaklık sabit kalır (gizli ısı). Soğutucu sistemler buharlaştırma-condensation döngüsüyle çalışır.\n\nSıvı basıncı P = ρgh formülüne göre derinlik ve öz kütleyle doğru orantılıdır; kabın tabanına uygulanan kuvvet basınç ile alanın çarpımıdır. Kapalı bir gazda sabit sıcaklıkta hacim iki katına çıkarsa basınç yarıya iner (Boyle yasası). Hızı artan akışkanda Bernoulli ilkesine göre basınç azalır.",
            "Örnek 1: 5 m derinlikte su → P = 1000·10·5 = 50.000 Pa.\\nÖrnek 2: PV = nRT'de T sabitken P ile V ters orantılıdır (Boyle).\\nÖrnek 3: Kanat üzerinde hava hızı artar → basınç düşer → kaldırma kuvveti doğar.",
            "• Sıcaklık Kelvin ölçekte alınır (°C + 273).\\n• Bernoulli'de hız artınca basınç azalır.\\n• Hâl değişiminde sıcaklık sabit kalır.\n• Sıvı basıncı derinlikle doğru orantılıdır; sabit sıcaklıkta hacim-artınca basınç azalır.",
            "• Basınçta derinliği değil kütleyi kullanmak.\\n• PV = nRT'de °C'yi doğrudan koymak.",
            "10 m derinlikteki suyun basıncı kaç Pa olur? (ρ = 1000, g = 10)", 4, 25,
            ["ogm-yks", "eba"],
            [
                Q("Sıvı basıncı hangi büyüklüklere bağlıdır?", "Kütle ve hız", "Derinlik ve öz kütle", "Yüzey alanı ve sıcaklık", "Hacim ve renk", "B", "P = ρgh; derinlik ve öz kütle belirleyicidir."),
                Q("Sabit sıcaklıkta bir gazın hacmi iki katına çıkarsa basıncı nasıl olur?", "Aynı kalır", "Yarıya iner", "İki katına çıkar", "Dört katına çıkar", "B", "Boyle yasası: PV = sabit → V iki kat, P yarı."),
                Q("Bir akışkanda hız arttığında basınç için ne söylenebilir?", "Artar", "Azalır", "Değişmez", "Sıfırlanır", "B", "Bernoulli ilkesi: hız arttıkça basınç azalır."),
                Q("Bir akışkanda hız arttığında statik basınç için ne söylenebilir?", "Artar", "Azalır", "Sabit kalır", "Önce artar sonra azalır", "B", "Bernoulli ilkesine göre hız arttıkça basınç azalır; enerji korunumu gereği.")
            ],
            [
                E("İdeal gaz yasasını yazınız ve birimi belirtiniz.", "PV = nRT.", "PV = nRT (P: Pa, V: m³, n: mol, R: 8,314, T: Kelvin).", "Sıcaklık mutlak ölçekte olmalıdır."),
                E("Uçakların kaldırma kuvvetini Bernoulli ile açıklayınız.", "Kanat biçimi.", "Kanadın üstünde hava yolu uzun, hız yüksek → basınç düşük; altta basınç yüksek → yukarı kuvvet doğar.", "Fark, kaldırma kuvvetini oluşturur."),
                E("Sabit sıcaklıkta gazın hacmi 3 katına çıkarsa basıncının ne olacağını açıklayınız.", "Boyle yasasını uygula.", "Basınç üçe iner.", "PV = sabit olduğundan hacim 3 katına çıkarsa basınç 1/3 katına iner.")
            ]),

        Topic("ayt-fiz-05", "ayt-fizik", "Basit Harmonik Hareket ve Dalgalar",
            "Yay-sarkaç sistemi, periyot-frekans, dalga denklemi ve enerji aktarımı.",
            "Periyot formülleriyle SHO sorularını, dalga büyüklüklerini hesaplarsın.",
            "Basınç, Akışkanlar ve Gazlar.",
            "Basit harmonik hareket (SHO), geri itme kuvveti F = -k·x ile gerçekleşir: merkez konumuna doğru kuvvet, uzaklıkla orantılıdır. Yayda periyot T = 2π√(m/k), sarkaçta T = 2π√(L/g) ile bulunur. Hareket sinusoiddir; hız merkezde en büyük, uçlarda sıfırdır.\\n\\nDalgalar enerji taşır, madde taşımaz. Boyuna dalgalarda titreşim yayılma yönüyle aynıdır (ses), enine dalgalarda dikttir (ışık). İlişkiler: v = λ·f, T = 1/f. Yansıma, kırılma, girişim ve soğulma olayları görülür.\\n\\nSHO'da toplam enerji kinetik + potansiyel = sabittir; en uçta potansiyel enerji maksimum, merkezde kinetik maksimumdur.\n\nBasit harmonik harekette periyot T = 2π√(m/k) ile kütle ve yay sabitiyle belirlenir; yay sabiti arttıkça periyot kısalır. Sistem en yüksek hızına denge konumunda ulaşır çünkü potansiyel enerji burada minimumdur. Dalga boyu, hızın frekansa bölünmesiyle bulunur: λ = v/f.",
            "Örnek 1: m = 0,5 kg, k = 50 N/m → T = 2π√(0,5/50) ≈ 0,63 s.\\nÖrnek 2: v = 340 m/s, f = 170 Hz → λ = 2 m.\\nÖrnek 3: Sarkaç uzunluğu 4 katlanırsa periyot 2 katına çıkar.",
            "• T = 2π√(m/k): kütle artarsa periyot artar, yay sertleşirse azalır.\\n• Enerji, SHO'da kinetik-potansiyel arasında sürekli dönüşür.\\n• Dalga boyu, bir periyottaki yatay mesafedir.\n• Periyot yay sabitiyle ters orantılıdır; dalga boyu için λ = v/f kullan.",
            "• Periyot formülünde k ile m'yi karıştırmak.\\n• Dalganın madde taşıdığını sanmak.",
            "Yay sabiti k olan bir yayda kütle iki katına çıkarsa periyot nasıl değişir?", 5, 25,
            ["ogm-yks", "eba"],
            [
                Q("Yay periyodu T = 2π√(m/k) ise k artırılırsa periyot nasıl değişir?", "Artar", "Azalır", "Değişmez", "Karekök artar", "B", "Paydada olduğu için periyot azalır."),
                Q("Basit harmonik hareketin en yüksek hızı hangi noktadır?", "En uç noktada", "Merkez konumunda", "Her yerde eşit", "Sıfır noktasında", "B", "Merkezde potansiyel enerji sıfır, kinetik maksimumdur."),
                Q("Hızı 340 m/s, frekansı 170 Hz olan dalganın boyu kaç metredir?", "0,5", "2", "170", "340", "B", "λ = v/f = 340/170 = 2 m."),
                Q("Bir dalganın hızı 300 m/s, frekansı 150 Hz ise dalga boyu kaç metredir?", "0,5", "2", "450", "45.000", "B", "λ = v/f = 300 / 150 = 2 m bulunur.")
            ],
            [
                E("Yay periyodu formülünü ve bağımlılıklarını yazınız.", "T = 2π√(m/k).", "T = 2π√(m/k); kütle ile artar, yay sabitiyle azalır.", "Sarkaçta T = 2π√(L/g)."),
                E("Boyna ve enine dalgayı bir örnekle ayırınız.", "Yön.", "Ses boyuna (yayılma yönüyle aynı), ışık enine (dikeydir).", "Su dalgası yüzeyde enine karışık davranır."),
                E("Periyodu 0,4 s olan bir salınımın frekansını hesaplayınız.", "f = 1/T formülünü uygula.", "2,5 Hz", "f = 1 / T = 1 / 0,4 = 2,5 Hz bulunur.")
            ]),

        Topic("ayt-fiz-06", "ayt-fizik", "Optik: Mercekler, Aynalar ve Dalga Optiği",
            "İnce mercek formülleri, ayna görüntüleri, kırılma ve girişim olayları.",
            "Mercek/ayna formülleriyle görüntü konumunu, girişim koşullarını hesaplarsın.",
            "Basit Harmonik Hareket ve Dalgalar.",
            "İnce mercek: 1/f = 1/a + 1/g (f odak uzaklığı, a cisim, g görüntü). Düz mercek odak dışı cisimler için gerçek-ters görüntü verir; odak noktasının içine (f'ye yakın) koyulan cisim için sanal-düzdür (büyüteç). Çukur mercekte görüntü sanal olabilir.\\n\\nAyna: düz ayna sanal-düzdür ve boyut eşittir; küresel aynada 1/f = 1/a + 1/g geçerli, aynalarda f = R/2. Dik ayna, tersine doğru görüntü oluşturur.\\n\\nDalga optiği: girişim (aynı fazda güçlenme, ters fazda sönme), tek ve çift yarık deneyi, ince filmde renk oluşumu. Kırılmada Snell yasası: n₁·sinθ₁ = n₂·sinθ₂. Tam yansıma, sıkı ortamdan inceye geçerken sınır açısı aşılınca oluşur.\n\nİnce mercek formülü 1/f = 1/a + 1/b biçimindedir; f odak uzaklığı, a cisim, b görüntü uzaklığıdır. Düz aynada görüntü dik, eşit boyutlu ve sanaldır. Tam yansıma, ışığın yoğun ortama geçişi yerine yansıdığı ve giriş açısının kritik açıdan büyük olduğu durumda gerçekleşir.",
            "Örnek 1: f = 10 cm, a = 30 cm → 1/g = 1/10 - 1/30 → g = 15 cm.\\nÖrnek 2: Düz aynada görüntü, cismin arkasında eşit uzaklıktadır.\\nÖrnek 3: Tam yansıma, fiber optik kablolarda kullanılır.",
            "• Mercek formülünde f, a ve g işaretli alınabilir (sanal görüntü için g < 0).\\n• Kırılmada ışık sıkı ortama girince normale yaklaşır.\\n• Girişimde yol farkı tam dalga ise güçlenme olur.\n• Merkette 1/f = 1/a + 1/b kullan; tam yansıma için yoğun ortamdan ince ortama geçiş ve kritik açı gerekir.",
            "• 1/f = 1/a + 1/g'de terimleri karıştırmak.\\n• Tam yansımayı her yüzeyde sanmak.",
            "f = 10 cm olan düz mercekte 30 cm ötedeki cismin görüntüsü kaç cm'dir?", 6, 25,
            ["ogm-yks", "eba"],
            [
                Q("f = 10 cm, a = 30 cm olan düz mercekte görüntü uzaklığı kaç cm'dir?", "5", "15", "20", "40", "B", "1/g = 1/10 - 1/30 = 2/30 → g = 15 cm."),
                Q("Düz ayna için hangisi doğrudur?", "Gerçek ve ters görüntü", "Sanal ve düz görüntü", "Ters görüntü verir", "Boyutu değiştirir", "B", "Düz ayna sanal, düz ve boyutu eşittir."),
                Q("Tam yansıma hangi koşulda gerçekleşir?", "Her yüzeyde", "Sıkı ortamdan inceye geçerken sınır aşılırsa", "Yalnızca havada", "Sadece aynada", "B", "Sınır açısının aşılması gerekir."),
                Q("Düz aynada oluşan görüntü için hangisi doğrudur?", "Dik, eşit boyutlu ve sanaldır", "Ters, eşit boyutlu ve gerçektir", "Dik, küçük ve gerçektir", "Ters, büyük ve sanaldır", "A", "Düz aynada görüntü dik, eşit boyutlu, sanal ve aynanın arkasında konumlanır.")
            ],
            [
                E("İnce mercek formülünü yazınız.", "1/f = 1/a + 1/g.", "1/f = 1/a + 1/g (f odak, a cisim uzaklığı, g görüntü).", "Sanal görüntüde g negatif alınır."),
                E("Snell yasasını yazınız.", "Kırılma.", "n₁·sinθ₁ = n₂·sinθ₂", "Kırılma indeksi, ışığın hızını belirler."),
                E("f = 15 cm, a = 45 cm olan mercekte görüntü uzaklığını bulunuz.", "1/f = 1/a + 1/b formülünü çöz.", "22,5 cm", "1/b = 1/15 - 1/45 = 2/45 olduğundan b = 45/2 = 22,5 cm bulunur.")
            ]),

        Topic("ayt-fiz-07", "ayt-fizik", "Modern Fizik: Kuantum ve Atom",
            "Fotoelektrik olayı, Planck sabiti, deneysel atom modelleri ve radyoaktiflik.",
            "Enerji-quantum ilişkisini ve modern fizik deneylerini açıklarsın.",
            "Optik: Mercek, Aynalar ve Dalga Optiği.",
            "Planck, ışığın enerjisinin paketler (kantonlar) hâlinde taşındığını öne sürdü: E = h·f. Fotoelektrik olayda, frekansı eşik değerinin üstünde olan ışık elektron koparır; elektronların kinetik enerjisi frekansla artar, ışık şiddetiyle değil — bu, ışığın dalga modelini aşan bir sonuçtur.\\n\\nAtom modelleri: Thomson (şeftali), Rutherford (çekirdekli), Bohr (kademeli enerji seviyeleri). Bohr'da elektron belirli yörüngelerdedir; enerji seviyesi değişince ışık soğurur/yayar (H spektrum serisi).\\n\\nRadyoaktiflik: α, β, ışınları; bozunma yasası N = N₀·e^(-λt), yarı ömür T½ = ln2/λ. Kütle-enerji eşdeğerliği E = mc²; füzyon ve fisyon enerji kaynağıdır.\n\nFotoelektrik olayda ışığın frekansı eşik frekansından büyük olmalıdır; aksi hâlde elektron kopmaz, ışığın şiddeti artsa bile. Bohr modelinde elektronlar yalnız belirli enerji katmanlarında bulunur ve aralarında sıçramaz. Radyoaktif bozunmada yarı ömür, maddenin yarısının bozunması için geçen süredir ve miktarla değişmez.",
            "Örnek 1: E = h·f; h = 6,63×10⁻³⁴ J·s.\\nÖrnek 2: Yüksek frekanslı mor ötesi, elektron koparabilir.\\nÖrnek 3: Karbon-14 yarı ömrü ~5730 yıl, tarihlemede kullanılır.",
            "• Fotoelektrikte kinetik enerji frekansa bağlıdır (şiddete değil).\\n• Bohr modelinde elektron yalnızca belirli yörüngelerdedir.\\n• Yarı ömür, kalan miktarın yarıya inmesi süresidir.\n• Fotoelektrikte eşik frekansı şarttır; yarı ömür madde miktarından bağımsızdır.",
            "• Enerjiyi frekansla değil şiddetle ilişkilendirmek.\\n• Yarı ömrü tam bozunma sanmak.",
            "Eşik frekansının altında bir ışıkla fotoelektrik olay gerçekleşir mi?", 7, 25,
            ["ogm-yks", "eba"],
            [
                Q("Fotoelektrik olayda elektronun kopması için hangi koşul gerekir?", "Işık şiddeti yeterince yüksek olmalı", "Frekans eşik değerinin üstünde olmalı", "Işık kırmızı olmalı", "Ortam cam olmalı", "B", "E = h·f, eşik enerjisini aşmalıdır."),
                Q("Bohr atom modelinde elektronlar nasıldır?", "Her yerde serbest", "Belirli enerji seviyelerinde yörüngelerdedir", "Çekirdekte bulunur", "Protonlarla çevrilidir", "B", "Kademeli seviyeler, spektrum çizgilerini açıklar."),
                Q("Radyoaktif bozunmada yarı ömür neyi ifade eder?", "Tamamen bitmeyi", "Kalan miktarın yarıya inmesini", "Enerjinin ikiye katlanmasını", "Yeni atom oluşumunu", "B", "T½ sonunda N = N₀/2 olur."),
                Q("Bir radyoaktif maddenin yarı ömürü 4 gün ise başlangıçta 32 g olan örnek kaç günde 8 g a iner?", "4", "8", "12", "16", "B", "32 → 16 (4 gün), 16 → 8 (8 gün); örnek 8 günde 8 g a iner.")
            ],
            [
                E("Fotoelektrik olayın dalga modelini neden aşdığını yazınız.", "Şiddet-frekans ayrımı.", "Kinetik enerji şiddetten değil frekanstan artar; dalga modeli bunu açıklayamaz.", "Kuantum, ışığın paketlerini gerektirir."),
                E("E = mc² denkleminin anlamını yazınız.", "Kütle-enerji eşdeğerliği.", "Kütle, enerjiye çevrilebilir; ışık hızının karesi dönüşüm katsayısıdır.", "Füzyon-fisyon bu ilkeyle enerji verir."),
                E("Fotoelektrik olayda ışığın şiddetinin elektronun kinetik enerjisine etkisini açıklayınız.", "Eşik frekansı ile şiddeti ayır.", "Şiddet yalnız kopan elektron sayısını artırır.", "Şiddet arttıkça birim zamanda kopan elektron sayısı artar; fakat her bir elektronun enerjisi yalnız frekansa bağlıdır.")
            ]),

        Topic("ayt-fiz-08", "ayt-fizik", "Manyetizma ve İndüksiyon",
            "Manyetik alan, manyetik kuvvet, elektromanyetik indüksiyon ve transformatör.",
            "Manyetik kuvvet ve endüksiyon formüllerini uygular, transformatörü açıklarsın.",
            "Modern Fizik: Kuantum ve Atom.",
            "Hareketli yük, manyetik alan içinde kuvvet görür: F = q·v·B·sinθ. Akım geçen tel üzerindeki kuvvet F = B·I·L·sinθ'dur; bu ilke motorların çalışma temelidir. İndüksiyon bobini manyetik akı değiştiğinde emk üretir: ε = -N·ΔΦ/Δt (Lenz yasası, işaret yönü değişime karşıdır).\\n\\nFaraday yasası, jeneratörün ilkesidir: dönme ile manyetik akı değişir, akım oluşur. Transformatörde V₁/V₂ = N₁/N₂; yükselticide voltaj artar, akım azalır (enerji korunumu: P = VI).\\n\\nAlternatif akım, transformatörle uzak iletimde kayıpları azaltır. Mıknatısın alan çizgileri kapalı eğrilerdir; manyetik alan, elektrik alanla birlikte elektromanyetik dalga oluşturur.\n\nManyetik alan içinde akımlı tele etki eden kuvvet F = B · I · L · sinθ ile bulunur ve kuvvet hem akıma hem manyetike diktir. İndüksiyon yasasına göre değişen manyetik akı, ters yönlü bir emk indükler (Lenz yasası). Transformatörde gerilim oranı sarım sayısı oranına eşittir ve enerji korunur: P₁ = P₂.",
            "Örnek 1: B = 0,5 T, I = 2 A, L = 0,4 m → F = 0,4 N.\\nÖrnek 2: 100 dönüşlü transformatörde 220 V → 22 V.\\nÖrnek 3: Emk, akı değişimiyle doğru, bobin sayısıyla orantılıdır.",
            "• F = BIL·sinθ; tel ile alan dikse maksimum kuvvet.\\n• Transformatörde voltaj oranı sarım oranına eşittir.\\n• Lenz yasası, değişime karşıdır (enerji korunumu).\n• Manyetik kuvvet akım ve alana diktir; Lenz yasası değişimi engellemeye çalışır.",
            "• Manyetik kuvveti Newton yasasıyla karıştırmak.\\n• Transformatörde akım oranını voltaj oranıyla sanmak.",
            "B = 0,5 T manyetik alana dik 2 A akımlı 0,4 m telin kuvveti kaç N olur?", 8, 25,
            ["ogm-yks", "eba"],
            [
                Q("Manyetik alan içindeki akımlı tele etki eden kuvvet formülü hangisidir?", "F = qvB", "F = BIL", "F = ma", "F = kqQ/r²", "B", "Tel üzerinde F = B·I·L·sinθ."),
                Q("Transformatörde V₁/V₂ oranı neye eşittir?", "Akım oranına", "Sarım (devir) oranına", "Güç oranına", "Direncin oranına", "B", "V₁/V₂ = N₁/N₂."),
                Q("Lenz yasası neyi belirtir?", "Emkinin sıfır olduğunu", "İndüksiyon akımının değişime karşı olduğunu", "Akımın her zaman sabit olduğunu", "Mıknatısın eridiğini", "B", "Değişimi önlemeye çalışan yön seçilir."),
                Q("Transformatörde birincil gerilim 220 V, sarım oranı 10:1 ise ikincil gerilim kaç volt olur?", "11", "22", "220", "2.200", "B", "V₂ = V₁ · (N₂/N₁) = 220 · (1/10) = 22 V bulunur.")
            ],
            [
                E("Elektromanyetik indüksiyon yasasını yazınız.", "Faraday.", "ε = -N·ΔΦ/Δt", "Emk, manyetik akı değişim hızı ile orantılıdır."),
                E("Transformatörün enerji korunumunu açıklayınız.", "P = VI.", "V artarsa akım azalır (idealde P₁ = P₂); kayıplar ısıdır.", "Uzak iletimde yüksek voltaj kayıpları düşürür."),
                E("Elektromanyetik indüksiyonda Lenz yasasının enerji korunumuyla ilişkisini açıklayınız.", "Ters emk ve yön kuralını anlat.", "İndüklenen emk değişimi engellemeye çalışır.", "Değişen akı, manyetik enerjiyi azaltmaya çalışan ters yönlü bir emk indükler; böylece enerji korunmuş olur.")
            ]),

        // ---------------- AYT KİMYA ----------------
        Topic("ayt-kim-01", "ayt-kimya", "Kimyasal Bağlar",
            "İyonik, kovalent ve metalik bağların oluşumu; elektron paylaşımı.",
            "Bağ türlerini elektron diziliminden tahmin edersin.",
            "Atom yapısı ve periyodik sistem.",
            "İyonik bağda elektron aktarımı ile metal-ametal arasında gerçekleşir; kovalent bağda elektron ortaklaşması ile ametal-ametal arasında görülür.\n\nBağların kutupluğu, elektronegatiflik farkıyla ilişkilidir; aynı atomlar arasında apolar kovalent bağ oluşur.\n\nİyonik bağ, metal ile ametal arasında elektron transferiyle oluşur; katı kafes yapar ve eriyince iletkendir (NaCl). Kovalent bağ, elektron paylaşımıyla molekül oluşturur ve saf hâlde genellikle iletmez. Metalik bağ, elektron denizi ile metalleri birleştirir; iletkenlik ve süreklilik bu yüzden vardır. Bağ gücü, erime ve kaynama noktalarını belirler. Elektronegatiflik farkı büyükse iyonik karakter, azalsa kovalen karakter artar.",
            "Örnek: NaCl iyonik bağlıdır; elektron aktarımı vardır.\nÖrnek: H₂ molekülünde elektronlar eşit paylaşılır, bağ apolar kovalenttir.",
            "• İyonik bağ elektron aktarımıyla oluşur.\n• Kovalent bağ ortaklaşmayla oluşur.\n• Elektronegatiflik farkı kutupluğu belirler.\n• Bağ türü, atomların elektronegatiflik farkından tahmin edilir.",
            "• Bağ türlerini yalnızca formülden tahmin etmek.\n• Elektron paylaşımını ihmal etmek.\n• Metal-metali iyonik sanmak.",
            "HCl molekülündeki bağın türünü ve kutuplu olup olmadığını açıklayınız.", 1, 25,
            ["ogm-yks", "khan-tr", "eba"],
            [
                Q("Na ve Cl arasında oluşan bağın türü hangisidir?", "İyonik", "Metallik", "Apolar kovalent", "Hidrojen", "A", "Metal-ametal elektron aktarımı ile iyonik bağ oluşur."),
                Q("Aynı ametaller arasındaki kovalent bağ için ne doğrudur?", "Apolar olabilir", "Her zaman iyoniktir", "Elektron aktarılır", "Bağ oluşmaz", "A", "Aynı atomlar elektronu eşit paylaştığından apolar kovalent bağ oluşur."),
                Q("NaCl'teki bağ türü nedir?", "Kovalent", "İyonik", "Metalik", "Van der Waals", "B", "Na, elektronunu Cl'ye verir; artı ve eksi iyon çifti oluşur.")
            ],
            [
                E("O₂ molekülündeki bağın türünü yazınız.", "Aynı atomları düşünün.", "Apolar kovalent", "Aynı ametaller elektronu eşit paylaştığından apolar kovalent bağ oluşur."),
                E("İyonik ile kovalent bağı birer örnekle ayırınız.", "Transfer vs paylaşım.", "İyonik: NaCl (elektron transferi); kovalent: H₂O (elektron paylaşımı).", "İyonik bileşikler katı kafes, kovalent bileşikler molekül yapar.")
            ]),

        Topic("ayt-kim-02", "ayt-kimya", "Çözeltiler ve Derişim",
            "Çözünme, derişim birimleri ve seyreltme; molarite temelleri.",
            "Derişimi hesaplarsın; seyreltme ile yeni derişimi bulursun.",
            "Temel kimya ve birim dönüşümü.",
            "Çözelti, çözünen ve çözücünün homojen karışımıdır. Molarite, çözünenin mol sayısının çözücünün litresine oranıdır: M = n/V.\n\nSeyreltme sırasında çözünen mol sayısı değişmez; M₁V₁ = M₂V₂ bağıntısı kullanılır.\n\nÇözelti derişimi, çözünenin molarity ile ifade edilir: c = n / V, birimi mol/L (M). Seyreltme sırasında çözünenin mol sayısı değişmez; yalnız su eklenerek hacim büyütülür. Bu yüzden c₁V₁ = c₂V₂ ilişkisi yazılır ve bilinmeyen herhangi bir değer bulunur.",
            "Örnek: 1 mol NaCl içeren 2 L çözelti 0,5 M'dir.\nÖrnek: Su eklemek derişimi azaltır, mol sayısını değiştirmez.",
            "• Molarite mol/litre ile ölçülür.\n• Seyreltmede mol sayısı korunur.\n• Hacim litre cinsinden olmalıdır.\n• Seyreltmede çözünen molsa değişmez; c₁V₁ = c₂V₂ ile çöz.",
            "• Hacmi ml ile kullanmak.\n• Seyreltmede mol sayısını artırmak.\n• Çözücü ile çözüneni karıştırmak.",
            "0,5 mol çözünen içeren 2 L çözelti derişimini hesaplayınız.", 2, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("1 mol çözünen içeren 2 L çözelti derişimi kaç M'dir?", "0,5", "2", "1", "0,25", "A", "M = n/V = 1/2 = 0,5 M."),
                Q("Seyreltme sırasında değişmeyen nicelik hangisidir?", "Çözünen mol sayısı", "Hacim", "Derişim", "Renk", "A", "Yalnızca çözücü eklendiğinden mol sayısı sabit kalır."),
                Q("10 mL 2 M bir çözelti 100 mL ye seyreltilirse yeni derişim kaç M olur?", "0,1", "0,2", "0,5", "2", "B", "c₂ = c₁V₁ / V₂ = 2 · 10 / 100 = 0,2 M bulunur.")
            ],
            [
                E("2 mol çözünen içeren 4 L çözelti derişimini bulunuz.", "M = n/V.", "0,5 M", "2/4 = 0,5 M."),
                E("25 mL 4 M çözelti 250 mL ye seyreltilirse elde edilen derişimi hesaplayınız.", "c₁V₁ = c₂V₂ kuralını uygula.", "0,4 M", "c₂ = 4 · 25 / 250 = 100 / 250 = 0,4 M bulunur.")
            ]),

        Topic("ayt-kim-03", "ayt-kimya", "Asit-Baz Dengesi",
            "Asit ve bazların özellikleri, pH ve nötralleşme.",
            "Asit-baz çiftlerini ayırt edersin; pH yorumu yaparsın.",
            "Temel asit-baz kavramları.",
            "Asitler proton (H⁺) veren, bazlar proton alan maddelerdir. pH, hidrojen iyonu derişiminin negatif logaritmasıdır; pH 7'nin altı asidik, üstü bazik ortamı gösterir.\n\nNötralleşmede asit ve baz tepkimeye girerek tuz ve su oluşturur.\n\nAsit-baz dengesinde pH ölçeği 0-14 arasında değişir; pH 7 nötr, altı asitik, üstü baziktir. Zayıf asitler tam çözünmez ve denge konumundadır; konsantrasyon arttıkça iyonlaşma derecesi azalır. Tampon çözeltiler, az miktarda asit veya baz eklendiğinde pHı neredeyse sabit tutar.",
            "Örnek: pH 3 asidik, pH 11 bazik çözeltidir.\nÖrnek: HCl + NaOH → NaCl + H₂O nötralleşme tepkimesidir.",
            "• pH logaritmik ölçekte çalışır.\n• Asit proton verir, baz alır.\n• Nötralleşme tuz ve su oluşturur.\n• pH 7nin altında asitik, üstünde baziktir; tampon çözelti pHı küçük değişimlerde korur.",
            "• pH'ı doğrusal sanmak.\n• Asit-baz rollerini karıştırmak.\n• Nötralleşmede gaz çıktığını varsaymak.",
            "pH 5 olan bir çözeltinin asidik mi bazik mi olduğunu açıklayınız.", 3, 25,
            ["ogm-yks", "eba"],
            [
                Q("pH 3 olan çözelti için ne söylenebilir?", "Asidiktir", "Baziktir", "Nötrdür", "Tuzludur", "A", "pH 7'den küçük değerler asidik ortamı gösterir."),
                Q("Asit ve bazın nötralleşme tepkimesi genellikle ne oluşturur?", "Tuz ve su", "Yalnızca gaz", "Yalnızca ısı", "Yalnızca çökelti", "A", "Nötralleşme tuz ve su ile sonuçlanır."),
                Q("Tampon çözeltinin temel özelliği nedir?", "Her zaman pH 0 vermesi", "Az miktarda asit-baz eklenmesinde pHı neredeyse sabit tutması", "Her tür tepkimede çözünmesi", "Sıcaklıkla pHının sıfırlanması", "B", "Tampon çözeltiler, az miktarda asit veya baz eklenişinde pHı belirgin biçimde değiştirmez.")
            ],
            [
                E("pH 11 olan çözeltinin özelliğini yazınız.", "pH ölçeğini hatırlayın.", "Baziktir", "pH 7'den büyük olduğundan çözelti baziktir."),
                E("Bir çözeltinin pH 2 olduğunu bilerek hidrojen iyonu derişimini yazınız.", "pH = -log[H⁺] ilişkisini kullan.", "[H⁺] = 10⁻² mol/L", "pH = -log[H⁺] olduğundan [H⁺] = 10^(-2) = 0,01 mol/L bulunur.")
            ]),

        Topic("ayt-kim-04", "ayt-kimya", "Kimyasal Tepkimelerde Hız ve Denge",
            "Tepkime hızı, hız yasası, denge kurulumu ve Le Chatelier ilkesi.",
            "Hız ve denge koşullarını yorumlar, dengenin yönünü tahmin edersin.",
            "Asit-Baz Dengesi.",
            "Tepkime hızı, birim zamanda derişim değişimidir. Hızı etkileyen faktörler: sıcaklık (çarpışma enerjisi artar), derişim, katalizör (enerji bariyerini düşürür, dengeyi değiştirmez) ve yüzey alanı. Hız yasası: hız = k·[A]^m·[B]^n (katsayılar deneyle bulunur, denklem katsayılarından okunmaz).\\n\\nDenge, ileri ve geri tepkime hızlarının eşit olduğu andır: Kc = [ürün]/[hammadde]. Le Chatelier ilkesi: dengeyi etkileyen bir değişim (derişim, sıcaklık, basınç) sistemi, etkiye karşı dengeyi kaydırarak karşılar.\\n\\nSıcaklığın etkisi, tepkimenin ısılı olup olmadığına bağlıdır: ekzotermik tepkimede ısıtma dengeyi geriye kaydırır. Katalizör yalnızca dengeye ulaşma süresini kısaltır.\n\nTepkime hızı sıcaklık, derişim, yüzey alanı ve katalizöre bağlıdır; sıcaklık her 10 °C de hızı yaklaşık iki katına çıkarır. Katalizör düşük enerjili bir yol açarak hızı artırır ama denge konumunu değiştirmez. Le Chatelier ilkesine göre denge, kendisine uygulanan etkiye karşı çıkarak konumunu değiştirir.",
            "Örnek 1: N₂ + 3H₂ ⇌ 2NH₃; basınç artırılırsa denge sağa kayar (gaz mol sayısı azalır).\\nÖrnek 2: Ekzotermik tepkimede sıcaklık artırılırsa ürün azalır.\\nÖrnek 3: Katalizör, K değerini değiştirmez.",
            "• Hız katsayıları, denklem katsayılarından türetilmez.\\n• Katalizör denge konumunu değiştirmez.\\n• Le Chatelier, etkiye karşı kaymadır.\n• Katalizör hızı artırır ama denge konumunu değiştirmez; denge etkiye karşı kayar.",
            "• Denklem katsayısını hız katsayısı sanmak.\\n• Basınç etkisini yalnızca molekül sayısına bakmadan tahmin etmek.",
            "N₂ + 3H₂ ⇌ 2NH₃ dengesinde basınç artırılırsa denge nasıl kayar?", 4, 25,
            ["ogm-yks", "eba"],
            [
                Q("Katalizör tepkime hızını nasıl etkiler?", "Yavaşlatır", "Hızlandırır, dengeyi kaydırır", "Hızlandırır, dengeyi değiştirmez", "Hiç etkisi yoktur", "C", "Enerji bariyeri düşer, denge konumu sabit kalır."),
                Q("Le Chatelier ilkesine göre bir dengeye etki edildiğinde ne olur?", "Denge durur", "Sistem etkiye karşı dengeyi kaydırır", "K değeri değişir", "Tepkime durur", "B", "Sistem, değişimi kısmen telafi etmeye çalışır."),
                Q("Sıcaklık artırıldığında ekzotermik bir tepkimenin dengesi nasıl kayar?", "İleri yöne", "Geri yöne", "Değişmez", "Yok olur", "B", "Isı ürün olarak eklendiği için geriye kayar."),
                Q("Bir katalizör eklenmesinde denge konumu için ne söylenebilir?", "Sağa kayar", "Sola kayar", "Değişmez", "Tersine çevrilir", "C", "Katalizör her iki yönde hızı aynı oranda artırdığından denge konumu değişmez.")
            ],
            [
                E("Tepkime hızını etkileyen dört faktörü yazınız.", "Hız faktörleri.", "Sıcaklık, derişim, katalizör, yüzey alanı.", "Sıcaklık, çarpışma sıklığını ve enerjisini artırır."),
                E("Katalizörün dengeye etkisini açıklayınız.", "Hız vs konum.", "Dengeye ulaşma süresini kısaltır ama K değerini ve denge konumunu değiştirmez.", "Yalnızca hızlandırıcıdır."),
                E("Sıcaklığın bir denge sistemine etkisini Le Chatelier ilkesiyle açıklayınız.", "Enerji tarafını düşün.", "Sıcaklık artınca denge ısı veren yöne kayar.", "Sıcaklık artırıldığında sistem ekzotermik yöne kayarak fazla ısıyı gidermeye çalışır.")
            ]),

        Topic("ayt-kim-05", "ayt-kimya", "Kimyasal Tepkimelerde Enerji",
            "İç enerji, entalpi değişimi, tepkime ısıları ve Hess yasası.",
            "Isıl denklemleri dengeler, Hess yasasıyla entalpi değişimi hesaplarsın.",
            "Kimyasal Tepkimelerde Hız ve Denge.",
            "Tepkimelerde enerji alışverişi ısı olarak gözlenir. Entalpi (H), sistemin ısıl enerjisidir; ΔH < 0 ise ekzotermik (ısı verir), ΔH > 0 ise endotermik (ısı alır). Standart tepkime ısısı, denkleştirilmiş tepkimedeki mol başına değişikliktir.\\n\\nHess yasası: tepkime ısısı, yol bağımsızdır; toplam değişim, ara basamakların toplamıdır. Bond (bağ) enerjileri kullanıldığında: ΔH = bağ enerjileri (hammadde) - bağ enerjileri (ürün).\\n\\nIsıl denklemler, katsayılarla birlikte yazılır; ısı, denklemde ürün gibi ele alınır (ekzotermikte yazılır). Ayrışma, birleşme, yanma ısıları birbirleriyle ilişkilidir.\n\nEkzotermik tepkimede ısı çevreye verilir ve ΔH negatiftir; endotermikte çevreden ısı alınır ve ΔH pozitiftir. Hess yasasına göre tepkimenin entalpi değişimi, ara basamakların entalpi değişimlerinin toplamıdır ve yoldan bağımsızdır. Bu yüzden hesaplama, bilinen tepkimelerin toplanmasıyla yapılır.",
            "Örnek 1: C(s) + O₂(g) → CO₂(g), ΔH = -393 kJ/mol (ekzotermik).\\nÖrnek 2: ΔH(toplam) = ΔH₁ + ΔH₂ (Hess).\\nÖrnek 3: Bağ koparmak enerji ister, bağ oluşturmak enerji verir.",
            "• ΔH negatifse ısı üretilir (ekzotermik).\\n• Isıl denklemde katsayılar ısı miktarını da ölçekler.\\n• Hess yasasında yollar toplanabilir.\n• Ekzotermikte ΔH negatiftir; Hess yasasında entalpi yoldan bağımsızdır, basamlar toplanır.",
            "• Isı ile entalpiyi karıştırmak.\\n• Bağ enerjilerinde işaretleri ters almak.",
            "Ekzotermik bir tepkime için ΔH'nin işareti nedir?", 5, 25,
            ["ogm-yks", "eba"],
            [
                Q("Ekzotermik tepkimede ΔH nasıldır?", "Pozitif", "Negatif", "Sıfır", "Değişkendir", "B", "Isı verildiği için sistem enerji kaybeder."),
                Q("Hess yasasına göre toplam entalpi değişimi nedir?", "Yol bağımsızdır, ara basamakların toplamıdır", "Yalnızca ilk basamağa bağlıdır", "Her yolda farklıdır", "Sıfırdır", "A", "Entalpi, durum fonksiyonudur."),
                Q("Aşağıdakilerden hangisi endotermik tepkime örneğidir?", "Yanma", "Fotosentez", "Sönümleme", "Çökelti oluşumu", "B", "Fotosentez ışık enerjisi alır."),
                Q("Aşağıdakilerden hangisi ekzotermik bir tepkime için doğrudur?", "ΔH pozitiftir", "Çevre ısı alır", "ΔH negatiftir", "Sistem soğur", "C", "Ekzotermik tepkimede sistem çevreye ısı verdiğinden ΔH negatif olur.")
            ],
            [
                E("Ekzotermik ile endotermik tepkimeyi ΔH açısından ayırınız.", "İşaret.", "Ekzotermik: ΔH < 0 (ısı verir); endotermik: ΔH > 0 (ısı alır).", "İşaret, sistemin enerji yönünü gösterir."),
                E("Hess yasasının pratik avantajını yazınız.", "Yol bağımsızlığı.", "Ölçülmesi zor tepkime ısısı, ölçülebilir ara basamaklardan hesaplanır.", "Entalpi, durum fonksiyonu olduğundan toplanabilir."),
                E("İki basamağın entalpi değişimi 40 ve -10 kJ/mol ise toplam ΔH yi hesaplayınız.", "Hess yasasına göre topla.", "30 kJ/mol", "Toplam ΔH = 40 + (-10) = 30 kJ/mol bulunur; yoldan bağımsızdır.")
            ]),

        Topic("ayt-kim-06", "ayt-kimya", "Elektrokimya: Redoks ve Pil",
            "Oksidasyon-redüksiyon, yarı reaksiyonlar, galvanik pil ve elektroliz.",
            "Yarı reaksiyonları dengeler, pil ve elektroliz olaylarını açıklarsın.",
            "Kimyasal Tepkimelerde Enerji.",
            "Redoks: oksidasyon elektron kaybı, redüksiyon elektron kazancıdır; elektron kaybı = kazanç (denklik). Yarı reaksiyonlar ayrı yazılır ve elektron sayıları eşitlenerek toplanır.\\n\\nGalvanik pil: kimyasal enerjiyi elektrik enerjisine çevirir. Anotta oksidasyon (elektronlar dış devreye akar), katotta redüksiyon gerçekleşir; indirgenme potansiyeli büyük olan madde katota gelir. Yükselme potansiyelleri toplanarak emk bulunur (E > 0 ise tepkime kendiliğinden ilerler).\\n\\nElektroliz: elektrik enerjisiyle ters tepkime zorlanır; elektrotlarda iyon boşalması olur. Klor-alkali elektrolizi, suyun elektrolizi ve metal çıkarma uygulamaları vardır. Paslanmaz çelik, kaplama ve pil teknolojisi elektrokimidir.\n\nOksidasyon, elektron kaybıdır; yükseltgenme ise elektron kazancıdır. Galvanik pilde anotta yükseltgenme (elektron kaybı), katotta yükseltgenme gerçekleşir ve elektron dış devreden akar. Elektrolizde ise tersi doğrudır: elektronlar dış kaynaktan zorlanarak itilir ve enerji harcanır.",
            "Örnek 1: Zn + Cu²⁺ → Zn²⁺ + Cu; Zn anottur.\\nÖrnek 2: 2NaCl → 2Na + Cl₂ (erimiş tuz elektrolizi).\\nÖrnek 3: Oksidasyon sayısı artan madde oksitlenir.",
            "• Anotta oksidasyon, katotta redüksiyon olur.\\n• Elektronlar anottan katota akar (dış devrede).\\n• Elektroliz, enerji girdisi gerektirir.\n• Galvanik pilde anotta yükseltgenme olur; elektrolizde enerji harcanarak ters tepki zorlanır.",
            "• Anot-katot rollerini karıştırmak.\\n• Elektron akış yönünü ters düşünmek.",
            "Galvanik pilde elektronlar hangi elektrottan dışarı akar?", 6, 25,
            ["ogm-yks", "eba"],
            [
                Q("Oksidasyon ne demektir?", "Elektron alma", "Elektron verme", "Proton verme", "Proton alma", "B", "Oksidasyon = elektron kaybı."),
                Q("Galvanik pilde anotta ne gerçekleşir?", "Redüksiyon", "Oksidasyon", "Yalnızca iletkenlik", "Çökelti oluşumu", "B", "Anot, elektronların kaynağıdır (oksitlenir)."),
                Q("Elektroliz için hangisi doğrudur?", "Kendiliğinden olur", "Elektrik enerjisi gerektirir", "Sadece ısıyla olur", "Katalizörle olur", "B", "Ters tepkime enerji ile zorlanır."),
                Q("Galvanik pilde katotta gerçekleşen olay nedir?", "Yükseltgenme", "İndirgenme", "Proton kaybı", "Çökelti oluşumu", "B", "Katotta elektron kazancı yani indirgenme gerçekleşir; elektronlar buraya gelir.")
            ],
            [
                E("Redoks tepkimesini iki yarı reaksiyonla yazıp denkleyiniz.", "Elektron eşitleme.", "Örn. Zn → Zn²⁺ + 2e⁻; Cu²⁺ + 2e⁻ → Cu; toplam Zn + Cu²⁺ → Zn²⁺ + Cu.", "Elektron sayıları eşitlenince toplanır."),
                E("Galvanik pil ile elektrolizi ayırınız.", "Enerji yönü.", "Pil: kimyasal → elektrik; elektroliz: elektrik → kimyasal.", "Biri üretir, diğeri tüketir."),
                E("Zn + Cu²⁺ → Zn²⁺ + Cu tepkimesinde yükseltgenen maddeyi ve elemanı yazınız.", "Elektron kaybını bul.", "Zn yükseltgenir, yükseltgenen maddedir.", "Zn iki elektron kaybederek Zn²⁺ olur; elektron kaybı yükseltgenmedir, Zn yükseltgenen maddedir.")
            ]),

        Topic("ayt-kim-07", "ayt-kimya", "Karbon Kimyasına Giriş",
            "Organik bileşikler, fonksiyonel gruplar, hidrokarbonlar ve isimlendirme.",
            "Fonksiyonel grupları tanır, basit organik tepkimeleri açıklarsın.",
            "Elektrokimya: Redoks ve Pil.",
            "Karbon, dört bağ yapabilen ve zincir/halka oluşturabilen elementtir. Hidrokarbonlar: alkanlar (dolu bağ, CₙH₂ₙ₊₂), alkenler (çift bağ, CₙH₂ₙ), alkinler (üçlü bağ, CₙH₂ₙ₋₂). İsimlendirme: en uzun zincir numaralanır, yan grupların konumu en küçük sayıdan yazılır.\\n\\nFonksiyonel gruplar: alkol (-OH), aldehit (-CHO), keton (>C=O), karboksilik asit (-COOH), eter (C-O-C), ester (-COO-). Her grup kendine özgü tepkimeler verir: alkol oksidasyonu aldehide, aldehit karboksilik asite.\\n\\nZararlı/organik kirleticiler, çözücü kullanımı ve doğada parçalanma süreleri çevre kimyasının konusudur. Polimerler ve organik sentez, günlük hayatta ilaç, plastik ve gıda katkı maddeleri olarak yer alır.\n\nKarbon kimyasında alkanlar tekli bağ taşır ve doymuş, alkenler çiftli bağ taşır, alkler üçlü bağ taşır. Fonksiyonel grup, molekülün kimyasal karakterini belirler: -OH alkol, -CHO aldehit, -COOH karboksilik asit grubudur. Alkoller yükseltgenerek önce aldehit, sonra karboksilik asite dönüşür.",
            "Örnek 1: Etanol (C₂H₅OH) aldehit (etanal), sonra asetik asite oksitlenir.\\nÖrnek 2: Etil asetat, ester kokusudur (meyve).\\nÖrnek 3: Alkende çift bağ, addition tepkimelerine olanak tanır.",
            "• Alkanlarda doymuş, alkenlerde doymamış bağ vardır.\\n• Fonksiyonel grup, maddenin kimyasal karakterini belirler.\\n• Numaralandırmada en küçük sayı kuralı uygulanır.\n• Fonksiyonel grup molekülün sınıfını belirler; alkol aldehite, aldehit aside yükseltgenir.",
            "• Alkol ile aldehidi karıştırmak.\\n• Alkane-alken formüllerini karıştırmak.",
            "Alkolün oksidasyonu ilk aşamada hangi grubu oluşturur?", 7, 25,
            ["ogm-yks", "eba"],
            [
                Q("Alkanların genel formülü nedir?", "CₙH₂ₙ", "CₙH₂ₙ₊₂", "CₙH₂ₙ₋₂", "CₙHₙ", "B", "Dolu bağ içerir: CnH2n+2."),
                Q("Bir maddede -OH grubu varsa hangi sınıf olur?", "Aldehit", "Alkol", "Ester", "Eter", "B", "Hidroksil grubu alkolü tanımlar."),
                Q("Alkende bulunan bağ türü nedir?", "Tekli", "Çift", "Üçlü", "Aromatik (yalnız)", "B", "Alkenlerde karbon-karbon çift bağı vardır."),
                Q("CH₃CH₂OH maddesi hangi sınıfın örneğidir?", "Alkan", "Alken", "Alkol", "Eter", "C", "-OH fonksiyonel grubu bulunduğundan bu madde bir alkoldür (etanol).")
            ],
            [
                E("Alkan, alken ve alkinin bağ farkını yazınız.", "Bağ türü.", "Alkan tekli, alken çift, alkin üçlü bağ içerir.", "Doygunluk bu bağlarla artar."),
                E("Aldehit ile karboksilik asit arasındaki ilişkiyi açıklayınız.", "Oksidasyon kademesi.", "Aldehit, oksidasyonla karboksilik asite dönüşür (-CHO → -COOH).", "Alkolden aldehide, oradan asite ilerlenir."),
                E("Etanalden (aldehit) etanoik asit oluşumunu yükseltgenme olarak açıklayınız.", "Elektron veya oksijen değişimini anlat.", "Aldehit, aside yükseltgenir.", "-CHO grubu -COOH grubuna dönüşür; bu süreçte aldehit yükseltgenerek karboksilik asit oluşur.")
            ]),

        Topic("ayt-kim-08", "ayt-kimya", "Polimerler ve Günlük Hayatta Kimya",
            "Polimerleşme, sentetik-doğal polimerler, gıda katkıları ve çevre etkileri.",
            "Polimer türlerini ayırır, kimyasal ürünlerin günlük hayattaki rolünü değerlendirirsin.",
            "Karbon Kimyasına Giriş.",
            "Polimerler, monomerlerin tekrarlanmasıyla oluşan büyük moleküllerdir. Addition polimerizasyonunda çift bağ açılır (etilen → polietilen); kondensasyonda yan ürün çıkar (nylon, polyester). Sentetik polimerler: plastik, kauçuk, naylon; doğal polimerler: selüloz, protein, DNA.\\n\\nGünlük hayatta kimya: gıda katkı maddeleri (koruyucu, renk verici, kabartıcı), temizlik ürünleri (yüzey aktif maddeler), ilaçlar (aktif madde + yardımcı madde). Etiket okuma, katkı maddelerinin işlevini anlamada temel beceridir.\\n\\nÇevre boyutu: plastikler doğada yüzlerce yıl kalır; geri dönüşüm, biyobozunur malzeme ve azaltma-stratejisi önemlidir. Bilinçli kullanım, hem sağlığı hem çevreyi korur.\n\nPolimerler büyük moleküllerdir ve doğada veya sentetik olarak oluşabilir. Addition polimerizasyonunda çift bağ açılır ve monomerler birleşir, yan ürün çıkmaz; kondensasyonda ise yan ürün olarak su gibi küçük bir molekül açığa çıkar. Plastiğin temel çevre sorunu, doğada yüzlerce yılda parçalanmamasıdır.",
            "Örnek 1: PET şişe, tereftalik asit + etilen glikol kondensasyonuyla oluşur.\\nÖrnek 2: Ksantan gamı, gıda kıvamlaştırıcısıdır.\\nÖrnek 3: Geri dönüşüm, ham madde tüketimini ve atığı azaltır.",
            "• Polimer = tekrar eden monomer birimleri.\\n• Addition ile kondensasyon polimerizasyonu farkı, yan ürün çıkıp çıkmamasıdır.\\n• Doğada kalma süresi, atık yönetiminin merkezindedir.\n• Additionda yan ürün yoktur, kondensasyonda su gibi küçük molekül açığa çıkar.",
            "• Doğal polimer ile sentetiği karıştırmak.\\n• Geri dönüşümü yok etme sanmak.",
            "Aşağıdakilerden hangisi doğal polimerdir?", 8, 25,
            ["ogm-yks", "eba"],
            [
                Q("Aşağıdakilerden hangisi sentetik polimer örneğidir?", "Selüloz", "Protein", "Polietilen", "DNA", "C", "Polietilen, petrokimyasal kaynaklı sentetik bir polimerdir."),
                Q("Kondensasyon polimerizasyonunun özelliği nedir?", "Yan ürün çıkar", "Çift bağ açılır", "Yan ürün çıkmaz", "Sadece ısıtılır", "A", "Su gibi küçük bir molekül açığa çıkar."),
                Q("Plastiğin çevre için temel sorunu nedir?", "Hızlı parçalanması", "Doğada uzun süre kalması", "Geri dönüştürülmemesi hiç", "Suda çözünmesi", "B", "Yüzlerce yıl kalır; azaltma-geri dönüşüm gerekir."),
                Q("Kondensasyon polimerizasyonunu ayırt eden özellik nedir?", "Çift bağ açılması", "Yan ürün olarak küçük bir molekül çıkması", "Yalnız ısı verilmesi", "Tek monomer kullanılması", "B", "Kondensasyonda monomerler birleşirken su gibi küçük bir molekül yan ürün olarak ayrılır.")
            ],
            [
                E("Addition ile kondensasyon polimerizasyonunu ayırınız.", "Yan ürün.", "Additionda çift bağ açılır, yan ürün yok; kondensasyonda yan ürün (su) çıkar.", "Nylon kondensasyon, polietilen addition örneğidir."),
                E("Gıda etiketinde bir katkı maddesinin işlevini nasıl anlarsınız?", "Etiket okuma.", "Koruyucu, renk verici, kabartıcı gibi gruplandırmalar işlevi açıklar.", "Bilinçli tüketim için etiket okunmalıdır."),
                E("Polietilenin addition polimerizasyonuyla oluşumunu kısaca yazınız.", "Etene birleşimini anlat.", "Çift bağ açılır, zincir büyür.", "Etendeki C=C çift bağ açılır ve çok sayıda eten birbirine eklenerek -CH₂-CH₂- zinciri oluşur; yan ürün çıkmaz.")
            ]),

        // ---------------- AYT BİYOLOJİ ----------------
        Topic("ayt-biy-01", "ayt-biyoloji", "Hücre Zarı ve Madde Taşınması",
            "Pasif ve aktif taşıma; difüzyon, ozmoz ve pompa mekanizmaları.",
            "Madde taşınma biçimlerini ayırt edersin; enerji gereksinimini açıklarsın.",
            "Hücre yapısı ve zarın bileşenleri.",
            "Hücre zarı seçici geçirgen bir yapıdır. Difüzyon ve ozmoz enerji harcamadan yoğunluk farkıyla gerçekleşir; aktif taşımada ATP harcanır ve maddeler az yoğun ortamdan çok yoğun ortama taşınabilir.\n\nZardaki proteinler taşıma ve iletişimde görev alır.\n\nHücre zarı, fosfolipit çift tabakasından oluşan yarı geçirgen bir yapıdır; zar proteinsi taşıma, alım ve iletişim görevlerini üstlenir (mozaik model). Pasif taşıma enerji harcamaz: difüzyon, ozmoz ve kanal proteinleriyle kolaylaştırılmış difüzyon. Aktif taşıma ATP ile konsantrasyon farkının tersine taşır (Na⁺/K⁺ pompası). Veziküllü taşıma: endositoz (içe alım) ve ekzitoz (dışa atım). Su, ozmoz ile geçirgen kanallardan (aquaporin) geçer; ortamın tonusu hücrenin şeklini belirler.",
            "Örnek: Oksijenin hücre içine difüzyonu pasif taşımadır.\nÖrnek: Sodyum-potasyum pompasının çalışması ATP gerektirir.",
            "• Pasif taşıma enerji harcamaz.\n• Aktif taşıma ATP kullanır.\n• Ozmoz suyun seçici geçişidir.\n• Gradiente ters her taşıma aktiftir ve enerji (ATP) gerektirir.",
            "• Pasif ve aktif taşımayı karıştırmak.\n• Ozmozu yalnızca suda düşünmek.\n• Zar proteinlerini ihmal etmek.",
            "Aktif taşımada neden ATP harcandığını açıklayınız.", 1, 25,
            ["ogm-yks", "khan-tr", "eba"],
            [
                Q("Difüzyon için hangisi doğrudur?", "Enerji harcanmaz", "ATP gereklidir", "Her zaman aktif taşımadır", "Zar proteinsiz çalışır", "A", "Difüzyon yoğunluk farkıyla kendiliğinden gerçekleşir."),
                Q("Aktif taşımada doğrudan harcanan enerji hangisidir?", "ATP", "Isı", "Işık", "Basınç", "A", "Aktif taşıma ATP enerjisiyle çalışır."),
                Q("Na⁺/K⁺ pompasının özelliği nedir?", "Enerjisiz difüzyon", "ATP kullanarak gradiente ters taşıma", "Yalnızca su geçirir", "Vezikül oluşturur", "B", "İyonlar konsantrasyon farkının tersine enerjiyle taşınır.")
            ],
            [
                E("Difüzyon ile aktif taşıma arasındaki temel farkı yazınız.", "Enerji gereksinimini düşünün.", "Aktif taşımada ATP harcanır.", "Difüzyon enerji harcamadan, aktif taşıma ATP harcayarak gerçekleşir."),
                E("Hipertonik bir çözeltinin hücreye etkisini ozmozle açıklayınız.", "Su yönü.", "Hipertonik ortamda su hücreden dışarı çıkar; hücre çöker (plazmoliz).", "Su, az yoğundan çok yoğuna doğru geçer.")
            ]),

        Topic("ayt-biy-02", "ayt-biyoloji", "Protein Sentezi",
            "Transkripsiyon ve translasyon; DNA, RNA ve ribozom ilişkisi.",
            "Protein sentezinin aşamalarını sıralarsın; nükleik asit rollerini açıklarsın.",
            "Hücre yapısı ve nükleik asitler.",
            "Protein sentezi transkripsiyon ile başlar: DNA'daki bilgi mRNA'ya aktarılır. Translasyonda ribozom, mRNA'daki kodonları okuyarak amino asitleri birleştirir.\n\ntRNA, amino asitleri ribozoma taşır; kodon-antikodon eşleşmesi ile doğru amino asit seçilir.\n\nProtein sentezinde DNA önce mRNAya transkripsiyonla kopyalanır, ardından mRNA ribozomda okunarak translasyon gerçekleşir. Üç nükleotidden oluşan kodonlar, belirli bir amino asidi taşır; transfer RNA ise taşıdığı amino asidi ribozoma getirir. Sentez yönü mRNA üzerinde 5ten 3e doğrudur ve her kodona karşılık bir amino asit gelir.",
            "Örnek: DNA → mRNA transkripsiyondur.\nÖrnek: mRNA → protein translasyonudur.",
            "• Transkripsiyon çekirdekte, translasyon ribozomda gerçekleşir.\n• Kodonlar üçlü nükleotit gruplarıdır.\n• tRNA amino asit taşır.\n• Üç nükleotit bir kodondur; kodon ile anticodon eşleşerek amino asit sırasını belirler.",
            "• Transkripsiyon ve translasyonu karıştırmak.\n• Kodon sayısını tek nükleotit sanmak.\n• tRNA'yı ihmal etmek.",
            "Transkripsiyon ile translasyon arasındaki farkı yazınız.", 2, 25,
            ["ogm-yks", "eba"],
            [
                Q("DNA'dan mRNA sentezi hangi olaydır?", "Transkripsiyon", "Translasyon", "Replikasyon", "Fermantasyon", "A", "DNA bilgisinin mRNA'ya aktarımı transkripsiyondur."),
                Q("Protein sentezinde amino asitleri taşıyan molekül hangisidir?", "tRNA", "mRNA", "DNA", "Ribozom", "A", "tRNA amino asitleri ribozoma taşır."),
                Q("Translasyonda amino asitleri ribozoma taşıyan molekül hangisidir?", "mRNA", "tRNA", "DNA", "rRNA", "B", "Transfer RNA, taşıdığı amino asidi anticodonu ile kodona eşleştirerek ribozoma getirir.")
            ],
            [
                E("Kodon nedir ve ne işe yarar?", "Üçlü nükleotit grubunu düşünün.", "mRNA'daki üçlü şifre birimidir.", "Kodon, ribozomda okunan ve amino asit seçimini belirleyen üçlü nükleotit dizisidir."),
                E("Transkripsiyon ile translasyonu mekân ve ürün açısından ayırınız.", "Çekirdek ve ribozomu düşün.", "Transkripsiyonda mRNA, translasyonda protein oluşur.", "Transkripsiyon çekirdekte mRNA sentezler; translasyon sitoplazmada ribozomda bu mRNA okunarak protein yapılır.")
            ]),

        Topic("ayt-biy-03", "ayt-biyoloji", "Kalıtımın Temelleri",
            "Gen, alel, dominant ve resesif; basit çaprazlamalar.",
            "Dominant ve resesif alelleri ayırt edersin; basit kalıtım oranlarını hesaplarsın.",
            "Hücre bölünmesi ve DNA yapısı.",
            "Kalıtım, karakterlerin genlerle nesilden nesile aktarılmasıdır. Dominant alel fenotipte baskın çıkar; resesif alelin etkisi ancak homozigot hâlinde görülür.\n\nBasit monohibrit çaprazlamada genotip ve fenotip oranları Punnett karesiyle bulunur.\n\nÇaprazlamalarda allellerin ayrılması bağımsız gerçekleşir: Aa × Aa çaprazlamasında döller AA, Aa, Aa ve aa olur. Fenotip oranı 3:1, genotip oranı 1:2:1dir. Resesif fenotip yalnızca homozigot resesif (aa) bireylerde ortaya çıkar; taşıyıcı heterozigotlar resesif özellik göstermez.",
            "Örnek: Aa × Aa çaprazlamasında 1/4 aa (resesif fenotip) beklenir.\nÖrnek: AA ve aa bireylerin çaprazında tüm döller Aa'dır.",
            "• Dominant alel her zaman görülür.\n• Resesif özellik homozigotta görünür.\n• Genotip ile fenotipi karıştırmamak gerekir.\n• Heterozigot × heterozigot çaprazlamasında fenotip 3:1, genotip 1:2:1 oranıdır.",
            "• Dominant ve resesifi karıştırmak.\n• Fenotip oranını genotip sanmak.\n• Çaprazlamayı eksik yapmak.",
            "Aa × aa çaprazlamasında resesif fenotip oranı nedir?", 3, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Aa × Aa çaprazlamasında resesif fenotip oranı nedir?", "1/4", "1/2", "3/4", "0", "A", "Yalnızca aa genotipi resesif fenotip verir: 1/4."),
                Q("AA ile aa çaprazlamasının tüm dölleri için ne doğrudur?", "Hepsi Aa'dır", "Hepsi AA'dır", "Hepsi aa'dır", "Yarı Aa yarı aa", "A", "Her döle bir A ve bir a aleli geçer."),
                Q("Aa × Aa çaprazlamasında heterozigot döl oranı kaçtır?", "1/4", "1/2", "3/4", "1", "B", "Döller AA, Aa, Aa, aadır; heterozigot (Aa) oranı 2/4 = 1/2 olur.")
            ],
            [
                E("Aa × aa çaprazlamasında genotip oranlarını yazınız.", "Punnett karesi çizin.", "1/2 Aa, 1/2 aa", "Olasılıklar: Aa ve aa eşit orandadır."),
                E("AA × aa çaprazlamasında tüm döllerin genotipini ve fenotipini yazınız.", "Tek alellik çaprazlamada tüm döller aynıdır.", "Genotip Aa, fenotip baskın.", "Baskın homozigot ile resesif homozigotun tüm dölleri heterozigottur (Aa); fenotipi baskın özellik gösterir.")
            ]),

        Topic("ayt-biy-04", "ayt-biyoloji", "Sinir Sistemi ve Duyu Organları",
            "Nöron yapısı, sinaps, refleks ve duyu organlarının algı mekanizması.",
            "Sinaps ve refleks kavramlarını açıklar, duyu organlarının işleyişini tanırsın.",
            "Kalıtımın Temelleri.",
            "Sinir sistemi, uyaranları elektrik sinyalleriyle iletir. Duyusal nöron bilgiyi merkeze taşır, motor nöron komutu kaslara iletir; aralarda bağlantı sinapslarla sağlanır. Sinapsta iletim kimyasaldır: kesecikten nörotransmitter salınır, karşı membran depolarize olur.\\n\\nRefleks kemik iliğiyle yapılan istemsiz, hızlı yanıttır (uyaran → duyusal nöron → motor nöron → kas). Bilişsel süreçler (bellek, öğrenme) beyin korteksinde gerçekleşir; korteks hasarı farklı yetenekleri etkiler.\\n\\nDuyu organları: gözde ışık retinadaki çubuk-koni hücreleriyle algılanır; kulakta ses dalgası kulak zarını titreştirir, işitme kıllarına iletilir; dilde tat, burunda koku reseptörleri yer alır. Algı, sinyalin beyinde yorumlanmasıdır.\n\nSinapsta sinir ucundan salınan nörotransmitterler, boşluğu geçerek karşı hücrenin reseptörlerine bağlanır ve sinyal iletilir. Duyusal nöron algıyı merkeze, motor nöron komutu kas veya bezlere taşır. Reflekslerde sinyal omurgada reaksiyon merkezini kullanır; bu yüzden uyarı merkeze ulaşmadan yanıt verilir ve süre kısalır.",
            "Örnek 1: Diz kapağı refleksi sıradan bir istemli yanıttır.\\nÖrnek 2: Nörotransmitter, sinaps boşluğuna salınır.\\nÖrnek 3: Görme, ışığın kimyasal sinyale dönüştürülmesidir.",
            "• İletim nöron içinde elektrik, sinapsta kimyasaldır.\\n• Refleks, merkezi sinir sistemi beklenmeden gerçekleşir.\\n• Duyu, reseptör + beyin yorumu bütünüdür.\n• Sinapsta sinyal kimyasal iletilir; refleks omurgada gerçekleştiği için hızlıdır.",
            "• Refleksi istemli sanmak.\\n• Sinapsta elektrik iletim olduğunu düşünmek.",
            "Sinaps boşluğunda iletimi sağlayan madde nedir?", 4, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Sinaps boşluğunda sinyal nasıl iletilir?", "Elektrik akımıyla", "Nörotransmitter maddelerle", "Kan dolaşımıyla", "Doğrudan basınçla", "B", "Kesecikten salınan kimyasal, karşı membranı uyarır."),
                Q("Refleksin temel özelliği nedir?", "İstemsiz ve hızlı olması", "Yavaş olması", "Bellekle olması", "Kortekse bağlı olması", "A", "Refleks, omurilik üzerinden hızlı yanıt verir."),
                Q("Gözde ışığı algılayan hücreler hangileridir?", "Keratina hücreleri", "Çubuk ve koni hücreleri", "Tat tomurcukları", "İşitme kılları", "B", "Retinadaki çubuk-koni hücreleri ışığı algılar."),
                Q("Reflekslerin hızlı olmasının nedeni nedir?", "Beyne gitmeden omurgada yanıt verilmesi", "Uyarıların çok güçlü olması", "Sinaps sayısının artması", "Nörotransmitter miktarının azalması", "A", "Refleks yayında reaksiyon merkezi omurgada olduğundan sinyal beynin onayını beklemez, yanıt hızlanır.")
            ],
            [
                E("Duyusal, entegre ve motor nöronların görevlerini ayırınız.", "Sinyal yolu.", "Duyusal: algı → merkez; entegrasyon: yorum; motor: komut → kas.", "Yol tek yönlüdür."),
                E("Refleksin hayati önemindeki avantajı nedir?", "Hız.", "Tehlike anında beyin işlemi beklemeden kas hareketi başlar.", "Koruyucu bir yanıttır."),
                E("Duyusal ve motor nöronların yönünü sinaps açısından açıklayınız.", "Uyarı giriş ve çıkışını anlat.", "Duyusal merkeze, motor efektöre taşır.", "Duyusal nöron uyarıyı merkeze (dorsal kök ganglionu üzerinden), motor nöron ise komutu merkezden efektör organa iletir.")
            ]),

        Topic("ayt-biy-05", "ayt-biyoloji", "Endokrin Sistem ve Homeostaz",
            "Hormonlar, bezler, geri besleme mekanizmaları ve iç denge.",
            "Hormonların işleyişini ve homeostazdaki rollerini açıklarsın.",
            "Sinir Sistemi ve Duyu Organları.",
            "Endokrin sistem, hormonları kana salan bezlerden oluşur; iletim kimyasal ve yavaş, etkisi kalıcıdır. Hipotalamus, hipofiz, tiroid, adrenal, pankreas ve gonadlar başlıca bezlerdir. Hipofiz, ana bez olarak diğer bezleri yönetir.\\n\\nGeri besleme (feedback): ürün miktarı fazlaysa üretim durdurulur (negatif geri besleme = denge korur). Örneğin kandaki glikoz artınca pankreas insülin salgılar, glikoz hücrelere girince insülin düşer. Tiroksin, sıcaklık düzenlemesinde negatif geri beslemeyle çalışır.\\n\\nHomeostaz, iç ortamın sabit tutulmasıdır: sıcaklık, glikoz, su-tuz dengesi. Bozulması hastalık belirtisidir (diyabet = insülin eksikliği).\n\nEndokrin bezler hormonu doğrudan kana salgılar; hormonlar hedef hücrelerde reseptörlere bağlanarak etki gösterir. Negatif geri besleme, sapmanın giderilmesine çalışır: örneğin kan şekeri yükseldiğinde insülin salınır, düşünce düşer. Positif geri besleme ise süreci hızlandırır ve doğum sancıları buna örnektir.",
            "Örnek 1: Açlıkta glukagon glikozu artırır, toklukta insülin azaltır.\\nÖrnek 2: Aşırı terleme, ısı dengesinin örneğidir.\\nÖrnek 3: Adrenalin, tehlike anında kalp atışını hızlandırır.",
            "• Hormonlar kana salınır, sinir sinyali gibi hızlı değildir.\\n• Negatif geri besleme dengeyi korur.\\n• Homeostaz, iç ortamın sabitliğidir.\n• Negatif geri besleme sapmayı normale döndürür; hormonlar kana salınarak hedefe ulaşır.",
            "• Hormon ile nörotransmitteri karıştırmak.\\n• Pozitif geri beslemeyi denge sanmak.",
            "Kan şekeri yükseldiğinde insülin salınması hangi mekanizmanın örneğidir?", 5, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Aşağıdakilerden hangisi endokrin bezlerden biridir?", "Tükürük bezi", "Tiroid", "Karaciğer", "Ter bezi", "B", "Tiroid, hormon salgılayan endokrin bezdir."),
                Q("Negatif geri beslemenin işlevi nedir?", "Sürekli arttırmak", "Dengeyi korumak", "Sistemi kapatmak", "Hormonu yok etmek", "B", "Fazla ürün, üretimi frenler; denge korunur."),
                Q("İnsülin hangi durumda salgılanır?", "Kan şekeri düştüğünde", "Kan şekeri yükseldiğinde", "Açlıkta", "Uykuda", "B", "İnsülin, glikozun hücrelere girişini sağlar."),
                Q("Doğum sancılarının güçlenmesi hangi geri besleme mekanizmasına örnektir?", "Negatif", "Pozitif", "Geri besleme yok", "Karma", "B", "Oksitosin salınımı sancıları güçlendirir, güçlenen sancı daha çok oksitosin salgılatır; bu pozitif geri beslemedir.")
            ],
            [
                E("Homeostaz kavramını örneklerle açıklayınız.", "İç denge.", "Vücut sıcaklığı, glikoz ve su-tuz dengesinin sabit tutulması.", "Bozulması hastalık habercisidir."),
                E("Sinir sistemi ile endokrin sistemi karşılaştırınız.", "İletim türü.", "Sinir: hızlı, elektrik+kimyasal, kısa süreli; endokrin: yavaş, kimyasal, kalıcı.", "İkisi birlikte düzeni sağlar."),
                E("Kan şekeri düzenlenmesinde insülin ve glukagonun rollerini negatif geri beslemeyle açıklayınız.", "İki hormonun ters etkisini anlat.", "İnsülin düşürür, glukagon yükseltir.", "Kan şekeri yükselince insülin salınır ve düşer; düşünce glukagon salınır ve yükselir; ikisi de sapmayı normale döndürür.")
            ]),

        Topic("ayt-biy-06", "ayt-biyoloji", "Üreme, Büyüme ve Gelişim",
            "Eşeyli üreme, döllenme, embriyonik bölünmeler ve gelişim evreleri.",
            "Üreme olaylarını ve gelişim basamaklarını sıralarsın.",
            "Endokrin Sistem ve Homeostaz.",
            "Eşeyli üreme, gametlerin birleşmesiyle çeşitlilik üretir: dişi ve erkek gametler (yumurta-sperm) döllenir, zigot oluşur. Döllenme, tüplerde gerçekleşir; zigot bölünmelerle (segmentasyon) morula, blastula, gastrula evrelerini izler.\\n\\nGelişim, genetik program ile çevrenin etkileşimidir: aynı genom farklı hücre tiplerinefarklılaşma (diferansiyasyon) ile ulaşır. İmplantasyon, plasenta ve organ oluşumu sırasıyla gerçekleşir.\\n\\nBitkilerde eşeysiz üreme (çoğalma) ve tohum oluşumu; hayvanlarda tomurcuklanma, rejenerasyon örnekleri vardır. Üreme stratejileri, türün çevreye uyumunu yansıtır.\n\nDöllenmede yumurta ve sperm birleşerek zigot oluşur; zigot bölünerek morula, ardından blastula evresine geçer. Blastula, içi boş bir hücre topudur ve trofoderm ile iç hücre kütlesi ayrılır. Eşeyli üreme, kalıtsal çeşitlilik yarattığı için popülasyonun uyum gücünü artırır.",
            "Örnek 1: Blastula, içi boş hücre kütlesidir (blastosist).\\nÖrnek 2: Döllenme ile cinsiyet belirlenir (X veya Y sperm).\\nÖrnek 3: Bitkilerde tohum, tohum taslağının olgunlaşmasıdır.",
            "• Döllenme sonucu diploid zigot oluşur.\\n• Bölünmeler, hücre sayısı artarken hacim artmaz.\\n• Gelişim, diferansiyasyonla sonuçlanır.\n• Zigot → morula → blastula sıralanır; eşeyli üreme varyasyonu artırır.",
            "• Morula ile blastulayı karıştırmak.\\n• Bölünmede hücrenin büyüdüğünü sanmak.",
            "Zigotun ilk bölünmeleriyle oluşan evre sırası nedir?", 6, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Döllenme sonucunda oluşan hücre nedir?", "Gamet", "Zigot", "Blastula", "Gametopfit", "B", "İki haploit gamet birleşir → diploid zigot."),
                Q("Blastula evresinin özelliği nedir?", "İçi boş hücre kütlesi", "Katı hücre topu", "Organların oluşması", "Göç başlangıcı", "A", "Blastosit, iç boşluk (blastosol) taşır."),
                Q("Aşağıdakilerden hangisi eşeysiz üreme örneğidir?", "Döllenme", "Tomurcuklanma", "Yumurta döllenmesi", "Sperm birleşimi", "B", "Tomurcuklanma, tek bireyden yeni birey üretir."),
                Q("Blastula evresinin ayırt edici özelliği nedir?", "Tek hücreli olması", "İçi boş bir hücre topu olması", "Hücrelerin farklılaşmaya başlaması", "Zar oluşması", "B", "Blastula, merkezde sıvı dolu bir bölme (blastosel) bulunan içi boş küre biçimindedir.")
            ],
            [
                E("Morula ve blastula arasındaki farkı yazınız.", "Yapı.", "Morula katı hücre topudur; blastula içi boş kütledir (blastosit).", "Ardından gastrula gelir."),
                E("Eşeyli üremenin kalıtsal avantajını yazınız.", "Çeşitlilik.", "Gametlerin birleşmesi yeni kombinasyonlar üretir.", "Çevre değişimlerine uyum sağlar."),
                E("Morula ile blastula arasındaki yapısal farkı yazınız.", "Doluluk ve boşluk durumunu karşılaştır.", "Morula katı hücre topudur, blastula içi boştur.", "Morula sıkışık hücrelerden oluşan katı bir top iken blastulada hücreler dış tabana yerleşir ve ortada sıvı dolu boşluk oluşur.")
            ]),

        Topic("ayt-biy-07", "ayt-biyoloji", "Popülasyon Biyolojisi ve Evrim",
            "Popülasyon dinamikleri, doğal seçilim, varyasyon ve evrim kanıtları.",
            "Seçilim türlerini ayırt eder, evrimi verilerle açıklarsın.",
            "Üreme, Büyüme ve Gelişim.",
            "Popülasyon, aynı tür bireylerin bulunduğu alandır; gen havuzu, evrimin gerçekleştiği düzeydir. Büyüme eğrisi, kaynaklar sınırına dayanınca yavaşlar (S eğrisi); rekabet, predasyon ve hastalık popülasyonu sınırlar.\\n\\nDoğal seçilim, varyasyon + kalıtım + seçici baskı ile gerçekleşir. Türler: pozitif (avantajlı özellik yayılır), negatif (zararlı ayıklanır), daimi (varyasyon korunur). Uyum (adaptasyon), ortamla uyumlu özelliğin yaygınlaşmasıdır.\\n\\nEvrim kanıtları: fosiller (geçiş formları), karşılaştırmalı anatomi (homolog organlar), embriyoloji, dağılış ve DNA benzerlikleri. Coğrafi ayrışma (allopatrik speciation), yeni tür oluşumunun başlıca yoludur.\n\nDoğal seçilim, ortam koşullarına en iyi uyum sağlayan bireylerin daha çok üremesidir. Negatif seçilim zararlı özellikleri azaltırken, pozitif seçilim yeni bir özelliği yaygınlaştırır. Homolog organlar, farklı işlevler görseler de benzer yapı iskeletini paylaştıkları için ortak ataya işaret eden evrim kanıtıdır.",
            "Örnek 1: Antibiyotik direnci, negatif seçilim ve daimi seçilim örneğidir.\\nÖrnek 2: Gepardın hızı, av-avcı seçilimidir.\\nÖrnek 3: İnsan-şempanze DNA'sı büyük benzerlik taşır.",
            "• Seçilim, bireyler üzerinde değil popülasyon düzeyinde sonuç verir.\\n• Varyasyon, seçilimin ham maddesidir.\\n• Adaptasyon, kalıtsal ve avantajlıdır.\n• Doğal seçilim uyumu artırır; homolog organlar ortak atayı gösterir.",
            "• Seçilimi bireyin kazanımı sanmak.\\n• Varyasyonsuz seçilim olduğunu düşünmek.",
            "Doğal seçilimin gerçekleşmesi için ilk koşul nedir?", 7, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("Doğal seçilimin temel girdisi nedir?", "Varyasyon", "Mutasyon her zaman", "Tek birey", "Fosil", "A", "Farklı özellikler olmadan seçilecek varyasyon yoktur."),
                Q("Zararlı özelliklerin elenmesine ne denir?", "Pozitif seçilim", "Negatif seçilim", "Daimi seçilim", "Yapay seçilim", "B", "Dezavantajlı bireylerin ayrılmasıdır."),
                Q("Evrimin en güçlü kanıtlarından biri hangisidir?", "Fosiller", "Güneş", "Mevsim", "Yağış", "A", "Fosiller, geçiş formlarını ve zamanı gösterir."),
                Q("Göz ve kanat gibi farklı işlevli organların ortak yapı iskeleti paylaşması neyi gösterir?", "Ortak atayı", "Aynı işlevi", "Yok oluşu", "Mutasyonu", "A", "Homolog organlar farklı işlevlere uyum sağlamış olsalar da embriyonik kökenleri ortaktır; bu ortak ataya kanıttır.")
            ],
            [
                E("Pozitif ile negatif seçilimi birer örnekle ayırınız.", "Yön.", "Pozitif: avantajlı özellik yayılır (gepardın hızı); negatif: zararlı ayıklanır (kamufle olamayan tür).", "İkisi de popülasyonu şekillendirir."),
                E("Homolog organların evrim kanıtı olduğunu nasıl savunursunuz?", "Ortak atı.", "Yapı benzer, işlev farklıysa ortak atadan türediği anlatılır (insan kolu-yarasa kanadı).", "Farklı işlev, aynı iskelet düzenidir."),
                E("Pozitif ile negatif seçilimi birer örnek ayırınız.", "Özelliklerin artıp azalmasına bak.", "Pozitif faydalıyı artırır, negatif zararlıyı azaltır.", "Pozitif seçilimde faydalı özellik yaygınlaşır (uzun boyunlu zürafa); negatif seçimde zararlı özellik elenir (kısa boyunluların azalması).")
            ]),

        Topic("ayt-biy-08", "ayt-biyoloji", "Canlılarda Enerji Dönüşümleri",
            "ATP, fotosentez ve solunumun detaylı enerji bilançosu, metabolizma.",
            "Enerji dönüşümlerini ATP üzerinden kavrar, denklemleri yorumlarsın.",
            "Popülasyon Biyolojisi ve Evrim.",
            "Canlılar enerjiyi ATP biçiminde taşır: adenosin trifosfat, fosfat bağlarında saklı kimyasal enerjidir. Hidrolizle ATP → ADP + Pᵢ + enerji açığa çıkar; hücre tüm işlerini bu enerjiyle yürütür.\\n\\nFotosentez, ışık enerjisini glikoza bağlar: ışığa bağlı reaksiyonlarda O₂ ve ATP, Calvin döngüsünde glikoz oluşur. Solunum, glikozun oksijenle parçalanmasıdır: glikoliz (sitoplazma), Krebs döngüsü ve elektron taşıma zinciri (mitokondri) ile ~36-38 ATP üretilir.\\n\\nMetabolizma, tüm tepkimelerin bütünüdür: anabolizma (küçük → büyük, enerji ister), katabolizma (büyük → küçük, enerji verir). Enerji dönüşümünde verimlilik, ısı kaybıyla sınırlıdır; ilk yasaya göre enerji yoktan var olmaz.\n\nHücre solunumunda glikoliz sitoplazmada, Krebs döngüsü ve elektron taşıma sistemi mitokondride gerçekleşir. ATP, hücrenin evrensel enerji para birimidir ve hidrolizle ADP + fosfat olarak enerji serbestleştirir. Anabolizma, küçük moleküllerin enerji harcanarak büyük moleküllere dönüştürülmesidir; katabolizmanın tersidir.",
            "Örnek 1: Glikoz +6O₂ → 6CO₂ + 6H₂O + enerji (~36 ATP).\\nÖrnek 2: Fotosentezde girdi CO₂ + H₂O, ürün glikoz + O₂.\\nÖrnek 3: ATP-ADP döngüsü, hücrenin enerji para birimidir.",
            "• ATP, enerji taşır ama depo değildir (hızlı döner).\\n• Solunumda glikoz tam olarak oksitlenir.\\n• Enerji dönüşümlerinde verim %100 değildir.\n• Glikoliz sitoplazmada, Krebs ve ETS mitokondridedir; ATP hidrolize edilerek kullanılır.",
            "• ATP'yi depo sanmak.\\n• Anabolizma ile katabolizmayı karıştırmak.",
            "Solunumun ana ürünlerinden biri olan ATP ne işe yarar?", 8, 25,
            ["ogm-yks", "khan-tr"],
            [
                Q("ATP'nin hücredeki görevi nedir?", "Depo maddesi olmak", "Enerji taşıyıcısı olmak", "Yapı taşıyıcısı olmak", "Enzim olmak", "B", "Hidrolizle enerjiyi işe çevirir."),
                Q("Glikoliz nerede gerçekleşir?", "Mitozide", "Sitoplazmada", "Çekirdekte", "Çekirdekçikte", "B", "İlk basamak sitoplazmada, oksijensizdir."),
                Q("Anabolizma için hangisi doğrudur?", "Enerji harcar, sentez yapar", "Enerji verir, parçalar", "Sabit kalır", "Yalnızca fotosentezdir", "A", "Küçük birimlerden büyük molekül kurulur."),
                Q("Elektron taşıma sistemi nerede gerçekleşir?", "Sitoplazmada", "Çekirdekta", "Mitokondrinin iç zarında", "Ribozomda", "C", "Elektron taşıma sistemi ve ATP sentazi mitokondrinin iç zarında (krista) yer alır.")
            ],
            [
                E("ATP-ADP döngüsünü açıklayınız.", "Enerji döngüsü.", "ATP hidrolizle ADP + enerji verir; enerjiyle ADP tekrar ATP'ye yüklenir.", "Hücrenin enerji para birimidir."),
                E("Fotosentez ile solunumu girdi-çıktı açısından karşılaştırınız.", "Ters süreç.", "Fotosentez: CO₂ + H₂O + ışık → glikoz + O₂; solunum: glikoz + O₂ → CO₂ + H₂O + ATP.", "Enerji akışı tek yönlüdür: ışık → kimyasal → iş."),
                E("Fotosentez ile aerobik solunumu girdi ve çıktı açısından karşılaştırınız.", "Gaz değişimini karşılaştır.", "Fotosentez CO₂ alır O₂ verir, solunum tersidir.", "Fotosentez karbondioksit ve suyu organik maddeye çevirerek oksijen verir; solunum organik maddeyi parçalayarak CO₂ ve su verir.")
            ]),

        // ---------------- AYT EDEBİYAT ----------------
        Topic("ayt-edeb-01", "ayt-edebiyat", "Şiir İnceleme: Ölçü ve Uyak",
            "Hece ve aruz ölçüsü, kafiye ve redif; şiir çözümleme.",
            "Şiirdeki ölçü ve uyak unsurlarını bulursun.",
            "Temel edebiyat terimleri.",
            "Şiir incelemede hece sayısı, kafiye ve redif temel unsurlardır. Hece ölçüsü dizelerdeki hece sayısına, aruz ise hece kalıplarına dayanır.\n\nKafiye, dizelerin sonundaki ses benzerliğidir; redif ise aynı görevli ek veya kelimelerin tekrarıdır.\n\nÖlçü, dizedeki hece düzenidir; Türk şiirinde hece ölçüsü esastır ve sekiz heceli kalıp yaygındır. Vezin, kalın-ince ve düz-türlü hece kalıplarının dizilişidir (mefûlû mefâ'ilün...). Uyak, dizelerin sonundaki ses benzerliğidir; kafiye düzeni (a, b, c, b...) nazım biriminin ses haritasını verir. Redif, kafiyeden önce tekrarlanan ek veya kelimedir; yarım kafiyede yalnızca ünlüler benzer. Ölçü ve uyak, şiirin ritmini ve ses yapısını kurar.",
            "Örnek: 'geldi-gider' gibi ek tekrarları redif oluşturabilir.\nÖrnek: Dize sonlarındaki '-ar' ses benzerliği kafiyedir.",
            "• Kafiye ses benzerliğidir.\n• Redif aynı görevli tekrarlardır.\n• Hece ölçüsü hece sayısıyla ilişkilidir.\n• Ölçüde hece sayıları dizelerde eşit olmalı; uyak, anlam değil ses benzerliğidir.",
            "• Kafiye ve redifi karıştırmak.\n• Hece sayısını sözcük sayısı sanmak.\n• Aruz ve heceyi birbirine karıştırmak.",
            "Kafiye ile redif arasındaki farkı örnekle açıklayınız.", 1, 20,
            ["ogm-yks", "eba"],
            [
                Q("Dize sonlarındaki aynı görevli eklerin tekrarı hangi unsurdur?", "Redif", "Kafiye", "Ölçü", "Nazım", "A", "Aynı görevli ek/kelime tekrarı rediftir."),
                Q("Hece ölçüsünde temel alınan hangisidir?", "Dizedeki hece sayısı", "Sözcük sayısı", "Harf sayısı", "Sayfa düzeni", "A", "Hece ölçüsü hece sayısına dayanır."),
                Q("Kafiye ile redifin farkı nedir?", "Kafiye dizenin sonunda, redif kafiyeden önce tekrar eder", "İkisi aynıdır", "Redif yalnızca noktalama işaretidir", "Kafiye yalnızca nokta ile olur", "A", "Örnek redif: geldi mi, geldi mi; kafiye ise dize sonu ses benzerliğidir.")
            ],
            [
                E("Bir dizede redif ve kafiyeyi ayrı ayrı gösteriniz.", "Ses benzerliği ve ek tekrarını ayırın.", "Kafiye ses, redif ek/kelime tekrarıdır.", "Dize sonundaki ses benzerliği kafiye; aynı görevli eklerin yinelemesi rediftir."),
                E("a, b, c, b uyak düzenini adıyla açıklayınız.", "Uyak türleri.", "Serbest uyaktır: 1. ve 3. dizeler kafiyeli değil, 2. ve 4. dizeler kafiyelidir.", "Uyak düzeni, nazım biriminin ses haritasıdır.")
            ]),

        Topic("ayt-edeb-02", "ayt-edebiyat", "Roman ve Hikâye Unsurları",
            "Olay örgüsü, kişi, zaman ve mekân; anlatıcı bakış açısı.",
            "Roman/hikâye unsurlarını metinde bulursun; bakış açısını değerlendirirsin.",
            "Temel anlatı kavramları.",
            "Roman ve hikâyede olay örgüsü, kişiler, zaman ve mekân temel unsurlardır. Anlatıcı bakış açısı, olayın kim tarafından ve nasıl aktarıldığını belirler.\n\nBirinci tekil anlatıcı ile üçüncü tekil anlatıcı farklı bilgi sınırlarına sahiptir.\n\nRoman ve hikâyede olay örgüsü giriş, gelişme ve sonuç bölümlerinden oluşur ve çatışma üzerine kurulur. Anlatıcı ile yazar aynı kişi sayılmaz; anlatıcının bilgi sınırı metnin yorumunu belirler. Olayların kronolojik sırayla anlatıldığı gibi, karakterin hatırlayışlarıyla geriye dönülen psikolojik zaman kullanımı da mümkündür.",
            "Örnek: 'Ben' diyen anlatıcı birinci tekil bakıştır.\nÖrnek: 'O' diyen ve her şeyi bilen anlatıcı üçüncü tekil, ilahi bakıştır.",
            "• Olay örgüsü bağlantılı olaylar dizisidir.\n• Bakış açısı anlatıcının bilgi sınırını belirler.\n• Mekân olayların geçtiği yerdir.\n• Olay örgüsü çatışma üzerine kurulur; anlatıcı bilgisi yazarın bilgisiyle karıştırılmamalıdır.",
            "• Bakış açısını yalnızca zamana indirgemek.\n• Olay örgüsünü tek olay sanmak.\n• Anlatıcıyı yazarla karıştırmak.",
            "Bir metinde üçüncü tekil ilahi bakış açısını nasıl tanırsınız?", 2, 20,
            ["ogm-yks", "khan-tr"],
            [
                Q("Anlatıcının 'ben' dediği bakış açısı hangisidir?", "Birinci tekil", "İkinci tekil", "İlahi", "Gözlemci", "A", "'Ben' birinci tekil anlatıcıyı gösterir."),
                Q("Her şeyi bilen ve her yere girebilen anlatıcı hangi bakış açısıdır?", "İlahi (üçüncü tekil)", "Birinci tekil", "Gözlemci", "İkinci tekil", "A", "Her şeyi bilen anlatıcı ilahi bakıştır."),
                Q("Olayların geliş sırasıyla değil, karakterin hatırlayışlarına göre verilmesi hangi zaman anlayışıdır?", "Kronolojik zaman", "Psikolojik zaman", "Doğal zaman", "Takvim zamanı", "B", "Psikolojik zaman, olayların anlatıcının veya karakterin zihnindeki sıraya göre verilmesini ifade eder.")
            ],
            [
                E("Birinci tekil ve ilahi bakış açısının bilgi sınırını karşılaştırınız.", "Anlatıcının bildiği ve görmediği şeyleri düşünün.", "Birinci tekil sınırlı, ilahi her şeyi bilir.", "Birinci tekil yalnızca kendi yaşantısını, ilahi ise her karakterin duygu ve düşüncesini bilir."),
                E("Bir hikâyede çatışmanın giriş ve gelişme bölümlerindeki işlevini yazınız.", "Sorunun ortaya çıkışını düşün.", "Çatışma sorunu ortaya koyar ve hareketi başlatır.", "Girişte durum ve karakter tanıtılır, çatışmayla sorun belirir; gelişme bölümü bu gerilimi adım adım büyütür.")
            ]),

        Topic("ayt-edeb-03", "ayt-edebiyat", "Tiyatro Unsurları",
            "Diyalog, sahne, çatışma ve dekor; tiyatro metninin çözümlenmesi.",
            "Tiyatro metnindeki diyalog ve sahne unsurlarını ayırt edersin.",
            "Temel edebiyat terimleri.",
            "Tiyatro metni diyalog ve monologlarla ilerler; sahne talimatları dekor, kostüm ve hareketi belirler. Çatışma, karakterler arasındaki karşıtlık üzerine kurulur.\n\nTiyatroda olaylar sahnede canlandırılır; metin yalnızca okunacak metin değildir.\n\nTiyatro metninde anlatım diyalog ve monologla yürütülür; sahne talimatları ise eylemi yönlendirir. Dramatik yapıda çatışma sahne sahne yükselir ve perde sonlarında dönüm noktaları yer alır. Trajedi ile komedi, sonuç ve etki bakımından ayrılır: trajedi kahramanın düşüşünü, komedi ise düzeltilmesi gereken bir durumu anlatır.",
            "Örnek: Karakterlerin karşılıklı konuşması diyalogdur.\nÖrnek: 'Sahne: oda, akşam' ibaresi sahne talimatıdır.",
            "• Diyalog karşılıklı konuşmadır.\n• Sahne talimatları sahne düzenini belirler.\n• Çatışma tiyatronun motorudur.\n• Diyalog karakterler arası konuşma, monolog tek karakterin kendi kendine konuşmasıdır.",
            "• Diyalog ve monologu karıştırmak.\n• Sahne talimatını olay örgüsü sanmak.\n• Çatışmayı ihmal etmek.",
            "Diyalog ile monolog arasındaki farkı yazınız.", 3, 20,
            ["ogm-yks", "eba"],
            [
                Q("Karakterlerin karşılıklı konuşması hangi unsurdur?", "Diyalog", "Monolog", "Dekor", "Prolog", "A", "Karşılıklı konuşma diyalogdur."),
                Q("Sahnedeki eşya ve düzeni belirten talimatlar nasıl adlandırılır?", "Sahne talimatları", "Diyalog", "Kafiye", "Redif", "A", "Dekor ve düzen sahne talimatlarında verilir."),
                Q("Sahnedeki tek bir karakterin kendi kendine konuştuğu bölüm hangisidir?", "Diyalog", "Monolog", "Koro", "Talimat", "B", "Monolog, sahnede tek başına olan karakterin düşüncelerini yüksek sesle ifade ettiği bölümdür.")
            ],
            [
                E("Tiyatro metninde çatışmanın rolünü açıklayınız.", "Karakterler arası karşıtlığı düşünün.", "Olayı ve gerilimi taşır.", "Çatışma, karakterler arasındaki karşıtlıkla olayın ilerlemesini ve gerilimi sağlar."),
                E("Tragedya ile komedinin sonuç bakımından iki farkını yazınız.", "Sonucu ve duyguyu karşılaştır.", "Tragededi düşüş, komedi düzeltme verir.", "Tragedyada kahraman büyük bir hatayla yıkıma uğrar ve katharsis oluşur; komedide eksiklikler gülünç biçimde eleştirilip düzeltilir.")
            ]),

        Topic("ayt-edeb-04", "ayt-edebiyat", "Halk Edebiyatı ve İslamiyet Öncesi Türk Edebiyatı",
            "Kutadgu Bilig, Divânu Lugâti't-Türk, koşma-koşuk, deyiş ve ağıt türleri.",
            "İslamiyet öncesi ve halk ürünlerini türü ve eseriyle eşleştirirsin.",
            "Tiyatro Unsurları.",
            "İslamiyet öncesi Türk edebiyatında yazı dili ve destan geleneği vardır; Dede Korkut Hikâyeleri, Oğuz Kağan Destanı başlıca eserlerdir. İslamiyet öncesi Türkçenin yazılı örnekleri: Kutadgu Bilig (Yusuf Has Hâcib), Divânu Lugâti't-Türk (Kaşgarlı Mahmud), Atabetü'l-Hakayık (Edip Ahmet Yükneki), Kötebigü (Ahmed Yesevî).\\n\\nHalk edebiyatı sözlü gelenekte yaşar: koşma (beyit dizisi, hece ölçüsü, kafiye düzeni a-a-b-a), koşuk (destansı, serbest), deyiş (bir dörtlük), ağıt, mani, ninni, semai. Âşık geleneğinde saz eşliğinde söylenir: Pir Sultan Abdal, Karacaoğlan, Dadaloğlu.\\n\\nDivan ve halk edebiyatı, hece ölçüsü vs. aruz, yazılı vs. sözlü, alfabetik vs. hece nazm ayrımıyla karşılaştırılır.\n\nHalk edebiyatı sözlü geleneğe dayanır ve hece ölçüsü kullanır; koşma, mani, destan, koçaklama ve ağıt başlıca türleridir. İslamiyet öncesi Türk edebiyatında ise yazıya geçen ilk büyük eserler Orhun Yazıtları ile Divanü Lugati Türk ve Kutadgu Bilig dir. Bu dönemde destan ve sagu gibi sözlü anlatılar yazısız yaşamıştır.",
            "Örnek 1: Dede Korkut Hikâyeleri, Oğuzların kahramanlıklarını anlatır.\\nÖrnek 2: Koşmada genelde a-a-b-a kafiye düzeni görülür.\\nÖrnek 3: Dadaloğlu, aşık edebiyatının önde gelen isimlerindendir.",
            "• İslamiyet öncesi en bilinen eserler: Dede Korkut, Kutadgu Bilig.\\n• Halk edebiyatı sözlü ve hece ölçülüdür.\\n• Koşma, dörtlüklerle kurulur.\n• Halk edebiyatı hece ölçüsüyle sözlü geleneğe dayanır; Kutadgu Bilig siyasetnâme örneğidir.",
            "• Divan ile halk edebiyatını karıştırmak.\\n• Koşma ile kasideyi aynı sanmak.",
            "Divânu Lugâti't-Türk'ün eser sahibi kimdir?", 4, 20,
            ["ogm-yks", "eba"],
            [
                Q("Kutadgu Bilig'i kim yazmıştır?", "Kaşgarlı Mahmud", "Yusuf Has Hâcib", "Edip Ahmet", "Ali Şir Nevâi", "B", "11. yüzyılda Yusuf Has Hâcib tarafından yazılmıştır."),
                Q("Aşağıdakilerden hangisi halk edebiyatı türlerinden biridir?", "Gazel", "Kaside", "Koşma", "Mesnevi", "C", "Koşma, halk edebiyatının sözlü geleneğinde yaygındır."),
                Q("Dede Korkut Hikâyeleri hangi dönemin ürünüdür?", "İslamiyet öncesi Türk edebiyatı", "Tanzimat", "Cumhuriyet", "Servet-i Fünun", "A", "Oğuzların destansı hikâyeleridir."),
                Q("Orhun Yazıtları hangi dönem Türk edebiyatının yazılı örneğidir?", "İslamiyet öncesi Türk edebiyatı", "Halk edebiyatı", "Divan edebiyatı", "Tanzimat edebiyatı", "A", "Göktürk Yazıtları, İslamiyet öncesi dönemin en önemli yazılı kaynaklarındandır.")
            ],
            [
                E("İslamiyet öncesi Türk edebiyatının iki yazılı eserini yazınız.", "Eser-sahip.", "Kutadgu Bilig (Yusuf Has Hâcib), Divânu Lugâti't-Türk (Kaşgarlı Mahmud).", "İkisi de 11. yüzyıl ürünleridir."),
                E("Koşma ile maninin farkını yazınız.", "Dörtlük sayısı.", "Koşma birkaç dörtlükten oluşur; mani tek dörtlüktür.", "İkisi de hece ölçülü halk türüdür."),
                E("Koşma ile maniyi yapı bakımından iki farkla ayırınız.", "Dize sayısı ve ölçüyü düşün.", "Mani dörtlük, koşma uzun nazım türüdür.", "Mani dörtlüklerle söylenir ve en az iki dize kafiyeleşir; koşma ise daha uzun, serbest ve koçaklama geleneğiyle ilişkilidir.")
            ]),

        Topic("ayt-edeb-05", "ayt-edebiyat", "Divan Edebiyatı",
            "Gazel, kaside, mesnevi, beyit-kıta ve aruz ölçüsü; edebî sanatlar.",
            "Divan türlerini ayırt eder, edebî sanatları metinde tanırsın.",
            "Halk Edebiyatı ve İslamiyet Öncesi Türk Edebiyatı.",
            "Divan edebiyatı, aruz ölçüsü ve yükle son sözcük kuralıyla yazılır. Nazım türleri: beyit (en küçük birim), kıta (beyit tekrarı olmayan dörtlük), gazel (5-15 beyit, konu aşk, son beyitte şair adı - müstesna), kaside (methiye, mersiye, nasihat), mesnevi (çift kafiye, hikâye edici), rubai, terci-i bend, sone.\\n\\nİslamiyet öncesi yerine Divan edebiyatında konular aşk, tasavvuf, doğa, içki etrafında döner. Klasik dönem: Fuzûlî, Bâkî, Nedim. Osmanlı Divanında divan-ı kebir, nazm-ı hafif gibi adlandırmalar vardır.\\n\\nEdebî sanatlar: teşbih (benzetme), istiare (benzetme yoluyla anlatım), kinaye (çift anlam), mecaz, cinas (ses benzerliği), tekrar, hüsn-i ta'lil (gerçeğe uydurma açıklama). Söz sanatları, metnin katmanlı anlamını oluşturur.\n\nDivan edebiyatında mesnevi, beyit sayısı çok olan ve her beyitte yeni bir konuya geçen uzun anlatılı şiir türüdür; kaside ise övgü ve öğüt amacıyla yazılır ve naat bölümleriyle açılır. Nazım türlerinde künye, eserin adı ve sahibini tanıtır. Fuzuli gibi şairler hem aşk hem tasavvuf konularını aynı nazım türlerinde işlemiştir.",
            "Örnek 1: 'Aşk gibi benden sana bir eser kalmadı' (Nedim) — cinas.\\nÖrnek 2: Gazelde son beyitte mahlas (şair adı) bulunur.\\nÖrnek 3: Mesnevide beyitler çift kafiyeyle bağlanır.",
            "• Aruz, ölçülü hece değil, vurguya dayalıdır.\\n• Gazel, aşk konulu ve son beyidi mahlaslıdır.\\n• Kinaye, aynı sesle iki anlam taşır.\n• Mesnevi uzun ve bölümlüdür, kaside övgü amaçlıdır; künye eseri tanıtıcı bilgidir.",
            "• Gazel ile rubaiyi karıştırmak (rubai dörtlüktür).\\n• Teşbih ile istiareyi aynı sanmak.",
            "Gazelin son beyitinde hangi öğe bulunur?", 5, 20,
            ["ogm-yks", "eba"],
            [
                Q("Gazelin son beyitinde genellikle ne vardır?", "Şairin adı (mahlas)", "Tarih", "Yer adı", "Konu özeti", "A", "Mahlas, gazelin imza beytidir."),
                Q("Çift kafiyeyle yazılan, hikâye edici nazım türü hangisidir?", "Gazel", "Kaside", "Mesnevi", "Rubai", "C", "Mesnevi, çift kafiyeyle uzun anlatımlar kurar."),
                Q("Aşağıdakilerden hangisi edebî sanatlardan biridir?", "Teşbih", "Paragraf", "Makale", "Haber metni", "A", "Teşbih, benzetme sanatıdır."),
                Q("Beyit sayısı çok olan, her beyitte yeni bir konuya geçen uzun nazım türü hangisidir?", "Gazel", "Rubai", "Mesnevi", "Kıta", "C", "Mesnevi, birbirinden bağımsız beyitlerden oluşan uzun anlatılı bir türdür.")
            ],
            [
                E("Gazel ile rubaiyi şekil bakımından ayırınız.", "Beyit sayısı.", "Gazel 5-15 beyit; rubai tek dörtlüktür.", "İkisinde de kafiye düzeni olabilir."),
                E("Kinaye sanatını bir örnekle açıklayınız.", "Çift anlam.", "Aynı ses, iki anlam taşır (ör. 'gül' çiçek ve gülümseme).", "Anlam katmanı, metni zenginleştirir."),
                E("Kaside ile gazelin amaç ve yapı bakımından iki farkını yazınız.", "Amaç ve kıta sayısını karşılaştır.", "Kaside övgü amaçlı, gazel aşk amaçlıdır.", "Kaside tek konuda ve uzun biçimde övgüye yönelir; gazel kısa, çok konulu ve genellikle aşk eksenlidir.")
            ]),

        Topic("ayt-edeb-06", "ayt-edebiyat", "Tanzimat ve Servet-i Fünun Edebiyatı",
            "Şinasi, Namık Kemal, Abdülhak Hamit; Halit Ziya ve Servet-i Fünun dönemi özellikleri.",
            "Dönemleri yazar-eser eşleşmesiyle ayırt edersin.",
            "Divan Edebiyatı.",
            "Tanzimat I. Dönem: Şinasi (tercüme-ilk makale, Şair ve Şarkı), Namık Kemal (Vatan Yahut Silistre - tiyatro, şiirde serbest müstakil nazım, roman ve makale), Recaizade Mahmud Ekrem (küçük hikâye). Amaç: toplumu uyandırmak, batılılaşma.\\n\\nTanzimat II. Dönem: Abdülhak Hamit Tarhan (şiirde serbest nazım), Sami Paşazade Sezai (küçük hikâye/realizm), Emile Zola etkisi. Servet-i Fünun: halke şairleri; şiirde musiki, renk, heyecan; romanda psikolojik derinlik: Halit Ziya (Aşk-ı Memnu, Mai ve Siyah, Fırtına), Mehmet Rauf (Eylül), Hüseyin Cahit Yalçın, Cenap Şahabettin, Tevfik Fikret (Şiir ve Hayat).\\n\\nServet-i Fünun dergisi etrafında toplanan topluluk, edebiyatta sanat anlayışını öne çıkarır; batı tesirinin en yoğun yaşandığı dönemdir.\n\nTanzimat döneminin ilk evresinde gazete ve tiyatro öne çıkmış, toplumsal reform tartışmaları edebiyatın konusu olmuştur. Servet-i Fünun döneminde ise sanat anlayışı önceliği kazanmış, dil yabancı kelimelerle zenginleşmiştir. Tevfik Fikret, Recaizade Mahmut Ekrem ve Halit Ziya bu dönemin başlıca isimleridir.",
            "Örnek 1: Namık Kemal, 'Vatan Yahut Silistre' ile tiyatroyu tanıttı.\\nÖrnek 2: Halit Ziya, psikolojik romanın ustasıdır.\\nÖrnek 3: Fikret, Servet-i Fünun'un güçlü şiir ustasıdır.",
            "• Tanzimat amaççıdır (uyandırma), Servet-i Fünun sanatçıdır (estetik).\\n• Serbest müstakil nazım, Namık Kemal ile şiirimize girmiştir.\\n• Servet-i Fünun, dergi adıyla anılır.\n• Tanzimat toplumsal konuyu, Servet-i Fünun sanatı önceliğe alır.",
            "• Dönemleri yazarlarla karıştırmak.\\n• Servet-i Fünun'u Tanzimat sanmak.",
            "'Aşk-ı Memnu' romanının yazarı kimdir?", 6, 20,
            ["ogm-yks", "eba"],
            [
                Q("'Aşk-ı Memnu' romanını kim yazmıştır?", "Mehmet Rauf", "Halit Ziya", "Namık Kemal", "Recâizâde", "B", "Halit Ziya, Servet-i Fünun dönemi roman ustasıdır."),
                Q("Serbest müstakil nazım hangi dönem şiirimizde görülür?", "Tanzimat", "İslamiyet öncesi", "Cumhuriyet (öncesi Halk edebiyatı)", "Divan (klasik)", "A", "Tanzimat'ta Namık Kemal ile serbest nazım başlar."),
                Q("Servet-i Fünun edebiyatının öncelikli yönelimi nedir?", "Toplumu uyandırmak", "Sanat ve estetik", "Sözlü gelenek", "Dini anlatı", "B", "Bu dönem, sanat anlayışını öne çıkarır."),
                Q("Servet-i Fünun edebiyatında öncelikli olan hangisidir?", "Toplumsal reform", "Sanat anlayışı", "Halk söyleyişi", "Gazetecilik", "B", "Bu dönemde Sanat için sanat anlayışı ve dilin süslenmesi öne çıkmıştır.")
            ],
            [
                E("Tanzimat ile Servet-i Fünun'u iki farkla karşılaştırınız.", "Amaç-sanat.", "Tanzimat: toplumsal fayda; Servet-i Fünun: sanat ve estetik.", "İkisi de batı etkisindedir."),
                E("Namık Kemal'in edebiyatımıza katkısını iki maddeyle yazınız.", "Katkı.", "Serbest müstakil nazım ve tiyatro (Vatan Yahut Silistre).", "Ayrıca roman ve makalede de öncüdür."),
                E("Tanzimat I. dönem ile Servet-i Fünun dönemini iki farkla karşılaştırınız.", "Konu ve dil açısından bak.", "Tanzimat toplumsal, Fünun sanatsal konulara eğilir.", "Tanzimat edebiyatında toplum ve yenilik teması baskındır; Servet-i Fünunda ise birey, sanat ve güzel dil öne çıkar.")
            ]),

        Topic("ayt-edeb-07", "ayt-edebiyat", "Millî Edebiyat ve Cumhuriyet Dönemi Edebiyatı",
            "Mehmet Âkif, Yahya Kemal, Nâzım Hikmet, Orhan Veli; Cumhuriyet dönemi türleri.",
            "Cumhuriyet dönemi yazarlarını eserleriyle eşleştirirsin.",
            "Tanzimat ve Servet-i Fünun Edebiyatı.",
            "Millî Edebiyat: Mehmet Âkif Ersoy (Safahat - millet ve iman temaları), Yahya Kemal Beyatlı (Açık Deniz, Süleymaniye'de Bayram Sabahı - kalın ülkü, tarihsel bilinç), Ali Suavi, Emin Belkıs. Şiirde hece ölçüsü ve millî söylem öne çıkar.\\n\\nCumhuriyet dönemi: Nâzım Hikmet (yeni bir şiir dili, toplumcu içerik, serbest ölçü), Orhan Veli (Garip Akımı - sade dil, gündelik hayat, İkinci Yeni'ye zemin), Attilâ İlhan, Fazıl Hüsnü Dağlarca, Cahit Külebi. Romanda: Yakup Kadri (Kara Bir Gün), Halide Edib (Ateşten Gömlek), Reşat Nuri Güntekin (Çalıkuşu).\\n\\nTürk tiyatrosunda Muhsin Ertuğrul, Ahmet Kutsi Tecer; edebiyat dergileri ve topluluklar dönemin yönünü belirler.\n\nCumhuriyet dönemi şiirinde Nâzım Hikmet serbest ölçüyle toplumcu gerçekçi bir çizgi kurmuş, Necip Fazıl ve Cahit Sıtkı ise farklı arayışlarla var olmuşlardır. Garip akımı ölçü ve kafiyeyi reddederken İkinci Yeni, dilin imge ve çağrışım gücünü öne çıkarmıştır. Bu dönem şiirinde bireyin iç dünyası ile toplumsal duyarlılık yan yana gelişmiştir.",
            "Örnek 1: Safahat, Mehmet Âkif'in şiir kitabıdır.\\nÖrnek 2: Orhan Veli, Garip manifestosunun şairlerindendir.\\nÖrnek 3: Nâzım Hikmet, serbest ölçüyle toplumcu şiir kurdu.",
            "• Mehmet Âkif = Safahat; Yahya Kemal = kalın ülkü.\\n• Garip Akımı: Orhan Veli, Oktay Rifat, Melih Cevdet.\\n• Cumhuriyet romanında toplumsal konular işlenir.\n• Garip ölçü-kafiyeyi reddeder, İkinci Yeni imgeyi öne çıkarır.",
            "• Dönemleri yazarlarla karıştırmak.\\n• Safahat'ı romana sanmak.",
            "Safahat'ın şairi kimdir?", 7, 20,
            ["ogm-yks", "eba"],
            [
                Q("'Safahat' adlı eserin şairi kimdir?", "Yahya Kemal", "Mehmet Âkif Ersoy", "Nâzım Hikmet", "Orhan Veli", "B", "Mehmet Âkif, Safahat ile millî konuları işledi."),
                Q("Garip Akımı'nın önde gelen şairi hangisidir?", "Attilâ İlhan", "Orhan Veli", "Cahit Külebi", "Fazıl Hüsnü Dağlarca", "B", "Orhan Veli, sade dil ve gündelik hayatla öne çıktı."),
                Q("Yahya Kemal'in şiirinde öne çıkan temel hangisidir?", "Gündelik mizah", "Kalın ülkü ve tarihsel bilinç", "Toplumculuk", "Serbest çocuk dili", "B", "Kalın ülkü, Yahya Kemal'in şiirinin merkezindedir."),
                Q("Ölçü ve kafiyeyi reddederek serbest şiir anlayışını benimseyen akım hangisidir?", "Garip", "Servet-i Fünun", "Millî Edebiyat", "Tanzimat", "A", "Orhan Veli, Oktay Rifat ve Melih Cevdetin öncülüğündeki Garip, kalıplaşmış şiiri reddetmiştir.")
            ],
            [
                E("Mehmet Âkif ile Nâzım Hikmet'i tema açısından ayırınız.", "Konu.", "Âkif: iman-millet; Nâzım: toplum ve yeni şiir dili.", "İkisi de millî/bağımsızlık duygusunu taşır."),
                E("Orhan Veli'nin şiir anlayışını iki özellikle yazınız.", "Garip.", "Sade dil, gündelik hayatın konusu olması.", "Edebî şiiri gündelikle buluşturdu."),
                E("Nâzım Hikmet ile Garip şairlerinin biçim anlayışını iki cümleyle karşılaştırınız.", "Ölçü ve dil üzerinde dur.", "Nâzım serbest ölçüyle toplumsal konuyu işler, Garip klasik biçimleri reddeder.", "Nâzım Hikmet serbest ölçüyle toplumcu temaları anlatır; Garip şairleri ise geleneksel ölçü ve kafiyeyi terk edip gündelik dili şiire taşımıştır.")
            ]),

        Topic("ayt-edeb-08", "ayt-edebiyat", "Metin Çözümleme ve Edebî Sanatlar",
            "Anlatım biçimleri, söz sanatları, metin türleri ve çözümleme adımları.",
            "Metni türü, anlatımı ve sanatlarıyla bütün olarak çözümilersin.",
            "Millî Edebiyat ve Cumhuriyet Dönemi Edebiyatı.",
            "Metin çözümleme, metni türüne göre okuma becerisidir: anlatım biçimi (açıklayıcı, tartışmacı, öyküleyici, betimleyici), bakış açısı (birinci-üçüncü kişi), olay örgüsü, tema ve dil özellikleri belirlenir.\\n\\nEdebî sanatlar: teşbih (benzetme), istiare (benzetme yoluyla anlatım), kinaye (çift anlam), mecaz, cinas (ses benzerliği), kişileştirme (teşhis), abartma (mübalağa), tekrar. Söz sanatları, metne katmanlı anlam kazandırır.\\n\\nAnlatım bozuklukları: öge eksikliği, gereksiz tekrar, sıralama hatası, özne-yüklem uyuşmazlığı. Paragrafta ana düşünce ile yardımcı düşünceler ayırt edilir; giriş-gelişme-sonuç yapısı okunur.\n\nTeşbiste benzetme dört ögeyle kurulur: benzetilen, benzetme, benzetme sıfatı ve benzetme edatı. İstiare ise benzetme ögelerinden yalnız birini kullanır ya da benzetilenin yerine benzetmeyi geçirir. Dolaylı anlatımda olay bir aktarıcının dilinden aktarılır; bu da metne yorum payı katar.",
            "Örnek 1: 'Yollar yoruldu' — kişileştirme (teşhis).\\nÖrnek 2: Açıklayıcı metinde amaç bilgi vermektir.\\nÖrnek 3: Üçüncü kişi anlatıcı, olayları dışarıdan aktarır.",
            "• Söz sanatları, anlam katmanını artırır.\\n• Anlatım biçimi, metnin amacını gösterir.\\n• Çözümleme, kanıtla ilerler (metinden örnek).\n• Teşbiste dört öge vardır, istiarede bir öge eksik ya da yer değiştirmiştir.",
            "• Teşbih ile istiareyi karıştırmak.\\n• Ana düşünceyi yardımcı düşünce sanmak.",
            "Aşağıdakilerden hangisi abartma (mübalağa) sanatının örneğidir?", 8, 20,
            ["ogm-yks", "eba"],
            [
                Q("'Gözler deniz, kaşları yay' benzetmesinde hangi sanat vardır?", "Teşbih", "Kinaye", "Mübalağa", "İstiare", "A", "Deniz ve yay benzetme araçlarıdır."),
                Q("Üçüncü kişi anlatıcının özelliği nedir?", "Olayları kendi yaşar", "Olayları dışarıdan aktarır", "Sadece konuşur", "Şiir okur", "B", "Anlatıcı, karakterlerin iç dünyasını aktarabilir."),
                Q("Ana düşünce nedir?", "Yardımcı düşünce", "Paragrafın taşıdığı temel yargı", "Örnek", "Bağlaç", "B", "Paragrafın savunduğu temel düşüncedir."),
                Q("Gözler deniz, kaşları yay benzetmesinde teşbihi kuran öge hangisidir?", "Benzetme edatı", "Benzetme sıfatı", "Benzetme (benzerlik bildiren söz)", "Yüklem", "C", "İki ayrı varlık arasında benzerlik kurulduğu için burada teşbih vardır; benzetme sözü kaşların yay benzetmesidir.")
            ],
            [
                E("Teşbih ile istiarenin farkını yazınız.", "Araç kullanımı.", "Teşbihte benzetme açıkça vardır (gibi, sanki); istiaredes sanılan öğe doğrudan söylenir.", "'Dilimdeki diken' istiaredir."),
                E("Bir metni çözümleme adımlarını sıralayınız.", "Sıra.", "Tür → anlatım biçimi → olay/düşünce → dil özellikleri → yorum.", "Her adım metinden kanıtla desteklenir."),
                E("Bir metinde mecaz ile istiarenin farkını örnek vererek açıklayınız.", "Gerçek anlamla karşılaştır.", "Mecaz gerçek anlamdan sapmadır, istiare benzetileni içerir.", "Mecaz sözcüğün gerçek anlamının yanında yeni bir anlam kazanmasıdır; istiare ise benzetme ögeleriyle kurulan bir sanattır ve kendisine başvurulan şeyi çağrıştırır.")
            ]),

        // ---------------- PYTHON ----------------
        Topic("py-tem-01", "python-temel", "Değişkenler ve Veri Tipleri",
            "Python'da değişken tanımlama, sayısal ve metinsel veri tipleri; tür dönüşümü.",
            "Değişkenlere değer atarsın; int, float, str ve bool tiplerini kullanırsın.",
            "Programlama temel kavramları; daha önce varsa C# değişken bilgileri yardımcı olur.",
            "Python'da değişkenlere değer atamak için = operatörü kullanılır; tür bildirimi gerekmez. int tam sayıyı, float ondalıklı sayıyı, str metni, bool doğruluk değerini temsil eder.\n\nTür dönüşümü için int(), float(), str() fonksiyonları kullanılır; uygun olmayan dönüşüm hata verir.\n\nPython'da değişken, değeri koruyan isimlendirilmiş bir nesnedir; tip bildirimi gerekmez, tip değere göre belirlenir. Temel tipler: int (tam sayı), float (ondalık), str (metin), bool (True/False) ve None. Dönüşümler: int('5'), str(3), float('2.5'). Değiştirilemez (immutable) tipler: str, int, tuple; değiştirilebilir tipler: list, dict, set. Operatörlerde / ondalık bölüm, // tam sayı bölümü, % kalan, ** üs verir.",
            "Örnek: yas = 17 satırı yas değişkenine 17 tam sayısını atar.\nÖrnek: ad = \"Barış\" metin değişkeni oluşturur.",
            "• = atama, == karşılaştırma operatörüdür.\n• Python'da tür bildirimi zorunlu değildir.\n• int() ve str() tür dönüşümü sağlar.\n• Değişken adı Pythonic olmalı: küçük harf ve alt çizgiyle, anahtar kelime olmadan yazılır.",
            "• = ve == operatörlerini karıştırmak.\n• Metin ile sayı arasında dönüşüm yapmadan işlem denemek.\n• Girintilemeyi ihmal etmek.",
            "Yaş bilgisini kullanarak bir sonraki yıla ait yaşı hesaplayan kısa kod yazınız.", 1, 25,
            ["yazbel", "w3schools", "btk-akademi"],
            [
                Q("Python'da tam sayı tipi hangisidir?", "int", "float", "str", "bool", "A", "Tam sayılar int tipi ile temsil edilir."),
                Q("= ve == operatörleri için ne doğrudur?", "= atama, == karşılaştırmadır", "Her ikisi de atamadır", "Her ikisi de karşılaştırmadır", "= karşılaştırma, == atamadır", "A", "Python'da = atama, == eşitlik karşılaştırmasıdır."),
                Q("7 / 2 ifadesinin sonucu nedir?", "3", "3.5", "3.0", "Hata verir", "B", "/ operatörü her zaman ondalık sonuç verir; tam sayı bölümü // ile alınır.")
            ],
            [
                E("str(5) ile 5 sayısını metne çevirdiğinde ortaya çıkan değerin tipini yazınız.", "Tür dönüşümü sonucunu düşünün.", "str", "str() fonksiyonu değeri metin (str) tipine çevirir."),
                E("'12' metnini tam sayıya çeviren kodu yazınız.", "int().", "x = int('12'); sonuç 12.", "Sayı biçimli metinler, işlem öncesi dönüştürülür.")
            ]),

        Topic("py-tem-02", "python-temel", "Koşullar ve Döngüler",
            "if/elif/else koşulları, for ve while döngüleri; girintileme.",
            "Koşullara göre karar veren ve tekrar eden kod yazarsın.",
            "Değişkenler ve veri tipleri; karşılaştırma operatörleri.",
            "Python'da kod blokları girintileme ile belirlenir. if/elif/else ile koşullar değerlendirilir; for koleksiyon üzerinde, while koşul sağlandığı sürece tekrar eder.\n\nbreak döngüyü bitirir, continue mevcut turu atlar.\n\nKoşullar, programın farklı yollara ayrılmasını sağlar; if, elif ve else blokları sırasıyla denetlenir. Döngüler ise bir kod bloğunu tekrar çalıştırır: while koşul süresince, for ise bir aralık veya koleksiyon üzerinde ilerler. Girinti, blokların sınırını belirlediğinden sözdiziminin ayrılmaz bir parçasıdır.",
            "Örnek: for i in range(3): bloğu üç kez çalışır.\nÖrnek: if yas >= 18: koşulu yaşın 18 ve üzeri olduğunu denetler.",
            "• Girintileme kod bloğunu belirler.\n• for belirli yineleme, while koşullu yineleme sağlar.\n• Bir döngüden çıkmak için break, geçerli turun kalanını atlamak için continue kullanılır.",
            "• Girintilemeyi karıştırmak.\n• while döngüsünde koşul güncellemeyi unutmak.",
            "1'den 5'e kadar sayıları yazdıran bir for döngüsü yazınız.", 2, 25,
            ["yazbel", "w3schools"],
            [
                Q("Python'da kod bloğunu belirleyen unsur hangisidir?", "Girintileme", "Noktalı virgül", "Parantez", "Tırnak", "A", "Python'da bloklar girintileme ile oluşturulur."),
                Q("Koşul sağlandığı sürece çalışan döngü hangisidir?", "while", "for", "if", "range", "A", "while döngüsü koşul doğru olduğu sürece çalışır."),
                Q("Bir döngü içinde continue ifadesi çalıştırıldığında ne olur?", "Döngü tamamen sonlanır", "Geçerli turdaki kalan kodlar atlanır ve döngü sıradaki tur ile devam eder", "Program hata verip durur", "Döngü en baştan başlar", "B", "continue geçerli turun geri kalanını atlayıp döngünün sıradaki turuna geçmesini sağlar; döngüyü tamamen durdurmak için break kullanılır.")
            ],
            [
                E("for i in range(3): bloğu kaç kez çalışır?", "range(3) değerlerini düşünün.", "3 kez", "range(3) 0,1,2 değerlerini üretir; blok 3 kez çalışır."),
                E("range(1, 10, 3) aralığındaki sayıları bir döngüyle ekrana yazdırınız.", "Adım değeri aralığın üçüncü parametresidir.", "1 4 7", "for i in range(1, 10, 3) ile döngü kurulur; aralık başlangıcı içerir, bitişi içermez, bu yüzden ekrana 1, 4 ve 7 yazdırılır.")
            ]),

        Topic("py-tem-03", "python-temel", "Fonksiyonlar ve Modüller",
            "def ile fonksiyon tanımlama, parametre ve return; modül import etme.",
            "Yeniden kullanılabilir fonksiyonlar tanımlarsın; hazır modülleri kullanırsın.",
            "Koşullar ve döngüler; temel fonksiyon kavramı.",
            "Fonksiyonlar def anahtar sözcüğüyle tanımlanır; parametreler dışarıdan değer alır, return ile sonuç döndürür. Modüller import ile programa eklenir; math gibi standart modüller hazır hesaplamalar sunar.\n\nFonksiyonlar, tekrar eden işleri tek bir ad altında toplar ve kodu yeniden kullanılabilir kılar. def anahtarıyla tanımlanan bir fonksiyon parametre alabilir ve return ile bir sonuç döndürebilir. Modüller ise ilgili fonksiyon ve tanımları dosyalar hâlinde gruplar ve import ile kullanıma açılır.",
            "Örnek: def topla(a, b): return a + b fonksiyonu iki sayıyı toplar.\nÖrnek: import math satırı math modülünü programa ekler.",
            "• Fonksiyonlar def ile başlar.\n• return sonuç döndürür.\n• Modüller import ile yüklenir.\n• Çağrı sırasında değer verilmeyen parametreye, tanımında yazılan varsayılan değer kullanılır.",
            "• return değerini ihmal etmek.\n• Parametre sırasını karıştırmak.\n• Modülü import etmeden kullanmak.",
            "İki sayının ortalamasını döndüren bir fonksiyon yazınız.", 3, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Python'da fonksiyon tanımlamak için kullanılan anahtar sözcük hangisidir?", "def", "function", "func", "define", "A", "Python'da fonksiyon def ile tanımlanır."),
                Q("Fonksiyondan sonuç döndürmek için kullanılan ifade hangisidir?", "return", "print", "echo", "yield tek başına", "A", "return fonksiyonun sonucunu döndürür."),
                Q("def topla(a, b = 5) tanımlı bir fonksiyonda topla(3) çağrısının sonucu nedir?", "Hata oluşur", "8", "3", "5", "B", "b parametresi çağrıda değer almadığı için varsayılan değeri 5 kullanılır ve 3 + 5 = 8 sonucu döner.")
            ],
            [
                E("return ile print arasındaki farkı yazınız.", "Çıktı ile döndürülen değeri ayırın.", "print ekrana yazar, return değeri döndürür.", "print sonucu ekrana basar; return ise değeri fonksiyonun çağırdığı yere verir."),
                E("Hem zorunlu hem de varsayılan değere sahip parametreleri olan kısa bir fonksiyon tanımı yazınız.", "Varsayılan değeri olan parametreler en sonda yazılır.", "def kare(taban, ust = 2): return taban ** ust", "taban zorunlu parametredir, ust için 2 varsayılan değeri verilmiştir; kare(3) çağrısı 9, kare(2, 3) çağrısı ise 8 sonucunu üretir.")
            ]),

        Topic("py-tem-04", "python-temel", "Listeler ve Demetler",
            "Liste oluşturma, indeksleme, dilimleme, liste metotları ve demetler.",
            "Liste işlemleri yapar, liste ile demeti ayırırsın.",
            "Fonksiyonlar ve Modüller.",
            "Liste, sıralı ve değiştirilebilir bir koleksiyondur: [1, 2, 3]. İndeks 0'dan başlar; eksi indeksler sondan sayar. Dilimleme ile alt liste alınır: liste[1:3]. Sık kullanılan metotlar: append (sona ekler), insert, remove, pop, sort, len.\\n\\nDemet (tuple), değiştirilemez: (1, 2, 3). Sabit veriler (koordinat, renk) için kullanılır; liste metotlarının çoğu uygulanamaz. Tek elemanlı demet virgülle ayrılır: (5,).\\n\\nListeler iç içe geçebilir (çok boyutlu) ve for döngüsüyle gezilir. append, listeyi yerinde değiştirir; + ile birleştirme, * ile çoğaltma yapılır.\n\nListeler sıralı ve değiştirilebilir koleksiyonlardır; elemanlarına indeks üzerinden erişilir. Demetler ise değiştirilemez, bu yüzden sabit veri gruplarını saklamak için uygundur. Dilimleme ile bir listenin alt aralığı kolayca alınabilir.",
            "Örnek: nums = [10, 20, 30]; nums[0] → 10; nums.append(40) → [10, 20, 30, 40].\\nÖrnek: nums[-1] son elemanı verir (40).\\nÖrnek: (1, 2) + (3,) → (1, 2, 3).",
            "• İndeks 0'dan başlar.\\n• Liste değiştirilebilir, demet değiştirilemez.\\n• append tek bir eleman ekler.\n• Negatif indeksler listenin sonundan sayılır ve -1 ifadesi son elemanı gösterir.",
            "• İndeksi 1'den sanmak.\\n• Demete eleman eklemeye çalışmak (TypeError).",
            "[3, 1, 2] listesinde sort() sonrası sıra ne olur?", 4, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Python'da listenin ilk elemanının indeksi kaçtır?", "0", "1", "-1", "2", "A", "Python'da indeksleme 0'dan başlar."),
                Q("Listenin sonuna eleman eklemek için hangi metot kullanılır?", "add", "append", "insert", "push", "B", "append, listenin sonuna tek eleman ekler."),
                Q("Demet (tuple) için hangisi doğrudur?", "Değiştirilebilir", "Değiştirilemez", "Sırasızdır", "Her zaman boştur", "B", "Demette eleman değiştirilemez."),
                Q("nums = [10, 20, 30, 40] listesinde nums[1:3] ifadesinin sonucu nedir?", "[20, 30]", "[10, 20]", "[30, 40]", "[20, 30, 40]", "A", "Dilimleme başlangıç indeksini içerir, bitiş indeksini içermez; bu yüzden yalnızca 1 ve 2. elemanlar alınır.")
            ],
            [
                E("nums = [5, 10] listesine 15 ekleyip yazdırınız.", "append.", "[5, 10, 15]", "nums.append(15) listeyi yerinde değiştirir."),
                E("Liste ile demeti iki farkla ayırınız.", "Değişebilirlik.", "Liste değişebilir (append vb.), demet değişmez; sözdizimi [] ve ().", "Demet sabit veri için tercih edilir."),
                E("Bir listeden eleman çıkarmak için değere göre ve indekse göre çalışan iki metot örneği yazınız.", "Birinci metot değeri, ikinci metot indeksi arar.", "remove değere göre, pop indekse göre eleman çıkarır", "nums.remove(20) değere göre arar ve ilk eşleşmeyi listeden siler; nums.pop(0) ise verilen indeksteki elemanı döndürerek listeden kaldırır.")
            ]),

        Topic("py-tem-05", "python-temel", "Sözlükler ve Kümeler",
            "Sözlük (dict) oluşturma, erişim, döngü; kümeler (set) ve işlemleri.",
            "Sözlükte veri saklar, küme işlemlerini yaparsın.",
            "Listeler ve Demetler.",
            "Sözlük, anahtar-değer çiftlerinden oluşur: {'ad': 'Ayşe', 'yaş': 15}. Anahtara erişim: d['ad'] veya d.get('ad', varsayılan). Anahtar tekrar edemez; değer değiştirilebilir. items(), keys(), values() metotlarıyla gezilir.\\n\\nKüme (set), benzersiz elemanlar tutar: {1, 2, 3}. Birleşim (|), kesişim (&), fark (-) işlemleri yapılır; tekrarları otomatik temizler. Sıralı değildir.\\n\\nSözlük, yapılandırılmış veri saklamada (JSON benzeri), küme ise tekil topluluklarda kullanılır. Döngüyle anahtarlar gezilebilir: for k in d:.\n\nSözlükler anahtar-değer çiftlerini saklar ve anahtar üzerinden hızlı erişim sağlar. Kümeler ise benzersiz elemanlardan oluşur ve üyelik sorgularında oldukça hızlıdır. Bir sözlükte aynı anahtar ikinci kez tanımlandığında eski değer yerine yeni değer geçer.",
            "Örnek: d = {'x': 1}; d['x'] → 1; d['y'] = 2 sözlüğe ekler.\\nÖrnek: {1, 2, 2, 3} → {1, 2, 3}.\\nÖrnek: {1,2} & {2,3} → {2}.",
            "• Anahtar benzersizdir, değer serbesttir.\\n• Küme tekrarları barındırmaz.\\n• d.get(), eksik anahtarda hata vermez.\n• Kümelerde tekrar eden eleman tutulmaz, birleşim ve kesişim gibi işlemlerle küme üzerinde çalışılır.",
            "• Anahtar ile değeri karıştırmak.\\n• Kümeyi sıralı sanmak.",
            "Bir sözlükte anahtar 'ad' olan değere erişmek için hangi ifade kullanılır?", 5, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Sözlükte anahtar-değer ilişkisi nasıl tanımlanır?", "Süslü parantezlerle: {anahtar: değer}", "Köşeli parantezlerle", "Parantezlerle", "Noktalı virgülle", "A", "dict literal süslü parantezle yazılır."),
                Q("Küme (set) için hangisi doğrudur?", "Benzer olmayan eleman tutar", "Sıralıdır", "Anahtar-değer tutar", "Değiştirilemez", "A", "set, tekil elemanları saklar."),
                Q("Sözlükten eksik anahtar için güvenli erişim hangisidir?", "d[anahtar] her zaman", "d.get(anahtar, varsayılan)", "d.add()", "d.popitem()", "B", "get, varsayılan değerle hata vermez."),
                Q("Bir sözlük nesnesinin items() metodu ne döner?", "Yalnızca anahtarların listesi", "Yalnızca değerlerin listesi", "Anahtar ve değer çiftlerinden oluşan görünüm", "Sözlüğün eleman sayısı", "C", "items() her bir anahtar değer çiftini bir demet olarak verir; anahtarlar için keys(), değerler için values() metotları kullanılır.")
            ],
            [
                E("Bir sözlüğe yeni kayıt ekleyip okuma biçimini yazınız.", "Erişim.", "d['yeni'] = 10; print(d['yeni']).", "Anahtar yoksa d.get ile varsayılan verilir."),
                E("Küme birleşimi ile kesişimini örnek gösteriniz.", "Operatörler.", "{1,2} | {2,3} → {1,2,3}; {1,2} & {2,3} → {2}.", "Birleşim tümü, kesişim ortak elemanları verir."),
                E("Bir sözlüğün tüm anahtarlarını döngüyle ekrana yazdıran kodu yazınız.", "Anahtarları veren metotla döngü kurun.", "for k in d: print(k)", "keys() metodu anahtarların görünümünü döndürür; döngü doğrudan sözlük üzerinde de kurulabilir, ayrıca items() ile çiftler values() ile değerler gezilebilir.")
            ]),

        Topic("py-tem-06", "python-temel", "Dosya İşlemleri",
            "Dosya açma, okuma-yazma, satır satır işleme ve with bloğu.",
            "Dosyalara veri yazar, okur; kaynakları güvenle kapatırsın.",
            "Sözlükler ve Kümeler.",
            "Dosya, open() ile açılır: open('veri.txt', 'r') okuma, 'w' yazma (dosyayı siler), 'a' ekleme modudur. read() tüm içeriği, readline() tek satır, for döngüsü satır satır okur.\\n\\nwith bloğu, dosyayı blok sonunda otomatik kapatır: with open('f.txt', encoding='utf-8') as f: — kaynak sızıntısını önler. Yazma: f.write('metin'), f.writelines([...]).\\n\\nCSV ve JSON işlemleri için csv ve json modülleri kullanılır: json.load ile okuma, json.dump ile yazma. Kodlamada utf-8, Türkçe karakterler için önerilir.\n\nDosya işlemleri, verileri program dışında kalıcı olarak saklamak için kullanılır. open() ile açılan dosya belirli bir modda çalışır: r okumak, w üzerine yazmak, a ise sona ek yapmak için kullanılır. with bloğu dosyayı işlem sonunda otomatik olarak kapatır.",
            "Örnek: with open('notlar.txt', 'w', encoding='utf-8') as f: f.write('Merhaba').\\nÖrnek: satırlar = f.readlines() satırları liste olarak verir.\\nÖrnek: json.dump(veri, f) nesneyi JSON'a çevirip yazar.",
            "• with bloğu dosyayı otomatik kapatır.\\n• 'w' modu dosyayı silip yeniden oluşturur.\\n• encoding='utf-8' Türkçe karakterler için gereklidir.\n• Dosya açma işleminde encoding parametresi verilmezse Türkçe karakterlerde sorun yaşanabilir.",
            "• Dosyayı kapatmayı unutmak.\\n• 'w' ile ekleme sanmak ('a' ekleme modudur).",
            "Dosyaya satırlar eklemek için hangi mod kullanılır?", 6, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Dosyayı okumak için hangi mod kullanılır?", "w", "r", "a", "x", "B", "r (read) okuma modudur."),
                Q("with open() bloğunun avantajı nedir?", "Dosyayı otomatik kapatması", "Dosyayı silmesi", "Hızı artırması", "Çevrimdışı çalışması", "A", "Blok sonunda kaynak serbest bırakılır."),
                Q("Dosyanın sonuna ek yapmak için hangi mod kullanılır?", "r", "w", "a", "b", "C", "a (append) sona ekler, dosyayı silmez."),
                Q("Bir dosyanın tüm içeriğini tek seferde okuyan metot hangisidir?", "readlines()", "read()", "write()", "seek()", "B", "read() parantezsiz çağrıldığında dosyanın tamamını tek bir metin olarak döndürür; readlines() satırları liste halinde verir.")
            ],
            [
                E("Bir dosyayı güvenli okuma biçimini yazınız.", "with + encoding.", "with open('f.txt', encoding='utf-8') as f: icerik = f.read().", "with, kapatmayı garanti eder."),
                E("w ile a modunu ayırınız.", "Davranış.", "w dosyayı silip yeniden yazar, a sonuna ekler.", "Mevcut veriyi korumak isteyen a kullanır."),
                E("Bir metin dosyasının tamamını tek seferde okuyan kodu yazınız.", "with yapısı ve read metodu ile çalışın.", "with open(veri.txt, encoding=utf-8) as f: icerik = f.read()", "open dosyayı okuma modunda açar, read tüm metni bir string olarak döndürür ve with bloğu sona erdiğinde dosya otomatik kapatılır.")
            ]),

        Topic("py-tem-07", "python-temel", "Hata Yönetimi ve Hata Ayıklama",
            "try/except blokları, yaygın hata türleri ve hata ayıklama yöntemleri.",
            "Hataları yakalar, anlaşılır hata mesajları üretirsin.",
            "Dosya İşlemleri.",
            "Python hataları exceptions olarak fırlatılır: SyntaxError (yazım), ValueError (değer uyuşmazlığı, int('abc')), IndexError (liste sınırı), KeyError (sözlük anahtarı), TypeError (tür uyuşmazlığı), FileNotFoundError.\\n\\ntry/except ile yakalanır: try kod except ValueError as hata: işleyiş. finally her koşulda çalışır (kapatma, temizlik). Hata yutmak yerine anlaşılır mesaj üretmek veya yeniden fırlatmak (raise) gerekir.\\n\\nHata ayıklama: print ile ara değer, assert ile koşul denetimi, pdb veya IDE breakpoint. İyi hata yönetimi, programın çökmesini önler ve kullanıcının anlayacağı geri bildirim sağlar.\n\nHata yönetimi, programın beklenmedik durumlarda çökmesini engeller. try bloğunda bir hata oluşursa kontrol except bloğuna geçer; hata yoksa else çalışır, finally ise her koşulda çalışır. raise ile programcı kendi hatasını açıkça fırlatabilir.",
            "Örnek: try: n = int(girdi) except ValueError: print('Sayı giriniz').\\nÖrnek: assert x > 0, 'Pozitif olmalı'.\\nÖrnek: finally, dosyayı her durumda kapatır.",
            "• Hata, programı durdurmak zorunda değildir.\\n• finally her koşulda çalışır.\\n• AssertionError, koşul ihlalinde fırlatılır.\n• except bloğuna yalnızca try içindeki kod hata verdiğinde kontrol geçer.",
            "• Hataları tamamen yutup gizlemek.\\n• Tüm hataları aynı except ile geçiştirmek.",
            "Bir sayıyı int'e çevirmekte hata olursa hangi istisna fırlatılır?", 7, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("int('abc') çağrısında hangi hata oluşur?", "SyntaxError", "ValueError", "FileNotFoundError", "KeyError", "B", "Dönüştürülemeyen metin ValueError fırlatır."),
                Q("try/except bloğunda finally ne zaman çalışır?", "Hata olduğunda", "Hata olmadığında", "Her koşulda", "Hiç çalışmadan", "C", "finally temizlik işleri için garanti bloktur."),
                Q("Koşul sağlanmadığında denetim için hangi ifade kullanılır?", "assert", "print", "input", "pass", "A", "assert, koşul ihlalinde AssertionError fırlatır."),
                Q("Programcının kendi hatasını bilerek fırlatması için hangi ifade kullanılır?", "raise", "except", "finally", "import", "A", "raise ile belirtilen hata türü açıkça fırlatılır; except hataları yakalar, finally ise her koşulda çalışan temizlik bloğudur.")
            ],
            [
                E("try-except-finally yapısını örnek kodla yazınız.", "Yapı.", "try: işlem except Hata: mesaj finally: kapat.", "finally, kaynak güvenliği için kullanılır."),
                E("Bir programda hata ayıklama için iki yöntem yazınız.", "Araçlar.", "print ile ara değer, assert ile koşul denetimi (veya IDE breakpoint).", "Hata kaynağını daraltmak esastır."),
                E("Sadece sıfıra bölme hatasını yakalamak için kullanılacak except başlığını yazınız.", "Pythonun yerleşik hata sınıflarından birini kullanın.", "except ZeroDivisionError:", "ZeroDivisionError yakalanır ve ardından hataya uygun mesaj yazdırılır veya bir varsayılan değer atanır; her hatayı yakalamak için genel Exception yerine olası hata türünü belirtmek daha güvenlidir.")
            ]),

        Topic("py-tem-08", "python-temel", "Sınıflar ve Nesne Yönelimli Programlama",
            "class, __init__, metotlar, nesne oluşturma ve basit kalıtım.",
            "Sınıf tanımlar, nesnelerle çalışır, kalıtımı uygularsın.",
            "Hata Yönetimi ve Hata Ayıklama.",
            "Sınıf, nesneler için şablondur: class Ogrenci: içinde __init__ kurucu metodu attributları başlatır. self, nesnenin kendisidir; metotlarda ilk parametredir. Nesne: og = Ogrenci('Ali', 100).\\n\\nMetotlar, sınıfın davranışını tanımlar (not_ortalamasi()). Encapsulation için tek alt çizgi ile korunan alanlar (_alan) ve property kullanılır.\\n\\nKalıtım: class Burslu(Ogrenci): yeni sınıf mevcut sınıfı genişletir; super() ile üst sınıf kurucusu çağrılır. Polimorfizm, aynı metot adının farklı sınıflarda farklı davranmasıdır. OOP, kodun yeniden kullanılabilirliğini ve düzenini artırır.\n\nSınıflar, veri ve davranışı bir arada tanımlayan bir şablondur. Nesneler bu şablondan üretilir ve her biri kendi durumunu taşır. Kalıtım sayesinde alt sınıflar, üst sınıfların özellik ve metotlarını yeniden kullanabilir.",
            "Örnek: class Kedi: def ses(self): return 'miyav'.\\nÖrnek: class Kopek(Kedi): pass — Kopek, Kedi'nin özelliğini miras alır.\\nÖrnek: super().__init__(...) üst kurucuyu çağırır.",
            "• self, nesnenin kendisidir.\\n• __init__, nesne oluşturulurken çalışır.\\n• Kalıtım, miras ile kod tekrarını azaltır.\n• İlk parametre olarak self alan metotlar, çağrıldıkları nesnenin kendi durumuna erişir.",
            "• self parametresini atlamak.\\n• Sınıfı nesneyle karıştırmak (şablon vs örnek).",
            "Python'da sınıf kurucusu olarak kullanılan metot hangisidir?", 8, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Python'da sınıf kurucusu (constructor) hangisidir?", "__init__", "__main__", "init", "start", "A", "__init__ nesne oluşturulurken otomatik çağrılır."),
                Q("Bir metotta 'self' neyi temsil eder?", "Sınıfı", "Nesnenin kendisini", "Modülü", "Dosyayı", "B", "self, çağrılan nesneye referanstır."),
                Q("Kalıtım için hangi sözdizimi kullanılır?", "class B(A):", "B inherits A", "class B <- A", "import B(A)", "A", "Üst sınıf, parantez içinde yazılır."),
                Q("Bir nesnenin insan tarafından okunabilir biçimde görüntülenmesini sağlayan metot hangisidir?", "__init__", "__str__", "__main__", "__name__", "B", "__str__ metodu nesnenin okunabilir temsilini döndürür; __init__ ise nesne oluşturulurken çalışan kurucu metottur.")
            ],
            [
                E("Bir sınıf tanımlayıp bir nesne oluşturunuz.", "class + __init__.", "class Ogrenci: def __init__(self, ad): self.ad = ad → og = Ogrenci('Ali').", "self parametresi zorunludur."),
                E("Kalıtımın sağladığı iki avantajı yazınız.", "Yeniden kullanım.", "Kod tekrarının azalması ve davranışların genişletilebilmesi.", "Alt sınıf, üst sınıfın metotlarını kullanır."),
                E("Bir sınıfa, nesnenin bir özelliğini ekrana yazdıran bir metot ekleyip örnek üzerinden çağırınız.", "Metodun ilk parametresi self olmalıdır.", "class Kisi: def bilgi(self): return self.isim", "Sınıf içinde tanımlanan bilgi metodu ilk parametre olarak self alır; kisi = Kisi() ile oluşturulan nesne üzerinden kisi.bilgi() biçiminde çağrıldığında nesnenin isim özelliğine erişilir.")
            ]),
        Topic("tyt-tr-09", "tyt-turkce", "Anlatım Bozuklukları",
            "Özne-yüklem uyuşmazlığı, sıralı cümle, gereksiz sözcük ve yabancı yapı kaynaklı anlatım bozuklukları.",
            "Anlatım bozukluğu türlerini tanırsın; bozuk cümleyi kurallı Türkçeye yeniden kurarsın.",
            "Cümle Bilgisi ve Fiilimsi.",
            "Anlatım bozukluğu, cümlenin kurallı Türkçeye uygun olmayan biçimde kurulmasıdır. Türleri: Özne ile yüklem arasında kişi veya sayı uyuşmazlığı (Toplantıya katılanlar kararını açıkladı cümlesinde karar özneye uymaz). Gereksiz sözcük kullanımı (geriye iade etmek yerine geri vermek). Yabancı yapıya bağlı şişiklik (yapılması gerekmektedir yerine yapılmalıdır).\n\nSıralı cümlede özne tekrarı: Dün okula gittim, sınıfıma geçtim, derse başladım şeklinde her cümlenin öznesi ben olmalıdır; ikinci cümlede özne atlanınca anlam bozulur. Ayrıca eylem tekrarı (kalkıp ayağa kalktı) ve gereksiz yineleme (içine girip girmesi) bozukluk türlerindendir.\n\nAnlatım bozukluğu, cümlenin ya da paragrafın anlam bütünlüğünü bozan kullanımları kapsar. Tekrarlı anlatımda aynı anlamı taşıyan sözcükler arka arkaya kullanılır. Anlamca yarım cümlede ise yargı bildiren yükleme bağlanmayan sözcükler cümlede kalır. Bu bozuklukları gidermek için gereksiz sözcük çıkarılır veya eksik öğe tamamlanır.",
            "Örnek 1: Toplantıya katılanlar kararını açıkladı → kararını açıkladılar.\nÖrnek 2: Geriye iade ettim → geri verdim.\nÖrnek 3: Derse başladık, konuyu bitirdik, sınav olduk (sıralı cümlede özne korunmalı).",
            "• Bozuk cümleyi düzeltirken anlamı değiştirme; yalnızca kurala uydur.\n• Yabancı yapıları Türkçeleştirirken kök anlamı koru.\n• Sıralı cümlede her eylemin öznesini aynı tut.\n• Anlam tekrarını gösteren sözcüğü çıkar, yükleme bağlanmayan yarım ifadeyi tamamla.",
            "• Anlatım bozukluğu ile dil bilgisi hatasını karıştırmak.\n• 'Yapılması gerekmektedir' gibi şişik yapıları doğal sanmak.\n• Özne-yüklem uyuşmazlığını yalnızca sayılarda aramak (tekil çoğul yeterli değil, kişi de önemlidir).",
            "Aşağıdaki bozuk cümleleri kurallı Türkçeye düzeltiniz.", 9, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Hangi cümlede anlatım bozukluğu vardır?", "Toplantıya katılanlar kararını açıkladı.", "Bugün hava çok güzel.", "Kitabı masaya koydum.", "Öğrenciler sınıfa girdi.", "A", "Özne çoğul, yüklem tekil kişi uyuşmazlığı var."),
                Q("'Geriye iade ettim' ifadesinin kurallı Türkçesi hangisidir?", "Geri geri verdim", "Geri verdim", "İade ettim", "Geri gönderdim", "B", "Gereksiz sözcük: geriye iade = geri vermek."),
                Q("Hangisinde yabancı yapıya bağlı anlatım bozukluğu vardır?", "Yapılması gerekmektedir.", "Yapılmalıdır.", "Yapıldı.", "Yapıyorum.", "A", "Türkçede 'yapılmalıdır' yeterlidir; 'gerekmektedir' şişikliktir."),
                Q("Aşağıdakilerden hangisinde tekrarlı anlatım vardır?", "Bu işi bizzat kendim yaptım", "Yarın erken saatte buluşalım", "Kapıyı usulca kapattı", "Sınav sonuçları yarın açıklanacak", "A", "Bizzat ile kendim aynı anlamı taşıdığı için cümlede anlam tekrarı vardır, diğer şıklarda böyle bir tekrar bulunmaz.")
            ],
            [
                E("Toplantıya katılanlar kararını açıkladı cümlesini düzeltiniz.", "Özne-yüklem uyuşmazlığını bulun.", "Toplantıya katılanlar kararlarını açıkladı.", "Özne çoğul olduğu için yüklem de çoğul olmalıdır."),
                E("Geriye iade ediyoruz cümlesini düzeltiniz.", "Gereksiz sözcüğü bulun.", "Geri veriyoruz.", "Geriye iade = geri vermek; ikisi birlikte kullanılmaz."),
                E("Bu işi bizzat kendim hazırladım cümlesindeki tekrarlı ifadeyi bulup düzeltiniz.", "Aynı anlamı taşıyan sözcükleri işaretleyip yalnızca birini bırakınız.", "Bizzat ile kendim aynı anlamı taşıdığından cümle şu şekilde düzeltilir: Bu işi kendim hazırladım.", "Sözcüklerden biri çıkarıldığında anlam aynı kalır, bu da tekrarın gereksiz olduğunu gösterir.")
            ]),

        Topic("tyt-tr-10", "tyt-turkce", "Paragrafta Anlatım Yöntemleri",
            "Betimleyici, öyküleyici, tartışmacı ve açıklayıcı metinlerin tanınması; amaç-duygu ilişkisi.",
            "Metnin anlatım yöntemini ve amacını ayırt edersin; yazarın tutumunu belirlersin.",
            "Anlatım Bozuklukları.",
            "Betimleyici anlatım, bir yerin veya nesnenin özelliklerini görsel ayrıntılarıyla sunar; amaç okuyucuya o yeri gözünde canlandırmaktır. Öyküleyici anlatım, olayları zaman akışı içinde (giriş-gelişme-sonuç) anlatır ve kişiler arası çatışma öne çıkar.\n\nTartışmacı anlatımda yazar bir sav öne sürür, kanıtlarla destekler ve karşı görüşleri çürütür; dil kalıpları: bence, çünkü, öte yandan, sonuç olarak. Açıklayıcı anlatım ise bir kavramı neden-sonuç ilişkisiyle aktarır, duygudan çok bilgi verir. Metinler çoğu zaman yöntem karışımıdır; baskın olan yöntem metnin amacı belirler.\n\nAnlatım yöntemleri, düşüncenin okuyucuya hangi yolla aktarıldığını belirler. Tanımlama yönteminde bir kavramın tür ve ortak özellikleri belirtilerek karşılığı verilir. Karşılaştırma yönteminde ise iki ya da daha fazla varlık, durum veya zaman yan yana konularak farklar ortaya konur. Her yöntem metnin amacına uygun seçilmelidir.",
            "Örnek 1: Sabahın erken saatinde pazar yeri... (betimleme).\nÖrnek 2: Kapıyı açtı, içeri girdi... (öyküleme).\nÖrnek 3: Uyku sorununun en büyük nedeni strestir; çünkü... (açıklama/tartışma).",
            "• Betimlemede ayrıntı, öykülemede olay öne çıkar.\n• Tartışmacı metinde sav + kanıt + karşı görüş aranır.\n• Amacın duyuşturması lirik, bilgi vermesi açıklayıcı metindir.\n• Bir kavramın tanımı tanımlamaya, iki durumun yan yana konması karşılaştırmaya verilir.",
            "• Yazarın tutumunu (övgü/eleştiri/nesnellik) metnin konusuyla karıştırmak.\n• Öyküleyici metni olay özetlemesi sanmak.\n• Karışık yöntemli metotda tek yöntem arayıp yanılmak.",
            "Verilen metnin anlatım yöntemini ve amacını belirleyiniz.", 10, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Yazarın bir sav öne sürüp kanıtlarla desteklediği metot hangisidir?", "Betimleyici", "Öyküleyici", "Tartışmacı", "Günlük", "C", "Tartışmacı anlatımda sav-kanıt-sonuç yapısı vardır."),
                Q("'Sabahın erken saatinde tezgâhlar rengârenk...' cümlesi hangi anlatımın örneğidir?", "Öyküleyici", "Betimleyici", "Tartışmacı", "Hiçbiri", "B", "Görsel ayrıntılarla yer/nesne tasvir ediliyor."),
                Q("Açıklayıcı metnin başlıca amacı nedir?", "Okuyucuyu güldürmek", "Bir kavramı neden-sonuç ilişkisiyle aktarmak", "Olayları canlandırmak", "Duygu uyandırmak", "B", "Açıklayıcı anlatımın amacı bilgi vermektir."),
                Q("Aşağıdakilerden hangisi tanımlama yöntemiyle anlatılmıştır?", "Fotosentez, bitkilerin ışık enerjisini kimyasal enerjiye dönüştürdüğü olaydır", "Sahildeki kumlar güneşin altında bembeyaz parlıyordu", "Ödevler zamanında yapılmalıdır çünkü öğrenciler sorumluluk kazanır", "Kapıyı açınca annesi onu sarıp öptü", "A", "Cümlede olay tür ve özellikleri belirtilerek tanımlandığı için tanımlama yöntemi kullanılmıştır; diğer şıklar sırasıyla betimleme, tartışma ve öyküleme örneğidir.")
            ],
            [
                E("Tartışmacı metinde bulunması gereken üç yapı öğesini yazınız.", "Sav, kanıt, karşı görüş.", "Sav + kanıt + karşı görüşün çürütülmesi + sonuç.", "Yazar bir tez ortaya koyar ve savunur."),
                E("Bir metnin öyküleyici olduğunu nasıl anlarsınız?", "Zaman akışı ve olay.", "Olayların giriş-gelişme-sonuç sırasıyla ve zaman akışına göre anlatılmasından.", "Kişiler arası olay ve çatışma öne çıkar."),
                E("Tanımlama yöntemini kullanan bir açıklama cümlesi yazınız.", "Bir kavramı türü ve ortak özellikleri belirterek tanımlamaya çalışınız.", "Kuyruklu yıldız, güneş çevresinde elips şeklinde dolanan buzlu gök cismidir.", "Cümle nesneyi tür bağlamında tarif ettiği için tanımlama yöntemine örnektir.")
            ]),

        Topic("tyt-tr-11", "tyt-turkce", "Cümle Çeşitleri ve Dolaylı Anlatım",
            "Yalın, sıralı, iç içe ve cümleleri birleştiren yapılar; dolaylı anlatım ve aktarma.",
            "Cümle çeşitlerini ayırt eder; bir cümlenin dolaylı aktarımını doğru kurarsın.",
            "Paragraf ve Anlatım Yöntemleri.",
            "Yalın cümle tek eylemlidir; sıralı cümlede aynı özneye bağlı birden fazla eylem bulunur: Geldi, oturdu, kitabını açtı. İç içe cümlede bir cümlenin tamamı diğerinin öğesidir: Okuma sevdiğini biliyorum. Cümleleri bağlayan yapılar: bağlaç, noktalama, zamir tekrarı ve ek-fiil.\n\nDolaylı anlatımda aktarılan cümle çekimli fiile dönüşür: 'Geliyorum' dedi → Geldiğini söyledi. 'Yarın gelecek' dedi → Ertesi gün geleceğini söyledi. Zaman kaydırması yapılır: şimdi→o zaman, yarın→ertesi gün. Dolaylı anlatımda soru cümleleri 'mi' ile değil, 'mi' sorusu kaldırılarak aktarılır: 'Geliyor musun?' dedi → Gelip gelmediğini sordu.\n\nCümleler yargı bildiriş biçimlerine göre olumlu, olumsuz, soru, ünlem, emir ve dilek cümlesine ayrılır. Cümlelerin yapısına göre ise basit, üçlü ve birleşik cümle türleri ortaya çıkar. Üçlü cümlede eş görevli üç yargı virgülle ayrılarak kurulur. Dolaylı anlatımda söylenen sözün kipi ve zamiri değiştirilerek aktarılır.",
            "Örnek 1: Ali geldi, kapıyı açtı (sıralı cümle).\nÖrnek 2: Yarın geleceğini söyledi (dolaylı anlatım).\nÖrnek 3: Kitabı okuduğunu gördüm (iç içe cümle).",
            "• Dolaylı anlatımda yüklem zamana göre kayar.\n• İç içe cümlede alt cümle tek başına cümle değildir.\n• Soru cümlelerinde 'mi' dolaylı aktarımda korunmaz.\n• Eş görevli üç yargıyı virgülle ayırarak üçlü cümleyi, keşke ile kurulan yargıyı dilek cümlesi olarak tanı.",
            "• Dolaylı anlatımda zamanı kaydırmamak.\n• Sıralı cümlede yeni özne ekleyip cümle kalıplığını bozmak.\n• 'Dedi ki' yapısını her aktarımda zorunlu sanmak.",
            "Doğrudan anlatımı dolaylı anlatıma çeviriniz.", 11, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Hangi cümle sıralı cümledir?", "Ali geldi ve kapıyı açtı.", "Ali geldi.", "Ali'nin geldiğini gördüm.", "Ali mi geldi?", "A", "Aynı özneye bağlı iki eylem sıralı cümle kurar."),
                Q("'Yarın geleceğim' dedi cümlesinin dolaylı aktarımı hangisidir?", "Yarın geleceğini söyledi.", "Yarın gelecek dedi.", "Ertesi gün geleceğini söyledi.", "Gelacağını söyledi.", "C", "Dolaylı anlatımda yarın→ertesi gün, geleceğim→geleceğini kayar."),
                Q("Dolaylı anlatımda soru cümlelerinde hangi öğe korunmaz?", "Yüklem", "Özne", "'mi' soru eki", "Zarf", "C", "Soru, dolaylı aktarımda 'sordu' fiiliyle ifade edilir."),
                Q("Hangisi üçlü cümledir?", "Güldük, oynadık, eğlendik", "Kitabı açtı ve okumaya başladı", "Bugün hava çok soğuk", "Okulun kapısı kilitliydi", "A", "Üç eş görevli yargı virgülle ayrılarak kurulduğu için üçlü cümledir; diğer şıklar sırasıyla birleşik cümle ve iki basit cümledir.")
            ],
            [
                E("'Okuyorum' dediğini dolaylı anlatımla yazınız.", "Zaman ve kişi kayması.", "Okuduğunu söyledi.", "Şimdiki zaman geçmiş zamana, birinci kişi üçüncü kişiye kayar."),
                E("İç içe cümleye bir örnek yazınız.", "Alt cümle, üst cümlenin öğesi.", "Yorgun olduğunu söyledi.", "Yorgun olduğunu söyledi cümlesinde alt cümle 'söyledi'nin nesnesidir."),
                E("Birleşik cümleyi eş görevli iki cümleye ayırınız: Hem resim yaptı hem şarkı söyledi.", "Bağlaç görevi yapan sözcüğü kaldırıp her yargıyı bağımsız hâlde yeniden yazınız.", "Resim yaptı. Şarkı söyledi.", "Bağlaç kaldırıldığında her cümlenin kendi özne ve yüklemiyle bağımsız yargı bildirdiği görülür.")
            ]),

        Topic("tyt-tr-12", "tyt-turkce", "Deyimler, Atasözleri ve Söz Sanatları Uygulaması",
            "Deyim ile atasözünün farkı; metinde deyim-atasözü ve söz sanatının işlevi.",
            "Deyim ve atasözünü ayırt eder; bağlamda anlamını ve amacını açıklarsın.",
            "Söz Sanatları.",
            "Atasözleri milletlerin ortak deneyiminden doğar, öğüt verir ve cümle düzeyindedir: Damlaya damlaya göl olur. Deyimler ise gerçek anlamından uzaklaşmış kalıplardır, cümle içinde bir öğedir ve çoğu zaman gerçek anlamıyla kullanılmaz: Ağzı var dili yok. Atasözü tek başına cümle kurabilir; deyim genelde kurulmaz.\n\nDeyimlerin gerçek anlamını bulmak için sözcükleri tek tek ele almak yanıltıcıdır: burnu havada (kibirli), eli ağırlık (yavaş). Söz sanatları ile karıştırılmamalıdır: 'Ağzı var dili yok' kinaye değil, deyimdir; çünkü atasözü/deyim kalıbıdır. Metinde deyim kullanmanın işlevi: anlatımı özetlemek, canlılık katmak, duyguyu yoğunlaştırmak.\n\nDeyimler kalıplaşmış, sözcükleri değiştirilemez söz öbekleri olup cümleye anlam yoğunluğu katar. Atasözleri ise deneyimle doğrulanmış yargıları öğüt biçiminde aktaran kalıplardır. Deyimin sözcük sırası değiştirilirse anlam kaybolur. Atasözü cümle içinde kullanıldığında küçük harfle başlar ve içine virgül konmaz.",
            "Örnek 1: Damlaya damlaya göl olur (atasözü, öğüt).\nÖrnek 2: Bu işte eli ağırlığımız var (deyim, gerçek anlamda değil).\nÖrnek 3: Söz sanatı: Sesi bülbül gibiydi (benzetme).",
            "• Atasözü cümle kurar, deyim öğe olur.\n• Atasözü öğüt verir, deyim durum/özelliği özetler.\n• Deyimin anlamını bağlam içinde ara.\n• Deyimin sözcük sırasını değiştirme, atasözünü cümle içinde küçük harfle başlat.",
            "• Deyimi gerçek anlamıyla yorumlamak.\n• Atasözünü deyimle karıştırmak.\n• Söz sanatı sanılan kalıpları (deyim) incelemeye yorumlamak.",
            "Metindeki deyimleri bulun, gerçek anlamıyla açıklar mısınız?", 12, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Hangisi atasözüdür?", "Ağzı var dili yok.", "Damlaya damlaya göl olur.", "Burnu havada.", "Eli ağırlık.", "B", "Atasözü öğüt verir ve tek başına cümle kurar."),
                Q("'Eli ağırlık olan kişi' ile kastedilen nedir?", "Fiziksel olarak güçlü olan", "İşi geç yapan, yavaş hareket eden", "Eli değerli eşya tutan", "Yemek yapmayı seven", "B", "Deyim gerçek anlamından uzaktır: yavaş davranan."),
                Q("Metinde deyim kullanılmasının başlıca işlevi nedir?", "Cümlenin dil bilgisi kusurunu örtmek", "Anlatımı özetlemek ve canlılık katmak", "Yazıyı uzatmak", "Sözcük sayısını artırmak", "B", "Deyim, anlamı tek kalemde özetler ve anlatımı renklendirir."),
                Q("Deyimlerle ilgili hangisi doğrudur?", "Sözcükleri değiştirildiğinde anlamını kaybeder", "Her zaman cümle başında kullanılır", "Yalnızca yazılı metinlerde geçer", "Atasözleriyle aynı yapıya sahiptir", "A", "Deyim kalıplaşmış bir söz öbeği olduğu için sözcükleri değiştirildiğinde anlamını kaybeder, diğer ifadeler deyim için doğru değildir.")
            ],
            [
                E("Deyim ile atasözünü iki cümleyle ayırt ediniz.", "Cümle kurma ve işlev.", "Atasözü tek başına cümle kurar ve öğüt verir; deyim cümle içinde öğedir, durum özetler.", "'Damlaya damlaya göl olur' öğüt verir; 'burnu havada' kibirli durumunu özetler."),
                E("'Ağzı var dili yok' deyimini bağlamda açıklayınız.", "Sessizlik/dil tutukluğu.", "Söz söylemeyen, ses çıkarmayan kişi için kullanılır.", "Gerçek anlamıyla sözcükleri tek tek yorumlamak yanıltıcıdır."),
                E("El üstünde tutmak deyimini anlamını bozmadan iki farklı cümleye yerleştiriniz.", "Deyimin sözcük sırasını değiştirmeden uygun bağlam kurmaya çalışınız.", "Misafir geldiğinde onu el üstünde tutarız. Çalışkan öğrenciyi öğretmenleri el üstünde tutar.", "İki cümlede de deyimin anlamı korunmuş, sözcükler değiştirilmediği için ifade bozulmamıştır.")
            ]),

        Topic("tyt-geo-09", "tyt-geometri", "Pisagor Bağıntısı ve Dik Üçgen",
            "Dik üçgende kenar bağıntıları, Pisagor teoremi ve tersi; temel uygulamalar.",
            "Dik üçgende bilinen iki kenardan üçüncüsünü hesaplarsın; üçgenin dik olup olmadığını kontrol edersin.",
            "Ölçme ve Birimler.",
            "Pisagor bağıntısı: dik üçgende dik kenarların kareleri toplamı hipotenüsün karesine eşittir: a² + b² = c². Tersi de doğrudur: Kenarları a, b, c olan üçgende a² + b² = c² sağlanıyorsa üçgen diktir.\n\nSık kullanılan dik üçgenler: (3,4,5) ve katları (6,8,10), (5,12,13); (8,15,17). Yükseklik bağıntıları: dik kenarların çarpımı = hipotenüs × hipotenüse ait yükseklik (h = a·b/c). Üçgenin alanı: taban × yükseklik ÷ 2; ikizkenar üçgende yükseklik, tabanı ortalar.\n\nPisagor bağıntısı dik üçgende a² + b² = c² şeklinde yazılır; c hipotenüstür, a ve b dik kenarlardır. Hipotenüs verildiğinde bir dik kenar, c² - diğer kenarın karesinin karekökü ile bulunur: 13² - 5² = 144, karekökü 12. Bir üçgenin dik olup olmadığı kenarların karesi toplamıyla kontrol edilir.",
            "Örnek 1: a=6, b=8 → c = √(36+64) = 10.\nÖrnek 2: 5-12-13 üçgeni diktir (25+144=169).\nÖrnek 3: 6 ve 8 kenarlı dik üçgende hipotenüse ait yükseklik = 6·8/10 = 4,8.",
            "• Pisagoru yalnızca dik üçgende uygula.\n• Karekök alırken kenar uzunluğunun pozitif olduğunu unutma.\n• Yükseklik, karşı kenara ait olur; yanlış kenara çizme.\n• Hipotenüs verildiğinde diğer dik kenarı √(c² - a²) ile bul.",
            "• Kenarları karıştırıp hipotenüsü dik kenar sanmak.\n• Üçgenin dikliğini doğrulamadan Pisagoru kullanmak.",
            "Verilen üçgenin kenarlarını kullanarak eksik kenarı hesaplayınız.", 9, 30,
            ["mebi", "ogm-yks"],
            [
                Q("Dik kenarları 6 ve 8 olan üçgenin hipotenüsü kaçtır?", "10", "12", "14", "48", "A", "6² + 8² = 36 + 64 = 100 → √100 = 10."),
                Q("Hangi üçgenler dik üçgendir?", "5, 12, 13", "2, 3, 4", "4, 5, 6", "1, 1, 1", "A", "25 + 144 = 169 = 13² sağlandığı için diktir."),
                Q("Dik üçgende hipotenüse ait yükseklik nasıl bulunur?", "Tabanın yarısı", "Kenarların çarpımı ÷ hipotenüs", "Hipotenüsün karesi", "Alanın iki katı", "B", "h = a·b/c; alan iki şekilde de aynıdır."),
                Q("Hipotenüsü 13 cm, bir dik kenarı 5 cm olan dik üçgenin diğer dik kenarı kaç cm'dir?", "8", "10", "12", "15", "C", "Diğer kenar = √(13² - 5²) = √(169 - 25) = √144 = 12 cm olur.")
            ],
            [
                E("Kenarları 9 ve 12 olan dik üçgenin hipotenüsünü bulunuz.", "Pisagor.", "15.", "81 + 144 = 225 = 15²."),
                E("8, 15, 17 üçgeni dik mi? Kontrol ediniz.", "Kareleri toplamayı karşılaştırın.", "Evet, diktir.", "64 + 225 = 289 = 17²."),
                E("Bir dik üçgende dik kenarları 8 ve 15 ise hipotenüs kaçtır?", "a² + b² = c² bağıntısını uygula.", "17", "c² = 8² + 15² = 64 + 225 = 289 olduğundan c = √289 = 17 bulunur.")
            ]),

        Topic("tyt-geo-10", "tyt-geometri", "Üçgende Benzerlik ve Eşlik",
            "Benzer üçgen kuralları, benzerlik oranı; alan ve çevre ilişkileri.",
            "Benzerliği kurar, oranları kullanarak bilinmeyen uzunlukları hesaplarsın.",
            "Pisagor Bağıntısı.",
            "Benzer üçgenlerde karşılıklı açılar eşit, kenarlar orantılıdır. Benzerlik kuralları: A.A. (iki açı), K.A.K. (bir kenar ve iki komşu açı), K.K.K. (üç kenar). Benzerlik oranı k ise: kenarlar oranı k, çevreler oranı k, alanlar oranı k², yükseklikler oranı k'tir.\n\nKesişen bağıntılar: bir doğrunun iki paraleli kesmesi sonucu oluşan parçalar orantılıdır. Üçgenin içinde paralel çizilen doğru, küçük üçgeni büyük üçgenle benzer yapar: taban parçaları orantılıdır.\n\nİki üçgenin benzerliği üç koşulla kurulabilir: K.A.K. (kenar-açı-kenar), A.A.A. (üç açı eşitliği) ve K.K.K. (üç kenarın oranı eşitliği). Benzer üçgenlerde çevreler ve kenarlar benzerlik oranıyla, alanlar bu oranın karesiyle değişir. Eşlik için ise üç kenar ve üç açının karşılıklı olarak eşit olması gerekir; K.K.K. eşlik için yeterli değildir.",
            "Örnek 1: Benzerlik oranı 2:3 ise alan oranı 4:9'dur.\nÖrnek 2: Üçgende tabana paralel doğru: küçük/büyük taban oranı = kenar oranı.\nÖrnek 3: Bir kenarı 6 cm, oranı 1/3 olan benzerde karşılıklı kenar 18 cm.",
            "• Alan oranında oranı karele.\n• Karşılıklı kenarları doğru eşleştir.\n• Benzerlikte açılar eşit, kenarlar orantılıdır.\n• Benzerlikte alanlar oranın karesiyle, eşlikte tüm kenar ve açılar birebir eşittir.",
            "• Alan oranını k ile verip karelememek.",
            "Benzerlik oranı verilen üçgende eksik kenarı hesaplayınız.", 10, 30,
            ["mebi", "ogm-yks"],
            [
                Q("Benzerliği K.A.K. ile kuran üçgende hangisi doğrudur?", "Alanlar eşittir", "Karşılıklı kenarlar orantılıdır", "Çevreler eşittir", "Yükseklikler eşittir", "B", "Benzerlikte kenarlar orantılı, açılar eşittir."),
                Q("Benzerlik oranı 2:3 olan üçgenlerin alan oranı kaçtır?", "2:3", "4:9", "8:27", "6:9", "B", "Alanlar oranı, kenarlar oranının karesidir: 4:9."),
                Q("Benzer üçgenlerde çevreler oranı nasıl verilir?", "Karekare", "Kenarlar oranı gibi doğrudan", "Ters çevrilmiş", "Her zaman 1:1", "B", "Çevre, bir boyutlu olduğu için oran doğrudur."),
                Q("Hangi koşul iki üçgenin eş olduğunu garanti eder?", "İki açı eşitliği", "Üç kenarın karşılıklı eşitliği", "Bir kenarın eşitliği", "Alanların eşitliği", "B", "K.K.K. koşulu üç kenarın karşılıklı eşitliğini gerektirir; bu üçgenleri eş yapar.")
            ],
            [
                E("Kenarları 4 ve 6 olan üçgene benzer, orantılı kenarı 10 olan üçgenin diğer kenarını bulunuz.", "Oran kurun.", "15.", "4/6 = 10/x → x = 15."),
                E("Benzerlik oranı 3:4 ise alan oranı kaçtır?", "Oranı kareleyin.", "9:16.", "3²:4² = 9:16."),
                E("Benzerliği A.A.A. ile kurulan iki üçgende hangisi doğrudur?", "Benzer üçgenlerde açılar eş, kenarlar orantılıdır.", "Üç açı karşılıklı eşit, kenarlar orantılıdır.", "A.A.A. benzerliği kurar: açılar eşit, kenarlar benzerlik oranıyla orantılıdır.")
            ]),

        Topic("tyt-geo-11", "tyt-geometri", "Katı Cisimlerde Hacim ve Alan",
            "Prizma, silindir, piramit ve koninin hacim-alan ilişkileri; kesitler.",
            "Katı cisimlerin hacim ve yüzey alanını formülleriyle hesaplarsın.",
            "Katı Cisimler.",
            "Prizma hacmi = taban alanı × yükseklik; silindir hacmi = πr²h, yan alan = 2πrh. Piramit hacmi = (taban alanı × yükseklik) ÷ 3; koni hacmi = πr²h ÷ 3, yan alan = πr·l (l: ana doğru).\n\nKüp: hacim a³, yüzey alanı 6a². Dikdörtgenler prizması: hacim a·b·c, alan 2(ab+bc+ac). Kesişen şekillerde kesit mantığı: yüksekliği ikiye bölen düzlem eş üçgen kesit verir. Hacim birimleri küp, alan birimleri karedir; birim dönüşümünde küp kök alınır.\n\nPrizmaların hacmi taban alanı ile yüksekliğin çarpımıdır: V = A × h. Küpün yüzey alanı 6a² olduğundan yüzey alanı 96 cm² için a² = 16, a = 4 cm bulunur; hacim o zaman a³ = 64 cm³ olur. Koninin hacmi taban alanı ile yüksekliğin çarpımının üçte biridir: V = (1/3)πr²h.",
            "Örnek 1: a=3 küp → hacim 27, alan 54.\nÖrnek 2: r=2, h=5 silindir → V = 20π.\nÖrnek 3: Taban alanı 12, h=6 piramit → V = 24.",
            "• Piramit/koni hacminde 3'e bölme unutulmaz.\n• Yan alan ile toplam alanı karıştırma.\n• Birimleri eşitle (cm³ vs m³).\n• Yüzey alandan kenarı bulmak için 6a² denklemini çöz, hacmi a³ ile hesapla.",
            "• Yüksekliği taban yüksekliğiyle karıştırmak.",
            "Verilen katı cismi modelleyip hacmini hesaplayınız.", 11, 30,
            ["mebi", "ogm-yks"],
            [
                Q("Taban alanı 12 cm², yüksekliği 6 cm olan prizmanın hacmi kaçtır?", "18", "24", "36", "72", "D", "Prizma hacmi = taban alanı × yükseklik = 12 × 6 = 72 cm³."),
                Q("Yarıçapı 2, yüksekliği 6 olan koninin hacmi kaç π?", "8", "12", "16", "24", "A", "V = πr²h/3 = π·4·6/3 = 8π."),
                Q("Küpün yüzey alanı ile hacmi eşit olan kenar uzunluğu kaçtır?", "3", "4", "6", "5", "C", "6a² = a³ → a = 6."),
                Q("Yüzey alanı 96 cm² olan küpün hacmi kaç cm³'tür?", "16", "32", "64", "96", "C", "6a² = 96 olduğundan a² = 16, a = 4 cm; hacim = 4³ = 64 cm³ olur.")
            ],
            [
                E("Taban alanı 9 cm², yüksekliği 5 cm olan piramidin hacmini bulunuz.", "Piramit formülü.", "15 cm³.", "9 × 5 ÷ 3 = 15."),
                E("r=3, h=4 silindirin taban çevresini ve hacmini yazınız.", "Çevre 2πr, hacim πr²h.", "Çevre 6π, hacim 36π.", "2π·3 = 6π; π·9·4 = 36π."),
                E("Taban alanı 8 cm², yüksekliği 6 cm olan koninin hacmini bulunuz.", "V = (1/3) × taban alanı × yükseklik.", "16 cm³", "V = (1/3) × 8 × 6 = 48 / 3 = 16 cm³ bulunur.")
            ]),

        Topic("tyt-geo-12", "tyt-geometri", "Analitik Geometri: Doğru ve Çember",
            "Doğru denklemi, iki doğru arasındaki ilişki; çemberin denklemi ve teğet.",
            "Koordinat düzleminde doğru ve çember denklemlerini kurar, kesişimleri yorumlarsın.",
            "Analitik Geometriye Giriş.",
            "Doğru denklemi: y = mx + n (eğim m, y-kesişimi n). Eğim: iki nokta için (y₂-y₁)/(x₂-x₁). Paralel doğrularda eğimler eşittir; dik doğrularda eğimler çarpımı -1'dir. Dikey doğru x = a biçimindedir, eğimi tanımsızdır.\n\nÇember: (x-a)² + (y-b)² = r²; merkez (a,b), yarıçap r. Merkez orijinse x²+y²=r². Bir noktanın çember içinde olması için (x-a)²+(y-b)² < r². Teğet, merkeze çizilen doğruya dik olan doğrudur; doğru ile çemberin kesişim sayısı 1 ise teğettir.\n\nİki doğrunun birbirine paralel olması için eğimlerinin eşit olması gerekir: m₁ = m₂. Dik doğrular için eğimlerin çarpımı -1 olur: m₁ × m₂ = -1. Merkezi (h, k), yarıçapı r olan çemberin denklemi (x - h)² + (y - k)² = r² biçimindedir; merkez orijindeyse sadeleşerek x² + y² = r² olur.",
            "Örnek 1: y = 2x + 3 → eğim 2.\nÖrnek 2: Merkezi (1,2), r=3 çemberi: (x-1)²+(y-2)²=9.\nÖrnek 3: y = 2x doğrularına dik olan eğim -1/2'dir.",
            "• Eğim hesabında koordinat sırasını bozma.\n• Diklikte eğimlerin çarpımı -1'dir (eğer ikisi de tanımlıysa).\n• Çember denklemi merkez formülünden çıkarılır.\n• Paralel doğrularda eğimler eşit, dik doğrularda eğimlerin çarpımı -1dir.",
            "• Dikey doğruya eğim atfetmek.",
            "Verilen iki noktadan geçen doğru denklemini yazınız.", 12, 30,
            ["mebi", "ogm-yks"],
            [
                Q("(1,2) ve (3,6) noktalarından geçen doğrunun eğimi kaçtır?", "1", "2", "3", "4", "B", "(6-2)/(3-1) = 4/2 = 2."),
                Q("y = 3x doğrusuna dik olan doğrunun eğimi kaçtır?", "3", "-3", "1/3", "-1/3", "D", "Dik doğrularda m₁·m₂ = -1 → m₂ = -1/3."),
                Q("Merkezi (0,0), yarıçapı 5 olan çemberin denklemi hangisidir?", "x² + y² = 25", "(x-5)² + y² = 1", "x² + y² = 5", "x + y = 25", "A", "x² + y² = r² = 25."),
                Q("y = 4x + 1 doğrusuna paralel olan doğrunun eğimi kaçtır?", "-1/4", "-4", "1/4", "4", "D", "Paralel doğruların eğimleri eşittir; paralelin eğimi de 4 olur.")
            ],
            [
                E("(2,3) ve (6,11) noktalarından geçen doğrunun eğimini bulunuz.", "m = Δy/Δx.", "2.", "(11-3)/(6-2) = 8/4 = 2."),
                E("Merkezi (2,3), yarıçapı 4 olan çemberin denklemini yazınız.", "Merkez-yarıçap formülü.", "(x-2)² + (y-3)² = 16.", "Yarıçapın karesi 16'dır."),
                E("y = 2x - 5 doğrusuna dik olan doğrunun eğimini bulunuz.", "Dik doğrularda eğimlerin çarpımı -1dir.", "-1/2", "m₁ × m₂ = -1 olduğundan m₂ = -1 / 2 = -1/2 bulunur.")
            ]),

        Topic("tyt-fiz-09", "tyt-fizik", "Elektrik Devreleri: Akım, Gerilim ve Direnç",
            "Ohm yasası, seri ve paralel direnç bağlantıları, devrede akım-gerilim dağılımı.",
            "Ohm yasasını uygular; seri/paralel devrede direnç, akım ve gerilimi hesaplarsın.",
            "Elektrik ve Manyetizma.",
            "Ohm yasası: V = I·R. Seri bağlantıda dirençler toplanır (R = R₁+R₂), her dirençten geçen akım eşittir, gerilim dirençle orantılı paylaşılır. Paralel bağlantıda tersler toplanır (1/R = 1/R₁+1/R₂), dirençler üzerindeki gerilim eşittir, akımlar toplanır.\n\nGüç: P = V·I = I²R = V²/R. Seri devrede kesilen tek bir yol tüm devreyi durdurur; paralel devrede bir kol koparsa diğerleri çalışır. Ölçü aletleri: ampermetre seri, voltmetre paralel bağlanır. Dirençlerin birimi ohm (Ω), akım amper (A), gerilim volt (V).\n\nElektrik devrelerinde akım, gerilim ve direnç birbirine bağlıdır. Seri bağlı dirençlerde akım her noktada aynıdır ve gerilim dirençler arasında paylaşılır. Paralel bağlı dirençlerde ise her bir kolu aynı gerilim besler. Devrenin toplam direnci, eşdeğer direnç bulunarak hesaplanır.",
            "Örnek 1: 6 V'luk pil, 3 Ω direnç → I = 2 A.\nÖrnek 2: 2 Ω ve 4 Ω seri → R = 6 Ω.\nÖrnek 3: 2 Ω ve 4 Ω paralel → 1/R = 1/2+1/4 → R = 1,33 Ω.",
            "• Seride akım eşit, paralelde gerilim eşittir.\n• Ampermetre seri, voltmetre paralel bağlanır.\n• Seri devrede gerilim dirençler arasında bölünür, paralel devrede ise her kol aynı gerilimi alır.",
            "• Seri dirençleri toplarken paralel kuralı karıştırmak.",
            "Verilen devrede eksik büyüklüğü hesaplayınız.", 9, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("6 V gerilim, 3 Ω dirençli devrede akım kaç amperdir?", "0,5", "1", "2", "18", "C", "I = V/R = 6/3 = 2 A."),
                Q("2 Ω ve 6 Ω direnç paralel bağlanırsa eşdeğer direnç kaçtır?", "8", "1,5", "12", "0,5", "B", "1/R = 1/2 + 1/6 = 4/6 → R = 1,5 Ω."),
                Q("Ampmetre devreye nasıl bağlanır?", "Paralel", "Seri", "Toprak hattına", "Kaynağa paralel", "B", "Akımı ölçmek için akımın tamamı aletten geçmelidir: seri."),
                Q("İki direncin seri bağlandığı bir devrede kaynak gerilimi ile ilgili hangisi doğrudur?", "Gerilim yalnızca ilk dirence uygulanır", "Her iki direnç de tam gerilimi alır", "Gerilim dirençler arasında bölünür", "Gerilim hiç bölünmez", "C", "Seri devrede aynı akım geçer ve kaynak gerilimi dirençler üzerindeki gerilimlerin toplamına eşittir; yani gerilim dirençler arasında bölünür. Doğru cevap C'dir.")
            ],
            [
                E("12 V'lik kaynaktan geçen, 4 Ω dirençli devrenin akımını bulunuz.", "Ohm yasası.", "3 A.", "I = V/R = 12/4 = 3 A."),
                E("Seri bağlı 3 Ω ve 5 Ω dirençlerin eşdeğerini bulunuz.", "Seri kuralı.", "8 Ω.", "R = 3 + 5 = 8 Ω."),
                E("Paralel bağlı iki lambadan biri söndüğünde diğer lamba söner mi? Açıklayınız.", "Paralel kolların birbirinden bağımsız olduğunu düşünün.", "Hayır, diğer lamba yanmaya devam eder.", "Paralel bağlı kollar birbirinden bağımsızdır; bir kolun kesilmesi diğer koldan geçen akımı engellemez, bu yüzden diğer lamba yanmaya devam eder.")
            ]),

        Topic("tyt-fiz-10", "tyt-fizik", "Basit Makineler ve Makine Verimi",
            "Kaldıraç, eğik düzlem, makara; kuvvet kazancı ve verim hesapları.",
            "Basit makinelerin işlevini açıklar; kuvvet kazancı ve verimi hesaplarsın.",
            "Isı, Güç ve Enerji.",
            "Basit makineler işi kolaylaştırır ama enerji kaybetmez. Kaldıraç: F₁·d₁ = F₂·d₂ (moment dengesi); kazanç = yük kolu / güç kolu. Eğik düzlem: güç kolu uzadıkça gereken kuvvet azalır. Sabit makara: kuvveti değiştirmez, yönü değiştirir; hareketli makara kazançtır.\n\nVerim = (faydalı iş / verilen iş) × 100. Hiçbir makarada enerji korunumu gereği verim %100'ü aşamaz; sürtünme nedeniyle her zaman daha azdır. Kuvvet kazancı arttıkça mesafe kazancı artar; ikisinin çarpımı her zaman ≥ 1 (sürtünmesizde = 1).\n\nBasit makineler, kuvveti veya mesafeyi kazandırmak için kullanılan araçlardır. Kaldıraç, makara ve eğik düzlem en çok kullanılan basit makinelerdir. Basit makineler iş kazandırmaz, yalnızca kuvvet veya mesafe kazancı sağlar. Sürtünme nedeniyle her makinenin verimi yüzde yüzün altındadır.",
            "Örnek 1: 1 m kolu olan kaldıraca 2 m mesafede 60 kg asılırsa, 2 m kollu diğer uçta 120 kg taşınır.\nÖrnek 2: 500 J iş ile 400 J faydalı iş → verim %80.\nÖrnek 3: Hareketli makarada kuvvet yarıya iner, mesafe ikiye katlanır.",
            "• Makine enerji yaratmaz, yalnızca kuvmet/mesafe takası yapar.\n• Verim her zaman ≤ %100.\n• Basit makineler iş kazandırmaz, yalnızca kuvvet ya da mesafe kazancı sağlar.",
            "• Kuvlet kazancını verim sanmak.",
            "Kaldıraçta verilen yük ve kollardan gereken kuvveti hesaplayınız.", 10, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Bir basit makinede kuvvet kazancı 4 ise, 10 N luk yükü kaldırmak için gereken kuvvet?", "2,5 N", "40 N", "14 N", "0,4 N", "A", "F = yük / kazanç = 10/4 = 2,5 N."),
                Q("500 J enerji verilen makineden 450 J faydalı iş elde edilirse verim kaçtır?", "%90", "%10", "%50", "%110", "A", "Verim = 450/500 × 100 = %90."),
                Q("Sürtünmesiz basit makarada aşağıdakilerden hangisi değişir?", "Toplam enerji", "Kuvvet ve mesafe", "Yapılan iş", "Güç", "B", "Enerji korunur; kuvvet ile mesafe arasında takas olur."),
                Q("Basit makineler için hangisi doğrudur?", "İş kazandırırlar", "Enerji yok ederler", "Kuvvet kazancı sağlarlar fakat iş kazandırmazlar", "Sürtünme olmasa da verimleri daima eksiktir", "C", "Basit makineler enerjiyi yok etmez; giriş işi ile faydalı iş eşit olduğundan iş kazandırmazlar. Yalnızca daha az kuvvetle daha uzun mesafede iş yapmayı sağlarlar. Doğru cevap C'dir.")
            ],
            [
                E("Kaldıraçta 0,5 m güç kolu ile 2 m yük kolunda 40 kg taşıyan kuvveti bulunuz.", "Moment dengesi.", "10 kg.", "F = 40 × 0,5/2 = 10 kg."),
                E("400 J iş verilip 300 J faydalı iş elde edilen makinenin verimini bulunuz.", "Verim formülü.", "%75.", "300/400 × 100 = %75."),
                E("Bir basit makinede giriş işi ile faydalı iş arasındaki ilişki nedir? Neden?", "Enerjinin yok olmadığını, yalnızca biçim değiştirdiğini hatırlayın.", "Sürtünme yoksa birbirine eşittir.", "Enerji dönüşümünde enerji yok olmaz; sürtünme olmadığında harcanan giriş işi tamamen faydalı işe dönüşür. Sürtünme varsa bir kısmı ısı enerjisine aktarılır ve verim yüzde yüzün altına iner.")
            ]),

        Topic("tyt-fiz-11", "tyt-fizik", "Dünya'nın Yapısı ve Hareketleri",
            "Yer'in katmanları, günlük ve yıllık hareketlerin sonuçları; mevsim ve zaman farkları.",
            "Dünya'nın hareketlerini ve sonuçlarını açıklar; zaman/mevsim sorularını çözersin.",
            "Fizik Bilimine Giriş ve Madde.",
            "Yer'in katmanları: kabuk, manto, dış çekirdek, iç çekirdek. Günlük hareket (kendi ekseni etrafında, batıdan doğuya, 24 saat) gece-gündüzü; yıllık hareket (Güneş çevresinde, ~365 gün, eksen 23,5° eğik) mevsimleri oluşturur.\n\nEksenin eğikliği olmasaydı mevsim olmazdı; her yerde aynı gün süresi olurdu. Yaz gündönümünde (21 Haziran) Kuzey Yarım Küre Güneş'e en yakın, kuzey kutup dairesi ışık alır; kış gündönümünde (21 Aralık) tersi olur. Ekvator'da her zaman gün ile gece eşittir. Güneş ışınlarının geliş açısı, yüzeydeki ısıyı belirler: dik gelen ışın daha yoğundur.\n\nDünya kendi ekseni etrafında batıdan doğuya doğru döner. Bu dönüş sayesinde güneş her gün doğudan doğar ve batıdan batar. Gezegenin Güneş çevresinde dolanması ile eksenin eğik olması birlikte mevsimlerin oluşmasını sağlar. Bu yüzden aynı yarımkürede mevsimler yaklaşık altı ayda bir değişir.",
            "Örnek 1: 21 Haziran'da Türkiye'de en uzun gün.\nÖrnek 2: Eksen eğik olmasaydı mevsim olmazdı.\nÖrnek 3: Sabahın erken saatinde doğu kıyıları önce ısınır.",
            "• Günlük hareket → gece-gündüz; yıllık hareket → mevsim.\n• Eksen eğikliği mevsimlerin nedenidir.\n• Dünya kendi ekseni etrafında batıdan doğuya döndüğü için güneş doğudan yükselip batıdan batar.",
            "• Mevsimleri Dünya'nın Güneş'e uzaklığıyla açıklamak (fark neredeyse önemsizdir).",
            "Verilen tarihte hangi yarı kürede mevsimi belirleyiniz.", 11, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Mevsimlerin oluşmasının temel nedeni nedir?", "Dünya'nın günlük hareketi", "Eksenin 23,5° eğik olması", "Dünya'nın Güneş'e uzaklığının değişmesi", "Ay'ın çekimi", "B", "Eğik eksen, ışınların geliş açısını yıl boyunca değiştirir."),
                Q("21 Haziran'da Kuzey Yarım Küre'de hangi olay yaşanır?", "Kış gündönümü", "Yaz gündönümü", "Ekinoks", "Güneş tutulması", "B", "Kuzey Yarım Küre Güneş'e en yakındır; gün en uzundur."),
                Q("Dünya'nın kendi ekseni etrafındaki hareketi hangi olayları oluşturur?", "Mevsimleri", "Gece ve gündüzü", "Ay tutulmalarını", "Gelgitleri", "B", "24 saatlik dönüş, gece-gündüz döngüsünün nedenidir."),
                Q("Güneşin her gün doğudan görünüp batıdan kaybolmasının nedeni nedir?", "Dünya'nın kendi ekseni etrafında batıdan doğuya dönüşü", "Dünya'nın Güneş çevresinde dolanması", "Eksenin eğik olması", "Güneş'in hareket etmesi", "A", "Dünya kendi ekseni etrafında batıdan doğuya döndüğü için yeryüzündeki gözlemciye göre güneş doğudan doğar ve batıdan batar. Doğru cevap A'dir.")
            ],
            [
                E("Eksen eğik olmasaydı Dünya'da ne olurdu?", "Eksen-ışın ilişkisi.", "Mevsimler oluşmaz, her yerde aynı gün süresi olurdu.", "Işınların geliş açısı yıl boyunca değişmezdi."),
                E("Mevsimlerin Güneş'e uzaklıkla açıklanamayacağını iki cümleyle yazınız.", "Uzaklık farkı ve eksen.", "Dünya'nın yörüngesi eliptik olsa da uzaklık farkı ısıyı belirleyecek düzeyde değildir; ayrıca uzaklık yıl boyunca neredeyse sabitken mevsim döngüsü değişir.", "Asıl belirleyici, eğik eksen nedeniyle ışınların geliş açısıdır."),
                E("21 Haziran tarihinde Güney Yarım Küre'de hangi mevsim yaşanır?", "Eksen eğikliği nedeniyle iki yarım kürede mevsimler zıt olarak yaşanır.", "Kış mevsimi yaşanır.", "21 Haziran'da kuzey yarısı Güneş'e daha dik baktığı için yaz, güney yarısı ise ışıkları daha eğik aldığı için kış mevsimini yaşar.")
            ]),

        Topic("tyt-fiz-12", "tyt-fizik", "Sesin Özellikleri ve İnsan Kulağı",
            "Sesin yayılması, frekans-başlık ilişkisi; yankı ve gürültü; kulak yapısı.",
            "Sesin frekans ve genlik özelliklerini açıklar; kulakta ses yolculuğunu tanırsın.",
            "Dalga Hareketleri.",
            "Ses, mekanik bir dalgadır ve madde ortamında yayılır; boşlukta yayılmaz. Frekans (Hz) başlığı, genlik sesin şiddetini belirler. İnsan kulağı 20 Hz – 20.000 Hz aralığını duyar; altında infrason, üstünde ultrason vardır.\n\nYankı, sesin yüzeylerden geri dönmesidir; kapalı alanda yankı süresi uzar. Gürültü, istenmeyen sestir. Kulak yolculuğu: ses → kulak kepçesi → dış kulak yolu → zar → kemikçikler → iç kulak (salyangoz) → işitsel sinir → beyin. Sesin hızı havada ~343 m/s, suda daha fazladır; ortamın sıcaklığı arttıkça hız artar.\n\nSes, cisimlerin titreşimiyle oluşan bir dalga hareketidir. Sesin yayılabilmesi için bir ortam gereklidir; çünkü ses dalgaları madde taneciklerini titreştirerek ilerler. Sesin şiddeti ile başlığı birbirinden farklı büyüklüklerdir. Gürültü, insan kulağına zarar verebilen istenmeyen seslerdir.",
            "Örnek 1: 1000 Hz ton, 500 Hz tonun başlığı iki katıdır.\nÖrnek 2: Gök gürültüsü yankıdır (sesin bulutlardan yansıması).\nÖrnek 3: Salyangozdaki algı, sinyali sinire iletir.",
            "• Frekans → başlık, genlik → şiddet.\n• Ses madde ortamında yayılır.\n• Ses bir ortam olmadan yayılmaz, çünkü titreşim madde tanecikleriyle taşınır.",
            "• Frekansı genlikle karıştırmak.",
            "Ses dalgasının bir ortamdan diğerine geçişini açıklayınız.", 12, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sesin başlığını belirleyen büyüklük nedir?", "Genlik", "Frekans", "Hız", "Enerji", "B", "Frekans, birim zamandaki titreşim sayısıdır; başlığı belirler."),
                Q("İnsan kulağının duyma aralığı nedir?", "20 – 20.000 Hz", "0 – 100 Hz", "1000 – 5000 Hz", "20.000 – 40.000 Hz", "A", "Bu aralığın altı infrason, üstü ultrason olarak adlandırılır."),
                Q("Ses hangi ortamda daha hızlı yayılır?", "Boşlukta", "Havada", "Suda", "Yayılma hızı hep aynıdır", "C", "Ortamın yoğunluğu arttıkça sesin hızı artar; boşlukta hiç yayılmaz."),
                Q("Sesin boşlukta yayılamamasının sebebi nedir?", "Ortamda titreşimi aktaracak madde taneciği bulunmadığı için", "Ses çok hızlı olduğu için", "Ses enerjisinin yok olduğu için", "Frekansın sıfıra düştüğü için", "A", "Ses dalgaları madde taneciklerinin titreşimiyle ilerler; boşlukta tanecik olmadığı için titreşim aktarılamaz ve ses yayılmaz. Doğru cevap A'dir.")
            ],
            [
                E("440 Hz ve 220 Hz seslerin başlık oranını yazınız.", "Frekans oranı.", "2:1.", "440/220 = 2."),
                E("Sesin kulakta izlediği yolu sıralayınız.", "Kepçe→zar→kemikçik→salyangoz.", "Kulak kepçesi → dış kulak yolu → kulak zarı → kemikçikler → iç kulak (salyangoz) → işitsel sinir → beyin.", "Salyangozdaki tüyler titreşimi elektriksel sinyale çevirir."),
                E("Gürültü kirliliğinin insan sağlığına iki zararını yazınız.", "Gürültünün yalnızca işitme üzerinde değil, sinir sistemi üzerinde de etkisi olduğunu düşünün.", "İşitme kaybı ve uyku bozukluğu.", "Aşırı ve sürekli gürültü kulak zarını ve işitme sinirini yorarak işitme kaybına yol açabilir; ayrıca stres, sinirlilik ve uyku düzeninde bozulmalara neden olur.")
            ]),

        Topic("tyt-kim-09", "tyt-kimya", "Mol Kavramı ve Hesaplamalar",
            "Avogadro sayısı, mol kütlesi; kütle-mol-parçacık sayısı ilişkileri.",
            "Mol kavramını kullanarak kütle ve parçacık sayısı hesaplarsın.",
            "Kimyasal Denklemler ve Tepkime Türleri.",
            "Mol, 6,02×10²³ parçacık (Avogadro sayısı) içeren madde miktarıdır. Mol kütlesi, molar kütle (g/mol) sayısına eşittir: suyun molar kütlesi 18 g/mol ise 1 mol su 18 g'dır. İlişki: kütle (g) = mol × molar kütle; parçacık sayısı = mol × NA.\n\nGazlarda aynı sıcaklık-basınçta eşit moldeki gazların hacimleri eşittir (Avogadro yasası); standart koşulda 1 mol gaz 22,4 L kaplar. Kimyasal denklemlerde katsayılar mol oranını verir: 2H₂ + O₂ → 2H₂O denkleminde 2 mol H₂, 1 mol O₂ ile tepkimeye girer.\n\nMol kavramı, madde miktarını parçacık sayısıyla ilişkilendirir. Bir maddenin kütlesi mol kütlesine bölünerek mol sayısı bulunur: n = kütle / mol kütlesi. Ters işlemde mol sayısı mol kütlesi ile çarpılır: kütle = n × mol kütlesi. Mol kütlesi, atom kütlelerinin toplamıdır ve gram/mol birimindedir.",
            "Örnek 1: 36 g su = 36/18 = 2 mol.\nÖrnek 2: 0,5 mol CO₂ = 0,5 × 6,02×10²³ = 3,01×10²³ molekül.\nÖrnek 3: 2 mol O₂, standartta 44,8 L'dir.",
            "• Mol, kütle ile parçacık sayısı arasında köprüdür.\n• Katsayılar mol oranını verir, kütle oranını değil.\n• Molden kütleye geçerken mol sayısı ile mol kütlesini çarp.",
            "• Mol ile gramı doğrudan eşitlemek (molar kütle gerekli).",
            "Verilen kütleyi mola, moli parçacık sayısına çeviriniz.", 9, 30,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("36 g su kaç mol eder? (H:1, O:16)", "1", "2", "18", "36", "B", "Suyun molar kütlesi 18 g/mol → 36/18 = 2 mol."),
                Q("1 mol karbondioksitte kaç molekül bulunur?", "3,01×10²³", "6,02×10²³", "12,04×10²³", "6,02×10²²", "B", "1 mol, Avogadro sayısı kadar molekül içerir."),
                Q("Standart koşulda 2 mol oksijen gazının hacmi kaçtır?", "11,2 L", "22,4 L", "44,8 L", "2,24 L", "C", "1 mol gaz standartta 22,4 L → 2 mol = 44,8 L."),
                Q("2 mol demir kaç gramdır? (Fe = 56 g/mol)", "56 g", "112 g", "224 g", "28 g", "B", "Kütle = 2 mol × 56 g/mol = 112 g bulunur.")
            ],
            [
                E("44 g CO₂ kaç moldur? (C:12, O:16)", "Molar kütleyi bulun.", "1 mol.", "CO₂ molar kütlesi 44 g/mol → 44/44 = 1 mol."),
                E("0,2 mol O₂'deki oksijen atomu sayısını bulunuz.", "Atom sayısı = mol × NA × atom sayısı.", "2,408×10²³ atom.", "0,2 × 6,02×10²³ × 2 = 2,408×10²³."),
                E("3 mol karbondioksit kaç gramdır? (C = 12, O = 16)", "Önce CO₂nin mol kütlesini bul.", "132 g", "CO₂ mol kütlesi = 12 + 2 × 16 = 44 g/mol; kütle = 3 × 44 = 132 g bulunur.")
            ]),

        Topic("tyt-kim-10", "tyt-kimya", "Karışımların Ayrılma Yöntemleri",
            "Süzme, santrifüj, damıtma, kromatografi ve buharlaşmanın uygulama alanları.",
            "Karışımın bileşenlerine göre doğru ayrılma yöntemini seçersin.",
            "Karışımlar ve Derişim.",
            "Katı-katı karışımlar: süzme (çözünmeyen katı), santrifüj (hızlı dönme), mıknatıs (manyetik bileşen), kromatografi (çözünürlük farkı). Sıvı-sıvı: kaynama noktası farkı ile damıtma (su + alkol), ayıklama (üstüne dökme), ekstre edici madde ile ayırma. Sıvı-katı: süzme + buharlaştırma.\n\nSaf madde ve karışımlar ayırt edilir: saf maddenin sabit kaynama noktası vardır, karışımların aralığı vardır. Damıtma ile su ve tuz ayrılır (su buharlaşır, tuz kalır); kum ve tuz sudaki farklı çözünürlükleriyle ayrılabilir. Yöntem seçerken bileşenlerin fiziksel özellik farkları (kaynama, çözünürlük, manyetiklik) esastır.\n\nKarışımlar, bileşenlerin fiziksel özelliklerine göre ayrılır. Boyut farkı olan katılar eleme, erime noktası farkı olan sıvılar damıtma, suda çözünmeyen katılar süzme, manyetik olanlar mıknatıs ile ayrılır. Bir karışımı ayırırken her yöntemin uygulanabilirliği maddelerin durumuna ve özellik farkına bağlıdır; erime noktası yakın sıvılarda damıtma yerine diğer yöntemler tercih edilir.",
            "Örnek 1: Kum-tuz su karışımı: önce süzme, sonra buharlaştırma.\nÖrnek 2: Su-alkol: damıtma.\nÖrnek 3: Demir tozu-çay yaprağı: mıknatıs.",
            "• Yöntem, karışımın bileşenlerinin özellik farkına göre seçilir.\n• Saf maddenin kaynama noktası sabittir.\n• Tane büyüklüğü farkını eleme, erime noktası farkını damıtma ile ayır.",
            "• Karışımları saf maddeyle karıştırmak.",
            "Verilen karışımı ayırmak için en uygun yöntemi seçiniz.", 10, 30,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Suda çözünmeyen kum ile tuz nasıl ayrılır?", "Damıtma", "Süzme ve buharlaştırma", "Mıknatıs", "Kromatografi", "B", "Kum süzülür, süzüntü buharlaştırılınca tuz kalır."),
                Q("Su ve alkol karışımı hangi yöntemle ayrılır?", "Süzme", "Damıtma", "Mıknatıs", "Santrifüj", "B", "Kaynama noktası farkı damıtmada kullanılır."),
                Q("Aşağıdakilerden hangisi saf maddenin özelliğidir?", "Sabit kaynama noktası", "Değişken bileşim", "Birden fazla faz içerir", "Çözünemez", "A", "Saf maddelerin sabit erime ve kaynama noktaları vardır."),
                Q("Büyük ve küçük taneli katı karışımı hangi yöntemle ayrılır?", "Damıtma", "Eleme", "Mıknatıs", "Kaynatma", "B", "Taneler boyut bakımından farklı olduğundan eleme yöntemi uygulanır.")
            ],
            [
                E("Demir tozu, kum ve tuzdan oluşan karışımı ayırma sırasını yazınız.", "Mıknatıs → süzme → buharlaştırma.", "Önce mıknatısla demir, sonra süzme ile kum ayrılır, süzüntü buharlaştırılınca tuz kalır.", "Her adım bir fiziksel özellik farkını kullanır."),
                E("Damıtmanın kullanılamayacağı durumu açıklayınız.", "Kaynama noktası farkı gerekli.", "Kaynama noktaları birbirine çok yakın olan sıvılarda verimsizdir.", "Ayrılma, özellik farkına dayanır."),
                E("Mıknatısla ayrmanın hangi karışımlarda kullanılabileceğini açıklayınız.", "Maddenin manyetik özelliğini düşün.", "Demir içeren katı karışımlarda.", "Bileşenlerden biri manyetik özellik gösteriyorsa mıknatıs ile ayrılır; örneğin demir tozu ile kum karışımı.")
            ]),

        Topic("tyt-kim-11", "tyt-kimya", "Yanma ve Korozyon: Oksitlenme Tepkimeleri",
            "Yanma türleri, yakıt-oksijen ilişkisi; paslanma ve korozyonun önlenmesi.",
            "Yanma tepkimesini denkleştirir; korozyonu açıklar ve önleme yöntemlerini seçersin.",
            "Asitler, Bazlar ve Tuzlar.",
            "Yanma, madde ile oksijenin ısı ve ışık vererek tepkimeye girmesidir: C + O₂ → CO₂. Tam yanmada ürün CO₂ ve H₂O; kısmi yanmada CO ve is oluşur (karbon monoksit zehirlidir). Yanma için yakıt, oksijen ve tutuşturucu gerekir; alevin sıcaklığı yakıtın cinsine bağlıdır.\n\nKorozyon, metallerin oksijen-su ile bozulmasıdır: 4Fe + 3O₂ + 6H₂O → 4Fe(OH)₃ (pas). Önleme: boyalı-kaplamalı yüzey, yağlama, galvanizleme (çinko kaplama), alaşım yapmak (paslanmaz çelik = krom+nikel), akkor korumak (aktif koruma). Korozyon ekonomik kayıp ve güvenlik sorunudur.\n\nYanma, maddeyle oksijenin tepkimesidir ve hızına göre yavaş veya hızlı olur. Hızlı yanmada alev görülür, yüksek ısı ve ışık çıkar: kağıdın yanması. Yavaş yanmada alev yoktur, ısı yavaş salınır: demirin paslanması. Tam yanmada ürün karbondioksit ve su olur; kısmi yanmada karbon monoksit oluşur ve zehirlenmeye yol açar.",
            "Örnek 1: 2H₂ + O₂ → 2H₂O (tam yanma).\nÖrnek 2: Galvanizli demir çubukta çinko oksijeni kendisi bağlar.\nÖrnek 3: Paslanmaz çelikte krom oksit tabakası koruyucudur.",
            "• Yanmada oksijen ürünün bileşenidir.\n• Korozyon için hem su hem oksijen gerekir.\n• Alevli ve hızlı olan yanmadır; alevsiz ve yavaş olan korozyon gibi süreçlerde ışık yayılmaz.",
            "• Kısmi yanmayı tam yanma sanmak (CO zehirlidir).",
            "Verilen metali korozyondan koruma yöntemini seçip gerekçelendiriniz.", 11, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Tam yanma sonucu oluşan ürünler hangileridir?", "CO ve is", "CO₂ ve H₂O", "O₂ ve H₂", "C ve O₂", "B", "Karbon ve hidrojen tam yanmada CO₂ ve suya dönüşür."),
                Q("Paslanmayı önlemek için en yaygın yöntem hangisidir?", "Yüzeyi yağlamak", "Suda bekletmek", "Asitli ortamda tutmak", "Havayı tamamen kesmek", "A", "Boyama, yağlama ve kaplama su-oksijen temasını keser."),
                Q("Korozyonun oluşması için hangi iki bileşen gerekir?", "Su ve oksijen", "Su ve tuz", "Tuz ve asit", "Oksijen ve azot", "A", "Islak hava (su + O₂) paslanmayı hızlandırır."),
                Q("Aşağıdakilerden hangisi yavaş yanmaya örnektir?", "Kağıdın yanması", "Benzinin yanması", "Demirin paslanması", "Gazozun tutuşturulması", "C", "Demirin paslanması alevsiz, yavaş gerçekleşen bir oksitlenme yani yavaş yanmadır.")
            ],
            [
                E("Kısmi yanma neden tehlikelidir?", "CO özellikleri.", "Karbon monoksit renksiz ve kokusuz, kanla bağlanıp zehirlenmeye yol açar.", "Tespit edilmesi zordur; soba/bacasız ortamlarda birikir."),
                E("Galvanizlemenin koruma prensibini açıklayınız.", "Çinkonun rolü.", "Çinko, demirden daha aktif olduğu için kendisi oksitlenerek altındaki metali korur.", "Kaplama çizilse bile koruma sürer."),
                E("Hızlı yanma ile yavaş yanmayı iki yönüyle karşılaştırınız.", "Alev, süre ve ısı üzerinden.", "Hızlı yanmada alev ve şiddetli ısı vardır; yavaş yanmada alev yoktur.", "Hızlı yanma kısa sürede alev ve yüksek ısı verir; yavaş yanma süresiz, alevsiz ve yavaş ısınma şeklinde ilerler.")
            ]),

        Topic("tyt-kim-12", "tyt-kimya", "Gıda, İlaç ve Temizlik Maddelerinde Kimya",
            "Gıda katkıları, etiket okuma; sabun-deterjan farkı; ilaç bileşenleri.",
            "Günlük ürünlerin etiketini okur, temizlik maddelerinin kimyasını açıklarsın.",
            "Kimya Bilimi ve Laboratuvar Güvenliği.",
            "Gıda etiketlerinde besin değeri, katkı maddeleri ve son kullanma tarihi bulunur; katkı maddeleri (koruyucu, renklendirici, tat verici) dozunda kullanıldında güvenlidir. Tuz, şeker, sirke doğal koruyuculardır.\n\nSabun, yağın bazla tepkimesiyle (saponifikasyon) üretilir ve sert suda köpük yapmaz; deterjan sentetiktir ve sert suda da etkilidir. Temizlikte asitler (limon sirke) kireci çözer, bazlar (kül, sodalı sabun) yağı çözer. İlaçlarda etken madde ile yardımcı maddeler ayrılır; etken madde tedavi edici bileşendir, doz aşımı toksiktir.\n\nGıda katkı maddeleri koruyucu, renklendirici, tatlandırıcı gibi işlevlere ayrılır. Koruyucu maddeler gıdanın bozulmasını geciktirir ve mikroorganizmaların üremesini engeller. İlaçlarda ise etken madde hastalığı iyileştiren, yardımcı madde ise şekillendirici ve taşıyıcı görevi gören bileşendir. Her katkı maddesinin kullanım amacı etikette belirtilmek zorundadır.",
            "Örnek 1: Saponifikasyon: yağ + NaOH → sabun + gliserol.\nÖrnek 2: Kireçli yüzeyi sirke (asetik asit) çözer.\nÖrnek 3: Parasetamol etken maddesi, yardımcı madde olarak dolgu kullanılır.",
            "• Temizlik maddesinin işlevi asit/baz özellikle açıklanır.\n• Etiketteki katkı maddesi dozu önemlidir.\n• Gıdada bozulmayı geciktiren katkı koruyucudur; ilacı iyileştiren bileşen etken maddedir.",
            "• Sabunu deterjanla eşitlemek.",
            "Bir ürün etiketini okuyup aktif bileşeni belirleyiniz.", 12, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sabunun üretilmesinde kullanılan tepkime hangisidir?", "Saponifikasyon", "Fotosentez", "Hidroliz", "Oksidasyon", "A", "Yağın bazla tepkimesi sabun ve gliserol verir."),
                Q("Kireç lekesini hangi madde çözer?", "Baz", "Asit (ör. sirke)", "Tuz", "Su", "B", "Kireç (CaCO₃) asitlerle tepkimeye girip çözünür."),
                Q("Sert suda köpük yapmayan temizlik maddesi hangisidir?", "Sabun", "Deterjan", "Şampuan", "Alkol", "A", "Sabun, sert sudaki kalsiyum/magnezyumla çöker."),
                Q("Gıdaların bozulmasını geciktiren katkı maddesine ne denir?", "Koruyucu", "Renklendirici", "Kabartıcı", "Tatlandırıcı", "A", "Mikroorganizma üremesini ve bozulmayı geciktiren katkı maddeleri koruyucu olarak adlandırılır.")
            ],
            [
                E("İlaç etken maddesi ile yardımcı maddeyi ayırarak örnek veriniz.", "Tedavi eden vs taşıyan.", "Etken madde tedavi eder (ör. parasetamol), yardımcı madde dozajı ve dayanıklılığı sağlayan dolgudur.", "Etken madde doz aşımında toksik olabilir."),
                E("Sert suda neden deterjan tercih edilir?", "İyon etkileşimi.", "Deterjan iyonları sert su tuzlarıyla çökmez, etkisini korur.", "Sabun kalsiyum ile çöker ve etkisini kaybeder."),
                E("Bir ilacın içindeki etken maddenin görevini örnek vererek yazınız.", "Etken madde ile yardımcı maddeyi ayır.", "Hastalığı iyileştiren maddedir.", "Örneğin ağrı kesicinin etken maddesi ağrıya etki eder; yardımcı madde ise hapın şeklini ve dağılmasını sağlar.")
            ]),

        Topic("tyt-bio-09", "tyt-biyoloji", "Hücrede Madde Geçişi",
            "Difüzyon, ozmoz, aktif taşıma; zarın geçirgenliği ve bu olayların günlük hayattaki örnekleri.",
            "Madde geçişi olaylarını ayırır; hücrenin homeostazını bu kavramlarla açıklarsın.",
            "Hücre Yapısı ve Organeller.",
            "Difüzyon: maddelerin yoğunluk farkına göre yayılması, enerji gerektirmez (parfümün yayılması). Ozmoz: suyun yarı geçirgen zar üzerinden az yoğunluktan çok yoğuna geçmesidir; bitki hücrelerinde su kaybı özsuyun çökmesini, su alması duvarın gerilmesini sağlar.\n\nGeçici taşıma (pasif): difüzyon, ozmoz, filtrasyon. Kalıcı taşıma: aktif taşıma (enerji + taşıyıcı protein, örnek: sodyum-potasyum pompası) ve veziküllü taşıma (endositoz, ekzitoz). Zarın geçirgenliği seçicidir: yağda eriyen maddeler daha kolay geçer. Bu dengeler hücrenin iç ortamını sabit tutar (homeostaz).\n\nHücre zarından madde geçişi, maddelerin özelliklerine ve enerji ihtiyacına göre değişir. Kolaylaştırılmış difüzyonda taşıyıcı proteinler geçişi hızlandırır ancak enerji harcanmaz. Bu yolda geçiş yüksek yoğunluktan düşük yoğunluğa doğru gerçekleşir. Ortam koşulları değiştiğinde hücrenin şekli de etkilenebilir.",
            "Örnek 1: Tuzlu suya konan patatesin sertleşmesi ozmozdur.\nÖrnek 2: Aksırmak hapşırma refleksi dışarı atma (ekzitoz değil, mekanik).\nÖrnek 3: Sodyum-potasyum pompası aktif taşımadır (ATP kullanır).",
            "• Pasif taşıma enerji harcamaz; aktif harcar.\n• Ozmoz yalnızca suyun hareketidir.\n• Kolaylaştırılmış difüzyonda taşıyıcı proteinler görev alır ve enerji harcanmaz.",
            "• Difüzyon ile aktif taşımayı karıştırmak.",
            "Verilen olayın pasif mi aktif mi olduğunu gerekçelendiriniz.", 9, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Sudaki şekerin kendiliğinden dağılması hangi olaydır?", "Aktif taşıma", "Difüzyon", "Endositoz", "Fotosentez", "B", "Yoğunluk farkına bağlı, enerjisiz yayılma difüzyondur."),
                Q("Bitki hücresinin çok suda patlamamasının nedeni nedir?", "Hücre zarı", "Hücre duvarı", "Vakum", "Çekirdek", "B", "Hücre duvarı basınca karşı koyar ve hücrenin şekillerini korur."),
                Q("Aşağıdakilerden hangisi aktif taşımanın özelliğidir?", "Enerji harcamaz", "Taşıyıcı protein ve enerji gerektirir", "Yalnızca suyu taşır", "Her zaman yoğunluk artısı yönündedir", "B", "Aktif taşıma, karşı koncentra gradientte ATP ile yapılır."),
                Q("Kolaylaştırılmış difüzyonun aktif taşımadan farkı nedir?", "Kolaylaştırılmış difüzyonda enerji harcanır", "Kolaylaştırılmış difüzyonda enerji harcanmaz ve geçiş yoğunluk farkına göre olur", "Kolaylaştırılmış difüzyonda madde her zaman azdan çoğa taşınır", "Kolaylaştırılmış difüzyonda taşıyıcı protein hiç kullanılmaz", "B", "Kolaylaştırılmış difüzyonda taşıyıcı veya gözenekli proteinler görev alır fakat enerji harcanmaz ve madde yoğunluk farkının olduğu yöne geçer. Enerji harcanarak azdan çoğa taşınan yol aktif taşımadır.")
            ],
            [
                E("Difüzyon ile aktif taşımayı iki cümleyle ayırınız.", "Enerji ve yön.", "Difüzyon enerjisiz ve yoğunluk artısına doğrudur; aktif taşıma enerji (ATP) harcar ve yoğunluk artısına ters hareket eder.", "Taşıyıcı proteinler aktif taşımayı sağlar."),
                E("Patates diliminin tuzlu suda neden sertleştiğini açıklayınız.", "Ozmoz yönü.", "Tuzlu su, patatesteki sudan daha yoğundur; su hücreden dışarı çıkar ve patates sertleşir.", "Su, az yoğundan çok yoğuna geçer."),
                E("Az su bulunan ortama konan bir bitki hücresinde ne olduğunu ve buna ne ad verildiğini açıklayınız.", "Suyun hücreden çıkışını düşünün.", "Hücrenin su kaybetmesi ve buna bağlı olarak plazmoliz", "Su azdan çoğa doğru hücreden çıktığında sitoplazma zardan çekilir ve çekirdek etrafında toplanır; buna plazmoliz denir, hücre zarı bütünlüğünü korur.")
            ]),

        Topic("tyt-bio-10", "tyt-biyoloji", "İnsan Fizyolojisi: Sindirim ve Dolaşım",
            "Sindirim sistemi organları ve enzimleri; kalp-damar yapısı, kan grupları ve tansiyon.",
            "Sindirim basamaklarını ve dolaşımın görevini organ ve enzimlerle ilişkilendirirsin.",
            "Hücrede Madde Geçişi.",
            "Sindirim: ağız (tükürük amilazı nişastayı maltoza çevirir) → yemek borusu → mide (pepsin, HCl) → ince bağırsak (safra, pankreas enzimleri; emilim tüycükleriyle) → kalın bağırsak. Sindirim, besinlerin küçük moleküllere (glukoz, amino asit) parçalanıp kana geçmesidir.\n\nDolaşım: kalp (sağ kulakçık→karıncık→akciğer; sol kulakçık→karıncık→vücut), atar damarlar (kalpten uzaklaşır, oksijenli), toplardamarlar (kalbe döner, oksijensiz), kılcal damarlar (geçiş). Kan grupları A, B, AB, 0; Rh(+) ve Rh(−). Tansiyon: büyük tansiyon (sistolik) kasılma, küçük (diastolik) gevşeme dönemidir.\n\nSindirim sistemi besinleri küçük moleküllere parçalar ve dolaşım sistemi bu molekülleri hücrelere taşır. Sindirim bezleri enzim salgılar, karaciğer ise safrayı üretir. İnce bağırsakta emilimi artıran kıvrımlar ve tüyler bulunur. Kalp, kas yapısıyla sürekli çalışarak kanı pompalar.",
            "Örnek 1: Midede pepsin proteinleri peptitlere parçalar.\nÖrnek 2: Oksijenli kan atar damarlarda taşınır.\nÖrnek 3: 12/8 normal kabul edilir (mmHg).",
            "• Emilim ince bağırsakta olur, kalın bağırsakta değil.\n• Atar damarlar oksijen taşır (pulmoner arter istisnadır).\n• Safra karaciğerde üretilir, safra kesesinde depolanır ve yağların sindirimine yardımcı olur.",
            "• Safra ile mide öz suyunu karıştırmak.",
            "Bir besinin vücutta izlediği yolu sıralayınız.", 10, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Nişastayı ilk parçalayan enzim nerede bulunur?", "Midede", "Tükürükte", "İnce bağırsakta", "Karaciğerde", "B", "Tükürükteki amilaz nişastayı maltoza çevirir."),
                Q("Oksijenli kan hangi damarlarda taşınır?", "Toplardamarlarda", "Atar damarlarda", "Kılcal damarlarda", "Lenf damarlarında", "B", "Akciğerden oksijen alan kan sol karıncıktan atar damarlarla dağılır."),
                Q("Kanın pıhtılaşmasında görevli hücre hangisidir?", "Alyuvar", "Akyuvar", "Trombosit", "Lenfosit", "C", "Trombositler hasarlı bölgede pıhtı oluşumunu başlatır."),
                Q("Safranın görevi ve üretildiği yer aşağıdakilerden hangisidir?", "Yağları parçalamak; midede üretilir", "Yağları küçük damlacıklara ayırmak; karaciğerde üretilir", "Proteinleri parçalamak; pankreasta üretilir", "Nişastayı glikoza çevirmek; ağızda üretilir", "B", "Safra karaciğerde üretilir, safra kesesinde depolanır ve yağların küçük damlacıklara ayrılmasını sağlayarak enzimlerin etkisini kolaylaştırır. Proteinleri parçalayan pankreas enzimleri, nişastayı parçalayan ise tükürükteki amilazdır.")
            ],
            [
                E("Midenin sindirimdeki görevini iki enzim/örtü ile açıklayınız.", "Pepsin ve HCl.", "Mide öz suyundaki HCl ortamı asidik yapar, pepsin proteinleri peptitlere parçalar; mide ödümü zarar görmesini önler.", "Mide çeperi sürekli yenilenir."),
                E("Büyük ve küçük tansiyonun anlamını yazınız.", "Sistolik ve diastolik.", "Büyük tansiyon kalp kasıldığında, küçük tansiyon gevşediğinde damarlardaki basınçtır.", "Örnek: 12/8 mmHg."),
                E("İnce bağırsakta besin emilimini artıran iki yapıyı yazınız.", "Mikroskopta görülen parmak benzeri uzantıları düşünün.", "Kıvrımlar ve bağırsak tüyleri", "Kıvrımlar, tüyler ve tüyler üzerindeki mikro tüyler emilim yüzeyini büyük ölçüde artırır; besinler kılcal damarlara bu geniş yüzeyden geçer.")
            ]),

        Topic("tyt-bio-11", "tyt-biyoloji", "İnsan Fizyolojisi: Sinir, Hormon ve Boşaltım",
            "Sinir sistemi ve refleks yayı; endokrin bezler; böbreklerin süzme-geri emilim işlevi.",
            "Sinir ile hormonal düzenlemeyi karşılaştırır; böbreğin görevini basamaklarla anlatırsın.",
            "İnsan Fizyolojisi: Sindirim ve Dolaşım.",
            "Sinir sistemi hızlı ve kısa süreli yanıtlar verir: uyaran → duyu alma → merkez → tepki. Refleks yayı omurgada tamamlanır (beyin gecikir): duyusal nöron → bağlantı nöronu → kas. Sinir iletisi elektriksel, sinapslarda kimyasaldır (asetilkolin).\n\nHormonlar endokrin bezlerden kana salınır, yavaş ve uzun süreli etki yapar: tiroid (T3/T4, guatr eksikliğinde), hipofiz (ana bez), pankreas (insülin – şeker düşürür, glukagon – yükseltir), böbrek üstü. Boşaltım: böbrek süzüm (glomerulus), geri emilim (tümsekçikler) ve salgı ile idrar oluşur; homeostazda su-tuz dengesi korunur.\n\nSinir sistemi uyarıları hızlı ve kısa süreli iletir, endokrin sistem ise hormonlarla yavaş ve uzun süreli etki yapar. Beynin bölümleri farklı işlevleri üstlenir. Sinir hücreleri arasındaki iletim sinaps adı verilen bağlantılarda gerçekleşir. Boşaltım sistemi kanın atık maddelerden arındırılmasını sağlar.",
            "Örnek 1: Diz çekiç refleksi refleks yoluyla omurgada tamamlanır.\nÖrnek 2: İnsülin azalırsa kan şekeri yükselir (diyabet).\nÖrnek 3: İdrar: süzüm → geri emilim → salgı.",
            "• Sinir sistemi hızlı-kısa süreli, hormonal sistem yavaş-uzun sürelidir.\n• İnsülin şekeri düşürür, glukagon yükseltir.\n• Uyarının bir nörandan diğerine geçtiği bağlantı noktasına sinaps denir.",
            "• İnsülin ile glukagonun görevlerini tersine yazmak.",
            "Refleks yolunu ve hormonlardan birini örnekleyerek açıklayınız.", 11, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Refleks yolu nerede tamamlanır?", "Beyinde", "Omurgada", "Kalpte", "İnce bağırsakta", "B", "Refleksler omurgada hızlı tamamlanır; bilgi ayrıca beyine iletilir."),
                Q("Kan şekerini düşüren hormon hangisidir?", "Glukagon", "İnsülin", "Adrenalin", "Tiroid hormonu", "B", "Pankreastan salgılanan insülin glikozu hücrelere alır."),
                Q("İdrarın oluşma sırası hangisidir?", "Salgı → süzüm → geri emilim", "Süzüm → geri emilim → salgı", "Geri emilim → süzüm → salgı", "Süzüm → salgı → geri emilim", "B", "Glomerulusta süzülür, tüycükçüklerde geri emililir, son tüple salgılanır."),
                Q("Denge ve koordinasyonu sağlayan beyin bölgesi aşağıdakilerden hangisidir?", "Büyük beyin", "Beyincik", "Uzun beyin", "Ara beyin", "B", "Beyincik iskelet kaslarının koordinasyonunu ve dengenin sağlanmasını yürütür. Büyük beyin düşünce ve duyusal merkezleri, ara beyin iç denge düzenlemelerini, uzun beyin ise solunum ve kalp atışı gibi yaşamsal merkezleri içerir.")
            ],
            [
                E("Sinir sistemi ile hormonal sistemi iki açıdan karşılaştırınız.", "Hız, süre, yol.", "Sinir: hızlı, kısa süreli, elektriksel; hormon: yavaş, uzun süreli, kana salınarak.", "Her ikisi de homeostazı korur."),
                E("Böbreğin üç basamağını yazınız.", "Süzüm, geri emilim, salgı.", "Glomerulusta süzüm → tüycükçüklerde geri emilim → son tüpte salgı ile idrar.", "Geri emilim su ve gerekli maddeleri kurtarır."),
                E("Sinaps nedir ve uyarının bu noktada nasıl geçtiğini açıklayınız.", "İki sinir hücresinin uç uca geldiği yeri düşünün.", "Sinir hücreleri arasındaki geçiş bağlantısı", "Sinaps, bir nöronun akson ucu ile diğer nöronun dendriti arasındaki bağlantıdır; nörotransmitter adı verilen maddeler salgılanarak uyarıyı karşı hücreye aktarılır.")
            ]),

        Topic("tyt-bio-12", "tyt-biyoloji", "Bağışıklık Sistemi ve Sağlıklı Yaşam",
            "Doğal ve kazanılmış bağışıklık; aşı-antikor ilişkisi; bulaşıcı hastalıklar ve önleme.",
            "Bağışıklık türlerini ayırır; aşı ve hastalıklardan korunma yöntemlerini açıklarsın.",
            "İnsan Fizyolojisi: Sinir, Hormon ve Boşaltım.",
            "Doğal (özel olmayan) bağışıklık: bariyerler (deri, mukoza), ph, ateş, fagositler. Kazanılmış (özel) bağışıklık: lenfositler – B hücreleri antikor üretir (humoral), T hücreleri enfekte hücreleri öldürür (hücresel). Hafıza hücreleri sayesinde ikinci karşılaşmada yanıt hızlı ve güçlüdür.\n\nAşı, vücuda zararsız antijen vererek antikor ve hafıza hücresi üretir; hastalıkla karşılaşınca hızlı savunma oluşur. Bulaşıcı hastalık kontrolü: hijyen, karantina, aşılama, vektör (sivrisinek) kontrolü. Sağlıklı yaşam: dengeli beslenme, hareket, uyku, sigara-alkol uzak durmak. Antibiyotikler virüslere etki etmez; yanlış kullanım direnç geliştirir.\n\nBağışıklık sistemi hastalık etkenlerini tanır ve etkisiz hale getirmeye çalışır. Deri ve mukozalar ilk bariyeri oluşturur. Lenfositler antikor üretir, bazıları ise doğrudan enfekte hücreleri yok eder. İlk hastalık sonrasında oluşan hafıza hücreleri ikinci teması daha hızlı yanıtlar.",
            "Örnek 1: Aşı sonrası oluşan hafıza hücreleri hastalığa karşı hazır bekler.\nÖrnek 2: Grip virüsüne antibiyotik işe yaramaz.\nÖrnek 3: BCG tüberküloza karşı kazanılmış bağışıklık oluşturur.",
            "• B hücreleri antikor üretir, T hücreleri enfekte hücreleri yok eder.\n• Antibiyotik yalnızca bakterilere etkilidir.\n• İlk hastalıkta oluşan hafıza hücreleri sayesinde ikinci temas daha hafif seyreder.",
            "• Aşı ile hasta olmayı eşitlemek (aşı, hastalık değildir).",
            "Aşının bağışıklık sistemine etkisini adım adım açıklayınız.", 12, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Antikoru hangi hücre üretir?", "T hücresi", "B hücresi", "Alyuvar", "Trombosit", "B", "B lenfositleri (plazma hücreleri) antikor salgılar."),
                Q("Aşının asıl işlevi nedir?", "Hastalığı tedavi etmek", "Hafıza hücresi ve antikor oluşturmak", "Vücudu dezenfekte etmek", "Virüsü öldürmek", "B", "Aşı, zararsız antijenle önceden yanıt hazırlar."),
                Q("Virüs kaynaklı hastalığa karşı etkili olan tedavi hangisidir?", "Antibiyotik", "Antiviral ve destek tedavisi", "Ağrı kesici her zaman", "Antifungal", "B", "Antibiyotikler bakterilere etkilidir; virüslere antiviral kullanılır."),
                Q("Aynı hastalık etkeniyle ikinci kez karşılaşan bir kişide hastalık genellikle daha hafif geçer. Bunun nedeni nedir?", "Deri ve mukozaların tamamen değişmesi", "İlk hastalıkta oluşan hafıza hücrelerinin hızlı yanıt vermesi", "Vücudun o dönemde daha çok antijen üretmesi", "Bakterilerin antibiyotiğe duyarlı hale gelmesi", "B", "İlk temas sonrası oluşan hafıza hücreleri aynı antijeni tanır ve hızla çoğalıp büyük miktarda antikor üretir; böylece hastalık belirtileri hafif seyreder. Bu durum kazanılmış bağışıklığın temel örneğidir.")
            ],
            [
                E("Doğal ile kazanılmış bağışıklığı iki örnekle ayırınız.", "Bariyer vs hafıza.", "Doğal: deri, mukoza, fagositler (herkeste vardır); kazanılmış: aşı veya hastalıkla oluşan antikor-hafıza.", "Kazanılmış bağışıklık yalnızca o bireye özgüdür."),
                E("Yanlış antibiyotik kullanımının zararını açıklayınız.", "Direnç.", "Uygun olmayan kullanım dirençli bakteri seçer; hastalık tedavi edilemez hale gelir.", "Antibiyotik virüslere etki etmez."),
                E("Hastalık etkenlerinin vücuda girişini engelleyen ilk fiziksel bariyerleri iki örnekleyerek yazınız.", "Vücudun dış yüzeyini ve boşluklarının örtüsünü düşünün.", "Deri ve mukozalar", "Deri sağlam bir bariyer oluşturur, mukoza salgısı ise yakaladığı mikropları dışarı atar; bu savunma doğuştan gelen bağışıklığın ilk basamağıdır.")
            ]),

        Topic("tyt-tar-09", "tyt-tarih", "İkinci Dünya Savaşı ve Türkiye",
            "Savaşın nedenleri ve sonuçları; Türkiye'nin tarafsızlığı ve savaş sonrası konumu.",
            "Savaşın neden-sonuç ilişkisini kurar; Türkiye'nin savaş sırasındaki tutumunu açıklarsın.",
            "İnkılaplar ve Atatürk İlkeleri.",
            "İkinci Dünya Savaşı (1939-1945): Nedenleri: Versay Antlaşması'nın ağır şartları, iktisadi buhran, faşizmin yükselmesi, saldırganlık politikaları. Taraflar: Mihver Devletleri (Almanya, İtalya, Japonya) ile Müttefikler (İngiltere, Fransa, SSCB, ABD).\n\nTürkiye savaşa girmedi; Montrö Sözleşmesi (1936) Boğazları düzenledi, savaş sırasında tarafsızlık ilan etti ve sınırlarını takviye etti. Savaş sonunda BM'nin kurucu üyesi oldu (1945), Marshall Planı ile Batı'ya yakınlaştı ve çok partili hayata geçiş hızlandı. Savaşın sonucu: BM kuruldu, iki kutuplu dünya (Soğuk Savaş) başladı, Avrupa bölündü.\n\nİkinci Dünya Savaşı, Avrupa ve Asya'yı kasıp kavuran ve Türkiye'yi de yakından etkileyen bir küresel çatışmadır. Türkiye savaş boyunca tarafsız kalarak sınırlarını korumuş, savaşın sonunda ise savaşa katılarak uluslararası düzende yerini sağlamıştır. Bu savaşın sonunda BM kurulmuş, ardından da dünya çapında bir soğuk savaş başlamıştır.",
            "Örnek 1: 1939'da savaş başladığında Türkiye tarafsızlığını ilan etti.\nÖrnek 2: Montrö (1936) Boğazlar rejimini değiştirdi.\nÖrnek 3: 1945'te Türkiye BM kurucu üyesi oldu.",
            "• Versay'ın ağır şartları Almanya'da tepki yarattı.\n• Türkiye savaşa girmedi, sınırlarını korudu.\n• Türkiye, İkinci Dünya Savaşı boyunca tarafsız kalarak sınırlarını korumuştur.",
            "• Savaşın iki kutuplu dünya ile sonuçlandığını atlamak.",
            "Savaşın Türkiye'ye etkisini üç maddeyle yazınız.", 9, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("İkinci Dünya Savaşı'nın başlıca nedenlerinden biri nedir?", "Versay Antlaşması'nın ağır şartları", "Montrö Sözleşmesi", "İnkılaplar", "Marshall Planı", "A", "Cezalandırıcı antlaşma, Almanya'da tepki ve saldırganlığı besledi."),
                Q("Türkiye İkinci Dünya Savaşı'na nasıl girdi?", "1939'da Mihverlerle", "Savaşa girmedi, tarafsız kaldı", "1941'de Müttefiklerle", "1945'te savaş bittikten sonra", "B", "Türkiye savaş boyunca tarafsız kaldı ve sınırlarını korudu."),
                Q("Savaşın uluslararası sonucu hangisidir?", "Osmanlının yıkılması", "BM'nin kurulması", "Montrö'nün imzalanması", "İnönü'nün cumhurbaşkanı olması", "B", "Savaş sonrası BM kuruldu ve iki kutuplu yapı başladı."),
                Q("İkinci Dünya Savaşı sırasında Sovyetler Birliği'nin Türkiye'ye karşı gündeme getirdiği talep hangisidir?", "Boğazlar üzerinde ortak savunma üssü kurulması", "Türkiye'nin savaşa katılması", "Hatay'ın Sovyet yönetimine verilmesi", "Doğu Anadolu'da özerk bölge oluşturulması", "A", "1945 yılında Sovyetler Birliği Boğazlarda ortak savunma üssü talebinde bulunmuş, Türkiye bu talebi reddetmiştir.")
            ],
            [
                E("Montrö Sözleşmesi'nin önemini iki cümleyle açıklayınız.", "Boğazlar rejimi.", "Boğazlar üzerindeki denetimi Türkiye'ye kazandırdı; savaş sırasında Türkiye'nin savunma serbestisini artırdı.", "1936'da imzalandı."),
                E("Savaşın Türkiye iç politikasına etkisini yazınız.", "Çok partili hayat, Batı eksenine yöneliş.", "Savaş sonrası iktisadi ve siyasi baskılar çok partili hayata geçişi hızlandırdı; Marshall Planı ile Batı bloğuna yaklaşıldı.", "1946 çok partili döneme geçişin başlangıcıdır."),
                E("Türkiye'nin İkinci Dünya Savaşı boyunca izlediği siyasetin adını ve bu siyasetin amacını yazınız.", "Savaşa girmeyerek ekonomik ve sosyal yapının korunması amaçlanmıştır.", "Tarafsızlık siyaseti (barış politikası)", "Türkiye savaş boyunca tarafsız kalmıştır. Amaç sınırları korumak, savaşın yükünden uzak durmak ve orduyu hazır tutmaktır. Savaşın sonunda ise Almanya'ya savaş ilan edilmiştir.")
            ]),

        Topic("tyt-tar-10", "tyt-tarih", "Soğuk Savaş Dönemi ve Türkiye",
            "İki kutuplu dünya, NATO üyeliği, Kore Savaşı ve Kıbrıs sorunu.",
            "Soğuk Savaş'ın özelliklerini ve Türkiye'nin dış politika tercihlerini açıklarsın.",
            "İkinci Dünya Savaşı ve Türkiye.",
            "Soğuk Savaş (1945-1991): ABD öncülüğündeki kapitalist blok ile SSCB öncülüğündeki sosyalist blok arasındaki ideolojik, iktisadi ve siyasi mücadele; sıcak savaş yaşanmadı, vekalet savaşları yapıldı. NATO (1949) ve Varşova Paktı (1955) karşılıklı ittifaklardır.\n\nTürkiye, Batı bloğuna yöneldi: Marshall Planı (1948), NATO üyeliği (1952), Kore Savaşı'na gönderilen askerler (1950). Kıbrıs sorunu: 1955-59 müzakereler, 1960 Cumhuriyeti, 1974 Barış Harekâtı. Dış politikada çok yönlülük, Truman Doktrini (1947) ile başlayan Amerikan desteğine dayanır.\n\nSoğuk Savaş, ABD ile Sovyetler Birliği arasındaki ideolojik, siyasi ve askerî rekabettir. Taraflar doğrudan savaşmak yerine müttefik bloklar kurarak karşılıklı caydırma politikası izlediler. Türkiye bu dönemde Batı Bloğuna katılarak NATO üyesi olmuştur.",
            "Örnek 1: Türkiye 1952'de NATO'ya girdi.\nÖrnek 2: Kore Savaşı'na asker gönderilmesi Batı ittifakına bağlılığın göstergesidir.\nÖrnek 3: 1974 Kıbrıs Barış Harekâtı yapıldı.",
            "• Soğuk Savaş ideolojik bir mücadeledir, doğrudan savaş yoktur.\n• NATO üyeliği Türkiye'nin Batı yöneliminin sonucudur.\n• Soğuk Savaş, süper güçler arasındaki mücadelenin doğrudan sıcak savaşa dönüşmemesidir.",
            "• Kore Savaşı'nı bir iç savaş sanmak.",
            "Türkiye'nin Soğuk Savaş sırasındaki dış politikasını değerlendiriniz.", 10, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Soğuk Savaş'ın temel özelliği nedir?", "Doğrudan büyük savaş", "İdeolojik rekabet ve sıcak savaşın yaşanmaması", "Osmanlının dağılması", "Tarafsızlık", "B", "Bloklar arasında çatışma yaşandı ama büyük devletler savaşa girmedi."),
                Q("Türkiye NATO'ya hangi yıl girdi?", "1945", "1948", "1952", "1960", "C", "Türkiye, Kore Savaşı katkısı sonrası 1952'de NATO üyesi oldu."),
                Q("Kıbrıs Barış Harekâtı hangi yıl yapılmıştır?", "1960", "1963", "1974", "1980", "C", "1974'te Türkiye garantör hakkı kapsamında harekât düzenlendi."),
                Q("Türkiye'nin İkinci Dünya Savaşı'ndan sonra asker gönderdiği savaş hangisidir?", "Kore Savaşı", "Vietnam Savaşı", "Körfez Savaşı", "Afganistan Savaşı", "A", "1950-1953 yılları arasında Türkiye BM ordusu saflarında Kore Savaşı'na Türk Tugayı ile katılmıştır.")
            ],
            [
                E("Truman Doktrini'nin Türkiye açısından önemini yazınız.", "1947, yardım, Batı eksenine geçiş.", "Yunanistan ve Türkiye'ye yardım öngörerek Türkiye'nin Batı bloğuna yönelmesini hızlandırdı.", "İktisadi ve askeri destek sağlandı."),
                E("Soğuk Savaş'ın sona erdiğini hangi olay gösterir?", "1991, SSCB'nin dağılması.", "1991'de SSCB'nin dağılmasıyla iki kutuplu dünya sona erdi.", "Berlin Duvarı 1989'da yıkıldı."),
                E("Marshall Planı'nın Türkiye ekonomisine katkısını iki maddeyle yazınız.", "1947 yılında ABD tarafından uygulamaya konulan ekonomik yardım programıdır.", "Teçhizat yardımı ve altyapının yenilenmesi", "Marshall Planı kapsamında Türkiye ABD'den makine, teçhizat ve teknik yardım almıştır. Bu yardımlar sanayileşme ve ulaşım altyapısının gelişmesine katkı sağlamıştır.")
            ]),

        Topic("tyt-tar-11", "tyt-tarih", "Çok Partili Hayat ve Demokrasinin Yerleşmesi",
            "1946 seçimleri, 1960 ve 1980 müdahaleleri; demokratikleşme süreçlerinin değerlendirilmesi.",
            "Türkiye'de çok partili dönemi ve demokrasi sınamalarını kronolojik olarak açıklarsın.",
            "Soğuk Savaş Dönemi ve Türkiye.",
            "Tek partili dönem 1946'da sona erdi; 1946 seçimleri ilk çok partili seçimdir, 1950 seçimlerinde Demokrat Parti iktidara geldi. 27 Mayıs 1960 müdahalesi ile DP iktidarı sona erdi, yeni anayasa (1961) hazırlanıp MGK kuruldu.\n\n12 Mart 1971 ve 12 Eylül 1980 müdahaleleri demokratik yaşamı kesintiye uğrattı. 1982 anayasası sonrası siyasi partiler yeniden başladı; 1987'de siyasi yasaklar kaldırıldı. Değerlendirme: demokrasi kesintilere uğrasa da seçimler, partiler ve yargı düzeni zamanla yerleşti; her müdahale sonrası siyasi hayat yeniden toparlandı.\n\nÇok partili hayat, 1946 seçimleriyle başlayan ve Demokrat Parti'nin iktidarıyla güçlenen bir demokrasi deneyimidir. 27 Mayıs 1960, 12 Mart 1971 ve 12 Eylül 1980 müdahaleleri demokrasinin kesintiye uğradığı dönemlerdir. Her müdahale sonrası yeni anayasalar ve siyasi düzenlemeler yapılmıştır.",
            "Örnek 1: 1950'de DP seçimleri kazandı.\nÖrnek 2: 27 Mayıs 1960 müdahalesi sonrası 1961 Anayasası.\nÖrnek 3: 12 Eylül 1980 sonrası 1982 Anayasası.",
            "• Çok partili hayat 1946'da fiilen başladı.\n• Müdahaleler sonrası yeni anayasa dönemleri başladı.\n• Türkiye'de demokrasi, çok partili seçimlerle başlamış ve askerî müdahalelerle kesintiye uğramıştır.",
            "• Seçim yıllarını karıştırmak (1946 ilk, 1950 DP zaferi).",
            "Çok partili dönemin kilometre taşlarını kronolojik yazınız.", 11, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Türkiye'de ilk çok partili seçimler hangi yıl yapılmıştır?", "1950", "1946", "1960", "1961", "B", "1946 seçimleri çok partili dönemin ilk seçimidir."),
                Q("27 Mayıs 1960 sonrası hazırlanan anayasa hangisidir?", "1921", "1924", "1961", "1982", "C", "1961 Anayasası MGK ve yeni denge düzenini getirdi."),
                Q("12 Eylül 1980 sonrası kabul edilen anayasa hangisidir?", "1961", "1974", "1982", "1987", "C", "1982 Anayasası, 12 Eylül sonrası yürürlüğe girdi."),
                Q("27 Mayıs 1960 darbesi sonrası ülkeyi yöneten geçici kurulun adı nedir?", "Millî Birlik Komitesi", "Yüksek Güvenlik Kurulu", "Geçici Hükûmet", "Ulusal Danışma Meclisi", "A", "27 Mayıs 1960 darbesi sonrası ülkeyi Millî Birlik Komitesi yönetmiştir.")
            ],
            [
                E("1950 seçimlerinin önemini yazınız.", "İktidar değişikliği.", "Demokrat Parti'nin iktidara gelişi, seçimle iktidar değişiminin gerçekleştiğini gösterdi.", "Tek partiden çok partili hayata geçişin somut sonucudur."),
                E("Demokrasinin kesintilere uğradığı dönemleri üç olayla listeyiniz.", "1960, 1971, 1980.", "27 Mayıs 1960, 12 Mart 1971, 12 Eylül 1980 müdahaleleri.", "Her dönemde anayasa ve siyasi düzen yenilendi."),
                E("1961 anayasasının getirdiği yeniliklerden ikisini yazınız.", "Anayasa TBMM Anayasa Komisyonu tarafından hazırlanmıştır.", "Anayasa Mahkemesinin kurulması ve Senatonun açılması", "1961 anayasası 1960 darbesi sonrası hazırlanıp kabul edilmiştir. Bu anayasa ile Anayasa Mahkemesi kurulmuş, Senato açılmış ve temel haklar genişletilmiştir.")
            ]),

        Topic("tyt-tar-12", "tyt-tarih", "Çağdaş Türkiye ve Dünya: 15 Temmuz ve Güncel Dönem",
            "15 Temmuz darbe girişimi, milli irade; AB süreci, terörle mücadele ve güncel dış politika.",
            "Çağdaş dönemi olayları tarihî bağlamıyla değerlendirir ve milli irade kavramını açıklarsın.",
            "Çok Partili Hayat ve Demokrasinin Yerleşmesi.",
            "15 Temmuz 2016 darbe girişimi, FETÖ tarafından organize edildi; halkın ve devlet kurumlarının direnişiyle engellendi. Sonuç: demokratik meşruiyet ve seçim iradesi korundu, olağanüstü hâl ilan edildi ve yargı süreçleri başladı. Değerlendirme: darbeler geçmişte demokrasiyi kesintiye uğratmıştı; 15 Temmuz'da ilk kez halk direnişiyle sonuçsuz kaldı.\n\nGüncel dış politika: AB üyelik süreci (1963 Ankara, 1999 adaylık, müzakereler 2005), komşu ülkelerle ilişkiler, sınır güvenliği, terörle mücadele, insani diplomasi ve mülteci politikası. BM, NATO, OECD, G20 gibi kuruluşlardaki üyelikler çok yönlü dış politikanın çerçevesini oluşturur.\n\nÇağdaş Türkiye, Avrupa kurumlarıyla bütünleşme sürecini sürdürürken demokrasi ve ekonomi alanında yeni düzenlemeler yapmıştır. 15 Temmuz 2016 darbe girişiminin püskürtülmesi millî iradenin güçlenmesini sağlamıştır. Türkiye ayrıca BM, NATO ve Avrupa Konseyi gibi uluslararası kuruluşlarda aktif rol oynamaktadır.",
            "Örnek 1: 15 Temmuz 2016'da halkın direnişi darbeyi engelledi.\nÖrnek 2: Türkiye 1999'da AB adayı oldu.\nÖrnek 3: NATO üyeliği 1952'den beri sürmektedir.",
            "• 15 Temmuz, demokrasinin halkın iradesiyle korunduğu örnektir.\n• Dış politika çok yönlülük ilkesine dayanır.\n• Çağdaş Türkiye, demokrasiyi güçlendirerek uluslararası kuruluşlarla iş birliğini geliştirmeyi amaçlamıştır.",
            "• Darbe girişimini dış politika olayı sanmak.",
            "15 Temmuz'un demokrasi açısından önemini iki cümleyle yazınız.", 12, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("15 Temmuz 2016 olayının sonucu nedir?", "Hükümetin düşmesi", "Darbenin halkın direnişiyle engellenmesi", "Sınırın değişmesi", "Anayasanın kaldırılması", "B", "Halk ve kurumların direnişi girişimi sonuçsuz bıraktı."),
                Q("Türkiye'nin AB adaylığı hangi yıl tanınmıştır?", "1963", "1999", "2005", "2016", "B", "1999 Helsinki Zirvesi'nde Türkiye resmen aday oldu."),
                Q("Çağdaş Türkiye dış politikasının ilkesi nedir?", "Tek taraflılık", "Çok yönlülük", "İzolasyon", "Sömürgecilik", "B", "Farklı bölgelerle ve kuruluşlarla iş birliği yürütülür."),
                Q("Türkiye'nin üye olduğu ilk Avrupa kuruluşu hangisidir?", "Avrupa Konseyi", "Avrupa Birliği", "Avrupa Ekonomik Topluluğu", "Avrupa Serbest Ticaret Birliği", "A", "Avrupa Konseyi 1949'da kurulmuş, Türkiye'nin üyeliği aynı yıl kabul edilmiştir. Türkiye'nin üye olduğu ilk Avrupa kuruluşu Avrupa Konseyidir.")
            ],
            [
                E("15 Temmuz'un demokrasi açısından önemini iki cümleyle yazınız.", "Milli irade, seçim.", "Halkın direnişiyle demokratik meşruiyet korundu; ilk kez darbe girişimi halkın iradesiyle engellendi.", "Seçimle iş başına gelen düzenin korunduğunu gösterir."),
                E("AB sürecinin Türkiye için önemini iki maddeyle açıklayınız.", "İktisat, standartlar.", "Üyelik müzakereleri hukuki ve iktisadi standartları yükseltir; ticaret ve yatırım akışını destekler.", "Süreç reformları hızlandırır."),
                E("2017 anayasa değişikliği ile kabul edilen sistemin ilk kez uygulandığı genel seçim yılı nedir?", "Halk oylaması 16 Nisan 2017'de yapılmıştır.", "2018", "16 Nisan 2017 halk oylaması ile Cumhurbaşkanlığı Hükûmet Sistemi kabul edilmiştir. Bu sistem ilk kez 24 Haziran 2018 genel seçiminde uygulanmıştır.")
            ]),

        Topic("tyt-cog-09", "tyt-cografya", "Kentleşme ve Göç Hareketleri",
            "Kentsel büyüme, göç türleri, şehirleşme sorunları ve çözüm önerileri.",
            "Göç türlerini ve kentsel süreçleri neden-sonuç ilişkisiyle açıklarsın.",
            "Nüfus ve Yerleşme.",
            "İç göç: kırdan şehre (ekonomik nedenli), dış göç: ülke değiştirmek (savaş, iş imkânı). Göçün kaynağı ve hedefi belirlenirken itki-çekim faktörleri kullanılır: düşük gelir, işsizlik (itki) vs iş imkânı, eğitim (çekim).\n\nKentleşme hızlandığında sorunlar: konut sıkıntısı, trafik, işsizlik, çevre kirliliği, çarpık kentleşme, yeşil alan azlığı. Çözümler: yeni yerleşim alanları, toplu taşıma, sanayinin şehir dışına taşınması, kentsel dönüşüm, yeşil alanların korunması. Kent nüfusu, kentli yaşam biçimini benimseyenlerin oranı ile ölçülür (kentleşme oranı).\n\nGöç, nüfusun bir yerleşim yerinden başka bir yere kalıcı veya geçici olarak hareketidir. Kırdan şehre yapılan göç en sık görülen iç göç türüdür ve kent nüfusunu hızla artırır. Göçü başlatan nedenler itki, hedef yeri çekici kılan nedenler ise çekim faktörüdür. Kentleşme oranının yükselmesi konut, ulaşım ve hizmet alanlarında sorunları beraberinde getirir.",
            "Örnek 1: Anadolu'dan büyük şehirlere göç, iç göçtür.\nÖrnek 2: Göçle gelen nüfus artınca konut talebi yükselir.\nÖrnek 3: Sanayinin şehir dışına taşınması kirliliği azaltır.",
            "• İç göç ülke sınırları içinde olur.\n• Kentleşme oranı, nüfusun kentlerdeki payıdır.\n• Göç yönünü belirle: kırdan şehre ise iç göç, ülkeden ülkeye ise dış göçtür.",
            "• Göç türlerini coğrafi yönle karıştırmak.",
            "Verilen bölgedeki göçün nedenlerini itki-çekim açısından değerlendiriniz.", 9, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Kırdan şehre yapılan göç hangisidir?", "Dış göç", "İç göç", "Uluslararası göç", "Zorunlu göç", "B", "Ülke sınırları içindeki hareketler iç göçtür."),
                Q("Aşağıdakilerden hangisi göçün itki (push) faktörüdür?", "İş imkânının çokluğu", "Eğitim olanakları", "İşsizlik ve düşük gelir", "Sağlık hizmetlerinin iyi olması", "C", "İtki, insanları bulunduğu yerden uzaklaştıran olumsuz etkendir."),
                Q("Kentleşmenin yol açtığı sorunlardan biri hangisidir?", "Toprak verimliliğinin artması", "Yeşil alanların azalması", "Nüfusun düşmesi", "Ulaşımın kolaylaşması", "B", "Yoğun yapılaşma yeşil alanları ve doğal dokuyu azaltır."),
                Q("Kent nüfusunun toplam nüfusa oranı yüzde 50'yi aştığında oluşan topluma ne denir?", "Kırsal toplum", "Kent toplumu", "Göçmen toplum", "Sanayi toplumu", "B", "Kent nüfusunun payının kırsal nüfusu geçmesiyle toplumun yapısı değişir ve kent toplumu ortaya çıkar.")
            ],
            [
                E("İç göç ile dış göçü iki örnekle ayırınız.", "Sınır.", "İç göç: köyden şehre taşınma; dış göç: başka ülkeye göç (savaş veya iş nedeniyle).", "İkisi de itki-çekim faktörleriyle açıklanır."),
                E("Kentleşme sorunları için üç çözüm önerisi yazınız.", "Planlama, ulaşım, yeşil alan.", "Toplu taşıma, sanayinin dışa taşınması, kentsel dönüşüm ve yeşil alan koruması.", "Çözümler planlı kentleşmeyi hedefler."),
                E("Nüfus kabul eden bir şehirde hızla artan iki hizmet ihtiyacını yazınız.", "Konut, sağlık, eğitim ve ulaşım seçeneklerinden yararlanınız.", "Konut ihtiyacının artması ve eğitim ile sağlık hizmetlerinde yetersizlik.", "Gelen nüfus için önce barınma gerekir; aynı anda okul, hastane ve ulaşım gibi hizmetler yeni nüfusa yetişemediğinde kalabalıklaşma sorunları başlar.")
            ]),

        Topic("tyt-cog-10", "tyt-cografya", "Enerji Kaynakları ve Türkiye'nin Enerji Sorunu",
            "Yenilenemez-yenilenebilir kaynaklar; enerji tüketimi, ithalat bağımlılığı ve arz güvenliği.",
            "Enerji kaynaklarını sınıflandırır; Türkiye'nin enerji politikasını değerlendirirsin.",
            "Türkiye'de Ekonomik Faaliyetler.",
            "Yenilenemez kaynaklar: kömür, petrol, doğalgaz, nükleer. Yenilenebilir: güneş, rüzgâr, hidrolik, jeotermal, biyokütle. Türkiye'nin enerji ihtiyacının büyük kısmı ithal petrol ve doğalgazdan karşılanır; bu, cari açığı ve arz güvenliğini etkiler.\n\nPolitikalar: enerji çeşitliliği, doğal gaz ithalatında kaynak çeşitliliği, yenilenebilir kapasitenin artırılması, nükleer santral (Akkuyu), enerji verimliliği, depolama. Enerji tüketimi sanayi, ulaştırma ve konut sıralamasında yüksektir. Yenilenebilir payının artması hem ithalatı azaltır hem karbon salımını düşürür.\n\nEnerji kaynakları yenilenebilir ve yenilenemez olarak ikiye ayrılır; kömür, petrol ve doğal gaz fosil yakıtlardır ve sınırlıdır. Türkiye enerji ihtiyacının önemli bölümünü ithal ederek karşılar, bu da arz güvenliğini zorunlu kılar. Hidroelektrik potansiyeli akarsuların debisi ile yükseklik farkına bağlıdır. Enerji verimliliğinin artırılması hem maliyeti hem de kaynak tüketimini azaltır.",
            "Örnek 1: Hidroelektrik santral, suyun potansiyel enerjisini elektriğe çevirir.\nÖrnek 2: Rüzgâr ve güneş santralleri kurulumu hızlıdır, yakıt gerektirmez.\nÖrnek 3: Arz güvenliği, kesintisiz ve çeşitli tedarik anlamına gelir.",
            "• Fosil kaynaklar yenilenemezdir.\n• İthalat bağımlılığı enerji politikasının temel sorunudur.\n• Kaynağın tükenirliğine bak: fosil yakıtlar sınırlıdır, su ve rüzgâr yenilenebilirdir.",
            "• Yenilenebilir enerjiyi sınırsız sanmak (arz gün/tarla sınırlıdır).",
            "Türkiye'nin enerji sorununa iki çözüm önerisi geliştiriniz.", 10, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Aşağıdakilerden hangisi yenilenebilir enerji kaynağıdır?", "Kömür", "Petrol", "Jeotermal", "Doğalgaz", "C", "Jeotermal sürekli yenilenen ısı kaynağıdır."),
                Q("Türkiye'nin enerji sorununun temeli nedir?", "Kaynak fazlalığı", "İthalata bağımlılık", "Tüketimin azlığı", "Sanayinin olmayışı", "B", "Petrol ve doğalgazın büyük kısmı ithal edilir."),
                Q("Enerji verimliliğinin artırılması neyi sağlar?", "İthalatı artırır", "Tüketimi ve cari açığı azaltır", "Kaynakları yenilenemez yapar", "Sanayiyi durdurur", "B", "Aynı hizmet daha az enerjiyle sağlanır."),
                Q("Hidroelektrik santral kurulabilmesi için en gerekli doğal koşul hangisidir?", "Geniş petrol yataklarının bulunması", "Yüksek debili akarsular ve büyük yükseklik farkı", "Sürekli esen kuvvetli rüzgârlar", "Yoğun çam ormanlarının bulunması", "B", "Santral, akarsunun taşıdığı suyun yükseklik farkından yararlanılarak elektrik üretmesine dayanır; bu nedenle yüksek debi ve büyük yükseklik farkı şarttır.")
            ],
            [
                E("Yenilenebilir ile yenilenemez kaynakları dörder örnekle ayırınız.", "Kaynak sürekliliği.", "Yenilenemez: kömür, petrol, doğalgaz, nükleer; yenilenebilir: güneş, rüzgâr, hidrolik, jeotermal.", "Yenilenebilir kaynaklar doğal döngüde yeniden oluşur."),
                E("Türkiye'nin arz güvenliğini sağlamak için izlenecek politikaları yazınız.", "Çeşitlilik, verimlilik, yerli kaynak.", "İthalat kaynaklarını çeşitlendirmek, yenilenebilir kapasiteyi artırmak, enerji verimliliğini yükseltmek.", "Akkuyu gibi yerli üretim de arzı güçlendirir."),
                E("Fosil yakıtların kullanılmasının çevreye verdiği iki zararı yazınız.", "Hava kalitesi ve iklim başlıklarını düşününüz.", "Hava kirliliğine yol açması ve sera gazı salınımıyla iklim değişikliğini hızlandırması.", "Yanma sırasında zararlı gazlar havaya karışır ve hava kirliliği oluşur. Aynı gazlar sera etkisini güçlendirerek sıcaklığın artmasına ve iklimin değişmesine neden olur.")
            ]),

        Topic("tyt-cog-11", "tyt-cografya", "Su ve Toprak Kaynaklarının Yönetimi",
            "Su döngüsü, su sorunu nedenleri; erozyon, çölleşme ve toprak koruma yöntemleri.",
            "Su-torak sorunlarını nedenleri ve çözümüyle ilişkilendirirsin.",
            "Enerji Kaynakları ve Türkiye'nin Enerji Sorunu.",
            "Su döngüsü: buharlaşma → yoğuşma → akış → deniz. Türkiye'de su sorunu: yağış rejiminin düzensizliği, artan nüfus ve sanayi talebi, kirlilik, verimsiz sulama. Çözümler: damla-sprey sulama, atık su arıtımı, baraj-gölet, su tasarrufu.\n\nErozyon: rüzgâr ve suyun toprak taşıması; nedenleri: eğim, çıplak toprak, yanlış tarım, aşırı otlatma. Önleme: teraslama, ağaçlandırma, doğru tarım (yamaçta yamaç boyu tarım), erozyon kontrol barajları. Çölleşme, kurak ve yarı kurak alanların verimsizleşmesidir. Toprak, binlerce yılda oluşur; korunması sürdürülebilir kalkınmanın temelidir.\n\nSu döngüsü, güneş enerjisiyle çalışan ve buharlaşma ile yağış arasında suyu dolaştıran doğal sistemdir. Dünyadaki su varlığının büyük bölümü tuzlu sularda bulunur; kullanılabilir tatlı su oranı oldukça düşüktür. Toprağın verimliliği organik madde, su ve erozyon kontrolüyle korunur. Aşırı sulama ve bilinçsiz kullanım yeraltı suyu seviyesinin düşmesine neden olabilir.",
            "Örnek 1: Damla sulama, su tüketimini %50'ye kadar azaltır.\nÖrnek 2: Teras, eğimli arazide toprağı tutar.\nÖrnek 3: Aşırı otlatma bitki örtüsünü azaltıp erozyonu başlatır.",
            "• Erozyon için hem eğim hem çıplak toprak gerekir.\n• Su tasarrufu, arzı artırmanın en ucuz yoludur.\n• Suyun yüzde 97 kadarı tuzlu sularda; kullanılır tatlı su için verimli kullanım şarttır.",
            "• Erozyonu yalnızca rüzgârla sınırlı sanmak.",
            "Bir bölgede toprak kaybını önleme planı hazırlayınız.", 11, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("Su döngüsünün enerji kaynağı nedir?", "Yer çekimi", "Güneş", "Rüzgâr", "Ay", "B", "Güneş, buharlaşmayı sağlayan ısı enerjisini verir."),
                Q("Erozyonu önlemek için hangisi yapılmaz?", "Teraslama", "Ağaçlandırma", "Yamaçta toprağı çıplak bırakmak", "Erozyon barajı", "C", "Çıplak toprak, erozyonu hızlandırır; korunmalıdır."),
                Q("Çölleşme neyi ifade eder?", "Yağışın artmasını", "Kurak bölgelerde toprağın verimsizleşmesini", "Ormanların büyümesini", "Buzul erimesini", "B", "Çölleşme, verimlilik yeteneğini kaybeden alanların genişlemesidir."),
                Q("Dünyadaki toplam su varlığının yaklaşık yüzde 97'si nerede bulunur?", "Buzullarda", "Denizler ve okyanuslar", "Yeraltı sularında", "Göllerde", "B", "Dünyadaki suyun büyük bölümü deniz ve okyanuslarda tuzlu su olarak bulunur; geri kalanı buzul, yeraltı ve yüzey sularındadır.")
            ],
            [
                E("Sulamada verimliliği artıran üç yöntemi yazınız.", "Damla, basınçlı, zamanlama.", "Damla/sprey sulama, doğru sulama zamanı (gece-sabah), toprak nemine göre programlama.", "Verimli sulama, su kıtlığında üretim korur."),
                E("Erozyonun üç nedenini ve üç önlemini eşleştiriniz.", "Neden-önlem.", "Eğim→teras, çıplak toprak→ bitki örtüsü, yanlış tarım→ yamaç boyu tarım.", "Ağaçlandırma ve erozyon barajları da etkilidir."),
                E("Yeraltı suyu seviyesinin düşüşünü önlemek için uygulanacak iki yöntemi yazınız.", "Sızıntı ve sulama yöntemlerini düşününüz.", "Şebeke sızıntılarının önlenmesi ve verimli sulama yöntemlerinin uygulanması.", "Önce taşıma sırasında kaybolan sızıntılar giderilir; ardından damla veya tarla sulama gibi az suyla üretim yapan yöntemlere geçilerek yeraltı suyu tasarrufu sağlanır.")
            ]),

        Topic("tyt-cog-12", "tyt-cografya", "Bölgesel Kalkınma ve Türkiye'nin Bölgeleri",
            "Bölgesel gelişmişlik farkları, kalkınma projeleri; bölgelerin doğal ve iktisadi özellikleri.",
            "Bölgesel eşitsizliği nedenleriyle değerlendirir; kalkınma projelerini yorumlarsın.",
            "Su ve Toprak Kaynaklarının Yönetimi.",
            "Türkiye coğrafi bölgeleri (Marmara, Ege, Akdeniz, İç Anadolu, Karadeniz, Doğu Anadolu, Güneydoğu Anadolu) farklı doğal koşullar ve ekonomik faaliyetlere sahiptir. Gelişmişlik farkının nedenleri: ulaşım, kaynaklara erişim, iklim, iş gücü, yatırım tarihi.\n\nKalkınma projeleri: GAP (Güneydoğu Anadolu Projesi) sulama-enerji-ulaştırma bütünüdür; DAP, KOP, KÖYDES kırsal kalkınmayı destekler. Bölgesel politikanın amacı, farkları azaltmak, iş yaratmak ve göçü önlemektir. Değerlendirme: projeler altyapıyı geliştirir; ancak sürdürülebilirlik için üretim, eğitim ve yönetim birlikte çalışmalıdır.\n\nTürkiye coğrafi bölgeleri doğal koşulları ve ekonomik gelişme düzeyi bakımından birbirinden farklıdır. Marmara bölgesi sanayi ve ticaretin merkeziyken doğu bölgeleri daha düşük gelir düzeyine sahiptir. Bölgesel kalkınma, farkları azaltmak için altyapı, yatırım ve istihdam politikalarını amaçlar. Bölgesel planlama sayesinde kaynaklar dengeli kullanılır ve göç baskısı azalır.",
            "Örnek 1: GAP, Fırat ve Dicle sularını enerji ve sulamada kullanır.\nÖrnek 2: Doğu Anadolu'nun yüksek rakımı tarımı sınırlar.\nÖrnek 3: Marmara, sanayi ve ticaretin merkezidir.",
            "• Bölge ayrımı hem doğal hem iktisadi temele dayanır.\n• Kalkınma, altyapı + üretim + eğitim bütünüdür.\n• Bölgesel kalkınmanın amacı, bölgeler arasındaki gelişmişlik farklarını kapatmaktır.",
            "• Bölgesel projeleri yalnızca ulaşım projesi sanmak.",
            "Yaşadığınız bölgenin doğal ve iktisadi özelliklerini değerlendiriniz.", 12, 25,
            ["mebi", "ogm-materyal", "ogm-yks"],
            [
                Q("GAP hangi bölgede uygulanır?", "Karadeniz", "Güneydoğu Anadolu", "Marmara", "Ege", "B", "Güneydoğu Anadolu Projesi, Fırat-Dicle havzasında yürütülür."),
                Q("Bölgesel gelişmişlik farklarının temel nedeni hangisidir?", "Sadece iklim", "Ulaşım, kaynak erişimi ve yatırım farkları", "Nüfusun azlığı", "Yerleşimin olmayışı", "B", "Altyapı ve yatırım tarihi farklılıkları gelişmişliği belirler."),
                Q("Bölgesel kalkınmanın amacı nedir?", "Büyük şehirleri büyütmek", "Farkları azaltmak ve göçü önlemek", "Sanayiyi durdurmak", "Kırsalı boşaltmak", "B", "Dengeleyici politika, eşitsizliği ve zorunlu göçü azaltmayı hedefler."),
                Q("Türkiye'de kişi başına gelir ve sanayi yoğunluğu en yüksek olan bölge hangisidir?", "Karadeniz", "Marmara", "Doğu Anadolu", "Güneydoğu Anadolu", "B", "İstanbul, Kocaeli ve Bursa gibi sanayi merkezlerini barındıran Marmara bölgesi en yüksek gelir ve sanayi yoğunluğuna sahiptir.")
            ],
            [
                E("GAP'ın üç bileşenini yazınız.", "Sulama, enerji, altyapı.", "Sulama tesisleri, hidroelektrik enerji ve ulaşım/altyapı geliştirme.", "Proje bütüncül kalkınmayı amaçlar."),
                E("Yaşadığınız bölgenin bir doğal ve bir iktisadi özelliğini yazınız.", "Bölgenizi düşünün.", "Örnek: İç Anadolu — bozkır iklimi ve tarım/hayvancılık.", "Örnek: Marmara — sanayi ve ticaret ağırlıklı ekonomi."),
                E("Bir bölgenin kalkınmışlık düzeyini ölçmek için kullanılan iki göstergesi yazınız.", "Gelir, sanayi ve eğitim başlıklarını düşününüz.", "Kişi başına düşen gelir ve sanayi üretim değeri.", "Önce bölgenin kişi başına geliri karşılaştırılır; ardından sanayi üretimi, iş gücü ve okuryazarlık gibi göstergelerle gelişme düzeyi bütüncül olarak değerlendirilir.")
            ]),

        Topic("ayt-mat-09", "ayt-matematik", "Limit ve Süreklilik Uygulamaları",
            "Belirsizlik biçimleri, limit kuralları; fonksiyonun sürekliliği ve kopukluk türleri.",
            "Limiti kurallarla hesaplar; bir fonksiyonun sürekliliğini kontrol edersin.",
            "Diziler ve Limit Temelleri.",
            "Limit: x, a'ya yaklaşırken f(x) in yaklaştığı değerdir. Sağdan-soldan limitler eşitse genel limit vardır: lim x→a f(x) = L. Belirsizlikler: 0/0, ∞/∞ → parçalara ayırma, çarpanları açma, eşleniği çarpmak; sonsuz/sonlu → kural.\n\nSüreklilik üç şartı ister: f(a) tanımlı, lim x→a f(x) var, ikisi eşit. Şartlardan biri sağlanmazsa kopukluk vardır: sıçramalı (sağ-sol limitler farklı), asimptotlu (limit sonsuz), delikli (limit var ama f(a) farklı). Parabol, polinom, üstel, logaritma (tanım kümesi içinde) süreklidir; bölme işlemi payda sıfır olan noktada kopuktur.\n\nBir noktada limitin var olması için soldan ve sağdan limitler eşit olmalıdır. Parçalı tanımlı fonksiyonlarda her iki parça ayrı ayrı incelenir ve ortak değere bakılır. Sıçramalı kopuklukta soldan ve sağdan limitler farklıdır; bu durumda limit yoktur. Süreklilik için limitin fonksiyon değerine eşit olması gerekir.",
            "Örnek 1: lim x→2 (x²-4)/(x-2) = lim (x+2) = 4.\nÖrnek 2: f(x) = 1/x, x=0'da tanımsızdır (asimptot).\nÖrnek 3: Parçalı f(0)=1, lim x→0 = 0 ise x=0'da sıçrama vardır.",
            "• Öncelikle belirsizliği gider, sonra yerine koy.\n• Süreklilik = limit, f(a) ile eşit ve tanımlı.\n• Limitin var olması için soldan limit = sağdan limit; süreklilik için bu değer f(a)ye eşittir.",
            "• Limiti doğrudan yerine koyup 0/0 hatasına düşmek.",
            "Verilen limiti kurallarla hesaplayınız.", 9, 30,
            ["mebi", "ogm-yks"],
            [
                Q("lim x→3 (x²-9)/(x-3) değeri kaçtır?", "0", "3", "6", "Tanımsız", "C", "Faktörizasyon: (x-3)(x+3)/(x-3) → x+3 → 6."),
                Q("Bir fonksiyonun x=a'da sürekliliği için hangisi gerekli değil?", "f(a) tanımlı olmalı", "Limit var olmalı", "Limit = f(a) olmalı", "f türevlenebilir olmalı", "D", "Süreklilik için türevlenebilirlik şart değildir (|x| süreklidir, x=0'da türevsizdir)."),
                Q("lim x→0 sin(x)/x limiti kaçtır?", "0", "1", "∞", "Tanımsız", "B", "Temel trigonometrik limit 1'dir."),
                Q("f(x) = |x| / x fonksiyonunun x = 0 noktasında limiti için ne söylenebilir?", "Soldan -1, sağdan 1, limit yoktur", "Limit 0dır", "Limit 1dir", "Limit -1dir", "A", "x < 0 iken f(x) = -1, x > 0 iken f(x) = 1 olduğundan sağdan ve soldan limitler farklıdır, limit yoktur.")
            ],
            [
                E("lim x→5 (x²-25)/(x-5) hesaplayınız.", "Faktörizasyon.", "10.", "(x-5)(x+5)/(x-5) → x+5 → 10."),
                E("Sıçramalı kopukluğu tanımlayınız.", "Sağ-sol limit.", "Sağdan ve soldan limitler farklıysa sıçramalı kopukluk vardır; genel limit yoktur.", "Parçalı fonksiyonlarda sık görülür."),
                E("Sağdan limiti 2, soldan limiti 5 olan bir nokta için limitin varlığını yazınız.", "Sağ ve soldan limitleri karşılaştır.", "Limit yoktur; iki yön farklıdır.", "Limitin var olması için iki yönlü limitlerin eşit olması gerekir; 2 ≠ 5 olduğundan o noktada limit yoktur.")
            ]),

        Topic("ayt-mat-10", "ayt-matematik", "Toplam-Çarpım Sembolikleri ve Binom",
            "Semboliklerin kuralları, aritmetik/geometrik dizilerin toplamı; binom açılımı ve katsayı.",
            "Σ ve Π kurallarını uygular; dizi toplamlarını ve binom katsayısını hesaplarsın.",
            "Polinomlar ve İkinci Dereceden Denklemler.",
            "Toplam sembolü: Σ (k=1→n) k = n(n+1)/2, Σ k² = n(n+1)(2n+1)/6, Σ k³ = [n(n+1)/2]². Çarpım sembolü Π, ardışık çarpanları gösterir. Aritmetik dizide toplam = n(a₁+aₙ)/2; geometrik dizide toplam = a₁(qⁿ-1)/(q-1).\n\nBinom: (a+b)ⁿ açılımında genel terim C(n,k)·aⁿ⁻ᵏ·bᵏ. Katsayılar Pascal üçgeninde bulunur; (a+b)ⁿ'de en büyük katsayı ortada (n çift ise tek, n tek ise iki eşit orta). Binomda en büyük terim, a ve b katsayıları eşitse ortada; değilse oranla yaklaşılarak bulunur.\n\nBinom açılımında (a + b)^n ifadesinin genel terimi C(n, k) · a^(n-k) · b^k biçimindedir. x² katsayısını bulmak için ilgili terimi seçmek yeterlidir: (2 + x)^5 açılımında x² terimi C(5, 2) · 2³ · x² = 80x² olur. Toplam sembolü ise bir dizinin terimlerini toplamak için kullanılır ve kuralı algoritma yerine formülle yazılır.",
            "Örnek 1: Σ k (1..10) = 55.\nÖrnek 2: (x+1)⁵ açılımında x² katsayısı C(5,2) = 10.\nÖrnek 3: Aritmetik 2,5,8,... 10 terim: 10(2+29)/2 = 155.",
            "• Sembolik kuralları ezberleme, diziden türet.\n• Binom katsayısı C(n,k) = n!/(k!(n-k)!).\n• Binomda x^k katsayısı C(n, k) · sabit^(n-k) ile bulunur.",
            "• Σ üst-alt sınırlarını karıştırmak (n terim mi, n+1 mi).",
            "Verilen toplamı sembolik kurallarla hesaplayınız.", 10, 30,
            ["mebi", "ogm-yks"],
            [
                Q("1'den 20'ye kadar sayıların toplamı kaçtır?", "200", "210", "220", "190", "B", "n(n+1)/2 = 20·21/2 = 210."),
                Q("(x+1)⁴ açılımında x² katsayısı kaçtır?", "4", "6", "8", "12", "B", "C(4,2) = 6."),
                Q("İlk terimi 3, ortak farkı 4 olan aritmetik dizinin 10. terimi kaçtır?", "39", "40", "43", "36", "A", "aₙ = a₁ + (n-1)d = 3 + 9·4 = 39."),
                Q("(1 + x)^5 açılımında x² katsayısı kaçtır?", "5", "10", "15", "20", "B", "x² katsayısı C(5, 2) = 10 olur; genel terimde (1)^(5-2) çarpanı 1dir.")
            ],
            [
                E("Σ k² kuralını 1'den 5'e kadar uygulayınız.", "Kuralı yaz.", "55.", "5·6·11/6 = 55."),
                E("(2+x)³ açılımını yazıp x² katsayısını bulunuz.", "Binom.", "8 + 12x + 6x² + x³; x² katsayısı 6.", "C(3,1)·2²·x = 12x, C(3,2)·2·x² = 6x²."),
                E("(2 + x)^4 açılımında x² katsayısını bulunuz.", "C(4, 2) · 2² kuralını uygula.", "24", "Katsayı = C(4, 2) · 2² = 6 · 4 = 24 bulunur.")
            ]),

        Topic("ayt-mat-11", "ayt-matematik", "Karmaşık Sayılar",
            "Karmaşık sayı biçimi, i ve birimler; toplama-çarpama, karmaşık kök.",
            "Karmaşık sayıları işlemlere tabi tutar; kökleri biçimiyle yazarsın.",
            "Türev ve İntegral.",
            "Karmaşık sayı z = a + bi biçimindedir; i² = -1. Eşlenik: z̄ = a - bi. Modül: |z| = √(a²+b²). Toplama: gerçek ve sanal kısımlar toplanır. Çarpma: (a+bi)(c+di) = (ac-bd) + (ad+bc)i. Bölümede eşlenikle genişletilir: z/w = z·w̄/|w|².\n\nKarmaşık kökler: √(-4) = 2i. Üslü işlemler: i'nin kuvvetleri 4'er periyottur: i¹=i, i²=-1, i³=-i, i⁴=1. Rastgele büyük kuvvetlerde üslü 4'e bölünür. Gerçek katsayılı denklemlerde karmaşık kökler eşlenik çift gelir (katsayılar reel ise).\n\nKarmaşık sayılar a + bi biçiminde yazılır; i² = -1 olarak tanımlanır. Karmaşık sayıların eşleniği, sanal kısmın işaretinin değiştirilmesiyle elde edilir: z = a + bi ise z̄ = a - bi. Bir karmaşık sayı ile eşleniğinin çarpımı modülün karesine eşittir: z · z̄ = a² + b². Karmaşık sayılar toplanırken gerçek ve sanal kısımlar ayrı ayrı toplanır.",
            "Örnek 1: (3+2i) + (1-5i) = 4-3i.\nÖrnek 2: i²⁰²⁵ = i¹ = i (2025, 4'e bölünür).\nÖrnek 3: 1/(2+i) = (2-i)/5.",
            "• i² = -1 temeldir.\n• Reel katsayılı denklemde kökler eşlenik çifttir.\n• Eşlenik, sanal kısmın işaretini değiştirmektir; z ile eşleniğinin çarpımı a² + b²dir.",
            "• Sanal ve gerçek kısımları toplarken karıştırmak.",
            "Verilen karmaşık sayıyı biçimine göre işlemlere tabi tutunuz.", 11, 30,
            ["mebi", "ogm-yks"],
            [
                Q("i³ değeri kaçtır?", "1", "-1", "i", "-i", "D", "i³ = i²·i = -i."),
                Q("(2+i)(3-i) sonucu kaçtır?", "5+i", "5-i", "7+i", "6-i", "C", "6 -2i + 3i - i² = 6 + i + 1 = 7 + i."),
                Q("z = 3-4i sayısının modülü kaçtır?", "1", "5", "7", "25", "B", "|z| = √(9+16) = 5."),
                Q("z = 5 - 3i sayısının eşleniği hangisidir?", "5 + 3i", "-5 - 3i", "5 - 3i", "-5 + 3i", "A", "Sanal kısmın işareti değiştirilir: eşlenik 5 + 3i olur.")
            ],
            [
                E("i¹⁰ hesaplayınız.", "4 periyot.", "1.", "10 = 4·2 + 2 → i² = -1."),
                E("1/(1+i) ifadesini a+bi biçimine yazınız.", "Eşlenikle genişletin.", "(1-i)/2.", "(1+i)(1-i) = 2 → 1/(1+i) = (1-i)/2."),
                E("(4 + 2i) sayısı ile eşleniğinin çarpımını hesaplayınız.", "z · z̄ = a² + b² kuralını uygula.", "20", "4² + 2² = 16 + 4 = 20 olduğundan çarpım 20dir.")
            ]),

        Topic("ayt-mat-12", "ayt-matematik", "Kombinatorik ve Olasılık",
            "Permütasyon-kombinasyon; toplam-çarpım kuralı; koşullu olasılık ve bağımsızlık.",
            "Sayma yöntemleriyle olasılığı hesaplarsın; koşul ile bağımsızlığı ayırt edersin.",
            "Karmaşık Sayılar.",
            "Sayma: Toplam kuralı (bir iş A veya B yollarından biriyle yapılıyorsa yollar toplanır), Çarpım kuralı (A ve B ardışık yapılıyorsa yollar çarpılır). Permütasyon: n elemanın sıralanışı P(n,r) = n!/(n-r)!; kombinasyon: sıralama önemli değilse C(n,r) = n!/(r!(n-r)!).\n\nOlasılık: P(A) = istenen/olumlu. Boş olma olasılığı 1'dir. Koşullu olasılık: P(A|B) = P(A∩B)/P(B). Bağımsız olaylarda P(A∩B) = P(A)·P(B); birlikte olma P(A∪B) = P(A)+P(B)-P(A∩B). Zar ve kart örneklerinde eşit olasılıklı durum sayısı doğru sayılmalıdır.\n\nOlasılıkta en az bir ifadesi, ters olayın kullanımıyla kolayca çözülür: P(en az bir) = 1 - P(hiç). İki zar toplamında bunun için toplamı 7 olan durumlar dışındaki tüm kombinasyonlar sayılır. Bağımsız olaylarda P(A ∩ B) = P(A) · P(B), birbirini dışlayan olaylarda ise P(A ∪ B) = P(A) + P(B) olur.",
            "Örnek 1: C(5,2) = 10 farklı seçim.\nÖrnek 2: 4 kişilik sıralı grup: P(4,4) = 24.\nÖrnek 3: iki zar atışında toplam 7 olasılığı 6/36 = 1/6.",
            "• Sıralama önemliyse permütasyon, değilse kombinasyon.\n• Bağımlı olaylarda çarpma kuralı koşullu kullanılır.\n• En az bir sorusunda önce hiçini bul, 1den çıkar.",
            "• Her seçimi eşit olasılıklı saymak (yanlış örneklerde püf noktası).",
            "Verilen senaryoda olasılığı hesaplayınız.", 12, 30,
            ["mebi", "ogm-yks"],
            [
                Q("C(6,2) değeri kaçtır?", "12", "15", "30", "36", "B", "6·5/2 = 15."),
                Q("İki zar atıldığında toplamın 7 olma olasılığı kaçtır?", "1/6", "1/9", "1/12", "7/36", "A", "6 uygun durum / 36 = 1/6."),
                Q("A ve B bağımsız ise P(A∩B) nasıl bulunur?", "P(A)+P(B)", "P(A)·P(B)", "P(A)/P(B)", "P(A)-P(B)", "B", "Bağımsızlıkta birlikte olma olasılığı çarpılır."),
                Q("İki zar atıldığında en az bir kez 6 gelme olasılığı kaçtır?", "1/6", "11/36", "5/6", "1/36", "B", "Hiç 6 olmama 5/6 · 5/6 = 25/36; en az bir 6 = 1 - 25/36 = 11/36 olur.")
            ],
            [
                E("5 farklı kitaptan 2 tanesinin sıralı seçilme yolu sayısı.", "Permütasyon.", "20.", "P(5,2) = 5·4 = 20."),
                E("P(A)=0,3, P(B)=0,5 ve bağımsızlarsa P(A∪B) bulunuz.", "Birlikte olma kuralı.", "0,65.", "0,3+0,5-0,15 = 0,65."),
                E("Bir zar atıldığında en az bir kez 4 veya daha büyük sayı gelme olasılığını bulunuz.", "Ters olayın hiçini 1den çıkar.", "1/2", "4ün altında 1, 2, 3 vardır; hiç 4 üstü olmama 3/6 = 1/2. En az bir 4 üstü = 1 - 1/2 = 1/2 bulunur.")
            ]),

        Topic("tyt-fel-09", "tyt-felsefe", "Bilgi Çağı, Yapay Zeka ve Etik",
            "Bilgi toplumunun özellikleri; yapay zekâ'nın bilgi ve ahlak sorunları.",
            "Teknolojinin bilgiye erişim ve ahlaki sorumluluk üzerindeki etkisini değerlendirirsin.",
            "Bilim ve Teknoloji Felsefesi.",
            "Bilgi toplumunda üretim, bilgi ve iletişim teknolojilerine dayanır; bilgi hızla çoğalır ama doğruluk sorunu büyür. Yapay zekâ, insan zekâsına benzer görevleri yerine getiren sistemlerdir; öğrenme verilerine, algoritmasına ve eğitimine göre davranır.\n\nEtik sorular: Karar veren kim? (sorumluluk), veri kimin? (gizlilik), yanlılık kimden? (algoritma yanlılığı), işini kim kaybeder? (adalet). Bilgi çağında temel erdemler: dijital okuryazarlık, kaynak eleştirisi, gizliliğe saygı. Felsefi pozisyon: teknoloji araçtır; anlamı veren insanın niyeti ve toplumsal kurallardır — teknolojinin etkisi, yönetimiyle belirlenir.\n\nBilgi toplumunun temel dayanağı bilgiye ve teknolojiye erişimdir. Algoritmalar verilerden öğrenir; içindeki önyargıları da öğrenerek kararlarına yansıtır, bu durum algoritmik yanlılık olarak adlandırılır. Yapay zekâ sistemlerinde nihai sorumluluk, sistemi kullanan ve karar alanı sahibi olan tarafta kalır; sorumluluk makineye devredilemez.",
            "Örnek 1: Algoritma yanlılığı, eğitim verisindeki eşitsizliği tekrarlar.\nÖrnek 2: Deepfake, doğruluk ve güven sorununu gündeme getirir.\nÖrnek 3: Veri gizliliği, kişilik hakkının bir boyutudur.",
            "• Bilgi çoğalması, doğruluk garantisi değildir.\n• Yapay zekâ'nın kararı, verisi ve kuralıyla birlikte değerlendirilir.\n• Algoritmik yanlılık eğitim verisindeki önyargıdan gelir; sorumluluk karar sahibi insanda kalır.",
            "• Teknolojiyi kendi başına iyi/kötü diye nitelemek.",
            "Yapay zekânın eğitimde kullanımını iki felsefi açıdan değerlendiriniz.", 9, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Bilgi toplumunun temel dayanağı nedir?", "Tarım", "Bilgi ve iletişim teknolojileri", "Sanayi makinaları", "Deniz ticareti", "B", "Üretim ve iletişim bilgi teknolojileriyle yürütülür."),
                Q("Algoritma yanlılığının kaynağı nedir?", "Elektrik kesintisi", "Eğitim verisindeki eşitsizlik", "Ekran parlaklığı", "Kullanıcı sayısı", "B", "Sistem, verideki önyargıları öğrenip tekrarlar."),
                Q("Yapay zekâ kararlarında temel sorumluluk kime aittir?", "Makinenin kendisine", "Tasarlayan ve kullanan insana", "İnternete", "Veri tabanına", "B", "Etik sorumluluk, kararın arkasındaki insan ve kurumlarda kalır."),
                Q("Algoritmik yanlılığın temel kaynağı nedir?", "Donanım yetersizliği", "Eğitim verisindeki önyargılar", "İnternet hızı", "Ekran çözünürlüğü", "B", "Algoritma, veriyle eğitilir; verideki toplumsal önyargılar öğrenilip kararlara taşınır.")
            ],
            [
                E("Dijital okuryazarlığın iki boyutunu yazınız.", "Kaynak eleştirisi, kullanım.", "Kaynağı doğrulama ve etik/güvenli kullanım becerileri.", "Bilgiyi almak kadar sorgulamak da önemlidir."),
                E("Yapay zekâ'da gizlilik sorununu bir örnekle açıklayınız.", "Veri.", "Sağlık verilerinin izinsiz kullanımı; kişisel verilerin korunması gerekir.", "KVKK gibi kurallar bu yüzden vardır."),
                E("Yapay zekâ destekli bir kararda sorumluluğun kimde olduğunu ve nedenini yazınız.", "Karar sahibini düşün.", "Karar alanın yetkili kişide veya kurumdadır.", "Araç karar üretse de sonucu uygulayan ve denetleyen taraf sorumludur; bu yüzden kararlar denetlenebilir olmalıdır.")
            ]),

        Topic("tyt-fel-10", "tyt-felsefe", "Çevre Etiği ve Hayvan Hakları Felsefesi",
            "Doğanın içsel değeri; antroposentrik-eko merkezli bakış; sürdürülebilirlik.",
            "Çevresel kararları farklı etik bakış açılarıyla değerlendirirsin.",
            "Bilgi Çağı, Yapay Zeka ve Etik.",
            "Antroposentrik (insan odaklı) görüş: doğanın değeri insanın yararından gelir. Eko merkezci görüş: ekosistemin kendine özgü bir değeri vardır; türler ve doğal süreçler korunmalıdır. Biyosentrik görüş: her canlının yaşam hakkıdır.\n\nÇevre etiğinin sorunları: kirlilik, kaynakların tükenmesi, türlerin yok olması, iklim değişikliği. Sürdürülebilirlik, bugünkü ihtiyacın gelecek kuşakların hakkını elinden almadan karşılanmasıdır. Felsefi tartışma: Doğa yalnızca araç mı, yoksa kendisi için değerli bir bütün mü? Pratik sonuç: koruma, paylaşma ve ölçülü tüketim; karar alınırken hem bugüne hem geleceğe hesap verilebilirlik aranır.\n\nAntroposentrik yaklaşım değeri insan merkezine alır, doğayı insanın hizmetinde görür. Eko merkezci görüş ise ekosistemin kendisinde değer bulunduğunu savunur ve tüm varlıkların karşılıklı bağımlılığını vurgular. Sürdürülebilirlik, bugünkü kaynakların gelecek kuşaklara da yetecek biçimde kullanılması ilkesine dayanır.",
            "Örnek 1: Bir ormanı yalnızca kereste olarak görmek antroposentrik yaklaşımdır.\nÖrnek 2: Türlerin yok olmasına karşı çıkmak eko merkezci bir tutumdur.\nÖrnek 3: Yenilenebilir enerji, gelecek kuşaklara sorumluluğun yansımasıdır.",
            "• İçsel değer tartışması, korumanın gerekçesini belirler.\n• Sürdürülebilirlik, nesiller arası adalet ilkesidir.\n• Sürdürülebilirlikte kaynak kullanımı gelecek kuşakların hakkını gözetir; kaynaklar sınırlıdır.",
            "• Çevre etiğini yalnızca insan yararıyla sınırlamak.",
            "Bir çevre kararını iki farklı etik bakışla değerlendiriniz.", 10, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Antroposentrik yaklaşım doğayı nasıl değerlendirir?", "Kendisi için değerli", "İnsanın yararına göre değerli", "Değersiz", "Yalnızca hayvanlar için değerli", "B", "İnsan odaklı görüş, değeri insan yararından türetir."),
                Q("Sürdürülebilirlik kavramının temel ilkesi nedir?", "Hızlı tüketim", "Gelecek kuşakların hakkını gözetmek", "Yalnızca bugünü düşünmek", "Kaynakları sınırsız kullanmak", "B", "İnsanlar arası adalet, nesiller arası adaletle tamamlanır."),
                Q("Eko merkezci görüşün savunduğu nedir?", "Ekosistemin kendine özgü değeri", "İnsanın doğa üzerindeki mutlak üstünlüğü", "Tüketimin artırılması", "Doğanın yalnızca sanat için korunması", "A", "Değer, ekosistem ve türler için vardır."),
                Q("Eko merkezci görüş doğayı nasıl değerlendirir?", "İnsanın hizmetinde bir kaynak olarak", "Kendisinde değer taşıyan bir bütün olarak", "Yalnızca ekonomik değeri olan bir varlık olarak", "Geliştirilmesi gereken bir alan olarak", "B", "Ekolojik merkezizm, değeri insan dışında tüm ekosisteme ve varlıklara tanır.")
            ],
            [
                E("Antroposentrik ile eko merkezci görüşü bir örnekle ayırınız.", "Değer kaynağı.", "Bir nehri enerji üretimi için değerlendirmek insan odaklı; nehrin kendine özgü ekosistem hakkı olduğunu savunmak eko merkezcidir.", "İki yaklaşım farklı koruma gerekçeleri üretir."),
                E("Sürdürülebilirliğe bir günlük hayattan örnek veriniz.", "Ölçülü tüketim.", "Geri dönüşüm, enerji tasarrufu ve yenilenebilir kaynak kullanımı.", "Bugünkü tüketim gelecek kuşakları mağdur etmez."),
                E("Günlük hayattan sürdürülebilir bir kaynak kullanımı örneği verip açıklanız.", "Tüketim ve tasarruf üzerinden düşün.", "Ambalaj atıklarının azaltılması.", "Tek kullanımlık ambalaj yerine yeniden kullanılabilir ürünler tercih edilerek kaynak tüketimi ve atık miktarı azaltılır.")
            ]),

        Topic("tyt-fel-11", "tyt-felsefe", "Estetik: Güzel, Sanat ve Yargı",
            "Güzelin tanımı, estetik yargı; sanatın sınırı ve zevkin tartışılırlığı.",
            "Estetik yargıyı gerekçelendirir; sanat eserini farklı ölçütlerle yorumlarsın.",
            "Çevre Etiği ve Hayvan Hakları Felsefesi.",
            "Estetik, güzel ve çirkinin doğalını araştırır. Güzelin tanımları: uyum ve oran (klasik), biçimsel düzen (formalizm), hoşlanma uyandırması (duygusal), ilginçlik (modern). Estetik yargı iddia ederken gerekçe ister: 'Bu eser güzeldir çünkü dengesi, derinliği, özgünlüğü vardır.'\n\nSanatın sınırı sorunu: Bir pisuar sanat mıdır? Hazır nesneler, konsept sanat ve geleneğin rolü tartışması. Zevk tartışılmaz iddiası (Hume) ile zevkin eğitilebilirliği karşılaştırılır. Yorumda üç öğe: eser (biçim/üslup), sanatçı (niyet), alıcı (bağlam ve kültür). Estetik deneyim, hem nesnel özellikleri hem öznel deneyimi birlikte içerir.\n\nEstetik yargı, bir nesnenin güzel olduğunu bildirirken gerekçe ister; yalnız kişisel zevk bildirimi estetik yargı sayılmaz. Güzelliği uyum ve orana dayandıran anlayış klasik çağda öne çıkmıştır. Aynı eserin farklı kültürlerde farklı yorumlanması, estetik deneyimin kültürel bağlamla biçimlendiğini gösterir.",
            "Örnek 1: Orantıya dayalı güzel anlayışı mimaride karşılık bulur.\nÖrnek 2: Hazır nesne tartışması, sanatın sınırını sorgular.\nÖrnek 3: Aynı eser, farklı kültürlerde farklı yorumlanabilir.",
            "• Estetik yargı gerekçe ister.\n• Sanat sınırı, geleneğe ve bağlama göre değişir.\n• Estetik yargı iddia değil, gerekçeli bir hükümdür; yorum kültüre göre değişebilir.",
            "• Zevki tartışmaz sanıp yorumu kapatmak.",
            "Bir eseri estetik ölçütlerle yorumlayınız.", 11, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Estetik yargının özelliği nedir?", "Kanıt gerektirmez", "Gerekçe ile savunulabilir", "Herkes için zorunludur", "Yalnızca bilimle doğrulanır", "B", "Estetik tercihler tartışılır ve gerekçelendirilir."),
                Q("Güzelin uyum ve orana dayalı tanımı hangi çağda öne çıkar?", "Klasik Yunan", "Modern", "Postmodern", "Orta Çağ", "A", "Klasik anlayışta oran ve simetri merkezdedir."),
                Q("Aynı eserin farklı kültürlerde farklı yorumlanmasının nedeni nedir?", "Eserin bozulması", "Yorumun kültür ve bağlamla biçimlenmesi", "Göz bozukluğu", "Teknik hata", "B", "Alıcının kültürel birikimi estetik deneyimi şekillendirir."),
                Q("Estetik yargının ayırt edici özelliği nedir?", "Nesnel olgusal olması", "Gerekçelendirilebilir olması", "Deneyle kanıtlanması", "Herkes için zorunlu olması", "B", "Estetik yargı, zevk bildirimi olmaktan çıkıp savunulabilir bir gerekçeye dayandığında yargı olur.")
            ],
            [
                E("Estetik yargıya bir örnek ve gerekçe yazınız.", "İddia + gerekçe.", "'Bu şiir güzeldir çünkü imge kullanımı özgün ve ritmi duyguyu güçlendiriyor.'", "Gerekçe, yargıyı tartışılır kılar."),
                E("Sanatın sınırını belirleyen üç faktörü yazınız.", "Gelene, sanatçı, kurum.", "Sanat dünyasının kabulü, bağlam ve niyet, sergileme/kurumsal çerçeve.", "Hazır nesne tartışması bu faktörleri görünür kılar."),
                E("Aynı şiirin iki farklı kültürde farklı yorumlanabileceğini açıklayınız.", "Kültürel bağlamı düşün.", "Kültür, sembolleri ve değerleri farklı yorumlar.", "Şiirdeki imge ve değerler kültürel deneyimle şekillendiğinden, aynı metin farklı okuyucularda farklı anlam ve beğeni oluşturur.")
            ]),

        Topic("tyt-fel-12", "tyt-felsefe", "Felsefe Tarihi: Klasik Çağlar ve Düşünürler",
            "İlk çağ felsefesinden modernliğe düşünce akımları; önemli düşünürlerin temel tezleri.",
            "Düşünürleri tezleriyle eşleştirir; akımların tarihsel gelişimini açıklarsın.",
            "Estetik: Güzel, Sanat ve Yargı.",
            "İlk Çağ: Sokrates (bilmeyi bilmek), Platon (idealar dünyası), Aristoteles (mantık, doğa). Orta Çağ: skolastik felsefe (Aquino), iman-akıl ilişkisi. Modern: Descartes (düşünüyorum, öyleyse varım), Hume (deney), Kant (saf akıl, ahlak yasası: öyle davran ki...).\n\n19. yy sonrası: Hegel (tarihın rasyonel süreci), Marx (ekonomik yapı), Nietzsche (değerlerin yeniden değerlendirilmesi), Freud (bilinçaltı). 20. yy: varoluşçuluk (Sartre, özgür irade), analitik felsefi dil, postmodern (Lyotard). Her düşünür, çağının sorusuna yanıt verir; akımlar birbirini izler ve tartışır.\n\nKlasik çağ felsefesinde Descartes yöntematik şüpheyle bilgiyi sağlam temele oturtmayı, Platon ise gerçekliği idealar dünyasında aramıştır. Varoluşçuluk özden önce varoluşu savunur: insan önce var olur, sonra kendini tanımlar. Modern ahlak felsefesinde Kant, eylemlerin yalnız iyi niyetle değil evrensel yasa olabilme ilkesiyle değerlendirilmesini şart koşar.",
            "Örnek 1: Descartes, bilginin temelini kesinlikte aradı.\nÖrnek 2: Kant, ahlakın evrensel ilkesini 'emir' olarak formüle etti.\nÖrnek 3: Sartre, insanı önceden belirlenmemiş olarak tanımlar.",
            "• Düşünür-tema eşleştirmesi, tarih anlamanın anahtarıdır.\n• Her akım, önceki dönemin sorusuna yeniden yaklaşır.\n• Kant için eylem evrensel yasa olabilmeli; yalnız sonuç değil niyet de ahlaki değeri belirler.",
            "• Düşünürleri yalnızca cümleleriyle ezberlemek.",
            "Verilen düşünceyi düşünürü ve çağında bağlamıyla açıklayınız.", 12, 20,
            ["ogm-materyal", "eba"],
            [
                Q("'Düşünüyorum, öyleyse varım' tezini ortaya koyan kimdir?", "Platon", "Descartes", "Kant", "Sartre", "B", "Descartes, kesin bilgi temelini düşünceye dayandırdı."),
                Q("Platon'un idealar öğretisine göre gerçeklik nedir?", "Yalnızca duyumlar", "Değişmeyen idealar dünyası", "Ekonomik üretim", "Dil kuralları", "B", "Duyusal dünya, ideaların kopyasıdır."),
                Q("Varoluşçuluğun temel tezi nedir?", "İnsan önce vardır, sonra tanımlanır", "Kader önceden belirlenmiştir", "Toplum bireyi belirler", "Bilim her şeyi çözer", "A", "Varoluşçulukta öz, eylemlerle oluşturulur."),
                Q("Kantın ahlak anlayışında bir eylemin ahlaki olmasının ölçütü nedir?", "Sonuçların başarısı", "Evrensel yasa olabilmesi", "Toplumun onayı", "Kişisel kazanç", "B", "Kante göre eylem, herkes için geçerli bir yasa olabiliyorsa ahlakidir; bu yüzden ilke ve niyet öne çıkar.")
            ],
            [
                E("Sokrates yöntemini iki cümleyle açıklayınız.", "Soru sorma, ironi.", "Sürekli sorularla varsayımları sınar; insanın bilmediğini fark etmesini sağlar.", "Bu yöntem, diyalogla öğrenmenin temelidir."),
                E("Kant'in ahlak ilkesini örneklemeyi veriniz.", "Evrensellik testi.", "Bir kuralı herkes için geçerli kılmayı göze alıyorsan, o eylem ahlaklıdır.", "Yalan örneğinde: herkes yalan söyleseydi güven yıkılırdı."),
                E("Kantın ahlak ilkesini örnek bir durumla açıklayınız.", "Evrensel yasa testini uygula.", "Yalan söylenip söylenemeyeceği evrensel sınanır.", "Yalan herkes tarafından yaygınlaştırılsaydı güven çökerdi; bu yüzden Kant, yalanın evrensel yasa olamayacağını söyleyerek onu ahlaka aykırı bulur.")
            ]),

        Topic("tyt-din-09", "tyt-din-kulturu", "Din, Bilim ve Akıl",
            "Din ile bilimin alanları, evrensel kanılar; din-bilim ilişkisinde yorum yaklaşımları.",
            "Din ve bilimin soru alanlarını ayırır; ilişkilerini adil biçimde değerlendirirsin.",
            "Dinler ve Hoşgörü Kültürü.",
            "Bilim, gözlem ve deneyle evrenin 'nasıl' sorusunu araştırır; din, anlamı ve 'neden' sorusunu ele alır. Alanları kesişse de yöntemleri farklıdır: bilim tekrarlanabilirlik ister, din inanç ve ahlaki rehberlik sunar.\n\nYaklaşımlar: Çatışma (bilim dinin yerini alır), Uyum (ikisi farklı sorulara yanıt verir), Diyalog (birlikte insanı anlama). İslam geleneğinde akıl, gözlem ve tefekkür önemlidir; Kur'an'da gözlem ve düşünmeye vurgu yapılır. Bilimsel buluşlar, evrenin kendi düzenine işaret eder; din-bilim tartışmalarında alanları karıştırmamak, önyargısız kanıt okumak esastır.\n\nBilimin temel yöntemi gözlem, deney ve tekrarlanabilirliktir; din ise anlam, değer ve amaç sorularını ele alır. Kur an, akıl ve gözlemle düşünmeye, araştırmaya sıkça vurgu yapar. Din ile bilim farklı soru alanlarına sahip olduğunda birbirini tamamlar; çatışma yalnızca her ikisinin de aynı konuda bağlayıcı iddiada bulunduğu durumlarda yaşanır.",
            "Örnek 1: 'Dünya nasıl oluştu?' bilimin; 'var oluşun anlamı nedir?' dinin sorusudur.\nÖrnek 2: İlahiyat, felsefe ve bilim diyalog içinde çalışabilir.\nÖrnek 3: Bilimsel teori, kesin inanç değil, sınanabilir açıklamadır.",
            "• Bilim teori üretir, dini itikat değiştirmez.\n• Alanları karıştırmak, gereksiz çatışma yaratır.\n• Bilim nasıl sorusunu, din neden sorusunu yanıtlar; ikisi farklı soru alanlarında buluşur.",
            "• Bilimsel buluşları doğrudan dini kanıt gibi sunmak.",
            "Bir konuda din ile bilimin sorularını ayırarak açıklayınız.", 9, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Bilimin temel yöntemi nedir?", "İnanç", "Gözlem ve deney", "Gelenek", "Otorite", "B", "Bilim, tekrarlanabilir gözlem ve sınanabilirlik üzerine kuruludur."),
                Q("Din ile bilim arasındaki ilişki için hangisi söylenebilir?", "Her zaman çatışadırlar", "Alanları farklıdır, diyalog kurabilirler", "Bilim dini tamamen çürütmüştür", "Din bilimin alanına girmez", "B", "Farklı sorular sordukları için alanları ayrılabilir, diyalog mümkündür."),
                Q("Kur'an'da sıkça vurgulanan kavramlardan biri hangisidir?", "Gözlem ve düşünme", "Deneyden kaçınma", "Akli kapatma", "Geleneğe bağlılık", "A", "Tefekkür ve gözlem, dinin öğütlediği tutumlardandır."),
                Q("Bilimin soru alanına hangisi girer?", "Hayatın anlamı", "Gözlemlenebilir olguların açıklanması", "Ahlaki değerlerin kaynağı", "Ölüm sonrası hayat", "B", "Bilim, gözlem ve deneyle sınanabilen olgusal açıklamaları konu alır; anlam ve değer soruları alanın dışındadır.")
            ],
            [
                E("Bilim ile dinin soru alanlarına birer örnek yazınız.", "Nasıl vs neden.", "Bilim: yağmurun oluşum süreci; din: hayatın anlamı ve ahlaki sorumluluk.", "İkisi aynı soruya farklı yöntemlerle yaklaşmaz."),
                E("Çatışma ve uyum yaklaşımlarını bir cümleyle karşılaştırınız.", "İlişki tanımı.", "Çatışma: alanların örtüşüp birinin diğerini yok edeceğini; uyum: farklı sorulara yanıt verdiklerini savunur.", "Uyum yaklaşımı diyalog için alan açar."),
                E("Din ile bilim arasındaki uyum yaklaşımını bir cümleyle açıklayınız.", "Tamamlayıcılığı anlat.", "İkisi farklı sorularda birbirini tamamlar.", "Uyum yaklaşımına göre din insanın anlam ve amaç arayışını, bilim ise olgusal açıklamaları karşılığıyla ele aldığı için birbirini tamamlarlar.")
            ]),

        Topic("tyt-din-10", "tyt-din-kulturu", "İslam'da Adalet, Paylaşım ve Yardımlaşma",
            "Adalet ilkesi; zekât, sadaka, infak; komşuluk ve toplumsal dayanışma ilkeleri.",
            "Adalet ve paylaşım öğütlerini günlük hayata uygular; yardımlaşmanın türlerini tanırsın.",
            "Din, Bilim ve Akıl.",
            "Adalet, herkese hakkını vermektir; dinin temel ilkelerindendir, ayrımcılığı reddeder. Paylaşımın zorunlu olanı zekât (malın belirli oranının belirli kişilere verilmesi), gönüllü olanı sadaka ve infaktır; kaynakları artıranı sadakat-i cariye (sürekli iyilik) sayılır.\n\nToplumsal dayanışma: komşuya hak, muhtaça yardım, yetim ve düşküne sahip çıkmak. İslam sosyal ahlakı, bireysel kurtuluş ile toplumsal sorumluluğu birlikte görür; servet, paylaşıldıkça bereketlenir anlayışını benimser. Pratikte: hakkını ver, borçluya kolaylık göster, iftiradan sakın, emaneti koru.\n\nAdalet, herkese hakkını eksiksiz vermektir ve İslamın temel ilkesidir. Zekat ile sadaka arasında fark vardır: zekat belirli malın belirli oranından farz olarak verilir, sadaka ise gönüllü ve isteğe bağlıdır. Toplumsal dayanışmayı güçlendiren davranışlar, yardımlaşma, doğru söz ve birbirinin hakkını gözetmeyi içerir.",
            "Örnek 1: Zekât, malın yıllık bir kısmını ihtiyaç sahiplerine aktarmaktır.\nÖrnek 2: Komşusu açken tok yatan kimse değildir (hadis öğüdü).\nÖrnek 3: İnfak, malları artırma niyetiyle paylaşmaktır.",
            "• Adalet, iyilik yapmaktan farklıdır: hakkını vermektir.\n• Zekât farz, sadaka nafile ibadettir.\n• Zekat farz ve orana bağlıdır, sadaka gönüllüdür; dayanışma yardımlaşma ve hak gözetimiyle güçlenir.",
            "• Yardımı yalnızca bağışla sınırlayıp sosyal adaleti unutmak.",
            "Paylaşımın türlerini örnekleriyle açıklayınız.", 10, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Adalet ilkesinin temel anlamı nedir?", "Herkesi aynı sevmek", "Herkese hakkını vermek", "Yalnızca yakınları korumak", "Vergi toplamak", "B", "Adalet, ölçülü ve tarafsız hak dağıtımıdır."),
                Q("Zekât ile sadakanın farkı nedir?", "Zekât farz, sadaka gönüllüdür", "İkisi de farzdır", "Sadaka farzdır", "Farkları yoktur", "A", "Zekâtın miktarı ve alıcıları belirlidir; sadaka dilediğince verilir."),
                Q("Aşağıdakilerden hangisi toplumsal dayanışmayı güçlendirir?", "Emaneti gizlemek", "Komşuya hak vermek", "Borçluyu sıkıştırmak", "İftira etmek", "B", "Komşuluk hakları, dinin öğütlediği sosyal sorumluluktur."),
                Q("Zekât kimlere verilir?", "Kuranda belirlenen sekiz sınıf kişiye", "Yalnız akrabaya", "Herkes serbestçe dağıtır", "Yalnız ibadethaneye", "A", "Zekat, Kuranda sayılan sekiz sınıf kişiye verilir; bu şekilde servetin toplumda dolaşımı sağlanır.")
            ],
            [
                E("Sadakat-i cariye ne demektir?", "Sürekli iyilik.", "Verilen iyiliğin kesintisiz sürmesi; hayır işlerinin alışkanlık hâline gelmesi.", "Tek seferlik bağıştan farklı olarak süreklilik taşır."),
                E("Günlük hayatta adaleti gösteren bir davranış yazınız.", "Hakkı vermek.", "İş yerinde emeğin karşılığını tam ödemek, sözünde durmak.", "Adalet büyük olaylarda değil, günlük ölçüde de uygulanır."),
                E("Günlük hayatta adaleti gösteren bir davranışı örnek verip açıklayınız.", "Hakkı gözetmeyi düşün.", "Sıra beklerken öne geçmemek.", "Ortak bir hizmette sıra gözetmek, herkesin hakkını eşit almasını sağlar; bu davranış adaletin küçük ama etkili bir yansımasıdır.")
            ]),

        Topic("tyt-din-11", "tyt-din-kulturu", "Din, Sağlık ve Ruh Sağlığı",
            "Temizlik ibadeti, beden sağlığına dinin yaklaşımı; stres, sabır ve ruh sağlığı.",
            "Dinin sağlık üzerindeki koruyucu öğütlerini günlük uygulamalarla ilişkilendirirsin.",
            "İslam'da Adalet, Paylaşım ve Yardımlaşma.",
            "İslam, beden ve ruh bütünlüğünü korumayı önemser: temizlik (abdest, gusül, hijyen), dengeli beslenme, israftan kaçınmak, zararlı maddelerden sakınmak. Bedene zarar vermek sorumluluk doğurur; sağlığa zarar veren davranışlar dinen de toplumsal olarak da sakıncalıdır.\n\nRuh sağlığı: sabır, şükür, tevekkül, dua ve topluluk desteği bireyi stres ve kaygıya karşı korur. İslam, üzüntüde ümitsizliği yasaklar; yardım istemek ve paylaşmak ruhsal yükü hafifletir. Manevi destek, profesyonel tedavinin yerine geçmez; din, tedaviyi tamamlayıcı bir kaynaktır. İslam tarihi boyunca hastaneler, şifahaneler ve hijyen kuralları bu anlayışın kurumsal yansımasıdır.\n\nTemizlik, İslamda hem beden hem çevre temizliği olarak ibadetin bir parçası sayılır. Ruh sağlığını koruyan dinî tutumlar arasında dua, şükür, tevekkül ve topluma faydalı olma yer alır. Manevi destek ile tıbbi tedavi birbirinin yerine geçmez; din, tedaviyi engellemez, tam tersine iyileşmeye umut ve sabır kazandırır.",
            "Örnek 1: Abdest, hem ibadet hem hijyenik bir alışkanlıktır.\nÖrnek 2: İsraftan kaçınmak sağlık ve ahlak ortak değeridir.\nÖrnek 3: Dua, kaygıyı ifade etmenin ve dayanmanın yoludur.",
            "• Temizlik, ibadet ve sağlık birlikte düşünülür.\n• Manevi destek, tıbbi tedavinin yerine geçmez.\n• Manevi destek tedavinin yerine geçmez; temizlik hem beden hem ibadet gereğidir.",
            "• Ruh hastalıklarını yalnızca ibadetle çözmeye çalışmak.",
            "Sağlığı korumak için dinin öğütlediği üç davranışı yazınız.", 11, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Temizliğin dindeki yeri nedir?", "İbadetle bağlantılıdır", "Önemsizdir", "Yalnızca toplumsal bir alışkanlıktır", "Zorunlu değildir", "A", "Abdest ve hijyen, ibadet ve sağlık birlikteliğini gösterir."),
                Q("Ruh sağlığını koruyan dinî tutumlardan biri hangisidir?", "Ümitsizlik", "Sabır ve şükür", "Kıskançlık", "Kibir", "B", "Sabır, şükür ve topluluk desteği ruhsal dayanıklılığı güçlendirir."),
                Q("Manevi destek ile tıbbi tedavi arasındaki ilişki nedir?", "Biri diğerinin yerine geçer", "Birlikte yürütülebilir", "Hiçbir zaman bir arada olmaz", "Tıbbi tedavi dinen yasaktır", "B", "İkisi farklı alanlarda görev yapar; tamamlayıcıdırlar."),
                Q("Hastalık hâlinde dinin öğütlediği tutum nedir?", "Tedaviye yönelmek ve sabretmek", "Tedaviden kaçınmak", "Yalnız dua etmek", "Kimselere görünmemek", "A", "Din, hastalığın tedavi edilmesini emreder; manevi destek ise sabır ve umut kazandırarak iyileşmeyi destekler.")
            ],
            [
                E("Dinin sağlıkla ilgili üç öğüdünü yazınız.", "Temizlik, dengeli beslenme, zarardan kaçınma.", "Temiz ol, israf etme, zararlı maddelerden uzak dur.", "Beden, emanet olarak görülür."),
                E("Stresli bir dönemde hangi dinî-ruhsal desteklerden yararlanılır?", "Dua, sabır, paylaşım.", "Dua etmek, güvenmek, güvendiğin kişiyle paylaşmak ve gerekirse uzman desteği istemek.", "Uzman desteği almak dinen sakıncalı değildir."),
                E("Sağlıklı bir yaşam için dinin öğütlediği üç davranışı yazınız.", "Temizlik, denge ve topluluk üzerinden.", "Temizlik, ölçülülük ve doğru beslenme.", "Bedensel temizlik, yeme içmede ölçülülük ve zararlı maddelerden kaçınmak, dinin sağlıklı yaşama yönelik öğütlerindendir.")
            ]),

        Topic("tyt-din-12", "tyt-din-kulturu", "Gençlik, Bağımlılık ve Koruyucu Değerler",
            "Madde ve teknoloji bağımlılığı; risk faktörleri, koruyucu değerler ve doğru yardım yolu.",
            "Bağımlılığın zararlarını tanır; koruyucu değerler ve yardım kaynaklarını doğru kullanırsın.",
            "Din, Sağlık ve Ruh Sağlığı.",
            "Bağımlılık, bir madde veya davranışın kontrolü ele almasıdır: sigara, alkol, uyuşturucu; ayrıca kontrolsüz oyun ve teknoloji kullanımı. Risk faktörleri: merak, akran baskısı, stres, boş zaman, kolay erişim. Zararları: sağlık, aile, okul/iş ve ahlaki çöküntü.\n\nKoruyucu değerler: güçlü aile bağları, dini duyarlılık, eğitim hedefi, olumlu arkadaş çevresi, boş zamanı üretici değerlendirme. İslam, zararlı maddeleri ve israfı yasaklar; beden sağlığını korumayı emreder. Yardım yolu: önce güvendiğin yetişkin, okul rehberlik servisi, aile hekimi ve bağımlılıkla mücadele merkezleri. Erken fark etmek ve başvurmak, tedavinin başarısını artırır.\n\nBağımlılık, bir madde veya davranışa karşı direnememe durumudur ve kişiyi önce kendi çevresinden uzaklaştırır. Koruyucu etkenler, riskli davranışa başlamayı önleyen faktörlerdir; güçlü aile bağları, doğru arkadaş seçimi ve bilinçli kullanım bunlara örnektir. Dinin zararlı maddelere yaklaşımı, bedenin bir emanet olduğu ilkesine dayanarak kullanımı yasaklar.",
            "Örnek 1: Akran baskısı, ilk deneme nedenlerinin başında gelir.\nÖrnek 2: Boş zamanı spor/okuma ile doldurmak koruyucudur.\nÖrnek 3: Bağımlılıkta uzman desteği almak zayıflık değil, akıllıca ilk adımdır.",
            "• Bağımlılık bir sağlık sorunudur, utangaçlık değil yardım gerektirir.\n• Koruyucu değerler, risk anında bireyi sınırlar.\n• Beden emanettir; koruyucu aile ve arkadaş çevresi bağımlılığa karşı en güçlü savunmadır.",
            "• Bağımlılığı yalnızca irade zayıflığı sanmak.",
            "Bağımlılıktan korunma için üç kişisel strateji yazınız.", 12, 20,
            ["ogm-materyal", "eba"],
            [
                Q("Bağımlılıkta ilk başvurulması gereken kimdir?", "Sosyal medya", "Güvendiğin yetişkin veya uzman", "Arkadaş grubu", "Satıcı", "B", "Yetişkin ve uzman desteği, sürecin en doğru başlangıcıdır."),
                Q("Aşağıdakilerden hangisi koruyucu bir etkendir?", "Akran baskısı", "Güçlü aile bağları", "Boş zamanı değersiz geçirmek", "Stresi bastırmak", "B", "Aile bağları, bireyi risk davranışlarından korur."),
                Q("Dinin zararlı maddelere yaklaşımı nedir?", "Taviz verir", "Sağlığı koruyacak biçimde sakınmayı öğütler", "Hiç bahsetmez", "Yalnızca yetişkinlere yasaklar", "B", "Zarardan sakınma, dinin ortak ilkesidir."),
                Q("Aşağıdakilerden hangisi bağımlılığa karşı koruyucu bir etkendir?", "Sosyal medyada geçirdiği sürenin artması", "Güçlü aile bağları ve doğru arkadaş seçimi", "Stres anında maddeye başvurmak", "Tek başına geçirilen boş zamanların artması", "B", "Destekleyici aile ve olumlu arkadaş çevresi, bireyi riskli davranışlardan koruyan en önemli etkenlerdendir.")
            ],
            [
                E("Bağımlılığın kişisel ve toplumsal zararlarını ikişer örnekle yazınız.", "Sağlık, aile, iş.", "Kişisel: hastalıklar, konsantrasyon kaybı; toplumsal: aile çatışması, iş verimliliğinin düşmesi.", "Zararlar birbirini besler."),
                E("Teknoloji bağımlılığını önlemek için günlük bir plan örneği veriniz.", "Sınır ve alternatif.", "Ekran süresi sınırı + spor/okuma zamanı + ders sonrası ödül sistemi.", "Bilinçli kullanım, alışkanlığı kontrol altına alır."),
                E("Zararlı madde kullanımından kaçınmak için geliştirilebilecek iki kişisel stratejiyi yazınız.", "Önceden plan yapmak.", "Reddetme becerisi ve alternatif etkinlik planı.", "İlk teklifte kararlıca reddetmek ve boş zamanları spor veya hobiyle doldurmak, kullanıma yönelmeyi azaltan etkili stratejilerdir.")
            ]),

        Topic("ayt-fiz-09", "ayt-fizik", "İtme, Momentum ve Çarpışmalar",
            "İtme-momentum ilişkisi; esnek-esnek olmayan çarpışmalar; korunum yasaları.",
            "Momentum korunumunu uygular; çarpışma türlerini enerji açısından ayırt edersin.",
            "Vektörler ve Kuvvet.",
            "İtme: J = F·Δt = Δp (momentum değişimi). Momentum p = m·v vektörseldir. Kapalı sistemde toplam momentum korunur; dış kuvvet yoksa önce ve sonra eşittir. Enerji korunumu ayrı bir şarttır: esnek çarpışmada kinetik enerji de korunur.\n\nÇarpışma türleri: Tam esnek (en yüksek hız aktarımı), tam esnek olmayan (birlikte hareket, kinetik enerji kaybı), yarı esnek. Sabit kütleli iki parçacığın çarpışmasında merkez kütle kütlesiyle hesaplanır. Roket ve jet ilkesi, atılan parçanın ters itmesiyle açıklanır: toplam momentum değişmez.\n\nİtme, kuvvetin zamanla çarpımıdır: I = F · Δt ve birim momentum değişimidir. Kapalı sistemde toplam momentum korunur; tam esnek olmayan çarpışmalarda ise kinetik enerji kaybolabilir ama momentum daima korunur. Cisimler durgunsa ve birbirine yapışıyorsa ortak hız momentumun kütleye bölünmesiyle bulunur.",
            "Örnek 1: 2 kg kütle, 3 s'de 6 m/s hızlanırsa J = 12 N·s.\nÖrnek 2: Durgun iki kütle çarpışıp birleşiyorsa toplam momentum sıfır kalır.\nÖrnek 3: Çarpışmada F·Δt = mv₂ - mv₁.",
            "• Momentum vektördür; yön işaretlenir.\n• Esneklik, enerjinin korunup korunmadığını belirler.\n• Kapalı sistemde momentum korunur; çarpışmada momentum değişimi itmeye eşittir.",
            "• Momentum ile kinetik enerjiyi aynı sanmak.",
            "Verilen çarpışmada hızları momentum korunumuyla bulunuz.", 9, 30,
            ["ogm-yks", "eba"],
            [
                Q("Kapalı sistemde toplam momentum neye eşittir?", "Sürekli değişir", "Sabit kalır", "Her zaman sıfırdır", "Kinetik enerjiye eşittir", "B", "Dış kuvvet yoksa toplam momentum değişmez."),
                Q("Tam esnek olmayan çarpışmada ne korunur?", "Kinetik enerji", "Toplam momentum", "Yalnızca hız", "Hiçbir şey", "B", "Momentum her çarpışmada, kinetik enerji yalnızca esenkte korunur."),
                Q("İtme birimi nedir?", "N", "N·s", "J", "kg·m/s²", "B", "İtme, kuvvetin zamana integrali veya momentum değişimidir: N·s = kg·m/s."),
                Q("Durgun 4 kg lık cisme 2 kg lık bir parçanın 6 m/s hızla çarpması ve yapışması sonucu ortak hız kaç m/s olur?", "1", "2", "3", "6", "B", "Momentum korunur: 2 · 6 = (4 + 2) · v olduğundan v = 12 / 6 = 2 m/s bulunur.")
            ],
            [
                E("0,5 kg'lık top, 0,1 s'de 20 m/s ile duvara çarpıp aynı hızla dönerse itmeyi bulunuz.", "Vektörel değişim.", "20 N·s.", "Δv = 40 m/s (yön değişimi) → J = 0,5 × 40 = 20 N·s."),
                E("Durgun 3 kg'lık cisimden 1 kg'lık parça 4 m/s ile ayrılırsa kalanın hızını yazınız.", "Momentum korunumu.", "2 m/s, aynı yönde.", "0 = 1·4 + 2·v → v = -2 m/s (ters yönde)."),
                E("60 kg lık bir kişi 4 m/s hızla hareket eden 2 kg lık topu durdurursa topun momentumunu yazınız.", "p = mv hesapla.", "8 kg·m/s", "p = m · v = 2 · 4 = 8 kg·m/s bulunur.")
            ]),

        Topic("ayt-fiz-10", "ayt-fizik", "Tork, Denge ve Ağırlık Merkezi",
            "Tork; statik ve dinamik denge; ağırlık merkezi ve istikrar koşulları.",
            "Tork ve denge denklemlerini kurar; cismin istikrarını yorumlarsın.",
            "İtme, Momentum ve Çarpışmalar.",
            "Tork: τ = r × F (kuvvetin moment kolu ile çarpımı); denge için toplam tork sıfırdır. Statik denge: ΣF = 0 ve Στ = 0. Ağırlık merkezi, cismin tüm ağırlığının toplandığı varsayımsal noktadır; düzgün cisimlerde geometrik merkezdedir.\n\nİstikrar: Taban alanı geniş ve ağırlık merkezi düşük olan cisim devrilmez. Tork, dönmeyi başlatan etkidir; kuvvet aynı olsa da moment kolu büyüdükçe tork artar. Ağırlık merkezinin taban alanının dışına çıkması devrilme demektir; kaldırma, sürükleme ve taşıma problemlerinde önce ağırlık merkezi aranır.\n\nDenge için toplam kuvvetin ve toplam torkun sıfır olması gerekir. Tork, kuvvetin moment koluyla çarpımıdır: τ = F · d · sinθ ve birimi N·m dir. Bir cismin devrilmemesi için ağırlık merkezinin destek yüzeyi alanı içinde kalması şarttır; ağırlık merkezi bu alanı terk edince cisim döner.",
            "Örnek 1: 10 N kuvvet, 0,5 m kolda → τ = 5 N·m.\nÖrnek 2: Tekerlekli sandalye, geniş taban ve alçak merkezle istikrarlıdır.\nÖrnek 3: Düzgün çubuğun ağırlık merkezi ortasındadır.",
            "• Denge için hem kuvvet hem tork toplamı sıfır olmalı.\n• Ağırlık merkezi, cismi temsil eden noktadır.\n• Denge için ΣF = 0 ve Στ = 0; devrilme için ağırlık merkezi destek alanı dışına çıkmamalıdır.",
            "• Moment kolunu kuvvetin uygulandığı nokta zannetmek.",
            "Verilen düzende torkları hesaplayıp dengeyi kontrol ediniz.", 10, 30,
            ["ogm-yks", "eba"],
            [
                Q("Denge için gerekli koşullar hangileridir?", "Yalnızca ΣF=0", "ΣF=0 ve Στ=0", "Yalnızca Στ=0", "Hız sıfır olmalı", "B", "Hem öteleme hem dönme dengesi sağlanmalıdır."),
                Q("Torkun birimi nedir?", "N", "N·m", "J/s", "kg·m/s", "B", "Tork, kuvvet ile moment kolunun çarpımıdır."),
                Q("Bir cismi devirmemek için ne yapılmalıdır?", "Ağırlık merkezini yükseltmek", "Taban alanını daraltmak", "Ağırlık merkezini taban alanı içinde tutmak", "Kuvveti artırmak", "C", "İstikrar, alçak merkez ve geniş taban ile artar."),
                Q("Ağırlık merkezi destek yüzeyi alanının dışına çıkan bir cisim için ne söylenebilir?", "Dengededir", "Devrilir", "Yükselir", "Sürtünür", "B", "Ağırlık merkezi destek alanı dışına çıktığında tork sıfır olmaz ve cisim devrilir.")
            ],
            [
                E("0,8 m kollu kaldıraçta 50 N kuvvetin torkunu bulunuz.", "τ = rF.", "40 N·m.", "0,8 × 50 = 40 N·m."),
                E("Devrilmenin koşulunu ağırlık merkezi açısından yazınız.", "Taban sınırı.", "Ağırlık merkezinin düşey çizgisi taban alanının dışına çıkarsa cisim devrilir.", "Geniş taban, devrilme sınırını büyütür."),
                E("1,2 m kollu bir kaldıraçta 30 N luk kuvvetin torkunu hesaplayınız.", "τ = F · d formülünü uygula.", "36 N·m", "τ = F · d = 30 · 1,2 = 36 N·m bulunur.")
            ]),

        Topic("ayt-fiz-11", "ayt-fizik", "Isı, Sıcaklık ve Termodinamiğin Yasaları",
            "İç enerji, ısı ve iş; termodinamiğin dört yasası; makine çevrimleri.",
            "Enerji dönüşümlerini yasalarla açıklar; basit çevrimleri değerlendirirsin.",
            "Tork, Denge ve Ağırlık Merkezi.",
            "İç enerji, sistemin moleküler hareket enerjisidir; ısı (Q) ve iş (W) ile değişir: ΔU = Q - W. Birinci yasa, enerjinin korunumudur. İkinci yasa: ısı kendiliğinden soğuktan sıcaklığa geçmez; düzensizlik (entropi) artar. Üçüncü yasa: mutlak sıfıra yaklaşıldıkça entropi sıfıra yaklaşır.\n\nSüreçler: izotermal (ΔU=0, Q=W), adyabatik (Q=0), izobarik (W=pΔV). Buhar makinesi, Otto çevrimi ve soğutucu, ikinci yasanın uygulamalarıdır: verim her zaman %100'ün altındadır çünkü atık ısı kaçınılmazdır. Sıcaklık, ortalama kinetik enerjidir; ısı ise enerji taşınımıdır.\n\nBirinci termodinamiği yasası, sistemin iç enerji değişiminin verilen ısı ile yapılan işin toplamına eşit olduğunu söyler: ΔU = Q - W. İkinci yasa, ısı motorlarının veriminin %100 olamayacağını ve ısıların kendiliğinden soğuktan sıcağa geçemeyeceğini belirtir. İzotermal süreçte sıcaklık sabit kaldığından ideal gaz için iç enerji değişmez.",
            "Örnek 1: Sisteme 500 J verilip 200 J iş yapılırsa ΔU = 300 J.\nÖrnek 2: Sürtünmesiz bile olsa soğuktan sıcaklığa ısı kendiliğinden geçmez.\nÖrnek 3: Bir ısı motorunun verimi 1 - (Tç/Ts) ile sınırlıdır.",
            "• Isı bir enerji, sıcaklık bir ölçektir.\n• İkinci yasa, makine veriminin tavanını koyar.\n• ΔU = Q - W yaz; izotermal süreçte sıcaklık sabitse iç enerji değişmez.",
            "• ΔU = Q + W işaret karışıklığına düşmek.",
            "Bir sistemde enerji dengesini yasalara göre hesaplayınız.", 11, 30,
            ["ogm-yks", "eba"],
            [
                Q("Birinci termodinamiğin yasası hangisidir?", "Enerjinin korunumu", "Entropinin artması", "Mutlak sıfır", "Basınçın korunumu", "A", "İç enerji değişimi, ısı ve işle ilişkilidir ve toplam enerji korunur."),
                Q("İkinci yasanın sonucu olarak ne söylenebilir?", "Verim %100 olabilir", "Isı kendiliğinden soğuktan sıcaklığa geçmez", "Enerji yok olur", "Sıcaklık sıfıra düşer", "B", "Düzensizlik artar; atık ısı her zaman vardır."),
                Q("İzotermal süreçte hangisi değişir?", "İç enerji", "Sıcaklık", "Isı ve iş", "Entropi sıfır", "C", "Sıcaklık sabit kalınca ΔU=0; alınan ısı işe dönüşür."),
                Q("İzotermal süreçte ideal gaz için iç enerji değişimi için ne söylenebilir?", "Pozitiftir", "Negatiftir", "Sıfırdır", "Sonsuzdur", "C", "İç enerji yalnız sıcaklığa bağlıdır; sıcaklık sabit olduğundan ΔU = 0 olur.")
            ],
            [
                E("Sisteme verilen 800 J ısı ile 300 J dışarı verilen iş için ΔU'yu bulunuz.", "ΔU = Q - W.", "500 J.", "800 - 300 = 500 J (sistem iç enerji kazanır)."),
                E("Isı motorlarının veriminin sınırlı olmasını ikinci yasayla açıklayınız.", "Atık ısı.", "Isı, yüksek sıcaklıktan alınıp düşük sıcaklığa atılır; atık ısı olmadan çevrim mümkün değildir.", "Verim = 1 - Tç/Ts sınırı."),
                E("Sisteme verilen 500 J ısı ve sistemin yaptığı 200 J iş için iç enerji değişimini bulunuz.", "ΔU = Q - W formülünü uygula.", "300 J", "ΔU = Q - W = 500 - 200 = 300 J bulunur.")
            ]),

        Topic("ayt-fiz-12", "ayt-fizik", "Deneysel Fizik: Ölçüm ve Hata Analizi",
            "Ölçüm belirsizliği, sistematik-rastlantısal hata; grafik yorumlama ve deneysel tasarım.",
            "Ölçüm sonuçlarını hata türleriyle değerlendirir; grafikten büyüklük çıkarırsın.",
            "Isı, Sıcaklık ve Termodinamiğin Yasaları.",
            "Ölçüm, bir büyüklüğün standartla karşılaştırılmasıdır; her ölçüme belirsizlik (± pay) eklenir. Sistematik hata, ölçümü hep aynı yönde kaydırır (sıfırlanmayan alet); rastlantısal hata, her seferinde farklı yönde dağılır (okuma kayması). Gözlem hatası, yöntem hatasından ayrılır.\n\nİyi deney: tekrarlılık, kontrol grubu, tek değişken ilkesi. Grafikte eğim, iki büyüklüğün oranını verir (v-t grafiğinde eğim ivme); eksen kesim noktası yorumlanır. Belirsizlik hesabı: en büyük- en küçük değer aralığı; sonuç, belirsizlikle birlikte yazılır (g = 9,8 ± 0,1 m/s²). Bilimsel yöntem: soru → hipotez → deney → veri → sonuç → yeniden gözden geçirme.\n\nSistematik hata, ölçüm aracının yanlılığından kaynaklanır ve tekrarla azalmaz; sıfırlanmayan terazi bu tür hataya örnektir. Rastlantısal hata ise her ölçümde farklı yönde sapar ve tekrar ortalamasıyla azaltılır. Konum-zaman grafiğinin eğimi hızı, hız-zaman grafiğinin eğimi ivmeyi verir.",
            "Örnek 1: Terazi sıfırlanmadan ölçüm, sistematik hata verir.\nÖrnek 2: v-t eğimi ivmedir (6 m/s'de 3 s'de 2 m/s²).\nÖrnek 3: On kez ölçüm yapıp ortalamak rastlantısal hatayı azaltır.",
            "• Sistematik hata tekrarla azalmaz, düzeltilir.\n• Sonuç, belirsizliğiyle birlikte raporlanır.\n• Sistematik hata tekrarla azalmaz, rastlantısal hata tekrar ortalamasıyla azalır.",
            "• Tek ölçümü kesin sanmak.",
            "Verilen deney verisini hata türleriyle değerlendiriniz.", 12, 30,
            ["ogm-yks", "eba"],
            [
                Q("Sıfırlanmayan bir terazinin verdiği hata hangisidir?", "Rastlantısal", "Sistematik", "Gözlemsel", "Hiç hata değildir", "B", "Sistematik hata, ölçümü sabit yönde kaydırır."),
                Q("Rastlantısal hatayı azaltmak için ne yapılır?", "Aleti büyütmek", "Ölçümü tekrarlayıp ortalamak", "Sıfırlamamak", "Deneyi bırakmak", "B", "Tekrar ve ortalama, rastlantısal dağılımı daraltır."),
                Q("Konum-zaman grafiğinin eğimi neyi verir?", "Hızı", "İvmeyi", "Kuvveti", "Enerjiyi", "A", "x-t grafiğinde eğim hızdır; v-t grafiğinde ivmedir."),
                Q("Aşağıdakilerden hangisi sistematik hataya örnektir?", "Son okumada oluşan kayma", "Okumalarda yönü değişen sapmalar", "Sıfırlanmayan terazinin verdiği hata", "Ortalamanın alınmasıyla azalan sapma", "C", "Ölçüm araçının yanlış kalibre olması tekrarla düzelmez; bu sistematik hatadır.")
            ],
            [
                E("Sistematik ve rastlantısal hatayı birer örnekle ayırınız.", "Düzenlilik.", "Sistematik: aletin sıfır kayması (her ölçümde aynı yönde); rastlantısal: gözlemcinin farklı okuma yapması.", "Birisi düzeltilir, diğeri tekrarla azalır."),
                E("Bir ölçümü raporlarken hangi iki bilgi yazılmalıdır?", "Değer ve belirsizlik.", "Ölçülen değer ile belirsizlik payı birlikte verilir.", "Örnek: 9,8 ± 0,1 m/s²."),
                E("Bir ölçüm sonucunu raporlarken yazılması gereken iki bilgiyi açıklayınız.", "Değer ve belirsizlik.", "Ölçülen değer ve hatası.", "Örneğin (12,4 ± 0,3) cm biçiminde hem ortalama değer hem de belirsizlik birlikte yazılır.")
            ]),

        Topic("ayt-kim-09", "ayt-kimya", "Organik Bileşikler: Alkoller, Aldehit ve Asitler",
            "Fonksiyonel gruplar, IUPAC adlandırma; alkollerin, aldehit ve asitlerin tepkimeleri.",
            "Fonksiyonel grupları tanır; adlandırır ve tipik tepkimelerini yazar.",
            "Polimerler ve Günlük Hayatta Kimya.",
            "Fonksiyonel gruplar organik bileşiğin kimliğini belirler: -OH alkoller, -CHO aldehit, -COOH karboksilik asit, -CO- keton. Adlandırma: en uzun zincir + konum numarası (etanol, propanal, metanoik asit).\n\nÖzellikler: Alkoller hidrojen bağı nedeniyle su ile karışır, kaynama noktası yüksektir; yükseltgenir: alkol → aldehit → karboksilik asit. Aldehitler yükseltgenir (gümüş ayna, bakır oksit tepkimeleri); asitler bazlarla tuz ve su verir. Esterleşme: asit + alkoller → ester + su (koku molekülleri). Biyolojik önemi: şekerin fermantasyonu etanol ve CO₂ verir.\n\nAlkollerdeki -OH grubu yükseltgenmeye uğrayarak aldehit, ardından karboksilik asit oluşur: primer alkoller aldehide, ikincil alkollere keton. Karboksilik asit ile alkolden tepkime sonucu ester ve su meydana gelir; buna esterleşme denir ve genellikle asit katalizörü kullanılır.",
            "Örnek 1: Etanol yükseltgenir → etanal → etanoik asit.\nÖrnek 2: Etanoik asit + etanol → etil asetat + su.\nÖrnek 3: Aldehit, gümüş aynada ayna verir (Tollens).",
            "• Fonksiyonel grup, adlandırmayı ve tepkimeleri belirler.\n• Alkoller yükseltgenip asite gidebilir.\n• Alkol yükseltgenirse önce aldehit sonra asit oluşur; asit + alkol → ester + su.",
            "• Aldehit ile ketonu karıştırmak (keton yükseltgenmez).",
            "Verilen bileşiği fonksiyonel grubuyla adlandırıp bir tepkimesini yazınız.", 9, 30,
            ["ogm-yks", "eba"],
            [
                Q("Etanoldeki fonksiyonel grup hangisidir?", "Aldehit", "Hidroksil (-OH)", "Karboksil", "Ester", "B", "Alkollerde -OH grubu bulunur."),
                Q("Aşağıdakilerden hangisi yükseltgenebilir?", "Etanal", "Etanoik asit", "Metan", "Eter", "A", "Aldehitler yükseltgenerek karboksilik asite çevrilir."),
                Q("Asit ile alkolün tepkimesi ne verir?", "Tuz ve su", "Ester ve su", "Gaz ve su", "Alkali", "B", "Esterleşme, koku esterlerinin sentezidir."),
                Q("Karboksilik asit ile alkolün tepkimesi hangi ürünü verir?", "Ester ve su", "Alken ve su", "Keton ve oksijen", "Açil ve su", "A", "Esterleşme tepkimesinde asit ile alkolden ester ve su oluşur.")
            ],
            [
                E("Etanolün yükseltgenme basamaklarını yazınız.", "Alkol→aldehit→asit.", "Etanol → etanal → etanoik asit.", "Ara ürün aldehittir."),
                E("Esterleşmeyi denklemle gösteriniz.", "Asit + alkoller.", "CH₃COOH + C₂H₅OH → CH₃COOC₂H₅ + H₂O (katalizör: H₂SO₄).", "Su yanında oluşur."),
                E("Etanolün yükseltgenmesiyle oluşan sıralamayı yazınız.", "Basamakları sırala.", "Etanal, ardından etanoik asit.", "Etanol önce etanala, daha fazla yükseltgenirse etanoik aside dönüşür.")
            ]),

        Topic("ayt-kim-10", "ayt-kimya", "Çözünürlük ve Çözelti Hesapları",
            "Çözünürlük eğrisi, doyma; kütlece/molce derişim; seyreltme hesapları.",
            "Çözünürlük verilerini yorumlar; derişim ve seyreltme problemlerini çözersin.",
            "Özeltiler ve Derişim.",
            "Çözünürlük, belirli sıcaklıkta çözücüde çözünebilen en çok madde miktarıdır; sıcaklık arttıkça katıların çözünürlüğü genellikle artar, gazlarınki azalır. Doymuş çözelti: çözünebilen azami maddede; doymamış: daha az; aşırı doymuş: kararlı değil, çökelebilir.\n\nDerişim birimleri: kütlece % = (çözünen/çözelti) × 100; molarite (mol/L) = mol/lt. Seyreltme: c₁V₁ = c₂V₂. Pratikte bir seyreltme seri hazırlığında her adım hacim artırır; ardışık seyreltmeler çarpar. Çözünürlük eğrisi okunurken sıcaklık ve faz dikkate alınır; kristalleşme, soğutmaya bağlı çözünürlük düşüşüyle açıklanır.\n\nÇözünürlük, sıcaklıkla değişir; çoğu katı için sıcaklık arttıkça çözünürlük artar, gazlar için tersidir. Kütlece derişim, çözünen kütlesinin çözelti kütlesine oranıdır: % = çözünen / çözelti × 100. Çözeltinin kütlesi, çözünen ile çözücünün kütlesinin toplamıdır; bu ayrıma dikkat edilmelidir.",
            "Örnek 1: 10 g tuz 100 g çözeltide → %10.\nÖrnek 2: 0,5 M 250 mL NaOH'ta 0,125 mol vardır.\nÖrnek 3: 10 mL 2 M çözelti 100 mL'ye seyreltilirse c₂ = 0,2 M.",
            "• Derişimde payda çözülen değil, çözeltidir (kütlece).\n• Derişim paydasında çözelti kütlesi (çözünen + çözücü) vardır; sıcaklık arttıkça katı çözünürlüğü artar.",
            "• Seyreltmede hacim-konsantrasyon tersliğini unutmak.",
            "Verilen çözeltinin derişimini hesaplayınız.", 10, 30,
            ["ogm-yks", "eba"],
            [
                Q("12 g NaCl, 88 g suda çözünüyorsa kütlece derişim kaçtır?", "%12", "%10", "%14", "%88", "A", "Çözelti = 12 + 88 = 100 g → 12/100 = %12."),
                Q("500 mL 2 M çözeltide kaç mol çözünen vardır?", "0,5", "1", "2", "4", "B", "n = M × V(L) = 2 × 0,5 = 1 mol."),
                Q("c₁V₁ = c₂V₂ kuralı hangi işlem için kullanılır?", "Seyreltme", "Kaynama noktası yükselmesi", "Erime noktası düşmesi", "Titrasyon nötrlüğü", "A", "Seyreltmede çözünen miktarı korunur."),
                Q("20 g suda 5 g şeker eritilirse kütlece derişim kaçtır?", "%15", "%20", "%25", "%33", "B", "Çözelti kütlesi 20 + 5 = 25 g olduğundan derişim = (5 / 25) · 100 = %20 bulunur.")
            ],
            [
                E("10 mL 5 M çözelti 250 mL'ye seyreltilirse yeni derişimi bulunuz.", "Seyreltme kuralı.", "0,2 M.", "5 × 10 = c₂ × 250 → c₂ = 0,2 M."),
                E("Doymuş çözeltinin sıcaklığı düşürülürse ne olur?", "Çözünürlük eğrisi.", "Çözünürlük azalır; kristaller çöker.", "Katıların çözünürlüğü sıcaklıkla artar."),
                E("15 g suda 5 g tuz eritilirse kütlece derişimi hesaplayınız.", "Payda: çözünen + çözücü kütlesi.", "%25", "Çözelti kütlesi 15 + 5 = 20 g; derişim = (5 / 20) · 100 = %25 bulunur.")
            ]),

        Topic("ayt-kim-11", "ayt-kimya", "Kimyasal Denge: Kp-Kc ve Le Chatelier",
            "Denge sabiti hesapları; basınç-sıcaklık-konsantrasyon etkileri; endoterm-ekzoterm ayrımı.",
            "Denge durumunu sabitle hesaplar; değişikliklerin yönünü Le Chatelier ile yorumlarsın.",
            "Kimyasal Tepkimelerde Hız ve Denge.",
            "Tepkime ilerledikçe hızlar eşitleşir: hız(ileri) = hız(geri). Denge sabiti Kc = [ürün]/[katılım] katsayıların kuvvetiyle; gaz fazında Kp = Kc(RT)^Δn. K değeri, ürünlerin ne kadar baskın olduğunu gösterir; sıcaklık K'yi değiştirir, diğer değişiklikler yalnızca yönü kaydırır.\n\nLe Chatelier: Sistem, dengedeki değişikliğe karşı tepki vererek dengeyi kısmen eski haline getirir. Basınç artarsa, gaz mol sayısı az olan yöne kayar. Sıcaklık: ekzoterm tepkimede ısı ürün tarafındadır; ısı eklenince geri yön kayar. Katalizör yalnızca hızı artırır, denge konumunu değiştirmez.\n\nDenge sabiti Kc, ürünlerin derişimlerinin reaktanların derişimlerine oranıdır ve katsayılar üstel olarak yazılır. Kp ise gazlı tepkimelerde kısmi basınçlarla aynı biçimde kurulur. Le Chatelier ilkesine göre basınç artırıldığında denge, gaz molekülü sayısı az olan yöne kayar; sıcaklık değişimi ise dengeyi ısının verildiği veya alındığı yöne iter.",
            "Örnek 1: N₂ + 3H₂ ⇌ 2NH₃, ΔH < 0; basınç artınca sağa kayar.\nÖrnek 2: Kc = [NH₃]²/([N₂][H₂]³).\nÖrnek 3: Katalizör, K değerini değiştirmez.",
            "• K, yalnızca sıcaklıkla değişir.\n• Basınç etkisi, gaz mol sayılarıyla belirlenir.\n• Basınç artınca denge gaz mol sayısı az olan yöne kayar; Kc ile Kp sıcaklıkla değişir.",
            "• Katalizörü denge etkisi sanmak.",
            "Verilen sistemde denge yönünü koşul değişikliğiyle yorumlayınız.", 11, 30,
            ["ogm-yks", "eba"],
            [
                Q("Katalizör dengeye nasıl etki eder?", "K değerini artırır", "Yönü değiştirmez, hızı artırır", "Dengeyi sağa kaydırır", "Dengeyi yok eder", "B", "Katalizör ileri-geri hızını eşit artırır; konum değişmez."),
                Q("Gazlı tepkimede basınç artırılırsa denge nereye kayar?", "Az moleküllü tarafa", "Çok moleküllü tarafa", "Kaymaz", "Sıfır tarafa", "A", "Sistem, mol sayısını azaltarak basınca direnmeye çalışır."),
                Q("Ekzoterm tepkimede ısı hangi taraftadır?", "Katılım tarafında", "Ürün tarafında", "Her iki tarafta", "Hiçbir tarafta", "B", "Isı ürünlerle birlikte açığa çıkar."),
                Q("N₂ + 3H₂ ⇌ 2NH₃ dengesinde basınç artırılırsa denge nasıl kayar?", "Sola", "Sağa", "Kamaz", "Tersine döner", "B", "Ürün tarafında 2, reaktan tarafında 4 gaz molü vardır; basınç artınca denge mol sayısı az olan sağa (NH₃ yönüne) kayar.")
            ],
            [
                E("Kc ifadesini N₂ + 3H₂ ⇌ 2NH₃ tepkimesi için yazınız.", "Ürün/katılım.", "Kc = [NH₃]² / ([N₂]·[H₂]³).", "Katsayılar üs olarak yazılır."),
                E("Sıcaklık artırıldığında endoterm tepkimenin denge yönü nedir?", "Le Chatelier.", "İleri (ürün) yönüne kayar; K değeri değişir.", "Isı, endoterm tepkimede katılımcı gibi davranır."),
                E("Ekzotermik bir tepkimede sıcaklık artırıldığında Kc nin değişimini yazınız.", "Denge kaymasıyla ilişkilendir.", "Kc küçülür.", "Sıcaklık artınca denge ısı veren ters yöne (reactanlara) kayar; Kc de bu doğrultuda küçülür.")
            ]),

        Topic("ayt-kim-12", "ayt-kimya", "Kalite Kontrol ve Temel Analiz Yöntemleri",
            "Titrasyon, kantitatif analiz; ölçüm hataları, numune alma ve raporlama.",
            "Basit bir titrasyonu planlar, sonucu hesaplar ve yorumlarsın.",
            "Çözünürlük ve Çözelti Hesapları.",
            "Titrasyon, bilinen derişimli çözeltinin bilinmeyenle tepkimeye sokularak eşitlik noktasının bulunmasıdır: asit-baz, redoks ve kompleksometrik titrasyonlar vardır. Endikatör, renk değişimiyle sonu belirler; pH ölçümü daha kesin sonuç verir.\n\nAnaliz basamakları: numune alma (temsilî olmalı) → hazırlık → ölçüm → hesaplama → belirsizlikle raporlama. Standart çözelti, sertifikalı saflıkta hazırlanır; örnek: 0,1 M NaOH ile asit miktarı, n(asit) = n(baz) × oran ilişkisiyle bulunur. Kalite kontrolde örnekleme planı, tekrarlılık ve kabul kriterleri tanımlanır; sonuç, ölçüm belirsizliğiyle birlikte değerlendirilir.\n\nTitrasyonda bilinen derişimli standart çözelti, bilinmeyen çözeltinin derişimini bulmak için kullanılır. Nötrleşme noktasında asit ve bazın eşdeğer mol sayıları eşittir: n = c · V ilişkisi yazılır. Numune alma, analizin güvenilirliği için temel adımdır; örnek homojen bölünmeli ve kontaminasyondan korunmalıdır.",
            "Örnek 1: 25 mL asit, 20 mL 0,1 M NaOH ile nötralleniyorsa n(asit) = 0,002 mol.\nÖrnek 2: pH göstergesi, renk geçişiyle son noktası verir.\nÖrnek 3: Numune homojen değilse sonuç temsil etmez.",
            "• Titrasyonda eşitlik noktasında mol eşitliği vardır.\n• Numune temsili değilse ölçüm geçersizdir.\n• Nötrleşme noktasında asit ve bazın mol sayısı eşittir; numune homojen ve temiz olmalıdır.",
            "• Endikatör geçişini çok erken kesmek (fazla titrasyon).",
            "Basit bir asit-baz titrasyonunu adım adım planlayınız.", 12, 30,
            ["ogm-yks", "eba"],
            [
                Q("Titrasyonun temel prensibi nedir?", "Isı ölçümü", "Mol eşitliği", "Gaz hacmi", "Çözünürlük", "B", "Eşitlik noktasında taraflar molca eşittir."),
                Q("Numune alma ile ilgili doğru olan hangisidir?", "Herhangi bir yerden alınır", "Temsilî ve homojen olmalıdır", "Isınarak alınır", "Tek kişilik olmalıdır", "B", "Temsilî olmayan numune, sonucu yanıltır."),
                Q("Standart çözelti nedir?", "Tahminî derişimli çözelti", "Bilinen saflıkta ve derişimli çözelti", "Sadece su", "Renkli çözelti", "B", "Sertifikalı maddeden hassas hazırlanır."),
                Q("Titrasyonda standart çözelti için doğru olan hangisidir?", "Derişimi bilinmeyen çözelti", "Derişimi kesin bilinen çözelti", "Yalnız çözeltiler için kullanılır", "Her zaman asittir", "B", "Standart çözelti, derişimi kesin olarak kalibre edilmiş ve bilinen çözeltidir.")
            ],
            [
                E("25 mL 0,2 M asidin nötrallenmesi için 0,1 M NaOH hacmini bulunuz.", "Mol eşitliği.", "50 mL.", "0,025 × 0,2 = 0,005 mol → V = 0,005/0,1 = 0,05 L = 50 mL."),
                E("Analiz sonuç raporunda hangi iki bilgi bulunmalıdır?", "Değer + belirsizlik/ölçüm koşulu.", "Bulunan değer ile ölçüm belirsizliği ve koşulları (sıcaklık, yöntem).", "Sonuç, tekrarlılıkla desteklenir."),
                E("20 mL 0,5 M NaOH in nötrlenmesi için 0,2 M HCl hacmini bulunuz.", "n(asit) = n(baz) kuralını uygula.", "50 mL", "n(NaOH) = 0,5 · 0,020 = 0,01 mol; V(HCl) = 0,01 / 0,2 = 0,050 L = 50 mL bulunur.")
            ]),

        Topic("ayt-biy-09", "ayt-biyoloji", "Genetik Kod, Mutasyon ve Gen Mühendisliği",
            "Gen ifadesi, mutasyon türleri; rekombinant DNA, PCR ve genetik mühendislik uygulamaları.",
            "Gen ifadesi ve mutasyonları açıklar; modern biyoteknoloji yöntemlerini yorumlarsın.",
            "Kalıtımın Temelleri.",
            "Gen ifadesi: DNA → mRNA (transkripsiyon) → protein (translasyon). Genetik kod üçlüdür, evrenseldir ve üst üste binmez; start kodonu AUG, stop kodonları UAA/UAG/UGA. Mutasyon: gen seviyesinde (baz değişimi), kromozom seviyesinde (delesyon, translokasyon) veya sayısal (trizomi). Nokta mutasyonu sessiz, anlamsız veya erken stop oluşturabilir.\n\nGen mühendisliği: Restriksiyon enzimleri ile DNA kesilir, ligaz ile birleştirilir; PCR ile DNA çoğaltılır; rekombinant DNA teknolojisi ile insülin üretilir. Genom düzenleme (CRISPR-Cas9) hedefli düzeltme sağlar. Etik: GDO, gen mahremiyeti, patent tartışmaları. Tıpta gen tedavisi, kanser tedavisinde bağışıklık hücrelerinin mühendisliği (CAR-T) gibi alanlarda kullanılır.\n\nGen ifadesi transkripsiyon ve translasyon olmak üzere iki basamakta gerçekleşir; prokaryotlarda bu süreçler eşzamanlıdır. Mutasyon DNA dizisindeki değişikliktir ve bazıları hiçbir etki göstermez (sessiz mutasyon), bazıları protein işlevini bozar. PCR, hedef DNA bölgesini laboratuvarda milyonlarca kopyaya çoğaltan bir yöntemdir.",
            "Örnek 1: Transkripsiyonda mRNA, DNA kalıbından sentezlenir.\nÖrnek 2: PCR, tek bir DNA parçasını milyonlara kopyalar.\nÖrnek 3: Sickle-cell anemisi, tek baz değişimiyle örneklenir.",
            "• Kod üçlü ve evrenseldir.\n• Mutasyon her zaman zararlı değildir; doğal seçilime girdiğinde çeşitlilik yaratır.\n• Gen ifadesi transkripsiyon + translasyondur; PCR DNA kopyalamak için kullanılır.",
            "• Transkripsiyon ile translasyonu karıştırmak.",
            "Bir mutasyonun protein düzeyindeki etkisini adım adım açıklayınız.", 9, 30,
            ["ogm-yks", "khan-tr"],
            [
                Q("Translasyon nerede gerçekleşir?", "Çekirdek", "Ribozom", "Mitokondri", "Zar", "B", "mRNA, ribozomda okunarak protein sentezlenir."),
                Q("PCR'nin temel işlevi nedir?", "Protein kırmak", "DNA'yı çoğaltmak", "mRNA yok etmek", "Hücreyi öldürmek", "B", "Polimeraz zincir reaksiyonu, DNA parçasını hızla kopyalar."),
                Q("Genetik kodun özelliği olmayan hangisidir?", "Üçlü olması", "Evrensel olması", "Üst üste binmemesi", "Her hücrede farklı olması", "D", "Kod, tüm canlılarda aynıdır ve aynı anlamı taşır."),
                Q("PCR yönteminin temel işlevi nedir?", "Protein sentezlemek", "DNA bölgesini çoğaltmak", "mRNA yı yok etmek", "Hücreyi bölmek", "B", "Polimeraz zincir reaksiyonu, hedef DNA dizisini hızlı biçimde çoğaltarak analize yeterli miktar sağlar.")
            ],
            [
                E("Gen ifadesinin iki basamağını yazınız.", "Transkripsiyon, translasyon.", "DNA → mRNA (transkripsiyon), mRNA → protein (translasyon).", "Araç mRNA'dır, enzim ribozomdur."),
                E("Gen mühendisliğinin tıbbi bir uygulamasını açıklayınız.", "İnsülin, gen tedavisi.", "Bakteriye insülin geni eklenerek şeker hastalığı tedavisinde kullanılan insülin üretilir.", "CRISPR ile genler hedefli düzeltilebilir."),
                E("Sessiz mutasyonun fenotipe etkisiz kalma nedenini genetik kod üzerinden açıklayınız.", "Eşdeğer kodonları düşün.", "Yeni kodon aynı amino asidi kodlar.", "Genetik kodun degenerasyonu sayesinde değişen nükleotit, aynı amino asidi taşıyan farklı bir kodona karşılık gelirse protein değişmez.")
            ]),

        Topic("ayt-biy-10", "ayt-biyoloji", "Bağışıklık Biyolojisi ve Alerji",
            "Doğal-kazanılmış bağışıklığın hücresel ayrıntıları; alerji mekanizması; bağışıklık hastalıkları.",
            "Bağışıklık hücrelerini işlevleriyle ayırır; alerjik reaksiyonu mekanizmasıyla açıklarsın.",
            "Genetik Kod, Mutasyon ve Gen Mühendisliği.",
            "Doğal bağışıklık: bariyerler, mukoza salgısı, fagositler (nötrofil, makrofaj), doğal öldürücü hücreler. Kazanılmış bağışıklık: antijeni B hücreleri (humoral: antikor) ve T hücreleri (hücresel: Tc enfekte hücreyi öldürür, Th yardım sinyali verir) tanır. Antijen sunumu dendritik hücrelerle yapılır; hafıza hücreleri ikinci yanıtı hızlandırır.\n\nAlerji: Bağışıklık sistemi zararsız maddeye (alerjen) aşırı yanıt verir; IgE üretimi mast hücrelerini aktive eder; histamin salınımı kızarıklık, kaşıntı, şişme ve bronkospazm yapar. Tedavi: alerjenden kaçınma, antihistaminik, bağışıklık tedavisi (desensitizasyon). Bağışıklık hastalıkları: otoimmün (lupus, tip 1 diyabet), immün yetmezlik (AIDS).\n\nDoğal bağışıklık bariyerleri deri, mukoza ve fagositler gibi ilk savunma hatasını oluşturur; kazanılmış bağışıklık ise antijene özgü hücrelerle (B ve T lenfositleri) ve bellek hücreleriyle gelişir. Alerjide IgE antikorları mast hücrelerine bağlanır ve alerjene maruz kalındığında histamin salınımı semptomları başlatır.",
            "Örnek 1: İkinci karşılaşma, IgE ve hafıza nedeniyle daha şiddetlidir.\nÖrnek 2: Histamin, semptomların doğrudan nedenidir.\nÖrnek 3: AIDS, HIV'in Th hücrelerini bozmasıyla oluşur.",
            "• Alerji, bağışıklığın aşırı çalışmasıdır, yokluğu değil.\n• Th hücre yardımı hem B hem Tc için gereklidir.\n• Doğal bağışıklık bariyer ve fagositlerle, kazanılmış bağışıklık antijene özgü hücrelerle çalışır.",
            "• Alerjiyi bağışıklık eksikliği sanmak.",
            "Alerjik reaksiyonu hücre ve molekül düzeyinde sıralayınız.", 10, 30,
            ["ogm-yks", "khan-tr"],
            [
                Q("Alerjik semptomların doğrudan nedeni nedir?", "Antikor eksikliği", "Histamin salınımı", "Kan pıhtısı", "Enzim artışı", "B", "Mast hücreleri histamin ve benzeri maddeleri salgılar."),
                Q("Th hücrelerin temel görevi nedir?", "Oksijen taşımak", "Bağışıklık yanıtına yardım sinyali vermek", "Sindirim enzimi salgılamak", "Glikoz depolamak", "B", "Th hücreleri, B ve Tc hücrelerini aktive eder."),
                Q("Otoimmün hastalığın özelliği nedir?", "Bağışıklık mikrobu tanımaz", "Vücut kendi dokusuna saldırır", "Antikor üretilmez", "Tümör oluşur", "B", "Tanıma hatası, kendi dokusuna karşı yanıt başlatır."),
                Q("Kazanılmış bağışıklığın ayırt edici özelliği nedir?", "Doğuştan olması", "Bellek hücreleri oluşturması", "Deriyi kapsamaması", "Her zaman hızlı olması", "B", "İlk karşılaşmada oluşan bellek hücreleri, antijen tekrar görüldüğünde daha hızlı ve güçlü yanıt verilmesini sağlar.")
            ],
            [
                E("Doğal ile kazanılmış bağışıklık hücrelerini dörder örnekle yazınız.", "Hücre adları.", "Doğal: fagosit, makrofaj, NK, nötrofil; kazanılmış: B, Th, Tc, hafıza.", "İkinci sistem antijene özgüdür."),
                E("Alerjide IgE'nin yerini açıklayınız.", "Mast hücresi bağlanışı.", "IgE, alerjenle karşılaşan mast hücre yüzeyine bağlanır; tekrar karşılaşmada histamin salınımı tetiklenir.", "Desensitizasyon, bu yanıtı azaltmayı hedefler."),
                E("Alerjik yanıtta IgE ve mast hücresinin rolünü sıralayınız.", "Bağlanma ve salınım adımını yaz.", "IgE mast hücresine bağlanır, alerjen gelince histamin salınır.", "Alerjene özgü IgE antikorları mast hücresinin yüzeyine bağlanır; alerjen tekrar geldiğinde hücre histamin salgılar ve semptomlar ortaya çıkar.")
            ]),

        Topic("ayt-biy-11", "ayt-biyoloji", "Genetik Hesaplamalar ve Soy Analizi",
            "Monohibrit-dihibrit çaprazlama; soy ağacı analizi; baskın-çekinik ve oran tahminleri.",
            "Çaprazlama problemlerini oranlarıyla çözer; soy ağacından kalıtım biçimini çıkarırsın.",
            "Bağışıklık Biyolojisi ve Alerji.",
            "Monohibrit çaprazlama (Aa × Aa): fenotip oranı 3:1, genotip oranı 1:2:1. Dihibrit (AaBb × AaBb): 9:3:3:1. Baskın-çekinik ilişkisi: heterozigot baskın geni maskeler; yarım-yarım (eş baskın) veya çekinik-çekinik farklılıklar gösterir.\n\nSoy ağacı analizi: ailede geçen özellik, kuşaklar boyunca izlenir. Baskın kalıtımda her kuşta görünür, çekinikte atlanabilir (sağlıklı ebeveynler hasta çocuk doğurabilir). X'e bağlı çekinik özellikler erkeklerde daha sık görülür. Genetik olasılık: bağımsız genler çaprazlanırken olasılıklar çarpılır; test-cross, bilinmeyen genotipi ortaya çıkarır.\n\nDiybrid çaprazlamada iki özellik birlikte incelenir: AaBb × AaBb çaprazlamasında her özellik için 3:1 fenotip oranı korunur ve bunlar çarpılarak 9:3:3:1 bulunur. Belirli bir homozigot resesif genotipin olasılığı, her özellik için 1/4ün çarpımıdır: 1/4 × 1/4 = 1/16.",
            "Örnek 1: Aa × Aa → %25 AA, %50 Aa, %25 aa.\nÖrnek 2: Dihibrit ebeveynlerde 9 farklı fenotip kombinasyonu.\nÖrnek 3: Hemofili, X'e bağlı çekiniktir.",
            "• Fenotip oranı ile genotip oranını karıştırma.\n• Bağımsız genlerde olasılık çarpılır.\n• Diybridde 9:3:3:1; belirli genotip olasılığını her alelin olasılığını çarparak bul.",
            "• Soy ağacında çekinik geçişi atlamak.",
            "Verilen çaprazlamada beklenen oranları hesaplayınız.", 11, 30,
            ["ogm-yks", "khan-tr"],
            [
                Q("Aa × Aa monohibrit çaprazlamasında fenotip oranı nedir?", "1:1", "3:1", "9:3:3:1", "1:2:1", "B", "Baskın fenotip 3/4, çekinik 1/4'tür."),
                Q("Sağlıklı iki ebeveynin hastalıklı çocuk doğurması hangi kalıtımla olur?", "Baskın", "Çekinik", "Kodominant", "X'e bağlı baskın", "B", "Ebeveynler heterozigot taşıyıcıdır (Aa × Aa → aa)."),
                Q("Dihibrit çaprazlamada beklenen fenotip oranı?", "3:1", "1:2:1", "9:3:3:1", "1:1:1:1", "C", "Bağımsız iki gen için Mendel oranıdır."),
                Q("AaBb × AaBb çaprazlamasında aabb genotipinin olasılığı kaçtır?", "1/4", "1/8", "1/16", "3/16", "C", "Her özellik için aa olasılığı 1/4, bb olasılığı 1/4tür; birlikte 1/4 · 1/4 = 1/16 bulunur.")
            ],
            [
                E("AaBb × AaBb çaprazlamasında aabb genotipi olasılığını bulunuz.", "Çarpma kuralı.", "1/16.", "(1/4) × (1/4) = 1/16."),
                E("Soy ağacında çekinik kalıtımı nasıl tanırsınız?", "Atlanma.", "Sağlıklı ebeveynin hasta çocuğu olması ve etkilenenlerin her kuşta görünmemesi.", "X'e bağlı çekinikte erkeklerde görülme artar."),
                E("AaBb × AaBb çaprazlamasında A_B_ baskın fenotipinin oranını hesaplayınız.", "Her özellik için 3/4 ü çarp.", "9/16", "Her özellikte baskın fenotip 3/4 olasılıktadır; birlikte 3/4 · 3/4 = 9/16 bulunur.")
            ]),

        Topic("ayt-biy-12", "ayt-biyoloji", "Ekosistem, Çevre ve İnsan Etkisi",
            "Madde döngüleri, enerji akışı; biyoçeşitlilik, kirlilik ve koruma stratejileri.",
            "Ekosistem işlevlerini madde-enerji akışıyla açıklar; insan etkisini değerlendirirsin.",
            "Genetik Hesaplamalar ve Soy Analizi.",
            "Ekosistemde enerji akışı tek yönlüdür: güneş → üretici → tüketici; her basamakta yaklaşık %10 enerji aktarılır (Lindeman). Madde döngüleri (karbon, azot, su) kapalıdır; fotosentez-komüniflik ile döner. Azot döngüsü: fixasyon (rhizobium), nitrifikasyon, denitrifikasyon.\n\nBiyoçeşitlilik üç düzeydedir: gen, tür, ekosistem. Kayıp nedenleri: habitat yok etme, aşırı avlanma, kirlilik, yabancı tür. Koruma: millî parklar, rezerv, sürdürülebilir kullanım. Kirlilik türleri: hava (sera gazı, asit yağmuru), su (kaynağın oksijenini düşürmesi), toprak. İnsan etkisinin ölçütü: karbon ayak izi, yenilenebilir payı, türlerin koruma statüsü (IUCN).\n\nEkosistemde enerji aktarımı besin zincirinde yaklaşık %10 ile sınırlıdır; geri kalanı ısı olarak kaybolur. Karbon döngüsünde fotosentez karbondioksiti alarak organik maddeye çevirir, solunum ve çürüme ise karbondioksiti atmosfere geri verir. Azot bağlama işlemi toprakta yaşayan bazı bakteriler tarafından gerçekleştirilir.",
            "Örnek 1: Otçul, etçil zincirinde enerjinin %10'u aktarılır.\nÖrnek 2: Rhizobium bakterileri serbest azotu bağlar.\nÖrnek 3: Kirlenmiş suda çözünen oksijen azalır, balıklar ölür.",
            "• Enerji akışı tek yönlü, madde döngüsü kapalıdır.\n• Biyoçeşitlilik, ekosistem dayanıklılığını artırır.\n• Besin basamağından enerjinin yaklaşık %10u bir sonrakine geçer; karbon fotosentezle alınır, solunumla geri verilir.",
            "• Enerji dönüşümünü madde döngüsüyle karıştırmak.",
            "Bir ekosistemin enerji akışını ve insan etkisini değerlendiriniz.", 12, 30,
            ["ogm-yks", "khan-tr"],
            [
                Q("Ekosistemde enerji aktarım oranı yaklaşık kaçtır?", "%50", "%10", "%90", "%100", "B", "Her trofik basamakta enerjinin büyük kısmı ısıya dönüşür."),
                Q("Azot bağlama (fixasyon) yapan canlılar hangileridir?", "Bazı bakteriler", "Balıklar", "Kuşlar", "Mantarlar", "A", "Rhizobium gibi bakteriler serbest azotu biyolojik olarak bağlar."),
                Q("Biyoçeşitlilik üç düzeylidir. Hangisi doğru?", "Gen, tür, ekosistem", "Su, hava, toprak", "Güneş, ay, dünya", "Üretici, tüketici, ayrıştırıcı", "A", "Çeşitlilik molekül düzeyinden ekosistem düzeyine kadar ölçülür."),
                Q("Ekosistemde bir besin basamağından diğerine geçen enerji oranı yaklaşık kaçtır?", "%1", "%10", "%50", "%90", "B", "Tersine enerji piramidine göre enerjinin yaklaşık %10u sonraki basamağa aktarılır.")
            ],
            [
                E("Karbon döngüsünün iki temel sürecini yazınız.", "Fotosentez, solunum/yanma.", "Karbon, fotosentezle organik maddeye; solunum ve yanmayla CO₂ olarak atmosfere döner.", "Yanma (fosil yakıt) dengesizliği sera etkisini artırır."),
                E("Sürdürülebilirlik için bireysel iki öneri yazınız.", "Enerji, ulaşım, tüketim.", "Enerji tasarrufu, toplu taşıma, atıkları ayrıştırma.", "Bireysel davranışlar toplumsal etki biriktirir."),
                E("Karbon döngüsünde fotosentez ile solunumun rollerini yazınız.", "Gaz alışverişini anlat.", "Fotosentez CO₂ alır, solunum CO₂ verir.", "Bitkiler fotosentezle atmosferdeki karbondioksiti tutup organik maddeye çevirir; tüm canlıların solunumu bu karbondioksiti tekrar atmosfere döndürür.")
            ]),

        Topic("ayt-edeb-09", "ayt-edebiyat", "Edebiyat Kuramları ve Metin Okuması",
            "Yapısal okuma, okur-merkezli ve yazar-merkezli yaklaşımlar; metin kuramı terimleri.",
            "Bir metni farklı kuramlarla yorumlayır; yorumunu kanıtlarla desteklersin.",
            "Metin Çözümleme ve Edebî Sanatlar.",
            "Metin okumanın üç ana ekseni: yazar (niyet, biyografi), metin (yapı, dil, biçim) ve okur (alımlama, yeniden üretim). Yapısal okumada metin, paragraf-dönem-arasözcük düzeyinde incelenir; örüntüler (tekrar, karşıtlık, imge) anlam kurar.\n\nKuramlardan örnekler: Biçimcilik, eserin biçimini merkeze alır; okur-merkezli okuma (H. R. Jauss), metnin alımlanma tarihini vurgular; eleştirel okuma, iktidar ve toplumsal bağlamı sorgular. Uygulama: Bir şiirde kafiye-ölçü-ima zincirini kurmak, temayı kanıtlamak, üslup özellikleriyle dönemin anlayışını ilişkilendirmek. Yorum, metindeki bulgulara dayanmalıdır; kanıtsız yorum, metnin dışına taşar.\n\nEdebî okuma yöntemlerinden Marksist okuma metni sınıfsal ilişkiler ve ekonomik bağlam üzerinden, psikanalitik okuma ise bilinçaltı ve yazarın ruhsal dünyası üzerinden çözümler. Kuram, okurun sorularını yönlendirir; tek bir kuram metnin tüm katmanlarını açıklayamaz. Bu yüzden güçlü bir yorum, kuramı bilgiyle ve metinle sınırlar.",
            "Örnek 1: Aynı şiir, biçimcilikle nazım birimi, toplumculukla sınıf ilişkisi açısından okunabilir.\nÖrnek 2: Tekrar eden imge, şiirde temayı güçlendirir.\nÖrnek 3: Yazar niyeti, metnin tek ölçütü değildir.",
            "• Yorum her zaman metin bulgusuyla desteklenir.\n• Kuram, okuma için bir bakış açısıdır, kilit değildir.\n• Kuram yorumu yönlendirir ama metnin yerine geçmez; çok kuramlı okuma daha bütüncül sonuç verir.",
            "• Yazarın hayatına her şeyi indirgemek.",
            "Verilen metni iki kuramla karşılaştırarak yorumlayınız.", 9, 25,
            ["ogm-yks", "eba"],
            [
                Q("Yapısal okumada merkezde ne vardır?", "Yazarın hayatı", "Metnin kendisi ve örüntüleri", "Okurun biyografisi", "Yayın tarihi", "B", "Biçim, dil ve yapı örüntüleri anlamın kaynağıdır."),
                Q("Okur-merkezli okumanın vurgusu nedir?", "Yazarın niyeti", "Metnin alımlanması ve okurun yeniden üretimi", "Dil bilgisi kuralları", "Tarihî olaylar", "B", "Aynı metin, farklı okurlarda farklı anlam üretir."),
                Q("Güçlü bir edebî yorumun şartı nedir?", "Yalnızca duyguyu aktarmak", "Metin bulgularıyla kanıtlanmak", "Yazarla aynı fikirde olmak", "Kısa olması", "B", "İddia, örnek ve gerekçe ile desteklenir."),
                Q("Metni sınıfsal ilişkiler ve ekonomik bağlam üzerinden inceleyen okuma hangisidir?", "Psikanalitik okuma", "Marksist okuma", "Yapısal okuma", "Dilbilimsel okuma", "B", "Marksist okuma, eserdeki sınıf, mülkiyet ve iktidar ilişkilerini merkeze alır.")
            ],
            [
                E("Bir şiiri biçimcilikle yorumlarken hangi öğelere bakılır?", "Ölçü, kafiye, nazım birimi, dil.", "Nazım birimi, ölçü-kafiye düzeni, ses benzerlikleri ve sözcük seçimi.", "Biçim, temayı taşıyan araçtır."),
                E("Yazar-merkezli okumanın sınırını yazınız.", "Niyet kanıtı.", "Yazarın hayatı yalnızca belgeyle destekleniyorsa rehber alınır; aksi halde metin dışına taşınır.", "Metin, yazardan bağımsız da okunabilir."),
                E("İki farklı kuramla aynı şiiri okumanın sağlayacağı iki avantajı yazınız.", "Yorum çeşitliliğini düşün.", "Farklı katmanları görünür kılar, tek yanlılığı azaltır.", "Her kuram metnin farklı bir yüzünü açığa çıkarır; iki kuram birlikte kullanıldığında yorum derinleşir ve tek yönlü okumanın önyargısı azaltılır.")
            ]),

        Topic("ayt-edeb-10", "ayt-edebiyat", "1950 Sonrası Türk Edebiyatı: Yeni Arayışlar",
            "İkinci Yeni, Garip, Toplumcu Gerçekçilik sonrası anlayışlar; toplum-edebiyat ilişkisi.",
            "1950 sonrası akımları temsilcileri ve metin özellikleriyle tanırsın.",
            "Millî Edebiyat ve Cumhuriyet Dönemi Edebiyatı.",
            "1950 sonrası şiirde iki ana kutup: Toplumcu gerçekçilik (toplumsal sorun, anlaşılır dil, halk dili) ile İkinci Yeni (özel imge, soyutlama, kapalı söyleyiş). Garip akımı (Orhan Veli, Oktay Rifat, Melih Cevdet) ölçü-kafiye gibi klasik kalıpları reddederek gündelik dili şiire taşıdı.\n\nRomanda: Köy ve taşra gerçekliği (Yaşar Kemal, Sabahattin Ali), toplumcu bakış, kentli bireyin yalnızlığı. Öyküde modernist anlatı denemeleri. Edebiyat dergileri (Yeni Ufuklar, Soyut) akımların yayılma aracı oldu. Karşılaştırma: İkinci Yeni kapalı imgeyle bireysel iç dünyayı, toplumcu akım ise açık dille toplumsal hayatı öne çıkarır.\n\n1950 sonrası Türk edebiyatında toplumcu gerçekçilik ile İkinci Yeni birbirine karşıt iki yönelim oluşturur. Roman tarafında köyden kente göç, bireyin yalnızlığı ve toplumsal dönüşüm yaygın konulardandır; Yaşar Kemal, Oğuz Atay ve Aziz Nesin farklı türlerde bu dönemin izlerini taşır. Şiirde ise dilin kendisi bir arayış alanı olmuştur.",
            "Örnek 1: Orhan Veli ile Garip, klasik ölçüyü reddetti.\nÖrnek 2: Yaşar Kemal romanında doğa-toplum ilişkisi merkezdedir.\nÖrnek 3: İkinci Yeni, imge yoğunluğuyla okuru zorlar.",
            "• Akımlar, dönemin toplumsal koşullarıyla ilişkilidir.\n• 1950 sonrası romanda göç ve yalnızlık, şiirde dil arayışı öne çıkar.",
            "• Akımları tek metne indirgemek (her yazar tek akıma bağlı değildir).",
            "Verilen metni dönemin anlayışıyla ilişkilendiriniz.", 10, 25,
            ["ogm-yks", "eba"],
            [
                Q("Garip akımının öncüleri kimlerdir?", "Namık Kemal, Ziya Paşa", "Orhan Veli, Oktay Rifat, Melih Cevdet", "Necip Fazıl, Cahit Zarifoğlu", "Halide Edib, Yakup Kadri", "B", "Garip, ölçü-kafiye kalıplarını reddedip gündelik dili getirdi."),
                Q("İkinci Yeni şiirinin belirgin özelliği nedir?", "Açık, toplumcu söyleyiş", "Özel imge ve soyutlama", "Halk şiirinin nazım biçimleri", "Düz yazı anlatım", "B", "Kapalı imge ve bireysel iç dünya öne çıkar."),
                Q("1950 sonrası romanın yaygın konusu hangisidir?", "Saray hayatı", "Köy-taşra ve toplumsal dönüşüm", "Deniz maceraları", "Mitolojik öyküler", "B", "Göç, taşra ve toplumsal gerçeklik merkezdedir."),
                Q("1950 sonrası Türk romanında en yaygın işlenen konu hangisidir?", "Saray hayatı", "Köyden kente göç", "Denizcilik", "Saray intrikaları", "B", "Kentleşme ve göç süreci, bu dönemin romanında bireyin yabancılaşmasıyla birlikte sıkça ele alınmıştır.")
            ],
            [
                E("Toplumcu gerçekçilik ile İkinci Yeni'yi iki açıdan karşılaştırınız.", "Dil ve konu.", "Toplumcu: açık dil, toplumsal konu; İkinci Yeni: kapalı imge, bireysel iç dünya.", "İkisi de 1950 sonrası şiirde birlikte var oldu."),
                E("Garip'in ölçü-kafiye reddinin gerekçesini yazınız.", "Gündelik dil.", "Şiirin gündelik hayat ve konuşma diliyle kurulabileceğini savundular.", "Bu tutum, Türk şiirinde büyük kırılma yarattı."),
                E("İkinci Yeni şiirinin biçim anlayışını iki özellikle yazınız.", "Ölçü ve imge üzerinde dur.", "Ölçü serbesttir, imge ve çağrışım öndedir.", "İkinci Yeni şiiri klasik ölçüden uzaklaşmış, imgeler ve sözcüğün çağrışım gücü üzerinden kurulmuş bir anlatım önerir.")
            ]),

        Topic("ayt-edeb-11", "ayt-edebiyat", "Uyarlama: Edebiyat ve Sinema İlişkisi",
            "Uyarlama türleri; metinden ekrana dönüşüm süreçleri; özgünlük-yorum ilişkisi.",
            "Bir edebî eserin sinema uyarlmasını biçimsel dönüşümlerle değerlendirirsin.",
            "1950 Sonrası Türk Edebiyatı: Yeni Arayışlar.",
            "Uyarlama, bir edebî eserin başka biçime (film, oyun, dizi) dönüştürülmesidir. Süreç: metin seçimi → senaryo → çekim → kurgu. Dönüşümler: iç monolog görsel karşılık bulur, yan karakterler birleştirilir, zaman sıkıştırılır, mekân değişir.\n\nİlişki türleri: sadık uyarlama (metne yakın), yorumlayıcı uyarlama (yönetmenin özgün okuması), serbest uyarlama (yalnızca iskeleti kullanır). Başarı ölçütü: eserin ruhu korunuyor mu, yeni ortamda anlam kaybı var mı? Edebiyat ile sinema farklı dillerdir: kelime yerine görüntü, okuma zamanı yerine kurgu süresi kullanılır. Eleştiri, uyarlamanın seçimlerini metinle karşılaştırarak yapar.\n\nUyarlama, bir edebî metnin sinemaya veya başka bir türe aktarılmasıdır. Roman uzun zaman ve iç ses imkânı sunarken film görüntü ve sesle anlatır; bu yüzden bazı bölümler kısalır ya da tamamen çıkar. Sadık uyarlama metne yakın kalırken yorumlayıcı uyarlama özgün bir yeniden kurulum sunar.",
            "Örnek 1: İç monolog, filmde karakter bakışı veya seslendirmeyle verilebilir.\nÖrnek 2: Romanın yüz sayfalık anlatımı, iki saate sığdırılır.\nÖrnek 3: Serbest uyarlama yalnızca olay iskeletini alır.",
            "• Uyarlama, metni yok saymaz; yeni bir yorumdur.\n• Edebiyat ile sinemanın anlatım araçları farklıdır.\n• Uyarlama metin ile film arasındaki biçim farkını gözetir; sadıklık derecesi değişebilir.",
            "• Uyarlamayı metnin kopyası sanmak.",
            "Bir uyarlamayı metinle karşılaştırıp iki fark yazınız.", 11, 25,
            ["ogm-yks", "eba"],
            [
                Q("Uyarlama sürecinde romandan filme ne olur?", "Her satır aynen aktarılır", "İç monolog ve yan anlatılar biçimsel karşılık bulur", "Konu değiştirilmek zorundadır", "Karakterler silinmek zorundadır", "B", "Metin, sinemanın diliyle yeniden kurulur."),
                Q("Serbest uyarlamada ne korunur?", "Bütün cümleler", "Yalnızca olay iskeleti", "Sayfa düzeni", "Yazarın tüm biyografisi", "B", "Eserin ruhu yeniden yorumlanır; detaylar değişebilir."),
                Q("Uyarlama başarısının ölçütü nedir?", "Filmin süresi", "Eserin ruhunun korunup yorumun tutarlı olması", "Bütçesi", "Oyuncu sayısı", "B", "Yeni biçim, eserin özünü taşımalıdır."),
                Q("Romandan filme geçerken genellikle kaybolan anlatım aracı nedir?", "İç ses", "Sahne", "Diyalog", "Karakter", "A", "Romanın iç sesi ve düşünce anlatımı, filmin görüntülü yapısıyla tam karşılanamayabilir.")
            ],
            [
                E("Edebiyat ile sinemanın anlatım araçlarını üçer örnekle ayırınız.", "Dil vs görüntü.", "Edebiyat: kelime, cümle, imge; sinema: görüntü, ses, kurgu, ışık.", "İkisi de zamanı ve mekânı kurar."),
                E("Sadık uyarlama ile yorumlayıcı uyarlamayı ayırınız.", "Yakınlık derecesi.", "Sadık: metne yakın kalır; yorumlayıcı: yönetmen özgün bir okuma ekler.", "İkisi de geçerli sanatsal seçenektir."),
                E("Uyarlama başarısını ölçmek için kullanılabilecek iki ölçütü yazınız.", "Metne sadakat ve kendi tutarlılığını düşün.", "Metne sadakat ve filmin bütünlüğü.", "Başarılı uyarlama, özgün metnin ruhunu korurken sinemanın diline de uygun, tutarlı ve inandırıcı bir bütün oluşturur.")
            ]),

        Topic("ayt-edeb-12", "ayt-edebiyat", "Edebiyat Dergileri, Yayınlar ve Edebiyat Ortamları",
            "Dergilerin akımlardaki rolü; yayın tarihi, mecmua ve edebiyat çevreleri.",
            "Bir dönemin dergi-yazar ilişkisini kültürel bağlamıyla değerlendirirsin.",
            "Uyarlama: Edebiyat ve Sinema İlişkisi.",
            "Dergiler, edebiyat akımlarının doğduğu ve yayıldığı ortamlardır: Tasvir-i Efkâr (Tanzimat), Servet-i Fünun, Mecmua-i Edebiyat (Edebiyat-i Cedîde), Genç Kalpler, Dergâh, Mavi, Şiir Sanatı, Varlık, Yeni Ufuklar, Soyut. Bir dergi etrafında toplanan yazarlar, ortak bir programla eser verir.\n\nMecmua ile gazete ayrılır: mecmua, dönemli ve derinlikli; gazete, günlük ve günceldir. Osmanlı'dan Cumhuriyet'e geçişte matbaa ve yayıncılık, edebiyatın yaygınlaşmasını sağladı. Bugünde dijital ortamlar aynı işlevi görür. Değerlendirme: Bir metni okurken, hangi dergide ve hangi programla yayımlandığı, metnin niyetini ve okunma biçimini açıklar.\n\nTürk edebiyatında dergiler yayın ortamı olmanın ötesinde akımların oluşmasına zemin hazırlamıştır; Servet-i Fünun dergisi kendi adını taşıyan dönemin merkezidir. Gazete günlük ve güncelliğe, dergi ise dönemsel ve seçici içeriğe yönelir. Matbaanın yaygınlaşmasıyla birlikte okur sayısı artmış, edebiyat çevreleri kurumsallaşmıştır.",
            "Örnek 1: Servet-i Fünun, dergi etrafında bir akım yarattı.\nÖrnek 2: Mecmua-i Edebiyat, edebiyat dilinin gelişimine katkı verdi.\nÖrnek 3: Varlık dergisi, Cumhuriyet sonrası şiir tartışmalarının merkezidir.",
            "• Dergi, yalnızca yayın yeri değil, akımın programıdır.\n• Dergi akım kurar, gazete günü yansıtır; yayın ortamı edebiyatı biçimlendirir.",
            "• Dergiyi gazeteyle eşitlemek.",
            "Bir dönemin dergi-yazar ilişkisini değerlendiriniz.", 12, 25,
            ["ogm-yks", "eba"],
            [
                Q("Hangi dergi Tanzimat döneminin yayın organıdır?", "Servet-i Fünun", "Tasvir-i Efkâr", "Varlık", "Soyut", "B", "Tasvir-i Efkâr, Tanzimat düşüncesinin yayılma aracıdır."),
                Q("Mecmua ile gazetenin farkı nedir?", "Mecmua dönemli, gazete günlüktür", "İkisi aynıdır", "Mecmua yalnızca şiir basar", "Gazete yalnızca roman basar", "A", "Mecmua, daha derinlikli ve periyodiktir."),
                Q("Akımların oluşmasında dergilerin rolü nedir?", "Program ve dayanışma sağlar", "Yalnızca reklam yapar", "Kitap satışı yapar", "Etkisizdir", "A", "Yazarlar dergi etrafında ortak estetik program kurar."),
                Q("Gazete ile derginin temel farkı nedir?", "Gazete günlük, dergi dönemsel yayın yapar", "İkisi de kitap basar", "Dergi yalnız resim içerir", "Gazete yalnız şiir yayımlar", "A", "Gazete günlük haber ve güncellikle ilgilenirken dergi daha uzun süreli, seçici ve tematik içerik sunar.")
            ],
            [
                E("Edebiyat-i Cedîde dönemini bir dergiyle ilişkilendiriniz.", "Mecmua-i Edebiyat.", "Mecmua-i Edebiyat, yeni edebiyat anlayışının yayın ve tartışma platformu oldu.", "Dergi, yeni dil ve biçimin vitrinidir."),
                E("Bugünün dijital yayınları ile klasik dergileri karşılaştırınız.", "Hız, erişim, arşiv.", "Dijital ortam hızlı ve geniş erişimli; klasik dergiler seçici ve programlıdır.", "İkisi de edebiyat toplulukları oluşturur."),
                E("Bir edebiyat dergisinin bir dönemin akımını nasıl etkilediğini iki cümleyle açıklayınız.", "Yayın ve topluluk ilişkisini anlat.", "Dergi yazarları bir araya getirir ve ortak program sunar.", "Dergi, aynı anlayıştaki yazarları bir araya toplar ve yayımlanan program yazılarıyla dönemin sanat tartışmasını yönlendirir.")
            ]),

        Topic("py-tem-09", "python-temel", "Comprehension, map/filter ve lambda",
            "List/dict comprehension; map, filter, sorted ile lambda; okunabilir kısa ifadeler.",
            "Comprehension ve lambda ile liste dönüşümlerini kısa ve okunabilir yazarsın.",
            "Sınıflar ve Nesne Yönelimli Programlama.",
            "List comprehension: [ifade for öğe in iterable if koşul]. Örnek: [x*x for x in range(10) if x % 2 == 0] çiftlerin karelerini üretir. Dict comprehension da aynı biçimdedir: {k: v for ...}.\n\nmap(f, iterable) her öğeye fonksiyon uygular, filter(f, iterable) koşulu sağlayanları tutar. Lambda, tek satırlık anonim fonksiyondur: lambda x: x*2. sorted(liste, key=..., reverse=...) sıralamada key parametresi ile ölçüt belirler: sorted(people, key=lambda p: p.age). Zincirleme: map → filter → list. Comprehension, döngüye göre daha hızlı ve okunaklıdır; iç içe dörtten fazla döngü karmaşası varsa normal döngü tercih edilebilir.\n\nComprehension ifadeleri, döngüyle eleman üretme biçimini tek satıra sadeleştirir. map her elemanı dönüştürürken filter koşulu sağlayan elemanları süzer. lambda ise tek satırlık ve isimsiz fonksiyon tanımlamanın kısa yoludur.",
            "Örnek: [len(w) for w in kelimeler if len(w) > 3]\nÖrnek: list(map(str.upper, kelimeler))\nÖrnek: sorted(puanlar, key=lambda x: -x)",
            "• key parametresi, sıralama ölçütünü verir.\n• filter koşul döner, map dönüşüm uygular.\n• map ve filter sonuçlarını doğrudan yazdırmak yerine list() ile listeye çevirmek gerekir.",
            "• lambda'yı tek ifade dışında kullanmaya çalışmak.",
            "Verilen listeyi comprehension ile dönüştürünüz.", 9, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("[x for x in range(5) if x % 2 == 0] çıktısı nedir?", "[1, 3]", "[0, 2, 4]", "[0, 1, 2, 3, 4]", "[2, 4]", "B", "range(5) içindeki çiftler: 0, 2, 4."),
                Q("Hangisi lambda örneğidir?", "def f(x): return x*2", "lambda x: x*2", "lambda: = x*2", "f(x) -> x*2", "B", "lambda, tek ifadeli anonim fonksiyondur."),
                Q("sorted(liste, key=lambda x: -x) ne yapar?", "Listeyi azalan sıralar", "Listeyi çarpar", "Negatifleri siler", "Listeyi ters çevirir (aynı)", "A", "key, ölçütü belirler; eksi işareti azalan sıralar."),
                Q("{k: k * k for k in range(3)} ifadesinin sonucu nedir?", "[0, 1, 4]", "{0: 0, 1: 1, 2: 4}", "{0, 1, 4}", "Hata verir", "B", "Süslü parantez sözlük comprehensionı üretir; her k değeri anahtar, k * k ifadesi ise karşılık gelen değer olur.")
            ],
            [
                E("Verilen kelimelerin uzunluklarını comprehension ile listeleyiniz.", "len + for.", "[len(w) for w in kelimeler].", "Koşul eklemek için if kullanılır."),
                E("map ile filter'ın farkını bir cümleyle yazınız.", "Dönüşüm vs seçim.", "map her öğeyi dönüştürür, filter koşulu sağlayanları seçer.", "İkisi de lazy (üreteç) olabilir; list() ile sonuca çevrilir."),
                E("Bir listedeki çift sayıları filter ile süzüp sonucu liste olarak yazdıran kodu yazınız.", "lambda ile koşul belirleyin, sonucu list ile çevreleyin.", "list(filter(lambda x: x % 2 == 0, sayilar))", "lambda x: x % 2 == 0 koşulunu sağlayan elemanları tutar, filter bu elemanları döndürür ve list ile bunlar sıralı bir listeye dönüştürülür.")
            ]),

        Topic("py-tem-10", "python-temel", "Standart Kütüphane: datetime, os ve json",
            "Tarih-saat işlemleri, dosya yolu araçları; JSON okuma-yazma; pratik birleşim.",
            "Standart kütüphane modülleriyle tarih, dosya ve JSON verisini işlersin.",
            "Dosya İşlemleri.",
            "datetime: datetime.now(), strftime('%Y-%m-%d'),.strptime ile metinden tarih; timedelta ile fark hesabı. calendar modülü takvim işlerini verir.\n\nos ve pathlib: os.path.join ile birleştirme (Windows/ayrıç uyumu), os.makedirs ile dizin, pathlib.Path ile modern kullanım: p.exists(), p.suffix, p.stem. json: json.load(fp) dosyadan, json.loads(s) metinden okur; json.dump(..., ensure_ascii=False, indent=2) Türkçe karakterleri koruyarak yazar. Pratik: bir JSON yapılandırmasını oku, tarih damgasıyla güncelle, geri yaz.\n\nStandart kütüphane, ek kurulum gerektirmeden gelen zengin modüller içerir. datetime tarih ve saat işlemlerini, os dosya ve dizin işlerini, json ise JSON biçimini yönetir. pathlib dosya yollarını nesne yönelimli biçimde işlemeyi kolaylaştırır.",
            "Örnek: datetime.now().strftime('%d.%m.%Y') → 26.12.2026\nÖrnek: json.dump(veri, f, ensure_ascii=False, indent=2)\nÖrnek: Path('veri').mkdir(exist_ok=True)",
            "• ensure_ascii=False, Türkçe karakterleri korur.\n• pathlib, çapraz platformda yolu güvenli kurar.\n• json modülünde küçük harfli s eki metin üzerinden işlem yapıldığını gösterir.",
            "• Tarih karşılaştırmasını metinle yapmak (sıralama bozulur).",
            "Bir JSON dosyasını okuyup yeni alan ekleyerek yazınız.", 10, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Tarih biçimlendirmesi hangi modülle yapılır?", "json", "datetime", "pathlib", "random", "B", "datetime, biçimleme ve ayrıştırma sağlar."),
                Q("JSON'da Türkçe karakterlerin korunması için hangi argüman gerekir?", "ensure_ascii=False", "utf16=True", "turkish=True", "indent=0", "A", "Varsayılan True, Türkçe karakterleri \\u ile kaçırır."),
                Q("pathlib.Path ile dizin nasıl oluşturulur?", "os.remove", "p.mkdir(exist_ok=True)", "p.delete()", "p.open()", "B", "exist_ok=True, varsa hata vermez."),
                Q("Bir JSON metnini Python sözlüğüne çeviren fonksiyon hangisidir?", "json.load", "json.loads", "json.dump", "json.dumps", "B", "Ekstra s harfi metin anlamına gelir; json.loads metni ayrıştırır, json.load dosya nesnesinden okur, json.dumps ise sözlüğü JSON metnine çevirir.")
            ],
            [
                E("Bugünün tarihini gg.aa.yyyy biçiminde yazdırınız.", "strftime.", "datetime.now().strftime('%d.%m.%Y').", "Büyük-küçük harf önemlidir (%Y yıl, %y iki haneli)."),
                E("Bir sözlüğü JSON dosyasına yazan kodu yazınız.", "dump + ensure_ascii.", "with open('v.json','w',encoding='utf-8') as f: json.dump(s, f, ensure_ascii=False, indent=2).", "encoding='utf-8' ile dosya kodlaması da belirlenir."),
                E("Bir JSON dosyasını okuyup Python sözlüğüne çeviren kodu yazınız.", "Dosyayı okuma modunda açıp load metodu ile ayrıştırın.", "with open(veri.json, encoding=utf-8) as f: veri = json.load(f)", "load dosya nesnesi alır ve içeriği Python nesnesine çevirir; metin üzerinden işlem için loads, sözlüğü metne çevirmek için dumps, dosyaya yazmak için dump kullanılır.")
            ]),

        Topic("py-tem-11", "python-temel", "Sıralama ve Arama Algoritmaları",
            "sorted, insertion sort mantığı; doğrusal ve ikili arama; big-O yorumu.",
            "Basit sıralama ve arama algoritmalarını uygular; verimliliklerini karşılaştırırsın.",
            "Standart Kütüphane: datetime, os ve json.",
            "Doğrusal arama: her öğe teker teker kontrol edilir, O(n). İkili arama: liste sıralıysa ortadan bölerek aranır, O(log n); ancak sıralı olmayı gerektirir. sorted(liste) Python'un Timsort algoritmasını kullanır, O(n log n).\n\nKendi sıralaman: insertion sort, her öğeyi doğru yere yerleştirir (kartları sıralamaya benzer), küçük listelerde yeterlidir. Karşılaştırma: n=1000 için doğrusal 1000 adım, ikili ~10 adım. Big-O, girdi büyüdükçe maliyetin nasıl arttığını gösterir. Pratik: arama öncesi sıralama maliyeti, tek bir arama için gereksizdir; çok sayıda arama yapılacaksa sıralamak kazandırır.\n\nSıralama, veriyi aramaya ve işlemeye hazırlar; arama ise sıralı veride hızlı sonuç almayı sağlar. Doğrusal arama her elemanı teker teker kontrol ederken ikili arama aramayı her adımda ikiye böler. Karmaşıklık, algoritmanın veri büyüklüğüne göre nasıl değiştiğini gösterir.",
            "Örnek: [5,2,9] insertion → [2,5,9].\nÖrnek: 1-100 arası 50 bulunana kadar ortadan böl.\nÖrnek: sorted(), Python'da en hızlı hazır sıralamadır.",
            "• İkili arama, sıralı liste ister.\n• Tek aramada sıralama yapma; çok aramada yap.\n• İkili arama yalnızca sıralı verilerde çalışır ve her adımda arama aralığını yarıya indirir.",
            "• Sıralamasız liste üzerinde ikili arama denemek.",
            "Verilen listede ikili arama adım adım gösteriniz.", 11, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("İkili aramanın ön koşulu nedir?", "Listenin sıralı olması", "Listenin uzunluğunun tek olması", "Elemanların metin olması", "Dizinin boş olması", "A", "Ortan bölme, sıralılıkta anlamlıdır."),
                Q("n elemanda doğrusal aramanın karmaşıklığı nedir?", "O(1)", "O(log n)", "O(n)", "O(n²)", "C", "En kötü durumda hepsi kontrol edilir."),
                Q("1000 elemanda ikili arama yaklaşık kaç adım sürer?", "1000", "500", "10", "100", "C", "2¹⁰ = 1024 → ~10 adım."),
                Q("[3, 1, 2] listesine sort() metodu çağrıldıktan sonra ne olur?", "Liste [1, 2, 3] olur ve metot yeni bir liste döndürür", "Liste [1, 2, 3] olur ve metot None döndürür", "Liste hiç değişmez", "Liste [3, 2, 1] olur", "B", "sort() listeyi yerinde sıralar ve herhangi bir değer döndürmez; sıralı yeni bir liste isteyen sorted() metodu kullanmalıdır.")
            ],
            [
                E("Sıralı [1,3,5,7,9] listesinde 7'yi ikili aramayla bulunuz.", "Ortan böl.", "3. adımda bulunur: orta 5 → sağ yarı, orta 7 → bulundu.", "Her adımda aralık yarıya iner."),
                E("Sıralama ile aramayı ilişkilendiriniz.", "Ön koşul.", "İkili arama sıralılık ister; sıralama O(n log n), tek arama için gereksizdir.", "Çok sayıda aramada sıralama amorti eder."),
                E("[3, 1, 2] listesini kabarcık sıralamasının ilk turunda karşılaştırma yaparak nasıl hale getirirsiniz?", "Komşu elemanları karşılaştırıp gerekirse yer değiştirin.", "[1, 2, 3]", "Önce 3 ile 1 karşılaştırılır ve yer değiştirilir: [1, 3, 2]; ardından 3 ile 2 karşılaştırılır: [1, 2, 3]. İlk turda en büyük eleman sona yerleşir.")
            ]),

        Topic("py-tem-12", "python-temel", "Komut Satırı Araçları ve Basit CLI Programlama",
            "argparse ile parametre okuma; giriş-çıkış tasarımı; yeniden kullanılabilir betikler.",
            "argparse ile kullanıcıdan parametre alan, açık hata veren betikler yazarsın.",
            "Sıralama ve Arama Algoritmaları.",
            "Bir CLI aracı, argparse.ArgumentParser() ile kurulur: add_argument('-v', '--verbose') ile bayrak, type=int ile tip, choices ile sınır eklenir; args = parser.parse_args() okur. Kullanım: python betik.py -v 3.\n\nİyi CLI tasarımı: açık hata mesajları (parser.error), anlamlı varsayılanlar, --help ile yardım, kullanıcıya dönen anlaşılır çıktı. Betik, fonksiyonlara bölünür: main() içinde argüman ayrıştırma, ayrı fonksiyonlarda iş mantığı — böylece test edilebilir. sys.argv, argparse'ın ham halidir; elle ayrıştırmak hata kaynağıdır. Pratik: klasördeki .txt dosyalarını sayan, -k ile anahtar kelime arayan bir betik.\n\nKomut satırı araçları, kullanıcıdan bilgi almak için komut satırındaki argümanları kullanır. sys.argv dizisi argümanları metin olarak sunar, argparse ise bunları ayrıştırıp tip kontrollerini yapar. İyi bir araç, açıklayıcı yardım metni ve anlaşılır hata mesajları sunar.",
            "Örnek: p.add_argument('dosya'); p.add_argument('--adet', type=int, default=10)\nÖrnek: parser.error('geçersiz sayı') → çıkış kodu 2.\nÖrnek: main() test için doğrudan çağrılabilir.",
            "• Argümanları argparse ile ayrıştır, elle değil.\n• İş mantığını main'den ayır ki test edebilesin.\n• argparse ile tanımlanan seçenekler, oluşturulan argüman nesnesi üzerinden nitelik adıyla okunur.",
            "• Her şeyi global düzeyde çalıştırmak (test edilemez).",
            "Parametre alan bir betik iskeleti kurunuz.", 12, 25,
            ["yazbel", "btk-akademi", "w3schools"],
            [
                Q("Argüman ayrıştırma için hangi modül önerilir?", "os", "argparse", "json", "random", "B", "argparse, bayrak ve yardım üretir."),
                Q("type=int ne işe yarar?", "Değeri tam sayıya çevirir", "Dosyayı açar", "Çıktıyı yazar", "Hata bastırır", "A", "Geçersiz değerlerde argparse hata üretir."),
                Q("İyi bir CLI aracının özelliği hangisidir?", "Anlamaz hata mesajları", "--help ve açık hatalar", "Gizli parametreler", "Yalnızca Windows'ta çalışmak", "B", "Kullanıcı, aracı kendi başına öğrenmelidir."),
                Q("Bir betiğin yalnızca doğrudan çalıştırıldığında çalışması gereken kodu ayırmak için hangi koşul kullanılır?", "Ana modül kontrolü yapılan koşul", "Dosyanın yazma modu", "Fonksiyon tanımı", "Hata yakalama bloğu", "A", "Betik import edildiğinde ana modül adı olmaz; ana modül kontrolü sayesinde test kodları yalnızca betik doğrudan çalıştırıldığında çalışır.")
            ],
            [
                E("Bir CLI betiğinin bölümlerini yazınız.", "argparse, main, iş fonksiyonları.", "ArgumentParser + parse_args → main() → işi yapan fonksiyonlar.", "Bölme, test edilebilirliği sağlar."),
                E("parser.error() ile raise arasındaki farkı yazınız.", "Kullanıcı hatası vs program hatası.", "parser.error, yardım ve çıkış kodu üretir; raise, geliştiriciye traceback verir.", "Kullanıcı girdisi için parser.error uygundur."),
                E("sys.argv listesinin ilk elemanı hakkında doğru bilgiyi yazınız.", "İndeks 0 her zaman ayrılmıştır.", "sys.argv 0 indeksi çalıştırılan betiğin adını taşır", "Gerçek kullanıcı argümanları indeks 1 ile başlar; argparse kullanıldığında bu ayrımı elle yapmak gerekmez ve tip dönüşümü otomatik yapılır.")
            ]),

        Topic("web-09", "web-temelleri", "JavaScript Fonksiyonları, Diziler ve Nesneler",
            "Fonksiyon ifadeleri, arrow; dizi yöntemleri; nesne ve JSON dönüşümü.",
            "JS ile veri dizilerini dönüştürür, nesne ve fonksiyonları birlikte kullanırsın.",
            "JavaScript DOM ve Olaylar.",
            "Fonksiyon: function ad(a) {...}, arrow biçimi: const ad = (a) => a * 2. Arrow, this bağlamını miras alır ve kısa yazılır. Nesne: const kisi = { ad: 'Ali', yas: 20 }; erişim kisi.ad veya kisi['yas'].\n\nDizi yöntemleri: map (dönüştür), filter (seç), reduce (topla), find, forEach. Örnek: urunler.filter(u => u.fiyat < 100).map(u => u.ad). JSON.stringify ile nesne metne, JSON.parse ile metin nesneye çevrilir. Fonksiyonları veriyle birlikte düşünmek (dizi + dönüştürme zinciri), döngü yazmaya göre daha okunaklıdır.\n\nJavaScript dizileri sıralı veri kümeleridir ve üzerine birçok dönüşüm yöntemi uygulanabilir. Bazı yöntemler yeni bir dizi döndürürken bazıları diziyi tek bir değere indirger. Nesnelere nokta veya anahtar üzerinden erişilir. Fonksiyon tanımlarken parametrelere verilen varsayılan değerler, o argüman geçirilmediğinde kullanılır.",
            "Örnek: const toplam = liste.reduce((t, x) => t + x, 0);\nÖrnek: JSON.parse('{\"ad\":\"Ali\"}').ad → 'Ali'\nÖrnek: const f = x => x > 0;",
            "• map/filter/reduce, modern JS'in temel üçlüsüdür.\n• JSON, veri alışverişinin standart biçimidir.\n• reduce yöntemi bir diziyi tek bir sonuca indirger.",
            "• forEach ile map'i karıştırmak (forEach değer döndürmez).",
            "Ürün listesini filtreleyip toplamını hesaplayınız.", 9, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("map yönteminin işlevi nedir?", "Öğeleri seçer", "Her öğeyi dönüştürür ve yeni dizi döner", "Diziyi siler", "Diziyi sıralar", "B", "map, her elemanı işleme sonucu yeni dizi üretir."),
                Q("Arrow fonksiyonun özelliği nedir?", "this'i miras alır", "this'i yok eder", "Hiç parametre almaz", "Yalnızca nesnede çalışır", "A", "Arrow, çevresel this'i korur."),
                Q("Nesneyi metne çeviren yöntem hangisidir?", "JSON.parse", "JSON.stringify", "Object.keys", "Array.from", "B", "stringify nesneyi JSON metnine çevirir."),
                Q("Dizideki sayıların toplamı gibi tek bir sonuç üretmek için hangi yöntem uygundur?", "map", "slice", "reverse", "reduce", "D", "reduce bir biriktirici değeri her adımda günceller ve döngü sonunda tek sonucu döndürür. map yeni dizi üretir, slice bölüm alır, reverse sırayı ters çevirir.")
            ],
            [
                E("filter ile map zinciriyle ucuz ürünlerin adlarını yazınız.", "Zincir.", "urunler.filter(u => u.fiyat < 100).map(u => u.ad).", "Zincirleme okunabilirliği artırır."),
                E("JSON.parse'ın ne yaptığını bir örnekle açıklayınız.", "Metinden nesneye.", "JSON.parse('{\"yas\":20}').yas → 20.", "Geçersiz metinde hata fırlatır; try/catch ile korunur."),
                E("Dizideki sayıların toplamını reduce yöntemiyle bulan kodu yazınız.", "Biriktirici değeri başlangıçta sıfır kabul edin.", "dizi.reduce((toplam, sayi) => toplam + sayi, 0)", "1) reduce yöntemini dizinin üzerinde çağırın, 2) İlk parametrede toplam ile sıradaki sayıyı toplayan işlevi yazın, 3) İkinci parametre olarak başlangıç değeri olan sıfırı verin, 4) Dönen sonucu ekrana yazdırın.")
            ]),

        Topic("web-10", "web-temelleri", "Asenkron JavaScript: Fetch ve API",
            "fetch, await/async; GET-POST; hata yönetimi ve arayüzde yükleme durumu.",
            "Bir API'den veri çeker, hatayı ve yüklenmeyi arayüzde gösterirsin.",
            "JavaScript Fonksiyonları, Diziler ve Nesneler.",
            "Tarayıcı, ağ isteğini beklemez: fetch(url) bir Promise döner; await ile sonucu bekleriz. Örnek: const cevap = await fetch(url); const veri = await cevap.json(). HTTP durumunu cevap.ok ile kontrol etmeyi unutmamak gerekir — 404/500 durumlarında da fetch hata fırlatmaz.\n\nPOST: fetch(url, { method: 'POST', headers: {'Content-Type': 'application/json'}, body: JSON.stringify(govde)}). Hata yönetimi try/catch ile sarılır; nihai olarak finally ile yüklenme göstergesi kapatılır. Arayüz akışı: yükle → göster → hatayı kullanıcıya anlat. Asenkron kod, tek yönlü veri akışı ve durum değişkenleriyle (loading, error, data) yönetilir.\n\nfetch ile sunucuya istek gönderilir ve yanıt nesne olarak alınır. Yanıt gövdesi ayrı bir adımda çözümlenir. İstek sırasında beklemek için async ve await deyimleri kullanılır. Sunucudan dönen durum kodları hata yönetimiyle ele alınır.",
            "Örnek: try { ... } catch (e) { hataGoster(e) } finally { yukle(false); }\nÖrnek: cevap.ok değilse 'Sunucu hatası' mesajı.\nÖrnek: await, yalnızca async fonksiyonda kullanılır.",
            "• cevap.ok kontrolü, sessiz hataları yakalar.\n• await yalnızca async içinde yazılır.\n• Yanıtın JSON gövdesini okumak için response.json() çağrısı ile beklenmelidir.",
            "• fetch hata fırlattığını sanmak (ağ yokluğu hariç çoğu durumda fırlatmaz).",
            "Kullanıcıya veri gösteren bir yükleme akışı kurunuz.", 10, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("fetch() ne döner?", "Doğrudan JSON", "Promise", "HTML", "Hata", "B", "await veya .then() ile sonucu alınır."),
                Q("HTTP 500 durumunda ne yapılır?", "cevap.ok kontrol edilip hata gösterilir", "Hiçbir şey", "Sayfa yenilenir", "Veri yok sayılır", "A", "500, sunucu hatasıdır; kullanıcıya açık mesaj verilir."),
                Q("Yüklenme göstergesini kapatmak için hangi blok uygundur?", "try", "catch", "finally", "else", "C", "finally, hata olsa da olmasa da çalışır."),
                Q("fetch ile alınan yanıtın JSON gövdesini JavaScript nesnesine çevirmek için ne yapılır?", "response.text() beklenir", "response.json() beklenir", "JSON.stringify çağrılır", "response.ok kontrol edilir", "B", "response.json() gövdeyi okuyup ayrıştırır ve sonuç bir promise olduğu için await ile beklenir. response.text düz metin, response.ok ise durum denetimi sağlar.")
            ],
            [
                E("Bir GET isteğini async/async ile yazınız.", "fetch + await.", "const c = await fetch(url); const v = await c.json(); if (!c.ok) throw new Error('Hata');", "Hata durumunda catch'e düşülür."),
                E("POST ile JSON gönderen isteğin başlıklarını yazınız.", "Content-Type.", "headers: {'Content-Type': 'application/json'}, body: JSON.stringify(veri).", "Sunucu gövdeyi JSON olarak bekler."),
                E("Bir istekte yanıtı ok özniteliğiyle kontrol edip kaynak bulunamadı durumunda hata fırlatan kodu yazınız.", "yanıt.ok denetimi ile throw deyimini birlikte kullanın.", "yanıt.ok değeri false ise throw ile hata fırlatılır", "1) fetch çağrısının sonucunu bekleyin, 2) Yanıt nesnesinin ok özelliğini kontrol edin, 3) Değer false ise throw ile yeni bir hata fırlatın, 4) Geçerliyse gövdeyi JSON olarak okuyun.")
            ]),

        Topic("web-11", "web-temelleri", "Web Geliştirme Ortamı: Git ve Sürüm Kontrol",
            "Git temel komutları; commit, branch, merge; çakışma çözümü ve uzak depo akışı.",
            "Git ile değişiklikleri kaydeder, dalda çalışır ve birleştirme yaparsın.",
            "Asenkron JavaScript: Fetch ve API.",
            "Sürüm kontrol, değişiklikleri kaydeder ve geri almayı sağlar. Temel akış: git init → git add → git commit -m 'mesaj'. git log, git status, git diff geçmişi ve durumu gösterir. Değişiklikler çalışma alanında, staging alanında ve depoda üç katmandadır.\n\nDal (branch): git branch yeni-dal, git checkout yeni-dal (veya git switch). Birleştirme: git merge yeni-dal; aynı satırda iki taraf değiştiyse çakışma olur, dosya işaretlenir ve çözüm elle yapılır. Uzak depo: git push, git pull, git clone. İyi alışkanlık: küçük ve anlamlı commit'ler, açıklayıcı mesajlar, commit öncesi diff kontrolü.\n\nGit, dosya sürümlerini kaydederek projenin geçmişini korur. Yerel depo oluşturmak ile uzak depoyu kopyalamak için farklı komutlar kullanılır. Kaydetme işlemi add ve commit adımlarıyla gerçekleşir. Fark komutları henüz kaydedilmemiş değişiklikleri görüntülemek için kullanılır.",
            "Örnek: git add . && git commit -m \"fetch hatası düzeltildi\"\nÖrnek: git pull, uzak değişiklikleri yerelde birleştirir.\nÖrnek: çakışmada <<<<<<< işaretleri görünür.",
            "• add, staging; commit, kayıt anlamına gelir.\n• Çakışma, iki tarafın aynı satırı değiştirmesidir.\n• Henüz kaydedilmemiş değişikliklerin satır bazlı farkını git diff komutu gösterir.",
            "• Commit mesajını boş bırakmak veya tek kelimeyle geçiştirmek.",
            "Bir değişikliği dalda yapıp birleştirme akışını anlatınız.", 11, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("Değişiklikleri kayıt öncesi hazırlama komutu hangisidir?", "git commit", "git add", "git push", "git clone", "B", "add, değişiklikleri staging alanına taşır."),
                Q("Çakışma ne zaman oluşur?", "Her commit'te", "Aynı satır iki dalda farklı değiştirildiğinde", "İlk push'ta", "Dal oluşturulunca", "B", "İki tarafın aynı bölgeyi değiştirmesi çözüm gerektirir."),
                Q("Uzak depodaki değişiklikleri almak için?", "git pull", "git status", "git diff", "git init", "A", "pull, fetch + merge yapar."),
                Q("Boş bir klasörü yerel Git deposuna dönüştüren komut hangisidir?", "git clone", "git remote", "git init", "git stash", "C", "git init yeni bir yerel depo oluşturur. Var olan uzak bir depoyu kopyalamak için git clone, adres tanımlamak için git remote kullanılır.")
            ],
            [
                E("Yeni bir dalda çalışıp birleştirme sırasını yazınız.", "branch → checkout → commit → merge.", "git branch d1; git switch d1; değişiklik + commit; git switch ana; git merge d1.", "Çakışma olursa dosya düzenlenip commit edilir."),
                E("İyi bir commit mesajının özelliğini yazınız.", "Anlam.", "Ne değiştiğini ve nedenini tek cümlede anlatır.", "Küçük, odaklı commit'ler geçmişi okunaklı kılar."),
                E("İlk kez uzak sunucuya bağlanıp ana dalı göndermek için komutları sıralayınız.", "remote add ve push -u komutlarını kullanın.", "git remote add origin adres, ardından git push -u origin main", "1) git remote add origin komutuyla uzak depo adresini tanımlayın, 2) git add ve git commit ile değişiklikleri kaydedin, 3) git push -u origin main ile ana dalı ilk kez gönderin.")
            ]),

        Topic("web-12", "web-temelleri", "Erişilebilirlik ve Web Standartları",
            "WCAG ilkeleri; semantik HTML, klavye erişimi, alt metin; denetim araçları.",
            "Bir sayfayı erişilebilirlik açısından inceler ve temel düzeltmeleri uygular.",
            "Web Geliştirme Ortamı: Git ve Sürüm Kontrol.",
            "Erişilebilirlik dört ilkeye dayanır: algılanabilir (alt metin, kontrast), kullanılabilir (klavye ile gezinme), anlaşılır (açık metin, tutarlılık), dayanıklı (semantik HTML, destekleyici teknolojiler). WCAG, bu ilkeleri ölçütlerle tanımlar.\n\nUygulama: Resimde alt=\"açıklama\", form alanlarında <label for>, yeterli renk kontrastı (4.5:1), yalnızca fareyle değil klavyeyle çalışabilen arayüz (tab sırası, focus görünür), <button> yerine <div onclick> kullanmamak. Ekran okuyucular başlıkları ve landmark'ları (header/nav/main) kullanır. Denetim: tarayıcı içi erişilebilirlik denetçisi, kontrast denetleyiciler. Erişilebilirlik, hukuki ve etik bir gerekliliktir.\n\nErişilebilirlik, içeriğin herkes tarafından engelsiz kullanılmasını sağlar. Ekran okuyucular sayfayı başlık yapısına bakarak tarar. Sayfanın dili bildirildiğinde telaffuz doğru şekilde gerçekleşir. Görünür adı olmayan arayüz öğelerine metinsel ad vermek gerekir.",
            "Örnek: <img alt=\"...\"> ekran okuyucuya görselin adını verir.\nÖrnek: <div onclick> yerine <button> gerçek klavye erişimi verir.\nÖrnek: focus halkası görünür olmalıdır.",
            "• Semantik etiket, erişilebilirliğin temelidir.\n• Alt metin, görselin anlamını taşır.\n• Sayfanın dilini belirten lang özniteliği ekran okuyucunun doğru telaffuz yapmasını sağlar.",
            "• Görseli yalnızca renkle ayırt etmek (kontrast ve etiket gerekir).",
            "Verilen sayfadaki üç erişilebilirlik sorununu bulunuz.", 12, 25,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("WCAG'ın dört ilkesi hangisidir?", "Hızlı, küçük, ücretsiz, açık", "Algılanabilir, kullanılabilir, anlaşılır, dayanıklı", "Görsel, işitsel, dokunsal, zihinsel", "HTML, CSS, JS, JSON", "B", "Erişilebilirlik ölçütlerinin çerçevesidir."),
                Q("Ekran okuyucular için görsellerde ne gerekir?", "Boyut", "Alt metin", "Çerçeve", "Animasyon", "B", "alt metni, görselin içeriğini iletir."),
                Q("Klavye erişimi için doğru olan hangisidir?", "Tüm tıklamalar div onclick olmalı", "Gerçek <button> ve görünür focus kullanmak", "Tab sırası kaldırılmalı", "Focus gizlenmeli", "B", "Semantik düğmeler ve focus, klavye kullanımını sağlar."),
                Q("Sayfanın dilini belirterek ekran okuyucunun telaffuzu doğru yapmasını sağlayan öznitelik hangisidir?", "lang", "dir", "hreflang", "charset", "A", "lang özniteliği içeriğin dilini bildirir ve telaffuz buna göre ayarlanır. dir metin yönünü, charset karakter setini, hreflang ise alternatif dil sürümlerini belirtir.")
            ],
            [
                E("Bir formda etiket (label) neden gerekli?", "Ekran okuyucu + tıklama alanı.", "label for, alanın adını iletir ve tıklanabilir alanı büyütür.", "Placeholder etiketin yerine geçmez."),
                E("Renk kontrastı ölçütünü açıklayınız.", "4.5:1.", "Normal metin için ön-plan/arka-plan kontrastı en az 4.5:1 olmalıdır.", "Düşük kontrast, görme yetersiz kullanıcıları dışlar."),
                E("Yalnızca simgeden oluşan bir ikon düğmesine erişilebilir ad tanımlayan örneği yazınız.", "aria-label özniteliğini doğrudan düğmeye verin.", "Düğmeye eklenen aria-label özniteliği ve işlevi anlatan değeri", "1) Düğmenin türüne uygun etiketi seçin, 2) aria-label özniteliğini ekleyin, 3) Özniteliğe düğmenin işlevini açıklayan kısa bir metin yazın, 4) Ekran okuyucu ile dinleyerek doğrulayın.")
            ]),

        Topic("en-a2-09", "ingilizce-a2", "Present Perfect and Past Simple: Which One?",
            "Present perfect ile past simple'ın ayrımı; since/for, already/yet, zaman ifadeleri.",
            "İki geçmiş zamanı bağlamına göre doğru seçersin.",
            "Adverbs and Comparing Actions.",
            "Past Simple, bitmiş ve zamanı belirli bir geçmiş olayı anlatır: I visited Ankara last year. Present perfect ise zamanı belirsiz, sonucu bugüne uzanan olayları anlatır: I have visited Ankara (ne zaman önemli değil, deneyim önemli).\n\nBelirleyiciler: past simple ile yesterday, last week, in 2019, ago; present perfect ile ever, never, already, yet, just, since, for, how many. For + süre (for two hours), since + başlangıç (since Monday). Olay hâlâ sürüyorsa present perfect zorunludur: I have lived here since 2020. Bitmiş ve zamanı söylenmemiş olaylarda tercih present perfect'tir.\n\nGeçmişte bitmiş ve zamanı belirli olaylar için Past Simple kullanılır: I finished the book last week. Sonucu veya süresi şimdi önemli olan, zamanı belirsiz olaylar için Present Perfect kullanılır: I have lived here for three years. Yesterday, ago, last week gibi belirli zaman ifadeleri Present Perfect ile birlikte kullanılmaz.",
            "Örnek: I have finished my homework. (sonuç önemli)\nÖrnek: I finished it at 8 o'clock. (zaman belirtilmiş)\nÖrnek: She has worked here since 2019. (hâlâ çalışıyor)",
            "• Zaman belirtilmişse past simple.\n• Sonuç/ deneyim önemli ve zaman belirsizse present perfect.\n• since + başlangıç, for + süre.\n• Zamanı belirli geçmişte Past Simple, sonucu süren ve zamansız olayda Present Perfect kullan.",
            "• 'I have seen him yesterday' gibi yanlış zaman uyumu.",
            "Verilen cümleye göre doğru zamanı seçiniz.", 9, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("I ___ my keys. (I can't enter now.)", "lost", "have lost", "losing", "was lost", "B", "Sonuç şu anda önemli; zaman belirsiz → present perfect."),
                Q("We visited Izmir ___ 2021.", "for", "since", "ago", "yet", "B", "since + başlangıç noktası (2021)."),
                Q("Which sentence is correct?", "I have seen him yesterday.", "I saw him yesterday.", "I have saw him yesterday.", "I see him yesterday.", "B", "'yesterday' ile past simple kullanılır."),
                Q("I ___ this city three years ago, but now I live in Ankara.", "visit", "have visited", "visited", "am visiting", "C", "Three years ago belirli bir zaman bildirdiğinden Past Simple visited kullanılır.")
            ],
            [
                E("'Kitabı geçen hafta bitirdim.' cümlesini yazınız.", "Zaman belirtilmiş.", "I finished the book last week.", "Zaman ifadesi varsa past simple."),
                E("'Burada 3 yıldır yaşıyorum.' cümlesini yazınız.", "since/for + present perfect.", "I have lived here for three years.", "Süre devam ediyorsa present perfect."),
                E("Bu filmi hiç görmedim cümlesini yazınız.", "Hiç anlamı için Present Perfect olumsuzluk.", "I have never seen this film.", "Never zarfıyla Present Perfect kullanılır: have never seen.")
            ]),

        Topic("en-a2-10", "ingilizce-a2", "Prepositions of Time and Place",
            "in/on/at zaman ve yer edatları; sıralı ifadeler; yaygın kalıplar.",
            "Zaman ve yer için doğru edatı seçersin; kalıpları hatırlarsın.",
            "Present Perfect and Past Simple: Which One?",
            "Zaman: at + saat/nokta (at 7 o'clock, at night), on + gün/tarih (on Monday, on 25 December), in + uzun süre (in the morning, in 2026, in summer). İstisnalar: at night, on time, in the evening.\n\nYer: at + kesin nokta (at the bus stop, at school), on + yüzey/sokak (on the wall, on Main Street), in + kapalı alan/şehir/ülke (in the box, in London). Edat, anlamı belirler: in the car (içinde), on the bus (yüzeyinde taşınan araç), at the cinema (etkinlik noktası). Kalıplar ezberden çok bağlamla öğrenilmeli: on Monday morning, at the weekend (BrE), in the end.\n\nZaman edatları: saatte at, gün ve tarihlerde on, aylar ve yıllarda in kullanılır. Yer edatları: kapalı alanlarda in, yüzeyde on, belirli bir noktada at kullanılır: in the room, on the table, at the bus stop. Belirli sabah ve akşamlarla on birleşir: on Monday morning.",
            "Örnek: I wake up at 7, on weekdays, in July.\nÖrnek: The cat is in the box / on the table.\nÖrnek: We met at the cinema.",
            "• at nokta, on yüzey/gün, in hacim/süre.\n• İstisnaları kalıp olarak öğren.\n• Zamanda at/on/in, yerde in/on/at kurallarını ayrı ayrı uygula.",
            "• 'in Monday' veya 'on 7 o'clock' yazmak.",
            "Boşluklara uygun edatları yazınız.", 10, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("___ Monday morning", "In", "On", "At", "By", "B", "Gün + zaman dilimi → on."),
                Q("I'll meet you ___ the bus stop.", "in", "on", "at", "of", "C", "Belirli nokta → at."),
                Q("He was born ___ 2005.", "on", "at", "in", "to", "C", "Yıl → in."),
                Q("The meeting is ___ 3 pm on Friday.", "in", "on", "at", "to", "C", "Saat bilgisinde zaman edatı olarak at kullanılır: at 3 pm.")
            ],
            [
                E("'Salı sabahı 7'de' ifadesini İngilizceye çeviriniz.", "on/at/in.", "At 7 on Tuesday morning.", "Saat → at, gün → on."),
                E("'Kitaplığın içinde' ve 'masanın üstünde'yi yazınız.", "in/on.", "in the bookcase / on the table.", "Hacim → in, yüzey → on."),
                E("Gelecek salı görüşürüz cümlesini yazınız.", "Gün adı ile kullanılan edat.", "See you next Tuesday.", "Gün adlarıyla zaman edatı on kullanılır: on next Tuesday; günlük ifadede edat düşebilir.")
            ]),

        Topic("en-a2-11", "ingilizce-a2", "Phrasal Verbs in Daily Life",
            "Günlük yaşamdan phrasal verb'ler; anlam tümleyeniyle değişen fiiller.",
            "Sık kullanılan phrasal verb'leri bağlamda doğru kullanırsın.",
            "Prepositions of Time and Place.",
            "Phrasal verb = fiil + edat/zarf; anlamı bileşenlerinden bütünüyle farklı olabilir: turn off (kapatmak), get up (kalkmak), look for (aramak). Bazıları ayrılır: turn the TV off; zamir gelirse ortaya girer: turn it off.\n\nGünlük set: wake up, get dressed, have breakfast, take off (uçak/kırmak), put on, look after (bakmak), run out of (bitmek), give up (vazgeçmek), get along with (iyi geçinmek), turn down (reddetmek). Anlam, tümleyene göre belirlenir: look up (sözlükte aramak) vs look after (bakmak). Öğrenirken fiil + tümleyen + örnek cümle bir bütün olarak ezberlenmelidir.\n\nPhrasal verb, fiil ile bir veya daha fazla edat ya da zarfın birleşmesinden oluşan yeni anlamlı ifadedir: give up vazgeçmek, look after bakmak, turn on açmak. Zamir ile kullanıldığında zamir fiilin arasına girer: turn it on; isim ile kullanıldığında sona gelebilir: turn the light on. Anlamı fiilden tahmin edilemez, bütün olarak öğrenilir.",
            "Örnek: Please turn off the light. / Turn it off.\nÖrnek: We ran out of milk.\nÖrnek: She looks after her little brother.",
            "• Tümleyen fiilin anlamını değiştirir.\n• Zamir arasına girer: turn it off.\n• Zamirle kullanıldığında zamir fiilin arasına girer; isim sona gelebilir.",
            "• Anlamı bileşenlerden tahmin etmek (break up = ayrılmak).",
            "Günlük durumlara uygun phrasal verb seçiniz.", 11, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("'Anahtarı çevirdi ve ışıkları ___.'", "turned up", "turned on", "turned in", "turned over", "B", "Işık açmak → turn on."),
                Q("We ___ milk; let's buy some.", "ran out", "ran out of", "ran into", "ran up", "B", "run out of + isim: bir şey bitmek."),
                Q("Phrasal verb'lerde zamir nereye gelir?", "Fiilden önce", "Edat/zarfın arasına veya sonuna", "Cümlenin başına", "Hiçbir yere", "B", "turn it off / turn off it ✗ (isim ise sona da olur)."),
                Q("The TV is too loud. Please ___ .", "turn off it", "turn it off", "it turn off", "off turn it", "B", "Zamir fiil ile edat arasına girer: turn it off.")
            ],
            [
                E("'Küçük kardeşine bakıyor.' cümlesini phrasal verb ile yazınız.", "look after.", "She looks after her little brother.", "look after = bakmak, gözetmek."),
                E("'Sütümüz bitti.' cümlesini yazınız.", "run out of.", "We have run out of milk.", "run out of + isim."),
                E("Ders çalışmak için bilgisayarı kapatıyorum cümlesini yazınız.", "Kapatmak için kullanılan phrasal verb.", "I am turning off the computer to study.", "Turn off kapatmak demektir; isimle kullanıldığında fiilin sonuna gelir.")
            ]),

        Topic("en-a2-12", "ingilizce-a2", "Suggestions, Invitations and Polite Requests",
            "Öneri, davet ve kibar istek kalıpları; kipler (can/could/would you, let's).",
            "Günlük durumlarda kibar şekilde öneri yapar, davet eder ve istersin.",
            "Phrasal Verbs in Daily Life.",
            "Öneri: Shall we...? / Let's... / Why don't we...? / How about + -ing? Yanıt: Good idea / I'd rather not. Davet: Would you like to...? / Do you want to...? Kabul: I'd love to; ret: I'd love to, but I have to... (nazik ret).\n\nKibar istek: Can you...? (samimi), Could you...? (kibar), Would you mind + -ing? (en kibar; yanıt 'Not at all'). İstek sırası: kibarlık arttıkça could/would tercih edilir. Tur dilinde: I'd like to... (I want yerine). Fiil sonrası -ing kalıpları: How about going, Would you mind opening. Naziklik, ilişkiyi korur; ret, bahane ile yumuşatılır.\n\nÖneri için How about + -ing veya Why dont we + fiil kullanılır: How about going to the cinema? Davet için Would you like to... kalıbı, kibar istek için Could you please... veya Would you mind... yapısı kullanılır. Daveti nazikçe reddetmek için Im afraid I cant... veya Thanks, but... cümleleriyle gerekçe sunulur.",
            "Örnek: Could you open the window, please?\nÖrnek: Would you like to have dinner with us? — I'd love to.\nÖrnek: How about playing football this afternoon?",
            "• How about / Would you mind'dan sonra fiil -ing alır.\n• Ret, I'd love to, but ... biçiminde yumuşatılır.\n• Öneride How about + -ing, istekte Could you please, nazik reddette Im afraid I cant kullan.",
            "• I want ile doğrudan istek (kaba olabilir).",
            "Duruma uygun öneri ve isteği yazınız.", 12, 20,
            ["ogm-materyal", "mebi", "khan-tr", "ms-learn-csharp", "w3schools"],
            [
                Q("How about ___ to the cinema?", "go", "going", "to go", "went", "B", "about edatı olduğundan fiil -ing alır."),
                Q("En kibar istek kalıbı hangisidir?", "Give me", "Do this", "Would you mind opening the door?", "You must", "C", "Would you mind + -ing en kibar seçenektir."),
                Q("Daveti nazikçe reddetme hangisidir?", "No.", "I'd love to, but I'm busy.", "I don't like.", "Never.", "B", "İlgi + bahane, nazik ret kalıbıdır."),
                Q("Which is the most polite request?", "Open the window.", "Could you please open the window?", "You must open the window.", "Open the window now!", "B", "Could you please + fiil en kibar istek kalıbıdır.")
            ],
            [
                E("Arkadaşını sinemaya davet eden iki cümle yazınız.", "Would you like / Do you want.", "Would you like to go to the cinema? / Do you want to see a film?", "İlki daha kibardır."),
                E("'Pencereyi açar mısınız?'ı iki kademede yazınız.", "Can / Could.", "Can you open the window? / Could you open the window, please?", "Could + please daha kibardır."),
                E("Bir daveti nazikçe reddetmek için iki cümle yazınız.", "Reddetme ve gerekçe sunma.", "Thanks, but I am afraid I cant come tonight.", "Nazik reddetme Im afraid I cant... veya Thanks, but... kalıbıyla gerekçe eklenerek yapılır.")
            ]),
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
