# KNOWN LIMITATIONS

- **HEAD:** `85b8b02` + uncommitted P22-01 çalışma dosyaları — şema v37, 787 test
- **Kural:** Bu sınırlar kullanıcıya dürüstçe gösterilmeli; "tamamlandı" gibi sunulmamalı.

## AI

- **Offline öğretmen LLM değildir.** Anahtar kelime + gerçek veri sayılarıyla kısa yanıt üretir.
  Rehberli ders adımları (`TeachingSessionService`) ve cevap değerlendirmesi
  (`TeachingAnswerEvaluator`) kural tabanlıdır; LLM gibi serbest ders anlatmaz.
- **Ollama** yalnızca yerel model çalışıyorsa ve model yüklüyse çalışır. Model yoksa yanıt gelmez.
- **Harici sağlayıcı** API anahtarı ve ücret/kota gerektirir. Ücretsiz garanti yoktur.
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
- **Python ve oyun geliştirme yolu yok.**
- **Proje laboratuvarı** (Faz 8) adım tamamlamayı kural tabanlı + Roslyn denetimiyle değerlendirir; kodu çalıştırmaz.

## TYT/AYT

- Yalnızca **TYT Matematik** (15 konu) mevcuttı; **Faz 9 ile 8 yeni rota eklendi**: TYT Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya ve AYT Matematik (24 konu/soru/alıştırma).
- Diğer TYT dersleri (Felsefe, Din Kültürü) ve AYT'nın diğer dalları henüz eklenmemiştir.
- Yanlış nedeni kullanıcı seçimiyle kaydedilir; otomatik sınıflandırma yoktur.

## İçerik

- **OCR yok.** Taranmış PDF'lerde metin çıkarılamaz; sistem bunu dürüstçe bildirir (`LimitsNotice`).
- **YouTube altyazı işleme yok**; aynı bildirimle arayüzde belirtilir.
- **YouTube araması API anahtarı gerektirir.** Anahtar yoksa/kota doluysa/offline'ken
  durum ayrı ayrı bildirilir; sahte boş sonuç döndürülmez.
- Materyal üretimi (özet/kart/test) çıkarılan metne dayanır; kaynak yoksa üretmez.
- Üretilen materyaller doğrudan müfredata girmez; kullanıcı onayından geçer (`material_drafts`).
- **P22-01 OCR yok:** taranmış PDF sayfaları `ocr_required` olarak kalır; OCR ayrı, kullanıcı doğrulamasından geçen bir aşama olarak planlanmalıdır.
- **P22-01 harici AI onayı:** PDF metni harici sağlayıcıya ancak kullanıcı açık checkbox’ı işaretlerse gönderilir; yerel Ollama için harici gönderim onayı istenmez.
- **P22-01 prompt-injection heuristiği:** bilinen şüpheli kalıpları bloklar; heuristik tam bir güvenlik duvarı değildir. Kullanıcı onayı ve kaynak citation’ı yine gereklidir.
- **P22-02+ pending:** Microsoft Learn/freeCodeCamp/YazBel/YouTube/OpenLibrary gibi yeni resmî API sağlayıcıları ve lise/dil/yazılım site katalogları bu çalışmada etkinleştirilmedi; doğrulanmamış scraping yazılmadı.

## Teknik

- **DI konteyneri yerine manuel kompozisyon kökü** (`AppServices`) kullanılıyor; tam DI konteyneri yok.
- **Sessiz `catch`** hataları gizleyebilir; kritik yollar merkezi raporlamaya taşındı, kalanlar temizlik borcu.
- **`async void`** yakalanmamış istisna riski; kalanlar olay işleyicileri.
- **`fix/pr4-review`** eski branch olarak duruyor (kullanıcı onayıyla temizlenmeli).
- Hassas veri maskeleme (`SensitiveDataRedactor`) yalnızca merkezi hata kaydı yolunda uygulanır;
  başka bir yere bilinçli olarak yazılmamalıdır.

## Dokümantasyon

- README/CHANGELOG/ACCEPTANCE_CRITERIA/PHASE_STATUS tutarlıdır (0.12.0, 756 test, şema v35).
- `docs/archive/` altındaki tarihi raporlar (PHASE_0_REPORT vb.) **güncel değildir**; bilinçli olarak arşivlendi.
- `docs/roadmap/phases/` altında yalnızca faz 0–6 uygulama dokümanı vardır; faz 7–19 ve faz 21 kanıtı
  test dosyaları ve `PHASE_STATUS.md` üzerinden izlenir.
