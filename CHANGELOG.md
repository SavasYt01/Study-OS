# Değişiklik günlüğü

> **Güncel durum tek kaynağı:** [`README.md`](README.md) → “Test sonuçları ve CI”. Aşağıdaki kayıtlar kendi tarihlerine aittir; 2026-11-30 turundaki tüm değişiklikler `0dea43c` olarak commit/push edildi.

## Faz 7 — Akademik koç, YKS ve materyal (2026-12-07, yerel çalışma ağacı, commit/push yok)

- **v15 eklemeli şema:** `exam_targets` (TYT/AYT hedef net, yıl, opsiyonel hedef tarih + geri sayım, hedef bölüm/üniversite) ve `weekly_goals` (hafta başı, dakika/görev sayısı hedefi); `ix_weekly_goals_week` indeksi. Mevcut tablolar korunur; `exam_subject_results` (v3'ten beri boş duran tablo) kullanıma açıldı.
- **Akademik koç:** `AcademicCoachService` — gerçek tablolardan (`study_sessions`, `study_tasks`, `learning_review_items`, `exam_results`, `exam_subject_results`, `question_attempts`) deterministik kurallarla 6 kart + "önerilen sonraki adım" üretir. Kural sırası: vadesi geçmiş tekrar → düşen net → eksik ders kırılımı → zayıf alan → tamamlanmamış haftalık plan. Yetersiz veri (≥3 çalışma günü / ≥1 deneme / ≥10 soru denemesi) açıkça bildirilir; o durumda öneri üretilmez. Puan/sıralama tahmini hiç üretilmez.
- **YKS sekmesi:** `ExamAnalyticsService` + `ExamAnalyticsViewModel` — hedef CRUD (geri sayım yalnızca kullanıcı tarih girdiyse), deneme + ders kırılımı kaydı (kırılım varsa net kırılımdan hesaplanır), net trendi, ders bazında son iki deneme trendi ("düşüyor" etiketi), haftalık hedef CRUD ve gerçek oturum/görev verisinden haftalık ilerleme özeti.
- **Materyalden çalışma:** `MaterialStudyService` — TXT/MD dosyası veya yapıştırılan metinden kural tabanlı özet, kavram listesi, bilgi kartı, boşluk doldurma mini test (4 şık, deterministik) ve tekrar soruları üretir. Tüm çıktı "AI önerisi (kural tabanlı üretim; doğrulanmış kaynak değildir)" etiketiyle ve kaynak metinden ayrı gösterilir. PDF metin çıkarma bu sürümde kapsam dışıdır.
- **Navigasyon:** yeni ana menü öğesi yok. `AnalyticsView` dört sekmeye genişletildi (Analiz / Akademik Koç / YKS / Materyalden Çalış); `DashboardView`'a yalnızca yeterli veri varken görünen "Akademik Koç — önerilen sonraki adım" özet kartı eklendi.
- **Testler:** `AcademicCoachTests` (5: boş DB yetersiz veri, tekrar önceliği, düşen net kuralı, zayıf alan tespiti, plansız hafta önerisi), `ExamAnalyticsTests` (6: kırılımdan net hesabı, trend/düşüş, hedef CRUD + geri sayım, haftalık hedef + gerçek ilerleme), `MaterialStudyTests` (6: kısa metin reddi, üretim, dosya, PDF reddi, eksik dosya, determinizm), v14→v15 migration testi. Toplam **360/360**.
- **Doğrulama:** `dotnet clean` → `dotnet build -c Release` → **0 uyarı / 0 hata**; `dotnet test -c Release` → **360/360**. Üretim DB açılmadı, yazılmadı. Commit/push yapılmadı.

## Faz 6 — Odak odası, alışkanlık ve hatırlatma (2026-12-07, yerel çalışma ağacı, commit/push yok)

- **v14 eklemeli şema:** `habits` (günlük/haftalık/belirli günler, gün listesi, tarih aralığı, hatırlatma saati, arşiv), `habit_completions` (`UNIQUE(habit_id, completed_on)` çift kayıt engeli) ve `reminders` (5 tekrar türü, öncelik, erteleme); `ix_habit_completions_habit` ve `ix_reminders_active` indeksleri. Mevcut tablolar korunur.
- **Alışkanlıklar:** `HabitService` + saf `HabitProgressPolicy`. Esnek seri: bugün tamamlanmamış olması seriyi bozmaz; kaçırılan geçmiş gün seriyi durdurur ama geçmişi asla sıfırlamaz; en uzun seri ve son 30 gün tamamlanma oranı; haftalık alışkanlıkta hafta bazlı seri. Haftalık ızgara (7 gün), bugün tamamlandı/geri al toggle'ı, arşiv/geri alma.
- **Planner entegrasyonu:** `LinkTaskCompletionAsync` bağlı görev tamamlanmasını aynı kayıtla işaretler; `ON CONFLICT DO NOTHING` ile aynı iş için iki kayıt oluşmaz.
- **Hatırlatıcılar:** `ReminderService` + saf `ReminderSchedulePolicy`. Tek seferlik/günlük/hafta içi/haftalık/belirli günler; 'once' tetiklenince pasifleşir, tekrarlılar gün içinde bir kez görünür; erteleme 1 dk–24 saat aralığına sıkıştırılır ve `snoozed_until`'de tutulur. Overlay yok, otomatik başlangıç yok, yeni toast paketi yok.
- **Odak odası:** `FocusRoomService` toplam kayıtlı çalışma dakikasından (yalnızca gerçek `study_sessions`) 1–5 arası oda seviyesi türetir; 5 dekor seviyeyle açılır; uygulama açık kalmak ödül üretmez.
- **Navigasyon:** yeni ana menü öğesi eklenmedi; Odak sayfası üç sekmeye genişletildi (Odaklanma / Alışkanlıklar / Hatırlatıcılar) — `HabitsPanelView` ve `RemindersPanelView`.
- **Bulunan ve düzeltilen ürün hatası:** `ReminderService`/`HabitService` satır eşlemesi NULL metinleri boş string'e çeviriyordu; "bugün zaten tetiklendi" kontrolü bozuluyordu. Eşleme normalize edildi.
- **Testler:** `HabitTests` (12: takvim kuralları, esnek seri, haftalık seri, 30 günlük oran, servis akışları), `ReminderTests` (7: zaman kuralları, erteleme, acknowledge, arşiv), `FocusRoomTests` (4: seviye eşikleri teorisi, gerçek veriden türetme), v14 migration testi; `WpfViewLoadTests` 16 görünüme çıktı. Toplam **342/342**.
- **Doğrulama:** `dotnet clean` → `dotnet build -c Release` → **0 uyarı / 0 hata**; `dotnet test -c Release` → **342/342**. Üretim DB açılmadı, yazılmadı. Commit/push yapılmadı.

## Faz 5 — PDF çalışma alanı (2026-12-07, yerel çalışma ağacı, commit/push yok)

- **Teknik spike tamamlandı:** `StudyOS.App.csproj` TFM `net10.0-windows10.0.19041.0`'a çıkarıldı; ek NuGet paketi olmadan **Windows.Data.Pdf** ile yerleşik PDF render doğrulandı. WebView2 kullanılmadı.
- **v13 eklemeli şema:** `pdf_reading_state` (son sayfa + zoom), `pdf_bookmarks`, `pdf_annotations` yan tabloları; `library_items` kayıtları ve mevcut tablolar korunur. Migration öncesi yedek, transaction ve bütünlük kontrolleri mevcut akıştan geçer.
- **PDF görüntüleme:** `PdfDocumentService` sayfaları arka planda PNG'ye render eder, 8 girişli LRU önbelleği tutar; PDF dosyası belleğe/DB'ye gömülmez, yalnızca yol + metadata saklanır. Sayfa ileri/geri, sayfa numarası ile atlama, zoom 0,5×–2,5×, son kalınan sayfa ve zoom `pdf_reading_state`'te kalıcıdır.
- **İşaretleme araçları:** kalem (ink polyline), fosforlu kalem (highlight dikdörtgeni), metin notu, silgi ve geri al/yeniden yap; annotation geometrileri normalize (0–1) koordinatlarda JSON olarak saklanır, farklı pencere boyutlarında ölçeklenir.
- **Yer imi ve favori sayfa:** sayfa başına toggle yer imi, etiketli kayıt, yer imi listesinden sayfaya atlama.
- **Yanlış defterine aktarma:** açık sayfanın tamamı veya seçilen alanı `CropPngRegion` ile kırparak hata nedeni, ders/konu seçimi ve kaynak bilgisiyle yanlı defterine soru olarak kaydedilir.
- **Dosya dayanıklılığı:** taşınmış/silinmiş PDF için anlaşılır hata; bozuk/parola korumalı dosyada çökme yerine logged `InvalidOperationException`; `.pdf` uzantısı zorunlu.
- **Testler:** `PdfWorkspaceTests` (9 test: kayıt idempotensi, eksik dosya bayrağı, okuma durumu clamp, yer imi toggle, annotation undo/redo/belge geçişi, yanlış defterine aktarım, geçersiz yol reddi, **gerçek minimal PDF render'ı**, kırparak görsel doğrulama), `MigrationTests.VersionTwelveDatabase_UpgradesToThirteen_CreatingPdfTables` ve `WpfViewLoadTests`'e `PdfWorkspaceView` eklendi (14 görünüm).
- **Doğrulama:** `dotnet build StudyOS.sln -c Release` → **0 uyarı / 0 hata**; `dotnet test -c Release` → **Başarısız: 0, Başarılı: 308, Atlanan: 0, Toplam: 308**. Üretim DB açılmadı, yazılmadı. Commit/push yapılmadı.

## Faz 4 — Etkileşimli yazılım laboratuvarı (2026-12-07, yerel çalışma ağacı, commit/push yok)

- **v12 eklemeli şema:** `lab_progress` ve `lab_attempts` yan tabloları; mevcut yazılım öğrenme akışı korunur.
- **Algoritma kataloğu:** 7 veri yapısı (Array, List, Linked List, Stack, Queue, Hash Table, BST) ve 7 algoritma (Linear/Binary Search, Bubble/Selection/Insertion/Merge/Quick Sort) için Türkçe anlatım, gerçek hayat benzetmesi, C# kod örneği ve adım üreteci (`AlgorithmLabCatalog`, `AlgorithmStepGenerator`).
- **Adım adım görsel ilerleme:** ileri/geri/duraklat/yeniden başlat; her adımda işlem açıklaması ve dizi/düğüm görselleştirmesi; ilerleme `lab_progress`'ta, denemeler `lab_attempts`'ta saklanır.
- **Ekran:** yeni `SoftwareLearningView` mevcut yazılım modülüyle aynı yerde; konu iki farklı yerde takip ettirilmez.
- **Test hata düzeltmesi:** `QuizFeedback` sıfırlanma hatası giderildi (`OnSelectedModuleChanged` aynı modül yenilendiğinde de tetikleniyordu).
- **Testler:** `AlgorithmLabTests` (5) dahil toplam **298/298**. Release build 0 uyarı / 0 hata. Üretim DB açılmadı. Commit/push yapılmadı.

## Faz 3 — İngilizce öğrenme (2026-12-07, yerel çalışma ağacı, commit/push yok)

- **v11 eklemeli şema:** `flashcard_details` (tür, IPA, telaffuz, örnek cümle), `irregular_verbs` (V1/V2/V3), `reading_texts`, `reading_questions`; mevcut `flashcards` satırları korunur.
- **İçerik seed'i:** 60 kelime + 32 düzensiz fiil + 4 seviyelendirilmiş özgün okuma metni; idempotent seed, tekrar çalıştırmada çoğaltma yapmaz (`EnglishSeedService`).
- **8 çalışma modu:** flashcards, çoktan seçmeli, İngilizce→Türkçe, Türkçe→İngilizce, boşluk doldurma, yazılı cevap, karışık tekrar, düzensiz fiil testi; SRS mevcut `ReviewSchedulingService` kuralıyla çalışır.
- **Okuma alanı:** metin içinde kelimeye dokununca anlam, örnek cümle görüntülenir ve kelime tekrar listesine eklenebilir.
- **Ekran:** yeni `EnglishHubView`; `InverseBoolToVisibility` converter eksik kaynak hatası ve pratik bitiş özeti görünürlüğü düzeltildi.
- **Testler:** `EnglishTests` (3) dahil; Faz 4 başında toplam **298/298**. Üretim DB açılmadı. Commit/push yapılmadı.

## Faz 2 — Yanlış soru sistemi ve dosya altyapısı (2026-12-07, yerel çalışma ağacı, commit/push yok)

- **v10 eklemeli şema:** `question_error_details` (görsel yolları, zorluk, kaynak, çözüm notu) ve `question_error_reviews` (tekrar geçmişi); mevcut `question_errors` verisi korunur.
- **Dosya ekleri:** `AttachmentStorageService` PNG/JPEG magic byte doğrulaması, güvenli ad üretimi, `%LOCALAPPDATA%` altında öğe kimliğine göre klasörleme; sahte uzantı, geçersiz tür ve aşırı büyük dosya reddedilir. Eksik dosya okumayı çökertmez.
- **Yanlış defteri ekranı:** `WrongBookView` ile soru listesi, ders/konu/hata nedeni/zorluk filtreleri, arama; soru + çözüm görseli ekleme; `WrongQuestionService` CRUD, silme onayı ve koruma.
- **Tekrar sonuçları:** Başarılı / Kısmen başarılı / Başarısız sonuçları kaliteye çevrilir ve sonraki tekrar zamanını belirler; tekrar geçmişi `question_error_reviews`'te.
- **Soru kitapçığı:** `WrongBookletDocumentBuilder` seçili sorulardan yazdırılabilir kitapçık üretir (FlowDocument; PDF kütüphanesi kullanılmadı).
- **Yedekleme:** `BackupService` tam yedek artık tek `.zip` içinde veritabanı + attachment dosyaları + SHA-256 `manifest.json` taşır; geri yükleme manifesti doğrular.
- **Bulunan hata düzeltmeleri:** `SaveCoreAsync` erken dönüş hata kaydından sonra satır kaydedemiyordu; `topics.sort_order` sorgu hatası düzeltildi.
- **Testler:** `WrongQuestionTests` (4) + `AttachmentStorageTests` (4) + yedekleme testleri; Faz 3 öncesi toplam **298/298**. Üretim DB açılmadı. Commit/push yapılmadı.

## Faz 1 — Temel öğrenme deneyimi (2026-12-07, yerel çalışma ağacı, commit/push yok)

- **Adım adım öğrenme oturumu:** İçerik Merkezi'nde konu; `Giriş → Kavram → Anlatım → Örnek → Sık hatalar → Uygulama → Mini test → Sonuç → Durum güncelleme → Sonraki tekrar` sırasıyla 10 adımlı oturuma dönüştürüldü. Adım durumu yalnızca oturum içinde tutulur; şema değişmedi, yeni navigasyon eklenmedi.
- **Türetilmiş beş öğrenme durumu:** Yeni `LearningProgressPolicy` saf fonksiyonu `Başlanmadı / Öğreniliyor / Tekrar gerekli / Gelişiyor / İyi öğrenildi` etiketlerini mevcut `topic_progress.status`, doğru/yanlış deneme sayıları, alıştırma ve video kanıtlarından türetiyor. Açık yanlış varken “İyi öğrenildi” engeli aynen korunuyor; DB'ye yeni durum yazılmıyor.
- **Seviyeli mini test ve seçenek geri bildirimi:** `QuizLevelPolicy` soru sırasına göre Kolay/Orta/Zor etiketi veriyor (şema değişikliği yok). `QuizChoiceViewModel` ile doğru cevap, kullanıcının seçimi ve yanlış seçim seçenek düzeyinde işaretlenip açıklama gösteriliyor; hata nedeni kaydı korunuyor.
- **Kişisel konu bağlantısı:** `topic_content_links` üzerinden bağlı kişisel konular Giriş adımında ad, durum ve ustalık yüzdesiyle salt okunur gösteriliyor. İsim benzerliğine göre otomatik eşleştirme yapılmıyor.
- **Akademik koç veri temeli:** Yeni `AcademicCoachDataService` çalışma günü/süresi, görev, açık tekrar, soru denemesi, deneme neti ve zayıf konuları salt okunur topluyor; yetersiz veri mesajı üretiyor. Faz 7 UI'si bu fazda eklenmedi.
- **Testler:** `LearningSessionTests` ile durum türetme tablosu, 10 adım sırası/gezinme, seviye etiketleri, seçenek geri bildirimi, kişisel konu bağlantısı ve koç anlık görüntüsü kapsandı; mevcut quiz VM testi yeni seçenek modeline uyarlandı. Toplam **265/265** test geçti.
- **Doğrulama:** `dotnet build StudyOS.sln --no-restore --configuration Release` → 0 uyarı / 0 hata; `dotnet test StudyOS.sln --no-build --no-restore --configuration Release` → **Başarısız: 0, Başarılı: 265, Atlanan: 0, Toplam: 265**. İzole DB ile gerçek WPF kontrolü: İçerik Merkezi 1000 DIP (1250 px), 1366×768 ve 1920×1080 boyutlarında açıldı; oturum başlığı, adım etiketleri, konu listesi, Kolay/Orta/Zor etiketleri ve yanlış seçim geri bildirimi görünür. Kanıt: `%TEMP%\opencode\studyos_ui_faz1\*.png` ve `ui_check_summary.txt` (repo dışı). Üretim DB açılmadı/yazılmadı. Faz 1 değişiklikleri commit/push edilmedi.

## Tek kullanıcı denetimi P1 + P2 düzeltmeleri (2026-11-30, yerel çalışma ağacı)

- **P1-1:** `questions` modülüne silme koruması eklendi; `lesson_quiz_map` veya `question_attempts` olan sorular silinmez ve neden gösterilir. Katalog soruları listede “Yerleşik”, kullanıcı soruları “Kendi sorun” olarak etiketlenir. Şema sürümü değişmedi.
- **P1-2:** Kurulum uyarısı profil oluşturulana kadar yalnızca Genel Bakış’ta görünür; Ayarlar’dan profil düzenleme her zaman erişilebilir.
- **P1-3:** Geçmiş gün/hafta için açık mesaj eklendi; öneriler varsayılan olarak seçili gelmez, onay açık kullanıcı seçimi ister.
- **P1-4:** `PlannerViewModel`, Analytics haftalık sayısal metrikler, Settings/ResourceCatalog/ExerciseViewModel ve açılış kararı test edildi; yanlış adlandırılmış onboarding testleri düzeltildi.
- **P2:** XAML kaynak regresyon testleri, XML ayrıştırma, converter `Convert`/`ConvertBack` tabloları, `Version9Tables` doğrulaması, içerik anlatım alanı kontrolleri, `CopyCode` hata mesajı, görev işareti kaldırmada önceki durumun korunması, kritik `AutomationId`’ler ve MSBuild tabanlı repo kökü eklendi. Analytics’te bağlantısız oturum süresi artık yalnızca açık haftayı kapsıyor.
- **Test izolasyonu düzeltmesi:** `MigrationTests.CreateVersionFiveDatabase` ve `EducationContentTests` v3/v4 yardımcıları havuzlu bağlantı açıyordu; fiziksel bağlantı dosyada kilit bıraktığı için rollback sırasında `File.Replace` “dosya kullanılıyor” hatası veriyordu. Tam suite'te diğer testlerin `ClearAllPools()` çağrısı bunu tesadüfen maskeliyordu. `Pooling=false` ile giderildi; ilgili testler tek başına filtrelendiğinde de geçiyor.
- Doğrulama: `dotnet clean` → 0 uyarı / 0 hata; `dotnet build --no-restore --configuration Release` → 0 uyarı / 0 hata; `dotnet test --no-restore --configuration Release` → **Başarısız: 0, Başarılı: 206, Atlanan: 0, Toplam: 206**. İzole WPF smoke: 16 ekran açıldı, `stdout`/`stderr` 0 bayt, kurulum banner’ı yalnızca Genel Bakış’ta göründü. Üretim DB açılmadı/yazılmadı. `0dea43c` commit/push edildi; canlı CI [#46382720060](https://github.com/SavasYt01/Study-OS/actions/runs/46382720060) başarılı (206/206).

## Tek kullanıcı denetimi P0 düzeltmeleri (2026-11-30, yerel çalışma ağacı)

- `PlannerService` isteğe bağlı `TimeProvider` alıyor; üretim `TimeProvider.System` ile aynı davranıyor, planner testleri sabit Pazartesi 08:00 ile saat bağımlılığından Kurtarıldı. `DateTime.Now` service ve planner testlerinden kaldırıldı.
- Konu durumu testleri tek sözlüğe çekildi: `studying` yerine `in_progress`; arşiv geri yükleme ve v5→v6 migration beklentisi `unknown`.
- `DashboardViewModel` oluşturma zamanı saniye hassasiyetine indirildi; aynı saniyede açılan oturum artık yanlışlıkla “önceki açılıştan kalan” sayılmıyor. Test gerçek “Aktif oturum:” metnini doğruluyor.
- README güncel durum, test sayısı, TFM notu ve commit/push ifadesi gerçek duruma eşitlendi.
- Doğrulama: `dotnet clean StudyOS.sln --configuration Release` → 0 uyarı / 0 hata; `dotnet build --no-restore --configuration Release` → 0 uyarı / 0 hata; `dotnet test --no-restore --configuration Release` → **Başarısız: 0, Başarılı: 177, Atlanan: 0, Toplam: 177**. İzole WPF smoke: 16 ekran açıldı, `stdout`/`stderr` 0 bayt, `ERROR`/`CLICK FAIL` yok. Üretim DB açılmadı/yazılmadı. Commit/push yapılmadı; `HEAD` / `origin/main` `0aaeaa5`. CI canlı çalışması doğrulanmadı.

## Yeniden denetim düzeltmeleri (2026-11-25, yerel çalışma ağacı)

- Plan önizlemesi hafta değişiminde temizleniyor; onay sırasında aynı haftadaki tüm görevlerin anlık görüntüsü ve önerilen görevin tarih/saat/süre/öncelik/durumu doğrulanıyor. Sonradan eklenen veya değişen görev eski öneriyi geçersiz kılıyor.
- Aktif oturumun süresi canlı gösteriliyor; önceki uygulama çalışmasından kalan oturum için kapalı kalma süresini saymayan sıfırlama eylemi var. Devam eden oturum başka göreve sessizce taşınmıyor.
- Modül formunda çift kaydetme/yeni kayıt düğmeleri kaldırıldı; değişiklik kaybında onay, düzenlemeden vazgeçince yeni forma dönüş ve yüklenme göstergeleri eklendi.
- Video/alıştırma durum metinleri artık yeni kaynak bazlı sayaçlardan türetiliyor; eski konu bayraklarıyla çelişmiyor. Genel Bakış önerilen menüde sabit kaldı. Onboarding okul/uygunluk bloklarının isteğe bağlı olduğu ve sonradan düzenlenebildiği açıklanıyor.
- Bu turdaki ek düzeltmeler: flashcard cevabı derecelendirmeden önce gizleniyor; bağlı SRS yanlış defteri kaydı aynı transaction içinde güncelleniyor/silinirken yetim bırakılmıyor; geçmiş gün/saatlere plan önerilmiyor; Planner tamamlanma zamanı tutarlı; arşivlenen kayıtlarda kalıcı silme düğmesi gizli; konu durum seçenekleri tek sözlükte ve favori düğmeleri mevcut durumu gösteriyor. İlerleme/not/kaynak/alıştırma yazımları transaction'a alındı; açılışta beklenmedik UI hataları loglanıyor.
- Önceki turda **177/177** test geçmişti. Bu ek düzeltmelerden sonra Release build 0 uyarı/0 hata verdi; testler henüz tekrar çalıştırılmadı. `git diff --check` whitespace hatası vermedi. Gerçek WPF pencere smoke kontrolü bilgisayar otomasyon yardımcısı bağlanamadığı için tamamlanamadı; üretim DB kullanılmadı. Commit/push yapılmadı.

## Haftalık planlama, v9 ve doğrulama turu (2026-11-25) – `e314064` ile push edildi

- **Şema:** `DatabaseSchema.CurrentVersion = 9`; yeni `study_task_plan_details` (`planned_time`, `priority`) ve `study_session_task_links` yan tabloları eklendi. `study_tasks` / `study_sessions` üzerinde `DROP/DELETE/ALTER` yok; v2–v8 → v9 zinciri, yeni DB ve rebuild yolları test edildi.
- **Planlama:** `Çalışma Planım` haftalık gruplama, boş hafta/yükleme hatası, isteğe bağlı `HH:mm` saati (“Saat belirtilmedi”), `low/normal/high` önceliği ve görev seçimiyle mevcut düzenleme akışını içeriyor. Tarih/saat otomatik değiştirilmiyor.
- **Süre ve oturum:** tamamlanmış bağlı oturumlar gerçekleşen dakikayı hesaplar; aktif oturumlar ayrı, bağlantısız oturumlar genel çalışma süresidir. Genel Bakış saat/önceliğe göre sıralar ve “Bu görevle oturum” bağlantısını yan tabloya yazar; ikinci oturum açılmaz.
- **Yeniden planlama:** öneri okunur önizlemedir; okul/uygunluk blokları ve günlük hedef dikkate alınır. Yalnızca kullanıcının seçip onayladığı öneriler tek transaction'da yazılır; ret veya hata durumunda hiçbir görev tarih/saati değişmez.
- **Yeniden planlama kapanışı:** aynı günde uygun saat yoksa gösterilen haftanın diğer günleri yakınlığa göre denenir; öneri yeni günü/saati açıkça gösterir. Onaylanan ertelenmiş görev aynı transaction'da `planned` yapılır; seçilmeyen veya geri alınan öneri `postponed` durumunu korur. Hafta dışına taşıma önerisi yoktur (kullanıcı haftayı değiştirip yeniden önizleyebilir).
- **Dosya kapısı doğrulaması:** `HEAD 8a28e40` içindeki `DatabaseFileGate.EnterExclusiveAsync` dosya başına `SemaphoreSlim` tutar; `Enter`/`EnterAsync` kilit alınmadan sayacı artıramaz, dolayısıyla quiescence ile dosya değişimi arasına yeni bağlantı giremez. Kanıt: `MigrationTests.FileGate_ExclusiveLease_BlocksNewConnections_UntilReleased`, `...ReleasesGate_WhenQuiescenceTimesOut`, `...SerializesConcurrentReplacers` ve `VersionOneMigration_BlocksNewConnections_DuringFileReplace`. Bu turda koda ekleme yapılmadı; kaynak/HEAD doğrulandı.
- **Analiz/AI/startup:** haftalık gerçek metrikler, bağlı/bağlantısız oturum ayrımı, metrik bazlı az veri eşikleri; Türkçe `İ`/`i̇` niyet normalizasyonu; genel plan yanıtı konu saymıyor; seed uyarıları açılışta gösteriliyor.
- **Test boşluğu kapandı:** yeni `PlannerTests.cs` migration, alan doğrulama, ertelenen görev düzenleme, haftalık gruplama, süre karşılaştırması, önizleme/onay/ret/rollback, günler arası öneri, ertelenmiş durumun `planned` geçişi ve geri alma, analiz eşikleri, AI niyetleri ve isim birleştirmeme senaryolarını kapsıyor; toplam 158 → 172.
- **Doğrulama:** `dotnet clean` → tamamlandı; `dotnet build --no-restore -c Release` → 0 uyarı / 0 hata; `dotnet test --no-restore -c Release` → **Başarısız: 0, Başarılı: 172, Atlanan: 0, Toplam: 172**. İzole WPF smoke: `STUDYOS_DATABASE_PATH=...\Temp\opencode\studyos_smoke_v9\studyos.db`, planner ekranı açıldı, `stdout`/`stderr` boş; salt-okunur DB kontrolü `schema_version=9`, `integrity_check=ok`, FK 0, `app_errors=0`, v9 tabloları mevcut. Üretim DB hash’i değişmedi. CI canlı çalışması bu turda doğrulanmadı.
- **Açık ürün kararları:** ön koşul grafiği, bilinmeyen/boş arşiv durumunun geri alma politikası, profil kapsamına göre içerik filtreleme/kişiselleştirme ve kullanıcı eşleştirmelerinin ilerleme metriklerine dahil edilmesi; seçenekler/etki `DEVELOPMENT_PLAN.md` §0.2’de.

## Belge temizliği (2026-11-25, v8 anı) – kod değişikliği yok, commit/push yok

- Tek seferlik `RESEARCH_VALIDATION.md` araştırma notu silindi; lisans/idAA karar özeti `DEVELOPMENT_PLAN.md` ve `PROJECT_AUDIT.md` içinde korundu.
- README, SECURITY, CONTRIBUTING, DEVELOPMENT_PLAN, PROJECT_AUDIT, ROADMAP, YAPTIKLARIM ve NEXT_STEP_PROMPT; `8a28e40` sonrası durum, o anki gerçek 158 test çıktısı, geri yüklemenin uygulanmış olduğu ve kalan açık işlerle eşitlendi.
- Kod iddiaları yeniden okundu: bilinmeyen/boş arşiv durumu hâlâ `not_started` gösteriliyor (açık); profil kapsamı menü sırasına ek olarak ilk ders tohumlamasını ve onboarding doğrulamasını etkiliyor; genel AI “çalışma/plan” yanıtı konu saymıyor.
- O doküman turunda build, test, WPF ve CI çalıştırılmadı; üretim DB yalnızca salt-okunur doğrulandı (v5, `integrity_check=ok`, FK 0, `app_errors=0`, hash değişmedi).

## 0.7.0 bakım turu (2026-11-25) – `8a28e40` ile push edildi

- **P0 veri güvenliği:** `DatabaseFileGate` ile dosya değiştirme öncesi gerçek bağlantı sayacı ve WAL checkpoint doğrulaması; `ClearAllPools()` güvenme bırakıldı. v1 etiketli ama v2+/bilinmeyen tablo içeren DB migration'ı veri kaybını önlemek için durduruluyor. İleri sürüm DB/yedek reddediliyor.
- **P0 restore:** koruyucu yedek ve geri dönüş doğrulaması artık mevcut dosyanın kendi sürümünü kullanıyor; eski sürümlü hedefte geri alma başarısız olmuyordu, düzeltildi. Forensic `studyos_failed_restore_*.db` kopyaları korunuyor.
- **P1 SRS/ilerleme:** doğru cevaplar tek `ReviewSchedulingService` kuralına bağlandı (yanlış sonrası ilk doğru 14 gün, 30 değil); yanlış defteri notu kullanıcı notunu ezmiyor; `last_quality=0` geçerli puan olarak okunuyor; `learned` guard’ı konuya bağlı açık yanlış kayıtları engelliyor.
- **P1 seed:** alıştırma/quiz içerik güncellemeleri kalıcı kimlikleri ve kullanıcı geçmişini koruyor; katalog dışı kaynak bağlantıları otomatik silinmiyor, uyarı olarak raporlanıyor.
- **P2 arayüz:** menü/odak/boş durum ve quiz seçenek akışları düzeltildi; Genel Bakış gerçek veriden besleniyor.
- **Test/CI:** yeni migration/restore/SRS/seed/UI/pending-review regresyonları eklendi; workflow SDK pin’i `global.json` ile eşitlendi (canlı çalışma doğrulanmadı).
- **Doğrulama (kod turu):** `dotnet clean -c Release` → tamamlandı; `dotnet build --no-restore -c Release` → 0 uyarı / 0 hata; `dotnet test --no-restore -c Release` → **Başarısız: 0, Başarılı: 158, Atlanan: 0, Toplam: 158**. `git diff --check` yalnızca LF/CRLF uyarıları; üretim DB hash’i değişmedi.

## Ek Aşamalar kapanışı (2026-11-25) – o turda commit/push yok, sonra `8a28e40` ile push edildi

- **Düzeltildi – exclusive file gate:** `DatabaseFileGate.EnterExclusiveAsync` dosya başına `SemaphoreSlim` alıyor; quiescence bu kilit altında bekleniyor, `Enter`/`EnterAsync` yalnızca sayaç artışı için kilidi bekliyor. Migration replace, rollback ve restore/geri alma swap'leri özel kilidi yalnızca dosya işlemi süresince tutuyor; zaman aşımı/iptal kilidi sızdırmıyor. Async bağlantı yolu `RegisterAsync` kullanıyor. Kanıt: `MigrationTests` içinde 5 yeni test (`FileGate_ExclusiveLease_BlocksNewConnections_UntilReleased`, `...ReleasesGate_WhenQuiescenceTimesOut`, `...SerializesConcurrentReplacers`, `VersionOneMigration_BlocksNewConnections_DuringFileReplace` ve mevcut gate testi); Migration/Backup filtresi 25/25.
- **Düzeltildi – manuel kayıt kuyruğu:** `ModuleViewModel.InsertCurrentRecordAsync` gerçek yeni id'yi aynı transaction'da alıp `legacy_review_schedule` yazıyor; update/silme de aynı transaction'da senkronize oluyor. Ustalık `1 → 0` yeniden açılıp ilk güne dönüyor; SRS bağlantılı yanlış kayıt için ikinci `legacy:` kartı oluşturulmuyor. Kanıt: yeni `LegacyReviewScheduleSyncTests` 7 test/7 geçti; `WrongBook_MasteryAdvancesReviewInterval` ve `ReviewScheduleFailure_RollsBackMasteryUpdate` korundu.
- **Düzeltildi – çalışma oturumu:** `DashboardViewModel.ToggleSessionAsync` gerçek `study_sessions` satırı açıp kapatıyor; `ÇALİŞMA RİTMİ` kartı butonu ve yerel saat kaydı eklendi. Ertelenen görevler bugün listesinden çıkarıldı, `study_tasks` satırı değiştirilmiyor. Kanıt: `DashboardTests` 2 yeni test; izole WPF smoke'ta buton tıklandı, DB'de yerel saatli oturum satırı oluştu.
- **Düzeltildi – AI/Analiz/tarih:** AI öğretmeninde İngilizce/kelime niyeti genel "çalışma/plan" ve tekrar kontrolünden önce geliyor; matematik/TYT/AYT/yazılım niyetlerinde konu sayısı `content_topics` üzerinden. Genel “çalışma/plan” yanıtı açık görev sayısını veriyor, konu saymıyor. Analiz `Konu` metriği `topic_progress` ilerlemesi, ustalık içerik adımlarından hesaplanıyor; eşleştirme tablosu çift sayım yapmıyor. `exam_date` varsayılanı yerel takvim günü (uzun süre açık kalan oturumda statik başlangıç değeri korunur). Kanıt: yeni `ContentAndMetricsRegressionTests` 3/3; ilgili filtre 8/8.
- **Düzeltildi – ertelenen görev:** bugün listesinden çıkarıldı ve DB kaydı korundu; Planlayıcı modülündeki durum alanından tamamlanabilir. Dashboard checkbox'ı ertelenen satırı göstermez.
- **Test boşluğu kapandı:** 5 gate + 7 manuel çizelge + 2 dashboard + 3 AI/Analytics/tarih = 17 yeni test; toplam 142 → 158.
- **Ürün kararı gerekiyor:** okul/uygunluk saatleri otomatik planlamada henüz kullanılmıyor. Profil kapsamı menü sırasına ek olarak ilk ders tohumlamasını ve onboarding doğrulamasını etkiliyor; içerikte filtreleme/otomatik kişiselleştirme yok.
- **Bilinçli olarak ertelendi:** `topic_content_links` kullanıcıya fayda sağlayan yeni bir ekran/öneri kuralı eklenmedi; mevcut eşleştirme CRUD'u ve FK korumaları korundu. CI canlı workflow kimlikli çalışma doğrulanmadı; SDK pin'i yalnızca kaynakta sabit.
- **Açık kalan veri kusuru:** bilinmeyen/boş arşiv durumu hâlâ `not_started` gösteriliyor; v6 migration backfill'i SRS bağlantılı eski yanlış kayıtlar için ikinci `legacy:` satırı oluşturabiliyor (yeni kayıtlarda çift kart üretilmiyor).

## 0.7.0 – v6 veri doğruluğu, gerçek tekrar seçenekleri ve güvenli CRUD (tarihsel)

### Tamamlandı

- **v6 eklemeli şema:** `topic_archive_states`, `question_error_review_links`, `legacy_review_schedule` eklendi. v1–v5 tablolarında `DROP/DELETE/ALTER` yok; migration yedekli ve transaction içinde, integrity/FK/satır sayısı kontrollü. `topic_prerequisites` bu kapsamda eklenmedi (ayrı onay).
- **Tekrar doğruluğu:** due listesi `due_at <= now` olan tüm kayıtları döndürüyor; `is_mastered=1` “açık hata kapandı” anlamına geliyor, bakım tekrarı gelecek tarihe alınıyor. SRS merdiveni `[1, 3, 7, 14, 30]` korundu; `learned` kilidi açık hata varsa devam ediyor.
- **Gerçek seçenekler ve geri bildirim:** tekrar kartları sorunun gerçek A/B/C/D metinlerini gösteriyor; yanlış/doğru geri bildirimi `FeedbackIsError` ile renklendiriliyor ve erişilebilir durum metni taşıyor. Eski v5 ve yeni v6 kuyruğu tek listede birleşti.
- **Yanlış defteri bağlantısı:** hata nedeni güncellemesi soru metni yerine kalıcı `question_error_review_links` kaydını kullanıyor; aynı metinli sorular birbirini etkilemiyor. Quiz, hata nedeni, SRS ve yanlış defteri yazımları tek transaction; hata durumunda toplu geri alma test edildi.
- **Güvenli CRUD ve UI:** silmede `IDeleteConfirmation` onayı ve doğru “Arşivle/Sil” etiketleri; konu arşivinde önceki durum `topic_archive_states` ile korunuyor. 7 DB lookup'ı bağımlı çalışıyor, arşivli ders mevcut kayıt için seçilebilir kalıyor. ComboBox açık kontrastlı özel template aldı; WPF'in liste yenilemesinde `SelectedValue` kaybı/regresyonu düzeltildi.
- Sürüm tek kaynaktan **0.7.0**; alt bilgi ve Ayarlar aynı assembly değerini okuyor.

### Doğrulama

- `dotnet clean --configuration Release` → 0 uyarı / 0 hata; `dotnet build --no-restore --configuration Release` → 0 uyarı / 0 hata; `dotnet test --no-restore --configuration Release` → **68/68 başarılı** (13 yeni test + 55 regresyon).
- Gerçek WPF duman testi izole `STUDYOS_DATABASE_PATH` ile tamamlandı: ders/konu arşiv-onay-geri al, arşivli ders lookup'ı, yanlış cevap → hata nedeni → gerçek seçenekli tekrar listesi. `stderr` ve `stdout` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`, izole DB `schema_version=6`, 38 tablo.
- Ekran görüntüleri: `docs/images/18-v6-baslangic.png`, `19-v6-derslerim.png`, `20-v6-konu-secimi.png`, `21-v6-tekrar-secenekleri.png`. Üretim DB'ye dokunulmadı.

## 0.6.0 – Ders yönetimi ve gerçek ders seçimi

### Tamamlandı

- **Derslerim ekranı:** bağımsız ders CRUD; ad, sabit kategori (`school/tyt/ayt/english/coding`), sıra ve aktif/pasif durumu. Varsayılan liste yalnızca aktif dersler; “Arşivli” kutusu arşivleri gösterir. “Sil” işlemi dersi pasifleştirir (yumuşak arşiv), “Geri al” yeniden etkinleştirir; hiçbir ders fiziksel silinmez.
- **Gerçek `subject_id` seçimi:** `topics`, `study_tasks`, `questions`, `question_errors` ve `learning.parent_topic_id` alanları artık veritabanındaki gerçek ders/konu kayıtlarından ComboBox ile seçiliyor. Serbest metin ve geçersiz ID reddediliyor. Sabit durum/kategori alanları da açılır listeye çevrildi.
- **Güvenli konu silme:** kalıcı silmeden önce alt konu, görev, oturum, yanlış defteri, soru, not ve kaynak bağımlılıkları sayılıyor; bağımlılık varsa silme engelleniyor ve kullanıcıya açıklama gösteriliyor. Varsayılan işlem `status = 'archived'` ile arşivleme. Üst konu seçiminde self/cycle kontrolü eklendi.
- `ModuleView` yalnızca `Lookup` veya `Choices` olan alanlarda ComboBox gösteriyor; diğer 8 modülün serbest metin girişi değişmedi. Alanlara `AutomationProperties.AutomationId` eklendi.
- **Şema:** değişiklik yok (`v5` korundu); mevcut veriye DROP/DELETE/ALTER uygulanmadı.

### Doğrulama

- `dotnet build` 0 uyarı / 0 hata; `dotnet test` 55/55 (5 yeni `SubjectTopicTests` + 50 regresyon).
- Gerçek WPF: izole DB ile ders ekle → gerçek ders seçicisinden konu ekle → dersi arşivle → konunun korunduğunu gör. `stderr` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`. Ekran görüntüleri: `docs/images/16-ders-yonetimi.png`, `17-konu-secimi.png`.

## 0.5.0 – TYT Matematik öğrenme döngüsü ve v5 tekrar şeması

### Tamamlandı

- **TYT Matematik dikey dilim:** konu → mini test → yanlış kaydı → hata nedeni → tekrar listesi → doğru yeniden çözüm → `Öğrenildi` akışı uçtan uca çalışıyor.
- `DatabaseSchema` v5 eklendi: `learning_review_items` ve `learning_review_events`. Yalnızca eklemeli `CREATE`; mevcut tablolara DROP/DELETE/ALTER uygulanmadı. v2/v3/v4 → v5 migration yedekli ve transaction içinde.
- `ReviewSchedulingService`: deterministik 1→3→7→14→30 gün merdiveni, yedi hata nedeni ve dört kalite değerlendirmesi. Ağ isteği, rastgelelik veya gizli durum yok.
- Yanlış mini test cevabı artık aynı anda tekrar kaydı ve yanlış defteri kaydı oluşturuyor. Hata nedeni seçildiğinde öğrenciye özel yönlendirici çözüm notu ekleniyor; yeniden yanlış çözülse bile kaydedilen neden korunuyor.
- Doğru yeniden çözüm tekrar kaydını ve yanlış defteri kaydını ustalık olarak işaretliyor. Açık tekrar kaydı olan konu `Öğrenildi` yapılamıyor; ViewModel bu durumu Türkçe mesajla engelliyor.
- İçerik Merkezi'nde hata nedeni seçici, sayılı **Tekrar listesi** düğmesi, tekrar kartları ve son tarih görünümü eklendi.
- UI duman testleri için `STUDYOS_DATABASE_PATH` ortam değişkeni eklendi; varsayılan üretim yolu değişmedi. Böylece gerçek WPF testleri geçici DB üzerinde çalışabiliyor.

### Kısmen / yayılım bekliyor

- Ortak SRS motoru ilk olarak TYT Matematik mini testlerine bağlandı. İngilizce kelime kartları ve yazılım kavramları aynı tabloya taşınmadı; mevcut `flashcards` verisi korunuyor.
- Hata nedeni analizi TYT Matematik akışında aktif; diğer rotalara yayılımı sonraki adım.

### Planlandı

- Yapılandırılmış ön koşul grafiği, C# mini proje görevleri, kaynak kataloğu genişletmesi ve deneme konu grafikleri.

### Hata düzeltmeleri

- “Kontrol et” düğmesinin `CheckQuizCommand` yerine üretilmeyen `CheckCommand` bağlaması nedeniyle çalışmaması düzeltildi; gerçek WPF tıklamasıyla doğrulandı.
- Tekrar listesi düğmesinde `StringFormat` yerine açık bir ViewModel etiketi kullanıldı; UIA ve görsel doğrulamada sayı doğru görünüyor.

### Doğrulama sonuçları (gerçek çıktılar)

- `dotnet build .\StudyOS.sln --no-restore --configuration Release` → **0 uyarı, 0 hata**.
- `dotnet test .\StudyOS.sln --no-restore --configuration Release --logger "console;verbosity=minimal"` → **Başarısız: 0, Başarılı: 50, Atlanan: 0, Toplam: 50**.
- Gerçek WPF çalıştırmasında izole DB üzerinde yanlış cevap → hata nedeni → tekrar listesi → doğru cevap akışı tıklandı; `stderr` boş. Ekran görüntüleri: `docs/images/12-icerik-merkezi-v5.png`, `13-tekrar-listesi-v5.png`, `14-tekrar-cozuldu-v5.png`; ayrıca 10/11 numaralı mevcut ekran görüntüleri 0.5.0 sürümünden yenilendi.
- Üretim veritabanı v5/WAL, `integrity_check=ok`, `foreign_key_check=[]`, 35 tablo; içerik seed'i korundu (3 rota, 15 konu, 45 soru, 30 alıştırma, 12 kaynak, 31 bağlantı). Smoke sırasında oluşan geçici kullanıcı kayıtları tam eşleşen koşullarla temizlendi; kullanıcı verisi ve `app_errors` 0.
- Uygulama alt bilgisi ve derleme sürümü tek kaynaktan `0.5.0` olarak doğrulandı.

## 0.4.0 – Eğitim içerik sistemi, kaynak kataloğu ve v4 şema

### Eklemeler

- `DatabaseSchema` v4 eklendi: `content_tracks`, `content_topics`, `lesson_exercises`, `lesson_quiz_map`, `resource_catalog`, `resource_topic_links`, `resource_favorites`, `resource_progress`, `topic_progress`, `content_topic_notes`, `review_history`. Mevcut tablolara DROP/DELETE/ALTER uygulanmadı.
- `EducationContentCatalog`, `EducationContentSeedService` ve `EducationContentService` eklendi. Seed `stable_key` üzerinden idempotenttir; kullanıcı notu, ilerlemesi ve favorileri sıfırlanmaz.
- 15 özgün Türkçe konu: TYT Matematik, İngilizce A1 ve C# Başlangıç. Her konuda anlatım, örnek, kural, yaygın hata, 2 alıştırma ve 3 mini test sorusu var.
- Yeni ekranlar: **İçerik Merkezi** ve **Kaynak Kataloğu**. Konu merkezli akış; arama, dil/CEFR/erişim/tür filtreleri, favoriler, kişisel not, durum işaretleri ve tekrar geçmişi.
- Dış bağlantılar yalnızca `http`/`https` şemasıyla varsayılan tarayıcıda açılır. Kaynak açma, video izleme, mini test ve alıştırma ilerlemesi ayrı kaydedilir; bağlantıyı açmak izleme sayılmaz.
- `CONTENT_SOURCES.md` eklendi: 12 kaynağın erişim durumu, oturum gereksinimi, dil, lisans/atıf, doğrulama tarihi ve uygulama içi açılış yolu.
- `EducationContentTests.cs` ile 6 yeni entegrasyon testi eklendi; toplam test sayısı 35'ten 41'e çıktı.

### Değişiklikler ve hata düzeltmeleri

- Ana navigasyona iki bölüm eklendi; uygulama sürüm etiketi v0.4 olarak güncellendi.
- Doğrulanamayan kaynaklara ücretsiz etiketi verilmedi; freeCodeCamp kaydı `Unknown` olarak düzeltildi.
- Kaynak kataloğu konu filtresi sabit liste yerine veritabanındaki gerçek değerlerden oluşturuluyor.
- Dashboard demo verileri ve “ÖRNEK VERİ” rozeti korundu.

### Doğrulama sonuçları (gerçek çıktılar)

- `dotnet build .\StudyOS.sln --no-restore --configuration Release` → **0 uyarı, 0 hata**.
- `dotnet test .\StudyOS.sln --no-restore --configuration Release --logger "console;verbosity=minimal"` → **Başarısız: 0, Başarılı: 41, Atlanan: 0, Toplam: 41**.
- Gerçek WPF çalıştırmasında yeni ekranlar gezildi; `docs/images/10-icerik-merkezi.png` ve `docs/images/11-kaynak-katalogu.png` gerçek uygulamadan alındı; `stderr` boş.
- Üretim veritabanı v4'e yükseldi: `schema_version=4`, `journal_mode=wal`, 3 rota, 15 konu, 12 kaynak, 45 soru, 30 alıştırma, 31 kaynak-konu bağlantısı. Kullanıcı notu/favorisi/ilerlemesi 0; uygulama hata kaydı 0. Duman testi ayarı temizlendi.

## 0.3.1 – UI profesyonelleştirme, Windows pencere davranışı, CI

### Eklemeler

- `Resources/Theme.xaml` merkezi koyu tema genişletildi: TextBox, PasswordBox, ComboBox, ListBox/ListBoxItem, CheckBox, RadioButton, ScrollBar, ProgressBar ve ToolTip için okunabilir normal/hover/selected/focus/disabled durumları.
- `Converters/UiConverters.cs` eklendi: daraltılabilir menü genişliği, aktif navigasyon durumu, düğme metni ve boş liste görünürlüğü dönüşümleri.
- `Services/WindowPreferencesService.cs` eklendi; son pencere boyutu ve büyütülmüş durum `app_settings.window_preferences` anahtarında saklanır ve açılışta geri yüklenir. Geçersiz değerler güvenli aralığa kırpılır.
- `UiInfrastructureTests.cs` ile 4 yeni test eklendi: tercih round-trip, senkron kayıt, geçersiz boyut kırpma ve modül listesinin boş durum/satır eşlemesi.
- `.github/workflows/dotnet-windows.yml` eklendi: Windows runner üzerinde .NET 10 restore/build/test.
- `SECURITY.md` eklendi; README ve CONTRIBUTING güvenlik/veri koruma bölümleriyle güncellendi.

### Değişiklikler ve hata düzeltmeleri

- `MainWindow` artık standart Windows çerçevesi kullanıyor: `WindowStyle="SingleBorderWindow"`, `ResizeMode="CanResize"`, `ShowInTaskbar="True"`. Özel başlık çubuğu veya `WindowStyle=None` kullanılmıyor; sistem menüsü, snap ve Alt+Space korunuyor.
- Sol menü daraltılabilir ve aktif bölüm görsel olarak işaretleniyor; daraltılmış durumda ikonlar ve tooltipler kalıyor.
- `ModuleView`: ListBox satırları artık okunabilir, seçili/hover/focus kontrastı net; form alanları görünür ve boş liste açıklaması gösteriliyor. `IsEmpty` durumu ViewModel'den yayınlanıyor.
- TextBox şablonunda `PART_ContentHost` padding'i template binding ile bağlandı; içerik kenarlara yapışmıyor.
- Ana düzen ve Ayarlar ekranı yeniden düzenlendi; minimum pencere boyutu 1000×600, kaydırma ve esnek grid davranışı eklendi.
- Dashboard örnek verileri ve “ÖRNEK VERİ” rozeti korundu; gerçekleştirilmeyen geri yükleme, PDF önizleme, süreli test ve uzak AI özellikleri “planlandı” olarak işaretlendi.

### Doğrulama sonuçları (gerçek çıktılar)

- `dotnet build .\StudyOS.sln --no-restore` → **0 uyarı, 0 hata**.
- `dotnet test .\StudyOS.sln --no-restore --logger "console;verbosity=minimal"` → **Başarısız: 0, Başarılı: 35, Atlanan: 0, Toplam: 35**.
- Gerçek WPF uçtan uca: 12 navigasyon bölümünün tamamı başarıyla gezildi; TextBox'a Türkçe karakterli metin yazıldı ve UI Automation değeri okundu; ListBox satırının görünürlüğü geçici bir görev kaydıyla doğrulanıp kayıt temizlendi.
- Pencere stilleri Win32 üzerinden doğrulandı: `WS_MINIMIZEBOX=True`, `WS_MAXIMIZEBOX=True`, `WS_THICKFRAME=True`, sistem menüsünde 7 öğe. Minimize/maximize/restore çağrıları hatasız; `stderr` boş.
- 1366×768 ve 1920×1080 boyutlarında gerçek pencere ölçüleri doğrulandı. Pencereyi `WindowPattern.Close()` ile nazikçe kapatıp `app_settings.window_preferences` yazımı ve yeniden açılışta geri yükleme doğrulandı (DIP/fiziksel piksel ölçeklemesi nedeniyle 1024×600 DIP → 1280×750 fiziksel). Farklı fiziksel DPI/çoklu monitör testi bu ortamda yapılamadı; WPF DPI ölçeği Windows ayarlarında bırakıldı.
- Gerçek uygulamadan 8 ekran görüntüsü yeniden alındı (`docs/images/02`–`09`); `01-first-run.png` önceki gerçek çalıştırmadan korundu. Eski yinelenen analiz/AI görselleri güncel görüntülerle değiştirildi.
- Üretim veritabanı korundu: `schema_version=3`, WAL, profil 0, ders 0, öğrenme adımı 10, görev 0, hata kaydı 0. Duman testi için eklenen `onboarding_deferred` ayarı kaldırıldı; yedekler korundu.
- GitHub Actions iş akışı eklendi ve ilk gerçek CI çalışması başarılı oldu (restore/build/test, 1m42s). Node 20 uyarısı nedeniyle aksiyonlar `checkout@v5` / `setup-dotnet@v5` olarak güncellendi; ikinci gerçek CI çalışması da başarılı oldu (1m14s, uyarı yok).

## 0.3.0 – Aşama 3–9: modüller, analiz, çevrimdışı AI, test ve yedekleme

### Eklemeler

- v3 şeması eklendi: `topic_notes`, `topic_resources`, `questions`, `question_attempts`, `exam_subject_results`, `ai_interactions`, `flashcards`, `learning_steps`, `library_items`, `app_errors` + indeksler. Mevcut tablolara DROP/ALTER uygulanmadı.
- v2→v3 migration: yedek alır, tek transaction içinde eklemeli `CREATE` uygular, sürümü 3'e yazar, WAL'ı transaction dışında açar. Yeni/boş veritabanı doğrudan v3 kurulur.
- Ortak `EntityRepository` ve `ModuleCatalog`: parametreli SQL, tablo/sütun adları kod sabiti, kullanıcı girdisi her zaman parametre.
- Yeni ekranlar: Dersler/Konular, Çalışma Planım, Soru Merkezi, Yanlış Defterim, Denemeler, Gelişim Analizi, AI Öğretmen, İngilizce, Yazılım Öğrenimi, Kütüphanem, Ayarlar.
- Görev, konu, soru, yanlış soru, deneme, kelime kartı, öğrenme adımı ve kütüphane kayıtları için gerçek CRUD.
- Denemelerde `net = doğru − yanlış / 4` otomatik hesabı.
- Yanlış defteri ve kelime kartlarında 1→3→7→14→30 gün aralıklı tekrar.
- Gelişim Analizi: metrikler ve az veri eşiğinde dürüst “veri toplanıyor” uyarısı.
- Çevrimdışı kural tabanlı AI öğretmen: yerel veriyi okur, `ai_interactions` yazar, API anahtarı/ağ isteği kullanmaz.
- Ayarlar ekranından profil özeti ve `VACUUM INTO` ile manuel yedekleme.
- Idempotent başlangıç verisi: konu şablonları ve C#/İngilizce öğrenme rotaları; tekrar açılışta kopya oluşmaz.
- `BooleanToVisibilityConverter` uygulama düzeyine alındı; diğer UserControl'lerde StaticResource hatası giderildi.

### Hata düzeltmeleri

- Boş isteğe bağlı sayısal alanlar `''` yerine `NULL` yazılıyor; yanlış defteri güncellemesinde foreign key hatası giderildi.
- Yeni veritabanı oluşturulurken v3 betiğinin çalıştırılmadığı hata düzeltildi.
- Üretim uygulamasında Gelişim Analizi'ne geçerken oluşan `BoolToVisibility bulunamadı` XAML hatası gerçek çalıştırmada bulunup düzeltildi.

### Doğrulama sonuçları (gerçek çıktılar)

- `dotnet build .\StudyOS.sln --no-restore` → **0 uyarı, 0 hata**.
- `dotnet test .\StudyOS.sln --no-restore` → **Başarılı: 31, Başarısız: 0, Atlanan: 0**.
- Gerçek uçtan uca WPF: ilk açılış sihirbazı; “Daha sonra” → `deferred=1` ve ana ekran; v2→v3 migration; 11 modül ekranı hatasız gezildi; UI’dan görev eklenip silindi; stderr boş.
- Üretim veritabanı v3, WAL, profil yok, deferred kaydı yok, E2E görev kaydı yok; ilk kuruluma hazır. `learning_steps` seed'i (10 satır) kasıtlı olarak korundu.

## 0.2.0 – Aşama 1 doğrulaması ve Aşama 2: ilk kurulum

### Aşama 1 – gerçek doğrulama

- `global.json` ile .NET SDK `10.0.404` sabitlendi (`rollForward: latestPatch`).
- `dotnet restore .\StudyOS.sln` başarılı.
- İlk derlemede `DatabaseInitializer.cs` içinde eksik `using System.IO;` hatası düzeltildi.
- İlk gerçek çalıştırmada `DashboardView.xaml` içindeki `ProgressBar.Value` TwoWay bağlama hatası (`InvalidOperationException`) düzeltildi; bağlamalar `Mode=OneWay` yapıldı.
- Uygulama gerçekten başlatıldı; navigasyon, örnek görev kutuları ve `%LOCALAPPDATA%\StudyOS\studyos.db` oluşumu doğrulandı.
- Dashboard örnek verileri ve “ÖRNEK VERİ” rozeti korundu.

### Aşama 2 – ilk kurulum ve profil

- Sürümlü, eklemeli veritabanı şeması eklendi: v1 = mevcut 7 tablo, v2 = `student_profile`, `school_schedule`, `study_availability`, `schema_version` ve `ux_subjects_name_category`.
- `DatabaseMigrationService`: mevcut veriyi korumak için önce `VACUUM INTO` ile yedek alır, geçici dosyada v1 şemasını + satırları + v2 şemasını tek transaction içinde kurar, bütünlük/FK/satır sayısı doğrulaması yapar, sonra kontrollü dosya değişimi yapar. Mevcut dosyada DROP/DELETE/ALTER yok. WAL transaction dışında açılır, her bağlantıda `foreign_keys=ON`.
- Önceden var olan yinelenen ders adları varsa benzersiz indeks kurulmaz, kullanıcı uyarılır ve hiçbir veri silinmez.
- Beş bağımsız kapsam alanı: Okul, TYT, AYT, İngilizce, Yazılım. Beşi aynı anda seçilebilir. `score_type` yalnızca AYT açıkken anlamlı ve kayıt sırasında AYT kapalıysa temizlenir.
- Sınıf seçimi 9–12, varsayılan 12. Görünen ad ve hedef isteğe bağlı.
- Altı adımlı kurulum sihirbazı (sınıf/hedef, kapsam, İngilizce/yazılım, okul programı, uygun çalışma blokları, özet) eklendi.
- Erteleme akışı: profil yok + `onboarding_deferred=0` → sihirbaz; “Daha sonra” → `onboarding_deferred=1` ve ana ekran + “Kurulumu tamamla” uyarısı; uyarı sihirbazı yeniden açar; sihirbazı X ile kapatmak uygulamayı çıkarır, erteleme durumunu değiştirmez.
- WPF’in ilk pencereyi otomatik `MainWindow` sanıp kapatınca uygulamayı sonlandırması `ShutdownMode.OnExplicitShutdown` ile düzeltildi.
- Ders tohumlama `INSERT ... WHERE NOT EXISTS` + benzersiz indeks ile idempotent; tekrar kurulumda kopya oluşmaz.
- Yeni `StudyOS.Tests` xUnit projesi eklendi. Testler yalnızca geçici veritabanları kullanır; üretim veritabanına erişimi engelleyen koruma var.

### Doğrulama sonuçları (gerçek çıktılar)

- `dotnet build .\StudyOS.sln --no-restore` → **0 uyarı, 0 hata**.
- `dotnet test .\StudyOS.sln --no-restore` → **21/21 başarılı**, 0 başarısız, 0 atlanan.
- Gerçek v1 veritabanı v2’ye taşındı: `schema_version=2`, `journal_mode=wal`, 4 yeni tablo + benzersiz indeks mevcut, `backups\studyos_pre_v2_*.db` yedeği oluşturuldu.
- Gerçek uçtan uca akışlar: ilk açılış sihirbazı, “Daha sonra” ile ana ekranda kalma, uyarıdan sihirbazı yeniden açma, kaydetme sonrası profil + 5 kapsam + 27 ders + `deferred=0`, X ile çıkışta erteleme durumunun korunması.
- Test verileri üretim veritabanından temizlendi; uygulama ilk kuruluma hazır durumda bırakıldı.

## 0.1.0 – Başlangıç iskeleti

- WPF masaüstü uygulama kabuğu oluşturuldu.
- Premium koyu tema kaynakları eklendi.
- Sol menü ve sayfa navigasyonu eklendi.
- Dashboard örnek görevleri ve ders ilerleme kartları eklendi.
- Örnek görevlerin tamamlandı durumu arayüzden değiştirilebilir hale getirildi.
- Yerel SQLite veritabanı ve ilk tablo şeması eklendi.
- README, mimari yol haritası ve kodlama ajanı devam talimatı eklendi.

### Doğrulama durumu

- XAML dosyalarının XML iyi biçimliliği kontrol edildi.
- 0.1.0 paketinde bu ortamda .NET SDK bulunmadığı için build/çalışma testi yapılamamıştı; 0.2.0’da gerçek SDK ile yapıldı ve yukarıda kaydedildi.
