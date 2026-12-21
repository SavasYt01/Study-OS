# Sorbil Entegrasyonu — Yol Haritası

- **Tarih:** 2026-12-21
- **Kapsam:** Sorbil Premium (yıllık) için Study OS entegrasyonu. Detaylar: `SORBIL_INTEGRATION_AUDIT.md` (Phase 0), `SORBIL_DATA_POLICY.md`, `SORBIL_COURSE_MAPPING.md`.
- **Mimari karar:** Mevcut P22 provider/capability mimarisi genişletilir; Sorbil'e özel paralel provider sistemi kurulmaz (D-017).

## Faz durumu

| Faz | İçerik | Durum |
|---|---|---|
| P0 | Modül denetimi + audit raporu + D-013 tersine çevirme | ✅ Tamamlandı |
| P1 | P22 mimarisini genişletme: `ExternalLearningService` (genel), `SorbilIntegrationService` (facade), `SorbilCourseProvider` (P22 registry), `AppServices` kaydı | ✅ Tamamlandı |
| P2 | Sorbil Merkezi ekranı: üyelik (manuel), 4 kategori, kurs kartı, "Sorbil'de Aç", son aktiviteler, navigasyon (`sorbil` anahtarı) | ✅ Tamamlandı |
| P3 | Manuel ilerleme/etkinlik takibi: validasyon (süre 0–1440, gelecek tarih yok, tür kontrolü), doğal anahtar + external_event_id ile mükerrer önleme | ✅ Tamamlandı |
| P4 | Kurs eşleştirme: `external_course_mappings`, kullanıcı onayı (`is_confirmed_by_user`), primary/supplementary/reference; harici ilerleme ≠ yerel ustalık | ✅ Tamamlandı |
| P5 | Rota bazlı kaynak modu (`route-mode:{track}`: StudyOSPrimary/SorbilPrimary/Hybrid/Disabled) + İngilizce günlük ders pasifleştirme guard'ı; varsayılan davranış değişmez | ✅ Tamamlandı |
| P6 | Plana ekle (`StudyPlanService` bloğu + resmî URL notu) + birleşik özet (harici süre / yerel süre / toplam ayrı) | ✅ Tamamlandı |
| P7 | AI öğretmen bağlamına yalnızca kullanıcı tarafından bildirilen harici ilerleme metadata'sı (kurs, tür, süre, not); içerik/video/Billy konuşması eklenmez | ✅ Tamamlandı |
| P8 | Şema v38 (eklemeli): `external_courses`, `external_learning_events`, `external_course_mappings`, `integration_settings`; yedek/restore uyumlu | ✅ Tamamlandı |
| P9 | Testler (`SorbilIntegrationTests`, 13 test, mock/ağ yok) + tam regresyon + dokümanlar | ✅ Tamamlandı — tam Release suite **828/828**; Debug + Release build 0 uyarı/0 hata |

## Sonraki aşama (kullanıcı onayı / dış koşul)

- **Resmî API veya izinli dışa aktarma:** Sorbil destek üzerinden izin istenmeli (`https://www.sorbil.org/iletisim`). İzin gelene kadar `OfficialSorbilApiProvider` / resmi dışa aktarma provider'ı yazılmaz; sahte senkronizasyon üretilmez.
- **Diğer rotalar için pasifleştirme guard'ları:** `ExternalLearningService.EnforcedRouteGuards` envanteri tutar; şu an yalnızca `ingilizce-a1` (İngilizce günlük ders) guard'lı. Sorbil Merkezi her rota için "guard aktif" veya "yalnızca tercih kaydı — guard entegrasyonu eksik" etiketini gösterir; guard'suz rotada modu değiştirmek yerel içerik üretimini etkilemez.

## Teslimat sonrası denetim (2026-12-21, çalışma ağacında)

- CI: `ed02d8f` için GitHub Actions `build-and-test-windows` **success** (run 50805643875); yerel Release suite ayrıca doğrulandı.
- Dashboard: harici (manuel) süre, yerel toplam ve birleşik süre kartı eklendi; yalnızca harici kayıt varsa görünür.
- Analytics: "Harici öğrenme (manuel)", "Yerel oturum süresi (toplam)", "Birleşik süre" metrik satırları eklendi; harici etkinlikler ustalık/başarı hesaplamalarına karışmaz.
- Rota modu: guard envanteri + UI açıklama etiketleri eklendi (C# ve diğer rotalar yalnızca tercih kaydıdır).
- 6 yeni test: `SorbilDashboardAnalyticsTests`.
