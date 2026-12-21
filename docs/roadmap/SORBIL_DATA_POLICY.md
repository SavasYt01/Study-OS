# Sorbil Entegrasyonu — Veri Politikası

- **Tarih:** 2026-12-21
- **İlkeler:** İzinsiz scraping yok · oturum/çerez/token/parola saklanmaz · ödeme verisi saklanmaz · ders içeriği kopyalanmaz · manuel kayıt asla otomatik senkronizasyon gibi gösterilmez.

## Saklanan veriler

| Veri | Nerede | Kaynak |
|---|---|---|
| Kurs metadata'sı (başlık, kategori, seviye, resmî URL) | `external_courses` | Kullanıcı manuel girişi |
| Üyelik metadata'sı (paket, tür, tarihler, durum) | `integration_settings` (`sorbil.membership`) | Kullanıcı manuel girişi; `IsVerified` her zaman false |
| İlerleme olayları (tür, tarih, süre, not, kaynak) | `external_learning_events` | Kullanıcı manuel girişi (`data_origin = manual`) |
| Kurs ↔ müfredat eşleştirmeleri | `external_course_mappings` | Kullanıcı onaylı (`is_confirmed_by_user`) |
| Rota bazlı kaynak modu | `integration_settings` (`route-mode:{track}`) | Kullanıcı ayarı; varsayılan `StudyOSPrimary` |

## Saklanmayan veriler

- Sorbil kullanıcı adı, şifresi, çerezleri, oturum tokenları
- Ödeme kartı / fatura bilgileri
- Sorbil ders videoları, soru bankaları, eğitim metinleri
- Billy konuşmaları
- Otomatik doğrulanmış üyelik veya senkronizasyon iddiası

## Veri kaynağı etiketleri

| `data_origin` | Anlamı |
|---|---|
| `manual` | Kullanıcı tarafından elle girildi; silinebilir |
| `official_api` | Gelecekte: Sorbil resmî API'si (yalnızca izin ve dokümantasyon varsa) |
| `official_export` | Gelecekte: Sorbil resmî dışa aktarma dosyası (yalnızca kullanıcı seçtiği dosyadan) |

Şu an yalnızca `manual` üretimdedir. `official_api` / `official_export` değerleri şema ve validasyon açısından hazırdır; üretici yoktur.

## AI ve analiz kullanımı

- AI öğretmen bağlamına yalnızca son 5 harici etkinlik metadata'sı (kurs başlığı, tür, tarih, süre, kullanıcı notu) eklenir.
- Harici ve yerel çalışma süreleri ayrı raporlanır; aynı süre iki kez sayılmaz.
- Harici kurs tamamlanması (`course_completed`) Study OS'ta `topic_progress = learned` üretmez; ustalık yalnızca yerel soru/alıştırma kanıtlarıyla hesaplanır.
