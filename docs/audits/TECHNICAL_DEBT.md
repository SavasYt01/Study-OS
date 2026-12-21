# Technical Debt Register

- **HEAD:** bkz. `git log -1` — Faz 0–22 + Sorbil entegrasyonu + Faz 1+2 düzeltmeleri; şema v38, güncel test sayısı `PHASE_STATUS.md` içinde
- **Tarih:** 2026-12-21
- **Sıralama:** P0 (kritik) → P4 (iyileştirme)

| ID | Borç | Öncelik | Kanıt | Etki | Öneri |
|---|---|---|---|---|---|
| TD-01 | Dokümantasyon kodla çelişiyor | P0 | README/CHANGELOG 670 test / şema v30; PHASE_STATUS Faz 0–17 | Güven kaybı, yanlış planlama | **Kapandı (Faz 16)**; sürekli güncelleme sürer |
| TD-02 | Birleşik öğrenme modeli yok | P0 | v26 `learning_activities` eklendi; eski tablolar hâlâ birincil | AI/planner eksik veri görür | Faz 2 tamamlandı; projeksiyon genişletilmeli |
| TD-03 | AI öğretmen ders yönetmiyor | P0 | v27 teaching tabloları + `TeachingSessionService` + rehberli UI | Ürün vaadi karşılanmıyor | Faz 3/4 tamamlandı |
| TD-04 | Kod çalıştırma/derleme yok | P0 | `CodeEvaluationService` kural tabanlı statik inceleme; Process yok | Yazılım akademisi kodu çalıştırmıyor (dürüstçe bildiriliyor) | Sandbox'lı runner gelecek iş |
| TD-05 | DI konteyneri yok | P1 | `AppServices` manuel kompozisyon kökü var; paket yok | Test/mock zor | Faz 1 kısmen; tam DI konteyneri opsiyonel |
| TD-06 | Sessiz `catch { }` (14) | P1 | Kritik yollar merkezi raporlamaya taşındı; kalanlar temizlik | Hata gizleme | Faz 1 kısmen; kalanlar temizlenmeli |
| TD-07 | SRS durumu 4 tabloda | P1 | `learning_review_items`, `flashcards`, `question_errors`, `legacy_review_schedule` | Çelişkili ilerleme | Faz 2 tek projeksiyon |
| TD-08 | `async void` (5) | P2 | Kalanlar olay işleyicileri (`App.xaml.cs`, `PdfWorkspaceView.xaml.cs`) | Yakalanmamış istisna | Faz 1 kısmen; risk kabul edilebilir |
| TD-09 | God class'lar | P2 | `LearningHubViewModel` 51KB, `EducationContentService` 54KB | Bakım zorluğu | Faz 1 (riskli olanlar) |
| TD-10 | StudentContext global | P2 | Toplam sayılar | Kişiselleştirme zayıf | Faz 2/3 |
| TD-11 | Tekrar deneme (retry) yok | P2 | AI/ağ servisleri | Geçici hata kalıcı görünür | Faz 1 |
| TD-12 | Erişilebilirlik testi yok | P3 | `Phase13UiQualityTests` ikon düğme erişilebilir ad denetimi | Klavye/odak riski | **Kapandı (Faz 13)** |
| TD-13 | Virtualization doğrulanmadı | P3 | `Phase13UiQualityTests` + Analytics/ResourceCatalog `VirtualizingStackPanel` | Büyük liste performansı | **Kapandı (Faz 13)** |
| TD-14 | OCR yok | P3 | PdfPig; `LimitsNotice` ile arayüzde açıkça bildiriliyor | Taranmış PDF sınırı (bilinen sınır) | Opsiyonel; ayrı faz |
| TD-15 | Altyazı işleme yok | P3 | YouTube servisi; `LimitsNotice` ile bildiriliyor | Video analizi sınırı (bilinen sınır) | Opsiyonel; ayrı faz |
| TD-16 | Kök dizinde 10 dağınık MD rapor | P3 | 7 tarihi rapor `docs/archive/` taşındı (README/CHANGELOG/CONTRIBUTING kökte kaldı) | Bakım/kafa karışıklığı | **Kapandı (Faz 16)** |
| TD-17 | Test uyarısı `xUnit1031` | P4 | Düzeltildi; build 0 uyarı | 0 uyarı hedefi | **Kapandı (Faz 1)** |
| TD-18 | `fix/pr4-review` eski branch | P4 | remote/local | Karışıklık | Temizlik (kullanıcı onayıyla) |

## Borç → Faz eşlemesi

- **Faz 1:** TD-05, TD-06, TD-08, TD-09, TD-11, TD-17
- **Faz 2:** TD-02, TD-07, TD-10
- **Faz 3:** TD-03
- **Faz 7/8:** TD-04
- **Faz 10:** TD-14, TD-15
- **Faz 13:** TD-12, TD-13
- **Faz 16:** TD-01, TD-16
- **Temizlik:** TD-18

## Faz 1–6 kapanış notu (2026-12-14)

- **Kapanan:** TD-17 (xUnit1031), TD-02 (birleşik etkinlik akışı), TD-03 (rehberli öğretim oturumları).
- **Kısmen kapanan:** TD-05 (manuel `AppServices` kökü), TD-06 (kritik yollar merkezi raporlamada), TD-08 (yalnızca olay işleyicileri kaldı).
- **Yeni eklenen yüzey:** v26 `learning_activities`, v27 teaching tabloları, v28 `english_lesson_runs/steps`; tümü eklemeli, mevcut veri korunur.
- **Yeni testler:** `Phase1ArchitectureTests`, `Phase2UnifiedCoreTests`, `Phase3TeachingTests`, `Phase4AdaptiveTests`, `Phase5DailyEnglishTests`, `Phase6ListeningTests` (toplam 605 test).
- **Bilinen yeni sınır:** Dinleme yalnızca diktasyondur; telaffuz/mikrofon değerlendirmesi yoktur. Günlük İngilizce dersi dört adımla sınırlıdır.

## Faz 10–17 kapanış notu (2026-12-15)

- **Kapanan:** TD-01 (dokümantasyon tutarlılığı), TD-12 (erişilebilirlik denetimi), TD-13 (virtualization doğrulaması), TD-16 (kök rapor dağınıklığı → `docs/archive/`).
- **Açık kaldı, dürüstçe sınıflandırıldı:** TD-04 (kod çalıştırmıyor — kural tabanlı statik inceleme; sandbox'lı runner gelecek iş), TD-14/TD-15 (OCR/altyazı — `LimitsNotice` ile arayüzde bildiriliyor), TD-18 (`fix/pr4-review` branch temizliği kullanıcı onayıyla).
- **Kısmen açık:** TD-05 (tam DI konteyneri opsiyonel), TD-06 (kalan sessiz catch'ler temizlik), TD-08 (yalnızca olay işleyicileri), TD-09 (god class'lar), TD-10, TD-11.
- **Yeni eklenen yüzey:** v30 `material_drafts`; `MaterialReviewService`, `SensitiveDataRedactor`, `EvaluateFeasibilityAsync`, `GetActivityInsightsAsync`.
- **Yeni testler:** `Phase10ContentCenterTests`, `Phase10YouTubeSearchTests`, `Phase11FeasibilityTests`, `Phase12ActivityInsightTests`, `Phase13UiQualityTests`, `Phase14BackupIntegrityTests`, `Phase15SensitiveDataTests`, `Phase16ContentQualityTests`, `Phase17EndToEndTests` (toplam 670 test).

## Ölçüm notları

- Sessiz catch sayımı regex ile yaklaşık alındı (`catch { ... }`), kesin liste Faz 1'de elle çıkarılmalı.
- God class boyutları dosya boyutudur; satır bazlı analiz Faz 1'de yapılmalı.

## 2026-12-21 güncellemesi (P22 ve dokümantasyon temizliği)

- **TD-19 (yeni, P3):** Sürüm numarası tutarsızlığı — `StudyOS.App.csproj` `0.9.0`, CHANGELOG en son `v0.13.0`. Tek sürüm kaynağına geçilmeli; README sürüm numarası vermiyor.
- **TD-20 (yeni, P3):** AnkiConnect entegrasyonu ve Python öğrenme yolu yok; doğrulanamayan harici siteler (Testkolik, Matbaz, GGelingo, Kirelden vb.) kataloğa alınmadı — tekil doğrulama bekliyor (bkz. `EDUCATION_SOURCE_PROVIDER_MATRIX.md`).
- **TD-16 notu:** `docs/archive/`, `docs/roadmap/phases/` ve eski `docs/audits/` raporları 2026-12-21'de tamamen silindi; güncel doküman haritası README'de.
- TD-04 (kod çalıştırma) P20-04 kullanıcı kararıyla erteli kalıyor; TD-14/15 (OCR/altyazı) açık sınırlar olarak duruyor.

## P1-04 Sessiz Catch Denetimi (2026-12-21)

Denetim sonucu: kritik veri yollarında bilinçsiz sessiz catch kalmadı; kalanlar bilinçli fallback'lerdir ve korunmuştur:

- `ErrorReporting.ReportAsync` içindeki catch: raporlamanın kendisinin uygulamayı kilitlememesi için son savunma hattı.
- `BackupService` catch: temp dosya temizliği + yeniden fırlatma (hata gizlenmez).
- `EducationSourceProviders` health yazımı catch: ana arama sonucunu bozmayan opsiyonel zenginleştirme.
- `AiTutorProviders` DPAPI catch'leri: legacy anahtar okunabilirliği için bilinçli fallback.
- `TutorOrchestrator` / `StudentMemoryService` / `ExternalLearningService` bağlam catch'leri: opsiyonel AI/harici bağlam zenginleştirmesi; ana sohbet akışını bozmaz.
- VM `TryLogAsync` catch'leri: log yazımı başarısızsa akışı durdurmama kuralı.

Düzeltme: `DashboardViewModel.LoadDailyMissionsAsync` artık görev üretimi hatasını merkezi kayıt defterine (`LogErrorAsync`) yazıyor. PDF analiz komutlarında iptal (`OperationCanceledException`) normal hata gibi gösterilmez ve yarım taslak kaydedilmez (P1-01).
