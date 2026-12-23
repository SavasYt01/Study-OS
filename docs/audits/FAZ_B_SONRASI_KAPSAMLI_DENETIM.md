# Study OS — Faz B Sonrası Kapsamlı Ürün ve Kod Denetimi

**Denetim türü:** Salt okunur statik/code-review denetimi  
**Kapsam:** Güncel `main` (`5c4c22b`), AI sağlayıcıları, öğrenme akışları, plan/Dashboard, İngilizce/yazılım, Sorbil, teknik borç ve dokümanlar  
**Yöntem sınırları:** Kod değiştirilmedi, dosya silinmedi, migration çalıştırılmadı, commit/push yapılmadı, gerçek API anahtarı veya canlı kullanıcı verisi kullanılmadı. Bu denetimde build/test yeniden çalıştırılmadı; **877/877 yerel test** ve **CI run 51008247551 success** önceki doğrulamadan alınmıştır.

## Yönetici özeti

Study OS'un altyapısı geniş ve birçok güvenlik/kanıt kuralı mevcut: ayrı DPAPI anahtarları, onaylı Auto failover, v39 tekillik, manuel Sorbil modeli, offline/OCR/telaffuz sınırlarının dürüst etiketlenmesi. Ancak **özellik kodu ile gerçek öğrenme sonucu arasındaki köprü henüz kanıtlanmamış**. En kritik riskler; Analytics'te etkileşim oranının “ustalık” gibi gösterilmesi, serbest metin değerlendirmesinde yanlış pozitifler, sağlayıcı/oturum gizliliği ve haftalık plan/Dashboard/öğrenme geçmişinin ayrı veri kaynaklarında kalmasıdır.

## 1. Kritik ve yüksek öncelikli bulgular

### DEN-001 — Kritik: Analytics “Ustalık” metriği gerçek ustalık ölçmüyor
- **Dosya/satır:** `src/StudyOS.App/ViewModels/AnalyticsViewModel.cs:204-214,401-407`
- **Sorun:** `Ustalık (katalog geneli)`, `resource_opened + video_watched + quiz_solved + exercise_solved` booleanlarının ortalamasıdır; `LessonSessionService.ComputeMasteryAsync` veya test başarı oranı kullanılmıyor.
- **Gerçek kullanıcıya etkisi:** Kaynak açma, video izleme ve tek bir quiz/egzersizle yüksek “ustalık” yüzdesi görülebilir; yanlış güvenlik hissi oluşur.
- **Kanıt:** SQL dört etkileşim bayrağını `/4.0` ile ortalama alıyor; metrik adı “Ustalık”.
- **Önerilen çözüm:** Metriği `ComputeMasteryAsync`/test kanıtına bağla veya adını “Etkileşim kapsamı” olarak değiştir; iki metriği ayrı göster.
- **Test gereksinimi:** Yalnız kaynak/video/tek quiz ile yüksek ustalık gösterilmediğini; gerçek mastery kanıtı olmadan %100 üretmediğini doğrula.

### DEN-002 — Kritik: Serbest metin değerlendirmesi yanlış pozitif üretiyor
- **Dosya/satır:** `src/StudyOS.App/Services/Learning/TeachingAnswerEvaluator.cs:41-45`; kanıt yazımı `TeachingSessionService.cs:347-353`
- **Sorun:** İki yönlü alt-dize karşılaştırması (`answer.Contains(expected)` ve `expected.Contains(answer)`) eksik/yanlış cevapları doğru sayabiliyor.
- **Gerçek kullanıcıya etkisi:** `42/142`, `ali/maliye` veya eksik cümle gibi cevaplar doğru kabul edilebilir; retry ve mastery kanıtı bozulur.
- **Kanıt:** Karşılaştırma doğrudan iki alt-dize koşuluna dayanıyor; mevcut testlerde yalnızca tam eşleşme ve tamamen farklı cevap var.
- **Önerilen çözüm:** Tam normalize eşleşme veya açık kabul edilen alternatifler; sayısal cevaplar için sayısal karşılaştırma. Alt-dize kabulünü kaldır.
- **Test gereksinimi:** `42/142`, `ali/maliye`, kısa alt-dize, Türkçe karakter ve eksik cümle senaryoları; yanlış cevabın mastery kanıtı üretmediğini doğrula.

### DEN-003 — Yüksek: Öğrenilmiş konu kuralı ve mastery algoritmaları farklı
- **Dosya/satır:** `src/StudyOS.App/Services/Learning/LessonSessionService.cs:52-55,173-245`; `src/StudyOS.App/Services/EducationContentService.cs:545-560`
- **Sorun:** Mevcut mastery, 14 günlük kanıt puanı ve sabit eşiklerle çalışıyor; önceki ürün kuralındaki “iki ayrı testte her biri en az %80 + yanlış analizi” şartı kodda yok. `quiz_solved` tek doğru quizle `1` olabiliyor.
- **Gerçek kullanıcıya etkisi:** Farklı ekranlar farklı “öğrenildi/ustalık” anlamı gösterebilir; konu tamamlanma kararı zayıf kanıtla verilebilir.
- **Kanıt:** Sabit eşikler `7/5/3/1`; iki test bazlı başarı oranı veya yanlış analizi zorunluluğu bulunmuyor.
- **Önerilen çözüm:** Tek bir ürün kuralı belirle; iki test/%80/yanlış analizi gerekiyorsa bunu deterministik servis ve migration ile uygula.
- **Test gereksinimi:** İki testin ortalaması %80 ama biri %80 altında olan senaryo; yanlış analizi olmayan test; tek quiz ile learned/mastered olmamasını doğrula.

### DEN-004 — Yüksek: Otomatik yanlış anlama hafızası üretilmiyor
- **Dosya/satır:** `src/StudyOS.App/ViewModels/AiTutorViewModel.cs:290`; `src/StudyOS.App/Services/Learning/Tutor/StudentMemoryService.cs:41-72`; `docs/audits/AI_TUTOR_AUDIT.md:58`
- **Sorun:** `StudentMemoryService.AddAsync` çağrısı yalnızca kullanıcı `fact` notu için var; `evaluation`/`activity` kaynaklı otomatik not üreten kod yok.
- **Gerçek kullanıcıya etkisi:** Öğrencinin tekrar eden hataları kalıcı öğretmen hafızasına kendiliğinden işlenmez; öğretmen yalnızca manuel notlara dayanır.
- **Kanıt:** Kod tabanında diğer `AddAsync` üreticisi bulunamadı; audit de P4-03'ün beklediğini söylüyor.
- **Önerilen çözüm:** Değerlendirme olayından kaynaklı, idempotent yanlış anlama notu üret; kullanıcı silebilir.
- **Test gereksinimi:** Aynı olaydan iki not üretilmemesi, silinen notun bağlamda kullanılmaması.

### DEN-005 — Yüksek: Yanlış cevapta alternatif anlatım/yeniden öğretme döngüsü eksik
- **Dosya/satır:** `src/StudyOS.App/Services/Learning/TeachingSessionService.cs:356-378,400-410`; `src/StudyOS.App/Services/Learning/Tutor/TutorOrchestrator.cs:137-174`; `src/StudyOS.App/ViewModels/AiTutorViewModel.cs:472-502`
- **Sorun:** P4-02 deterministik retry mevcut; ilk yanlışta aynı ipucu ile aynı adımda kalınıyor, ikinci yanlışta doğru cevap gösterilip ilerleniyor. Alternatif örnek/yöntem üretme ve `NextAction` ile döngüyü geri sarma yok. AI review ayrıca transition sonrası ve doğru cevapta da çağrılabiliyor.
- **Gerçek kullanıcıya etkisi:** Anlamayan öğrenci aynı açıklamayı tekrar görür veya ders ileri gider; doğru cevapta gereksiz öğrenci verisi buluta gidebilir.
- **Kanıt:** `BuildRetryFeedback` aynı `step.Hint` kullanıyor; `ReviewAnswerAsync` yalnızca koçluk metni döndürüyor; VM `review.NextAction` tüketmiyor.
- **Önerilen çözüm:** Deterministik wrong → alternatif anlatım → retry state machine kur; AI review yalnızca retry gerekirken ve transition öncesinde çalışsın; quiz/mastery kararı modele bırakma.
- **Test gereksinimi:** İlk yanlışta alternatif açıklama, ikinci yanlışta post-advance coaching olmaması, doğru cevapta provider çağrısı olmaması.

### DEN-006 — Yüksek: Kaynak sadakati yalnız prompt kuralına dayanıyor
- **Dosya/satır:** `src/StudyOS.App/Services/Learning/Tutor/TutorPromptBuilder.cs:17-36`; `TutorOrchestrator.cs:53-77`; `TutorResponseParser.cs:13-45`
- **Sorun:** “Kaynak dışına çıkma/uydurma” sistemi prompt ve `<untrusted_context>` ile destekleniyor; model çıktısının kaynak dışı kesin bilgi içerip içermediğini deterministik olarak denetleyen mekanizma yok.
- **Gerçek kullanıcıya etkisi:** Model kaynak olmayan bilgiyi kesin gerçek gibi verebilir; “bilmiyorum” davranışı garanti edilmez.
- **Kanıt:** Prompt kuralları mevcut; çıktı için kaynak/kanıt doğrulama servis testi yok.
- **Önerilen çözüm:** Kaynak ID/citation gerektiren factual yanıtlar için deterministic validator; kaynak yoksa güvenli “bilmiyorum/kaynak gerekli” fallback.
- **Test gereksinimi:** Fake provider ile kaynak dışı kesin bilgi + geçerli/geçersiz citation senaryoları.

### DEN-007 — Yüksek: Legacy AI sağlayıcı görünmez seçimle veri gönderebilir
- **Dosya/satır:** `src/StudyOS.App/Services/Integration/AiProviderPreference.cs:21-30`; `src/StudyOS.App/ViewModels/AiTutorViewModel.cs:54,735-742`; `SettingsViewModel.cs:33`
- **Sorun:** Eski `ai_provider=external/ollama` yeni Groq/Gemini tercihten önce döndürülüyor; seçenek listesinde legacy değer yok ancak `SelectedKind` legacy kalabiliyor.
- **Gerçek kullanıcıya etkisi:** Kullanıcı görünür bir seçim yapmadan eski harici API'ye veya yerel Ollama'ya istek gönderebilir.
- **Kanıt:** Legacy önceliği ve legacy `SelectedProvider` eşlemesi mevcut; options listesi yalnızca Groq/Gemini/Auto/Offline.
- **Önerilen çözüm:** Legacy değer için açık onay/göç veya Offline'a normalize etme; etkin sağlayıcıyı açıkça göster.
- **Test gereksinimi:** Legacy `external`/`ollama` ayarlarıyla UI yükleme ve istenmeyen ağ çağrısı yapılmadığını doğrula.

### DEN-008 — Yüksek: Haftalık plan ile Dashboard bugün görevleri ayrı veri kaynaklarında
- **Dosya/satır:** `src/StudyOS.App/ViewModels/DashboardViewModel.cs:355`; `src/StudyOS.App/Services/StudyPlanService.cs:76-110`; `src/StudyOS.App/Services/Planning/SmartPlanService.cs:299`
- **Sorun:** Dashboard bugün listesi yalnız `study_tasks` okuyor; haftalık plan ve SmartPlan önerileri `weekly_plan_blocks` yazıyor. Aralarında kalıcı ilişki/dedupe yok.
- **Gerçek kullanıcıya etkisi:** Haftalık plana eklenen/otomatik önerilen ders ana ekranda bugün listesinde görünmeyebilir; aynı çalışmayı iki ayrı kayıtla tutmak mümkün.
- **Kanıt:** İki farklı INSERT ve farklı Dashboard sorgusu.
- **Önerilen çözüm:** Tek görev modeli veya kalıcı ilişki tablosu; aynı görevin iki kez listelenmemesi ve tamamlanmanın doğru kaydı güncellemesi.
- **Test gereksinimi:** Haftalık blok → Dashboard görünürlüğü, tamamlanma, erteleme ve çift kayıt senaryoları.

### DEN-009 — Yüksek: Dashboard görev tamamlama birleşik öğrenme geçmişine yazılmıyor
- **Dosya/satır:** `src/StudyOS.App/ViewModels/DashboardViewModel.cs:676-730`; `src/StudyOS.App/Services/StudyPlanService.cs:167-191`; `src/StudyOS.App/Services/Learning/LearningHistoryService.cs:80-112`
- **Sorun:** Dashboard `study_tasks` durumunu güncelliyor ama `LearningActivityService.RecordAsync` çağrısı yok. Haftalık blok tamamlama ise `learning_activities` yazıyor; geçmiş bu tablodan okunuyor.
- **Gerçek kullanıcıya etkisi:** Ana ekrandaki görev tamamlama Analytics/öğrenme geçmişinde görünmeyebilir; iki plan sistemi farklı davranış gösterir.
- **Kanıt:** Dashboard transaction yalnızca `study_tasks` ve `app_settings` güncelliyor.
- **Önerilen çözüm:** Görev tamamlama/geri alma için idempotent öğrenme aktivitesi ekle veya tek yazma servisine geçir.
- **Test gereksinimi:** Dashboard görev tamamlama sonrası günlük/aylık geçmişte doğru aktivite/süre; geri almada çift kayıt olmaması.

### DEN-010 — Yüksek: Gemini için ayrı kalıcı gizlilik onayı yok
- **Dosya/satır:** `src/StudyOS.App/Views/SettingsView.xaml:67,137-142`; `src/StudyOS.App/ViewModels/SettingsViewModel.cs:155-196`; `src/StudyOS.App/Services/Integration/AiCloudProviders.cs:67-74,82-141`
- **Sorun:** Arayüz “Gemini için ayrı gizlilik onayı” diyor; ancak `ai.gemini.privacy_consent` benzeri kalıcı, sürüm/tarih içeren ayrı onay alanı yok. `CrossProviderConsent` ve `ShareLearningContext` Gemini'ye özgü onay değil; provider yalnızca API anahtarı varlığını kontrol edip isteği gönderebiliyor.
- **Gerçek kullanıcıya etkisi:** Gemini ücretsiz katmanında girdi verilerinin ürün geliştirmede kullanılabileceği uyarısına rağmen kullanıcı açık ayrı onay vermeden istek atılabilir.
- **Kanıt:** Kod tabanında Gemini-specific consent anahtarı/kontrolü bulunamadı; uyarı yalnızca metin.
- **Önerilen çözüm:** Kalıcı Gemini privacy consent ekle; kabul edilmeden seçim, bağlantı testi ve istek engellensin. Vazgeçişte yeniden onay iste.
- **Test gereksinimi:** Konsenssız seçim/kaydet/testte hiç istek olmaması; kabul sonrası istek; consent geri alındığında yeniden engelleme.

### DEN-011 — Yüksek: Sağlayıcı değişimi ve explicit SessionId geçmişi yeni sağlayıcıya/konuya taşıyabiliyor
- **Dosya/satır:** `src/StudyOS.App/Services/Learning/Tutor/TutorOrchestrator.cs:48-59,286-318,469-486`; `src/StudyOS.App/ViewModels/AiTutorViewModel.cs:139-141,627-630`
- **Sorun:** Aktif sohbet oturumu `providerPreference` ile filtrelenmiyor; sağlayıcı değiştiğinde önceki turlar yeni sağlayıcıya gönderilebiliyor. Verilen `SessionId` aktiflik, topic ve mode ile doğrulanmıyor; ended oturum da kullanılabiliyor. UI topic değiştiğinde `_sessionId` sıfırlanmıyor.
- **Gerçek kullanıcıya etkisi:** Groq'taki sohbet verileri açık çapraz sağlayıcı onayı olmadan Gemini'ye iletilebilir; farklı konu/ended oturumun geçmişi yeni bağlamla karışabilir.
- **Kanıt:** Oturum sorgusunda yalnızca topic/mode/status var; `GetSessionAsync` yalnızca ID ile sorguluyor.
- **Önerilen çözüm:** Oturuma provider kapsamı ekle; sağlayıcı değişiminde oturumu kapat/yeni oturum aç veya açık çapraz onayı şart koş. Session ID için active + topic + normalized mode + provider doğrula; UI topic değişiminde session sıfırla.
- **Test gereksinimi:** Aynı topic'te Groq → Gemini geçişinde eski turların ikinci provider payload'ına girmemesi; Topic A session'ını Topic B/ended session ile kullanma senaryoları.

### DEN-012 — Yüksek: Başarılı bulut yanıtı yanlışlıkla offline olarak etiketlenebiliyor/kaybedilebiliyor
- **Dosya/satır:** `src/StudyOS.App/Services/Learning/Tutor/TutorOrchestrator.cs:508-526`; `src/StudyOS.App/ViewModels/AiTutorViewModel.cs:633-635`; `src/StudyOS.App/Services/Learning/SourceMaterialDraftService.cs:297-305`
- **Sorun:** `BuildSummary`, Groq/Gemini için varsayılan olarak “çevrimdışı kural tabanlı” diyor. `FallbackReason` doluysa başarılı Auto secondary/retry yanıtı da UI'da offline fallback gibi gösteriliyor; SourceMaterialDraftService bu yanıtı offline taslağa çevirebiliyor.
- **Gerçek kullanıcıya etkisi:** Cevabın hangi sağlayıcıdan geldiği ve verinin cihaz dışına çıkıp çıkmadığı yanlış anlaşılır; geçerli AI taslağı kaybedilebilir.
- **Kanıt:** Provider switch/default label map ve `FallbackReason is not null` kontrolleri.
- **Önerilen çözüm:** Yalnız gerçek offline/failure durumunda fallback notice göster; retry/secondary başarıyı ayrı notice ile koru; tüm provider'lar için ortak label map kullan.
- **Test gereksinimi:** Auto secondary başarı ve direct retry başarı senaryolarında VM notice/source draft durumunun offline dememesi.

### DEN-013 — Yüksek: Endpoint allowlist olmadan API anahtarı/öğrenci verisi arbitrary endpoint'e gidebilir
- **Dosya/satır:** `src/StudyOS.App/Services/Integration/AiTutorProviders.cs:204-205,255-259,398-423`; `src/StudyOS.App/Services/Integration/AiCloudProviders.cs:52-56,108-116`
- **Sorun:** Groq/Gemini/Ollama endpoint'leri scheme/host allowlist olmadan doğrudan istek URL'sine yazılıyor. Ayar/backup değişikliği veya bozuk kayıt ile API anahtarı Authorization/header ile arbitrary endpoint'e gönderilebilir.
- **Gerçek kullanıcıya etkisi:** API anahtarı veya öğrenci bağlamı kötü amaçlı endpoint'e sızabilir.
- **Kanıt:** Endpoint validasyonu yok; header/API key doğrudan istekle birlikte kullanılıyor.
- **Önerilen çözüm:** Yalnız resmi HTTPS host'larına izin ver; Ollama için loopback zorunluluğu getir; istek öncesi validasyon yap.
- **Test gereksinimi:** `http://`, resmi olmayan host ve remote Ollama endpoint'lerinde request/API key gönderilmemesi.

### DEN-014 — Yüksek: PDF harici AI onayı belge değiştirince sıfırlanmıyor
- **Dosya/satır:** `src/StudyOS.App/ViewModels/PdfWorkspaceViewModel.cs:62-63,132-155,505-510`
- **Sorun:** `AllowExternalAiForMaterial` document değişiminde resetlenmiyor; aynı `true` değeri sonraki PDF'lerin her request'inde kullanılabiliyor.
- **Gerçek kullanıcıya etkisi:** Kullanıcı bir PDF için onay verdikten sonra yeni PDF metninin de buluta gönderilmesi için yeniden onay verilmediğini düşünebilir.
- **Kanıt:** `OnSelectedDocumentChanged`/`OpenDocumentSelectionAsync` içinde consent reset yok; request aynı property'yi okuyor.
- **Önerilen çözüm:** Consent'i document ID/hash'e bağla; document değişiminde ve generation sonrası sıfırla; onay kapsamını UI'da göster.
- **Test gereksinimi:** PDF A'da consent ver, PDF B'ye geç; B için request'in varsayılan false/no-call olması.

### DEN-015 — Yüksek: AI materyal onayında citation dışındaki alanlar ve karışık PDF çıkarımı denetlenmiyor
- **Dosya/satır:** `src/StudyOS.App/Services/Learning/SourceMaterialDraftService.cs:420-513`; `src/StudyOS.App/Services/MaterialReviewService.cs:267-347,503-525`; `src/StudyOS.App/Services/Learning/PdfMaterialAnalyzer.cs:19-23,124-162`
- **Sorun:** AI taslağında yalnızca citation quote'ları kaynak metne karşı kontrol ediliyor; `lesson`, question prompt/explanation ve `correct_index` kaynak sadakati denetlenmiyor. Text AI taslaklarında approval citation zorunluluğu yok; PDF'te `ReviewedBody` doluysa citation koşulu bypass olabiliyor. Metin + taranmış sayfa karışık PDF'te boş sayfalar taslaktan sessizce çıkarılabilir.
- **Gerçek kullanıcıya etkisi:** Desteklenmeyen ders metni veya yanlış answer key kullanıcı onaylayarak müfredata girebilir; taranmış sayfalar eksik özetlenebilir.
- **Kanıt:** Parser citation dışındaki alanları semantik olarak doğrulamıyor; `IsScanned` yalnızca `TextPages == 0` olduğunda true.
- **Önerilen çözüm:** AI üretilen tüm iddiaları/question/answer key'i kaynakla doğrula veya doğrulanmamış olarak approval'ı engelle; mixed extraction için `ocr_required/incomplete` status ve atlanan sayfa listesi ekle.
- **Test gereksinimi:** Geçerli quote'lu ama uydurma lesson, yanlış `correct_index`, citation'sız text/PDF, `ReviewedBody` ve metin+taranmış sayfa karışık PDF senaryoları.

### DEN-016 — Yüksek: Gerçek Groq/Gemini bağlantısı otomatik olarak kanıtlanmamış
- **Dosya/satır:** `tests/StudyOS.Tests/MultiCloudAiTests.cs`; `src/StudyOS.App/ViewModels/SettingsViewModel.cs:198-230`; `docs/roadmap/PHASE_STATUS.md:265`
- **Sorun:** Testler sahte HTTP handler kullanıyor; gerçek hesap/API anahtarıyla canlı bağlantı testi yok. Ayarlar ekranındaki test butonu gerçek `AnswerAsync` çağrısı yapar ama kullanıcı elle anahtar girip çalıştırmalıdır.
- **Gerçek kullanıcıya etkisi:** 877 test, gerçek hesap modeli/kota/401/429 davranışını kanıtlamaz.
- **Kanıt:** Doküman ve test mimarisi açıkça gerçek API çağrısı olmadığını belirtiyor.
- **Önerilen çözüm:** Kullanıcı onaylı manuel canlı bağlantı kontrol listesi; otomatik testlerde gerçek anahtar zorunlu tutulmamalı.
- **Test gereksinimi:** Groq ve Gemini için ayrı manuel test: model, çok turlu sohbet, 401/403/429, timeout ve kota.

## 2. Orta ve düşük öncelikli bulgular

| ID | Dosya/satır | Sorun ve kullanıcı etkisi | Öncelik | Önerilen çözüm / test |
|---|---|---|---|---|
| DEN-017 | `AiTutorProviders.cs:324-348,377-383`; `AiCloudProviders.cs:105-140,169-175` | 5xx, malformed JSON, boş `choices/candidates` ve timeout yollarında kullanım kaydı yok veya boş yanıt `RecordAsync(true)` sayılabiliyor; bağlantı testi boş yanıtı başarılı sayabilir. Sayaç ve fallback yanlış çalışır. | Orta | Tüm HTTP/JSON/schema hatalarını `AiProviderError` ile normalize et; failure exactly-once kaydet; boş yanıtı failure say. 500/malformed/empty/cancel testleri. |
| DEN-018 | `AiUsageService.cs:33-40,46-89`; `SettingsViewModel.cs:307-313` | Sayaç read-modify-write atomic değil; bozuk JSON sıfırlanıyor; success sonrası eski status/RetryAfter kalabilir; DB hatası zero gösterilebilir. | Orta | Atomic upsert/transaction, error metadata temizliği, provider aggregate ve görünür hata. Concurrent record ve malformed JSON testleri. |
| DEN-019 | `AiTutorProviders.cs:52-58`; `TutorOrchestrator.cs:53-77`; `AiTutorViewModel.cs:579-580` | Offline provider cancellation token'ı kullanmıyor; guided review `CancellationToken.None` kullanıyor; fallback/persistence öncesi token kontrolü yok. İptal edilen istek yanıt/DB kaydı üretebilir. | Orta | Token'ı provider/fallback/usage/repository yollarına propagate et; guided CTS/cancel ekle. Önceden iptalli token ve guided iptal testleri. |
| DEN-020 | `TutorOrchestrator.cs:338-378`; `TutorContextBuilder.cs:28-29,64-72` | 8.000 karakter bütçesi extras eklenmeden önce uygulanıyor; memory/mapping/external extras bütçesiz eklenebilir; recent transcript system prompt ve turns içinde tekrar gönderilebilir. | Orta | System + turns + extras için toplam request bütçesi; interaction/message sayısını netleştir; büyük kod/yazma girdilerini sınırla. 110+ tur ve büyük input testleri. |
| DEN-021 | `TutorOrchestrator.cs:286-318,489-506`; `DatabaseSchema.cs:1404-1424` | `MAX(turn_index)+1` transaction'sız ve unique değil; active session creation race'i var. Eşzamanlı isteklerde duplicate turn index/session ve history bozulması riski. | Orta | Transaction + unique `(session_id,turn_index)`, active session lock/partial unique ve idempotency. Parallel AskAsync testleri. |
| DEN-022 | `AiTutorProviders.cs:708-720,412-423`; `EntityRepository.cs:202-208` | `Unprotect` bozuk/base64/DPAPI hatasında `null` dönüyor ve factory sessiz offline'a düşüyor; DB read hataları da boş değer gibi yutulabilir. Restore/çözülme hatası kullanıcıya bildirilmiyor. | Orta | Missing/corrupt/DB error'ı ayırt et; cloud key için açık hata ve fail-closed fallback. Corrupt blob ve DB failure testleri. |
| DEN-023 | `TutorOrchestrator.cs:64-69`; `DatabaseSchema.cs:260-263`; `CHANGELOG.md:7` | Sohbet `prompt`/`response` ham metin olarak `ai_interactions`'a yazılıyor; “istek/yanıt metni saklanmaz” ifadesi kullanım sayacı kapsamıyla birlikte okunduğunda yanıltıcı. Yerel DB/yedek/silme politikası belirsiz. | Orta | Yerel saklama/yedek/silme/süre politikasını açıkla veya metinleri redact/kaldır; usage ile sohbet hafızasını ayrı belgeler. Hassas metin DB/yedek/restore testi. |
| DEN-024 | `TutorOrchestrator.cs:367-378`; `EnglishHubViewModel.cs:1309-1323`; `SoftwareLabViewModel.cs:444-454` | `share_learning_context=false` yalnızca hafıza/kurs metadata'sını atlıyor; öğrenci durumu, zayıf konular, hedef, recent turns, öğrenci cevabı, kod ve yazma metni provider çağrılarında gönderilmeye devam ediyor. UI hangi verinin her zaman paylaşılacağını açıkça belirtmiyor. | Orta/Yüksek | Veri kategorileri için merkezi consent politikası; her provider çağrısından önce uygula; varsayılan fail-closed ve UI'da kalıcı paylaşım listesi. Per-path payload testleri. |
| DEN-025 | `ExternalLearningModels.cs:84-94`; `ExternalLearningService.cs:123-165` | Gelecekteki `authorized_browser_extension` değeri `DataOrigins` listesinde yok; non-manual kayıtlarda `ExternalEventId` üretilmiyor, NULL kimlikle v39 UNIQUE duplicates engellemiyor. | Orta | İzin sonrası eklemeli migration ile yeni kaynak ve zorunlu kararlı event ID kuralı; NULL/boş ID reddi ve dedupe testleri. |
| DEN-026 | `ExternalLearningService.cs:456-462`; `EnglishHubViewModel.cs:1003-1020`; `docs/audits/SORBIL_INTEGRATION_AUDIT.md:13,36` | Rota modu onaylı kurs↔konu eşleştirmesi kontrolü yapmıyor; `SorbilPrimary`/`Disabled` günlük dersi gizleyebiliyor. Phase 0 onaylı eşleştirme şartıyla çelişiyor. | Orta | Pasifleştirmeden önce onaylı eşleştirme zorunlu kıl veya ürün kararını/UI onayını güncelle. Eşleştirme yokken mod testi. |
| DEN-027 | `SorbilCourseProvider.cs:29,55` | URL boşsa `IsOfficial=true`; URL'siz manuel kurs “Resmî Sorbil bağlantısı” olarak etiketleniyor. | Orta | Boş URL için “manuel kayıt / resmî URL yok”; `IsOfficial` için geçerli `sorbil.org` URL'si zorunlu. Null/boş/harici URL testleri. |
| DEN-028 | `DashboardViewModel.cs:317-327`; `AnalyticsViewModel.cs:342-361`; `SORBIL_DATA_POLICY.md:37`; `KNOWN_LIMITATIONS.md:13` | Harici ve yerel süre doğrudan toplanıyor; politika “aynı süre iki kez sayılmaz” derken KNOWN_LIMITATIONS çift sayılabileceğini kabul ediyor. | Orta | Ortak etkinlik kimliğiyle dedup veya “ham toplam, çift sayabilir” açık etiketi; politika/UI aynı kurala gelsin. Aynı çalışma yerel+Sorbil testi. |
| DEN-029 | `EnglishListeningService.cs:28-35`; `EnglishHubViewModel.cs:540-564`; `EnglishHubView.xaml:212,954` | Mikrofon/STT/telaffuz puanı yok; konuşma metin tabanlı, writing ağırlıklı kural tabanlı. Altı beceri panosu olmasına rağmen speaking/writing gerçek kanıtla ölçülmüyor. | Orta | Mikrofon/STT ve güvenlik onayı olmadan puan üretme; writing için sınırları açık deterministik kontrol. Mikrofon yokken puan üretilmediği testi. |
| DEN-030 | `EducationContentCatalog.cs:2224,2242,2260`; `SoftwareLearningView.xaml:544-552`; `CodeEvaluationService.cs:141-169` | `python-temel` üç başlangıç konusu; tam Python/oyun geliştirme yolu yok. Kod alanı düz TextBox; Roslyn syntax/compile var ama Emit/çalıştırma ve otomatik birim testi/sandbox yok. | Orta | Önce Python yolu ve güvenli sandbox tasarımı; oyun geliştirme ayrı paket. Kod çalıştırma için ayrı güvenlik onayı ve test. |
| DEN-031 | `PdfMaterialAnalyzer.cs:139`; `SourceMaterialDraftService.cs:149`; `MaterialReviewService.cs:95-96` | OCR ve YouTube altyazısı işlenmiyor; taranmış PDF/video kaynakları doğrudan öğretime dönüştürülemez. Kod sınırı dürüstçe belirtiyor. | Orta | Ayrı mimari/güvenlik/lisans değerlendirmesiyle OCR/altyazı paketi; şimdilik kullanıcı düzeltilmiş metin akışını koru. Taranmış PDF/altyazısız video testi. |
| DEN-032 | `StudentMemoryService.cs:41-63,72-91`; `DatabaseSchema.cs:1440-1452` | `sourceRef` yalnızca nonblank kontrol ediliyor; `expires_at` okunmuyor/filtrelenmiyor; konu notu varken genel notlar fallback'e kalabiliyor. Uydurma/expired not context'e girebilir. | Orta | Source event/topic/FK validasyonu, expiry filtresi, unique sourceRef ve topic+general politika testi. |
| DEN-033 | `EnglishHubViewModel.cs:557-560,633,1309-1323`; `TutorOrchestrator.cs:53-77` | English coach internal prompt'u genel `TutorOrchestrator.AskAsync` ile user turn gibi kaydedilebilir; internal instructions ve öğrenci yazması genel history/context'e karışabilir. | Orta | Dedicated coaching API kullan; internal turns'ü user chat session/persistence'tan ayır. Writing/roleplay sonrası normal chat testi. |
| DEN-034 | `AiTutorProviders.cs:214-220,398-423`; `AiCloudProviders.cs:67-74,213-217` | Cloud availability yalnızca key presence; factory her istekte yeni provider/HttpClient oluşturup dispose etmiyor. Yanlış connectivity confidence ve repeated request'te socket/resource riski. | Orta | Button adını config check yap veya safe validation ekle; shared/disposed HttpClient kullan. Unavailable endpoint ve repeated request resource testi. |
| DEN-035 | `AiTutorViewModel.cs:229-253`; `TeachingSessionService.cs:318-350` | “Geçmişi temizle” yalnızca `ai_interactions` siler; teaching answer_text, memory notes ve external events kalır. Kullanıcı tüm AI ilişkili kişisel verinin silindiğini sanabilir. | Orta | Kapsamı açık yaz veya ilgili verileri explicit confirm ile transaction'la sil; backup policy'yi belirt. Related tablo seed/clear testi. |
| DEN-036 | `Views/SettingsView.xaml:97,123,164`; `SettingsViewModel.cs:179-190,232-239` | Groq/Gemini/YouTube API key'leri düz `TextBox` ile gösteriliyor; ekran/screenshot/omuz üstü bakışta görünür. | Düşük | PasswordBox/secure input kullan; save/cancel'de değeri temizle. UI görünürlük kontrolü. |
| DEN-037 | `SolutionCoachService.cs:122-135`; `CodeCoachService.cs:187-203` | Full-solution leak check yalnızca normalized full solution substring; kısa çözüm ve paraphrase kaçıyor. AI ipucu üzerinden çözüm tamamı sızabilir. | Orta | Structural step/answer coverage ve conservative full-answer rejection; exact/paraphrased/short solution testleri. |
| DEN-038 | `MaterialStudyService.cs:135-142` | Mini-test doğru indeks `string.GetHashCode()` ile üretiliyor; process-randomized olduğu için regenerated mini-testin doğru seçeneği pozisyon değiştirebilir. | Düşük | SHA-256/stable hash veya deterministic shuffle; ayrı process/golden output testi. |
| DEN-039 | `AiTutorViewModel.cs:203,579-580,627`; `KNOWN_LIMITATIONS.md:28-29` | Genel sohbette varsayılan ilk teaching topic `ActiveTopicKey` oluyor; doküman normal sohbetin topic seçmediğini söylüyor. Topic içeriği/session beklenmeden bağlama ve veri paylaşımına girebilir. | Orta | Yalnızca aktif teaching veya explicit topic seçildiğinde TopicKey ver; docs/tests'i uyumlu yap. Fresh LoadHistory sonrası topicsiz AskAsync testi. |
| DEN-040 | `ErrorReporting.cs:26,34-46`; `App.xaml.cs:35-40`; `SensitiveDataRedactor.cs:15-26,35-58` | Log yazımı başarısız olsa bile “kayıt defterine yazıldı” mesajı dönebilir. Redactor `AIza...`, `gsk_...` ve bare `key=...` gibi formatları kapsamıyor; raw exception/UI error yolları redactor'sız olabilir. Gerçek sızıntı runtime kanıtı gerektirir (şüphe). | Düşük/Orta | Log sonucunu caller'a döndür; raw exception/stack/prompt tutma, comprehensive secret redaction ve UI fallback policy. Google/Groq key ve prompt içeren exception testleri. |
| DEN-041 | `TutorOrchestrator.cs:374-378,387-420`; `StudentMemoryService.cs:72-91`; `UntrustedContentGuard.cs:20-64` | Memory notes ve external `user_note` context'e güvenlik değerlendirmesi yapılmadan eklenebilir; prompt injection guard'ı bu yollara uygulanmıyor. Runtime exploit kanıtlanmadı; şüphe/risk. | Orta | Tüm untrusted context alanlarını aynı guard/policy'den geçir; şüpheli input'ta fail-closed fallback. Injection varyantı testleri. |

## 3. Doküman, sürüm ve teknik borç bulguları

| ID | Dosya/satır | Sorun | Öncelik | Önerilen çözüm / test |
|---|---|---|---|---|
| DEN-042 | `StudyOS.App.csproj:10`; `CHANGELOG.md:126`; `AppVersionInfo.cs:9-10` | Assembly sürümü `0.9.0`, CHANGELOG en son `v0.13.0`; release/build kimliği belirsiz. | Orta | Tek sürüm kaynağı; csproj/AppVersionInfo/CHANGELOG/release metadata eşitleme testi. |
| DEN-043 | `README.md:305`; `global.json:3`; `.github/workflows/dotnet-windows.yml:22` | README SDK `10.0.405`, global.json/CI `10.0.404`. | Düşük | Üç dosyayı aynı sürüme getir; temiz makine restore/build/test. |
| DEN-044 | `FEATURE_COMPLETENESS_MATRIX.md:3,18-20,36`; `ACCEPTANCE_CRITERIA.md:3,9-10`; `DECISIONS.md:4`; `DEPENDENCY_MAP.md:4`; `MASTER_ROADMAP.md:4,75`; `DEVELOPMENT_PLAN.md:4,20`; `TECHNICAL_DEBT.md:3`; `KNOWN_LIMITATIONS.md:105` | Birçok “güncel” doküman v38/868/874 taşıyor; Groq/Gemini/Auto ve yeni gizlilik kuralı eksik; KNOWN_LIMITATIONS “tutarlıdır” derken ACCEPTANCE_CRITERIA eski. | Orta | Tek güncel durum kaynağı; eski değerleri tarihsel snapshot olarak etiketle; README/matrix'i güncel AI modeline getir; doküman lint. |
| DEN-045 | `README.md:80,257`; `DECISIONS.md:14-18`; `DatabaseMigrationService.cs:77-107,291-335` | “Yalnızca eklemeli migration” ifadesi kontrollü rebuild/geçici DB/dosya değiştirme yoluyla çelişkili. Veri kaybı kanıtlanmadı. | Orta | Rebuild yolunu, koruyucu yedek ve doğrulamaları açıkla; v0/v1 rebuild, bilinmeyen tablo reddi, v39 mükerrer durdurma ve rollback testleri. |
| DEN-046 | `PHASE_STATUS.md:15,251-255`; `DEVELOPMENT_PLAN.md:20`; `AI_TUTOR_AUDIT.md:58` | Faz 4 COMPLETED gösteriliyor ama yalnızca P4-01/P4-02 kanıtlı; P4-03..P4-06 bekliyor. | Orta | Faz kapsamını netleştir; kalan paketleri PLANNED/IN_PROGRESS yap; acceptance gate kontrolü. |
| DEN-047 | `CHANGELOG.md:34-35`; `README.md:436`; eski audit raporları; `.git/refs/heads/fix/pr4-review`; untracked `MASTER_LEARNING_SYSTEM_2_PAKET_A.md` | Duplicate `P2-03` ID, faz/test maddesinin birleştirilmesi, eski audit'lerin snapshot etiketlenmemesi, eski branch ve untracked rapor workspace temizliğini bozuyor. | Düşük | ID'leri ayır, snapshot'ları etiketle, branch'i kullanıcı onayıyla birleştir/kaldır, untracked raporu bilinçli arşivle/commit'e dahil et. Branch diff/build/test ve doküman lint. |
| DEN-048 | `MainViewModel.cs:502,551` | Playback guard `softwarelab` anahtarını kontrol ediyor; actual page key `coding`. Coding'e giriş/yenileme sırasında playback durdurulabilir. | Düşük | Guard'ı actual page key ile eşle; coding giriş/çıkış playback testi. |

## 4. En önemli 10 sorun

1. **DEN-001 — Analytics ustalık metriği yanıltıcı** (Kritik)
2. **DEN-002 — Serbest metin yanlış pozitifleri mastery kanıtını bozuyor** (Kritik)
3. **DEN-003 — Öğrenilmiş konu/mastery kuralı tutarsız** (Yüksek)
4. **DEN-008 + DEN-009 — Plan/Dashboard ve öğrenme geçmişi birbirine bağlı değil** (Yüksek)
5. **DEN-004 + DEN-005 + DEN-006 — AI öğretmen pedagojik döngüsü eksik** (Yüksek)
6. **DEN-007 + DEN-010 + DEN-011 + DEN-013 + DEN-014 — Sağlayıcı/gizlilik/onay riskleri** (Yüksek)
7. **DEN-012 + DEN-016 + DEN-017 — Bulut yanıt etiketleri, gerçek API doğrulaması ve hata/kota davranışı** (Yüksek/Orta)
8. **DEN-015 + DEN-025 + DEN-026 + DEN-027 + DEN-028 — Sorbil izin, kaynak etiketi, rota guard ve süre politikası** (Orta)
9. **DEN-029 + DEN-030 + DEN-031 — İngilizce/yazılım/içerik kapsamı gerçek öğrenme hedeflerinin gerisinde** (Orta)
10. **DEN-042 + DEN-043 + DEN-044 + DEN-045 + DEN-046 + DEN-047 — Sürüm/doküman/faz/teknik borç temizliği** (Orta/Düşük)

## 5. Özellik durumu

| Alan | Durum | Not |
|---|---|---|
| TYT/AYT akademisi | **Kısmen güçlü** | Başlangıç rotaları, önkoşul/placement/yanlış defteri var; mastery metriği ve içerik derinliği denetlenmeli |
| İngilizce A1/A2 | **Kısmen güçlü** | Kelime/yanlış kelime/günlük ders/diyalog var; speaking/STT ve writing ölçümü eksik |
| Yazılım akademisi | **Kısmen güçlü** | C#/Web/algoritma/proje laboratuvarı ve Roslyn statik kontrol var; çalıştırma/sandbox/tam Python/oyun geliştirme yok |
| Planlama/analiz/yedek | **Kısmen güçlü** | Altyapı var; plan/Dashboard/öğrenme geçmişi entegrasyonu ve ustalık metriği sorunlu |
| Kaynak merkezi/PDF | **Kısmen güçlü** | Katalog/onay/PDF taslakları var; OCR/altyazı ve approval denetimi eksik |
| Multi-cloud AI altyapısı | **Kısmen tamam** | Groq/Gemini/DPAPI/Auto/usage var; gerçek API, consent ve pedagojik kalite kanıtlanmamış |
| Sorbil | **Manuel/izin bekliyor** | Manuel kayıt var; otomatik senkronizasyon ve Companion yok, izin `NotRequested` |
| AI öğretmen | **Kısmen tamam** | Deterministik ders çekirdeği ve sohbet var; otomatik hafıza/alternatif anlatım/kaynak sadakati/kalite metrikleri eksik |

## 6. Gerçek kullanıcı testleri kontrol listesi

1. **Onboarding:** Yeni kullanıcı profili/onboarding'i tamamlar; uydurma ilerleme veya saat oluşmaz.
2. **Plan oluşturma:** Haftalık plan ve günlük görev aynı çalışmayı bir kez gösterir; kaynak kaydı bilinir.
3. **Derse başlama:** UI → ViewModel → Service → DB → UI akışı; aktif oturum yeniden açıldıktan sonra korunur.
4. **Quiz yanlış cevabı:** `question_errors`, review item ve learning activity oluşur; duplicate kayıt yoktur.
5. **Serbest metin yanlış cevabı:** Eksik/alt-dize cevap doğru sayılmaz; retry aynı adımda kalır; mastery kanıtı yanlış üretilmez.
6. **Ertesi gün:** Kaldığı yerden devam, SRS vadesi ve yanlış defteri tutarlı.
7. **İngilizce A1:** Günlük ders/kelime/yanlış kelime çalışır; mikrofon yoksa telaffuz puanı üretilmez.
8. **C# projesi:** Kod kaydedilir, Roslyn syntax/compile geri bildirimi verilir; çalıştırma veya birim testi iddiası yoktur.
9. **AI sağlayıcı ayarları:** Groq/Gemini anahtarları ayrı DPAPI kayıtlarında; Gemini riêng privacy onayı olmadan istek gitmez; bağlantı testi yalnızca kullanıcı tıklayınca gerçek ağ çağırır; loglarda anahtar yok.
10. **Sağlayıcı değişimi:** Groq → Gemini geçişinde eski sohbet turları açık çapraz onayı olmadan yeni provider'a gitmez.
11. **İnternet kesintisi:** Cloud isteği yapılmaz; Offline Basic dürüst etiketle fallback verir.
12. **Uygulama yeniden başlatma:** Plan, oturum, not ve yanlış kayıtlar korunur; duplicate görev oluşmaz.
13. **Sorbil manuel kayıt:** Harici/yerel süre ayrımı ve rota modu davranışı açık; yerel mastery değişmez.
14. **PDF harici AI:** PDF A için verilen onay PDF B'ye taşınmaz; karışık taranmış PDF approval'ı engellenir.
15. **Yedek/restore:** Aynı kullanıcıda veri korunur; farklı kullanıcı/cihazda DPAPI anahtarı için açık uyarı verilir.
16. **Eşzamanlı işlem:** Aynı görev/etkinlik iki bağlantıyla tekrarlandığında duplicate kayıt oluşmaz.

## 7. Bağımlılıklara göre sonraki fazlar

1. **Faz B doğrulama:** Kullanıcı onaylı gerçek Groq/Gemini manuel bağlantı testi; CI zaten success.
2. **Kanıt bütünlüğü:** DEN-001/002/003 düzeltmesi; tek mastery kuralı ve regresyon testleri.
3. **Plan/Dashboard entegrasyonu:** DEN-008/009; tek görev/ilişkili kayıt ve öğrenme aktivitesi.
4. **AI pedagojisi ve gizlilik:** P4-03..P4-06, Gemini consent, legacy sağlayıcı göçü, provider/session izolasyonu, offline bağlam, usage/hata yönetimi; kanıt bütünlüğü tamamlandıktan sonra kalite metrikleri.
5. **İçerik derinliği:** Python/oyun geliştirme, İngilizce speaking/writing, C# sandbox; sandbox için ayrı güvenlik onayı.
6. **Sorbil:** İzin süreci önce; izin gelirse veri kaynağı/event ID/dedupe/rota guard ve Companion.
7. **Teknik borç/doküman:** Sürüm, SDK, migration açıklaması, faz durumları, branch/workspace temizliği.

## 8. Pozitif doğrulamalar

- Sorbil izin belgesi `NotRequested`; src içinde Companion/Native Messaging/scraping kodu bulunamadı.
- Groq/Gemini anahtarları ayrı DPAPI kayıtlarında; Auto failover için failover + çapraz veri onayı şartı var.
- Gizlilik varsayılanı kapalı: hafıza notları/harici metadata yalnız açık onayla AI bağlamına ekleniyor.
- SmartPlan önerilerinde `startTime=null` gönderiliyor; uydurma saat üretilmiyor; aynı başlıklı blok tekrarı kontrolü var.
- XAML statik taramasında `Command`/`Click`siz Button bulunamadı.
- Offline Basic, OCR, telaffuz ve kod çalıştırma sınırları kod/arayüzde dürüstçe etiketleniyor.
