namespace StudyOS.App.Data;

/// <summary>
/// Sürümlü şema betikleri. Çoğu sürüm eklemeli olsa da bazı sürümler
/// ALTER TABLE veya kontrollü tablo yeniden yapılandırma içerir;
/// veri bütünlüğü migration transaction'ı ve doğrulamalarla korunur.
/// </summary>
public static class DatabaseSchema
{
    public const int Version1 = 1;
    public const int Version2 = 2;
    public const int Version3 = 3;
    public const int Version4 = 4;
    public const int Version5 = 5;
    public const int Version6 = 6;
    public const int Version7 = 7;
    public const int Version8 = 8;
    public const int Version9 = 9;
    public const int Version10 = 10;
    public const int Version11 = 11;
    public const int Version12 = 12;
    public const int Version13 = 13;
    public const int Version14 = 14;
    public const int Version15 = 15;
    public const int Version16 = 16;
    public const int Version17 = 17;
    public const int Version18 = 18;
    /// <summary>Haftalık plan genişletmesi: serbest günlük/haftalık çalışma blokları.</summary>
    public const int Version19 = 19;
    public const int Version20 = 20;
    public const int Version21 = 21;
    public const int Version22 = 22;
    public const int Version23 = 23;
    public const int Version24 = 24;
    public const int Version25 = 25;
    public const int Version26 = 26;
    public const int Version27 = 27;
    public const int Version28 = 28;
    public const int Version29 = 29;
    public const int Version30 = 30;
    public const int Version31 = 31;
    public const int Version32 = 32;
    public const int Version33 = 33;
    /// <summary>Faz 21: yanlış defteri ders/konu/tür kırılımı (eklemeli ALTER).</summary>
    public const int Version34 = 34;
    /// <summary>
    /// Faz 19 (P19-02/04/05): günlük dersin A1 konu çapası, yanlış kelime
    /// birikimi ve kalıcı diyalog ilerlemesi — tamamen eklemeli.
    /// </summary>
    public const int Version35 = 35;
    /// <summary>
    /// Faz 20 (P20-03): kod değerlendirmesinin hangi analiz aşamasında
    /// durduğunu dürüstçe kaydeder (static/syntax/compile) — eklemeli ALTER.
    /// </summary>
    public const int Version36 = 36;
    /// <summary>P22-01: kaynak sağlayıcı/lisans izi ve taslak sayfa/citation kayıtları.</summary>
    public const int Version37 = 37;
    /// <summary>Sorbil/harici öğrenme entegrasyonu: harici kurslar, kullanıcı onaylı eşleştirmeler, manuel ilerleme olayları ve entegrasyon ayarları.</summary>
    public const int Version38 = 38;
    /// <summary>P1-02: provider_id + external_event_id için koşullu UNIQUE indeks (DB seviyesinde tekillik).</summary>
    public const int Version39 = 39;
    /// <summary>Ders adımlarının ayrı metinlerle saklanması: yalnızca eklemeli tablo.</summary>
    public const int Version40 = 40;
    public const int Version41 = 41;
    public const int CurrentVersion = Version41;

    public const string Version1Script = """
        CREATE TABLE IF NOT EXISTS app_settings (
            key TEXT PRIMARY KEY NOT NULL,
            value TEXT NOT NULL,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS subjects (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT NOT NULL,
            category TEXT NOT NULL,
            sort_order INTEGER NOT NULL DEFAULT 0,
            is_active INTEGER NOT NULL DEFAULT 1
        );

        CREATE TABLE IF NOT EXISTS topics (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            subject_id INTEGER NOT NULL,
            parent_topic_id INTEGER NULL,
            name TEXT NOT NULL,
            status TEXT NOT NULL DEFAULT 'not_started',
            mastery_percent REAL NOT NULL DEFAULT 0,
            FOREIGN KEY(subject_id) REFERENCES subjects(id) ON DELETE CASCADE,
            FOREIGN KEY(parent_topic_id) REFERENCES topics(id) ON DELETE SET NULL
        );

        -- ZAMAN STANDARTLARI (B17 kararı — değiştirmeden önce okuyucuları kontrol edin):
        -- study_tasks.completed_at: UTC ("yyyy-MM-dd HH:mm:ss"). Okuyucular
        --   date(completed_at, 'localtime') ile yerel güne çevirir (AcademicCoachService, AchievementService).
        -- study_sessions.started_at / ended_at: YEREL saat; okuyucular düz date() kullanır.
        -- learning_review_items.due_at: UTC (CURRENT_TIMESTAMP ile karşılaştırılır).
        -- legacy_review_schedule.due_at ve question_errors/flashcards.next_review_at: YEREL.
        -- english_wrong_words.next_review_at: UTC (CURRENT_TIMESTAMP ile karşılaştırılır).
        -- user_topic_resources.completed_at: UTC ISO-8601 ("o" biçimi, yalnızca görüntüleme).
        -- Kural: her kolon yazıldığı standardla okunur; tablolar arası dönüşüm yoktur.
        CREATE TABLE IF NOT EXISTS study_tasks (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            subject_id INTEGER NULL,
            topic_id INTEGER NULL,
            planned_start TEXT NULL,
            planned_minutes INTEGER NOT NULL DEFAULT 25,
            status TEXT NOT NULL DEFAULT 'planned',
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            completed_at TEXT NULL,
            FOREIGN KEY(subject_id) REFERENCES subjects(id) ON DELETE SET NULL,
            FOREIGN KEY(topic_id) REFERENCES topics(id) ON DELETE SET NULL
        );

        CREATE TABLE IF NOT EXISTS study_sessions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            subject_id INTEGER NULL,
            topic_id INTEGER NULL,
            started_at TEXT NOT NULL,
            ended_at TEXT NULL,
            duration_seconds INTEGER NOT NULL DEFAULT 0,
            notes TEXT NULL,
            FOREIGN KEY(subject_id) REFERENCES subjects(id) ON DELETE SET NULL,
            FOREIGN KEY(topic_id) REFERENCES topics(id) ON DELETE SET NULL
        );

        CREATE TABLE IF NOT EXISTS question_errors (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            subject_id INTEGER NULL,
            topic_id INTEGER NULL,
            image_path TEXT NULL,
            question_text TEXT NULL,
            mistake_reason TEXT NULL,
            solution_note TEXT NULL,
            next_review_at TEXT NULL,
            review_interval_days INTEGER NOT NULL DEFAULT 1,
            is_mastered INTEGER NOT NULL DEFAULT 0,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            FOREIGN KEY(subject_id) REFERENCES subjects(id) ON DELETE SET NULL,
            FOREIGN KEY(topic_id) REFERENCES topics(id) ON DELETE SET NULL
        );

        CREATE TABLE IF NOT EXISTS exam_results (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            exam_name TEXT NOT NULL,
            exam_type TEXT NOT NULL,
            exam_date TEXT NOT NULL,
            correct_count REAL NOT NULL DEFAULT 0,
            wrong_count REAL NOT NULL DEFAULT 0,
            blank_count REAL NOT NULL DEFAULT 0,
            net_score REAL NOT NULL DEFAULT 0,
            notes TEXT NULL
        );

        CREATE INDEX IF NOT EXISTS ix_topics_subject_id ON topics(subject_id);
        CREATE INDEX IF NOT EXISTS ix_tasks_planned_start ON study_tasks(planned_start);
        CREATE INDEX IF NOT EXISTS ix_errors_review_at ON question_errors(next_review_at);
        CREATE INDEX IF NOT EXISTS ix_exams_exam_date ON exam_results(exam_date);
        """;

    public const string SchemaVersionTableScript = """
        CREATE TABLE IF NOT EXISTS schema_version (
            version INTEGER NOT NULL,
            applied_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );
        """;

    public const string Version2Script = """
        CREATE TABLE IF NOT EXISTS student_profile (
            id INTEGER PRIMARY KEY CHECK (id = 1),
            display_name TEXT NULL,
            grade_level INTEGER NOT NULL DEFAULT 12,
            target_program TEXT NULL,
            scope_school INTEGER NOT NULL DEFAULT 0,
            scope_tyt INTEGER NOT NULL DEFAULT 0,
            scope_ayt INTEGER NOT NULL DEFAULT 0,
            scope_english INTEGER NOT NULL DEFAULT 0,
            scope_coding INTEGER NOT NULL DEFAULT 0,
            score_type TEXT NULL,
            english_level TEXT NULL,
            coding_goal TEXT NULL,
            daily_target_minutes INTEGER NOT NULL DEFAULT 90,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS school_schedule (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            profile_id INTEGER NOT NULL REFERENCES student_profile(id) ON DELETE CASCADE,
            day_of_week INTEGER NOT NULL CHECK (day_of_week BETWEEN 1 AND 7),
            start_time TEXT NOT NULL,
            end_time TEXT NOT NULL,
            subject_name TEXT NULL,
            sort_order INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS study_availability (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            profile_id INTEGER NOT NULL REFERENCES student_profile(id) ON DELETE CASCADE,
            day_of_week INTEGER NOT NULL CHECK (day_of_week BETWEEN 1 AND 7),
            start_time TEXT NOT NULL,
            end_time TEXT NOT NULL,
            sort_order INTEGER NOT NULL DEFAULT 0
        );
        """;

    public const string SubjectUniqueIndexScript =
        "CREATE UNIQUE INDEX IF NOT EXISTS ux_subjects_name_category ON subjects(name, category);";

    /// <summary>
    /// Aşama 3–9 için eklemeli şema. Hiçbir mevcut tablo DROP/ALTER edilmez.
    /// </summary>
    public const string Version3Script = """
        CREATE TABLE IF NOT EXISTS topic_notes (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_id INTEGER NOT NULL REFERENCES topics(id) ON DELETE CASCADE,
            content TEXT NOT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS topic_resources (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_id INTEGER NOT NULL REFERENCES topics(id) ON DELETE CASCADE,
            title TEXT NOT NULL,
            path_or_url TEXT NOT NULL,
            kind TEXT NOT NULL DEFAULT 'link',
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS questions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            subject_id INTEGER NULL REFERENCES subjects(id) ON DELETE SET NULL,
            topic_id INTEGER NULL REFERENCES topics(id) ON DELETE SET NULL,
            prompt TEXT NOT NULL,
            option_a TEXT NOT NULL,
            option_b TEXT NOT NULL,
            option_c TEXT NOT NULL,
            option_d TEXT NOT NULL,
            correct_option TEXT NOT NULL CHECK (correct_option IN ('A','B','C','D')),
            explanation TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS question_attempts (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            question_id INTEGER NOT NULL REFERENCES questions(id) ON DELETE CASCADE,
            chosen_option TEXT NULL,
            is_correct INTEGER NOT NULL,
            attempted_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS exam_subject_results (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            exam_result_id INTEGER NOT NULL REFERENCES exam_results(id) ON DELETE CASCADE,
            subject_name TEXT NOT NULL,
            correct REAL NOT NULL DEFAULT 0,
            wrong REAL NOT NULL DEFAULT 0,
            blank REAL NOT NULL DEFAULT 0,
            net REAL NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS ai_interactions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            prompt TEXT NOT NULL,
            response TEXT NOT NULL,
            context_key TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS flashcards (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            level TEXT NOT NULL DEFAULT 'A1',
            front TEXT NOT NULL,
            back TEXT NOT NULL,
            next_review_at TEXT NULL,
            review_interval_days INTEGER NOT NULL DEFAULT 1,
            is_mastered INTEGER NOT NULL DEFAULT 0,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS learning_steps (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            track TEXT NOT NULL CHECK (track IN ('english','coding')),
            title TEXT NOT NULL,
            status TEXT NOT NULL DEFAULT 'not_started',
            sort_order INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS library_items (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            kind TEXT NOT NULL DEFAULT 'link',
            path_or_url TEXT NOT NULL,
            subject_category TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS app_errors (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            message TEXT NOT NULL,
            source TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_topic_notes_topic_id ON topic_notes(topic_id);
        CREATE INDEX IF NOT EXISTS ix_topic_resources_topic_id ON topic_resources(topic_id);
        CREATE INDEX IF NOT EXISTS ix_questions_subject_id ON questions(subject_id);
        CREATE INDEX IF NOT EXISTS ix_attempts_question_id ON question_attempts(question_id);
        CREATE INDEX IF NOT EXISTS ix_exam_subject_exam_id ON exam_subject_results(exam_result_id);
        CREATE INDEX IF NOT EXISTS ix_flashcards_next_review ON flashcards(next_review_at);
        CREATE INDEX IF NOT EXISTS ix_learning_steps_track ON learning_steps(track);
        """;

    public static readonly string[] Version3Tables =
    [
        "topic_notes", "topic_resources", "questions", "question_attempts",
        "exam_subject_results", "ai_interactions", "flashcards", "learning_steps",
        "library_items", "app_errors"
    ];

    /// <summary>
    /// Aşama 11: konu merkezli öğrenme içeriği, doğrulanmış kaynak kataloğu ve
    /// kullanıcıya ait ilerleme/not verileri. Yalnızca eklemeli CREATE içerir.
    /// </summary>
    public const string Version4Script = """
        CREATE TABLE IF NOT EXISTS content_tracks (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            stable_key TEXT NOT NULL UNIQUE,
            title TEXT NOT NULL,
            description TEXT NOT NULL DEFAULT '',
            exam_type TEXT NOT NULL DEFAULT '',
            language TEXT NOT NULL DEFAULT 'tr',
            cefr_level TEXT NULL,
            sort_order INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS content_topics (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            stable_key TEXT NOT NULL UNIQUE,
            track_key TEXT NOT NULL REFERENCES content_tracks(stable_key) ON DELETE CASCADE,
            title TEXT NOT NULL,
            summary TEXT NOT NULL DEFAULT '',
            objectives TEXT NOT NULL DEFAULT '',
            prerequisites TEXT NOT NULL DEFAULT '',
            explanation TEXT NOT NULL DEFAULT '',
            examples TEXT NOT NULL DEFAULT '',
            rules TEXT NOT NULL DEFAULT '',
            common_mistakes TEXT NOT NULL DEFAULT '',
            exercise TEXT NOT NULL DEFAULT '',
            content_status TEXT NOT NULL DEFAULT 'ready',
            sort_order INTEGER NOT NULL DEFAULT 0,
            estimated_minutes INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS lesson_exercises (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            prompt TEXT NOT NULL,
            hint TEXT NULL,
            answer TEXT NOT NULL,
            solution TEXT NULL,
            sort_order INTEGER NOT NULL DEFAULT 0,
            UNIQUE (topic_key, prompt)
        );

        CREATE TABLE IF NOT EXISTS lesson_quiz_map (
            question_id INTEGER PRIMARY KEY REFERENCES questions(id) ON DELETE CASCADE,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            sort_order INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS resource_catalog (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            stable_key TEXT NOT NULL UNIQUE,
            title TEXT NOT NULL,
            description TEXT NOT NULL DEFAULT '',
            provider TEXT NOT NULL DEFAULT '',
            url TEXT NOT NULL,
            subject TEXT NOT NULL DEFAULT '',
            topic TEXT NOT NULL DEFAULT '',
            exam_type TEXT NOT NULL DEFAULT '',
            language TEXT NOT NULL DEFAULT 'tr',
            cefr_level TEXT NULL,
            resource_type TEXT NOT NULL DEFAULT 'Lesson',
            access_type TEXT NOT NULL DEFAULT 'Unknown',
            requires_login INTEGER NOT NULL DEFAULT 0,
            license_type TEXT NOT NULL DEFAULT '',
            attribution TEXT NOT NULL DEFAULT '',
            content_mode TEXT NOT NULL DEFAULT 'ExternalLink',
            is_official INTEGER NOT NULL DEFAULT 0,
            last_verified_at TEXT NULL,
            verification_status TEXT NOT NULL DEFAULT 'Doğrulanmadı',
            notes TEXT NOT NULL DEFAULT '',
            sort_order INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS resource_topic_links (
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            resource_id INTEGER NOT NULL REFERENCES resource_catalog(id) ON DELETE CASCADE,
            sort_order INTEGER NOT NULL DEFAULT 0,
            PRIMARY KEY (topic_key, resource_id)
        );

        CREATE TABLE IF NOT EXISTS resource_favorites (
            resource_id INTEGER PRIMARY KEY REFERENCES resource_catalog(id) ON DELETE CASCADE,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS resource_progress (
            resource_id INTEGER PRIMARY KEY REFERENCES resource_catalog(id) ON DELETE CASCADE,
            open_count INTEGER NOT NULL DEFAULT 0,
            last_opened_at TEXT NULL,
            completed INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS topic_progress (
            topic_key TEXT PRIMARY KEY REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            status TEXT NOT NULL DEFAULT 'not_started'
                CHECK (status IN ('not_started','in_progress','needs_review','learned')),
            resource_opened INTEGER NOT NULL DEFAULT 0,
            video_watched INTEGER NOT NULL DEFAULT 0,
            quiz_solved INTEGER NOT NULL DEFAULT 0,
            exercise_solved INTEGER NOT NULL DEFAULT 0,
            learned_at TEXT NULL,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS content_topic_notes (
            topic_key TEXT PRIMARY KEY REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            content TEXT NOT NULL DEFAULT '',
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS review_history (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            action TEXT NOT NULL,
            note TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_content_topics_track ON content_topics(track_key, sort_order);
        CREATE INDEX IF NOT EXISTS ix_lesson_exercises_topic ON lesson_exercises(topic_key, sort_order);
        CREATE INDEX IF NOT EXISTS ix_lesson_quiz_topic ON lesson_quiz_map(topic_key, sort_order);
        CREATE INDEX IF NOT EXISTS ix_resource_catalog_subject ON resource_catalog(subject, exam_type);
        CREATE INDEX IF NOT EXISTS ix_review_history_topic ON review_history(topic_key, created_at);
        """;

    public static readonly string[] Version4Tables =
    [
        "content_tracks", "content_topics", "lesson_exercises", "lesson_quiz_map",
        "resource_catalog", "resource_topic_links", "resource_favorites", "resource_progress",
        "topic_progress", "content_topic_notes", "review_history"
    ];

    /// <summary>
    /// Aşama 12: tek bir aralıklı tekrar motoru. Yanlış mini test soruları,
    /// konu kavramları ve hata nedenleri bu tablolarda tutulur. Yalnızca
    /// eklemeli CREATE içerir; mevcut question_errors/flashcards verisi korunur.
    /// </summary>
    public const string Version5Script = """
        CREATE TABLE IF NOT EXISTS learning_review_items (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            item_key TEXT NOT NULL UNIQUE,
            item_type TEXT NOT NULL CHECK (item_type IN ('quiz_question','topic')),
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            question_id INTEGER NULL REFERENCES questions(id) ON DELETE CASCADE,
            prompt TEXT NOT NULL,
            error_reason TEXT NOT NULL DEFAULT 'Bilinmiyor',
            remediation TEXT NULL,
            interval_days INTEGER NOT NULL DEFAULT 1,
            repetitions INTEGER NOT NULL DEFAULT 0,
            due_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            is_mastered INTEGER NOT NULL DEFAULT 0,
            last_quality INTEGER NULL,
            last_reviewed_at TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS learning_review_events (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            item_key TEXT NOT NULL REFERENCES learning_review_items(item_key) ON DELETE CASCADE,
            quality INTEGER NOT NULL CHECK (quality BETWEEN 0 AND 3),
            interval_days INTEGER NOT NULL,
            due_at TEXT NOT NULL,
            reviewed_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_review_items_due ON learning_review_items(due_at, is_mastered);
        CREATE INDEX IF NOT EXISTS ix_review_items_topic ON learning_review_items(topic_key, is_mastered);
        CREATE INDEX IF NOT EXISTS ix_review_events_item ON learning_review_events(item_key, reviewed_at);
        """;

    public static readonly string[] Version5Tables =
    [
        "learning_review_items", "learning_review_events"
    ];

    /// <summary>
    /// A1 arşiv durumu, SRS-yanlış defteri kimlik bağlantısı ve eski SRS
    /// kuyruğu için eklemeli tablolar. Mevcut tablolara DROP/DELETE/ALTER yok.
    /// </summary>
    public const string Version6Script = """
        CREATE TABLE IF NOT EXISTS topic_archive_states (
            topic_id INTEGER PRIMARY KEY REFERENCES topics(id) ON DELETE CASCADE,
            previous_status TEXT NOT NULL,
            archived_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS question_error_review_links (
            question_error_id INTEGER PRIMARY KEY REFERENCES question_errors(id) ON DELETE CASCADE,
            question_id INTEGER NULL REFERENCES questions(id) ON DELETE SET NULL,
            review_item_key TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS legacy_review_schedule (
            source_table TEXT NOT NULL,
            source_id INTEGER NOT NULL,
            is_open INTEGER NOT NULL DEFAULT 1,
            due_at TEXT NOT NULL,
            interval_days INTEGER NOT NULL DEFAULT 1,
            PRIMARY KEY (source_table, source_id)
        );
        """;

    /// <summary>
    /// Yalnızca güvenli, tek anlamlı eşleşmeleri bağlar. Eşleşmeyen veya
    /// çakışan satırlar silinmez; eski davranış prompt üzerinden fallback olur.
    /// </summary>
    public const string Version6BackfillScript = """
        INSERT OR IGNORE INTO topic_archive_states (topic_id, previous_status, archived_at)
        SELECT id, 'unknown', CURRENT_TIMESTAMP FROM topics WHERE status = 'archived';

        INSERT OR IGNORE INTO question_error_review_links
            (question_error_id, question_id, review_item_key)
        SELECT e.id, q.id, 'quiz:' || q.id
        FROM question_errors e
        JOIN questions q ON q.prompt = e.question_text
        WHERE e.question_text IS NOT NULL
          AND (SELECT COUNT(*) FROM questions q2 WHERE q2.prompt = e.question_text) = 1
          AND (SELECT COUNT(*) FROM question_errors e2 WHERE e2.question_text = e.question_text) = 1;

        INSERT OR IGNORE INTO legacy_review_schedule
            (source_table, source_id, is_open, due_at, interval_days)
        SELECT 'question_errors', id,
               CASE WHEN COALESCE(is_mastered, 0) = 0 THEN 1 ELSE 0 END,
               COALESCE(next_review_at, CURRENT_TIMESTAMP),
               COALESCE(review_interval_days, 1)
        FROM question_errors
        WHERE COALESCE(is_mastered, 0) = 0
           OR (next_review_at IS NOT NULL AND next_review_at <= CURRENT_TIMESTAMP);

        INSERT OR IGNORE INTO legacy_review_schedule
            (source_table, source_id, is_open, due_at, interval_days)
        SELECT 'flashcards', id,
               CASE WHEN COALESCE(is_mastered, 0) = 0 THEN 1 ELSE 0 END,
               COALESCE(next_review_at, CURRENT_TIMESTAMP),
               COALESCE(review_interval_days, 1)
        FROM flashcards
        WHERE COALESCE(is_mastered, 0) = 0
           OR (next_review_at IS NOT NULL AND next_review_at <= CURRENT_TIMESTAMP);
        """;

    public static readonly string[] Version6Tables =
    [
        "topic_archive_states", "question_error_review_links", "legacy_review_schedule"
    ];

    /// <summary>
    /// Alıştırma ve video ilerlemesini kalıcı kimliklerle ayırır. Eski
    /// topic_progress bayrakları korunur; hiçbir tablo DROP/ALTER/DELETE edilmez.
    /// Eski bayrakların yeni tablolara taşınması tek seferlik ve idempotent olarak
    /// EducationContentSeedService tarafından yapılır.
    /// </summary>
    public const string Version7Script = """
        CREATE TABLE IF NOT EXISTS lesson_exercise_keys (
            exercise_key TEXT PRIMARY KEY,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            exercise_id INTEGER NOT NULL UNIQUE REFERENCES lesson_exercises(id) ON DELETE CASCADE,
            prompt TEXT NOT NULL,
            sort_order INTEGER NOT NULL DEFAULT 0
        );

        CREATE INDEX IF NOT EXISTS ix_exercise_keys_topic
            ON lesson_exercise_keys(topic_key, sort_order);

        CREATE TABLE IF NOT EXISTS lesson_exercise_progress (
            exercise_key TEXT PRIMARY KEY
                REFERENCES lesson_exercise_keys(exercise_key) ON DELETE CASCADE,
            is_solved INTEGER NOT NULL DEFAULT 0,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_exercise_progress_solved
            ON lesson_exercise_progress(is_solved);

        CREATE TABLE IF NOT EXISTS resource_watch_progress (
            resource_id INTEGER PRIMARY KEY REFERENCES resource_catalog(id) ON DELETE CASCADE,
            is_watched INTEGER NOT NULL DEFAULT 0,
            topic_key TEXT NULL REFERENCES content_topics(stable_key) ON DELETE SET NULL,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_resource_watch_watched
            ON resource_watch_progress(is_watched);
        """;

    public static readonly string[] Version7Tables =
    [
        "lesson_exercise_keys", "lesson_exercise_progress", "resource_watch_progress"
    ];

    /// <summary>
    /// Kullanıcı konuları ile içerik kataloğu konuları arasındaki ilişkiyi kullanıcı
    /// açıkça kurar. İsimden otomatik eşleştirme yapılmaz; 1:1 varsayılmaz.
    /// Her iki FK da RESTRICT olduğu için kullanıcı seçimi sessizce kaybolmaz.
    /// </summary>
    public const string Version8Script = """
        CREATE TABLE IF NOT EXISTS topic_content_links (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_id INTEGER NOT NULL REFERENCES topics(id) ON DELETE RESTRICT,
            content_topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE RESTRICT,
            sort_order INTEGER NOT NULL DEFAULT 0,
            note TEXT NOT NULL DEFAULT '',
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE UNIQUE INDEX IF NOT EXISTS ux_topic_content_links_pair
            ON topic_content_links(topic_id, content_topic_key);

        CREATE INDEX IF NOT EXISTS ix_topic_content_links_content
            ON topic_content_links(content_topic_key, sort_order);
        """;

    public static readonly string[] Version8Tables = ["topic_content_links"];

    /// <summary>
    /// Planlama genişletmesi: görev saati/önceliği ve oturum-görev ilişkisi ayrı
    /// tablolarda tutulur. Mevcut study_tasks / study_sessions satırları
    /// değiştirilmez; eşleşmeyen eski kayıtlar varsayılan değerle okunur.
    /// </summary>
    public const string Version9Script = """
        CREATE TABLE IF NOT EXISTS study_task_plan_details (
            task_id INTEGER PRIMARY KEY REFERENCES study_tasks(id) ON DELETE CASCADE,
            planned_time TEXT NULL CHECK (
                planned_time IS NULL OR (
                    length(planned_time) = 5
                    AND substr(planned_time, 1, 2) GLOB '[0-9][0-9]'
                    AND CAST(substr(planned_time, 1, 2) AS INTEGER) BETWEEN 0 AND 23
                    AND substr(planned_time, 3, 1) = ':'
                    AND substr(planned_time, 4, 2) GLOB '[0-9][0-9]'
                    AND CAST(substr(planned_time, 4, 2) AS INTEGER) BETWEEN 0 AND 59
                )
            ),
            priority TEXT NOT NULL DEFAULT 'normal' CHECK (priority IN ('low', 'normal', 'high')),
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS study_session_task_links (
            session_id INTEGER PRIMARY KEY REFERENCES study_sessions(id) ON DELETE CASCADE,
            task_id INTEGER NULL REFERENCES study_tasks(id) ON DELETE SET NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_session_task_links_task
            ON study_session_task_links(task_id, session_id);
        CREATE INDEX IF NOT EXISTS ix_task_plan_details_priority
            ON study_task_plan_details(priority, planned_time);
        """;

    public static readonly string[] Version9Tables =
        ["study_task_plan_details", "study_session_task_links"];

    /// <summary>
    /// Yanlış soru genişletmesi: zorluk, kaynak ve çözüm görseli yan tabloda;
    /// her tekrar denemesi ayrı geçmiş satırında tutulur. Mevcut
    /// question_errors satırları değiştirilmez; görsel için mevcut image_path
    /// sütunu kullanılmaya devam eder.
    /// </summary>
    public const string Version10Script = """
        CREATE TABLE IF NOT EXISTS question_error_details (
            error_id INTEGER PRIMARY KEY REFERENCES question_errors(id) ON DELETE CASCADE,
            difficulty TEXT NOT NULL DEFAULT 'normal' CHECK (difficulty IN ('easy', 'normal', 'hard')),
            solution_image_path TEXT NULL,
            source TEXT NULL,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS question_error_reviews (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            error_id INTEGER NOT NULL REFERENCES question_errors(id) ON DELETE CASCADE,
            reviewed_at TEXT NOT NULL,
            result TEXT NOT NULL CHECK (result IN ('success', 'partial', 'fail')),
            quality INTEGER NOT NULL,
            interval_days INTEGER NOT NULL,
            next_review_at TEXT NOT NULL,
            notes TEXT NULL
        );

        CREATE INDEX IF NOT EXISTS ix_error_reviews_error_date
            ON question_error_reviews(error_id, reviewed_at);
        CREATE INDEX IF NOT EXISTS ix_error_reviews_next_date
            ON question_error_reviews(next_review_at);
        CREATE INDEX IF NOT EXISTS ix_error_details_difficulty
            ON question_error_details(difficulty);
        """;

    public static readonly string[] Version10Tables =
        ["question_error_details", "question_error_reviews"];

    /// <summary>
    /// İngilizce öğrenme genişletmesi: mevcut flashcards satırları korunur;
    /// kelime detayı (tür, IPA, telaffuz, örnek cümle) yan tabloda, düzensiz
    /// fiiller ve seviyelendirilmiş okuma metinleri/soruları kendi tablolarında tutulur.
    /// </summary>
    public const string Version11Script = """
        CREATE TABLE IF NOT EXISTS flashcard_details (
            flashcard_id INTEGER PRIMARY KEY REFERENCES flashcards(id) ON DELETE CASCADE,
            word_type TEXT NULL,
            ipa TEXT NULL,
            pronunciation TEXT NULL,
            example_en TEXT NULL,
            example_tr TEXT NULL,
            notes TEXT NULL
        );

        CREATE TABLE IF NOT EXISTS irregular_verbs (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            base TEXT NOT NULL UNIQUE,
            past TEXT NOT NULL,
            participle TEXT NOT NULL,
            meaning_tr TEXT NOT NULL,
            example_en TEXT NULL,
            example_tr TEXT NULL
        );

        CREATE TABLE IF NOT EXISTS reading_texts (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            stable_key TEXT NOT NULL UNIQUE,
            level TEXT NOT NULL,
            title TEXT NOT NULL,
            body TEXT NOT NULL,
            sort_order INTEGER NOT NULL DEFAULT 0
        );

        CREATE TABLE IF NOT EXISTS reading_questions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            text_id INTEGER NOT NULL REFERENCES reading_texts(id) ON DELETE CASCADE,
            prompt TEXT NOT NULL,
            option_a TEXT NOT NULL,
            option_b TEXT NOT NULL,
            option_c TEXT NOT NULL,
            option_d TEXT NOT NULL,
            correct_option TEXT NOT NULL,
            explanation TEXT NULL
        );

        CREATE INDEX IF NOT EXISTS ix_irregular_verbs_base
            ON irregular_verbs(base);
        CREATE INDEX IF NOT EXISTS ix_reading_texts_level
            ON reading_texts(level, sort_order);
        CREATE INDEX IF NOT EXISTS ix_reading_questions_text
            ON reading_questions(text_id, id);
        """;

    public static readonly string[] Version11Tables =
        ["flashcard_details", "irregular_verbs", "reading_texts", "reading_questions"];

    /// <summary>
    /// Etkileşimli yazılım laboratuvarı: modül adım ilerlemesi ve quiz
    /// denemeleri ayrı tutulur; mevcut learning_steps ile çift sayım yapılmaz.
    /// </summary>
    public const string Version12Script = """
        CREATE TABLE IF NOT EXISTS lab_progress (
            module_key TEXT PRIMARY KEY,
            current_step INTEGER NOT NULL DEFAULT 0,
            completed INTEGER NOT NULL DEFAULT 0,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS lab_attempts (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            module_key TEXT NOT NULL,
            is_correct INTEGER NOT NULL,
            attempted_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_lab_attempts_module
            ON lab_attempts(module_key, attempted_at);
        """;

    public static readonly string[] Version12Tables =
        ["lab_progress", "lab_attempts"];

    /// <summary>
    /// PDF çalışma alanı: son kalınan sayfa/yakınlaştırma, sayfa yer imleri ve
    /// normalize koordinatlı kalem/fosforlu/metin notları. PDF dosyası DB'ye gömülmez.
    /// </summary>
    public const string Version13Script = """
        CREATE TABLE IF NOT EXISTS pdf_reading_state (
            library_item_id INTEGER PRIMARY KEY REFERENCES library_items(id) ON DELETE CASCADE,
            last_page INTEGER NOT NULL DEFAULT 1,
            zoom REAL NOT NULL DEFAULT 1.0,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS pdf_bookmarks (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            library_item_id INTEGER NOT NULL REFERENCES library_items(id) ON DELETE CASCADE,
            page INTEGER NOT NULL,
            label TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS pdf_annotations (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            library_item_id INTEGER NOT NULL REFERENCES library_items(id) ON DELETE CASCADE,
            page INTEGER NOT NULL,
            kind TEXT NOT NULL CHECK (kind IN ('ink', 'highlight', 'text')),
            color TEXT NULL,
            geometry TEXT NOT NULL,
            text TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_pdf_bookmarks_item
            ON pdf_bookmarks(library_item_id, page);
        CREATE INDEX IF NOT EXISTS ix_pdf_annotations_item_page
            ON pdf_annotations(library_item_id, page);
        """;

    public static readonly string[] Version13Tables =
        ["pdf_reading_state", "pdf_bookmarks", "pdf_annotations"];

    /// <summary>
    /// Faz 6: alışkanlıklar (günlük/haftalık/belirli günler), tamamlama kayıtları
    /// ( UNIQUE(habit_id, completed_on) ile çift kayıt engeli) ve uygulama içi
    /// hatırlatıcılar. Mevcut tablolara dokunulmaz.
    /// </summary>
    public const string Version14Script = """
        CREATE TABLE IF NOT EXISTS habits (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            description TEXT NULL,
            schedule_kind TEXT NOT NULL CHECK (schedule_kind IN ('daily', 'weekly', 'specific_days')),
            days_of_week TEXT NULL,
            start_date TEXT NULL,
            end_date TEXT NULL,
            reminder_time TEXT NULL,
            is_active INTEGER NOT NULL DEFAULT 1,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS habit_completions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            habit_id INTEGER NOT NULL REFERENCES habits(id) ON DELETE CASCADE,
            completed_on TEXT NOT NULL,
            study_task_id INTEGER NULL REFERENCES study_tasks(id) ON DELETE SET NULL,
            note TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            UNIQUE(habit_id, completed_on)
        );

        CREATE TABLE IF NOT EXISTS reminders (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            description TEXT NULL,
            schedule_kind TEXT NOT NULL CHECK (schedule_kind IN ('once', 'daily', 'weekdays', 'weekly', 'specific_days')),
            days_of_week TEXT NULL,
            remind_at TEXT NOT NULL,
            start_date TEXT NULL,
            end_date TEXT NULL,
            priority TEXT NOT NULL DEFAULT 'normal' CHECK (priority IN ('low', 'normal', 'high')),
            is_active INTEGER NOT NULL DEFAULT 1,
            last_triggered_at TEXT NULL,
            snoozed_until TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_habit_completions_habit
            ON habit_completions(habit_id, completed_on);
        CREATE INDEX IF NOT EXISTS ix_reminders_active
            ON reminders(is_active, remind_at);
        """;

    public static readonly string[] Version14Tables =
        ["habits", "habit_completions", "reminders"];

    /// <summary>
    /// Faz 7: YKS hedefleri (TYT/AYT hedef net, hedef bölüm/üniversite, opsiyonel
    /// hedef tarih — geri sayım için) ve haftalık hedefler. Mevcut exam_results /
    /// exam_subject_results tablolarına dokunulmaz; Faz 7 bunları okumaya açar.
    /// </summary>
    public const string Version15Script = """
        CREATE TABLE IF NOT EXISTS exam_targets (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            exam_type TEXT NOT NULL CHECK (exam_type IN ('tyt', 'ayt')),
            exam_year INTEGER NULL,
            target_date TEXT NULL,
            target_net REAL NULL,
            target_department TEXT NULL,
            target_university TEXT NULL,
            notes TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS weekly_goals (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            week_start TEXT NOT NULL,
            title TEXT NOT NULL,
            target_minutes INTEGER NULL,
            target_count INTEGER NULL,
            notes TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_weekly_goals_week
            ON weekly_goals(week_start);
        """;

    public static readonly string[] Version15Tables =
        ["exam_targets", "weekly_goals"];

    /// <summary>
    /// Ders Merkezi (v16): kullanıcının kendi konularına video/playlist/PDF/bağlantı
    /// ekleyebilmesi ve video notları. Ünite hiyerarşisi için yeni tablo yerine
    /// mevcut topics.parent_topic_id kullanılır (ünite = alt konusu olan üst düzey
    /// konu); böylece mevcut konu verisi ve migration geçmişi korunur.
    /// user_topic_resources: ya bir kaynak kataloğu kaydına, ya bir kütüphane
    /// (PDF) öğesine ya da doğrudan bir URL'ye (YouTube vb.) bağlanır.
    /// </summary>
    public const string Version16Script = """
        CREATE TABLE IF NOT EXISTS user_topic_resources (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_id INTEGER NOT NULL REFERENCES topics(id) ON DELETE CASCADE,
            resource_id INTEGER NULL REFERENCES resource_catalog(id) ON DELETE CASCADE,
            library_item_id INTEGER NULL REFERENCES library_items(id) ON DELETE CASCADE,
            kind TEXT NOT NULL DEFAULT 'video' CHECK (kind IN ('video','playlist','pdf','note','link')),
            title TEXT NOT NULL DEFAULT '',
            url TEXT NOT NULL DEFAULT '',
            sort_order INTEGER NOT NULL DEFAULT 0,
            is_completed INTEGER NOT NULL DEFAULT 0,
            completed_at TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            CHECK (resource_id IS NOT NULL OR library_item_id IS NOT NULL OR url <> '')
        );

        CREATE TABLE IF NOT EXISTS topic_video_notes (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            resource_row_id INTEGER NOT NULL REFERENCES user_topic_resources(id) ON DELETE CASCADE,
            timestamp_seconds INTEGER NULL,
            note TEXT NOT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_user_topic_resources_topic
            ON user_topic_resources(topic_id, sort_order);
        CREATE INDEX IF NOT EXISTS ix_topic_video_notes_resource
            ON topic_video_notes(resource_row_id);
        """;

    public static readonly string[] Version16Tables =
        ["user_topic_resources", "topic_video_notes"];

    /// <summary>v17: Kişisel notlar (Obsidian tarzı wiki-link metin içinde) ve kitap okuma takibi.</summary>
    public const string Version17Script = """
        CREATE TABLE IF NOT EXISTS notes (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            body TEXT NOT NULL DEFAULT '',
            tags TEXT NOT NULL DEFAULT '',
            is_pinned INTEGER NOT NULL DEFAULT 0,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_notes_updated ON notes(updated_at DESC);

        CREATE TABLE IF NOT EXISTS reading_books (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            title TEXT NOT NULL,
            author TEXT NOT NULL DEFAULT '',
            total_pages INTEGER NOT NULL DEFAULT 0,
            current_page INTEGER NOT NULL DEFAULT 0,
            status TEXT NOT NULL DEFAULT 'reading' CHECK (status IN ('reading','done','paused')),
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE TABLE IF NOT EXISTS reading_sessions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            book_id INTEGER NOT NULL REFERENCES reading_books(id) ON DELETE CASCADE,
            read_date TEXT NOT NULL,
            from_page INTEGER NOT NULL,
            to_page INTEGER NOT NULL,
            pages_read INTEGER NOT NULL,
            minutes INTEGER NULL,
            note TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_reading_sessions_book_date
            ON reading_sessions(book_id, read_date);
        CREATE INDEX IF NOT EXISTS ix_reading_sessions_date ON reading_sessions(read_date);
        """;

    public static readonly string[] Version17Tables =
        ["notes", "reading_books", "reading_sessions"];

    /// <summary>v18: Kanıta dayalı zihin antrenmanı günlüğü (çalışma belleği, mantık, aritmetik, dil, yaşam temelleri).</summary>
    public const string Version18Script = """
        CREATE TABLE IF NOT EXISTS brain_training_logs (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            category TEXT NOT NULL CHECK (category IN
                ('memory','logic','math','language','lifestyle')),
            minutes INTEGER NOT NULL,
            practiced_date TEXT NOT NULL,
            note TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_brain_training_date
            ON brain_training_logs(practiced_date, category);
        """;

    public static readonly string[] Version18Tables =
        ["brain_training_logs"];

    /// <summary>
    /// Haftalık plan genişletmesi: Notion tarzı serbest günlük/haftalık çalışma
    /// blokları. Planner görevlerinden bağımsızdır; bloklar kullanıcı tarafından
    /// tamamen özelleştirilebilir (kategori, saat, süre, not, tamamlanma, sıralama).
    /// </summary>
    public const string Version19Script = """
        CREATE TABLE IF NOT EXISTS weekly_plan_blocks (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            week_start TEXT NOT NULL,
            day_offset INTEGER NOT NULL CHECK (day_offset BETWEEN 0 AND 6),
            title TEXT NOT NULL,
            category TEXT NOT NULL DEFAULT 'genel',
            start_time TEXT NULL CHECK (
                start_time IS NULL OR (
                    length(start_time) = 5
                    AND substr(start_time, 1, 2) GLOB '[0-9][0-9]'
                    AND CAST(substr(start_time, 1, 2) AS INTEGER) BETWEEN 0 AND 23
                    AND substr(start_time, 3, 1) = ':'
                    AND substr(start_time, 4, 2) GLOB '[0-9][0-9]'
                    AND CAST(substr(start_time, 4, 2) AS INTEGER) BETWEEN 0 AND 59
                )
            ),
            duration_minutes INTEGER NULL CHECK (duration_minutes IS NULL OR duration_minutes > 0),
            note TEXT NOT NULL DEFAULT '',
            is_done INTEGER NOT NULL DEFAULT 0,
            sort_order INTEGER NOT NULL DEFAULT 0,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_weekly_plan_blocks_week
            ON weekly_plan_blocks(week_start, day_offset, sort_order);
        """;

    public static readonly string[] Version19Tables =
        ["weekly_plan_blocks"];

    // v20: konu güven seviyesi. mevcut topics tablosuna ekleme; yıkıcı işlem yok.
    // confidence_level: 1–5 kullanıcı beyanı (NULL = henüz değerlendirilmedi).
    // last_studied_at: yerel saat "yyyy-MM-dd HH:mm:ss" (study_sessions.started_at standardıyla uyumlu).
    public const string Version20Script = """
        ALTER TABLE topics ADD COLUMN confidence_level INTEGER NULL;
        ALTER TABLE topics ADD COLUMN last_studied_at TEXT NULL;
        """;

    public static readonly string[] Version20Tables = [];

    // v21: haftalık plan şablonları. Aynı isim yeniden kaydedilirse eski şablon
    // satırları silinip yenileri yazılır (şablon verisi; kullanıcı çalışma verisi değil).
    public const string Version21Script = """
        CREATE TABLE IF NOT EXISTS plan_templates (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            name TEXT NOT NULL,
            day_offset INTEGER NOT NULL CHECK (day_offset BETWEEN 0 AND 6),
            title TEXT NOT NULL,
            category TEXT NOT NULL DEFAULT 'genel',
            start_time TEXT NULL,
            duration_minutes INTEGER NULL CHECK (duration_minutes IS NULL OR duration_minutes > 0),
            note TEXT NOT NULL DEFAULT '',
            sort_order INTEGER NOT NULL DEFAULT 1
        );

        CREATE INDEX IF NOT EXISTS ix_plan_templates_name
            ON plan_templates(name, day_offset, sort_order);
        """;

    public static readonly string[] Version21Tables = ["plan_templates"];

    // v22: öğrenme oturumu, mastery kanıtı, günlük görev. Tümü eklemeli;
    // mevcut tablolar yıkıcı değişiklik içermez. Zaman damgaları UTC standardındadır.
    public const string Version22Script = """
        CREATE TABLE IF NOT EXISTS learning_sessions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            style TEXT NOT NULL DEFAULT 'standard' CHECK (style IN ('quick','standard','deep')),
            current_step INTEGER NOT NULL DEFAULT 0,
            status TEXT NOT NULL DEFAULT 'active' CHECK (status IN ('active','completed','abandoned')),
            started_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            completed_at TEXT NULL
        );

        CREATE INDEX IF NOT EXISTS ix_learning_sessions_topic
            ON learning_sessions(topic_key, started_at);

        CREATE TABLE IF NOT EXISTS mastery_evidence (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            event_type TEXT NOT NULL CHECK (event_type IN ('correct','wrong','recall','regression','verify')),
            weight REAL NOT NULL DEFAULT 1.0 CHECK (weight > 0),
            source TEXT NOT NULL DEFAULT 'exercise' CHECK (source IN ('exercise','quiz','review','mission','verification')),
            session_id INTEGER NULL REFERENCES learning_sessions(id) ON DELETE SET NULL,
            recorded_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_mastery_evidence_topic
            ON mastery_evidence(topic_key, recorded_at);

        CREATE TABLE IF NOT EXISTS daily_missions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            mission_date TEXT NOT NULL,
            mission_type TEXT NOT NULL CHECK (mission_type IN ('review','weak_topic','short_lesson','mistakes')),
            title TEXT NOT NULL,
            target INTEGER NOT NULL DEFAULT 1 CHECK (target > 0),
            done INTEGER NOT NULL DEFAULT 0 CHECK (done >= 0),
            status TEXT NOT NULL DEFAULT 'open' CHECK (status IN ('open','done','skipped')),
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_daily_missions_date
            ON daily_missions(mission_date, status);

        ALTER TABLE question_attempts ADD COLUMN session_id INTEGER NULL;
        ALTER TABLE question_attempts ADD COLUMN confidence INTEGER NULL;

        ALTER TABLE learning_review_items ADD COLUMN stability REAL NULL;
        ALTER TABLE learning_review_items ADD COLUMN ease REAL NULL;
        """;

    public static readonly string[] Version22Tables =
        ["learning_sessions", "mastery_evidence", "daily_missions"];

    // v23: soru çözüm süresi takibi ve deneme zamanı endeksi. Tamamı eklemeli;
    // mevcut veriler korunur, duration_seconds boş bırakılabilir (eski denemeler).
    public const string Version23Script = """
        ALTER TABLE question_attempts ADD COLUMN duration_seconds INTEGER NULL;

        CREATE INDEX IF NOT EXISTS ix_question_attempts_attempted_at
            ON question_attempts(attempted_at);
        """;

    public static readonly string[] Version23Tables = [];

    // v24: PLOS Faz 1-2 — plan bloklarına görev türü/durum, İngilizce beceri
    // olayları. Tümü eklemeli; mevcut satırlar korunur (yeni kolonlar NULL).
    public const string Version24Script = """
        ALTER TABLE weekly_plan_blocks ADD COLUMN block_kind TEXT NULL;
        ALTER TABLE weekly_plan_blocks ADD COLUMN linked_topic_key TEXT NULL;
        ALTER TABLE weekly_plan_blocks ADD COLUMN status TEXT NULL;

        CREATE TABLE IF NOT EXISTS english_skill_events (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            skill TEXT NOT NULL CHECK (skill IN ('listening','speaking','reading','writing','grammar','vocabulary')),
            event_type TEXT NOT NULL,
            detail TEXT NOT NULL DEFAULT '',
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_english_skill_events_skill
            ON english_skill_events(skill, created_at);
        """;

    public static readonly string[] Version24Tables = ["english_skill_events"];

    // v25: Faz 5 — mastery_evidence CHECK kısıtlarına 'verify' kanıt tipi ve
    // 'verification' kaynağı eklendi. SQLite CHECK kısıtı ALTER ile değiştirilemez;
    // tablo veri korunarak yeniden kurulur (12 adımlı rebuild). Fiziksel
    // DROP/RENAME içerir; satır verisi ve kolon yapısı korunur.
    public const string Version25Script = """
        CREATE TABLE mastery_evidence_v25 (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            event_type TEXT NOT NULL CHECK (event_type IN ('correct','wrong','recall','regression','verify')),
            weight REAL NOT NULL DEFAULT 1.0 CHECK (weight > 0),
            source TEXT NOT NULL DEFAULT 'exercise' CHECK (source IN ('exercise','quiz','review','mission','verification')),
            session_id INTEGER NULL REFERENCES learning_sessions(id) ON DELETE SET NULL,
            recorded_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        INSERT INTO mastery_evidence_v25 (id, topic_key, event_type, weight, source, session_id, recorded_at)
            SELECT id, topic_key, event_type, weight, source, session_id, recorded_at FROM mastery_evidence;

        DROP TABLE mastery_evidence;

        ALTER TABLE mastery_evidence_v25 RENAME TO mastery_evidence;

        CREATE INDEX IF NOT EXISTS ix_mastery_evidence_topic
            ON mastery_evidence(topic_key, recorded_at);
        """;

    public static readonly string[] Version25Tables = [];

    // v26: Faz 2 — Birleşik Öğrenme Çekirdeği. Tüm akademilerin (ders, İngilizce,
    // yazılım, soru, AI, okuma, materyal) yazdığı tek etkinlik akışı. Tamamen
    // eklemeli: mevcut tablolar ve satırlar korunur; yeni tablo boş başlar.
    // activity_key benzersizdir; tekrar yazım INSERT OR IGNORE ile engellenir.
    public const string Version26Script = """
        CREATE TABLE IF NOT EXISTS learning_activities (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            activity_key TEXT NOT NULL UNIQUE,
            source TEXT NOT NULL CHECK (source IN
                ('content','english','software','exam','ai','reading','material','review','planner','manual')),
            activity_type TEXT NOT NULL,
            topic_key TEXT NULL,
            subject_key TEXT NULL,
            is_correct INTEGER NULL CHECK (is_correct IN (0,1)),
            score REAL NULL,
            duration_seconds INTEGER NOT NULL DEFAULT 0 CHECK (duration_seconds >= 0),
            detail TEXT NOT NULL DEFAULT '',
            occurred_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_learning_activities_occurred
            ON learning_activities(occurred_at);
        CREATE INDEX IF NOT EXISTS ix_learning_activities_source
            ON learning_activities(source, occurred_at);
        CREATE INDEX IF NOT EXISTS ix_learning_activities_topic
            ON learning_activities(topic_key, occurred_at);
        """;

    public static readonly string[] Version26Tables = ["learning_activities"];

    // v27: Faz 3 — AI Öğretmen çekirdeği. Rehberli ders oturumları, öğretmen/öğrenci
    // turları ve deterministik değerlendirme. Tamamen eklemeli; içerik tabloları
    // değişmez, AI yanıtı öğrenme kaydına bu oturumlar üzerinden bağlanır.
    public const string Version27Script = """
        CREATE TABLE IF NOT EXISTS teaching_sessions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            session_key TEXT NOT NULL UNIQUE,
            topic_key TEXT NULL,
            mode TEXT NOT NULL DEFAULT 'guided' CHECK (mode IN ('guided','practice','review')),
            difficulty TEXT NOT NULL DEFAULT 'standard' CHECK (difficulty IN ('easy','standard','hard')),
            status TEXT NOT NULL DEFAULT 'active' CHECK (status IN ('active','completed','abandoned')),
            step INTEGER NOT NULL DEFAULT 0 CHECK (step >= 0),
            total_steps INTEGER NOT NULL DEFAULT 0 CHECK (total_steps >= 0),
            report TEXT NOT NULL DEFAULT '',
            started_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            completed_at TEXT NULL
        );

        CREATE INDEX IF NOT EXISTS ix_teaching_sessions_status
            ON teaching_sessions(status, started_at);

        CREATE TABLE IF NOT EXISTS teaching_turns (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            session_id INTEGER NOT NULL REFERENCES teaching_sessions(id) ON DELETE CASCADE,
            turn_index INTEGER NOT NULL CHECK (turn_index >= 0),
            role TEXT NOT NULL CHECK (role IN ('teacher','student')),
            content TEXT NOT NULL,
            step_kind TEXT NOT NULL DEFAULT '',
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_teaching_turns_session
            ON teaching_turns(session_id, turn_index, id);

        CREATE TABLE IF NOT EXISTS teaching_evaluations (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            turn_id INTEGER NOT NULL REFERENCES teaching_turns(id) ON DELETE CASCADE,
            is_correct INTEGER NULL CHECK (is_correct IN (0,1)),
            score REAL NULL,
            feedback TEXT NOT NULL DEFAULT '',
            misconception TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_teaching_evaluations_turn
            ON teaching_evaluations(turn_id);
        """;

    public static readonly string[] Version27Tables =
        ["teaching_sessions", "teaching_turns", "teaching_evaluations"];

    // v28: Faz 5-6 — İngilizce günlük ders. Gün başına tek çalışma kaydı ve
    // adım durumları tutulur. Tamamen eklemeli; mevcut kelime/okuma tabloları
    // değişmez, yalnızca onlara referans veren metinler saklanır.
    public const string Version28Script = """
        CREATE TABLE IF NOT EXISTS english_lesson_runs (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            run_date TEXT NOT NULL UNIQUE,
            level TEXT NOT NULL DEFAULT 'A1',
            status TEXT NOT NULL DEFAULT 'active' CHECK (status IN ('active','completed')),
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            completed_at TEXT NULL
        );

        CREATE TABLE IF NOT EXISTS english_lesson_steps (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            run_id INTEGER NOT NULL REFERENCES english_lesson_runs(id) ON DELETE CASCADE,
            step_key TEXT NOT NULL,
            step_type TEXT NOT NULL CHECK (step_type IN
                ('vocabulary','reading','conversation','writing','listening')),
            title TEXT NOT NULL,
            detail TEXT NOT NULL DEFAULT '',
            status TEXT NOT NULL DEFAULT 'pending' CHECK (status IN ('pending','done')),
            score REAL NULL,
            attempts INTEGER NOT NULL DEFAULT 0 CHECK (attempts >= 0),
            completed_at TEXT NULL,
            UNIQUE(run_id, step_key)
        );

        CREATE INDEX IF NOT EXISTS ix_english_lesson_steps_run
            ON english_lesson_steps(run_id, id);
        """;

    public static readonly string[] Version28Tables =
        ["english_lesson_runs", "english_lesson_steps"];

    // v29: Faz 7-8 — yazılım pratiği ve proje laboratuvarı. Kod denemeleri,
    // proje adım ilerlemesi ve proje çalıştırmaları tutulur. Eklemeli.
    public const string Version29Script = """
        CREATE TABLE IF NOT EXISTS code_attempts (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            task_key TEXT NOT NULL,
            mode TEXT NOT NULL CHECK (mode IN ('check','run')),
            code TEXT NOT NULL,
            status TEXT NOT NULL CHECK (status IN ('passed','failed','error','timeout','blocked')),
            output TEXT NOT NULL DEFAULT '',
            error TEXT NOT NULL DEFAULT '',
            duration_ms INTEGER NOT NULL DEFAULT 0,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_code_attempts_task
            ON code_attempts(task_key, id DESC);

        CREATE TABLE IF NOT EXISTS project_step_progress (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            project_key TEXT NOT NULL,
            step_key TEXT NOT NULL,
            done INTEGER NOT NULL DEFAULT 0 CHECK (done IN (0,1)),
            notes TEXT NOT NULL DEFAULT '',
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            UNIQUE(project_key, step_key)
        );

        CREATE INDEX IF NOT EXISTS ix_project_step_progress_project
            ON project_step_progress(project_key, id);

        CREATE TABLE IF NOT EXISTS project_submissions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            project_key TEXT NOT NULL,
            step_key TEXT NOT NULL,
            code TEXT NOT NULL,
            status TEXT NOT NULL CHECK (status IN ('passed','failed','error','timeout','blocked')),
            output TEXT NOT NULL DEFAULT '',
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );

        CREATE INDEX IF NOT EXISTS ix_project_submissions_project
            ON project_submissions(project_key, id DESC);
        """;

    public static readonly string[] Version29Tables =
        ["code_attempts", "project_step_progress", "project_submissions"];

    // v30: Faz 10 — içerik merkezi materyal taslakları. Üretilen materyaller
    // doğrudan kalıcı olmaz; kullanıcı onaylayınca (isteğe bağlı bir konuya
    // bağlanarak) kaydedilir. Eklemeli.
    public const string Version30Script = """
        CREATE TABLE IF NOT EXISTS material_drafts (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            kind TEXT NOT NULL CHECK (kind IN ('text','pdf')),
            title TEXT NOT NULL,
            source_label TEXT NOT NULL DEFAULT '',
            body TEXT NOT NULL,
            status TEXT NOT NULL DEFAULT 'pending' CHECK (status IN ('pending','approved','rejected')),
            topic_key TEXT NULL,
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            reviewed_at TEXT NULL
        );

        CREATE INDEX IF NOT EXISTS ix_material_drafts_status
            ON material_drafts(status, id DESC);
        """;

    public static readonly string[] Version30Tables =
        ["material_drafts"];

    // v31: Faz 18 — öğretmen sohbeti. Serbest sohbetin de oturumu olur ve
    // modele verilecek turlar tek gerçek kaynaktan okunur. ai_interactions
    // mevcut yapısı korunur; yalnızca eklemeli sütunlarla genişletilir
    // (aynı sohbet verisi iki tabloda tutulmaz).
    public const string Version31Script = """
        CREATE TABLE IF NOT EXISTS ai_chat_sessions (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            session_key TEXT NOT NULL UNIQUE,
            topic_key TEXT NULL,
            mode TEXT NOT NULL DEFAULT 'chat' CHECK (mode IN ('chat','review')),
            status TEXT NOT NULL DEFAULT 'active' CHECK (status IN ('active','ended')),
            provider_preference TEXT NOT NULL DEFAULT 'offline',
            started_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            ended_at TEXT NULL,
            summary_text TEXT NOT NULL DEFAULT ''
        );

        CREATE INDEX IF NOT EXISTS ix_ai_chat_sessions_status
            ON ai_chat_sessions(status, id DESC);

        ALTER TABLE ai_interactions ADD COLUMN session_id INTEGER NULL;
        ALTER TABLE ai_interactions ADD COLUMN turn_index INTEGER NULL;
        ALTER TABLE ai_interactions ADD COLUMN model TEXT NULL;

        CREATE INDEX IF NOT EXISTS ix_ai_interactions_session
            ON ai_interactions(session_id, id);
        """;

    public static readonly string[] Version31Tables =
        ["ai_chat_sessions"];

    // v32: Faz 18 — değerlendirme zenginliği ve öğrenci hafızası.
    // teaching_evaluations mevcut satırları bozulmadan genişletilir; hafıza
    // notları gerçek olaya (kaynağa) bağlıdır, kaynaksız not üretilemez.
    public const string Version32Script = """
        ALTER TABLE teaching_evaluations ADD COLUMN answer_text TEXT NULL;
        ALTER TABLE teaching_evaluations ADD COLUMN expected_text TEXT NULL;
        ALTER TABLE teaching_evaluations ADD COLUMN evaluation_source TEXT NULL;
        ALTER TABLE teaching_evaluations ADD COLUMN next_action TEXT NULL;
        ALTER TABLE teaching_evaluations ADD COLUMN confidence_label TEXT NULL;

        CREATE TABLE IF NOT EXISTS student_memory_notes (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            note_type TEXT NOT NULL CHECK (note_type IN ('mistake','preference','goal','fact')),
            topic_key TEXT NULL,
            note_text TEXT NOT NULL,
            source_type TEXT NOT NULL CHECK (source_type IN ('evaluation','activity','user')),
            source_ref TEXT NOT NULL DEFAULT '',
            created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            expires_at TEXT NULL
        );

        CREATE INDEX IF NOT EXISTS ix_student_memory_notes_topic
            ON student_memory_notes(topic_key, id DESC);
        """;

    public static readonly string[] Version32Tables =
        ["student_memory_notes"];

    // v33: Faz 18 — konu öğretim paketi. Mevcut content_topics alanları
    // (explanation/examples/rules/common_mistakes/prerequisites) korunur;
    // yalnızca gerçekten eksik olan öğretmen alanları eklemeli eklenir.
    public const string Version33Script = """
        ALTER TABLE content_topics ADD COLUMN teacher_intro TEXT NOT NULL DEFAULT '';
        ALTER TABLE content_topics ADD COLUMN acceptable_answers TEXT NOT NULL DEFAULT '';
        ALTER TABLE content_topics ADD COLUMN mastery_goal TEXT NOT NULL DEFAULT '';
        """;

    public static readonly string[] Version33Tables =
        [];

    /// <summary>
    /// Faz 21 (P21-04) — yanlış defteri analizi. İçerik kaynaklı yanlışlar için
    /// konu anahtarı ve her yanlış için soru türü eklenir. Yalnızca eklemeli
    /// ALTER/CREATE içerir; mevcut satırlar ve sütunlar değişmez.
    /// </summary>
    public const string Version34Script = """
        ALTER TABLE question_errors ADD COLUMN content_topic_key TEXT NULL;
        ALTER TABLE question_error_details ADD COLUMN question_type TEXT NOT NULL DEFAULT '';
        CREATE INDEX IF NOT EXISTS ix_errors_content_topic ON question_errors(content_topic_key);
        """;

    public static readonly string[] Version34Tables =
        [];

    /// <summary>
    /// Faz 19 — İngilizce 2.0. Yalnızca eklemeli değişiklikler:
    ///  • <c>english_lesson_runs.topic_key</c> — günlük dersin A1 müfredat
    ///    sırasındaki konu çapası (eski satırlar NULL kalır).
    ///  • <c>english_wrong_words</c> — yanlış kelimelerin birikimi ve tekrar
    ///    planına girişi (kelime kartı olmayan yanlışlar kuyruğa buradan girer).
    ///  • <c>english_dialogue_state</c> — tek kullanıcılı rol yapma diyalogunun
    ///    kaldığı adımı kalıcı tutar (yeniden başlatmada sıfırdan başlanmaz).
    /// Mevcut ders/kart/tablo satırları değişmez.
    /// </summary>
    public const string Version35Script = """
        ALTER TABLE english_lesson_runs ADD COLUMN topic_key TEXT NULL;

        CREATE TABLE IF NOT EXISTS english_wrong_words (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            word TEXT NOT NULL,
            meaning TEXT NOT NULL DEFAULT '',
            source TEXT NOT NULL DEFAULT 'practice',
            skill TEXT NOT NULL DEFAULT 'vocabulary',
            wrong_count INTEGER NOT NULL DEFAULT 1 CHECK (wrong_count >= 1),
            resolved INTEGER NOT NULL DEFAULT 0 CHECK (resolved IN (0,1)),
            last_wrong_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
            next_review_at TEXT NOT NULL DEFAULT '',
            UNIQUE(word)
        );

        CREATE INDEX IF NOT EXISTS ix_english_wrong_words_open
            ON english_wrong_words(resolved, next_review_at);

        CREATE TABLE IF NOT EXISTS english_dialogue_state (
            id INTEGER PRIMARY KEY CHECK (id = 1),
            step_index INTEGER NOT NULL DEFAULT 1 CHECK (step_index >= 1),
            round_count INTEGER NOT NULL DEFAULT 0 CHECK (round_count >= 0),
            level TEXT NOT NULL DEFAULT 'A1',
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );
        """;

    public static readonly string[] Version35Tables =
        ["english_wrong_words", "english_dialogue_state"];

    /// <summary>
    /// Faz 20 (P20-03) — aşamalı kod analizi. <c>code_attempts.analysis_stage</c>
    /// değerlendirmenin ulaştığı son aşamayı tutar: <c>static</c> (desen
    /// kontrolleri), <c>syntax</c> (Roslyn sözdizimi) veya <c>compile</c>
    /// (Roslyn derleme denetimi). Kod hiç çalıştırılmaz; yalnızca eklemeli ALTER.
    /// </summary>
    public const string Version36Script = """
        ALTER TABLE code_attempts ADD COLUMN analysis_stage TEXT NOT NULL DEFAULT 'static';
        """;

    public static readonly string[] Version36Tables =
        [];

    /// <summary>
    /// P22-01 — eklemeli kaynak/lisans ve taslak izi şeması. Mevcut satırlar
    /// silinmez; bilinmeyen lisans varsayılan olarak Unknown kalır.
    /// </summary>
    public const string Version37Script = """
        ALTER TABLE resource_catalog ADD COLUMN license_url TEXT NOT NULL DEFAULT '';
        ALTER TABLE resource_catalog ADD COLUMN content_hash TEXT NOT NULL DEFAULT '';
        ALTER TABLE resource_catalog ADD COLUMN storage_allowed INTEGER NOT NULL DEFAULT 0;
        ALTER TABLE resource_catalog ADD COLUMN redistribution_allowed INTEGER NOT NULL DEFAULT 0;
        ALTER TABLE resource_catalog ADD COLUMN provider_id TEXT NOT NULL DEFAULT '';
        ALTER TABLE resource_catalog ADD COLUMN capabilities TEXT NOT NULL DEFAULT 'LinkOnly';
        ALTER TABLE resource_catalog ADD COLUMN license_confirmed_at TEXT NULL;
        UPDATE resource_catalog SET license_type = 'Unknown' WHERE license_type = '';

        ALTER TABLE material_drafts ADD COLUMN reviewed_body TEXT NULL;
        ALTER TABLE material_drafts ADD COLUMN source_url TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN provider_id TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN license_type TEXT NOT NULL DEFAULT 'Unknown';
        ALTER TABLE material_drafts ADD COLUMN license_url TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN attribution TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN content_hash TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN storage_allowed INTEGER NOT NULL DEFAULT 0;
        ALTER TABLE material_drafts ADD COLUMN redistribution_allowed INTEGER NOT NULL DEFAULT 0;
        ALTER TABLE material_drafts ADD COLUMN capabilities TEXT NOT NULL DEFAULT 'UserFileImport';
        ALTER TABLE material_drafts ADD COLUMN library_item_id INTEGER NULL;
        ALTER TABLE material_drafts ADD COLUMN extractor_version TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN generation_provider TEXT NOT NULL DEFAULT 'offline';
        ALTER TABLE material_drafts ADD COLUMN generation_model TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN generation_status TEXT NOT NULL DEFAULT 'rule_based';
        ALTER TABLE material_drafts ADD COLUMN security_status TEXT NOT NULL DEFAULT 'not_checked';
        ALTER TABLE material_drafts ADD COLUMN security_report TEXT NOT NULL DEFAULT '';
        ALTER TABLE material_drafts ADD COLUMN license_confirmed_at TEXT NULL;
        UPDATE material_drafts SET license_type = 'Unknown' WHERE license_type = '';

        CREATE TABLE IF NOT EXISTS material_source_pages (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            draft_id INTEGER NOT NULL REFERENCES material_drafts(id) ON DELETE CASCADE,
            page_number INTEGER NOT NULL,
            source_kind TEXT NOT NULL DEFAULT 'text',
            ocr_status TEXT NOT NULL DEFAULT 'not_required',
            ocr_confidence REAL NULL,
            source_text_hash TEXT NOT NULL DEFAULT '',
            source_text TEXT NOT NULL DEFAULT '',
            UNIQUE(draft_id, page_number)
        );

        CREATE TABLE IF NOT EXISTS material_citations (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            draft_id INTEGER NOT NULL REFERENCES material_drafts(id) ON DELETE CASCADE,
            section_id TEXT NOT NULL,
            page_number INTEGER NOT NULL,
            source_text_hash TEXT NOT NULL DEFAULT '',
            quote_text TEXT NOT NULL,
            UNIQUE(draft_id, section_id, page_number, quote_text)
        );

        CREATE TABLE IF NOT EXISTS source_provider_health (
            provider_id TEXT PRIMARY KEY,
            status TEXT NOT NULL,
            last_error TEXT NULL,
            last_checked_at TEXT NULL,
            rate_limit_remaining INTEGER NULL
        );

        CREATE INDEX IF NOT EXISTS ix_material_source_pages_draft
            ON material_source_pages(draft_id, page_number);
        CREATE INDEX IF NOT EXISTS ix_material_citations_draft
            ON material_citations(draft_id, page_number);
        CREATE INDEX IF NOT EXISTS ix_resource_catalog_provider
            ON resource_catalog(provider_id, stable_key);
        """;

    public static readonly string[] Version37Tables =
        ["material_source_pages", "material_citations", "source_provider_health"];

    /// <summary>
    /// Sorbil/harici öğrenme entegrasyonu (eklemeli). Yalnızca kurs metadata'sı ve
    /// kullanıcı tarafından bildirilen ilerleme tutulur; ders içeriği, oturum
    /// bilgisi, çerez/token veya ödeme verisi saklanmaz.
    /// </summary>
    public const string Version38Script = """
        CREATE TABLE IF NOT EXISTS external_courses (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            provider_id TEXT NOT NULL,
            course_key TEXT NOT NULL,
            title TEXT NOT NULL,
            category TEXT NOT NULL DEFAULT '',
            level TEXT NULL,
            url TEXT NOT NULL DEFAULT '',
            status TEXT NOT NULL DEFAULT 'active',
            created_at TEXT NOT NULL DEFAULT '',
            updated_at TEXT NOT NULL DEFAULT '',
            UNIQUE(provider_id, course_key)
        );

        CREATE TABLE IF NOT EXISTS external_learning_events (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            provider_id TEXT NOT NULL,
            course_id INTEGER NOT NULL REFERENCES external_courses(id) ON DELETE CASCADE,
            external_event_id TEXT NULL,
            activity_type TEXT NOT NULL,
            activity_date_utc TEXT NOT NULL,
            duration_minutes INTEGER NOT NULL DEFAULT 0,
            completion_status TEXT NOT NULL DEFAULT 'in_progress',
            topic_mapping_key TEXT NULL,
            user_note TEXT NULL,
            data_origin TEXT NOT NULL DEFAULT 'manual',
            created_at TEXT NOT NULL DEFAULT '',
            updated_at TEXT NOT NULL DEFAULT ''
        );

        CREATE TABLE IF NOT EXISTS external_course_mappings (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            external_course_id INTEGER NOT NULL REFERENCES external_courses(id) ON DELETE CASCADE,
            internal_track_key TEXT NOT NULL DEFAULT '',
            internal_topic_key TEXT NOT NULL DEFAULT '',
            skill_key TEXT NOT NULL DEFAULT '',
            mapping_type TEXT NOT NULL DEFAULT 'supplementary',
            is_confirmed_by_user INTEGER NOT NULL DEFAULT 0,
            created_at TEXT NOT NULL DEFAULT '',
            UNIQUE(external_course_id, internal_topic_key, skill_key)
        );

        CREATE TABLE IF NOT EXISTS integration_settings (
            key TEXT PRIMARY KEY,
            value TEXT NOT NULL DEFAULT '',
            updated_at TEXT NOT NULL DEFAULT ''
        );

        CREATE INDEX IF NOT EXISTS ix_external_events_course
            ON external_learning_events(course_id, activity_date_utc);
        CREATE INDEX IF NOT EXISTS ix_external_events_provider
            ON external_learning_events(provider_id, activity_date_utc);
        CREATE INDEX IF NOT EXISTS ix_external_mappings_course
            ON external_course_mappings(external_course_id);
        """;

    public static readonly string[] Version38Tables =
        ["external_courses", "external_learning_events", "external_course_mappings", "integration_settings"];

    /// <summary>
    /// v39 (P1-02): (provider_id, external_event_id) için koşullu UNIQUE indeks.
    /// Kısmi indeks NULL ve boş kimlikleri kapsamaz; böylece kimliksiz/kimliksiz
    /// legacy satırlar ve aynı gün ayrı çalışmalar etkilenmez. İndeks öncesi
    /// mükerrer denetimi migration servisinde yapılır; çakışma varsa migration
    /// durdurulur, hiçbir veri silinmez.
    /// </summary>
    public const string Version39Script = """
        CREATE UNIQUE INDEX IF NOT EXISTS ux_external_events_provider_event
            ON external_learning_events(provider_id, external_event_id)
            WHERE external_event_id IS NOT NULL AND external_event_id <> '';
        """;

    /// <summary>
    /// v40: Her ders adımının metni ayrı tutulur. Migration yalnızca yeni tablo
    /// ve indeks oluşturur; mevcut içerik, ilerleme veya kullanıcı notu silinmez.
    /// </summary>
    public const string Version40Script = """
        CREATE TABLE IF NOT EXISTS topic_step_contents (
            id INTEGER PRIMARY KEY AUTOINCREMENT,
            topic_key TEXT NOT NULL REFERENCES content_topics(stable_key) ON DELETE CASCADE,
            step_key TEXT NOT NULL,
            title TEXT NOT NULL DEFAULT '',
            content_text TEXT NOT NULL DEFAULT '',
            sort_order INTEGER NOT NULL DEFAULT 0,
            UNIQUE (topic_key, step_key)
        );

        CREATE INDEX IF NOT EXISTS ix_topic_step_contents_topic
            ON topic_step_contents(topic_key, sort_order);
        """;

    public static readonly string[] Version40Tables =
        ["topic_step_contents"];

    /// <summary>
    /// v41: Soru zorluğu ve şık bazlı açıklamalar için eklemeli yan tablo.
    /// questions satırları, kimlikleri ve kullanıcı geçmişi değiştirilmez.
    /// </summary>
    public const string Version41Script = """
        CREATE TABLE IF NOT EXISTS question_details (
            question_id INTEGER PRIMARY KEY
                REFERENCES questions(id) ON DELETE CASCADE,
            difficulty TEXT NULL
                CHECK (difficulty IS NULL OR difficulty IN ('easy','normal','hard')),
            option_a_explanation TEXT NULL,
            option_b_explanation TEXT NULL,
            option_c_explanation TEXT NULL,
            option_d_explanation TEXT NULL,
            updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
        );
        """;

    public static readonly string[] Version41Tables =
        ["question_details"];

    public static readonly string[] Version1Tables =
    [
        "app_settings", "subjects", "topics", "study_tasks",
        "study_sessions", "question_errors", "exam_results"
    ];

    public static readonly string[] Version1TableColumns =
    [
        "key, value, updated_at",
        "id, name, category, sort_order, is_active",
        "id, subject_id, parent_topic_id, name, status, mastery_percent",
        "id, title, subject_id, topic_id, planned_start, planned_minutes, status, created_at, completed_at",
        "id, subject_id, topic_id, started_at, ended_at, duration_seconds, notes",
        "id, subject_id, topic_id, image_path, question_text, mistake_reason, solution_note, next_review_at, review_interval_days, is_mastered, created_at",
        "id, exam_name, exam_type, exam_date, correct_count, wrong_count, blank_count, net_score, notes"
    ];

    /// <summary>v1 tablolarının satır kimliği; dönüşüm sonrası kayıp/çakışma kontrolü için kullanılır.</summary>
    public static readonly string[] Version1TableIdentityColumns =
    [
        "key", "id", "id", "id", "id", "id", "id"
    ];

    public static readonly string[] Version2Tables =
    [
        "student_profile", "school_schedule", "study_availability"
    ];

    /// <summary>Migration sonrası varlığı zorunlu olan tablolar. ux_subjects_name_category
    /// yinelenen veri varsa bilinçli olarak atlanır; bu yüzden zorunlu index listesinde değildir.</summary>
    public static readonly string[] RequiredTables =
    [
        .. Version1Tables, "schema_version", .. Version2Tables, .. Version3Tables,
        .. Version4Tables, .. Version5Tables, .. Version6Tables, .. Version7Tables, .. Version8Tables,
        .. Version9Tables, .. Version10Tables, .. Version11Tables, .. Version12Tables, .. Version13Tables,
        .. Version14Tables, .. Version15Tables, .. Version16Tables, .. Version17Tables, .. Version18Tables, .. Version19Tables, .. Version20Tables, .. Version21Tables, .. Version22Tables, .. Version23Tables, .. Version24Tables,
        .. Version25Tables, .. Version26Tables, .. Version27Tables, .. Version28Tables, .. Version29Tables,
        .. Version30Tables, .. Version31Tables, .. Version32Tables, .. Version33Tables,
        .. Version34Tables, .. Version35Tables, .. Version36Tables, .. Version37Tables, .. Version38Tables,
        .. Version40Tables, .. Version41Tables
    ];

    public static readonly string[] RequiredIndexes =
    [
        "ix_topics_subject_id", "ix_tasks_planned_start", "ix_errors_review_at", "ix_exams_exam_date",
        "ix_topic_notes_topic_id", "ix_topic_resources_topic_id", "ix_questions_subject_id",
        "ix_attempts_question_id", "ix_exam_subject_exam_id", "ix_flashcards_next_review",
        "ix_learning_steps_track", "ix_content_topics_track", "ix_lesson_exercises_topic",
        "ix_lesson_quiz_topic", "ix_resource_catalog_subject", "ix_review_history_topic",
        "ix_review_items_due", "ix_review_items_topic", "ix_review_events_item",
        "ix_exercise_keys_topic", "ix_exercise_progress_solved", "ix_resource_watch_watched",
        "ux_external_events_provider_event",
        "ux_topic_content_links_pair", "ix_topic_content_links_content",
        "ix_session_task_links_task", "ix_task_plan_details_priority",
        "ix_error_reviews_error_date", "ix_error_reviews_next_date", "ix_error_details_difficulty",
        "ix_errors_content_topic",
        "ix_irregular_verbs_base", "ix_reading_texts_level", "ix_reading_questions_text",
        "ix_lab_attempts_module", "ix_pdf_bookmarks_item", "ix_pdf_annotations_item_page",
        "ix_habit_completions_habit", "ix_reminders_active",
        "ix_weekly_goals_week",
        "ix_user_topic_resources_topic", "ix_topic_video_notes_resource",
        "ix_notes_updated", "ix_reading_sessions_book_date", "ix_reading_sessions_date",
        "ix_brain_training_date",
        "ix_weekly_plan_blocks_week", "ix_plan_templates_name", "ix_learning_sessions_topic", "ix_mastery_evidence_topic", "ix_daily_missions_date",
        "ix_question_attempts_attempted_at", "ix_english_skill_events_skill",
        "ix_ai_chat_sessions_status", "ix_ai_interactions_session", "ix_student_memory_notes_topic",
        "ix_english_wrong_words_open", "ix_material_source_pages_draft",
        "ix_material_citations_draft", "ix_resource_catalog_provider",
        "ix_external_events_course", "ix_external_events_provider", "ix_external_mappings_course",
        "ix_topic_step_contents_topic"
    ];
}
