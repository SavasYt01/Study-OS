# Architecture Review — Study OS

- **HEAD:** `7843232`
- **Güncel HEAD:** (bu commit) — Faz 0–17 tamamlandı; güncel durum: `docs/roadmap/PHASE_STATUS.md`
- **Kapsam:** Katmanlar, bağımlılıklar, veri modeli, hata yönetimi, test edilebilirlik
- **Amaç:** Faz 1 (Architecture Hardening) için somut hedefler çıkarmak

---

## 1. Mevcut Mimari Özeti

```
StudyOS.App (WinExe, net10.0-windows)
├── App.xaml(.cs)             Uygulama başlangıcı, global hata yakalama
├── MainWindow.xaml(.cs)
├── Data/
│   ├── DatabaseContext         SQLite bağlantı üretimi
│   ├── DatabaseInitializer     Yol çözümü + başlatma
│   ├── DatabaseMigrationService v1→v25 sıralı migration
│   ├── DatabaseSchema          Şema script'leri
│   └── EntityRepository        Dinamik SQL erişimi + transaction
├── Models/                     Domain/seed kayıtları
├── Services/                   İş mantığı (50 dosya)
│   ├── Learning/               Öğrenme çekirdeği (mastery, ders, bağlam)
│   ├── Integration/            AI sağlayıcıları, YouTube, OpenLibrary
│   └── Planning/               SmartPlanService
├── ViewModels/                 UI durumu (29 dosya)
└── Views/                      XAML (22 ekran)
```

**Değerlendirme:** Katman ayrımı isimlendirme düzeyinde doğru. Fakat bağımlılık yönü
gevşek: ViewModel'ler servisleri doğrudan örnekliyor, servisler başka servisleri `new` ile
kuruyor. DI konteyneri ve arayüz soyutlaması yok.

---

## 2. Bağımlılık ve DI Durumu

| Bulgu | Kanıt | Etki |
|---|---|---|
| DI konteyneri yok | csproj'da `Microsoft.Extensions.DependencyInjection` yok | Test edilebilirlik ve yaşam süresi yönetimi zayıf |
| VM'ler servisleri `new`'liyor | `new StudentContextService(repository)`, `new EducationContentService(repository)` | Değiştirme/mock zor |
| Servis içinde servis kurulumu | `StudentContextService` → `new EducationContentService`, `new StudyPlanService` | Gizli bağımlılık, döngü riski |
| Sabit global durum | `AiProviderManager` içinde `new OfflineTutorProvider()` | Sağlayıcı enjeksiyonu zor |
| Singleton benzeri paylaşımlar | `TtsService`, `LayoutState` | Yaşam süresi net değil |

**Faz 1 hedefi (P1):** Minimal DI (Microsoft.Extensions.DependencyInjection veya basit
factory) + arayüzler (`ILearningHistoryService`, `IStudentContextService`,
`IReviewScheduler`, `IPlanService`). Mevcut sınıflar korunur, arayüz eklenir.

---

## 3. Veri Modeli ve Birleşik Çekirdek

### 3.1. Mevcut tablo aileleri (71 tablo)

| Aile | Örnek tablolar | Sorumluluk |
|---|---|---|
| Planlama | `study_tasks`, `weekly_plan_blocks`, `plan_templates`, `study_availability`, `school_schedule` | Görev/plan |
| İçerik | `content_tracks`, `content_topics`, `lesson_exercises`, `lesson_quiz_map` | Müfredat |
| Soru | `questions`, `question_attempts`, `exam_results`, `question_errors` | Soru/deneme/yanlış |
| Öğrenme | `learning_sessions`, `mastery_evidence`, `daily_missions`, `topic_progress` | Mastery/görev |
| Tekrar | `learning_review_items`, `learning_review_events`, `review_history`, `flashcards`, `legacy_review_schedule` | SRS |
| İngilizce | `english_skill_events`, `reading_texts`, `reading_questions`, `irregular_verbs` | Beceri/okuma |
| Yazılım | `lab_progress`, `lab_attempts` | Algoritma lab |
| Materyal | `library_items`, `pdf_*`, `notes`, `reading_books/sessions` | İçerik merkezi |
| AI | `ai_interactions` | Sohbet |
| Diğer | `habits`, `reminders`, `brain_training_logs`, `achievements` | Yan modüller |

### 3.2. Parçalanma bulgusu

Aynı öğrenme olayı farklı tablolarda farklı şekillerde tutuluyor:

- Süre/oturum: `study_sessions` vs `learning_sessions`
- Doğru/yanlış: `question_attempts` vs `mastery_evidence` vs `learning_review_events`
- Dil becerisi: `english_skill_events` (ayrı)
- Kod: `lab_attempts` (ayrı)
- Okuma: `reading_sessions` (ayrı)
- AI: `ai_interactions` (ayrı)

**Sonuç:** "Birleşik LearningActivity" yok. `LearningHistoryService` bu tabloları
kısmen birleştiriyor ama yazma tarafında tek kaynak yok.

**Faz 2 hedefi:** Tek `learning_activities` yazma modeli + mevcut tablolara **eklemeli**
köprü (view veya ilişki). Eski tablolar silinmez; yeni model üzerinden okunur.

### 3.3. SRS çokluğu

`ReviewSchedulingService` merkezi kural sağlıyor; ancak durum bilgisi 4 yerde:

- `learning_review_items` (konu tekrarı)
- `flashcards` (kelime)
- `question_errors` (yanlış soru)
- `legacy_review_schedule` (eski)

Bu bilinçli bir geçiş olabilir; fakat çelişkili ilerleme riski taşır.
Faz 2'de tek "review projection" ile okunmalı, yazma kuralı `ReviewSchedulingService`'te kalmalı.

---

## 4. Eşzamanlılık ve İş Parçacığı

| Bulgu | Kanıt | Etki |
|---|---|---|
| `async void` kullanımı | 5 yerde | Yakalanmamış istisna riski |
| Sessiz `catch { }` | 14 yerde | Hata gizleme |
| `SafeAsync` fallback | Öğrenci bağlamı hata yutuyor | Bağlam sessizce eksik kalır |
| UI thread kilidi | Uzun AI/dosya işlemleri `await` ile; iyi | Genelde doğru |
| CancellationToken | Servislerde kısmi | Uzun işlemlerde eksik |

**Faz 1 hedefi:** Sessiz catch'leri merkezi log'a bağla; `async void` yalnızca event
handler'da bırak; kritik sorgularda `CancellationToken` zorunlu.

---

## 5. Hata Yönetimi

Mevcut:

- `App.OnDispatcherUnhandledException` → `StartupDiagnostics.TryLogAsync` + MessageBox.
- `EntityRepository.LogErrorAsync` → `app_errors`.
- Servislerde `RunGuardedAsync` benzeri sarmalayıcılar (kısmi).

Eksik:

- Kullanıcıya gösterilen mesajlar ile teknik log ayrımı her yerde tutarlı değil.
- Bazı servisler hatayı yutup boş liste döndürüyor (ör. `StudentContextService`).
- Yeniden deneme (retry) politikası yok (AI/ağ için).

**Faz 1 hedefi:** `IErrorReporter` + standart kullanıcı mesajı; AI/ağ için sınırlı retry.

---

## 6. Test Edilebilirlik

| Gözlem | Durum |
|---|---|
| 59 test dosyası, 567 test | Güçlü |
| Servisler büyük ölçüde test edilebilir | İyi |
| VM'ler servisleri `new`'liyor | Mock zor |
| Canlı ağ testleri yok (mock/stub) | Doğru yaklaşım |
| UI testleri yükleme/regresyon düzeyinde | Orta |
| Migration testleri kapsamlı | Güçlü |

**Faz 1 hedefi:** Servis arayüzleri sayesinde VM testlerinde fake servis kullanımı.

---

## 7. God Class / Büyüklük

| Dosya | Boyut | Not |
|---|---|---|
| `EducationContentCatalog.cs` | 132 KB | İçerik; veri olduğu için kabul edilebilir ama ayrılabilir |
| `EducationContentService.cs` | 54 KB | Çok sorumluluk: içerik + quiz + review + history |
| `LearningHubViewModel.cs` | 51 KB | Ders + quiz + review + history tek VM'de |
| `ModuleViewModel.cs` | 47 KB | Genel CRUD |
| `DashboardViewModel.cs` | 39 KB | Görev + oturum + mission + alanlar |
| `BackupService.cs` | 28 KB | DB + ek + manifest; bölünebilir |

**Faz 1 hedefi:** Yalnızca riskli olanları böl (EducationContentService → content/quiz/review).
Davranış değişmeden yapılmalı.

---

## 8. Mimari Karar Önerileri (Faz 1)

1. **DI + arayüzler** (P1): Mevcut sınıflar korunur; `App` içinde tek kompozisyon kökü.
2. **Merkezi hata raporlama** (P1): Sessiz catch yasağı; log + kullanıcı mesajı.
3. **SRS tek okuma projeksiyonu** (P1): Yazma `ReviewSchedulingService`, okuma tek servis.
4. **`async void` temizliği** (P2): Event handler dışında yasak.
5. **Test çiftlikleri** (P2): Fake repository ile VM testleri.
6. **God class bölme** (P3): Davranış korunarak, parça parça.

---

## 9. Faz 1 Kabul Kriterleri (öneri)

- `dotnet build -c Release` 0 hata, 0 uyarı.
- Mevcut 567 test korunur; yeni DI/hata testleri eklenir.
- Hiçbir ekran davranışı bozulmaz (WpfViewLoadTests + UiFlowRegressionTests).
- Veritabanı şeması değişmez (Faz 1 veri değişikliği yapmaz).
- Dokümantasyon: `docs/roadmap/phases/phase-01-architecture/` doldurulur.
