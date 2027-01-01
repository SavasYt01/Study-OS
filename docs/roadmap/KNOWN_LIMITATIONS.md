# KNOWN LIMITATIONS

- **HEAD:** bkz. `git log -1` — şema v41, 1064 test
- **Kural:** Bu sınırlar kullanıcıya dürüstçe gösterilmeli; "tamamlandı" gibi sunulmamalı.

## Sorbil entegrasyonu

- **Resmî API/resmî dışa aktarma yok.** Sorbil ilerlemesi yalnızca kullanıcı tarafından manuel girilir; otomatik senkronizasyon yoktur.
- **Üyelik metadata'sı doğrulanmamıştır.** Manuel girilen paket/tarih bilgileri `IsVerified=false` olarak saklanır; tarih alanları serbest metin metadata'sıdır ve otomatik biçim validasyonu yoktur.
- **Sorbil içerik kopyalanmaz.** Kurs kartları yalnızca kullanıcının verdiği başlık/URL metadata'sıdır; video/soru/Billy konuşması alınmaz.
- **Dashboard/Analytics kartları manuel kayıtla beslenir.** Harici/yerel/birleşik süre kartları vardır; bunlar otomatik senkronizasyon değil, yalnızca kullanıcı tarafından girilen kayıtları gösterir.
- **Pasifleştirme guard'ı sınırlı.** Guard envanterinde yalnızca `ingilizce-a1` (İngilizce günlük ders) vardır; diğer rotalar için `route-mode` ayarı yalnızca tercih kaydıdır. Dört modun davranışı ayrılmıştır: `SorbilPrimary` ve `Disabled` guard'lı rotada yerel günlük dersi durdurur (farklı mesajlarla), `Hybrid` durdurmaz, `StudyOSPrimary` varsayılandır.
- **Birleşik süre çift sayılabilir.** Study OS zamanlayıcı oturumu ile Sorbil Merkezi'nde manuel olarak girilen aynı çalışma iki ayrı kayıt sayılabilir; ortak dedup henüz yoktur. Birleşik toplam her zaman gerçek çalışma süresini temsil etmeyebilir.
- **Kurs düzenleme/ilerleme yüzdesi yok.** Harici kurs metadata'sı tek seferlik eklenebilir; düzenleme akışı ve kurs bazlı tamamlama yüzdesi henüz yoktur.

## AI

- **Offline öğretmen LLM değildir.** `LocalRuleTeacher`, saklanan v40 adım içeriklerinden (onaylı örnek: `tyt-mat-01`) deterministik konu anlatımı/örnek ve mevcut soru ilişkilerinden mini sınav üretir; diğer konularda legacy içerik fallback'ı kullanılır.
  Rehberli ders adımları (`TeachingSessionService`) ve aktif oturumdaki cevap değerlendirmesi
  (`TeachingAnswerEvaluator`) kural tabanlıdır; LLM gibi serbest ders anlatmaz.
- **Groq/Gemini bulut sağlayıcıları** gerçek API anahtarı, ağ ve sağlayıcı kotası gerektirir; ücretsiz/sınırsız garanti yoktur. Testler sahte HTTP handler kullanır; gerçek API çağrısı yapılmamıştır.
- **Gemini ücretsiz katmanı** girdi verilerini ürün geliştirmede kullanabilir; etkinleştirmeden önce ayrı gizlilik onayı gerekir.
- **Yerel Ollama sağlayıcısı kaldırıldı:** Ayarlar/Öğretmen ekranlarında aktif seçenek yok, kurulum rehberi silindi. Eski `ollama` tercihi kayıtlıysa güvenli biçimde çevrimdışıya (veya Groq anahtarı varsa Groq'a) düşer; offline Basic hâlâ kural tabanlıdır, LLM değildir. **skill.md:** Groq/Gemini'ye gönderilen sistem prompt'unun ilk bölümü `%APPDATA%\StudyOS\skill.md` dosyasından gelir (yoksa gömülü varsayılanla oluşturulur; okunamazsa gömülü varsayılana düşülür).
- **Gizlilik varsayılanı:** Hafıza notları ve harici eğitim metadata'sı AI bağlamına yalnız açık onay ile eklenir.
- **AI sohbeti** `ai_interactions`'a yazılır ve birleşik öğrenme akışına da kaydedilir
  (`learning_activities`, `ai_answer`); ancak doğrudan mastery hesabına katkı vermez.
- **Streaming yok** (`stream=false`).
- **Sohbet bağlamı geneldir.** Ders/konu bazlı ayrıntılı filtreleme yalnızca rehberli
  öğretim oturumlarında vardır; normal sohbet ders/konu seçmez.

## Öğrenme

- **Birleşik etkinlik akışı v26 ile eklendi** (`learning_activities`). Eski tablolar hâlâ birincil kaynak; projeksiyon kademeli genişliyor.
- **SRS durumu 4 tabloda** (`learning_review_items`, `flashcards`, `question_errors`,
  `legacy_review_schedule`); tek projeksiyon yoktur.
- **Mastery 14 günlük pencereye** dayanır; gerileme 21 gün kuralıyla.
- **Yetersiz veri** durumunda mastery kesin hüküm vermez (bu doğru davranıştır).
- **v40 adım içerikleri:** `topic_step_contents` yalnızca onaylı `tyt-mat-01` örneğini tohumlar; diğer konularda legacy alanlar kullanılır. Mevcut kullanıcı metinleri ezilmez.
- **B-47 kapsamı:** Onaylanan `tyt-mat-01` dört sorusunda v41 `question_details` ile zorluk ve A–D şık açıklamaları vardır. Diğer konularda metadata uydurulmaz; bilinmeyen zorluk `Belirtilmedi` gösterilir ve mevcut genel `explanation` fallback'i korunur.

## İngilizce

- **Dinleme yalnızca diktasyondur.** Cümle yerel TTS ile okunur, öğrenci yazar; telaffuz/akıcılık ölçülmez.
- **Telaffuz değerlendirmesi yok.** Mikrofon/STT yoktur.
- **Konuşma metin tabanlıdır.** Ses kaydı/değerlendirme yoktur.
- **Yazma kontrolü kural tabanlıdır**; anlam değerlendirmez. AI öğretmen etkinse **ek** anlam
  bölümü bir öneri olarak sunulur (kesin hüküm değil, skor bulgudan gelir); etkin değilse
  "yalnızca kural tabanlı kontrol" sınırı yazılır.
- **Günlük ders dört adımla sınırlıdır** (kelime, okuma, konuşma, yazma); dinleme ayrı sekmede çalışır.
- **Diyalog A1 sabit senaryosudur**; kalıp kontrolü deterministiktir, AI yalnızca kabul edilen
  cevaptan sonra isteğe bağlı öğretmen repliği üretir. Telaffuz puanı STT olmadığı için üretilmez.
- **Yanlış kelime tekrarı** yalnız kayıtla çalışır: kartlı yanlışlar kart kuyruğundan,
  kartsız yanlışlar `wrongword:` dalından değerlendirilir; ikisi birden işlemez.
- Windows SAPI sesleri sınırlıdır; doğal konuşma değildir. TTS yoksa dinleme yerine yazarak çalışılır.

## Yazılım

- **Kod çalıştırılmaz.** Değerlendirme aşamalıdır (Faz 20, P20-03): statik desen kontrolleri →
  Roslyn sözdizimi → Roslyn derleme denetimi (`GetDiagnostics()` yalnızca hata kontrolü;
  Emit yok, çıktı üretilmez, dosya yazılmaz). "Derlendi/çalıştırıldı" diye sunulmaz; kesin
  doğruluk öğrencinin kendi bilgisayarında derleyip çalıştırmasıyla doğrulanır.
  Gerçek runner **ertelendi** (P20-04, kullanıcı kararı 2026-12-21): güvenli sandbox
  izolasyonu yeterli bulunmadı; yeniden değerlendirme koşulları backlog'da tutuluyor.
- **Kod koçu** (Faz 20, P20-02) çözümü baştan yazmaz; AI ipucu yalnız gerçek bir LLM
  sağlayıcısından gelir, çevrimdışıysa/LLM düşerse deterministik mesaj kalır (sahte AI yok).
- **Yazılım rotası** (Faz 20, P20-01) mevcut C# başlangıç müfredatına bağlıdır; temel
  doğrulanmadan ileri seviye öneri üretilmez, rota dışı ileri içerik uydurulmaz.
- **Sözdizimi renklendirmeli kod editörü yok.** Düz metin kutusuyla kod girilir.
- **Otomatik birim testi çalıştırma yok.** Görev kontrolleri desen tabanlıdır.
- **Python Başlangıç rotası vardır (12 konu), ancak kod çalıştırma sandbox'ı yoktur; tam Python müfredatı değildir. Oyun geliştirme yolu henüz yoktur.**
- **Proje laboratuvarı** (Faz 8) adım tamamlamayı kural tabanlı + Roslyn denetimiyle değerlendirir; kodu çalıştırmaz.

## TYT/AYT

- **Katalog kapsamı:** TYT Matematik (15 konu), Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya, Felsefe ve Din Kültürü; AYT Matematik, Fizik, Kimya, Biyoloji ve Edebiyat rotaları mevcuttur. Tam MEB/YKS müfredatı değildir.
- Yanlış nedeni kullanıcı seçimiyle kaydedilir; otomatik sınıflandırma yoktur.

## İçerik

- **OCR yok.** Taranmış PDF'lerde metin çıkarılamaz; sistem bunu dürüstçe bildirir (`LimitsNotice`).
- **YouTube altyazı işleme yok**; aynı bildirimle arayüzde belirtilir.
- **YouTube araması API anahtarı gerektirir.** Anahtar yoksa/kota doluysa/offline'ken
  durum ayrı ayrı bildirilir; sahte boş sonuç döndürülmez.
- Materyal üretimi (özet/kart/test) çıkarılan metne dayanır; kaynak yoksa üretmez.
- Üretilen materyaller doğrudan müfredata girmez; kullanıcı onayından geçer (`material_drafts`).
- **P22-01 OCR yok:** taranmış PDF sayfaları `ocr_required` olarak kalır; OCR ayrı, kullanıcı doğrulamasından geçen bir aşama olarak planlanmalıdır.
- **P22-01 harici AI onayı:** PDF metni harici sağlayıcıya ancak kullanıcı açık checkbox’ı işaretlerse gönderilir; kaldırılan yerel Ollama için harici gönderim onayı istenmiyordu (eski kayıt davranışı).
- **P22-01 prompt-injection heuristiği:** bilinen şüpheli kalıpları bloklar; heuristik tam bir güvenlik duvarı değildir. Kullanıcı onayı ve kaynak citation’ı yine gereklidir.
- **P22-02 tamamlandı:** freeCodeCamp GraphQL metadata sağlayıcısı etkin (**alfa API**; endpoint/şema değişirse sağlayıcı açık hata verir, sahte veri üretmez); Microsoft Learn ve YazBel yalnızca link-only. YouTube/OpenLibrary mevcut entegrasyonları korunuyor; video indirme ve kitap içeriği kopyalama yok.
- **Doğrulanamayan siteler katalogda yok:** Testkolik, OnlineDers.org, DersNotu.net, BiDersNotu, Lise Notlarım, Maarif PDF, Türkçenin Matematiği, DersCalisiyorum, Matbaz, Özer Aydın, Kesit Python, TechPy, Kablosuz Kedi, Kirelden, GGelingo, EngLinks. Tekil doğrulama sonrası link-only olarak eklenebilir; doğrulanmadan etkinleştirilmez.
- **Link-only kaynakların sayfa/ücret doğrulaması:** Bazı kaynakların sayfa içeriği veya ücret bilgisi bu oturumda doğrulanamadı; `last_verified_at` boştur veya notta belirtilmiştir.
- **AnkiConnect yok:** Anki yalnızca resmî bağlantı olarak sunulur; kullanıcı kendi CSV/TSV kartlarını elle yönetebilir, başkalarının kartlarını çekmez.
- **Python Başlangıç rotası mevcuttur (12 konu):** Python kaynakları katalog ve sağlayıcılarda bulunur; kod çalıştırma sandbox'ı ve tam Python müfredatı henüz yoktur.

## Teknik

- **DI konteyneri yerine manuel kompozisyon kökü** (`AppServices`) kullanılıyor; tam DI konteyneri yok.
- **Sessiz `catch`** hataları gizleyebilir; kritik yollar merkezi raporlamaya taşındı, kalanlar temizlik borcu.
- **`async void`** yakalanmamış istisna riski; kalanlar olay işleyicileri.
- **`fix/pr4-review`** eski branch olarak duruyor (kullanıcı onayıyla temizlenmeli).
- Hassas veri maskeleme (`SensitiveDataRedactor`) yalnızca merkezi hata kaydı yolunda uygulanır;
  başka bir yere bilinçli olarak yazılmamalıdır.

## Arayüz doğrulaması

- **Görsel QA:** B-141 için çalışma alanı/native pencere testleri, B-143 için Billy viewport regresyon testleri eklendi; B-58, B-80 ve B-124 çalışma zamanı testleriyle doğrulandı. Kullanıcı ekran görüntüsüyle son görsel QA ayrıca yapılabilir.

## Dokümantasyon

- **Bu aşamada README.md, CHANGELOG.md ve bu dosya kodla eşitleildi (şema v41, 1064 test, uygulama 0.13.0). Diğer roadmap/audit dosyaları bu aşamada güncellenmedi.**
- Tarihsel audit/arşiv raporları 2026-12-21'de silindi (`docs/archive/`, `docs/roadmap/phases/`, eski `docs/audits/` raporları); güncel durum `PHASE_STATUS.md` ve bu dosyada izlenir. Kalan doküman haritası README'de.
- **Sürüm:** `StudyOS.App.csproj` versiyonu `0.13.0`, CHANGELOG'daki `v0.13.0` ile eşlenmiştir. Güncel durum şema (v41) / test (1064) / HEAD: bkz. `git log -1`; eski installer dosyaları kapsam dışıdır.

## İçerik kapsamı (Faz 3)

- **Yeni branşlar başlangıç içeriğidir:** TYT Felsefe, TYT Din Kültürü, AYT Fizik, AYT Kimya, AYT Biyoloji, AYT Edebiyat ve Python Başlangıç rotalarının her biri 12 konudur; tam MEB/YKS müfredatını veya tam Python müfredatını temsil etmez.
- **İngilizce sesli değerlendirme:** Mikrofon/STT olmadığından konuşma/telaffuz puanı üretilmez.

## AI öğretmen (Faz 4)

- **P4-02 retry sınırı:** Yanlış serbest metin alıştırmasında ilk yanlışta ipucu ile aynı adımda kalınır; ikinci yanlışta doğru cevap gösterilir ve ders ilerler. Quiz akışı retry'a girmez.
- **Deterministik çekirdek:** LLM quiz doğruluğu, ustalık ve mastery kararına karışmaz; offline mod kural tabanlı olarak etiketli kalır.
