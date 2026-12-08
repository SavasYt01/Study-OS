# Study OS — Course Learning Center Roadmap

## Genel Bakış

Course Learning Center, Study OS'u basit bir ders yönetim uygulamasından kişisel bir eğitim işletim sistemine dönüştürecek. Her ders, kendi video dersleri, PDF kaynakları, öğrenme görevleri, testleri ve ilerleme takibi bulunan bütünleşik bir öğrenme ortamı olacak.

---

## Phase 1: Course Center Foundation (v16)

**Süre:** 2-3 gün  
**Öncelik:** Yüksek  
**Bağımlılık:** Yok

### Hedefler
- Ders-ünite-konu hiyerarşisi
- Ders Merkezi ana ekranı
- Konu detay ekranı iyileştirmeleri
- Öğrenme görevleri sistemi

### Veritabanı Değişiklikleri
```sql
-- Version 16 Migration
CREATE TABLE course_units (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    subject_id INTEGER NOT NULL REFERENCES subjects(id) ON DELETE CASCADE,
    name TEXT NOT NULL,
    description TEXT,
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE learning_tasks (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    topic_id INTEGER REFERENCES topics(id) ON DELETE SET NULL,
    content_topic_key TEXT REFERENCES content_topics(stable_key) ON DELETE SET NULL,
    title TEXT NOT NULL,
    description TEXT,
    task_type TEXT NOT NULL DEFAULT 'custom',
    difficulty TEXT NOT NULL DEFAULT 'normal',
    estimated_minutes INTEGER,
    actual_minutes INTEGER,
    sort_order INTEGER NOT NULL DEFAULT 0,
    is_completed INTEGER NOT NULL DEFAULT 0,
    completed_at TEXT,
    related_resource_id INTEGER REFERENCES resource_catalog(id) ON DELETE SET NULL,
    related_video_id INTEGER, -- Phase 2'de kullanılacak
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX ix_course_units_subject ON course_units(subject_id, sort_order);
CREATE INDEX ix_learning_tasks_topic ON learning_tasks(topic_id, sort_order);
CREATE INDEX ix_learning_tasks_content ON learning_tasks(content_topic_key, sort_order);
CREATE INDEX ix_learning_tasks_completed ON learning_tasks(is_completed, completed_at);
```

### Modeller
- `CourseUnit` - Ünite modeli
- `LearningTask` - Öğrenme görevi modeli
- `TaskType` enum - video, pdf, lesson, quiz, practice, custom
- `TaskDifficulty` enum - easy, normal, hard

### Servisler
- `CourseUnitService` - Ünite CRUD
- `LearningTaskService` - Görev CRUD ve Planner entegrasyonu

### ViewModels
- `CourseCenterViewModel` - Ders merkezi ana ekranı
- `CourseDetailViewModel` - Ders detay ekranı
- `TaskCenterViewModel` - Görev merkezi

### Views
- `CourseCenterView.xaml` - Ders kartları, ilerleme özeti
- `CourseDetailView.xaml` - Sekmeli ders detayı
- `TaskCenterView.xaml` - Görev listesi ve detay

### Testler
- `CourseUnitTests` - Ünite CRUD testleri
- `LearningTaskTests` - Görev CRUD testleri
- `CourseCenterIntegrationTests` - Entegrasyon testleri

### Teslim Kriterleri
- [ ] Ders kartları görünüyor
- [ ] Ünite oluşturulabiliyor
- [ ] Konular ünitelerle ilişkilendirilebiliyor
- [ ] Görev oluşturulabiliyor
- [ ] Görev tamamlanabiliyor
- [ ] İlerleme yüzdesi doğru hesaplanıyor
- [ ] Tüm testler geçiyor (360+ yeni test)

---

## Phase 2: YouTube Video Lessons (v17)

**Süre:** 2-3 gün  
**Öncelik:** Yüksek  
**Bağımlılık:** Phase 1

### Hedefler
- YouTube video ve playlist ekleme
- Video oynatma (WebView2 veya tarayıcı)
- İzleme ilerleme takibi
- Video notları

### Veritabanı Değişiklikleri
```sql
-- Version 17 Migration
CREATE TABLE video_playlists (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    topic_id INTEGER REFERENCES topics(id) ON DELETE SET NULL,
    content_topic_key TEXT REFERENCES content_topics(stable_key) ON DELETE SET NULL,
    title TEXT NOT NULL,
    playlist_url TEXT NOT NULL,
    playlist_id TEXT,
    description TEXT,
    total_videos INTEGER NOT NULL DEFAULT 0,
    sort_order INTEGER NOT NULL DEFAULT 0,
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE video_lessons (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    playlist_id INTEGER REFERENCES video_playlists(id) ON DELETE CASCADE,
    video_id TEXT NOT NULL,
    title TEXT NOT NULL,
    video_url TEXT NOT NULL,
    duration_seconds INTEGER,
    thumbnail_url TEXT,
    position INTEGER NOT NULL DEFAULT 0,
    is_completed INTEGER NOT NULL DEFAULT 0,
    completed_at TEXT,
    user_notes TEXT,
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE video_timestamps (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    video_lesson_id INTEGER NOT NULL REFERENCES video_lessons(id) ON DELETE CASCADE,
    seconds INTEGER NOT NULL,
    note TEXT NOT NULL,
    created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE UNIQUE INDEX ux_video_lessons_playlist_video ON video_lessons(playlist_id, video_id);
CREATE INDEX ix_video_lessons_completed ON video_lessons(is_completed, completed_at);
CREATE INDEX ix_video_timestamps_video ON video_timestamps(video_lesson_id, seconds);
```

### Modeller
- `VideoPlaylist` - Playlist modeli
- `VideoLesson` - Video modeli
- `VideoTimestamp` - Zaman damgalı not modeli
- `VideoProgress` - İlerleme modeli

### Servisler
- `VideoPlaylistService` - Playlist ve video yönetimi
- `YouTubeUrlParser` - URL parse utility

### ViewModels
- `VideoCenterViewModel` - Video merkezi
- `VideoPlayerViewModel` - Video oynatıcı

### Views
- `VideoCenterView.xaml` - Playlist ve video listesi
- `VideoPlayerView.xaml` - Video oynatıcı (WebView2)
- `VideoNotesView.xaml` - Video notları

### Teknik Gereksinimler
- WebView2 NuGet paketi
- YouTube embed URL formatı
- Tarayıcı açma fallback

### Testler
- `VideoPlaylistTests` - Playlist CRUD
- `VideoLessonTests` - Video CRUD
- `YouTubeUrlParserTests` - URL parse testleri

### Teslim Kriterleri
- [ ] Playlist URL ekleniyor
- [ ] Video URL ekleniyor
- [ ] Video oynatılıyor (embed veya tarayıcı)
- [ ] İzleme durumu kaydediliyor
- [ ] Video notu ekleniyor
- [ ] Zaman damgalı not ekleniyor
- [ ] Tamamlanma işaretleniyor

---

## Phase 3: PDF Resource Center (v18)

**Süre:** 2-3 gün  
**Öncelik:** Yüksek  
**Bağımlılık:** Phase 1

### Hedefler
- PDF dosyası ekleme
- PDF'yi derse/konuya bağlama
- Mevcut PDF sistemini genişletme

### Veritabanı Değişiklikleri
```sql
-- Version 18 Migration
ALTER TABLE library_items ADD COLUMN topic_id INTEGER REFERENCES topics(id) ON DELETE SET NULL;
ALTER TABLE library_items ADD COLUMN content_topic_key TEXT REFERENCES content_topics(stable_key) ON DELETE SET NULL;
ALTER TABLE library_items ADD COLUMN course_unit_id INTEGER REFERENCES course_units(id) ON DELETE SET NULL;

CREATE INDEX ix_library_items_topic ON library_items(topic_id);
CREATE INDEX ix_library_items_content ON library_items(content_topic_key);
CREATE INDEX ix_library_items_unit ON library_items(course_unit_id);
```

### Mevcut Sistem Genişletmesi
- `PdfWorkspaceViewModel` → Konu ilişkisi
- `PdfDocumentService` → Konu bağlama
- `LibraryResourceOpener` → Mevcut

### Yeni Özellikler
- PDF'yi konuya bağlama
- PDF'yi üniteye bağlama
- PDF'den görev oluşturma

### Testler
- `PdfTopicLinkTests` - PDF-konu ilişki testleri

### Teslim Kriterleri
- [ ] PDF derse bağlanıyor
- [ ] PDF konuya bağlanıyor
- [ ] PDF üniteye bağlanıyor
- [ ] Mevcut PDF özellikleri çalışıyor

---

## Phase 4: Lesson and Task System (v16-18 entegrasyonu)

**Süre:** 2 gün  
**Öncelik:** Orta  
**Bağımlılık:** Phase 1, 2, 3

### Hedefler
- Konu öğrenme ekranı iyileştirmeleri
- Görev-Planner entegrasyonu
- İlerleme takibi

### Değişiklikler
- `LearningHubViewModel` → `learning_tasks` desteği
- `PlannerService` → `learning_tasks` entegrasyonu
- `TopicDetail` → Görev listesi

### Testler
- `LearningTaskIntegrationTests` - Entegrasyon testleri

### Teslim Kriterleri
- [ ] Görevler konu ekranında görünüyor
- [ ] Görevler Planner'da görünüyor
- [ ] Görev tamamlama ilerlemeyi güncelliyor

---

## Phase 5: Quiz and Wrong Notebook Integration

**Süre:** 1 gün  
**Öncelik:** Orta  
**Bağımlılık:** Phase 1-4

### Hedefler
- Konuya özel testler
- Mevcut sistemle tam entegrasyon

### Mevcut Sistemler
- `EducationContentService` → Quiz sistemi mevcut
- `WrongQuestionService` → Yanlış defteri mevcut
- `ReviewSchedulingService` → SRS mevcut

### Gerekli Değişiklikler
- Minimum değişiklik
- Mevcut sistemleri kullan

---

## Phase 6: PDF Content Intelligence

**Süre:** 2-3 gün  
**Öncelik:** Düşük  
**Bağımlılık:** Phase 3

### Hedefler
- PDF metin çıkarma
- İçerikten görev taslağı oluşturma
- AI ile özet/soru taslağı

### Teknolojiler
- iTextSharp veya PdfSharp (lisans kontrolü)
- OCR seçeneği (Tesseract?)

### Güvenlik
- Kullanıcı onayı şart
- Taslak olarak sun
- Kaynak göster

---

## Phase 7: AI Teacher and Analytics

**Süre:** 2 gün  
**Öncelik:** Düşük  
**Bağımlılık:** Phase 1-6

### Hedefler
- Konu bazlı AI desteği
- Eksik konu analizi
- Öğrenme önerileri

### Mevcut Sistemler
- `AiTutorViewModel` → Mevcut
- `AcademicCoachService` → Mevcut

### Gerekli Değişiklikler
- Course Center entegrasyonu
- Yeni öneri tipleri

---

## Zaman Çizelgesi

| Faz | Süre | Başlangıç | Bitiş |
|-----|------|-----------|-------|
| 1 | 3 gün | Gün 1 | Gün 3 |
| 2 | 3 gün | Gün 4 | Gün 6 |
| 3 | 3 gün | Gün 7 | Gün 9 |
| 4 | 2 gün | Gün 10 | Gün 11 |
| 5 | 1 gün | Gün 12 | Gün 12 |
| 6 | 3 gün | Gün 13 | Gün 15 |
| 7 | 2 gün | Gün 16 | Gün 17 |

**Toplam:** ~17 iş günü

---

## Risk Matrisi

| Risk | Olasılık | Etki | Azaltma |
|------|----------|------|---------|
| YouTube embed çalışmaması | Orta | Yüksek | Tarayıcı aç fallback |
| PDF kütüphane lisansı | Düşük | Orta | Açık kaynak kullan |
| Migration hatası | Düşük | Yüksek | Yedek al, test et |
| Performans sorunu | Orta | Orta | Virtualization, async |

---

## Başarı Kriterleri

1. Kullanıcı bir derse girdiğinde tüm öğrenme kaynaklarına tek yerden erişebilmeli
2. Video izleme, PDF okuma, görev tamamlama tek bir ilerleme sistemine bağlanmalı
3. Mevcut veriler korunmalı
4. Tüm mevcut testler geçmeli
5. Yeni testler eklenmeli
6. Build 0 hata/0 uyarı olmalı
