# STUDY OS — DEVİR TESLİM VE DEVAM PLANI (Faz 7 ve Sonrası)

> Bu belge, Study OS projesini başka bir yapay zekâ ajanına (veya geliştiriciye) devretmek için yazılmıştır.
> Projenin mevcut durumunu, sabit kuralları, teknik desenleri ve sonraki fazın (Faz 7) tam uygulama planını içerir.
> **Bu belgeyi okumadan hiçbir kod değişikliği yapma.** Şüphede kalınca mevcut kodu oku, varsayma.

---

## 1. PROJE KİMLİĞİ VE TEKNOLOJİ

| Konu | Değer |
|---|---|
| Proje adı | Study OS — çevrimdışı öncelikli kişisel öğrenme sistemi (Windows) |
| Repo kökü | `C:\Users\Baris\Videos\StudyOS_Starter\StudyOS_Starter` (git deposu, branch `main`, remote `origin`) |
| Stack | C#, WPF, .NET 10 (`net10.0-windows10.0.19041.0`), XAML, MVVM, CommunityToolkit.Mvvm, Microsoft.Data.Sqlite, xUnit |
| Veritabanı | Yerel SQLite: `%LOCALAPPDATA%\StudyOS\studyos.db` — WAL + foreign key açık, eklemeli migration sistemi |
| UI dili | Tümü Türkçe (etiketler, mesajlar, dokümantasyon) |
| Tasarım | Premium dark; `Resources/Theme.xaml` merkezî; arka plan `#191919`, kart `#1F1F1F`, ikincil `#252525` |

### Klasör yapısı
```
src/StudyOS.App/
  Data/        DatabaseSchema.cs (v14), DatabaseMigrationService.cs, EntityRepository.cs
  Models/      (record ağırlıklı model kayıtları)
  Services/    (iş mantığı + veri erişimi; DI ile MainViewModel'e enjekte edilir)
  ViewModels/  (CommunityToolkit [ObservableProperty]/[RelayCommand])
  Views/       (her modül için .xaml + .xaml.cs; code-behind yalnızca UI mekaniği)
  Controls/    (ortak kontroller: PageHeader, SectionCard, StatCard, EmptyState, InlineError, Skeleton, Toolbar, Pill, ConfirmDialog)
  Resources/   Theme.xaml
tests/StudyOS.Tests/   (xUnit; 342 test, hepsi izole TempDatabase ile)
```

### Mevcut 14+ navigasyon alanı
Dashboard, Learning Hub (konu öğrenme + mini test), Wrong Book (yanlış soru defteri — Faz 2), English Hub (Faz 3), Software Learning + Algorithm Lab (Faz 4), PDF Workspace (Faz 5), Planner, Analytics (Gelişim Analizi), Mock Exams (Denemeler), Focus (Odak — Faz 6'da 3 sekmeye genişletildi), AI Tutor, Resource Catalog, Achievements, Settings.

---

## 2. MEVCUT DURUM (DEVİR ANI)

- **Faz 1–5 tamamlandı** ve `2dd50a9` commit'iyle commit edildi (v13 şema). Push EDİLMEDİ.
- **Faz 6 tamamlandı ve doğrulandı** (v14 şema: `habits`, `habit_completions`, `reminders`; odak odası seviyeleri; esnek streak politikası). Release build **0 uyarı / 0 hata**, testler **342/342**.
- **Faz 6 değişiklikleri henüz COMMIT EDİLMEDİ** — çalışma ağacında 25 dosya (11 değişiklik + 14 yeni) bekliyor. Commit/push yalnızca kullanıcının açık talimatıyla yapılır (aşağıda biçim var).
- `DatabaseSchema.CurrentVersion = 14`. Migration zinciri: v1 → … → v13 → v14 (zincire dokunma, sadece yeni sürüm ekle).

### Faz 6'da eklenenler (bağlam için)
- `Services/HabitService.cs` + `HabitProgressPolicy.cs` — CRUD, ToggleCompletion, `LinkTaskCompletionAsync` (Planner entegrasyonu, `ON CONFLICT DO NOTHING`), esnek streak (bugün bozmaz, kaçan gün seriyi durdurur ama geçmişi sıfırlamaz, en uzun seri korunur, haftalık alışkanlıkta hafta bazlı seri).
- `Services/ReminderService.cs` + `ReminderSchedulePolicy` — once/daily/weekdays/weekly/specific_days; 'once' tetiklenince pasifleşir; tekrarlılar gün içinde 1 kez; erteleme 1 dk–24 saate clamp. Overlay/toast/autostart YOK (bilinçli kapsam dışı).
- `Services/FocusRoomService.cs` — oda seviyesi 1–5, yalnızca gerçek `study_sessions` toplam dakikasından (eşikler 0/120/480/1200/2400); `Pomodoros` sayacı yalnızca `notes='Pomodoro'` satırlarını sayar.
- `Views/HabitsPanelView`, `RemindersPanelView` UserControl'leri; `FocusView.xaml` 3 sekme. Yeni ana menü öğesi YOK.

---

## 3. SABİT KURALLAR (İHLAL ETME)

1. **Commit/push yalnızca kullanıcının açık talimatıyla.** Push main'e gider — her push öncesi sorman gerekir.
2. **Üretim veritabanına dokunma.** Testler yalnızca `tests/StudyOS.Tests/TempDatabase.cs` ile izole geçici SQLite kullanır. Testi gerçek kullanıcının DB'sine bağlama.
3. **Migration geçmişini değiştirme/atlatma.** Sadece yeni versiyon ekle (sıradaki: **v15**), eski script'lere dokunma, sıralamayı bozma. Foreign key + indeks + transaction koru.
4. **Her fazın sonunda doğrula:** `dotnet clean` → `dotnet build -c Release` → `dotnet test -c Release`. Gerçek sonuçları (test sayısı, uyarı sayısı) `CHANGELOG.md`'ye yaz. Derlemek yetmez — kullanıcı akışlarını doğrula.
5. **Sahte veri / sahte özellik YOK.** Uydurma istatistik, uydurma AI, uydurma puan/sıralama üretme. Yetersiz veri varsa bunu açıkça söyle.
6. **Yeni ana menü öğesi ekleme.** Yeni yetenekleri mevcut sayfalara sekme/kart/panel olarak bağla.
7. **MVVM kuralları:** View'da iş mantığı yok; ViewModel'de SQL yok; veri erişimi Services/Repository'de; DI mevcut App.xaml.cs → MainViewModel zinciriyle uyumlu; UI thread'i bloklama.
8. **Gereksiz NuGet paketi yok.** Özellikle Faz 7'de PDF metin çıkarma kütüphanesi eklemek ayrı kullanıcı kararıdır — ilk sürümde ekleme.
9. **Offline-first:** hesap/bulut/telemetri/Firebase yok. AI kural tabanlı (`AiTutor`) kalır; online AI ayrı, isteğe bağlı sağlayıcı mimarisi olarak düşünülür, API anahtarı koda yazılmaz.
10. **Dosyalar DB'ye BLOB gömülmez** — güvenli uygulama veri klasöründe saklanır, DB'de yol + metadata tutulur, eksik dosyada çökme yok (`AttachmentStorageService.cs` deseni).
11. **Tasarım sistemi parçalanmaz:** yeni modüller Theme.xaml + ortak Controls ile yapılır; her sayfada farklı kart/buton stili icat etme. 1366×768 kullanılabilir, 1920×1080 düzgün ölçeklenmeli; boş ekranlarda EmptyState; focus görünümü korunur.
12. **Mevcut çalışan özellikleri sebepsiz yeniden yazma/silme.** Kullanıcı verisini koru.

---

## 4. TEKNİK DESENLER (KOD YAZARKEN ŞUNLARA UY)

### EntityRepository API (HAYATİ NOT: cancellationToken ALMAZ)
```csharp
// src/StudyOS.App/Data/EntityRepository.cs
Task<List<Dictionary<string, object?>>> QueryAsync(string sql, params (string Name, object? Value)[] parameters);
Task<long> InsertAsync(string table, Dictionary<string, object?> values);
Task UpdateAsync(string table, long id, Dictionary<string, object?> values);
Task DeleteAsync(string table, long id);
Task<int> ExecuteAsync(string sql, params (string Name, object? Value)[] parameters);
```
- Parametre sözdizimi: `QueryAsync("SELECT ... WHERE id = @id", ("@id", id))`.
- Satır → kayıt eşlemesi yaparken **`Normalize()` kullan**: metin alanları NULL gelebilir; Faz 6'da bu nedenle "bugün zaten tetiklendi" kontrolü sessizce bozulmuştu (EntityRepository.Text() NULL'ları boş string'e çeviren davranışla düzeltildi). Yeni servislerde NULL güvenli eşleme yaz (örnek: `HabitService.MapHabit`, `ReminderService.MapReminder`).
- Servis metodları `CancellationToken` taşımaz (repository imzası buna izin vermiyor) — bu mevcut kurala uy.

### TempDatabase test deseni
```csharp
// tests/StudyOS.Tests/TempDatabase.cs — ctor açar, Dispose temizler (ClearAllPools + klasör silme)
var db = new TempDatabase();
var repo = new EntityRepository(db.Path);   // migration otomatik çalışır
try { /* test */ } finally { db.Dispose(); }
// veya liste + class-level Dispose deseni (HabitTests.cs'e bak)
```

### Migration ekleme deseni
- `DatabaseSchema.cs`: `Version15Script` + `Version15Tables` listesi tanımla, `CurrentVersion = Version15`, tablo/indeks adlarını kayıtlara ekle.
- `DatabaseMigrationService.cs`: v15 script'ini migrasyon listesine sırayla ekle.
- Test: `MigrationTests.cs`'te "bir önceki sürüm DB'si → yeni sürüme yükselir, eski veri korunur" testi yaz (örnek: `VersionFourteenDatabase_UpgradesToFifteen`).

### Yeni ekran/panel deseni
- ViewModel: CommunityToolkit `[ObservableProperty]`, `[RelayCommand]`; servisleri ctor'dan al.
- MainViewModel: case/switch ile modül yükleme — mevcut `MainViewModel.cs`'teki navigate desenine bak.
- UI: `Controls` kütüphanesinden PageHeader/SectionCard/EmptyState kullan; yeni kontrol gerekirse önce mevcut kontrolü genişletmeyi değerlendir.
- WPF görünümleri `tests/StudyOS.Tests/WpfViewLoadTests.cs`'e eklenmelidir (her yeni XAML için yükleme testi).

### Seed deseni
- `EnglishSeedService` / `EducationContentSeedService`: idempotent seed (varsa atlama). Yeni içerik seed'lerinde aynı deseni izle.

---

## 5. SONRAKİ FAZ: FAZ 7 — AKADEMİK KOÇ, YKS VE MATERYAL (v15)

**Hedef:** Tüm öğrenme verisini birleştirip "şimdi ne çalışmalıyım?" sorusuna gerçek veriyle cevap veren koç; YKS hedefleri ve materyalden çalışma içeriği üretimi.

### 5.1 Şema (v15 — eklemeli)
```sql
CREATE TABLE IF NOT EXISTS exam_targets (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  exam_type TEXT NOT NULL,             -- 'tyt' | 'ayt'
  exam_year INTEGER NULL,
  target_net REAL NULL,
  target_department TEXT NULL,
  target_university TEXT NULL,
  notes TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE IF NOT EXISTS weekly_goals (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  week_start TEXT NOT NULL,            -- YYYY-MM-DD (Pazartesi)
  title TEXT NOT NULL,
  target_minutes INTEGER NULL,
  target_count INTEGER NULL,
  notes TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);
-- İndeks: ix_weekly_goals_week (week_start)
```

### 5.2 Mevcut veri kaynakları (kullanılacak tablolar — bunları OKU, boş tablolar için "veri yok" göster)
- `exam_results` (id, exam_date, …) + `exam_subject_results` (exam_result_id FK → exam_results, ders kırılımı — **şu an hiç kullanılmıyor, Faz 7'de kullanıma açılacak**; şema satır ~202, `DatabaseSchema.cs`).
- `question_errors` (yanlış defteri), `learning_review_items` (SRS), `topic_progress` (konu durumu), `study_tasks` (planner), `study_sessions` (odak), `flashcards`, `habits`/`habit_completions` (Faz 6).
- Hazır altyapı: `Services/AcademicCoachDataService.cs` (Faz 1'de yazıldı, salt okunur koç snapshot'ı: `AcademicCoachSnapshot` + `HasEnoughData` + `WeakAreas`). Bunu genişlet veya altına `AcademicCoachService` ekle — silme, üzerine kur.

### 5.3 Akademik koç ekranı
- **Yeni navigasyon YOK.** `Views/AnalyticsView.xaml` + `ViewModels/AnalyticsViewModel.cs` içine "Koç" sekmesi; `DashboardView.xaml` + `DashboardViewModel.cs`'e özet kart.
- 7 bölüm: (1) Bugünkü durum, (2) Güçlü alanlar, (3) Geliştirilmesi gereken alanlar, (4) Yaklaşan tekrarlar, (5) Son deneme değerlendirmesi, (6) Haftalık çalışma değerlendirmesi, (7) Önerilen sonraki adım.
- **Deterministik kurallar** (örnekler):
  - Son 2-3 denemede bir dersin neti düşüyorsa → o dersin konularına bak, zayıf konuyu öner.
  - Bir konuda ≥N yanlış birikmişse → "tekrar gerekli" durumu + SRS kuyruğuna yönlendir.
  - `learning_review_items`'te bugün/aşan tekrar varsa → "yaklaşan tekrarlar".
  - Uzun süredir (ör. 14+ gün) çalışılmayan konuları listele.
  - Haftalık planın tahmini süresi gerçek kullanılabilir süreden çok yüksekse → "aşırı dolu plan" uyarısı.
  - İngilizce kelime tekrarı birikmişse (vocabulary SRS) → kısa çalışma önerisi.
- **Yetersiz veri:** `AcademicCoachSnapshot.HasEnoughData` mantığını koru (≥3 çalışma günü VEYA ≥1 deneme VEYA ≥10 soru denemesi); yetersizse `InsufficientDataMessage` göster.
- Tahmin niteliğindeki her çıktı açıkça "tahmin" etiketi taşır; puan/sıralama tahmini **üretme** (gerçek ÖSYM verisi yok).

### 5.4 YKS bölümü
- TYT/AYT hedefleri: `exam_targets` CRUD (hedef net, hedef bölüm/üniversite — genişletilebilir model).
- Sınava kalan süre (sabit sınav tarihi; 2026 YKS tarihi kullanıcının ayarlayabileceği alanda olsun — uydurma varsayılan tarih yerine kullanıcı girişi + bilinen tarih önerisi).
- Ders bazında konu ilerlemesi, deneme ders kırılımı (`exam_subject_results` UI'a bağlanacak), net trendi grafiği (AnalyticsView'daki mevcut grafik desenini kullan), zayıf konular listesi.
- Haftalık hedefler: `weekly_goals` CRUD; ilerleme `study_sessions`/`study_tasks` gerçek verisinden hesaplanır.
- **Yasak:** uydurma puan/sıralama; kaynak+yıl belirtilmemiş tahmin.

### 5.5 Materyalden öğrenme
- **İlk sürüm kapsamı:** TXT/MD dosyası veya yapıştırılan metin → özet, kavram listesi, bilgi kartı (flashcard'a eklenebilir), mini test, tekrar sorusu.
- Üretim mevcut kural tabanlı `AiTutor` mimarisi üzerinden (servis katmanında yeni `MaterialStudyService`).
- **AI çıktısı her zaman "AI önerisi" etiketli** gösterilir; kaynak metin ile AI açıklaması görsel olarak AYRI sunulur. AI çıktısı otomatik doğrulanmış kabul edilmez.
- PDF metin çıkarma bu fazda YOK (lisanslı kütüphane kararı kullanıcıya sorulur; roadmap §12 açık soru).
- Görünüm önerisi: Analytics veya Learning Hub altına sekme/panel — yeni ana menü yok.

### 5.6 Dosya planı (Faz 7)
- `Data/DatabaseSchema.cs` (v15), `Data/DatabaseMigrationService.cs` (v15).
- Yeni: `Services/AcademicCoachService.cs` (kurallar), `Services/ExamAnalyticsService.cs` (net trendi, ders kırılımı), `Services/MaterialStudyService.cs`.
- Yeni: `ViewModels/AcademicCoachViewModel.cs` (+ gerekirse ExamTargetsViewModel, MaterialStudyViewModel).
- Düzenleme: `ViewModels/AnalyticsViewModel.cs`, `Views/AnalyticsView.xaml` (Koç + YKS sekmeleri); `DashboardViewModel.cs` + `DashboardView.xaml` (özet kart); `Services/ModuleCatalog.cs` (denemelerde ders kırılımı girişi).
- Testler: `AcademicCoachTests.cs`, `ExamAnalyticsTests.cs`, `MaterialStudyTests.cs`; `MigrationTests.cs`'e v14→v15; `WpfViewLoadTests.cs`'e yeni/duzenlenen görünümler.

### 5.7 Faz 7 test listesi
- Koç kural çıktıları: düşen net tespiti, biriken tekrar, uzun süre çalışılmayan konu, aşırı dolu plan.
- Yetersiz veri senaryosu (boş DB → mesaj gösterilir, çökme yok).
- Net hesabı ve ders kırılımı doğruluğu (`exam_subject_results`).
- Net trendi verisi sıralaması.
- Materyal → özet/kart/test üretimi; kaynak metin ile AI çıktısının ayrımı.
- `exam_targets`/`weekly_goals` CRUD + doğrulama.
- v14 → v15 migration (eski veri korunur).
- Regresyon: mevcut 342 testi bozma.

### 5.8 Faz 7 kabul kriterleri
- Koç ekranı gerçek veriyle 7 bölümü dolduruyor; veri yoksa bunu açıkça söylüyor.
- YKS hedefleri + geri sayım görünüyor; ders kırılımı kaydedilip görüntüleniyor.
- Net trendi ve zayıf konular gerçek veriden geliyor.
- TXT/MD metinden özet/kart/mini test üretilebiliyor; her AI çıktısında "AI önerisi" etiketi var.
- Hiçbir yerde uydurma puan/sıralama yok.
- Release build 0 hata; tüm testler yeşil; CHANGELOG/README/roadmap güncel.

### 5.9 Faz 7 sonrası teslim raporu (kullanıcıya)
1. Tamamlanan / kısmen / yapılmayan özellikler. 2. Değişen dosyalar. 3. Eklenen migration'lar. 4. Kaç test çalıştı / kaç başarılı. 5. Release build sonucu. 6. Performans/mimari notlar. 7. Sonraki en mantıklı adım.
Güncellenecek dokümanlar: `CHANGELOG.md`, `README.md` (v15, yeni test sayısı, şema tablosuna v15 satırı), `IMPLEMENTATION_ROADMAP.md` (Faz 7 Durum satırı), `PRODUCT_GAP_ANALYSIS.md` (I bölgesi + özet tablo).

---

## 6. FAZ 7'DEN SONRA: YOLUN SONU VE İSTEĞE BAĞLI PARÇALAR

Roadmap'teki 7 fazın hepsi bitince misyon tamamlanır. Kalan bilinçli boşluklar (yapılmayacak, kullanıcı isterse ayrı görev):
- Tray balonu / Windows toast bildirimi (hatırlatıcılar için — paket kararı gerekir).
- Aylık takvim görünümü (alışkanlıklar), ortam sesleri (varsayılan kapalı).
- PDF metin çıkarma (Faz 7 materyal akışına sonradan bağlanabilir).
- Python/Java desteği (Algorithm Lab C#-öncelikli, genişletilebilir).
- Online AI sağlayıcı mimarisi (ayrı, isteğe bağlı, API anahtarı dışarıda).

Bu parçaların hiçbiri kullanıcının açık talebi olmadan başlatılmaz.

---

## 7. ÇALIŞMA AKIŞI (HER FAZ İÇİN TEKRARLANACAK)

1. İlgili roadmap bölümünü + mevcut ilgili servisleri/ViewModel'leri oku (önce incele, sonra yaz).
2. Kodu yaz: şema → migration → model → servis (+ saf politika sınıfı) → ViewModel → View → test.
3. `dotnet build -c Release` — 0 hata/0 uyarı hedefle.
4. `dotnet test -c Release` — hepsi yeşil; yeni özellikler için unit + servis + migration + regresyon testi.
5. UI'ı 1366×768 boyutunda kontrol et (WpfViewLoadTests + mümkünse görsel inceleme).
6. Dokümantasyonu güncelle (CHANGELOG, README, IMPLEMENTATION_ROADMAP, PRODUCT_GAP_ANALYSIS).
7. Kullanıcıya faz raporu ver. Commit/push'ı yalnızca açık istekle yap.
8. Kritik hata kalmadan sonraki faza geçme.

### Commit biçimi (yalnızca açık talimatla)
```
git add -A
git commit -m "<Türkçe başlık>: <kısa özet>

- <madde 1>
- <madde 2>

Generated by Mistral Vibe.
Co-Authored-By: Mistral Vibe <vibe@mistral.ai>"
```
(Not: trailer heredoc ile eklenir; main'e push öncesi ayrıca sorman gerekir — main protected niteliğinde, her push bir critical action'dır.)

---

## 8. BİLİNEN TUZAKLAR / DERS ALINMIŞ HATALAR

1. `EntityRepository` satır eşlemesinde NULL metin → "boş string" davranışı; yeni eşlemede NULL güvenli ol (`Normalize()`).
2. Aynı ViewModel olayı aynı değerle yeniden tetikleniyorsa yan etkiyi koru (Faz 4: `OnSelectedModuleChanged` QuizFeedback'i sıfırlıyordu).
3. XAML'de StaticResource olarak kullanılan converter'lar `App.xaml`'de tanımlı olmalı (Faz 3: `InverseBoolToVisibility` eksikti).
4. `exam_subject_results` tablosu var ama hiç kullanılmıyor — Faz 7'de açılırken mevcut deneme kayıt akışını bozmadan ekle (deneme sonucu kaydederken ders kırılımı isteğe bağlı kalsın).
5. Testlerde üretim DB yolu asla kullanılmaz; `TestPaths.cs`/`TempDatabase.cs` desenine sadık kal.
6. Tablolar/dersler `sort_order` gibi alanlara sıralı erişim ister — sorgu yazarken şemayı tekrar kontrol et (Faz 2'de `topics.sort_order` sorgu hatası yaşandı).

---

## 9. HIZLI DOĞRULAMA KOMUTLARI

```bash
cd /c/Users/Baris/Videos/StudyOS_Starter/StudyOS_Starter
git status --short          # Faz 6'nın 25 dosyası hâlâ commit'siz olabilir
git log --oneline -3        # 2dd50a9 = Faz 1-5 (v13)
dotnet clean
dotnet build -c Release
dotnet test -c Release      # beklenen: 342 yeşil (Faz 7 sonrası daha fazla)
```

**GÜNCELLEME (Faz 7 sonrası):** Faz 1–7 tamamlandı (v15, 360 test yeşil, Release build 0 uyarı/0 hata). Faz 6 ve Faz 7 değişiklikleri henüz commit edilmedi (commit/push yalnızca açık kullanıcı talimatıyla). 7 fazlık misyon tamamlandı; kalan parçalar (toast bildirimi, aylık takvim, ortam sesi, PDF metin çıkarma, Python/Java, online AI) ancak kullanıcı açıkça isterse başlatılır.
