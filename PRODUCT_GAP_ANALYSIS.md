# Study OS — Ürün Boşluk Analizi

**Tarih:** 2026-12-07  
**Kapsam:** Mevcut Study OS kod tabanı, SQLite şeması, servisler, ViewModel'ler, View'lar, testler ve CI.  
**Yöntem:** Kod ve şema okuması; README/CHANGELOG/SINGLE_USER_AUDIT_PLAN ile karşılaştırma. Bu belge hazırlanırken **üretim veritabanı açılmadı ve yazılmadı**.  
**Amaç:** Önerilen “next-generation personal learning system” özelliklerinin hangilerinin gerçekten var, hangilerinin kısmi, hangilerinin eksik olduğunu kanıtlarıyla ortaya koymak; ardından güvenli uygulama sırasını belirlemek.

> Bu belge bir vaat listesi değildir. “Var” denilen her özellik mevcut kodda karşılığı olan özelliktir. “Kısmi” denilen özellik çalışır bir çekirdeğe sahiptir ancak istenen ürün deneyimini karşılamaz. “Eksik” denilen özellik için mevcut kodda gerçek bir akış yoktur.

---

## 1. Doğrulanmış anlık durum

| Kontrol | Sonuç |
|---|---|
| Depo / branch | `C:\Users\Baris\Videos\StudyOS_Starter\StudyOS_Starter`, `main` |
| Son commit | `9524ab6` — *Add shared UI component library for core views* |
| Uygulama sürümü | `0.7.0` (`src/StudyOS.App/StudyOS.App.csproj`) |
| Hedef framework | `net10.0-windows` (WPF, `UseWPF=true`) |
| SDK | `10.0.404`, `rollForward: latestPatch` (`global.json`) |
| SQLite şema sürümü | **v9** (`DatabaseSchema.CurrentVersion = Version9`) |
| Migration yaklaşımı | Eklemeli `CREATE TABLE/INDEX IF NOT EXISTS`; mevcut tablolarda `DROP/ALTER` yok |
| Test projesi | `tests/StudyOS.Tests`, xUnit, izole geçici SQLite |
| Son yerel doğrulama | Release build 0 uyarı / 0 hata; **249/249 test geçti** |
| README’deki test sayısı | 206 (dokümantasyon drift'i; güncel değil) |
| CI | `.github/workflows/dotnet-windows.yml` — restore, Release build, Release test |
| Navigasyon | Kodda **18** anahtar var; README “14 bölüm” diyor (dokümantasyon drift'i) |

### 1.1. Navigasyonun gerçek durumu

`MainViewModel` içindeki anahtarlar:

- **Workspace:** `dashboard`, `planner`, `subjects`, `learning`, `topic-map`, `questions`, `wrongbook`, `exams`
- **İçerik:** `learning-hub`, `resource-catalog`
- **Gelişim:** `analytics`, `achievements`, `focus`, `ai`
- **Diğer:** `english`, `coding`, `library`, `settings`

Yani “14 alan” ifadesi güncel kodla uyuşmuyor. Yeni özellikler eklenirken **yeni navigasyon alanı açmak yerine mevcut ekranların içine sekme/bölüm olarak yerleştirmek** temel kural olmalı. Aksi hâlde menü daha da kalabalıklaşır.

### 1.2. Mevcut ortak UI altyapısı

`src/StudyOS.App/Controls/` altında şu bileşenler var ve Dashboard, Analytics, Planner, Settings, ResourceCatalog tarafından kullanılıyor:

`PageHeader`, `SectionCard`, `StatCard`, `EmptyState`, `InlineError`, `Skeleton`, `Toolbar`, `Pill`, `ConfirmDialog`

`Theme.xaml` içinde tasarım token'ları, tipografi ölçeği, dönüştürücüler ve odak stilleri mevcut. Yeni ekranlar bu kütüphaneyi kullanmalı; her ekranda yeni kart/buton stili üretilmemeli.

---

## 2. Özet boşluk matrisi

| Alan | Mevcut durum | Eksik olan ürün deneyimi | Öncelik | Faz |
|---|---|---|---|---|
| A. Yanlış soru sistemi | **Kısmi** — `question_errors` tablosu, SRS, genel CRUD var; `image_path` sütunu var ama kullanılmıyor | Görsel ekleme, çözüm görseli, tekrar geçmişi, zorluk, filtre/arama, kişisel banka, PDF kitapçık | Çok yüksek | Faz 2 |
| B. Akıllı konu öğretimi | **Kısmi** — içerik alanları, mini test, alıştırma, `topic_progress` var | Adım adım öğrenme oturumu, seviyeli test, seçenek bazlı geri bildirim, 5 durumlu tutarlı ustalık | Çok yüksek | Faz 1 |
| C. Etkileşimli yazılım laboratuvarı | **Eksik** — yalnızca `learning_steps` listesi var | Veri yapıları/algoritmalar, animasyon, adım kontrolü, C# örnekleri, lab testleri | Yüksek | Faz 4 |
| D. PDF çalışma alanı | **Kısmi** — `library_items` metadata + dosyayı varsayılan uygulamada açma var | Gömülü görüntüleme, not/highlight/ink, yer imi, son sayfa, soru defterine aktarma | Yüksek | Faz 5 |
| E. İngilizce öğrenme | **Kısmi** — `flashcards` + SRS var | Kelime detayları, IPA/telaffuz, düzensiz fiiller, çalışma modları, okuma metinleri | Yüksek | Faz 3 |
| F. Odak odası | **Kısmi** — Pomodoro sayacı ve `study_sessions` kaydı var | Ders ilişkisi, görsel oda/seviye/dekor, gerçek çalışma verisine dayalı ilerleme | Orta | Faz 6 |
| G. Alışkanlık/rutin | **Eksik** | Günlük/haftalık rutinler, esnek seri, planner ile çift kayıt önleme | Orta | Faz 6 |
| H. Akıllı hatırlatıcı | **Eksik** | Tek seferlik/tekrarlı hatırlatma, erteleme, uygulama içi/tray bildirimi | Orta | Faz 6 |
| I. Akademik koç | **Kısmi** — Analytics, AI Teacher, denemeler, yanlışlar ayrı ayrı var | Verileri birleştiren deterministik koç, eksik konu tespiti, haftalık öneri, materyalden içerik | Çok yüksek | Faz 7 |
| YKS yönetimi | **Kısmi** — `exam_results` ve kullanılmayan `exam_subject_results` var | Hedefler, geri sayım, ders kırılımı, net trendi, zayıf konular | Yüksek | Faz 7 |
| Tasarım sistemi | **İyi** — token + ortak kontrol kütüphanesi var | Yeni ekranlarda tutarlılık, grafik/lab/PDF yüzeyleri | Sürekli | Tüm fazlar |
| Teknik/veri güvenliği | **İyi temel** — migration, WAL, FK, yedek/geri yükleme var | Dosya ekleri, ek yedek manifesti, bildirim altyapısı, PDF/görsel işleme | Yüksek | Faz 2+ |
| Performans | **Orta** — async servisler var | Büyük listelerde sanallaştırma, görsel/PDF arka plan işleme, gereksiz yeniden yükleme | Orta | Her faz |

---

## 3. Ayrıntılı analiz

### A. Gelişmiş yanlış soru sistemi (Karga referansı)

**Mevcut durum: Kısmi**

Kanıtlar:

- `question_errors` tablosu: `subject_id`, `topic_id`, `image_path`, `question_text`, `mistake_reason`, `solution_note`, `next_review_at`, `review_interval_days`, `is_mastered`.
- `ModuleCatalog` içindeki `wrongbook` modülü bu tabloyu genel CRUD ekranıyla yönetiyor.
- `ReviewSchedulingService` 1 → 3 → 7 → 14 → 30 gün merdivenini ve kalite değerlerini uyguluyor.
- `image_path` sütunu şemada var ancak **hiçbir View/ViewModel/servis tarafından kullanılmıyor**; görsel ekleme akışı yok.
- Çözüm görseli, zorluk, tekrar geçmişi, kişisel soru bankası ve PDF kitapçık için tablo/akış yok.
- Genel modül listesi dışında konu/ders/hatra nedeni/zorluk/çözülme durumuna göre gelişmiş filtre ve arama yok.

İstenen ile fark:

- Bilgisayardan PNG/JPG/JPEG seçme, güvenli kopyalama, önizleme, eksik dosyada çökmeme.
- Çözüm görseli ve zengin çözüm notu.
- Tekrar geçmişi (her denemenin sonucu, kalitesi, sonraki tarih).
- “Başarılı / kısmen başarılı / başarısız” sonucunun SRS'ye etkisi.
- Zorluk ve konu bazlı kişisel banka.
- Seçili sorulardan yazdırılabilir/PDF kitapçık.

Entegrasyon yaklaşımı:

- Mevcut `image_path` alanını soru görseli için kullan.
- Yeni alanlar için **mevcut tabloyu ALTER etme**; `question_error_details` ve `question_error_reviews` gibi yan tablolar ekle.
- Dosyaları SQLite BLOB olarak tutma; `%LOCALAPPDATA%\StudyOS\attachments\questions\` altında tut, DB'de göreli yol ve metadata sakla.
- Mevcut `ReviewSchedulingService` merdivenini koru; yeni sonuç etiketlerini kalite değerlerine eşle.
- Mevcut `question_errors` kayıtlarını dönüştürmeden çalışmaya devam et.

Etkilenecek dosyalar:

- `Data/DatabaseSchema.cs` (v10 migration)
- `Data/DatabaseMigrationService.cs` (doğrulama)
- `Services/ModuleCatalog.cs` (wrongbook tanımı veya özel ekran)
- `Services/ReviewSchedulingService.cs` (sonuç eşleme)
- Yeni `Services/AttachmentStorageService.cs`
- Yeni `Services/WrongQuestionService.cs`
- Yeni `ViewModels/WrongBookViewModel.cs`, `Views/WrongBookView.xaml`
- `Services/BackupService.cs` (ekleri yedekleme)

Veritabanı değişikliği: **Gerekli (v10)** — yan tablolar ve indeksler.

Test gereksinimleri: Görsel kopyalama/doğrulama, eksik dosya, silme, SRS tarih güncellemesi, geçmiş kaydı, filtre, mevcut v9 verisinin korunması, yedek/geri yükleme.

Risk: **Yüksek** — dosya yönetimi ve yedek tutarlılığı; veri kaybı riski migration ve dosya silmede.

Öncelik: **Çok yüksek** (Faz 2).

---

### B. Akıllı konu öğretim sistemi (Stuvori referansı)

**Mevcut durum: Kısmi**

Kanıtlar:

- `content_topics` içinde `summary`, `objectives`, `prerequisites`, `explanation`, `examples`, `rules`, `common_mistakes`, `exercise` alanları var.
- `lesson_questions` / `lesson_exercises` benzeri yapılar ve `topic_progress` (`not_started`, `in_progress`, `needs_review`, `learned`) mevcut.
- `LearningHubViewModel` içerik okuma, mini test, alıştırma, not ve ilerleme akışını yönetiyor.
- `learning_review_items` yanlış cevapları SRS'ye bağlıyor.
- Kişisel `topics` modülündeki `status` ile içerik `topic_progress.status` **bilinçli olarak bağımsız**; `topic_content_links` ile elle eşleştirme var.
- Adım adım “öğrenme oturumu” (giriş → kavram → anlatım → örnek → hata → uygulama → test → sonuç) tek bir yönlendirilmiş akış olarak yok.
- Testlerde kolay/orta/zor seviyesi ve seçenek bazlı öğretici geri bildirim yok; yalnızca genel `explanation` var.
- `mastery_percent` kişisel konu modülünde var; içerik ilerlemesiyle birleşik tek ustalık göstergesi değil.

İstenen ile fark:

- Yapılandırılmış, adım adım öğrenme oturumu ve oturum sonunda durum güncelleme.
- Anlatım kartlarında başlık/açıklama/örnek/formül/uyarı düzeni.
- Seviyeli sorular ve yanlış seçenek için neden açıklaması.
- “Başlanmadı / Öğreniliyor / Tekrar gerekli / Gelişiyor / İyi öğrenildi” ayrımı.
- Kişisel konu durumu ile içerik ilerlemesinin çelişmemesi.

Entegrasyon yaklaşımı:

- Faz 1'de yeni tablo açmadan, mevcut içerik alanlarını adım adım oturum akışına dönüştür.
- “Gelişiyor” ve “İyi öğrenildi” etiketlerini mevcut `status` + `mastery_percent` + test sonuçlarından **türet**; şemayı bozma.
- `topic_content_links` üzerinden kişisel konu ile içerik konusunu aynı kartta göster; otomatik ve sessiz senkronizasyon yapma, kullanıcı onayı iste.
- Seçenek bazlı geri bildirim için önce mevcut `explanation` zenginleştirilsin; gerekirse ileride `lesson_option_feedback` yan tablosu eklensin.

Etkilenecek dosyalar:

- `ViewModels/LearningHubViewModel.cs`
- `Views/LearningHubView.xaml`
- `Services/EducationContentService.cs`
- `Services/EducationContentSeedService.cs`
- `Models/EducationContentModels.cs`
- `Services/ReviewSchedulingService.cs` (durum türetme)
- Testler: `EducationContentTests.cs`, `SrsConsistencyTests.cs`, yeni öğrenme oturumu testleri

Veritabanı değişikliği: **Faz 1 için gerekli değil.** İsteğe bağlı oturum devamlılığı için ileride yan tablo eklenebilir.

Test gereksinimleri: Adım geçişleri, yanlış cevap geri bildirimi, durum türetme, açık yanlış varken “öğrenildi” engeli, mevcut içerik akışının bozulmaması.

Risk: **Orta** — mevcut öğrenme akışını yeniden düzenlerken regresyon riski.

Öncelik: **Çok yüksek** (Faz 1).

---

### C. Etkileşimli yazılım laboratuvarı (VisiGrab referansı)

**Mevcut durum: Eksik**

Kanıtlar:

- `learning_steps` tablosu yalnızca `track='coding'` adımlarını ve durumlarını tutuyor.
- `Yazılım Öğrenimi` modülü düz liste/CRUD görünümünde.
- Veri yapıları/algoritmalar için animasyon, adım modeli, kod örneği veya lab testi yok.

İstenen ile fark:

- Array, List, Linked List, Stack, Queue, Hash Table, BST.
- Linear/Binary Search, Bubble/Selection/Insertion/Merge/Quick Sort.
- Adım adım görselleştirme, geri/ileri, duraklat, sıfırla.
- Türkçe anlatım, gerçek hayat benzetmesi, C# kodu, uygulama sorusu, test.

Entegrasyon yaklaşımı:

- Mevcut `Yazılım Öğrenimi` ekranına **“Laboratuvar”** sekmesi ekle; ayrı navigasyon açma.
- Algoritma adımlarını saf C# fonksiyonlarıyla üret (`AlgorithmStep` listesi); UI bu listeyi oynatsın. Testler adım dizisini doğrulasın.
- Animasyon için WPF `Canvas`/`ItemsControl` + `DispatcherTimer`; yeni grafik paketi gerekmez.
- C# örnekleri çalıştırılabilir bir IDE değil, doğrulanmış statik örnekler olsun; güvenlik ve performans için kod çalıştırma eklenmesin.
- İlerleme için `lab_progress` yan tablosu; `learning_steps` kayıtlarını çift sayma.

Etkilenecek dosyalar:

- Yeni `Services/AlgorithmLabCatalog.cs`, `Services/AlgorithmStepGenerator.cs`
- Yeni `ViewModels/SoftwareLabViewModel.cs`
- `Views/ModuleView.xaml` yerine özel `Views/SoftwareLearningView.xaml` veya coding modülüne içerik
- `Data/DatabaseSchema.cs` (v12)
- Testler: adım üreticileri, sıralama doğruluğu, lab ilerlemesi

Veritabanı değişikliği: **Gerekli (v12)** — `lab_progress`, `lab_attempts`.

Test gereksinimleri: Her algoritmanın adım dizisi ve sonuç dizisi; geri/ileri sınırları; ilerleme kaydı; UI yüklenmesi.

Risk: **Orta** — animasyon ve UI karmaşıklığı; algoritma doğruluğu test edilebilir olduğu için teknik risk düşük.

Öncelik: **Yüksek** (Faz 4).

---

### D. PDF çalışma alanı (Dersuno referansı)

**Mevcut durum: Kısmi (yalnızca metadata ve dış açma)**

Kanıtlar:

- `library_items`: `title`, `kind`, `path_or_url`, `subject_category`.
- `LibraryResourceOpener` yalnızca izin verilen uzantıları varsayılan uygulamada açıyor; PDF'i uygulama içinde göstermiyor.
- PDF son sayfa, not, highlight, ink, yer imi, sayfa favorisi için tablo/akış yok.

İstenen ile fark:

- Gömülü PDF görüntüleme, sayfa gezinme, zoom, son sayfa.
- Kalem/fosforlu/silgi/geri al/yeniden yap, metin notu.
- Sayfa favorisi/yer imi, sayfayı soru defterine gönderme.
- Dosya taşınmış/silinmişse anlaşılır hata.

Entegrasyon yaklaşımı:

- `library_items` kaydını koru; PDF için `pdf_reading_state`, `pdf_annotations`, `pdf_bookmarks` yan tabloları ekle.
- PDF render için iki aday: **Windows.Data.Pdf** (ek paket yok, annotation overlay'e uygun) veya **WebView2** (paket + runtime, overlay zor). Faz 5 başında kısa bir teknik spike yapılmalı; varsayılan öneri Windows.Data.Pdf ve TFM'in `net10.0-windows10.0.22621.0` seviyesine çıkarılması.
- Annotation koordinatlarını sayfa boyutuna göre normalize et; zoom'dan bağımsız sakla.
- PDF dosyasını DB'ye gömme; yalnızca yol/metadata tut.
- “Soru defterine gönder” akışı, render edilen sayfa/alan görselini `attachments` altına PNG olarak kaydedip `question_errors` kaydı oluşturur.

Etkilenecek dosyalar:

- Yeni `Services/PdfDocumentService.cs`, `Services/PdfAnnotationService.cs`
- Yeni `ViewModels/PdfWorkspaceViewModel.cs`, `Views/PdfWorkspaceView.xaml`
- `Views/ModuleView.xaml`/library modülü
- `Data/DatabaseSchema.cs` (v13)
- `StudyOS.App.csproj` (yalnızca gerekliyse TFM)

Veritabanı değişikliği: **Gerekli (v13)**.

Test gereksinimleri: Metadata, eksik dosya, son sayfa, annotation CRUD, geri al/yeniden yap, sayfa → soru defteri, migration veri koruma.

Risk: **Yüksek** — PDF render/TFM değişikliği ve annotation koordinatları.

Öncelik: **Yüksek** (Faz 5).

---

### E. Gelişmiş İngilizce öğrenme (LingQ + Verblex + Hafıza Merkezi)

**Mevcut durum: Kısmi (kelime kartı + SRS)**

Kanıtlar:

- `flashcards`: `level`, `front`, `back`, `next_review_at`, `review_interval_days`, `is_mastered`.
- `english` modülü genel CRUD; `learning_steps` içinde `track='english'` adımları var.
- Kelime türü, IPA, telaffuz, örnek cümle/çeviri, düzensiz fiil, okuma metni, çalışma modları yok.

İstenen ile fark:

- Kelime detayları ve zengin kartlar.
- V1/V2/V3 düzensiz fiiller.
- Flashcards, çoktan seçmeli, iki yönlü, boşluk doldurma, yazılı cevap, karışık tekrar.
- A1/A2 okuma metinleri; kelime seçip listeye ekleme.
- Mevcut ilerlemeyi koruma.

Entegrasyon yaklaşımı:

- `flashcards` tablosunu koru; `flashcard_details` yan tablosu ekle.
- Düzensiz fiiller için ayrı `irregular_verbs` tablosu ve idempotent seed.
- Okuma için `reading_texts`, `reading_questions`, `reading_vocabulary` tabloları; özgün metinler.
- Çalışma modlarını mevcut `ReviewSchedulingService` ile aynı kalite değerlerine bağla; ikinci bir SRS yazma.
- `English` ekranını sekmeli hale getir: Kelimeler / Düzensiz Fiiller / Okuma / Tekrar.

Etkilenecek dosyalar:

- `Data/DatabaseSchema.cs` (v11)
- `Services/EducationContentSeedService.cs` (veya yeni `EnglishSeedService.cs`)
- Yeni `ViewModels/EnglishHubViewModel.cs`, `Views/EnglishHubView.xaml`
- `Services/ReviewSchedulingService.cs` (yeniden kullanım)
- Testler: seed idempotency, SRS, kelime ekleme, okuma

Veritabanı değişikliği: **Gerekli (v11)**.

Risk: **Orta** — içerik hacmi ve telif; özgün içerik üretilmeli.

Öncelik: **Yüksek** (Faz 3).

---

### F. Odak odası ve görsel ilerleme (Küçük Pomodorom)

**Mevcut durum: Kısmi**

Kanıtlar:

- `FocusViewModel`: 25/5/15 Pomodoro, başlat/duraklat/devam/sıfırla/atla, döngü takibi.
- Tamamlanan çalışma dilimleri `study_sessions` tablosuna `notes='Pomodoro'` olarak yazılıyor.
- `AchievementsViewModel` + `AchievementService`: gerçek `study_sessions`, `study_tasks`, `topic_progress`, `question_attempts` verisinden XP, seviye, seri, ısı haritası ve rozet üretiyor.
- Odak oturumunda ders seçimi, oda/dekor/seviye görseli, ortam sesi yok.

İstenen ile fark:

- Oturumda ders ve kalan süre görünümü.
- Gerçek çalışma verisine dayalı oda seviyesi ve dekorasyon.
- İsteğe bağlı, varsayılan kapalı ortam sesi.

Entegrasyon yaklaşımı:

- Mevcut Pomodoro'yu bozmadan `FocusView` içine ders seçici ve oda paneli ekle.
- Oda seviyesini `AchievementService` XP/seviye verisinden türet; ayrı ve sahte bir ilerleme sistemi kurma.
- Dekorasyonları vektörel XAML parçalarıyla çiz; görsel dosya yönetimi yükü ekleme.
- Oda teması/seçili dekor gibi küçük tercihleri `app_settings` içinde sakla; yeni tablo açma.
- Ortam sesi varsayılan kapalı; WPF `MediaPlayer` ile yerel dosya, yoksa özellik gizli.

Etkilenecek dosyalar:

- `ViewModels/FocusViewModel.cs`
- `Views/FocusView.xaml`
- `Services/AchievementService.cs` (seviye eşlemesi)
- `Services/FocusSessionService.cs` (ders/etiket)
- Testler: süre kaydı, seviye türetme, ders ilişkisi

Veritabanı değişikliği: **Faz 6 başlangıcında gerekmez**; ders ilişkisi için `study_sessions` yan tablosu veya `notes` kullanımı ayrıca değerlendirilmeli. (Mevcut şemada `study_sessions`'a yeni sütun eklenemez; yan tablo tercih edilmeli.)

Risk: **Düşük–Orta** — mevcut çalışan sayaç akışını bozmamak.

Öncelik: **Orta** (Faz 6).

---

### G. Alışkanlık ve rutin sistemi (Rise + Disciplined)

**Mevcut durum: Eksik**

Kanıtlar:

- `study_tasks` görevleri var; tekrar eden alışkanlık, tamamlanma geçmişi, esnek seri yok.
- `PlannerService` haftalık planlama ve yeniden planlama yapıyor; alışkanlık modeli yok.

İstenen ile fark:

- Günlük/haftalık alışkanlıklar, belirli günler, başlangıç/bitiş, hatırlatma saati.
- Haftalık/aylık görünüm, tamamlanma oranı, en uzun seri, geçmiş.
- Planner ile entegrasyon; aynı iş için iki kayıt oluşturmama.
- Cezalandırmayan esnek seri.

Entegrasyon yaklaşımı:

- `habits`, `habit_schedules`, `habit_completions` tabloları.
- Planner görünümünde alışkanlık occurrence'larını ayrı rozetle göster; tamamlanınca istenirse bağlı `study_task` kaydını da aynı transaction'da güncelle.
- Seri hesabı “bugün/geçmiş” penceresinde esnek olsun; bir gün kaçırınca sıfırlama yerine “en uzun seri” ve “son 7/30 gün oranı” öne çıksın.

Etkilenecek dosyalar:

- `Data/DatabaseSchema.cs` (v14)
- Yeni `Services/HabitService.cs`
- Yeni `ViewModels/HabitsViewModel.cs`, `Views/HabitsView.xaml` (Planner içinde sekme)
- `PlannerViewModel`, `PlannerView.xaml`
- Testler: tekrar günleri, tamamlanma, seri, planner çift kayıt engeli

Veritabanı değişikliği: **Gerekli (v14)**.

Risk: **Orta** — planner ile veri tutarlılığı.

Öncelik: **Orta** (Faz 6).

---

### H. Akıllı hatırlatıcı (Myscot)

**Mevcut durum: Eksik**

Kanıtlar:

- Uygulamada hatırlatma tablosu, zamanlayıcı servisi veya bildirim akışı yok.
- Mevcut `FocusViewModel` yalnızca kendi sayacı için `DispatcherTimer` kullanıyor.

İstenen ile fark:

- Tek seferlik/günlük/hafta içi/belirli günler/haftalık tekrar.
- Erteleme, tamamlandı, öncelik, açıklama.
- Windows bildirim altyapısının gerçekten desteklediği özellikler; overlay yok, otomatik başlangıç yok.

Entegrasyon yaklaşımı:

- `reminders` tablosu ve `ReminderService` (uygulama içi zamanlayıcı).
- İlk sürümde uygulama içi hatırlatma merkezi + isteğe bağlı tepsi balonu. Yeni paket gerektiren toast altyapısı ancak ayrı bir kararla eklenmeli.
- Sistem başlangıcında otomatik çalışma varsayılan **kapalı**; kullanıcı açıkça seçmeli.
- Erteleme kayıtları `reminders` içinde tutulmalı; sessizce silinmemeli.

Etkilenecek dosyalar:

- `Data/DatabaseSchema.cs` (v14)
- Yeni `Services/ReminderService.cs`
- Yeni `ViewModels/RemindersViewModel.cs`, `Views/RemindersView.xaml` (Planner/Ayarlar içinde)
- `App.xaml.cs` / `MainWindow.xaml.cs` (yaşam döngüsü)
- Testler: zaman hesaplama, erteleme, kapalıyken tetiklenmeme

Veritabanı değişikliği: **Gerekli (v14)**.

Risk: **Orta** — arka plan zamanlayıcı ve bildirim davranışı.

Öncelik: **Orta** (Faz 6).

---

### I. Akademik koç ve akıllı planlama (Sınavify + Knowunity + Stuvori)

**Mevcut durum: Kısmi**

Kanıtlar:

- `AnalyticsViewModel` haftalık gerçek metrikleri, bağlantılı/bağlantısız oturum ayrımını ve az veri uyarısını gösteriyor.
- `AiTutorViewModel` çevrimdışı, kural tabanlı yerel yanıt üretiyor; API anahtarı yok.
- `exam_results`, `question_errors`, `learning_review_items`, `topic_progress`, `study_tasks`, `study_sessions`, `flashcards` verileri mevcut.
- Bu verileri tek bir koç ekranında birleştiren, “sonraki adım” öneren deterministik servis yok.
- PDF/TXT/görselden materyal üretme akışı yok; AI tarafından üretilen içerik ile kaynak içerik ayrımı yok.

İstenen ile fark:

- Bugünkü durum, güçlü alanlar, geliştirilmesi gereken alanlar, yaklaşan tekrarlar, son deneme, haftalık değerlendirme, önerilen sonraki adım.
- Gerçek veriden öneri; yetersiz veride bunu açıkça söyleme.
- Materyalden özet/kavram/kart/mini test üretimi; kaynak ve AI açıklamasını ayırma.

Entegrasyon yaklaşımı:

- Faz 1'de `AcademicCoachService` için **salt okunur** veri toplama katmanı hazırla; Faz 7'de UI'ya bağla.
- Koç ekranını yeni navigasyon olarak değil, **Gelişim Analizi içinde bir sekme** ve Dashboard'da özet kart olarak sun.
- Kurallar deterministik ve açıklanabilir olsun (“son 3 denemede matematik neti düştü” gibi); istatistiksel tahmin uydurma.
- Materyal üretimi Faz 7'de yalnızca TXT/MD ve yapıştırılan metinle başlasın; PDF metin çıkarımı ayrı ve lisansı doğrulanmış bir kütüphane kararı gerektirir.
- AI üretimi mevcut kural tabanlı `AiTutor` üzerinden ilerlesin; üretilen içerik “AI önerisi” olarak etiketlensin, doğrulanmış kaynak sayılmasın.

Etkilenecek dosyalar:

- Yeni `Services/AcademicCoachService.cs`
- Yeni `ViewModels/AcademicCoachViewModel.cs`
- `Views/AnalyticsView.xaml` (sekme) ve `Views/DashboardView.xaml` (özet)
- `Services/AiTutorViewModel` / `AiTutorViewModel.cs`
- Testler: kural çıktıları, yetersiz veri, veri doğruluğu, kaynak/AI ayrımı

Veritabanı değişikliği: **Koç için gerekmez**; hedefler için Faz 7'de `exam_targets` (v15).

Risk: **Orta** — yanlış/yanıltıcı öneri üretme riski; “tahmin” ve “gerçek” ayrımı net olmalı.

Öncelik: **Çok yüksek** (Faz 7).

---

### J. YKS ve sınav yönetimi

**Mevcut durum: Kısmi**

Kanıtlar:

- `exam_results`: doğru/yanlış/boş, `net_score` otomatik (`doğru − yanlış/4`).
- `exam_subject_results` tablosu şemada var ancak **hiçbir servis/ViewModel/View kullanmıyor**.
- Hedef bölüm/üniversite, sınava kalan süre, ders bazında ilerleme, net trend grafiği, zayıf konu listesi yok.

İstenen ile fark:

- TYT/AYT hedefleri, ders kırılımı, net değişim grafiği, konu bazlı yanlış analizi, zayıf konular, geri sayım, haftalık hedefler.
- Puan/sıralama tahmini varsa kaynak/yıl ve “tahmin” uyarısı; ÖSYM verisi yoksa sayı uydurmama.

Entegrasyon yaklaşımı:

- Mevcut `exam_subject_results` tablosunu kullanıma aç; deneme kaydına ders kırılımı ekle.
- Hedefler için `exam_targets` (sınav türü, yıl, hedef net/bölüm) tablosu; puan/sıralama tahmini yapma.
- Trend grafiğini mevcut WPF çizim yaklaşımıyla (Polyline/bar) yap; grafik paketi ekleme.
- Zayıf konuları `exam_subject_results` + `question_errors` + `topic_progress` üzerinden türet; veri yoksa “yeterli veri yok” göster.

Etkilenecek dosyalar:

- `Services/ModuleCatalog.cs` (exams modülü genişletme)
- Yeni `Services/ExamAnalyticsService.cs`
- `ViewModels/AnalyticsViewModel.cs` / `Views/AnalyticsView.xaml`
- `Data/DatabaseSchema.cs` (v15)
- Testler: net hesabı, ders kırılımı, trend, hedef, veri yokluğu

Veritabanı değişikliği: **Gerekli (v15)** — `exam_targets`; `exam_subject_results` zaten var.

Risk: **Orta** — yanlış yönlendirici puan tahmini riski; tahmin yapılmayacak.

Öncelik: **Yüksek** (Faz 7).

---

## 4. Tasarım sistemi boşlukları

**Mevcut:** Token'lar, tipografi, ortak kontroller, responsive testler, odak/klavye davranışı büyük ölçüde var.

**Kalan işler:**

- Yeni ekranlarda `PageHeader`, `SectionCard`, `StatCard`, `EmptyState`, `InlineError`, `Skeleton`, `Toolbar`, `Pill`, `ConfirmDialog` kullanımı zorunlu olmalı.
- Grafikler için ortak bir `ChartCard`/bar bileşeni; her ekranda farklı çizim üretilmemeli.
- PDF/lab gibi yoğun yüzeylerde 1366×768 ve 1920×1080 davranışı ayrıca doğrulanmalı.
- Uzun metin, boş durum, yükleniyor ve hata durumları yeni akışlarda da test edilmeli.
- Yeni navigasyon alanı açmama kuralı korunmalı; yeni özellikler mevcut ekranlarda sekme/bölüm olarak yer almalı.

---

## 5. Teknik ve veri güvenliği boşlukları

### 5.1. Migration

- Mevcut yaklaşım yalnızca eklemeli `CREATE`; bu nedenle yeni sütunlar için **mevcut tablolar ALTER edilmemeli**.
- Yan tablo (1:1 veya 1:N) stratejisi kullanılmalı.
- Her migration için v9 → yeni sürüm yükseltme testi ve veri koruma testi yazılmalı.
- Migration sırasında transaction, foreign key ve indeks korunmalı.

### 5.2. Dosya depolama

- `question_errors.image_path` var ama kullanılmıyor; yeni görseller için güvenli servis yok.
- Dosyalar `%LOCALAPPDATA%\StudyOS\attachments\` altında, GUID adlarla, uzantı ve içerik imzası doğrulanarak saklanmalı.
- DB'de yalnızca göreli yol/metadata tutulmalı; BLOB kullanılmamalı.
- Eksik dosya uygulamayı çökertmemeli; “dosya bulunamadı” durumu gösterilmeli.

### 5.3. Yedekleme

- `BackupService` yalnızca SQLite dosyasını yedekliyor; ekler/PDF'ler yedek kapsamında değil.
- Faz 2'den itibaren yedek manifesti ve eklerin paketlenmesi gerekir; geri yüklemede eksik ekler raporlanmalı.
- Mevcut DB yedek/geri yükleme davranışı korunmalı.

### 5.4. Bildirimler

- Uygulama içi hatırlatma + isteğe bağlı tepsi bildirimi ilk güvenli adım.
- Yeni paket gerektiren toast altyapısı ayrı karar; otomatik başlangıç varsayılan olmamalı.

### 5.5. PDF ve metin çıkarma

- PDF render için ek paketsiz `Windows.Data.Pdf` öncelikli aday; TFM yükseltmesi ayrı spike.
- PDF metin çıkarma ihtiyacı doğarsa lisansı uygun bir kütüphane (ör. PdfPig) ayrı değerlendirilmeli; körü körüne paket eklenmemeli.
- Faz 7 materyal üretimi ilk aşamada TXT/MD ile sınırlı tutulmalı.

### 5.6. Performans

- Yeni listelerde sanallaştırma (`VirtualizingStackPanel`) kullanılmalı.
- PDF render ve görsel işleme arka planda, UI thread'i bloklamadan yapılmalı.
- Her ekran açılışında tüm veritabanını yeniden yükleyen sorgulardan kaçınılmalı; sayfalama/filtreleme tercih edilmeli.
- Animasyonlar ölçülü; lab animasyonu kullanıcı kontrollü olmalı.

---

## 6. Risk kaydı

| Risk | Etki | Azaltma |
|---|---|---|
| Migration sırasında veri kaybı | Yüksek | Eklemeli yan tablolar, transaction, v9→yeni yükseltme testi, üretim DB'ye dokunmama |
| Dosya/DB tutarsızlığı | Yüksek | Göreli yol + metadata, eksik dosya toleransı, yedek manifesti |
| Mevcut öğrenme akışının bozulması | Orta | Faz 1'de davranış testleri, kademeli UI değişimi |
| PDF/TFM değişikliğinin build/CI'ı bozması | Orta | Faz 5 başında spike, ayrı commit, CI doğrulaması |
| Bildirimlerin dikkat dağıtması | Orta | Varsayılan kapalı, kullanıcı kontrolü, overlay yok |
| Koç önerilerinin yanıltıcı olması | Orta | Deterministik kurallar, “yetersiz veri” ve “tahmin” etiketleri |
| Navigasyon kalabalığı | Orta | Yeni özellikleri mevcut ekranlara sekme olarak ekleme |
| Testlerin yavaş/kırılgan olması | Düşük | İzole geçici DB, sabit TimeProvider, deterministik algoritma testleri |

---

## 7. İlk güvenli uygulama dilimi

Tek seferde tüm fazları uygulamak yerine ilk dilim şu olmalı:

1. **Faz 1:** Adım adım öğrenme oturumu + durum türetme + koç veri katmanı (şema değişikliği yok).
2. **Faz 2:** Yanlış soru görselleri + tekrar geçmişi + filtreler + güvenli dosya/backup altyapısı (v10).
3. Her dilim sonunda Release build, tüm testler ve izole UI kontrolü.

Bu sıra, kullanıcıya en çok değer katan “öğren ve yanlışını düzelt” döngüsünü güçlendirirken veri kaybı riskini düşük tutar. PDF, lab ve koç gibi büyük yüzeyler, temel veri ve dosya altyapısı oturduktan sonra eklenmeli.

---

## 8. Belge bakımı

- Bu belge uygulama ilerledikçe her faz sonunda güncellenmeli.
- “Tamamlandı” denilen her madde için test ve gerçek UI doğrulaması referansı eklenmeli.
- README'deki test sayısı, navigasyon sayısı ve tamamlanan özellik listesi gerçek kodla eşitlenmeli.
