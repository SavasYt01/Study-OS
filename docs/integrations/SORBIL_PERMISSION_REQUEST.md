# Sorbil — İzin Talebi ve Teknik Kapsam (Taslak)

- **Durum:** `NotRequested` — bu belge gönderilmemiştir.
- **Amaç:** Sorbil'deki kişisel eğitim ilerlemesini, yazılı izin ve resmî/izinli yöntem doğrulanmadan önce hiçbir canlı veri okumadan planlamak.
- **Kısıt:** Sorbil kullanıcı adı, parola, çerez, oturum tokenı, ödeme bilgisi, video/soru içeriği veya ders metni istenmez ve saklanmaz.

## Sorbil Destek Ekibi'ne gönderilecek metin

Merhaba Sorbil Destek Ekibi,

Kendi geliştirdiğim Windows uygulaması Study OS'a, Sorbil'deki kişisel eğitim ilerlememi takip edebilmem için bir entegrasyon eklemek istiyorum.

Bu kapsamda Brave tarayıcısıyla uyumlu, yalnızca kendi hesabımda ve kişisel kullanımım için çalışacak bir tarayıcı uzantısı geliştirmeyi düşünüyorum.

Amacım Sorbil'deki eğitim içeriklerini kopyalamak veya yeniden dağıtmak değil. Yalnızca kendi eğitim takibim için şu metadata bilgilerini Study OS'a aktarabilmek:

- Eğitim ve kurs başlığı
- Ders veya video başlığı
- Video süresi
- İzlenen süre ve ilerleme yüzdesi
- Dersin devam ediyor veya tamamlandı bilgisi
- Son etkinlik tarihi

Uzantının kullanıcı tarafından başlatılan, izin kapsamıyla sınırlı bir aktarım yapmasını planlıyorum. Verileri kendi bilgisayarımdaki Study OS veritabanında tutmak istiyorum.

Aşağıdaki konularda bilgi ve yazılı onay rica ediyorum:

1. Sorbil'in kullanıma açık resmî bir API'si veya ilerleme dışa aktarma sistemi var mı?
2. Kişisel kullanım amacıyla Brave uzantısının yalnızca yukarıda belirttiğim eğitim metadata'sını okumasına izin veriliyor mu?
3. Video ilerlemesi ve ders tamamlanma bilgisinin uzantı aracılığıyla alınmasına izin veriliyor mu?
4. Aktarımın yalnızca benim bilgisayarımda, yerel bir Study OS uygulamasına yapılması uygun mudur?
5. Böyle bir entegrasyon için uymam gereken teknik, güvenlik veya kullanım şartları nelerdir?

Soru bankası, sınav soruları, cevap anahtarları, video dosyaları, video kayıtları veya ders anlatım metinlerini kopyalama ya da dağıtma amacım bulunmamaktadır. Hesap parolası, çerez veya oturum tokenı saklamak da istemiyorum.

İzin ve teknik kapsam netleşmeden canlı sistem üzerinde veri okuma veya otomatik aktarım geliştirmeyi etkinleştirmeyeceğim.

Değerlendirmeniz ve yönlendirmeniz için teşekkür ederim.

Saygılarımla

## İzin sonrası teknik şartname (yalnızca onay gelirse)

- **Veri akışı:** Brave → Companion → Windows Native Messaging → Study OS → `ExternalLearningService`.
- **İzin verilen metadata:** kurs/ders/video başlığı, izinli kararlı ders kimliği, resmî URL, süre, izlenen süre, ilerleme yüzdesi, tamamlanma durumu, son etkinlik zamanı.
- **Yasaklı veri:** soru bankası, cevap anahtarı, video/ders içeriği, cookie/token/parola, diğer sekmeler, telemetri.
- **Veri kaynağı etiketi:** `authorized_browser_extension` yalnızca yazılı izin ve kapsam belgesiyle üretilebilir; resmî API verisi gibi gösterilmez.
- **Güvenlik:** Yalnızca resmî Sorbil alan adı, en az tarayıcı yetkisi, JSON şeması/boyut doğrulaması, kullanıcı tarafından başlatılan tek seferlik aktarım, iptal edilebilirlik.
- **Öğrenme ayrımı:** Harici kurs ilerlemesi, Study OS yerel mastery'sini otomatik tamamlamaz; kullanıcı onaylı eşleştirme olmadan konu eşleştirilmez.
