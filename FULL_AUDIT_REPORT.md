# FULL AUDIT REPORT — Study OS (2026-12-08)

**Kapsam:** Tüm `src/StudyOS.App` (Data, Services, ViewModels, Views, Controls, Converters, Resources), `tests/StudyOS.Tests`, csproj/global.json, dokümantasyon. Denetim yöntemi: satır satır kod okuma (3 paralel denetim: XAML/binding, iş mantığı/SQLite, dead code) + build/test doğrulaması + statik tarama (async void, .Result/.Wait, Thread.Sleep, boş catch, timer lifecycle, date('now') karışıklığı).

**Ön durum:** `main` @ `2dd50a9`, 39 commit'siz dosya (Faz 6+7). **Hiçbir kullanıcı değişikliği silinmedi; reset/clean/checkout yapılmadı; commit/push yapılmadı.**

**Son durum:** Release build **0 uyarı / 0 hata**, testler **360/360** (Faz 7 sonrası 360 → denetim düzeltmeleri sonrası 360; tüm düzeltmeler mevcut testleri bozmadı, ui-flow/migration regresyonları yeşil).

---

## 1. Düzeltilen bulgular (doğrulanmış)

| ID | Öncelik | Kategori | Konum | Sorun | Düzeltme |
|---|---|---|---|---|---|
| BUG-001 | **P1** | Binding / çalışmayan özellik | `Views/EnglishHubView.xaml:495` | `Visibility="{Binding CurrentCard, Converter=BoolToVisibility}"` — BooleanToVisibilityConverter bool olmayan nesneyi Collapsed sayar → **İngilizce aktif kart paneli hiç görünmüyordu** | `EnglishHubViewModel.HasCurrentCard` (bool, OnCurrentCardChanged bildirimi) eklendi; binding bu property'ye bağlandı |
| BUG-002 | **P1** | Binding / çalışmayan özellik | `Views/PlannerView.xaml:95` | Aynı kök neden: `DurationComparison` (nesne) bool converter'a verilmiş → "Plan/gerçek süre dengesi" satırı hiç görünmüyordu | `PlannerViewModel.HasDurationComparison` eklendi; binding düzeltildi |
| BUG-003 | **P1** | Veri / SRS çelişkisi | `Services/WrongQuestionService.cs` (SyncLegacyScheduleAsync) | `learning_review_items.due_at` **yerel** zaman yazılıyordu; `GetDueReviewsAsync` `due_at <= CURRENT_TIMESTAMP` (UTC) ile okuyor → yerel yazılan kayıtlar ~3 saat geç vadeye giriyordu | `ToUtcText()` yardımcısı eklendi; learning_review_items'e UTC yazılır. `question_errors`/`flashcards` next_review_at yerel kuralı korunur (filtreler `date('now','localtime')` ile tutarlı) |
| BUG-004 | **P1** | Veri / SRS çelişkisi | `ViewModels/ModuleViewModel.cs:1022,1087` | `next_review_at`'a **UTC** yazılıyordu; okuyan filtreler `date('now','localtime')` → gün sınırında kayıt bir gün kayıyordu; Vocabulary/WrongQuestion servisleri yerel yazıyor, aynı sütun iki standart | Yazımlar `DateTime.Now`'a çevrildi; sütun başına tek standart |
| BUG-005 | **P1** | Veri / tekrar listesi | `Services/EducationContentService.cs` (GetDueReviewsAsync) | Linkli yanlış defteri kayıtları hem `learning_review_items` hem `legacy_review_schedule` kaydıyla **iki kez** listeleniyordu; rozet sayacı (`GetPendingReviewCountsAsync`) ise linkli kayıtları dışlıyordu → liste ≠ sayaç | `GetDueReviewsAsync`'a `NOT EXISTS question_error_review_links` filtresi eklendi (sayacıyla hizalı); çift kayıt engellendi |
| BUG-006 | **P1** | Veri / koç | `Services/AcademicCoachService.cs:55` | `completed_at` UTC yazılıyor, koç ham `date(completed_at)` ile karşılaştırıyordu → 00:00–03:00 arası tamamlanan görevler koçta önceki güne düşüyordu (AchievementService zaten `'localtime'` kullanıyor) | `date(completed_at, 'localtime')` yapıldı; iki servis artık aynı "bugün"i görüyor |
| BUG-007 | **P2** | Veri bütünlüğü | `Services/ExamAnalyticsService.cs` (AddExamAsync) | Deneme + ders kırılımı transaction'sız yazılıyordu; orta adım hatasında kırılımsız deneme kalıyordu | `ExecuteInTransactionAsync`'a sarıldı; `EntityRepository`'ye generic `Task<T>` overload eklendi |
| BUG-008 | **P2** | Çalışmayan işlev | `ViewModels/ExamAnalyticsViewModel.cs:172` + `Views/AnalyticsView.xaml` | `RemoveSubjectRowCommand` hiçbir XAML'de bağlı değildi → eklenen ders satırı UI'dan silinemiyordu | Komut `ExamSubjectInput` parametresine çevrildi; YKS formuna "Kaldır" butonu bağlandı |
| BUG-009 | **P2** | Binding / risk | `Views/FocusView.xaml:137-140`, `Views/ResourceCatalogView.xaml:129-144` | `Run.Text` (varsayılan TwoWay) salt-okunur `record` property'lerine bağlanmış → kurulumda binding hatası | 11 binding'e `Mode=OneWay` eklendi (Dashboard/Analytics'teki bilinçli desenle hizalandı) |
| BUG-010 | **P2** | Bakım tuzağı | `MaterialStudyViewModel`, `ExamAnalyticsViewModel`, `AcademicCoachViewModel` | `IsBusy => !IsLoading` ters semantik; yeni komut/kişi hataya çok açık (bugün çift terslemeyle kazara doğru) | `IsBusy`→`IsIdle`, `IsCoachBusy`→`IsCoachIdle` yeniden adlandırıldı (XAML etkisi yok) |
| BUG-011 | **P3** | Kontrol tasarımı | `Controls/InlineError.xaml:16-19` | `TargetNullValue` glyph asla gösterilemiyordu (Visibility binding null'da Collapsed) | Visibility binding kaldırıldı; varsayılan glyph artık çalışıyor |
| BUG-012 | **P3** | UX | `Views/OnboardingWindow.xaml:36` | `Maximum=6`, StepIndex 1–6 → son adımda bar 5/6'da kalıyordu | `Maximum=5` (step 6 = tam dolu) |
| BUG-013 | **P3** | Binding | `ViewModels/LearningHubViewModel.cs:301` | `Choices` yeniden atanınca PropertyChanged yok → ileride UI eski seçenekleri gösterirdi | `OnPropertyChanged(nameof(Choices))` eklendi |

## 2. Doğrulanmış ama düzeltilmeyen (bilinçli karar / riskli)

| ID | Öncelik | Konum | Bulgu | Neden düzeltilmedi |
|---|---|---|---|---|
| BUG-014 | P2 | `learning_review_items` genelinde | Tabloda iki standart geçmiş kayıt var (eski yerel yazımlar); standart düzeltmesi yalnızca yeni yazımları etkiler | Geçmiş kayıtları topluca UTC'ye çevirmek kullanıcı verisine dokunmak demek; riskli. Açık veri düzeltme kararı kullanıcıya bırakıldı |
| BUG-015 | P2 | `PdfWorkspaceView.xaml.cs:122,208` | `async void` fare olay işleyicileri; istisna süreci düşürebilir | Canvas etkileşimi için yaygın desen; App.xaml.cs'te global `OnDispatcherUnhandledException` var. Refactor riski > faydası; işaretli |
| BUG-016 | P2 | `BackupService.cs:440-475` | Koruyucu yedek quiescence gate dışında; restore sonrası migrasyon kilitleme penceresi | Mevcut rollback mekanizması hatada devrede; dokunma riski yüksek. Kapsamlı restore refactor'u ayrı iş |

## 3. Temizlenen Dead Code

| ID | Konum | Öğe | Durum |
|---|---|---|---|
| DC-001 | `Models/HabitModels.cs:82` | `HabitCompletion` record | ✅ Silindi — hiç kullanılmıyordu, servisler Dictionary tabanlı |
| DC-002 | `AttachmentStorageService.cs:148` | `AbsolutePath()` metodu | ✅ Silindi — hiçbir yerde çağrılmıyordu |

## 4. Temiz çıkan alanlar (olumlu doğrulama)

- **Net formülü** (`correct - wrong/4.0`) üç kullanım noktasında da tutarlı (ExamAnalyticsService ×2, ModuleCatalog).
- **SRS merdiveni** (`ReviewSchedulingService.Ladder = [1,3,7,14,30]`) tek kaynak; üç servis aynı `Schedule()`'ı kullanıyor.
- **Backup/Restore** mimarisi sağlam: VACUUM INTO, sürüm doğrulama, ileri sürüm reddi, atomik `File.Replace`, koruyucu yedek + rollback, zip-slip koruması, SHA-256 manifest, `DatabaseFileGate` quiescence.
- **SQL injection kapalı**: kullanıcı girdisi her yerde parametre; tablo/sütun interpolasyonu beyaz liste + kod sabiti.
- **AchievementService** tüm rozet/XP/seri gerçek veriden; sahte veri yok.
- **Yetim kayıt üreten silme** yok: CASCADE zincirleri + `ModuleDeleteGuards` + çift bağlantı koruması.
- **EntityRow** null-güvenli (`Text()`/`Number()` DBNull'a dayanıklı).
- **Resource anahtarları**: tüm StaticResource/DynamicResource kullanımları tanımlı (otomatik diff ile doğrulandı).
- **NuGet**: yalnızca 2 paket (CommunityToolkit.Mvvm, Microsoft.Data.Sqlite), ikisi de gerçekten kullanılıyor.
- **Timer lifecycle**: tüm DispatcherTimer'lar koşullu Start/Stop ile yönetiliyor; fire-and-forget yok; `.Wait()`/`.Result` yok; `Thread.Sleep` yok.
- **Async void** yalnızca olay işleyicilerinde (App start/exception handler, PDF canvas) — sorunlu değil, bkz. BUG-015.
- **MVVM**: code-behind'ler yalnızca UI mekaniği (dialog açma, canvas etkileşimi); SQL yok, iş mantığı yok.

## 5. Kapsam dışı kalan / doğrulanamayan alanlar (açık beyan)

- **Gerçek UI çalıştırma denetimi yapılmadı**: görsel doğrulama (pencere boyutları, DPI ölçekleme, hover/focus durumları) yalnızca XAML statik analizi + WpfViewLoadTests ile sınırlı. Ekran görüntüsü otomasyonu bu ortamda yok. §7'deki UI maddelerinin çalışma zamanı doğrulaması kullanıcıya açık bırakıldı.
- **Binding failure runtime trace** alınamadı; binding bulguları kod okuma + converter semantiği ile doğrulandı.
- Deep-profiling (memory snapshot, startup süresi ölçümü) yapılmadı; performans bulguları kod kanıtı düzeyinde.

## 6. Son doğrulama

```
dotnet clean → dotnet build -c Release → 0 Uyarı, 0 Hata
dotnet test -c Release → Başarısız: 0, Başarılı: 360, Toplam: 360
```

Değişen dosyalar (denetim düzeltmeleri): `EnglishHubViewModel/View`, `PlannerViewModel/View`, `WrongQuestionService`, `ModuleViewModel`, `AcademicCoachService`, `EducationContentService`, `ExamAnalyticsService/ViewModel`, `AnalyticsView`, `EntityRepository`, `LearningHubViewModel`, `InlineError`, `OnboardingWindow`, `FocusView`, `ResourceCatalogView`.

**Dead code temizleme sonrası:** `HabitModels.cs`, `AttachmentStorageService.cs` — testler 360/360 geçti.
