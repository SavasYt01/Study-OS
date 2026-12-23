# Ölü Kod ve Kullanılmayan Dosya Denetimi

- **Tarih:** 2026-12-23
- **Kapsam:** `src/StudyOS.App` (222 .cs + 59 .xaml) + `tests/StudyOS.Tests` (107 .cs)
- **Yöntem:** Tip→dosya referans grafiği (App köklerinden BFS erişilebilirlik), XAML binding/Command eşleşmeleri, `nameof`/üretilmiş komut adları, test çağrıları, reflection/DI kontrolleri
- **Durum:** Rapor — **hiçbir dosya silinmedi**, karar kullanıcıya ait
- **Bağlam:** Çalışma dizini build artıkları (`bin`/`obj`/`TestResults`/`release/`, ~1.4 GB) ve edit artıkları (`EducationContentModels.cs.fixed/.new`) bu rapordan önce temizlendi

---

## 1. KESİN — ölü dosyalar

| # | Dosya | Kanıt |
|---|---|---|
| 1 | `src/StudyOS.App/Controls/StatusBadge.xaml` + `.xaml.cs` | Repo genelinde 3 eşleşme: kendi dosyaları + `Resources/Black/Cards.xaml:23`'teki `BlackStatusBadgeStyle` tanımı. Hiçbir View'da `<controls:StatusBadge>` kullanımı yok; testlerden de erişilemiyor (BFS: UNREACH). Diğer 12 control'ün aksine (onlarca view'da geçiyor) StatusBadge hiç geçmiyor. |
| 2 | `src/StudyOS.App/Resources/Black/BlackTheme.xaml` | `App.xaml` 12 merge yapıyor (Theme.xaml + 11 Black dosyası); `BlackTheme.xaml` listede yok. Tek eşleşme `App.xaml:12`'de bir **yorum** (bilinçli olarak yüklenmiyor). İçeriği zaten 11 ayrı dosyadan yükleniyor → tamamen kopya. |
| 3 | `src/StudyOS.App/Services/AcademicCoachDataService.cs` | Uygulamada hiç wired değil: gerçek koç `AppServices.cs:34` / `MainViewModel.cs:120` / `AnalyticsViewModel.cs:44` / `AcademicCoachViewModel.cs:13` üzerinden `AcademicCoachService` ile çalışıyor. Tek referans: `tests/StudyOS.Tests/LearningSessionTests.cs:152`. **Silinirse bu test uyarlanmalı.** |

**Yan etki:** #1 silinirse `Cards.xaml:23`'teki `BlackStatusBadgeStyle` de yetim kalır (tek kullanıcısı bu control) → o da silinmeli.

`.csproj` notu: her iki proje de SDK-style, explicit `<Page>`/`<Compile>` listesi yok → dosya silmek için ek kayıt gerekmez.

---

## 2. KESİN — ölü tipler (dosyalar canlı, tip hiç kullanılmıyor)

| Tip | Dosya:Satan | Kanıt |
|---|---|---|
| `EnglishSkillEvent` | `Services/EnglishSkillService.cs:20` | `grep EnglishSkillEvent` → yalnız bildirim satırı |
| `NullErrorReporter` | `Services/ErrorReporting.cs:51` | `IErrorReporter`'ın ikinci implementasyonu; hiçbir yerde `new'lenmiyor` (`AppErrorReporter` kullanılıyor) |

---

## 3. KESİN — ölü üyeler (23)

Arama: üye adı + varyantları (`Foo`, `FooCommand`, `FooAsync`, `_foo` → `Foo`) 388 dosyada → toplam 1 eşleşme = yalnız kendi bildirimi.

| # | Dosya | Satır | Üye | Not |
|---|---|---|---|---|
| 1 | `Data/DatabaseInitializer.cs` | 9 | `BackupsDirectory` | Yedek dizinini `DatabaseMigrationService.cs:35` zaten kendisi hesaplıyor |
| 2 | `Models/CourseCenterModels.cs` | 75 | `ReviewLabel` | XAML/C# eşleşmesi yok |
| 3 | `Models/CourseCenterModels.cs` | 79 | `NextTaskLabel` | yok |
| 4 | `Models/EducationContentModels.cs` | 95 | `QuizAccuracy` | yok |
| 5 | `Models/PlannerModels.cs` | 127 | `HasApplicableSuggestions` | yok |
| 6 | `Models/WrongQuestionModels.cs` | 44 | `LastResultLabel` | Komşusu `ReviewStatusLabel` (L45) L53'te kullanılıyor → o ölü değil |
| 7 | `Services/AcademicCoachDataService.cs` | 44 | `QuestionAccuracyLabel` | Dosyanın kendisi de aday (madde 1) |
| 8 | `Services/AcademicCoachService.cs` | 35 | `StaleTopicDays` | private const; dosyanın hiçbir yerinde geçmiyor |
| 9 | `Services/EducationSourceProviders.cs` | 155 | `Unregister(string)` | Registry'nin tek kullanım noktası; ne UI ne test çağırıyor |
| 10 | `Services/EnglishWrongWordService.cs` | 36 | `SourceReview` | `SourcePractice` (L35) testlerde kullanılıyor → o ölü değil |
| 11 | `Services/StudyPlanService.cs` | 35 | `BlockKinds` | static readonly array, hiç referans yok |
| 12 | `Services/Integration/OpenLibraryService.cs` | 40 | `VerificationNote` | yok |
| 13 | `Services/Learning/ExternalLearningService.cs` | 91 | `RemoveCourseAsync` | sınıf `sealed`, arayüz yok, çağıran yok |
| 14 | `Services/Learning/LearningProjectionService.cs` | 92 | `GetActivitySummaryAsync` | sealed; testlerde de yok |
| 15 | `Services/Learning/LearningProjectionService.cs` | 178 | `GetTopicActivitiesAsync` | aynı |
| 16 | `Services/Learning/LessonSessionService.cs` | 125 | `AbandonSessionAsync` | `LearningEngineTests` 8 metodu çağırıyor, bunu hiç çağırmıyor |
| 17 | `Services/Learning/PdfMaterialAnalyzer.cs` | 107 | `AnalyzedPageCount` | `AnalyzedPages` (L23) kullanılıyor. Ayrıca L107'deki `AnalyzedPages ?? TextPages` mantıksal olarak şüpheli (AnalyzedPages nullable değil) |
| 18 | `Services/Learning/PrerequisiteService.cs` | 96 | `ResolveAsync` | sealed; `Phase21PrerequisiteTests` bu metodu çağırmıyor (`ResolveTrackAsync` ayrı ve kullanılıyor) |
| 19 | `Services/Learning/RecommendationService.cs` | 14 | `StyleLabel` | yok |
| 20 | `Services/Learning/Tutor/TutorPromptBuilder.cs` | 212 | `BuildStructuredChatInstruction` | static, hiç çağrılmıyor |
| 21 | `ViewModels/FocusViewModel.cs` | 166 | `RefreshRoomAsync` (+ `RefreshRoomCommand`) | `[RelayCommand]` var ama XAML/kodda komut geçmiyor; L160'daki doğrudan `LoadRoomAsync()` çağrısı devrede |
| 22 | `ViewModels/MindGymViewModel.cs` | 39 | `MindPathStatus.SetToday(int)` | public metot, hiç çağrılmıyor (`TodayLabel` L37 de yalnız burada) |
| 23 | `ViewModels/PdfWorkspaceViewModel.cs` | 111 | `CurrentPagePngBytes` | XAML binding'i yok, code-behind kullanımı yok |

**Not:** `Controls/ProgressRing.cs:49` `OnRender` "1 eşleşme" çıktı ama **ölü değil** — WPF'in çağırdığı `protected override`.

---

## 4. ŞÜPHELİ — yalnızca testlerde kullanılan src üyeleri (SİLMEDEN DİKKAT)

Bunlar src projesinde ama tek çağıranları testler. Silinirse testler kırılır; ya testlerle birlikte kaldırılır ya da "bilinçli test yüzeyi" sayılır. **Bu raporda silinmedi.**

- `Data/DatabaseFileGate.cs:89` `WaitForQuiescenceAsync` → yalnız `MigrationTests`
- `Data/DatabaseSchema.cs` → `Version3/4/5/9–16/31/32Tables` → yalnız testler. **Dikkat:** `Version17–30/33–39Tables` reflection (`GetFields`, `Name.StartsWith("Version")`) ile taranıyor → onlar **ölü sayılmaz**
- `Services/AchievementService.cs` → `ComputeLevel`, `BuildWeeks`, `XpPerMinute`, `XpPerCompletedTask`, `HeatmapWeeks` → yalnız `AchievementTests`
- `Services/AcademicCoachDataService.cs` → `InsufficientDataMessage`, `StudyTimeLabel` → yalnız `LearningSessionTests`
- `Services/EducationContentService.cs` → `GetResourceByIdAsync:298`, `RateReviewItemAsync:928` → yalnız testler
- `Services/EnglishWrongWordService.cs` → `RecordWrongAsync`, `ResolveByWordAsync`, `CountOpenAsync` → yalnız `Phase19EnglishTests`
- `Services/Learning/*` → `GetTopicMasteryAsync`, `AdvanceSessionAsync`, `ExtractHeadings`, `ExtractFormulas`, `LoadTodayAsync`, `RecordProgressAsync`, `CreateTextDraftAsync`, `GetDraftAsync`, `GetTurnsAsync`, `GetRecentTurnsAsync` → yalnız testler
- `ViewModels/*` → `AiTutorViewModel.CanAsk`, `EnglishHubViewModel.HasWritingAi`, `FocusViewModel.WorkMinutes/ShortBreakMinutes`, `MindGymViewModel.Paths`, `PlanViewModel.RefreshSummary`, `SorbilCenterViewModel.DayOffsetOf` vb.
- `Services/AppServices.cs` → `Plans`, `SourceProviders`, `SourceCatalog` → src'de yalnız kuruluyor, test dışı çağıran yok (henüz wired değil)

---

## 5. Yanlış pozitifler — silinmemeli (doğrulandı)

- `Models/StudyTask.cs` `isCompleted` → `[ObservableProperty]` → `IsCompleted`; `DashboardViewModel` (4 nokta) kullanıyor
- `CourseCenterViewModel` `newUnitName` … `topicStats` → hepsi `CourseCenterView.xaml` L122–521'de bağlı
- `ConfirmDialog.xaml.cs` `Confirmed` → aynı dosya L91'de kullanılıyor
- `DatabaseContext.BuildConnectionString` → L19/L38
- `DatabaseSchema.Version*Tables` → toplama/kullanım + reflection taraması
- ~200 public üye yalnız kendi dosyasında (`[RelayCommand(CanExecute = nameof(...))]`] vb.) → kullanılıyor
- 15 converter sınıfının tamamı XAML'de `Converter={StaticResource ...}` ile bağlı → ölü converter yok
- Test yardımcıları (`TempDatabase`, `TestPaths`, `WpfTestRuntime`, `WpfTestCollection`) → referanslı/kullanılıyor; hiçbir test dosyası `Skip` edilmemiş

---

## 6. Yorum kodu / devre dışı blok taraması

- `#if false`, `[Obsolete]`, yorumlanmış kod bloğu: **src içinde 0 eşleşme**
- Yalnızca `// ---- … ----` bölüm ayıracı yorumlar (organizasyonel)
- `SoftwareProjectCatalog.cs` içindeki `// TODO` satırları kurs egzersiz şablonları → geçerli içerik

---

## Önerilen silme sırası (onay bekliyor)

1. `Controls/StatusBadge.xaml(.cs)` + `Cards.xaml` içindeki `BlackStatusBadgeStyle`
2. `Resources/Black/BlackTheme.xaml`
3. `EnglishSkillEvent`, `NullErrorReporter` tipleri
4. Bölüm 3'teki 23 ölü üye
5. `AcademicCoachDataService.cs` + `LearningSessionTests.cs:152` uyarlaması (en riskli — en son)
6. Sonra: `dotnet build -c Debug/Release` + `dotnet test` (911/911 beklentisi)
