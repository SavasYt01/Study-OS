# Study OS – içerik ve kaynak kataloğu

Bu dosya, Study OS içindeki özgün ders içeriklerinin ve dış kaynak bağlantılarının şeffaf kaydıdır. Son doğrulama tarihi: **2026-11-23**.

## İlkeler

- **Konu merkezli öğrenme:** Kullanıcı kaynağa değil konuya girer. Konu ekranı özet, hedefler, ön koşul, anlatım, örnek, kural, yaygın hata, alıştırma, mini test, kişisel not ve ilgili kaynakları tek yerde gösterir.
- **Özgün içerik önceliği:** Anlatım metinleri Study OS için Türkçe olarak yazılmıştır. Dış sitelerden metin, görsel, logo, video veya PDF kopyalanmaz.
- **Doğrulanmayanı ücretsiz demeyiz:** Erişimi bu ortamda teyit edilemeyen kaynaklar `Unknown` / “Doğrulanmadı” olarak gösterilir.
- **Oturum atlanmaz:** Giriş/DRM kısıtı olan sitelerde oturum açma veya kısıt bypass'ı yapılmaz; yalnızca resmî giriş sayfası açılır.
- **Yalnızca dış bağlantı:** Tüm kaynaklar `ExternalLink` modundadır. Uygulama içine lisansı açıkça onaylanmamış içerik kopyalanmaz.
- **Güvenli açma:** Uygulama yalnızca `http`/`https` adreslerini `Process.Start(UseShellExecute = true)` ile varsayılan tarayıcıda açar. `file:`, `javascript:` veya yerel komut çalıştırma kabul edilmez.
- **Geri bildirim:** Bir bağlantı artık çalışmıyorsa veya erişim durumu değiştiyse kaynak kataloğundaki `verification_status`, `access_type`, `last_verified_at` ve `notes` alanları güncellenmelidir.

## Uygulama içi açılış yolu

1. **İçerik Merkezi** → rota → konu → “İlgili ücretsiz / doğrulanmış kaynaklar” → **Tarayıcıda aç**.
2. **Kaynak Kataloğu** → arama/filtre → **Tarayıcıda aç**.

Açma işlemi `resource_progress.open_count` ve `last_opened_at` alanlarına yazılır. Bağlantıyı açmak video izleme, alıştırma çözme veya konuyu öğrenme anlamına gelmez; bu durumlar ayrı eylemlerle kaydedilir.

## Dış kaynaklar

| # | Kaynak | Konu / alan | Erişim | Oturum | Dil / seviye | Tür | Lisans ve atıf | Doğrulama | Uygulamada |
|---:|---|---|---|---|---|---|---|---|---|
| 1 | [MEBİ – Bireysel Öğrenme Platformu](https://mebi.eba.gov.tr/) | Genel / TYT–AYT | `FreeWithAccount` | Evet; EBA/e-Devlet/MEBBİS olabilir | tr | Lesson | Resmî kamu platformu; MEBİ | Açılış sayfası doğrulandı, içerik erişimi oturum gerektirebilir (2026-11-23) | Dış bağlantı |
| 2 | [OGM Materyal](https://ogmmateryal.eba.gov.tr/) | Genel / TYT–AYT | `FreeWithAccount` | Evet; tarayıcı oturumu gerekebilir | tr | Documentation | Resmî kamu platformu; MEB ÖGM | Kısmen doğrulandı; site başlığı/JS kabuğu görüldü (2026-11-23) | Dış bağlantı |
| 3 | [OGM YKS Konu Anlatım](https://ogmmateryal.eba.gov.tr/yks-konu-anlatim) | Matematik / TYT–AYT | `FreeWithAccount` | Evet; tarayıcı oturumu gerekebilir | tr | Lesson | Resmî kamu platformu; MEB ÖGM | Kısmen doğrulandı; sayfa kabuğu görüldü (2026-11-23) | Dış bağlantı |
| 4 | [Khan Academy Türkçe](https://www.khanacademy.org.tr/) | Genel | `Unknown` | Bilinmiyor | tr | Video | Lisans bilinmiyor; Khan Academy | Doğrulanamadı; bu ortamda bağlantı açılamadı | Dış bağlantı, ücretsiz etiketi yok |
| 5 | [British Council – Free resources](https://learnenglish.britishcouncil.org/free-resources) | İngilizce | `Free` | Bazı etkinliklerde olabilir | en, A1–C2 | Lesson | Yayımcı sitesi; yeniden kullanım izni alınmadı; British Council LearnEnglish | Ücretsiz etkinlik giriş sayfası doğrulandı (2026-11-23) | Dış bağlantı |
| 6 | [Cambridge English – Activities for learners](https://www.cambridgeenglish.org/learning-english/activities-for-learners/) | İngilizce | `Free` | Hayır (liste için) | en, A1–C2 | Exercise | Yayımcı sitesi; yeniden kullanım izni alınmadı; Cambridge English | Etkinlik listesi ve seviye filtreleri doğrulandı (2026-11-23) | Dış bağlantı |
| 7 | [BBC Learning English](https://www.bbclearningenglish.org/) | İngilizce | `Unknown` | Bilinmiyor | en, A1–C2 | Lesson | Lisans bilinmiyor; BBC Learning English | Doğrulanamadı; tarayıcı doğrulaması nedeniyle içerik teyit edilemedi | Dış bağlantı, ücretsiz etiketi yok |
| 8 | [Microsoft Learn – Get started with C#](https://learn.microsoft.com/en-us/training/paths/get-started-c-sharp-part-1/) | Yazılım / C# | `Free` | Hayır | en | Lesson | Microsoft Learn kullanım koşulları; Microsoft Learn | Öğrenme yolu doğrulandı (2026-11-23) | Dış bağlantı; açıklamalar Türkçe |
| 9 | [Microsoft C# documentation](https://learn.microsoft.com/en-us/dotnet/csharp/) | Yazılım / C# | `Free` | Hayır | en | Documentation | Microsoft Learn kullanım koşulları; Microsoft | Belge giriş sayfası doğrulandı (2026-11-23) | Dış bağlantı; içerik kopyalanmaz |
| 10 | [MDN – Web geliştirme](https://developer.mozilla.org/en-US/docs/Learn_web_development) | Yazılım / Web | `Free` | Hayır | en | Documentation | Creative Commons (MDN sayfasında belirtilir); MDN contributors | Öğrenme bölümü ve lisans notu doğrulandı (2026-11-23) | Dış bağlantı; gelecek web rotası için kayıtlı |
| 11 | [W3Schools](https://www.w3schools.com/) | Yazılım / C# ve web | `Freemium` | Hayır | en | Lesson | Site kullanım koşulları; W3Schools | Ücretsiz eğitim ve ücretli Plus/Campus ayrımı görüldü (2026-11-23) | Dış bağlantı; ücretli kısım ücretsiz gösterilmez |
| 12 | [freeCodeCamp](https://www.freecodecamp.org/learn/) | Yazılım | `Unknown` | Bilinmiyor | en | Interactive | Lisans bilinmiyor; freeCodeCamp | Doğrulanamadı; bu ortamda sayfa içeriği alınamadı | Dış bağlantı, ücretsiz etiketi yok |

## Yerel özgün içerik paketleri

| Rota | Konu sayısı | İçerik durumu | Not |
|---|---:|---|---|
| TYT Matematik | 5 | Tamamlandı | Sayılar ve İşlemler, Çarpanlar ve Katlar, Cebirsel İfadeler ve Özdeşlikler, Denklem ve Eşitsizlikler, Oran/Yüzde/Olasılık. |
| İngilizce A1 | 5 | Tamamlandı | To be, kişi/iyelik zamirleri, Present Simple, soru kelimeleri, sayılar/saat/günlük plan. Anlatım Türkçe, örnek ve pratik İngilizce. |
| C# Başlangıç | 5 | Tamamlandı | İlk program, değişkenler, koşullar, döngüler, metotlar. Kod çalıştırma yapılmaz; kopyalama ve kendi ortamında deneme önerilir. |

Her konuda 3 mini test sorusu ve 2 alıştırma vardır. Toplam: 15 konu, 45 soru, 30 alıştırma. Boş bırakılan alan yoktur; “tamamlanmadı” durumunda olan içerik bulunmamaktadır.

## Kapsam dışı

- Ücretli platform içeriklerinin kopyalanması veya bağlantı paylaşımı.
- Giriş duvarı, DRM veya tarayıcı doğrulamasını atlama girişimi.
- Sahte mikrofon/konuşma tanıma, sahte terminal veya izin verilmeyen kod çalıştırma.
- Kaynak logolarının uygulama içinde yeniden kullanımı.
- Doğrulanmamış kaynağa “ücretsiz” etiketi verme.
