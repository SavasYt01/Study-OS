# Sorbil Entegrasyonu — Modül Denetimi (Phase 0)

- **Tarih:** 2026-12-21
- **HEAD:** `35617bd` (working tree temiz)
- **Şema:** v37 · **Test:** 809/809 Release
- **Kapsam:** Sorbil Premium (yıllık) entegrasyonu için mevcut modüllerin gerçek kod üzerinden denetimi.
- **Değişmez kurallar:** Scraping/oturum-chalme/yazı-şifre kaydı yok · TYT/AYT akademisi korunur · Veri silinmez · Harici kurs tamamlanması yerel ustalığı otomatik tamamlamaz · Sahte API/senkronizasyon yoktur.

## Modül × Sorbil karşılığı × karar tablosu

| Modül (servis) | Mevcut işlev | Sorbil karşılığı | Karar |
|---|---|---|---|
| `DailyEnglishLessonService` | Günlük A1 dersi + müfredat çapası | Sorbil günlük İngilizce eğitimleri (potansiyel) | **Eşleştir**; pasifleştirme yalnızca kullanıcı onaylı eşleştirme + bayrak sonrası |
| `EnglishSkillService` | 6 beceri panosu | Kısmi karşılık | **Koru + birleştir**; harici etkinlik kendi beceri etiketine yazılabilir |
| `EnglishWrongWordService` + `VocabularyService` + `ReviewScheduler` | Kelime/yanlış kelime SRS | Sorbil'de karşılığı yok | **Koru** |
| `EnglishListeningService` | TTS diktation dinleme | Sorbil dinleme videoları (potansiyel) | **Koru** (tamamlayıcı) |
| `EnglishConversationService` | Kalıp kontrolü diyalog adımları | Billy konuşma simülasyonu değil | **Koru** (metin tabanlı) |
| `WritingFeedbackService` | Kural tabanlı yazma kontrolü | Karşılığı yok | **Koru** |
| `EnglishSeedService` | Telifsiz özgün A1/A2 içerik tohumu | — | **Koru** |
| `SoftwareLabService` / `AlgorithmLabCatalog` | Kod/algoritma uygulama | Sorbil teori videoları değil | **Koru** |
| `SoftwareProjectService` | Proje gönderimi/tamamlama | Karşılığı yok | **Koru** |
| `SoftwareRouteService` | C# başlangıç rotası + önkoşul | Sorbil yazılım kursları (potansiyel) | **Eşleştir**; teori pasifleştirilebilir, laboratuvar korunur |
| `CodeCoachService` | Kod ipucu/açıklama/inceleme | Tam karşılık değil | **Koru** |
| `CSharpCodeAnalyzer` | Statik → Roslyn denetimi | — | **Koru** |
| `LearningActivityService` / `LearningProjectionService` / `LearningHistoryService` | Birleşik öğrenme akışı | Kısmi karşılık | **Koru + genişlet**; harici etkinlikleri de oku |
| `LessonSessionService` | Kanıt tabanlı ders durumları | — | **Koru** |
| `RecommendationService` / `AcademicCoachService` | "Şimdi ne çalışmalıyım?" önerisi | Billy çalışma önerileri (potansiyel) | **Koru**; harici ilerlemeyi de dikkate al (Phase 7) |
| `TutorOrchestrator` | AI öğretmen orkestrasyonu | Billy | **Koru**; sorumlulukları ayrıştır (Billy = Sorbil içinde, Study OS AI = tüm sistem) |
| `SmartPlanService` / `PlannerService` / `StudyPlanService` | Günlük/haftalık plan | Billy çalışma programı (potansiyel) | **Koru**; Sorbil eğitimlerini görev olarak ekle (Phase 6) |
| `EducationContentCatalog` / `EducationSourceProviders` / `EducationSourceCatalogService` / `SourceMaterialDraftService` / `MaterialReviewService` | P22 kaynak ekosistemi | Harici eğitim sağlayıcıları | **P22 mimarisini genişlet** (Phase 1); paralel Sorbil provider sistemi kurulmaz |
| TYT/AYT akademisi (tüm rotalar) | YKS eğitimi | **Sorbil Premium kapsam dışı** | **Kesinlikle koru** |
| Dashboard / PDF Workspace / Habits / Reminders / Focus Room / Backup / Student Profile / Achievements | Yönetim ve kişisel ilerleme | Sorbil tarafından karşılanmaz | **Dokunma** |

## Karar özeti

- **Varsayılan durumda pasifleştirilen modül YOK.** Pasifleştirme yalnızca kullanıcı onaylı kurs eşleştirmesi sonrası, rota bazlı bayraklarla ve geri alınabilir şekilde yapılır.
- **Veri koruma:** Tüm yerel müfredat, SRS, yanlış defteri, kod/proje geçmişi, notlar ve öğrenme geçmişi dokunulmaz.
- **Ustalık kuralı:** `ExternalCourseProgress` (Sorbil'de bildirilen ilerleme) ve `InternalMasteryProgress` (Study OS kendi soru/alıştırma kanıtıyla) ayrı tutulur.

## Açık noktalar

- Sorbil'in resmî API veya izinli dışa aktarma sunup sunmadığı bilinmiyor → **kullanıcı Sorbil destek üzerinden sormalı** (`https://www.sorbil.org/iletisim`). İzin gelene kadar yalnızca manuel kayıt çalışır; sahte senkronizasyon üretilmez.
- D-013 ("Sorbil kapsam dışı") kararı 2026-12-21 kullanıcı onayıyla tersine çevrilmiştir → bkz. `DECISIONS.md` D-017.
