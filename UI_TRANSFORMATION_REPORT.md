# UI TRANSFORMATION REPORT — Premium Polish 2.0 (Aşama raporu)

**Durum:** Faz 1 (Design System) + Faz 2 (Main Shell) çekirdeği uygulandı.
**Doğrulama:** Debug+Release build 0 uyarı / 0 hata; 388/388 test geçti.

## Yapılan değişiklikler

| # | Değişiklik | Dosya | Neden |
|---|---|---|---|
| 1 | `ContentMaxWidth` (1080) token'ı eklendi | Resources/Theme.xaml | 1920+ ekranlarda metin ağırlıklı ekranların kontrolsüz yayılmasını önlemek |
| 2 | Dashboard, Analytics, WrongBook kök içeriklerine MaxWidth bağlandı | DashboardView/AnalyticsView/WrongBookView.xaml | Geniş ekranda satır uzaması (UI-P03) |
| 3 | Header sağ tarafına profil kapsamı pill'i eklendi (kompakt modda gizli) | MainWindow.xaml | Kullanıcı kararı: zengin header; bağlam her zaman görünür |
| 4 | Sayfa geçişinde 150ms fade | MainWindow.xaml.cs + PageHost adı | Kullanıcı kararı: geçiş animasyonu; QuadraticEase, düşük maliyet |
| 5 | ModuleView liste satırları kart görünümüne geçti (Surface + RadiusSmall) | ModuleView.xaml | Keşif bulgusu UI-P04: 5 generic modülün "tablo estetiği" |
| 6 | ModuleView sağ form kartına MaxWidth 1040 | ModuleView.xaml | 1920'de formun aşırı genişlemesi |
| 7 | Resource Catalog gelişmiş filtreleri (Dil/CEFR/Tür/Erişim) katlanır panele alındı + "Gelişmiş filtreler" düğmesi | ResourceCatalogView.xaml + ViewModel (`ShowAdvancedFilters`, `ToggleAdvancedFiltersCommand`) | Keşif bulgusu UI-P07: filtre yoğunluğu; birincil filtreler (Ara/Ders/Konu/Sınav) hep görünür |

## Korunanlar (bilinçli olarak dokunulmadı)

- Lacivert-mor paletin tüm değerleri (`#0B0D17` … `#F87171`) — birebir aynı.
- Sidebar grup yapısı, 19 navigasyon hedefi, aktif indikatör — değişmedi.
- Tipografi token değerleri: `DesignTokenTests` envanteriyle kilitli (16 kademenin
  sadeleştirilmesi ayrı, test güncellemeli bir aşamada yapılmalı — bkz. aşağıda).
- Tüm iş mantığı, servisler, veritabanı, navigasyon anahtarları.

## Bilinen sınırlar / kalan iş

1. **Tipografi sadeleştirmesi** yapılmadı: 10.5–12.5 arası kademeler yerinde duruyor;
   kaldırma işlemi `DesignTokenTests` envanterini de güncellemeyi gerektirir.
2. **Şablon içi sabit 10/11 radius** değerleri yerinde (UI-P02) — button şablonlarında
   görsel kimliğin parçası; değişim tüm ekranlarda piksel farkı yaratır, tek başına
   deneme yerine tam aşamada yapılmalı.
3. **Inline onay şeridi** yalnızca zaten olan StatusMessage alanlarıyla sınırlı
   (ModuleView, CourseCenter, ResourceCatalog); Planner/WrongBook'a yayılmadı.
4. **Piksel düzeyinde görsel doğrulama yapılamadı** — Windows ön plan kilidi nedeniyle
   pencere ekran görüntüsü alınamadı (keşif raporu Bölüm I ile aynı sınırlama).
   XAML yükleme testleri (WpfViewLoadTests) geçer; kullanıcıdan uygulama turu önerilir.
5. Prompt'un Faz 3–9 ekran turları (her ekran için ayrı layout revizyonu) bu aşamada
   başlanmadı — tasarım sistemi oturmadan yayılmaması gerektiği için.

## Test ve kalite

- `dotnet clean` sonrası build (stale obj BG1002 bilinen sorun, clean ile çözülür).
- Release: 0 uyarı / 0 hata. Debug: 0 uyarı / 0 hata.
- 388/388 test (UI yükleme, tasarım token, düzen testleri dahil).
- Commit/push yapılmadı — kullanıcı onayı bekleniyor.
