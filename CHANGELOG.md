# Study OS - Sürüm Geçmişi

## 2026-12-30 — Güncel çalışma (v41+ / 0.13.0)

- **AI anahtarı alma düzeltmesi:** "Bağlantıyı test et" girilen (kaydedilmemiş) Groq/Gemini anahtarını önce DPAPI ile saklayıp öyle test eder; "Bulut AI ayarlarını kaydet" artık Gemini gizlilik onayı yokluğunda **anahtarları yine de kaydeder** (yalnız sağlayıcı seçimi/failover engellenir). Daha önce onay yokken tüm kayıt — girilen anahtarlar dahil — sessizce iptal ediliyordu.
- **Yerel AI (Ollama) kaldırıldı:** `OllamaTutorProvider`, `AiEndpointGuard.ForLocalProvider`, Ayarlar/Öğretmen seçenekleri ve kurulum rehberleri silindi; eski `ollama` tercihi kayıtlıysa güvenli biçimde çevrimdışıya/Groq'a düşer. Çevrimdışı kural tabanlı öğretmen (fallback) korundu.
- **skill.md (öğretmen becerisi):** `%APPDATA%\StudyOS\skill.md`, Groq ve Gemini'ye gönderilen sistem prompt'unun **ilk bölümüdür**; yoksa gömülü varsayılan öğretmen kişilik/davranış kurallarıyla oluşturulur, kullanıcı düzenlediği anda yeni içerik kullanılır, okunamazsa gömülü varsayılana dürüstçe düşülür. `AiSkillFileService` + `TutorPromptBuilder.BuildSystemPrompt(..., skillText)` + 4 orkestratör kurulumuna bağlı.
- **Testler:** `Phase28AiGuardTests` Ollama kaldırıldı davranışlarına (eski tercih → offline, seçenek/rehber yok) yeniden yazıldı; `AiSkillFileServiceTests` (+7) ve anahtar kayıt/test regresyon testleri eklendi; Ollama'yı sahte sağlayıcı olarak kullanan testler `external` ile sürdürüldü.
- **Doğrulama:** Debug + Release build 0 hata; **1085/1085** test her iki yapıda geçti, atlanan test yok.

## 2026-12-29 — Güncel çalışma (v41 / 0.13.0)

- **B-47:** Eklemeli v41 `question_details` tablosu eklendi; onaylı `tyt-mat-01` dört sorusunda zorluk ve A–D şık açıklamaları seed edildi. questions satırları/ID'leri, kullanıcı geçmişi ve mevcut özel metadata korunur; diğer konulara içerik uydurulmaz.
- **Geri bildirim:** Seçilen yanlış şıkkın özel açıklaması genel `explanation` fallback'inden öncelikli; bilinmeyen zorluk `Belirtilmedi` gösterilir ve soru sırasından zorluk üretilmez.
- **Modüller:** Klasik dashboard menüdeki açık tekrar kaldırıldı, ayrı rota korundu. AI'da BillyView kanonik sunum oldu; hızlı tekrar, öğretim ilerlemesi, hafıza notları, virtualization ve responsive davranış korundu; `classic-ai` kanonik `ai` rotasına yönlendirilir.
- **B-143:** Billy alt aksiyonlarının küçük pencerelerde viewport dışına taşması düzeltildi; başlık kartı scroll sınırlı, giriş alanı kompakt hale getirildi ve 700/500/400 px regresyon testleri eklendi.
- **B-58/B-80/B-124:** Mevcut Plan başlığı, rota seçimi ve Ayarlar sidebar davranışı çalışma zamanı testleriyle doğrulandı; bu üç bulgu için ürün değişikliği yapılmadı.
- **Sürüm:** `StudyOS.App.csproj` versiyonu CHANGELOG'daki `v0.13.0` ile eşlendi.
- **Doğrulama:** Release build 0 hata; `LessonSourceService.cs:100` mevcut `CS8619` uyarısı devam ediyor. **1064/1064 Release testi geçti**, atlanan test yok.

## 2026-12-28 — Güncel çalışma (v40 / 4. aşama)

- **Veri güvenliği:** Bağlantı/indirme hataları ve SQLite cache ayarı düzeltildi; uygulama açılışında ve açıkken günlük otomatik tam yedek, aynı gün mükerrer koruması ve son 7 otomatik yedek saklama eklendi. Manuel yedekler korunur.
- **İçerik ve Billy:** Eklemeli şema v40 ile `topic_step_contents` eklendi; onaylı `tyt-mat-01` örneğinin 10 adımı ve deterministik `LocalRuleTeacher` anlatım/örnek/mini sınav/aktif oturum değerlendirmesi uygulandı. Kullanıcı metinleri ezilmez.
- **Ortak UI:** Koyu DatePicker ve takvim şablonları, üst bar breadcrumb başlığı, sidebar odağı/aktif seçim ayrımı, ortak boş durumlar ve doğrulanan Türkçe metin düzeltmeleri yapıldı. Model adları değiştirilmedi.
- **B-58:** Haftalık Plan gün başlığında gün/rozet ile `+` butonu ayrı grid sütunlarına alındı; dar kartta üst üste binme riski regresyon testiyle kapatıldı.
- **B-125:** Ayarlar profil butonu profil yokken `Kurulumu başlat`, profil varken `Profili düzenle` olarak durumla eşleştirildi.
- **B-141/B-143:** Pencere boyutunun çalışma alanından taşması nedeniyle başlık çubuğunun ekran dışında kalması düzeltildi; native caption/minimize/maximize ve çalışma alanı regresyon testleri eklendi.
- **Tek kullanıcı:** Tekrar/legacy ekran ve modül adayları listelendi; hiçbir modül veya ekran silinmedi.
- **Doğrulama:** Release build 0 hata; `LessonSourceService.cs:100` mevcut `CS8619` uyarısı devam ediyor. **1048/1048 Release testi geçti**, atlanan test yok. Gerçek kullanıcı verisine ve push’a dokunulmadı.


## Faz B — Multi-Cloud AI (Groq + Gemini)

- **Sağlayıcılar** - `GroqTutorProvider` (OpenAI uyumlu) ve `GeminiTutorProvider` (resmî `generateContent`); `AutoTutorProvider` yalnızca failover + çapraz veri onayı ile ikincil sağlayıcıya geçer, aksi halde Offline Basic'e döner
- **Ayarlar/gizlilik** - Groq/Gemini model ve API anahtarları ayrı DPAPI kayıtlarında; Auto/failover/consent/privacy ayarları; Gemini ücretsiz katman veri kullanımı uyarısı; hafıza notları ve harici eğitim metadata'sı varsayılan olarak AI bağlamına eklenmez
- **Kullanım** - `AiUsageService` sağlayıcı bazında günlük aggregate sayaç tutar; istek/yanıt metni veya API anahtarı saklanmaz
- **Arayüz** - Ayarlar → Yapay zekâ öğretmeni aktif seçenekler Groq/Gemini/Otomatik/Çevrimdışı; legacy Ollama/Harici alanları kaldırıldı, eski ayarlar geriye dönük uyumluluk için korundu
- **3 yeni test** — `MultiCloudAiTests`
- **Doğrulama:** Debug + Release build 0 uyarı/0 hata; **877/877** Release testi geçti. Gerçek bulut API çağrısı testlerde yapılmadı (sahte HTTP handler).


## Faz 4 — AI öğretmen doğruluğu (P4-01 + P4-02)

- **P4-01 Oturum izolasyonu** - `TutorOrchestrator.GetOrCreateActiveSessionAsync` aktif sohbeti yalnızca aynı `topicKey + mode` içinde yeniden kullanır; farklı konu/mod/genel sohbet yeni oturum açar; açık `SessionId` devam eder
- **P4-02 Yeniden öğretme** - `TeachingSessionService.SubmitAnswerAsync`: yanlış serbest metin alıştırmasında ilk yanlışta ipucu ile aynı adımda kalır; ikinci yanlışta doğru cevap gösterilir ve ders ilerler; quiz akışı değişmez, ustalık deterministik kanıta bağlıdır
- **1 yeni test** — `Phase4TutorRetryTests` (P4-01 + P4-02 izole senaryoları tek testte; her senaryoda öğrenme tabloları temizlenir)
- **Doğrulama:** Debug + Release build 0 uyarı/0 hata; **874/874** Release testi geçti


## Faz 3 — Eğitim içerik kalitesi (yol haritası)

- **P3-01 Eksik branşlar** - `EducationContentCatalog` artık 20 rota / 106 konu: TYT Felsefe, TYT Din Kültürü, AYT Fizik, AYT Kimya, AYT Biyoloji ve AYT Edebiyat rotaları eklendi (her biri 3 özgün konu: amaç, ön koşul, anlatım, örnek, kural/hata, alıştırma, 2 quiz); tam MEB/YKS müfredat kapsamı değildir
- **P3-03 Python başlangıcı** - `python-temel` rotası eklendi: değişkenler/veri tipleri, koşullar/döngüler, fonksiyonlar/modüller (3 konu); kod çalıştırma sandbox'ı açılmadı
- **P3-02 İngilizce** - Mevcut A1 (18 konu) ve A2 (8 konu) içerikleri korundu; mikrofon/STT gelmeden sesli değerlendirme iddiası yok
- **Stratejiler** - `SubjectStrategyCatalog` 7 yeni rota için rota-specific öğretim stratejisi ekledi; bilinmeyen rota varsayılan stratejiye düşer
- **5 yeni test** — `Phase3ContentEcosystemTests`: rota/anahtar tekillik, kalite kapısı (zorunlu alanlar, en az 2 quiz + 1 alıştırma), tüm katalogda geçerli rota/kaynak anahtarları, idempotent seed + servis, stratejiler
- **Doğrulama:** Debug + Release build 0 uyarı/0 hata; **873/873** Release testi geçti

## Faz 2 — Öğrenme motoru

- **P2-01 Birleşik tekrar projeksiyonu** - `LearningProjectionService.GetReviewProjectionAsync` ile SRS konu tekrarı + legacy yanlış defteri + kelime kartları + yanlış kelimeler tek görünümde; bağlı legacy kayıtlar çift sayılmaz (eski tablolar silinmedi, uyumluluk katmanı korundu)
- **P2-02 Geçmiş tutarlılığı** - Günlük ve aylık öğrenme geçmişi artık tüm akademilerin birleşik etkinliğini (`learning_activities`) de kapsıyor: `DayHistoryRow.Activities/ActivityMinutes`, `MonthTrendRow.Activities/ActivityMinutes` ayrı kolonlarda; oturum/soru sayılarıyla çift sayılmaz; ay formatı (`yyyy-MM`) korundu
- **P2-03 Plan → geçmiş** - `ToggleDoneAsync` artık blok tamamlama/geri alma ile `learning_activities` projeksiyonunu aynı transaction'da güncelliyor (source=planner, idempotent); gerçekleşmeyen blok geçmişte tamamlanmış görünmez
- **P2-03 Akıllı plan öncelikleri** - `SmartPlanService` artık tekrar → zayıf konu → yarım kalan ders → yeni konu sırasıyla öneri üretir; müsaitlik/kapasite ve çakışma kuralları korunur
- **7 yeni test** — `LearningEnginePhase2Tests`

## Faz 1 — Kalan maddeler: P1-01, P1-03, P1-04

- **P1-01 PDF asenkron akış** - Hash + PdfPig çıkarımı + analiz `Task.Run` ile arka plana alındı; sayfa bazlı ilerleme ve `CancellationToken` eklendi; iptal bozuk PDF hatasına dönüştürülmez, yarım taslak kaydedilmez; PDF Workspace'e "İptal" düğmesi ve tek analiz guard'ı
- **P1-03 AppServices merkezileştirmesi** - `EducationContent`, `AcademicCoach`, `ExamAnalytics`, `MaterialStudy`, `MaterialReview`, `Missions`, `Achievements`, `StudentMemory`, `StudyPlans`, `Export`, `SmartPlan` servisleri tek kompozisyon köküne alındı; Dashboard/Analytics/AiTutor/LearningHub/Plan/SoftwareLab/Sorbil/PdfWorkspace ViewModel'leri opsiyonel enjeksiyonla kullanıyor (testlerde varsayılan davranış korunur)
- **P1-04 Hata yönetimi** - Sessiz catch denetimi tamamlandı; bilinçli fallback'ler korundu, `DashboardViewModel` günlük görev hatası artık merkezi kayıt defterine yazılıyor; iptal normal hata sayılmaz
- **8 yeni test** — `PdfAsyncAnalysisTests` (4) + `AppServicesCompositionTests` (4)

## Faz 0 + P1-02

- **Faz 0 güvence:** `eb517dc` tabanında Debug + Release build 0 uyarı/0 hata ve **849/849** Release testi yeşil; yol haritası `docs/roadmap/DEVELOPMENT_PLAN.md` olarak kaydedildi.
- **P1-02 — v39 DB seviyesi tekillik:** `ux_external_events_provider_event` koşullu UNIQUE indeks (`provider_id + external_event_id`, NULL/boş kimlikler hariç).
- **Migration ön kontrolü:** v39 öncesi `(provider_id, external_event_id)` mükerreri varsa migration açık hata ile durdurulur; **hiçbir veri silinmez**, transaction geri alınır.
- **Conflict iadesi:** UNIQUE çakışmasında (eşzamanlı istek) mevcut kayıt kimliği iade edilir; aynı gün ayrı çalışmalar ayrı kalır.
- **4 yeni test** — `ExternalEventUniquenessTests` (v38→v39 migration + idempotency, mükerrerde durdurma + veri koruma, NULL/boş kimlik özgürlüğü, servis davranışı).

## Sorbil Faz 1+2 Düzeltmeleri (2026-12-21)

### Kritik hata ve veri doğruluğu (Faz 1)
- **Plan günü düzeltmesi** - `AddToPlanAsync` sabit `dayOffset=0` yerine gerçek haftanın gününü gönderir (Pazartesi=0…Pazar=6); 7 gün teorie + uçtan uca test
- **URL güvenliği** - Yalnızca `https` + `sorbil.org` alan adı kabul edilir; harici/taklit alan adları reddedilir, `ResolveOpenUrl` güvenli ana sayfaya döner; `SorbilCourseProvider.IsOfficial` alan adından türetilir, eski harici kayıtlar açıkça etiketlenir
- **Mükerrer etkinlik** - Manuel kayıtlara benzersiz olay kimliği (gönderim anahtarı + rotasyon): aynı gönderim tekrarı engellenir, aynı gün iki ayrı çalışma ayrı saklanır; geçmiş tarihli kayıt için tarih seçimi eklendi
- **Rota modu anlamları** - Dört mod dokümante edildi: `StudyOSPrimary` yerel sistem etkin; `SorbilPrimary` ana kaynak + guard'lı rotada günlük ders pasif; `Hybrid` ikisi birlikte (ders durmaz); `Disabled` rota duraklatılır (`IsRoutePaused`), veriler korunur. `Disabled` ≠ `SorbilPrimary`

### Gerçek öğrenme entegrasyonu (Faz 2)
- **Öğretmen hafızası AI bağlamında** - `StudentMemoryService.GetContextTextAsync`: konu+genel notlar `TutorOrchestrator` sohbet bağlamına eklenir; silinen notlar kullanılmaz; notlar güvenilmez veri olarak etiketli
- **Eşleştirme gerçek kullanımı** - Konu elle anahtar yerine müfredat seçim listesinden seçilir; servis konu varlığı/rota tutarlılığını doğrular; onaylı eşleştirmeler AI bağlamına ve plan blok başlığına yansır; yerel ustalık değişmez
- **21 yeni test** - `SorbilPhase12FixTests` (eşzamanlı çift tık senaryoları dahil)

## Sorbil teslimat sonrası denetimi (2026-12-21)

- **CI doğrulandı** - `ed02d8f` için GitHub Actions `build-and-test-windows` success (run 50805643875); yerel Release suite ayrıca koşuyor.
- **Doküman düzeltmeleri** - CHANGELOG commit referansı `ed02d8f`; DECISIONS/DEPENDENCY_MAP/FEATURE_COMPLETENESS_MATRIX başlıkları şema v38 + 822 test + güncel HEAD; README migration aralığı v1→v38.
- **Dashboard kartı** - harici (manuel) süre, yerel toplam ve birleşik süre; kart yalnızca harici kayıt varsa görünür; "Sorbil Merkezi"ne geçiş butonu.
- **Analytics metrikleri** - "Harici öğrenme (manuel)", "Yerel oturum süresi (toplam)", "Birleşik süre (harici + yerel)" satırları; harici etkinlikler ustalık/başarı hesaplamalarına karışmaz; veri yoksa "kayıt yok" satırı.
- **Rota modu dürüstlüğü** - `ExternalLearningService.EnforcedRouteGuards` envanteri (yalnız `ingilizce-a1`); Sorbil Merkezi her rota için guard durumunu etiketler, guard'suz mod değişimi yalnızca tercih kaydıdır.
- **6 yeni test** - `SorbilDashboardAnalyticsTests` (kart görünürlüğü, ayrı/birleşik süre, "kayıt yok" durumu, mastery korunumu, guard envanteri). Tam Release suite: **828/828 geçti**; Debug + Release build 0 uyarı/0 hata.

## Sorbil Premium Entegrasyonu (2026-12-21, commit `ed02d8f`)

### Yeni özellikler
- **Sorbil Merkezi** - manuel üyelik metadata'sı (doğrulanmamış etiketi), 4 kategori (Yabancı Dil, Yazılım, Kişisel Gelişim, Kurumsal), manuel kurs katalogu, "Sorbil'de Aç", manuel çalışma etkinlikleri, rota modu seçimi; `SorbilCenterViewModel` + `SorbilCenterView` + navigasyon (`sorbil`)
- **Harici öğrenme çekirdeği** - `ExternalLearningService`: kurs/etkinlik/eşleştirme/rota modu/özet; `SorbilIntegrationService` facade; P22 registry'e `SorbilCourseProvider` (LinkOnly/MetadataOnly, import her zaman false)
- **Manuel ilerleme takibi** - `external_learning_events` (`data_origin=manual`), validasyon (süre 0–1440, gelecek tarih yok, tür kontrolü), doğal anahtar + external_event_id ile dedupe
- **Müfredat eşleştirme** - `external_course_mappings`, kullanıcı onayı, primary/supplementary/reference; harici kurs tamamlanması yerel ustalığı `learned` yapmaz
- **Rota bazlı kaynak modu** - `route-mode:{trackKey}` (StudyOSPrimary varsayılan / SorbilPrimary / Hybrid / Disabled); İngilizce günlük ders üretiminde pasifleştirme guard'ı
- **Planlama + AI** - Sorbil kursu çalışma planına eklenebilir; AI öğretmen bağlamına son 5 harici etkinlik metadata'sı (içerik/video eklenmez)
- **Şema v38** - eklemeli migration: `external_courses`, `external_learning_events`, `external_course_mappings`, `integration_settings`
- **13 yeni test** - `SorbilIntegrationTests`; tam Release suite 822 test

### Bilinçli olarak yapılmayanlar
- Resmî API/uydurma endpoint/scraping/çerez-token-parola-ödeme saklama yok; gerçek senkronizasyon yoktur
- TYT/AYT, İngilizce SRS, yazılım laboratuvarı/kod koçu, planlama, analytics korunur; hiçbir tablo veya kullanıcı verisi silinmedi
- Dashboard/Analytics harici öğrenme kartları ve diğer rotaların pasifleştirme guard'ları henüz eklenmedi

## P22 — Eğitim Kaynakları Ekosistemi (2026-12-21, commit `f507d3c`, push edildi)

### Yeni özellikler — P22-01
- **Ortak kaynak sağlayıcı altyapısı** - `IEducationSourceProvider`, capability flags, registry, provider health ve link-only fail-closed import davranışı
- **Kaynak ve lisans izi** - resource metadata, SHA-256, lisans URL/permission/lisans onayı, transaction’lı duplicate kontrolü ve konu bağlantısı
- **PDF → taslak → onay** - sayfa referanslı Markdown, sayfa/citation kayıtları, TXT/MD import, ders/konu önerisi, kullanıcı düzenlemesi ve append-only konu notu
- **AI taslağı ve güvenlik** - yapılandırılmış AI sağlayıcısı, harici AI açık onayı, JSON/citation doğrulaması, answer-key etiketi, prompt-injection blokları ve AI öğretmen bağlamı
- **Uçtan uca kanıt** - gerçek metinli PDF ile `CreatePdfDraftAsync` → sayfa izi → pending taslak → onay → müfredat + AI öğretmen bağlamı + öğrenme kaydı testi

### Yeni özellikler — P22-02 ve kataloglar
- **freeCodeCamp metadata sağlayıcısı** - `FreeCodeCampCurriculumProvider`: Curriculum GraphQL API'sinden yalnızca süper blok/bölüm metaverisi; `/graphql` fallback, hata izolasyonu, `ImportAsync` her zaman false (İçerik CC BY-NC-SA → yeniden dağıtım yok)
- **Microsoft Learn ve YazBel sağlayıcıları** - Entra gerektiren Catalog API için yalnızca resmî bağlantılar; YazBel `yazbel/python` deposu CC BY-NC-SA 3.0 ile yalnızca link-only
- **Katalog genişletmesi** - 41 kaynak kaydı: EBA, MEB Açık Öğretim, BTK Akademi, Geleceği Yazanlar, Patika, DataCamp, SoloLearn, YazBel, VOA, Test-English, Duolingo, Busuu, Quizlet, Wordwall, Anki, Loecsen ve web ile doğrulanan Bikifi, Alonot, Sorubak, Tonguç Akademi, Doping Hafıza, Limon Ders, Furkan Morova, Coddy.tech, Tolgahan.dev (önceki bağlantı eşleşme hatası giderildi), Dersimiz/Yaman/Temelden İngilizce, Dil Kutusu
- **BBC URL düzeltmesi** - `bbclearningenglish.org` → resmî `bbc.co.uk/learningenglish`
- **İngilizce beceri etiketleri ve konu bağlamları** - Grammar/Vocabulary/Reading/Listening/Speaking/Pronunciation etiketleri + A1 seviye; `tyt-mat-01` → EBA/Bikifi/Alonot, `en-a1-01` → Test-English/BBC/VOA
- **Provider matrisi dokümanı** - `docs/roadmap/EDUCATION_SOURCE_PROVIDER_MATRIX.md`; doğrulanamayan siteler katalogda etkin değil

### Bug düzeltmeleri
- Backup: ZIP restore'da birden fazla DB adayı açık hata verir; `UnreferencedAttachments` artık gerçek hesaplanır
- DPAPI: çözülemeyen şifreli anahtar sessizce "anahtar yok" gibi gösterilmez veya legacy ile üzerine yazılmaz
- UI race'leri: AI "Yeni sohbet" busy guard'ı, CourseCenter stale-selection guard'ları, PlanViewModel blok komutlarında IsBusy + transaction'lı oturum başlatma
- PDF workspace: mükerrer taslak kaydı yerine mevcut taslağın güncellenmesi

### Veritabanı
- Şema v37; `material_source_pages`, `material_citations`, `source_provider_health` ve eklemeli metadata alanları

### Testler
- **809/809 Release testi geçti**; Debug ve Release build 0 uyarı/0 hata
- Yeni test dosyaları: `Phase22ContentProviderTests` (24 test), `Phase22OfficialProviderTests` (10 test), `BackupTests` ve `SettingsAiSectionTests` regresyon eklemeleri
- Katalog büyümesiyle güncellenen beklentiler: `P1P2RegressionTests`, `SeedUpdateTests`, `EducationContentTests`

### Dokümantasyon
- README baştan detaylı yeniden yazıldı; tarihsel audit/arşiv raporları silindi (16 dosya); roadmap/status/limitations/matrix/debt dokümanları güncel HEAD `f507d3c` ve 809 test ile senkronize edildi

## v0.13.0 - Yazılım 2.0 (Faz 20)

### Yeni özellikler
- **Yazılım rotası + önkoşul (P20-01)** - `SoftwareRouteService` mevcut `csharp-baslangic` müfredatı üzerinde durum/öneri katmanı üretir: temel doğrulanmadan (bütün temel konular `learned` olana kadar) ileri seviye ders/proje önerilmez. Sıradaki ders önerisi önkoşul kilitlerine uyar; kilitli/tamamlanmamış konu sayısı ve eksikler dürüstçe yazılır; rota içeriği yoksa öneri üretilmez. SoftwareLearning'de "Yazılım Rotası" kartı
- **Aşamalı kod analizi (P20-03)** - `CSharpCodeAnalyzer`: statik desen kontrolleri → Roslyn sözdizimi → Roslyn derleme denetimi. Derleme denetimi yalnızca `GetDiagnostics()` hata kontrolüdür: **Emit yok, çalıştırma yok, dosya yazılmaz**. `code_attempts.analysis_stage` (v36) aşamayı saklar; arayüz "statik desen kontrolleri / Roslyn sözdizimi / Roslyn derleme denetimi" etiketi ve `BoundaryNotice` ile "kod çalıştırılmaz" sınırını korur — statik/derleme denetimi çalıştırma diye sunulmaz
- **AI kod koçu (P20-02)** - `CodeCoachService` deterministik çekirdek (ipucu/açıklama/inceleme): ilk istekte örnek çözüm hiç açılmaz, sonraki isteklerde birer parça açılır; açıklama çözüm kodu yazmaz; inceleme `InspectStepAsync` ile deneme kaydı yapmadan deterministik kontrol sonuçlarını verir. `ITutorOrchestrator.CoachCodeStepAsync` LLM varsa yalnızca yönlendirici ipucu ekler (çözüm baştan verilirse `LooksLikeFullSolution` ile reddedilir), yoksa deterministik mesaj kalır — çevrimdışıyken sahte AI etiketi üretilmez. SoftwareLearning'de İpucu/Açıkla/İncele butonları

### Veritabanı
- Şema v36'e yükseldi; migration eklemeli ve veri koruyucu (`code_attempts.analysis_stage TEXT NOT NULL DEFAULT 'static'`)

### Testler
- 766 xUnit testi başarılı (Debug ve Release); yeni `Phase20SoftwareTests` (10 test) izole TempDatabase kullanır, gerçek ağ çağrısı yapmaz; AI yolu offline sınırla doğrulanır

### Karar
- **P20-04 kod çalıştırma ertelendi (2026-12-21, kullanıcı onayı).** Güvenli sandbox izolasyonu (kısıtlı token/Job Object, Windows Sandbox, ayrı yerel servis) yeterli bulunmadı; özellik hiç etkinleştirilmedi ve tamamlanmış gibi belgelenmedi. P20-01..03 kapsamı (kod yazma/inceleme/açıklama, statik analiz, AI kod öğretmeni) korunur; yeniden değerlendirme koşulları backlog'da

## v0.12.0 - İngilizce 2.0 (Faz 19)

### Yeni özellikler
- **A1 müfredat çapası (P19-02)** - `DailyEnglishLessonService` günlük dersi `content_topics` sırasındaki ilk öğrenilmemiş A1 konusuna çapalar (`english_lesson_runs.topic_key`); sıra `sort_order`, öğrenilmişlik `topic_progress.status='learned'` ile okunur. Ders "A1 sırası: adım n/18 · başlık" etiketi ve konu odaklı yazma adımı üretir; müfredat yoksa dürüst "yüklü değil" notu. Okuma metni de çapa sırasına göre döner
- **Beceri panosu ve ayrımı (P19-01)** - `EnglishSkillService.GetBoardAsync` altı becerinin tamamını sıfır dolu, sabit sırayla verir (kayıt yoksa "kayıt yok"). Pratik cevapları kendi becerisine yazılır: düzensiz fiil testi → grammar, kelime kartları → vocabulary; bir becerinin olayı diğerine sayılmaz. EnglishHub'da "Beceri ve Yanlışlar" sekmesi
- **Yanlış kelime birikimi (P19-05)** - `EnglishWrongWordService` + `english_wrong_words`: pratikte yanlış cevaplanan kelime (kartlı/kartsız) kayıtlanır, sayaç gerçek olaylardan artar. Kartsız yanlışlar (ör. düzensiz fiiller) `GetDueReviewsAsync`'e `wrongword:` dalıyla tekrar kuyruğuna girer; `RateReviewAsync` kalite yeterliyse kaydı kapatır, değilse SRS merdiveniyle erteler. Doğru cevap ve kart değerlendirmesi açık yanlış kaydını kapatır (çift kayıt yok)
- **Anlam odaklı yazma geri bildirimi (P19-03)** - Deterministik kural kontrolü her zaman çalışır ve skoru tek başına verir; AI öğretmen etkinse **ek** anlam bölümü (`[Yerel AI]`/`[Harici AI]` etiketi, öneri; kesin hüküm değil) eklenir, etkin değilse "yalnızca kural tabanlı kontrol — anlam değerlendirilmedi" sınırı yazılır. LLM bulguları veya kararı değiştirmez
- **Kalıcı rol yapma diyalogu (P19-04)** - `english_dialogue_state` ile diyalog adımı/tur sayısı kalıcıdır; yeniden başlatmada kayıtlı adımdan devam eder. Seviye etiketi dürüst ("A1 seviyesi"); kabul edilen cevaptan sonra isteğe bağlı AI öğretmen repliği eklenir (değerlendirme deterministik `ExpectedPattern` ile kalır, offline → sabit replika yok, sınır metni). STT/mikrofon olmadığı için telaffuz puanı üretilmez

### Veritabanı
- Şema v35'e yükseldi; migration eklemeli ve veri koruyucu (`english_lesson_runs.topic_key` + `english_wrong_words` + `english_dialogue_state` + `ix_english_wrong_words_open`)

### Testler
- 756 xUnit testi başarılı (Debug ve Release); yeni `Phase19EnglishTests` (17 test) izole TempDatabase kullanır, gerçek ağ çağrısı yapmaz; AI yolu offline sınırla doğrulanır

## v0.11.0 - TYT/AYT 2.0 (Faz 21)

### Yeni özellikler
- **Kazanım/önkoşul modeli (P21-01)** - `PrerequisiteService`: `content_topics.prerequisites` metni kural üretir (boş/"yok" → kural yok; metinde önceki konu başlığı → metin kuralı; yoksa sıralı kural). Kilit yalnızca öneri/rozet/uyarıyı etkiler; konu incelemesi engellenmez. "Şimdi ne çalışmalıyım?" önerisi önkoşulu karşılanmamış ileri konuyu atlar
- **Ölçme-first başlangıç seviyesi (P21-02)** - `PlacementService`: rotanın konuları sırayla ölçülür. Doğru cevap konuyu öğrenildi sayar (`topic_progress.status='learned'` + `review_history(action='placement')`) ve rota sıradaki konuya döner; yanlış cevap mevcut tekrar/yanlış defteri akışına girer ve öneri tekrar tarafına döner. Sorusuz konu dürüst notla gösterilir, otomatik işaretlenemez; öğrenilmiş/tekrar listesindeki konuya cevap kaydı reddedilir. `LearningHubView` "Başlangıç seviyesi ölçümü" kartı
- **Adım adım çözüm koçu (P21-03)** - `SolutionCoachService` deterministik çekirdek: ilk istekte çözümün hiçbir adımı açılmaz, sonraki isteklerde birer adım açılır; `ITutorOrchestrator.CoachExerciseAsync` LLM varsa yalnızca sıradaki adım ipucu ekler (çözüm baştan verilmez), yoksa deterministik mesaj kalır. `ExerciseViewModel` "Çözüm Koçu" + LearningHub butonu
- **Soru/wrong-book analizi (P21-04)** - Her yanlış kayıtlı: quiz yanlışı çoktan seçme/"Mini test", alıştırma yanlışı açık uçlu/"Alıştırma" türüyle `question_errors`'a işlenir; eski kayıtlar `topic_content_links` üzerinden eşlenir; ders/konu/tür filtreli analiz `WrongQuestionService` ile Yanlışlar ekranında

### Veritabanı
- Şema v34'e yükseldi; migration eklemeli ve veri koruyucu (`question_errors.content_topic_key` + `ix_errors_content_topic`, `question_error_details.question_type` DEFAULT '')

### Testler
- 739 xUnit testi başarılı (Debug ve Release); yeni `Phase21PrerequisiteTests`, `Phase21WrongBookTests`, `Phase21SolutionCoachTests`, `Phase21PlacementTests` (toplam 37 Phase21 testi) izole TempDatabase kullanır, gerçek ağ çağrısı yapmaz

## v0.10.0 - Gerçek AI Öğretmen (Faz 18)

### Yeni özellikler
- **Öğretmen orkestratörü (18-A)** - `ITutorOrchestrator`/`TutorOrchestrator`: oturum, bağlam, prompt, sağlayıcı seçimi, kalıcı kayıt ve şeffaf bağlam özeti servis katmanında; `AiTutorViewModel` yalnızca UI durumu
- **Bağlam Builder 2.0 (18-B)** - Aktif konu + ders adımı + gözlenen yanlış anlamalar + son turlar; 8.000 karakter sert bütçe, bölüm öncelikli deterministik kırpma; yalnızca beyaz alanlar (anahtar/PII yok)
- **Öğrenci hafızası (18-C)** - `StudentMemoryService`: her notun kaynağı (`evaluation`/`activity`/`user`) zorunlu; kaynaksız not üretilemez; arayüzden listeleme/silme
- **Çok turlu sohbet (18-D)** - `ITutorChatProvider`; Ollama `/api/chat` messages ile geçmiş turlar modele aktarılır; sınırlı retry (2 deneme), kullanıcı iptali asla yutulmaz; "Yeni sohbet" açık oturumu kapatır
- **Hibrit ders (18-E)** - Quiz kararına LLM karışmaz (`ReviewAnswerAsync` quiz adımında sağlayıcıyı hiç çağırmaz); alıştırmada açıklayıcı AI koçluğu (`explanation/followUp/nextAction/confidence`) karar ve mastery kanıtını değiştirmez; anlatım adımları LLM ile zenginleştirilir, yoksa deterministik metin kalır
- **İçerik öğretmen paketi (18-F)** - `content_topics.teacher_intro/acceptable_answers/mastery_goal` (v33); `teaching_evaluations` zengin değerlendirme kolonları (v32, `evaluation_source` her zaman `rule*`)
- **UI (18-G)** - 3 mod etiketi, sağlayıcı seçimi/bağlantı testi, oturum etiketi, "Bağlam: …" şeffaflık satırı, `[Yerel AI anlatımı]`/`[AI koçluğu]` etiketleri, öğretmen hafızası not ekle/sil

### Veritabanı
- Şema v33'e yükseldi; migration'lar eklemeli ve veri koruyucu (v31 `ai_chat_sessions` + `ai_interactions` kolonları, v32 `student_memory_notes` + değerlendirme kolonları, v33 konu paketi kolonları)

### Testler
- 702 xUnit testi başarılı (Debug ve Release); yeni `Phase18AiTutorTests` (32 test) gerçek ağ çağrısı yapmaz, izole TempDatabase kullanır

## v0.9.0 - Kişisel Öğrenme Sistemi Dönüşümü (Faz 1-17)

### Yeni özellikler (Faz 10-17)
- **İçerik Merkezi onay akışı** - Üretilen materyaller önce taslak olarak saklanır; öğrenci onaylayınca (isteğe bağlı bir konuya bağlanarak) içerik merkezi konu notuna işlenir. Reddedilen taslaklar iz bırakır. Şema v30 (`material_drafts`)
- **Dürüst sınırlar** - OCR yok (taranmış PDF metni çıkarılamaz), video altyazı işlenemez; bu sınırlar arayüzde açıkça belirtilir (`MaterialReviewService.LimitsNotice`)
- **YouTube arama mock testleri** - Anahtar yokluğu/kota/offline/bozuk JSON durumları canlı API olmadan doğrulanır; offline asla sahte boş sonuç olarak sunulmaz
- **Deterministik uygulanabilirlik kontrolü (Faz 11)** - Aynı gün çakışma, 45 dk tek blok sınırı, gün kapasitesi (müsaitlik verisi yoksa 180 dk) kuralları; engellenen bloklar plana eklenmez, AI önerisi metni ile kural sonucu ayrı tutulur
- **Birleşik etkinlik içgörüsü (Faz 12)** - Son 7 gün vs önceki 7 gün karşılaştırması, doğruluk oranı (yalnızca sonuç taşıyan kayıtlardan), günlük seri; tahmin yok
- **UI kalite doğrulaması (Faz 13)** - Uzun listelerde virtualization (Analytics/ResourceCatalog), Notes boş durum ekranı, ikon düğmelerde erişilebilir ad denetimi
- **Bozuk yedek davranış testleri (Faz 14)** - Bozuk/kesik/DB'siz paket restore'u reddeder; hedef veritabanı her senaryoda değişmez; bozuk ek sağlama raporlanır
- **Hassas veri temizliği (Faz 15)** - `SensitiveDataRedactor`: API anahtarı, Bearer token, `key=value` parolaları ve bağlantı metinleri `app_errors`'a yazılmadan maskelenir
- **İçerik kalitesi doğrulaması (Faz 16)** - Tüm quiz soruları yapısal olarak doğrulanır (4 seçenek, doğru cevap aralıkta, açıklama dolu); konu özet/hedef alanları ve CEFR seviye tutarlılığı denetlenir
- **Uçtan uca senaryolar A-E (Faz 17)** - İçerik akışı, günlük İngilizce dersi, materyal onay akışı, planlayıcı akışı, yedek geri turu

### Veritabanı
- Şema v30'a yükseldi; migration'lar eklemeli ve veri koruyucu

### Testler
- 670 xUnit testi başarılı (Debug ve Release)

### Faz 1–9 teslimi (2026-12-14)

#### Yeni Özellikler
- **Öğrenme geçmişi** - Gün bazlı etkinlik özeti, aylık trend, konu gelişim raporu
- **Dashboard Tekrar Merkezi** - Yanlış defteri + bekleyen tekrarlar + vadesi gelen kelimeler tek kuyrukta
- **İçerik derinliği** - TYT Matematik 15 konu, İngilizce A2 rotası, Web Temelleri rotası
- **Seviye doğrulama** - Yetkin+ konu için ayrı `verify` kanıtı; şema v25 (mastery_evidence rebuild)
- **Online AI** - Yanıt iptali, YouTube Data API kaynak arama bağlantısı
- **Dinleme (TTS)** - Windows yerel sesiyle çevrimdışı kelime/örnek okuma; birleşik Profil ekranı
- **Ortak çekirdek** - LearningActivityService/LearningProjectionService ile akademiler arası ortak öğrenme kaydı
- **AI öğretmen 2.0** - TeachingContextBuilder/TeachingSessionService/TeachingAnswerEvaluator; yapılandırılmış ders oturumu
- **Günlük İngilizce dersi** - Öğrenci durumuna göre hazırlanan günlük ders akışı; TTS dinleme etkinlikleri
- **Yazılım Proje Laboratuvarı** - `SoftwareProjectService` (proje gönderimi, başlangıç kodu/örnek çözüm/manuel tamamlama), `SoftwareProjectCatalog`, `CodeEvaluationService` (regex tabanlı kod desen değerlendirmesi); `SoftwareLabViewModel` hataları düzeltildi
- **TYT/AYT Akademi** - 8 yeni rotası (TYT Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya; AYT Matematik) + 24 özgün konu/soru/alıştırma; `SubjectStrategy` eşlemeleri genişletildi; `QuizQuestionItem.CorrectOption` eklendi; `Phase9TytAytTests` entegrasyon testleri

#### Veritabanı
- Şema v29'a yükseldi; tüm migration'lar eklemeli ve veri koruyucu

#### Testler
- 610 xUnit testi başarılı (Debug ve Release)

## v0.8.0 - Ders Merkezi (Faz 1, Course Learning Center)

### Yeni Özellikler
- **Ders Merkezi** (`course-center` navigasyonu) - Ders kartları, ünite/konu ağacı,
  konu durum yönetimi (başlanmadı/çalışılıyor/tekrar/öğrenildi), ilerleme yüzdesi,
  bekleyen tekrar ve sıradaki görev özeti.
- **YouTube video dersleri** - Video, oynatma listesi ve video+playlist bağlantı
  tanıma (watch, youtu.be, shorts, embed, live, music); normalize edilmiş
  bağlantı kaydı, tamamlandı işaretleme, tarayıcıda güvenli açma.
- **Zaman damgalı video notları** - ss:dd:sn / dd:sn biçiminde not, videoya bağlı
  saklama, kaynak silinince cascade.
- **PDF bağlama (Faz 3)** - Kütüphanem'deki PDF'ler konuya bağlanır; dosya yolu
  kopyalanmaz, açma Kütüphanem ekranından yapılır.
- **Konu görevleri (Faz 4)** - Görevler mevcut `study_tasks` (Çalışma Planım)
  tablosunu kullanır; ikinci bir görev sistemi yok, Planner ile tek kayıt.
- **Konu testi durumu (Faz 5)** - Soru Merkezi'ndeki gerçek soru/deneme/açık
  yanlış sayıları; tahmin veya sahte veri üretilmez.
- **v16 şema** - `user_topic_resources` (konu ↔ video/playlist/PDF/kütüphane
  öğesi/bağlantı), `topic_video_notes`. Ünite hiyerarşisi mevcut
  `topics.parent_topic_id` üzerinden; yeni ders/konu tablosu eklenmedi.

### Yeni Dosyalar
- Services/YouTubeUrlParser.cs, Services/CourseCenterService.cs
- Models/CourseCenterModels.cs, ViewModels/CourseCenterViewModel.cs
- Views/CourseCenterView.xaml(.cs), Converters/CourseCenterConverters.cs
- tests/StudyOS.Tests/CourseCenterTests.cs (26 test)

### Notlar
- PDF konu bağlama altyapısı hazır (`AttachLibraryPdfAsync`); dosya yolu
  kopyalanmaz, açma Kütüphanem ekranından yapılır.
- YouTube izinli açma mevcut EducationLinkOpener (yalnızca http/https) ile yapılır;
  WebView2/API anahtarı gerektirmez, offline-first korunur.

## v0.7.0 (2026-12-08) - Faz 6+7 + Audit Düzeltmeleri

### Yeni Özellikler (Faz 7)
- **Akademik Koç** - Gerçek veriyle "şimdi ne çalışmalıyım?" önerileri
- **YKS** - Hedefler, geri sayım, net trendi, haftalık hedefler
- **Materyalden Çalışma** - TXT/MD → özet/kart/mini test üretimi
- **v15 şema** - `exam_targets`, `weekly_goals` tabloları

### Yeni Özellikler (Faz 6)
- **Alışkanlıklar** - Günlük/haftalık, seri takibi, Planner entegrasyonu
- **Hatırlatıcılar** - Tek seferlik/günlük/haftalık, erteleme
- **Odak Odası** - Çalışma süresine göre 1-5 seviye
- **v14 şema** - `habits`, `habit_completions`, `reminders` tabloları

### Faz 5
- **PDF Çalışma** - Windows.Data.Pdf ile render, işaretleme, yer imi
- **v13 şema** - `pdf_reading_state`, `pdf_bookmarks`, `pdf_annotations`

### Faz 4
- **Yazılım Laboratuvarı** - C# ve algoritmalar, adım adım görsel ilerleme
- **v12 şema** - `lab_progress`, `lab_attempts`

### Faz 3
- **İngilizce** - Kelime kartları, düzensiz fiiller, okuma metinleri
- **v11 şema** - `flashcard_details`, `irregular_verbs`, `reading_texts`

### Faz 2
- **Yanlış Defteri** - Fotoğraf ekleme, hata nedeni, aralıklı tekrar
- **v10 şema** - `question_error_details`, `question_error_reviews`

### Faz 1
- **Temel öğrenme deneyimi** - 10 adım adım oturum
- **Türetilmiş 5 durum** - Başlanmadı/Çalışılıyor/Tekrar gerekiyor/Gelişiyor/İyi öğrenildi

### Audit Düzeltmeleri (BUG-001..013)
- ✅ İngilizce aktif kart görünümü düzeltildi
- ✅ Planner süre dengesi düzeltildi
- ✅ SRS UTC/local zaman karışıklığı düzeltildi
- ✅ Koç completed_at tarihi düzeltildi
- ✅ Linkli tekrar kayıtları çift listelenme düzeltildi
- ✅ Deneme transaction'lı yapıldı
- ✅ "Kaldır" butonu YKS formuna eklendi
- ✅ Run.Text binding Mode=OneWay eklendi
- ✅ IsBusy → IsIdle yeniden adlandırıldı
- ✅ InlineError glyph düzeltildi
- ✅ Onboarding çubuğu Maximum=5 yapıldı
- ✅ Choices PropertyChanged eklendi

### Dead Code Temizleme
- ✅ `HabitCompletion` record silindi
- ✅ `AbsolutePath()` metodu silindi

### Teknik
- **Testler:** 360/360
- **Build:** 0 uyarı / 0 hata
- **Şema:** v15

---

## Önceki Sürümler

### v0.6.0 (2026-11-24)
- Ders/konu CRUD, gerçek ders seçimi, yumuşak arşivleme
- Gerçek tekrar seçenekleri, tek SRS kuyruğu
- Link tabanlı yanlış defteri

### v0.5.0 (2026-11-20)
- Sürüm tek kaynağı (AppVersionInfo)
- Gerçek Genel Bakış görev/ilerleme

### v0.4.0 (2026-11-15)
- İngilizce A1, yazılım öğrenimi, kütüphane
- v4 şema, 15 özgün konu, kaynak kataloğu

### v0.3.0 (2026-11-10)
- Ders/konu CRUD, ustalık
- v3 şema

### v0.2.0 (2026-11-05)
- İlk kurulum sihirbazı, profil/slotlar
- v2 şema

### v0.1.0 (2026-11-01)
- Temel kabuk, WPF, MVVM
- v1 şema