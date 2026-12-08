# STUDY OS — UI PREMIUM POLISH PLAN (Aşama 2 Promptu)

**Temel:** UI_RECONNAISSANCE_REPORT.md + kullanıcı kararları.
**Kimlik kuralı:** Mevcut koyu lacivert-mor palet (`#0B0D17`/`#141929`/`#8B7CFF`)
**değiştirilmez.** Theme.xaml token sistemi genişletilerek kullanılır; ham renk/boyut
yazılmaz. Mevcut MVVM yapısı, navigasyon anahtarları ve çalışan akışlar korunur.

**Kullanıcı kararları:** Premium Polish · generic modüller kart-tabanlı ·
ferah/minimal yoğunluk · geçiş animasyonu + işlem geri bildirimi + zengin sidebar/header.

---

## İş paketleri (sırayla, her paketten sonra build + 388 test)

### P1 — Ölçü standardı (temel)
1. `Theme.xaml`: alt tipografi sadeleşir — Caption 10.5, Small 11.5, Meta 11
   kullanımları Label(12)/Caption(10.5)'a toplanır; BodyCompact kademeli emekliye.
2. Şablonlardaki sabit 10/11 radius'lar `RadiusSmall/Medium`'a bağlanır;
   kart içi satır arka planları tek `RadiusSmall` standardına çekilir.
3. **MaxWidth standardı:** içerik StackPanel'leri için `ContentMaxWidth` (1080)
   token'ı; Dashboard, Analytics, LearningHub, WrongBook buna bağlanır
   (CourseCenter'ın 980'i de bu token'a geçer). 1920'de yayılma biter.

### P2 — Generic modüllerin kart-tabanlı listesi
4. `ModuleView.xaml` liste şablonu: satır tablosu → **kart satırları**
   (Surface zemin, RadiusSmall, ikon rozeti, başlık + Detail metni ikinci satır,
   sağda düzenle/sil/arşiv aksiyonları). `ModuleCatalog` tanımlarındaki Display/Detail
   metinleri aynen kullanılır — iş mantığına dokunulmaz.
5. Boş liste durumları kontrolün `EmptyState`'ine bağlanır (inline caption'lar kaldırılır).
6. Filtre satırı gruplanır: arama + birincil filtre üst sırada, kalan filtreler
   "Filtreler" aç/kapa bölmesinde (dar ekranda otomatik kapalı başlar).

### P3 — Geçiş animasyonu + geri bildirim
7. MainWindow içerik alanına 200ms fade geçişi (OpacityAnimation, düşük maliyet;
   mevcut `CurrentPage` atamasına dokunmadan content host üzerinde).
8. İşlem geri bildirimi: küçük **inline onay şeridi** (SectionCard altına, 3 sn
   otomatik kaybolan SuccessBrush satırı). Pilot: Planner, WrongBook, CourseCenter.
   Yeni MessageBox kullanımı eklenmez; mevcut MessageBox'lar InlineError'a taşınır.

### P4 — Sidebar/header zenginliği (1920 odaklı)
9. Sidebar genişletilmiş modda (>1600 DIP): logo altına profil özeti satırı
   (ad + kapsam etiketi zaten var → StatCard benzeri mini ilerleme kartı eklenir,
   DashboardViewModel'den mevcut gerçek veriyle beslenir; sahte veri yok).
10. Header: sağ tarafa mevcut `ScopeLabel` + bugünün tarihi; kompakt modda gizlenir.

### P5 — Doğrulama
11. Release build 0/0 + tüm testler + XAML yükleme testlerine yeni şablonlar.
12. UI_UX_AUDIT kontrol listesiyle manuel ekran turu talimatı kullanıcıya bırakılır.

## Kesin yasaklar
- Palet/renk değerlerini değiştirmek; yeni NuGet; navigasyon anahtarı eklemek/silmek;
- animasyonu 200ms üstüne çıkarmak; sahte istatistik; audit'te düzeltilen bağlantıları
  geri bozmak; commit/push (kullanıcı onayı olmadan).
