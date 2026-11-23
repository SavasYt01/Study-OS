<p align="center">
  <img src="docs/assets/studyos-mark.svg" alt="Study OS" width="96" height="96" />
</p>

<h1 align="center">Study OS</h1>

<p align="center">
  Windows için kişisel eğitim, TYT-AYT hazırlık, öğrenme takibi ve yapay zekâ destekli eğitim yönetim sistemi.
</p>

<p align="center">
  <img alt=".NET 10 LTS" src="https://img.shields.io/badge/.NET-10_LTS-512BD4?logo=dotnet&logoColor=white" />
  <img alt="WPF" src="https://img.shields.io/badge/WPF-Windows_Desktop-0078D4?logo=windows&logoColor=white" />
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-Local_DB-003B57?logo=sqlite&logoColor=white" />
  <img alt="Tests" src="https://img.shields.io/badge/tests-31_passed-2ea44f" />
  <img alt="License" src="https://img.shields.io/badge/license-MIT-lightgrey" />
  <img alt="Status" src="https://img.shields.io/badge/status-in_development-f2c94c" />
</p>

> **Geliştirme durumu:** Study OS aktif geliştirme aşamasındadır. Bu README, uygulanmış özellikleri ve planlanan özellikleri ayrı ayrı gösterir; henüz uygulanmamış modüller tamamlanmış gibi sunulmaz.

## İçindekiler

- [Study OS nedir?](#study-os-nedir)
- [Amaç ve çözülen problemler](#amaç-ve-çözülen-problemler)
- [Temel özellikler](#temel-özellikler)
- [Planlanan özellikler](#planlanan-özellikler)
- [Kullanılan teknolojiler](#kullanılan-teknolojiler)
- [Proje mimarisi ve klasör yapısı](#proje-mimarisi-ve-klasör-yapısı)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Kurulum gereksinimleri](#kurulum-gereksinimleri)
- [Windows 11 üzerinde çalıştırma](#windows-11-üzerinde-çalıştırma)
- [Veritabanı altyapısı](#veritabanı-altyapısı)
- [Çevrimdışı çalışma yaklaşımı](#çevrimdışı-çalışma-yaklaşımı)
- [Yapay zekâ entegrasyonunun planı](#yapay-zekâ-entegrasyonunun-planı)
- [Güvenlik ve veri koruma](#güvenlik-ve-veri-koruma)
- [Test sonuçları ve CI](#test-sonuçları-ve-ci)
- [Geliştirme yol haritası](#geliştirme-yol-haritası)
- [Sürüm geçmişi](#sürüm-geçmişi)
- [Katkıda bulunma](#katkıda-bulunma)
- [Lisans](#lisans)

## Study OS nedir?

**Study OS**, Windows 11 için geliştirilen çevrimdışı öncelikli bir kişisel eğitim masaüstü uygulamasıdır. Hedefi; TYT/AYT hazırlığı, okul dersleri, İngilizce ve yazılım öğrenimini tek bir çalışma alanında toplamak, öğrencinin yalnızca çalışma süresini değil konu ustalığını, tekrar ihtiyacını ve deneme sonuçlarını da izlenebilir hale getirmektir.

## Amaç ve çözülen problemler

| Problem | Study OS yaklaşımı |
|---|---|
| Çalışma planı, notlar, denemeler ve yanlışlar farklı yerlerde dağınık kalır. | Tek uygulamada plan, konu, soru, deneme, analiz ve kütüphane modülleri. |
| İnternet kesildiğinde çalışma sistemi durur. | SQLite tabanlı yerel veri; temel akışlar çevrimdışı çalışır. |
| Çalışma süresi ölçülür ama öğrenme kalitesi görünmez. | Ustalık yüzdesi, soru doğruluğu, tekrar takvimi ve deneme neti gibi metrikler. |
| Yanlış sorular tekrar edilmez. | Yanlış defteri ve 1→3→7→14→30 gün aralıklı tekrar. |
| Genel araçlar öğrenci profiline göre şekillenmez. | İlk kurulum sihirbazı, beş bağımsız kapsam alanı ve kişisel hedefler. |

## Temel özellikler

### Uygulanmış

| Alan | Durum | Açıklama |
|---|---|---|
| Uygulama kabuğu | ✅ Uygulandı | Premium koyu tema, daraltılabilir sol menü, 12 bölümlü navigasyon, standart Windows pencere çerçevesi. |
| UI altyapısı | ✅ Uygulandı | Merkezi tema; okunabilir ListBox/TextBox; normal/hover/selected/focus/disabled durumları; 1366×768 ve 1920×1080 doğrulaması. |
| İlk kurulum sihirbazı | ✅ Uygulandı | Sınıf (9–12), hedef, beş kapsam alanı, AYT puan türü, İngilizce seviyesi, yazılım hedefi, okul programı, çalışma uygunluğu, özet. |
| Erteleme akışı | ✅ Uygulandı | “Daha sonra” ana ekranda uyarı bırakır; sihirbaz X ile kapatılırsa uygulama çıkar. |
| Yerel SQLite | ✅ Uygulandı | `%LOCALAPPDATA%\StudyOS\studyos.db`; sürümlü migration, otomatik yedek, WAL, `foreign_keys=ON`. |
| Dersler ve Konular | ✅ Uygulandı (ana akış) | Konu CRUD, durum, ustalık yüzdesi; konu notu/kaynak tabloları şemada hazır. |
| Çalışma Planım | ✅ Uygulandı (ana akış) | Görev CRUD, tarih, süre, durum. |
| Soru Merkezi | ✅ Uygulandı (ana akış) | Soru CRUD, A/B/C/D doğrulama, `question_attempts` tablosu. |
| Yanlış Defterim | ✅ Uygulandı (ana akış) | Hata nedeni, çözüm notu, aralıklı tekrar. |
| Denemeler | ✅ Uygulandı (ana akış) | Deneme CRUD, otomatik net (`doğru − yanlış/4`), ders kırılım tablosu hazır. |
| Gelişim Analizi | ✅ Uygulandı (ana akış) | Metrikler ve az veri uyarısı. |
| AI Öğretmen | ✅ Uygulandı (çevrimdışı) | Kural tabanlı yerel yanıt; ağ isteği/API anahtarı yok. |
| İngilizce | ✅ Uygulandı (ana akış) | Kelime kartları, seviye, aralıklı tekrar. |
| Yazılım Öğrenimi | ✅ Uygulandı (ana akış) | C# ve İngilizce öğrenme adımları; idempotent seed. |
| Kütüphanem | ✅ Uygulandı (ana akış) | Dosya yolu/URL metadata saklama; içerik kopyalanmaz. |
| Ayarlar | ✅ Uygulandı (ana akış) | Profil özeti, profili düzenleme, manuel `VACUUM INTO` yedeği. |
| Otomatik testler | ✅ Uygulandı | xUnit ile 35 test; geçici DB, üretim DB erişimi engelli. |

### Geliştirme planında / kısmi

| Alan | Durum | Not |
|---|---|---|
| Haftalık takvim planlayıcı | 🟡 Planlandı | Şu an liste/form tabanlı görev yönetimi var. |
| Süreli test çözüm ekranı | 🟡 Planlandı | Soru kaydı ve deneme kaydı var; tam çözüm oturumu yok. |
| Konu notu/kaynak editörü | 🟡 Planlandı | `topic_notes` ve `topic_resources` tabloları var. |
| Deneme ders kırılımı ve grafikler | 🟡 Planlandı | `exam_subject_results` tablosu ve metrikler var. |
| İsteğe bağlı çevrim içi AI | 🟡 Planlandı | Sağlayıcı soyutlaması, güvenli anahtar saklama ve maliyet kontrolü eklenecek. |
| PDF/görsel önizleme | 🟡 Planlandı | Kütüphane şu an metadata saklıyor. |
| Yedek geri yükleme arayüzü | 🟡 Planlandı | Manuel yedek alma var. |
| Kurulum paketi / dağıtım | 🟡 Planlandı | MSIX/installer ve sürümleme süreci planlanıyor. |

## Planlanan özellikler

Roadmap'e göre sonraki derinleştirme adımları (Aşama 10):

- Haftalık takvim görünümü, öncelik ve otomatik yeniden planlama.
- Soru Merkezi'nde süreli/süresiz test çözüm ekranı; `question_attempts` kaydını UI akışından üretme.
- Soru görseli/PDF sayfa bağlantısı, deneme ders kırılımı ve net grafikleri.
- İsteğe bağlı çevrim içi AI sağlayıcısı; API anahtarını DPAPI veya Windows Credential Manager ile güvenli saklama.
- Ayarlar'a geri yükleme; Windows kurulum paketi ve sürümleme.

Uzun vadeli ürün vizyonu:

- TYT ve AYT hazırlığı
- Okul derslerini yönetme
- İngilizce öğrenme
- Yazılım öğrenme
- Kişisel çalışma programı
- Akıllı konu ve ders takibi
- Soru çözüm sistemi
- Yanlış defteri
- Deneme sınavları ve analizleri
- AI öğretmen
- Ders materyali ve PDF kütüphanesi
- Kişisel gelişim istatistikleri

## Kullanılan teknolojiler

Sürümler `.csproj`, `global.json` ve çözülmüş bağımlılıklar üzerinden doğrulandı; kullanılmayan teknolojiler tabloda yer almaz.

| Teknoloji | Gerçek sürüm | Projedeki kullanım | Resmî kaynak |
|---|---|---|---|
| C# | SDK 10.0.404 ile gelen C# sürümü | Uygulama dili | [Microsoft Learn – C#](https://learn.microsoft.com/dotnet/csharp/) |
| .NET | 10 (`net10.0-windows`), SDK 10.0.404 | Runtime, SDK ve WPF hedefi | [.NET 10](https://learn.microsoft.com/dotnet/core/whats-new/dotnet-10/overview) · [Destek süreleri](https://learn.microsoft.com/dotnet/core/releases-and-support) |
| WPF | .NET 10 WPF | Windows masaüstü UI, XAML, stiller | [WPF](https://learn.microsoft.com/dotnet/desktop/wpf/) · [Stil ve şablonlar](https://learn.microsoft.com/dotnet/desktop/wpf/controls/styles-templates-overview) · [Pencere yönetimi](https://learn.microsoft.com/dotnet/desktop/wpf/windows/) |
| MVVM Toolkit | CommunityToolkit.Mvvm 8.4.2 | `ObservableObject`, `RelayCommand` | [MVVM Toolkit](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/) |
| SQLite | Microsoft.Data.Sqlite 10.0.15 ile kullanılan SQLite | Yerel veri, migration, transaction, WAL | [SQLite](https://www.sqlite.org/docs.html) · [WAL](https://www.sqlite.org/wal.html) |
| Microsoft.Data.Sqlite | 10.0.15 | Bağlantı, parametreli SQL, transaction | [Microsoft.Data.Sqlite](https://learn.microsoft.com/dotnet/standard/data/sqlite/) · [Transaction](https://learn.microsoft.com/dotnet/standard/data/sqlite/transactions) · [Connection strings](https://learn.microsoft.com/dotnet/standard/data/sqlite/connection-strings) |
| xUnit | 2.9.2 (`Microsoft.NET.Test.Sdk` 17.12.0) | Test otomasyonu | [xUnit](https://xunit.net/) |
| GitHub Actions | `actions/checkout@v5`, `actions/setup-dotnet@v5` | Windows runner build/test | [GitHub Actions .NET rehberi](https://docs.github.com/en/actions/tutorials/build-and-test-code/net) |

Planlanan teknolojiler: MSIX/installer, uzak AI sağlayıcısı, DPAPI/Credential Manager tabanlı güvenli anahtar saklama. Bunlar henüz kullanılmıyor.

## Proje mimarisi ve klasör yapısı

### Mevcut mimari

Şu an tek WPF uygulaması + ayrı test projesi var. Bu, Aşama 1–9 için bilinçli ve küçük tutulmuş bir yapıdır.

```text
StudyOS_Starter/
├── .gitignore
├── CHANGELOG.md
├── CONTRIBUTING.md
├── LICENSE
├── README.md
├── ROADMAP.md
├── SECURITY.md
├── YAPTIKLARIM.md
├── NEXT_STEP_PROMPT.md
├── .github/workflows/dotnet-windows.yml
├── global.json
├── StudyOS.sln
├── docs/
│   ├── assets/
│   │   └── studyos-mark.svg
│   └── images/
│       ├── 01-first-run.png
│       ├── 02-dashboard.png
│       ├── 03-learning.png
│       ├── 04-exams.png
│       ├── 05-analytics.png
│       ├── 06-ai-tutor.png
│       ├── 07-planner.png
│       ├── 08-questions.png
│       └── 09-settings.png
├── src/
│   └── StudyOS.App/
│       ├── App.xaml / App.xaml.cs
│       ├── MainWindow.xaml
│       ├── Converters/
│       ├── Data/                 # DatabaseContext, Schema, Migration, EntityRepository
│       ├── Models/               # Profile, slots, module models
│       ├── Resources/Theme.xaml
│       ├── Services/             # Profile, onboarding, seed, backup, module catalog, window preferences
│       ├── ViewModels/           # Dashboard, onboarding, module, analytics, AI, settings
│       └── Views/                # Dashboard, module, analytics, AI, settings, onboarding
└── tests/
    └── StudyOS.Tests/            # xUnit, geçici DB testleri
```

### Katman sorumlulukları

- **Views / XAML:** Görünüm ve binding; iş mantığı yok.
- **ViewModels:** Ekran durumu, komutlar, doğrulama mesajları.
- **Services:** Onboarding, profil kaydı, seed, yedekleme, modül tanımları.
- **Data:** SQLite bağlantısı, sürümlü şema, migration, parametreli repository.
- **Tests:** Migration, CRUD, tekrar mantığı, analiz eşiği ve çevrimdışı AI davranışları.

### Gelecekteki modüler hedef

Büyüme başladığında hedeflenen ayrım:

```text
StudyOS.App              # WPF görünüm ve uygulama başlangıcı
StudyOS.Application      # Use case'ler, doğrulamalar, orkestrasyon
StudyOS.Core             # Domain modelleri, kurallar, arayüzler
StudyOS.Infrastructure   # SQLite, dosya sistemi, AI sağlayıcıları
StudyOS.Tests            # Birim ve entegrasyon testleri
```

> Bu projeler henüz ayrı solution projeleri olarak oluşturulmadı; mevcut yapı tek uygulama + test projesidir.

## Ekran görüntüleri

Gerçek uygulama ekranlarından alınan görüntüler:

| İlk kurulum | Genel Bakış |
|---|---|
| ![İlk kurulum sihirbazı](docs/images/01-first-run.png) | ![Genel Bakış ekranı](docs/images/02-dashboard.png) |

| Dersler ve Konular | Denemeler |
|---|---|
| ![Dersler ve Konular](docs/images/03-learning.png) | ![Denemeler](docs/images/04-exams.png) |

| Gelişim Analizi | AI Öğretmen |
|---|---|
| ![Gelişim Analizi](docs/images/05-analytics.png) | ![AI Öğretmen](docs/images/06-ai-tutor.png) |

| Çalışma Planım | Soru Merkezi |
|---|---|
| ![Çalışma Planım](docs/images/07-planner.png) | ![Soru Merkezi](docs/images/08-questions.png) |

| Ayarlar |
|---|
| ![Ayarlar](docs/images/09-settings.png) |

> Tüm görseller gerçek uygulama çalıştırılarak alınmıştır; mockup değildir.

## Kurulum gereksinimleri

- **İşletim sistemi:** Windows 11 (WPF Windows masaüstü hedefler).
- **.NET SDK:** 10.0.404 (`global.json` ile sabitli; `rollForward: latestPatch`).
- **Disk:** Yerel SQLite veritabanı için kullanıcı profilinde yazma izni.
- **Önerilen araçlar:** Visual Studio 2022+, VS Code + C# Dev Kit, Git.

## Windows 11 üzerinde çalıştırma

```powershell
git clone https://github.com/<owner>/Study-OS.git
cd Study-OS

dotnet restore .\StudyOS.sln
dotnet build .\StudyOS.sln --no-restore
dotnet test .\StudyOS.sln --no-restore
dotnet run --project .\src\StudyOS.App\StudyOS.App.csproj --no-build
```

> Not: Depo henüz GitHub'da oluşturulmadıysa `<owner>` kısmını kendi GitHub kullanıcı/ad alanınla değiştir.

## Veritabanı altyapısı

- **Konum:** `%LOCALAPPDATA%\StudyOS\studyos.db`
- **Motor:** SQLite (`Microsoft.Data.Sqlite`)
- **Şema sürümü:** v3
- **Migration yaklaşımı:** Eklemeli, yıkıcı olmayan; mevcut tabloda DROP/DELETE/ALTER yok.
- **Güvenlik/sağlamlık:** Migration öncesi `VACUUM INTO` yedeği, transaction, `integrity_check`, `foreign_key_check`, satır sayısı doğrulaması.
- **Çalışma modu:** WAL migration sonrası transaction dışında açılır; her bağlantıda `foreign_keys=ON`.

Ana tablo grupları:

| Sürüm | Tablolar |
|---|---|
| v1 | `app_settings`, `subjects`, `topics`, `study_tasks`, `study_sessions`, `question_errors`, `exam_results` |
| v2 | `student_profile`, `school_schedule`, `study_availability`, `schema_version`, `ux_subjects_name_category` |
| v3 | `topic_notes`, `topic_resources`, `questions`, `question_attempts`, `exam_subject_results`, `ai_interactions`, `flashcards`, `learning_steps`, `library_items`, `app_errors` |

## Çevrimdışı çalışma yaklaşımı

- Temel veriler yerelde SQLite'ta tutulur.
- Görev, konu, soru, yanlış, deneme, kelime kartı ve kütüphane akışları ağ bağlantısı gerektirmez.
- Dashboard örnek verileri demo amaçlıdır; gerçek kişisel plan verisi yokken gerçekmiş gibi gösterilmez.
- Kullanıcıya ait DB dosyaları `.gitignore` ile repoya alınmaz.

## Yapay zekâ entegrasyonunun planı

**Şu an:** Çevrimdışı, kural tabanlı “AI Öğretmen”. Yerel verileri okur, kısa öneri üretir, etkileşimi `ai_interactions` tablosuna yazar. API anahtarı veya ağ isteği yoktur.

**Planlanan:**

- İsteğe bağlı çevrim içi sağlayıcı seçimi.
- Sağlayıcı soyutlaması (`IAiProvider` benzeri).
- API anahtarını düz metin olarak saklamama; Windows DPAPI veya Windows Credential Manager.
- Maliyet/kota kontrolü, bağlantı durumu ve açık kullanıcı onayı.
- AI çıktılarının “kesin otorite” gibi sunulmaması; kaynak/konu bağlamı gösterilmesi.

## Güvenlik ve veri koruma

- Veritabanı, yedekler ve kişisel profil bilgileri repoya alınmaz; `.gitignore` DB, WAL, şifre, token ve secret dosyalarını engeller.
- Testler yalnızca geçici veritabanları kullanır; üretim DB'sine erişim testlerde bilinçli olarak reddedilir.
- Migration işlemleri eklemeli ve yedeklidir; mevcut kullanıcı verisi silinmez.
- Çevrimdışı AI ağ isteği yapmaz, API anahtarı saklamaz.
- Ayrıntılar: [`SECURITY.md`](SECURITY.md) ve [`CONTRIBUTING.md`](CONTRIBUTING.md).

## Test sonuçları ve CI

Son gerçek yerel doğrulama:

```text
dotnet build .\StudyOS.sln --no-restore
→ 0 uyarı, 0 hata

dotnet test .\StudyOS.sln --no-restore --logger "console;verbosity=minimal"
→ Başarısız: 0, Başarılı: 35, Atlanan: 0, Toplam: 35
```

Gerçek UI doğrulaması: 12 menüye navigasyon, ListBox satırı görünürlüğü ve seçimi, TextBox'a Türkçe karakter yazma, standart Windows küçültme/büyütme/kapatma stilleri, `WS_THICKFRAME`, sistem menüsü, 1366×768 ve 1920×1080 pencere boyutları; `stderr` boş.

CI: `.github/workflows/dotnet-windows.yml` Windows runner üzerinde restore/build/test çalıştırır. Gerçek CI çalışmaları başarılı oldu: [#45150829123](https://github.com/SavasYt01/Study-OS/actions/runs/45150829123) ve `checkout@v5` / `setup-dotnet@v5` güncellemesinin ardından [#45151259758](https://github.com/SavasYt01/Study-OS/actions/runs/45151259758) (uyarı yok).

## Geliştirme yol haritası

Detaylı yol haritası: [`ROADMAP.md`](ROADMAP.md)

| Aşama | Durum | Özet |
|---|---|---|
| 1. Temel kabuk | ✅ Tamamlandı | WPF kabuğu, navigasyon, tema, ilk SQLite şeması. |
| 2. İlk kurulum ve profil | ✅ Tamamlandı | Sihirbaz, profil/slotlar, v2 migration, erteleme akışı. |
| 3. Ders ve konu motoru | ✅ Ana akış tamam | Konu CRUD, ustalık, seed, not/kaynak tabloları. |
| 4. Planlama motoru | ✅ Ana akış tamam | Görev CRUD; takvim/öncelik sonraya. |
| 5. Soru, yanlış, tekrar | ✅ Ana akış tamam | Soru/deneme kayıtları, aralıklı tekrar. |
| 6. Denemeler ve analiz | ✅ Ana akış tamam | Net hesabı, metrikler; grafikler sonraya. |
| 7. AI Öğretmen | ✅ Çevrimdışı tamam | Yerel kural tabanlı; uzak sağlayıcı sonraya. |
| 8. İngilizce, yazılım, kütüphane | ✅ Ana akış tamam | Kartlar, rota, metadata kütüphanesi. |
| 9. Test, yedekleme, dağıtım | ✅ Test+yedekleme tamam | 35 test, manuel yedek; geri yükleme/installer sonraya. |
| 10. Derinleştirme | 🟡 Planlandı | Takvim, süreli test, grafik, uzak AI, geri yükleme, paketleme. |
| 10.5 UI profesyonelleştirme | ✅ Tamamlandı | Merkezi tema, ListBox/TextBox görünürlüğü, pencere kontrolleri, responsive düzen, CI. |

## Sürüm geçmişi

Detaylı değişiklikler: [`CHANGELOG.md`](CHANGELOG.md)

| Sürüm | Tarih | Özet |
|---|---:|---|
| 0.3.1 | 2026-11-23 | UI altyapısı, ListBox/TextBox görünürlüğü, pencere davranışı, responsive düzen, 35 test, Windows CI. |
| 0.3.0 | 2026-11-23 | v3 şema, modül CRUD'ları, analiz, çevrimdışı AI, yedekleme, 31 test. |
| 0.2.0 | 2026-11-23 | Aşama 1 gerçek doğrulama, v2 migration, ilk kurulum sihirbazı, profil/erteleme akışı. |
| 0.1.0 | 2026-11-23 | Başlangıç WPF kabuğu, tema, navigasyon, dashboard örnekleri, ilk SQLite şeması. |

## Katkıda bulunma

Katkı rehberi: [`CONTRIBUTING.md`](CONTRIBUTING.md) · GitHub README rehberi: [About READMEs](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/about-readmes)

Kısa özet:

- Önce `README.md`, `ROADMAP.md`, `CHANGELOG.md` ve `YAPTIKLARIM.md` oku.
- Küçük ve doğrulanabilir değişiklik yap.
- Gerçek `build` ve `test` sonuçlarını kaydet.
- Kişisel veri, DB dosyası, secret veya token commitleme.

## Lisans

Bu proje [MIT License](LICENSE) ile lisanslanmıştır.
