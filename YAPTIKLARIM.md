# Yaptıklarım – Study OS uygulama kaydı

Bu dosya, Aşama 1'den Aşama 9'a kadar yapılan işleri, verilen kararları ve **gerçek doğrulama sonuçlarını** tek yerde toplar. Üretim veritabanına ait son durum en alttadır.

> **Güncel durum (2026-11-25):** aşağıdaki 31/50/68 test kayıtları kendi tarihlerine aittir. Kod turu sonrası uygulama `0.7.0`, kod şeması **v9**, üretim DB hâlâ **v5** ve SHA256 `b41b02e69e03208473f6b8926df0205a262b645fc157d2c392e525fbbc336226` ile değişmedi. Kod turunda temiz build 0 uyarı/0 hata; `dotnet test --no-restore -c Release` → **Başarısız: 0, Başarılı: 172, Atlanan: 0, Toplam: 172**. migration/restore/SRS/seed/UI düzeltmeleri `8a28e40` ile `origin/main`'e push edildi; bu turda v9 planlama çalışması commit/push olmadı. Kalan açık işler `CHANGELOG.md` / `DEVELOPMENT_PLAN.md` içinde.

## Son kod turu: v9 haftalık planlama (2026-11-25, commit/push yok)

- **Şema:** `v9` iki eklemeli yan tablo ekledi: `study_task_plan_details` (`planned_time`, `priority`) ve `study_session_task_links`. `study_tasks` / `study_sessions` değişmedi; üretim DB v5/WAL olarak kaldı.
- **Planlama:** haftalık gün gruplama, isteğe bağlı `HH:mm` saati, `low/normal/high` önceliği, “Saat belirtilmedi” etiketi, boş hafta/hata durumları ve mevcut düzenleme akışına görev seçimi.
- **Süre/oturum:** tamamlanmış bağlı oturumlar gerçekleşen dakikayı verir; aktif oturumlar ayrı, bağlantısız oturumlar genel çalışma süresidir. Genel Bakış saat/önceliğe göre sıralar, “Bu görevle oturum” yan tabloya yazar.
- **Yeniden planlama:** okul/uygunluk ve günlük hedef bilgisiyle salt okunur önizleme; aynı gün doluysa hafta içinde başka gün önerilir. Yalnızca seçilen/onaylanan öneriler tek transaction'da yazılır; onaylanan ertelenmiş görev `planned` olur, ret/hata durumunda hiçbir tarih/saat/durum değişmez. Hafta dışı taşıma açık karar (`DEVELOPMENT_PLAN.md` §0.2).
- **Analiz/AI:** haftalık metrikler, bağlı/bağlantısız oturum ayrımı, metrik bazlı eşikler, Türkçe `İ`/`i̇` niyet normalizasyonu ve açılışta seed uyarıları.
- **Doğrulama:** `dotnet clean -c Release` → tamamlandı; `dotnet build --no-restore -c Release` → 0 uyarı / 0 hata; `dotnet test --no-restore -c Release` → 172/172. İzole WPF smoke’ta planner açıldı; `schema_version=9`, `integrity_check=ok`, FK 0, `app_errors=0`, `stdout`/`stderr` boş. Üretim DB hash’i değişmedi.

---

## 1. Aşama 1 – Temel kabuğun doğrulanması

- `global.json` eklenip .NET SDK `10.0.404` sabitlendi (`rollForward: latestPatch`).
- `dotnet restore .\StudyOS.sln` gerçek SDK ile başarılı.
- İlk derlemede `Data/DatabaseInitializer.cs` içinde eksik `using System.IO;` vardı; düzeltildi.
- İlk gerçek çalıştırmada `DashboardView.xaml` içindeki `ProgressBar.Value` bağlamaları TwoWay olduğu için `InvalidOperationException` çıktı; bağlamalar `Mode=OneWay` yapıldı.
- Uygulama gerçekten başlatıldı; pencere açıldı, sol menü navigasyonu çalıştı, görev kutuları değişti, `%LOCALAPPDATA%\StudyOS\studyos.db` oluştu.
- Dashboard örnek verileri ve “ÖRNEK VERİ” rozeti bilinçli olarak korundu.

**Sonuç:** 0 uyarı / 0 hata, gerçek çalışma doğrulandı.

---

## 2. Aşama 2 – İlk kurulum ve öğrenci profili

### Veri katmanı

- Sürümlü şema eklendi:
  - v1: mevcut 7 tablo (`app_settings`, `subjects`, `topics`, `study_tasks`, `study_sessions`, `question_errors`, `exam_results`).
  - v2: `student_profile`, `school_schedule`, `study_availability`, `schema_version`, `ux_subjects_name_category`.
- `DatabaseMigrationService` yazıldı:
  - Mevcut dosyada **DROP / DELETE / ALTER yok**.
  - Önce `VACUUM INTO` ile yedek alınır.
  - Geçici dosyada v1 şeması + satırlar + v2 şeması tek transaction içinde kurulur.
  - `PRAGMA integrity_check`, `foreign_key_check` ve tablo bazlı satır sayısı doğrulaması yapılır.
  - Kontrollü dosya değişimi sonrası WAL, transaction dışında açılır.
  - Her bağlantıda `foreign_keys=ON`.
- Yinelenen ders adları varsa benzersiz indeks kurulmaz, kullanıcı uyarılır, hiçbir veri silinmez.

### Profil ve akış

- `StudentProfile`, `SchoolSlot`, `StudyAvailabilitySlot`, `LookupItem`, `SubjectCatalog`.
- `StudentProfileRepository` + `OnboardingService` + `OnboardingFlowDecider`.
- Beş bağımsız kapsam: Okul, TYT, AYT, İngilizce, Yazılım. Beşi aynı anda seçilebilir.
- `score_type` yalnızca AYT açıkken geçerli; AYT kapatılırsa kayıt sırasında temizlenir.
- Sınıf 9–12, varsayılan 12. Ad ve hedef isteğe bağlı.
- 6 adımlı sihirbaz: sınıf/hedef → kapsam → İngilizce/yazılım → okul programı → uygun çalışma blokları → özet.
- Erteleme kuralları:
  - profil yok + `onboarding_deferred=0` → sihirbaz;
  - “Daha sonra” → `deferred=1` + ana ekranda “Kurulumu tamamla” banner'ı;
  - banner sihirbazı yeniden açar;
  - sihirbazı X ile kapatmak uygulamayı bitirir, erteleme durumunu değiştirmez.
- WPF'in ilk pencereyi otomatik `MainWindow` sanıp kapanınca uygulamayı sonlandırması `ShutdownMode.OnExplicitShutdown` ile düzeltildi.
- Sync-over-async başlatma kaldırıldı; `OnStartup` async akışa geçirildi.
- Ders tohumlama `INSERT ... WHERE NOT EXISTS` + benzersiz indeks ile idempotent.

### Testler

- `StudyOS.Tests` xUnit projesi eklendi.
- Geçici veritabanı koruması: testler üretim DB'sine erişemez.

**Sonuç (0.2.0 anı):** 21/21 test geçti, gerçek v1→v2 migration ve tüm erteleme dalları doğrulandı.

---

## 3. Aşama 3 – Ders ve konu motoru

- v3 şeması eklendi; mevcut tablolara yine dokunulmadı:
  - `topic_notes(topic_id, content, created_at)`
  - `topic_resources(topic_id, title, path_or_url, kind, created_at)`
  - ilgili indeksler.
- `Dersler ve Konular` ekranı `ModuleView` üzerinden çalışıyor:
  - konu ekleme, listeleme, düzenleme, silme;
  - `status` (`not_started` / `studying` / `done`);
  - `mastery_percent` (0–100).
- `SeedDataService`: her derse 3 konu şablonu (“Temel kavramlar”, “Uygulama ve alıştırma”, “Tekrar ve pekiştirme”) ekler. İkinci çağrıda 0 satır ekler; kopya oluşmaz.
- v3'te not/kaynak tabloları hazır; ileri düzey not/kaynak editörü ve arama/filtre Aşama 10'da.

---

## 4. Aşama 4 – Planlama motoru

- `Çalışma Planım` ekranı gerçek `study_tasks` kayıtları üzerinde çalışır.
- Alanlar: görev adı, ders ID (isteğe bağlı), planlanan tarih, süre (dk), durum.
- UI’dan ekleme/düzenleme/silme; tümü parametreli SQL ile `EntityRepository` üzerinden.
- Uçtan uca doğrulamada bir görev eklenip DB'de görüldü, ardından silindi.
- Haftalık takvim, öncelik ve otomatik yeniden planlama Aşama 10'da.

---

## 5. Aşama 5 – Soru, yanlış defteri ve tekrar

- `questions` ve `question_attempts` tabloları eklendi.
- `Soru Merkezi`: soru metni, dört seçenek, `correct_option` A/B/C/D doğrulaması, açıklama.
- `Yanlış Defterim`: soru/hatırlatma, hata nedeni, çözüm notu, sonraki tekrar tarihi, aralık, ustalık.
- Tekrar aralığı: doğru tekrarda 1 → 3 → 7 → 14 → 30 gün.
- Gelişim Analizi, `question_attempts` üzerinden doğruluk oranını okur.
- Soru görseli/PDF ve süreli test çözüm ekranı Aşama 10'da.

---

## 6. Aşama 6 – Denemeler ve analiz

- `Denemeler` ekranı: ad, tür, tarih, doğru, yanlış, boş, not.
- Otomatik net formülü: `net = doğru − yanlış / 4`.
  - Test örneği: 60 doğru, 12 yanlış → **57 net**.
- `exam_subject_results` tablosu ders bazlı kırılım için hazır.
- `Gelişim Analizi`: ders, konu, görev tamamlama, soru doğruluğu, deneme, bekleyen tekrar, ortalama ustalık.
- Az veri varken “Yeterli veri yok. Kesin öneri vermek için …” uyarısı gösterilir; çalışma süresi tek başına başarı sayılmaz.
- Net grafikleri Aşama 10'da.

---

## 7. Aşama 7 – AI Öğretmen (çevrimdışı)

- `AI Öğretmen` ekranı kural tabanlı, tamamen yerel çalışır.
- Yanlış soru, plan, İngilizce kelime, TYT/AYT/yazılım konuları ve AI hakkında sorulara yerel veriyle yanıt üretir.
- Her etkileşim `ai_interactions` tablosuna yazılır.
- API anahtarı, düz metin saklama ve ağ isteği **yok**; temel uygulama internetsiz çalışır.
- Uzak sağlayıcı ve güvenli anahtar yönetimi Aşama 10'da.

---

## 8. Aşama 8 – İngilizce, yazılım ve kütüphane

- `İngilizce`: seviye, ön yüz, arka yüz, sonraki tekrar, aralık, ustalık; aynı aralıklı tekrar mantığı.
- `Yazılım Öğrenimi`: `learning_steps` tablosunda `track='coding'` ile C# rotası; `track='english'` ile A1/A2 adımları.
- Başlangıç rotaları idempotent: 6 C# adımı + 4 İngilizce adımı, toplam 10 satır.
- `Kütüphanem`: başlık, tür, dosya yolu/URL, ders kategorisi. Dosya içeriği veritabanına kopyalanmaz; yalnızca yol/metadata tutulur.

---

## 9. Aşama 9 – Test, hata kaydı ve yedekleme

- Test sayısı 21'den **31'e** çıkarıldı.
- Yeni testler:
  - temiz DB v3 tablolarını kuruyor mu?
  - v2→v3 yükseltmesi veri kaybettiriyor mu?
  - konu CRUD;
  - seed idempotent mi?
  - net hesabı;
  - yanlış defteri aralığı;
  - soru denemesi/analiz;
  - analiz eşiği;
  - çevrimdışı AI kaydı;
  - manuel yedek dosyası.
- `app_errors` tablosu ve `EntityRepository.LogErrorAsync` eklendi; hatalar kullanıcıya Türkçe mesaj olarak da gösteriliyor.
- Ayarlar ekranından `VACUUM INTO` ile manuel yedek alınabiliyor.
- Geri yükleme arayüzü ve kurulum paketi Aşama 10'da.

---

## 10. Ortak altyapı ve mimari kararlar

- `EntityRepository`: parametreli `Query/Insert/Update/Delete/Execute`; tablo ve sütun adları kod içindeki sabitlerden gelir.
- `ModuleDefinition` + `ModuleCatalog`: tek bir generik `ModuleView`, her modül için farklı alan tanımı.
- `ModuleViewModel`: Ekle / Güncelle / Sil / Yenile; alan doğrulama; sayı ve zorunlu alan kontrolleri.
- ViewModel doğrudan SQL çalıştırmaz; tüm erişim repository/service katmanındadır.
- Async DB işlemleri kullanılır; UI thread sync-over-async ile bloklanmaz.
- `BooleanToVisibilityConverter` başta sadece `MainWindow.Resources` içindeydi; Gelişim Analizi'ne geçişte `StaticResource bulunamadı` hatası çıktı. Converter `App.xaml` içine taşındı, gerçek çalıştırmada doğrulandı.
- Boş isteğe bağlı sayısal alanlar `''` yerine `NULL` yazılacak şekilde düzeltildi; yanlış defteri güncellemesindeki foreign key hatası giderildi.
- Yeni/boş veritabanı oluşturulurken v3 betiğinin çalıştırılmadığı hata bulunup düzeltildi.

---

## 11. Gerçek doğrulama çıktıları

### Derleme ve testler

```text
dotnet build .\StudyOS.sln --no-restore
Oluşturma başarılı oldu.
    0 Uyarı
    0 Hata

dotnet test .\StudyOS.sln --no-restore --logger "console;verbosity=minimal"
Başarılı! - Başarısız: 0, Başarılı: 31, Atlanan: 0, Toplam: 31
```

### Gerçek WPF uçtan uca

1. Uygulama ilk açılışta **ilk kurulum sihirbazını** açtı.
2. “Daha sonra” tıklandı: uygulama kapanmadı, ana ekran açıldı, `deferred=1` yazıldı, “Kurulumu tamamla” banner'ı göründü.
3. v2→v3 migration gerçek üretim DB'sinde tamamlandı; yedek:
   `%LOCALAPPDATA%\StudyOS\backups\studyos_pre_v3_20261123_113827.db`.
4. 11 bölüm gezildi ve başlık değişimi doğrulandı:
   Çalışma Planım, Dersler ve Konular, Soru Merkezi, Yanlış Defterim, Denemeler, Gelişim Analizi, AI Öğretmen, İngilizce, Yazılım Öğrenimi, Kütüphanem, Ayarlar.
5. İlk gezintide Gelişim Analizi XAML'i `BoolToVisibility` kaynağını bulamadı; düzeltildi ve tüm ekranlar tekrar hatasız gezildi.
6. UI’dan “Çalışma Planım” alanına görev yazılıp **Ekle** tıklandı; DB'de satır oluştu. Ardından test kaydı temizlendi.
7. `stderr` çıktısı boş; bağlama/XAML hatası kalmadı.

---

## 12. Üretim veritabanının son durumu

```text
version:        3
journal:        wal
profile rows:   0
subjects:       0
learning_steps: 10   (kasıtlı idempotent seed)
deferred:       None (kayıt yok -> ilk açılışta sihirbaz açılır)
study_tasks:    0
app_errors:     0
```

Eski yedekler korundu:

```text
studyos_pre_v2_20261123_111518.db
studyos_pre_v3_20261123_113827.db
studyos_pre_v4_20261123_135423.db
studyos_pre_v5_20261123_151229.db
```

Uygulama denetim anında **ilk kuruluma hazır** durumdaydı. O an için sıradaki derinleştirme Aşama 10: takvim/öncelik, süreli test çözümü, grafikler, uzak AI + güvenli anahtar, geri yükleme ve kurulum paketiydi. Geri yükleme sonraki kod turunda tamamlandı; kalan maddeler hâlâ açık.

## Aşama 11 – Eğitim içerik sistemi (2026-11-23)

- v4 şeması eklendi: konu/rota/alıştırma/mini test, kaynak kataloğu, favoriler, ilerleme, not ve tekrar geçmişi tabloları.
- 3 rota, 15 özgün Türkçe konu, 45 mini test sorusu, 30 alıştırma ve 12 kaynak yüklendi. Seed iki kez çalıştırıldığında ikinci sefer 0 yeni kayıt eklendi.
- İçerik Merkezi ve Kaynak Kataloğu ekranları eklendi; konu bazında not, durum, ilerleme ve tekrar ayrımı çalışıyor.
- Kaynaklar için arama, ders/sınav/dil/CEFR/tür/erişim filtreleri ve favoriler eklendi. Doğrulanmayan kaynaklara “ücretsiz” etiketi verilmedi.
- Gerçek doğrulama: `dotnet build` 0 uyarı/0 hata; o dönemde `dotnet test` **41/41** başarılı (sonraki turlarda 50, 68 ve en son 172 test doğrulandı).
- Gerçek WPF çalıştırmasında yeni ekranlar gezildi; `docs/images/10-icerik-merkezi.png` ve `docs/images/11-kaynak-katalogu.png` alındı; `stderr` boş.
- Üretim DB v4/WAL; içerik tabloları dolu, kullanıcı notu/favorisi/ilerlemesi ve hata kaydı 0. `onboarding_deferred` duman testi kaydı kaldırıldı.
- Kaynak şeffaflığı `CONTENT_SOURCES.md` dosyasına yazıldı.

## Aşama 12 – TYT Matematik öğrenme döngüsü (2026-11-23)

- v5 eklemeli şeması eklendi: `learning_review_items` ve `learning_review_events`; mevcut veri korundu, migration yedeği `studyos_pre_v5_20261123_151229.db`.
- Deterministik SRS motoru tamamlandı: 1→3→7→14→30 gün, yedi hata nedeni, dört kalite değerlendirmesi. Testte bulunan iki hata düzeltildi: kalite 0 yanlış tekrarda 14 gün dönmesi ve tekrar yanlışta kayıtlı hata nedeninin silinmesi.
- Mini test yanlışı artık hem tekrar listesine hem yanlış defterine yazılıyor. Hata nedeni seçilince öğrenciye özel çözüm notu ekleniyor; doğru yeniden çözüm her iki kaydı da ustalık olarak kapatıyor. Açık tekrar varken `Öğrenildi` engelleniyor.
- “Kontrol et” düğmesinin bağlama hatası gerçek WPF tıklamasıyla bulunup düzeltildi; tekrar listesi düğmesindeki sayı da gerçek ekranda doğrulandı.
- Gerçek doğrulama: `dotnet build` 0 uyarı/0 hata; `dotnet test` **50/50** başarılı. İzole DB ile yanlış cevap → hata nedeni → tekrar listesi → doğru cevap akışı tıklandı; `stderr` boş.
- Ekran görüntüleri: `docs/images/12-icerik-merkezi-v5.png`, `13-tekrar-listesi-v5.png`, `14-tekrar-cozuldu-v5.png`; 10/11 numaralı görüntüler 0.5.0 sürümünden yenilendi.
- Üretim DB v5/WAL, 35 tablo, `integrity_check=ok`, `foreign_key_check=[]`; içerik sayıları korundu. Smoke sırasında oluşan geçici kullanıcı kayıtları temizlendi; kullanıcı verisi ve `app_errors` 0.
- UI duman testleri için `STUDYOS_DATABASE_PATH` eklendi; varsayılan üretim yolu değişmedi.

Kısmen: ortak SRS motoru İngilizce/yazılım rotalarına yayılıp hata nedeni analizi tüm konulara açılmadı. Planlandı: ön koşul grafiği, C# mini projeler, kaynak genişletmesi, deneme grafikleri. Geri yükleme sonraki kod turunda tamamlandı; takvim/öncelik, süreli test, uzak AI + güvenli anahtar ve kurulum paketi hâlâ bekliyor.

## Birleşik plan Aşama 1 – Ders ve konu sistemi (2026-11-24, v0.6.0)

- Yeni “Derslerim” ekranı: ders ekle/düzenle, sabit kategori (okul/TYT/AYT/İngilizce/Yazılım), sıra, aktif filtresi. “Sil” dersi pasifleştirir (yumuşak arşiv); “Geri al” ile etkinleşir. Fiziksel ders silme yok — `topics.subject_id` `ON DELETE CASCADE` olduğu için konu kaybı riski ortadan kaldırıldı.
- `subject_id`, `topic_id` ve `parent_topic_id` alanları gerçek DB kayıtlarından ComboBox ile seçiliyor; elle ID/input serbest metin reddediliyor. Sabit seçenekler (kategori, durum, doğru seçenek) de listeye çevrildi; diğer modüllerin serbest metin alanları değişmedi.
- Konu silmede bağımlılık kontrolü: alt konu, görev, oturum, yanlış defteri, soru, not, kaynak varsa silme engellenip açıklama gösteriliyor. Varsayılan işlem `status='archived'` ile arşiv. Üst konu self/cycle kontrolü eklendi.
- 5 yeni test (`SubjectTopicTests`) ile toplam **55/55**; 50 mevcut test regresyon olarak geçti. Şema/migration değişikliği yok.
- Gerçek WPF doğrulaması: izole DB ile ders ekle → gerçek ders seçimi → konu ekle → dersi arşivle → konunun korunduğunu gör. `stderr` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`. Ekran görüntüleri: `docs/images/16-ders-yonetimi.png`, `17-konu-secimi.png`.
- Sürüm tek kaynaktan **0.6.0**; Ayarlar ve alt bilgi aynı assembly değerini okuyor (gerçek UI'da `STUDY OS • v0.6.0`).

## Birleşik plan §6 A / P1-7 kapanışı (2026-11-24, v0.7.0)

- v6 eklemeli şema eklendi: `topic_archive_states`, `question_error_review_links`, `legacy_review_schedule`. v1–v5 tablolarına `DROP/DELETE/ALTER` uygulanmadı; backup + transaction + bütünlük/FK/satır sayısı kontrolleri korundu. `topic_prerequisites` ayrı onayda bekliyor.
- Tekrar listesi artık tüm `due_at <= now` kayıtlarını gösteriyor; `is_mastered=1` açık hatanın kapandığı anlamına geliyor, gelecek bakım tarihi tekrar listesini engellemiyor. `learned` kilidi açık hata varken kapalı. SRS `[1, 3, 7, 14, 30]` korundu.
- Gerçek soru seçenekleri tekrar kartlarına taşındı; yanlış/doğru geri bildirimi renk ve erişilebilir metinle ayrılıyor. Eski `legacy_review_schedule` kuyruğu da aynı listede derecelendirilebiliyor.
- Yanlış defteri güncellemeleri soru metni yerine kalıcı link kaydını kullanıyor; aynı prompt'lu iki soru birbirini bozmuyor. Quiz + hata nedeni + SRS + yanlış defteri yazımları tek transaction; hata durumunda birlikte geri alınıyor.
- Silme onayı (`IDeleteConfirmation`), arşivli dersi koruyan 7 bağımlı lookup, konu arşivinde önceki durumun saklanması, ComboBox kontrastı ve liste yenilemesinde seçim kaybı düzeltildi.
- 13 yeni testle toplam **68/68**; build 0 uyarı / 0 hata. Gerçek WPF izole DB akışı tamamlandı: `stderr`/`stdout` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`, `schema_version=6`, 38 tablo. Ekran görüntüleri `docs/images/18-v6-baslangic.png` – `21-v6-tekrar-secenekleri.png` arası. Üretim DB'ye dokunulmadı.

## Son kod turu ve doküman temizliği (2026-11-25)

- Kod değişiklikleri `8a28e40` ile `origin/main`'e push edildi: dosya kilidi ve güvenli migration/restore, tek SRS kuralı, seed kimlik koruması, gerçek Dashboard/oturum/AI/analiz akışları. Kod turunda build 0 uyarı/0 hata; `dotnet test --no-restore -c Release` → **172/172** (o kod turunun son sayısı bu turda güncellendi).
- Bu doküman turunda tek seferlik `RESEARCH_VALIDATION.md` silindi; güncel durum başlıkları, geri yükleme durumu, sürüm/şema/test ayrımı ve açık işler yeniden yazıldı. Bu turda build, test, WPF ve CI çalıştırılmadı; üretim DB salt-okunur doğrulandı (v5/WAL, `integrity_check=ok`, FK 0, `app_errors=0`, hash değişmedi). Commit/push yapılmadı.
- Açık kalanlar: arşiv durumlarında bilinmeyen/boş değer `not_started` gösteriliyor; okul/uygunluk saatleri otomatik planlamada kullanılmıyor; haftalık takvim, süreli test, grafikler, uzak AI ve kurulum paketi bekliyor; CI'ın SDK pin sonrası kimlikli çalışması doğrulanmadı.
