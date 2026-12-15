# PHASE STATUS

- **Son güncelleme:** 2026-12-15
- **HEAD:** `463f421` — "Faz 0: Dokümantasyon güncellemesi (b3e2397, şema v29, 610 test)"
- **Önceki:** `b3e2397` — "Faz 7-9: Yazılım Proje Laboratuvarı ve TYT/AYT içeriği"
- **Şema:** v29
- **Test:** 610/610 (Release, 0 hata, 0 uyarı)

| Faz | Ad | Durum | Build | Test | Not |
|---|---|---|---|---|---|
| 0 | Master Audit | **COMPLETED** | 0 hata | 567/567 | `docs/audits/*` üretildi |
| 1 | Architecture Hardening | **COMPLETED** | 0 uyarı / 0 hata | 571/571 | `ErrorReporting`, `AppServices`, arayüzler, `Phase1ArchitectureTests` |
| 2 | Unified Learning Core | **COMPLETED** | 0 uyarı / 0 hata | 579/579 | Şema v26 `learning_activities`; `LearningActivityService`, `LearningProjectionService` |
| 3 | AI Teacher Core 2.0 | **COMPLETED** | 0 uyarı / 0 hata | 587 toplam (1 eski şema testi Faz 4'te düzeltildi) | Şema v27 teaching tabloları; `TeachingSessionService` + rehberli ders UI |
| 4 | AI Teaching Quality | **COMPLETED** | 0 uyarı / 0 hata | 592/592 | Uyarlanabilir zorluk, yanlış anlama toplama, rapor önerisi; `Phase4AdaptiveTests` |
| 5 | English Foundation | **COMPLETED** | 0 uyarı / 0 hata | 598/598 | Şema v28 `english_lesson_runs/steps`; günlük A1 dersi uçtan uca; `Phase5DailyEnglishTests` |
| 6 | English Advanced Skills | **COMPLETED** | 0 uyarı / 0 hata | 605/605 | Çevrimdışı diktasyon/dinleme; telaffuz ve mikrofon sınırı açıkça bildirilir; `Phase6ListeningTests` |
| 7 | Software Foundation | **COMPLETED** | 0 uyarı / 0 hata | 610/610 | `SoftwareLabService`, `AlgorithmLabCatalog`; `Phase7SoftwareTests` |
| 8 | Software Project Lab | **COMPLETED** | 0 uyarı / 0 hata | 610/610 | `SoftwareProjectService`, `SoftwareProjectCatalog`, `CodeEvaluationService`; proje gönderimi/aderste-kod tamamlama |
| 9 | TYT/AYT Academy | **COMPLETED** | 0 uyarı / 0 hata | 610/610 | 8 rota (TYT Türkçe/Geometri/Fizik/Kimya/Biyoloji/Tarih/Coğrafya, AYT Matematik), 24 konu/soru/alıştırma; `Phase9TytAytTests` |
| 10 | Smart Content Center | NOT_STARTED | — | — | Faz 2/3'e bağlı |
| 11 | Smart Planner 2.0 | NOT_STARTED | — | — | Faz 2'ye bağlı |
| 12 | Analytics 2.0 | NOT_STARTED | — | — | Faz 2'ye bağlı |
| 13 | Premium UI/UX | NOT_STARTED | — | — | Sürekli |
| 14 | Data Integrity & Backup | NOT_STARTED | — | — | Sürekli |
| 15 | Security & Privacy | NOT_STARTED | — | — | Sürekli |
| 16 | Documentation & Content | PARTIALLY_COMPLETED | — | — | Faz 7-9 raporu eklendi; geri kalan docs güncelleniyor |
| 17 | Final QA & Release | NOT_STARTED | — | — | Sonda |

## Durum sözlüğü

`NOT_STARTED` → `ANALYZING` → `PLANNED` → `IN_PROGRESS` → `IMPLEMENTED` → `TESTING` → `VERIFIED` → `COMPLETED`

Kod yazılmış olması tek başına `COMPLETED` değildir. Test + doğrulama + rapor şarttır.

## Faz 0 kanıtı

| Kontrol | Sonuç |
|---|---|
| Branch | `main` |
| `git status` | Temiz |
| Release build | 0 hata, 0 uyarı |
| Debug build | 0 hata, 0 uyarı |
| Test | 610/610 |
| Şema | v29 |

## Faz 1–6 kanıtı (2026-12-14)

| Kontrol | Sonuç |
|---|---|
| Debug build | 0 uyarı, 0 hata |
| Tam test paketi | 610/610 |
| Şema | v29 |
| Yeni tablolar | `learning_activities` (v26), `teaching_sessions/turns/evaluations` (v27), `english_lesson_runs/steps` (v28) |
| Yeni test dosyaları | `Phase1ArchitectureTests`, `Phase2UnifiedCoreTests`, `Phase3TeachingTests`, `Phase4AdaptiveTests`, `Phase5DailyEnglishTests`, `Phase6ListeningTests`, `Phase7SoftwareTests`, `Phase9TytAytTests` |

### Faz 1 — Architecture Hardening
- `Services/ErrorReporting.cs`: merkezi hata raporlama.
- `Services/AppServices.cs`: manuel kompozisyon kökü.
- Arayüzler: `IStudentContextService`, `ILearningHistoryService`, `IReviewScheduler`, `IPlanSummaryService`.
- `App.xaml.cs` bağlantısı, `MainViewModel` hizmet erişimi, kritik sessiz catch'lerin merkezi raporlamaya taşınması.

### Faz 2 — Unified Learning Core
- `learning_activities` tablosu; quiz, ders, ustalık, İngilizce beceri, yazılım laboratuvarı ve AI etkileşimlerinden yazım.
- `LearningActivityService` ve `LearningProjectionService` ile birleşik geçmiş/tekrar/ustalık okuma.

### Faz 3 — AI Teacher Core 2.0
- `teaching_sessions`, `teaching_turns`, `teaching_evaluations`.
- `TeachingContextBuilder` (deterministik ders adımları) + `TeachingAnswerEvaluator` + `TeachingSessionService`.
- AI görünümünde rehberli ders kartı: konu/zorluk seçimi, başlat/devam et/gönder/bitir, ilerleme, geri bildirim, rapor.

### Faz 4 — AI Teaching Quality
- `GetRecommendedDifficultyAsync`: gerçek ustalık ve doğruluk geçmişine dayalı öneri.
- `GetMisconceptionsAsync`: yanlış cevapların kavram bazında toplanması.
- Rapor, önerilen sonraki zorluğu ve yanlış anlama özetini içerir.

### Faz 5 — English Foundation
- Gün başına tek `english_lesson_runs` kaydı ve dört adım: kelime, okuma, konuşma (metin tabanlı), yazma.
- Adımlar gerçek tohumlanmış kelime ve A1 okuma metninden üretilir; uydurma içerik yok.
- Tamamlanan adımlar `english_skill_events` ve `learning_activities` akışına yazılır; son adımda ders kapanır.
- Konuşma değerlendirmesi yazılı kalıp kontrolüdür; mikrofon/telaffuz puanı üretilmez.
- Yazma adımı kural tabanlı `WritingFeedbackService` ile denetlenir; anlam değerlendirilmediği açıkça yazılır.

### Faz 6 — English Advanced Skills (dinleme)
- `EnglishListeningService`: okuma metinlerinden ve kelime örnek cümlelerinden gerçek diktasyon cümleleri.
- Cümle Windows yerel TTS ile okunur (çevrimdışı); TTS yoksa dürüst sınır mesajı döner.
- Değerlendirme kelime örtüşmesine dayanır; telaffuz/akıcılık puanı olmadığı hem servis hem arayüzde açıkça belirtilir.
- Denemeler `english_skill_events` ve `learning_activities` akışına yazılır.

### Faz 7 — Yazılım Vakfı
- `SoftwareLabService`, `AlgorithmLabCatalog`; kod adım/quiz ilerletme
- `Phase7SoftwareTests`: kod değerlendirme, proje gönderimi, birleşik öğrenme geçmişi, ViewModel akışları

### Faz 8 — Yazılım Proje Laboratuvarı
- `SoftwareProjectService`: proje gönderimi, başlangıç kodu/örnek çözüm/manuel tamamlama komutları
- `SoftwareProjectCatalog`: proje kataloğu
- `CodeEvaluationService`: regex tabanlı kod desen değerlendirmesi
- `SoftwareLabViewModel`: `_activeProjectKey` hatası düzeltildi; `LoadAsync`/`OnSelectedProjectChanged` IsBusy kilidi giderildi

### Faz 9 — TYT/AYT Akademi
- `EducationContentCatalog`: 8 yeni TYT/AYT rotası (TYT Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya; AYT Matematik) + 24 özgün konu/soru/alıştırma
- `SubjectStrategy`: TYT/AYT rotaları için öğretim strateji eşlemeleri genişletildi
- `EducationContentService`: `QuizQuestionItem.CorrectOption` eklendi; `MapQuestion` veritabanından `correct_option` mapleniyor
- `SoftwareLearningView.xaml`: `NullToVisibility` ve `InverseBoolToVisibility` dönüştürücüleri eklendi
- `Phase9TytAytTests`: TYT/AYT rotaları, konular, quiz, öğretim oturumu ve yanlış defteri entegrasyon testleri

