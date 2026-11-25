# Study OS – mimari ve geliştirme yol haritası

> **Güncel durum (2026-11-25):** kod şeması **v9**, üretim DB hâlâ **v5** (salt-okunur), uygulama sürümü `0.7.0`. Aşağıdaki aşama kayıtları tarihsel ilerlemeyi anlatır; “tamamlandı” ifadeleri kendi tarihine aittir. Migration/restore güvenliği, SRS/seed tutarlılığı ve gerçek Dashboard/UI akışlarını içeren kod turu `8a28e40` ile `origin/main`'e push edildi. Bu turda v9 haftalık planlama, saat/öncelik, süre karşılaştırması ve onaylı yeniden planlama eklendi; commit/push yapılmadı. Temiz build 0 uyarı/0 hata, `dotnet test --no-restore -c Release` **172/172** geçti. Ayrıntılar `DEVELOPMENT_PLAN.md` ve `CHANGELOG.md` içinde.

## Ürün hedefi

TYT + AYT + okul dersleri + İngilizce + yazılım öğrenimini tek masaüstü uygulamasında birleştirmek. Sistem öğrencinin yalnızca çalışma süresini değil, konu hâkimiyetini ve tekrar ihtiyacını da takip etmeli.

## Tasarım ilkeleri

- Koyu ve premium görünüm; sade, dikkat dağıtmayan ekranlar.
- Kaynağa göre değil konuya göre öğrenme: her konu kendi anlatımı, örnekleri, alıştırması ve mini testiyle açılır.
- Türkçe öğrenme deneyimi; yabancı dilde örnek ve teknik terimler Türkçe açıklamayla verilir.
- Boş ekran bırakmamak; veri yokken açıklayıcı durum mesajı gösterilir.
- Arka plan `#0D0F12`, yüzey `#171B21`, yükseltilmiş yüzey `#1C222A`, ana metin `#F2F4F7`, ikincil metin `#A1A8B3`.
- Renk yalnızca durum ve öncelik için kullanılmalı; neon ve gereksiz animasyon yok.
- Klavye ve fare ile rahat kullanım; okunabilir tipografi ve yeterli tıklama alanı.
- İnternet kesildiğinde ders verileri, plan, notlar, yanlış defteri ve analizler kullanılabilir kalmalı.

## Ana navigasyon

1. Genel Bakış
2. Çalışma Planım
3. Dersler ve Konular
4. Soru Merkezi
5. Yanlış Defterim
6. Denemeler
7. Gelişim Analizi
8. AI Öğretmen
9. İngilizce
10. Yazılım Öğrenimi
11. Kütüphanem
12. Ayarlar
13. İçerik Merkezi (Aşama 11)
14. Kaynak Kataloğu (Aşama 11)

## Modül tasarımı

### 1. Genel Bakış

- Bugünkü görevler ve tamamlanma oranı.
- Günlük/haftalık çalışma hedefi.
- Sıradaki çalışma önerisi.
- Son deneme özeti.
- Zayıf konu uyarıları.
- Tekrarı gelen sorular.

### 2. Çalışma Planım (✅ v9’da uygulandı)

- Haftalık gün gruplama; boş hafta ve yükleme hatası durumları; görev seçimi mevcut düzenleme akışına bağlı.
- Okul saatleri ve kişisel uygunluk blokları öneri çakışmalarında okunur; otomatik tarih/saat yazımı yapılmaz.
- Görev tarihi, isteğe bağlı `HH:mm` saati (“Saat belirtilmedi”), `low/normal/high` önceliği, ders ve konu bağlantısı.
- Ertelenen görev bugün listesinde gizlenir, Planlayıcı durumundan `planned`/`done` yapılabilir.
- Planlanan süre / gerçekleşen süre farkı: yalnızca tamamlanmış bağlı oturumlar gerçekleşen dakikaya girer; aktif oturumlar ayrı, bağlantısız oturumlar genel çalışma süresidir.
- “Öneri hazırla” salt okunur önizleme; aynı günde yer yoksa haftanın diğer günleri denenir. Yalnızca seçilen/onaylanan öneriler tek transaction'da yazılır; onaylanan ertelenmiş görev `planned` olur, ret ve hata yazım/durum değişikliği bırakmaz. Hafta dışı taşıma önerisi açık karar (`DEVELOPMENT_PLAN.md` §0.2).

### 3. Dersler ve Konular

Beş ana öğrenme alanı:

- TYT: Türkçe, Matematik, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya, Felsefe, Din Kültürü.
- AYT: seçilen puan türüne göre Matematik, Geometri, Fizik, Kimya, Biyoloji, Edebiyat, Tarih, Coğrafya ve diğer alanlar.
- Okul: 12. sınıf dersleri ve yazılı hazırlığı.
- İngilizce: kelime, dil bilgisi, okuma, dinleme ve yazma.
- Yazılım: aynı anda tek ana dil; başlangıçta C# temelleri, sonra proje odaklı ilerleme.

Her konu için: öğrenme durumu, ustalık yüzdesi, son çalışma tarihi, doğru/yanlış sayısı, tekrar tarihi ve kaynak bağlantıları tutulur. Ön koşul grafiği eklenmedi; otomatik ilişki kurulmaz (bkz. `DEVELOPMENT_PLAN.md` §0.2).

### 4. Soru Merkezi

- Konu ve zorluk seviyesine göre test oluşturma.
- Süreli / süresiz çözüm.
- Doğru, yanlış ve boş kaydı.
- Çözüm açıklaması ve kaynak bağlantısı.
- Tekrar testi oluşturma.

### 5. Yanlış Defterim

- Fotoğraf, metin veya PDF sayfa bağlantısı ekleme.
- Ders/konu ve hata nedeni seçme.
- Kendi çözüm notunu ekleme.
- Tekrar aralığı: ilk tekrar 1 gün; doğru yanıtlarla 3, 7, 14 ve 30 güne açılabilen basit algoritma.
- Aynı soruyu tekrar çözme ve ustalık işaretleme.

### 6. Denemeler

- TYT, AYT, okul yazılısı ve kişisel deneme türleri.
- Ders bazında doğru/yanlış/boş/net.
- Tarihe göre net grafiği.
- Deneme sonrası yanlışları konuya bağlama.
- Deneme karşılaştırma.

### 7. Gelişim Analizi

- Çalışma süresi tek başına başarı kabul edilmez.
- Konu ustalığı, soru doğruluğu, tekrar başarısı ve deneme trendi ayrı gösterilir.
- Az veri varken kesin öneri verilmez; yeterli veri oluşana kadar “veri toplanıyor” uyarısı gösterilir.

### 8. AI Öğretmen – hibrit

**Çevrimdışı çekirdek:** Müfredat kayıtları, hazır konu açıklamaları, kural tabanlı ipuçları, tekrar önerileri ve yerel kaynak arama.

**İsteğe bağlı çevrim içi AI:** Kullanıcının seçtiği sağlayıcı; konu anlatımı, örnek üretimi, çözüm adımlarını açıklama ve çalışma önerileri. API anahtarı düz metin olarak veritabanına yazılmaz; Windows DPAPI veya Windows Credential Manager benzeri güvenli saklama tercih edilir.

AI cevapları kaynak/konu etiketi taşımalı; matematiksel cevaplar mümkün olduğunda ara adımlarla doğrulanmalı. AI, öğretmen veya resmî cevap anahtarı yerine kesin otorite gibi sunulmamalı.

### 9. İngilizce

- A1'den başlayarak seviye takibi.
- Kelime kartları ve aralıklı tekrar.
- Dil bilgisi konuları.
- Kısa okuma parçaları ve anlama soruları.
- Telaffuz/dinleme bağlantıları (ses paketleri yerel eklenebilir).

### 10. Yazılım Öğrenimi

- Tek seferde tek ana dil.
- Konu → örnek → alıştırma → mini proje akışı.
- Kod notları ve proje bağlantıları.
- Öğrenme hedefleri ve hata günlüğü.
- Başlangıç rotası: C# temelleri.

### 11. Kütüphane

- PDF, resim, video ve web bağlantısı.
- Ders/konu etiketleri.
- Favoriler ve son açılanlar.
- Dosyalar kullanıcı klasörlerinde tutulur; veritabanı yalnızca yol ve metadata saklar.

### 12. Ayarlar

- Öğrenci profili, sınıf, hedef bölüm/puan türü.
- Okul programı ve uygun çalışma saatleri.
- Tema, yazı boyutu ve bildirimler.
- AI sağlayıcısı ve bağlantı durumu.
- Veritabanı yedekleme ve geri yükleme.

## Katmanlı mimari

Şu an tek WPF projesi + `StudyOS.Tests` projesiyle ilerlenir (Aşama 1–9'un ana akışları tamamlandı ve doğrulandı). Büyüme başladığında çözüm şu projelere ayrılır:

```text
StudyOS.sln
├── StudyOS.App              # WPF görünüm ve uygulama başlangıcı
├── StudyOS.Core             # Domain modelleri, kurallar, arayüzler
├── StudyOS.Application      # Use case'ler ve doğrulamalar
├── StudyOS.Infrastructure   # SQLite, dosya depolama, AI sağlayıcıları
└── StudyOS.Tests            # Birim ve entegrasyon testleri
```

Kurallar:

- View: yalnızca görünüm ve binding.
- ViewModel: ekran durumu ve kullanıcı komutları.
- Application: “çalışma görevi oluştur”, “yanlış soruyu tekrar planla” gibi kullanım senaryoları.
- Core: `Subject`, `Topic`, `StudyTask`, `StudySession`, `QuestionError`, `ExamResult` gibi modeller ve iş kuralları.
- Infrastructure: SQLite ve dosya erişimi, dış AI entegrasyonu.
- UI hiçbir zaman SQL çalıştırmaz ve API anahtarını doğrudan tutmaz.

## Başlangıç veri modeli

- `app_settings`
- `subjects`
- `topics`
- `study_tasks`
- `study_sessions`
- `question_errors`
- `exam_results`

Aşama 2'de eklendi: `schema_version`, `student_profile`, `school_schedule`, `study_availability` ve `subjects(name, category)` benzersiz indeksi. Beş kapsam alanı (`scope_school`, `scope_tyt`, `scope_ayt`, `scope_english`, `scope_coding`) profil tablosunda bağımsız 0/1 sütunlarıdır; `score_type` yalnızca AYT açıkken kullanılır.

Aşama 3'te v3 ile eklendi: `topic_notes`, `topic_resources`, `questions`, `question_attempts`, `exam_subject_results`, `ai_interactions`, `flashcards`, `learning_steps`, `library_items`, `app_errors` ve ilgili indeksler. Mevcut tablolara hiçbir yerde DROP/ALTER uygulanmadı.

Aşama 11'de v4 ile eklendi: `content_tracks`, `content_topics`, `lesson_exercises`, `lesson_quiz_map`, `resource_catalog`, `resource_topic_links`, `resource_favorites`, `resource_progress`, `topic_progress`, `content_topic_notes`, `review_history`. Mevcut tablolara DROP/ALTER uygulanmadı.

Aşama 12'de v5 ile eklendi: `learning_review_items`, `learning_review_events`. Mevcut tablolara DROP/DELETE/ALTER uygulanmadı; v2/v3/v4 → v5 yedekli ve transaction içinde.

v6–v8 eklemeli tablolar arşiv durumu, yanlış defteri-tekrar bağlantısı, eski kuyruk, kaynak ilerlemesi ve kullanıcı kontrollü konu eşleştirmesini ekledi. v9 ile `study_task_plan_details` ve `study_session_task_links` yan tabloları eklendi; `study_tasks` / `study_sessions` değişmedi.

Aşama 10'da derinleştirilebilecek alanlar: süreli test çözüm ekranı, soru görselleri, net grafikleri, uzak AI sağlayıcısı ve kurulum paketi. Takvim/öncelik/onaylı planlama v9'da tamamlandı; geri yükleme arayüzü önceki kod turunda tamamlandı.

## Geliştirme aşamaları

### Aşama 1 – Temel kabuk ✅ tamamlandı ve doğrulandı

- WPF uygulama başlangıcı ve tema.
- Sol menü, ana içerik alanı ve sayfa navigasyonu.
- Dashboard örnek verileri ve görev işaretleme.
- SQLite ilk şema.

**Kabul ölçütleri:** Uygulama açılır, pencere boyutlandırılır, navigasyon çalışır, görev kutusu değişir, veritabanı ilk açılışta oluşur. Gerçek SDK (`10.0.404`) ile derleme 0 uyarı/0 hata; gerçek çalıştırma ve ProgressBar bağlama düzeltmesi doğrulandı.

### Aşama 2 – İlk kurulum ve gerçek profil ✅ tamamlandı ve doğrulandı

- Ad göstermeden profil oluşturma (kullanıcı isterse ad ekler).
- Sınıf 9–12 (varsayılan 12), hedef, TYT/AYT kapsamı ve AYT puan türü.
- Okul haftalık programı ve uygun çalışma saatleri.
- Ders başlangıç verisi (idempotent tohumlama).
- Beş bağımsız alan: Okul, TYT, AYT, İngilizce, Yazılım; aynı anda seçilebilir.
- Erteleme ve yıkıcı olmayan migration akışı.

**Kabul ölçütleri:** İlk açılışta sihirbaz açılır; “Daha sonra” ana ekranda uyarı bırakır; kayıt profili ve dersleri yazar; yeniden açılışta profil geri yüklenir; mevcut v1 verisi kaybolmaz. `dotnet test` 21/21 geçti; gerçek v1→v2 migration ve tüm erteleme dalları uçtan uca doğrulandı.

### Aşama 3 – Ders ve konu motoru ✅ tamamlandı (ana akış)

- Konu CRUD, durum ve ustalık yüzdesi; v3'te `topic_notes` ve `topic_resources` tabloları.
- Ders başına idempotent konu tohumlama; kopya oluşmaz.
- **Kabul ölçütleri:** konu ekleme/düzenleme/silme gerçek SQLite üzerinde çalışır; testlerle doğrulandı. Gelişmiş arama/filtreleme ve konu detayındaki not/kaynak editörü Aşama 10'da.

### Aşama 4 – Planlama motoru ✅ tamamlandı (ana akış)

- `study_tasks` üzerinde gerçek görev CRUD; tarih, süre ve durum alanları.
- **Kabul ölçütleri:** UI'dan görev eklenip silindi, DB satırı doğrulandı. Haftalık takvim, öncelik ve kullanıcı onaylı yeniden planlama v9'da tamamlandı; öneri yazımı otomatik değildir.

### Aşama 5 – Soru, yanlış defteri ve tekrar ✅ tamamlandı (ana akış)

- `questions` + `question_attempts`; A/B/C/D doğrulaması ve deneme kayıtları.
- Yanlış defterinde hata nedeni, çözüm notu ve 1→3→7→14→30 gün aralıklı tekrar.
- **Kabul ölçütleri:** testlerle doğrulandı. Soru görseli/PDF ve süreli test çözüm ekranı Aşama 10'da.

### Aşama 6 – Denemeler ve analiz ✅ tamamlandı (ana akış)

- Deneme CRUD ve otomatik net hesabı; `exam_subject_results` tablosu hazır.
- Gelişim Analizi metrikleri ve az veri eşiği uyarısı.
- **Kabul ölçütleri:** net hesabı 60 doğru / 12 yanlış için 57 olarak test edildi; 11 ekran uçtan uca gezildi. Ders kırılımı grafiği Aşama 10'da.

### Aşama 7 – AI Öğretmen ✅ tamamlandı (çevrimdışı çekirdek)

- Yerel verileri okuyan kural tabanlı öğretmen; `ai_interactions` kaydı.
- API anahtarı, düz metin saklama veya ağ isteği yok.
- **Kabul ölçütleri:** çevrimdışı yanıt ve kayıt testlerle doğrulandı. İsteğe bağlı uzak model/güvenli anahtar yönetimi Aşama 10'da.

### Aşama 8 – İngilizce, yazılım ve kütüphane ✅ tamamlandı (ana akış)

- Kelime kartları (`flashcards`) ve aralıklı tekrar; C# rotası (`learning_steps`).
- Kütüphane yalnızca dosya yolu/metadata saklar; dosya içeriği kopyalanmaz.
- **Kabul ölçütleri:** seed idempotent, rotalar ve CRUD testlerle doğrulandı. Telaffuz/dinleme paketleri Aşama 10'da.

### Aşama 9 – Test, yedekleme ve dağıtım ✅ tamamlandı (test + yedekleme)

- xUnit testleri: 35 test ile başladı; Aşama 11'de 41'e, Aşama 12'de 50'ye çıktı. Yalnızca geçici veritabanları.
- `app_errors` hata kaydı ve kullanıcı tarafından tetiklenen `VACUUM INTO` yedeği.
- **Kabul ölçütleri:** `dotnet build` 0 uyarı/0 hata; o dönemde `dotnet test` 35/35. Aşama 11 sonrası 41/41, Aşama 12 sonrası 50/50. Kurulum paketi Aşama 10'da; geri yükleme arayüzü sonraki kod turunda tamamlandı.

### Aşama 10.5 – UI profesyonelleştirme ✅ tamamlandı ve doğrulandı

- Merkezi koyu tema; TextBox/PasswordBox/ComboBox/ListBox/CheckBox/RadioButton/ScrollBar/ProgressBar/ToolTip için okunabilir normal, hover, selected, focus ve disabled durumları.
- Standart Windows pencere çerçevesi, minimize/maximize/close, sistem menüsü, kenar sürükleme ve daraltılabilir sol menü.
- Pencere boyutu/büyütülmüş durum `app_settings` içinde saklanır; küçük ekranlarda minimum ölçü ve kaydırma düzeni uygulanır.
- **Kabul ölçütleri:** 12 bölüm gerçek uygulamada gezildi; ListBox satırı ve TextBox Türkçe yazı doğrulandı; 1366×768 ve 1920×1080 boyutları, pencere stilleri ve boş `stderr` doğrulandı. `dotnet build` 0 uyarı/0 hata; o dönemde `dotnet test` 35/35. Aşama 11 ile 14 bölüm ve 41/41, Aşama 12 ile 50/50 doğrulandı.

### Aşama 11 – Eğitim içerik sistemi ✅ tamamlandı ve doğrulandı

- v4 eklemeli şema: konu/rota/alıştırma/mini test eşlemesi, kaynak kataloğu, kaynak-konu bağlantıları, favoriler, kaynak ilerlemesi, konu ilerlemesi, kişisel not ve tekrar geçmişi.
- Idempotent seed: `stable_key` ve `UNIQUE` anahtarlarla içerik güncellenir; kullanıcı notu, favorisi ve ilerlemesi korunur.
- 15 özgün Türkçe konu: TYT Matematik 5, İngilizce A1 5, C# Başlangıç 5. Her konuda 3 mini test sorusu ve 2 alıştırma.
- Konu ekranı: giriş/özet, öğrenme hedefleri, ön koşullar, anlatım, örnekler, kurallar, yaygın hatalar, alıştırmalar, mini değerlendirme, ilgili kaynaklar, kişisel not, tamamlandı/tekrar durumları.
- Kaynak kataloğu: arama, ders/konu/sınav/dil/CEFR/tür/erişim filtreleri, favoriler ve yalnızca `http`/`https` ile güvenli tarayıcı açılışı.
- Erişim şeffaflığı: `Free`, `FreeWithAccount`, `Freemium`, `Unknown` ayrımı; doğrulanmayan kaynak “ücretsiz” etiketi almaz. Ayrıntılar `CONTENT_SOURCES.md` dosyasındadır.
- İlerleme ayrımı: kaynak açma, video izleme, mini test ve alıştırma ayrı alanlardır; bağlantıyı açmak izleme sayılmaz.
- **Kabul ölçütleri:** `dotnet build` 0 uyarı/0 hata; o dönemde `dotnet test` 41/41; v3→v4 migration ve yeniden seed kullanıcı verisini korudu; gerçek WPF çalıştırmasında yeni ekranlar gezildi ve ekran görüntüleri alındı.

### Aşama 12 – TYT Matematik öğrenme döngüsü ✅ tamamlandı (dikey dilim)

- v5 eklemeli şema: `learning_review_items`, `learning_review_events`; v2/v3/v4 verisi korunuyor, migration yedekli ve transaction içinde.
- Tek bir deterministik SRS servisi: 1→3→7→14→30 gün; yedi hata nedeni ve dört kalite değerlendirmesi; ağ isteği/rastgelelik yok.
- Mini test yanlışı aynı anda tekrar kaydı ve yanlış defteri kaydı üretir. Hata nedeni kaydedilir, nedene özel çözüm notu yazılır; tekrar yanlış çözülse bile neden korunur.
- Doğru yeniden çözüm tekrar kaydını ve yanlış defteri kaydını ustalık olarak işaretler. Açık tekrar kaydı varken `Öğrenildi` durumu engellenir.
- İçerik Merkezi'nde hata nedeni seçici, sayılı tekrar listesi tekrar kartları ve son tarih görünümü eklendi.
- Kısmen: aynı motor İngilizce kelime kartlarına ve yazılım kavramlarına henüz bağlanmadı; hata nedeni analizi TYT Matematik ile sınırlı.
- Planlandı: ön koşul grafiği, C# mini projeler, kaynak genişletmesi ve deneme konu grafikleri.
- **Kabul ölçütleri:** `dotnet build` 0 uyarı/0 hata; `dotnet test` 50/50; izole DB üzerinde gerçek WPF tıklamalarıyla yanlış cevap → hata nedeni → tekrar → doğru cevap akışı; üretim DB v5/WAL, `integrity_check=ok`, `foreign_key_check=[]`, smoke kayıtları temizlendi.

### Aşama 0 – Doğrulama ve sürüm birliği ✅ doğrulandı

- Aşama 0'da 10 depo GitHub API ile yeniden doğrulandı; GPL-3.0 / `NOASSERTION` / lisanssız kaynaklardan kod kopyalanmıyor. Tek seferlik araştırma notu 2026-11-25 doküman turunda kaldırıldı.
- Sürüm tek kaynağa bağlandı: `csproj <Version>` → assembly → `AppVersionInfo`; Ayarlar ve pencere alt bilgisi aynı değeri okur. Gerçek WPF'te `STUDY OS • v0.5.0` doğrulandı.
- Boş izole DB ile 6 adımlı ilk kurulum gerçek UI'da tamamlandı; profil + 19 ders, `onboarding_deferred=0`, `stderr` boş. Kanıt: `docs/images/15-onboarding-tamamlandi.png`.
- Üretim DB salt-okunur doğrulandı: v5/WAL, `integrity_check=ok`, `foreign_key_check=[]`, 35 tablo, kullanıcı verisi 0.
- Ayrıntılı durum ve sıralama `DEVELOPMENT_PLAN.md` içindedir.

### Aşama 1 – Ders ve konu sistemi ✅ tamamlandı (A1–A6 çekirdeği)

- `subjects` modülü ve “Derslerim” ekranı: ekle/düzenle/arşivle/geri al; sabit kategori, sıra, aktif filtresi. Fiziksel ders silme yok.
- `subject_id` / `topic_id` / `parent_topic_id` alanları gerçek DB kayıtlarından seçiliyor; serbest metin reddediliyor. Bağımlılık varsa konu kalıcı silinemiyor, arşivleme öneriliyor.
- Şema değişmedi (v5); test 55/55. Gerçek WPF akışı ve ekran görüntüleri `docs/images/16-ders-yonetimi.png`, `17-konu-secimi.png` ile doğrulandı.
- v6 `topic_prerequisites` ön koşul grafiği bu turda yapılmadı; ayrı onay bekliyor.

### Aşama 1 kapanışı – v6 veri doğruluğu (§6 A / P1-7) ✅ tamamlandı

- v6 eklemeli tablolar: `topic_archive_states`, `question_error_review_links`, `legacy_review_schedule`. v1–v5 tablolarına yıkıcı işlem yok; migration yedekli ve transaction içinde.
- Tekrar kartları gerçek soru seçeneklerini gösteriyor; tüm `due_at <= now` kayıtları tek kuyrukta. `is_mastered=1` açık hata kapandı demek; gelecek bakım tarihi `learned` kilidini açmıyor.
- Yanlış defteri metin yerine kalıcı link ile güncelleniyor; quiz/hata nedeni/SRS/yanlış defteri yazımları tek transaction. Onaylı silme, arşivli ders lookup'ı, eski durumun geri alınması ve kontrastlı ComboBox tamamlandı.
- `dotnet build` 0 uyarı/0 hata; `dotnet test` 68/68. İzole WPF smoke: `schema_version=6`, 38 tablo, `integrity_check=ok`, `foreign_key_check=[]`, `app_errors=0`, `stderr`/`stdout` boş. Kanıt: `docs/images/18-v6-baslangic.png` – `21-v6-tekrar-secenekleri.png`.

### Aşama 10 ve sonrası – Derinleştirme ve dağıtım (sonraki adım)

- Takvim/öncelik/onaylı yeniden planlama tamamlandı; kalan: süreli test çözümü, soru görselleri ve deneme grafikleri.
- Süreli test çözümü, soru görseli ve deneme grafikleri.
- İsteğe bağlı uzak AI + DPAPI/Credential Manager ile güvenli anahtar saklama.
- Sürümleme ve Windows kurulum paketi; geri yükleme arayüzü tamamlandı.

## Önemli ürün sınırları

- Müfredat, soru ve video içerikleri otomatik olarak ücretsiz/serbest kabul edilmez. Kendi notlarımız, açık lisanslı içerikler ve kullanıcının yasal erişimi olan kaynak bağlantıları kullanılmalı.
- İlk sürümde Doping/Raunt/Kunduz içeriklerini kopyalamak değil, benzer işlevleri özgün kodla kurmak hedeflenir.
- AI özellikleri internet gerektirebilir ve sağlayıcı maliyet doğurabilir. Temel uygulama abonelik veya AI olmadan da işe yaramalı.
