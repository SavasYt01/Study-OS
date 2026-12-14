# Study OS - Sürüm Geçmişi

## v0.9.0 - Kişisel Öğrenme Sistemi Dönüşümü (Faz 1-9)

### Yeni Özellikler
- **Öğrenme geçmişi** - Gün bazlı etkinlik özeti, aylık trend, konu gelişim raporu
- **Dashboard Tekrar Merkezi** - Yanlış defteri + bekleyen tekrarlar + vadesi gelen kelimeler tek kuyrukta
- **İçerik derinliği** - TYT Matematik 15 konu, İngilizce A2 rotası, Web Temelleri rotası
- **Seviye doğrulama** - Yetkin+ konu için ayrı `verify` kanıtı; şema v25 (mastery_evidence rebuild)
- **Online AI** - Yanıt iptali, YouTube Data API kaynak arama bağlantısı
- **Dinleme (TTS)** - Windows yerel sesiyle çevrimdışı kelime/örnek okuma; birleşik Profil ekranı
- **Ortak çekirdek** - LearningActivityService/LearningProjectionService ile akademiler arası ortak öğrenme kaydı
- **AI öğretmen 2.0** - TeachingContextBuilder/TeachingSessionService/TeachingAnswerEvaluator; yapılandırılmış ders oturumu
- **Günlük İngilizce dersi** - Öğrenci durumuna göre hazırlanan günlük ders akışı; TTS dinleme etkinlikleri
- **Yazılım Proje Laboratuvarı** - `SoftwareProjectService` (proje gönderimi, başlangıç kodu/örnek çözüm/manuel tamamlama), `SoftwareProjectCatalog`, `CodeEvaluationService` (regex tabanlı kod desen değerlendirmesi); `SoftwareLabViewModel` hataları düzeltildi
- **TYT/AYT Akademi** - 8 yeni rotası (TYT Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya; AYT Matematik) + 24 özgün konu/soru/alıştırma; `SubjectStrategy` eşlemeleri genişletildi; `QuizQuestionItem.CorrectOption` eklendi; `Phase9TytAytTests` entegrasyon testleri

### Veritabanı
- Şema v29'a yükseldi; tüm migration'lar eklemeli ve veri koruyucu

### Testler
- 610 xUnit testi başarılı (Debug ve Release)

## v0.8.0 - Ders Merkezi (Faz 1, Course Learning Center)

### Yeni Özellikler
- **Ders Merkezi** (`course-center` navigasyonu) - Ders kartları, ünite/konu ağacı,
  konu durum yönetimi (başlanmadı/çalışılıyor/tekrar/öğrenildi), ilerleme yüzdesi,
  bekleyen tekrar ve sıradaki görev özeti.
- **YouTube video dersleri** - Video, oynatma listesi ve video+playlist bağlantı
  tanıma (watch, youtu.be, shorts, embed, live, music); normalize edilmiş
  bağlantı kaydı, tamamlandı işaretleme, tarayıcıda güvenli açma.
- **Zaman damgalı video notları** - ss:dd:sn / dd:sn biçiminde not, videoya bağlı
  saklama, kaynak silinince cascade.
- **PDF bağlama (Faz 3)** - Kütüphanem'deki PDF'ler konuya bağlanır; dosya yolu
  kopyalanmaz, açma Kütüphanem ekranından yapılır.
- **Konu görevleri (Faz 4)** - Görevler mevcut `study_tasks` (Çalışma Planım)
  tablosunu kullanır; ikinci bir görev sistemi yok, Planner ile tek kayıt.
- **Konu testi durumu (Faz 5)** - Soru Merkezi'ndeki gerçek soru/deneme/açık
  yanlış sayıları; tahmin veya sahte veri üretilmez.
- **v16 şema** - `user_topic_resources` (konu ↔ video/playlist/PDF/kütüphane
  öğesi/bağlantı), `topic_video_notes`. Ünite hiyerarşisi mevcut
  `topics.parent_topic_id` üzerinden; yeni ders/konu tablosu eklenmedi.

### Yeni Dosyalar
- Services/YouTubeUrlParser.cs, Services/CourseCenterService.cs
- Models/CourseCenterModels.cs, ViewModels/CourseCenterViewModel.cs
- Views/CourseCenterView.xaml(.cs), Converters/CourseCenterConverters.cs
- tests/StudyOS.Tests/CourseCenterTests.cs (26 test)

### Notlar
- PDF konu bağlama altyapısı hazır (`AttachLibraryPdfAsync`); dosya yolu
  kopyalanmaz, açma Kütüphanem ekranından yapılır.
- YouTube izinli açma mevcut EducationLinkOpener (yalnızca http/https) ile yapılır;
  WebView2/API anahtarı gerektirmez, offline-first korunur.

## v0.7.0 (2026-12-08) - Faz 6+7 + Audit Düzeltmeleri

### Yeni Özellikler (Faz 7)
- **Akademik Koç** - Gerçek veriyle "şimdi ne çalışmalıyım?" önerileri
- **YKS** - Hedefler, geri sayım, net trendi, haftalık hedefler
- **Materyalden Çalışma** - TXT/MD → özet/kart/mini test üretimi
- **v15 şema** - `exam_targets`, `weekly_goals` tabloları

### Yeni Özellikler (Faz 6)
- **Alışkanlıklar** - Günlük/haftalık, seri takibi, Planner entegrasyonu
- **Hatırlatıcılar** - Tek seferlik/günlük/haftalık, erteleme
- **Odak Odası** - Çalışma süresine göre 1-5 seviye
- **v14 şema** - `habits`, `habit_completions`, `reminders` tabloları

### Faz 5
- **PDF Çalışma** - Windows.Data.Pdf ile render, işaretleme, yer imi
- **v13 şema** - `pdf_reading_state`, `pdf_bookmarks`, `pdf_annotations`

### Faz 4
- **Yazılım Laboratuvarı** - C# ve algoritmalar, adım adım görsel ilerleme
- **v12 şema** - `lab_progress`, `lab_attempts`

### Faz 3
- **İngilizce** - Kelime kartları, düzensiz fiiller, okuma metinleri
- **v11 şema** - `flashcard_details`, `irregular_verbs`, `reading_texts`

### Faz 2
- **Yanlış Defteri** - Fotoğraf ekleme, hata nedeni, aralıklı tekrar
- **v10 şema** - `question_error_details`, `question_error_reviews`

### Faz 1
- **Temel öğrenme deneyimi** - 10 adım adım oturum
- **Türetilmiş 5 durum** - Başlanmadı/Çalışılıyor/Tekrar gerekiyor/Gelişiyor/İyi öğrenildi

### Audit Düzeltmeleri (BUG-001..013)
- ✅ İngilizce aktif kart görünümü düzeltildi
- ✅ Planner süre dengesi düzeltildi
- ✅ SRS UTC/local zaman karışıklığı düzeltildi
- ✅ Koç completed_at tarihi düzeltildi
- ✅ Linkli tekrar kayıtları çift listelenme düzeltildi
- ✅ Deneme transaction'lı yapıldı
- ✅ "Kaldır" butonu YKS formuna eklendi
- ✅ Run.Text binding Mode=OneWay eklendi
- ✅ IsBusy → IsIdle yeniden adlandırıldı
- ✅ InlineError glyph düzeltildi
- ✅ Onboarding çubuğu Maximum=5 yapıldı
- ✅ Choices PropertyChanged eklendi

### Dead Code Temizleme
- ✅ `HabitCompletion` record silindi
- ✅ `AbsolutePath()` metodu silindi

### Teknik
- **Testler:** 360/360
- **Build:** 0 uyarı / 0 hata
- **Şema:** v15

---

## Önceki Sürümler

### v0.6.0 (2026-11-24)
- Ders/konu CRUD, gerçek ders seçimi, yumuşak arşivleme
- Gerçek tekrar seçenekleri, tek SRS kuyruğu
- Link tabanlı yanlış defteri

### v0.5.0 (2026-11-20)
- Sürüm tek kaynağı (AppVersionInfo)
- Gerçek Genel Bakış görev/ilerleme

### v0.4.0 (2026-11-15)
- İngilizce A1, yazılım öğrenimi, kütüphane
- v4 şema, 15 özgün konu, kaynak kataloğu

### v0.3.0 (2026-11-10)
- Ders/konu CRUD, ustalık
- v3 şema

### v0.2.0 (2026-11-05)
- İlk kurulum sihirbazı, profil/slotlar
- v2 şema

### v0.1.0 (2026-11-01)
- Temel kabuk, WPF, MVVM
- v1 şema