# STABILIZATION CHANGELOG — StudyOS

Sıralı değişiklik kaydı. Commit/push yapılmadı; tüm değişiklikler working tree'de.

## Değişen dosyalar (15 dosya, +167/−93)

| Dosya | Değişiklik |
|---|---|
| `ViewModels/ModuleViewModel.cs` | B01: `ConfigureAwait(false)` kaldırıldı (2 yerde, UI context korundu). B03: `learning_review_items.due_at` için `ToUtcText` dönüşümü |
| `Services/VocabularyService.cs` | B02: `BuildDistractors` benzersizlik guard'ı. B05: requeue'da `review_interval_days = 1` |
| `Services/PlannerService.cs` | B04: onaylanan ertelemede `OldPriority` korunumu |
| `ViewModels/MindGymViewModel.cs` | B06: `LogMinutesAsync` try/catch + ErrorMessage + LogErrorAsync |
| `Views/PdfWorkspaceView.xaml.cs` | B07: fare handler await'lerinde try/catch → `ShowCanvasError` |
| `ViewModels/FocusViewModel.cs` | B08: `_tickInFlight` reentrancy guard; tick handler sadeleştirildi |
| `Views/MindGymView.xaml.cs` | B09: DataContext değişiminde başlangıç `NBack.IsActive` kontrolü |
| `ViewModels/MainViewModel.cs` | B10: navigasyonda `_softwareLab.StopPlayback()` |
| `ViewModels/DashboardViewModel.cs` | B11: `OnHasActiveSessionChanged` → timer Stop. B12: `RefreshGreeting()` LoadAsync başında |
| `MainWindow.xaml.cs` | B13: eski DataContext aboneliğinin düşürülmesi |
| `Services/WrongQuestionService.cs` | B14: yanıltıcı `_ =` önekleri kaldırıldı |
| `Resources/Theme.xaml` | D01: 3 kullanılmayan key silindi |
| `Services/CourseCenterService.cs` | D01: 3 kullanılmayan public metot silindi |
| `ViewModels/PlannerViewModel.cs` | Yalnızca açıklama yorumu (davranış değişmedi; B25-benzeri yarış ShowPreview/HasSuggestions guard'larıyla zaten korumalı) |
| `tests/StudyOS.Tests/EnglishTests.cs` | 2 yeni regresyon testi |

## Doğrulama

1. `dotnet clean` → Debug build: 0 hata, 0 uyarı
2. Release build: 0 hata, 0 uyarı
3. `dotnet test`: **421/421** (419 mevcut korunmuş + 2 yeni)
4. `git diff --stat`: yalnızca denetim kapsamındaki dosyalar; ilgisiz değişiklik yok

## Bilinen eksikler

- Gerçek ekran görüntüsü doğrulaması yapılamadı (bkz. UI_UX_AUDIT.md).
- B15–B25 arası bulgular bilinçli olarak düzeltilmedi; gerekçeleri BUG_TRACKER.md'de.

---

## Haftalık Plan modülü (Notion tarzı özelleştirilebilir haftalık plan)

| Dosya | Değişiklik |
|---|---|
| `Data/DatabaseSchema.cs` | Şema v19: `weekly_plan_blocks` tablosu + `ix_weekly_plan_blocks_week` indeksi |
| `Data/DatabaseMigrationService.cs` | v19 migration script'i eklendi (eklemeli, yıkıcı değil) |
| `Services/StudyPlanService.cs` | YENİ: blok CRUD, validation, `CopyPreviousWeekAsync` (dolu haftada exception) |
| `ViewModels/PlanViewModel.cs` | YENİ: 7 günlük kart modeli, blok editörü, hafta gezinme |
| `Views/PlanView.xaml(.cs)` | YENİ: Haftalık Plan sayfası (PageHeader, UniformGrid, kategori pill'leri) |
| `ViewModels/MainViewModel.cs` | `_plan` VM + `"plan"` navigasyon case + sol menü öğesi "Haftalık Plan" |
| `Views/PlanView.xaml` | 2 literal FontSize → `FontSizeMeta` token (DesignToken testi) |
| `tests/StudyOS.Tests/StudyPlanTests.cs` | YENİ: 8 test (CRUD, validation, kopyalama, migration idempotency) |
| `tests/StudyOS.Tests/WpfViewLoadTests.cs` | PlanView XAML yükleme testine eklendi (20→21 view) |

## Doğrulama

1. Debug build: 0 hata, 0 uyarı
2. Release build: 0 hata, 0 uyarı
3. `dotnet test`: **433/433** (425 mevcut korunmuş + 8 yeni)

---

## 9 maddelik eksik kapatma turu (dashboard yardımcıları, hata analizi, konu seviyesi, plan↔timer↔analytics, dışa aktarma)

| Dosya | Değişiklik |
|---|---|
| `ViewModels/DashboardViewModel.cs` | "Bugünün tekrarları" listesi (vadesi gelen tekrar + açık yanlışlar, maks. 8 satır) |
| `Views/DashboardView.xaml` | Tekrar kartına liste satırları (kaynak pill'i, başlık, neden, tarih) |
| `ViewModels/MainViewModel.cs` | Header sınav geri sayım rozeti (`ExamCountdownLabel`, en yakın exam_target) |
| `MainWindow.xaml` | Üst bara geri sayım rozeti (hedef yoksa gizli) |
| `Services/WrongQuestionService.cs` | `GetReasonSummaryAsync`: açık kayıtların hata türü dağılımı |
| `Models/WrongQuestionModels.cs` | `WrongReasonSummaryRow` |
| `ViewModels/WrongBookViewModel.cs` | ReasonSummary + `ExportCsvCommand` |
| `Views/WrongBookView.xaml` | Hata türü pill satırı + "CSV olarak aktar" butonu |
| `Data/DatabaseSchema.cs` | Şema v20: `topics.confidence_level` (1-5) + `last_studied_at` (ALTER, eklemeli) |
| `Data/DatabaseMigrationService.cs` | v20 script'i |
| `Services/ModuleCatalog.cs` | topics formuna güven seviyesi (1-5 seçim) ve son çalışma tarihi alanları |
| `Services/StudyPlanService.cs` | Blok çalışma sayacı: `StartBlockSessionAsync` / `StopBlockSessionAsync` / `LoadOpenBlockSessionsAsync` (study_sessions, notes=`weekly_plan:{id}`) |
| `ViewModels/PlanViewModel.cs` | `ToggleBlockTimerCommand` (tek aktif sayaç, durdurunca blok done), `ExportMarkdownCommand` |
| `Views/PlanView.xaml` | Blok başlat/durdur butonu + "Markdown olarak aktar" |
| `Services/ExportService.cs` | YENİ: Yanlış defteri CSV + Haftalık plan Markdown → Belgeler\StudyOS |
| `ViewModels/MainViewModel.cs` | WrongBook'a ExportService enjeksiyonu |
| `tests/StudyOS.Tests/StudyPlanTests.cs` | +7 test: v20 kolonlar, oturum aç/kapat, olmayan blok, CSV, Markdown, hata özeti |

## Doğrulama

1. Debug + Release build: 0 hata, 0 uyarı
2. `dotnet test`: **439/439**
3. Performans turu: ana listeler (WrongBook, Module) zaten virtualize; küçük özet ItemsControl'lere dokunulmadı

---

## 10 maddelik kullanım derinliği turu (öneri, plan↔gerçek, unutulan konular, haftalık özet, şablonlar, kısayollar)

| Dosya | Değişiklik |
|---|---|
| `Services/StudyPlanService.cs` | `GetWeekSummaryAsync` (planlanan vs. kaydedilen süre, blok tamamlama) + şablonlar: `SaveTemplateAsync` / `ListTemplatesAsync` / `ApplyTemplateAsync` |
| `ViewModels/PlanViewModel.cs` | WeekSummaryLabel, şablon komutları (Kaydet/Uygula), `StartNewBlockToday` (Ctrl+N) |
| `Views/PlanView.xaml` | Haftalık özet satırı + şablon araç çubuğu (ComboBox + uygula + kaydet) |
| `ViewModels/DashboardViewModel.cs` | "Bugünün önerisi" (ilk tamamlanmamış blok + tekrar sayısı) + "Unutulan konular" (güven 1-2 ve 14 gün çalışılmamış) |
| `Views/DashboardView.xaml` | Öneri satırı (hero içi) + Unutulan Konular kartı |
| `ViewModels/AnalyticsViewModel.cs` | Haftalık özet satırları (blok, süre, deneme, soru) |
| `Views/AnalyticsView.xaml` | "Bu Haftanın Özeti" kartı |
| `ViewModels/MainViewModel.cs` | Geri sayım rozetine hedef net + son deneme neti + fark |
| `Services/ExportService.cs` | Dışa aktarma klasörü artık app_settings'ten okunur (`export_directory`), `SetDirectoryAsync` |
| `ViewModels/SettingsViewModel.cs` + `Views/SettingsView.xaml` | "Dışa aktarma" bölümü: klasör gir + kaydet |
| `Services/BackupService.cs` | `PruneOldBackups`: her yedekten sonra her türden son 20 dosya tutulur |
| `MainWindow.xaml.cs` | Ctrl+N: Haftalık Plan sayfasında bugüne yeni blok (TextBox odağında yok sayılır) |
| `Data/DatabaseSchema.cs` + `DatabaseMigrationService.cs` | Şema v21: `plan_templates` tablosu + `ix_plan_templates_name` (eklemeli) |
| `tests/StudyOS.Tests/StudyPlanTests.cs` | +3 test: haftalık özet, şablon kaydet/uygula/koruma, dışa aktarma klasörü ayarı |

## Doğrulama

1. Debug + Release build: 0 hata, 0 uyarı
2. `dotnet test`: **442/442**
