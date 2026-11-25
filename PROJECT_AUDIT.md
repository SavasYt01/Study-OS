# Study OS — proje denetimi (Aşama 0)

> **Güncel durum notu (2026-11-25):** Aşağıdaki rapor 2026-11-23/24 tarihli statik denetim ve o anki doğrulamalardır; `v6`, `68 test`, “dashboard demo” ve “geri yükleme yok” ifadeleri **kendi tarihlerine aittir**. Kod turu sonrası uygulama `0.7.0`, kod şeması **v9**, üretim DB **v5** ve SHA256 `b41b02e69e03208473f6b8926df0205a262b645fc157d2c392e525fbbc336226` (değişmedi); dashboard gerçek veriden besleniyor; Ayarlar’da doğrulanmış yedeften güvenli geri yükleme var. migration/restore/SRS/seed/UI düzeltmeleri `8a28e40` ile `origin/main`'e push edildi. Bu turda v9 haftalık planlama, süre karşılaştırması, hafta içi günler arası öneri ve onaylanan ertelenmiş görevin `planned` geçişi eklendi; commit/push yapılmadı. Gerçek doğrulama: temiz build 0 uyarı/0 hata, `dotnet test --no-restore -c Release` **Başarısız: 0, Başarılı: 172, Atlanan: 0, Toplam: 172**. İzole v9 WPF smoke’ta planner ekranı açıldı; `schema_version=9`, `integrity_check=ok`, FK 0, `app_errors=0`, v9 yan tabloları mevcut. Üretim DB yalnızca salt-okunur doğrulandı: v5/WAL, `integrity_check=ok`, FK 0, `app_errors=0`. Ayrıntılar `CHANGELOG.md` ve `DEVELOPMENT_PLAN.md` içinde.

Tarih: **2026-11-23**. Kapsam: yerel klasör `C:\Users\Baris\Videos\StudyOS_Starter\StudyOS_Starter`, statik kaynak incelemesi + üretim SQLite veritabanına salt-okunur erişim. Denetim sırasında dosya değiştirilmedi, build/test çalıştırılmadı, commit/push yapılmadı. Denetim öncesinde gerçekleştirilen build/test/smoke sonuçları ayrıca aşağıda belirtilmiştir.

## Aşama 0 yeniden doğrulama (2026-11-23, güncel durum)

Aşağıdaki maddeler kullanıcı tarafından paylaşılan yeni master prompt gereği yeniden kontrol edildi. Parantez içindeki eski değerler denetim anına aittir; güncel değerler gerçek komut çıktılarıdır.

| Kontrol | Güncel sonuç |
|---|---|
| Git branch / remote | `main...origin/main`, remote `https://github.com/SavasYt01/Study-OS.git` (özel repo). |
| Git status | Aşama 0 ve Aşama 1 core `9b6175a`, `9f0eb9d`, `74cc28f`, `89e0639` ile push edildi. v0.7.0 / v6 çalışması o an commit/push onayı bekliyordu; son kod turu `8a28e40` ile push edildi. |
| Son commit'ler | Denetim anı: `89e0639` (Aşama 1 core), `74cc28f` (Aşama 1 kodu), `9f0eb9d` (Aşama 0 belgeleri), `9b6175a` (tek sürüm kaynağı). Güncel HEAD: `8a28e40`. |
| Solution / projeler | `StudyOS.sln`; `src/StudyOS.App` (`net10.0-windows`, WPF, `Version=0.7.0`) ve `tests/StudyOS.Tests` (xUnit); SDK `10.0.404`. |
| Şema | Denetim anında `DatabaseSchema.CurrentVersion = Version6`, üretim DB `schema_version=5`, izole WPF DB `schema_version=6`. Güncel kod şeması **v9**; izole v9 smoke DB `schema_version=9`, üretim DB salt-okunur kontrolde hâlâ v5. |
| Üretim DB | WAL, `integrity_check=ok`, `foreign_key_check=[]`, 35 tablo; kullanıcı verisi ve `app_errors` 0; içerik seed'i korundu. Migration yedeği `studyos_pre_v5_20261123_151229.db`. Üretime bu turda yazılmadı. |
| Test | `dotnet test --no-restore --configuration Release` → **68/68 başarılı** (55 regresyon + 13 yeni test). Build ve test sırayla çalıştırıldı; `dotnet clean` de 0 uyarı/0 hata. |
| Sürüm | `csproj=0.7.0`, `AppVersionInfo.Current=0.7.0`, Ayarlar ve pencere alt bilgisi aynı kaynaktan `0.7.0`. Gerçek UI alt bilgisi `STUDY OS • v0.7.0` doğrulandı. |
| Belgeler | README, ROADMAP, CHANGELOG, YAPTIKLARIM, NEXT_STEP_PROMPT ve PROJECT_AUDIT `0.7.0 / v6 / 68 test` ile eşitlendi; `DEVELOPMENT_PLAN.md` §14 bulguları 1–8 ve §6 A kapanışı güncellendi. |
| Lisans/idAA kontrolü | 10 depo GitHub REST API ile yeniden doğrulandı: lisans/SPDX ve son güncelleme tarihleri kayıtla uyumlu (yalnızca `developer-roadmap` tarihi 2026-11-23 olarak düzeltildi). GPL-3.0 / `NOASSERTION` / lisanssız projelerden kod kopyalanmıyor. Tek seferlik araştırma notu 2026-11-25 doküman turunda kaldırıldı; karar özeti korundu. |
| İlk açılış | Boş, izole DB ile gerçek Windows WPF sihirbazı 6 adım boyunca tıklandı; ana pencere açıldı, alt bilgi `STUDY OS • v0.5.0`, `stderr` boş. DB: profil 1, ders 19, `onboarding_deferred=0`, `app_errors=0`. Üretim DB'ye dokunulmadı. Ekran görüntüsü: `docs/images/15-onboarding-tamamlandi.png`. |
| Build | `dotnet build --no-restore --configuration Release` → **0 uyarı, 0 hata**. |

**Sonuç:** kullanıcı değerlendirmesindeki “csproj 0.3.1 / alt bilgi v0.4 / doküman 0.4.0 / v4 / 41 test / araştırma notunun untracked olması” tespitleri denetim anı için doğruydu; ancak sonraki 0.5.0 çalışması bunları çözmüş ve normal push ile yayımlamıştır. Yeni Aşama 0 kapsamında yalnızca sürüm tek kaynağa bağlanmış, belgeler güncellenmiş ve onboarding gerçek UI'da doğrulanmıştır. Kalan gerçek riskler `DEVELOPMENT_PLAN.md` içinde sıralanmıştır.

## v0.7.0 / v6 doğrulaması (2026-11-24)

- Gerçek komutlar sırayla çalıştırıldı: `dotnet clean --configuration Release` → `dotnet build --no-restore --configuration Release` → `dotnet test --no-restore --configuration Release`. Sonuç: build 0 uyarı/0 hata, test **Başarısız: 0, Başarılı: 68, Atlanan: 0, Toplam: 68**.
- İzole WPF duman testi `STUDYOS_DATABASE_PATH=C:\Users\Baris\AppData\Local\Temp\opencode\studyos_v6_isolated\studyos.db` ile yapıldı: sürüm alt bilgisi `v0.7.0`, ders onayı iptal/kabul, konu arşiv/geri al, arşivli dersin bağımlı lookup'da `— arşivli` etiketiyle korunması, yanlış cevap → hata nedeni → gerçek seçenekli (`17/20`) tekrar listesi. `stderr`/`stdout` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`, `schema_version=6`, 38 tablo, WAL.
- Kanıtlar: `docs/images/18-v6-baslangic.png`, `19-v6-derslerim.png`, `20-v6-konu-secimi.png`, `21-v6-tekrar-secenekleri.png`.
- Duman testi sırasında iki gerçek kusur bulunup düzeltildi: WPF ComboBox listesi yenilenirken `FormField.Value` null yazılması ve bağımlı liste yenilemesinin seçili dersi kaybetmesi. İkisi için de regresyon testi eklendi.
- Üretim DB'ye bu turda erişilmedi/yazılmadı; v6 migration'ı gerçek kullanımda yedekli uygulanacak. Bu tur için commit/push kullanıcı onayı bekleniyordu; sonraki kod turu `8a28e40` ile push edildi.

## 1. Depo ve sürüm durumu

- Branch: `main`, tracking `## main...origin/main`. Remote: `https://github.com/SavasYt01/Study-OS.git`.
- Son 5 commit: `d6e178b` (içerik sistemi), `6d8f156` (CI doğrulama), `afdaee9` (Actions sürümü), `569a682` (UI yeniden yapılandırma), `0ef510c` (ilk commit).
- Depo **özel** olduğu için kimliksiz GitHub isteği 404 döner; bu beklenen davranıştır, depo yok anlamına gelmez.
- Denetim anında çalışma ağacında izlenmeyen tek seferlik bir araştırma notu vardı; izlenen dosyalarda değişiklik yoktu. Bu not 2026-11-25 doküman turunda kaldırıldı.

## 2. Teknoloji yığını ve mimari

- `StudyOS.sln`: `StudyOS.App` ve `StudyOS.Tests` olmak üzere iki proje.
- `src/StudyOS.App/StudyOS.App.csproj`: `net10.0-windows`, `UseWPF=true`, `OutputType=WinExe`; paketler `CommunityToolkit.Mvvm 8.4.2`, `Microsoft.Data.Sqlite 10.0.15`.
- `tests/StudyOS.Tests/StudyOS.Tests.csproj`: `net10.0-windows`, xUnit 2.9.2, Test SDK 17.12.0, runner 2.8.2.
- `global.json`: SDK `10.0.404`, `rollForward: latestPatch`.
- CI: `.github/workflows/dotnet-windows.yml`, `windows-latest`, `checkout@v5`, `setup-dotnet@v5`, restore/build/test.
- Mimari: MVVM; `ViewModels/` iş mantığı, `Services/` veri ve etki alanı servisleri, `Data/` SQLite erişimi, `Views/` yalnızca XAML + `InitializeComponent()`. `MainViewModel` sayfa seçimi yapar; tüm iş mantığı oraya yığılmamıştır. Repository deseni (`EntityRepository`) ve servis katmanı mevcuttur. Kodda DI konteyneri yok; bağımlılıklar `App.xaml.cs` içinde açıkça kuruluyor.

## 3. Çalışan özellikler (koddan doğrulandı)

- **Uygulama kabuğu:** standart Windows çerçevesi (`WindowStyle=SingleBorderWindow`, `ResizeMode=CanResize`, `ShowInTaskbar=True`), daraltılabilir sol menü, 14 navigasyon girişi, pencere konumu/boyutu `app_settings` içinde saklanıyor. Alt bilgi denetim anında `STUDY OS • v0.4` idi; güncel `AppVersionInfo` üzerinden `STUDY OS • v0.5.0` olarak bağlanmıştır.
- **İlk kurulum:** 6 adımlı sihirbaz, 5 kapsam seçeneği, AYT'ye bağlı puan türü, okul/uygunluk saatleri, günlük hedef (15–480 dk), doğrulama ve “Daha sonra” akışı. `onboarding_deferred` kaydı yok; üretim DB ilk kuruluma hazır.
- **Genel modüller:** 8 jenerik CRUD modülü (`learning`, `planner`, `questions`, `wrongbook`, `exams`, `english`, `coding`, `library`) `ModuleCatalog.cs` içinde tanımlı. Konu, görev, soru, yanlış, deneme, kelime kartı, kodlama adımı ve kütüphane öğeleri için Ekle/Güncelle/Sil/Yenile çalışıyor.
- **Deneme:** `net_score = doğru − yanlış/4` hesabı kodda var (`ModuleCatalog.cs` 114–119).
- **Yanlış defteri:** hata nedeni, çözüm notu, sonraki tekrar tarihi, aralık ve ustalık alanları; aralık merdiveni 1→3→7→14→30 gün.
- **Analiz:** varlık sayıları ve az veri uyarısı (`isSparse`) çalışıyor; grafik yok.
- **AI Öğretmen:** çevrimdışı kural tabanlı; ağ isteği, API anahtarı veya gizli servis yok.
- **Eğitim İçerik Sistemi (v4 + v5):** 3 rota, 15 özgün Türkçe konu, 45 mini test sorusu, 30 alıştırma, 12 kaynak, 31 kaynak-konu bağlantısı. Konu ekranında anlatım/örnek/kural/hata/alıştırma/quiz/not/durum/tekrar; kaynak kataloğunda arama, filtreler, favoriler ve güvenli dış açılış var. Aşama 12'de TYT Matematik için hata nedeni + deterministik SRS tekrar döngüsü eklendi.
- **Dashboard:** 4 sabit görev + 3 sabit ilerleme çubuğu; açıkça `ÖRNEK VERİ` rozeti ve gerçek veri açıklaması var. Bu, kasıtlı demo davranışıdır.

## 4. Veritabanı yapısı

- `DatabaseSchema.cs`: denetim anında `Version1..Version4`, `CurrentVersion = Version4` idi; Aşama 12 sonrası `Version5`, `CurrentVersion = Version5`. Tüm şema betikleri `CREATE TABLE IF NOT EXISTS` ile eklemeli; mevcut tabloda DROP/DELETE/ALTER yok.
- v1: `app_settings`, `subjects`, `topics`, `study_tasks`, `study_sessions`, `question_errors`, `exam_results`.
- v2: `student_profile`, `school_schedule`, `study_availability`, `schema_version`, `ux_subjects_name_category`.
- v3: `topic_notes`, `topic_resources`, `questions`, `question_attempts`, `exam_subject_results`, `ai_interactions`, `flashcards`, `learning_steps`, `library_items`, `app_errors`.
- v4: `content_tracks`, `content_topics`, `lesson_exercises`, `lesson_quiz_map`, `resource_catalog`, `resource_topic_links`, `resource_favorites`, `resource_progress`, `topic_progress`, `content_topic_notes`, `review_history`.
- v5: `learning_review_items`, `learning_review_events`.
- Migration: yedek (`VACUUM INTO`), transaction, `integrity_check` / `foreign_key_check` / satır sayısı doğrulaması; WAL transaction dışında açılır. `DatabaseContext` her bağlantıda `foreign_keys=ON`, `busy_timeout=5000`.
- Üretim DB (denetim anında salt-okunur): boyut 303.104 bayt, `journal_mode=wal`, `integrity_check=ok`, `schema_version=(4, 2026-11-23 10:54:23)`, 33 tablo. İçerik sayıları yukarıdaki gibi; kullanıcı verisi (`student_profile`, `subjects`, `topics`, `study_tasks`, `question_errors`, favoriler, ilerlemeler, `app_errors`) **0**. Tek `app_settings` kaydı `window_preferences`; `onboarding_deferred` yok.
- Üretim DB (Aşama 12 sonrası, salt-okunur doğrulama): `schema_version=5`, `journal_mode=wal`, `integrity_check=ok`, `foreign_key_check=[]`, 35 tablo; yeni tablolar dahil tüm kullanıcı verisi ve `app_errors` 0, `onboarding_deferred` yok. İçerik seed'i korundu (3 rota, 15 konu, 45 soru, 30 alıştırma, 12 kaynak, 31 bağlantı). Migration yedeği `studyos_pre_v5_20261123_151229.db`.

## 5. Test durumu

- Test dosyaları: `EducationContentTests`, `MigrationTests`, `ModuleTests`, `OnboardingFlowTests`, `ProfileTests`, `UiInfrastructureTests`, `TempDatabase`.
- Denetim anında **41 test durumu** vardı: 36 `[Fact]` + 1 `[Theory]` (5 `[InlineData]`). Dağılım: Migration 4, EducationContent 6, UiInfrastructure 4, OnboardingFlow 6+5+1, Module 10, Profile 5.
- Aşama 12 sonrası **50 test durumu**: 39 `[Fact]` + 11 `[InlineData]`; yeni SRS determinizmi, yanlış kaydı/tekrar/ustalık akışı, derecelendirme olayı ve v4→v5 veri kaybı olmayan migration kapsanıyor.
- `TempDatabase.cs` üretim DB yolunu engeller; her test için benzersiz geçici klasör, dispose'da temizlik.
- Denetim öncesinde gerçek çalıştırma yapıldı: `dotnet build --configuration Release` → **0 uyarı, 0 hata**; `dotnet test --configuration Release` → o dönemde **41/41 başarılı**. Denetim sırasında bu komutlar tekrar çalıştırılmadı. Aşama 12 sonrası aynı komutlar yeniden çalıştırıldı: build **0 uyarı/0 hata**, test **50/50 başarılı**.

## 6. UI durumu ve “eski varsayımlar” karşılaştırması

| Varsayım | Bugün | Kanıt |
|---|---|---|
| Şema v3 | **Yanlış** | Denetimde `CurrentVersion = 4`, üretim DB `schema_version=4`; Aşama 12 anında `CurrentVersion = 5`, güncel kod şeması **v9**, üretim DB hâlâ v5. |
| 35 test | **Yanlış** | Denetimde 41 test durumu ve 41/41 çıktısı; Aşama 0 anında 50 test ve 50/50, son kod turunda 172 test ve 172/172 doğrulandı. |
| 12 navigasyon | **Yanlış** | `MainWindow.xaml` 14 `NavigateCommand` girişi. |
| Özel başlık çubuğu | **Yanlış** | Standart Windows çerçevesi; özel chrome yok. |
| ListBox yazıları görünmüyor | **Düzeltilmiş** | Merkezi tema, açık foreground/background, `BoolToVisibility` `App.xaml`'e taşındı; gerçek ekran görüntüleri alındı. |
| TextBox yazıları görünmüyor | **Düzeltilmiş** | Tema kaynakları ve Türkçe karakter girişi gerçek uygulamada doğrulandı. |
| Pencere kontrolleri bozuk | **Düzeltilmiş** | Standart minimize/büyüt/kapat, `WS_THICKFRAME`, sistem menüsü, 1366×768 ve 1920×1080 doğrulaması. |
| UI hataları hâlâ duruyor | **Yanlış / güncel değil** | 0.3.1 sürümünde düzeltildi; denetimde statik olarak teyit edildi, denetim sonrası gerçek WPF çalıştırmasıyla da doğrulandı. |

Sonuç: master prompttaki Aşama 1 (UI düzeltmeleri) büyük ölçüde **önceden tamamlanmış** durumdadır. Yeni baştan UI yazmak mevcut çalışan düzeni bozacağı için yapılmamalıdır.

## 7. Bilinen hatalar ve eksiklikler

1. ~~**Sürüm etiketi tutarsızlığı:**~~ **Düzeltildi.** Denetim sırasında `StudyOS.App.csproj` `Version=0.3.1` iken `MainWindow.xaml` alt bilgisi `v0.4` ve `CHANGELOG.md` 0.4.0 diyordu. Önce 0.4.0'a, Aşama 12 sonrası 0.5.0'a çekildi. Aşama 0 yeniden doğrulamasında `AppVersionInfo` eklendi; `csproj` tek kaynak, Ayarlar ve pencere alt bilgisi assembly'den aynı değeri okuyor (Aşama 0 anında `0.5.0`, güncel `0.7.0`).
2. **Konu bazlı kaynak doğrulaması kısmen:** kaynak kataloğu filtreleri var; bir kaynağın belirli bir konuyu gerçekten kapsadığı doğrulanmadan bağlanmamalı. Mevcut 31 bağlantı doğrulanmış kaynaklarla sınırlı.
3. **Soru denemeleri:** `question_attempts` şemada var, ancak arayüzden mini test dışında süreli test akışı yok.
4. **Deneme analizi:** `exam_subject_results` tablosu var; ders bazında döküm ekranı ve net grafikleri yok.
5. **Yedekleme:** denetim anında manuel yedek vardı, geri yükleme arayüzü yoktu; güncel durumda doğrulanmış yedeften koruyucu yedekli geri yükleme var.
6. **İçerik kapsamı:** İngilizce yalnızca A1; AYT sayısal paketi yok; profil bazlı rota önerisi içerik ekranlarına bağlı değil.
7. **Ortak SRS motoru kısmen var:** Aşama 12'de tek deterministik motor TYT Matematik mini testlerine bağlandı. Wrongbook/flashcards ayrı aralık alanlarını kullanıyor; İngilizce kelime kartları, yazılım kavramları ve diğer rotalara yayılım bekliyor.
8. **Ön koşullar metin tabanlı:** içerik konularında ön koşul açıklaması var ancak yapılandırılmış `topic_id` bağımlılığı ve “ön koşul bitmeden öğrenildi işaretlenemez” kuralı yok.
9. **Subjects CRUD yok:** denetim anında `subject_id` serbest tam sayı olarak giriliyordu; güncel durumda ayrı “Derslerim” ekranı ve gerçek ders seçicileri var.
10. **Kod laboratuvarı yok:** C# dersleri örnek/kopyalama tabanlı; kod çalıştırma kasıtlı olarak yok.
11. **Planlayıcı:** haftalık takvim, öncelik ve otomatik yeniden planlama yok.
12. **Dağıtım:** installer/MSIX yok.

## 8. Güvenlik, lisans ve performans

- Kullanıcı değerleri SQL parametreleriyle veriliyor; SQL'de enterpolasyon yalnızca kodda tanımlı tablo/sütun adları ve kaçış yapılmış yedek dosya yolu.
- Texte arama: `.cs` dosyalarında `HttpClient`, `WebClient`, `Socket`, API anahtarı, token, telemetri, `Assembly.Load`, `CodeDom`, `Eval` kullanımı yok; tek süreç başlatma `EducationLinkOpener` içinde.
- Dış bağlantılar yalnızca `http`/`https`; `file:`, `javascript:` ve yerel komut reddediliyor. Bağlantı açmak izleme/öğrenme sayılmıyor.
- `LICENSE` MIT; `.gitignore` veritabanı, `.env*`, `secrets.json`, sertifika dosyalarını hariç tutuyor.
- `CONTENT_SOURCES.md` 12 kaynağın erişim/lisans/atıf/doğrulama bilgisini içeriyor; doğrulanamayan kaynaklar ücretsiz etiketlenmiyor.
- Aşama 0'da 10 depo GitHub API ile doğrulandı; GPL-3.0 / lisanssız / `NOASSERTION` kaynaklardan kod kopyalanmıyor. Tek seferlik araştırma notu denetim sırasında untracked idi; 2026-11-25 doküman turunda kaldırıldı.
- Performans riski düşük; büyük listelerde sanallaştırma henüz gerekli görünmüyor (mevcut veri seti küçük). Event abonelikleri ve uzun süreli timer kullanımı sınırlı.

## 9. Geliştirme öncelikleri (kanıta dayalı)

Prompttaki 10 aşamanın bugünkü karşılığı:

| Aşama | Durum | Not |
|---|---|---|
| 0 — Audit | ✅ Bu dosyayla tamamlandı | Statik + salt-okunur DB; runtime bu oturumda ayrıca doğrulandı. |
| 1 — UI düzeltmeleri | ✅ Önceden tamamlandı | Yeniden yazma yok; yalnızca sürüm etiketi tutarsızlığı düzeltilecek. |
| 2 — Mevcut modüllerin sağlamlaştırılması | 🟡 Kısmen | Subjects CRUD ve geri yükleme tamamlandı; süreli soru akışı, deneme dökümü ve gerçekleşen süre farkı eksik. |
| 3 — Eğitim içerik motoru | ✅ Tamamlandı (ilk paket) | 15 konu; kapsam genişletmesi bekliyor. |
| 4 — İngilizce A1/A2 + SRS | 🟡 Kısmen | A1 var, A2 yok; SRS motoru TYT Matematik'e bağlandı, İngilizce yayılımı bekliyor. |
| 5 — Yazılım öğrenimi | 🟡 Kısmen | 5 C# konusu var; mini projeler yok. |
| 6 — Kaynak kataloğu | ✅ Tamamlandı (ilk küme) | 12 kaynak; Exercism/Microsoft Learn tr-tr/Anki eklenebilir. |
| 7 — Gelişmiş analiz | 🟡 Kısmen | SRS motoru ve hata nedeni analizi TYT Matematik'te aktif; net grafikleri planlandı. |
| 8 — AI / ileri özellikler | 🟡 Kısmen | Çevrimdışı öğretmen var; provider abstraction ve optik okuma yok. |
| 9 — Son kalite | 🟡 Kısmen | Test/build/CI ve geri yükleme testleri var; installer yok, SDK pin sonrası canlı CI doğrulanmadı. |

**İlk dikey dilim (Aşama 12'de tamamlandı):** “TYT Matematik konusu → mini test → yanlış kaydı (hata nedeniyle) → SRS tekrarı → doğru çözümden sonra öğrenildi”. Aynı altyapı daha sonra İngilizce ve C#'a genişletilecek. v5 eklemeli şemayla `question_attempts`, `question_errors`, `review_history` verisi korundu.

**Denetim sonrası güncel durum (2026-11-24, Birleşik plan Aşama 1 + §6 A):** Sürüm 0.7.0, kod şeması v6, 68 test. Aşama 0 (`9b6175a`, `9f0eb9d`) ve Aşama 1 core (`74cc28f`, `89e0639`) push edildi; v0.7.0 çalışması o an commit/push onayı bekliyordu ve sonraki kod turunda `8a28e40` ile push edildi. Bağımsız ders yönetimi, gerçek `subject_id` seçimi, yumuşak arşivleme, bağımlılık korumalı konu silme; ayrıca gerçek tekrar seçenekleri, tek SRS kuyruğu, link tabanlı yanlış defteri, transaction'lı quiz yazımı ve onaylı/arşivli CRUD tamamlandı. İzole WPF kanıtları: `docs/images/16-ders-yonetimi.png`, `17-konu-secimi.png`, `18-v6-baslangic.png`–`21-v6-tekrar-secenekleri.png`. O an kalan işler: ön koşul grafiği (ayrı onay), Birleşik plan §6 B–E ve Aşama 2–7.

## 10. Denetim sınırları

- Bu rapor statik incelemeye dayanır; denetim sırasında build/test/runtime yeniden çalıştırılmadı.
- GitHub depo içeriği özel olduğu için kimliksiz API ile okunamadı; yerel klasör tek doğruluk kaynağıdır.
- Yıldız sayıları popülerlik göstergesidir; araştırma depolarının kod kalitesi veya lisans uygunluğu kanıtı değildir.
