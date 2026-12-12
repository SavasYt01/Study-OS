# STABILIZATION CHANGELOG — StudyOS

## Personal Learning Operating System (PLOS) fazları

### Faz 1 — Smart Planner
- Şema v24: `weekly_plan_blocks` tablosuna `block_kind`, `status`, `linked_topic_key`; yeni `english_skill_events` tablosu (migration'lar idempotent: `ExecuteScriptIdempotentAsync`)
- `SmartPlanService`: SRS kuyruğu, vadesi gelen kelimeler ve tekrar gerektiren konulardan günlük öneri; haftalık değerlendirme raporu
- Çalışma Planım görünümünde görev türü etiketleri ve durum (ertelenen blok cezalandırılmaz)

### Faz 2 — English Academy
- `ingilizce-a1` akışı 5 → 18 konu (To Be'den Present Continuous'a A1 gramer yolu)
- `EnglishSkillService`: dinleme/konuşma/okuma/yazma/gramer/kelime olayları `english_skill_events`'e kaydedilir, beceri özeti üretir
- `WritingFeedbackService` (kural tabanlı, çevrimdışı yazma kontrolü) ve `EnglishConversationService` (metin tabanlı A1 diyalog pratiği) — İngilizce Merkezi'nde "Konuşma" ve "Yazma kontrolü" sekmeleri
- Bilinen sınır: telaffuz/TTS değerlendirmesi yok; konuşma pratiği metin tabanlıdır

### Faz 3 — Software Academy
- `csharp-baslangic` akışı 5 → 12 konu: diziler, listeler, string'ler, sınıflar/nesneler, try/catch hata yönetimi, kod okuma/hata bulma ve mini proje (hesap makinesi)

### Faz 4 — AI Coach
- `StudentContextService`: öğrenci bağlamına haftalık plan özeti eklendi (planlanan/kaydedilen süre, blok sayaçları)
- `OfflineTutorService`: "günlük özet" ve "haftalık değerlendirme" intent'leri — yalnızca gerçek kayıtlardan rapor; veri yoksa bunu açıkça söyler
- AI Öğretmen: onaylı sohbet geçmişi temizleme (ai_interactions; onay verilmezse hiçbir şey silinmez)

### Faz 5 — Dashboard öğrenme alanları
- Genel Bakış'ta "Üç ana öğrenme alanı" kartı: İngilizce (tekrar zamanı gelen kelimeler + son 7 gün beceri pratiği), Yazılım (C# akışındaki güncel konu), Haftalık Plan (blok/süre özeti)
- Tümü gerçek kayıtlardan okunur; eksik veri "yok" olarak bildirilir, hiçbir sayı uydurulmaz

### Faz 6/7 — Doğrulama
- Debug + Release build; 549/549 test (536 taban + 13 yeni: AiCoachTests 9, DashboardLearningAreaTests 4)
- Yeni test dosyaları: `AiCoachTests`, `DashboardLearningAreaTests`
- Bilinen sınırlar: konuşma pratiği metin tabanlı (mikrofon/TTS yok); AI sağlayıcıları isteğe bağlıdır, offline öğretmen her zaman çalışır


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

---

# STUDY OS 2.0 — Faz 1: Gerçek Ders Deneyimi (PHASE 0 + Faz 1)

## Amaç

Study OS'u takip panosundan öğrenme platformuna çevirmenin ilk adımı: ders açılır,
konu anlatılır, alıştırmalar gerçekten değerlendirilir, cevaplar öğrenme kanıtına
dönüşür ve "Öğrenmeye Başla" tek tıkla bugünün önerisine götürür.

## Yapılanlar

| Dosya | Değişiklik |
|---|---|
| `Data/DatabaseSchema.cs` + `Data/DatabaseMigrationService.cs` | Şema v22 (eklemeli): `learning_sessions`, `mastery_evidence`, `daily_missions` + 3 indeks; `question_attempts`/`learning_review_items` sütun eklemeleri |
| `Services/Learning/AnswerEvaluationService.cs` (YENİ) | Cevap değerlendirme: numeric (0,5 = 1/2, tolerans), text (boşluk/büyük-küçük normalizasyonu), choice, true_false, auto; boş beklenen cevapta değerlendirme reddedilir (sahte kesinlik yok) |
| `Services/Learning/LessonSessionService.cs` (YENİ) | Ders oturumu (idempotent başlatma, ilerletme, tamamlama, bırakma) + kanıt kaydı + kanıt tabanlı mastery: 7 durum (NotStarted→Mastered + NeedsReview), 14 gün pencere, 21 gün gerileme (gerileme tüm zamanların puanıyla değerlendirilir), yüzdeler yerine gerekçeli durumlar |
| `Services/Learning/RecommendationService.cs` (YENİ) | "Şimdi ne çalışmalıyım?" önerisi: vadesi gelen tekrar → needs_review → açık oturum → in_progress → yeni konu; tümü gerçek veri, öneri yoksa null. + `MissionService`: günlük görevler (idempotent, hedefe ulaşınca otomatik tamamlanır, ceza yok) |
| `ViewModels/LearningHubViewModel.cs` | `PendingTopicKey` (dashboard önerisiyle konuya doğrudan açılış), alıştırma cevap girişi + `CheckAnswerCommand` (AnswerEvaluationService) + kademeli ipucu, ders/mini test cevaplarından `mastery_evidence` kanıtı, oturum kaydı artık await'li (repo kuralı: `_ = ` yok) |
| `ViewModels/MainViewModel.cs` | `_learning` artık entities alıyor; `StartLearningCommand` (öneri üret → İçerik Merkezi'ni o konuyla aç), `RefreshRecommendationAsync` (dashboard yüklenirken), `CurrentRecommendation` |
| `Views/DashboardView.xaml` | Hero'ya "Öğrenmeye Başla" birincil butonu + "Bugünün önerisi: <konu> — <sebep>" satırı (öneri yoksa görünmez) |
| `Views/LearningHubView.xaml` | Alıştırma şablonuna cevap TextBox + "Cevabı kontrol et" + "İpucu" butonları + değerlendirme sonucu metni (mevcut stil token'larıyla) |
| `tests/StudyOS.Tests/LearningEngineTests.cs` (YENİ) | 30 test: cevap değerlendirme (12 teori + tolerans + boş-cevap reddi), oturum idempotensi, kanıt doğrulama, mastery durum haritası (0→9 puan), yanlış-baskın NeedsReview, 21 gün gerileme (yalnız Developing üstü), pencere dışı kanıt, öneri öncelik zinciri (5 katman), görev idempotensi + otomatik tamamlama |

## Hata düzeltmesi

- `ComputeMasteryAsync` gerileme kontrolü 14 günlük pencere skorunu kullanıyordu;
  bayat kanıt pencerenin dışında olduğu için gerileme hiç tetiklenemiyordu.
  Artık gerileme kararı tüm zamanların toplam puanıyla verilir (test bunu yakaladı).

## Doğrulama

1. Debug + Release build: 0 hata, 0 uyarı
2. `dotnet test`: **472/472** (442 mevcut + 30 yeni)
3. Migration: v22 eklemeli, mevcut veri korunur; migration testleri süitte geçti

## Bilinen sınırlar (Faz 2+ planlı)

- Alıştırma değerlendirmesi "auto" tipiyle yapılır; soru tipi bazlı açıklamalar (yanlış
  seçeneğin neden yanlış olduğu) Faz 2'de gelir
- Mastery göstergesi UI'da henüz görünmüyor; dashboard "Bugünün önerisi" yalnızca
  metin (Faz 3'te mastery kartı + görev UI'ı)
- Günlük görevler veritabanında üretiliyor ama henüz ekranda gösterilmiyor (Faz 3)

---

# STUDY OS 2.0 — Faz 2 (Öğretme Motoru) + Faz 3 (Kişiselleştirme) ilk bölümü

## Yapılanlar

| Dosya | Değişiklik |
|---|---|
| `Services/Learning/TeachingFeedbackService.cs` (YENİ) | Deterministik öğretme geri bildirimi: alıştırmada yanlışta kademeli mesaj (1. yanlış → yöneltme; 2. → ipucu aç; 3. → çözümü incele), sayısal/metin ayrımı; mini testte yanlış seçenekte seçilen vs. doğru seçenek metinlerini karşılaştıran açıklama (gerekçe uydurmaz — kural 3.2) |
| `ViewModels/LearningHubViewModel.cs` | Alıştırmada `wrongAttemptCount` + kademeli geri bildirim; 2. yanlışta ipucu kendiliğinden açılır (progressive disclosure). Quiz yanlış seçenek geri bildirimi TeachingFeedbackService ile karşılaştırmalı |
| `ViewModels/LearningHubViewModel.cs` (Faz 3) | `RefreshMasteryAsync`: mastery kartı (MasteryLabel + MasteryReason) detay yüklemede, alıştırma ve quiz kanıtından sonra tazelenir |
| `Views/LearningHubView.xaml` | Sonuç adımına "Kanıt tabanlı öğrenme durumu" kartı (gerekçeli durum, sahte yüzde yok; kanıt yoksa gizli) |
| `ViewModels/DashboardViewModel.cs` | `DailyMissions` + `LoadDailyMissionsAsync` (MissionService.EnsureTodayMissionsAsync); görev üretimi başarısızsa pano çalışmaya devam eder |
| `Views/DashboardView.xaml` | "Bugünün Görevleri" kartı: görev başlığı, x/y ilerleme, tamamlandığında işaret; görev yoksa açıklama metni |
| `tests/StudyOS.Tests/LearningEngineTests.cs` | +4 test (TeachingFeedbackTests): kademeli yanlış geri bildirimi, sayısal/metin yolları, karşılaştırmalı quiz açıklaması, aynı metin durumu |

## Doğrulama

1. Debug + Release build: 0 hata, 0 uyarı
2. `dotnet test`: **476/476**

## Kalan (Faz 4-8)

- Faz 4: konu-tipe özgü ders içerikleri (matematik adım adım çözüm görselleri, kelime kartları vb.)
- Faz 5: materyal çalışma alanı üretimi ("üretilmiş/doğrulanmamış" etiketiyle)
- Faz 6: beceri haritası, gerçek XP, haftalık özet
- Faz 7: API doğrulama-kapılı entegrasyonlar (önce dokümantasyon kontrolü)
- Faz 8: parlatma + UI tutarlılık turu

---

# STUDY OS 2.0 — Faz 4-8: Ders Tipleri, Materyal Üretimi, XP, Open Library, Parlatma

## Faz 4 — Konu-tipe özgü ders deneyimi

- `Services/Learning/SubjectStrategy.cs` (YENİ): rota anahtarına göre deterministik
  öğretim stratejisi (TYT Matematik → adım adım çözüm, işlem sırası yönlendirmesi;
  İngilizce A1 → kelimeyi cümle içinde öğren; C# → çıktı tahmini akışı).
  Eşleşmeyen rotalar için genel varsayılan; uydurma yok.
- LearningHub giriş adımına strateji kartı, uygulama adımına pratik yönlendirmesi eklendi.

## Faz 5 — Materyal çalışma alanı üretimi

- `Services/Learning/StudyMaterialGenerator.cs` (YENİ): not metninden çıkarımsal özet
  (yalnızca kaynak cümleler), anahtar terimler (Türkçe çoğul ek heuristiğiyle),
  kelime kartları. Zorunlu "ÜRETMİŞ İÇERİK — DOĞRULANMAMIŞ" etiketi; Markdown
  dışa aktarma etiketiyle birlikte.
- Notlar ekranına "Çalışma materyali üret" + "Markdown kopyala" eklendi.

## Faz 6 — Beceri haritası özeti + gerçek XP

- LearningHub başlık kartına rota özeti: "x/y konu öğrenildi · n çalışılıyor · m tekrar gerekli" (gerçek konu durumları).
- `AchievementService.ComputeXp` artık `mastery_evidence`'daki gerçek doğru/hatırlama
  kanıtlarını da ödüllendirir (XpPerLearningEvidence = 3). Ekran açma XP vermez.

## Faz 7 — API doğrulaması + Open Library (isteğe bağlı)

- Doğrulama: openlibrary.org/dev/docs/api/search — 2026-12-12. Ücretsiz, anahtar yok,
  anonim ~1 istek/sn, tanımlayıcı User-Agent önerilir. (YouTube/OpenAI gibi anahtar
  gerektiren sağlayıcılar bilinçli olarak eklenmedi: kullanıcının anahtarı yok,
  çekirdek offline-first kalmalı.)
- `Services/Integration/OpenLibraryService.cs` (YENİ): 10 sn timeout + iptal + bellek
  içi önbellek (aynı arama tekrar ağa gitmez) + offline/hata ayrımı (sahte boş sonuç yok).
- Kaynak Kataloğu'na "Open Library'de kitap ara" bölümü; bağlantı yalnızca http/https.

## Faz 8 — Test ve doğrulama

- `tests/StudyOS.Tests/Phase4To8Tests.cs` (YENİ): 11 test — SubjectStrategy eşlemesi,
  materyal üretimi (boş not → uydurma yok; etiket zorunlu), Open Library mock
  HttpClient ile ayrıştırma/offline/önbellek (canlı API testte yok).
- Debug + Release build: 0 hata, 0 uyarı
- `dotnet test`: **487/487**

## Bilinen sınırlar

- Materyal üretimi çıkarımsaldır: tanım cümleleri kaynakta yoksa kart üretmez, uydurmaz.
- Open Library bölümü isteğe bağlıdır ve çevrimdışıyken açık durum mesajı gösterir.
- Kelime kartları SRS'e (AnkiConnect) aktarımı Faz 7'de değerlendirildi ancak Anki
  çalışmıyorsa gereksiz bağımlılık olacağından bu turda eklenmedi.

## Dönüşüm Fazları 1–7 — Ultimate Learning Platform (bu oturum)

Denetim raporu: `STUDY_OS_TRANSFORMATION_AUDIT.md`. Tüm fazlar eklemeli; mevcut modüller genişletildi, paralel ikinci sistem yazılmadı.

### Faz 1 — Öğrenme haritası ve odak modu (Öğrenme Merkezi)

- `ViewModels/LearningHubViewModel.cs`: `MapNodes` (gerçek konu durumundan üretilen öğrenme haritası), `RebuildLearningMap()`, `SelectMapNodeCommand`, `IsFocusMode` + `ToggleFocusModeCommand`
- `Views/LearningHubView.xaml`: harita kartı (durum renkleri: geliştiriliyor=Accent, tekrar gerekli=Warning, öğrenildi=Success, iyileşiyor=Cyan), odak modu (sol panel gizlenir)
- `Converters/UiConverters.cs`: `BoolToFocusLabelConverter`

### Faz 2 — İçerik keşif merkezi

- `Services/Integration/DiscoveryServices.cs` (YENİ): `YouTubeService` (search.list, 10 sn timeout, önbellek, kota/anahtar/çevrimdışı ayrımı) ve `WikimediaService` (tr.wikipedia list=search, CC BY-SA etiketi)
- `ViewModels/CourseCenterViewModel.cs` + `Views/CourseCenterView.xaml`: "Kaynak keşfi" kartı — video arama, Wikimedia arama, sonuçları konuya ekleme, OGM Materyal/ÖSYM resmî bağlantı notu (belgelenmiş API yok; bağlantı elle eklenir)
- YouTube API anahtarı app_settings'ten okunur; kaynak koda yazılmaz

### Faz 3 — PDF metin çıkarma ve materyal analizi

- `StudyOS.App.csproj`: PdfPig 0.1.16 (Apache 2.0)
- `Services/Learning/PdfMaterialAnalyzer.cs` (YENİ): `PdfTextExtractionService` (sayfa bazlı metin, max 300 sayfa; taranmış PDF için açık durum) + `PdfMaterialAnalyzer` (başlık/formül adayları; özet ve kartlar için mevcut `StudyMaterialGenerator` yeniden kullanıldı)
- `ViewModels/PdfWorkspaceViewModel.cs` + `Views/PdfWorkspaceView.xaml`: "PDF'den çalışma materyali" paneli, Markdown kopyalama, "üretilmiş — doğrulanmamış" etiketi

### Faz 4 — AI Öğretmen 2.0

- `Services/Learning/StudentContextService.cs` (YENİ): ustalık, tekrar, görev ve hata verilerinden yapılandırılmış öğrenme bağlamı (tekrar sayısı Analytics ile aynı kaynak)
- `Services/Learning/OfflineTutorService.cs` (YENİ): kural tabanlı motor ViewModel'den ayrıştırıldı
- `Services/Integration/AiTutorProviders.cs` (YENİ): `AiProviderManager` + Offline/Ollama/External sağlayıcılar; seçilen sağlayıcı kullanılamazsa çevrimdışıya açık fallback; harici anahtar DPAPI (CurrentUser) ile şifreli
- `ViewModels/AiTutorViewModel.cs` + `Views/AiTutorView.xaml`: sağlayıcı seçimi, bağlantı testi, fallback bildirimi, yanıt modu etiketi

### Faz 5 — Süre takibi ve akıllı analitik

- Şema v23 (eklemeli): `question_attempts.duration_seconds`, `ix_question_attempts_attempted_at`; v22→v23 migration testi
- `Services/EducationContentService.cs`: `AnswerQuizAsync` ölçülen süreyi kaydeder; ölçülmemiş/olağansız değer NULL (uydurma yok)
- `ViewModels/LearningHubViewModel.cs`: soru gösterim→yanıt süresi ölçümü
- `ViewModels/AnalyticsViewModel.cs`: haftalık doğruluk satırı, ortalama soru süresi metriği, zayıf konu önerisi (≥5 deneme koşulu; yetersiz veri öneri üretmez)

### Faz 6 — Ayarlar merkezi

- `ViewModels/SettingsViewModel.cs` + `Views/SettingsView.xaml`: "Yapay zekâ öğretmeni" (mod, Ollama uç/model, harici uç/model, şifreli anahtar kaydı) ve "İçerik kaynakları" (YouTube API anahtarı) kartları; ayarlar gerçek davranışı değiştirir

### Faz 7 — Doğrulama

- Debug + Release build; 514/514 test (487 taban + 27 yeni)
- Yeni test dosyaları: `PdfMaterialAnalyzerTests`, `AiProviderTests`, `AnalyticsSmartSummaryTests`, `SettingsAiSectionTests`
- Bilinen sınırlar: Ollama/harici AI isteğe bağlıdır ve testlerde canlı API kullanılmaz (stub HttpClient); OGM Materyal/ÖSYM için API yok (bağlantı + elle ekleme); YouTube keşfi kullanıcı anahtarı gerektirir

## Gelişim fazları (PHASE1_DEVELOPMENT_AUDIT sonrası, 8 fazlı plan)

### Faz 1 — Denetim
- `PHASE1_DEVELOPMENT_AUDIT.md`: 12 maddelik eksik listesi ve 8 fazlı plan (commit `284d64c`)

### Faz 2 — Öğrenme geçmişi
- `LearningHistoryService`: son 30 günün etkinlik özeti, 3 aylık trend, tek kartlık konu gelişim raporu (ilk/son çalışma, soru/doğru, sık hata nedeni, veriye dayalı öneri)
- Analitik'te "Geçmiş" sekmesi; Öğrenme Merkezi'nde konu gelişim raporu kartı (commit `26a9879`)

### Faz 3 — Dashboard Tekrar Merkezi + Öğrenme yolu
- Tekrar Merkezi kartı üç kuyruğu birleştirir (yanlış defteri + bekleyen tekrarlar + vadesi gelen kelimeler)
- CourseCenter'da Duolingo tarzı numaralı öğrenme yolu (commit `68e8f79`)

### Faz 4 — İçerik derinliği
- TYT Matematik 5 → 15 konu (Üslü, Köklü, Mutlak Değer, Bölünebilme, EBOB/EKOK, Eşitsizlikler, Kümeler, Fonksiyonlar, Problemler, Yüzde/Kâr-Zarar)
- İngilizce A2 rotası + 8 konu; Web Temelleri rotası + 8 konu (commit `f8d9df5`)

### Faz 5 — Seviye doğrulama
- `LessonSessionService.VerifyMasteryAsync`: Yetkin+ konu için ayrı `verify` kanıtı; konu kanıta dayalı "Öğrenildi" durumuna taşınır
- Şema v25: `mastery_evidence` CHECK kısıtları veri korunarak yeniden kuruldu (tablo rebuild)
- Öğrenme Merkezi'nde "Doğrula" düğmesi; çevrimdışı öğretmen "öğrendim mi" sorularını gerçek veriyle yanıtlar (commit `bd2c826`)

### Faz 6 — Online AI
- AI Öğretmen'de yanıt iptali (Durdur) — CancellationToken
- "video bul/ara" soruları gerçek YouTube Data API aramasına bağlandı; anahtar/kota/çevrimdışı durumları açıkça bildirilir, sahte sonuç yok (commit `ba01e1e`)

### Faz 7 — Dinleme + Profil
- `TtsService` (System.Speech): Windows yerel sesiyle çevrimdışı sesli okuma; İngilizce Merkezi'nde "Dinle" düğmesi
- Birleşik Profil: profil özeti + son 14 günün gerçek öğrenme geçmişi (veri yoksa bölüm gizlenir) (commit `b2a3718`)

### Faz 8 — Polisaj
- Release build + Release test: 567/567 başarılı; Debug build 0 hata
- Test sayısı plan başında 554 → 567 (MasteryVerificationTests 5, AiTutorPhase6Tests 3, ProfilePhase7Tests 4, track sayısı katalogdan türetildi)

## Bilinen sınırlar
- TTS yalnızca Windows yüklü SAPI sesleriyle çalışır; telaffuz değerlendirmesi yoktur
- YouTube araması kullanıcının kendi API anahtarına bağlıdır; anahtar yoksa uygulama elle URL eklemeyle çalışmayı sürdürür
- AI yanıt üretimi çevrimdışı kural tabanlı motora düşer; Ollama/harici sağlayıcı isteğe bağlıdır
