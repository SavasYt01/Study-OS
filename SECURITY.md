# Güvenlik politikası

> **Durum (2026-11-25):** uygulama sürümü `0.7.0`, kod şeması **v9**, üretim veritabanı salt-okunur kontrolde hâlâ **v5**. Bu belge kaynak kodda doğrulanabilen sınırları anlatır; şifreleme, parola koruması, bulut yedeği ve uzak AI hizmeti yoktur.

## Desteklenen sürümler

Tek sürüm kaynağı `src/StudyOS.App/StudyOS.App.csproj` içindeki `<Version>` değeridir (`0.7.0`); `AppVersionInfo`, Ayarlar ekranı ve pencere alt bilgisi assembly'den aynı değeri okur. Aktif geliştirme güncel sürüm üzerinde yapılır. Daha eski sürümler için biçimsel bir LTS veya destek süresi taahhüdü tanımlanmamıştır; güvenlik düzeltmeleri `main` dalında değerlendirilir.

Şema sürümü (`DatabaseSchema.CurrentVersion = 9`) uygulama sürümünden ayrı bir kavramdır. v9 `study_task_plan_details` ve `study_session_task_links` yan tablolarını ekler; mevcut görev/oturum tablolarına yıkıcı işlem yapmaz. Üretim veritabanı v5 olabilir; migration yalnızca gerçek uygulama açılışında, yedek doğrulamasıyla birlikte uygulanır. Yeniden planlama önerisi veri yazmadan okunur; yalnızca kullanıcı onayıyla değişiklik yapılır. Onaylanan ertelenmiş görev aynı transaction'da `planned` yapılır; dosya değiştirmeleri `DatabaseFileGate.EnterExclusiveAsync` özel kilidi altında yürür, kilit süresince yeni bağlantı giremez.

## Güvenlik açığı bildirme

Bulguyu herkese açık bir issue olarak paylaşma. Depoda GitHub Security Advisories üzerinden özel raporlama kullanılabiliyorsa **Report a vulnerability** akışını kullan; değilse repo sahibine GitHub üzerinden özel mesaj/özel bildirim kanalıyla ulaş. Depoda tanımlı bir e-posta adresi veya ayrı güvenlik posta kutusu yoktur; uydurma bir adres kullanma.

Rapor şunları içersin: etkilenen sürüm ve işletim sistemi, yeniden üretme adımları, olası etki ve varsa düzeltme önerisi. Gerçek kullanıcı verisi, veritabanı dosyası veya yedek içeriği paylaşma; bunun yerine minimal bir örnek kullan.

## Yerel veri nerede saklanır

- Veritabanı: `%LOCALAPPDATA%\StudyOS\studyos.db` (WAL kullanıldığında yanında `-wal` / `-shm` dosyaları oluşur).
- Yedekler: `%LOCALAPPDATA%\StudyOS\backups\` altında `VACUUM INTO` ile oluşturulan `.db` dosyaları.
- İçerik: öğrenci profili, okul/uygunluk saatleri, konu notları, yanlış defteri, ilerleme kayıtları, kütüphane öğesi olarak saklanan yerel dosya yolu/URL metadata'sı ve `app_errors` kayıtları bu yerel dosyadadır.
- Testler yalnızca benzersiz geçici klasörlerde çalışır; `STUDYOS_DATABASE_PATH` açıkça verilmediğinde varsayılan üretim yolu kullanılır. Testler üretim veritabanını bilinçli olarak reddeder.
- `.gitignore` veritabanı, WAL/yedek dosyaları, `.env*`, `secrets.json`, token ve sertifika dosyalarını depoya almaz.

## Uygulama içi ağ isteği ile tarayıcı erişimi

Uygulama kaynak kodunda `HttpClient`, `WebClient`, `WebRequest`, `Socket` veya telemetri istemcisi yoktur; API anahtarı saklanmaz. Dış kaynak bağlantıları yalnızca mutlak `http`/`https` adresleri kabul edilip `Process.Start(... UseShellExecute = true)` ile **varsayılan tarayıcıda** açılır; `file:`, `javascript:` ve yerel komut çalıştırma kabul edilmez.

Tarayıcının internete erişmesi ile uygulamanın çevrimdışı çalışması ayrı şeylerdir: görevler, konular, sorular, yanlış defteri, özgün içerik, notlar ve analizler ağ olmadan kullanılabilir. Bağlantıyı açmak kaynağın izlendiği veya konunun öğrenildiği anlamına gelmez.

## SQL, dosya ve URL doğrulamasının kapsamı

- Kullanıcı tarafından girilen değerler parametreli SQL ile yazılır; SQL içinde enterpolasyon yalnızca kodda tanımlı tablo/sütun adları ve kaçış yapılmış yedek dosya yolu için kullanılır.
- Dış kaynak URL'leri şema (`http`/`https`) ve mutlak adres kontrolünden geçer.
- Kütüphanede saklanan yerel dosya yolları metadata olarak tutulur; dosya içeriği açılmaz, çalıştırılmaz veya sandbox içinde işlenmez. Kullanıcının seçtiği yedek dosyası ve yerel yollar işletim sistemi izinleriyle sınırlıdır; uygulama ek bir erişim denetimi katmanı eklemez.

## Yedekleme ve geri yüklemenin sınırları

- Manuel yedek `VACUUM INTO` ile alınır; yedek dosyasının varlığı, boyutu, şema sürümü ve SQLite bütünlük kontrolü doğrulanır.
- Geri yüklemede seçilen yedeğin sürümü ve bütünlüğü kontrol edilir; hedef dosya varsa kendi şema sürümüyle koruyucu yedek alınır, değiştirme özel dosya kilidi altında yapılır ve sonraki bir hata durumunda geri dönüş denenir. Başarısız girişimler için forensic kopya saklanır.
- Sınırlar: hedef dosya hiç yoksa koruyucu yedek oluşmaz; yedek ile kaynak arasında bayt bayt eşitlik kanıtı yapılmaz; yedekler şifrelenmez ve parola ile korunmaz. Yedeğin kendisi de aynı cihazdaki yerel diskte olduğu için cihaz kaybına karşı ayrıca kopya gerekir.

## Kullanıcı için gerçekçi öneriler

- Uygulamayı kapattıktan sonra veritabanını ve yedek klasörünü düzenli olarak başka bir diske veya harici ortama kopyala.
- Windows hesabını güçlü parola ve mümkünse disk şifrelemesi (BitLocker) ile koru; ortak kullanılan bir profilde çalışma.
- Veritabanını, yedekleri veya ekran görüntülerini herkese açık repoya/sohbete yükleme; kişisel notlar ve profil bilgileri bunların içinde olabilir.
- Geri yüklemeyi önce izole bir kopya üzerinde dene; migration öncesi uygulamanın oluşturduğu yedeği silme.

## Henüz yapılmayanlar

Veritabanı/yedek şifrelemesi, parola koruması, bulut yedeği, uzak AI sağlayıcısı ve API anahtarı saklama, otomatik güvenlik taraması ve kimlikli canlı CI doğrulaması bu sürümde yoktur. CI workflow'u kaynakta restore/build/test adımlarını tanımlar; SDK sabitlenmesinden sonra kimlikli bir çalışma doğrulanmadığı için güncel CI sonucu “başarılı” sayılmaz.
