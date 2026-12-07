# BUG TRACKER — Study OS Full Audit (2026-12-08)

Durum kodları: ✅ düzeltildi · 🔎 raporlandı (düzeltme beklemiyor / kullanıcı kararı) · ⏳ kapsam dışı

## P1 — High
| ID | Konum | Sorun | Durum |
|---|---|---|---|
| BUG-001 | EnglishHubView.xaml:495 | Aktif kart paneli hiç görünmüyordu (bool converter'a nesne bağlanmış) | ✅ |
| BUG-002 | PlannerView.xaml:95 | Süre dengesi satırı hiç görünmüyordu (aynı kök neden) | ✅ |
| BUG-003 | WrongQuestionService (SyncLegacyScheduleAsync) | learning_review_items.due_at yerel yazılıp UTC ile karşılaştırılıyordu (~3 saat kayma) | ✅ |
| BUG-004 | ModuleViewModel.cs:1022,1087 | next_review_at'a UTC yazılıp localtime filtresiyle okunuyordu (gün kayması) | ✅ |
| BUG-005 | EducationContentService (GetDueReviewsAsync) | Aynı tekrar iki kuyrukta listeleniyor; rozet sayacı ile liste tutarsız | ✅ |
| BUG-006 | AcademicCoachService.cs:55 | UTC completed_at ham date() ile okunuyordu (gece görevleri yanlış güne düşüyor) | ✅ |

## P2 — Medium
| ID | Konum | Sorun | Durum |
|---|---|---|---|
| BUG-007 | ExamAnalyticsService.AddExamAsync | Deneme + kırılım transaction'sız → kırılımsız kayıt riski | ✅ |
| BUG-008 | ExamAnalyticsViewModel / AnalyticsView | Ders satırı silme komutu hiç bağlı değildi | ✅ |
| BUG-009 | FocusView, ResourceCatalogView | Run.Text TwoWay → salt-okunur record'a binding hatası | ✅ |
| BUG-010 | Material/Exam/Coach ViewModel'ler | `IsBusy => !IsLoading` ters semantik (bakım tuzağı) | ✅ (IsIdle'a yeniden adlandırıldı) |
| BUG-014 | learning_review_items geçmiş satırları | Eski yazımlarla girilmiş karışık zaman dilimli kayıtlar | 🔎 veri düzeltme kararı kullanıcıda |
| BUG-015 | PdfWorkspaceView.xaml.cs:122,208 | async void olay işleyicileri (global handler var, refactor riski yüksek) | 🔎 |
| BUG-016 | BackupService.cs:440-475 | Koruyucu yedek quiescence dışında; restore-migrasyon penceresi | 🔎 |

## P3 — Low
| ID | Konum | Sorun | Durum |
|---|---|---|---|
| BUG-011 | InlineError.xaml | Varsayılan glyph asla gösterilmiyordu | ✅ |
| BUG-012 | OnboardingWindow.xaml:36 | İlerleme çubuğu son adımda dolmuyordu | ✅ |
| BUG-013 | LearningHubViewModel.cs:301 | Choices yeniden atanınca PropertyChanged yok | ✅ |
| BUG-017 | ModuleCatalog / ExamAnalyticsViewModel | Sayısal parse kültür bağımlılığı (virgül/nokta) | 🔎 |
| BUG-018 | MainViewModel.cs:320-352 | Bazı sayfalarda her navigasyonda yeni View örneği | 🔎 |
| BUG-019 | DashboardViewModel._sessionTimer | Saniyelik timer sayfa dışındayken de çalışır | 🔎 |
| BUG-020 | ExamAnalyticsViewModel.AddExamAsync | Sayı girdileri yalnızca InvariantCulture kabul eder (kullanıcı virgül yazarsa 0 olur) | 🔎 |
| BUG-021 | AnalyticsView (sekme butonları) | Aktif sekme görsel göstergesi yok (Focus/English/Software/Pdf aynı) | 🔎 UX kararı |
| BUG-022 | ResourceCatalogView.xaml:124 | Liste sanallaştırması yok (ScrollViewer+StackPanel) | 🔎 |
| BUG-023 | EnglishHubView.xaml:268-270 | Düzensiz fiiler tablosu sabit sütun genişlikleri (dar pencerede sıkışma) | 🔎 |
| BUG-024 | WrongBookView.xaml:183 | Liste sabit MaxHeight=560 (yüksek pencerede boşluk) | 🔎 |
| BUG-025 | PlannerView.xaml:46 | İç ScrollViewer işlevsiz (dış ScrollViewer var) | 🔎 |

## Dead Code
| ID | Konum | Öğe | Durum |
|---|---|---|---|
| DC-001 | Models/HabitModels.cs | `HabitCompletion` record silindi (tanım hariç hiç kullanılmıyordu) | ✅ |
| DC-002 | AttachmentStorageService.cs | `AbsolutePath()` metodu silindi (çalıştırma zamanında çağrılmıyordu) | ✅ |
| DC-003 | UiConverters.cs | `BoolToStringConverter` (kendi regresyon testi kullanıyor, bilinçli kontrat testi olabilir) | 🔎 |
| DC-004 | AttachmentStorageService.cs | `RootDirectory` property (dışarıda okunmuyor, latent API olabilir) | 🔎 |
| DC-005 | Theme.xaml | Kullanılmayan token'lar: `AccentStrongColor`, `RingGradientBrush`, `RingTrackBrush`, `SubjectTealBrush` (Spacing* token'ları DesignTokenTests'in envanterinde — silinmemeli) | 🔎 |

**Özet:** 13 düzeltildi (BUG-001…013), 12 raporlandı, 5 dead-code adayı (DC-001/002 silindi, 3 açık).
