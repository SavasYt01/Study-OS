# Study OS — Course Learning Center Data Model

## Entity Relationship Diagram

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              COURSE HIERARCHY                                │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────┐       ┌──────────────┐       ┌──────────────┐            │
│  │   subjects   │──1:N──│ course_units │──1:N──│    topics    │            │
│  │  (Dersler)   │       │  (Üniteler)  │       │   (Konular)  │            │
│  └──────────────┘       └──────────────┘       └──────────────┘            │
│         │                                              │                     │
│         │                                              │                     │
│         └──────────────────────────────────────────────┘                     │
│                          (Mevcut ilişki korunuyor)                           │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                            CONTENT CATALOG                                   │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────────┐       ┌──────────────────┐                           │
│  │  content_tracks  │──1:N──│  content_topics  │                           │
│  │   (İçerik Rot.)  │       │   (Katalog Kon.) │                           │
│  └──────────────────┘       └──────────────────┘                           │
│                                     │                                        │
│                                     │                                        │
│         ┌───────────────────────────┼───────────────────────────┐           │
│         │                           │                           │           │
│         ▼                           ▼                           ▼           │
│  ┌──────────────────┐       ┌──────────────────┐       ┌──────────────────┐ │
│  │resource_topic_   │       │ lesson_quiz_map  │       │lesson_exercises  │ │
│  │     links        │       │                  │       │                  │ │
│  └──────────────────┘       └──────────────────┘       └──────────────────┘ │
│         │                           │                           │           │
│         ▼                           ▼                           ▼           │
│  ┌──────────────────┐       ┌──────────────────┐                           │
│  │ resource_catalog │       │    questions     │                           │
│  │   (Kaynaklar)    │       │    (Sorular)     │                           │
│  └──────────────────┘       └──────────────────┘                           │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                         USER TOPIC LINKING                                   │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────┐                           ┌──────────────────┐            │
│  │    topics    │───────topic_content_──────│  content_topics  │            │
│  │  (Kullanıcı) │         links             │    (Katalog)     │            │
│  └──────────────┘                           └──────────────────┘            │
│                                                                              │
│  topic_content_links: Kullanıcı konularını katalog konularıyla bağlar       │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                        VIDEO SYSTEM (YENİ)                                   │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────────┐       ┌──────────────────┐       ┌──────────────────┐ │
│  │ video_playlists  │──1:N──│  video_lessons   │──1:N──│ video_timestamps │ │
│  │   (Oynatma Lis.) │       │  (Video Dersler) │       │  (Zaman Damgası) │ │
│  └──────────────────┘       └──────────────────┘       └──────────────────┘ │
│         │                           │                                        │
│         │ topic_id                  │ (video_id)                             │
│         │ content_topic_key         │                                        │
│         ▼                           ▼                                        │
│  ┌──────────────┐       ┌──────────────────┐                                │
│  │    topics    │       │ learning_tasks   │                                │
│  │              │       │  (Görevler)      │                                │
│  └──────────────┘       └──────────────────┘                                │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                      LEARNING TASKS (YENİ)                                   │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────────┐                                                       │
│  │  learning_tasks  │                                                       │
│  │    (Görevler)    │                                                       │
│  └──────────────────┘                                                       │
│         │                                                                   │
│         ├──── topic_id ────────────────► topics                             │
│         ├──── content_topic_key ───────► content_topics                     │
│         ├──── related_resource_id ─────► resource_catalog                   │
│         └──── related_video_id ───────► video_lessons                       │
│                                                                              │
│  Görev Türleri: video, pdf, lesson, quiz, practice, custom                  │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                          PROGRESS TRACKING                                   │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────────┐       ┌──────────────────┐                           │
│  │  topic_progress  │       │resource_progress │                           │
│  │ (Konu İlerlemesi)│       │(Kaynak İlerlemesi)│                           │
│  └──────────────────┘       └──────────────────┘                           │
│         │                           │                                        │
│         │ topic_key                 │ resource_id                           │
│         ▼                           ▼                                        │
│  ┌──────────────────┐       ┌──────────────────┐                           │
│  │  content_topics  │       │ resource_catalog │                           │
│  └──────────────────┘       └──────────────────┘                           │
│                                                                              │
│  topic_progress:                                                            │
│  - status: not_started, in_progress, needs_review, learned                  │
│  - resource_opened, video_watched, quiz_solved, exercise_solved             │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────────────────────────┐
│                          PDF SYSTEM (MEVCUT + GENİŞLETME)                    │
├─────────────────────────────────────────────────────────────────────────────┤
│                                                                              │
│  ┌──────────────────┐       ┌──────────────────┐       ┌──────────────────┐ │
│  │  library_items   │──1:1──│pdf_reading_state │       │  pdf_bookmarks   │ │
│  │   (PDF'ler)      │       │ (Son Durum)      │       │   (Yer İmleri)   │ │
│  └──────────────────┘       └──────────────────┘       └──────────────────┘ │
│         │                                                                   │
│         ├──── topic_id (YENİ) ─────────► topics                             │
│         ├──── content_topic_key (YENİ) ► content_topics                     │
│         └──── course_unit_id (YENİ) ───► course_units                       │
│                                                                              │
│  ┌──────────────────┐                                                       │
│  │ pdf_annotations  │                                                       │
│  │  (Notlar/Vurgu)  │                                                       │
│  └──────────────────┘                                                       │
│                                                                              │
└─────────────────────────────────────────────────────────────────────────────┘
```

---

## Tablo Detayları

### 1. subjects (Mevcut - Değişiklik Yok)
Kullanıcının dersleri.

| Kolon | Tür | Açıklama |
|-------|-----|----------|
| id | INTEGER PK | Otomatik artan |
| name | TEXT | Ders adı |
| category | TEXT | TYT, AYT, Okul, İngilizce, Yazılım |
| sort_order | INTEGER | Sıra |
| is_active | INTEGER | Aktif mi? |

### 2. course_units (YENİ - Phase 1)
Derslerin ünite/bölümleri.

| Kolon | Tür | Açıklama |
|-------|-----|----------|
| id | INTEGER PK | Otomatik artan |
| subject_id | INTEGER FK | subjects.id |
| name | TEXT | Ünite adı |
| description | TEXT | Açıklama |
| sort_order | INTEGER | Sıra |
| created_at | TEXT | Oluşturulma tarihi |
| updated_at | TEXT | Güncelleme tarihi |

**İlişkiler:**
- `subject_id` → `subjects.id` (CASCADE DELETE)
- `topics.unit_id` → `course_units.id` (Mevcut topics tablosuna eklenebilir)

### 3. topics (Mevcut - Opsiyonel Genişletme)
Konular.

| Kolon | Tür | Açıklama |
|-------|-----|----------|
| id | INTEGER PK | Otomatik artan |
| subject_id | INTEGER FK | subjects.id |
| parent_topic_id | INTEGER FK | topics.id (alt konu) |
| name | TEXT | Konu adı |
| status | TEXT | not_started, in_progress, needs_review, learned, archived |
| mastery_percent | REAL | Ustalık yüzdesi |

**Opsiyonel Genişletme:**
- `unit_id` INTEGER FK → course_units.id

### 4. video_playlists (YENİ - Phase 2)
YouTube oynatma listeleri.

| Kolon | Tür | Açıklama |
|-------|-----|----------|
| id | INTEGER PK | Otomatik artan |
| topic_id | INTEGER FK | topics.id (opsiyonel) |
| content_topic_key | TEXT FK | content_topics.stable_key (opsiyonel) |
| title | TEXT | Playlist başlığı |
| playlist_url | TEXT | YouTube playlist URL |
| playlist_id | TEXT | YouTube playlist ID |
| description | TEXT | Açıklama |
| total_videos | INTEGER | Toplam video sayısı |
| sort_order | INTEGER | Sıra |
| created_at | TEXT | Oluşturulma tarihi |
| updated_at | TEXT | Güncelleme tarihi |

**İlişkiler:**
- `topic_id` → `topics.id` (SET NULL DELETE)
- `content_topic_key` → `content_topics.stable_key` (SET NULL DELETE)

### 5. video_lessons (YENİ - Phase 2)
Video dersler.

| Kolon | Tür | Açıklama |
|-------|-----|----------|
| id | INTEGER PK | Otomatik artan |
| playlist_id | INTEGER FK | video_playlists.id |
| video_id | TEXT | YouTube video ID |
| title | TEXT | Video başlığı |
| video_url | TEXT | YouTube video URL |
| duration_seconds | INTEGER | Süre (saniye) |
| thumbnail_url | TEXT | Küçük resim URL |
| position | INTEGER | Playlist sırası |
| is_completed | INTEGER | İzlendi mi? |
| completed_at | TEXT | İzlenme tarihi |
| user_notes | TEXT | Kullanıcı notları |
| created_at | TEXT | Oluşturulma tarihi |
| updated_at | TEXT | Güncelleme tarihi |

**İlişkiler:**
- `playlist_id` → `video_playlists.id` (CASCADE DELETE)

### 6. video_timestamps (YENİ - Phase 2)
Zaman damgalı video notları.

| Kolon | Tür | Açıklama |
|-------|-----|----------|
| id | INTEGER PK | Otomatik artan |
| video_lesson_id | INTEGER FK | video_lessons.id |
| seconds | INTEGER | Zaman (saniye) |
| note | TEXT | Not |
| created_at | TEXT | Oluşturulma tarihi |
| updated_at | TEXT | Güncelleme tarihi |

**İlişkiler:**
- `video_lesson_id` → `video_lessons.id` (CASCADE DELETE)

### 7. learning_tasks (YENİ - Phase 1)
Öğrenme görevleri.

| Kolon | Tür | Açıklama |
|-------|-----|----------|
| id | INTEGER PK | Otomatik artan |
| topic_id | INTEGER FK | topics.id (opsiyonel) |
| content_topic_key | TEXT FK | content_topics.stable_key (opsiyonel) |
| title | TEXT | Görev başlığı |
| description | TEXT | Açıklama |
| task_type | TEXT | video, pdf, lesson, quiz, practice, custom |
| difficulty | TEXT | easy, normal, hard |
| estimated_minutes | INTEGER | Tahmini süre |
| actual_minutes | INTEGER | Gerçekleşen süre |
| sort_order | INTEGER | Sıra |
| is_completed | INTEGER | Tamamlandı mı? |
| completed_at | TEXT | Tamamlanma tarihi |
| related_resource_id | INTEGER FK | resource_catalog.id |
| related_video_id | INTEGER FK | video_lessons.id |
| created_at | TEXT | Oluşturulma tarihi |
| updated_at | TEXT | Güncelleme tarihi |

**İlişkiler:**
- `topic_id` → `topics.id` (SET NULL DELETE)
- `content_topic_key` → `content_topics.stable_key` (SET NULL DELETE)
- `related_resource_id` → `resource_catalog.id` (SET NULL DELETE)
- `related_video_id` → `video_lessons.id` (SET NULL DELETE)

### 8. library_items (Mevcut - Genişletme Phase 3)
PDF ve diğer dosyalar.

**Yeni Kolonlar:**
| Kolon | Tür | Açıklama |
|-------|-----|----------|
| topic_id | INTEGER FK | topics.id (opsiyonel) |
| content_topic_key | TEXT FK | content_topics.stable_key (opsiyonel) |
| course_unit_id | INTEGER FK | course_units.id (opsiyonel) |

---

## Enum Değerleri

### TaskType
```csharp
public enum TaskType
{
    Video,      // Video izleme
    Pdf,        // PDF okuma
    Lesson,     // Konu çalışma
    Quiz,       // Test çözme
    Practice,   // Pratik yapma
    Custom      // Kişisel görev
}
```

### TaskDifficulty
```csharp
public enum TaskDifficulty
{
    Easy,       // Kolay
    Normal,     // Normal
    Hard        // Zor
}
```

### LearningStatus (Mevcut)
```csharp
public enum LearningStatus
{
    NotStarted,     // Başlanmadı
    InProgress,     // Öğreniliyor
    NeedsReview,    // Tekrar gerekiyor
    Learned         // Öğrenildi
}
```

---

## İndeks Stratejisi

### Performance İndeksleri
```sql
-- Course Units
CREATE INDEX ix_course_units_subject ON course_units(subject_id, sort_order);

-- Learning Tasks
CREATE INDEX ix_learning_tasks_topic ON learning_tasks(topic_id, sort_order);
CREATE INDEX ix_learning_tasks_content ON learning_tasks(content_topic_key, sort_order);
CREATE INDEX ix_learning_tasks_completed ON learning_tasks(is_completed, completed_at);

-- Video System
CREATE UNIQUE INDEX ux_video_lessons_playlist_video ON video_lessons(playlist_id, video_id);
CREATE INDEX ix_video_lessons_completed ON video_lessons(is_completed, completed_at);
CREATE INDEX ix_video_timestamps_video ON video_timestamps(video_lesson_id, seconds);

-- PDF Extensions
CREATE INDEX ix_library_items_topic ON library_items(topic_id);
CREATE INDEX ix_library_items_content ON library_items(content_topic_key);
CREATE INDEX ix_library_items_unit ON library_items(course_unit_id);
```

---

## Migration Sırası

1. **Version 16 (Phase 1)**
   - `course_units`
   - `learning_tasks`

2. **Version 17 (Phase 2)**
   - `video_playlists`
   - `video_lessons`
   - `video_timestamps`

3. **Version 18 (Phase 3)**
   - `library_items` genişletmesi (ALTER TABLE)

---

## Veri Bütünlüğü Kuralları

1. **Cascade Delete**
   - `course_units` silindiğinde → bağlı `learning_tasks` SET NULL
   - `video_playlists` silindiğinde → bağlı `video_lessons` CASCADE DELETE
   - `video_lessons` silindiğinde → bağlı `video_timestamps` CASCADE DELETE

2. **Set Null**
   - `topics` silindiğinde → `learning_tasks.topic_id` = NULL
   - `content_topics` silindiğinde → `learning_tasks.content_topic_key` = NULL

3. **Unique Constraints**
   - `video_lessons(playlist_id, video_id)` - Aynı video tekrar eklenemez
   - `course_units(subject_id, name)` - Aynı derste aynı ünite adı olamaz

---

## Örnek Veri

### subjects
```
| id | name           | category   |
|----|----------------|------------|
| 1  | TYT Matematik  | TYT        |
| 2  | İngilizce      | İngilizce  |
| 3  | C# Başlangıç   | Yazılım    |
```

### course_units
```
| id | subject_id | name                |
|----|------------|---------------------|
| 1  | 1          | Temel Kavramlar     |
| 2  | 1          | Sayılar             |
| 3  | 1          | Problemler          |
| 4  | 2          | A1 Seviyesi         |
| 5  | 3          | Temel Sözdizimi     |
```

### learning_tasks
```
| id | topic_id | title                    | task_type | difficulty |
|----|----------|--------------------------|-----------|------------|
| 1  | 1        | Video 1'i izle           | video     | normal     |
| 2  | 1        | PDF ders notunu oku      | pdf       | normal     |
| 3  | 1        | 5 çözümlü örnek incele   | lesson    | easy       |
| 4  | 1        | 10 kolay soru çöz        | quiz      | easy       |
| 5  | 1        | Mini testi tamamla       | quiz      | normal     |
```

### video_playlists
```
| id | topic_id | title                    | playlist_id      |
|----|----------|--------------------------|------------------|
| 1  | 1        | Problemler Konu Anlatımı | PLxxx...         |
```

### video_lessons
```
| id | playlist_id | video_id   | title              | is_completed |
|----|-------------|------------|--------------------|--------------|
| 1  | 1           | dQw4w9WgXc | Problemler - Giriş | 0            |
| 2  | 1           | abc123xyz  | Problemler - Örnek | 0            |
```
