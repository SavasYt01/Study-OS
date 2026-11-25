# Study OS – kodlama ajanı için devam talimatı

Bu klasör, kişisel eğitim platformu **Study OS** projesinin çalışan kaynak kodudur. Önce `README.md`, `ROADMAP.md`, `CHANGELOG.md`, `YAPTIKLARIM.md`, `PROJECT_AUDIT.md` ve `DEVELOPMENT_PLAN.md` dosyalarını oku. Mevcut kodu incelemeden yeni mimari kurma veya çalışan kabuğu baştan yazma. Kullanıcı onayı olmadan commit/push yapma.

## Değişmez ürün kararları

- Hedef: Windows 11 masaüstü uygulaması.
- Teknoloji: C# + WPF, `net10.0-windows`, MVVM; SDK `global.json` ile `10.0.404`.
- Veri: yerel SQLite; temel özellikler internetsiz çalışmalı.
- AI: hibrit. Şu an yalnızca çevrimdışı kural tabanlı öğretmen var; çevrim içi sağlayıcı açıkça etkinleştirilecek.
- Kapsam: TYT + AYT + okul dersleri + İngilizce + yazılım öğrenimi; beş alan bağımsız ve aynı anda aktif olabilir.
- Görünüm: premium koyu, sade, düşük görsel gürültü; neon, aşırı animasyon ve ağır efekt kullanma.
- Eğitim platformlarının arayüzünü, markasını veya telifli ders/soru içeriklerini kopyalama.
- Genel Bakış gerçek veriden beslenir; veri yoksa boş durum gösterilir, uydurma yüzde/demo rozeti kullanılmaz.

## Tamamlananlar (Aşama 1–9, 10.5 UI, 11 içerik sistemi ve 12 TYT döngüsü)

- Aşama 1 gerçek SDK ile derlendi, çalıştırıldı ve doğrulandı.
- Aşama 2: v2 migration, profil/slot tabloları, beş kapsam, altı adımlı sihirbaz, erteleme akışı.
- Aşama 3–9: v3 migration, modül CRUD'ları, net hesabı, aralıklı tekrar, metrikler, çevrimdışı AI, manuel yedekleme, hata kaydı.
- Aşama 10.5: merkezi tema, okunabilir ListBox/TextBox, standart Windows pencere çerçevesi, daraltılabilir menü, 1366×768/1920×1080 doğrulaması, Windows CI.
- Aşama 11: v4 şema, 15 özgün konu, İçerik Merkezi, Kaynak Kataloğu, idempotent seed, ilerleme/tekrar ve kaynak filtreleri.
- Aşama 12: v5 eklemeli şema, deterministik SRS, TYT Matematik mini test → hata nedeni → tekrar → doğru çözüm → ustalık döngüsü; `Öğrenildi` kilidi.
- `StudyOS.Tests`: güncel sayı ve sonuç `README.md` / `DEVELOPMENT_PLAN.md` içindeki son doğrulama kaydındadır; testler yalnızca geçici veritabanı kullanır. Gerçek WPF UI testleri `STUDYOS_DATABASE_PATH` ile izole DB kullanmalı; varsayılan üretim yolu değiştirilmez.
- Üretim veritabanı son salt-okunur kontrolde **v5/WAL**, SHA256 `b41b02e69e03208473f6b8926df0205a262b645fc157d2c392e525fbbc336226`; bu oturumda yazılmadı. Kod şeması **v8**, izole smoke DB v8/WAL.
- v0.7.0 / v6 kaydı tarihsel; güncel çalışma ağacında v8 eşleştirme, tek SRS kuralı, güvenli restore, seed kimlik koruması ve gerçek Dashboard var. Commit/push yapılmadı.
- Aşama 0 yeniden doğrulaması: sürüm tek kaynağa (`AppVersionInfo`) bağlandı; boş izole DB ile gerçek 6 adımlı onboarding tamamlandı; `RESEARCH_VALIDATION.md` lisans/idAA açısından yeniden doğrulandı; `DEVELOPMENT_PLAN.md` oluşturuldu.

Her değişiklikten sonra gerçek komutları çalıştır:

```powershell
dotnet build .\StudyOS.sln --no-restore
dotnet test .\StudyOS.sln --no-restore
```

## Sonraki görev: Birleşik plan Aşama 2 — gerçek çalışma paneli

Ayrıntılı sıralama `DEVELOPMENT_PLAN.md` içinde. Aşama 1 (ders/konu CRUD) ve §6 A veri doğruluğu tamamlandı; çalışan CRUD ve migration altyapısını bozma:

- Genel Bakış gerçek görev/tekrar/hedef verisini okuyor; haftalık takvim, öncelik ve süre takibi hâlâ ayrı geliştirme alanı.
- Otomatik yeniden planlama yalnızca öneri üretecek; kullanıcı onayı olmadan uygulanmayacak.
- `topic_prerequisites` / ön koşul grafiği eklenmedi; ayrı ürün kararı bekliyor.
- Katalog dışı kaynak bağlantıları kullanıcı verisi sayılır; otomatik silme yerine uyarı raporlanır.
- Değişiklikten sonra `dotnet clean` → `dotnet build --no-restore --configuration Release` → `dotnet test --no-restore --configuration Release` sırayla çalıştır.
- Gerçek WPF duman testlerinde `STUDYOS_DATABASE_PATH` ile izole DB kullan; üretim veritabanına erişme.
- Commit/push yalnızca kullanıcı açıkça onayladığında.

## Mimari kalite kuralları

- XAML code-behind içine iş mantığı yazma.
- ViewModel doğrudan SQLite sorgusu çalıştırmasın; `EntityRepository`/repository/service katmanı kullan.
- SQL parametreli olsun; tablo/sütun adları yalnızca kod sabitlerinden gelsin.
- Async veritabanı işlemleri kullan; UI thread'ini bloklama (`GetAwaiter().GetResult()` kullanma).
- Şemayı sürümle; mevcut kullanıcı verisini silen veya sıfırlayan migration yazma. Migration öncesi yedek al, transaction kullan, WAL'ı transaction dışında aç.
- Paylaşılan StaticResource'ları `App.xaml` içinde tanımla; UserControl'ler ana pencere kaynağına güvenmesin.
- Ağ isteği başarısızsa temel uygulama kullanılabilir kalmalı.
- Gerçek test sonucu alınmadan “başarılı” veya “çalışıyor” iddiası yazma; sonuçları `CHANGELOG.md` içine kaydet.
