# Study OS – kodlama ajanı için devam talimatı

Bu klasör, kişisel eğitim platformu **Study OS** projesinin çalışan kaynak kodudur. Önce `README.md`, `ROADMAP.md`, `CHANGELOG.md` ve `YAPTIKLARIM.md` dosyalarını oku. Mevcut kodu incelemeden yeni mimari kurma veya çalışan kabuğu baştan yazma.

## Değişmez ürün kararları

- Hedef: Windows 11 masaüstü uygulaması.
- Teknoloji: C# + WPF, `net10.0-windows`, MVVM; SDK `global.json` ile `10.0.404`.
- Veri: yerel SQLite; temel özellikler internetsiz çalışmalı.
- AI: hibrit. Şu an yalnızca çevrimdışı kural tabanlı öğretmen var; çevrim içi sağlayıcı açıkça etkinleştirilecek.
- Kapsam: TYT + AYT + okul dersleri + İngilizce + yazılım öğrenimi; beş alan bağımsız ve aynı anda aktif olabilir.
- Görünüm: premium koyu, sade, düşük görsel gürültü; neon, aşırı animasyon ve ağır efekt kullanma.
- Eğitim platformlarının arayüzünü, markasını veya telifli ders/soru içeriklerini kopyalama.
- Dashboard örnek verisi demo olarak kalmalı; gerçek kişisel plan verisi olmadan “gerçek” gibi gösterilmemeli.

## Tamamlananlar (Aşama 1–9, 10.5 UI, 11 içerik sistemi ve 12 TYT döngüsü)

- Aşama 1 gerçek SDK ile derlendi, çalıştırıldı ve doğrulandı.
- Aşama 2: v2 migration, profil/slot tabloları, beş kapsam, altı adımlı sihirbaz, erteleme akışı.
- Aşama 3–9: v3 migration, modül CRUD'ları, net hesabı, aralıklı tekrar, metrikler, çevrimdışı AI, manuel yedekleme, hata kaydı.
- Aşama 10.5: merkezi tema, okunabilir ListBox/TextBox, standart Windows pencere çerçevesi, daraltılabilir menü, 1366×768/1920×1080 doğrulaması, Windows CI.
- Aşama 11: v4 şema, 15 özgün konu, İçerik Merkezi, Kaynak Kataloğu, idempotent seed, ilerleme/tekrar ve kaynak filtreleri.
- Aşama 12: v5 eklemeli şema, deterministik SRS, TYT Matematik mini test → hata nedeni → tekrar → doğru çözüm → ustalık döngüsü; `Öğrenildi` kilidi.
- `StudyOS.Tests`: **50 test** geçiyor; testler yalnızca geçici veritabanı kullanır. Gerçek WPF UI testleri `STUDYOS_DATABASE_PATH` ile izole DB kullanmalı; varsayılan üretim yolu değiştirilmez.
- Üretim veritabanı v5/WAL, `integrity_check=ok`, 35 tablo; profil yok, deferred kaydı yok, ilk kuruluma hazır; içerik seed'i ve smoke sonrası temizlik doğrulandı.

Her değişiklikten sonra gerçek komutları çalıştır:

```powershell
dotnet build .\StudyOS.sln --no-restore
dotnet test .\StudyOS.sln --no-restore
```

## Sonraki görev: Aşama 10 – Derinleştirme ve dağıtım + v5 yayılımı

Yalnızca bu kapsamı geliştir; çalışan CRUD ve migration altyapısını bozma:

- Çalışma Planım'da haftalık takvim görünümü, öncelik ve otomatik yeniden planlama.
- Soru Merkezi'nde süreli/süresiz test çözüm ekranı; `question_attempts` kaydını UI'dan üret.
- Soru görseli/PDF sayfa bağlantısı ve deneme ders kırılımı (`exam_subject_results`) ekranı; net grafikleri.
- İsteğe bağlı çevrim içi AI sağlayıcısı; API anahtarını DPAPI veya Windows Credential Manager ile sakla, düz metin yazma.
- Ayarlar'a veritabanı geri yükleme; Windows kurulum paketi ve sürümleme.
- v5 ortak SRS motorunu İngilizce kelime kartlarına ve yazılım kavramlarına bağla; hata nedeni analizini diğer rotalara yay; ön koşul grafiği, C# mini projeler, kaynak genişletmesi ve deneme konu grafiklerini ekle.
- Yeni davranışlar için geçici veritabanı kullanan testler ekle; üretim veritabanına erişme. Gerçek WPF duman testlerinde `STUDYOS_DATABASE_PATH` kullan.

## Mimari kalite kuralları

- XAML code-behind içine iş mantığı yazma.
- ViewModel doğrudan SQLite sorgusu çalıştırmasın; `EntityRepository`/repository/service katmanı kullan.
- SQL parametreli olsun; tablo/sütun adları yalnızca kod sabitlerinden gelsin.
- Async veritabanı işlemleri kullan; UI thread'ini bloklama (`GetAwaiter().GetResult()` kullanma).
- Şemayı sürümle; mevcut kullanıcı verisini silen veya sıfırlayan migration yazma. Migration öncesi yedek al, transaction kullan, WAL'ı transaction dışında aç.
- Paylaşılan StaticResource'ları `App.xaml` içinde tanımla; UserControl'ler ana pencere kaynağına güvenmesin.
- Ağ isteği başarısızsa temel uygulama kullanılabilir kalmalı.
- Gerçek test sonucu alınmadan “başarılı” veya “çalışıyor” iddiası yazma; sonuçları `CHANGELOG.md` içine kaydet.
