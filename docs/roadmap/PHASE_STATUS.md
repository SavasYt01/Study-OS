# PHASE STATUS

- **Son güncelleme:** 2026-12-22
- **HEAD:** bkz. `git log -1` — Faz B Multi-Cloud AI: Groq + Gemini + onaylı Auto failover (şema v39, 877 test)
- **Önceki:** `61dc165` — Faz 4 P4-01 + P4-02 tamamlandı
- **Şema:** v39
- **Test:** 877/877 Release (0 hata); Debug ve Release build 0 uyarı/0 hata

| Faz | Ad | Durum | Build | Test | Not |
|---|---|---|---|---|---|
| 0 | Master Audit | **COMPLETED** | 0 hata | 567/567 | Denetim tamamlandı; tarihsel raporlar 2026-12-21'de temizlendi |
| 1 | Architecture Hardening | **COMPLETED** | 0 uyarı / 0 hata | 571/571 | `ErrorReporting`, `AppServices`, arayüzler, `Phase1ArchitectureTests` |
| 2 | Unified Learning Core | **COMPLETED** | 0 uyarı / 0 hata | 579/579 | Şema v26 `learning_activities`; `LearningActivityService`, `LearningProjectionService` |
| 3 | AI Teacher Core 2.0 | **COMPLETED** | 0 uyarı / 0 hata | 587 toplam (1 eski şema testi Faz 4'te düzeltildi) | Şema v27 teaching tabloları; `TeachingSessionService` + rehberli ders UI |
| 4 | AI Teaching Quality | **COMPLETED** | 0 uyarı / 0 hata | 592/592 | Uyarlanabilir zorluk, yanlış anlama toplama, rapor önerisi; `Phase4AdaptiveTests` |
| 5 | English Foundation | **COMPLETED** | 0 uyarı / 0 hata | 598/598 | Şema v28 `english_lesson_runs/steps`; günlük A1 dersi uçtan uca; `Phase5DailyEnglishTests` |
| 6 | English Advanced Skills | **COMPLETED** | 0 uyarı / 0 hata | 605/605 | Çevrimdışı diktasyon/dinleme; telaffuz ve mikrofon sınırı açıkça bildirilir; `Phase6ListeningTests` |
| 7 | Software Foundation | **COMPLETED** | 0 uyarı / 0 hata | 610/610 | `SoftwareLabService`, `AlgorithmLabCatalog`; `Phase7SoftwareTests` |
| 8 | Software Project Lab | **COMPLETED** | 0 uyarı / 0 hata | 610/610 | `SoftwareProjectService`, `SoftwareProjectCatalog`, `CodeEvaluationService`; proje gönderimi/aderste-kod tamamlama |
| 9 | TYT/AYT Academy | **COMPLETED** | 0 uyarı / 0 hata | 610/610 | 8 rota (TYT Türkçe/Geometri/Fizik/Kimya/Biyoloji/Tarih/Coğrafya, AYT Matematik), 24 konu/soru/alıştırma; `Phase9TytAytTests` |
| 10 | Smart Content Center | **COMPLETED** | 0 uyarı / 0 hata | +30 | Onay akışı (`material_drafts` v30), dürüst OCR/altyazı sınırları, YouTube mock testleri; `Phase10ContentCenterTests`, `Phase10YouTubeSearchTests` |
| 11 | Smart Planner 2.0 | **COMPLETED** | 0 uyarı / 0 hata | +8 | Deterministik uygulanabilirlik (çakışma/45 dk/kapasite); engellenen bloklar uygulanmaz; `Phase11FeasibilityTests` |
| 12 | Analytics 2.0 | **COMPLETED** | 0 uyarı / 0 hata | +5 | Birleşik etkinlik içgörüsü (7 gün vs önceki 7 gün, seri); `Phase12ActivityInsightTests` |
| 13 | Premium UI/UX | **COMPLETED** | 0 uyarı / 0 hata | +5 | Virtualization (Analytics/ResourceCatalog), Notes boş durum, ikon düğme erişilebilir ad denetimi; `Phase13UiQualityTests` |
| 14 | Data Integrity & Backup | **COMPLETED** | 0 uyarı / 0 hata | +6 | Bozuk/kesik/DB'siz paket restore'u reddeder, hedef değişmez; `Phase14BackupIntegrityTests` |
| 15 | Security & Privacy | **COMPLETED** | 0 uyarı / 0 hata | +8 | `SensitiveDataRedactor` (app_errors maskelenir); `Phase15SensitiveDataTests` |
| 16 | Documentation & Content | **COMPLETED** | 0 uyarı / 0 hata | +5 | İçerik kalitesi doğrulaması; README/CHANGELOG/ACCEPTANCE_CRITERIA güncellendi; `Phase16ContentQualityTests` |
| 17 | Final QA & Release | **COMPLETED** | 0 uyarı / 0 hata | +5 | Senaryo A–E uçtan uca; Release 0/0; `Phase17EndToEndTests` |
| 18 | Real AI Tutor | **COMPLETED** | 0 uyarı / 0 hata | +32 | Öğretmen orkestratörü, çok turlu sohbet, oturum kalıcılığı, hafıza, v31–v33; `Phase18AiTutorTests` |
| 21 | TYT/AYT 2.0 | **COMPLETED** | 0 uyarı / 0 hata | +37 | Önkoşul modeli, ölçme-first placement, adım adım çözüm koçu, wrong-book analizi, v34; `Phase21*Tests` |
| 19 | English 2.0 | **COMPLETED** | 0 uyarı / 0 hata | +17 | A1 müfredat çapası, beceri panosu/ayrımı, yanlış kelime SRS, AI yazma sınırı, kalıcı diyalog, v35; `Phase19EnglishTests` |
| 20 | Yazılım 2.0 | **COMPLETED** | 0 uyarı / 0 hata | +10 | Rota/önkoşul katmanı (P20-01), kod koçu incele/açıkla/ipucu (P20-02), aşamalı analiz statik→Roslyn (P20-03), v36; `Phase20SoftwareTests`; P20-04 kod çalıştırma ertelendi (kullanıcı kararı) |
| 22 | Eğitim Kaynakları Ekosistemi — P22-01 + P22-02 | **COMPLETED (P22-01 + P22-02); kataloglar etkin** | 0 uyarı / 0 hata | 809/809 Release | Ortak provider/registry, lisans izi, PDF citation, AI taslağı/onayı; freeCodeCamp GraphQL metadata + Microsoft Learn/YazBel link provider; 41 kaynak katalog; v37 |

### Faz 22 / P22-01 kanıtı (2026-12-21)

| Kontrol | Sonuç |
|---|---|
| Debug build | 0 hata, 0 uyarı |
| Release build | 0 hata, 0 uyarı |
| Tam Release test paketi | **809/809** |
| Şema | v37; eski resource/draft satırları korunur, bilinmeyen lisans `Unknown`, izinler fail-closed |
| Yeni test dosyaları | `Phase22ContentProviderTests` (24 test, gerçek PDF E2E senaryosu dahil) + `Phase22OfficialProviderTests` (10 test) |
| Kapsam dışı / kalan | OCR, AnkiConnect, Python öğrenme yolu, doğrulanamayan sitelerin tekil doğrulaması, P20-04 (erteli) |

- **P22-01:** `IEducationSourceProvider` + capability flags + registry; provider hatası izole edilir, health SQLite’da tutulur.
- **Kaynak izi:** `resource_catalog` lisans URL/hash/permission/provider/capabilities/lisans onayı; duplicate kontrolü transaction’dır.
- **PDF:** sayfa referansları Markdown’da korunur, SHA-256 ve sayfa/citation kayıtları taslakla birlikte yazılır; OCR yok.
- **Taslak → onay:** pending draft, kullanıcı düzenlemesi, güvenlik bloğu, append-only konu notu; onaylanmadan AI öğretmen bağlamı değişmez.
- **AI:** yapılandırılmış sağlayıcı kullanılabilir; harici AI için açık onay gerekir, citation/JSON doğrulanır, answer key doğrulanmamış etiketlenir.
- **P22-02 sağlayıcılar:** `FreeCodeCampCurriculumProvider` (GraphQL metadata, `/graphql` fallback, hata izolasyonu, içerik indirme yok); `microsoft-learn` (3 resmî bağlantı) ve `yazbel` (CC BY-NC-SA 3.0, yalnızca depo bağlantısı) `AppServices` kompozisyonunda kayıtlı.
- **Kataloglar:** BBC URL düzeltildi (`bbc.co.uk/learningenglish`); ~29 yeni kaynak (EBA, MEB AOL, BTK Akademi, Geleceği Yazanlar, Patika, DataCamp, SoloLearn, YazBel, VOA, Test-English, Duolingo, Busuu, Quizlet, Wordwall, Anki, Loecsen + web ile doğrulanan Bikifi, Alonot, Sorubak, Tonguç Akademi, Doping Hafıza, Limon Ders, Furkan Morova, Coddy.tech, Tolgahan.dev, Dersimiz/Yaman/Temelden İngilizce, Dil Kutusu). Toplam 41 kaynak, 13 yol, 85 konu.
- **P22-06 eşleştirmeler:** İngilizce kaynaklar beceri etiketli + A1 seviye; `tyt-mat-01` → EBA/Bikifi/Alonot, `en-a1-01` → Test-English/BBC/VOA.
- **Doküman:** `docs/roadmap/EDUCATION_SOURCE_PROVIDER_MATRIX.md`; doğrulanamayan siteler (Testkolik, Matbaz, GGelingo, Kirelden vb.) katalogda etkin değil.

### Faz 20 kanıtı (2026-12-21)

| Kontrol | Sonuç |
|---|---|
| Debug build | 0 hata, 0 uyarı |
| Release build | 0 hata, 0 uyarı |
| Tam test paketi | **766/766** (Debug + Release) |
| Şema | v36 (`code_attempts.analysis_stage` DEFAULT 'static'; eklemeli, veri koruyucu) |
| P20-01 | `SoftwareRouteService` + "Yazılım Rotası" kartı; temel doğrulanmadan ileri öneri üretilmez, kilitli konu sayısı dürüst yazılır |
| P20-02 | `CodeCoachService` + İpucu/Açıkla/İncele butonları; çözüm baştan açılmaz, AI sızıntısı reddedilir, çevrimdışı sahte AI yok |
| P20-03 | `CSharpCodeAnalyzer` statik → syntax → compile (Emit/çalıştırma yok); aşama etiketi + `BoundaryNotice` arayüzde |
| P20-04 | Kod çalıştırma (sandbox): kullanıcı kararıyla **ertelendi** (2026-12-21) — özellik hiç etkinleştirilmedi, yeniden değerlendirme koşulları backlog'da |

### Faz 19 kanıtı (2026-12-19)

| Kontrol | Sonuç |
|---|---|
| Debug build | 0 hata, 0 uyarı |
| Release build | 0 hata, 0 uyarı |
| Tam test paketi | **756/756** (Debug + Release) |
| Şema | v35 (`english_lesson_runs.topic_key`, `english_wrong_words`, `english_dialogue_state`, `ix_english_wrong_words_open`; eklemeli) |
| Yeni test dosyası | `Phase19EnglishTests` (17 test) |

- **P19-01:** `EnglishSkillService.GetBoardAsync` altı becerinin tamamını sıfır dolu verir; `GradeChoiceCoreAsync` düzensiz fiil testini `grammar`, kelime kartlarını `vocabulary` becerisine yazar; `RateCardCoreAsync` `vocabulary` olayı yazar — bir beceri diğerine sayılmaz (test: grammar olayı vocabulary/speaking/writing sayacını 0 bırakır). EnglishHub "Beceri ve Yanlışlar" sekmesi (`EnglishTabSkills`, `SkillBoardList`, `WrongWordsList`, `RefreshSkills`).
- **P19-02:** `DailyEnglishLessonService.ResolveCurriculumAnchorAsync` — `content_topics` `ingilizce-a1` rotası `sort_order` sırası, öğrenilmişlik `topic_progress.status='learned'`; ilk öğrenilmemiş konu `english_lesson_runs.topic_key`'e yazılır, ders etiketi "A1 sırası: adım n/18 · başlık" verir; yazı adımı konuya bağlanır. Müfredat yoksa null + "yüklü değil" dürüst notu; Phase5'in 4 adım testi korunur.
- **P19-03:** `WritingFeedbackService.Analyze` deterministik çekirdek her zaman çalışır ve skoru tek verir; `AskCoachAsync` (lazy `TutorOrchestrator` + `AiSettingsStore` tercihi) yalnızca ek anlam bölümü üretir — `WritingAiLabel` "[Yerel AI]/[Harici AI] … öneri; kesin hüküm değil" ya da "yalnızca kural tabanlı kontrol — anlam değerlendirilmedi"; LLM bulguları değiştirmez.
- **P19-04:** `EnglishDialogueService` + `english_dialogue_state` (tek satır id=1) adım/tur kalıcıdır; yeni ViewModel kayıtlı adımdan devam eder (`Dialogue_State_Persists_Across_ViewModels`). Seviye etiketi dürüst (`ConversationLevelLabel` "A1 seviyesi"); kabul edilen cevaptan sonra isteğe bağlı AI repliği (yoksa "AI öğretmen etkin değil … Telaffuz puanı üretilmez" sınırı); STT olmadığı için telaffuz puanı üretilmez (Phase6 testi kilitli).
- **P19-05:** `EnglishWrongWordService` + `english_wrong_words`: yanlışlar kart/kart ayrımıyla kaydedilir (kart → vocabulary, fiil → grammar); kartsız yanlışlar `GetDueReviewsAsync` `wrongword:` dalıyla kuyruğa girer (kartlı yanlışlar `NOT EXISTS` ile dışlanır, çift kayıt yok); `RateReviewAsync` `wrongword:` dalı kalite yeterliyse `resolved=1`, değilse SRS merdiveniyle erteler; doğru cevap/kart değerlendirmesi açık kaydı kapatır.
- **Dürüstlük:** Puan/bulgu deterministiktir; LLM karara karışmaz; offline AI "etkin değil" der; boş pano "kayıt yok" der; telaffuz puanı STT yoksa üretilmez.

### Faz 21 kanıtı (2026-12-19)

| Kontrol | Sonuç |
|---|---|
| Debug build | 0 hata, 0 uyarı |
| Release build | 0 hata, 0 uyarı |
| Tam test paketi | **739/739** (Debug + Release) |
| Şema | v34 (`question_errors.content_topic_key`, `question_error_details.question_type`; eklemeli kolonlar) |
| Yeni test dosyaları | `Phase21PrerequisiteTests`, `Phase21WrongBookTests`, `Phase21SolutionCoachTests`, `Phase21PlacementTests` (toplam 37 test) |

- **P21-01:** `PrerequisiteService` — `content_topics.prerequisites` metni kural üretir (boş/"yok" → kural yok; önceki konu başlığı geçiyorsa `RuleText`; yoksa sıralı `RuleSequential`); karşılanma `topic_progress.status='learned'`. Kilit yalnız öneri/rozet/uyarı içindir; konu incelemesi engellenmez. Öneri 4. madde kilitli konuyu atlar.
- **P21-02:** `PlacementService` — rotanın konuları sırayla ölçülür (Ready/AlreadyLearned/InReview/NoQuestion). Doğru cevap `SetTopicStatusAsync('learned')` + `review_history(action='placement')` yazar ve rota sıradaki (artık kilidi kalkan) konuya döner; yanlış cevap mevcut quiz akışını (`needs_review` + tekrar + yanlış defter + `quiz_wrong`) işletir ve öneri tekrar tarafına döner. Sorusuz konu dürüst notla gösterilir, otomatik işaretlenmez; kapsam dışı konuya cevap kaydı reddedilir. `LearningHubView` "Başlangıç seviyesi ölçümü" kartı (`StartPlacement`/`CheckPlacement` automation id'leri).
- **P21-03:** `SolutionCoachService` deterministik çekirdek (1. istekte çözüm hiç açılmaz; sonraki isteklerde birer adım; `LooksLikeFullSolution` sızıntı reddi) + `ITutorOrchestrator.CoachExerciseAsync` (offline → deterministik mesaj; LLM yalnızca sıradaki adım ipucu ekler, çözümü baştan vermez); `ExerciseViewModel.RequestCoachCommand` + LearningHub "Çözüm Koçu" butonu.
- **P21-04:** v34 migration — quiz yanlışı `TypeMultipleChoice`/"Mini test", alıştırma yanlışı `TypeOpenEnded`/"Alıştırma"; `ResolveLegacyScopeAsync` eski kayıtları `topic_content_links` üzerinden eşler; konu grubu filtresi `topic_id OR content_topic_key`; `WrongQuestionService` tür/konu gruplu analiz; `LearningHubViewModel.OnExerciseEvaluatedAsync` yanlışları kaydeder.
- **Dürüstlük:** Ölçme deterministiktir (doğru cevap veritabanındaki `correct_option` ile karşılaştırılır); LLM ölçme kararına karışmaz; koç çözümü baştan vermez; sahte soru/boş buton yoktur.

### Faz 18 kanıtı (2026-12-16)

| Kontrol | Sonuç |
|---|---|
| Debug build | 0 hata, 0 uyarı |
| Release build | 0 hata, 0 uyarı |
| Tam test paketi | **702/702** (Debug + Release) |
| Şema | v33 (`ai_chat_sessions`, `student_memory_notes`; eklemeli kolonlar) |
| Yeni test dosyası | `Phase18AiTutorTests` (32 test) |

- **18-A:** `Services/Learning/Tutor/` — `ITutorOrchestrator`/`TutorOrchestrator` (oturum, bağlam, prompt, sağlayıcı seçimi, kalıcı kayıt); `AiTutorViewModel` yalnızca UI durumuna indirildi.
- **18-B:** `TutorContextBuilder` (konu + adım + yanlış-anlama + son turlar, 8k karakter bütçesi, deterministik kırpma, beyaz alan) + `TutorPromptBuilder` (Türkçe öğretmen kuralları; quiz kararının modelde olduğu yazılı).
- **18-C:** `StudentMemoryService` — her notun kaynağı vardır (`evaluation`/`activity`/`user`); kaynaksız not üretilemez; UI'da listeleme/silme.
- **18-D:** `ITutorChatProvider` + Ollama `/api/chat` messages (çok turlu), `AiProviderManager.AskChatAsync` (sınırlı retry, kullanıcı iptali asla yutulmaz, dürüst `FallbackReason`), "Yeni sohbet" oturum kapatma.
- **18-E:** Hibrit ders — quiz deterministik (`ReviewAnswerAsync` quiz'e girmez, sağlayıcı çağrılmaz); alıştırmada açıklayıcı AI koçluğu (`explanation/followUp/nextAction/confidence`), karar ve mastery kanıtı değişmez; anlatım adımları LLM ile zenginleştirilir (yoksa deterministik metin kalır).
- **18-F:** v33 `content_topics.teacher_intro/acceptable_answers/mastery_goal`; `teaching_evaluations` v32 kolonları (`evaluation_source` her zaman `rule*`).
- **18-G:** UI — 3 mod etiketi, sağlayıcı seçimi/bağlantı testi, "Yeni sohbet", bağlam özeti, AI anlatım/koçluk etiketi, hafıza notu ekle/sil.
- **18-H:** `Phase18AiTutorTests` — bağlam bütçesi/gizli alan, ayrıştırma, fallback zinciri + iptal, oturum kalıcılığı ve tur sırası, hibrit quiz dokunulmazlığı, hafıza kaynak kuralları, v30→v33 eklemeli migration (eski satırlar korunur), golden senaryolar (sağlayıcı kopması, 110+ tur bütçesi).
- **Dürüstlük:** Çevrimdışı yanıt `[Çevrimdışı kural tabanlı]` etiketiyle sunulur; LLM kullanılamadığında `FallbackReason` görünürdür; mastery/quiz kararı asla modele verilmez.

### Faz 10–17 kanıtı (2026-12-15)

| Kontrol | Sonuç |
|---|---|
| Release build | 0 hata, 0 uyarı |
| Tam test paketi | **670/670** (Debug + Release) |
| Şema | v30 (`material_drafts`, eklemeli) |
| Yeni test dosyaları | `Phase10ContentCenterTests`, `Phase10YouTubeSearchTests`, `Phase11FeasibilityTests`, `Phase12ActivityInsightTests`, `Phase13UiQualityTests`, `Phase14BackupIntegrityTests`, `Phase15SensitiveDataTests`, `Phase16ContentQualityTests`, `Phase17EndToEndTests` |

- **Faz 10:** `MaterialReviewService` (taslak → onay/red; onaylanan içerik konu notuna işlenir, reddedilen iz bırakır), şema v30, PDF çalışma alanında "Taslak olarak kaydet", materyal sekmesinde onay akışı UI, `LimitsNotice` (OCR/altyazı/kural tabanlı sınırlar), YouTube arama mock testleri (anahtar/kota/offline/JSON).
- **Faz 11:** `SmartPlanService.EvaluateFeasibilityAsync` — çakışma (blocked), 45 dk tek blok sınırı (adjusted), gün kapasitesi (müsaitlik verisi yoksa 180 dk); `ApplySuggestionAsync` engellenen blokları atlar; öneri metni ile kural sonucu ayrı.
- **Faz 12:** `LearningProjectionService.GetActivityInsightsAsync` — son 7 gün vs önceki 7 gün, doğruluk oranı yalnızca `is_correct` taşıyan kayıtlardan, günlük seri; Analytics Geçmiş sekmesinde gösterilir.
- **Faz 13:** Analytics "Gün gün geçmişi" ve ResourceCatalog listelerine `VirtualizingStackPanel`; NotesView'a EmptyState + `HasFilteredItems`; `Phase13UiQualityTests` tüm view'larda virtualization/boş durum/yükleniyor/erişilebilir ad denetimi.
- **Faz 14:** `Phase14BackupIntegrityTests` — bozuk, kesik ve `database.db` içermeyen paket restore'u hedefe dokunmadan reddeder; bozuk ek sağlama raporlanır.
- **Faz 15:** `SensitiveDataRedactor` `EntityRepository.LogErrorAsync` tek geçiş noktasında; anahtar/token/parola/bağlantı metni maskelenir, maskelenmiş metin yeniden eşleşmez.
- **Faz 16:** `Phase16ContentQualityTests` — tüm quiz soruları yapısal doğrulama (4 seçenek, `correct_option` A–D, açıklama dolu), konu özet/hedef doluluğu, CEFR tutarlılığı; README/CHANGELOG test sayısı 670, şema v30.
- **Faz 17:** `Phase17EndToEndTests` senaryoları A–E: içerik akışı (yanlış → tekrar kuyruğu → doğru → ilerleme), günlük İngilizce dersi (gün tek kayıt, adım kalıcı), materyal onay akışı (onaya kadar müfredata giriş yok), planlayıcı (öneri → uygulanabilirlik → uygulama → haftalık değerlendirme), yedek geri turu (al → değiştir → geri yükle → veri geri gelir).

## Durum sözlüğü

`NOT_STARTED` → `ANALYZING` → `PLANNED` → `IN_PROGRESS` → `IMPLEMENTED` → `TESTING` → `VERIFIED` → `COMPLETED`

Kod yazılmış olması tek başına `COMPLETED` değildir. Test + doğrulama + rapor şarttır.

## Faz 0 kanıtı

| Kontrol | Sonuç |
|---|---|
| Branch | `main` |
| `git status` | Temiz |
| Release build | 0 hata, 0 uyarı |
| Debug build | 0 hata, 0 uyarı |
| Test | 610/610 |
| Şema | v29 |

## Faz 1–6 kanıtı (2026-12-14)

| Kontrol | Sonuç |
|---|---|
| Debug build | 0 uyarı, 0 hata |
| Tam test paketi | 610/610 |
| Şema | v29 |
| Yeni tablolar | `learning_activities` (v26), `teaching_sessions/turns/evaluations` (v27), `english_lesson_runs/steps` (v28) |
| Yeni test dosyaları | `Phase1ArchitectureTests`, `Phase2UnifiedCoreTests`, `Phase3TeachingTests`, `Phase4AdaptiveTests`, `Phase5DailyEnglishTests`, `Phase6ListeningTests`, `Phase7SoftwareTests`, `Phase9TytAytTests` |

### Faz 1 — Architecture Hardening
- `Services/ErrorReporting.cs`: merkezi hata raporlama.
- `Services/AppServices.cs`: manuel kompozisyon kökü.
- Arayüzler: `IStudentContextService`, `ILearningHistoryService`, `IReviewScheduler`, `IPlanSummaryService`.
- `App.xaml.cs` bağlantısı, `MainViewModel` hizmet erişimi, kritik sessiz catch'lerin merkezi raporlamaya taşınması.

### Faz 2 — Unified Learning Core
- `learning_activities` tablosu; quiz, ders, ustalık, İngilizce beceri, yazılım laboratuvarı ve AI etkileşimlerinden yazım.
- `LearningActivityService` ve `LearningProjectionService` ile birleşik geçmiş/tekrar/ustalık okuma.

### Faz 3 — AI Teacher Core 2.0
- `teaching_sessions`, `teaching_turns`, `teaching_evaluations`.
- `TeachingContextBuilder` (deterministik ders adımları) + `TeachingAnswerEvaluator` + `TeachingSessionService`.
- AI görünümünde rehberli ders kartı: konu/zorluk seçimi, başlat/devam et/gönder/bitir, ilerleme, geri bildirim, rapor.

### Faz 4 — AI Teaching Quality
- `GetRecommendedDifficultyAsync`: gerçek ustalık ve doğruluk geçmişine dayalı öneri.
- `GetMisconceptionsAsync`: yanlış cevapların kavram bazında toplanması.
- Rapor, önerilen sonraki zorluğu ve yanlış anlama özetini içerir.

### Faz 5 — English Foundation
- Gün başına tek `english_lesson_runs` kaydı ve dört adım: kelime, okuma, konuşma (metin tabanlı), yazma.
- Adımlar gerçek tohumlanmış kelime ve A1 okuma metninden üretilir; uydurma içerik yok.
- Tamamlanan adımlar `english_skill_events` ve `learning_activities` akışına yazılır; son adımda ders kapanır.
- Konuşma değerlendirmesi yazılı kalıp kontrolüdür; mikrofon/telaffuz puanı üretilmez.
- Yazma adımı kural tabanlı `WritingFeedbackService` ile denetlenir; anlam değerlendirilmediği açıkça yazılır.

### Faz 6 — English Advanced Skills (dinleme)
- `EnglishListeningService`: okuma metinlerinden ve kelime örnek cümlelerinden gerçek diktasyon cümleleri.
- Cümle Windows yerel TTS ile okunur (çevrimdışı); TTS yoksa dürüst sınır mesajı döner.
- Değerlendirme kelime örtüşmesine dayanır; telaffuz/akıcılık puanı olmadığı hem servis hem arayüzde açıkça belirtilir.
- Denemeler `english_skill_events` ve `learning_activities` akışına yazılır.

### Faz 7 — Yazılım Vakfı
- `SoftwareLabService`, `AlgorithmLabCatalog`; kod adım/quiz ilerletme
- `Phase7SoftwareTests`: kod değerlendirme, proje gönderimi, birleşik öğrenme geçmişi, ViewModel akışları

### Faz 8 — Yazılım Proje Laboratuvarı
- `SoftwareProjectService`: proje gönderimi, başlangıç kodu/örnek çözüm/manuel tamamlama komutları
- `SoftwareProjectCatalog`: proje kataloğu
- `CodeEvaluationService`: regex tabanlı kod desen değerlendirmesi
- `SoftwareLabViewModel`: `_activeProjectKey` hatası düzeltildi; `LoadAsync`/`OnSelectedProjectChanged` IsBusy kilidi giderildi

### Faz 9 — TYT/AYT Akademi
- `EducationContentCatalog`: 8 yeni TYT/AYT rotası (TYT Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya; AYT Matematik) + 24 özgün konu/soru/alıştırma
- `SubjectStrategy`: TYT/AYT rotaları için öğretim strateji eşlemeleri genişletildi
- `EducationContentService`: `QuizQuestionItem.CorrectOption` eklendi; `MapQuestion` veritabanından `correct_option` mapleniyor
- `SoftwareLearningView.xaml`: `NullToVisibility` ve `InverseBoolToVisibility` dönüştürücüleri eklendi
- `Phase9TytAytTests`: TYT/AYT rotaları, konular, quiz, öğretim oturumu ve yanlış defteri entegrasyon testleri


### Sorbil Premium Entegrasyonu (2026-12-21, commit `ed02d8f`)
- P0–P8 tamam: modül audit'i (`docs/audits/SORBIL_INTEGRATION_AUDIT.md`), P22 mimarisinin genişletilmesi (`ExternalLearningService` + `SorbilIntegrationService` + `SorbilCourseProvider`), Sorbil Merkezi UI, manuel etkinlik/eşleştirme/rota modu, plana ekle, AI harici bağlamı, şema v38.
- `SorbilIntegrationTests`: 13/13 geçti — kurs/URL, dedupe, validasyon, mastery korunumu, özet ayrımı, rota modu, provider/membership, backup/restore, v37→v38 migration, VM akışı, TYT/AYT regresyonu.
- Resmî API/senkronizasyon yok (dış koşul: Sorbil izni).
- Dashboard/Analytics harici öğrenme kartları eklendi; rota guard envanterinde yalnızca `ingilizce-a1` var, diğer rotalar UI'da "yalnızca tercih kaydı" olarak etiketli (bkz. `SORBIL_INTEGRATION_ROADMAP.md`).

### Sorbil Faz 1+2 Düzeltmeleri
- **Plan günü:** `AddToPlanAsync` artık sabit 0 yerine gerçek `dayOffset` (Pazartesi=0…Pazar=6) gönderir; onaylı eşleştirme varsa iç konu plan başlığına eklenir. 7 gün teorie + uçtan uca test.
- **URL güvenliği:** Yalnızca `https` + `sorbil.org` (alt alan adları dahil) kabul edilir; harici/taklit alan adları reddedilir, `ResolveOpenUrl` güvenli ana sayfaya döner; provider `IsOfficial` alan adından türetilir (eski harici kayıtlar "DİKKAT" etiketli).
- **Mükerrer etkinlik:** Manuel kayıtlara benzersiz olay kimliği verilir (form gönderim anahtarı + her kayıttan sonra rotasyon); aynı gönderim tekrarı engellenir, aynı gün iki ayrı çalışma ayrı saklanır. Geçmiş tarihli kayıt için tarih seçimi eklendi.
- **Rota modları:** Dört modun anlamı ayrıştırıldı ve dokümante edildi (`IsRoutePaused`: yalnızca `Disabled` rotayı duraklatır; `SorbilPrimary` ana kaynak seçer; `Hybrid` yerel dersi durdurmaz). Mod tablosu README'dedir.
- **Öğretmen hafızası:** `StudentMemoryService.GetContextTextAsync` ile konu+genel notlar AI sohbet bağlamına eklenir; silinen notlar kullanılmaz; notlar "güvenilmez veri" olarak etiketli.
- **Eşleştirme:** Konu artık müfredat seçim listesinden seçilir; servis konu varlığını ve rota tutarlılığını doğrular, rotayı konudan türetir. Onaylı eşleştirmeler AI bağlamına (`GetConfirmedMappingContextTextAsync`) ve plan başlığına yansır; yerel ustalık değişmez.
- **Test:** `SorbilPhase12FixTests` (21 test: 7 gün teorie + 14 senaryo, eşzamanlılık dahil).

### Faz 1 — Kritik Teknik Sorunlar
- **P1-01 PDF performansı:** Hash + PdfPig çıkarımı + analiz arka plana (`Task.Run`), sayfa bazlı ilerleme + iptal (`CancellationToken`); iptal bozuk PDF hatasına dönüştürülmez, yarım taslak kaydedilmez; PDF Workspace "İptal" düğmesi + tek analiz guard'ı. Test: `PdfAsyncAnalysisTests` (4).
- **P1-02 DB tekillik (v39):** `ux_external_events_provider_event` koşullu UNIQUE indeks; migration öncesi mükerrer denetimi (veri silmeden durdurma); UNIQUE çakışmasında mevcut kimlik iadesi. Test: `ExternalEventUniquenessTests` (4).
- **P1-03 AppServices:** 11 servis tek kompozisyon köküne alındı; 8 ViewModel opsiyonel enjeksiyonla kullanıyor; `AppServicesCompositionTests` (4) enjeksiyonla yüklemeyi doğrular.
- **P1-04 Hata yönetimi:** Sessiz catch denetimi (`docs/audits/TECHNICAL_DEBT.md`); Dashboard görev hatası merkezi kayıt defterine yazılıyor; iptal normal hata sayılmaz.

### Faz 2 — Öğrenme Motoru
- **P2-01:** `LearningProjectionService.GetReviewProjectionAsync` dört tekrar kaynağını tek görünümde birleştirir; eski tablolar silinmedi. Test: `LearningEnginePhase2Tests.ReviewProjection_UnifiesAllSources_WithoutDoubleCounting`.
- **P2-02:** `LearningHistoryService` günlük/aylık geçmişe `learning_activities` akademi etkinliklerini de dahil etti (`Activities`/`ActivityMinutes` ayrı kolonlar; çift sayım yok; ay formatı korundu). Düşüş önerisi mevcut `BuildSuggestion`/`ActivityInsight.Delta` ile korunur.
- **P2-03:** `StudyPlanService.ToggleDoneAsync` plan tamamlama/geri alma ile öğrenme geçmişini aynı transaction'da günceller; `SmartPlanService` önceliği tekrar → zayıf → yarım ders → yeni konu. Test: 7 Faz 2 testi.

### Yol haritası Faz 3 — Eğitim İçerik Kalitesi (2026-12-21)

- **Kapsam:** 7 yeni rota (TYT Felsefe, TYT Din Kültürü, AYT Fizik/Kimya/Biyoloji/Edebiyat, Python Başlangıç), her biri 3 özgün konu; katalog artık 20 rota / 106 konu / 298 quiz / 165 alıştırma.
- **P3-02 İngilizce:** A1/A2 mevcut içerikleri korundu; sesli/telaffuz değerlendirmesi hâlâ yok.
- **Sınır:** Yeni branşlar başlangıç içeriğidir; tam müfredat kapsamı `KNOWN_LIMITATIONS` içinde.
- **Kanıt:** Debug + Release build 0 uyarı/0 hata; **873/873** Release testi; `Phase3ContentEcosystemTests` (5 test).

### Faz 4 — AI Öğretmen Doğruluğu (P4-01 + P4-02, 2026-12-22)

- **P4-01:** Aktif sohbet oturumu `topicKey + mode` filtresiyle seçilir; konu/mod değişimi bağlam karışmasını önler.
- **P4-02:** Yanlış alıştırmada deterministik retry (ipucu → ikinci deneme → doğru cevabı gösterip ilerleme); quiz ve mastery kararı değişmez.
- **Kanıt:** Debug + Release build 0 uyarı/0 hata; **874/874** Release testi; `Phase4TutorRetryTests` (1 izole senaryo testi).

### Faz B — Multi-Cloud AI (2026-12-22)

- **Sağlayıcılar:** `GroqTutorProvider` (OpenAI uyumlu, varsayılan bulut) ve `GeminiTutorProvider` (resmî `generateContent`); `AutoTutorProvider` yalnızca kullanıcı failover + çapraz veri onayı verirse ikincil sağlayıcıya geçer, aksi halde Offline Basic.
- **Ayarlar:** Groq/Gemini model ve API anahtarları ayrı DPAPI kayıtlarında; `AiProviderPreference` sağlayıcı/gizlilik tercihlerini merkezileştirir; legacy `ai_provider` önceliği korunur.
- **Gizlilik:** Hafıza notları, onaylı kurs eşleştirmeleri ve harici eğitim metadata'sı yalnız `ai.privacy.share_learning_context=true` ise AI bağlamına eklenir; varsayılan kapalı. Gemini ücretsiz katman veri kullanımı uyarısı arayüzde.
- **Kullanım:** `AiUsageService` günlük aggregate sayaç tutar; kişisel içerik/API anahtarı saklanmaz. 429/Retry-After hataları kaydedilir, sonsuz retry yok.
- **Arayüz:** Ayarlar → Yapay zekâ öğretmeni aktif seçenekleri Groq/Gemini/Otomatik/Çevrimdışı; legacy Ollama/Harici giriş alanları kaldırıldı, eski ayarlar/tests geriye dönük uyumluluk için korundu.
- **Sorbil:** İzin talebi `docs/integrations/SORBIL_PERMISSION_REQUEST.md` taslağıdır; durum `NotRequested`, mesaj gönderilmedi. Canlı scraping/Companion/Native Messaging yok.
- **Kanıt:** Debug + Release build 0 uyarı/0 hata; **877/877** Release testi; `MultiCloudAiTests` (3 test). Gerçek bulut API çağrısı testlerde yapılmadı (sahte HTTP handler).
