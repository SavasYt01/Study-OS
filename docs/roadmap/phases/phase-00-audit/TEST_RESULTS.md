# FAZ 0 — TEST RESULTS

- **Tarih:** 2026-12-14
- **HEAD:** `7843232`
- **Güncel HEAD:** (bu commit) — Faz 0–17 tamamlandı; güncel durum: `docs/roadmap/PHASE_STATUS.md`
- **Komutlar:** `dotnet build` ve `dotnet test` (Release + Debug)

## Build

| Yapılandırma | Hata | Uyarı | Süre |
|---|---|---|---|
| Release | 0 | 1 | ~23 sn |
| Debug | 0 | 1 | ~22 sn |

Uyarı:

```
tests/StudyOS.Tests/ProfilePhase7Tests.cs(29,79): warning xUnit1031:
Test methods should not use blocking task operations...
```

Durum: **DÜZELTİLMELİ** (Faz 1'de async test yapılacak). Derleme hatası değil.

## Test

| Toplam | Başarılı | Başarısız | Atlanan | Süre |
|---|---|---|---|---|
| 567 | 567 | 0 | 0 | ~40 sn |

Test dosyası sayısı: **59**

## Kapsam gözlemi

| Alan | Test dosyası (örnek) | Durum |
|---|---|---|
| Migration | `MigrationTests` | Güçlü |
| Backup | `BackupTests`, `AttachmentStorageTests` | Güçlü |
| Öğrenme | `LearningSessionTests`, `LearningHistoryTests`, `MasteryVerificationTests` | Güçlü |
| SRS | `SrsConsistencyTests`, `LegacyReviewScheduleSyncTests`, `PendingReviewConsistencyTests` | Güçlü |
| AI | `AiProviderTests`, `AiCoachTests`, `AiTutorPhase6Tests` | Mock tabanlı |
| İngilizce | `EnglishTests`, `EnglishAcademyTests` | Orta |
| Yazılım | `AlgorithmLabTests`, `InteractiveTrainingTests` | Orta |
| Soru bankası | `WrongQuestionTests` | Güçlü |
| Planner | `PlannerTests`, `SmartPlannerTests` | Güçlü |
| Analytics | `AnalyticsSmartSummaryTests`, `ExamAnalyticsTests` | Orta |
| UI | `WpfViewLoadTests`, `UiFlowRegressionTests`, `ResponsiveLayoutTests`, `DesignTokenTests` | Orta |
| PDF | `PdfMaterialAnalyzerTests`, `PdfWorkspaceTests` | Orta |
| Erişilebilirlik | — | TEST EDİLMEDİ |
| Virtualization/performans | — | TEST EDİLMEDİ |
| Canlı AI/YouTube | — | TEST EDİLMEDİ (mock) |

## Sonuç

- Mevcut sistem **yeşil**: 0 derleme hatası, 567/567 test.
- Yeni regresyon yok (kod değişmedi).
