# Güvenlik politikası

Study OS, kişisel eğitim verilerini yalnızca kullanıcının kendi cihazında saklar.

## Desteklenen sürümler

| Sürüm | Destek |
|---|---|
| 0.3.x | Aktif geliştirme |
| 0.2.x | Yalnızca kritik güvenlik düzeltmeleri |

## Güvenlik açığı bildirme

Bir güvenlik açığı bulursan bunu herkese açık bir issue olarak paylaşma. GitHub'un özel güvenlik açığı raporlama özelliğini kullan veya repo sahibine doğrudan ulaş.

Raporunda şunları yer ver:

- Etkilenen sürüm ve işletim sistemi.
- Yeniden üretme adımları.
- Olası etki.
- Varsa düzeltme önerisi.

## Veri koruma ilkeleri

- Kullanıcı veritabanları, yedekler, kişisel profil bilgileri ve API anahtarları depoya eklenmez.
- Testler yalnızca geçici veritabanlarında çalışır; üretim veritabanına erişmez.
- Migration işlemleri yıkıcı değildir; veri silmeden önce yedek alınır.
- Çevrimdışı AI öğretmeni ağ isteği yapmaz ve anahtar saklamaz.

## Gizli bilgi taraması

Her yayın öncesinde depoda API anahtarı, token, `.env`, `secrets.json`, DB ve yedek dosyası aranır. `.gitignore` bu dosyaları engeller.
