# DEPENDENCY MAP

- **HEAD:** bkz. `git log -1`
- **Güncel durum:** `docs/roadmap/PHASE_STATUS.md` (Faz 0–22 + Sorbil entegrasyonu tamam; şema v39, 868 test)

## 1. Faz bağımlılıkları

| Faz | Önce gelmeli | Neden |
|---|---|---|
| 1 | 0 | Denetim bulguları olmadan sertleştirme yapılmaz |
| 2 | 1 | Arayüz/DI olmadan birleşik çekirdek test edilemez |
| 3 | 2 | AI, birleşik öğrenme verisini okumalı |
| 4 | 3 | Kalite katmanı oturum/değerlendirme ister |
| 5 | 2 | Ders etkinlikleri çekirdeğe yazılmalı |
| 6 | 5 | Dinleme/konuşma A1 temeline oturur |
| 7 | 2 | Kod görevleri öğrenme kaydı üretmeli |
| 8 | 7 | Projeler kod runner/değerlendirme ister |
| 9 | 2 | Soru/yanlış etkinlikleri çekirdeğe bağlanmalı |
| 10 | 2, 3 | Materyal çıkarımı onaylı AI akışı ister |
| 11 | 2 | Planner gerçek öğrenme verisi okumalı |
| 12 | 2 | Analytics tek kaynak ister |
| 13 | 5, 7, 9 | Bütünsel UI, akademiler oturunca |
| 14 | 2 | Yedek bütünlüğü çekirdeğe bağlı |
| 15 | 7 | Code runner güvenliği kod çalıştırma gelince |
| 16 | Tümü | Doküman gerçeği yansıtmalı |
| 17 | 1–16 | Release |
| 22 | 2, 3, 10 | Kaynak metadata/onay akışı birleşik çekirdek ve materyal akışına bağlı |

## 2. Teknik bağımlılık grafiği (kod)

```
App
 └─ DatabaseInitializer ── DatabaseMigrationService ── DatabaseSchema
      └─ DatabaseContext ── EntityRepository ── (tüm servisler)

EntityRepository
 ├─ EducationContentService ── LessonSessionService / LearningHistoryService
 ├─ StudentContextService ── EducationContentService, StudyPlanService
 ├─ AiProviderManager ── OfflineTutorService, Ollama/External provider
 ├─ SmartPlanService ── EducationContentService
 ├─ BackupService ── AttachmentStorageService
 └─ ExamAnalyticsService

MainViewModel
 ├─ DashboardViewModel
 ├─ LearningHubViewModel ── EducationContentService
 ├─ EnglishHubViewModel ── VocabularyService/EnglishSkillService
 ├─ SoftwareLabViewModel ── SoftwareLabService
 ├─ WrongBookViewModel ── WrongQuestionService
 ├─ AiTutorViewModel ── StudentContextService, AiProviderManager
 ├─ PlannerViewModel ── PlannerService, SmartPlanService
 ├─ AnalyticsViewModel ── ExamAnalyticsService, LearningHistoryService
 └─ SettingsViewModel ── BackupService
```

## 3. Faz 2'nin kritik bağımlılığı

`Unified Learning Core` şu üç şeyi **tek** yerde tanımlamalı:

1. `LearningActivity` yazma modeli
2. `TopicMastery` okuma modeli
3. `ReviewProjection` okuma modeli

Bunlar yoksa Faz 3/5/7/9/11/12 ayrı ayrı veri okur ve çelişki doğar.

## 4. Riskli bağımlılıklar

| Bağımlılık | Risk | Önlem |
|---|---|---|
| AI sağlayıcıları canlı ağ | Ortamda çalışmama | Mock/stub + offline fallback |
| YouTube API anahtarı | Ücretsiz kota | Anahtarsız arama devre dışı, dürüst mesaj |
| Kod runner | Güvenlik | Sandbox + süre/kaynak limiti |
| DPAPI | Cihaz değişimi | Anahtar yeniden girilir; veri kaybı yok |
