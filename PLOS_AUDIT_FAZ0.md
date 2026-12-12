# FAZ 0 DENETİMİ — Personal Learning Operating System (PLOS)

Denetim tarihi: ba42158 sonrası · Şema v23 · 514/514 test · Debug + Release build başarılı.
Kod değişikliği YAPILMADI; bu rapor mevcut sistemler ile yeni modüllerin bağlantı noktalarını belirler.

---

## 1. Planlama sistemi — var olan: %70, gerçek eksik: AI katmanı

**Varsayılan (çalışan):**
- `PlanView` + `PlanViewModel` + `StudyPlanService`: haftalık blok planı (`weekly_plan_blocks`: week_start, day_offset 0-6, start_time, duration_minutes, category, note, is_done), blok başlat/durdur (`StartBlockSessionAsync`/`StopBlockSessionAsync` → `study_sessions.duration_seconds`), **planlanan vs kaydedilen süre** (`WeekSummary`), şablon kaydet/uygula (`plan_templates`), "geçen haftayı kopyala".
- `PlannerView` + `PlannerService`: `BuildReplanPreviewAsync` / `ApplySuggestionsAsync` (erteleme/replan önerisi + onay akışı), `GetDurationComparisonAsync`, `school_schedule` + `study_availability` tabloları var.
- Analytics haftalık özet satırları, blok tamamlama oranı, netler.

**Gerçek eksikler (dosya bazında):**
1. `PlanView`: **saat çizelgeli günlük görünüm** yok (haftalık grid var; gün bazlı saat akışı görünümü yok).
2. Blok `category` serbest metin; **görev türü sabit listesi** (yeni konu / tekrar / soru / deneme / kelime / dinleme / kodlama…) ve buna bağlı renk/filtre yok.
3. **AI program önerisi yok**: `StudyPlanService` kullanıcı elle girer; SRS vadesi gelen tekrarlar, zayıf konular ve müsait saatlerden otomatik öneri üreten katman yok (`PlannerService.BuildReplanPreviewAsync` yalnızca erteleme senaryosu için).
4. **Haftalık AI değerlendirme raporu yok**: Analytics sayılar gösteriyor; "gelecek hafta ne değişmeli" içeren birleştirilmiş rapor yok.
5. `school_schedule`/`study_availability` verisi plan önerisine bağlanmamış.

## 2. İngilizce sistemi — var olan: kelime+SRS+okuma güçlü; beceri sistemi zayıf

**Varsayılan (çalışan):**
- `EnglishHubViewModel` + `VocabularyService`: flashcards (SRS'e bağlı `RecordStudyOutcomeAsync`: hatırladım/zor/hatırlayamadım → interval), çoktan seçmeli, EN→TR, TR→EN, boşluk doldurma, yazılı cevap, karışık tekrar (interleaving modu **zaten var**), düzensiz fiiller, okuma metinleri + kelime tıklama + anlama soruları (`reading_texts`/`reading_questions`).
- `EnglishSeedService`: özgün A1/A2 kelime havuzu (telaffuz + örnek cümle + Türkçe).
- ContentHub'da `ingilizce-a1` track'i LearningHub ders akışına bağlı.

**Gerçek eksikler:**
1. **A1 gramer müfredatı yok**: ContentHub'da yalnızca 5 konu (To Be, zamirler…); prompt'taki 22 konuluk A1 programı içerik kataloğunda değil.
2. **Listening**: ses/SES altyapısı yok. (Çözüm önerisi: Windows yerel TTS — `System.Speech.Synthesis` — çevrimdışı ve ücretsiz.)
3. **Speaking**: konuşma öğretmeni/yazı diyalog modu yok; telaffuz değerlendirme yapılmıyor (doğru — sahte puan da üretilmiyor).
4. **Writing**: "yazılı cevap" tipi var ama serbest cümle yazma + hatanın türüne göre Türkçe düzeltme/geri bildirim yok.
5. **Beceri bazlı ilerleme** (listening/speaking/reading/writing/grammar/vocabulary ayrı takip) yok; tek flashcard ustalık metriği var.
6. **Günlük İngilizce rutini** (5+5+10+10+5) planlayıcıya bağlı değil.

## 3. Yazılım sistemi — var olan: algoritma lab + 5 C# dersi; akademi eksik

**Varsayılan (çalışan):**
- `SoftwareLabViewModel` + `AlgorithmLabService` + `AlgorithmLabCatalog`: veri yapıları/algoritmalar adım adım görselleştirme (oynat, hız, ileri/geri).
- `csharp-baslangic` ContentHub track'i: 5 Topic (C# Nedir, Değişkenler, if/else, döngüler, Metotlar) — anlatım + örnek + mini test LearningHub akışıyla.
- `mastery_evidence` + `learning_sessions` ders kanıtı zaten kaydediliyor.

**Gerçek eksikler:**
1. **C# yolu 5 konu**; 35 konuluk tam yol (sınıflar, koleksiyonlar, LINQ, istisnalar, dosya, async, WPF/MVVM, SQLite, Git…) yok.
2. **Alıştırma tipleri eksik**: çıktı tahmini, kod tamamlama, hata bulma soru tipleri ContentHub soru motorunda yok (`question_attempts` motoru çoktan seçmeli).
3. **Kod editörü / kod çalıştırma yok**. Güvenli çalıştırma için: ilk aşamada metin bazlı değerlendirme + opsiyonel izole `dotnet run` süreçli çalıştırma (timeout + geçici klasör) mimarisi gerekli.
4. **Proje takibi** (gereksinim → adımlar → tamamlama kanıtı) yok.
5. HTML/CSS/JS, Git, oyun yolları yok (genişletilebilir track mimarisi hazır).

## 4. AI sistemi — var olan: sağlayıcı mimarisi + bağlam; koç yetisi eksik

**Varsayılan (çalışan):**
- `AiTutorProviders.cs`: 3 mod (çevrimdışı kural / Ollama / OpenAI-uyumlu harici), `AiProviderManager` açık fallback, DPAPI şifreli anahtar.
- `StudentContextService`: tekrar/görev/kart/zayıf konu/hata nedenleri bağlamı (Analytics ile aynı tekrar kaynağı).
- `OfflineTutorService`: kural tabanlı Türkçe öğretmen; `ai_interactions` geçmişi.

**Gerçek eksikler:**
1. Bağlam **planlayıcı verisini** (haftalık bloklar, gerçekleşen süre) içermiyor.
2. **Günlük/haftalık değerlendirme raporu** üretimi yok.
3. **Eylem önerileri** (görev ertele, tekrar ekle) hayata bağlı değil — öneri metni var, komut yok.
4. Konuşma geçmişi silme yok.

## 5. Bilimsel öğrenme motoru — büyük kısmı zaten mevcut

- **Aralıklı tekrar**: `learning_review_items` (interval_days, repetitions, stability, ease, last_quality) ✅
- **Aktif hatırlama**: quiz, flashcard, yazılı cevap ✅; "kendi cümlelerinle açıkla" tipi ❌
- **Karışık alıştırma**: `EnglishStudyModes.MixedReview` ✅; TYT konuları arasında interleaving seçimi ❌
- **Kendini açıklama**: ❌ (yeni soru tipi: açık uçlu açıklama + kural tabanlı kontrol)
- **Örnek üzerinden öğrenme**: ders akışında çalışılmış örnek var ✅; kodda satır satır açıklama kısmi
- **Geri bildirim**: hata nedeni seçimi + progressive hint + tekrar kuyruğu ✅

## 6. Veritabanı

Şema v23. PLOS için gerekli olası eklemeli v24 alanları/tablolar:
- `weekly_plan_blocks` + `block_kind` (görev türü), `status` (ertelendi/kısmen…), `linked_topic_key`
- `english_skill_progress` (beceri × seviye kanıt sayacı) — veya `mastery_evidence.source` genişletme
- `coding_exercise_attempts` (kod alıştırma denemeleri) veya `question_attempts` genişletme
- `learning_reflections` (günlük değerlendirme)
Karar Faz 1'de gerçek ihtiyaca göre; yeni tablo yalnızca mevcut yapı taşımadığında.

---

## Önerilen fazlar (eklemeli, her faz test edilebilir)

- **Faz 1 — Smart Planner**: günlük saat çizelgesi görünümü, görev türü listesi, SRS+zayıf konu temelli AI program önerisi (nedeni açıklı, kullanıcı onaylı), destekleyici erteleme iyileştirmesi, haftalık değerlendirme raporu.
- **Faz 2 — English Academy**: A1 22 konuluk müfredat (ContentHub track genişletme), günlük rutin (planlayıcı entegrasyonu), yazma geri bildirimi (offline kural motoru), metin tabanlı konuşma öğretmeni, beceri bazlı ilerleme, offline TTS ile listening.
- **Faz 3 — Software Academy**: C# yolu 35 konuya genişletme, çıktı tahmini/kod tamamlama/hata bulma alıştırma tipleri, mini proje takibi, (opsiyonel) izole kod çalıştırma.
- **Faz 4 — AI Coach**: bağlama planner+ingilizce+yazılım katılımı, günlük/haftalık raporlar, eyleme bağlı öneriler, geçmiş silme.
- **Faz 5 — Dashboard**: üç alanın (TYT/English/Software) tek bakışta durumu + "bugün öğrenmeye başla".
- **Faz 6+7 — UX tutarlılık, test, polisa, changelog.**
