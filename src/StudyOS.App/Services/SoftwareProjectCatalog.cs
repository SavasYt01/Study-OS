using System.Text.RegularExpressions;

namespace StudyOS.App.Services;

/// <summary>Adım doğrulamasında kullanılan tek bir kontrol kuralı.</summary>
public sealed record ProjectStepCheck(string Description, string Pattern);

/// <summary>
/// Proje laboratuvarı adımı: öğrenciye verilen görev, başlangıç kodu,
/// doğrulama kontrolleri ve örnek çözüm. Kontroller C# kaynak kodu üzerinde
/// desen araması yapar; kodun derlenip çalıştırılmadığını İLERLEMEDE belirtir.
/// </summary>
public sealed record ProjectStepDefinition(
    string Key,
    string Title,
    string Description,
    string Hint,
    string StarterCode,
    IReadOnlyList<ProjectStepCheck> Checks,
    string SolutionExample,
    string ConceptNote);

/// <summary>Proje laboratuvarı projesi: seviye, özet, kazandırduğu kavramlar ve adımlar.</summary>
public sealed record SoftwareProjectDefinition(
    string Key,
    string Title,
    string Level,
    string Summary,
    string Concepts,
    IReadOnlyList<ProjectStepDefinition> Steps);

/// <summary>
/// Faz 7 — Yazılım Akademisi proje kataloğu. Tüm projeler Study OS'ye özgü
/// Türkçe içeriktir; dış kaynaktan kopyalanmış kod barındırmaz.
/// </summary>
public static class SoftwareProjectCatalog
{
    public static readonly IReadOnlyList<SoftwareProjectDefinition> All =
    [
        // ── BAŞLANGIÇ ──────────────────────────────────────────────────────
        new("hesap-makinesi", "Hesap Makinesi", "Başlangıç",
            "Kullanıcıdan iki sayı alıp dört işlem yapan, bölmede sıfır kontrolü olan bir konsol hesap makinesi.",
            "Metot tanımlama, switch ifadesi, if/else, try/catch, while döngüsü",
            [
                Step("hm-1", "Toplama metodu",
                    "İki double parametre alan ve toplamını döndüren bir metot yaz. Metot adı Topla olsun.",
                    "static double Topla(double a, double b) biçiminde bir metot tanımla; sonucu return ile döndür.",
                    """
                    class Program
                    {
                        static void Main()
                        {
                            // TODO: Topla metodunu burada çağır ve sonucu yazdır.
                        }
                    }
                    """,
                    [
                        new("Metot tanımı: static + dönüş tipi + isim", @"static\s+\w+\s+Topla\s*\("),
                        new("Sonuç return ile döndürülüyor", @"\breturn\b"),
                        new("double parametre kullanılıyor", @"double\s+\w+\s*,\s*double\s+\w+")
                    ],
                    """
                    static double Topla(double a, double b)
                    {
                        return a + b;
                    }
                    """,
                    "Metotlar tekrar kullanılabilir kod bloklarıdır; hesaplama mantığını Main'den ayırmak kodu okunur kılar."),
                Step("hm-2", "Bölme ve sıfır kontrolü",
                    "Bol adında bir metot yaz: bölen sıfırsa 0 döndür ve uyarı ver, değilse bölme yap.",
                    "if (b == 0) kontrolünü bölmeden önce yap.",
                    """
                    static double Bol(double a, double b)
                    {
                        // TODO: bölen 0 ise güvenli davran; değilse a / b döndür.
                        return 0;
                    }
                    """,
                    [
                        new("Sıfır kontrolü yapılıyor", @"if\s*\(\s*\w+\s*==\s*0"),
                        new("Bölme operatörü kullanılıyor", @"\w\s*/\s*\w"),
                        new("Metot bir değer döndürüyor", @"\breturn\b")
                    ],
                    """
                    static double Bol(double a, double b)
                    {
                        if (b == 0)
                        {
                            Console.WriteLine("Sıfıra bölme yapılamaz!");
                            return 0;
                        }
                        return a / b;
                    }
                    """,
                    "Sıfıra bölme çalışma zamanı hatasına yol açar; profesyonel kod her zaman girdiyi kontrol eder."),
                Step("hm-3", "Ana menü döngüsü",
                    "Main içinde kullanıcı 'çık' yazana kadar işlem soran bir while döngüsü kur; işlem seçimini switch ile yap.",
                    "while (true) döngüsü içinde ReadLine al; 'çık' girişinde break kullan.",
                    """
                    static void Main()
                    {
                        while (true)
                        {
                            Console.Write("İşlem (+, -, *, / veya çık): ");
                            string islem = Console.ReadLine() ?? "";
                            // TODO: 'çık' ise break; switch ile doğru işlemi çağır.
                        }
                    }
                    """,
                    [
                        new("While döngüsü kullanılıyor", @"\bwhile\b"),
                        new("Konsoldan girdi okunuyor", @"Console\.ReadLine"),
                        new("Switch ile işlem seçimi", @"\bswitch\b"),
                        new("Çıkış koşulu var", @"break|return|Environment\.Exit")
                    ],
                    """
                    switch (islem)
                    {
                        case "+": Console.WriteLine(Topla(a, b)); break;
                        case "-": Console.WriteLine(Cikar(a, b)); break;
                        case "*": Console.WriteLine(Carp(a, b)); break;
                        case "/": Console.WriteLine(Bol(a, b)); break;
                    }
                    if (islem == "çık") break;
                    """,
                    "switch, birden fazla eşit olursa seçenekini if/else zincirinden daha okunur biçimde yazar.")
            ]),
        new("sayi-tahmin", "Sayı Tahmin Oyunu", "Başlangıç",
            "Program 1-100 arası rastgele bir sayı tutar; kullanıcı doğru tahmin edene kadar ipucu alır.",
            "Random sınıfı, while döngüsü, girdi doğrulama, karşılaştırma operatörleri",
            [
                Step("st-1", "Rastgele sayı üret",
                    "1 ile 100 arasında rastgele bir tam sayı üret ve bir değişkende sakla.",
                    "new Random().Next(1, 101) ifadesi 1-100 arası değer verir.",
                    """
                    static void Main()
                    {
                        // TODO: 1-100 arası rastgele sayı üret.
                    }
                    """,
                    [
                        new("Random sınıfı kullanılıyor", @"new\s+Random"),
                        new("Next ile sayı üretiliyor", @"\.Next\s*\("),
                        new("Aralık 1-100 (101 üst sınır)", @"Next\s*\(\s*1\s*,\s*101\s*\)")
                    ],
                    """
                    Random rastgele = new Random();
                    int tutulan = rastgele.Next(1, 101);
                    """,
                    "Random.Next(min, max) içinde max değerin kendisi asla üretilmez; bu yüzden 101 yazılır."),
                Step("st-2", "Tahmin döngüsü",
                    "Kullanıcıdan tahmin al; girdi sayı değilse uyar ver ve tekrar sor. Doğru tahminde döngüden çık.",
                    "int.TryParse ile girdiyi doğrula; doğru tahminde break.",
                    """
                    while (true)
                    {
                        Console.Write("Tahminin: ");
                        string giris = Console.ReadLine() ?? "";
                        // TODO: TryParse ile doğrula; tutulan == tahmin ise çık.
                    }
                    """,
                    [
                        new("Girdi TryParse ile doğrulanıyor", @"int\.TryParse"),
                        new("Döngü içinde okuma yapılıyor", @"Console\.ReadLine"),
                        new("Eşitlik karşılaştırması var", @"=="),
                        new("Doğru tahminde çıkış var", @"break")
                    ],
                    """
                    if (!int.TryParse(giris, out int tahmin))
                    {
                        Console.WriteLine("Lütfen bir sayı yaz.");
                        continue;
                    }
                    if (tahmin == tutulan) break;
                    """,
                    "int.TryParse hem dönüşümü hem hata durumunu tek çağrıda güvenle yönetir; try/catch'e gerek kalmaz."),
                Step("st-3", "İpucu mantığı",
                    "Tahmin tutulandan küçükse 'Daha büyük', büyükse 'Daha küçük' yaz.",
                    "İki ayrı if veya if/else kullan; karşılaştırma operatörleri < ve > .",
                    """
                    // TODO: tahmin < tutulan ise ipucu ver; değilse diğer ipucu.
                    """,
                    [
                        new("Küçüktür karşılaştırması", @"<"),
                        new("Büyüktür karşılaştırması", @">"),
                        new("Konsola ipucu yazılıyor", @"Console\.WriteLine")
                    ],
                    """
                    if (tahmin < tutulan)
                        Console.WriteLine("Daha büyük bir sayı dene.");
                    else
                        Console.WriteLine("Daha küçük bir sayı dene.");
                    """,
                    "Bu yapı basit ikili arama mantığının temelidir: her ipucu aralığı yarıya indirir.")
            ]),

        // ── ORTA ───────────────────────────────────────────────────────────
        new("not-defteri", "Not Defteri", "Orta",
            "Not ekleyen, listeleyen ve başlığa göre arama yapan bir konsol not defteri.",
            "Sınıf tanımlama, koleksiyonlar, LINQ/Contains ile arama, metot düzeni",
            [
                Step("nd-1", "Not sınıfı",
                    "Baslik ve Icerik özellikleri olan bir Not sınıfı tanımla.",
                    "class Not { public string Baslik; public string Icerik; }",
                    """
                    // TODO: Not sınıfını tanımla.
                    """,
                    [
                        new("Sınıf tanımı var", @"class\s+Not\b"),
                        new("Baslik üyesi tanımlı", @"Baslik"),
                        new("Icerik üyesi tanımlı", @"Icerik")
                    ],
                    """
                    class Not
                    {
                        public string Baslik { get; set; } = "";
                        public string Icerik { get; set; } = "";
                    }
                    """,
                    "Sınıflar, ilgili veriyi tek bir nesnede toplar; özellikler (property) kontrollü erişim sağlar."),
                Step("nd-2", "Not listesi",
                    "List<Not> türünde bir liste oluştur; Main'den eklenen notları bu listede tut.",
                    "List<Not> defter = new(); biçiminde tanımla, Add ile ekle.",
                    """
                    // TODO: List<Not> oluştur ve en az bir not ekle.
                    """,
                    [
                        new("List<Not> koleksiyonu", @"List\s*<\s*Not\s*>"),
                        new("Listeye ekleme yapılıyor", @"\.Add\s*\("),
                        new("new ile örnek oluşturuluyor", @"new\s+Not\s*\(")
                    ],
                    """
                    List<Not> defter = new List<Not>();
                    defter.Add(new Not { Baslik = "Alışveriş", Icerik = "Süt, ekmek" });
                    """,
                    "List<T>, boyutu otomatik büyüyen generic koleksiyondur; dizilerden farkı esnekliğidir."),
                Step("nd-3", "Arama metodu",
                    "Verilen anahtar kelimeyi başlıkta arayan Bir metot yaz; büyük/küçük harf farkını yok say.",
                    "ToLower + Contains kombinasyonu aramayı duyarsız yapar.",
                    """
                    static List<Not> Ara(List<Not> defter, string anahtar)
                    {
                        // TODO: başlığında anahtar geçen notları döndür.
                        return new List<Not>();
                    }
                    """,
                    [
                        new("Arama metodu tanımlı", @"static\s+[\w<>]+\s+Ara\s*\("),
                        new("Büyük/küçük harf duyarsızlaştırma", @"ToLower|ToUpper|IndexOf\s*\("),
                        new("İçerme kontrolü yapılıyor", @"Contains|StartsWith")
                    ],
                    """
                    static List<Not> Ara(List<Not> defter, string anahtar)
                    {
                        string kucuk = anahtar.ToLower();
                        return defter.Where(n => n.Baslik.ToLower().Contains(kucuk)).ToList();
                    }
                    """,
                    "Kullanıcı girdisinde harf büyüklüğü öngörülemez; arama her zaman normalleştirme yapmalıdır.")
            ]),
        new("kelime-egzersizi", "Kelime Ezberleme Oyunu", "Orta",
            "İngilizce-Türkçe kelime çiftlerini soran, skor tutan bir konsol alıştırma programı.",
            "Dictionary<K,V>, foreach, sayaç/toplama, koşullu geri bildirim",
            [
                Step("ke-1", "Kelime sözlüğü",
                    "En az 3 kelime çifti içeren bir Dictionary<string, string> oluştur (İngilizce → Türkçe).",
                    "Dictionary<string, string> sozluk = new() { [\"apple\"] = \"elma\", ... };",
                    """
                    // TODO: Dictionary ile 3 kelime çifti tanımla.
                    """,
                    [
                        new("Dictionary tanımı", @"Dictionary\s*<\s*string\s*,\s*string\s*>"),
                        new("Anahtar-değer ekleme", @"\[?\s*""\w+""\s*\]?\s*=|\.Add\s*\("),
                        new("En az üç çift", @"(""[\wçğıöşüÇĞİÖŞÜ]+""\s*(\]|=).*){3,}")
                    ],
                    """
                    var sozluk = new Dictionary<string, string>
                    {
                        ["apple"] = "elma",
                        ["book"] = "kitap",
                        ["water"] = "su"
                    };
                    """,
                    "Dictionary, anahtardan değere O(1) erişim sağlar; kelime oyunlarının doğal veri yapısıdır."),
                Step("ke-2", "Soru döngüsü",
                    "foreach ile bütün kelimeleri sor; kullanıcıdan cevap al.",
                    "foreach (var pair in sozluk) ile dolaş; pair.Key İngilizce, pair.Value Türkçe.",
                    """
                    // TODO: foreach ile tüm kelimeleri sor.
                    """,
                    [
                        new("foreach döngüsü", @"\bforeach\s*\("),
                        new("Konsol sorusu", @"Console\.Write"),
                        new("Cevap okunuyor", @"Console\.ReadLine")
                    ],
                    """
                    foreach (var pair in sozluk)
                    {
                        Console.Write(pair.Key + " nedir? ");
                        string cevap = Console.ReadLine() ?? "";
                    }
                    """,
                    "foreach, koleksiyonun tüm elemanlarını sırayla gezmek için en okunaklı yapıdır."),
                Step("ke-3", "Skor ve geri bildirim",
                    "Doğru cevapları say; sonunda 'X / N doğru' şeklinde skor yaz.",
                    "int dogru = 0; sayaçla başla; her doğru cevapta dogru++.",
                    """
                    // TODO: skoru say ve sonunda yazdır.
                    """,
                    [
                        new("Skor değişkeni", @"int\s+\w*(dogru|skor|score|puan)\w*\s*=\s*0"),
                        new("Artırma işlemi", @"\+\+|\+="),
                        new("Skor yazdırılıyor", @"Console\.WriteLine")
                    ],
                    """
                    int dogru = 0;
                    // ... döngü içinde:
                    if (cevap.Trim().ToLower() == pair.Value.ToLower()) { dogru++; Console.WriteLine("Doğru!"); }
                    // ... döngü sonunda:
                    Console.WriteLine($"{dogru} / {sozluk.Count} doğru");
                    """,
                    "Sayaç deseni (toplama kimliği) her quiz uygulamasının temelidir; sonucu kullanıcıya göstermek geri bildirim sağlar.")
            ])
    ];

    private static ProjectStepDefinition Step(
        string key, string title, string description, string hint,
        string starterCode, IReadOnlyList<ProjectStepCheck> checks,
        string solutionExample, string conceptNote)
        => new(key, title, description, hint, starterCode, checks, solutionExample, conceptNote);

    public static SoftwareProjectDefinition? Find(string key) =>
        All.FirstOrDefault(p => string.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase));
}
