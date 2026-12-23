# Master Learning System 2.0 — Paket A: Mimari ve Müfredat Analizi

- **Tarih:** 2026-12-22
- **Kapsam:** Salt okunur analiz. Bu pakette uygulama kodu, veritabanı şeması veya kullanıcı verisi değiştirilmedi; commit/push yapılmadı.
- **Kaynak müfredat:** `MASTER_MUFREDAT.md` çalışma alanında ve eklerde bulunamadı. Müfredat içeriği tahmin edilmedi; eşleştirme ve eksik konu listesi **BLOKELİ**.

## 0. Güncel depo ve doğrulama durumu

| Kontrol | Sonuç |
|---|---|
| HEAD | `61dc165` — Faz 4 P4-01/P4-02 (kullanıcının bilinen `e6ce17e`'den daha yeni) |
| Çalışma ağacı | Analiz öncesi temiz; bu rapor dışında yeni değişiklik yok |
| SDK | `global.json`: .NET `10.0.404`, `rollForward: latestPatch` |
| Uygulama | `net10.0-windows10.0.19041.0`, WPF, SQLite, CommunityToolkit.Mvvm |
| Şema | `DatabaseSchema.CurrentVersion = Version39` |
| Build | Debug ve Release: 0 hata / 0 uyarı (bu oturumda doğrulandı) |
| Test | Release tam suite: **874/874** (bu oturumda doğrulandı) |
| CI | Run `51000206503`: rapor anında `in_progress`; başarı henüz doğrulanmadı |
| Sürüm notu | `StudyOS.App.csproj` sürümü hâlâ `0.9.0`; CHANGELOG ile uyumsuzluk teknik borç olarak duruyor |

## 1. Mevcut veri akışı

### 1.1 Müfredat ve öğrenme kanıtı

`EducationContentCatalog` → `EducationContentSeedService` → `content_tracks`, `content_topics`, `questions`, `lesson_exercises`, `resource_catalog`.

- Mevcut katalog: **20 rota / 106 konu**. `stable_key`, rota ve içerik durumu korunur.
- `topic_progress.status`: `not_started`, `in_progress`, `needs_review`, `learned`.
- `LessonSessionService.ComputeMasteryAsync`: `mastery_evidence` puanına dayalı; `Mastered` eşiği 7, `Proficient` 5. `VerifyMasteryAsync`, Yetkin seviyede ayrı `verify` kanıtı ister.
- `TeachingSessionService`: deterministik ders adımları, `teaching_evaluations` ve yanlış kayıtları üretir; quiz/mastery kararı LLM'de değildir.

**Önemli uyumsuzluk:** Prompttaki “iki ayrı testte ayrı ayrı en az %80 + yanlış analizi” kuralı mevcut mastery modelinde **yok**. Mevcut model iki testin ortalaması veya kanıt puanı değil, ağırlıklı evidence skoru kullanır. Bu kural Paket B/C'de yeni bir projection/kural olarak ele alınmalı; eski ilerleme silinmemeli.

### 1.2 Ders programı ve görevler

İki kaynak fiilen bağımsız:

- `study_tasks` + `study_task_plan_details` + `study_session_task_links`: günlük yürütülebilir görevler. Dashboard “Bugün yapılacaklar” bunları okur.
- `weekly_plan_blocks`: haftalık serbest bloklar. `StudyPlanService` blok oturumu açarken `study_sessions.notes = 'weekly_plan:{blockId}'` yazar; Dashboard/Analytics haftalık süreyi bu nota göre birleştirir.

`SmartPlanService` günlük öneriyi `weekly_plan_blocks` içine üretir; aynı başlık, 45 dk tek blok ve günlük kapasite kurallarını uygular. `weekly_plan_blocks` ile `study_tasks` arasında kalıcı görev ilişkisi yoktur; mevcut ilişki yalnızca `notes` metnindedir.

**Risk:** Müfredat konusundan hem haftalık blok hem günlük görev üretilirse aynı iş iki yerde listelenebilir. Yeni ilişki `notes` üzerine kurulmamalı.

### 1.3 Dashboard

- `TodayTasks`: gerçek `study_tasks` kayıtlarından; tamamlanma yüzdesi görev durumundan hesaplanır.
- Haftalık özet ve “Sıradaki” önerisi: `weekly_plan_blocks` ve tekrar kayıtlarından.
- Müfredat sırasına göre tek bir “sonraki öğrenme adımı” servisi henüz yok; öneri ağırlıklı plan bloğu/tekrar kayıtlarına dayanır.
- Motivasyon ve karşılama alanı mevcuttur; günlük sabit mesajRequirement'ı Paket D'de ayrıca değerlendirilecek.

### 1.4 AI öğretmen

- P4-01: aktif sohbet oturumu `topicKey + mode` ile izolasyonlu.
- P4-02: yanlış serbest metin alıştırmasında deterministik retry; quiz/mastery kararı değişmez.
- `StudentMemoryService`: kaynaklı not modeli var, ancak otomatik `evaluation/activity` notu üreten akış hâlâ eksik; ağırlıklı kullanıcı notu.
- Offline sağlayıcı zengin sistem bağlamını kullanmıyor; offline dürüstlüğü Paket E'de tamamlanmalı.
- Ders sonu raporu vardır; ilk deneme başarısı/tekrar sayısı gibi metrikler Paket E kapsamında genişletilmeli.

## 2. Müfredat eşleştirme raporu — BLOKELİ

`MASTER_MUFREDAT.md` bulunmadığı için:

- Kaynak faz/konu hiyerarşisi okunamadı.
- Mevcut `content_tracks/content_topics` ile kalıcı eşleştirme yapılamadı.
- “Matematik → Faz 0 → 0.1 Sayı ve İşaret Mantığı” için mevcut `tyt-matematik` konularıyla birebir eşleşme doğrulanamadı. Mevcut katalogda `tyt-mat-01` “Sayılar ve İşlemler” başlığı vardır; kaynak metin olmadan aynı konu olduğunu iddia etmiyorum.
- Eksik konu listesi ve kopya riski raporu üretilemedi.

**Gerekli işlem:** Kullanıcının `MASTER_MUFREDAT.md` dosyasını proje köküne eklemesi. Dosya gelene kadar aktarım ve müfredat metadata değişikliği yapılmayacak.

## 3. Veri modeli önerisi (uygulama öncesi değerlendirme)

1. **Konu kimliği:** Mevcut `content_topics.stable_key` canonical kalsın. Kaynak dosya metadata'sı için yalnızca gerektiğinde eklemeli, idempotent bir eşleştirme tablosu/kaydı değerlendirilsin; mevcut ilerleme tabloları değiştirilmesin.
2. **Görev tek kaynağı:** Dashboard için yürütülebilir görev `study_tasks` olarak kalsın. Haftalık blok ile görev arasında kalıcı ilişki required; öneri: `weekly_plan_blocks.linked_task_id` eklemeli migration veya eşdeğer ilişki tablosu. Mevcut `notes = weekly_plan:{id}` ilişkileri için okuyucular önce kalıcı ilişkiye taşınmalı, eski okuyucular geçici fallback olarak korunmalı.
3. **İdempotency:** Müfredat görevlerinde kalıcı bir iş anahtarı (ör. konu + gün + aşama) kullanılmalı; aynı öneri tekrar uygulanınca kopya oluşmamalı.
4. **Öğrenme kuralı:** “İki testte ayrı %80 + yanlış analizi” mevcut `MasteryState` içine gizlice gömülmemeli; mevcut kanıtlardan yeni bir gereksinim projection'ı üretilmeli ve eski veriler korunmalı.

## 4. Paket B öncesi riskler

- Kaynak dosya olmadan eşleştirme yapmak kopya/düzensiz stable key riski doğurur.
- `weekly_plan_blocks` ↔ `study_tasks` ilişkisi kalıcı yapılmadan Dashboard'a yeni görev eklemek mükerrer listeleme riski taşır.
- Mevcut mastery kuralını doğrudan değiştirmek kullanıcı ilerlemesini yanıltabilir; eklemeli migration ve regresyon testi şart.
- CI `51000206503` henüz tamamlanmadı; teslimden önce success doğrulanmalı.

## 5. Paket A sonucu

Kod ve veri değişikliği yapılmadı. Mimari/veri akışı ve riskler çıkarıldı. **Paket B için `MASTER_MUFREDAT.md` dosyasının eklenmesi ve eşleştirme raporunun onaylanması gerekir.**
