# Study OS — Master Denetim Raporu (FAZ 0)

- **Tarih:** 2026-12-14
- **Branch:** `main`
- **HEAD:** `7843232` — "Faz 8: Polisaj — Release doğrulama ve changelog"
- **Güncel HEAD:** (bu commit) — Faz 0–17 tamamlandı; güncel durum: `docs/roadmap/PHASE_STATUS.md`
- **Origin durumu:** `main == origin/main` (0 önde / 0 geride)
- **Çalışma ağacı:** Temiz, commit edilmemiş değişiklik yok
- **Proje sürümü (csproj):** `0.9.0`
- **Hedef framework:** `net10.0-windows10.0.19041.0` (WPF, MVVM, SQLite)
- **Şema sürümü:** `DatabaseSchema.CurrentVersion = Version25`

> Bu rapor yalnızca kod, şema, test ve build çıktısı üzerinden hazırlanmıştır.
> Önceki raporlar (PHASE_0_REPORT, STUDY_OS_TRANSFORMATION_AUDIT vb.) kanıt olarak kullanılmamıştır.

## Durum etiketleri

| Etiket | Anlamı |
|---|---|
| **DOĞRULANDI** | Kod mevcut, veriye bağlı ve otomatik testle doğrulanmış |
| **ÇALIŞIYOR** | Kod mevcut ve bağlı; otomatik test kapsamı sınırlı |
| **EKSİK** | Beklenen yetenek yok veya yalnızca kısmi |
| **SADECE UI** | Ekran/buton var ama gerçek işlev veya veri akışı yok |
| **DÜZELTİLMELİ** | Var olan davranış hatalı/tutarsız |
| **TEST EDİLMEDİ** | Kod var, otomatik test yok; canlı doğrulama gerekli |

---

## 1. Yönetici Özeti

Study OS, sıfırdan yazılacak bir iskelet değil; **olgun ama dağınık** bir uygulamadır.

Güçlü yanlar:

- 25 migration sürümü, 71 tablo, geriye dönük eklemeli migration disiplini.
- Deterministik mastery motoru (`mastery_evidence` + `LessonSessionService`) ve testleri.
- Merkezi SRS kuralı `ReviewSchedulingService` (`[1,3,7,14,30]` merdiveni).
- Yanlış soru bankası, ek görsel saklama ve manifestli yedek/geri yükleme tamamlanmış.
- 22 XAML ekran, 29 ViewModel, tasarım token testleri, responsive layout testleri.
- 59 test dosyası, **567/567 test geçiyor**.

Kritik zayıflıklar:

1. **AI öğretmen gerçek bir öğretmen değil.** `OfflineTutorProvider` anahtar kelime tabanlı; Ollama/harici sağlayıcı yalnızca tek soru-cevap. Ders oturumu, cevap değerlendirme, misconception tespiti ve öğrenme kaydı AI tarafında yok.
2. **Öğrenci bağlamı global ve kaba.** `StudentContext` yalnızca toplam sayılar (bekleyen tekrar, açık görev, kart) taşır; ders/konu bazlı filtreleme yok.
3. **Öğrenme geçmişi parçalı.** Etkinlikler `study_sessions`, `question_attempts`, `mastery_evidence`, `english_skill_events`, `lab_progress`, `lab_attempts`, `reading_sessions`, `brain_training_logs`, `habit_completions`, `ai_interactions` arasında dağılmış. Tek "LearningActivity" modeli yok.
4. **Yazılım akademisinde kod çalıştırma/derleme/test yok.** `SoftwareLabService` yalnızca adım + quiz ilerletir.
5. **TYT/AYT kapsamı dardır.** Yalnızca `tyt-matematik` (15 konu) var; Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya ve AYT yok.
6. **İngilizce dinleme/telaffuz eksik.** TTS var ama dinleme etkinliği/sorusu ve telaffuz değerlendirmesi yok.
7. **Dokümantasyon kodla çelişiyor.** README `v0.7.0` ve "360 test" diyor; csproj `0.9.0`, gerçek test 567, şema v25.

Bu nedenle önerilen sıra: **Faz 1 (mimari sertleştirme) → Faz 2 (birleşik öğrenme çekirdeği) → Faz 3 (AI öğretmen)**.
Akademiler (İngilizce/yazılım/YKS) ancak ortak çekirdek kurulduktan sonra genişletilmelidir.

---

## 2. Doğrulama Temeli

| Kontrol | Sonuç |
|---|---|
| `git status` | Temiz |
| `git rev-list --left-right --count origin/main...HEAD` | `0 0` |
| `dotnet build -c Release` | **0 hata**, 1 uyarı (`xUnit1031`, `ProfilePhase7Tests.cs:29`) |
| `dotnet build -c Debug` | **0 hata**, aynı 1 uyarı |
| `dotnet test -c Release` | **567/567 başarılı**, 0 başarısız, 0 atlanan |
| Test dosyası sayısı | 59 |
| Tablo sayısı (şemada `CREATE TABLE`) | 71 |
| Servis dosyası | 50 (alt klasörler dahil) |
| ViewModel | 29 |
| XAML View | 22 |

Not: Uyarı bir test stil uyarısıdır; derleme veya davranış hatası değildir. Faz 1'de giderilmeli.

---

## 3. Katman Envanteri

| Katman | Konum | Sorumluluk | Not |
|---|---|---|---|
| Models | `src/StudyOS.App/Models` | Seed/domain kayıtları | 16 dosya |
| Data | `src/StudyOS.App/Data` | Şema, migration, repository | 6 dosya; transaction desteği var |
| Services | `src/StudyOS.App/Services` | İş mantığı | 50 dosya; bir kısmı alt klasörde (Learning/Integration/Planning) |
| ViewModels | `src/StudyOS.App/ViewModels` | UI durumu/komut | 29 dosya |
| Views | `src/StudyOS.App/Views` | XAML | 22 ekran |
| Controls | `src/StudyOS.App/Controls` | Yeniden kullanılan UI | 55 dosya (bin/obj hariç sayım karışık) |

**Mimari gözlem:** Klasör ayrımı var; fakat ViewModel'ler servisleri doğrudan `new` ile kuruyor
(ör. `new StudentContextService(repository)`, `new ErrorService(...)`), DI konteyneri yok.
Bu, Faz 1'in ana hedefidir.

---

## 4. Modül Bazlı Bulgular

### 4.1. AI Teacher

| Alt yetenek | Durum | Kanıt / Not |
|---|---|---|
| Offline sağlayıcı | **DOĞRULANDI** | `Services/Learning/OfflineTutorService.cs`; anahtar kelime + gerçek `StudentContext` sayıları |
| Ollama sağlayıcı | **DOĞRULANDI** | `OllamaTutorProvider`; `/api/tags` kontrolü, 60 sn timeout, model parametresi |
| Harici (OpenAI uyumlu) | **DOĞRULANDI** | `ExternalTutorProvider`; 401/403/429 yönetimi |
| Sağlayıcı geri dönüşü | **DOĞRULANDI** | `AiProviderManager` offline fallback + etiket |
| API anahtarı güvenliği | **DOĞRULANDI** | DPAPI `CurrentUser`, base64; düz metin yok |
| Öğrenci bağlamı | **EKSİK** | `StudentContext` global sayılar; ders/konu bazlı seçim yok |
| Yapılandırılmış ders oturumu | **EKSİK** | `AiTutorViewModel` yalnızca Sor/Durdur/Yanıt + geçmiş |
| Cevap değerlendirme (AI) | **EKSİK** | `AnswerEvaluationService` deterministik; quiz/exercise'te kullanılıyor, AI'da yok |
| Misconception (yanlış düşünce) motoru | **EKSİK** | Kodda misconception kaydı yok |
| AI → öğrenme kaydı bağlantısı | **EKSİK** | `ai_interactions` yazılıyor; `mastery_evidence`/history ile ilişki yok |
| AI sohbet geçmişi | **DOĞRULANDI** | `ai_interactions`; temizleme onaylı |
| Prompt/cevap streaming | **TEST EDİLMEDİ** | `stream=false`; canlı model gerekir |

**Sonuç:** AI altyapısı "çok sağlayıcılı soru-cevap" seviyesinde. "Öğretmen" seviyesine çıkmak Faz 3'ün işidir.

### 4.2. Unified Learning / Mastery

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| Ders oturumu | **DOĞRULANDI** | `learning_sessions` + `LessonSessionService` |
| Kanıt tabanlı mastery | **DOĞRULANDI** | `mastery_evidence`; 14 günlük pencere, 21 gün regresyon |
| Mastery doğrulama | **DOĞRULANDI** | `VerifyMasteryAsync`; `MasteryVerificationTests` |
| Gün/ay/konu geçmişi | **DOĞRULANDI** | `LearningHistoryService`; `LearningHistoryTests` |
| Birleşik etkinlik modeli | **EKSİK** | Etkinlikler çok sayıda ayrı tabloda |
| Akademiler arası tek akış | **EKSİK** | İngilizce/yazılım/YKS kayıtları ayrı tablolarda |
| Tekrar tek merkez | **EKSİK** | `learning_review_items`, `flashcards`, `question_errors`, `legacy_review_schedule` ayrı durum tutuyor |

**Sonuç:** Konu bazlı çekirdek iyi; akademiler arası birleşik model Faz 2'nin işidir.

### 4.3. English Academy

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| A1 müfredatı | **DOĞRULANDI** | `ingilizce-a1` 18 konu, `EducationContentCatalog` |
| A2 müfredatı | **DOĞRULANDI** | `ingilizce-a2` 8 konu |
| Kelime + SRS | **DOĞRULANDI** | `VocabularyService`, `flashcards` |
| Düzensiz fiiller | **DOĞRULANDI** | `irregular_verbs` (v11) |
| Okuma + sorular | **DOĞRULANDI** | `reading_texts`, `reading_questions` (v11) |
| Yazma kontrolü | **ÇALIŞIYOR** | `WritingFeedbackService` kural tabanlı; anlam değerlendirmez |
| Konuşma | **EKSİK** | `EnglishConversationService` metin tabanlı |
| Dinleme etkinliği/sorusu | **EKSİK** | TTS var (`TtsService`), dinleme sınavı yok |
| Telaffuz değerlendirme | **EKSİK** | Mikrofon/STT yok |
| Günlük dinamik İngilizce dersi | **EKSİK** | Sabit günlük plan üreteci yok |
| Beceri olay kaydı | **DOĞRULANDI** | `english_skill_events` (v24), `EnglishSkillService` |

**Sonuç:** Gramer/kelime/okuma güçlü; dinleme/konuşma ve dinamik günlük ders eksik.

### 4.4. Software Academy

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| C# içerik yolu | **DOĞRULANDI** | `csharp-baslangic` 12 konu |
| Web içerik yolu | **DOĞRULANDI** | `web-temelleri` 8 konu |
| Algoritma laboratuvarı | **DOĞRULANDI** | `AlgorithmLabCatalog`, `lab_progress`, `lab_attempts` |
| Kod editörü | **EKSİK** | Metin alanı/ders adımı; gerçek editör yok |
| Kod derleme/çalıştırma | **EKSİK** | `SoftwareLabService` içinde `Process`/derleme yok |
| Otomatik kod testi | **EKSİK** | Test runner yok |
| Python / Oyun geliştirme | **EKSİK** | İçerik yolu yok |
| Proje tabanlı eğitim | **EKSİK** | Proje görev/teslim modeli yok |

**Sonuç:** İçerik + quiz var; "yazılım akademisi" için kod uygulama katmanı yok. Bu Faz 7/8'in işidir.

### 4.5. Exam Academy (TYT/AYT)

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| TYT Matematik | **ÇALIŞIYOR** | `tyt-matematik` 15 konu |
| Diğer TYT dersleri | **EKSİK** | Türkçe/Geometri/Fizik/Kimya/Biyoloji/Tarih/Coğrafya yok |
| AYT | **EKSİK** | AYT içerik yolu yok |
| Soru bankası | **DOĞRULANDI** | `questions`, `question_attempts` |
| Deneme/analiz | **DOĞRULANDI** | `exam_results`, `exam_subject_results`, `ExamAnalyticsService` |
| Yanlış soru defteri | **DOĞRULANDI** | `question_errors` + v10 sidecar; SRS bağlı |
| Yanlış nedeni sınıflandırma (bilgi/işlem/dikkat) | **EKSİK** | Neden listesi var; otomatik sınıflandırma yok |
| Süreli test | **ÇALIŞIYOR** | `duration_seconds` (v23) |

**Sonuç:** TYT Matematik ve soru/deneme altyapısı var; kapsam ve ders çeşitliliği Faz 9'un işidir.

### 4.6. Smart Content Center

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| PDF metin çıkarma | **DOĞRULANDI** | `PdfTextExtractionService` (PdfPig) |
| Taranmış PDF tespiti | **DOĞRULANDI** | `IsScanned`, boş metin dürüstçe bildirilir |
| OCR | **EKSİK** | Yok |
| PDF çalışma alanı | **DOĞRULANDI** | `PdfWorkspaceView`, v13 bookmark/annotation |
| PDF → materyal (özet/kart/test) | **DOĞRULANDI** | `PdfMaterialAnalyzer`, `MaterialStudyService` |
| TXT/MD materyal | **DOĞRULANDI** | `MaterialStudyService` `.txt/.md` |
| YouTube arama | **ÇALIŞIYOR** | `YouTubeService`; API anahtarı gerekir |
| YouTube URL + video notu | **DOĞRULANDI** | `YouTubeUrlParser`, v16 `topic_video_notes` |
| Altyazı işleme | **EKSİK** | Yok |
| Kullanıcı notları | **DOĞRULANDI** | `notes` (v17), `NotesView` |
| Okuma takibi | **DOĞRULANDI** | `reading_books`, `reading_sessions` (v17) |

**Sonuç:** PDF/not/okuma güçlü; OCR ve altyazı yok. Bu sınırlar kullanıcıya açıkça gösterilmeli.

### 4.7. Smart Planner

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| Günlük AI önerisi | **DOĞRULANDI** | `SmartPlanService.BuildDailySuggestionAsync`; gerçek SRS/görev verisi |
| Haftalık değerlendirme | **DOĞRULANDI** | `BuildWeeklyReviewAsync` |
| Yeniden planlama önizleme/uygulama | **DOĞRULANDI** | `PlannerViewModel.PreviewReplan/ApplyReplan` |
| Haftalık plan blokları | **DOĞRULANDI** | v19 `weekly_plan_blocks`, v21 şablonlar |
| Okul programı/boş zaman | **ÇALIŞIYOR** | `school_schedule`, `study_availability` |
| Deterministik uygulanabilirlik kontrolü | **EKSİK** | AI önerisi ile kural kontrolü ayrımı zayıf |

### 4.8. Analytics

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| Gelişim analizi sekmesi | **DOĞRULANDI** | `AnalyticsView`, `AnalyticsSmartSummaryTests` |
| AI coach sekmesi | **ÇALIŞIYOR** | `AcademicCoachDataService` gerçek veri okur; kural tabanlı |
| Deneme analizi | **DOĞRULANDI** | `ExamAnalyticsService` |
| Materyal analizi | **DOĞRULANDI** | PDF pipeline |
| Geçmiş sekmesi | **DOĞRULANDI** | `LearningHistoryService` |
| Gerçek veri kuralı | **DOĞRULANDI** | Sahte grafik/seed veri yok; boş durum var |

### 4.9. Dashboard

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| Günlük görev kartı | **DOĞRULANDI** | `MissionService`, `daily_missions` |
| Üç öğrenme alanı | **DOĞRULANDI** | `DashboardLearningAreaTests` |
| Haftalık plan özeti | **DOĞRULANDI** | `StudyPlanService.GetWeekSummaryAsync` |
| "Bugün ne çalışmalıyım?" akışı | **ÇALIŞIYOR** | Görevler + mission var; tek "başla" akışı dağınık |

### 4.10. Data / Güvenilirlik

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| Eklemeli migration | **DOĞRULANDI** | v1→v25; `MigrationTests` |
| Transaction | **DOĞRULANDI** | `EntityRepository.ExecuteInTransactionAsync` |
| Foreign key | **DOĞRULANDI** | Şemada FK'ler; `PRAGMA foreign_keys` kontrol edilmeli |
| Yedek (DB-only) | **DOĞRULANDI** | `BackupService`, `BackupTests` |
| Tam yedek (manifest + ek) | **DOĞRULANDI** | `CreateFullBackupAsync`, SHA-256 manifest |
| Geri yükleme uyumluluğu | **DOĞRULANDI** | DB-only geriye dönük |
| İzole test DB | **DOĞRULANDI** | `STUDYOS_DATABASE_PATH` |

### 4.11. UI / UX

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| Koyu tema / tasarım tokenları | **DOĞRULANDI** | `DesignTokenTests` |
| Responsive düzen | **DOĞRULANDI** | `ResponsiveLayoutTests`, `LayoutState` |
| Ekran yükleme | **DOĞRULANDI** | `WpfViewLoadTests`, `UiFlowRegressionTests` |
| Navigasyon | **ÇALIŞIYOR** | `ModuleCatalog`, `MainViewModel`; 20+ modül |
| Erişilebilirlik (klavye/odak) | **TEST EDİLMEDİ** | Otomatik test yok |
| UI performans (büyük listeler) | **TEST EDİLMEDİ** | Virtualization doğrulanmadı |

### 4.12. Güvenlik

| Alt yetenek | Durum | Kanıt |
|---|---|---|
| API anahtarı şifreleme | **DOĞRULANDI** | DPAPI |
| Ek görsel doğrulama | **DOĞRULANDI** | magic-byte PNG/JPEG |
| Kod çalıştırma izolasyonu | **UYGULANMADI (EKSİK)** | Kod çalıştırma özelliği yok; eklendiğinde sandbox zorunlu |
| Log temizliği | **TEST EDİLMEDİ** | Hassas veri loglanmıyor mu denetlenmeli |

---

## 5. Dokümantasyon Tutarsızlıkları (DÜZELTİLMELİ)

| Belge | İddia | Gerçek |
|---|---|---|
| `README.md` başlık | `Study OS v0.7.0` | csproj `0.9.0` |
| `README.md` test | `360 xUnit testi` | 567 test |
| `README.md` şema | `v1→v15` | v25 |
| `CHANGELOG.md` en üst | `v0.8.0` | 0.9.0 sürümü changelog'da yok |
| `STABILIZATION_CHANGELOG.md` | Farklı faz numaraları | Aynı faz numaraları farklı işleri anlatıyor |

Ek not: Kök dizinde 10 adet `.md` rapor var; bazıları eski fazları anlatıyor ve güncel kodla çelişiyor.
Faz 16'da tek kaynak (README + CHANGELOG + docs/) düzenine geçilmeli.

---

## 6. Öncelikli Riskler

| # | Risk | Etki | Olasılık | Önlem |
|---|---|---|---|---|
| R1 | AI "öğretmen" sanılıyor ama ders yönetmiyor | Yüksek | Yüksek | Faz 3'te öğretim oturumu + dürüst offline etiketi |
| R2 | Öğrenme geçmişi parçalı; AI/planner eksik veri görüyor | Yüksek | Yüksek | Faz 2 birleşik çekirdek |
| R3 | Kod çalıştırma yok; yazılım akademisi eksik | Yüksek | Kesin | Faz 7/8 + sandbox zorunluluğu |
| R4 | Aynı bilgi birden fazla tabloda kopyalanıyor | Orta | Yüksek | Faz 2 tek kaynak ilkesi |
| R5 | Dokümantasyon/gerçek çelişkisi | Orta | Kesin | Faz 16 + her fazda güncelleme |
| R6 | Sessiz `catch { }` hataları gizliyor | Orta | Orta | Faz 1 merkezi hata yönetimi |
| R7 | Taranmış PDF sessizce boş sonuç | Düşük | Orta | Mevcut dürüst mesaj korunmalı |

---

## 7. Faz Bağımlılıkları (özet)

```
FAZ 1 (Architecture Hardening)
   └─ FAZ 2 (Unified Learning Core)  ← kalp
        ├─ FAZ 3 (AI Teacher)
        │    └─ FAZ 4 (Teaching Quality)
        ├─ FAZ 5 → FAZ 6 (English)
        ├─ FAZ 7 → FAZ 8 (Software)
        ├─ FAZ 9 (TYT/AYT)
        ├─ FAZ 10 (Content Center)
        ├─ FAZ 11 (Planner)
        └─ FAZ 12 (Analytics)
FAZ 13 (UI) her fazda; FAZ 14/15/16 sürekli; FAZ 17 sonda.
```

---

## 8. Faz 0 Sonuç

- Mevcut sistem **çalışıyor ve test geçiyor** (567/567, 0 build hatası).
- "Tamamlanmış" özellikler ile "sadece yüzey" özellikler ayrıldı (bkz. `FEATURE_COMPLETENESS_MATRIX.md`).
- En büyük eksen: **ortak öğrenme çekirdeği** ve **gerçek AI öğretim motoru**.
- Bu fazda büyük çaplı kod değişikliği yapılmadı; yalnızca denetim belgeleri üretildi.

**Faz 1'e geçiş koşulu:** Bu raporun kullanıcı tarafından onaylanması ve Faz 1 kapsamının
(`ARCHITECTURE_REVIEW.md` + `IMPLEMENTATION_ROADMAP.md`) kabul edilmesi.
