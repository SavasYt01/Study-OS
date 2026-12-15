# Implementation Roadmap (Denetim Çıktısı)

- **HEAD:** `7843232`
- **Güncel HEAD:** (bu commit) — Faz 0–17 tamamlandı; güncel durum: `docs/roadmap/PHASE_STATUS.md`
- **Amaç:** Faz 0 bulgularını etki, öncelik, risk ve bağımlılığa göre sıralamak
- **Not:** Bu dosya `docs/roadmap/MASTER_ROADMAP.md` ile birlikte okunur.

---

## 1. Önceliklendirme Ölçütleri

- **Etki:** Öğrencinin gerçek öğrenmesine katkı (1–5)
- **Öncelik:** P0–P4
- **Risk:** Uygulama riski (Düşük/Orta/Yüksek)
- **Bağımlılık:** Önce tamamlanması gereken iş

---

## 2. Sıralı İş Listesi

| Sıra | ID | İş | Etki | Öncelik | Risk | Bağımlılık |
|---|---|---|---|---|---|---|
| 1 | A0 | Denetim ve yol haritası (bu faz) | 5 | P0 | Düşük | — |
| 2 | A1 | DI + servis arayüzleri + merkezi hata yönetimi | 4 | P1 | Orta | A0 |
| 3 | A2 | Birleşik LearningActivity çekirdeği + SRS tek projeksiyon | 5 | P0 | Yüksek | A1 |
| 4 | A3 | StudentContext'i ders/konu bazlı hale getir | 5 | P0 | Orta | A2 |
| 5 | A4 | AI Teaching Session + Answer Evaluator + Learning Recorder | 5 | P0 | Yüksek | A2, A3 |
| 6 | A5 | Teaching Quality: misconception + adaptive difficulty | 5 | P1 | Orta | A4 |
| 7 | A6 | İngilizce A1'i uçtan uca tamamla | 5 | P1 | Orta | A2 |
| 8 | A7 | İngilizce dinleme/konuşma altyapısı (dürüst sınırlarla) | 4 | P2 | Yüksek | A6 |
| 9 | A8 | Yazılım: kod editörü + güvenli code runner + test değerlendirme | 5 | P1 | Yüksek | A2, A1 |
| 10 | A9 | Yazılım proje laboratuvarı | 4 | P2 | Orta | A8 |
| 11 | A10 | TYT Matematik derinleştirme + diğer TYT dersleri | 5 | P1 | Orta | A2 |
| 12 | A11 | AYT içerik yolu | 4 | P2 | Orta | A10 |
| 13 | A12 | Content Center: OCR/altyazı sınırları + onaylı AI çıkarım | 3 | P2 | Orta | A4 |
| 14 | A13 | Planner: deterministik uygulanabilirlik + AI önerisi ayrımı | 4 | P1 | Orta | A2 |
| 15 | A14 | Analytics: gerçek veriden anlamlı çıkarım | 4 | P1 | Düşük | A2 |
| 16 | A15 | UI/UX bütünsel geçiş + erişilebilirlik + performans | 4 | P2 | Düşük | A6, A8, A10 |
| 17 | A16 | Veri bütünlüğü, yedek/geri yükleme sertleştirme | 4 | P1 | Orta | A2 |
| 18 | A17 | Güvenlik/gizlilik denetimi (AI verisi, log, code runner) | 4 | P1 | Orta | A8 |
| 19 | A18 | Dokümantasyon + içerik kalite + sürüm tutarlılığı | 3 | P1 | Düşük | Tümü |
| 20 | A19 | Final QA + release | 5 | P0 | Orta | A1–A18 |

---

## 3. Kritik Yol (Critical Path)

```
A0 → A1 → A2 → A3 → A4 → (A6, A8, A10 paralel) → A13/A14 → A15 → A19
```

- **A2 olmadan** akademileri ayrı ayrı büyütmek üç ayrı öğrenme sistemi doğurur.
- **A4 olmadan** AI öğretmen "sohbet" olarak kalır.
- **A8 olmadan** yazılım akademisi "içerik + quiz" olarak kalır.

---

## 4. Faz Eşlemesi

| Denetim işi | Faz |
|---|---|
| A0 | FAZ 0 |
| A1 | FAZ 1 |
| A2, A3 | FAZ 2 |
| A4 | FAZ 3 |
| A5 | FAZ 4 |
| A6, A7 | FAZ 5–6 |
| A8, A9 | FAZ 7–8 |
| A10, A11 | FAZ 9 |
| A12 | FAZ 10 |
| A13 | FAZ 11 |
| A14 | FAZ 12 |
| A15 | FAZ 13 |
| A16 | FAZ 14 |
| A17 | FAZ 15 |
| A18 | FAZ 16 |
| A19 | FAZ 17 |

---

## 5. Önerilen İlk Hedef

Kullanıcı önerisiyle uyumlu olarak **yalnızca FAZ 0 + FAZ 1** tamamlanmalı:

1. Bu denetim raporu onaylanır.
2. Faz 1'de DI + hata yönetimi + `async void`/catch temizliği yapılır.
3. Build + 567 test korunur, yeni testler eklenir.
4. Faz 2'ye geçmeden kullanıcıya rapor verilir.

Faz 2'ye (birleşik çekirdek) geçiş, Faz 1 doğrulanmadan başlatılmamalıdır.
