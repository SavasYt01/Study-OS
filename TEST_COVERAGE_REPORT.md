# TEST COVERAGE REPORT — StudyOS

**Önceki durum:** 419/419. **Yeni durum:** 421/421 (+2 regresyon testi).

## Bu denetimde eklenen testler

| Test | Dosya | Doğruladığı davranış |
|---|---|---|
| `IrregularVerbQuiz_Cards_HaveUniqueChoices` | `tests/StudyOS.Tests/EnglishTests.cs` | B02 düzeltmesi: quiz kartlarında seçenekler benzersiz, beklenen cevap listede |
| `AddOrQueueWord_ExistingMasteredCard_ResetsInterval` | `tests/StudyOS.Tests/EnglishTests.cs` | B05 düzeltmesi: yeniden eklenen ustalaşmış kart interval=1, is_mastered=false |

## Mevcut kapsamın değerlendirmesi

- Testler TempDatabase üzerinde izole çalışıyor; tarih bağımlılığına rastlanmadı; temizlik deseni (`using var temp`) tutarlı.
- WpfViewLoadTests (STA, 20 görünüm) View yükleme regresyonunu kapsıyor; DesignTokenTests tasarım sistemini koruyor.
- Servisler üzerinde gerçek iş kuralı testleri mevcut (SRS, net hesabı, migration idempotency, backup/restore).

## Tespit edilen boşluklar (bu turda eklenmedi, önerilir)

1. **BackupService zip restore faz hatası (B15):** ek kopyalama yarıda başarısız olduğunda DB durumunun korunması — düzeltme öncesi yazılması gereken koruyucu test.
2. **WrongQuestionService.CreateAsync temizliği (B16):** başarısız oluşturmada `question_error_details` yetim kaydı senaryosu.
3. **ModuleViewModel due_at UTC (B03):** düzeltme `ToUtcText` dönüşümüyle yapıldı; doğrudan VM seviyesinde SRS vadesi testi (saat dilimi bağımlı olduğu için dikkatli kurgulanmalı) eklenmesi değerlidir.
4. **Dashboard RememberStatusBeforeDone (B18):** yarış senaryosu testi transaction refactor'u ile birlikte anlamlı olur.

Not: Mevcut testler silinmedi veya etkisizleştirilmedi; hiçbir test "geçtiği için geçen" dummy test değil — tümü somut davranış doğruluyor.
