# Study OS — Master Roadmap

- **Sürüm:** 0.12.0 (mevcut)
- **HEAD:** `85b8b02` + uncommitted P22-01 çalışma dosyaları — P22-01 tamamlandı; şema v37, 787 test
- **Kaynak denetim:** `docs/audits/STUDY_OS_MASTER_AUDIT.md`
- **Kural:** Her faz sonunda build + test + rapor; kritik hata varsa sonraki faza geçilmez.

## Faz özeti

| Faz | Ad | Amaç | Ana çıktı |
|---|---|---|---|
| 0 | Master Audit | Gerçek durumu doğrula | `docs/audits/*` |
| 1 | Architecture Hardening | DI, hata yönetimi, servis arayüzleri | Test edilebilir çekirdek |
| 2 | Unified Learning Core | Ortak öğrenme geçmişi + mastery + SRS projeksiyonu | Tek veri akışı |
| 3 | AI Teacher Core 2.0 | Öğretim oturumu, bağlam, değerlendirme | Gerçek öğretmen motoru |
| 4 | AI Teaching Quality | Misconception, adaptive difficulty, ders sonu raporu | Kaliteli öğretim |
| 5 | English Academy Foundation | A1 uçtan uca | Çalışan A1 yolu |
| 6 | English Advanced Skills | Dinleme/konuşma/yazma | Dört beceri |
| 7 | Software Academy Foundation | C# yolu + kod uygulama | Kod görevleri |
| 8 | Software Project Lab | Proje tabanlı eğitim | Proje değerlendirme |
| 9 | TYT/AYT Academy | Matematik + diğer dersler | YKS yolu |
| 10 | Smart Content Center | PDF/not/video onaylı çıkarım | Materyal entegrasyonu |
| 11 | Smart Planner 2.0 | Dinamik plan | Gerçek verili plan |
| 12 | Analytics 2.0 | Anlamlı rapor | Öğrenme içgörüsü |
| 13 | Premium UI/UX | Tutarlı, erişilebilir, performanslı | Bütünsel arayüz |
| 14 | Data Integrity & Backup | Yedek/geri yükleme/migration | Güvenilir veri |
| 15 | Security & Privacy | AI verisi, anahtar, dosya, runner | Güvenli sistem |
| 16 | Documentation & Content Quality | Doküman + içerik denetimi | Tutarlı belgeler |
| 17 | Final QA & Release | Senaryolar + release | Yayın |
| 22 | Eğitim Kaynakları Ekosistemi | Ortak kaynak provider’ları + izinli materyal | P22-01 tamam; P22-02+ pending |

## Bağımlılık özeti

```
0 → 1 → 2 ──┬── 3 → 4
            ├── 5 → 6
            ├── 7 → 8
            ├── 9
            ├── 10
            ├── 11
            └── 12
13 her fazda; 14/15/16 sürekli; 17 sonda.
```

## Faz geçiş kuralı

1. O fazın `PLAN.md` kabul kriterleri karşılandı.
2. `dotnet build -c Release` 0 hata.
3. İlgili tüm testler yeşil; yeni testler eklendi.
4. Regresyon: mevcut ekranlar çalışıyor.
5. `TEST_RESULTS.md` ve `ISSUES.md` güncel.
6. Kullanıcıya kısa rapor verildi.

## Güncel durum (2026-12-19)

- **FAZ 0:** TAMAMLANDI (denetim)
- **FAZ 1–6:** TAMAMLANDI (build 0 uyarı/0 hata)
- **FAZ 7:** TAMAMLANDI - Yazılım Vakfı (`SoftwareLabService`, `Phase7SoftwareTests`)
- **FAZ 8:** TAMAMLANDI - Yazılım Proje Laboratuvarı (`SoftwareProjectService`, `SoftwareProjectCatalog`, `CodeEvaluationService`)
- **FAZ 9:** TAMAMLANDI - TYT/AYT Akademi (8 rota, 24 konu, `Phase9TytAytTests`)
- **FAZ 10:** TAMAMLANDI - Smart Content Center (`MaterialReviewService`, v30 `material_drafts`, YouTube mock testleri)
- **FAZ 11:** TAMAMLANDI - Deterministik uygulanabilirlik kontrolü (`EvaluateFeasibilityAsync`)
- **FAZ 12:** TAMAMLANDI - Birleşik etkinlik içgörüsü (`GetActivityInsightsAsync`)
- **FAZ 13:** TAMAMLANDI - UI kalitesi (virtualization, boş durum, erişilebilir ad denetimi)
- **FAZ 14:** TAMAMLANDI - Bozuk yedek davranış testleri
- **FAZ 15:** TAMAMLANDI - `SensitiveDataRedactor`
- **FAZ 16:** TAMAMLANDI - İçerik kalitesi doğrulaması + doküman güncellemeleri
- **FAZ 17:** TAMAMLANDI - Senaryo A–E uçtan uca (`Phase17EndToEndTests`)
- **FAZ 18:** TAMAMLANDI - Gerçek AI öğretmen (`ITutorOrchestrator`, v31–v33, `Phase18AiTutorTests`)
- **FAZ 19:** TAMAMLANDI - İngilizce 2.0 (A1 müfredat çapası, beceri panosu, yanlış kelime SRS, AI yazma sınırı, kalıcı diyalog; v35, `Phase19EnglishTests`)
- **FAZ 20:** TAMAMLANDI - Yazılım 2.0 (rota/önkoşul katmanı, kod koçu incele/açıkla/ipucu, aşamalı analiz statik→Roslyn; v36, `Phase20SoftwareTests`; P20-04 kod çalıştırma kullanıcı kararıyla **ertelendi** — yeniden değerlendirme koşulları backlog'da)
- **FAZ 21:** TAMAMLANDI - TYT/AYT 2.0 (önkoşul, placement, çözüm koçu, wrong-book; v34, `Phase21*Tests`)
- **FAZ 22 / P22-01:** TAMAMLANDI - Ortak provider/registry, kaynak/lisans izi, PDF sayfa citation’ları, AI taslağı/onayı ve prompt-injection koruması; v37, `Phase22ContentProviderTests`
- **Sonuç:** 2026-12-21; Debug/Release build 0 uyarı/0 hata, **787/787 Release test**, şema v37; P22-02+ ve OCR pending
