# Sorbil Entegrasyonu — Kurs ve Müfredat Eşleştirme

- **Tarih:** 2026-12-21
- **Tablo:** `external_course_mappings`
- **Kural:** Otomatik kesin eşleştirme yoktur; eşleştirme kullanıcı tarafından onaylanır (`is_confirmed_by_user`).

## Alan modelı

| Alan | Anlamı |
|---|---|
| `external_course_id` | Harici kurs (`external_courses.id`) |
| `internal_track_key` | Study OS öğrenme yolu (örn. `ingilizce-a1`, `csharp-baslangic`) |
| `internal_topic_key` | Study OS konusu (örn. `en-a1-01`) |
| `skill_key` | Beceri (örn. `grammar`, `vocabulary`) |
| `mapping_type` | `primary` (ana kaynak) · `supplementary` (tamamlayıcı) · `reference` (yalnızca referans) |
| `is_confirmed_by_user` | Kullanıcının onayladığı eşleştirme mi? |

Benzersizlik: `(external_course_id, internal_topic_key, skill_key)` — aynı eşleştirme tekrar eklenirse güncellenir.

## Örnekler (yalnızca örnek; gerçek kapsam doğrulanmadan otomatik eşleştirme yapılmaz)

- Sorbil İngilizce A1 kursu → `ingilizce-a1` / `en-a1-01` / `grammar` / `supplementary`
- Sorbil C# kursu → `csharp-baslangic` / (Uygun konu) / `primary`
- Sorbil Python kursu → Yazılım / Python becerisi / `reference` (Python track'i henüz yok)

## İki ayrı ilerleme modeli

1. **ExternalCourseProgress** — Sorbil'de kullanıcının bildirdiği ilerleme (`external_learning_events`).
2. **InternalMasteryProgress** — Study OS'taki kendi soru, alıştırma ve doğrulama kanıtlarıyla hesaplanan ustalık (`mastery_evidence`, `topic_progress`).

Harici kursun %100 tamamlanması (`course_completed` olayı) **asla** `topic_progress = learned` üretmez. Test: `CourseCompleted_DoesNotAutoCompleteInternalMastery`.
