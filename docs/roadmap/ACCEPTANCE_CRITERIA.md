# ACCEPTANCE CRITERIA

- **HEAD:** bkz. `git log -1`; şema v38, 849 test
- Her faz için ölçülebilir kabul kriterleri.

## Genel (her faz)

- [x] `dotnet build -c Release` → 0 hata, 0 uyarı
- [x] `dotnet test -c Release` → tümü yeşil, yeni testler dahil (849/849)
- [x] Mevcut veritabanı silinmez; migration eklemeli (v38'e kadar eklemeli)
- [x] Mevcut ekranlar çalışır (WpfViewLoadTests / UiFlowRegressionTests)
- [x] Dokümantasyon kodla tutarlı (`docs/roadmap/...` güncel)
- [x] Gerçek olmayan tamamlanma raporu yok

## FAZ 0 — Master Audit

- [x] Tüm temel modüller incelendi
- [x] Çalışan / eksik ayrıldı
- [x] Build + test doğrulandı
- [x] Riskler ve bağımlılıklar çıkarıldı
- Denetim bulguları üretildi (tarihsel raporlar 2026-12-21'de temizlendi)

## FAZ 1 — Architecture Hardening

- [x] Servis arayüzleri eklendi (LearningHistory, StudentContext, ReviewScheduler, Plan)
- [x] Kompozisyon kökü (DI veya factory) tek yerde (`AppServices`)
- [x] Merkezi hata raporlama; sessiz `catch` yok (kritik yollarda)
- [x] `async void` yalnızca event handler
- [x] `xUnit1031` uyarısı giderildi
- [x] Şema değişmedi
- [x] Testler yeşil

## FAZ 2 — Unified Learning Core

- [x] Tek `LearningActivity` yazma modeli
- [x] Akademi etkinlikleri aynı modelle kaydedilir
- [x] Duplicate kayıt engellenir
- [x] `TopicMastery` tek okuma noktası
- [x] SRS tek projeksiyon; yazma `ReviewSchedulingService`
- [x] Uygulama yeniden açılınca veri korunur
- [x] Migration + repository testleri

## FAZ 3 — AI Teacher Core 2.0

- [x] TeachingSession yaşam döngüsü DB'de
- [x] ContextBuilder ders/konu bazlı ve sınırlı
- [x] AnswerEvaluator yapılandırılmış sonuç
- [x] AI etkileşimi öğrenme kaydına bağlı
- [x] Offline gerçek LLM gibi sunulmuyor
- [x] Sağlayıcı hatası uygulamayı çökertmiyor

## FAZ 4 — Teaching Quality

- [x] Misconception kaydı (`LearningEvidence`)
- [x] Adaptive difficulty yeterli kanıtla
- [x] Ders sonu raporu yapılandırılmış

## FAZ 5–6 — English

- [x] A1 uçtan uca (18 konu) çalışır
- [x] Kelime SRS çekirdeğe bağlı
- [x] Dinleme etkinliği + soru
- [x] Konuşma gerçek yeteneği dürüst gösterir

## FAZ 7–8 — Software

- [x] C# yolu kod görevleriyle
- [ ] Güvenli code runner (süre/kaynak/ağ limiti) — **uygulanmadı:** kod çalıştırma yok; `CodeEvaluationService` kural tabanlı statik inceleme yapar ve bunu UI'da açıkça belirtir; sandbox'lı runner gelecek iş
- [x] Otomatik kod değerlendirmesi (kural tabanlı desen kontrolleri; derleme/çalıştırma yok — dürüst sunum)
- [x] Proje takibi + mastery etkisi

## FAZ 9 — TYT/AYT

- [x] TYT Matematik temel yolu
- [x] Diğer TYT dersleri (doğrulanmış müfredat)
- [x] Yanlış analizi sınıflandırma
- [x] Tekrar önerisi

## FAZ 10 — Content Center

- [x] PDF metin + onaylı çıkarım
- [x] Taranmış PDF dürüst bildirim (`LimitsNotice`)
- [x] Video/not derse bağlanır
- [x] Kullanıcı onayı olmadan müfredata ekleme yok (`material_drafts` onay akışı)

## FAZ 11 — Planner

- [x] Günlük plan gerçek veriden
- [x] Haftalık denge
- [x] Dinamik yeniden planlama
- [x] AI + deterministik kontrol ayrımı (uygulanabilirlik raporu)

## FAZ 12 — Analytics

- [x] Raporlar SQLite'tan
- [x] Tarih aralıkları doğru
- [x] Sahte veri yok
- [x] AI yorumu gerçek veriye dayalı

## FAZ 13 — UI/UX

- [x] Tutarlı tasarım
- [x] Boş/hata durumları (Notes dahil)
- [x] Klavye erişimi (erişilebilir ad denetimi)
- [x] Performans (virtualization)

## FAZ 14 — Data Integrity

- [x] Yedek + doğrulama
- [x] Restore testi
- [x] Hatalı yedek mevcut veriyi bozmaz
- [x] Migration sıralı/tekrarlanabilir/test

## FAZ 15 — Security

- [x] API anahtarı korumalı (DPAPI)
- [x] Hassas veri loglanmıyor (`SensitiveDataRedactor`)
- [x] Dosya doğrulama
- [ ] Code runner izolasyonu — kod çalıştırma özelliği yok; çalıştırılabilir kod yüzeyi bulunmadığı için uygulanan ek izolasyon yok (runner eklenince sandbox zorunlu)

## FAZ 16 — Documentation

- [x] README/CHANGELOG/sürüm/test uyumlu
- [x] İçerik kaynağı + seviye + ön koşul
- [x] Hatalı içerik tespiti (`Phase16ContentQualityTests`)

## FAZ 17 — Final QA

- [x] Senaryo A–E geçer (`Phase17EndToEndTests`)
- [x] Release build (0 hata / 0 uyarı)
- [x] Test raporu (670/670 Debug + Release)
- [x] Bilinen sorunlar belgeli (`docs/roadmap/KNOWN_LIMITATIONS.md`)

## FAZ 18 — Gerçek AI Öğretmen

- [x] Öğretmen iş mantığı servis katmanında (`ITutorOrchestrator`, ViewModel yalnızca UI)
- [x] Bağlam bütçeli ve beyaz alanlı (`TutorContextBuilder`, 8k deterministik kırpma)
- [x] Çok turlu sohbet + oturum kalıcılığı (`ai_chat_sessions`, `turn_index`, `model`)
- [x] Çevrimdışı fallback dürüst (`FallbackReason`, `[Çevrimdışı kural tabanlı]` etiketi)
- [x] Quiz deterministik kalır (`ReviewAnswerAsync` quiz'de sağlayıcıyı çağırmaz)
- [x] Hafıza notları kaynaklı (`StudentMemoryService`, kaynaksız not üretilemez)
- [x] Migration eklemeli v31–v33 (eski satırlar korunur, `Phase18AiTutorTests`)
- [x] Release build (0 hata / 0 uyarı)
- [x] Test raporu (702/702 Debug + Release)

## FAZ 19 — İngilizce 2.0

- [x] Bir beceri diğerine otomatik uygulanmaz (`GradeChoiceCoreAsync` fiil→grammar, kart→vocabulary; `RateCardCoreAsync`→vocabulary; `GetBoardAsync` sıfır dolu pano, ayrım testi)
- [x] A1 sıralaması doğrulanmış, adım adım (`ResolveCurriculumAnchorAsync`: `sort_order` + `topic_progress`; ders `topic_key` çapası ve "adım n/18" etiketi; müfredat yoksa dürüst not)
- [x] Anlam odaklı yazma geri bildirimi Türkçe gerekçeli, alternatif doğru kabul edilir; AI yoksa sınır açık (`WritingAiLabel`; deterministik skor LLM'den bağımsız)
- [x] Diyalog seviyeye uygun (A1 etiketi); telaffuz puanı yalnız gerçek STT varsa — STT yoksa üretilmez ve sınır yazılır (`ConversationAiLabel`, Phase6 testi kilitli)
- [x] Yanlış kelimeler tekrar planına girer (`english_wrong_words` + `wrongword:` kuyruk dalı + `RateReviewAsync` dalı; kartlı yanlış çift kayıt üretmez)
- [x] Migration eklemeli v35 (eski satırlar korunur, `Phase19EnglishTests`)
- [x] Release build (0 hata / 0 uyarı)
- [x] Test raporu (756/756 Debug + Release; `Phase19EnglishTests` 17 test)

## FAZ 21 — TYT/AYT 2.0

- [x] Önkoşulu karşılanmamış ileri konu önerilmez (`PrerequisiteService`, öneri 4. madde filtresi; konu incelemesi engellenmez)
- [x] Performansa göre rota değişir (`PlacementService`: doğru → `learned` + `review_history(action='placement')` + sıradaki önerilen konu; yanlış → `needs_review` + tekrar + yanlış defter + tekrar önerisi)
- [x] Ara adım istenir; çözüm baştan verilmez (`SolutionCoachService`: 1. istekte çözüm açılmaz, sonraki isteklerde birer adım; LLM ipucu yalnızca sıradaki adım)
- [x] Her yanlış kayıtlı, tekrara girer (v34 `question_errors.content_topic_key` + `question_error_details.question_type`; ders/konu/tür filtresi `WrongQuestionService`)
- [x] Ölçme dürüsttür: sorusuz konu otomatik öğrenildi işaretlenmez; kapsam dışı (öğrenilmiş/tekrar listesinde) konuya cevap kaydı reddedilir; LLM kullanılmaz
- [x] Migration eklemeli v34 (eski satırlar korunur, `Phase21WrongBookTests`)
- [x] Release build (0 hata / 0 uyarı)
- [x] Test raporu (739/739 Debug + Release; `Phase21*` 37 test)

## FAZ 20 — Yazılım 2.0

- [x] Temel doğrulanmadan ileri ders önerilmez (`SoftwareRouteService`: bütün temel konular `learned` olana kadar `AdvancedSuggestion` null; eksik/kilitli konular ve kilitli konu sayısı dürüst yazılır; rota içeriği yoksa öneri üretilmez)
- [x] Çözümü baştan yazmaz (`CodeCoachService`: ilk istekte örnek çözüm hiç açılmaz, sonraki isteklerde birer parça; açıklama çözüm kodu yazmaz; AI sızıntısı `LooksLikeFullSolution` ile reddedilir ve dürüst not eklenir)
- [x] Statik ≠ çalıştırma diye sunulmaz (`CSharpCodeAnalyzer` aşamalı denetim: statik → Roslyn sözdizimi → Roslyn derleme denetimi; Emit/çalıştırma yok; aşama etiketi + `BoundaryNotice` arayüzde; `code_attempts.analysis_stage` v36)
- [x] AI kod koçu dürüst (`ITutorOrchestrator.CoachCodeStepAsync`: çevrimdışı → null, sahte AI etiketi yok; LLM yalnız yönlendirici ipucu ekler, kesin doğruluk kararı vermez; `InspectStepAsync` deneme kaydı yapmaz)
- [x] Migration eklemeli v36 (eski satırlar korunur, `Phase20SoftwareTests`)
- [x] Release build (0 hata / 0 uyarı)
- [x] Test raporu (766/766 Debug + Release; `Phase20SoftwareTests` 10 test)
- [ ] P20-04 kod çalıştırma (yalnız güvenli izolasyon sonrası) — **ertelendi (kullanıcı kararı, 2026-12-21)**: özellik hiç etkinleştirilmedi, "çalıştırıldı/test edildi" sonucu üretilmiyor, tamamlanmış gibi belgelenmiyor. Yeniden değerlendirme zorunlu koşulları (backlog): ayrıcalıkları azaltılmış ortam, host dosyası erişimi engelli, varsayılan ağ kapalı, CPU/RAM/süre/süreç sınırları, alt süreç kontrolü, geçici dosya temizliği, veri/anahtar koruması, güvenlik testleri + tehdit modeli (AppContainer/VM seçenekleri araştırılacak)

## FAZ 22 — Eğitim Kaynakları Ekosistemi / P22-01

- [x] Ortak `IEducationSourceProvider`, capability modeli ve registry; provider hatası diğer sağlayıcıları etkilemez, link-only sağlayıcı sahte import üretmez
- [x] Kaynak metadata/lisans/hash/permission/provider/capabilities alanları; bilinmeyen lisans ve eksik açık onay fail-closed
- [x] Duplicate kontrolü + resource insert + konu bağlantısı transaction’dır; normalized URL anlamlı query’yi korur
- [x] PDF sayfa referansları, SHA-256 ve sayfa/citation kayıtları; taranmış PDF/OCR dürüst sınırıyla bildirilir
- [x] TXT/MD kullanıcı dosyası ve metin taslağı; ders/konu önerisi yalnızca mevcut müfredattan üretilir
- [x] AI taslağı JSON/citation doğrulaması, harici AI açık onayı, answer-key doğrulanmamış etiketi ve güvenli fallback
- [x] Prompt-injection koruması; şüpheli kaynak/AI/metadata onayı engeller, AI öğretmen bağlamına şüpheli not alınmaz
- [x] Pending → düzenle → onay/red; onaylanmadan konu notu/AI bağlamı değişmez, onay sonrası append-only not ve AI bağlamı
- [x] v36→v37 eklemeli migration ve eski satır koruma testi
- [x] Debug/Release build 0 uyarı/0 hata; **809/809 Release testi**
- [x] P22-02: freeCodeCamp GraphQL metadata sağlayıcısı (fake HTTP testleri), Microsoft Learn/YazBel link-only provider'ları, 41 kaynak katalog tohumları, İngilizce beceri etiketleri ve örnek konu bağlamları; provider matrisi dokümanı
- [ ] Kalan: OCR, AnkiConnect, Python öğrenme yolu, doğrulanamayan sitelerin tekil doğrulaması — toplu scraping asla yazılmaz

## SORBIL ENTEGRASYONU (2026-12-21)

- [x] Sorbil Merkezi bulunuyor; kullanıcı kurslarını kaydedebiliyor ve resmî bağlantıyı açabiliyor
- [x] Kullanıcı kendi Sorbil çalışma etkinliklerini kaydedebiliyor; mükerrer kayıt önleniyor
- [x] Harici kurs tamamlanması yerel ustalığı otomatik tamamlamıyor
- [x] Rota modu seçimi rota bazında; varsayılan davranış değişmiyor
- [x] Sorbil kursu çalışma planına eklenebiliyor
- [x] AI öğretmen yalnızca kullanıcı tarafından bildirilen harici metadata'yı kullanabiliyor
- [x] YKS akademisi ve yerel İngilizce/yazılım verileri korunuyor; veri silinmiyor
- [x] Resmî API yoksa sahte senkronizasyon üretilmiyor; manuel kayıt sistemi çalışıyor
- [x] Şema v37→v38 eklemeli migration + backup/restore testleri yeşil
- [x] 13 yeni Sorbil testi + tam Release suite (849/849)
- [ ] Resmî Sorbil API/dışa aktarma ile otomatik senkronizasyon (dış koşul: Sorbil izni)
- [x] Dashboard ve Analytics'e harici/yerel/birleşik süre kartları (yalnızca manuel kayıtlarla beslenir)
- [ ] Diğer rotalar için pasifleştirme guard entegrasyonu ( guard envanterinde yalnızca `ingilizce-a1` var; diğerleri UI'da "yalnızca tercih kaydı" olarak etiketli)

## SORBIL FAZ 1+2 DÜZELTMELERİ (2026-12-21)

- [x] Plana kurs ekleme gerçek haftanın günü bloğuna yazılır (7 gün teorie + uçtan uca test)
- [x] Kurs URL'lerinde yalnızca https + sorbil.org alan adı kabul edilir; IsOfficial alan adından türetilir
- [x] Aynı gün aynı manuel etkinlik mükerrer kaydedilmez; geçmiş tarihli kayıt desteklenir
- [x] Dört rota modunun davranışı ayrıştırılır; Hybrid yerel dersi durdurmaz
- [x] Öğretmen hafıza notları AI sohbet bağlamına alınır; silinen notlar kullanılmaz
- [x] Kurs↔konu eşleştirmesi müfredat seçim listesinden yapılır; konu/rota validasyonu vardır
- [x] Onaylı eşleştirmeler AI bağlamına ve plan başlığına yansır; yerel ustalık değişmez
- [x] 21 yeni test + tam Release suite (849/849); Debug + Release build 0 uyarı/0 hata
- [x] Eşzamanlı aynı kimlikli gönderim (çift tık) tek kayıt oluşturur; farklı kimlikler ayrı kayıt
- [x] Mod anlamları: Disabled rota duraklatır, SorbilPrimary rota duraklatmaz (README mod tablosu)
- [ ] Birleşik sürede zamanlayıcı + manuel kayıt çift sayım dedup'u (Faz 3)
- [ ] Resmî Sorbil API/dışa aktarma (dış koşul)
