# Feature Completeness Matrix

- **HEAD:** bkz. `git log -1` — Faz 0–22 + Sorbil entegrasyonu; şema v38, 828 test
- **Tarih:** 2026-12-21
- **Kod:** kaynak dosyada sınıf/metot var mı
- **UI:** ekran/buton bağlı mı
- **Veri:** kalıcı SQLite kaydı üretiyor mu
- **Test:** otomatik test var mı

Durum etiketleri: **DOĞRULANDI**, **ÇALIŞIYOR**, **EKSİK**, **SADECE UI**, **TEST EDİLMEDİ**, **ERTELENDİ**

> Not: Bu matris 2026-12-21'de gerçek koda göre yeniden yazıldı; önceki sürümde Faz 2–22 ile tamamlanan birçok özellik yanlışlıkla EKSİK işaretliydi. Faz kanıtları: `docs/roadmap/PHASE_STATUS.md`.

## AI Öğretmen

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| Offline AI sağlayıcı | Var | Var | `ai_interactions` | Var | DOĞRULANDI | Kural tabanlı; LLM değil, böyle etiketli |
| Ollama sağlayıcı | Var | Var (Ayarlar) | `ai_interactions` | Var (mock) | DOĞRULANDI | Canlı model TEST EDİLMEDİ |
| Harici OpenAI uyumlu | Var | Var (Ayarlar) | `ai_interactions` | Var (mock) | DOĞRULANDI | Canlı API TEST EDİLMEDİ; DPAPI anahtar |
| AI sağlayıcı fallback | Var | Var | — | Var | DOĞRULANDI | Hata offline'a döner, FallbackReason görünür |
| Rehberli AI ders oturumu | Var | Var | `teaching_sessions/turns/evaluations` (v27) | Var | DOĞRULANDI | Faz 3; `TeachingSessionService` |
| Uyarlanabilir zorluk + misconception | Var | Var | Gerçek ustalık/doğruluk geçmişi | Var | DOĞRULANDI | Faz 4 |
| AI cevap değerlendirme | Var | Var | `teaching_evaluations` | Var | DOĞRULANDI | Deterministik; quiz kararı modele verilmez |
| Çok turlu sohbet + hafıza | Var | Var | `ai_chat_sessions`, `student_memory_notes` (v33) | Var | DOĞRULANDI | Faz 18; kaynaklı hafıza notları |
| AI → öğrenme kaydı | Var | — | `learning_activities` (`ai_answer`) | Var | DOĞRULANDI | V26 birleşik akış; mastery'ye doğrudan katkı vermez |

## Öğrenme Çekirdeği

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| Ders oturumu (`learning_sessions`) | Var | Var | Var | Var | DOĞRULANDI | `LearningSessionTests` |
| Kanıt tabanlı mastery | Var | Var | `mastery_evidence` | Var | DOĞRULANDI | 14 gün pencere, 21 gün regresyon |
| Birleşik LearningActivity | Var | — | `learning_activities` (v26) | Var | DOĞRULANDI | Faz 2; tek yazma modeli |
| Günlük/aylık geçmiş + içgörü | Var | Var (Analytics) | Var | Var | DOĞRULANDI | 7 gün karşılaştırması (Faz 12) |
| SRS / aralıklı tekrar | Var | Var | 4 durum tablosu + scheduler | Var | ÇALIŞIYOR | `[1,3,7,14,30]` kuralı; durumlar tek projeksiyonda değil |

## İngilizce

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| A1 müfredatı (18 konu) | Var | Var | Var | Var | DOĞRULANDI | `ingilizce-a1` rotası |
| A2 müfredatı (8 konu) | Var | Var | Var | Var | DOĞRULANDI | `ingilizce-a2` rotası |
| Günlük dinamik ders + müfredat çapası | Var | Var | `english_lesson_runs` (v28/v35) | Var | DOĞRULANDI | Faz 5 + P19-02; ilk öğrenilmemiş konuya çapa |
| Kelime + SRS | Var | Var | `flashcards` | Var | DOĞRULANDI | `VocabularyService` |
| Düzensiz fiiller | Var | Var | Var | Var | DOĞRULANDI | — |
| Okuma + sorular | Var | Var | Var | Var | DOĞRULANDI | — |
| Beceri panosu (6 beceri) | Var | Var | `english_skill_events` | Var | DOĞRULANDI | P19-01; beceriler ayrıştırılır |
| Yanlış kelime SRS | Var | Var | `english_wrong_words` | Var | DOĞRULANDI | P19-05; `wrongword:` kuyruğu |
| Yazma kontrolü | Var | Var | `english_skill_events` | Var | ÇALIŞIYOR | Kural tabanlı; anlam kesin hükmü değil |
| Konuşma | Var | Var | `english_skill_events` | Var | ÇALIŞIYOR | Metin tabanlı kalıp kontrolü |
| Dinleme (TTS diktation) | Var | Var | `english_skill_events` | Var | ÇALIŞIYOR | Telaffuz/akıcılık ölçülmez |
| Kalıcı diyalog | Var | Var | `english_dialogue_state` | Var | DOĞRULANDI | P19-04; A1 sabit senaryo |
| Telaffuz değerlendirmesi / STT | Yok | — | — | — | EKSİK | Mikrofon/STT yok |

## Yazılım

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| C# yolu (12 konu) + önkoşul katmanı | Var | Var | Var | Var | DOĞRULANDI | P20-01 `SoftwareRouteService` |
| Web yolu (8 konu) | Var | Var | Var | Var | DOĞRULANDI | — |
| Algoritma laboratuvarı | Var | Var | `lab_progress/attempts` | Var | DOĞRULANDI | Faz 7 |
| Proje laboratuvarı | Var | Var | Proje kayıtları | Var | DOĞRULANDI | Faz 8 `SoftwareProjectService` |
| Kod koçu (ipucu/açıklama/inceleme) | Var | Var | `code_attempts` | Var | DOĞRULANDI | P20-02; çözüm baştan açılmaz |
| Aşamalı kod denetimi | Var | Var | `code_attempts.analysis_stage` (v36) | Var | DOĞRULANDI | P20-03; statik → Roslyn sözdizimi → derleme denetimi |
| Kod editörü (zengin) | Yok | Kısmi (düz metin) | — | — | EKSİK | Sözdizimi renklendirme yok |
| Kod çalıştırma / sandbox runner | Yok | — | — | — | ERTELENDİ | P20-04 kullanıcı kararı (2026-12-21); güvenli izolasyon şart |
| Otomatik kod testi çalıştırma | Yok | — | — | — | EKSİK | Desen tabanlı kontroller |
| Python öğrenme yolu | Kaynak var | — | — | — | EKSİK | Katalog/sağlayıcılarda Python kaynakları var; ayrı track yok |
| Oyun geliştirme yolu | Yok | — | — | — | EKSİK | — |

## TYT/AYT

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| TYT Matematik (15 konu) | Var | Var | Var | Var | DOĞRULANDI | `tyt-matematik` rotası |
| 8 yeni rota (Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya, AYT Matematik) | Var | Var | 24 konu/soru/alıştırma | Var | DOĞRULANDI | Faz 9 `Phase9TytAytTests` |
| Önkoşul modeli | Var | Var | `content_topics.prerequisites` | Var | DOĞRULANDI | P21-01 |
| Placement (ölçme-first başlangıç) | Var | Var | `topic_progress` + `review_history` | Var | DOĞRULANDI | P21-02 |
| Adım adım çözüm koçu | Var | Var | — | Var | DOĞRULANDI | P21-03; çözüm baştan verilmez |
| Wrong-book analizi (tür/konu) | Var | Var | v34 alanları | Var | DOĞRULANDI | P21-04 |
| Felsefe/Din Kültürü ve diğer AYT dalları | Yok | — | — | — | EKSİK | Henüz eklenmedi |

## Soru, Deneme ve Yanlış Defteri

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| Soru bankası | Var | Var | `questions/attempts` | Var | DOĞRULANDI | — |
| Deneme + analiz | Var | Var | `exam_results` | Var | DOĞRULANDI | `ExamAnalyticsTests` |
| Yanlış soru defteri + fotoğraf | Var | Var | `question_errors` + ekler | Var | DOĞRULANDI | — |
| Hata nedeni | Var | Var (kullanıcı seçimi) | `error_reason` | Var | DOĞRULANDI | Otomatik sınıflandırma yok |
| Süreli test | Var | Var | `duration_seconds` | Var | DOĞRULANDI | — |

## İçerik, PDF ve Materyal

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| PDF metin çıkarma | Var | Var | — | Var | DOĞRULANDI | PdfPig |
| Taranmış PDF tespiti | Var | Var | — | Var | DOĞRULANDI | Dürüst boş/`ocr_required` mesajı |
| OCR | Yok | — | — | — | EKSİK | Ayrı faz olarak planlanmalı |
| PDF annotations/bookmarks | Var | Var | v13 | Var | DOĞRULANDI | — |
| PDF sayfa/citation izi | Var | Var | `material_source_pages`, `material_citations` (v37) | Var | DOĞRULANDI | P22-01; SHA-256 sayfa hash'leri |
| Materyal taslak → onay | Var | Var | `material_drafts` (v30/v37) | Var | DOĞRULANDI | Onaylanmadan müfredata girmez |
| YouTube arama | Var | Var | — | Var (mock) | ÇALIŞIYOR | API anahtarı/kota gerekir; canlı test yok |
| YouTube video notu | Var | Var | v16 | Var | DOĞRULANDI | — |
| Altyazı işleme | Yok | — | — | — | EKSİK | — |
| Notlar / okuma takibi | Var | Var | v17 | Var | DOĞRULANDI | — |

## Planlama ve Analytics

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| Günlük plan önerisi | Var | Var | Gerçek SRS verisi | Var | DOĞRULANDI | — |
| Uygulanabilirlik kontrolü | Var | Var | Çakışma/kapasite kuralları | Var | DOĞRULANDI | Faz 11; engellenen blok uygulanmaz |
| Haftalık değerlendirme + bloklar + şablonlar | Var | Var | v19/v21 | Var | DOĞRULANDI | — |
| Sayaçlı çalışma oturumları | Var | Var | `study_sessions` | Var | DOĞRULANDI | Transaction'lı başlangıç (bug düzeltmesi) |
| Analytics sekmeleri | Var | Var | Var | Var | DOĞRULANDI | analysis/coach/exams/material/history |
| AI coach özeti | Var | Var | Gerçek veri | Var | ÇALIŞIYOR | Kural tabanlı |
| Dashboard görevleri | Var | Var | `daily_missions` | Var | DOĞRULANDI | — |

## Yedekleme, Güvenlik ve UI

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| Yedek (DB) + tam ZIP + manifest | Var | Var | SHA-256 manifest | Var | DOĞRULANDI | Faz 14 + referanssız ek raporlaması |
| Geri yükleme + koruyucu yedek | Var | Var | Atomik değişim + rollback | Var | DOĞRULANDI | Bozuk paket hedefe dokunmaz |
| DPAPI API anahtarı | Var | Var | `app_settings` | Var | DOĞRULANDI | Çözülemeyen kayıt fail-closed hata verir |
| Hassas veri maskeleme | Var | — | `app_errors` | Var | DOĞRULANDI | `SensitiveDataRedactor` (Faz 15) |
| Ek görsel doğrulama | Var | — | magic-byte | Var | DOĞRULANDI | — |
| Tasarım tokenları / responsive | Var | Var | — | Var | DOĞRULANDI | `DesignTokenTests`, `ResponsiveLayoutTests` |
| Virtualization | Var | Var | — | Var | DOĞRULANDI | Faz 13 Analytics/ResourceCatalog |
| Erişilebilirlik (klavye/odak) | Kısmi | Kısmi | — | Kısmi | TEST EDİLMEDİ | İkon düğme ad denetimi var; tam klavye akışı test edilmedi |
| Onboarding | Var | Var | Var | Var | DOĞRULANDI | `OnboardingFlowTests` |
| Alışkanlıklar / Hatırlatıcılar / Odak odası | Var | Var | v14 | Var | DOĞRULANDI | — |
| Başarımlar / Zihin antrenmanı | Var | Var | v18 | Var | DOĞRULANDI | — |

## Eğitim Kaynakları Ekosistemi (P22)

| Özellik | Kod | UI | Veri | Test | Durum | Not |
|---|---|---|---|---|---|---|
| Ortak provider sözleşmesi + registry | Var | Kısmi | `source_provider_health` | Var | DOĞRULANDI | Hata izolasyonu; link-only sahte import üretmez |
| Lisans/hash/permission izi (fail-closed) | Var | Var | v37 `resource_catalog` | Var | DOĞRULANDI | Bilinmeyen lisans/eksik onay izin vermez |
| AI taslağı + kullanıcı onayı | Var | Var | `material_drafts` | Var (mock) | DOĞRULANDI | Harici AI açık onayı; citation doğrulaması |
| Prompt-injection koruması | Var | — | — | Var | DOĞRULANDI | Heuristik; tam duvar değildir |
| Onay → AI öğretmen bağlamı | Var | Var | `content_topic_notes` | Var | DOĞRULANDI | Onaylanmadan bağlam değişmez |
| freeCodeCamp GraphQL metadata sağlayıcısı | Var | — | — | Var (fake HTTP) | DOĞRULANDI | P22-02; alfa API, canlı endpoint TEST EDİLMEDİ |
| Microsoft Learn link provider | Var | — | — | Var | DOĞRULANDI | P22-02; Entra gerektirdiği için metadata API'si yok |
| YazBel link provider | Var | — | — | Var | DOĞRULANDI | P22-02; CC BY-NC-SA → yalnızca bağlantı |
| Kaynak katalog tohumları (41 kayıt) | Var | Var | `resource_catalog` | Var | DOĞRULANDI | P22-03/04/05; idempotent seed |
| İngilizce beceri etiketleri + konu bağlamları | Var | Var | `resource_topic_links` | Var | DOĞRULANDI | P22-06; `tyt-mat-01`, `en-a1-01` |
| Provider matrisi dokümanı | Var | — | — | — | DOĞRULANDI | `EDUCATION_SOURCE_PROVIDER_MATRIX.md` |
| Sorbil Merkezi (üyelik/kurs/etkinlik UI) | Var | Var | v38 tabloları | Var | DOĞRULANDI | Manuel kayıt; doğrulanmamış üyelik etiketi |
| Harici etkinlik dedupe + validasyon | Var | Var | `external_learning_events` | Var | DOĞRULANDI | Süre 0–1440; gelecek tarih yok; `data_origin=manual` |
| Kurs↔konu eşleştirme + kullanıcı onayı | Var | Var | `external_course_mappings` | Var | DOĞRULANDI | Harici ilerleme ≠ yerel ustalık |
| Rota bazlı kaynak modu | Var | Var | `integration_settings` | Var | KISMEN | Guard envanterinde yalnızca `ingilizce-a1`; diğer rotalar yalnızca tercih kaydı (UI etiketli) |
| Plana ekle + birleşik özet | Var | Var | `weekly_plan_blocks` | Var | DOĞRULANDI | Harici/yerel süre ayrı raporlanır |
| AI öğretmen harici bağlamı | Var | — | — | Var | DOĞRULANDI | Yalnızca kullanıcı bildirilen metadata; içerik yok |
| Dashboard harici öğrenme kartı | Var | Var | `external_learning_events` + `study_sessions` | Var | DOĞRULANDI | Yalnızca harici kayıt varsa görünür; yerel+birleşik ayrı |
| Analytics harici/yerel/birleşik metrikleri | Var | Var | aynı | Var | DOĞRULANDI | Ustalık/başarı hesaplamalarına karışmaz |
| Sorbil resmî API/senkronizasyon | Yok | — | — | — | EKSİK | Dış koşul: Sorbil resmî izni/API |
| OCR | Yok | — | — | — | EKSİK | — |
| AnkiConnect entegrasyonu | Yok | — | — | — | EKSİK | Opsiyonel; Anki yalnızca bağlantı |
| Doğrulanamayan site katalogları | Yok | — | — | — | EKSİK | Testkolik, Matbaz, GGelingo, Kirelden vb. tekil doğrulanmalı |

## Özet

- **DOĞRULANDI:** Kod + UI + veri + test ile kanıtlanmış modüllerin büyük çoğunluğu (AI öğretmen, öğrenme çekirdeği, İngilizce müfredatı, yazılım rotası/koçu, TYT/AYT akademileri, soru/yanlış/deneme, PDF/materyal, planlama/analytics, yedek/güvenlik ve P22-01/02).
- **ÇALIŞIYOR:** Sınırlı ama çalışan özellikler (SRS çoklu tablo, yazma/konuşma/dinleme değerlendirme, YouTube canlı API, AI coach özeti).
- **EKSİK:** OCR, telaffuz/STT, zengin kod editörü, otomatik kod testi, Python ve oyun yolu, Felsefe/Din Kültürü ve diğer AYT dalları, Altyazı, AnkiConnect, doğrulanamayan site katalogları.
- **ERTELENDİ:** Kod çalıştırma sandbox runner (P20-04, kullanıcı kararı 2026-12-21).
- **TEST EDİLMEDİ:** Canlı Ollama/harici API/YouTube/freeCodeCamp endpoint'leri ve tam klavye erişilebilirlik akışı; birim testleri mock/fake ile çalışır.
