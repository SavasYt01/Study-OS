# Study OS — Course Learning Center Architecture

## Mevcut Mimari Analizi

### Veritabanı Şeması (v15)

Study OS, SQLite veritabanı kullanır ve eklemeli migration sistemiyle çalışır. Mevcut yapı:

| Tablo | Açıklama | İlişkiler |
|-------|----------|-----------|
| `subjects` | Kullanıcının dersleri | `id`, `category`, `is_active` |
| `topics` | Konular | `subject_id` → subjects, `parent_topic_id` → topics |
| `content_tracks` | İçerik rotaları | `stable_key` (TYT Matematik, İngilizce A1) |
| `content_topics` | Katalog konuları | `track_key` → content_tracks |
| `resource_catalog` | Kaynaklar | Video, PDF, Lesson, Quiz vb. |
| `resource_topic_links` | Kaynak-Konu ilişkisi | `topic_key`, `resource_id` |
| `topic_content_links` | Kullanıcı konusu ↔ İçerik konusu | `topic_id`, `content_topic_key` |
| `topic_progress` | Konu ilerleme durumu | `topic_key`, `status`, bayraklar |

### Mevcut MVVM Yapısı

```
MainViewModel
├── DashboardViewModel (Genel Bakış)
├── LearningHubViewModel (İçerik Merkezi)
│   ├── Track seçimi
│   ├── Topic listesi
│   ├── Konu detay (10 adımlı öğrenme)
│   ├── Quiz sistemi
│   ├── Alıştırma sistemi
│   └── Tekrar sistemi
├── ResourceCatalogViewModel (Kaynak Kataloğu)
├── PlannerViewModel (Çalışma Planım)
├── ModuleViewModel (Generic CRUD)
│   ├── subjects (Derslerim)
│   ├── questions (Soru Merkezi)
│   ├── exams (Denemeler)
│   └── diğer modüller
├── WrongBookViewModel (Yanlış Defteri)
├── EnglishHubViewModel (İngilizce)
├── SoftwareLabViewModel (Yazılım)
├── PdfWorkspaceViewModel (PDF Çalışma)
└── AnalyticsViewModel (Gelişim Analizi)
```

### Mevcut Özellikler (Yeniden Kullanılabilir)

1. **İçerik Merkezi** (`LearningHubViewModel`)
   - Track (rota) sistemi mevcut
   - 10 adımlı öğrenme akışı
   - Quiz, alıştırma, tekrar entegrasyonu
   - Konu ilerleme takibi

2. **Kaynak Kataloğu** (`ResourceCatalogViewModel`)
   - Filtreleme (ders, konu, tür, erişim)
   - Favoriler
   - Kaynak açma (tarayıcı)

3. **PDF Çalışma** (`PdfWorkspaceViewModel`)
   - PDF görüntüleme
   - Yer imleri
   - Notlar ve vurgular
   - Sayfa durumu kaydı

4. **Konu İlerleme** (`topic_progress` tablosu)
   - Durum: not_started, in_progress, needs_review, learned
   - Bayraklar: resource_opened, video_watched, quiz_solved, exercise_solved

---

## Yeni Mimari: Course Learning Center

### Hedef Yapı

```
Course (Ders)
└── CourseUnit (Ünite/Bölüm) - YENİ
    └── Topic (Konu)
        ├── Video Lessons - YENİ
        ├── PDF Resources - MEVCUT (genişletilecek)
        ├── Lesson Notes - MEVCUT
        ├── Learning Tasks - YENİ
        ├── Quizzes - MEVCUT
        └── Learning Progress - MEVCUT
```

### Yeni Modeller

#### 1. CourseUnit (Ünite/Bölüm)
```
course_units
├── id (INTEGER PRIMARY KEY)
├── subject_id (INTEGER → subjects.id)
├── name (TEXT NOT NULL)
├── description (TEXT)
├── sort_order (INTEGER DEFAULT 0)
├── created_at (TEXT)
└── updated_at (TEXT)
```

#### 2. VideoPlaylist (YouTube Oynatma Listesi)
```
video_playlists
├── id (INTEGER PRIMARY KEY)
├── topic_id (INTEGER → topics.id NULL)
├── content_topic_key (TEXT → content_topics.stable_key NULL)
├── title (TEXT NOT NULL)
├── playlist_url (TEXT NOT NULL)
├── playlist_id (TEXT) - YouTube'dan çıkarılır
├── description (TEXT)
├── total_videos (INTEGER DEFAULT 0)
├── sort_order (INTEGER DEFAULT 0)
├── created_at (TEXT)
└── updated_at (TEXT)
```

#### 3. VideoLesson (Video Dersi)
```
video_lessons
├── id (INTEGER PRIMARY KEY)
├── playlist_id (INTEGER → video_playlists.id)
├── video_id (TEXT NOT NULL) - YouTube video ID
├── title (TEXT NOT NULL)
├── video_url (TEXT NOT NULL)
├── duration_seconds (INTEGER)
├── thumbnail_url (TEXT)
├── position (INTEGER DEFAULT 0) - Playlist sırası
├── is_completed (INTEGER DEFAULT 0)
├── completed_at (TEXT)
├── user_notes (TEXT)
├── created_at (TEXT)
└── updated_at (TEXT)
```

#### 4. VideoTimestamp (Zaman Damgalı Not)
```
video_timestamps
├── id (INTEGER PRIMARY KEY)
├── video_lesson_id (INTEGER → video_lessons.id)
├── seconds (INTEGER NOT NULL)
├── note (TEXT NOT NULL)
├── created_at (TEXT)
└── updated_at (TEXT)
```

#### 5. LearningTask (Öğrenme Görevi)
```
learning_tasks
├── id (INTEGER PRIMARY KEY)
├── topic_id (INTEGER → topics.id NULL)
├── content_topic_key (TEXT → content_topics.stable_key NULL)
├── title (TEXT NOT NULL)
├── description (TEXT)
├── task_type (TEXT) - video, pdf, lesson, quiz, practice, custom
├── difficulty (TEXT DEFAULT 'normal') - easy, normal, hard
├── estimated_minutes (INTEGER)
├── actual_minutes (INTEGER)
├── sort_order (INTEGER DEFAULT 0)
├── is_completed (INTEGER DEFAULT 0)
├── completed_at (TEXT)
├── related_resource_id (INTEGER → resource_catalog.id NULL)
├── related_video_id (INTEGER → video_lessons.id NULL)
├── created_at (TEXT)
└── updated_at (TEXT)
```

#### 6. PdfDocument (Genişletilmiş PDF)
```
Mevcut pdf_* tabloları kullanılacak, yeni eklemeler:
pdf_documents (library_items üzerinden)
├── Mevcut: library_items, pdf_reading_state, pdf_bookmarks, pdf_annotations
└── Yeni ilişki: topic_id, content_topic_key
```

---

## UI Mimarisi

### Yeni Ekranlar

1. **CourseCenterView** (Ders Merkezi)
   - Ders kartları
   - İlerleme özeti
   - Son çalışılanlar
   - Sıradaki görevler

2. **CourseDetailView** (Ders Detayı)
   - Genel Bakış sekmesi
   - Üniteler sekmesi
   - Videolar sekmesi
   - PDF'ler sekmesi
   - Görevler sekmesi
   - İlerleme sekmesi

3. **VideoPlayerView** (Video Oynatıcı)
   - WebView2 ile YouTube embed
   - Veya tarayıcıda açma
   - Video notları
   - Zaman damgalı notlar

4. **TaskCenterView** (Görev Merkezi)
   - Konu bazlı görevler
   - Planner entegrasyonu

### Mevcut Ekranlarla Entegrasyon

- **LearningHubViewModel** → `content_tracks` sistemini kullanıyor, aynen kalacak
- **ResourceCatalogViewModel** → Video ve PDF kaynakları için kullanılacak
- **PdfWorkspaceViewModel** → PDF görüntüleme için kullanılacak
- **PlannerViewModel** → `learning_tasks` ile entegre edilecek

---

## Servis Katmanı

### Yeni Servisler

1. **CourseUnitService**
   - Ünite CRUD işlemleri
   - Ders-ünite-konu hiyerarşisi

2. **VideoPlaylistService**
   - Playlist URL parse
   - Video URL parse
   - API'siz çalışabilme
   - Tamamlanma takibi

3. **LearningTaskService**
   - Görev CRUD
   - Planner entegrasyonu
   - Tamamlanma takibi

### Mevcut Servisler (Genişletilecek)

- **EducationContentService** → `learning_tasks` desteği
- **PdfDocumentService** → Konu ilişkisi
- **PlannerService** → `learning_tasks` entegrasyonu

---

## Migration Planı

### Version 16 (Phase 1)
- `course_units` tablosu
- `learning_tasks` tablosu

### Version 17 (Phase 2)
- `video_playlists` tablosu
- `video_lessons` tablosu
- `video_timestamps` tablosu

### Version 18 (Phase 3)
- PDF-konu ilişkisi için yeni kolonlar

---

## Teknik Riskler

1. **YouTube API Kısıtlamaları**
   - Embed çalışmayabilir → Tarayıcıda aç fallback
   - API kotası → API'siz manuel ekleme

2. **PDF Performansı**
   - Büyük dosyalar → Sayfa bazlı yükleme
   - Bellek kullanımı → Dispose pattern

3. **Veri Bütünlüğü**
   - Eski veriler korunmalı
   - Migration geri alınabilir olmalı

---

## Performans Önerileri

1. **Sanallaştırma**
   - Uzun video listelerinde virtualization
   - PDF sayfalarında lazy loading

2. **Önbellek**
   - Video metadata cache
   - PDF sayfa cache

3. **Async İşlemler**
   - Tüm I/O işlemleri async
   - CancellationToken desteği
