# Tek Kullanıcı Denetimi ve Aksiyon Planı

**Tarih:** 2026-11-30 (P0 + P1 + P2 sonrası son doğrulama)  
**Kapsam:** WPF Study OS. **P0/P1/P2 düzeltmelerinin tamamı `0dea43c` commit'iyle `origin/main`'e push edildi**; bu rapor dosyası da aynı commit'te izlendi.<br>
**Yöntem:** 16 ekranın taze Release binary ile UI Automation dökümü + ekran görüntüsü, izole `STUDYOS_DATABASE_PATH`, gerçek `dotnet clean` / `dotnet build` / `dotnet test`, kaynak ve test okuması. Üretim veritabanına **dokunulmadı**.

> **Önemli not:** Denetim başladığında HEAD `e314064` idi. Çalışma sırasında depoya `0aaeaa5` commit'i gelip push edildi (43 dosya); gelen değişiklikler geri alınmadı, üzerine yazılmadı. Düzeltmeler `0aaeaa5` üzerine `0dea43c` olarak push edildi.

---

## 0. Doğrulanmış anlık durum

| Kontrol | Sonuç |
|---|---|
| `dotnet clean StudyOS.sln --configuration Release` | 0 uyarı / 0 hata |
| `dotnet build --no-restore -c Release` | 0 uyarı / 0 hata |
| `dotnet test --no-restore -c Release` | **Başarısız: 0, Başarılı: 206, Toplam: 206** (P0 + P1 + P2 sonrası; ara tur 204) |
| Tek başına filtrelenmiş rollback testi | `InPlaceMigration_RollsBackWhenAStepFails` → 4/4 geçti (havuzlu bağlantı kaynaklı sıra bağımlılığı giderildi) |
| 16 ekranlık taze WPF turu | Tümü açıldı; `stdout` 0 bayt, `stderr` 0 bayt (P1/P2 sonrası: `studyos_ui_audit_p1p2`); banner yalnızca ekran 1’de |
| İzole DB | `schema_version=9`; uygulama açılışında hata yok |
| Üretim DB | Açılmadı, yazılmadı |
| CI | Push sonrası canlı workflow [#46382720060](https://github.com/SavasYt01/Study-OS/actions/runs/46382720060) başarılı: Restore/Build/Test yeşil, `Failed: 0, Passed: 206, Total: 206` (commit `0dea43c`) |

Kanıt dosyaları: `C:\Users\Baris\AppData\Local\Temp\opencode\studyos_ui_audit2\ui-audit.txt` (ilk denetim), `studyos_ui_audit_p0\` (P0 sonrası) ve `studyos_ui_audit_p1p2\` (P1/P2 sonrası: `ui-audit.txt`, `screen_01.png` … `screen_16.png`, `stdout.txt`, `stderr.txt`).

---

## P0 — Bloklayıcı: gönderilmiş sürümde testler kırmızı

### P0-1. (Düzeltildi) 7 test başarısız; README’deki “176 geçti” iddiası yanlış

> **Son durum:** Aşağıdaki 7 başarısızlık giderildi. `PlannerService` sabit `TimeProvider` ile test ediliyor, durum sözlüğü tek kaynağa çekildi, oturum kurtarma zamanı saniye hassasiyetine indirildi ve README gerçek çıktıyla eşitlendi. Son test: **177/177**.

**Kanıt (düzeltmeden önce):** `dotnet test` çıktısı (2026-11-30, ikinci doğrulama):

```text
Başarısız! - Başarılı: 170, Atlanan: 0, Başarısız: 7, Toplam: 177, Süre: 10 s
```

README.md:353 hâlâ `Başarılı: 176, Toplam: 176` diyor.

> Saat bağımlılığı kanıtlandı: iki gün önce aynı komut **11 başarısız** verirken şu an **7 başarısız** veriyor. Planner testleri çalıştırılan saate göre değişiyor; 4'ü şu an yeşil olsa da saat değişince tekrar kırmızıya dönebilir.

**Başarısız testler ve nedenleri:**

| # | Test | Görülen hata | Kök neden |
|---|---|---|---|
| 1 | `PlannerTests.ReplanPreview_IsReadOnly_RespectsSchoolAndAvailability` | `09:00` önerisi bulunamadı; üretilenler `09:30` ve `11:00` | Test `StartOfWeek(DateTime.Now)` ve sabit saat bekliyor; `PlannerService.FindPlacement` geçmiş slotları atlıyor (PlannerService.cs:337-346) |
| 2 | `PlannerTests.ApplyReplan_UpdatesOnlySelectedRows_AndRejectionWritesNothing` | beklenen `09:30`, gelen `11:00` | Aynı saat bağımlılığı; seçilen öneri kayıyor |
| 3 | `PlannerTests.ApplyReplan_PostponedSuggestion_BecomesPlanned_AndRollsBackOnFailure` | beklenen `09:00`, gelen `09:30` | Aynı saat bağımlılığı; trigger/rollback yolu test edilemiyor |
| 4 | `DashboardTests.Dashboard_ToggleSession_CreatesAndFinishesRealSession` | `"1 oturum sürüyor"` bulunamadı; gelen metin `"Önceki açılıştan kalan oturum: 00:00:00."` | `0aaeaa5` içindeki oturum kurtarma akışı test beklentisini eski kıldı |
| 5 | `SubjectTopicTests.TopicArchiveState_RestoresPreviousStatus` | beklenen `studying`, gelen `in_progress` | Status sözlüğü `studying → in_progress` değişti (ModuleCatalog.cs:52-55), test eski değeri bekliyor |
| 6 | `SubjectTopicTests.LookupRefreshRestoresSelection_WhenComboBoxClearsItems` | “Kişisel ilerleme alanı geçerli bir seçenek olmalı.” | Test `status="studying"` yazıyor; geçerli değer artık `in_progress` |
| 7 | `MigrationTests.VersionFiveDatabase_UpgradesToSix_WithAdditiveTablesAndBackfill` | beklenen `not_started`, gelen `unknown` | Migration geri yükleme değeri `unknown`; test eski beklentide |

**Önerilen düzeltme:**
1. `PlannerService`’e `TimeProvider`/`DateOnly` bağımlılığı enjekte et; testlerde sabit bir Pazartesi/saat kullan. Üretim davranışı değişmesin, sadece saat/zaman test edilebilir olsun.
2. Status sözlüğü için tek kaynak belirle (`not_started / in_progress / needs_review / learned / unknown / archived`) ve testleri buna göre güncelle; `studying` için geriye uyumluluk gerekiyorsa normalize etmeyi açıkça kararlaştır.
3. Oturum kurtarma testini yeni davranışa göre güncelle (beklenen metin veya senaryo).
4. README:21, :343-365 ve değişiklik kayıtlarındaki test sayısını **gerçek çıktıyla** değiştir; “testler çalıştırılmadı” / “görsel smoke tamamlanmadı” notlarını kaldır (bu denetimde ikisi de yapıldı).
5. Kabul kriteri: `dotnet test --no-restore -c Release` → **0 başarısız**, dokümandaki sayı çıktıyla birebir aynı.

### P0-2. (Düzeltildi) Commit/push durumu dokümanda hâlâ yanlış

> **Son durum:** Kullanıcı onayıyla P0/P1/P2 düzeltmeleri `0dea43c` olarak commit/push edildi; README artık `HEAD` = `origin/main` = `0dea43c` ve canlı CI sonucunu doğru gösteriyor. Aşağıdaki kanıt düzeltme öncesi ana aittir.

**Kanıt (düzeltmeden önce):** README.md:21 → “yerel değişiklikler commit/push edilmedi”; oysa `git rev-parse HEAD` = `git ls-remote origin refs/heads/main` = `0aaeaa5…`.

**Etki:** Kullanıcı kodu depoda olup olmadığını bilemiyor.  
**Öneri:** Satırı “v9 ve denetim düzeltmeleri `e314064` + `0aaeaa5` ile push edildi; denetim raporu `SINGLE_USER_AUDIT_PLAN.md` henüz commit edilmedi” olarak güncelle. Aynı kontrolü `PROJECT_AUDIT.md`, `YAPTIKLARIM.md`, `CHANGELOG.md`, `DEVELOPMENT_PLAN.md` başlıklarında da yap.

---

## P1 — Tek kullanıcı için gerçek risk / karar gerektiren davranışlar

> **Son durum (2026-11-30):** Dört bulgunun tamamı kod + test ile kapatıldı. Kararlar:
> - **P1-1:** Şema sürümü değiştirilmedi. `lesson_quiz_map` üyeliği yerleşik soru işareti olarak kullanıldı; `questions` modülüne `DeleteGuard` ve “Yerleşik / Kendi sorun” etiketi eklendi. Denemesi/eşleşmesi olan soru silinmez.
> - **P1-2:** Uyarı profil oluşturulana kadar korunur, **yalnızca Genel Bakış** ekranında gösterilir; Ayarlar her zaman erişilebilir.
> - **P1-3:** Geçmiş gün/hafta için açık mesaj verilir; öneriler **varsayılan olarak seçili değildir**, onay açık seçim ister. Hafta dışına taşıma desteklenmez; kullanıcı ileri hafta seçer.
> - **P1-4:** `PlannerViewModel`, Analytics sayısal metrikleri, Settings/ResourceCatalog/ExerciseViewModel ve açılış kararı test kapsamına alındı; yanlış adlandırılmış onboarding testleri yeniden adlandırıldı.

### P1-1. Yerleşik sorular silindiğinde kullanıcı çözüm geçmişi cascade ile kayboluyor

**Kanıt:**
- `ModuleCatalog.cs:255-257` → `questions` modülünde `DeleteGuard` yok; guard yalnızca konularda var (`ModuleCatalog.cs:200`).
- `DatabaseSchema.cs:191` → `question_attempts.question_id … ON DELETE CASCADE`.
- `DatabaseSchema.cs:312` → `lesson_quiz_map.question_id … ON DELETE CASCADE`.
- `EducationContentSeedService.cs:341` → katalog sorularını `questions` tablosuna yazıyor; UI’da 45 soru “KAYITLAR” olarak görünüyor (UI dökümü, ekran 6).

**Etki:** Kullanıcı “Sil” ile yerleşik bir soruyu silerse soru, tüm deneme geçmişi ve içerik eşleşmesi sessizce yok oluyor; sonraki seed soruyu yeni id ile geri getirebilir ama geçmiş geri gelmez. Onay metni yalnızca “kalıcı olarak silinecek” diyor.

**Öneri (ikisi birlikte):**
1. `questions` için `DeleteGuard` ekle: `lesson_quiz_map` veya `question_attempts` varsa silmeyi engelle ve gerekçeyi göster.
2. Yerleşik/kullanıcı ayrımı yap: katalog sorularına “Yerleşik” etiketi veya ayrı filtre; kullanıcı kendi sorularını ayırt edebilsin.

**Kabul:** Yerleşik soru silinmeye çalışıldığında geçmiş korunur ve kullanıcıya nedeni açıklanır.

### P1-2. “Daha sonra” sonrası kurulum uyarısı 16 ekranın tamamında kalıyor

**Kanıt:** `MainViewModel.cs:96` → `NeedsSetup = !HasProfileAsync()`; erteleme bayrağı okunmuyor. Taze UI dökümünde `KURULUM TAMAMLANMADI` banner’ı ekran 1–16’nın tamamında mevcut.

**Etki:** Kullanıcı “Daha sonra” seçmesine rağmen her ekranda aynı uyarıyı ve “Kurulumu tamamla” düğmesini görüyor. Belgede “uyarıyla açılır” dendiği için kod kasıtlı ama tek kullanıcı deneyiminde yorucu.

**Öneri:** Ürün kararı: (a) uyarıyı yalnızca ana ekranda göster, (b) ilk “Daha sonra” sonrası tamamen gizle ve Ayarlar’dan ulaşılabilir tut, veya (c) mevcut durumu koru. Karar verilip dokümana yazılsın.

### P1-3. Yeniden planlama haftanın geçmiş günleri ve hafta dışı için çalışmıyor

**Kanıt:** `PlannerService.cs:337-346` → diğer günler `date >= today` ile filtreleniyor; öneri yalnızca açık haftanın 7 günü içinde aranıyor. `DEVELOPMENT_PLAN.md` §0.2’de açık karar olarak kayıtlı.

**Etki:** Haftanın sonuna gelindiğinde geçmiş gün görevleri için öneri çıkmıyor (P0-1’deki 8 testin de nedeni bu). Kullanıcı “Öneri hazırla”ya bastığında hiçbir şey olmuyor gibi görünüyor.

**Öneri:** Geçmiş günler için öneri üretilmiyorsa kullanıcıya açık mesaj göster (“Geçmiş günler için öneri üretilmez; haftayı değiştirin”); hafta dışına taşıma isteniyorsa ayrı bir ürün kararı olarak ele al. Ayrıca `ReplanSuggestion.IsSelected = canApply` (`PlannerModels.cs:88`) nedeniyle tüm uygulanabilir öneriler varsayılan olarak seçili geliyor; “seçtiklerini onayla” ifadesiyle örtüşüyor mu kararlaştır.

### P1-4. Kritik ViewModel/akışlar otomatik test dışında

**Kanıt:**
- `PlannerViewModel` hiç örneklenmiyor; `PlannerTests` repository/SQL seviyesinde.
- `AnalyticsViewModel` haftalık metriklerin yalnızca etiket/varlığını kontrol ediyor, sayısal doğrulama yok.
- `App.OnStartup`, `ShowMainWindowAsync`, `SaveWindowPreferences` test edilmiyor.
- `OnboardingFlowTests.cs:11-33` adları “setup gösterildi / banner açıldı” diyor ama yalnızca repository alanlarını okuyor.
- `SettingsViewModel` yalnızca restore hata yolunda; `ResourceCatalogViewModel` yalnızca favori hata yolunda testli.

**Öneri:** Önce `PlannerViewModel` (önizle → seçim → onay → ret → hata durumları), sonra haftalık metrik sayıları ve açılış kararı için test ekle. Yanlış adlandırılmış onboarding testlerini yeniden adlandır.

---

## P2 — Kalite, tutarlılık ve temizlik

> **Son durum (2026-11-30):** 11 bulgunun tamamı ele alındı. (1) “XAML testleri” adları kaynak regresyonu olarak düzeltildi; XAML XML ayrıştırma, kritik `AutomationId`’ler ve ViewModel binding özellikleri reflection ile doğrulanıyor. (2) Tüm converter’lar için `Convert`/`ConvertBack` tabloları eklendi. (3) `Version9Tables` migration testine dahil edildi. (4) İçerik anlatım alanları seed doğrulamasına girdi. (5) README test TFM’si `net10.0-windows` düzeltildi. (6) Güncel durum tek kaynak (README) oldu; diğer belgeler tarihsel/arşiv notu taşıyor. (7) CI ifadesi tek kaynakta toplandı. (8) `CopyCode` try/catch + kullanıcı mesajı aldı. (9) Görev işareti kaldırılınca `app_settings` içinde saklanan önceki durum (`planned`/`postponed`) geri yükleniyor. (10) Kritik ekranlara stabil `AutomationId` eklendi. (11) Repo kökü MSBuild assembly metadata ile geçiriliyor. Ek olarak test izolasyonu sağlandı: v3/v4/v5 DB yardımcılarındaki havuzlu bağlantılar kapatıldı; rollback testi tam suite'e bağımlı olmadan tek başına da geçiyor.

| # | Bulgu | Kanıt | Öneri |
|---|---|---|---|
| P2-1 | XAML “testleri” gerçek render/binding doğrulamıyor, kaynak metin arıyor | `UiInfrastructureTests.cs:206-248`, `UiFlowRegressionTests.cs:119-136,235-266` | `XamlReader.Load` veya ViewModel üzerinden gerçek özellik doğrulaması; test adlarını “kaynak regresyonu” olarak düzelt |
| P2-2 | Converter `ConvertBack` hiç test edilmiyor | `UiConverters.cs:7,19,28,47,68`, `InverseConverters.cs:7,16` | Küçük `[Theory]` tabloları |
| P2-3 | `Version9Tables` genel migration testlerinde yok | `DatabaseSchema.cs:583,590,619`; migration testleri `Version8Tables` ile bitiyor | `foreach (Version9Tables)` doğrulaması ekle |
| P2-4 | İçerik `Summary/Objectives/Prerequisites` boş kalabilir; test yok | `EducationContentModels.cs:115-117,236-238`; `LearningHubView.xaml:97,125,128,136` | Seed sonrası boş olmadığını assert et |
| P2-5 | README test projesi TFM’sini `net10.0` yazıyor | README.md:353; `StudyOS.Tests.csproj:3` `net10.0-windows` | Doğru TFM’yi yaz |
| P2-6 | Dokümanlar aynı durumu 6+ yerde tekrarlıyor; eski denetim gövdeleri ana akışta | `README.md`, `PROJECT_AUDIT.md`, `DEVELOPMENT_PLAN.md`, `YAPTIKLARIM.md` | Tek “güncel durum” kaynağı, diğerleri kısa bağlantı; eski bölümleri arşiv başlığı altına al |
| P2-7 | CI ifadesi kısmen “✅” izlenimi veriyor | README.md:369 doğru uyarı veriyor ama :387 “✅ Tamamlandı … CI” diyor | Tek kaynak ifade kullan |
| P2-8 | `CopyCode` panoya yazarken hata yakalamıyor | `LearningHubViewModel.cs:124-130` | `try/catch` + kullanıcı mesajı |
| P2-9 | Görev işaretini kaldırmak `postponed` durumunu sessizce `planned` yapıyor | `DashboardViewModel.cs:257-261` | Kullanıcı niyeti “tamamlanmadı” ise önceki durum korunmalı mı kararlaştır |
| P2-10 | Çoğu kontrolde `AutomationId` yok | UI dökümü, tüm ekranlar | Kritik form alanlarına/button’lara stabil id ekle |
| P2-11 | Testler repo kökünü 5 seviye `..` ile varsayıyor | `UiInfrastructureTests.cs:209,253`, `UiFlowRegressionTests.cs:17-18` | Repo kökünü MSBuild sabitiyle geçir |

---

## 3. Çalışan ve temiz olduğu doğrulanan alanlar

Dengeli olmak için: aşağıdakiler gerçek kod/UI kanıtıyla çalışıyor.

- 16 menülü ana pencere açılıyor; tüm modüller gezinilebiliyor; `stdout`/`stderr` boş.
- Form CRUD akışı: liste seçimi formu dolduruyor (`Soru Merkezi` seçiminde `prompt` alanı doğru değerle geldi); Ekle / Güncelle / Sil / Yeni kayıt / Yenile düğmeleri bağlı.
- “Kurulumu tamamla” gerçek 6 adımlı onboarding penceresini açıyor; “Daha sonra” kapatıyor (`App.xaml.cs:144-160,182-198`).
- Ayarlar’daki `Profili düzenle` ve `RequestEditProfile` olayı zincirlenmiş (`SettingsViewModel.cs:80` → `MainViewModel.cs:46` → `App.xaml.cs:172`); yedek oluşturma/geri yükleme komutları ve onay akışı mevcut.
- Dış bağlantılar `EducationLinkOpener.Open` ile yalnızca http/https için açılıyor; başarısızlıkta açıklayıcı mesaj var (`ResourceCatalogViewModel.cs:123-133`).
- Dosya kapısı yarış koruması (`DatabaseFileGate.EnterExclusiveAsync` + `ExclusiveLease`) `8a28e40` içinde mevcut ve migration testleriyle kanıtlı; ek kod gerekmedi.
- Replan önizlemesi salt okunur; yalnızca seçilen öneriler tek transaction’da yazılıyor; `postponed → planned` geçişi aynı transaction’da (`PlannerService.cs:216-303`).

---

## 4. Önerilen uygulama sırası

1. **P0-1** — testleri zaman bağımsız hale getir; status sözlüğünü tekilleştir; README sayılarını düzelt. (Bloklayıcı: depo şu an kırmızı.)
2. **P0-2** — commit/push ve smoke durum notlarını gerçekle eşitle.
3. **P1-1** — soru silme koruması + yerleşik/kullanıcı ayrımı (veri kaybı riski).
4. **P1-3** — geçmiş gün/hafta dışı öneri mesajı ve varsayılan seçim kararı.
5. **P1-2** — banner politikası kararı.
6. **P1-4** — ViewModel/startup testleri.
7. **P2** — doküman tekilleştirme ve küçük test/UI iyileştirmeleri.

Her adım sonunda `dotnet clean` → `dotnet build --no-restore -c Release` → `dotnet test --no-restore -c Release` sırasıyla çalıştırılmalı; izole WPF smoke yalnızca `STUDYOS_DATABASE_PATH` ile yapılmalı, üretim DB’sine dokunulmamalı.

---

## 5. Kararlar ve kapsam dışı tutulanlar

**Bu denetimde kararlaştırılıp uygulananlar:** geçmiş gün mesajı + varsayılan seçimsiz onay (P1-3), uyarının yalnızca Genel Bakış’ta kalması (P1-2), yerleşik soru koruması (P1-1), işaret kaldırmada önceki durumun korunması (P2-9).

**Kapsam dışı / ayrı ürün kararı:** ön koşul grafiği ve otomatik eşleştirme; profil kapsamına göre içerik filtrelemesi (şu an “Tüm modüller” açık); eşleştirmelerin analiz metriklerine dahil edilmesi; hafta dışına taşıyan planlama. Arşivden geri yüklemede bilinmeyen durum `unknown` olarak kalıyor; bu migration/test sözleşmesidir ve bu turda değiştirilmedi.
