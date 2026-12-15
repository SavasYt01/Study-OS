# FAZ 0 — PLAN

- **Faz:** 0 — Master Audit
- **Durum:** COMPLETED
- **Tarih:** 2026-12-14
- **HEAD:** `7843232`
- **Güncel HEAD:** (bu commit) — Faz 0–17 tamamlandı; güncel durum: `docs/roadmap/PHASE_STATUS.md`

## Amaç

Mevcut Study OS'nin gerçek durumunu kod üzerinden doğrulamak; özellikleri
"çalışıyor / eksik / sadece UI" olarak ayırmak; riskleri ve bağımlılıkları çıkarmak.

## Kapsam

1. Git/branch/commit ve çalışma ağacı.
2. Katman envanteri (Models/Data/Services/ViewModels/Views).
3. Veritabanı şeması ve migration.
4. AI altyapısı.
5. Akademiler (İngilizce, Yazılım, TYT/AYT).
6. İçerik merkezi (PDF/video/not).
7. Planner ve Analytics.
8. Dashboard ve navigasyon.
9. Build + test.
10. Dokümantasyon tutarlılığı.

## Yapılmayacaklar

- Büyük çaplı kod değişikliği.
- Şema değişikliği.
- Kullanıcı verisi üzerinde işlem.
- Commit/push.

## Çıktılar

- `docs/audits/STUDY_OS_MASTER_AUDIT.md`
- `docs/audits/FEATURE_COMPLETENESS_MATRIX.md`
- `docs/audits/ARCHITECTURE_REVIEW.md`
- `docs/audits/TECHNICAL_DEBT.md`
- `docs/audits/IMPLEMENTATION_ROADMAP.md`
- `docs/roadmap/*`
- Bu faz klasörü

## Kabul kriterleri

- [x] Temel modüller incelendi
- [x] Çalışan/eksik ayrıldı
- [x] Build + test doğrulandı
- [x] Riskler + bağımlılıklar çıkarıldı
- [x] Kod değişikliği yapılmadı
