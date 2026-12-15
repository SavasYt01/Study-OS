# FAZ 1 DENETİMİ — Study OS Gelişim Analizi (Kişisel Öğrenme Sistemi Vizyonu)

Denetim tarihi: `a59ede6` sonrası · Şema v24 · 549/549 test (Debug + Release) · Release build 0 hata.
**Kod değişikliği YAPILMADI.** Bu rapor, "kişisel öğrenme sistemi" vizyonuna göre mevcut sistemin
gerçek gücünü, yüzeysel kalan yerleri ve 8 fazlı gelişim planını belirler.

---

## 1. Güncel envanter (önceki denetimlerden bu yana değişenlerle)

| Alan | Güncel durum |
|---|---|
| Kod | 151 C# + 34 XAML dosyası, tek WPF projesi + test projesi |
| Veritabanı | SQLite, **şema v24**, 71 tablo, idempotent migration altyapısı (`ExecuteScriptIdempotentAsync`) |
| Navigasyon | 23 ekran: dashboard, planner, plan, subjects, topic-map, learning-hub, learning, course-center, english, coding, wrongbook, questions, exams, analytics, ai, achievements, settings, focus, mind, notes, reading, library, resource-catalog |
| İçerik | TYT Matematik **5 konu**, İngilizce A1 **18 konu**, C# Başlangıç **12 konu** |
| Öğrenme | 7 durumlu mastery (NotStarted→Mastered→NeedsReview), kanıt tabanlı (`mastery_evidence`), 21 gün gerileme kuralı |
| SRS | `ReviewSchedulingService` merdiveni 1-3-7-14-30 gün; `learning_review_items` + legacy yansıma tek kuyrukta (`PendingReviewConsistencyTests` ile sabitlenmiş) |
| AI | 3 sağlayıcı: Offline (kural tabanlı) / Ollama / Harici; `StudentContextService` yapılandırılmış bağlam; günlük + haftalık rapor intent'leri |
| Planlama | `StudyPlanService` (blok, görev türü, durum), `SmartPlanService` (gerçek veriden günlük öneri + haftalık değerlendirme), erteleme cezasız |
| Test | 549 test, 57 dosya; UI yükleme testleri (WpfViewLoadTests) ve tutarlılık regresyonları dahil |
| PLOS fazları | Smart Planner, English Academy, Software Academy, AI Coach, Dashboard öğrenme alanları — hepsi commit'li |

---

## 2. Vizyonun 8 bölümlük ana ekranına karşı mevcut durum

| Vizyon bölümü | Karşılığı | Durum |
|---|---|---|
| Bugün | Dashboard: görevler, günlük hedefler, bugünün önerisi, üç öğrenme alanı kartı | **Var, güçlü** |
| Öğrenme yolum | `topic-map` + `learning-hub` aşamalı ilerleme; SubjectProgress çubukları | **Var, Duolingo tarzı görsel yol eksik** |
| Akademiler | `course-center` (TYT) + `english` (7 sekme) + `coding` | **Var; TYT içerik derinliği yetersiz** |
| Tekrar merkezi | Dashboard "tekrar gerekli" kartı + `wrongbook` + learning-hub tekrar kuyruğu | **Var; tekilleştirilmiş ayrı bir "Tekrar Merkezi" ekranı yok** |
| AI Öğretmen | `ai`: 3 sağlayıcı, günlük/haftalık rapor, geçmiş temizleme | **Var, güçlü** |
| İstatistikler | `analytics`: günlük ritim, haftalık özet, netler, koç 7 bölüm | **Var; aylık trend ve takvim görünümü yok** |
| Kaynaklarım | `resource-catalog` + `library` + `notes` + PDF çalışma alanı + PDF→materyal üretici | **Var, güçlü** |
| Profil | `achievements`: XP (yalnızca gerçek öğrenme kanıtı), seviye, seri, rozetler; `student_profile` | **Kısmen: ayrı "profil + öğrenme geçmişi" ekranı yok** |

## 3. Öğrenme takibi — vizyonun madde listesine karşı

Prompt'taki "Present Simple raporu" maddeleri tek tek kontrol edildi:

| Kaydediliyor mu? | Nasıl |
|---|---|
| Konu ne zaman öğrenildi | `topic_progress.updated_at` + `mastery_evidence` |
| Kaç ders tamamlandı / soru / doğru-yanlış | `learning_sessions`, `learning_steps`, `question_attempts` |
| Hangi soru tiplerinde zorlanma | `question_attempts.is_correct` + soru tipi; yanlış analizi `question_errors` |
| Tekrarlanan hata türü | `question_errors.error_reason` (sabit neden listesi) + `ReviewSchedulingService.Guidance` |
| Anlama seviyesi | 7 durumlu mastery, kanıt ağırlıklı (yüzde değil) |
| Son tekrar / sonraki tekrar | `learning_review_items.due_at`, `flashcards.next_review_at`, `review_history` |
| Günlük süre, XP, görevler, seri | `study_sessions`, `daily_missions`, AchievementService (XP = mastery_evidence kanıtı; ekran açma XP vermez) |

**Sonuç: veri modeli vizyonun istediği her şeyi zaten tutuyor. Eksik, VERİNİN KULLANICIYA GÖSTERİLME BiÇİMİ:**

1. **Gün bazlı geçmiş takvimi yok** — "geçmiş günleri takvimden görme" isteği için hiçbir ekranda takvim/geçmiş gün gezinme yok (Analytics güncel haftaya bakıyor).
2. **Konu bazlı gelişim raporu kartı yok** — TopicDetail'de quiz istatistikleri var ama vizyondaki tek kartlık özet (ilk çalışma, çözülen soru, tekrarlanan hata türü, durum, sonraki öneri) biçiminde birleştirilmiş görünüm yok.
3. **Aylık trend yok** — Analytics günlük + haftalık; "önceki aya göre gelişim" karşılaştırması yok.
4. **Seviye doğrulama testi yok** — konu başına mini quiz var; "öğrendiğini ayrı bir kısa sınavla doğrula" akışı (mastery'yi "verified" yapan) yok.

## 4. AI — offline/online mimarisi

- **Offline (çalışıyor):** kural tabanlı öğretmen (konu ipuçları, yanlış analizi, günlük/haftalık rapor), `TeachingFeedbackService`, `SubjectStrategy` (ders-tipi bazlı strateji), `StudyMaterialGenerator` (PDF'ten kart/soru — "kontrol bekliyor" doğrulama durumuyla), `WritingFeedbackService`, `EnglishConversationService` (metin tabanlı 8 adım).
- **Online (isteğe bağlı, çalışıyor):** Ollama + harici sağlayıcı adapter'ları; bağlantı testi, fallback offline'a, anahtarlar `app_settings`'te (kaynak koda gömülü değil).
- **Gerçek boşluklar:**
  1. Online AI "ders üretme / uzun metinden ders çıkarma" yolunda offline üreticiye kıyasla ek yetenek kullanmıyor (sağlayıcı yalnızca soru-cevap).
  2. Kaynak araştırma (YouTube/Wikimedia/Open Library) AI öneri akışına bağlı değil; Content Hub'da ayrı duruyor.
  3. Yanıt iptali (CancellationToken) soru-cevap akışında VM tarafına tam bağlanmamış.

## 5. Kaynaklar ve müfredat derinliği

| Akademi | Mevcut | Eksik |
|---|---|---|
| TYT Matematik | 5 konu (temel kavram→problem) | Müfredat kapsamı çok küçük; kolaydan zora alıştırma merdiveni + konu testi + tekrar sınavı ayrımı kısmi |
| İngilizce | A1 18 konu, kelime + okuma + düzensiz fiil + konuşma(metin) + yazma kontrolü | **Dinleme/TTS yok** (`System.Speech` hiç kullanılmıyor — çevrimdışı ücretsiz Windows TTS en doğal çözüm); A2+ müfredat yok |
| Yazılım | C# 12 konu + algoritma lab + mini proje | HTML/CSS/JS yolu yok; kod çalıştırma sandbox'ı yok (kod okuma/hata bulma ile aşılmış); proje değerlendirme rubriği yok |

Kaynak doğrulama disiplini iyi: AI üretimi içerik işaretleniyor, doğrulanmayanlar "kontrol bekliyor" havuzunda.

## 6. Offline-first ve senkronizasyon

- Çekirdek tamamen offline: dersler, tekrar, plan, AI (offline öğretmen), istatistikler internet olmadan çalışır. İnternet işlemleri ayrı servislerde.
- **Senkronizasyon yok** — tek kullanıcı, tek cihaz hedefi için `BackupService` (tam yedek + raporlu geri yükleme) yeterli; bulut senkron bu vizyonda gerekli değil (öneri: gerekçesiyle kapsam dışı bırakılsın).

## 7. Test ve kalite

- 549/549 test; 449 test metodu; migration, SRS tutarlılığı, bekleyen-tekrar tutarlılığı, UI yükleme ve XAML resource testleri mevcut.
- Zayıf nokta: VM'lerin çoğu test ediliyor ama ekran-ekran akış testleri (UI flow) sınırlı; yeni eklenecek takvim/profil ekranları için WpfViewLoadTests desenine uymak zorunlu.

## 8. GERÇEK EKSİKLER (öncelik sırasıyla, dosya bazında)

| # | Eksik | Etkilenecek dosyalar | Zorluk |
|---|---|---|---|
| 1 | Gün bazlı öğrenme geçmişi + takvim görünümü | yeni `LearningHistoryService`, `AnalyticsViewModel/View`, şema v25 (günlük rollup gerekmez — `study_sessions`/`daily_missions` üzerinden sorgulanır) | Orta |
| 2 | Konu gelişim raporu kartı (tek kartlık özet) | `TopicDetail` + `EducationContentService` + `LessonSessionService` okuma metodu | Orta |
| 3 | Aylık trend + önceki ay karşılaştırması | `AnalyticsViewModel/View` | Orta |
| 4 | Seviye doğrulama testi akışı (mastery verify) | `LessonSessionService`, `LearningHubViewModel`, şema: `topic_progress` doğrulama kanıtı | Orta |
| 5 | Tekrar Merkezi: tek ekran (SRS + yanlış + kelime kuyruğu birleşik) | `WrongBookViewModel`/yeni view ya da learning-hub sekmesi | Küçük-Orta |
| 6 | Duolingo tarzı görsel öğrenme yolu (path görünümü) | `LearningHubView` / `topic-map` | Orta |
| 7 | Dinleme (Windows TTS, çevrimdışı ücretsiz) | yeni `TtsService`, `EnglishHubViewModel`, csproj | Orta |
| 8 | TYT Matematik müfredat genişletmesi (5→~20 konu) + alıştırma merdiveni | `EducationContentCatalog` | Büyük ama mekanik |
| 9 | A2 müfredat iskeleti + HTML/CSS/JS yolu | `EducationContentCatalog` | Orta |
| 10 | Online AI'nin ders üretme/yorum yeteneği (fallback offline) | `AiTutorProviders`, `StudyMaterialGenerator` | Orta |
| 11 | AI yanıt iptali + sağlayıcı akışına kaynak arama bağlama | `AiTutorViewModel`, `DiscoveryServices` | Küçük |
| 12 | Profil ekranı: XP/seviye/rozet + öğrenme geçmişi + profil düzenleme tek yerde | `AchievementsViewModel/View` genişletme | Orta |

**Zaten güçlü olan, dokunulmayacaklar:** mastery motoru, SRS kuyruk birleşimi, günlük görev üretimi, PDF analizi, planlayıcı, AI sağlayıcı fallback mimarisi, sahte veri yok ilkesi.

## 9. Önerilen faz planı (vizyonun 8 fazıyla hizalı)

| Faz | Hedef | Kapsam |
|---|---|---|
| 2 | Öğrenme geçmişi ve gelişim raporları | Eksik #1, #2, #3 — takvim, konu raporu kartı, aylık trend (hepsi gerçek veriden) |
| 3 | Öğrenme yolu + tekrar deneyimi | Eksik #5, #6 — Tekrar Merkezi, görsel öğrenme yolu |
| 4 | İçerik derinliği | Eksik #8, #9 — TYT genişletme, A2 iskeleti, HTML/CSS/JS |
| 5 | Offline AI güçlendirme | Eksik #4 (verify akışı offline öğretmenle bağlanır), #11 |
| 6 | Online AI genişletme | Eksik #10 — ücretli bağımlılık yok, offline fallback korunur |
| 7 | Dinleme + profil | Eksik #7, #12 |
| 8 | Polisaj | Build, test, UI denetimi, changelog, sürüm |

Her faz: ayrı commit, yeni testler, 549+ taban regresyon korunur, mevcut motorlar genişletilir (paralel sistem yok).

---

## 10. Karar bekleyen sorular (Faz 2 öncesi)

1. Faz 2'den (öğrenme geçmişi + raporlar) başlama onayı.
2. TTS için `System.Speech` (Windows yerel, çevrimdışı) kabul mü — Faz 7'ye bırakılabilir.
3. TYT müfredat genişletmesi (Faz 4) içerik yazımı büyük iş; hangi konuların öncelikli olacağı kullanıcı tercihi.
