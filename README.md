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
  <img alt="License" src="https://img.shields.io/badge/license-MIT-lightgrey" />
  <img alt="Status" src="https://img.shields.io/badge/status-in_development-f2c94c" />
</p>

> **Geliştirme durumu:** Study OS aktif geliştirme aşamasındadır. Bu README, uygulanmış özellikleri ve planlanan özellikleri ayrı ayrı gösterir; henüz uygulanmamış modüller tamamlanmış gibi sunulmaz.

> **Güncel durum (2026-12-07):** uygulama sürümü `0.7.0`, kod şeması **v15**. **Faz 1–6** uygulandı ve Faz 7 (akademik koç + YKS + materyal) yerel çalışma ağacında tamamlandı: temel öğrenme deneyimi, yanlış soru sistemi (görsel ekler, tekrar sonuçları, ZIP+manifest yedekleme), İngilizce öğrenme, etkileşimli yazılım laboratuvarı, PDF çalışma alanı, odak odası + alışkanlıklar + hatırlatıcılar, ve Faz 7 — Gelişim Analizi içinde Akademik Koç/YKS/Materyal sekmeleri (deterministik koç kuralları, `exam_targets`/`weekly_goals`, deneme ders kırılımı, TXT/MD materyalden çalışma seti). Release build **0 uyarı / 0 hata**, testler **360/360** geçti. Faz 1–5 `2dd50a9` ile commit edildi; Faz 6 ve Faz 7 değişiklikleri henüz commit edilmedi. Üretim DB açılmadı, yazılmadı.

## İçindekiler

- [Study OS nedir?](#study-os-nedir)
- [Amaç ve çözülen problemler](#amaç-ve-çözülen-problemler)
- [Temel özellikler](#temel-özellikler)
- [İçerik sistemi ve kaynak kataloğu](#içerik-sistemi-ve-kaynak-kataloğu)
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
| Uygulama kabuğu | ✅ Uygulandı | Premium koyu tema, daraltılabilir sol menü, 18 bölümlü navigasyon (16 modül + 2 içerik ekranı), standart Windows pencere çerçevesi. |
| Sürüm kaynağı | ✅ Tek kaynak | `StudyOS.App.csproj` → assembly → `AppVersionInfo`; Ayarlar ve pencere alt bilgisi aynı değeri okur. |
| UI altyapısı | ✅ Uygulandı | Merkezi tema; okunabilir ListBox/TextBox; normal/hover/selected/focus/disabled durumları; 1366×768 ve 1920×1080 doğrulaması. |
| İlk kurulum sihirbazı | ✅ Uygulandı | Sınıf (9–12), hedef, beş kapsam alanı, AYT puan türü, İngilizce seviyesi, yazılım hedefi, okul programı, çalışma uygunluğu, özet. |
| Erteleme akışı | ✅ Uygulandı | “Daha sonra” ana ekranda uyarı bırakır; sihirbaz X ile kapatılırsa uygulama çıkar. |
| Yerel SQLite | ✅ Uygulandı | `%LOCALAPPDATA%\StudyOS\studyos.db`; sürümlü migration, otomatik yedek, WAL, `foreign_keys=ON`. |
| Derslerim | ✅ Uygulandı | Ders ekle/düzenle/arşivle/geri al; sabit kategori (okul/TYT/AYT/İngilizce/Yazılım), sıra. Arşivleme konuları silmez. |
| Dersler ve Konular | ✅ Uygulandı (ana akış) | Konu CRUD, durum, ustalık yüzdesi; `subject_id` artık gerçek ders listesinden seçiliyor; üst konu döngü kontrolü. |
| İçerik Merkezi | ✅ Tamamlandı | 15 özgün Türkçe konu; anlatım, örnek, kural, hata, alıştırma, mini test, not ve ilerleme. |
| TYT Matematik öğrenme döngüsü | ✅ Tamamlandı (dikey dilim) | Yanlış mini test → hata nedeni → tekrar listesi → doğru yeniden çözüm; açık yanlış varken `Öğrenildi` engellenir. |
| Kaynak Kataloğu | ✅ Tamamlandı | 12 doğrulanmış/doğrulanmamış kaynak; arama, dil/CEFR/erişim filtreleri, favoriler, güvenli dış açılış. |
| Çalışma Planım | ✅ Uygulandı (v9) | Görev CRUD, haftalık gün gruplama, isteğe bağlı `HH:mm` saati (“Saat belirtilmedi”), `low/normal/high` önceliği, planlanan/gerçekleşen süre farkı ve okunur öneri + onaylı yazım. Aynı gün doluysa hafta içinde başka gün önerilir; onaylanan ertelenmiş görev `planned` olur. |
| Soru Merkezi | ✅ Uygulandı (ana akış) | Soru CRUD, A/B/C/D doğrulama ve deneme kayıtları. |
| Yanlış Defterim | ✅ Uygulandı (ana akış) | Hata nedeni, çözüm notu, aralıklı tekrar. |
| Denemeler | ✅ Uygulandı (ana akış) | Deneme CRUD, otomatik net (`doğru − yanlış/4`), ders kırılım tablosu hazır. |
| Gelişim Analizi | ✅ Uygulandı (v9) | Haftalık gerçek metrikler; bağlı/bağlantısız oturum ayrımı; az veri uyarısı metrik bazında. |
| AI Öğretmen | ✅ Uygulandı (çevrimdışı) | Kural tabanlı yerel yanıt; Türkçe `İ`/`i̇` niyet normalizasyonu; ağ isteği/API anahtarı yok. |
| İngilizce | ✅ Uygulandı (ana akış) | Kelime kartları, seviye, aralıklı tekrar. |
| Yazılım Öğrenimi | ✅ Uygulandı (ana akış) | C# ve İngilizce öğrenme adımları; idempotent seed. |
| Kütüphanem | ✅ Uygulandı (ana akış) | Dosya yolu/URL metadata saklama; içerik kopyalanmaz. |
| Ayarlar | ✅ Uygulandı (ana akış) | Profil özeti, profili düzenleme, manuel `VACUUM INTO` yedeği ve doğrulanmış yedeften güvenli geri yükleme (koruyucu yedek + otomatik geri dönüş). |
| Otomatik testler | ✅ Uygulandı | xUnit; geçici DB, üretim DB erişimi engelli, v1–v9 migration/restore/seed/içerik/tekrar akışları, planner/rollback/analytics/AI regresyonları, link tabanlı yanlış defteri ve ders/konu güvenli CRUD kapsanıyor. Güncel sayı için [Test sonuçları ve CI](#test-sonuçları-ve-ci) bölümüne bakın. |

### v0.7.0 / v6 kapanışı (tarihsel kayıt)

- **Veri doğruluğu:** tekrar kartları gerçek soru seçeneklerini gösterir; doğru/yanlış geri bildirimi renkli ve erişilebilir metinlidir. Tüm `due_at <= now` kayıtları (eski v6 `legacy_review_schedule` dahil) tek kuyruktadır.
- **SRS:** `is_mastered=1` açık hata kapandı demektir; `due_at` sonraki bakım tarihidir. `learned` yalnızca açık hata yoksa işaretlenebilir. Merdiven `[1, 3, 7, 14, 30]` sabittir; doğru cevaplar tek `ReviewSchedulingService` kuralından geçer, yanlış sonrası ilk doğru 14 güne planlanır (eski sabit 30 günlük kısayol kaldırıldı).
- **Yazım bütünlüğü:** quiz cevabı, hata nedeni, SRS ve yanlış defteri güncellemesi `question_error_review_links` üzerinden tek transaction'da yapılır; aynı metinli sorular birbirini etkilemez.
- **CRUD/UI:** onaylı silme, arşivlemede eski durumun korunması, arşivli ders için bağımlı lookup, 7 gerçek DB seçim alanı, okunaklı ComboBox ve seçim kaybı düzeltmesi tamamlandı.
- **Şema (bu kapanış anı):** uygulama o dönemde v6'yı destekliyordu; üretim DB v5'ti. Güncel şema v9'dur; aşağıdaki “Veritabanı altyapısı” bölümüne bakın. Ön koşul grafiği eklenmedi.

### Geliştirme planında / kısmi

| Alan | Durum | Not |
|---|---|---|
| Haftalık takvim planlayıcı | ✅ Uygulandı (v9) | Haftalık gün gruplama, saat/öncelik, planlanan-gerçekleşen süre ve kullanıcı onaylı yeniden planlama. |
| Süreli test çözüm ekranı | 🟡 Planlandı | Soru kaydı ve deneme kaydı var; tam çözüm oturumu yok. |
| Konu notu/kaynak editörü | 🟡 Kısmen | İçerik Merkezi'nde kişisel not ve doğrulanmış kaynak listesi var; eski modüldeki serbest kaynak ekleme editörü planlandı. |
| Deneme ders kırılımı ve grafikler | 🟡 Planlandı | Deneme kayıtları ve temel metrikler var. |
| İsteğe bağlı çevrim içi AI | 🟡 Planlandı | Sağlayıcı soyutlaması, güvenli anahtar saklama ve maliyet kontrolü eklenecek. |
| PDF/görsel önizleme | 🟡 Planlandı | Kütüphane şu an metadata saklıyor. |
| Kurulum paketi / dağıtım | 🟡 Planlandı | MSIX/installer ve sürümleme süreci planlanıyor. |

## İçerik sistemi ve kaynak kataloğu

**Tamamlandı:** Konu merkezli öğrenme akışı; TYT Matematik, İngilizce A1 ve C# Başlangıç rotalarında 15 özgün Türkçe konu; her konuda 3 mini test sorusu ve 2 alıştırma; kişisel not; `Başlanmadı / Çalışılıyor / Tekrar gerekiyor / Öğrenildi` durumları; kaynak açma, video izleme, quiz ve alıştırma ilerlemesinin ayrı kaydı; tekrar geçmişi; kaynak filtreleri ve favoriler.

**Tamamlandı (TYT Matematik dikey dilim):** Mini testte yanlış cevap verildiğinde soru hem tekrar listesine hem yanlış defterine kaydedilir. Öğrenci hata nedenini seçer; uygulama nedene özel çözüm notu üretir. Tekrar listesindeki soru doğru yeniden çözülene kadar konu `Öğrenildi` işaretlenemez. Doğru çözüm tekrar ve yanlış defteri kayıtlarını birlikte kapatır. Aralıklı tekrar merdiveni deterministiktir: 1→3→7→14→30 gün.

**Kısmen:** v6 `legacy_review_schedule` ile eski İngilizce/yanlış defteri kayıtları ortak tekrar kuyruğuna alındı; ancak İngilizce kelime kartları ve yazılım kavramları için tam içerik/SRS eşlemesi henüz tamamlanmadı. İngilizce rotası A1 ile sınırlıdır; A2/B1 ve üzeri, dinleme/konuşma alıştırmaları ve uzun okuma metinleri planlanmadı. C# rotası temel konsol kavramlarını kapsar; HTML/CSS/JS rotası kaynak kataloğunda hazır, içerik olarak eklenmedi. Otomatik kod çalıştırma yoktur.

**Planlandı:** A2+ içerikleri, AYT sayısal konu paketleri, profil bazlı rota önerilerinin içerik ekranlarına bağlanması, yerel açık lisanslı materyal indirme, kaynak doğrulama durumu için yarı otomatik kontrol.

Ayrıntılı kaynak listesi, lisans/atıf notları ve erişim durumları: [`CONTENT_SOURCES.md`](CONTENT_SOURCES.md). Doğrulanamayan kaynaklar ücretsiz olarak etiketlenmez; oturum gerektiren sitelerde oturum atlanmaz.

## Planlanan özellikler

Roadmap'e göre sonraki derinleştirme adımları (Aşama 10 ve sonrası):

- Ön koşul grafiği, arşiv/geri alma bilinmeyen durum politikası, profil kapsamına göre içerik filtreleme/kişiselleştirme ve kullanıcı eşleştirmelerinin ilerleme metriklerine dahil edilmesi (ürün kararı; bkz. `DEVELOPMENT_PLAN.md` §0.2).
- Soru Merkezi'nde süreli/süresiz test çözüm ekranı; soru denemelerinin UI akışından kaydedilmesi.
- Soru görseli/PDF sayfa bağlantısı, deneme ders kırılımı ve net grafikleri.
- İsteğe bağlı çevrim içi AI sağlayıcısı; API anahtarını DPAPI veya Windows Credential Manager ile güvenli saklama.
- Windows kurulum paketi ve sürümleme.
- Ortak SRS motorunun İngilizce ve yazılım rotalarına yayılımı; hata nedeni analizinin tüm konulara açılması.
- İngilizce A2+ ve AYT sayısal içerik paketleri; profil hedefine göre otomatik rota önerisi.
- Açık lisansı doğrulanmış materyallerin yerel kopyası ve kaynak doğrulama aracı.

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
├── CONTENT_SOURCES.md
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
│       ├── 09-settings.png
│       ├── 10-icerik-merkezi.png
│       └── 11-kaynak-katalogu.png
├── src/
│   └── StudyOS.App/
│       ├── App.xaml / App.xaml.cs
│       ├── MainWindow.xaml
│       ├── Converters/
│       ├── Data/                 # DatabaseContext, Schema, Migration, EntityRepository
│       ├── Models/               # Profil, slot, modül ve içerik okuma modelleri
│       ├── Resources/Theme.xaml
│       ├── Services/             # Profil, onboarding, seed, içerik kataloğu/servisleri, yedekleme
│       ├── ViewModels/           # Dashboard, onboarding, modül, içerik merkezi, katalog, analiz, AI, ayarlar
│       └── Views/                # Dashboard, modül, içerik merkezi, kaynak kataloğu, analiz, AI, ayarlar, onboarding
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

Önceki uygulama sürümlerinden alınmış tarihsel ekran görüntüleri (v9 güncel arayüz kanıtı değildir):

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

| İçerik Merkezi | Kaynak Kataloğu |
|---|---|
| ![İçerik Merkezi](docs/images/10-icerik-merkezi.png) | ![Kaynak Kataloğu](docs/images/11-kaynak-katalogu.png) |

| Ayarlar |
|---|
| ![Ayarlar](docs/images/09-settings.png) |

> Görseller gerçek uygulamadan alınmıştır; mockup değildir. Ancak güncel v9 ekran akışını temsil etmez.

## Kurulum gereksinimleri

- **İşletim sistemi:** Windows 11 (WPF Windows masaüstü hedefler).
- **.NET SDK:** 10.0.404 (`global.json` ile sabitli; `rollForward: latestPatch`).
- **Disk:** Yerel SQLite veritabanı için kullanıcı profilinde yazma izni.
- **Önerilen araçlar:** Visual Studio 2022+, VS Code + C# Dev Kit, Git.

## Windows 11 üzerinde çalıştırma

```powershell
git clone https://github.com/SavasYt01/Study-OS.git
cd Study-OS

dotnet restore .\StudyOS.sln
dotnet build .\StudyOS.sln --no-restore
dotnet test .\StudyOS.sln --no-restore
dotnet run --project .\src\StudyOS.App\StudyOS.App.csproj --no-build
```

> Depo özeldir; erişim için repo sahibinin yetkisi gerekir.

## Veritabanı altyapısı

- **Konum:** `%LOCALAPPDATA%\StudyOS\studyos.db`
- **Motor:** SQLite (`Microsoft.Data.Sqlite`)
- **Şema sürümü:** uygulama `DatabaseSchema.CurrentVersion = 13` (v13); üretim DB son salt-okunur kontrolde v5/WAL idi, `integrity_check=ok`, FK ihlali 0, `app_errors=0`. Migration yalnızca gerçek açılışta yedekli uygulanır; bu turda üretime yazılmadı, v10–v13 yalnızca geçici/test DB'lerinde doğrulandı.
- **Test/UI yolu:** varsayılan `%LOCALAPPDATA%\StudyOS\studyos.db`; yalnızca açıkça ayarlanan `STUDYOS_DATABASE_PATH` ortam değişkeni farklı bir DB dosyasına yönlendirir.
- **Migration yaklaşımı:** Eklemeli, yıkıcı olmayan; mevcut tabloda DROP/DELETE/ALTER yok.
- **Güvenlik/sağlamlık:** Migration öncesi `VACUUM INTO` yedeği, transaction, `integrity_check`, `foreign_key_check`, satır sayısı ve kimlik doğrulaması. Dosya değiştirmeden önce WAL checkpoint'i doğrulanır ve uygulama içindeki açık bağlantı sayacı sıfır beklenir. İleri sürümlü DB reddedilir; v1 etiketli ama v2+ tablo içeren dosya veri kaybını önlemek için durdurulur.
- **Geri yükleme:** yedek sürümü/bütünlüğü doğrulanır, mevcut DB koruyucu yedeğe alınır, `File.Replace` atomik değiştirir; sonraki hata olursa mevcut dosyanın kendi sürümüne otomatik geri dönülür ve forensic kopya saklanır.
- **Çalışma modu:** WAL migration sonrası transaction dışında açılır; her bağlantıda `foreign_keys=ON`, `Pooling=false`.

Şema geçmişi (kullanıcı açısından):

| Kod şeması | Kullanıcıya yansıması |
|---|---|
| v1–v3 | İlk ders/görev/kayıt altyapısı, profil, soru/deneme/kelime kartı ve hata kaydı. |
| v4 | Özgün konu içerikleri, kaynak kataloğu, ilerleme ve kişisel notlar. |
| v5 | Mini test yanlışları için aralıklı tekrar ve hata nedeni kayıtları. |
| v6 | Arşiv durumlarının korunması, yanlış defteri-tekrar bağlantısı ve eski tekrar kayıtlarının ortak kuyruğu. |
| v7/v8 | Alıştırma/kaynak ilerlemesi ve kullanıcı kontrollü konu eşleştirme. |
| v9 | Haftalık plan ayrıntıları (`planned_time`, `priority`) ve görev-oturum bağlantıları; mevcut tablolara dokunulmadı. |
| v10 | Yanlış soru detayları (görsel yolları, zorluk, kaynak) ve tekrar geçmişi; ZIP+manifest tam yedek. |
| v11 | İngilizce: kelime detayları (tür/IPA/örnek cümle), düzensiz fiiller (V1/V2/V3), seviyeli okuma metinleri ve soruları. |
| v12 | Yazılım laboratuvarı ilerlemesi ve denemeleri (`lab_progress`, `lab_attempts`). |
| v13 | PDF çalışma alanı: okuma konumu (`pdf_reading_state`), yer imleri ve işaretlemeler (`pdf_annotations`). |
| v14 | Odak ve rutin: alışkanlıklar (`habits`, `habit_completions`) ve uygulama içi hatırlatıcılar (`reminders`). |
| v15 | Akademik koç ve YKS: hedefler (`exam_targets`) ve haftalık hedefler (`weekly_goals`); deneme ders kırılımı (`exam_subject_results`) kullanıma açıldı. |

Tablo adları ve sürüm betikleri kaynak koddadır (`src/StudyOS.App/Data/DatabaseSchema.cs`). Üretim veritabanı bu turda da değişmedi; v10–v13 kodu izole DB'lerde doğrulandı.

## Çevrimdışı çalışma yaklaşımı

- Temel veriler yerelde SQLite'ta tutulur.
- Görev, konu, soru, yanlış, deneme, kelime kartı, kütüphane ve özgün içerik akışları ağ bağlantısı gerektirmez.
- Ders metinleri, alıştırmalar ve mini testler yerel veritabanındadır; dış kaynak bağlantıları yalnızca kullanıcı açtığında tarayıcıda çalışır.
- Genel Bakış görev/ilerleme kartları gerçek SQLite kayıtlarından gelir; veri yoksa boş durum gösterilir, uydurma yüzde üretilmez.
- Kullanıcıya ait DB dosyaları `.gitignore` ile repoya alınmaz.

## Yapay zekâ entegrasyonunun planı

**Şu an:** Çevrimdışı, kural tabanlı “AI Öğretmen”. Yerel verileri okur, kısa öneri üretir ve etkileşimi yerel olarak kaydeder. API anahtarı veya ağ isteği yoktur.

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

Son gerçek yerel doğrulama (2026-12-07; Faz 1–6):

```text
dotnet build StudyOS.sln --no-restore --configuration Release
→ Oluşturma başarılı oldu. 0 Uyarı, 0 Hata.

dotnet test StudyOS.sln --no-build --no-restore --configuration Release
→ Başarılı!  - Başarısız: 0, Başarılı: 360, Atlanan: 0, Toplam: 360 - StudyOS.Tests.dll (net10.0-windows10.0.19041.0)
→ Faz 1–6 kapsamı: 10 adımlı öğrenme oturumu, beş durumlu türetilmiş ustalık,
   yanlış soru sistemi + görsel ekler + ZIP/manifest yedekleme,
   İngilizce 8 çalışma modu + düzensiz fiiller + okuma alanı,
   yazılım laboratuvarı (7 veri yapısı + 7 algoritma, adım adım animasyon),
   PDF çalışma alanı (Windows.Data.Pdf render, işaretleme, yer imi,
   yanlış defterine sayfa/kırpılmış alan aktarımı),
   Faz 6: alışkanlıklar (esnek seri, haftalık ızgara, görev bağlantılı
   tamamlama), uygulama içi hatırlatıcılar (erteleme, öncelik, 5 tekrar
   türü) ve gerçek çalışma verisinden türetilen odak odası (seviye 1–5),
   Faz 7: Gelişim Analizi içinde Akademik Koç / YKS / Materyal sekmeleri
   (deterministik koç önerileri, exam_targets hedefleri + geri sayım,
   deneme ders kırılımı, net trendi, haftalık hedefler, TXT/MD materyalden
   özet + kart + mini test üretimi — tüm AI çıktıları "AI önerisi" etiketli).
→ Faz 5–7: PdfWorkspaceTests 9 test (idempotent kayıt, eksik dosya bayrağı,
   okuma durumu clamp, yer imi toggle, annotation undo/redo, yanlış defter
   aktarımı, geçersiz yol reddi, gerçek minimal PDF render'ı, kırpma),
   v13/v15 migration testleri, koç kural + YKS analitik + materyal üretim
   testleri ve WPF XAML yükleme testleri dahil.
→ Açık yanlış varken "Öğrenildi" engeli ve mevcut regresyon testlerinin tamamı korunuyor.

Üretim veritabanı
→ Bu turda açılmadı ve yazılmadı; şema v14 olarak değişmedi.

İzole WPF kontrolü (STUDYOS_DATABASE_PATH=%TEMP%\opencode\studyos_ui_faz1\ui.db):
→ Onboarding "Daha sonra" ile atlandı; İçerik Merkezi açıldı.
→ 1000 DIP (1250 px), 1366×768 ve 1920×1080: oturum başlığı, 10 adım etiketi ve konu listesi görünür.
→ Mini test adımında Kolay/Orta/Zor etiketleri görünür; yanlış seçim sonrası seçenek düzeyinde
   "Doğru cevap" açıklaması görünür.
→ Kanıt: %TEMP%\opencode\studyos_ui_faz1\*.png ve ui_check_summary.txt (repo dışı).
```

Önceki gerçek yerel doğrulama (2026-11-30; P0 + P1 + P2 düzeltmeleri): Release build 0 uyarı / 0 hata; **206/206** test; 16 menülük izole WPF smoke (`stdout`/`stderr` 0 bayt); kurulum banner'ı yalnızca Genel Bakış'ta göründü. Ayrıntılar `CHANGELOG.md` içindeki P1 + P2 kaydında.

Tarihsel UI doğrulaması (v6, 2026-11-24): 14 menüye navigasyon, içerik merkezi ve kaynak kataloğu ekranları, ListBox satırı görünürlüğü ve seçimi, TextBox'a Türkçe karakter yazma, standart Windows küçültme/büyütme/kapatma stilleri, `WS_THICKFRAME`, sistem menüsü, 1366×768 ve 1920×1080 pencere boyutları; `stderr` boş. İzole DB ile gerçek WPF tıklamalarında yanlış cevap → hata nedeni → tekrar listesi → doğru yeniden çözüm akışı tamamlandı. v6 doğrulamasında onaylı ders arşivleme, arşivli dersin bağımlı lookup'da korunması, konu arşiv/geri alma ve gerçek seçenekli tekrar listesi de tıklandı; izole DB `schema_version=6`, 38 tablo, `integrity_check=ok`, `foreign_key_check=[]`, `app_errors=0`, `stderr`/`stdout` boş. Ekran görüntüleri: `docs/images/10-icerik-merkezi.png`, `docs/images/11-kaynak-katalogu.png`, `docs/images/12-icerik-merkezi-v5.png`, `docs/images/13-tekrar-listesi-v5.png`, `docs/images/14-tekrar-cozuldu-v5.png`, `docs/images/16-ders-yonetimi.png`, `docs/images/17-konu-secimi.png`, `docs/images/18-v6-baslangic.png`, `docs/images/19-v6-derslerim.png`, `docs/images/20-v6-konu-secimi.png` ve `docs/images/21-v6-tekrar-secenekleri.png`.

CI: `.github/workflows/dotnet-windows.yml` Windows runner üzerinde restore/build/test çalıştırır. **Son push edilen kod (`0dea43c`):** [#46382720060](https://github.com/SavasYt01/Study-OS/actions/runs/46382720060) başarılı; job `build-test` içinde Restore/Build/Test adımlarının tamamı yeşil, çıktı `Passed! - Failed: 0, Passed: 206, Skipped: 0, Total: 206`. Faz 1 yerel değişiklikleri henüz push edilmediği için bu sayı onları kapsamaz. `global.json` SDK `10.0.404` / `latestPatch` istediği için workflow `dotnet-version` değeri de `10.0.404` olarak sabitlendi ve `dotnet --info` adımı eklendi. **Tarihsel** çalışmalar: başarılı [#45150829123](https://github.com/SavasYt01/Study-OS/actions/runs/45150829123) / [#45151259758](https://github.com/SavasYt01/Study-OS/actions/runs/45151259758), başarısız [#45623608888](https://github.com/SavasYt01/Study-OS/actions/runs/45623608888) (`0aaeaa5`). CI durumuyla ilgili tek kaynak bu paragraftır; yol haritasındaki “✅” işaretleri yalnızca ilgili kodun tamamlandığını gösterir.

## Geliştirme yol haritası

Detaylı yol haritası: [`ROADMAP.md`](ROADMAP.md)

| Aşama | Durum | Özet |
|---|---|---|
| 1. Temel kabuk | ✅ Tamamlandı | WPF kabuğu, navigasyon, tema, ilk SQLite şeması. |
| 2. İlk kurulum ve profil | ✅ Tamamlandı | Sihirbaz, profil/slotlar, v2 migration, erteleme akışı. |
| 3. Ders ve konu motoru | ✅ Ana akış tamam | Konu CRUD, ustalık, seed, not/kaynak tabloları. |
| 4. Planlama motoru | ✅ Tamamlandı (v9) | Görev CRUD, haftalık görünüm, saat/öncelik, planlanan/gerçekleşen süre, onaylı yeniden planlama. |
| 5. Soru, yanlış, tekrar | ✅ Ana akış tamam | Soru/deneme kayıtları, aralıklı tekrar. |
| 6. Denemeler ve analiz | ✅ Ana akış tamam | Net hesabı, metrikler; grafikler sonraya. |
| 7. AI Öğretmen | ✅ Çevrimdışı tamam | Yerel kural tabanlı; uzak sağlayıcı sonraya. |
| 8. İngilizce, yazılım, kütüphane | ✅ Ana akış tamam | Kartlar, rota, metadata kütüphanesi. |
| 9. Test, yedekleme, dağıtım | ✅ Test+yedekleme tamam | Güncel 342 test; ZIP+manifest tam yedek ve doğrulanmış geri yükleme var; installer sonraya. |
| 10. Derinleştirme | 🟡 Kısmen | Takvim/öncelik/onaylı planlama tamam; süreli test, grafikler, uzak AI ve paketleme açık. |
| 10.5 UI profesyonelleştirme | ✅ Tamamlandı | Merkezi tema, ListBox/TextBox görünürlüğü, pencere kontrolleri ve responsive düzen. Canlı CI durumu için [Test sonuçları ve CI](#test-sonuçları-ve-ci) bölümüne bakın. |
| 11. Eğitim içerik sistemi | ✅ Tamamlandı | v4 şema, 15 özgün konu, kaynak kataloğu, filtreler, ilerleme/tekrar; o dönemde 41 test. |
| 12. TYT Matematik öğrenme döngüsü | ✅ Tamamlandı (dikey dilim) | v5 SRS/hata nedeni şeması, yanlış kaydı ve doğru tekrarla ustalık. |
| 13. Ders ve konu sistemi (Birleşik plan Aşama 1) | ✅ Tamamlandı | Bağımsız ders yönetimi, gerçek `subject_id` seçimi, yumuşak arşivleme, bağımlılık korumalı konu silme; Aşama 1 anında 55 test. |
| 14. v6 veri doğruluğu (§6 A / P1-7) | ✅ Tamamlandı (tarihsel) | Gerçek tekrar seçenekleri, tek SRS kuyruğu, link tabanlı yanlış defteri, transaction'lı yazım, onaylı/arşivli CRUD; o dönemde 68 test, güncel 342 test. |

## Sürüm geçmişi

Detaylı değişiklikler: [`CHANGELOG.md`](CHANGELOG.md)

| Sürüm | Tarih | Özet |
|---|---:|---|
| 0.7.0 | 2026-11-24 | v6 eklemeli şema, gerçek tekrar seçenekleri, link tabanlı yanlış defteri, transaction'lı quiz, onaylı/arşivli CRUD, 68 test. |
| 0.7.0 (bakım turu) | 2026-11-25 | Aynı sürüm numarasıyla v8 şeması, güvenli migration/restore, tek SRS kuralı, koruyucu seed ve gerçek Dashboard; 158 test. `8a28e40` ile push edildi. |
| 0.7.0 (planlama turu) | 2026-11-25 | Aynı sürüm numarasıyla v9 eklemeli yan tablolar, haftalık planlama, süre karşılaştırması, onaylı yeniden planlama, metrik bazlı analiz ve 172 test; üretim DB v5’te kaldı; `e314064` ile push edildi. |
| 0.6.0 | 2026-11-24 | Ders yönetimi ve gerçek ders seçimi; yumuşak arşivleme, güvenli konu silme, 55 test. |
| 0.5.0 | 2026-11-23 | v5 eklemeli tekrar şeması, TYT Matematik yanlış/hata nedeni/SRS döngüsü, izole UI test yolu, 50 test. |
| 0.4.0 | 2026-11-23 | v4 içerik şeması, konu merkezli öğrenme, kaynak kataloğu ve filtreleri, ilerleme/tekrar, o dönemde 41 test. |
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
