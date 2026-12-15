# FAZ 0 — ISSUES

- **HEAD:** `7843232`
- **Güncel HEAD:** (bu commit) — Faz 0–17 tamamlandı; güncel durum: `docs/roadmap/PHASE_STATUS.md`
- **Tür:** Denetimde tespit edilen sorunlar ve açık sorular

## Açık Sorular (kullanıcı kararı)

| # | Soru | Etki |
|---|---|---|
| Q1 | Faz 1 kapsamı onaylanıyor mu? (DI + hata yönetimi + temizlik) | Faz 1 başlangıcı |
| Q2 | AI için varsayılan sağlayıcı offline mı kalmalı, Ollama mı önerilmeli? | Faz 3 UX |
| Q3 | Yazılım akademisinde önce C# mı, web mi, Python mu? | Faz 7 sırası |
| Q4 | TYT'de önce hangi ders? (öneri: Matematik → Türkçe → Geometri) | Faz 9 sırası |
| Q5 | Code runner sandbox için .NET `Process` + kısıtlama yeterli mi, yoksa konteyner mi? | Faz 7/8 tasarım |
| Q6 | Dokümantasyon konsolidasyonu (10 MD → tek yapı) onaylanıyor mu? | Faz 16 |

## Tespit Edilen Sorunlar

| # | Sorun | Etiket | Faz |
|---|---|---|---|
| I1 | README `v0.7.0` / 360 test / v15; gerçek 0.9.0 / 567 / v25 | DÜZELTİLMELİ | 16 |
| I2 | CHANGELOG en üst `v0.8.0`; 0.9.0 girişi yok | DÜZELTİLMELİ | 16 |
| I3 | `xUnit1031` uyarısı (`ProfilePhase7Tests.cs:29`) | DÜZELTİLMELİ | 1 |
| I4 | DI konteyneri yok; VM'ler servis `new`'liyor | EKSİK | 1 |
| I5 | Sessiz `catch { }` (14) | DÜZELTİLMELİ | 1 |
| I6 | `async void` (5) | DÜZELTİLMELİ | 1 |
| I7 | Birleşik öğrenme modeli yok | EKSİK | 2 |
| I8 | SRS durumu 4 tabloda | EKSİK | 2 |
| I9 | StudentContext global | EKSİK | 2/3 |
| I10 | AI ders yönetmiyor | EKSİK | 3 |
| I11 | Kod çalıştırma/derleme yok | EKSİK | 7 |
| I12 | Dinleme/telaffuz yok | EKSİK | 6 |
| I13 | TYT diğer dersler + AYT yok | EKSİK | 9 |
| I14 | OCR/altyazı yok | EKSİK | 10 |
| I15 | Erişilebilirlik/virtualization test yok | TEST EDİLMEDİ | 13 |
| I16 | Kök dizinde 10 dağınık MD | DÜZELTİLMELİ | 16 |
| I17 | `fix/pr4-review` eski branch | DÜZELTİLMELİ | temizlik |

## Kapsam Dışı (bilinçli)

- Sorbil entegrasyonu.
- Ücretsiz garanti edilemeyen ücretli API zorunluluğu.
- Kullanıcı verisini izinsiz dış servise gönderme.
- Doğrulanmamış müfredatı resmî gibi sunma.
