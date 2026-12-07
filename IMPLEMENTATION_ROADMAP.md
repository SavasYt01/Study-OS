# Study OS — Uygulama Yol Haritası

**Tarih:** 2026-12-07  
**Başlangıç noktası:** `main` / `9524ab6`, şema v9, uygulama 0.7.0, 249/249 test.  
**İlgili belge:** [`PRODUCT_GAP_ANALYSIS.md`](PRODUCT_GAP_ANALYSIS.md)  
**Amaç:** Ürün boşluk analizindeki maddeleri, mevcut çalışan sistemi bozmadan, faz faz ve test edilebilir dilimler hâlinde uygulamak.

> **Temel kural:** Bu yol haritası yeni bir uygulama yazma planı değildir. Mevcut WPF/MVVM/SQLite mimarisini, migration geçmişini, kullanıcı verisini ve çalışan ekranları koruyarak genişletme planıdır. Bir fazda kritik hata veya test kırığı varsa sonraki faza geçilmez.

---

## 1. Değişmez kurallar

1. **Üretim veritabanına dokunma.** Tüm test ve UI doğrulamaları `STUDYOS_DATABASE_PATH` ile izole geçici DB kullanır.
2. **Migration geçmişini değiştirme/atlama.** Yeni şema yalnızca yeni sürüm ekler; mevcut sürüm betikleri düzenlenmez.
3. **Mevcut tabloları ALTER etme.** Şema politikası gereği yeni alanlar yan tablolarla eklenir.
4. **Veri kaybı riski olan işlemleri geri alınabilir yap.** Silme yerine arşivleme/onay; migration öncesi otomatik yedek.
5. **Yeni NuGet paketi ekleme.** Ancak zorunlu ve lisansı doğrulanmış bir teknik gereksinim varsa, ayrı karar ve ayrı commit ile.
6. **Navigasyonu büyütme.** Yeni özellikler mevcut ekranlarda sekme/bölüm/kart olarak yer alır; yeni ana menü öğesi ancak zorunluysa.
7. **Tasarım sistemini parçalama.** Yeni ekranlar `Theme.xaml` ve `Controls/` kütüphanesini kullanır.
8. **Sahte veri/istatistik üretme.** Yetersiz veri açıkça belirtilir; tahminler “tahmin” olarak etiketlenir.
9. **Testleri silerek/gevşeterek başarı elde etme.** Regresyon testleri korunur; yeni davranış için yeni test eklenir.
10. **Commit/push yalnızca açık talimatla.** Her faz sonunda değişiklikler hazırlanır; kullanıcı istemeden commit/push yapılmaz.

---

## 2. Faz 0 — Analiz ve karar (bu belge seti)

**Durum:** Tamamlandı (commit bekliyor).

**Çıktılar:**

- `PRODUCT_GAP_ANALYSIS.md`: mevcut durum, boşluklar, riskler, öncelikler.
- `IMPLEMENTATION_ROADMAP.md`: bu belge.
- Kod/DB değişikliği yok.

**Kabul:**

- Belgeler mevcut kod ve şemayla tutarlı.
- README/CHANGELOG'da olmayan ama kodda olan durumlar (18 nav anahtarı, 249 test, kullanılmayan `exam_subject_results`, kullanılmayan `image_path`) açıkça belirtilmiş.

---

## 3. Faz 1 — Temel öğrenme deneyimi

**Durum:** ✅ Uygulandı (yerel çalışma ağacı; 10 adımlı oturum, beş durumlu ustalık, koç veri katmanı; commit/push yok).

**Hedef:** Konuyu “tamamlandı” işaretlemekten çıkarıp gerçekten öğreten, ölçen ve tekrar öneren yapılandırılmış öğrenme oturumu.

### Kapsam

- Konu öğrenme oturumu: giriş → temel kavramlar → kısa anlatım → adım adım örnek → sık hatalar → uygulamalı soru → mini test → sonuç/geri bildirim → durum güncelleme → sonraki tekrar önerisi.
- Anlatım kartları: başlık, açıklama, örnek, formül (varsa), önemli uyarı.
- Mini testte kolay/orta/zor etiketi; yanlış cevapta öğretici geri bildirim.
- Durum türetme: `Başlanmadı / Öğreniliyor / Tekrar gerekli / Gelişiyor / İyi öğrenildi`.
- Kişisel konu ile içerik konusu arasındaki bağlantıyı `topic_content_links` üzerinden görünür kılma; otomatik sessiz senkronizasyon yok.
- `AcademicCoachService` için salt okunur veri toplama katmanının temeli (Faz 7'ye hazırlık).

### Kapsam dışı

- Yeni veritabanı tablosu (öncelik: şemasız ilerlemek).
- PDF/görsel/lab.
- Yeni navigasyon öğesi.

### Teknik yaklaşım

- `LearningHubViewModel` içinde adım durumu (current step, completed steps) ve oturum akışı.
- Mevcut `TopicDetail` alanlarını (summary, objectives, explanation, examples, rules, common_mistakes, exercise, questions, exercises) yeniden kullan.
- Durum türetme için `LearningProgressPolicy` gibi saf, test edilebilir bir sınıf; UI'da yalnızca gösterim.
- “Gelişiyor” ve “İyi öğrenildi” mevcut `status` + `mastery_percent` + son test sonuçlarından türetilir; DB'ye yeni durum yazılmaz.
- Mevcut açık yanlış kuralı korunur: açık yanlış varken “Öğrenildi” engeli devam eder.

### Dosyalar

- `src/StudyOS.App/ViewModels/LearningHubViewModel.cs`
- `src/StudyOS.App/Views/LearningHubView.xaml`
- `src/StudyOS.App/Services/EducationContentService.cs`
- `src/StudyOS.App/Services/EducationContentSeedService.cs`
- `src/StudyOS.App/Models/EducationContentModels.cs`
- Yeni `src/StudyOS.App/Services/LearningProgressPolicy.cs`
- Yeni `src/StudyOS.App/Services/AcademicCoachDataService.cs` (salt okunur)
- Testler: `tests/StudyOS.Tests/EducationContentTests.cs`, `SrsConsistencyTests.cs`, yeni `LearningSessionTests.cs`

### Testler

- Oturum adımlarının sırası ve tamamlanması.
- Yanlış cevap geri bildirimi ve hata nedeni akışı.
- Durum türetme tablosu (4 mevcut durum × mastery × test sonucu).
- Açık yanlış varken öğrenildi engeli.
- Mevcut içerik okuma/quiz/exercise akışının regresyonu.
- XAML yükleme testi.

### Kabul kriterleri

- Bir konu baştan sona adım adım oturumla tamamlanabiliyor.
- Oturum sonunda durum ve sonraki tekrar önerisi gösteriliyor.
- Aynı konuda kişisel durum ile içerik durumu çelişmiyor; bağlantı varsa ikisi birlikte görünüyor.
- Release build 0 uyarı/0 hata; tüm testler geçiyor.
- 1366×768 ve 1920×1080'de taşma yok; klavye ile ilerlenebiliyor.

### Uygulama durumu (2026-12-07)

✅ **Tamamlandı (yerel çalışma ağacı, commit/push yok).**

- `LearningProgressPolicy` + `QuizLevelPolicy` eklendi; beş durum mevcut veriden türetiliyor, DB'ye yeni durum yazılmıyor.
- `LearningHubViewModel`/`LearningHubView.xaml` 10 adımlı oturuma dönüştürüldü; adım durumu bellekte, mevcut `AutomationId`/metin regresyonları korundu.
- `QuizChoiceViewModel` ile seçenek düzeyinde geri bildirim; `topic_content_links` kişisel konu bağlantısı Giriş adımında gösteriliyor.
- `AcademicCoachDataService` salt okunur veri toplama ve yetersiz veri mesajı eklendi (UI yok).
- `LearningSessionTests` dahil **265/265** test; Release build 0 uyarı / 0 hata.
- İzole DB ile İçerik Merkezi 1000 DIP, 1366×768 ve 1920×1080'de açıldı; oturum başlığı, adımlar, konu listesi, seviye etiketleri ve yanlış seçim geri bildirimi görünür. Kanıt repo dışı: `%TEMP%\opencode\studyos_ui_faz1`.

**Risk:** Orta. **Boyut:** M. **Şema:** Yok.

---

## 4. Faz 2 — Yanlış soru sistemi ve dosya altyapısı

**Durum:** ✅ Uygulandı (v10 şema, `WrongBookView`, `AttachmentStorageService`, tekrar sonuçları, kitapçık üretici, ZIP+manifest yedekleme; commit/push yok).

**Hedef:** Karga benzeri, görselli, tekrar geçmişi olan ve filtrelenebilir kişisel yanlış soru bankası.

### Kapsam

- Soru görseli ekleme (PNG/JPG/JPEG), önizleme, değiştirme, kaldırma.
- Çözüm görseli ve zengin çözüm notu.
- Hata nedeni sınıflandırması (mevcut kanonik değerlerle uyumlu).
- Zorluk seviyesi.
- Tekrar tarihi ve tekrar geçmişi.
- Yeniden çözme sonucu: başarılı / kısmen başarılı / başarısız; sonraki tekrarı etkileme.
- Ders/konu/hatra nedeni/zorluk/çözülme durumuna göre arama ve filtre.
- Konuya göre kişisel soru bankası görünümü.
- Seçili sorulardan yazdırılabilir kitapçık; ilk sürümde FlowDocument + Windows “Microsoft Print to PDF”, PDF kütüphanesi yalnızca gerekirse ayrı karar.
- Güvenli dosya depolama ve yedekleme manifesti.

### Kapsam dışı

- PDF sayfasından otomatik soru çıkarma (Faz 5).
- AI ile soru üretme.

### Şema (v10)

Yeni tablolar:

```sql
question_error_details (
  error_id INTEGER PRIMARY KEY REFERENCES question_errors(id) ON DELETE CASCADE,
  difficulty TEXT NOT NULL DEFAULT 'normal',
  solution_image_path TEXT NULL,
  source TEXT NULL,
  updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

question_error_reviews (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  error_id INTEGER NOT NULL REFERENCES question_errors(id) ON DELETE CASCADE,
  reviewed_at TEXT NOT NULL,
  result TEXT NOT NULL,              -- success / partial / fail
  quality INTEGER NOT NULL,
  interval_days INTEGER NOT NULL,
  next_review_at TEXT NOT NULL,
  notes TEXT NULL
);
```

İndeksler: `question_error_reviews(error_id, reviewed_at)`, `question_error_reviews(next_review_at)`, `question_error_details(difficulty)`.

Mevcut `question_errors.image_path` soru görseli için kullanılır; şema değiştirilmez. `next_review_at`/`review_interval_days` mevcut alanlarla senkron tutulur.

### Dosya depolama

- Kök: `%LOCALAPPDATA%\StudyOS\attachments\questions\<errorId>\`
- Dosya adı: `{guid}{ext}`; uzantı ve içerik imzası (PNG/JPEG magic bytes) doğrulanır.
- DB'de göreli yol; mutlak yol yok.
- Silme: önce DB kaydı/ilişki, sonra dosya; hata olursa orphan raporu.
- Eksik dosya: `ImageFailed`/EmptyState ile “dosya bulunamadı”, çökme yok.

### Yedekleme

- `BackupService` DB yedeğine ek olarak `attachments` klasörünü ve `manifest.json` dosyasını ZIP'e ekleyen ikinci bir yol.
- Geri yüklemede: DB doğrulanır, manifest ile dosyalar eşleştirilir, eksik dosyalar raporlanır; DB geri yükleme mevcut atomik davranışını korur.
- Mevcut DB-only yedekler geriye dönük çalışmaya devam eder.

### Dosyalar

- `Data/DatabaseSchema.cs` (v10)
- Yeni `Services/AttachmentStorageService.cs`
- Yeni `Services/WrongQuestionService.cs`
- Yeni `ViewModels/WrongBookViewModel.cs`
- Yeni `Views/WrongBookView.xaml` veya `ModuleView` içinde özel görünüm
- `Services/ReviewSchedulingService.cs` (sonuç → kalite eşlemesi)
- `Services/BackupService.cs`
- `Services/ModuleCatalog.cs`
- Testler: yeni `WrongQuestionTests.cs`, `AttachmentStorageTests.cs`, `BackupTests.cs` güncellemesi

### Testler

- Görsel kopyalama, tür doğrulama, boyut/uzantı reddi.
- Eksik dosya ile açma.
- Görsel silme ve DB tutarlılığı.
- Başarılı/kısmi/başarısız sonuçların SRS tarihini doğru güncellemesi.
- Filtre/arama sonuçları.
- v9 → v10 migration; mevcut kayıtların korunması.
- Yedek/geri yükleme; eksik ek senaryosu.

### Kabul kriterleri

- Görsel eklenen soru yeniden açıldığında görsel görünüyor; dosya silinmişse uygulama çökmüyor.
- Her tekrar denemesi geçmişe yazılıyor ve sonraki tarih güncelleniyor.
- Filtreler doğru çalışıyor; mevcut yanlış defteri kayıtları kaybolmuyor.
- Seçili sorularla kitapçık üretilebiliyor.
- Yedekte DB + ekler birlikte taşınıyor.

**Risk:** Yüksek (dosya/veri). **Boyut:** L. **Şema:** v10.

---

## 5. Faz 3 — İngilizce öğrenme

**Durum:** ✅ Uygulandı (v11 şema, 8 çalışma modu, düzensiz fiiller, okuma alanı, `EnglishHubView`; commit/push yok).

**Hedef:** Kelime kartından ibaret olmayan, A1'den başlayan çok modlu İngilizce öğrenme alanı.

### Kapsam

- Kelime detayları: İngilizce, Türkçe, telaffuz, IPA (mümkünse), örnek cümle + çeviri, kelime türü, seviye, durum, tekrar tarihi.
- Düzensiz fiiller: V1/V2/V3, anlam, örnek cümle.
- Çalışma modları: flashcards, çoktan seçmeli, EN→TR, TR→EN, boşluk doldurma, yazılı cevap, karışık tekrar, düzensiz fiil testi.
- A1/A2 okuma metinleri; kelime seçip anlam görme, listeye/tekrara ekleme.
- Mevcut `flashcards` ve SRS ilerlemesini koruma.
- Özgün/telifsiz başlangıç içerikleri: en az 60 kelime, 30 düzensiz fiil, 3 okuma metni.

### Şema (v11)

```sql
flashcard_details (
  flashcard_id INTEGER PRIMARY KEY REFERENCES flashcards(id) ON DELETE CASCADE,
  word_type TEXT NULL,
  ipa TEXT NULL,
  pronunciation TEXT NULL,
  example_en TEXT NULL,
  example_tr TEXT NULL,
  notes TEXT NULL
);

irregular_verbs (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  base TEXT NOT NULL UNIQUE,
  past TEXT NOT NULL,
  participle TEXT NOT NULL,
  meaning_tr TEXT NOT NULL,
  example_en TEXT NULL,
  example_tr TEXT NULL
);

reading_texts (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  stable_key TEXT NOT NULL UNIQUE,
  level TEXT NOT NULL,
  title TEXT NOT NULL,
  body TEXT NOT NULL,
  sort_order INTEGER NOT NULL DEFAULT 0
);

reading_questions (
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
```

Okuma kelimesi → flashcard ekleme akışı mevcut `flashcards` tablosuna yazar; ayrı kelime tablosu açılmaz.

### Teknik yaklaşım

- `English` modülünü sekmeli ekrana dönüştür: Kelimeler / Düzensiz Fiiller / Okuma / Tekrar.
- Çalışma modları aynı SRS kalite değerlerini kullanır; ikinci algoritma yazılmaz.
- Okuma kelimesi seçimi: basit kelime tokenizasyonu; noktalama temizliği; bilinmeyen kelime için “sözlükte yok” mesajı.
- Seed idempotent; `stable_key` ile tekrar ekleme engellenir.

### Dosyalar

- `Data/DatabaseSchema.cs` (v11)
- Yeni `Services/EnglishSeedService.cs` veya `EducationContentSeedService` genişletmesi
- Yeni `Services/VocabularyService.cs`
- Yeni `ViewModels/EnglishHubViewModel.cs`
- Yeni `Views/EnglishHubView.xaml`
- `MainViewModel` (english anahtarını yeni ViewModel'e bağla)
- Testler: `EnglishTests.cs`, `SeedUpdateTests.cs`

### Testler

- Seed idempotency (iki kez çalıştırınca çoğalmaz).
- Kelime detayı CRUD.
- Düzensiz fiil testi doğru cevap/yanlış cevap.
- Çalışma modlarında SRS tarih güncellemesi.
- Okuma metni → kelime ekleme.
- v10 → v11 migration ve mevcut flashcard verisinin korunması.

### Kabul kriterleri

- A1 kelime kartı açılıp detayları görülebiliyor.
- Düzensiz fiiller V1/V2/V3 ile listeleniyor ve test edilebiliyor.
- En az 3 okuma metni açılıyor; kelime seçilip listeye eklenebiliyor.
- Mevcut İngilizce ilerlemesi korunuyor.

**Risk:** Orta (içerik/telif). **Boyut:** L. **Şema:** v11.

---

## 6. Faz 4 — Etkileşimli yazılım laboratuvarı

**Durum:** ✅ Uygulandı (v12 şema, 7 veri yapısı + 7 algoritma, adım adım görsel ilerleme, `SoftwareLearningView`; commit/push yok).

**Hedef:** C# öğrenimini düz adım listesinden çıkarıp adım adım görselleştirilen algoritma/veri yapısı laboratuvarına dönüştürmek.

### Kapsam

- Veri yapıları: Array, List, Linked List, Stack, Queue, Hash Table, BST.
- Algoritmalar: Linear Search, Binary Search, Bubble Sort, Selection Sort, Insertion Sort, Merge Sort, Quick Sort.
- Her modül: Türkçe anlatım, gerçek hayat benzetmesi, adım listesi, görsel, ileri/geri, duraklat, sıfırla, işlem açıklaması, C# örneği, küçük soru, test.
- Mevcut `Yazılım Öğrenimi` ekranına “Laboratuvar” sekmesi; ayrı navigasyon yok.
- C# örnekleri statik ve doğrulanmış; uygulama içinde kod çalıştırma yok.

### Şema (v12)

```sql
lab_progress (
  module_key TEXT PRIMARY KEY,
  current_step INTEGER NOT NULL DEFAULT 0,
  completed INTEGER NOT NULL DEFAULT 0,
  updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

lab_attempts (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  module_key TEXT NOT NULL,
  is_correct INTEGER NOT NULL,
  attempted_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

### Teknik yaklaşım

- `AlgorithmStep` modeli: `Index`, `Description`, `Highlights`, `ArraySnapshot`, `Action`.
- `AlgorithmStepGenerator` saf fonksiyonlar; UI'dan bağımsız test edilir.
- Animasyon: `ItemsControl` + `Canvas`, `DispatcherTimer`; kullanıcı hızı/duraklatma kontrolü.
- Kod örnekleri `CodeBlock` benzeri mevcut stil ile gösterilir; kopyalama mevcut `CopyCode` davranışıyla.
- Testler algoritmanın sonuç dizisini ve adım sayısını doğrular; UI testi yalnızca yükleme/geçiş.

### Dosyalar

- `Data/DatabaseSchema.cs` (v12)
- Yeni `Services/AlgorithmLabCatalog.cs`
- Yeni `Services/AlgorithmStepGenerator.cs`
- Yeni `ViewModels/SoftwareLabViewModel.cs`
- Yeni `Views/SoftwareLearningView.xaml` (coding modülü için)
- `MainViewModel` (coding anahtarı)
- Testler: `AlgorithmLabTests.cs`

### Testler

- Bubble/Selection/Insertion/Merge/Quick Sort sonuçları.
- Linear/Binary Search bulunan/bulunmayan durumlar.
- Stack/Queue/BST temel işlemleri.
- Adım geri/ileri sınırları.
- Lab ilerlemesi ve tekrar.
- v11 → v12 migration.

### Kabul kriterleri

- En az 7 algoritma ve 7 veri yapısı modülü açılıyor.
- Her modülde adım adım animasyon, ileri/geri/duraklat/sıfırla çalışıyor.
- C# örneği ve açıklama görünüyor.
- Laboratuvar tamamlaması mevcut coding ilerlemesini çift kayıtla bozmuyor.

**Risk:** Orta. **Boyut:** L. **Şema:** v12.

---

## 7. Faz 5 — PDF çalışma alanı

**Durum:** ✅ Uygulandı. Spike sonucu: TFM `net10.0-windows10.0.19041.0` ile **Windows.Data.Pdf** seçildi (WebView2 reddedildi, ek paket yok). v13 şema (`pdf_reading_state`, `pdf_bookmarks`, `pdf_annotations`), render + LRU önbellek, işaretleme araçları, yer imi, yanlış defterine aktarım ve 10 yeni test; **308/308** test yeşil, Release build 0 uyarı/0 hata. Commit/push yok.

**Hedef:** Kütüphanedeki PDF'i uygulama içinde açıp not alınabilen, yer imi eklenebilen ve yanlış defterine soru aktarılabilen çalışma yüzeyi.

### Kapsam

- PDF açma, sayfa ileri/geri, sayfa numarası, zoom in/out, son kalınan sayfa.
- Kalem, fosforlu kalem, silgi, geri al, yeniden yap.
- Sayfa üzerine metin notu.
- Sayfa favorisi/yer imi.
- Seçili sayfa/alanı PNG olarak yanlış defterine gönderme.
- PDF taşınmış/silinmişse anlaşılır hata.
- PDF dosyasını DB'ye gömme; yalnızca yol/metadata.

### Şema (v13)

```sql
pdf_reading_state (
  library_item_id INTEGER PRIMARY KEY REFERENCES library_items(id) ON DELETE CASCADE,
  last_page INTEGER NOT NULL DEFAULT 1,
  zoom REAL NOT NULL DEFAULT 1.0,
  updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

pdf_bookmarks (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  library_item_id INTEGER NOT NULL REFERENCES library_items(id) ON DELETE CASCADE,
  page INTEGER NOT NULL,
  label TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

pdf_annotations (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  library_item_id INTEGER NOT NULL REFERENCES library_items(id) ON DELETE CASCADE,
  page INTEGER NOT NULL,
  kind TEXT NOT NULL,                -- ink / highlight / text
  color TEXT NULL,
  geometry TEXT NOT NULL,            -- normalize edilmiş JSON
  text TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

### Teknik spike (faz başında)

İki aday:

1. **Windows.Data.Pdf** — ek NuGet yok; sayfayı bitmap'e render edip WPF `Image` üzerine annotation overlay çizmek kolay. TFM'in `net10.0-windows10.0.22621.0` seviyesine çıkarılması gerekebilir.
2. **WebView2** — PDF görüntüleme hazır; ancak native child window nedeniyle annotation overlay zor, ek paket ve runtime bağımlılığı var.

**Karar kriteri:** Annotation overlay ve offline çalışma öncelikliyse Windows.Data.Pdf. TFM değişikliği CI'da sorun çıkarırsa WebView2'ye geçilmez; önce TFM/ref paketi alternatifi doğrulanır. Spike ayrı commit; başarısızsa Faz 5 ertelenir, diğer fazlar etkilenmez.

### Teknik yaklaşım

- `PdfDocumentService`: dosya açma, sayfa sayısı, render, bitmap önbelleği (LRU, sınırlı).
- `PdfAnnotationService`: normalize koordinat, ekle/güncelle/sil, undo/redo yığını.
- Render ve bitmap üretimi arka planda; UI thread'de yalnızca sonuç gösterimi.
- Annotation JSON'u küçük tut; büyük veri BLOB'u yok.
- “Soru defterine gönder”: render edilen sayfa/alan → `attachments/questions/...png` → `question_errors` + `question_error_details` kaydı.

### Dosyalar

- `Data/DatabaseSchema.cs` (v13)
- Yeni `Services/PdfDocumentService.cs`, `PdfAnnotationService.cs`
- Yeni `ViewModels/PdfWorkspaceViewModel.cs`
- Yeni `Views/PdfWorkspaceView.xaml`
- `Views/ModuleView.xaml` / library modülü entegrasyonu
- `StudyOS.App.csproj` (yalnızca TFM spike sonucu)
- Testler: `PdfWorkspaceTests.cs`, `PdfAnnotationTests.cs`

### Testler

- PDF metadata ve sayfa sayısı.
- Son sayfa/zoom kalıcılığı.
- Annotation CRUD + undo/redo.
- Eksik/bozuk PDF.
- Sayfa → yanlış defteri aktarımı.
- v12 → v13 migration.

### Kabul kriterleri

- PDF uygulama içinde açılıyor; sayfa/zoom/yer imi çalışıyor.
- Kalem/highlight/silgi/metin notu eklenip kalıcı saklanıyor.
- Uygulama yeniden açıldığında son sayfa ve notlar korunuyor.
- Dosya yoksa çökme yok, anlaşılır hata var.
- Seçilen sayfa yanlış defterine görsel olarak aktarılabiliyor.

**Risk:** Yüksek (render/TFM/annotation). **Boyut:** XL. **Şema:** v13.

---

## 8. Faz 6 — Odak, alışkanlık ve hatırlatma

**Durum:** ✅ Uygulandı (yerel çalışma ağacı; commit/push yok). v14 şema (`habits`, `habit_completions`, `reminders`), `HabitService` + `HabitProgressPolicy` (esnek seri: bugün eksik seriyi bozmaz, kaçan geçmiş gün seriyi durdurur, geçmiş asla sıfırlanmaz), `ReminderService` + `ReminderSchedulePolicy` (5 tekrar türü, 1 dk–24 saat erteleme, 'once' tetiklenince pasif), `FocusRoomService` (seviye yalnızca gerçek `study_sessions` dakikasından; 1–5), Odak sayfası 3 sekme (yeni ana menü yok). Planner çift kayıt engeli `ON CONFLICT DO NOTHING` ile. Testler: `HabitTests` (12), `ReminderTests` (7), `FocusRoomTests` (4), v14 migration; **342/342** yeşil, Release build 0 uyarı/0 hata. Kalan boşluk: isteğe bağlı tray balonu/toast, aylık takvim görünümü, ortam sesi.

**Hedef: Çalışma oturumunu keyifli ve sürdürülebilir hâle getirmek; gerçek veriye dayalı görsel ilerleme, esnek rutinler ve dikkat dağıtmayan hatırlatmalar.

### Kapsam

**Odak odası**

- Oturumda ders ve kalan süre; mevcut Pomodoro akışı korunur.
- Oda seviyesi/dekorasyon gerçek `study_sessions` + `study_tasks` + `topic_progress` verisinden türetilir.
- Vektörel XAML dekor; varsayılan kapalı, isteğe bağlı ortam sesi.
- Sadece uygulama açık diye ödül yok.

**Alışkanlıklar**

- Günlük/haftalık, belirli günler, başlangıç/bitiş, hatırlatma saati.
- Tamamlandı işaretleme, haftalık/aylık görünüm, tamamlanma oranı, en uzun seri, geçmiş.
- Esnek seri: bir gün kaçırınca tüm geçmiş sıfırlanmaz.
- Planner ile entegrasyon: aynı iş için çift kayıt yok; bağlı görev varsa aynı transaction'da güncelle.

**Hatırlatıcılar**

- Tek seferlik/günlük/hafta içi/belirli günler/haftalık.
- Erteleme, tamamlandı, öncelik, açıklama.
- İlk sürüm: uygulama içi hatırlatma merkezi + isteğe bağlı tepsi balonu.
- Otomatik başlangıç varsayılan kapalı; overlay yok.
- Yeni toast paketi ancak ayrı karar.

### Şema (v14)

```sql
habits (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  title TEXT NOT NULL,
  description TEXT NULL,
  schedule_kind TEXT NOT NULL,        -- daily / weekly / specific_days
  days_of_week TEXT NULL,             -- "1,3,5"
  start_date TEXT NULL,
  end_date TEXT NULL,
  reminder_time TEXT NULL,
  is_active INTEGER NOT NULL DEFAULT 1,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

habit_completions (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  habit_id INTEGER NOT NULL REFERENCES habits(id) ON DELETE CASCADE,
  completed_on TEXT NOT NULL,
  study_task_id INTEGER NULL REFERENCES study_tasks(id) ON DELETE SET NULL,
  note TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  UNIQUE(habit_id, completed_on)
);

reminders (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  title TEXT NOT NULL,
  description TEXT NULL,
  schedule_kind TEXT NOT NULL,        -- once / daily / weekdays / weekly / specific_days
  days_of_week TEXT NULL,
  remind_at TEXT NOT NULL,            -- HH:mm
  start_date TEXT NULL,
  end_date TEXT NULL,
  priority TEXT NOT NULL DEFAULT 'normal',
  is_active INTEGER NOT NULL DEFAULT 1,
  last_triggered_at TEXT NULL,
  snoozed_until TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

### Dosyalar

- `Data/DatabaseSchema.cs` (v14)
- Yeni `Services/HabitService.cs`, `ReminderService.cs`, `FocusRoomService.cs`
- Yeni `ViewModels/HabitsViewModel.cs`, `RemindersViewModel.cs`
- `ViewModels/FocusViewModel.cs`, `Views/FocusView.xaml`
- `ViewModels/PlannerViewModel.cs`, `Views/PlannerView.xaml` (sekmeler)
- `App.xaml.cs` / `MainWindow.xaml.cs` (yaşam döngüsü)
- Testler: `HabitTests.cs`, `ReminderTests.cs`, `FocusRoomTests.cs`

### Testler

- Tekrar günleri ve tamamlanma oranı.
- Esnek seri hesabı (kaçırılan gün → sıfırlama yok).
- Planner bağlı görev senkronizasyonu ve çift kayıt engeli.
- Hatırlatma zamanı, erteleme, kapalıyken tetiklenmeme.
- Oda seviyesinin gerçek veriden türetilmesi.
- v13 → v14 migration.

### Kabul kriterleri

- Odak oturumunda ders ve kalan süre görünüyor; oda seviyesi gerçek veriyle artıyor.
- Alışkanlıklar haftalık/aylık görünümde işaretlenebiliyor; seri cezalandırmıyor.
- Hatırlatma oluşturuluyor, erteleniyor, kapatılıyor; otomatik başlangıç yok.
- Planner'da aynı alışkanlık için iki kayıt oluşmuyor.

**Risk:** Orta. **Boyut:** L. **Şema:** v14.

---

## 9. Faz 7 — Akademik koç, YKS ve materyal

**Durum:** ✅ Uygulandı (yerel çalışma ağacı; commit/push yok). v15 şema (`exam_targets`, `weekly_goals`), `AcademicCoachService` (deterministik kural sırası: vadesi geçmiş tekrar → düşen net → eksik kırılım → zayıf alan → plansız hafta; yetersiz veri açıkça, o durumda öneri yok), `ExamAnalyticsService` (hedef CRUD + geri sayım, deneme + ders kırılımı, net trendi, ders bazında trend, haftalık hedefler + gerçek ilerleme), `MaterialStudyService` (TXT/MD/metinden kural tabanlı özet/kart/mini test/tekrar sorusu; tüm çıktılar "AI önerisi" etiketli; PDF metin çıkarma kapsam dışı). Gelişim Analizi 4 sekme (yeni ana menü yok) + Dashboard koç özet kartı (yalnızca yeterli veride görünür). `exam_subject_results` kullanıma açıldı. Testler: `AcademicCoachTests` (5), `ExamAnalyticsTests` (6), `MaterialStudyTests` (6), v15 migration; **360/360** yeşil, Release build 0 uyarı/0 hata. Puan/sıralama tahmini üretilmez.

**Hedef:** Tüm öğrenme verisini birleştirip “şimdi ne çalışmalıyım?” sorusuna gerçek veriyle cevap veren koç; YKS hedefleri ve materyalden çalışma içeriği.

### Kapsam

**Akademik koç**

- Bölümler: Bugünkü durum, güçlü alanlar, geliştirilmesi gereken alanlar, yaklaşan tekrarlar, son deneme değerlendirmesi, haftalık çalışma değerlendirmesi, önerilen sonraki adım.
- Veri kaynakları: `exam_results`, `exam_subject_results`, `question_errors`, `learning_review_items`, `topic_progress`, `study_tasks`, `study_sessions`, `flashcards`.
- Deterministik kurallar; “yetersiz veri” açıkça gösterilir; tahminler tahmin olarak etiketlenir.
- Yeni navigasyon yok: Gelişim Analizi içinde “Koç” sekmesi + Dashboard özet kartı.

**YKS**

- TYT/AYT hedefleri, hedef bölüm/üniversite (genişletilebilir model).
- Sınava kalan süre, ders bazında konu ilerlemesi, deneme ders kırılımı, net trendi, zayıf konular, haftalık hedefler.
- `exam_subject_results` tablosunu kullanıma aç.
- Puan/sıralama tahmini yok; gerçek ÖSYM verisi yoksa sayı üretilmez.

**Materyalden öğrenme**

- TXT/MD ve yapıştırılan metin → özet, kavram listesi, bilgi kartı, mini test, tekrar sorusu.
- PDF metin çıkarımı ayrı karar (lisanslı kütüphane) — ilk sürümde yok.
- AI üretimi mevcut kural tabanlı `AiTutor` üzerinden; çıktı “AI önerisi” etiketli, doğrulanmış kaynak değil.
- Kaynak metin ile AI açıklaması ayrı gösterilir.

### Şema (v15)

```sql
exam_targets (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  exam_type TEXT NOT NULL,             -- tyt / ayt
  exam_year INTEGER NULL,
  target_net REAL NULL,
  target_department TEXT NULL,
  target_university TEXT NULL,
  notes TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

weekly_goals (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  week_start TEXT NOT NULL,
  title TEXT NOT NULL,
  target_minutes INTEGER NULL,
  target_count INTEGER NULL,
  notes TEXT NULL,
  created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);
```

### Dosyalar

- `Data/DatabaseSchema.cs` (v15)
- Yeni `Services/AcademicCoachService.cs`, `ExamAnalyticsService.cs`, `MaterialStudyService.cs`
- Yeni `ViewModels/AcademicCoachViewModel.cs`
- `ViewModels/AnalyticsViewModel.cs`, `Views/AnalyticsView.xaml` (Koç/YKS sekmeleri)
- `ViewModels/DashboardViewModel.cs`, `Views/DashboardView.xaml` (özet)
- `Services/ModuleCatalog.cs` (exams ders kırılımı)
- Testler: `AcademicCoachTests.cs`, `ExamAnalyticsTests.cs`, `MaterialStudyTests.cs`

### Testler

- Koç kural çıktıları (düşen net, biriken tekrar, uzun süre çalışılmayan konu, aşırı dolu plan).
- Yetersiz veri senaryosu.
- Net hesabı ve ders kırılımı.
- Trend grafiği verisi.
- Materyal → kart/test üretimi ve kaynak/AI ayrımı.
- v14 → v15 migration.

### Kabul kriterleri

- Koç ekranı gerçek verilerle 7 bölümü doldurabiliyor; veri yoksa bunu söylüyor.
- YKS hedefleri ve geri sayım görünüyor; ders kırılımı kaydediliyor.
- Net trendi ve zayıf konular gerçek veriden geliyor.
- TXT/MD metinden özet/kart/mini test üretilebiliyor; AI etiketi var.
- Hiçbir yerde uydurma puan/sıralama yok.

**Risk:** Orta. **Boyut:** XL. **Şema:** v15.

---

## 10. Migration planı

| Sürüm | Faz | İçerik | Mevcut veriye etki |
|---|---|---|---|
| v10 | Faz 2 | `question_error_details`, `question_error_reviews` + indeksler | Yok; yalnızca ek tablo |
| v11 | Faz 3 | `flashcard_details`, `irregular_verbs`, `reading_texts`, `reading_questions` | Yok |
| v12 | Faz 4 | `lab_progress`, `lab_attempts` | Yok |
| v13 | Faz 5 | `pdf_reading_state`, `pdf_bookmarks`, `pdf_annotations` | Yok |
| v14 | Faz 6 | `habits`, `habit_completions`, `reminders` | Yok |
| v15 | Faz 7 | `exam_targets`, `weekly_goals` | Yok |

Her sürüm için zorunlu testler:

1. Boş DB → güncel sürüm.
2. v9 (veya bir önceki sürüm) → güncel sürüm; mevcut satırlar korunur.
3. Aynı migration iki kez çalıştırılabilir (idempotent).
4. Foreign key ve indeksler doğru.
5. Rollback/hata enjeksiyonu mevcut `MigrationTests` deseniyle.

**Not:** `DatabaseSchema` içindeki eski sürüm betikleri değiştirilmez; yalnızca yeni `VersionN` sabiti ve betiği eklenir.

---

## 11. Ortak teknik iş akışları

### 11.1. Dosya depolama servisi (Faz 2)

- `AttachmentStorageService`: kaydet, doğrula, sil, var mı, göreli yol üret.
- İçerik imzası kontrolü: PNG `89 50 4E 47`, JPEG `FF D8 FF`.
- Maksimum boyut (ör. 10 MB) ve uzantı beyaz listesi.
- Testlerde geçici klasör; üretim `%LOCALAPPDATA%`.

### 11.2. Yedekleme genişletmesi (Faz 2)

- DB yedeği + `attachments` + `manifest.json` → ZIP.
- Geri yükleme: DB doğrula → ekleri geri yükle → eksikleri raporla.
- Mevcut DB-only yedeklerle geriye dönük uyumluluk.

### 11.3. Bildirim servisi (Faz 6)

- Uygulama içi kuyruk + `DispatcherTimer`.
- İsteğe bağlı tepsi balonu; varsayılan kapalı.
- Otomatik başlangıç yok; kullanıcı açıkça açmalı.
- Yeni paket gerektiren toast altyapısı ayrı karar.

### 11.4. Grafikler

- WPF `ItemsControl` + `Border`/`Rectangle` bar, `Polyline` trend.
- Ortak `ChartCard` bileşeni; her ekranda farklı çizim yok.
- Erişilebilirlik: metin özeti + `AutomationProperties.Name`.

### 11.5. İçerik seed'i

- Tüm yeni içerikler `stable_key` ile idempotent.
- Kullanıcı verisi seed tarafından ezilmez.
- Seed güncellemeleri test edilir (`SeedUpdateTests` deseni).

---

## 12. Test ve doğrulama stratejisi

Her faz sonunda sırayla:

```powershell
dotnet build StudyOS.sln --no-restore --configuration Release
dotnet test StudyOS.sln --no-build --no-restore --configuration Release
```

Gerekliyse (yeni paket/TFM değişikliği):

```powershell
dotnet restore StudyOS.sln
dotnet clean StudyOS.sln --configuration Release
dotnet build StudyOS.sln --no-restore --configuration Release
dotnet test StudyOS.sln --no-build --no-restore --configuration Release
```

UI doğrulaması:

- İzole DB: `$env:STUDYOS_DATABASE_PATH = "$env:TEMP\opencode\studyos_ui_<faz>\ui.db"`
- En az 1366×768 ve 1920×1080; mümkünse 1000 DIP daraltılmış.
- Her yeni ekran: başlık, boş durum, yükleniyor, hata, taşma, klavye odağı.
- Üretim DB'sine dokunulmaz.

Test katmanları:

- **Unit:** saf politikalar, algoritma adımları, SRS eşlemesi, tarih hesapları.
- **Service/repository:** SQLite geçici DB, transaction, migration.
- **ViewModel:** komutlar, durum geçişleri, hata mesajları.
- **XAML/UI:** kaynak yükleme, `AutomationId`, temel akış.
- **Migration:** v9 → güncel, veri koruma.
- **Regresyon:** mevcut 249 testin tamamı korunur.

---

## 13. Faz kapıları (Definition of Done)

Bir faz “tamamlandı” sayılmaz, aşağıdakilerin tamamı sağlanmadan:

1. Kapsamdaki özellikler gerçekten çalışıyor (sadece UI mock değil).
2. Release build 0 uyarı / 0 hata.
3. Tüm testler geçiyor; yeni testler eklenmiş.
4. Migration testi ve veri koruma testi geçiyor.
5. İzole UI kontrolünde taşma/çökme yok.
6. `CHANGELOG.md` gerçek değişikliklerle güncellendi.
7. `README.md` test sayısı ve özellik durumu gerçekle eşitlendi.
8. `PRODUCT_GAP_ANALYSIS.md` ilgili maddeleri güncellendi.
9. Üretim DB'sine dokunulmadı.
10. Kullanıcıdan commit/push talimatı alınmadan commit/push yapılmadı.

---

## 14. Önerilen uygulama sırası ve teslim dilimleri

| Dilim | Fazlar | Çıktı | Neden bu sıra |
|---|---|---|---|
| 1 | Faz 1 | Adım adım öğrenme + durum + koç veri temeli | En yüksek pedagojik değer; şema riski yok |
| 2 | Faz 2 | Görselli yanlış defteri + dosya/backup altyapısı | Kullanıcının en çok istediği özellik; dosya altyapısı sonraki fazlara temel |
| 3 | Faz 3 | İngilizce çok modlu öğrenme | Mevcut flashcards/SRS üzerine güvenli genişleme |
| 4 | Faz 4 | Algoritma laboratuvarı | Bağımsız, test edilebilir; veri riski düşük |
| 5 | Faz 5 | PDF çalışma alanı | Teknik spike gerektirir; diğer fazlardan sonra |
| 6 | Faz 6 | Odak odası + alışkanlık + hatırlatma | Mevcut Pomodoro/Achievements üzerine oturur |
| 7 | Faz 7 | Koç + YKS + materyal | Tüm veri kaynakları olgunlaştıktan sonra anlamlı |

Her dilim sonunda kullanıcıya kısa rapor: tamamlananlar, kısmi kalanlar, değişen dosyalar, migration, test sayısı, build sonucu, bilinen riskler ve sonraki adım.

---

## 15. Geri alma / güvenlik planı

- Migration öncesi otomatik yedek (mevcut `BackupService` davranışı).
- Yeni tablolar kullanılmadığında eski sürüm uygulama verisini okumaya devam eder; yeni sürüm geri alınırsa yalnızca yeni tablolar görmezden gelinir.
- Dosya ekleri DB'den bağımsız; yedek/geri yükleme manifesti olmadan silme yapılmaz.
- PDF/TFM değişikliği ayrı commit; sorun çıkarsa geri alınabilir.
- Bildirim/otomatik başlangıç varsayılan kapalı; kullanıcı kontrolünde.
- Her fazda çalışan sistem korunur; “önce yıkıp yeniden yazma” yasak.

---

## 16. Açık kararlar (uygulama öncesi netleşecek)

1. **PDF render:** Windows.Data.Pdf mi, WebView2 mi? (Faz 5 spike)
2. **PDF kitapçık:** FlowDocument + Microsoft Print to PDF mi, lisansı uygun bir PDF yazıcı kütüphanesi mi? (Faz 2 sonu)
3. **Bildirim:** Uygulama içi + tepsi balonu yeterli mi, yoksa paketli toast mı? (Faz 6)
4. **PDF metin çıkarma:** gerekli mi; hangi lisanslı kütüphane? (Faz 7)
5. **İçerik hacmi:** İngilizce/lab içeriklerinin başlangıç seti ve bakımı.
6. **TM'ler:** Yeni ekranlarda Türkçe/İngilizce karma metin politikası (mevcut Türkçe ağırlıklı düzen korunacak).

Bu kararlar, ilgili fazın başında kısa bir teknik not ve gerekirse kullanıcı onayı ile netleştirilir; önceden varsayım yapılmaz.
