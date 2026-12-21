# P22-01 — Kaynak → Taslak → Onay Altyapısı

**Durum:** Uygulandı ve commit'lendi (`f507d3c`)  
**Şema:** v37  
**Doğrulama:** Debug/Release build 0 uyarı/0 hata; 809/809 Release testi (HEAD `f507d3c`, push edildi)

## Akış

```text
PDF / TXT / MD / metin / metadata
  -> kaynak metadata + lisans/izin izi
  -> sayfa bazlı çıkarım + SHA-256 + security scan
  -> deterministic veya doğrulanmış AI taslağı
  -> pending material_drafts + sayfa/citation kayıtları
  -> kullanıcı düzenleme / onay / red
  -> append-only content_topic_notes + AI öğretmen bağlamı
```

Onaylanmamış içerik kalıcı müfredatı değiştirmez. AI çıktısı otomatik onaylanmaz; answer key doğrulanmamış olarak etiketlenir.

## Ana bileşenler

- `Services/EducationSourceProviders.cs`: `IEducationSourceProvider`, `SourceCapabilities`, registry, health, link-only provider ve duplicate normalizasyonu.
- `Services/EducationSourceCatalogService.cs`: resource metadata kaydı, fail-closed lisans izinleri ve transaction’lı duplicate/bağlantı akışı.
- `Services/Learning/PdfMaterialAnalyzer.cs` + `StudyMaterialGenerator.cs`: sayfa referanslarını koruyan deterministic üretim.
- `Services/Learning/SourceMaterialDraftService.cs`: PDF/TXT/MD/metin taslağı, yapılandırılmış AI, JSON/citation doğrulaması ve fallback.
- `Services/Learning/SourceTopicSuggestionService.cs`: yalnızca mevcut müfredat konularından öneri.
- `Services/Learning/UntrustedContentGuard.cs`: güvenilmez metin sınırları ve prompt-injection heuristiği.
- `Services/MaterialReviewService.cs`: pending draft, düzenleme, güvenlik blokları ve onay transaction’ı.
- `ViewModels/PdfWorkspaceViewModel.cs` + `MaterialStudyViewModel.cs`: üretim, harici AI onayı, taslak seçme/düzenleme/onay UI’sı.

## Veritabanı

v37 eklemeli migration:

- `resource_catalog`: lisans URL/hash, saklama/yeniden dağıtım izinleri, provider ID, capabilities, lisans onayı.
- `material_drafts`: kaynak/üretici/lisans/güvenlik metadata’sı ve kullanıcı düzenlenmiş gövde.
- `material_source_pages`, `material_citations`, `source_provider_health` tabloları.

Eski lisans alanı boşsa `Unknown` yapılır; saklama/yeniden dağıtım izni açık lisans onayı olmadan verilemez.

## Test kanıtı

`tests/StudyOS.Tests/Phase22ContentProviderTests.cs` (24 test):

- gerçek metinli PDF ile uçtan uca senaryo: PDF -> analiz + sayfa/kaynak izi -> pending taslak -> kullanıcı onayı -> müfredat + AI öğretmen bağlamı + öğrenme kaydı (`PdfTestFiles.WriteTextPdf` helper'ı ile; `CreatePdfDraftAsync` ilk kez gerçek dosya üzerinden test edilir)

- provider hata izolasyonu ve link-only import davranışı
- normalized URL/duplicate kuralları
- lisans metadata ve explicit permission onayı
- sayfa referansları ve citation rollback
- prompt-injection blokları ve kullanıcı düzenlemesi
- onay sonrası AI öğretmen bağlamı
- harici AI onayı, geçerli/geçersiz citation fallback
- TXT import ve mevcut müfredattan konu önerisi
- v36 → v37 eklemeli migration ve idempotency

## Kalan sınırlar / sonraki iş

- OCR yok; taranmış sayfalar `ocr_required` olarak kalır.
- P22-02 tamamlandı: freeCodeCamp GraphQL metadata sağlayıcısı + Microsoft Learn/YazBel link-only provider'ları ve 41 kaynak katalog etkin; detay `EDUCATION_SOURCE_PROVIDER_MATRIX.md`. Kalan: OCR, AnkiConnect, Python yolu, doğrulanamayan sitelerin tekil doğrulaması; doğrulanmamış scraping yazılmaz.
- Prompt-injection heuristiği tam bir güvenlik duvarı değildir; kullanıcı incelemesi ve citation zorunludur.
- Commit `f507d3c` ile push edildi (2026-12-21); önceki kullanıcı değişiklikleri korunmuştur.
