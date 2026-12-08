# RAPOR — İnteraktif Zihin Antrenmanı Modülleri (Dual N-Back + Mental Aritmetik)

Önceki raporun "sonraki faz adayı" maddesi uygulandı. Yeni şema gerekmedi: oturum sonuçları mevcut v18 `brain_training_logs` tablosuna otomatik yazılır. Commit/push yapılmadı.

## 1. Dual N-Back (Zihin Antrenmanı → İnteraktif Antrenman)

- **DualNBackViewModel**: 3×3 ızgara + harf çift akışı, 20 deneme, N=2/3 seçilebilir.
- Her turda yeni konum + harf üretilir; ~%30 olasılıkla N adım öncekiyle **eşleşir** (eşleşmeyenlerde çakışma engellenir).
- Kullanıcı "Konum eşleşti" / "Harf eşleşti" düğmeleriyle yanıt verir; cevapsız eşleşmeler **kaçırma**, eşleşmeyene yanıt **yanlış alarm** sayar; her turda aynı karar için tek yanıt kabul edilir.
- Süre: uygulama tarafında 2200 ms/tur DispatcherTimer (code-behind; yalnızca oturum aktifken çalışır).
- Oturum bitince özet (Doğru / Kaçırma / Yanlış alarm) gösterilir ve **"memory" kategorisine otomatik dk kaydı** düşer (en az 1 dk).

## 2. Mental Aritmetik Drill

- **MathDrillViewModel**: 10 soru, 3 seviye.
  - Seviye 1: iki basamaklı toplama/çıkarma
  - Seviye 2: çarpma (3–12) + üç basamaklı toplama
  - Seviye 3: iki basamaklı çarpma, büyük çıkarma, yüzde (%P × N)
- Üretim saf metottur (`BuildQuestion`): cevap her zaman işlemin gerçek sonucu (200 soruluk tutarlılık testiyle doğrulandı).
- Cevap girişi + anlık geri bildirim, skor, bitişte süre; **"math" kategorisine otomatik dk kaydı**. İptal kayıt oluşturmaz.

## 3. Entegrasyon

- Zihin Antrenmanı sayfasına "İNTERAKTİF ANTRENMAN" bölümü eklendi (iki modül düğmesi, tek seferde biri açık).
- Oturum sonları `MindGymViewModel.SessionCompleted` üzerinden günlüğe yazılır ve bugün/7 gün/seri özetleri otomatik tazelenir.
- N-Back uyaran akışı için code-behind'da tek DispatcherTimer; VM mantığı test edilebilir (Tick doğrudan çağrılabilir).

## 4. Testler — `InteractiveTrainingTests.cs` (5 yeni)

1. `NBack_TrialFlow_TracksHitsMissesAndFalseAlarms` — tur akışı, tek yanıt kuralı, sayaç tutarlılığı.
2. `NBack_SessionCompleted_AutoLogsMemoryMinutes` — oturum sonu → memory kaydı + özet tazeleme.
3. `MathDrill_Questions_AlwaysHaveTrueAnswers` — 600 soruluk üretim tutarlılığı (3 seviye).
4. `MathDrill_Session_ScoresAndAutoLogs` — 10 soru, 5/10 skor, math kaydı.
5. `MathDrill_Cancel_DoesNotLog` — iptal kayıt oluşturmaz.

Süreçte düzeltilenler: test aboneliğinin çift kayda yol açması (VM zaten kendisi kaydediyor), yüzde sorularının test ayrıştırma sırası ve N-Back sayaç değişmezi (eşleşmesiz cevapsız turlar "doğru ret"tir, sayılmaz).

## 5. Doğrulama

- Debug: 0 uyarı 0 hata · Release (temiz sonrası): 0 uyarı 0 hata
- Testler: **419/419** (414 + 5 yeni)

## 6. Sınırlar

- N-Back sesli harf akışı yerine görsel harf kullanılır (TTS eklenmedi).
- Oturum dakikası gerçek süre üzerinden hesaplanır; N-Back'te tam oturum ~1 dk'dır (minimum 1 dk kaydedilir).
- Görsel inceleme kullanıcıya ait (ekran görüntüsü kısıtı sürüyor).
