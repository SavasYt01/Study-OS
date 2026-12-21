# DECISIONS

- **HEAD:** bkz. `git log -1`
- **Güncel durum:** `docs/roadmap/PHASE_STATUS.md` (Faz 0–22 + Sorbil entegrasyonu tamam; şema v38, 828 test)

Mimari ve ürün kararlarının kaydı. Her karar: bağlam, karar, sonuç.

## D-001 — Sıfırdan yazmama

- **Bağlam:** Mevcut uygulama olgun; veri ve migration geçmişi var.
- **Karar:** Proje mevcut haliyle geliştirilecek; çalışan özellikler korunacak.
- **Sonuç:** Yeni ekran/servisler mevcut yapıya entegre edilir.

## D-002 — Eklemeli migration

- **Bağlam:** Kullanıcı verisi ve 25 sürümlük geçmiş var.
- **Karar:** Yeni şema yalnızca eklemeli; `ALTER`/yeni tablo; veri silen migration yok.
- **Sonuç:** Eski DB'ler bozulmadan yükselir.

## D-003 — Offline önce, dürüst sınır

- **Bağlam:** İnternet/ücretli API zorunlu olmamalı.
- **Karar:** Offline kural tabanlı öğretmen her zaman çalışır; LLM olmadığı açıkça belirtilir.
- **Sonuç:** Ollama/harici isteğe bağlı; ücretsiz garanti verilmez.

## D-004 — API anahtarı DPAPI

- **Bağlam:** Harici AI/YouTube anahtarı.
- **Karar:** DPAPI (CurrentUser) + base64; düz metin/log yok.
- **Sonuç:** Cihaz değişince anahtar yeniden girilir.

## D-005 — SRS tek kural

- **Bağlam:** Aralıklı tekrar birden fazla yerde.
- **Karar:** Yazma kuralı `ReviewSchedulingService` (`[1,3,7,14,30]`); durum tabloları korunur.
- **Sonuç:** Faz 2'de tek okuma projeksiyonu eklenecek.

## D-006 — Mastery kanıt tabanlı

- **Bağlam:** "Tamamlandı" yeterli değil.
- **Karar:** `mastery_evidence` + 14 gün pencere + 21 gün regresyon; AI beyanı tek başına yeterli değil.
- **Sonuç:** Mastery deterministik ve test edilebilir.

## D-007 — Birleşik öğrenme çekirdeği (Faz 2)

- **Bağlam:** Akademiler ayrı kayıt tutuyor.
- **Karar:** Tek `LearningActivity` yazma modeli; mevcut tablolar korunur, köprü kurulur.
- **Sonuç:** AI/planner/analytics tek kaynak okur.

## D-008 — AI öğretim oturumu (Faz 3)

- **Bağlam:** AI şu an sohbet.
- **Karar:** TeachingSession durum makinesi + AnswerEvaluator + LearningRecorder.
- **Sonuç:** AI ders yönetir; her adım kalıcı.

## D-009 — Kod çalıştırma güvenliği (Faz 7/8)

- **Bağlam:** Kullanıcı kodu çalıştırma talebi.
- **Karar:** Sandbox olmadan code runner yayınlanmaz; süre/kaynak/ağ limiti.
- **Sonuç:** Güvenlik önce; özellik sonra.

## D-010 — Sahte tamamlanma yasağı

- **Bağlam:** Ürün güveni.
- **Karar:** Kod + test + gerçek veri yoksa özellik "tamamlandı" sayılmaz.
- **Sonuç:** Raporlar dürüst etiket kullanır.

## D-011 — Faz sırası

- **Bağlam:** Bağımlılıklar.
- **Karar:** 0→1→2→3→4, sonra akademiler paralel; 13/14/15/16 sürekli; 17 sonda.
- **Sonuç:** Kontrolsüz toplu değişiklik yok.

## D-012 — İlk hedef yalnızca Faz 0 + Faz 1

- **Bağlam:** Kullanıcı önerisi.
- **Karar:** Önce denetim + mimari sertleştirme; Faz 2 kullanıcı onayıyla.
- **Sonuç:** Risk erken kontrol altına alınır.

## D-013 — Sorbil kapsam dışı (TERSİNE ÇEVRİLDİ — 2026-12-21)

- **Bağlam:** Ürün kararı.
- **Önceki karar:** Sorbil entegrasyonu yapılmayacak.
- **Durum:** **GEÇERSİZ KILINDI** — 2026-12-21 kullanıcı onayıyla tersine çevrildi; yerine bkz. **D-017**.

## D-014 — AI verisi sınırlı bağlam

- **Bağlam:** Gizlilik.
- **Karar:** Tüm DB gönderilmez; ilgili konuya göre özet bağlam.
- **Sonuç:** Faz 2/3'te ContextBuilder bunu uygular.

## D-015 — Kaynak ekosisteminde izin ve doğrulama ilkeleri (P22, 2026-12-21)

- **Bağlam:** 40–50 eğitim sitesinin Study OS'a bağlanması talebi.
- **Karar:** Sahte API/scraper yazılmaz; yalnızca doğrulanmış resmî metadata, kullanıcı dosyası veya link-only kullanılır. Lisans bilinmiyorsa fail-closed; içerik ancak kullanıcı onayından sonra müfredata girer.
- **Sonuç:** `IEducationSourceProvider` + capability modeli; freeCodeCamp metadata, Microsoft Learn/YazBel link-only; doğrulanamayan siteler kataloğa alınmaz.

## D-016 — Kod çalıştırma erteleme (P20-04, 2026-12-21)

- **Bağlam:** Kullanıcı kodu çalıştırma talebi; güvenli sandbox izolasyonu yeterli bulunmadı.
- **Karar:** Runner etkinleştirilmedi; statik → Roslyn denetimi (P20-03) korunur.
- **Sonuç:** Yeniden değerlendirme koşulları ACCEPTANCE_CRITERIA/backlog'da; özellik tamamlanmış gibi belgelenmez.

## D-017 — Sorbil Premium entegrasyonu (2026-12-21)

- **Bağlam:** Kullanıcı Sorbil Premium yıllık üyeliğine sahip; Sorbil'i İngilizce/yazılım/kişisel gelişim/kurumsal için ana harici eğitim platformu yapmak istiyor. D-013 bu kararla tersine çevrilmiştir.
- **Karar:** Mevcut P22 provider/capability mimarisi genişletilir; Sorbil için paralel provider sistemi kurulmaz. Kapsam: Sorbil Merkezi + manuel üyelik/kurs/etkinlik kaydı + kullanıcı onaylı kurs eşleştirme + dashboard/planner entegrasyonu + rota bazlı geri alınabilir pasifleştirme. Resmî API/dışa aktarma yalnızca Sorbil izin verirse eklenir; scraping, oturum/çerez/token kaydı ve içerik kopyalama yasaktır. TYT/AYT akademisi ve tüm yerel veriler korunur; harici kurs tamamlanması yerel ustalığı otomatik tamamlamaz. Varsayılan davranış değişmez.
- **Sonuç:** Şema v38 (eklemeli); mock provider testleri, gerçek ağ testi yok; main'e push yalnızca açık kullanıcı istemiyle.
