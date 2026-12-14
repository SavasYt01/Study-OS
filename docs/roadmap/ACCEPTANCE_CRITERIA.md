# ACCEPTANCE CRITERIA

- **HEAD:** `7843232`
- Her faz için ölçülebilir kabul kriterleri.

## Genel (her faz)

- [ ] `dotnet build -c Release` → 0 hata, 0 uyarı (hedef)
- [ ] `dotnet test -c Release` → tümü yeşil, yeni testler dahil
- [ ] Mevcut veritabanı silinmez; migration eklemeli
- [ ] Mevcut ekranlar çalışır (WpfViewLoadTests / UiFlowRegressionTests)
- [ ] Dokümantasyon kodla tutarlı (`docs/roadmap/phases/...` güncel)
- [ ] Gerçek olmayan tamamlanma raporu yok

## FAZ 0 — Master Audit

- [x] Tüm temel modüller incelendi
- [x] Çalışan / eksik ayrıldı
- [x] Build + test doğrulandı
- [x] Riskler ve bağımlılıklar çıkarıldı
- [x] `docs/audits/*` üretildi

## FAZ 1 — Architecture Hardening

- [ ] Servis arayüzleri eklendi (LearningHistory, StudentContext, ReviewScheduler, Plan)
- [ ] Kompozisyon kökü (DI veya factory) tek yerde
- [ ] Merkezi hata raporlama; sessiz `catch` yok (kritik yollarda)
- [ ] `async void` yalnızca event handler
- [ ] `xUnit1031` uyarısı giderildi
- [ ] Şema değişmedi
- [ ] 567 test + yeni testler yeşil

## FAZ 2 — Unified Learning Core

- [ ] Tek `LearningActivity` yazma modeli
- [ ] Akademi etkinlikleri aynı modelle kaydedilir
- [ ] Duplicate kayıt engellenir
- [ ] `TopicMastery` tek okuma noktası
- [ ] SRS tek projeksiyon; yazma `ReviewSchedulingService`
- [ ] Uygulama yeniden açılınca veri korunur
- [ ] Migration + repository testleri

## FAZ 3 — AI Teacher Core 2.0

- [ ] TeachingSession yaşam döngüsü DB'de
- [ ] ContextBuilder ders/konu bazlı ve sınırlı
- [ ] AnswerEvaluator yapılandırılmış sonuç
- [ ] AI etkileşimi öğrenme kaydına bağlı
- [ ] Offline gerçek LLM gibi sunulmuyor
- [ ] Sağlayıcı hatası uygulamayı çökertmiyor

## FAZ 4 — Teaching Quality

- [ ] Misconception kaydı (`LearningEvidence`)
- [ ] Adaptive difficulty yeterli kanıtla
- [ ] Ders sonu raporu yapılandırılmış

## FAZ 5–6 — English

- [ ] A1 uçtan uca (18 konu) çalışır
- [ ] Kelime SRS çekirdeğe bağlı
- [ ] Dinleme etkinliği + soru
- [ ] Konuşma gerçek yeteneği dürüst gösterir

## FAZ 7–8 — Software

- [ ] C# yolu kod görevleriyle
- [ ] Güvenli code runner (süre/kaynak/ağ limiti)
- [ ] Otomatik test değerlendirme
- [ ] Proje takibi + mastery etkisi

## FAZ 9 — TYT/AYT

- [ ] TYT Matematik temel yolu
- [ ] Diğer TYT dersleri (doğrulanmış müfredat)
- [ ] Yanlış analizi sınıflandırma
- [ ] Tekrar önerisi

## FAZ 10 — Content Center

- [ ] PDF metin + onaylı çıkarım
- [ ] Taranmış PDF dürüst bildirim
- [ ] Video/not derse bağlanır
- [ ] Kullanıcı onayı olmadan müfredata ekleme yok

## FAZ 11 — Planner

- [ ] Günlük plan gerçek veriden
- [ ] Haftalık denge
- [ ] Dinamik yeniden planlama
- [ ] AI + deterministik kontrol ayrımı

## FAZ 12 — Analytics

- [ ] Raporlar SQLite'tan
- [ ] Tarih aralıkları doğru
- [ ] Sahte veri yok
- [ ] AI yorumu gerçek veriye dayalı

## FAZ 13 — UI/UX

- [ ] Tutarlı tasarım
- [ ] Boş/hata durumları
- [ ] Klavye erişimi
- [ ] Performans (virtualization)

## FAZ 14 — Data Integrity

- [ ] Yedek + doğrulama
- [ ] Restore testi
- [ ] Hatalı yedek mevcut veriyi bozmaz
- [ ] Migration sıralı/tekrarlanabilir/test

## FAZ 15 — Security

- [ ] API anahtarı korumalı
- [ ] Hassas veri loglanmıyor
- [ ] Dosya doğrulama
- [ ] Code runner izolasyonu

## FAZ 16 — Documentation

- [ ] README/CHANGELOG/sürüm/test uyumlu
- [ ] İçerik kaynağı + seviye + ön koşul
- [ ] Hatalı içerik tespiti

## FAZ 17 — Final QA

- [ ] Senaryo A–E geçer
- [ ] Release build
- [ ] Test raporu
- [ ] Bilinen sorunlar belgeli
