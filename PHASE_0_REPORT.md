# PHASE 0 AUDIT — STUDY OS 2.0 DÖNÜŞÜMÜ

Tarih: 2026-02-08 · Kod değişikliği YAPILMADI · Commit/push YOK
Kapsam: gerçek repo keşfi (şema v21, 46 servis, 29 ViewModel, 22 XAML görünüm, 67 tablo, 442 test)

---

## 1. MEVCUT MİMARİ RAPORU

**Katmanlar:** `Views/` (XAML, code-behind ince) → `ViewModels/` (CommunityToolkit.Mvvm, ObservableObject/RelayCommand) → `Services/` (46 servis, iş mantığı) → `Data/` (DatabaseSchema v21, DatabaseMigrationService — eklemeli, atomik File.Replace, doğrulama + koruyucu yedek; EntityRepository — ham SQLite + parametreli).

**Veri standartları** (şema yorumunda belgeli, B17 kararı): zaman damgaları UTC; study_sessions.started_at/ended_at ve question_errors.next_review_at YEREL; takvim değerleri "yyyy-MM-dd".

**Testler:** 442/442 xUnit; izole TempDatabase; migration, backup, bug-regresyon, tasarım-token ve XAML yükleme testleri mevcut.

## 2. MEVCUT ÖZELLİK HARİTASI (öğrenmeyle ilgili olanlar)

| Mevcut | Durum | 2.0 için rolü |
|---|---|---|
| `content_topics` (stable_key, summary, **objectives, prerequisites, explanation, examples, rules**) + `content_tracks` | ✅ Var, seed'li | Ders omurgası — yeniden kullanılır |
| `lesson_exercises` (prompt, hint, answer, solution) + `lesson_quiz_map` → `questions` | ✅ Var | Alıştırma + quiz adımları — genişletilir |
| `LearningHubViewModel` | ✅ Konu anlatımı + alıştırma + quiz akışı (choise yükleme, cevap, geri bildirim) | LessonOrchestrator'ın çekirdeği — sıfırdan yazılmaz |
| `questions` + `question_attempts` (chosen_option, is_correct) | ✅ Var | Değerlendirme kanıtı — genişletilir (format, confidence) |
| `topic_progress` (not_started/in_progress/needs_review/learned + 4 kaynak sinyali) | ✅ Var | Mastery modelinin temeli — durum seti genişletilir |
| `learning_review_items` (SM2 benzeri interval 0-3 kalite, repetitions, due_at, is_mastered) + `review_events` | ✅ Var | SRS — FSRS benzeri ağırlıklar değerlendirilir; ikinci sistem YAZILMAZ |
| `AiTutorViewModel` | Kural tabanlı intent + geçmiş | "AI" iddiası yok — adlandırma/etiketleme netleştirilir |
| Dashboard + `AcademicCoachService` | ✅ Tekrar sayacı, öneri, rhythm | Coach'a dönüştürülür (START LEARNING birincil eylem) |
| Planner + Haftalık Plan (bloklar, sayaç, şablon, weekly_plan:{id} oturumları) | ✅ Bu oturumda güçlendirildi | Akıllı planlama buraya bağlanır; üçüncü sistem yok |
| WrongBook, SRS, flashcards | ✅ | Hata analizi + tekrar kaynağı |
| PDF Workspace, Notes, Reading, Resource Catalog | ✅ | Materyal çalışma alanı (Faz 5) |
| AchievementService (XP/Level/Streak) | ✅ | Pozitif pekiştirme — yanlış davranış ödülleri düzeltilir |
| Focus (timer, dual-n-back, habits) | ✅ | Ders içi odak seçeneği |

## 3. TEKRAR/YINELANAN İŞLEV HARİTASI

1. **Tekrar/planlama ikilemesi:** learning_review_items vs legacy_review_schedule vs question_errors.next_review_at vs flashcards.next_review_at — dört tekrar yeri. Dashboard zaten birleşik sayıyor. → Faz 3'te tek "bugünün tekrarı" boru hattına bağlanır; yeni tablo yok.
2. **Üç konu listesi:** content_topics (içerik) + topics (kullanıcı) + topic_content_links (eşleme). Doğru ayrım; eşleme arayüzü zaten var. → Yeni modül eklenmez.
3. **Süre takibi:** study_sessions (dashboard) + weekly_plan:{id} (plan sayacı). Tek tabloda birleşik; not etiketi ile ayrım. → Tamam.
4. **XP kaynakları:** AchievementService bugün ekrana bakma benzeri etkinlikleri de ödüllendirebilir → Faz 6'da XP kuralları gerçek öğrenme kanıtına bağlanır.

## 4. ÖĞRENME DENEYİMİ BOŞLUK ANALİZİ (2.0'ın gerçek işi)

| # | Boşluk | Kanıt |
|---|---|---|
| G1 | **Girişten derse tek adım yok** — Dashboard istatistik + öneri metni veriyor ama "başla" eylemi konu seçimi yükünü öğrenciye bırakıyor | DashboardViewModel'de lesson bağlantısı yok |
| G2 | **Ders akışı kısmi** — anlatım + alıştırma + quiz var ama: ön koşul kontrolü adımı, kademeli ipucu (3 seviye), hata açıklaması, ders özeti, mastery değerlendirmesi adımları eksik/bağımsız | LearningHubViewModel akışı; lesson_exercises tek hint alanı |
| G3 | **Cevap değerlendirme zayıf** — exercises string eşitliğiyle; matematikte 0,5 vs 0.50 gibi biçimler, sayısal tolerans yok | lesson_exercises.answer TEXT; normalize yok |
| G4 | **Mastery kanıtsız** — topic_progress 4 sinyal (aç/kirala/quiz/alıştırma) + tek quiz "learned" yapabilir; zamanla gerileme (needs_review) kanıta dayalı değil | LearningProgressPolicy |
| G5 | **SRS tek kalite skalası** — 0-3; Again/Hard/Good/Easy ayrımı, günlük iş yükü dengesi yok | ReviewSchedulingService.Schedule |
| G6 | **Dersler konu tipinden bağımsız tek kalıp** — matematik/İngilizce/yazılım aynı akış; kod çıktı tahmini, boşluk doldurma, eşleştirme tipi yok | lesson_exercises tek tip |
| G7 | **Materyal → ders borusu yok** — PDF/Not içeriğinden üretim (özet, kart, soru) akışı bağlanmamış; "üretilmiş + doğrulanmamış" etiketi yok | PdfWorkspace bağımsız |
| G8 | **Günlük görev/mission kavramı yok** — plan blokları var ama öğrenme hedefli görev üretimi yok | Planner görev bazlı, öğrenme motoruyla bağlı değil |
| G9 | **Beceriler/ön koşullar metin** — prerequisites TEXT; makine-okur değil; öğrenme haritası dekoratif olur | content_topics.prerequisites |
| G10 | **Erişilebilirlik** — klavye navigasyonu kısmi; reduced-motion tercihi yok; durum çoğunlukla renk-kodu | XAML denetimi |

## 5. ÖNERİLEN MİMARİ (mevcut üzerine eklemeli)

```
Services/Learning/
  LessonOrchestrator      → 12 adımlı ders akışı (4.1); LearningHub akışını genişletir
  AnswerEvaluationService → tip bazlı değerlendirme: çoktan seçmeli, sayısal (tolerans+normalizasyon),
                            kısa yanıt (normalize), doğru/yanlış, kod çıktısı; string-equality yalnız
                            son çare + "verification: generated" etiketi
  MasteryService          → kanıt tabanlı 7 durum (Not Started…Mastered + Needs Review);
                            topic_progress genişletilir; gerileme kurallı ve görünür
  HintEngine              → lesson_exercises.hint'e 2. seviye ipucu; "çözümü göster" üçüncü adım
  MissionService          → günlük görev üretimi (tekrar + zayıf konu + kısa ders); Planner/Plan'a yazar
  SubjectStrategy         → konu tipine göre adım kalıbı (matematik: çözümlü örnek + sayısal;
                            İngilizce: kelime SRS + boşluk doldurma; yazılım: çıktı tahmini + debug)
  RecommendationService   → "şimdi ne çalış" (AcademicCoachService ile birleşik)
```
**Kural yok:** ReviewScheduler ayrı yazılmaz (mevcut SRS genişletilir), Planner üçüncüsü yazılmaz, topic tablosu çoğaltılmaz, "AI öğretmen" iddiası eklenmez.

## 6. VERİTABANI DEĞİŞİKLİK TEKLİFİ (v22+, tamamı eklemeli)

| Tablo | Amaç | Not |
|---|---|---|
| `learning_sessions` | Ders oturumu kaydı (topic_key, style quick/standard/deep, adım ilerlemesi, başlangıç/bitiş) | study_sessions ile karışmaz; çakışmaz |
| `lesson_hints` | topic_key + exercise_id + seviye 1-2 ipucu | yalnız seed/hazır içerik |
| `mastery_evidence` | topic_key + olay tipi (correct/wrong/recall/regression) + ağırlık + tarih | MasteryService bunu okur; topic_progress görüntü katmanı kalır |
| `daily_missions` | tarih + tip + hedef + tamamlanma | MissionService |
| `question_attempts` ALTER | + `question_type`, `confidence` (0-2, opsiyonel), `session_id` | eklemeli ADD COLUMN |
| `learning_review_items` ALTER | + `ease`/`stability` kolonları (FSRS geçişi için boş başlar) | mevcut interval davranışı korunur |

Yok olan tablo yok; tüm migration'lar mevcut MigrationService test kalıbıyla (temiz kurulum, tekrarlı migration, eski v1→v21 temsili DB, kesintiye uğramış migration) test edilir.

## 7. UI TASARIM TEKLİFİ (mevcut kimlik korunur)

1. **Dashboard → Öğrenme Kapısı:** üstte tek büyük **"ÖĞRENMEYE BAŞLA"** birincil eylem (öneri + süre + kazanım alt yazılı). Bugünkü öneri/tekrar/kartlar altına iner. Yeni kart eklenmez — mevcutlar yeniden sıralanır.
2. **Ders ekranı (LearningHub güçlendirme):** adım göstergesi (1/8), tek birincil eylem, kademeli ipucu butonu ("İpucu 1/3"), yanlışta "neden yanlış" paneli, sonunda özet + mastery durumu + "tekrar planlandı" bilgisi.
3. **Öğrenme haritası:** content_topics.prerequisites ayrıştırılıp gerçek bağlarla çizilir (konu başına basit dikey şerit; dekoratif ağaç değil).
4. **Kontrast/odak:** mevcut tema token'ları korunur; FocusVisualStyle ve AutomationProperties standartlaştırılır; reduced-motion için mevcut animasyonlar tercih bayrağına bağlanır.

## 8. ÖNCELİKLİ UYGULAMA PLANI

| Faz | İçerik | Çıktı kriteri |
|---|---|---|
| **1 — Gerçek ders (en kritik)** | LessonOrchestrator + 12 adımlı akış + HintEngine + AnswerEvaluationService (sayısal/normalizasyon) + learning_sessions tablosu. Mevcut seed matematik konularıyla uçtan uca ders | Bölüm 20'deki 15 madde; yeni testlerle |
| **2 — Öğretim motoru** | SubjectStrategy (mat/İng/yazılım kalıpları), yanlış cevap → kavram + daha basit alıştırma önerisi, misconception tespiti (yanlış seçenek dağılımı) | Her ders tipi için ayrı akış testi |
| **3 — Kişiselleştirme** | MasteryService (7 durum + kanıt + gerileme), RecommendationService, SRS Again/Hard/Good/Easy + günlük tekrar bütçesi, Daily missions | Mastery geçiş/gerileme testleri |
| **4 — Ders tipi derinleştirme** | Matematik görselleri (sayı doğrusu/kesir şeması XAML), yazılım çıktı-tahmin/debug tipleri, İngilizce tanıma/hatırlama ayrımı | Konu tipi başına kabul testi |
| **5 — Materyal çalışma alanı** | PDF/Not → özet/kart/soru üretimi (etiketli: "üretilmiş, doğrulanmamış"), kaynak/sayfa referansı korunur | Üretilen içerik etiketleme testi |
| **6 — Motivasyon** | Öğrenme haritası, gerçek XP kuralları, haftalık öğrenme özeti; ceza/streak-suçluluk yok | XP kural testleri |
| **7 — Entegrasyonlar** | YouTube/Open Library/MS Learn/AnkiConnect — yalnızca doğrulama adımı geçenler; cache + timeout + offline fallback; çekirdek özellik bağımlılığı YOK | Sağlayıcı başına doğrulama kaydı |
| **8 — Cila** | Erişilebilirlik, performans, UI tutarlılık, dokümantasyon, regresyon | Tam doğrulama koşusu |

**Faz 1 dışındaki her faz ayrıca onaylanır; her faz sonunda rapor + test çıktısı sunulur.**

## 9. BİLİNEN SINIRLAR (dürüst kayıt)

- Kod çalıştırma (yazılım dersleri için): ana süreçte güvenilmeyen kod ÇALIŞTIRILMAZ; Faz 4'te yalnız "çıktı tahmini" ve statik analiz tipleri gelir — gerçek kod yürütme opsiyonel ve izole gerektirir.
- Yerel AI (Ollama): Faz 7 değerlendirmesi; çekirdek öğretim kural tabanlı kalır ve bu bilinçli bir tasarım.
- Konu içerik kalitesi: mevcut seed içerik sınırlı; Faz 1 mevcut içerikle uçtan uca ders verir, onlarca boş konu üretilmez.
