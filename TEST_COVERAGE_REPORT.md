# TEST COVERAGE REPORT — Study OS (2026-12-08)

**Mevcut durum:** 360 test / 19 sn, tamamı izole `TempDatabase` üzerinde. Test sayısı kalite göstergesi olarak alınmadı; içeriği denetlendi.

## Mevcut test envanterinin denetimi

| Test dosyası | Kapsam | Değerlendirme |
|---|---|---|
| MigrationTests (13+) | v1→v15 her adım, veri korunumu, zorunlu tablo/indeks listesi | Güçlü; v15 dahil tam |
| WrongQuestionTests, SrsConsistencyTests, LegacyReviewScheduleSyncTests, PendingReviewConsistencyTests | SRS kuyruğu tutarlılığı | Güçlü; bu turdaki BUG-003/004/005 düzeltmeleri mevcut testlerle doğrulandı (regresyon yok) |
| ExamAnalyticsTests (6), AcademicCoachTests (5), MaterialStudyTests (6) | Faz 7 kuralları | Net formülü, trend, yetersiz veri, determinizm — gerçek davranış doğruluyor |
| BackupTests | VACUUM INTO, restore, manifest, zip-slip | Sağlam |
| WpfViewLoadTests (16 görünüm) | XAML yükleme | Yalnızca yükleme; davranış testi değil (bilinen sınır) |
| DesignTokenTests | Theme.xaml token envanteri | `Spacing*` token'ları burada korunuyor — dead-code temizliğinde silinmemeli |
| HabitTests (12), ReminderTests (7), FocusRoomTests (4) | Faz 6 kuralları | Esnek seri, erteleme clamp, gerçek veriden seviye |

## Bu turda testle doğrulanan düzeltmeler

BUG-001…013 düzeltmelerinden sonraki tam tur **360/360** — yani hiçbir mevcut regresyon testi bozulmadı (BUG-004/005/006'nın mevcut SRS/koç testleriyle çelişmediği kanıtlandı).

## Tespit edilen boşluklar (eklenmedi — kapsam kararı kullanıcıda)

| Boşluk | Neden eklenmedi |
|---|---|
| `SyncLegacyScheduleAsync` UTC dönüşümü için özel test | Mevcut `LegacyReviewScheduleSyncTests` senaryoları davranışı örtük doğruluyor; UTC'ye özel vade testi eklemek `DateTime.Now` mock'u gerektirir (saat bağımlı, flaky riski). Saat-dostu `IClock` soyutlaması ayrı refactor |
| Çok kültürlü sayı girdisi (virgül/nokta) testi | BUG-017/020 düzeltilmedi; test önce davranış kararı gerektirir |
| Backup restore-migrasyon penceresi (BUG-016) | Mevcut mimaride güvenli test yazmak için `DatabaseFileGate` enjeksiyonu gerekir |
| UI etkileşim testleri (buton tıklama, dialog akışı) | WPF UI otomasyon altyapısı yok; `WpfViewLoadTests` dışına çıkıldı |

## Test hijyeni doğrulaması

- Üretim DB'ye dokunma koruması: `TempDatabase` ctor'da `DatabaseInitializer.DatabasePath` karşılaştırması — koruma testiyle test edilmiş.
- Geçici klasör temizliği: `TempDatabase.Dispose` (ClearAllPools + klasör silme); `HabitTests`/`ExamAnalyticsTests` listeye alma + `IDisposable` deseni.
- Sahte test yok: 360 testten hiçbiri asertionsuz değil; test silerek başarı elde edilmedi.

**Sonuç:** Mevcut test tabanı gerçek davranış doğruluyor ve denetim düzeltmelerine dayandı. Eksik alanlar (saat soyutlaması, UI otomasyonu, restore penceresi) yapısal refactor gerektirir ve raporlandı.
