# Study OS — geliştirme planı (Aşama 0 doğrulaması sonrası)

Tarih: **2026-11-23**. Bu dosya, kullanıcı tarafından paylaşılan master prompt ve `PROJECT_AUDIT.md` bulguları temel alınarak güncellenmiştir. Mevcut kod yeniden yazılmayacak; çalışan akışlar korunarak eklemeli geliştirme yapılacaktır.

## 0. Ortak kararlar

- Mevcut sürüm: **0.7.0**, kod şeması: **v6**, test: **68/68**, branch: `main`. Üretim DB son salt-okunur kontrolde v5; v6 migration bir sonraki gerçek açılışta yedekli uygulanır.
- Tek sürüm kaynağı: `StudyOS.App.csproj` → assembly → `AppVersionInfo`; Ayarlar ve pencere alt bilgisi bu değeri okur. Dokümanlar aynı değerle eşitlenir.
- SQLite migration yalnızca eklemeli olur; mevcut tabloda `DROP/DELETE/ALTER` yapılmaz. Her migration yedekli ve transaction içinde olur.
- Testler yalnızca geçici veritabanı kullanır. Üretim DB `C:\Users\Baris\AppData\Local\StudyOS\studyos.db` üzerinde test çalıştırılmaz.
- Gerçek WPF duman testlerinde `STUDYOS_DATABASE_PATH` ile izole DB kullanılır.
- Kullanıcı onayı olmadan commit, push, veri silme veya geri dönüşü zor işlem yapılmaz.
- Lisansı GPL-3.0, `NOASSERTION` veya belirsiz projelerden kod/içerik kopyalanmaz; yalnızca fikir düzeyinde referans alınır.
- Bir özellik; gerçek işlevi, DB kalıcılığı, hata yönetimi, UI erişimi, testi ve dokümantasyonu yoksa tamamlanmış sayılmaz.

## 1. Kullanıcı öncelik listesinin güncel karşılığı

| Öncelik | Konu | Güncel durum | Yapılacak |
|---|---|---|---|
| P0 | `RESEARCH_VALIDATION.md` | ✅ Tamamlandı | Dosya izlenen durumda; 10 depo GitHub API ile yeniden doğrulandı. `developer-roadmap` tarihi 2026-11-23 olarak düzeltildi. Lisanssız/GPL kaynaklardan kod kopyalanmıyor. |
| P0 | Sürüm tutarsızlığı | ✅ Tamamlandı | 0.7.0 tek kaynaktan okunuyor. Aşama 0'da `AppVersionInfo` eklendi; alt bilgi assembly'den bağlandı. Belgeler eşitlendi. |
| P0 | İlk açılış | ✅ Gerçek UI'da doğrulandı | Boş izole DB ile 6 adımlı sihirbaz tıklandı; profil + 19 ders oluştu, `onboarding_deferred=0`, `stderr` boş, ana pencere açıldı. |
| P1 | Konu yönetimi | ✅ Tamamlandı | Aşama 1'de bağımsız ders CRUD, gerçek `subject_id` seçimi, yumuşak arşivleme ve bağımlılık korumalı silme eklendi. |
| P1 | Dashboard | 🟡 Kısmen | Demo dashboard korunuyor; gerçek verilerle çalışan ayrı panel yok. Aşama 2'de yapılacak. |

> Not: Kullanıcı değerlendirmesindeki “csproj 0.3.1 / alt bilgi v0.4 / v4 / 41 test” değerleri denetim anına aitti. 0.5.0 çalışması bunları çözmüş ve `2612eca` ile yayımlamıştır.

## 2. Aşama 0 — Güvenilirlik ve sürüm birliği

**Durum: ✅ Tamamlandı — 2 commit (`9b6175a`, `9f0eb9d`) ile `main`'e push edildi.**

- [x] Git branch, remote, status, commit geçmişi doğrulandı.
- [x] Solution/proje yapısı ve SDK doğrulandı.
- [x] `DatabaseSchema.CurrentVersion = 5`, üretim DB `schema_version=5`.
- [x] Build 0 uyarı/0 hata; test 50/50 (Aşama 0 anı).
- [x] Sürüm tek kaynağa bağlandı.
- [x] README/ROADMAP/CHANGELOG/YAPTIKLARIM/NEXT_STEP_PROMPT/PROJECT_AUDIT tutarlı.
- [x] RESEARCH_VALIDATION lisans/idAA doğrulaması yapıldı.
- [x] Boş DB ile gerçek onboarding tamamlandı.
- [x] Üretim DB bütünlüğü ve yedek varlığı doğrulandı.
- [ ] Yedekten geri yükleme akışı henüz UI'da yok (Birleşik plan Aşama 7'ye alındı).
- [x] Bu Aşama 0 değişiklikleri kullanıcı onayıyla commit/push edildi (`9b6175a`, `9f0eb9d`).

**Kabul ölçütleri:** gerçek build/test çıktısı, gerçek UI çıktısı, üretim DB salt-okunur doğrulama, belgeler arasında sürüm/şema/test tutarlılığı.

## 3. Aşama 1 — Ders ve konu sistemi

**Durum: ✅ Tamamlandı (A1–A6 çekirdeği). v6 ön koşul grafiği ayrı onayda bekliyor.**

- **A1:** Yeni `subjects` modülü ve “Derslerim” menü ekranı. Alanlar: ad, sabit kategori (`school/tyt/ayt/english/coding`), sıra, aktif/pasif. Varsayılan filtre `is_active = 1`; “Arşivli” kutusu arşivleri gösterir. Silme = `is_active = 0` (yumuşak); “Geri al” = `1`. Şema değişikliği yok.
- **A2:** `ModuleField.Lookup` + `FieldLookup` ile DB'den gerçek seçim. `learning.subject_id`, `planner.subject_id`, `questions/wrongbook.subject_id & topic_id` ve `learning.parent_topic_id` artık gerçek kayıt ID'sini seçer; serbest metin reddedilir. Sabit seçenekler (kategori, durum, doğru seçenek) de ComboBox'a çevrildi; diğer modüllerin serbest metin alanları korundu.
- **A3:** Dersler fiziksel silinmez. Konularda kalıcı silmeden önce alt konu, görev, oturum, yanlış defteri, soru, not ve kaynak bağımlılıkları sayılır; varsa silme engellenip açıklama gösterilir, varsayılan işlem `status = 'archived'` ile arşivlemedir. Üst konu seçiminde self/cycle kontrolü eklendi.
- **A4:** `SubjectTopicTests.cs` içinde 5 yeni test: CRUD+arşiv/geri al, ders silmenin konuları koruması, gerçek lookup/serbest metin reddi, bağımlılıklı konu silmesinin engellenmesi, yinelenen ders hatası. Mevcut 8 modül testi regresyon olarak geçti. Aşama 1 anında toplam **55/55**; §6 A kapanışıyla güncel toplam **68/68**.
- **A5:** Izole `STUDYOS_DATABASE_PATH` ile gerçek WPF akışı: ders ekle → konu seçicisinde gerçek dersi gör → konu ekle → dersi arşivle → konunun korunduğunu gör. `stderr` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`. Kanıt: `docs/images/16-ders-yonetimi.png`, `17-konu-secimi.png`; v6 kapanış kanıtları `18-v6-baslangic.png`–`21-v6-tekrar-secenekleri.png`.
- **A6:** Aşama 1'de sürüm **0.6.0** idi; §6 A kapanışıyla **0.7.0** ve v6 belgelerle eşitlendi.

**Not:** `learning_review_items` tablosu `content_topics.stable_key` üzerinden bağlıdır; `topics.id` FK'sı yoktur. Bu nedenle konu silme kontrolü bu tabloyu kapsamaz; iki ilerleme evreni ayrımı Birleşik plan §6 D'de ele alınacaktır.

**Risk:** mevcut `subjects` ve `topics` verisi korundu; bu turda şema/migration değişikliği yapılmadı. `topics.subject_id` `ON DELETE CASCADE` olduğu için fiziksel ders silme UI'da yoktur.

## 4. Aşama 2 — Gerçek çalışma paneli ve planlama

**Durum: 🟡 Planlandı.**

- Mevcut demo dashboard korunacak; gerçek verilerle çalışan ayrı panel eklenecek.
- Görevler: bugün, haftalık takvim, öncelik, tahmini süre, gerçekleşen süre, tamamlanma, erteleme.
- Okul saatleri ve kullanıcı uygunluk blokları dikkate alınacak.
- Otomatik yeniden planlama yalnızca öneri üretecek; kullanıcı onayı olmadan uygulanmayacak.
- Boş durumlarda sıfır veya anlaşılır mesaj; sahte yüzde üretilmeyecek.

## 5. Aşama 3 — Öğrenme içerik motoru

**Durum: ✅ İlk paket / 🟡 genişleme bekliyor.**

- 15 özgün Türkçe konu, 45 soru, 30 alıştırma, 12 kaynak hazır.
- TYT Matematik'te tek konu döngüsü çalışıyor: anlatım → örnek → kural → hata → alıştırma → test → yanlış nedeni → tekrar.
- Eksik şablon alanları: günlük hayattan örnek, tekrar kartları ve konu özeti alanlarının tüm konularda görünürlüğü gözden geçirilecek.
- Önce tek bir konuyu 13 maddelik şablonla kusursuz hale getir, sonra diğer konulara yay.

## 6. Aşama 4 — Ortak SRS ve yanlış defteri

**Durum: ✅ Ana akış / 🟡 yayılım bekliyor.**

- v5 SRS motoru TYT Matematik mini testlerine bağlı; 1→3→7→14→30 gün deterministik.
- Hata nedeni kategorileri ve öğretici geri bildirim var.
- Aynı motor İngilizce kelime kartlarına, matematik formüllerine, yazılım kavramlarına ve tüm rotalara yayılacak.
- Mevcut `flashcards` verisi migration ile korunacak; yanlış soru tekrar çözülmeden öğrenildi sayılmayacak.

## 7. Aşama 5 — Deneme ve analitik

**Durum: 🟡 Planlandı.**

- Net hesabı korunacak: `doğru − yanlış/4`.
- Ders/konu bazlı netler, haftalık/aylık gelişim, deneme karşılaştırması, doğru/yanlış/boş dağılımı ve grafikler.
- Yetersiz veri varsa kesin başarı tahmini gösterilmeyecek.
- Optik okuma ana uygulamaya alınmayacak; önce manuel giriş güvenilirliği.

## 8. Aşama 6 — İngilizce ve C# eğitimi

**Durum: 🟡 Planlandı.**

- A1'den başlayan kelime, dil bilgisi, örnek cümle, okuma, alıştırma, mini test ve tekrar kartları.
- Dinleme yalnızca doğrulanmış dış kaynak bağlantısı; mikrofon/konuşma tanıma varmış gibi gösterilmeyecek.
- C# rotası: değişken → OOP → LINQ → dosya → SQLite → WPF/MVVM; her konuda açıklama, satır satır kod, alıştırma ve mini proje.
- Kullanıcı kodu ana süreçte çalıştırılmayacak; güvenli sandbox olmadan kod laboratuvarı eklenmeyecek.

## 9. Aşama 7 — Kaynaklar, AI ve dağıtım

**Durum: 🟡 Planlandı.**

- Kaynak kataloğu: lisans, atıf, son doğrulama, erişim türü; doğrulanmamış kaynağa “ücretsiz” etiketi yok.
- Microsoft Learn, Exercism, Anki ve CC-BY kaynaklar değerlendirilecek; telifli içerik kopyalanmayacak.
- İsteğe bağlı çevrim içi AI, DPAPI/Credential Manager ile güvenli anahtar; temel uygulama internetsiz çalışmaya devam edecek.
- Geri yükleme arayüzü, sürümleme ve Windows kurulum paketi.

## 10. Her aşama sonunda zorunlu çıktılar

- Değiştirilen dosyaların listesi.
- Yeni özelliklerin açıklaması.
- Migration etkisi ve korunan veri doğrulaması.
- Gerçek `dotnet build` ve `dotnet test` çıktısı.
- Başarısızlıklar varsa gizlenmeden rapor.
- Git status; commit/push yalnızca kullanıcı onayıyla.
- Gerekirse gerçek WPF ekran görüntüsü ve `stderr` kontrolü.

## 11. Ayrıntılı kod ve arayüz denetimi (2026-11-23)

Bu bölüm, mevcut çalışma kopyasının statik kod incelemesidir. Bu inceleme sırasında build, test veya gerçek UI çalıştırması yapılmadı. Copilot ekindeki `39 başarılı / 2 başarısız`, şema v4 ve 41 test değerlendirmesi mevcut kaynakla aynı anı göstermiyor: güncel testler `DatabaseSchema.CurrentVersion` kullanıyor ve `EducationContentTests` v5 tabloları, SRS ve v4→v5 davranışını içeriyor. Güncel test sonucunun gerçekten başarılı olduğu bu denetimde yeniden çalıştırılarak doğrulanmış sayılmaz.

### P0 — Yanlış/eksik kullanıcı akışları ve veri bütünlüğü

1. **Tekrar listesinde seçenekler görünmüyor.** Tekrar kartı soru kökünü gösteriyor ve yalnızca A/B/C/D düğmeleri sunuyor. İlk sorudaki seçenek metinleri tekrar modeline/arayüzüne aktarılmıyor; dolayısıyla öğrenci soruyu yeniden çözmek için gerekli bilgiyi göremiyor. `DueReviewViewModel` gerçek soru seçeneklerini yükleyip aynı seçenek `ListBox`'ını göstermeli. Yanlış/doğru geri bildirimi renkleri de sonuca göre ayrılmalı; şu an mini test geri bildirimi XAML'de daima başarı rengiyle çiziliyor.
2. **SRS “öğrenildi” ve tekrar tarihini aynı anda tutarsız kullanıyor.** Doğru yeniden çözüm, `learning_review_items.is_mastered=1` yapıp tarihi 30 gün ileri alıyor. `GetDueReviewsAsync` ise yalnızca `is_mastered=0` kayıtları alıyor. Bu nedenle 30 günlük kontrol tekrar listesine geri dönmüyor. Ürün kuralı netleştirilmeli: 30 günlük kontrol de yapılacaksa “öğrenildi” ile “tekrar bekliyor” ayrı kavramlar olmalı; değilse `is_mastered` kayıt için son durum olmalı ve 30 günlük tarih kullanıcıya tekrar sözü vermemeli.
3. ✅ **Kapatıldı — eski SRS kuyruğu.** v6 `legacy_review_schedule` ile eski İngilizce/yanlış defteri kayıtları ortak due listesine alındı. `is_mastered=1` “açık hata kapandı” olarak yorumlanıyor; gelecek `due_at` bakım tarihi olarak kuyruğa giriyor. İngilizce/yazılım içerik eşlemesi ayrı içerik kapsamı olarak duruyor (bkz. §15).
4. **Hata nedeni soru metniyle eşleştiriliyor.** `EducationContentService` içindeki `question_errors` güncellemesi `WHERE question_text = $prompt` kullanıyor. Aynı metinli iki soru/yanlış birden fazla kaydı etkileyebilir. SRS kaydıyla yanlış defteri arasında kalıcı `question_id` veya açık bir `review_item_id` ilişkisi kurulmalı; mevcut satırlar migration sırasında olabildiğince güvenli eşleştirilmeli, eşleşmeyenler silinmemeli.
5. **Çok adımlı quiz yazımı transaction değil.** Bir cevap; `question_attempts`, `topic_progress`, `learning_review_items`, `question_errors` ve `review_history` tablolarına art arda yazıyor. İşlem ortasında hata olursa kısmi durum kalabilir. Bir cevap/tekrar işlemi tek transaction olmalı; hata kullanıcıya gösterilmeli ve hiçbir alt kayıt yarım kalmamalı.

### P1 — Ekran, buton, seçim ve form davranışları

1. **Öğrenme rotası değiştirince içerik boş kalabiliyor.** `SelectTrackAsync`, `SelectedTopic` ve `Detail` değerlerini temizleyip `LoadTopicsAsync` çağırıyor. Bu çağrı ilk konuyu otomatik seçiyor, fakat `LoadDetailAsync` çağrılmıyor. Liste ilk konuyu seçili gösterirken sağ panel boş kalabiliyor. Rota değişiminden sonra ilk konu detayını açıkça yükle veya otomatik seçimi kaldırıp kullanıcıdan seçim bekle.
2. **CRUD formunda ekleme ve düzenleme modu belirsiz.** ListBox seçimi alanları dolduruyor; `Ekle` her zaman yeni kayıt açıyor. Kullanıcı mevcut kaydı değiştirip `Ekle`'ye basarsa kopya yaratıyor. Seçim olduğunda açık bir “Düzenle” modu, “Değişiklikleri kaydet”, “Yeni kayıt” ve “Vazgeç/Temizle” eylemleri gösterilmeli.
3. **Yenileme eski form değerlerini bırakıyor.** `LoadAsync` seçimi temizliyor ama alanları varsayılana döndürmüyor. Listede seçim yokken formda eski kayıt/yarım düzenleme kalabiliyor; sonraki `Ekle` bunu yeni kayıt olarak saklayabilir. Yenileme davranışı açık olmalı: seçimi/formu temizle veya kaydedilmemiş değişiklik varsa kullanıcıya koruma seçeneği sun.
4. **Silme doğrudan ve onaysız.** `Sil` hemen veritabanına yazıyor. Soru silme, yabancı anahtarlar nedeniyle `question_attempts` ve ilgili SRS geçmişini cascade ile silebilir. Önce onay, mümkünse arşiv/pasifleştirme; kalıcı silmede etkilenecek ilişkili kayıtların açıklanması gerekir.
5. **Form sınırları ve türleri eksik.** Ustalık 0–100; görev dakikası pozitif; doğru/yanlış/boş negatif olmayan ve mantıklı toplam; tekrar aralığı pozitif; `is_mastered` yalnızca 0/1; tarihler geçerli tarih; durum/seviye/kategori izinli seçenek olmalı. Sayısal alanlar serbest TextBox yerine doğrulamalı giriş, tarih alanları tarih seçici ve sabit durumlar ComboBox olmalı. Hatalar alanın yanında gösterilmeli.
6. **Yoğun tıklamada yinelenen işlem riski var.** `IsBusy` yalnızca bazı düzenleme/silme komutlarının `CanExecute` durumunu etkiliyor. Ekle, yenile, quiz kontrol, hata nedeni kaydet, yedek ve onboarding kaydet düğmeleri işlem sürerken tümüyle kilitlenmiyor. Komutlar `IsBusy` ile güvenli biçimde kilitlenmeli; aynı kayıt/cevap iki kez yazılmamalı.
7. **Quiz hata geri bildirimi yeşil gösteriliyor.** Doğru/yanlış metni aynı `SuccessBrush` ile çiziliyor. Yanlış yanıt için uyarı rengi ve ekran okuyucuya uygun durum metni kullanılmalı.
8. **Alıştırma ilerlemesi tek düğmeye bağlı.** Konu içindeki tüm alıştırmalar görünürken tek “Alıştırmayı çalıştım” düğmesi konu seviyesinde tek `exercise_solved` bayrağını açıyor. Hangi alıştırmanın yapıldığı bilinmiyor ve tek tıklama tüm alıştırma bölümünü tamamlanmış gibi gösterebilir. Alıştırma başına ilerleme saklanmalı veya metin “Bu konudaki alıştırmaları çalıştım” olarak açıkça çoğul hale getirilmeli.
9. **Video ilerlemesi kaynak bazında değil konu bazında.** “Videoyu izledim” düğmesi parametre olarak kaynağı alsa da servis konu için tek `video_watched` alanını açıyor. Bir konuda birden fazla video varsa hangisinin izlendiği kayboluyor. Kaynak bazında tamamlanma tutulmalı.
10. **Klavye odağı görünürlüğü zayıf.** Tema, gezinme düğmeleri ve `ListBoxItem` için `FocusVisualStyle` değerini kapatıyor. Tab ile dolaşırken hangi kontrolün odakta olduğu belirgin olmayabilir. Görünür odak çerçevesi, temel klavye akışı, Enter/Space davranışı ve ekran okuyucu etiketleri gözden geçirilmeli.

### P1 — Modüller arası tutarlılık ve analiz doğruluğu

1. **İki ayrı konu/ilerleme evreni var.** `topics` ve `topic_progress` ile eski genel modül; `content_topics` ve `topic_progress` (içerik şemasındaki tablo) ile İçerik Merkezi çalışıyor. Dashboard ve Analiz, eski `topics` tablosunu okuyor; içerik merkezinde tamamlanan 15 konunun ilerlemesi bu panellere yansımıyor. Tek bir konu kimliği/ilerleme modeli belirlenmeli veya iki model arasında açık eşleme kurulmalı.
2. **Ders ID'si elle giriliyor.** Ders CRUD/gerçek seçim bulunmadığından kullanıcı yanlış ID yazabiliyor. Konu, görev, soru ve yanlış kayıtları aynı ders/konu seçicilerini kullanmalı; dersin kategorisi/aktif durumu filtrelenmeli.
3. **Analiz yüzdeleri başarı ölçüsü değil.** Ders sayısı × 5, konu sayısı × 4, deneme × 10 ve bekleyen yanlış × 8 gibi değerler ProgressBar'a veriliyor. Bunların hedef/başarı oranı anlamı yok; ayrıca bekleyen tekrar sayısı yükseldikçe çubuk büyüyor. Sayımlar sade sayı gösterilmeli; gerçek oranlar açık pay/payda ve zaman aralığıyla hesaplanmalı.
4. **“Yeterli veri” eşiği ham kayıt sayıyor.** Beş ders kaydı tek başına analiz ekranını seyrek veri uyarısından çıkarabilir. Yeterlilik metriğe göre tanımlanmalı (ör. deneme trendi için birden fazla tarihli deneme, doğruluk için asgari cevap sayısı).
5. **Dashboard checkbox'ları yalnızca demo belleğini değiştiriyor.** Bugünkü örnek görevleri işaretlemek SQLite'a yazmıyor; yeniden açılışta kayboluyor. Demo etiketi kalacaksa kullanıcı etkileşimi devre dışı olmalı; gerçek dashboard'a geçince gerçek görev güncellemesi yapılmalı.
6. **Profil kapsamı gezinmede uygulanmıyor.** Kurulumda okul/TYT/AYT/İngilizce/yazılım seçiliyor ama menü bütün modülleri her profilde gösteriyor; başlangıç verileri de profil kapsamıyla tutarlı görünmüyor. Kapsamın amacı (yalnızca öneri mi, menü filtresi mi) kararlaştırılıp ekran ve seed davranışı aynı kurala bağlanmalı.

### P1 — Hata yakalama ve yedek güvenliği

1. **Bazı ViewModel async komutları hata mesajı üretmiyor.** `LearningHubViewModel` ve `ResourceCatalogViewModel` servis hatalarını genel kullanıcı mesajına çevirmiyor. Quiz, tekrar, kaynak açma/favori, filtre ve yükleme akışlarında hatalar ekrana yazılmalı, gerekiyorsa `app_errors`'a kaydedilmeli; komut tekrar denenebilir kalmalı.
2. **Takipsiz async yenilemeler var.** Navigasyon ve quiz callback'lerinde `_ = ...Async()` kullanılıyor. Bunların hepsi kendiliğinden hata değildir; ancak UI güncellemesi veya veri okuması başarısız olduğunda görev beklenmiyor. Gerekli yerlerde `Func<Task>` kullanıp await et; navigasyon için yükleniyor durumu/iptal belirle.
3. **Yedek adı saniye hassasiyetinde.** Aynı saniyedeki iki yedek aynı dosya yolunu üretip ikinci işlemi başarısız kılabilir. Milisaniye/benzersiz ek ya da çakışmada yeni ad kullanılmalı.
4. **Yedek doğrulama/geri yükleme yok.** Yedek sonrası SQLite `integrity_check`, geri yükleme öncesi dosya/şema doğrulaması, aktif DB için koruyucu yedek, WAL kapatma/bağlantı kapatma ve başarısızlıkta geri dönüş planı eklenmeli.

### P2 — Sonraki ürün genişletmeleri

- Haftalık takvim, öncelik, süre takibi ve kullanıcı onaylı yeniden planlama.
- Kullanıcının eklediği soruları çözme; süreli/süresiz test oturumu ve `question_attempts` kaydı.
- Deneme başına ders kırılımı, karşılaştırma ve net grafikleri.
- Soru görseli/PDF sayfası bağlantısı ve kütüphane önizlemesi.
- İngilizce A2+ ve konuşma/dinleme dahil yeni içerik; AYT paketleri; C# mini projeleri.
- Çevrimiçi AI ancak yerel akışlar tamamlandıktan sonra; açık etkinleştirme, DPAPI/Credential Manager, ağ hatasında çevrimdışı devam.
- Windows installer/MSIX, sürümleme ve temiz kurulum/yükseltme senaryoları.

## 12. Önerilen uygulama sırası ve kabul ölçütleri

### A — Önce veri ve tekrar doğruluğu ✅ Tamamlandı (v0.7.0 / v6)

- [x] Tekrar kartlarında gerçek soru seçenekleri gösterilir; doğru/yanlış sonuçları `FeedbackIsError` ile farklı renkte ve erişilebilir durum metniyle görünür.
- [x] `is_mastered=1` = açık hata kapandı; `due_at` gelecek bakım tarihi. Tüm `due_at <= now` kayıtları due listesinde; eski `legacy_review_schedule` kuyruğu da dahil. `learned` kilidi açık hata varken devam eder; SRS `[1, 3, 7, 14, 30]` korundu.
- [x] SRS ↔ `question_errors` eşlemesi `question_error_review_links` ile kalıcı; aynı prompt'lu sorular birbirini etkilemez.
- [x] Quiz cevabı/yanlış nedeni/doğru tekrar/yanlış defteri yazımı tek transaction; hata durumunda toplu geri alma test edildi.
- [x] Kabul: build 0 uyarı/0 hata, test 68/68, izole WPF smoke `stderr` boş, DB `schema_version=6`, `integrity_check=ok`, `foreign_key_check=[]`, `app_errors=0`. Kanıt: `docs/images/18-v6-baslangic.png`–`21-v6-tekrar-secenekleri.png`.

### B — Ders ve güvenli CRUD

- Ders ekle/düzenle/pasifleştir ekranı ve konu/görev/soru seçicileri eklenir.
- Genel form için doğrulamalı alan şeması ve temizle/yeni/düzenle durumları tanımlanır.
- Silme onayı/ilişkili kayıt açıklaması eklenir; varsayılan işlem arşiv olur.
- Kabul: hatalı tarih/sayı/durum DB'ye yazılmaz; aynı kaydı yanlışlıkla ekleme engellenir; pasifleştirme ilişkileri korur.

### C — İçerik merkezi ve etkileşim kalitesi

- Rota değiştirince seçili konu detayı yüklenir.
- Alıştırma ve video ilerlemesi ya kaynak/alıştırma bazında saklanır ya da UI metni gerçek kayıt anlamını doğru açıklar.
- Async yükleme/komutlar hata mesajı, yükleniyor ve tekrar dene davranışı sunar.
- Butonlar işlem sırasında kilitlenir; görünür focus, tab sırası ve erişilebilir adlar sağlanır.
- Kabul: her görünür buton eylemi kalıcı/ölçülebilir sonuç üretir; işlem hatasında uygulama kapanmaz ve durum yarım kalmaz.

### D — Tek gerçek ilerleme panelleri

- Eski `topics` ve içerik `content_topics` ilerlemesi için tek metrik kaynağı belirlenir.
- Demo dashboard açıkça salt demo kalır veya gerçek görev/tekrar/hedef verisine bağlanır.
- Analiz gerçek pay/payda ve tarih aralığı gösterir; yetersiz veri metriğe göre karar verir.
- Kabul: tamamlanan içerik, görev, quiz ve tekrar aynı veriler üzerinden dashboard/analizde tutarlı görünür.

### E — Planlama, deneme ve dağıtım

- Takvim, süreli soru oturumu, ders bazlı deneme analizi, güvenli yedek geri yükleme ve installer ayrı teslimler halinde yapılır.
- Her teslimde geçici DB testleri, v1–v6 migration koruması, WPF gerçek tıklama duman testi, ekran görüntüsü/çıktı ve doküman güncellemesi gerekir.

## 13. Bu denetimde buton/binding taraması

- Ana gezinme düğmeleri `MainViewModel` sayfa anahtarlarına karşılık geliyor; statik taramada eksik command adı tespit edilmedi.
- Genel modül, içerik merkezi, kaynak kataloğu, ayarlar ve onboarding düğmeleri için ilgili `[RelayCommand]` üyeleri mevcut. Bu, tıklamanın runtime'da doğru sonucu verdiğini tek başına kanıtlamaz; yukarıdaki durum/transaction ve gerçek WPF kabul kontrolleri gereklidir.
- `ModuleView` ListBox seçimi `SelectedItem` ile düzenleme alanlarını dolduruyor; yenileme sonrası alanların temizlenmemesi ve ekle/düzenle ayrımının belirsizliği doğrulanmış UX riskidir.
- İçerik merkezi quiz ListBox'ı seçenek metinlerini bağlıyor; tekrar ListBox'ı yok, yalnızca A/B/C/D düğmeleri var. Bu nedenle tekrar çözme UI'si gerekli seçenekleri sunmuyor.
- XAML code-behind dosyalarında temel olarak görünüm başlatma/kapanış işleri bulunuyor; iş kuralları ağırlıkla ViewModel ve service tarafında.
- Statik taramada tüm ana menü ve ekran `Command` adları için karşılık gelen ViewModel komutları bulundu; runtime binding log'u alınmadı, dolayısıyla binding uyarısı/parametre türü ancak WPF çalıştırmasıyla kesinleştirilebilir.
- `PlaceholderPageViewModel` → `PlaceholderPageView` DataTemplate zinciri uygulama içinde oluşturulmuyor; `OnboardingViewModel.Next` içindeki Step 6 `SaveAsync` dalı da XAML'de Step 6'da gizlenen “İleri” düğmesi nedeniyle olağan UI akışından erişilemiyor. Silmeden önce navigasyon fallback'i veya test/gelecek planı tarafından kullanılıp kullanılmadığı aranmalı.
- `StudyTask` / `SubjectProgress` modelleri şu anda örnek dashboard'u besliyor; gerçek görev paneline geçince demo-only davranış açıkça kaldırılmalı veya model gerçek repository akışında kullanılmalı.

## 14. Aşama 1 değişikliklerinin kod incelemesi

OpenCode'un A1 raporundaki değişiklikler yerel çalışma ağacında bulundu ve incelendi. İlk incelemede test/build tekrar çalıştırılmamıştı; aşağıdaki 1–8 maddeleri v0.7.0 / v6 turunda kapatıldı ve gerçek komut/UI çıktılarıyla doğrulandı.

1. ✅ **Kapatıldı — Konu silmede onay.** `IDeleteConfirmation` + `WpfDeleteConfirmation` eklendi; `ModuleViewModel` silmeden önce onay alıyor, bağımlılık varsa açıklama gösteriyor. `DeleteConfirmation_Cancel_KeepsSubjectActive` regresyon testi var; izole WPF'te Hayır/Evet akışı tıklandı.
2. ✅ **Kapatıldı — Konu arşivi durum eziyor.** v6 `topic_archive_states` tablosu eski `status` değerini saklıyor; geri alma aynı duruma döndürüyor. `TopicArchiveState_RestoresPreviousStatus` ve WPF arşiv/geri al akışı kanıtı var (`20-v6-konu-secimi.png`).
3. ✅ **Kapatıldı — Arşivli ders seçilemiyor.** `SubjectLookup.IncludeCurrentSql` mevcut arşivli dersi yalnızca düzenlenen kayıt için `— arşivli` etiketiyle ekliyor. WPF'te arşivli dersin konu formunda korunduğu görüldü; `TopicLookups_AreDependentAndKeepArchivedCurrentSubject` testi var.
4. ✅ **Kapatıldı — Bağımsız seçimler.** 7 DB lookup'ı bağımlı: `topic_id`/`parent_topic_id` seçili derse göre süzülüyor, config'de eşleşme zorunlu; eski/arşivli mevcut değer korunuyor. `ModuleCatalog_HasSevenDatabaseLookups_AndArchiveAwareDeleteLabels` ve ilgili testler var.
5. ✅ **Kapatıldı — ComboBox kontrastı.** `Theme.xaml` açık ComboBox template'i, popup kontrastı, item hover/seçili/focus durumları eklendi; gerçek Windows ekran görüntülerinde okunabilirlik doğrulandı (`19-v6-derslerim.png`, `20-v6-konu-secimi.png`).
6. ✅ **Kapatıldı — “Sil” etiketi.** `ModuleDefinition.DeleteLabel` eklendi; ders modülü “Arşivle”, konu modülü “Sil” gösteriyor. WPF'te ders arşivleme onayı ve etiketi doğrulandı.
7. ✅ **Kapatıldı — Lookup sayısı.** Katalogda tam 7 DB lookup'ı var; test sayıyı ve etiketleri doğruluyor. WPF smoke her bağımlı listede gerçek kayıt seçimini kapsıyor.
8. ✅ **Kapatıldı — UI test eksikliği.** `LearningHubFeedback_TracksCorrectness_AndDueChoicesComeFromDatabase`, `LearningHubXaml_UsesAccessibleColoredFeedback_AndModuleXamlUsesExplicitComboBoxStyle` ve ComboBox null-binding/seçim kaybı regresyon testleri eklendi. Gerçek WPF smoke: onay iptali/kabul, arşiv/geri al, arşivli lookup, yanlış cevap → hata nedeni → gerçek seçenekli tekrar (`17/20`). 4 yeni ekran görüntüsü alındı.

**A1 kapanış kararı:** 1–8 kapatıldı; A1 tamamen gözden geçirilmiş kabul edilir. v0.7.0 çalışması commit/push onayı bekliyor.

## 15. v0.7.0 / v6 kapanış kaydı (2026-11-24)

- **Kapsam:** yalnızca Birleşik plan §6 A (veri/tekrar doğruluğu) ve §14/A1 kapanış maddeleri. `topic_prerequisites` / ön koşul grafiği bu turda **eklenmedi**, ayrı onay bekliyor.
- **Şema:** `DatabaseSchema.Version6 = 6`, `CurrentVersion = 6`. Eklemeli tablolar: `topic_archive_states`, `question_error_review_links`, `legacy_review_schedule`. v1–v5 tablolarına `DROP/DELETE/ALTER` yok. Migration yedek (`VACUUM INTO`), transaction, `integrity_check`, `foreign_key_check` ve satır sayısı doğrulaması korundu; v5→v6, v4→v6, v2/v3→v6 ve yeni DB yolları test edildi.
- **SRS:** `is_mastered=1` = açık hata kapandı; `due_at` sonraki bakım tarihi. `GetDueReviewsAsync` tüm `due_at <= now` satırlarını döndürüyor; `learned` yalnızca açık hata yoksa mümkün. Merdiven `[1, 3, 7, 14, 30]` sabit.
- **Yazım bütünlüğü:** quiz cevabı, `topic_progress`, SRS kaydı, hata nedeni ve yanlış defteri güncellemesi paylaşılan connection/transaction içinde; hata durumunda tümü geri alınıyor. Yanlış defteri eşlemesi `question_text` yerine `question_error_review_links.review_item_key` kullanıyor.
- **UI:** gerçek seçenek metinleri, `FeedbackIsError` renkli/erişilebilir geri bildirim, eski+yeni kuyrukta birleşik derecelendirme, onaylı silme, arşiv/geri al durum koruması, 7 bağımlı lookup, ComboBox kontrastı ve liste yenilemesinde seçim kaybına karşı regresyon düzeltmesi.
- **Doğrulama:** `dotnet clean` → `build --no-restore -c Release` → `test --no-restore -c Release` sırayla; build 0 uyarı/0 hata, test **68/68**. İzole WPF smoke `STUDYOS_DATABASE_PATH` ile, `stderr`/`stdout` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`, `schema_version=6`, 38 tablo, WAL. Kanıt: `docs/images/18-v6-baslangic.png`–`21-v6-tekrar-secenekleri.png`.
- **ENV-1:** `STUDYOS_DATABASE_PATH` yönlendirmesi gerçek WPF çalıştırmasında doğrulandı; smoke yalnızca `%TEMP%\opencode\studyos_v6_isolated` altındaki DB'ye yazdı. Üretim DB `C:\Users\Baris\AppData\Local\StudyOS\studyos.db` bu turda salt okundu/yazılmadı, v5/WAL durumunda kaldı.
- **Dağıtım:** commit/push kullanıcı onayı olmadan yapılmadı; onay sonrası normal `git push origin main` planlandı (force push/tag/public release yok).
