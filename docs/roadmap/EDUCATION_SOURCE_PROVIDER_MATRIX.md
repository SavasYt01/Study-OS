# P22 — Eğitim Kaynak Sağlayıcı Matrisleri

**Kapsam:** P22-02 resmî API/open license sağlayıcıları + P22-03/04/05 katalog tohumları.
**Doğrulama notu:** Microsoft Learn Platform API'sinin Microsoft Entra kimliği gerektirdiği ve eski açık Catalog API'sinin emekliye ayrıldığı; freeCodeCamp Curriculum GraphQL API'sinin (endpoint + şema) ve YazBel deposunun (yazbel/python, CC BY-NC-SA 3.0) varlığı web aramasıyla doğrulandı. Diğer siteler tekil web aramalarıyla doğrulanıp link-only olarak eklendi; doğrulanamayan adaylar aşağıda "etkin değil" listesinde tutuldu.

## Etkin sağlayıcılar (kod)

| Kaynak | API | Metadata | Dosya | İçerik saklama | Lisans | Study OS yöntemi |
| --- | --- | --- | --- | --- | --- | --- |
| freeCodeCamp | Curriculum GraphQL (`curriculum-db.freecodecamp.org`, alfa; /graphql fallback) | Evet — süper blok/bölüm metaverisi | Hayır | Hayır | CC BY-NC-SA 4.0 (yalnızca metadata) | `freecodecamp-curriculum` provider: MetadataOnly + LinkOnly; `ImportAsync` her zaman false |
| Microsoft Learn | Platform API = Microsoft Entra gerekli; anonim metadata entegrasyonu yok | Resmî bağlantılar (3 kayıt) | Hayır | Hayır | Microsoft Learn kullanım koşulları | `microsoft-learn` link provider: LinkOnly + MetadataOnly |
| YazBel | GitHub deposu doğrulandı | Depo bağlantısı | Hayır | Hayır (CC BY-NC-SA ile yeniden dağıtım yok) | CC BY-NC-SA 3.0 | `yazbel` link provider: yalnızca LinkOnly |
| YouTube | Mevcut YouTube Data API entegrasyonu (ayarlardan API anahtarı) | Mevcut | Hayır | Hayır (video indirme yok) | YouTube koşulları | Mevcut servis korunuyor; P22 kapsamında yeni scraper yok |
| Open Library | Mevcut `OpenLibraryService` | Mevcut | Hayır | Hayır | Open Library koşulları | Mevcut servis korunuyor; ders notu API'si gibi gösterilmez |

## Katalogda etkin link-only kaynaklar (P22-03/04/05 tohumları)

| Kaynak | Alan | Becerı/konu etiketi | Erişim | Study OS yöntemi |
| --- | --- | --- | --- | --- |
| MEBİ, OGM Materyal, OGM YKS | Lise/TYT/AYT | — | FreeWithAccount | Mevcut; yalnızca resmî bağlantı |
| EBA | Lise/TYT/AYT | — | FreeWithAccount | Yeni; `tyt-mat-01` konusuna bağlı |
| MEB Açık Öğretim | Lise | — | Free | Yeni; yalnızca resmî bağlantı |
| BTK Akademi | Yazılım + İngilizce | C# / Python | Free | Yeni; resmî kamu platformu |
| Turkcell Geleceği Yazanlar | Yazılım | C# / Python | Free | Yeni |
| Patika.dev | Yazılım | — | Freemium | Yeni |
| DataCamp | Yazılım | Python | Freemium | Yeni |
| SoloLearn | Yazılım | C# / Python | Freemium | Yeni |
| YazBel | Yazılım | Python | Free | Yeni; CC BY-NC-SA → yalnızca bağlantı |
| freeCodeCamp | Yazılım | Programlama | Free | Yeni metadata; lisans notu güncellendi |
| Microsoft Learn C# (2 kayıt) | Yazılım | C# / .NET | Free | Mevcut |
| British Council, Cambridge | İngilizce | — | Free | Mevcut |
| BBC Learning English | İngilizce | Listening / Pronunciation | Free | **URL düzeltildi** (`bbc.co.uk/learningenglish`); `en-a1-01` konusuna bağlı |
| VOA Learning English | İngilizce | Listening / Reading (A1) | Free | Yeni; `en-a1-01` konusuna bağlı |
| Test-English | İngilizce | Grammar / Vocabulary (A1) | Free | Yeni; `en-a1-01` konusuna bağlı |
| Duolingo, Busuu | İngilizce | Speaking / Writing, Speaking / Listening (A1) | Freemium | Yeni |
| Quizlet, Wordwall | İngilizce | Vocabulary, Vocabulary / Grammar | Freemium | Yeni |
| Loecsen | İngilizce | Vocabulary / Pronunciation (A1) | Freemium | Yeni |
| Anki | Kişisel kart sistemi | Vocabulary | Free | Yeni; AnkiConnect henüz yok, başka sitelerin kartlarını çekmez |
| Bikifi | Lise/TYT/AYT | — | Free | Yeni; `tyt-mat-01` konusuna bağlı (web aramasıyla doğrulandı) |
| Alonot | Lise/TYT/AYT | — | Unknown | Yeni; `tyt-mat-01` konusuna bağlı (doğrulandı; ücretlendirme kontrol edilmeli) |
| Sorubak | Lise/TYT/AYT | — | Unknown | Yeni; tekil dosya hakları değerlendirilmeden içerik alınmaz |
| Tonguç Akademi | Lise/TYT/AYT | — | Unknown | Yeni (doğrulandı) |
| Doping Hafıza | Lise/TYT/AYT | — | Paid | Yeni; ücretli paketler (doğrulandı) |
| Limon Ders | Lise/TYT/AYT | — | Unknown | Yeni (doğrulandı) |
| Furkan Morova | Yazılım | C# / Python | Unknown | Yeni (doğrulandı) |
| Coddy.tech | Yazılım | Python / Programlama | Free | Yeni; ücretsiz etkileşimli kurslar (doğrulandı) |
| Tolgahan.dev | Yazılım | Python / Programlama | Free | Yeni; gerçek adres ve ücretsiz kurslar doğrulandı, önceki bağlantı eşleşme hatası giderildi |
| Dersimiz İngilizce | İngilizce | Grammar / Vocabulary | Free | Yeni (doğrulandı) |
| Yaman İngilizce | İngilizce | Grammar / Vocabulary (A1–C2) | Free | Yeni (doğrulandı) |
| Temelden İngilizce | İngilizce | Grammar (A1) | Unknown | Yeni (doğrulandı; ücretlendirme kontrol edilmeli) |
| Dil Kutusu | İngilizce | Speaking | Paid | Yeni; birebir özel ders platformu (doğrulandı) |

İngilizce kaynaklar beceri bazında (`Topic` alanı: Grammar, Vocabulary, Reading, Listening, Writing, Speaking, Pronunciation) etiketlidir; A1 düzeyi kaynaklar `cefr_level = A1` olarak işaretlidir. Örnek akış: `en-a1-01` (To Be: am/is/are) → Test-English + BBC + VOA pratik bağlantıları.

## Doğrulanmayı bekleyenler — katalogda ETKİN DEĞİL

Aşağıdaki adaylar bu oturumda doğrulanamadığı için kataloğa eklenmedi (prompt kuralı: "doğrulamadan etkinleştirme"):

- **Lise:** Testkolik, OnlineDers.org, DersNotu.net, BiDersNotu.com, Lise Notlarım, Maarif PDF, Türkçenin Matematiği, DersCalisiyorum.com.tr, Matbaz.com.
- **Yazılım:** Özer Aydın, Kesit Python, TechPy, Kablosuz Kedi.
- **İngilizce:** Kirelden, GGelingo, EngLinks.

Web araması kullanılabilir olduğunda bu listedeki siteler tekil tekil doğrulanıp `LinkOnly` olarak kataloga eklenebilir; API'si olmayan siteler için sahte API/scraper yazılmaz.

## Kalan sınırlar

- OCR hâlâ yok; taranmış PDF'ler `ocr_required` kalır.
- Python için ayrı müfredat yolu (track) kataloğu henüz yok; Python kaynakları katalog filtrelerinde ve sağlayıcılarda bulunur.
- AnkiConnect yerel entegrasyonu geliştirilmedi (P22-02 opsiyonel madde).
- freeCodeCamp API'si alfa aşamasında; endpoint/şema değişirse sağlayıcı açık hata verir, sahte veri üretmez.
- Sayfa içeriği doğrulanamayan link-only kaynakların `last_verified_at` alanı boştur; doğrulama sonrası güncellenebilir.

## Sorbil Premium (2026-12-21)

| Kaynak | API | Metadata | Dosya | İçerik saklama | Lisans | Study OS yöntemi |
|---|---|---|---|---|---|---|
| Sorbil Premium | Resmî API doğrulanmadı — `Unverified` | Manuel kurs kaydı (başlık/URL/kategori) | Manuel etkinlik girdisi (süre/durum/not) | Hayır — yalnızca kullanıcı metadata'sı | Üyelik sözleşmesi kısıtlı; içerik kopyalanmaz | `SorbilCourseProvider` (LinkOnly/MetadataOnly) + manuel ilerleme; scraping/sahte API/sahte senkronizasyon yok |

Resmî API veya izinli dışa aktarma sağlanırsa `OfficialSorbilApiProvider` ayrıca eklenecek; şu an böyle bir sağlayıcı yoktur.
