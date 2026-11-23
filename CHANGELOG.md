# Değişiklik günlüğü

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
