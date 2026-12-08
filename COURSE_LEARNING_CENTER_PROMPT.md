# STUDY OS — SMART COURSE CONTENT & LEARNING ECOSYSTEM

## YouTube Video Lessons + PDF Library + Structured Notes + Tasks + Quizzes + Adaptive Learning

---

# 1. İLK OLARAK MEVCUT PROJEYİ TANIMLA

Kod yazmaya başlamadan önce repository'nin tamamını incele.

Şunları kontrol et:

- README ve CHANGELOG
- Proje yapısı
- .csproj ve hedef .NET sürümü
- Mevcut MVVM mimarisi
- ViewModels
- Views
- Services
- Models
- SQLite veritabanı ve migration sistemi
- Mevcut ders ve konu sistemi
- Content Center
- Resource Catalog
- Question Center
- Wrong Notebook
- Planner
- Analytics
- AI Teacher
- Settings
- Mevcut ortak UI kontrolleri
- Theme.xaml ve tasarım tokenları
- Mevcut testler
- Git durumu ve commit geçmişi

Özellikle mevcut Course, Topic, Lesson, Resource, Question, WrongQuestion ve StudySession modellerini araştır.

Aynı işlevi yapan ikinci bir sistem oluşturma.

Mevcut özellikleri mümkün olduğunca genişlet. Var olan verileri, kullanıcı ilerlemesini ve veritabanını koru.

Önce şu dosyaları hazırla:

1. COURSE_CENTER_ARCHITECTURE.md
2. COURSE_CONTENT_ROADMAP.md
3. COURSE_CONTENT_DATA_MODEL.md

Bu belgelerde mevcut mimari, yeni modüller, veri ilişkileri, migration planı, teknik riskler ve uygulama sırası açıklansın.

Analiz tamamlanınca uygulanabilir geliştirmeye geç. Sadece plan yazıp bırakma.

---

# 2. ANA ÜRÜN MANTIĞI

Her dersin aşağıdaki hiyerarşiye sahip olması gerekiyor:

Course\
└── Units\
└── Topics\
├── Video Lessons\
├── PDF Resources\
├── Lesson Notes\
├── Examples\
├── Learning Tasks\
├── Quizzes\
├── Questions\
├── Bookmarks\
└── Learning Progress

Örnek:

TYT Matematik\
├── Temel Kavramlar\
│    ├── Video dersler\
│    ├── Konu anlatımı\
│    ├── PDF notları\
│    ├── Çözümlü örnekler\
│    ├── Görevler\
│    └── Konu testi\
│\
├── Sayılar\
├── Bölme ve Bölünebilme\
├── Rasyonel Sayılar\
├── Problemler\
└── Diğer konular

Bu yapı sabit kodlanmış olmamalı. Kullanıcı kendi derslerini, ünitelerini ve konularını oluşturabilmeli.

Bir konu birden fazla video, PDF, ders notu ve test içerebilmeli.

Bir kaynak birden fazla konuyla ilişkilendirilebilmeli.

İçerik sırası kullanıcı tarafından değiştirilebilmeli.

---

# 3. COURSE CENTER — DERS MERKEZİ

Uygulamaya mevcut navigasyon yapısına uygun bir Ders Merkezi ekle veya mevcut ders ekranını bu yapıya dönüştür.

Yeni bir navigasyon kalabalığı oluşturma.

Ders Merkezi ana ekranında:

- Kayıtlı dersler
- Ders kapakları
- Ders ilerleme yüzdesi
- Tamamlanan konu sayısı
- Toplam konu sayısı
- Son çalışılan konu
- Son açılan kaynak
- Sıradaki öğrenme görevi
- Eksik konular
- Yaklaşan tekrarlar

bulunsun.

Ders kartına tıklandığında o dersin kendi merkezine girilsin.

Dersin içerisinde sekmeler veya anlaşılır bölümler kullanılabilir:

- Genel Bakış
- Konular
- Video Dersler
- PDF ve Kaynaklar
- Ders Notları
- Testler
- İlerleme

Bunları mevcut UI mimarisine uygun biçimde tasarla.

Ders ekranı yalnızca istatistiklerden oluşmasın. Kullanıcıyı doğrudan çalışmaya başlatan bir alan olsun.

---

# 4. YOUTUBE VIDEO DERS SİSTEMİ

Bu özellik çok önemli.

Kullanıcı derslere ve konulara özel YouTube oynatma listeleri ekleyebilmeli.

Örnek:

TYT Matematik\
└── Problemler\
└── YouTube oynatma listesi\
├── Video 1\
├── Video 2\
├── Video 3\
└── Video 4

İstenen özellikler:

- YouTube video URL ekleme
- YouTube playlist URL ekleme
- Playlist ID tanıma
- Video ID tanıma
- Kaynağın ait olduğu ders ve konuyu seçme
- Video başlığını ve erişilebilen metadata bilgilerini gösterme
- Video sırasını koruma
- Tamamlandı olarak işaretleme
- İzleme ilerlemesini kaydetme
- Son izlenen videoyu hatırlama
- Sıradaki videoya geçiş
- Kullanıcının video notları
- Videoya özel zaman damgalı notlar
- Video kaynaklarını favorilere ekleme

Video oynatma için YouTube'un resmi ve izin verilen mekanizmalarını kullan.

Öncelik:

1. Resmi YouTube embed desteği uygunsa WebView2 üzerinden güvenli oynatma.
2. Embed çalışmıyorsa varsayılan tarayıcıda YouTube'u aç.
3. Oynatma engellendiğinde kullanıcıya açık hata göster.
4. Kullanıcı videoyu izlediğini manuel olarak tamamlandı işaretleyebilsin.

Önemli teknik kurallar:

- YouTube videolarını izinsiz indirme.
- YouTube'un korumalarını aşmaya çalışma.
- Sayfa HTML'ini kazıyarak güvenilmez video verisi toplamaya çalışma.
- YouTube Data API kullanılacaksa resmi API kullan.
- API anahtarı zorunlu hale getirme.
- API yoksa manuel video ve playlist ekleme çalışmaya devam etsin.
- API kotası, hata ve erişim durumları yönetilsin.
- Kullanıcıya ait API anahtarlarını kaynak koduna gömme.

YouTube API kullanılmadan da sistem işlevsel olmalı.

Playlist URL'sini tanıyıp uygun playlist bağlantısını oluştur. API olmadan videoların tamamını otomatik listeleyemiyorsan bunu gizleme; kullanıcıya playlist'i açma seçeneği ve manuel video ekleme sun.

Video ilerlemesi yalnızca gerçekten elde edilen veriye göre kaydedilsin. Video açık diye tamamlandı kabul edilmesin.

---

# 5. PDF RESOURCE CENTER — GELİŞMİŞ PDF SİSTEMİ

PDF sistemi, öğrenme deneyiminin en önemli parçalarından biri olacak.

Kullanıcı kendi PDF dosyalarını Study OS'a ekleyebilmeli.

Desteklenecek kaynaklar:

- PDF konu anlatımları
- PDF ders notları
- PDF çalışma föyleri
- PDF soru bankaları
- PDF deneme sınavları
- Kullanıcının kendi dokümanları
- Erişimine izin verilen çevrim içi PDF bağlantıları

PDF ekleme yöntemleri:

- Dosya seç
- Sürükle bırak
- Dosya yolu ekle
- Desteklenen URL üzerinden kaynak ekle
- Mevcut kaynak kataloğundan konuya ilişkilendir

PDF görüntüleme özellikleri:

- Sayfa sayfa görüntüleme
- Yakınlaştırma ve uzaklaştırma
- Sayfa numarasına gitme
- Tam ekran
- Son kaldığı sayfayı kaydetme
- Yer imi
- Sayfa üzerine not ekleme
- Metin vurgulama
- Altını çizme
- Not silme
- Geri al ve yinele
- Sayfa bazlı kişisel notlar
- PDF arama (belge metni aranabilir durumdaysa)
- PDF'yi derse ve konuya bağlama

PDF görüntüleme için uygun ve bakımı sürdürülebilir bir .NET/WPF kütüphanesi seç.

Lisans koşullarını kontrol et.

PDF dosyalarını uygulama veritabanına BLOB olarak doldurma. Dosya depolama stratejisini ayrı tasarla.

Önerilen yapı:

%LOCALAPPDATA%/StudyOS/Library/\
├── PDFs/\
├── Images/\
├── Attachments/\
└── Backups/

Kullanıcının dosyalarını izinsiz taşıma veya silme.

Dosya yolunun bozulması durumunda dosyayı yeniden bağlama seçeneği sun.

Dosya kopyalama veya uygulama içi depolama işlemi kullanıcı onayıyla gerçekleşsin.

PDF sayfa notları ve vurgular, orijinal PDF dosyasını değiştirmeden ayrı metadata olarak saklanabilsin.

PDF dosyası erişilemez olduğunda sistem çökmesin.

---

# 6. PDF VE DERS MATERYALİNDEN ÖĞRENME İÇERİĞİ OLUŞTURMA

Bu özelliği gerçek bir öğrenme asistanı olarak tasarla.

Kullanıcı bir PDF eklediğinde Study OS mümkünse PDF içeriğini analiz edebilmeli.

Örnek:

Kullanıcı "TYT Problemler Konu Anlatımı.pdf" ekler.

Study OS:

1. PDF'nin metin içerip içermediğini kontrol eder.
2. Metin çıkarılabiliyorsa içeriği işler.
3. Sayfa numaralarını ve bölüm başlıklarını korur.
4. Kullanıcıya çıkarılan içeriğin önizlemesini gösterir.
5. Kullanıcının onayıyla konuya bağlar.
6. İçerikten çalışma notları oluşturabilir.
7. İçerikten tekrar kartları oluşturabilir.
8. İçerikten mini test taslağı oluşturabilir.
9. İçerikten çalışma görevleri önerebilir.

Üretilen içerik doğrudan kesin doğru kabul edilmemeli.

AI tarafından oluşturulan içerik önce taslak olarak gösterilsin. Kullanıcı onaylamadan resmi ders içeriğine veya soru bankasına eklenmesin.

Her üretilen not, soru ve özet mümkün olduğunda kaynak PDF'nin sayfa numarasıyla ilişkilendirilsin.

Örnek:

"Bu konu anlatımının 12–14. sayfalarından oluşturuldu."

PDF taranmış görüntülerden oluşuyorsa OCR seçeneğini araştır. OCR başarısızsa bunu kullanıcıya bildir.

İçeriğin kaynağı ve güvenilirliği belirsizse bilgi uydurma.

Telif hakkıyla korunan materyallerin tamamını izinsiz kopyalama veya başka kullanıcılara dağıtma. Kullanıcının erişimine izin verilen materyalleri kişisel öğrenme amacıyla işle. Kaynağın lisansını ve kullanım koşullarını dikkate al.

---

# 7. LESSON CENTER — KONU ÖĞRENME EKRANI

Her konu için gerçek bir öğrenme ekranı oluştur.

Örnek:

TYT Matematik → Problemler

Ekranda şu bölümler bulunmalı:

1. Konunun amacı
2. Öğrenme hedefleri
3. Konu anlatımı
4. Temel kurallar
5. Formüller
6. Çözümlü örnekler
7. Sık yapılan hatalar
8. Video dersler
9. PDF ders notları
10. Öğrenme görevleri
11. Mini test
12. Tekrar

Öğrenme ekranı kullanıcıyı bir anda bütün içerikle boğmasın.

Adım adım ilerleyen bir deneyim tasarla.

Kullanıcı bir bölümü tamamladığında ilerlemesi kaydedilsin.

Ancak yalnızca ekrana tıklamak konunun öğrenildiği anlamına gelmesin.

Öğrenme durumu ile tamamlanma durumu farklı tutulmalı.

Önerilen durumlar:

- Başlanmadı
- Öğreniliyor
- Pratik yapılıyor
- Tekrar gerekiyor
- Öğrenildi

Bir konunun öğrenildi kabul edilmesi için isteğe bağlı başarı koşulları tanımlanabilsin.

Örneğin:

- Ders notu incelendi.
- Konu görevleri tamamlandı.
- Mini testte belirli başarıya ulaşıldı.
- Açık yanlışlar gözden geçirildi.

Bu koşullar esnek olmalı. Kullanıcı öğrenme durumunu gerektiğinde manuel değiştirebilmeli.

---

# 8. TASK CENTER — KONUYA ÖZEL GÖREVLER

Her konu için küçük ve anlamlı öğrenme görevleri oluştur.

Örnek:

Problemler:

- Video 1'i izle.
- Ders notunun ilk bölümünü oku.
- 5 çözümlü örneği incele.
- 10 kolay soru çöz.
- 10 orta seviye soru çöz.
- Mini testi tamamla.
- Yanlışlarını incele.

Görev özellikleri:

- Görev başlığı
- Açıklama
- Bağlı konu
- Görev türü
- Zorluk
- Tahmini süre
- Gerçekleşen süre
- Tamamlanma durumu
- Tamamlanma zamanı
- Kaynak bağlantısı

Görev türleri:

- Video izleme
- PDF okuma
- Konu öğrenme
- Soru çözme
- Test çözme
- Tekrar
- Kişisel görev

Görevler Planner ile entegre olsun.

Kullanıcı görevden doğrudan ilgili videoya, PDF'ye veya konu ekranına gidebilsin.

Tamamlanan görevler tekrar açılabilsin.

---

# 9. QUIZ CENTER — KONU TESTLERİ

Mevcut Question Center ve Wrong Notebook sistemlerini kullan.

Yeni ve bağımsız bir soru sistemi oluşturma.

Her konuya özel mini testler oluşturulabilsin.

Özellikler:

- Çoktan seçmeli sorular
- Soru açıklamaları
- Doğru cevap
- Çözüm açıklaması
- Zorluk seviyesi
- Kaynak ve sayfa referansı
- Test sonucu
- Doğru ve yanlış sayısı
- Başarı yüzdesi
- Yanlışların Wrong Notebook sistemine aktarılması

PDF'den veya AI'dan oluşturulan sorular önce taslak olarak sunulsun.

Kullanıcı onaylamadan soru bankasına eklenmesin.

Mevcut net hesaplama kurallarını bozma.

Test sonucuna göre konu öğrenme durumunu güncellemek için öneri sun.

---

# 10. ENGLISH VE SOFTWARE TRACK ENTEGRASYONU

Yeni sistemi yalnızca YKS derslerine özel tasarlama.

Aynı altyapı farklı öğrenme alanlarında da çalışmalı.

Örnek:

İngilizce A1\
├── Konu anlatımı\
├── Video ders\
├── PDF\
├── Kelime kartları\
├── Dinleme\
├── Okuma\
├── Alıştırma\
└── Test

C# Başlangıç\
├── Konu anlatımı\
├── Video ders\
├── Kod örnekleri\
├── Uygulama görevleri\
├── Mini projeler\
└── Test

Ders altyapısı içerik türünden bağımsız olmalı.

İngilizce dersinde video, dinleme ve kelime çalışması; yazılım dersinde kod örnekleri ve uygulamalı görevler ön plana çıkabilmeli.

---

# 11. LEARNING PROGRESS — ÖĞRENME TAKİBİ

Study OS kullanıcının gerçek öğrenme sürecini takip etmeli.

Takip edilecek bilgiler:

- Tamamlanan konular
- İzlenen videolar
- Okunan PDF'ler
- Çözülen sorular
- Tamamlanan görevler
- Test başarıları
- Tekrar gerektiren konular
- Son çalışma zamanı
- Konu başına harcanan süre

Önemli:

Sistem sahte istatistik üretmesin.

Video açık kaldı diye izlenmiş sayma.

PDF açıldı diye okundu kabul etme.

Kullanıcının gerçek işlemlerini ve açıkça tamamladığı görevleri kaydet.

Analytics mevcut sistemine entegre olsun.

---

# 12. AI TEACHER ENTEGRASYONU

Mevcut AI Teacher'ı yeni Course Center sisteminin içine entegre et.

AI Teacher şu işlemleri yapabilmeli:

- Seçili konuyu açıklamak
- PDF içeriğini özetlemek
- Çözümlü örnekleri açıklamak
- Konuya özel çalışma planı önermek
- Konuya özel soru taslağı hazırlamak
- Yanlış cevapların nedenini açıklamak
- Öğrencinin eksiklerini tespit etmek
- Bir sonraki çalışma adımını önermek

Ancak:

- Mevcut offline-first çalışma mantığını koru.
- Yerel kural tabanlı AI özelliklerini çalışır durumda tut.
- Harici AI sağlayıcısı zorunlu olmasın.
- Harici AI varsa ayrı provider abstraction kullan.
- Kullanıcı onayı olmadan PDF veya kişisel verileri dış servislere gönderme.
- AI'ın kaynağını göstermeden kesin bilgi üretmesine izin verme.
- Bilinmeyen içerikleri uydurma.
- Üretilen soruların doğruluğunu garanti edilmiş gibi gösterme.

---

# 13. VERİTABANI VE MİGRATION

Mevcut SQLite migration sistemini incele.

Yeni sistem için gerekli modelleri tasarla.

Önerilen varlıklar:

CourseUnit
TopicContent
VideoPlaylist
VideoLesson
VideoProgress
PdfDocument
PdfBookmark
PdfAnnotation
PdfPageNote
LessonNote
LearningTask
TopicQuiz
QuizAttempt
GeneratedContentDraft
ContentSource
TopicLearningProgress

Bunlar yalnızca önerilen isimlerdir. Mevcut modellerle çakışma varsa mevcut sistemi genişlet.

Veri ilişkilerini doğru kur.

Foreign key kullan.

İndeksleri değerlendir.

Dosya metadata bilgilerini veritabanında sakla; büyük dosyaları gereksiz yere veritabanına gömme.

Migration:

- Geriye dönük uyumlu olmalı.
- Eski kullanıcı verilerini korumalı.
- Mevcut dersleri ve konuları silmemeli.
- Varsayılan içerik seed işlemleri idempotent olmalı.
- Migration başarısız olursa veri kaybı yaşanmamalı.

Yedekleme ve geri yükleme sistemini yeni verilerle uyumlu hale getir.

---

# 14. TASARIM VE KULLANICI DENEYİMİ

Mevcut Study OS tasarım dilini koru.

Görsel hedef:

- Premium
- Minimal
- Modern
- Koyu tema
- Dikkat dağıtmayan
- Eğitim odaklı
- Düzenli bilgi hiyerarşisi

Mevcut tasarım tokenlarını kullan.

Ana renk yaklaşımı:

- Background: #191919
- Surface: #1F1F1F
- Elevated Surface: #252525

Yeni renk sistemini kontrol etmeden rastgele yeni renkler ekleme.

Mevcut PageHeader, SectionCard, StatCard, EmptyState, InlineError, Skeleton, Toolbar, Pill ve ConfirmDialog bileşenlerini kullan.

Aynı tasarım bileşenlerini tekrar tekrar üretme.

UI kuralları:

- Her ekranda anlamlı boş durum tasarımı olsun.
- Yüklenme sırasında Skeleton kullan.
- Hataları InlineError ile göster.
- Silme işlemlerinde onay al.
- Klavye kullanımı desteklensin.
- Pencere boyutları değiştiğinde layout bozulmasın.
- 1000, 1366 ve 1920 DIP genişliklerinde test et.
- Gereksiz animasyon ve yüksek kaynak tüketiminden kaçın.
- Uzun listelerde performansı koru.

---

# 15. DOSYA GÜVENLİĞİ VE GİZLİLİK

Study OS offline-first bir masaüstü uygulamasıdır.

Bu yaklaşımı koru.

- Kullanıcı hesabı zorunlu olmasın.
- Bulut depolama zorunlu olmasın.
- Telemetri ekleme.
- Kullanıcının dosyalarını izinsiz yükleme.
- Harici API olmadan temel özellikler çalışmalı.
- Dosya erişim hataları yönetilmeli.
- Dosya silme işlemleri kullanıcı onayına bağlı olmalı.
- WebView2 kullanılıyorsa yalnızca gerekli güvenilir adreslere erişim sağla.
- PDF ve URL içeriklerini güvenilmeyen girdi olarak ele al.

---

# 16. GELİŞTİRME AŞAMALARI

Bütün sistemi tek seferde yarım yamalak yapma.

Aşamalar halinde geliştir.

## Phase 1 — Course Center Foundation

- Ders merkezi
- Ders/ünite/konu hiyerarşisi
- Konu detay ekranı
- Ders ilerleme bağlantıları
- SQLite migration
- Testler

## Phase 2 — YouTube Video Lessons

- Video URL ekleme
- Playlist ekleme
- Video metadata
- WebView2 veya tarayıcı açma
- Video tamamlanma takibi
- Video notları
- Testler

## Phase 3 — PDF Resource Center

- PDF dosyası ekleme
- PDF görüntüleme
- Sayfa ilerlemesi
- Yer imleri
- Sayfa notları
- Vurgulama
- Dosya yönetimi
- Testler

## Phase 4 — Lesson and Task System

- Konu anlatımı
- Örnekler
- Öğrenme hedefleri
- Görevler
- Planner entegrasyonu
- İlerleme takibi
- Testler

## Phase 5 — Quiz and Wrong Notebook Integration

- Konuya özel testler
- Test sonuçları
- Yanlış aktarımı
- Tekrar sistemi
- Testler

## Phase 6 — PDF Content Intelligence

- PDF metin çıkarma
- İçerik önizleme
- Sayfa referansları
- Özet taslakları
- Soru taslakları
- Görev taslakları
- Kullanıcı onayı
- Testler

## Phase 7 — AI Teacher and Analytics

- Konu bazlı AI desteği
- Eksik konu analizi
- Öğrenme önerileri
- Analytics entegrasyonu
- Testler

Her aşamanın sonunda build ve test çalıştır.

Bir aşamanın kritik hataları çözülmeden diğer aşamaya geçme.

---

# 17. ÖRNEK VERİ VE İLK KULLANIM

Mevcut seed sistemini incele.

Uygulamada örnek ders yapısı gerekiyorsa:

- TYT Matematik
- İngilizce A1
- C# Başlangıç

dersleriyle göster.

Ancak internetteki gerçek bir video veya PDF kaynağını varmış gibi uydurma.

Örnek playlist, PDF ve kaynak ekleme akışı oluşturabilirsin; fakat gerçek içerik ile demo veriyi açıkça ayır.

Kullanıcı ilk kez Course Center açtığında anlaşılır bir başlangıç deneyimi görsün:

1. Dersini seç.
2. Konunu aç.
3. Video veya PDF kaynağı ekle.
4. Öğrenme görevini tamamla.
5. Test çöz.
6. İlerlemeni takip et.

---

# 18. TEST VE KALİTE KONTROLÜ

Aşağıdaki senaryoları test et:

- Yeni ders oluşturma
- Ünite oluşturma
- Konu oluşturma
- Konuya playlist bağlama
- Video URL tanıma
- Playlist bağlantısını açma
- Video tamamlanma kaydı
- PDF ekleme
- PDF sayfa ilerlemesini kaydetme
- PDF yer imi
- PDF notu
- Dosyanın taşınması veya kaybolması
- PDF yeniden bağlama
- Görev oluşturma
- Görev tamamlama
- Planner entegrasyonu
- Konu testi
- Yanlış defterine aktarım
- AI taslak onayı
- Migration
- Backup/restore
- Eski kullanıcı verilerinin korunması

Release build çalıştır.

Tüm mevcut ve yeni testleri çalıştır.

Mevcut testleri silerek veya etkisiz hale getirerek başarı elde etme.

---

# 19. KESİNLİKLE YAPMA

- Mevcut uygulamayı sıfırdan yazma.
- Mevcut mimariyi gereksiz yere değiştirme.
- Sahte butonlar oluşturma.
- İşlevsiz demo ekranları bırakma.
- Sahte AI özelliği oluşturma.
- Gerçek olmayan video izleme verisi üretme.
- Kaynağı olmayan ders içeriğini gerçekmiş gibi sunma.
- Kullanıcının mevcut verilerini silme.
- Yeni navigasyon öğeleriyle uygulamayı şişirme.
- Gereksiz NuGet paketleri ekleme.
- Telif hakkı ve servis kullanım koşullarını ihlal eden indirme mekanizmaları kurma.
- Git commit veya push yapma.

---

# 20. SON RAPOR

Geliştirme sonunda:

1. Yapılan değişiklikleri açıkla.
2. Yeni ekranları listele.
3. Yeni modelleri açıkla.
4. Migration değişikliklerini açıkla.
5. Kullanılan NuGet paketlerini ve lisanslarını belirt.
6. YouTube entegrasyonunun gerçek sınırlarını açıkla.
7. PDF sisteminin yeteneklerini açıkla.
8. AI içerik üretiminin nasıl çalıştığını açıkla.
9. Build ve test sonuçlarını raporla.
10. Bilinen eksikleri listele.
11. Sonraki geliştirme adımlarını belirt.
12. README ve CHANGELOG dosyalarını güncelle.

Git commit veya push yapma. Bunun için ayrıca kullanıcı onayı bekle.

---

**NİHAİ ÜRÜN HEDEFİ:**

Study OS açıldığında kullanıcı yalnızca ders listesi görmemeli.

Bir derse girdiğinde o dersin bütün öğrenme dünyasına girmeli.

Video dersleri, PDF kaynakları, konu anlatımları, örnekler, görevler, testler, yanlışlar, tekrarlar ve ilerleme tek bir sistemin parçaları olmalı.

Study OS, kullanıcının farklı uygulamalar arasında dolaşmak zorunda kalmadığı, kendi kaynaklarını kullanabildiği, öğrenme sürecini adım adım yöneten kişisel bir eğitim işletim sistemi haline gelmeli.
