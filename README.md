# Study OS

Windows için kişisel eğitim platformu: **TYT/AYT hazırlığı, ders ve konu yönetimi, soru çözümü, yanlış defteri, aralıklı tekrar (SRS), deneme analizi, AI öğretmen, İngilizce ve yazılım akademileri, PDF çalışma alanı ve izinli eğitim kaynakları ekosistemi** tek bir masaüstü uygulamasında.

> **Güncel durum (2026-12-29):** Uygulama sürümü **0.13.0** · Veritabanı şeması **v41** · **1064/1064** Release testi geçti · Release build **0 hata**; `LessonSourceService.cs:100` mevcut `CS8619` nullability uyarısı devam ediyor.

## 📋 İçindekiler

- [Nedir?](#nedir)
- [Özellikler](#özellikler)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Eğitim Kaynakları Ekosistemi (P22)](#eğitim-kaynakları-ekosistemi-p22)
- [Sorbil Premium Entegrasyonu](#-sorbil-premium-entegrasyonu)
- [AI Öğretmen](#ai-öğretmen)
- [Öğrenme Motoru](#öğrenme-motoru)
- [Mimari ve Ana Servisler](#mimari-ve-ana-servisler)
- [Veritabanı ve Migration](#veritabanı-ve-migration)
- [Yedekleme, Güvenlik ve Gizlilik](#yedekleme-güvenlik-ve-gizlilik)
- [Teknoloji Stack](#teknoloji-stack)
- [Proje Yapısı](#proje-yapısı)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Detaylı Kullanım Kılavuzu](#detaylı-kullanım-kılavuzu)
- [Testler](#testler)
- [SSS / Sorun Giderme](#sss--sorun-giderme)
- [Geliştirme](#geliştirme)
- [Dokümantasyon Haritası](#dokümantasyon-haritası)
- [Bilinen Sınırlar](#bilinen-sınırlar)
- [Yol Haritası ve Kalan İşler](#yol-haritası-ve-kalan-işler)
- [Katkı, Lisans ve İletişim](#katkı-lisans-ve-iletişim)

---

## 🎯 Nedir?

Study OS, öğrencinin tüm öğrenme süreçlerini tek bir uygulamada birleştirir:

- **Ders yönetimi** — Okul, TYT, AYT, İngilizce, yazılım dersleri; CRUD ve arşivleme
- **Konu öğrenimi** — 20 öğrenme yolu, 249 konu: adım adım anlatım, örnekler, alıştırmalar, mini testler
- **Soru çözümü** — Soru bankası, yanlış defteri (fotoğraf + hata nedeni), aralıklı tekrar
- **Deneme sınavları** — TYT/AYT simülasyonu, ders bazında doğru/yanlış/boş/net ve kırılım
- **Çalışma planlaması** — Haftalık plan blokları, öneri → uygulanabilirlik kontrolü → onay akışı, süre takibi
- **İstatistikler** — İlerleme, ustalık (kanıt tabanlı), tekrar ihtiyaçları, deneme trendi
- **AI öğretmen** — Çevrimdışı kural tabanlı, bulut (Groq/Gemini) ve harici API modları; rehberli ders oturumları ve çok turlu sohbet
- **İngilizce akademisi** — A1/A2 müfredatı, günlük ders, kelime kartları, dinleme (TTS diktation), beceri panosu, yanlış kelime SRS
- **Yazılım akademisi** — C# rotası + önkoşul katmanı, algoritma laboratuvarı, proje laboratuvarı, kod koçu, aşamalı statik/Roslyn kod denetimi
- **PDF çalışma alanı** — Render, işaretleme, yer imi, metin çıkarımı ve materyale dönüştürme
- **Eğitim kaynakları ekosistemi (P22)** — Resmî API metadata'sı, açık lisans notları, kullanıcı PDF'leri ve harici ders bağlantıları tek katalogda; içerik ancak kullanıcı onayından sonra müfredata girer
- **Sorbil Premium entegrasyonu** — Sorbil Merkezi: manuel üyelik/kurs kaydı, manuel ilerleme takibi, müfredat eşleştirme, rota bazlı kaynak modu, plana ekleme ve birleşik özet; resmî API senkronizasyonu henüz yok

---

## ✨ Özellikler

### Modüller

| Modül | Açıklama |
|---|---|
| **Genel Bakış** | Bugünkü görevler, çalışma süresi, veriye dayalı öneriler |
| **Çalışma Planım** | Haftalık gün blokları, saat/öncelik, planlanan/gerçekleşen süre, sayaçlı çalışma oturumları |
| **Dersler ve Konular** | 5 alan (TYT/AYT/Okul/İngilizce/Yazılım), CRUD, arşivleme |
| **İçerik Merkezi** | Özgün konu içerikleri: giriş → kavram → anlatım → örnek → sık hatalar → uygulama → mini test → sonuç → durum → tekrar |
| **TYT/AYT Akademi** | TYT Matematik, Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya, Felsefe ve Din Kültürü; AYT Matematik, Fizik, Kimya, Biyoloji ve Edebiyat rotaları; önkoşul ve placement (ölçme-first) akışı |
| **Soru Merkezi** | Soru CRUD, A/B/C/D, deneme kayıtları |
| **Yanlış Defteri** | Fotoğraf ekleme, hata nedeni, tür/konu gruplu analiz, aralıklı tekrar |
| **Denemeler** | Ders bazında net/trend ve kırılım |
| **Gelişim Analizi** | İlerleme, ustalık, tekrar, deneme trendi, 7 gün karşılaştırmalı içgörü |
| **AI Öğretmen** | 3 mod: çevrimdışı kural tabanlı, bulut (Groq/Gemini), harici API; rehberli ders, çok turlu sohbet, bağlam ve hafıza |
| **İngilizce** | A1 (18 konu) + A2 (12 konu) müfredatı, günlük ders çapası, kelime kartları, düzensiz fiiller, okuma, TTS dinleme, yazma kontrolü, diyalog, beceri panosu, yanlış kelime tekrarı |
| **Yazılım Öğrenimi** | C# başlangıç rotası + önkoşul, algoritma laboratuvarı, proje laboratuvarı, kod koçu (ipucu/açıklama/inceleme), aşamalı kod denetimi (statik → Roslyn sözdizimi → Roslyn derleme denetimi; **kod çalıştırılmaz**) |
| **PDF Çalışma** | Windows/PdfPig render, işaretleme, yer imi, metin çıkarımı, sayfalı materyal üretimi |
| **Materyalden Çalışma** | TXT/MD/PDF → özet/kart/mini test taslağı; kullanıcı onayıyla müfredata |
| **Kaynak Ekosistemi (P22)** | Ortak provider sözleşmesi, lisans/hash/izin izi, PDF sayfa citation'ları, AI taslağı ve kullanıcı onayı, resmî bağlantı katalogları |
| **Sorbil Merkezi** | Sorbil Premium üyelik metadata'sı, manuel kurs katalogu, manuel çalışma etkinlikleri, kullanıcı onaylı müfredat eşleştirmeleri, rota bazlı kaynak modu, plana ekleme, harici/yerel süre özeti |
| **Alışkanlıklar / Hatırlatıcılar / Odak Odası** | Günlük-haftalık alışkanlıklar, seri takibi, tek seferlik/günlük/haftalık hatırlatıcılar, odak seviyeleri |
| **Akademik Koç / YKS** | "Şimdi ne çalışmalıyım?" önerileri; YKS hedefleri, geri sayım, net trendi |

### Teknik Özellikler

- **SQLite veritabanı** — Yerel, WAL modu, foreign key
- **Sürüm yönetimi** — Eklemeli migration (v1 → **v41**), veri silen migration yok
- **Yedekleme** — Başlangıçta ve uygulama açıkken günlük otomatik tam ZIP yedek (son 7 otomatik yedek); manuel `VACUUM INTO` + ZIP paket + SHA-256 manifest; restore'da koruyucu yedek ve otomatik geri alma
- **Testler** — **1064 xUnit testi**, izole `TempDatabase`, gerçek ağ çağrısı yapan birim testi yok
- **MVVM** — CommunityToolkit.Mvvm (`[ObservableProperty]`, `[RelayCommand]`)
- **WPF** — .NET 10, koyu tema, virtualization ve tasarım tokenları

---

## 🖼️ Ekran Görüntüleri

| Görünüm | Açıklama |
|---|---|
| [01 — İlk çalıştır](docs/images/01-first-run.png) | Uygulamanın ilk açılışı |
| [02 — Dashboard](docs/images/02-dashboard.png) | Genel bakış: bugünkü görevler ve öneriler |
| [03 — Öğrenme](docs/images/03-learning.png) | Ders/konu öğrenme akışı |
| [04 — Denemeler](docs/images/04-exams.png) | Deneme sınavları |
| [05 — Analiz](docs/images/05-analytics.png) | Gelişim analizi |
| [06 — AI Öğretmen](docs/images/06-ai-tutor.png) | AI öğretmen sohbeti |
| [07 — Planlayıcı](docs/images/07-planner.png) | Haftalık çalışma planı |
| [08 — Sorular](docs/images/08-questions.png) | Soru merkezi |
| [09 — Ayarlar](docs/images/09-settings.png) | Ayarlar (AI sağlayıcı, API anahtarları) |
| [10 — İçerik Merkezi](docs/images/10-icerik-merkezi.png) | Özgün içerik merkezi |
| [11 — Kaynak Katalogu](docs/images/11-kaynak-katalogu.png) | P22 kaynak kataloğu |
| [12–14 — İçerik Merkezi v5 / Tekrar](docs/images/12-icerik-merkezi-v5.png) · [13](docs/images/13-tekrar-listesi-v5.png) · [14](docs/images/14-tekrar-cozuldu-v5.png) | İçerik ve tekrar akışları |
| [15 — Onboarding](docs/images/15-onboarding-tamamlandi.png) | Onboarding tamamlandı |
| [16–17 — Ders Yönetimi / Konu Seçimi](docs/images/16-ders-yonetimi.png) · [17](docs/images/17-konu-secimi.png) | Ders ve konu yönetimi |
| [18–21 — v6](docs/images/18-v6-baslangic.png) · [19](docs/images/19-v6-derslerim.png) · [20](docs/images/20-v6-konu-secimi.png) · [21](docs/images/21-v6-tekrar-secenekleri.png) | v6 arayüzü: başlangıç, derslerim, konu seçimi, tekrar seçenekleri |

---

## 🌐 Eğitim Kaynakları Ekosistemi (P22)

Amaç: 40–50 siteyi kırılgan scraper'larla taramak yerine **resmî API metadata'sı, açık lisanslı içerik, kullanıcının kendi dosyaları ve harici ders bağlantılarını** tek bir izinli ekosistemde birleştirmek.

### Temel ilkeler

- Bir site = otomatik scraper değildir; API = yeniden yayımlama izni değildir.
- Doğrulanmamış API varmış gibi kullanılmaz; sahte import fonksiyonu üretilmez.
- Lisans bilgisi bilinmeyen kaynağın içeriği **fail-closed** politikayla işlenmez (`Unknown` → saklama/yeniden dağıtım izni verilmez).
- Onaylanmamış içerik aktif müfredatı ve AI öğretmen bağlamını değiştirmez.
- PDF/web/API yanıtı güvenilmez veri sayılır; prompt-injection heuristiği ve kullanıcı onayı zorunludur.

### Yetenek (capability) modeli

| Capability | Anlamı |
|---|---|
| `MetadataOnly` | Başlık, konu, açıklama ve bağlantı metadata'sı |
| `OpenLicensedContent` | Lisans koşullarıyla kullanılabilen içerik |
| `UserFileImport` | Kullanıcının seçtiği ve kullanım hakkı bulunan dosya |
| `OfficialEmbed` | Resmî video/oynatıcı/iframe |
| `LinkOnly` | Yalnızca kaynak sayfasını açma |
| `PermissionRequired` | İleri içerik kullanımı için izin gerekli |

### Sağlayıcılar

| Provider ID | Kaynak | Yöntem |
|---|---|---|
| `local-education-catalog` | Study OS özgün katalogu + doğrulanmış harici kaynaklar (41 kayıt) | LinkOnly + MetadataOnly |
| `freecodecamp-curriculum` | freeCodeCamp Curriculum GraphQL API'si (alfa; endpoint/şema doğrulandı) | Yalnızca süper blok/bölüm metaverisi + resmî bağlantı; içerik indirme yok |
| `microsoft-learn` | Microsoft Learn .NET/C# belgeleri ve öğrenme yolları | Yalnızca resmî bağlantılar (Catalog API Microsoft Entra kimliği gerektirir; anonim metadata entegrasyonu yok) |
| `yazbel` | YazBel Türkçe Python belgelendirmesi (GitHub `yazbel/python`) | Yalnızca depo bağlantısı — **CC BY-NC-SA 3.0** nedeniyle yeniden dağıtım yok |

Provider registry'sinde bir sağlayıcının hatası diğerlerini etkilemez; health durumu SQLite'da (`source_provider_health`) tutulur.

### Kaynak → Taslak → Onay → Eğitim akışı

```text
PDF / TXT / MD / metin / metadata / resmî bağlantı
  -> kaynak metadata + lisans/izin izi (SHA-256, sayfa hash'leri)
  -> sayfa bazlı çıkarım + güvenlik taraması (prompt-injection)
  -> deterministic veya açık onaylı AI taslağı (citation/JSON doğrulaması)
  -> pending material_drafts + material_source_pages + material_citations
  -> kullanıcı önizleme / düzenleme / onay / red
  -> append-only content_topic_notes + AI öğretmen bağlamı + öğrenme kaydı
```

- **PDF:** sayfa numaraları ve kaynak izleri korunur; taranmış PDF'ler `ocr_required` olarak dürüstçe bildirilir (**OCR henüz yok**).
- **AI taslağı:** harici sağlayıcıya metin gönderimi için ayrıca kullanıcı onayı gerekir; answer key doğrulanmamış olarak etiketlenir.
- **Onay:** yalnızca onaylanan içerik konu notuna ve AI öğretmen bağlamına girer; reddedilen taslak iz bırakır ama müfredata girmez.

### Katalog ve eşleştirme

- **41 kaynak kaydı:** MEBİ, OGM Materyal, EBA, MEB Açık Öğretim, BTK Akademi, Turkcell Geleceği Yazanlar, Patika.dev, DataCamp, SoloLearn, W3Schools, freeCodeCamp, Microsoft Learn, YazBel, British Council, Cambridge, BBC Learning English, VOA, Test-English, Duolingo, Busuu, Quizlet, Wordwall, Anki, Loecsen, Bikifi, Alonot, Sorubak, Tonguç Akademi, Doping Hafıza, Limon Ders ve daha fazlası.
- **İngilizce kaynaklar beceri bazında etiketlidir** (Grammar, Vocabulary, Reading, Listening, Writing, Speaking, Pronunciation) ve A1 seviye kaynaklar ayrı işaretlidir.
- **Örnek eşleştirmeler:** `tyt-mat-01` (sayı kümeleri/rasyonel sayılar) → OGM Materyal, MEBİ, EBA, Bikifi, Alonot; `en-a1-01` (To Be: am/is/are) → British Council, Cambridge, Test-English, BBC, VOA.
- Doğrulanamayan siteler kataloğa **eklenmez**; detaylar: [EDUCATION_SOURCE_PROVIDER_MATRIX.md](docs/roadmap/EDUCATION_SOURCE_PROVIDER_MATRIX.md).

---

## 🤝 Sorbil Premium Entegrasyonu

Study OS, Sorbil Premium (yıllık) üyeliğini **harici ana eğitim kaynağı** olarak yönetir; öğrenme merkezi ve ilerleme kayıt sistemi Study OS'ta kalır.

- **Sorbil Merkezi** — manuel üyelik metadata'sı (paket/tarihler; otomatik doğrulanmadıysa `Doğrulanmadı` gösterilir), dört kategori (Yabancı Dil, Yazılım, Kişisel Gelişim, Kurumsal), manuel kurs katalogu, **Sorbil'de Aç** bağlantısı, manuel çalışma etkinlikleri ve rota modu seçimi.
- **Manuel ilerleme takibi** — kurs/ünite, tarih (geçmiş tarih seçilebilir), süre (dakika), durum, not; `external_learning_events` tablosunda `data_origin=manual` ile saklanır. Her form gönderimine benzersiz olay kimliği verilir: aynı gönderimin tekrarı mükerrer kaydetmez; aynı gün iki ayrı çalışma ayrı saklanır.
- **Müfredat eşleştirme** — harici kurs ↔ iç konu eşlemesi kullanıcı onayıyla; konu müfredat seçim listesinden seçilir (elle anahtar yok), servis konu varlığını doğrular; `primary`/`supplementary`/`reference` türleri. Onaylı eşleştirmeler AI öğretmen bağlamına ve plan blok başlığına yansır.
- **Harici ilerleme ≠ yerel ustalık** — Sorbil'de %100 tamamlanma Study OS konu durumunu otomatik `learned` yapmaz; yerel ustalık kendi soru/alıştırma sistemiyle hesaplanmaya devam eder.
- **URL güvenliği** — Kurs bağlantılarında yalnızca `https` + `sorbil.org` alan adı kabul edilir; harici/taklit alan adları reddedilir ve açılırsa Sorbil ana sayfası açılır. Provider `IsOfficial` etiketi alan adından türetilir.
- **Rota bazlı kaynak modu** — `route-mode:{trackKey}`; dört modun anlamı:

  | Mod | Davranış |
  |---|---|
  | `StudyOSPrimary` | Yerel ders sistemi etkin (varsayılan) |
  | `SorbilPrimary` | Sorbil ana kaynak; guard'lı rotada yerel günlük ders pasif, harici etkinlikler manuel izlenir |
  | `Hybrid` | Yerel ders + Sorbil birlikte; yerel günlük ders üretimi durmaz |
  | `Disabled` | Rota devre dışı/duraklatıldı; guard'lı rotada yerel günlük ders durur, tüm veriler korunur |

  Guard şu an yalnızca İngilizce A1 günlük derste aktiftir; diğer rotalar Sorbil Merkezi'nde "yalnızca tercih kaydı" olarak etiketlenir. `Disabled` ile `SorbilPrimary` aynı davranış değildir. Ayarlar geri alınabilirdir; veriler silinmez.
- **Dashboard ve Analytics** — Harici (manuel) süre, yerel toplam süre ve birleşik süre ayrı ayrı gösterilir; harici etkinlikler yerel ustalık/başarı hesaplamalarına karışmaz.
- **Planlama ve AI** — Sorbil kursları çalışma planına gerçek haftanın günü bloğuna eklenebilir; AI öğretmen son harici etkinlik metadata'sını, kayıtlı öğrenci hafıza notlarını (güvenilmez veri olarak etiketli) ve onaylı kurs↔konu eşleştirmelerini bağlamına alabilir.
- **Gerçek senkronizasyon YOK** — Sorbil'in resmî API'si/resmî dışa aktarma formatı doğrulanmadı; scraping, oturum/çerez/token/parola saklama ve sahte API yoktur. Resmî izin/API gelirse ayrıca eklenecek.
- **Korunan modüller** — TYT/AYT akademisi kesinlikle korunur; İngilizce SRS, yazılım laboratuvarı/kod koçu, planlama, analytics ve öğrenme geçmişi korunur.

Detay: [SORBIL_INTEGRATION_AUDIT.md](docs/audits/SORBIL_INTEGRATION_AUDIT.md) · [SORBIL_INTEGRATION_ROADMAP.md](docs/roadmap/SORBIL_INTEGRATION_ROADMAP.md) · [SORBIL_DATA_POLICY.md](docs/roadmap/SORBIL_DATA_POLICY.md) · [SORBIL_COURSE_MAPPING.md](docs/roadmap/SORBIL_COURSE_MAPPING.md)

---

## 🤖 AI Öğretmen

Üç çalışma modu:

1. **Çevrimdışı kural tabanlı / deterministik Billy** — her zaman çalışır; konu anlatımı, çözümlü örnek, mini sınav ve aktif oturumda cevap değerlendirmesi üretir; `[Çevrimdışı kural tabanlı]` etiketiyle sunulur, LLM değildir.
2. **Bulut (Groq / Gemini)** — DPAPI ile şifreli API anahtarı; çok turlu sohbet ve ders zenginleştirme. Model, isteğin en başında `%APPDATA%\StudyOS\skill.md` öğretmen beceri dosyasını okur (yoksa gömülü varsayılanla oluşturulur; dosyayı düzenlemen yeterlidir).
3. **Harici OpenAI uyumlu API** — DPAPI ile şifreli anahtar; açık kullanıcı onayı ve ücret/kota gerçeği.

Dürüstlük kuralları:

- Quiz/doğruluk ve mastery kararları **asla modele verilmez**; deterministik değerlendirme kullanılır.
- LLM kullanılamadığında `FallbackReason` görünür; sahte AI yanıtı üretilmez.
- Kod koçu çözümü baştan yazmaz; aşamalı açılır (ipucu → açıklama → inceleme).
- Harici AI'ya kaynak metni göndermeden önce açık onay alınır; citation doğrulanır.

---

## 🧠 Öğrenme Motoru

- **Birleşik etkinlik akışı** — `learning_activities` (v26): quiz, ders, ustalık, İngilizce beceri, yazılım ve AI etkileşimleri tek akışa yazılır.
- **v40 ders adımı içerikleri** — `topic_step_contents` ile onaylı `tyt-mat-01` örneğinin 10 adımı ayrı metinlerle saklanır; diğer konularda mevcut/legacy içerik kullanılır ve kullanıcı metinleri ezilmez.
- **v41 soru metadata'sı** — Onaylanan `tyt-mat-01` dört sorusunda zorluk ve A–D şık açıklamaları `question_details` yan tablosunda tutulur; diğer konularda bilinmeyen zorluk `Belirtilmedi` gösterilir ve genel açıklama fallback'i korunur.
- **SRS (aralıklı tekrar)** — `ReviewSchedulingService` `[1,3,7,14,30]` kuralı; yanlış defteri ve kelime kartları kuyrukları.
- **Kanıt tabanlı mastery** — `mastery_evidence`, 14 gün pencere, 21 gün regresyon; yetersiz veride kesin hüküm verilmez.
- **Önkoşul ve placement** — TYT/AYT 2.0 (v34): önkoşul metninden kural üretme, ölçme-first rota başlangıcı, adım adım çözüm koçu.
- **Plan uygulanabilirliği** — çakışma/45 dk tek blok/gün kapasitesi kontrolleri; engellenen blok uygulanmaz.

---

## 🏗️ Mimari ve Ana Servisler

Katmanlar: **View (XAML) → ViewModel (MVVM Toolkit) → Service (iş mantığı) → EntityRepository → SQLite**. Bağımlılıklar manuel kompozisyon kökünde (`AppServices`) birleştirilir; ek DI konteyneri bağımlılığı yoktur.

| Servis | Sorumluluk |
|---|---|
| `AppServices` | Tüm servislerin tek kompozisyon kökü |
| `EntityRepository` | Parametreli SQLite erişim katmanı; transaction desteği |
| `EducationContentCatalog` / `EducationContentSeedService` | 20 yol / 249 konu / 41 kaynak tohumu; idempotent, transaction'lı seed |
| `EducationQuestionFeedbackCatalog` | Onaylanan `tyt-mat-01` sorularının zorluk ve şık bazlı açıklamaları; diğer konulara metadata uydurulmaz |
| `EducationContentService` | Katalog, konu, quiz, ilerleme ve kaynak okuma/yazma |
| `IEducationSourceProvider` + `EducationSourceProviderRegistry` | Ortak kaynak sağlayıcı sözleşmesi; hata izolasyonu ve health |
| `FreeCodeCampCurriculumProvider` | freeCodeCamp GraphQL metadata (yalnızca metaverisi) |
| `EducationSourceCatalogService` + `SourceLicensePolicy` | Kaynak kaydı, lisans/izin (fail-closed), duplicate kontrolü |
| `SourceMaterialDraftService` | PDF/TXT/MD/metin → taslak paketi; AI taslağı ve citation doğrulaması |
| `MaterialReviewService` | Pending taslak → düzenle → onay/red; transaction'lı onay |
| `PdfMaterialAnalyzer` / `PdfTextExtractionService` | PdfPig ile metin çıkarımı, sayfa/hash izleri, tarama tespiti |
| `TutorOrchestrator` + sağlayıcılar | AI öğretmen orkestrasyonu; offline/bulut/harici fallback zinciri, skill.md enjeksiyonu |
| `TeachingSessionService` | Rehberli ders oturumları ve değerlendirmesi |
| `ReviewScheduler` | SRS `[1,3,7,14,30]` tekrar takvimi |
| `StudyPlanService` | Haftalık plan blokları, sayaçlı oturumlar (transaction'lı), şablonlar |
| `PrerequisiteService` / `PlacementService` / `SolutionCoachService` | TYT/AYT 2.0: önkoşul, placement, adım adım çözüm koçu |
| `SoftwareRouteService` / `CodeCoachService` / `CSharpCodeAnalyzer` | Yazılım rotası, kod koçu, aşamalı statik/Roslyn denetimi |
| `DailyEnglishLessonService` / `EnglishSkillService` / `EnglishWrongWordService` | Günlük A1 dersi, beceri panosu, yanlış kelime SRS |
| `BackupService` + `AttachmentStorageService` | Yedek/ZIP/manifest, ek dosya yönetimi, güvenli restore |
| `AiSettingsStore` | DPAPI ile API anahtarı saklama |
| `SensitiveDataRedactor` | Merkezi hata kaydında hassas veri maskeleme |

Mimari ve ürün kararlarının gerekçeleri: [DECISIONS.md](docs/roadmap/DECISIONS.md).

---

## 🗄️ Veritabanı ve Migration

SQLite, **eklemeli migration** yaklaşımı (v1 → **v41**). Mevcut kullanıcı verisi silinmez.

| Sürüm | Önemli ekleme |
|---|---|
| v26 | `learning_activities` — birleşik öğrenme etkinlik akışı |
| v27 | `teaching_sessions/turns/evaluations` — rehberli AI ders oturumları |
| v28 | `english_lesson_runs/steps` — günlük A1 dersi |
| v30 | `material_drafts` — materyal taslak → onay akışı |
| v31–v33 | AI öğretmen: sohbet oturumları, hafıza notları, öğretim metadata'sı |
| v34 | TYT/AYT 2.0: yanlış defteri tür/konu alanları |
| v35 | İngilizce 2.0: beceri/yanlış kelime/diyalog durumları |
| v36 | Yazılım 2.0: `code_attempts.analysis_stage` |
| **v37** | **P22 kaynak ekosistemi:** `resource_catalog` lisans/metadata alanları, `material_source_pages`, `material_citations`, `source_provider_health` |
| **v38** | **Sorbil entegrasyonu:** `external_courses`, `external_learning_events`, `external_course_mappings`, `integration_settings` |
| **v39** | **P1-02 DB tekillik:** `ux_external_events_provider_event` — `(provider_id, external_event_id)` için koşullu UNIQUE indeks (mükerrer varsa migration durur, veri silinmez) |
| **v40** | **Ders adımı içerikleri:** `topic_step_contents` — konu/step bazlı ayrı metinler; mevcut veriler korunur, kullanıcı metinleri ezilmez |
| **v41** | **Soru metadata'sı:** `question_details` — zorluk ve A–D şık açıklamaları; questions satırları/ID'leri ve kullanıcı geçmişi korunur |

### Başlıca tablolar

| Alan | Tablolar |
|---|---|
| Ders/konu | `subjects`, `content_tracks`, `content_topics`, `content_topic_notes`, `topic_progress` |
| Soru/sınav | `questions`, `question_details`, `attempts`, `exam_results`, `question_errors`, `question_error_details` |
| Öğrenme | `learning_activities`, `learning_review_items`, `mastery_evidence`, `study_sessions`, `weekly_plan_blocks`, `plan_templates` |
| AI öğretmen | `teaching_sessions/turns/evaluations`, `ai_chat_sessions`, `ai_interactions`, `student_memory_notes` |
| İngilizce | `english_lesson_runs/steps`, `english_skill_events`, `english_wrong_words`, `english_dialogue_state`, `flashcards` |
| Yazılım | `lab_progress/attempts`, `code_attempts` |
| Kaynak ekosistemi | `resource_catalog`, `resource_topic_links`, `resource_favorites`, `material_drafts`, `material_source_pages`, `material_citations`, `source_provider_health` |
| Harici öğrenme (Sorbil) | `external_courses`, `external_learning_events`, `external_course_mappings`, `integration_settings` |
| Ayarlar/güvenlik | `app_settings` (DPAPI anahtarlar), `app_errors` (maskelenmiş loglar) |

Migration ekleme adımları: `DatabaseSchema.cs` → yeni sürüm; `DatabaseMigrationService.cs` → eklemeli script; `MigrationTests.cs` → sürüm testi.

---

## 🔒 Yedekleme, Güvenlik ve Gizlilik

- **Otomatik yedek:** Uygulama açılışında ve açıkken günlük tam ZIP yedek; aynı gün mükerrer yedek olmaz, son 7 `studyos_auto*` kaydı korunur. Uygulama kapalıyken yedek alınamaz.
- **Manuel yedekleme:** `VACUUM INTO` ile DB-only yedek; ZIP pakette DB + ek dosyalar + SHA-256 `manifest.json`.
- **Geri yükleme:** sürüm doğrulaması, koruyucu yedek, atomik dosya değişimi ve hata halinde otomatik geri alma; bozuk/kesik paketler hedefe dokunmadan reddedilir; paketinden gelen ama DB'de referansı olmayan ekler raporda listelenir.
- **API anahtarları:** DPAPI (`CurrentUser`) ile şifreli saklanır; çözülemeyen kayıt sessizce "anahtar yok" gibi gösterilmez, açık hata verir.
- **Hata maskeleme:** `SensitiveDataRedactor`, merkezi hata kaydında anahtar/token/parola/bağlantı metnini maskeler.
- **Dosya güvenliği:** yüklenen dosya türü/boyut/bozukluk kontrolü, temp dosya temizliği, güvenilmez metin için prompt-injection heuristiği.

---

## 🛠️ Teknoloji Stack

| Teknoloji | Sürüm | Kullanım |
|---|---|---|
| .NET SDK | 10.0.405 | Build/runtime |
| Target Framework | `net10.0-windows10.0.19041.0` | Windows 10/11 WPF |
| WPF + MVVM Toolkit | CommunityToolkit.Mvvm 8.4.2 | Masaüstü UI ve view-model'ler |
| SQLite | Microsoft.Data.Sqlite 10.0.15 | Yerel veritabanı |
| PDF | PdfPig 0.1.16 | PDF metin çıkarımı/render |
| Roslyn | Microsoft.CodeAnalysis.CSharp 5.0.0 | Statik/sözdizimi/derleme denetimi (çalıştırma yok) |
| Güvenlik | System.Security.Cryptography.ProtectedData 11.0.1 | DPAPI anahtar saklama |
| Ses | System.Speech 8.0.0 | İngilizce dinleme (yerel TTS) |
| Test | xUnit 2.9.2 | 1064 test |

---

## 📁 Proje Yapısı

```text
StudyOS_Starter/
├── src/StudyOS.App/
│   ├── Data/              # SQLite, DatabaseSchema (v41), Migration, Repository
│   ├── Models/            # Record tabanlı veri modelleri
│   ├── Services/
│   │   ├── Learning/      # PDF analyzer, taslak servisi, AI öğretmen, SRS
│   │   ├── Integration/   # YouTube, OpenLibrary, keşif servisleri, DPAPI ayarlar
│   │   ├── EducationContentCatalog.cs      # 20 yol / 249 konu / 41 kaynak tohumu
│   │   ├── EducationSourceProviders.cs     # Provider sözleşmesi + registry
│   │   ├── FreeCodeCampCurriculumProvider.cs # GraphQL metadata sağlayıcısı
│   │   ├── EducationSourceCatalogService.cs  # Lisans/izin/duplicate akışı
│   │   ├── SourceLicensePolicy.cs            # Fail-closed lisans politikası
│   │   ├── MaterialReviewService.cs          # Taslak → onay/red
│   │   ├── Learning/ExternalLearningService.cs # Harici kurs/etkinlik/eşleştirme + rota modu
│   │   ├── Integration/Sorbil/               # Sorbil facade + LinkOnly kurs provider'ı
│   │   ├── BackupService.cs                  # Yedek + güvenli restore
│   │   └── AppServices.cs                    # Manuel kompozisyon kökü
│   ├── ViewModels/        # MVVM ViewModel'ler
│   ├── Views/             # XAML sayfaları
│   ├── Controls/          # Ortak kontroller
│   └── Resources/         # Tema, style'lar
├── tests/StudyOS.Tests/   # 1064 xUnit testi (izole TempDatabase)
├── docs/
│   ├── roadmap/           # Roadmap, faz durumu, limitler, kabul kriterleri, P22 matrisi
│   ├── audits/            # Özellik matrisi ve teknik borç kaydı
│   └── images/            # Ekran görüntüleri
├── README.md
├── CHANGELOG.md
└── CONTRIBUTING.md
```

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler

- Windows 10/11
- .NET 10 Desktop Runtime (veya SDK)

### Kaynak kodla kurulum

```powershell
git clone https://github.com/SavasYt01/Study-OS.git
cd Study-OS

dotnet restore
dotnet build -c Release
dotnet test -c Release

dotnet run --project src/StudyOS.App/StudyOS.App.csproj
```

---

## 📖 Detaylı Kullanım Kılavuzu

### 1. İlk açılış ve onboarding
Uygulamayı başlat → onboarding sihirbazını tamamla (sınıf, hedef, dersler) → istenirse atla. Profil bilgileri genel öneri ve kapsam filtrelerinde kullanılır.

### 2. Ders/konu öğrenme
**Derslerim** → ders ekle/düzenle/arşivle → **İçerik Merkezi** → konu seç → 10 adımlı akış: Giriş → Kavram → Anlatım → Örnek → Sık hatalar → Uygulama → Mini test → Sonuç → Durum → Tekrar. Konu durumu `topic_progress` ile izlenir.

### 3. Soru çözme, yanlış defteri ve tekrar
**Soru Merkezi** → soru ekle/düzenle/sil → yanıtla → yanlışsa **Yanlış Defteri**'ne fotoğraf + hata nedeni ile kaydet → tekrar kuyruğuna ekle. SRS takvimi `[1,3,7,14,30]` ile işler.

### 4. Deneme ve analiz
**Denemeler** → ders bazında simülasyon → doğru/yanlış/boş/net ve kırılım → **Gelişim Analizi** → ilerleme/ustalık/tekrar/deneme trendi ve 7 gün karşılaştırması. **Akademik Koç** gerçek veriyle "şimdi ne çalışmalıyım?" önerisi verir.

### 5. Haftalık planlama
**Çalışma Planım** → blok ekle (tarih/saat/süre) → **Öneri hazırla** → uygulanabilirlik kontrolü (çakışma/45 dk/kapasite) → önizle → onayla → uygula. Sayaçla çalışma oturumu başlat/durdur; süre `study_sessions`'a yazılır.

### 6. AI öğretmen kurulumu ve kullanımı
- **Offline:** ek kurulum gerekmez; kural tabanlı mod her zaman çalışır.
- **Groq / Gemini:** Ayarlar → Yapay zekâ öğretmeni → API anahtarı gir → **Bulut AI ayarlarını kaydet** (anahtar DPAPI ile şifrelenir). **Bağlantıyı test et** de girilen anahtarı önce kaydeder. Gemini için ayrı gizlilik onayı ayrıca gereklidir.
- **Öğretmen becerisi:** `%APPDATA%\StudyOS\skill.md` dosyası Groq/Gemini'ye gönderilen sistem prompt'unun ilk bölümüdür; metni düzenleyip kaydetmen yeni yanıtlara yansır.
- **Harici API:** Ayarlar → harici sağlayıcı → endpoint/model → API anahtarı (DPAPI ile şifrelenir).
- **YouTube API anahtarı:** ayrıca Ayarlar'dan girilir; video araması için gerekir.
- Kullanım: **AI Öğretmen** → konu/soru yaz → rehberli ders veya çok turlu sohbet. `Konuyu anlat`, `Örnek göster` ve `Mini sınav hazırla` hızlı istekleri deterministik yerel içerikle çalışır; cevap değerlendirmesi ancak aktif rehberli oturumda yapılır. "Yeni sohbet" açık oturumu kapatır.

### 7. İngilizce akademisi
**İngilizce** → günlük A1 dersi (müfredat çapasıyla ilk öğrenilmemiş konu) → kelime/okuma/konuşma/yazma adımları → beceri panosu ve yanlış kelime tekrarı. Dinleme TTS diktation'dır; telaffuz puanı üretilmez.

### 8. Yazılım akademisi
**Yazılım** → C# rotası (önkoşul kilitleri) → algoritma laboratuvarı / proje laboratuvarı → kod koçu: **İpucu / Açıkla / İncele**. Kod denetimi statik → Roslyn sözdizimi → derleme denetimi aşamalarındadır; **kod çalıştırılmaz**.

### 9. PDF çalışma, materyal taslağı ve kaynak onayı
**PDF Çalışma** → PDF seç → render/işaretle/yer imi → **Materyal üret** → metin çıkarımı ve sayfa analizi → **Taslak olarak kaydet** → İçerik Analiz sekmesinde önizle/düzenle → **onayla/red** → onaylanan içerik konu notuna ve AI öğretmen bağlamına girer.
**Kaynak Kataloğu** → filtrele (ders/sınıf/konu/tür/ücret/API-dosya-link) → kaynak detayını aç veya kullanıcı dosyanı içe aktar → taslak onayıyla müfredata bağla.

### 10. Yedekleme ve geri yükleme
**Ayarlar** → yedek al (DB-only veya tam ZIP) → gerekirse geri yükle. Uygulama açıkken ayrıca günlük otomatik tam yedek alınır; son 7 otomatik yedek korunur. Restore'da mevcut veritabanı koruyucu yedekle korunur; hata olursa otomatik geri alınır.

### 11. Sorbil Merkezi
**Sorbil Merkezi** → üyelik bilgilerini manuel gir (doğrulanmamış olarak işaretlenir) → kategori/kurs ekle → **Sorbil'de Aç** ile resmî sayfayı tarayıcıda aç → çalışma sonrası **etkinlik kaydet** (süre/durum/not) → gerekirse iç konu ile eşleştir → rota modu seç (`StudyOSPrimary` varsayılan) → kursu plana ekle. Harici ilerleme manuel kayıttır; otomatik senkronizasyon yoktur ve yerel ustalık durumunu değiştirmez.

---

## 🧪 Testler

```powershell
dotnet test -c Release
```

**Sonuç:** **1064/1064 Release testi geçti**; Release build **0 hata**. `LessonSourceService.cs:100` mevcut `CS8619` nullability uyarısı devam ediyor. Birim testleri gerçek ağ çağrısı yapmaz; sağlayıcı testleri fake HTTP handler ile çalışır.

### Test kategorileri

- `MigrationTests` — v1→v41 eklemeli migration ve idempotency
- `SorbilIntegrationTests` (13 test) — Sorbil Merkezi kurs/etkinlik/eşleştirme, dedupe, rota modu, mastery korunumu, backup/restore, v37→v38 migration, TYT/AYT regresyonu
- `SorbilDashboardAnalyticsTests` (6 test) — Dashboard/Analytics harici öğrenme kartları, ayrı/birleşik süre, "kayıt yok" durumu, mastery korunumu, rota guard envanteri
- `SorbilPhase12FixTests` (21 test) — Faz 1+2: plan günü (7 gün teorie), URL alan adı güvenliği, manuel dedupe, geçmiş tarih, rota mod davranışları, öğretmen hafızası bağlamı, eşleştirme validasyonu ve AI/plan kullanımı
- `ExternalEventUniquenessTests` (4 test) — P1-02/v39: koşullu UNIQUE indeks migration'ı, mükerrerde veri silmeden durdurma, NULL/boş kimlik özgürlüğü
- `PdfAsyncAnalysisTests` (4 test) — P1-01: PDF çıkarımında iptal, sayfa ilerleme bildirimi, iptal edilen analizde taslak kaydedilmez
- `AppServicesCompositionTests` (4 test) — P1-03: tek kompozisyon kökü servis örnekleri ve ViewModel enjeksiyonuyla yükleme
- `LearningEnginePhase2Tests` (7 test)
- `Phase3ContentEcosystemTests` (5 test)
- `Phase4TutorRetryTests` (1 test) — Faz 4 P4-01/P4-02: oturum konu/mod izolasyonu + yanlış alıştırmada deterministik retry senaryoları
- `Phase22ContentProviderTests` (24 test) — provider/lisans/citation/onay güvenliği + **gerçek PDF ile uçtan uca senaryo**
- `Phase22OfficialProviderTests` (10 test) — freeCodeCamp GraphQL metadata, Microsoft Learn/YazBel sağlayıcıları, katalog tohumları
- `MultiCloudAiTests` (3 test) — Faz B: Groq/Gemini istek dönüşümü, kullanım sayacı, 429/Retry-After, onaylı Auto failover, gizlilik varsayılanı ve ayrı DPAPI anahtarları
- `AutomaticBackupTests`, `TopicStepContentTests`, `QuestionDetailsTests`, `LocalRuleTeacherTests` — günlük otomatik yedek/koruma, v40 adım içeriği, v41 şık metadata'sı ve deterministik Billy/mini sınav akışları
- `Stage4CommonUiTests`, `DatePickerThemeTests` — ortak UI, sidebar, boş durumlar ve koyu DatePicker/takvim regresyonları
- `Stage5RegressionTests`, `WindowChromeRegressionTests`, `P1P2RegressionTests` — B-58 Plan başlığı, B-125 profil butonu ve B-141/B-143 pencere/çalışma alanı regresyonları
- `RuntimeRegressionTests` (11 test) — B-58 dar Plan başlığı, B-80 rota seçimi, B-143 Billy alt aksiyon viewport'u ve B-124 Ayarlar/dar/kapalı menü görünürlüğü
- `Phase20SoftwareTests` — yazılım rotası/önkoşul, kod koçu, aşamalı analiz
- `Phase19EnglishTests` — A1 müfredat çapası, beceri panosu, yanlış kelime SRS, kalıcı diyalog
- `Phase18AiTutorTests` — öğretmen orkestratörü, fallback, hafıza
- `Phase21*Tests` — önkoşul, placement, çözüm koçu, wrong-book
- `Phase10..17` — içerik merkezi, plan uygulanabilirliği, analytics, UI kalitesi, yedek bütünlüğü, güvenlik, uçtan uca senaryolar A–E
- `BackupTests` — yedek/geri yükleme, referanssız ek raporlaması
- `WrongQuestionTests`, `SrsConsistencyTests`, `ExamAnalyticsTests`, `SeedUpdateTests`, `WpfViewLoadTests`, `DesignTokenTests`

---

## ❓ SSS / Sorun Giderme

**API anahtarım "alınmıyor" / test ettiğimde anahtarı görmüyor.**  
Anahtarı girdikten sonra **Bulut AI ayarlarını kaydet** de, **Bağlantıyı test et** de alanı önce şifreleyip saklar; ikisi de yeterlidir. Yine de "girilmedi" görünüyorsa kaydetmeden çıkmışsındır; alanı yeniden doldurup test/kaydet düğmesine bas.

**Öğretmen çok "kendi" gibi yanıt vermiyor / kuralları beğenmiyorum.**  
Groq ve Gemini'nin ilk okuduğu dosya `%APPDATA%\StudyOS\skill.md` dosyasıdır. Rolü ve davranış kurallarını düzenleyip kaydet; sonraki istek yeni içerikle gider. Dosya yoksa açılışta örnek içerikle otomatik oluşturulur.

**API anahtarım çözülemedi / "çözülemedi" yazıyor.**  
Anahtar DPAPI ile **_current Windows kullanıcısına_** bağlı şifrelenir. Yedekten farklı kullanıcıyla geri yükleme yapıldıysa veya Windows hesabı değiştiyse anahtarı Ayarlar'dan **yeniden girin**. Eski şifreli kayıt üzerine sessizce yazılmaz.

**Eski yedeği geri yükleyemiyorum.**  
Restore, şema sürümü kontrolü yapar: uygulamanın desteklediğinden **daha yeni** yedekler reddedilir. Bozuk/kesik ZIP paketleri hedef veritabanına dokunmadan iptal edilir.

**Testler internet ister mi?**  
Hayır. Sağlayıcı/API testleri fake HTTP handler ve mock'larla çalışır; canlı API testleri birim test paketi parçası değildir.

**Python ders yolu var mı?**  
Evet, **Python Başlangıç** rotası 12 konu ile mevcuttur. Kod çalıştırma sandbox'ı ve tam Python müfredatı henüz yoktur; Python kaynakları (YazBel, Coddy, DataCamp, SoloLearn, BTK vb.) katalog ve sağlayıcılarda bulunur.

**Taranmış PDF'i neden işleyemiyorum?**  
OCR henüz geliştirilmedi. Sistem bunu `ocr_required` / `LimitsNotice` ile dürüstçe bildirir; metin tabanlı PDF kullanın veya içeriği elle not olarak girin.

---

## 🔧 Geliştirme

### Build ve test

```powershell
dotnet build -c Release
dotnet test -c Release
```

### MVVM deseni

- **ViewModel:** `[ObservableProperty]`, `[RelayCommand]`; async komutlarda `IsBusy` guard'ı
- **Service:** iş mantığı + `EntityRepository`; ağ/provider hataları result objesinde raporlanır
- **View:** XAML + code-behind (UI mekaniği yalnızca)

### Migration ekleme

1. `DatabaseSchema.cs` → yeni sürüm sabiti
2. `DatabaseMigrationService.cs` → eklemeli migration script'i
3. `MigrationTests.cs` → yeni sürüm + idempotency testi

### Katkı kuralı

Her değişiklikte: Debug + Release build (0 uyarı/0 hata), ilgili ve regresyon testleri, migration testi (şema değişiyorsa) ve kısa sonuç raporu beklenir. Commit/push öncesi sonuçlar kullanıcıyla paylaşılır.

---

## 📚 Dokümantasyon Haritası

| Dosya | Amacı |
|---|---|
| `README.md` | Bu dosya — ürün, mimari, kurulum, kullanım ve güncel durum |
| `CHANGELOG.md` | Sürüm/faz geçmişi |
| `docs/roadmap/PHASE_STATUS.md` | Tüm fazların kanıt tablosu ve teknik detayları |
| `docs/roadmap/MASTER_ROADMAP.md` | Faz bağımlılıkları ve genel yol haritası |
| `docs/roadmap/ACCEPTANCE_CRITERIA.md` | Faz bazında ölçülebilir kabul kriterleri |
| `docs/roadmap/KNOWN_LIMITATIONS.md` | Dürüst bilinmesi gereken tüm sınırlar |
| `docs/roadmap/DECISIONS.md` | Mimari/ürün karar kayıtları (D-001…) |
| `docs/roadmap/DEPENDENCY_MAP.md` | Faz ve kod bağımlılık grafiği |
| `docs/roadmap/P22_01_IMPLEMENTATION.md` | Kaynak→taslak→onay altyapısının uygulama notları |
| `docs/roadmap/EDUCATION_SOURCE_PROVIDER_MATRIX.md` | Her kaynak için API/lisans/Study OS yöntemi matrisi |
| `docs/audits/SORBIL_INTEGRATION_AUDIT.md` | Sorbil entegrasyonu modül×kapsam denetimi (Faz 0) |
| `docs/roadmap/SORBIL_INTEGRATION_ROADMAP.md` | Sorbil entegrasyonu faz planı ve kanıt durumu |
| `docs/roadmap/SORBIL_DATA_POLICY.md` | Sorbil veri politikası: saklanan/saklanmayan veriler |
| `docs/roadmap/SORBIL_COURSE_MAPPING.md` | Harici kurs ↔ iç müfredat eşleştirme modeli |
| `docs/audits/FEATURE_COMPLETENESS_MATRIX.md` | Özellik bazında kod/UI/veritabanı/test durumu |
| `docs/audits/TECHNICAL_DEBT.md` | Teknik borç kaydı (TD-01…) |
| `docs/images/` | Ekran görüntüleri |

---

## ⚠️ Bilinen Sınırlar

Tam liste: [KNOWN_LIMITATIONS.md](docs/roadmap/KNOWN_LIMITATIONS.md). Özet:

- **B-47 kapsamı:** Onaylanan `tyt-mat-01` dört sorusunda v41 ile zorluk ve A–D şık açıklamaları vardır; diğer konularda metadata uydurulmaz, bilinmeyen zorluk `Belirtilmedi` gösterilir ve genel `explanation` fallback'i korunur.
- **Görsel QA:** B-141 için çalışma alanı/native pencere testleri, B-143 için Billy viewport regresyon testleri eklendi; B-58, B-80 ve B-124 çalışma zamanı testleriyle doğrulandı. Kullanıcı ekran görüntüsüyle son görsel QA ayrıca yapılabilir.
- **OCR yok** — taranmış PDF'lerde metin çıkarılamaz; sistem bunu dürüstçe bildirir.
- **Kod çalıştırılmaz** — değerlendirme statik → Roslyn denetimiyle sınırlıdır; sandbox'lı runner kullanıcı kararıyla ertelenmiştir (P20-04).
- **Telaffuz/STT yok** — dinleme yalnızca TTS diktation'dır; konuşma metin tabanlıdır.
- **Yazma kontrolü kural tabanlıdır** — anlam değerlendirmesi kesin hüküm değildir.
- **Python Başlangıç rotası vardır (12 konu)** — kod çalıştırma sandbox'ı ve tam Python müfredatı henüz yoktur; Python kaynakları katalog/sağlayıcılardadır.
- **AnkiConnect entegrasyonu yok** — Anki yalnızca resmî bağlantı olarak sunulur.
- **Sorbil resmî API/dışa aktarma yok** — Sorbil ilerlemesi yalnızca manuel kayıtla girilir; otomatik senkronizasyon yoktur, üyelik bilgileri doğrulanmamıştır.
- **Sorbil pasifleştirme guard'ı sınırlı** — Guard envanterinde yalnızca İngilizce A1 günlük ders vardır; diğer rotaların `route-mode` ayarı yalnızca tercih kaydıdır (arayüzde açıkça etiketlenir).
- **Birleşik süre çift sayabilir** — Study OS zamanlayıcı oturumu ile manuel Sorbil kaydı aynı çalışmayı iki kez sayabilir; ortak dedup henüz yoktur.
- **freeCodeCamp API'si alfa** — endpoint/şema değişirse sağlayıcı açık hata verir.
- Doğrulanamayan siteler kataloğa alınmamıştır (bkz. provider matrisi).

---

## 🗺️ Yol Haritası ve Kalan İşler

**Tamamlanan:** Faz 0–22 — mimari sertleştirme, birleşik öğrenme çekirdeği, AI öğretmen (temel + kalite + gerçek orkestratör), İngilizce (temel + 2.0), yazılım (temel + proje + 2.0), TYT/AYT akademileri (temel + 2.0), içerik merkezi, planlayıcı, analytics, UI/UX, yedek/güvenlik, dokümantasyon, release QA, **P22 eğitim kaynakları ekosistemi (P22-01 + P22-02)** ve **Sorbil Premium entegrasyonu (P0–P8; Sorbil Merkezi, manuel ilerleme, eşleştirme, rota modları)**.

**4. aşama (2026-12-28):** ortak UI düzeltmeleri, v40 ders adımı içerikleri, deterministik Billy ve otomatik yedek tamamlandı; tek kullanıcı için sadeleştirme adayları listelendi, hiçbir modül silinmedi.

**5. aşama (2026-12-29):** B-47 için onaylı `tyt-mat-01` şık açıklamaları ve zorluk v41'e eklendi; açık dashboard/AI tekrarları veri koruyucu şekilde sadeleştirildi; uygulama sürümü 0.13.0 ile eşlendi.

**Kalan/ertelenen:**
- OCR (taranmış PDF) — ayrı faz olarak planlanmalı
- AnkiConnect yerel entegrasyonu (opsiyonel)
- Python Başlangıç'ın tam müfredata genişletilmesi (12 konu mevcut; kod çalıştırma sandbox'ı yok)
- Doğrulanamayan harici sitelerin tekil doğrulanması (bkz. provider matrisi)
- P20-04 kod çalıştırma — güvenlik koşulları sağlanana kadar erteli
- Teknik borçlar: `docs/audits/TECHNICAL_DEBT.md`

---

## 🤝 Katkı, Lisans ve İletişim

Katkıda bulunmak için: [CONTRIBUTING.md](CONTRIBUTING.md)

**Not:** Bu proje açık kaynak değildir — özel bir depodur. Erişim için repo sahibinin onayı gerekir.
