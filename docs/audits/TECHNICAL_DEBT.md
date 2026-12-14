# Technical Debt Register

- **HEAD:** `7843232`
- **Tarih:** 2026-12-14
- **Sıralama:** P0 (kritik) → P4 (iyileştirme)

| ID | Borç | Öncelik | Kanıt | Etki | Öneri |
|---|---|---|---|---|---|
| TD-01 | Dokümantasyon kodla çelişiyor | P0 | README v0.7.0 / 360 test / v15; csproj 0.9.0; test 605; şema v28 | Güven kaybı, yanlış planlama | Faz 16 + sürekli güncelleme |
| TD-02 | Birleşik öğrenme modeli yok | P0 | v26 `learning_activities` eklendi; eski tablolar hâlâ birincil | AI/planner eksik veri görür | Faz 2 tamamlandı; projeksiyon genişletilmeli |
| TD-03 | AI öğretmen ders yönetmiyor | P0 | v27 teaching tabloları + `TeachingSessionService` + rehberli UI | Ürün vaadi karşılanmıyor | Faz 3/4 tamamlandı |
| TD-04 | Kod çalıştırma/derleme yok | P0 | `SoftwareLabService` Process yok | Yazılım akademisi eksik | Faz 7/8 + sandbox |
| TD-05 | DI konteyneri yok | P1 | `AppServices` manuel kompozisyon kökü var; paket yok | Test/mock zor | Faz 1 kısmen; tam DI konteyneri opsiyonel |
| TD-06 | Sessiz `catch { }` (14) | P1 | Kritik yollar merkezi raporlamaya taşındı; kalanlar temizlik | Hata gizleme | Faz 1 kısmen; kalanlar temizlenmeli |
| TD-07 | SRS durumu 4 tabloda | P1 | `learning_review_items`, `flashcards`, `question_errors`, `legacy_review_schedule` | Çelişkili ilerleme | Faz 2 tek projeksiyon |
| TD-08 | `async void` (5) | P2 | Kalanlar olay işleyicileri (`App.xaml.cs`, `PdfWorkspaceView.xaml.cs`) | Yakalanmamış istisna | Faz 1 kısmen; risk kabul edilebilir |
| TD-09 | God class'lar | P2 | `LearningHubViewModel` 51KB, `EducationContentService` 54KB | Bakım zorluğu | Faz 1 (riskli olanlar) |
| TD-10 | StudentContext global | P2 | Toplam sayılar | Kişiselleştirme zayıf | Faz 2/3 |
| TD-11 | Tekrar deneme (retry) yok | P2 | AI/ağ servisleri | Geçici hata kalıcı görünür | Faz 1 |
| TD-12 | Erişilebilirlik testi yok | P3 | Test yok | Klavye/odak riski | Faz 13 |
| TD-13 | Virtualization doğrulanmadı | P3 | Test yok | Büyük liste performansı | Faz 13 |
| TD-14 | OCR yok | P3 | PdfPig | Taranmış PDF sınırı | Faz 10 (opsiyonel) |
| TD-15 | Altyazı işleme yok | P3 | YouTube servisi | Video analizi sınırı | Faz 10 |
| TD-16 | Kök dizinde 10 dağınık MD rapor | P3 | Kök liste | Bakım/kafa karışıklığı | Faz 16 |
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

## Ölçüm notları

- Sessiz catch sayımı regex ile yaklaşık alındı (`catch { ... }`), kesin liste Faz 1'de elle çıkarılmalı.
- God class boyutları dosya boyutudur; satır bazlı analiz Faz 1'de yapılmalı.
