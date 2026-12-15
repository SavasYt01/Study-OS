# Faz 1–6 Uygulama Raporu

- **Tarih:** 2026-12-14
- **Branch:** `main`
- **Başlangıç HEAD:** `7843232` (14 Aralık'ta `aeba8c9` ile commit'lendi)
- **Kapanış HEAD:** `463f421`
- **Sonuç:** Build 0 uyarı / 0 hata, tam test paketi **605/605**, şema **v28**.

Bu rapor Faz 1–6'nın gerçekte ne yaptığını, hangi sınırların bilinçli olarak
korunduğunu ve hangi doğrulamaların çalıştırıldığını kaydeder.

## Faz 1 — Architecture Hardening

**Amaç:** Dağınık servis kurulumunu tek noktaya toplamak, kritik sessiz hataları
görünür kılmak, mevcut ViewModel'leri yeniden yazmadan arayüz eklemek.

**Değişenler**
- `Services/ErrorReporting.cs`: merkezi hata raporlama.
- `Services/AppServices.cs`: manuel kompozisyon kökü.
- `IStudentContextService`, `ILearningHistoryService`, `IReviewScheduler`, `IPlanSummaryService`.
- `App.xaml.cs` bağlantısı.
- `MainViewModel`: opsiyonel `AppServices` parametresi, `_errors`, `Services`.
- Kritik sessiz `catch` blokları merkezi raporlamaya taşındı.

**Doğrulama:** `Phase1ArchitectureTests`; build 0 uyarı; ilk faz sonunda 571 test.

## Faz 2 — Unified Learning Core

**Amaç:** Farklı modüllerin ürettiği öğrenme olaylarını tek akışta toplamak.

**Şema v26:** `learning_activities` (eklemeli).
**Değişenler**
- `LearningActivityService`: idempotent anahtarla yazma, son etkinlikleri okuma.
- `LearningProjectionService`: birleşik tekrar/ustalık/etkinlik okuma.
- Yazım noktaları: quiz cevapları, ders başlangıç/bitiş, ustalık kanıtı,
  İngilizce beceri olayları, yazılım laboratuvarı denemeleri, AI etkileşimleri.

**Doğrulama:** `Phase2UnifiedCoreTests`; şema sürümü testi `DatabaseSchema.CurrentVersion`
üzerinden yapılır hale getirildi.

## Faz 3 — AI Teacher Core 2.0

**Amaç:** AI sohbetinden gerçek, adım adım öğretim oturumuna geçmek.

**Şema v27:** `teaching_sessions`, `teaching_turns`, `teaching_evaluations` (eklemeli).
**Değişenler**
- `TeachingContextBuilder`: kavram → örnek → kurallar → alıştırma → quiz → özet.
- `TeachingAnswerEvaluator`: deterministik cevap değerlendirmesi.
- `TeachingSessionService`: oturum, tur, değerlendirme, rapor.
- `AiTutorView`: konu/zorluk seçimi, başlat/devam et/gönder/bitir, ilerleme,
  geri bildirim ve rapor kartı.

**Doğrulama:** `Phase3TeachingTests` (8 test). `NextTurnIndex` await hataları ve
XAML ters-bool bağlaması düzeltildi.

## Faz 4 — AI Teaching Quality

**Amaç:** Öğretimi öğrencinin gerçek geçmişine uyarlamak.

**Değişenler**
- `GetRecommendedDifficultyAsync`: gerçek ustalık ve doğruluk geçmişine dayalı öneri.
- `GetMisconceptionsAsync`: yanlış cevapların kavram bazında toplanması.
- Rapor, önerilen sonraki zorluğu ve yanlış anlama özetini içerir.

**Doğrulama:** `Phase4AdaptiveTests` (5 test). Faz 2/3 şema testleri güncel sürüme bağlandı.

## Faz 5 — English Foundation

**Amaç:** A1 seviyesinde gerçek içerikten üretilen günlük ders akışı.

**Şema v28:** `english_lesson_runs`, `english_lesson_steps` (eklemeli).
**Değişenler**
- `DailyEnglishLessonService`: gün başına tek kayıt; dört adım:
  kelime, okuma, konuşma (metin tabanlı), yazma.
- Kelime adımı gerçek tohumlanmış kartlardan (vadesi gelenler öncelikli).
- Okuma adımı gerçek A1 okuma metninden.
- Konuşma adımı `EnglishConversationService` kalıp kontrolü.
- Yazma adımı `WritingFeedbackService` kural tabanlı kontrolü.
- Her tamamlanan adım `english_skill_events` ve `learning_activities` akışına yazılır.
- Son adımda ders `completed` olur ve birleşik etkinlik kaydı üretilir.
- `EnglishHubView`: "Günlük Ders" sekmesi varsayılan sekme.

**Dürüst sınırlar**
- Konuşma metin tabanlıdır; mikrofon, ses kaydı ve telaffuz puanı yoktur.
- Yazma kontrolü anlam değerlendirmez; yalnızca büyük harf/noktalama gibi kuralları denetler.
- İçerik yoksa adım uydurulmaz; mevcut içerikle sınırlı kalır.

**Doğrulama:** `Phase5DailyEnglishTests` (6 test).

## Faz 6 — English Advanced Skills (dinleme)

**Amaç:** Dinleme becerisini çevrimdışı ve dürüst biçimde çalıştırmak.

**Değişenler**
- `EnglishListeningService`: okuma metinlerinden ve kelime örnek cümlelerinden
  gerçek diktasyon cümleleri üretir.
- Cümle Windows yerel TTS (SAPI) ile okunur; internet gerekmez.
- Değerlendirme kelime örtüşmesine dayanır (eşik %80).
- Denemeler `english_skill_events` ve `learning_activities` akışına yazılır.
- `EnglishHubView`: "Dinleme" sekmesi, cümle seçimi, dinletme, cevap kontrolü.
- Hem servis sabitinde hem arayüzde sınır bildirimi:
  telaffuz/akıcılık puanı üretilmez, mikrofon kullanılmaz.

**Dürüst sınırlar**
- Diktasyon, konuşma değerlendirmesi değildir.
- TTS yoksa alıştırma yazarak sürdürülür; sistem bunu açıkça söyler.
- Doğal konuşma kalitesi Windows SAPI sesleriyle sınırlıdır.

**Doğrulama:** `Phase6ListeningTests` (7 test).

## Son doğrulama

| Kontrol | Komut | Sonuç |
|---|---|---|
| Debug build | `dotnet build StudyOS.sln -c Debug` | 0 uyarı, 0 hata |
| Tam test | `dotnet test StudyOS.sln -c Debug --no-build` | 605/605 başarılı, 0 atlanan |
| Şema | `DatabaseSchema.CurrentVersion` | v28 |

## Kapsam dışı / sonraki fazlar

- Yazılım akademisi (Faz 7/8) bu çalışmada değiştirilmedi.
- TYT/AYT (Faz 9), planlayıcı (Faz 11), analitik (Faz 12) ve UI/UX (Faz 13) sonraki fazlarda.
- README/CHANGELOG güncellemesi Faz 16 borcu olarak duruyor.
