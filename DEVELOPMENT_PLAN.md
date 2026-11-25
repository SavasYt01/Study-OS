# Study OS — geliştirme planı (Aşama 0 doğrulaması sonrası)

> Son düzeltme durumu (2026-11-25): SRS/yanlış defteri tutarlılığı, Planner zamanı ve form akışı, arşiv/silme ayrımı, durum adları, erişilebilirlik ve kullanıcıya gösterilen açıklamalara ek düzeltmeler yapıldı. Release build 0 uyarı/0 hata; testler ve canlı WPF smoke bu düzeltmelerden sonra çalıştırılmadı. Aşağıdaki doğrulama sayıları kendi tarihsel turlarına aittir.

Tarih: **2026-11-23**. Bu dosya, kullanıcı tarafından paylaşılan master prompt ve `PROJECT_AUDIT.md` bulguları temel alınarak güncellenmiştir. Mevcut kod yeniden yazılmayacak; çalışan akışlar korunarak eklemeli geliştirme yapılacaktır.

## 0. Ortak kararlar

- Mevcut sürüm: **0.7.0**, kod şeması: **v9**, branch: `main`. Güncel test sayısı aşağıdaki “Son doğrulama” kaydındadır. Üretim DB son salt-okunur kontrolde **v5**; migration yalnızca gerçek açılışta yedekli uygulanır. Haftalık planlama `e314064` ile `origin/main`'e push edildi; üretim DB'ye yazılmadı.
- Tek sürüm kaynağı: `StudyOS.App.csproj` → assembly → `AppVersionInfo`; Ayarlar ve pencere alt bilgisi bu değeri okur. Dokümanlar aynı değerle eşitlenir.
- SQLite migration yalnızca eklemeli olur; mevcut tabloda `DROP/DELETE/ALTER` yapılmaz. Her migration yedekli ve transaction içinde olur.
- Testler yalnızca geçici veritabanı kullanır. Üretim DB `C:\Users\Baris\AppData\Local\StudyOS\studyos.db` üzerinde test çalıştırılmaz.
- Gerçek WPF duman testlerinde `STUDYOS_DATABASE_PATH` ile izole DB kullanılır.
- Kullanıcı onayı olmadan commit, push, veri silme veya geri dönüşü zor işlem yapılmaz.
- Lisansı GPL-3.0, `NOASSERTION` veya belirsiz projelerden kod/içerik kopyalanmaz; yalnızca fikir düzeyinde referans alınır.
- Bir özellik; gerçek işlevi, DB kalıcılığı, hata yönetimi, UI erişimi, testi ve dokümantasyonu yoksa tamamlanmış sayılmaz.

## 0.1 Son doğrulama (2026-11-25 v9 kod turu; komutlar bu turda sırayla yeniden çalıştırıldı)

- P0/P1 korundu: dosya kilidi, WAL checkpoint, yıkıcı olmayan migration/restore, tek SRS kuralı, koruyucu seed, gerçek Genel Bakış ve ders/konu CRUD bu turda da geçti. Dosya kapısı yarışı `HEAD 8a28e40` içindeki `EnterExclusiveAsync` + `ExclusiveLease` ile kapalı: `Enter/EnterAsync` özel kilidi almadan sayacı artıramıyor; `MigrationTests.FileGate_ExclusiveLease_BlocksNewConnections_UntilReleased` ve `VersionOneMigration_BlocksNewConnections_DuringFileReplace` bu davranışı test ediyor. Yeni bağlantı, dosya değişimi bittikten sonra girebiliyor.
- P2 haftalık planlama tamamlandı: `planned_start` tarih, yeni `planned_time` (`HH:mm`) ve `priority` (`low/normal/high`) yan tabloda; saat yoksa “Saat belirtilmedi”. Haftalık gruplama, boş hafta/yükleme hatası durumları ve görev seçimi mevcut düzenleme akışına bağlandı.
- P2 süre doğruluğu: yalnızca tamamlanmış ve göreve bağlı oturumlar gerçekleşen dakikaya sayılır; aktif oturumlar ayrı gösterilir, bağlantısız oturumlar genel çalışma süresi kalır. Plan önerisi okunur; aynı günde yer yoksa gösterilen haftanın diğer günleri denenir. Yalnızca onaylanan seçimler tek transaction'da yazılır; ertelenmiş görev onayla birlikte `planned` olur, ret veya yazım hatası hiçbir görev tarih/saatini/durumunu değiştirmez. Hafta dışına taşıma önerilmez.
- P2 analiz/AI: haftalık metrikler, bağlı/bağlantısız oturum ayrımı ve metrik bazlı eşikler; AI niyet yönlendirmesi ve Türkçe `İ`/`i̇` normalizasyonu; genel plan yanıtı konu saymıyor. Seed uyarıları açılışta gösteriliyor.
- CI: workflow SDK pin’i `10.0.404` ile `global.json` uyumlu hale getirildi; canlı workflow sonucu kimlikli çalışma olmadan doğrulanmadı.
- Gerçek komut çıktıları (önceki turlar): `dotnet test --no-restore -c Release` → **177/177**. Bu sayım yeni yerel düzeltmelerden öncedir; bu düzeltmelerden sonra `dotnet build --no-restore --configuration Release` → **0 uyarı / 0 hata**, testler tekrar çalıştırılmadı. Üretim DB kullanılmadı.
- İzole WPF smoke: `STUDYOS_DATABASE_PATH=...\Temp\opencode\studyos_smoke_v9\studyos.db` ile onboarding atlandı, ana pencere ve “Çalışma Planım” menüsü açıldı; `HAFTALIK GÖRÜNÜM`, `PLANLANAN / GERÇEKLEŞEN`, `Öneri hazırla` görünür, `stdout`/`stderr` boş. Ayrı salt-okunur DB kontrolü: `schema_version=9`, v9 yan tabloları mevcut, `integrity_check=ok`, `foreign_key_check=0`, `app_errors=0`. Ekran görüntüsü: `...\studyos_smoke_v9\planner.png` (repo dışı geçici kanıt).
- Aşağıdaki bölümler tarihsel plan/kapanış kayıtlarıdır; “güncel” ifadeleri kendi tarihlerine aittir.

## 0.2 Açık ürün kararları (uygulanmadı; seçenekler ve etki)

Bu kararlar kodda değişiklik yapılmadan bekletiliyor; seçilmeden uygulanmaz.

| Karar | Şu anki davranış | Seçenekler | Etki / kısıt |
|---|---|---|---|
| Ön koşul grafiği | `topic_prerequisites` eklenmedi; konu ilerlemesi bağımsız. | (1) metadata olarak bırak; (2) eklemeli yan tablo + kullanıcı tanımlı kenarlar + döngü kontrolü; (3) dizi/anahtar tahmini. | (2) yeni migration, CRUD/UI ve silme bağımlılığı gerektirir; (3) yanlış ilişki riski nedeniyle önerilmez. İsim/dizi benzerliğinden otomatik ilişki kurulmaz. |
| Arşiv/geri alma öncesi durum ve bilinmeyen durum | v6 `topic_archive_states` kayıtlı eski durumu geri getirir; kayıt yoksa/boşsa sunum `not_started` kalır, sessiz normalizasyon yapılmaz. | (1) sunum fallback’i olarak bırak; (2) açık `unknown` seçeneği ekle, yalnızca yeni yazımlarda normalize et; (3) mevcut satırları geriye dönük doldur. | (3) kullanıcı verisini değiştirir, açık onay gerekir; (1) mevcut davranışı korur; (2) UI/validation ve migration etkileri vardır. |
| Profil kapsamı: filtreleme/kişiselleştirme | Kapsam yalnızca menü sırası, ilk ders tohumlaması ve onboarding doğrulamasını etkiler; “Tüm modüller” erişimi korunur. | (1) tercih olarak bırak; (2) açıkça kapalı bir filtre/öneri anahtarı; (3) sert filtre. | (3) kullanıcı içeriğini gizleyebilir; (2) seed ve rota önerilerini etkiler, varsayılan kapalı olmalı. Filtre/kişiselleştirme iddiası eklenmeden vaat verilmez. |
| Kullanıcı eşleştirmeleri ile konu ilerlemesi | `topic_content_links` CRUD metadata; Analytics içerik konularını birincil, kullanıcı konularını yedek kullanır; isim benzerliğiyle birleştirme yok, çoğa eşlemede çift sayım yok. | (1) birincil/yedek ayrımını koru; (2) kullanıcının açık eşleştirmesini analiz/AI metriğine tek sayım kuralıyla dahil et; (3) otomatik isim birleştirme. | (2) metrik tanımı ve testleri değişir; (3) yanlış birleştirme riski nedeniyle dışlanır. Mevcut eşleştirmeler silinmez. |
| Yeniden planlamada hafta sınırı | Öneri yalnızca açık olan haftanın 7 günü içinde aranır; aynı gün uygun yoksa diğer günler denenir, hafta dışına öneri çıkmaz. | (1) hafta içi aramayı koru; (2) takip haftasını da kapsayan pencere; (3) tarih kısıtı olmadan arama. | (2)/(3) öneri sonucu ekranda görünmeyen bir haftaya taşınabilir; hafta gezinmesi ve onay metni güncellenmelidir. (1) mevcut davranışı korur, kullanıcı haftayı değiştirip yeniden önizleyebilir. |

## 1. Kullanıcı öncelik listesinin güncel karşılığı

| Öncelik | Konu | Güncel durum | Yapılacak |
|---|---|---|---|
| P0 | Lisans/idAA kontrolü | ✅ Tamamlandı | 10 depo GitHub API ile yeniden doğrulandı; `developer-roadmap` tarihi 2026-11-23 olarak düzeltildi. Lisanssız/GPL kaynaklardan kod kopyalanmıyor. Tek seferlik araştırma notu 2026-11-25 doküman turunda kaldırıldı; karar özeti burada. |
| P0 | Sürüm tutarsızlığı | ✅ Tamamlandı | 0.7.0 tek kaynaktan okunuyor. Aşama 0'da `AppVersionInfo` eklendi; alt bilgi assembly'den bağlandı. Belgeler eşitlendi. |
| P0 | İlk açılış | ✅ Gerçek UI'da doğrulandı | Boş izole DB ile 6 adımlı sihirbaz tıklandı; profil + 19 ders oluştu, `onboarding_deferred=0`, `stderr` boş, ana pencere açıldı. |
| P1 | Konu yönetimi | ✅ Tamamlandı | Aşama 1'de bağımsız ders CRUD, gerçek `subject_id` seçimi, yumuşak arşivleme ve bağımlılık korumalı silme eklendi. |
| P1 | Dashboard | ✅ Güncellendi | Genel Bakış gerçek görev/ilerleme kayıtlarını okuyor; veri yoksa boş durum gösteriliyor. |

> Not: Kullanıcı değerlendirmesindeki “csproj 0.3.1 / alt bilgi v0.4 / v4 / 41 test” değerleri denetim anına aitti. 0.5.0 çalışması bunları çözmüş ve `2612eca` ile yayımlamıştır.

## 2. Aşama 0 — Güvenilirlik ve sürüm birliği

**Durum: ✅ Tamamlandı — 2 commit (`9b6175a`, `9f0eb9d`) ile `main`'e push edildi.**

- [x] Git branch, remote, status, commit geçmişi doğrulandı.
- [x] Solution/proje yapısı ve SDK doğrulandı.
- [x] Aşama 0 anı: `DatabaseSchema.CurrentVersion = 5`, üretim DB `schema_version=5`. Güncel kod şeması v9, üretim DB v5.
- [x] Build 0 uyarı/0 hata; test 50/50 (Aşama 0 anı).
- [x] Sürüm tek kaynağa bağlandı.
- [x] README/ROADMAP/CHANGELOG/YAPTIKLARIM/NEXT_STEP_PROMPT/PROJECT_AUDIT tutarlı.
- [x] Lisans/idAA doğrulaması yapıldı (tek seferlik not kaldırıldı).
- [x] Boş DB ile gerçek onboarding tamamlandı.
- [x] Üretim DB bütünlüğü ve yedek varlığı doğrulandı.
- [x] Yedekten geri yükleme akışı Ayarlar ekranında; doğrulama, koruyucu yedek ve otomatik geri dönüş testleri var.
- [x] Bu Aşama 0 değişiklikleri kullanıcı onayıyla commit/push edildi (`9b6175a`, `9f0eb9d`).

**Kabul ölçütleri:** gerçek build/test çıktısı, gerçek UI çıktısı, üretim DB salt-okunur doğrulama, belgeler arasında sürüm/şema/test tutarlılığı.

## 3. Aşama 1 — Ders ve konu sistemi

**Durum: ✅ Tamamlandı (A1–A6 çekirdeği). v6 ön koşul grafiği ayrı onayda bekliyor.**

- **A1:** Yeni `subjects` modülü ve “Derslerim” menü ekranı. Alanlar: ad, sabit kategori (`school/tyt/ayt/english/coding`), sıra, aktif/pasif. Varsayılan filtre `is_active = 1`; “Arşivli” kutusu arşivleri gösterir. Silme = `is_active = 0` (yumuşak); “Geri al” = `1`. Şema değişikliği yok.
- **A2:** `ModuleField.Lookup` + `FieldLookup` ile DB'den gerçek seçim. `learning.subject_id`, `planner.subject_id`, `questions/wrongbook.subject_id & topic_id` ve `learning.parent_topic_id` artık gerçek kayıt ID'sini seçer; serbest metin reddedilir. Sabit seçenekler (kategori, durum, doğru seçenek) de ComboBox'a çevrildi; diğer modüllerin serbest metin alanları korundu.
- **A3:** Dersler fiziksel silinmez. Konularda kalıcı silmeden önce alt konu, görev, oturum, yanlış defteri, soru, not ve kaynak bağımlılıkları sayılır; varsa silme engellenip açıklama gösterilir, varsayılan işlem `status = 'archived'` ile arşivlemedir. Üst konu seçiminde self/cycle kontrolü eklendi.
- **A4:** `SubjectTopicTests.cs` içinde 5 yeni test: CRUD+arşiv/geri al, ders silmenin konuları koruması, gerçek lookup/serbest metin reddi, bağımlılıklı konu silmesinin engellenmesi, yinelenen ders hatası. Mevcut 8 modül testi regresyon olarak geçti. Aşama 1 anında **55/55**, §6 A kapanışında **68/68**, son kod turunda **172/172** doğrulandı.
- **A5:** Izole `STUDYOS_DATABASE_PATH` ile gerçek WPF akışı: ders ekle → konu seçicisinde gerçek dersi gör → konu ekle → dersi arşivle → konunun korunduğunu gör. `stderr` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`. Kanıt: `docs/images/16-ders-yonetimi.png`, `17-konu-secimi.png`; v6 kapanış kanıtları `18-v6-baslangic.png`–`21-v6-tekrar-secenekleri.png`.
- **A6:** Aşama 1'de sürüm **0.6.0** idi; §6 A kapanışıyla **0.7.0** ve v6 belgelerle eşitlendi.

**Not:** `learning_review_items` tablosu `content_topics.stable_key` üzerinden bağlıdır; `topics.id` FK'sı yoktur. Bu nedenle konu silme kontrolü bu tabloyu kapsamaz; iki ilerleme evreni ayrımı Birleşik plan §6 D'de ele alınacaktır.

**Risk:** mevcut `subjects` ve `topics` verisi korundu; bu turda şema/migration değişikliği yapılmadı. `topics.subject_id` `ON DELETE CASCADE` olduğu için fiziksel ders silme UI'da yoktur.

## 4. Aşama 2 — Gerçek çalışma paneli ve planlama

**Durum: ✅ Tamamlandı (v9 haftalık planlama); 🟡 ürün kararı bekleyen genişletmeler.**

- Genel Bakış gerçek görev, ilerleme, tekrar ve çalışma oturumu kayıtlarını okuyor; veri yoksa boş durum gösteriliyor. Demo rozeti ve uydurma yüzde yok.
- Görevler: bugün listesi, tarih, isteğe bağlı `planned_time` (`HH:mm`), `priority` (`low/normal/high`), tahmini süre ve durum. Ertelenenler bugün listesinden çıkarılır; Planlayıcı modülündeki durum alanından `done` / `planned` yapılabilir. Saat belirtilmeyen görevde “Saat belirtilmedi” etiketi gösterilir.
- “Çalışma Planım” haftalık güne göre gruplanır; boş hafta ve yükleme hatası durumları, görev seçimiyle mevcut düzenleme akışı ve planlanan/gerçekleşen süre karşılaştırması vardır. Tamamlanmış bağlı oturumlar gerçekleşen dakikayı oluşturur; aktif oturumlar ayrı, bağlantısız oturumlar genel çalışma süresi olarak raporlanır.
- Okul saatleri/uygunluk blokları ve `dailyTargetMinutes` çakışma bilgisi **okunur**; “Öneri hazırla” yalnızca önizleme üretir, DB yazmaz. Aynı günde uygun saat yoksa gösterilen haftanın diğer günleri yakınlığa göre denenir; öneri yeni gün/saati açıkça gösterir. Kullanıcının seçip onayladığı öneriler tek transaction'da yazılır; ertelenmiş görev onayla birlikte `planned` olur, ret veya yazım hatası hiçbir görev tarih/saatini/durumunu değiştirmez. Hafta dışına öneri çıkmaz (bkz. §0.2).
- Genel Bakış görevleri saat/önceliğe göre sıralar, “Bu görevle oturum” eylemiyle ilgili oturum bağlantısı `study_session_task_links` üzerinden kurulur; ikinci bir oturum açılmaz.
- Çalışma oturumu başlat/bit düğmesi gerçek kayıt yazıyor ve yerel saatle süre hesaplıyor.
- Ayrı ürün kararı bekleyenler: ön koşul grafiği, arşiv/geri alma bilinmeyen durum politikası, profil kapsamına göre içerik filtreleme/kişiselleştirme ve eşleştirmelerin ilerleme metriklerine dahil edilmesi (bkz. §0.2).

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

**Durum: ✅ Ana akış / 🟡 grafikler.**

- Net hesabı korunacak: `doğru − yanlış/4`.
- Ders/konu bazlı netler, haftalık/aylık gelişim, deneme karşılaştırması, doğru/yanlış/boş dağılımı ve grafikler.
- Yetersiz veri varsa kesin başarı tahmini gösterilmeyecek.
- Optik okuma ana uygulamaya alınmayacak; önce manuel giriş güvenilirliği.

## 8. Aşama 6 — İngilizce ve C# eğitimi

**Durum: ✅ Ana akış (A1 / C# başlangıç) / 🟡 genişleme.**

- A1'den başlayan kelime, dil bilgisi, örnek cümle, okuma, alıştırma, mini test ve tekrar kartları.
- Dinleme yalnızca doğrulanmış dış kaynak bağlantısı; mikrofon/konuşma tanıma varmış gibi gösterilmeyecek.
- C# rotası: değişken → OOP → LINQ → dosya → SQLite → WPF/MVVM; her konuda açıklama, satır satır kod, alıştırma ve mini proje.
- Kullanıcı kodu ana süreçte çalıştırılmayacak; güvenli sandbox olmadan kod laboratuvarı eklenmeyecek.

## 9. Aşama 7 — Kaynaklar, AI ve dağıtım

**Durum: 🟡 Kısmen — geri yükleme tamamlandı; uzak AI, güvenli anahtar ve paketleme bekliyor.**

- Kaynak kataloğu: lisans, atıf, son doğrulama, erişim türü; doğrulanmamış kaynağa “ücretsiz” etiketi yok.
- Microsoft Learn, Exercism, Anki ve CC-BY kaynaklar değerlendirilecek; telifli içerik kopyalanmayacak.
- İsteğe bağlı çevrim içi AI, DPAPI/Credential Manager ile güvenli anahtar; temel uygulama internetsiz çalışmaya devam edecek.
- Sürümleme ve Windows kurulum paketi (geri yükleme arayüzü tamamlandı).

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

1. **İki ayrı konu/ilerleme evreni var.** Denetim anında Dashboard/Analiz eski `topics` tablosunu okuyordu. Güncel durum: Analiz `Konu` metriğini `content_topics`/`topic_progress` üzerinden hesaplıyor, `topics` yalnızca içerik konusu yoksa kullanılıyor; `topic_content_links` kullanıcı kontrollü eşleştirme sağlıyor. Otomatik 1:1 eşleme yok, iki evren ayrı kalmaya devam ediyor.
2. **Ders ID'si elle giriliyor.** Ders CRUD/gerçek seçim bulunmadığından kullanıcı yanlış ID yazabiliyor. Konu, görev, soru ve yanlış kayıtları aynı ders/konu seçicilerini kullanmalı; dersin kategorisi/aktif durumu filtrelenmeli.
3. **Analiz yüzdeleri başarı ölçüsü değil.** Ders sayısı × 5, konu sayısı × 4, deneme × 10 ve bekleyen yanlış × 8 gibi değerler ProgressBar'a veriliyor. Bunların hedef/başarı oranı anlamı yok; ayrıca bekleyen tekrar sayısı yükseldikçe çubuk büyüyor. Sayımlar sade sayı gösterilmeli; gerçek oranlar açık pay/payda ve zaman aralığıyla hesaplanmalı.
4. **“Yeterli veri” eşiği ham kayıt sayıyor.** Beş ders kaydı tek başına analiz ekranını seyrek veri uyarısından çıkarabilir. Yeterlilik metriğe göre tanımlanmalı (ör. deneme trendi için birden fazla tarihli deneme, doğruluk için asgari cevap sayısı).
5. ~~**Dashboard checkbox'ları yalnızca demo belleğini değiştiriyor.**~~ **Güncel:** Genel Bakış gerçek `study_tasks` kayıtlarını okuyor; checkbox `done` / `planned` durumunu SQLite'a yazıyor. Ertelenen görevler bugün listesinde görünmüyor; Planlayıcı modülündeki durum alanından değiştirilebiliyor.
6. ~~**Profil kapsamı gezinmede uygulanmıyor.**~~ **Güncel:** kapsam menü önceliğini, ilk ders tohumlamasını ve onboarding doğrulamasını etkiliyor; tüm modüller “Tüm modüller” ile erişilebilir. İçerikte filtreleme/otomatik kişiselleştirme yok; bu bir ürün kararı olarak açık bırakıldı.

### P1 — Hata yakalama ve yedek güvenliği

1. **Bazı ViewModel async komutları hata mesajı üretmiyor.** `LearningHubViewModel` ve `ResourceCatalogViewModel` servis hatalarını genel kullanıcı mesajına çevirmiyor. Quiz, tekrar, kaynak açma/favori, filtre ve yükleme akışlarında hatalar ekrana yazılmalı, gerekiyorsa `app_errors`'a kaydedilmeli; komut tekrar denenebilir kalmalı.
2. **Takipsiz async yenilemeler var.** Navigasyon ve quiz callback'lerinde `_ = ...Async()` kullanılıyor. Bunların hepsi kendiliğinden hata değildir; ancak UI güncellemesi veya veri okuması başarısız olduğunda görev beklenmiyor. Gerekli yerlerde `Func<Task>` kullanıp await et; navigasyon için yükleniyor durumu/iptal belirle.
3. **Yedek adı saniye hassasiyetinde.** Aynı saniyedeki iki yedek aynı dosya yolunu üretip ikinci işlemi başarısız kılabilir. Milisaniye/benzersiz ek ya da çakışmada yeni ad kullanılmalı.
4. **Yedek doğrulama/geri yükleme yok (denetim anı).** O dönem önerilen `integrity_check`, yedek/şema doğrulaması, koruyucu yedek ve geri dönüş planı sonraki kod turunda uygulandı; ayrıntılar `CHANGELOG.md` içinde.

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
- ✅ Güncel: Genel Bakış gerçek görev/tekrar/hedef verisine bağlandı; demo rozeti ve uydurma yüzde kaldırıldı.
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
- `StudyTask` / `SubjectProgress` modelleri denetim anında örnek dashboard'u besliyordu; güncel durumda Genel Bakış gerçek repository akışından okuyor ve demo-only davranış kaldırıldı.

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

**A1 kapanış kararı:** 1–8 kapatıldı; A1 tamamen gözden geçirilmiş kabul edilir. v0.7.0 / v6 çalışması sonraki kod turunda `8a28e40` ile push edildi.

## 15. v0.7.0 / v6 kapanış kaydı (2026-11-24)

- **Kapsam:** yalnızca Birleşik plan §6 A (veri/tekrar doğruluğu) ve §14/A1 kapanış maddeleri. `topic_prerequisites` / ön koşul grafiği bu turda **eklenmedi**, ayrı onay bekliyor.
- **Şema:** `DatabaseSchema.Version6 = 6`, `CurrentVersion = 6`. Eklemeli tablolar: `topic_archive_states`, `question_error_review_links`, `legacy_review_schedule`. v1–v5 tablolarına `DROP/DELETE/ALTER` yok. Migration yedek (`VACUUM INTO`), transaction, `integrity_check`, `foreign_key_check` ve satır sayısı doğrulaması korundu; v5→v6, v4→v6, v2/v3→v6 ve yeni DB yolları test edildi.
- **SRS:** `is_mastered=1` = açık hata kapandı; `due_at` sonraki bakım tarihi. `GetDueReviewsAsync` tüm `due_at <= now` satırlarını döndürüyor; `learned` yalnızca açık hata yoksa mümkün. Merdiven `[1, 3, 7, 14, 30]` sabit.
- **Yazım bütünlüğü:** quiz cevabı, `topic_progress`, SRS kaydı, hata nedeni ve yanlış defteri güncellemesi paylaşılan connection/transaction içinde; hata durumunda tümü geri alınıyor. Yanlış defteri eşlemesi `question_text` yerine `question_error_review_links.review_item_key` kullanıyor.
- **UI:** gerçek seçenek metinleri, `FeedbackIsError` renkli/erişilebilir geri bildirim, eski+yeni kuyrukta birleşik derecelendirme, onaylı silme, arşiv/geri al durum koruması, 7 bağımlı lookup, ComboBox kontrastı ve liste yenilemesinde seçim kaybına karşı regresyon düzeltmesi.
- **Doğrulama:** `dotnet clean` → `build --no-restore -c Release` → `test --no-restore -c Release` sırayla; build 0 uyarı/0 hata, test **68/68**. İzole WPF smoke `STUDYOS_DATABASE_PATH` ile, `stderr`/`stdout` boş, `app_errors=0`, `integrity_check=ok`, `foreign_key_check=[]`, `schema_version=6`, 38 tablo, WAL. Kanıt: `docs/images/18-v6-baslangic.png`–`21-v6-tekrar-secenekleri.png`.
- **ENV-1:** `STUDYOS_DATABASE_PATH` yönlendirmesi gerçek WPF çalıştırmasında doğrulandı; smoke yalnızca `%TEMP%\opencode\studyos_v6_isolated` altındaki DB'ye yazdı. Üretim DB `C:\Users\Baris\AppData\Local\StudyOS\studyos.db` bu turda salt okundu/yazılmadı, v5/WAL durumunda kaldı.
- **Dağıtım (bu tur için):** commit/push kullanıcı onayı olmadan yapılmadı; onay sonrası normal `git push origin main` planlandı (force push/tag/public release yok). Sonraki kod turu bu planla `8a28e40` olarak push edildi.

# Ek Aşamalar — İkinci Copilot taramasının bulguları

Aşağıdaki maddeler önce v8 kaynak kodunda yeniden doğrulandı, ardından bu oturumda uygulandı; v9 turunda planlama, süre karşılaştırması ve metrik eşikleri genişletildi. Önceki planda bulunan migration, restore, seed, SRS, Dashboard/Analytics, UI, doküman ve test işleri geçerliliğini korur.

**Durum özeti (2026-11-25, kanıtları `CHANGELOG.md` “Ek Aşamalar kapanışı” bölümünde):**

| Madde | Durum |
|---|---|
| A1/A4 manuel kayıt çizelgesi ve ustalık geri dönüşü | Düzeltildi + test boşluğu kapandı; v6 migration backfill'inde eski SRS bağlantılı kayıtlar için ikinci `legacy:` satırı olasılığı açık |
| B1/B2 AI/Analytics içerik konusu ve niyet önceliği | İngilizce niyet önceliği ve matematik/TYT/AYT/yazılım konu sayımı düzeltildi; genel plan yanıtı konu saymıyor |
| B3 ortak pending-review sayımı | Düzeltildi (önceki tur) + test boşluğu kapandı |
| B4 çalışma oturumu akışı | Düzeltildi + test boşluğu kapandı |
| B5 ertelenen görev | Bugün listesinden çıkarıldı; Planlayıcı durum alanından tamamlanabiliyor; Dashboard checkbox'ı ertelenen satırı göstermez |
| C1/C2 profil vaatleri ve kullanım saatleri | Kısmen: kapsam menü sırası + ilk ders tohumlaması + onboarding doğrulaması; otomatik planlama/uygunluk saati kullanımı ve içerik filtreleme ürün kararı bekliyor |
| D1/D2 `topic_content_links` kullanıcı faydası | Bilinçli olarak ertelendi (CRUD/FK korundu) |
| D3 yerel tarih varsayılanı | Düzeltildi + test boşluğu kapandı |
| E son doğrulama | Kod turunda 172/172; CI canlı çalışması doğrulanmadı |

Aşağıdaki maddelerin kendi metinleri denetim bulgusu olarak korunmuştur; uygulama kanıtı yukarıdaki tablo ve değişiklik günlüğündedir.

## Öncelik A — Manuel tekrar kayıtları ve kuyruk tutarlılığı

### A1. Yeni yanlış defteri ve kelime kartı kayıtlarını tekrar kuyruğuna ekle

`ModuleViewModel.InsertCurrentRecordAsync` yalnızca `question_errors` veya `flashcards` kaydı ekliyorsa, yeni kayıt `legacy_review_schedule` içine yazılmıyor demektir. `EducationContentService.GetDueReviewsAsync` legacy kayıtları bu çizelgeyle birleştirdiği için yeni manuel kayıtlar İçerik Merkezi tekrar listesinde görünmeyebilir.

Uygulama:

1. `wrongbook` ve `english` modüllerinin ekleme, güncelleme, arşivleme ve silme akışlarını ayrı ayrı incele.
2. Yeni yanlış/kart DB kaydı oluşturulduktan sonra gerçek yeni `id` değerini al.
3. Aynı transaction içinde `legacy_review_schedule` satırını yaz:
   - kaynak tablo ve yeni kayıt ID’si,
   - `is_open`,
   - ilk `due_at`,
   - `interval_days`.
4. İlk tekrar tarihinin ve açık/kapalı değerinin ürün anlamını belirle; quiz wrongbook akışıyla aynı davranışı kullan.
5. Kullanıcı kaydı düzenlerse kaynak kayıtla çizelge aynı transaction içinde güncellensin.
6. Kullanıcı ustalığı geri alırsa schedule tekrar açık hâle gelsin; kullanılacak yeni tarih politikasını açıkça belirle.
7. Kayıt silinir/arşivlenirse schedule artığı kalmasın. Kaynak tabloda cascade yoksa çizelgeyi transaction içinde açıkça temizle.
8. Bir adım başarısız olursa ana kayıt veya schedule tek başına kalmamalı.

Testler:

- Manuel yanlış ekle → due listesinde görünür.
- Manuel kelime kartı ekle → due listesinde görünür.
- Ustalaşılmamış kaydı ustalaşıldı yap → queue davranışı tanımlı ve doğru.
- Ustalaşıldı kaydı tekrar açık yap → yeniden queue’da görünür.
- Kaynak kayıt güncelleme/silme/arşivleme → schedule senkron.
- Transaction ortasında hata → kaynak ve schedule birlikte rollback.

### A2. Yeni ve legacy tekrar durumunun tek kuralını tanımla

`learning_review_items`, `question_errors`, `flashcards` ve `legacy_review_schedule` birlikte kullanılıyor. Tüm ekranlar aynı “bekleyen tekrar” tanımını kullanmalı.

- Ortak bir review-query/service metodu oluştur.
- Learning Hub, Analytics, AI öğretmeni ve “konuyu öğrenildi işaretle” koruması aynı veri kuralına bağlansın.
- Yeni quiz kaydı, manuel yanlış, kelime kartı ve legacy backfill senaryolarını ayrı test et.
- Kayıtlar birden fazla kaynakta temsil ediliyorsa çift saymayı önle.
- Konuyla ilişkilendirilemeyen manuel yanlış kaydının konuya özel guard’ı nasıl etkileyeceğini açıkça belirle; ilişki yoksa yanlış konuyu engelleme.

### A3. Doğru retry SRS aralığını ve geçmişini normalleştir

`MasterReviewItemAsync` doğru retry’de sabit `repetitions=4` ve `interval_days=30` yazıyorsa normal `ReviewSchedulingService.Schedule(...)` kuralından neden ayrıldığını belirle.

- Ürün kuralı kalite 3 ise Schedule üzerinden mevcut tekrar sayısıyla hesapla.
- Özel “öğrenildi, bakım tekrarı 30 gün sonra” kuralı isteniyorsa bunu ayrı ad ve davranışla belirt; normal kalite puanlaması gibi gösterme.
- `learning_review_events`, `review_history`, `last_quality`, `last_reviewed_at`, `due_at` ve bağlı legacy kaydın tutarlılığını sağla.
- Kalite 0’ın `NULL` gibi görünmesi sorununu da test kapsamına ekle.

### A4. Ustalık geri alınırken legacy schedule’ı aç

`ApplySpacedRepetition` yalnızca `is_mastered=1` olduğunda schedule yazıyorsa `1 → 0` değişikliği çizelgeyi eski kapalı durumunda bırakabilir.

- Ustalık hem açılırken hem kapanırken schedule’ı senkronize et.
- Ustalık geri alınırken kayıt `is_open=1` olmalı ve yeni due tarihi belirlenen politikaya göre ayarlanmalı.
- Güncelleme ve schedule yazımı aynı transaction’da olmalı.
- UI başarı mesajını ancak iki yazım da başarılıysa göster.
- `1 → 0`, `0 → 1`, aynı değeri yeniden kaydetme ve hata senaryolarını test et.

## Öncelik B — Analiz, Dashboard ve AI öğretmeni aynı veriyi kullansın

### B1. Analytics içerik merkezi ilerlemesini de hesaba katsın

`AnalyticsViewModel` yalnızca `topics` ve `topics.mastery_percent` okuyorsa, yalnızca `content_topics`/`topic_progress` kullanan öğrenci analizde eksik veya sıfır değer görebilir.

- Önce v8 `topic_content_links` ilişkisinin bu iki evreni bağlamak için nasıl kullanılacağını belirle.
- Açık eşleştirme varsa analytics’te ilgili kullanıcı konusu ve içerik konusunu nasıl sayacağını tanımla.
- Çoktan-çoğa eşleşmede aynı konuyu iki kez sayma.
- Eşleştirilmemiş içerik konularını kaybetme; “eşleşmiş kullanıcı konuları” ile “içerik kataloğu ilerlemesi”ni gerekirse ayrı metrik göster.
- Dashboard, Analytics ve AI aynı ilerleme tanımlarını kullanmalı.

Testler:

- Sadece `topics` verisi olan profil.
- Sadece `content_topics`/`topic_progress` verisi olan profil.
- Açık eşleştirmeli kayıt.
- Eşleşmemiş kayıt.
- Çoktan-çoğa eşleşmede duplicate sayım.

### B2. AI öğretmeninin verisini ve niyet sınıflandırmasını düzelt

`AiTutorViewModel.BuildOfflineAnswerAsync` eski `topics` ve `question_errors` sayılarını kullanıyorsa İçerik Merkezi kayıtları veya legacy queue görünmeyebilir.

- Konu sayısını ortak ilerleme sorgusuna bağla.
- Bekleyen tekrar sayısını ortak review service’inden al.
- İstek metnini önce bir niyet sınıfına ayır; sonra yanıt üret.
- “İngilizce kelime tekrarı” hem İngilizce hem tekrar kelimesi içerdiğinde hangi yanıtın seçileceği açık olmalı. İngilizce kart niyetini tekrar genel yanlış defteri dalından önce doğru yakala.
- Türkçe karakter normalizasyonunu değerlendir (`yanlış`, `ingilizce`, `İngilizce` gibi yazımlar).
- Her niyetin örnek cümlelerini ve karışık anahtar sözcük durumlarını test et.
- AI önerisindeki durum adı gerçek durum sözlüğüyle eşleşsin; `studying` gibi geçersiz/başka modelden gelen değerleri önermesin.

### B3. Analiz seyrek veri kuralını metrik bazında uygula

Mevcut kod 5 görev, 10 soru denemesi ve 2 denemeyi aynı anda istiyorsa kullanıcı çok çalışmış olsa bile “yeterli veri yok” uyarısı kalabilir.

- `IsLoading` ile `IsSparse` ayrı durumlar olsun.
- Her metrik/öneri kendi veri eşiğini kullansın.
- Sınav kaydı olmayan kullanıcının soru doğruluğu metriği gösterilebilsin.
- Örneklem yetersiz olan metrik için yalnızca o metriğe uyarı göster.
- Kesin öneri üretmek için hangi veri gerektiğini kullanıcıya açıklayan metin ekle.
- Sadece içerik merkezi kullanan öğrenci için de doğru analiz davranışını test et.

### B4. Dashboard çalışma oturumu kartını gerçek akışa bağla — tamamlandı (2026-11-25)

Dashboard `study_sessions` okuyor; uygulamada bu tabloya kayıt oluşturan gerçek kullanıcı akışı yoksa kart normal kullanımda boş kalır.

Birini uygula:

1. Kullanıcının başlatıp bitireceği çalışma oturumu akışı ekle; süreyi ve ilgili konu/görev bağlantısını güvenli şekilde kaydet.
2. Bu özellik mevcut kapsamda değilse çalışma ritmi kartını kaldır veya kullanıcı tarafından gerçekten girilen mevcut bir metriğe dönüştür.

Durum: Dashboard oturumu başlatır/bitirir; tamamlanan süre ile açık oturum ayrılır ve devam eden oturum başka göreve sessizce aktarılmaz. `DashboardTests` bu akışı doğrular.

Testler (tamamlandı):

- Oturum başlat, tamamla, yeniden aç ve kaydın durduğunu doğrula.
- Uygulama kapanması/iptal durumundaki yarım oturum politikasını belirle.
- Bugünün yerel takvim günüyle oturum sayımının UTC nedeniyle kaymadığını doğrula.

### B5. Ertelenmiş görevleri koru — tamamlandı (2026-11-25)

- Dashboard’da `postponed` görevlerin “kalan iş” ve tamamlanma oranına dahil edilip edilmeyeceğini belirle.
- Checkbox tıklaması `postponed` durumunu `planned` veya `done` yapıp ertelemeyi silmemeli.
- Erteleme ayrı eylem/durum olarak kalmalı veya ertelenen kayıtlar bugünkü görev listesinden filtrelenmeli.
- DB yazımı başarısız olduğunda checkbox UI’ı geri alınmalı.
- Ertelenen görevlerin bugünkü listeden çıkarılması ve durumlarının korunması `DashboardTests` ile doğrulanır.

## Öncelik C — Profil ve kurulum vaatleri

### C1. Okul ve uygunluk saatlerinin gerçek kullanımını belirle

Onboarding “plan bu saatleri temel alacak, okul saatlerine rastgele görev yazmayacak” diyorsa ama planlayıcı yalnızca manuel tarih/süre CRUD yapıyor ve `study_availability` okumuyorsa bu vaat karşılanmıyor.

- Bu slotların gerçekten otomatik planlamada kullanılıp kullanılacağını belirle.
- Kullanılacaksa plan üretimini uygunluk saatleri ve okul bloklarıyla sınırla; çakışmaları test et.
- Yakın zamanda kullanılmayacaksa metni “planlama tercihleri olarak saklanır, otomatik planlamada henüz kullanılmaz” diye düzelt veya alanları isteğe bağlı ayrı ayarlara taşı.
- Kullanılmayan veriyi “planlayıcı kullanıyor” diye sunma.

### C2. İngilizce seviyesi, yazılım hedefi ve AYT seçimlerini gerçek davranışla eşleştir

- `EnglishLevel`, `CodingGoal`, `ScopeAyt` alanlarının nerede okunduğunu haritala.
- İngilizce seviyesi gerçekten rota/kaynak/öneri filtrelemiyorsa kurulumdaki vaat ve açıklamayı düzelt veya filtrelemeyi uygula.
- Coding goal seçimi rotayı değiştirmiyorsa bunu açıkça bildir; mevcut katalogda yalnızca C# başlangıç içeriği varsa hedef seçimini gereksiz seçeneklerle yanıltıcı yapma.
- AYT seçimi menüde İçerik Merkezi’ni öne çıkarıyor ancak katalogda AYT rotası yoksa bunu kullanıcıya belirt veya uygun katalog ekle.
- Profil kapsamı menüde “öncelik” mi, “içerik filtresi” mi netleştir; tüm modüller erişimini koru.
- Her profil alanı için “saklanıyor”, “menüyü sıralıyor”, “seed’i filtreliyor” veya “öneri üretiyor” davranışını dokümante et.

## Öncelik D — Konu eşleştirme, eski metotlar ve tarih

### D1. Konu eşleştirme modülüne görünür kullanıcı faydası kazandır

`topic_content_links` yalnızca eklenip listeleniyorsa ve diğer ekranlar okumuyorsa:

- Eşleştirmenin bugün hangi işlemi mümkün kıldığını arayüzde açıkça anlat.
- İlk entegrasyon olarak Analytics/Dashboard’da eşleşen iki konu evrenini kontrollü bağla veya modülü metadata yönetimi olarak açıkça etiketle.
- Eşleme olmadan isimden otomatik ilişki üretme.
- Eşleme silme ve çoktan-çoğa sayımın etkisini test et.

### D2. Eski topic-geneli ilerleme metotlarını ayır veya kaldır ✅ Tamamlandı

Eski topic-geneli video/alıştırma işaretleme servis metotları üretim arayüzünde kullanılmıyordu. Video ve alıştırma test akışı da yeni kaynak/alıştırma kimlikli yazım yoluna taşındı; iki ayrı ilerleme otoritesi bırakılmadı.

- `MarkVideoWatchedAsync` ve `MarkExerciseSolvedAsync` kaldırıldı; testler `SetResourceWatchedAsync` / `SetExerciseSolvedAsync` kullanıyor.
- Legacy bayraklar yalnızca backfill ve eski verinin okunması için korunuyor; yeni UI yazımları bunları güncellemiyor.

### D3. Deneme tarihi varsayılanını yerel günle başlat

`ModuleCatalog` varsayılan `exam_date` değerini `DateTime.UtcNow` ile kuruyorsa Türkiye’de yerel gün ile UTC günü farklı olduğunda tarih önceki gün görünebilir.

- Takvim günü alanı için yerel gün/`DateOnly` kullan.
- Gerçek zaman damgalarını UTC saklama kuralını değiştirme.
- UTC gününün henüz değişmediği Türkiye akşam saatleri için test ekle.
- Kullanıcının seçtiği tarihi kayıt ve liste sıralamasında aynı gün göster.

## Öncelik E — Son doğrulama

- Bu ek maddeleri mevcut v9 kod tabanında önce testle yeniden doğrula.
- İlgili yeni testleri izole DB’de ekle.
- Release build ve tüm testleri çalıştır; test sayısını sadece gerçek çıktıdan yaz.
- WPF smoke içinde manuel yanlış/kart eklemenin tekrar listesinde görünmesini, Analytics ve AI sayılarının ortak kaynak kullanmasını, ertelenmiş görev davranışını ve profil vaatlerini doğrula.
- Üretim DB’sine yazma; hash’in aynı kaldığını salt okunur kontrolde doğrula.
- Dokümanlardaki v6/68/50 test ve restore “planlandı” çelişkilerini tek seferde düzelt; tarihsel changelog kayıtlarını silme.
- Son raporda her madde için “düzeltildi”, “test boşluğu kapandı”, “ürün kararı gerekiyor” veya “bilinçli olarak ertelendi” durumunu ve kanıtını belirt.
- Commit veya push yapma.

### Ek Aşamalar sonucu (2026-11-25)

- Exclusive gate: `EnterExclusiveAsync` + `EnterAsync` + 5 yeni test; migration/restore swap'leri kilit altında.
- Manuel yanlış/kart: insert/update/delete aynı transaction, `1 → 0` yeniden açılır, SRS bağlantılı kayıtta çift kuyruk yok; 7 yeni test.
- Dashboard: gerçek oturum aç/bit butonu ve yerel saat kaydı; postponed görev gizlenir ama DB'de korunur; 2 yeni test.
- AI/Analytics/tarih: İngilizce niyet önceliği, `content_topics` sayımı, çift sayımsız ilerleme, yerel `exam_date`; 3 yeni test.
- Gerçek doğrulama (v9 kod turu): temiz build 0/0, `dotnet test --no-restore -c Release` → 172/172; izole WPF smoke v9, planner ekranı açıldı, `integrity_check=ok`, FK 0, `app_errors=0`, v9 yan tabloları mevcut; üretim DB hash’i değişmedi. Bu çalışma daha sonra `e314064` ile `origin/main`'e push edildi.
