# P22-01 — Kaynak → Taslak → Onay Altyapısı

**Durum:** Uygulandı (uncommitted çalışma dosyaları)  
**Şema:** v37  
**Doğrulama:** Debug/Release build 0 uyarı/0 hata; 799/799 Release testi (P22-00 gerçek repo doğrulaması 2026 çalışma oturumu)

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
- P22-02+ resmî API ve site katalogları henüz etkinleştirilmedi; doğrulanmamış scraping yazılmadı.
- Prompt-injection heuristiği tam bir güvenlik duvarı değildir; kullanıcı incelemesi ve citation zorunludur.
- Commit/push yapılmadı; önceki kullanıcı değişiklikleri korunmuştur.
