# Feature Completeness Matrix

- **HEAD:** `85b8b02` + uncommitted P22-01 çalışma dosyaları
- **Güncel HEAD:** P22-01 tamamlandı; güncel durum: `docs/roadmap/PHASE_STATUS.md`
- **Tarih:** 2026-12-21
- **Kod:** kaynak dosyada sınıf/metot var mı
- **UI:** ekran/buton bağlı mı
- **Veri:** kalıcı SQLite kaydı üretiyor mu
- **Test:** otomatik test var mı

Durum etiketleri: **DOĞRULANDI**, **ÇALIŞIYOR**, **EKSİK**, **SADECE UI**, **DÜZELTİLMELİ**, **TEST EDİLMEDİ**

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| Offline AI sağlayıcı | Var | Var | `ai_interactions` | Var | DOĞRULANDI | Anahtar kelime tabanlı; LLM değil, böyle etiketli |
| Ollama sağlayıcı | Var | Var (Ayarlar) | `ai_interactions` | Var (mock) | DOĞRULANDI | Canlı model TEST EDİLMEDİ |
| Harici OpenAI uyumlu | Var | Var (Ayarlar) | `ai_interactions` | Var (mock) | DOĞRULANDI | Canlı API TEST EDİLMEDİ |
| AI sağlayıcı fallback | Var | Var | — | Var | DOĞRULANDI | Hata offline'a döner |
| AI ders oturumu | Yok | Yok | — | — | EKSİK | Sadece sohbet |
| AI cevap değerlendirme | Yok | Yok | — | — | EKSİK | Deterministik quiz değerlendirmesi ayrı |
| Misconception motoru | Yok | Yok | — | — | EKSİK | — |
| AI → öğrenme kaydı | Kısmi | — | `ai_interactions` | — | EKSİK | mastery/history bağı yok |
| Ders oturumu (`learning_sessions`) | Var | Var | Var | Var | DOĞRULANDI | `LearningSessionTests` |
| Kanıt tabanlı mastery | Var | Var | Var | Var | DOĞRULANDI | 14 gün pencere, 21 gün regresyon |
| Mastery doğrulama | Var | Var | Var | Var | DOĞRULANDI | `MasteryVerificationTests` |
| Günlük/aylık geçmiş | Var | Var (Analytics) | Var | Var | DOĞRULANDI | `LearningHistoryTests` |
| Konu gelişim raporu | Var | Var | Var | Var | DOĞRULANDI | Veri yoksa null |
| Birleşik LearningActivity | Yok | — | — | — | EKSİK | Faz 2 hedefi |
| İngilizce A1 (18 konu) | Var | Var | Var | Var | DOĞRULANDI | İçerik kataloğu |
| İngilizce A2 (8 konu) | Var | Var | Var | Var | DOĞRULANDI | — |
| Kelime + SRS | Var | Var | Var | Var | DOĞRULANDI | `VocabularyService` |
| Düzensiz fiiller | Var | Var | Var | Var | DOĞRULANDI | v11 |
| Okuma + sorular | Var | Var | Var | Var | DOĞRULANDI | v11 |
| Yazma kontrolü | Var | Var | `english_skill_events` | Var | ÇALIŞIYOR | Kural tabanlı, anlam değil |
| Konuşma | Var | Var | `english_skill_events` | Var | EKSİK | Metin tabanlı |
| Dinleme etkinliği | Kısmi (TTS) | Kısmi | — | Kısmi | EKSİK | Soru/etkinlik yok |
| Telaffuz değerlendirme | Yok | Yok | — | — | EKSİK | — |
| Günlük dinamik İngilizce dersi | Yok | Yok | — | — | EKSİK | — |
| C# yolu (12 konu) | Var | Var | Var | Var | DOĞRULANDI | — |
| Web yolu (8 konu) | Var | Var | Var | Var | DOĞRULANDI | — |
| Algoritma laboratuvarı | Var | Var | `lab_progress/attempts` | Var | DOĞRULANDI | — |
| Kod editörü | Yok | Yok | — | — | EKSİK | — |
| Kod derleme/çalıştırma | Yok | Yok | — | — | EKSİK | — |
| Otomatik kod testi | Yok | Yok | — | — | EKSİK | — |
| Python yolu | Yok | Yok | — | — | EKSİK | — |
| Oyun geliştirme yolu | Yok | Yok | — | — | EKSİK | — |
| Proje tabanlı eğitim | Yok | Yok | — | — | EKSİK | — |
| TYT Matematik (15 konu) | Var | Var | Var | Var | ÇALIŞIYOR | Diğer dersler yok |
| Diğer TYT dersleri | Yok | — | — | — | EKSİK | Türkçe/Geometri/Fizik/Kimya/Biyoloji/Tarih/Coğrafya |
| AYT | Yok | — | — | — | EKSİK | — |
| Soru bankası | Var | Var | `questions/attempts` | Var | DOĞRULANDI | — |
| Deneme + analiz | Var | Var | `exam_results` | Var | DOĞRULANDI | — |
| Yanlış soru defteri | Var | Var | `question_errors` + v10 | Var | DOĞRULANDI | Faz 2 tamam |
| Yanlış nedeni otomatik sınıflama | Yok | Kısmi (seçim) | `error_reason` | Var | EKSİK | Kullanıcı seçer; otomatik yok |
| Süreli test | Var | Var | `duration_seconds` | Var | ÇALIŞIYOR | v23 |
| PDF metin çıkarma | Var | Var | — | Var | DOĞRULANDI | PdfPig |
| Taranmış PDF tespiti | Var | Var | — | Var | DOĞRULANDI | Dürüst boş mesaj |
| OCR | Yok | — | — | — | EKSİK | — |
| PDF materyal üretimi | Var | Var | Var | Var | DOĞRULANDI | — |
| PDF annotations/bookmarks | Var | Var | v13 | Var | DOĞRULANDI | — |
| YouTube arama | Var | Var | — | Var (parser) | ÇALIŞIYOR | API anahtarı gerekir |
| YouTube video notu | Var | Var | v16 | Var | DOĞRULANDI | — |
| Altyazı işleme | Yok | — | — | — | EKSİK | — |
| Notlar | Var | Var | v17 | Var | DOĞRULANDI | — |
| Okuma takibi | Var | Var | v17 | Var | DOĞRULANDI | — |
| Günlük plan önerisi | Var | Var | Var | Var | DOĞRULANDI | Gerçek SRS verisi |
| Haftalık değerlendirme | Var | Var | Var | Var | DOĞRULANDI | — |
| Dinamik yeniden planlama | Var | Var | Var | Var | DOĞRULANDI | Önizleme + uygula |
| Haftalık plan blokları | Var | Var | v19 | Var | DOĞRULANDI | — |
| Plan şablonları | Var | Var | v21 | Var | DOĞRULANDI | — |
| Analytics sekmeleri | Var | Var | Var | Var | DOĞRULANDI | analysis/coach/exams/material/history |
| AI coach özeti | Var | Var | Var | Var | ÇALIŞIYOR | Kural tabanlı, gerçek veri |
| Dashboard günlük görev | Var | Var | `daily_missions` | Var | DOĞRULANDI | — |
| Dashboard öğrenme alanları | Var | Var | Var | Var | DOĞRULANDI | — |
| Yedek (DB) | Var | Var | — | Var | DOĞRULANDI | — |
| Tam yedek (manifest+ek) | Var | Var | — | Var | DOĞRULANDI | SHA-256 manifest |
| Geri yükleme | Var | Var | — | Var | DOĞRULANDI | Eski DB-only uyumlu |
| DPAPI API anahtarı | Var | Var | `app_settings` | Var | DOĞRULANDI | — |
| Ek görsel doğrulama | Var | Var | — | Var | DOĞRULANDI | magic-byte |
| Tasarım tokenları | Var | Var | — | Var | DOĞRULANDI | `DesignTokenTests` |
| Responsive layout | Var | Var | — | Var | DOĞRULANDI | `ResponsiveLayoutTests` |
| Erişilebilirlik (klavye/odak) | Kısmi | Kısmi | — | Yok | TEST EDİLMEDİ | — |
| UI performans/virtualization | Kısmi | Kısmi | — | Yok | TEST EDİLMEDİ | — |
| Kod çalıştırma sandbox | Yok | — | — | — | EKSİK | Eklendiğinde zorunlu |
| Onboarding | Var | Var | Var | Var | DOĞRULANDI | `OnboardingFlowTests` |
| Alışkanlıklar | Var | Var | v14 | Var | DOĞRULANDI | — |
| Hatırlatıcılar | Var | Var | v14 | Var | DOĞRULANDI | — |
| Odak odası | Var | Var | Var | Var | DOĞRULANDI | — |
| Zihin antrenmanı | Var | Var | v18 | Var | DOĞRULANDI | — |
| Başarımlar | Var | Var | Var | Var | DOĞRULANDI | — |
| P22-01 ortak kaynak provider/registry | Var | Kısmi (link katalog) | `resource_catalog`, health | Var | DOĞRULANDI | Link-only import sahte değildir; P22-02+ API'leri pending |
| P22-01 lisans/hash/permission izi | Var | Var (kaynak kataloğu) | v37 | Var | DOĞRULANDI | Bilinmeyen lisans/eksik onay fail-closed |
| P22-01 PDF sayfa/citation izi | Var | Var (PDF + taslak ekranı) | v37 | Var | DOĞRULANDI | OCR hâlâ yok |
| P22-01 AI taslağı + kullanıcı onayı | Var | Var (PDF/Analytics) | `material_drafts` | Var (mock) | DOĞRULANDI | Harici AI açık onayı ve citation doğrulaması |
| P22-01 prompt-injection/AI öğretmen bağlamı | Var | Var | `content_topic_notes` | Var | DOĞRULANDI | Onaylanmadan bağlam değişmez |

## Özet sayım

- **DOĞRULANDI:** 45+
- **ÇALIŞIYOR:** 6
- **EKSİK:** 20+
- **SADECE UI:** 0 (tespit edilmedi; tüm ekranların veri bağı var)
- **TEST EDİLMEDİ:** 3
- **DÜZELTİLMELİ:** dokümantasyon ve bir test uyarısı

> Not: "SADECE UI" tespit edilmedi. Ancak AI Teacher ekranı işlevsel olarak
> "soru-cevap"tır; öğretmen akışı bekleniyorsa EKSİK sayılmalıdır.
