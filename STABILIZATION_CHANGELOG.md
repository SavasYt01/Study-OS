# STABILIZATION CHANGELOG — Study OS Full Audit (2026-12-08)

Tüm değişiklikler yerel working tree'de; **commit/push yapılmadı** (kullanıcı talimatı bekliyor).

## Düzeltmeler (kronolojik uygulama sırası)

### 1. Çalışmayan özellikler (P1)
- `EnglishHubViewModel` + `EnglishHubView.xaml`: `HasCurrentCard` bool sinyali eklendi; Aktif Kart paneli (İngilizce çalışma/tekrar oturum kartı) **ilk kez görünür oldu**.
- `PlannerViewModel` + `PlannerView.xaml`: `HasDurationComparison` eklendi; "Süre dengesi" satırı görünüyor.

### 2. Veri akışı / SRS tutarlılığı (P1)
- `WrongQuestionService.SyncLegacyScheduleAsync`: `learning_review_items.due_at` artık UTC standardıyla yazılıyor (`ToUtcText()`); UTC karşılaştırması (`CURRENT_TIMESTAMP`) ile tutarlı.
- `ModuleViewModel` (EnsureLegacyReviewDefaults + legacy schedule): `next_review_at` yazımları `DateTime.Now`'a çevrildi — `date('now','localtime')` filtreleriyle aynı standart.
- `EducationContentService.GetDueReviewsAsync`: linkli yanlış defteri kayıtları `NOT EXISTS question_error_review_links` filtresiyle dışlandı → tekrar listesi artık rozet sayacıyla birebir; çift kayıt yok.
- `AcademicCoachService`: `date(completed_at, 'localtime')` — koç ile AchievementService artık aynı yerel günü kullanıyor.

### 3. Veri bütünlüğü + işlevsellik (P2)
- `EntityRepository`: `ExecuteInTransactionAsync<T>` generic overload.
- `ExamAnalyticsService.AddExamAsync`: deneme + ders kırılımı tek transaction'da.
- `ExamAnalyticsViewModel.RemoveSubjectRow` → `ExamSubjectInput` parametreli; `AnalyticsView` YKS formuna "Kaldır" butonu.
- `MaterialStudyViewModel` / `ExamAnalyticsViewModel` / `AcademicCoachViewModel`: `IsBusy`→`IsIdle`, `IsCoachBusy`→`IsCoachIdle` (ters semantik giderildi).

### 4. Binding ve kontrol düzeltmeleri (P2/P3)
- `FocusView.xaml`, `ResourceCatalogView.xaml`: 11 `Run.Text` binding'e `Mode=OneWay`.
- `InlineError.xaml`: varsayılan glyph artık gösteriliyor (çelişen Visibility binding kaldırıldı).
- `OnboardingWindow.xaml`: ilerleme çubuğu `Maximum=5` — son adımda dolu bitiyor.
- `LearningHubViewModel`: `Choices` yeniden atamasında PropertyChanged.

### 5. Dead code temizleme (P2)
- `HabitModels.cs`: `HabitCompletion` record silindi — hiç kullanılmıyordu.
- `AttachmentStorageService.cs`: `AbsolutePath()` metodu silindi — hiçbir yerde çağrılmıyordu.

## Doküman değişiklikleri
Yeni: `FULL_AUDIT_REPORT.md`, `BUG_TRACKER.md`, `DEAD_CODE_REPORT.md`, `UI_UX_AUDIT.md`, `PERFORMANCE_AUDIT.md`, `TEST_COVERAGE_REPORT.md`, bu dosya.

## Doğrulama kaydı
- Denetim öncesi taban: Release build 0/0, test 360/360.
- Düzeltmeler sonrası: `dotnet clean` → `dotnet build -c Release` → **0 uyarı / 0 hata**; `dotnet test -c Release` → **360/360**.
- Dead code temizleme sonrası: `dotnet build -c Release` → **0 uyarı / 0 hata**; `dotnet test -c Release` → **360/360**.
- Bir turda görülen `BG1002 (ModuleView.baml)` hatası stale `obj/` kaynaklıydı; clean sonrası yok — kod hatası değil.

## Yapılmayanlar (açıkça)
- commit/push yok. Kullanıcı verisi/üretim DB dokunulmadı. Geçmiş SRS kayıtlarının toplu UTC düzeltmesi (BUG-014) kullanıcı kararı bekliyor.
