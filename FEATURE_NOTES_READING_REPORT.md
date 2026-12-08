# RAPOR — Notlar (Obsidian tarzı) + Kitap Okuma Takibi

Plan: `FEATURE_NOTES_READING_PLAN.md` · Schema v17 · Commit/push yapılmadı.

## Yapılanlar

### 1. Veritabanı (v16 → v17)
- `DatabaseSchema.cs`: `Version17`, `Version17Script`, `Version17Tables`, `CurrentVersion=17`, `RequiredTables` ve `RequiredIndexes` güncellendi.
- `DatabaseMigrationService.cs`: `existingVersion < Version17` dalı eklendi — mevcut kullanıcı veritabanı açılışta otomatik yükselir, veri kaybı yok (eklemeli CREATE).
- Yeni tablolar: `notes`, `reading_books`, `reading_sessions` (+3 indeks).

### 2. Notlarım ("notes")
- **NotesViewModel** + **NotesView** (sol liste + sağ editör).
- Sol liste: arama (başlık/gövde/etiket), sabitlenen üstte, özet + güncellenme tarihi, sabitle/sil/yeni.
- Editör: başlık (tekil zorunlu — wiki-linkler başlıkla çözülür), etiketler, gövde; kaydet → `updated_at` güncellenir.
- **Önizleme modu:** `[[Başlık]]` wiki-linkleri tıklanabilir (FlowDocument + Hyperlink, code-behind `NotesView.xaml.cs`); tıklanınca hedef nota gider, yoksa yönlendirici mesaj. Ayrıştırma `NotesViewModel.ParseSegments` (test kapsamlı).
- Yeni başlık çakışması engeli: aynı/büyük-küçük harf farklı başlık reddedilir ve açıklanır.

### 3. Okuma Takibi ("reading")
- **ReadingViewModel** + **ReadingView**.
- Kitap kartları: ad, yazar, ilerleme çubuğu + `mevcut/total sayfa` + %, durum pill'i (Okunuyor/Bitti/Duraklatıldı), karta tıklayınca seçilir.
- **"Okudum" kaydı:** kitap seç → kaldığın sayfa girilir → `from_page = current_page`, `pages_read` hesaplanır, kitabın `current_page` güncellenir; toplam sayfaya ulaşıldıysa bitirme önerisi mesajı.
- Doğrulamalar: to_page ≤ total_pages, geriye okuma reddi, geçersiz sayı reddi.
- Üstte özet pill'leri: bugün X sayfa · toplam Y sayfa · N kitap okunuyor. Son 30 okuma geçmişi listesi. Kitabı bitir/yeniden aç, kitabı sil (CASCADE ile oturumlarıyla).

### 4. Navigasyon
- Anahtarlar `notes` → "Notlarım" (E70B), `reading` → "Okuma Takibi" (E736); `OtherKeys`'e eklendi (her zaman görünür), `NavigateTo` case'leri + `CreateNavItem` etiketleri. Sidebar "Diğer" grubunda.

### 5. Testler
- `NotesReadingTests.cs`: 11 test (not CRUD, çift başlık reddi, wiki-link ayrıştırma/çözümleme, arama; okuma ekleme+günlük+bugün toplamı, to_page aşımda red, geriye okuma red, bitir/yeniden aç, sil CASCADE, sayfasız kitap).
- `WpfViewLoadTests`: 17 → 19 görünüm (NotesView, ReadingView eklendi).
- `DesignTokenTests`: yeni XAML'de literal FontSize kullanılmadı (pin ikonu token'a çevrildi).

## Doğrulama
- Debug build: 0 uyarı, 0 hata · Release build: 0 uyarı, 0 hata (temiz sonrası)
- Testler: **409/409** (398 + 11 yeni)
- Not: İlk test çalıştırmasında 3 hata (ErrorMessage null değil boş string beklentisi) ve 1 DesignToken eşiği hatası çıktı; düzeltildi, hepsi geçiyor.

## Sınırlar / sonraki adımlar
- Not önizlemesi düz metin + wiki-link; Markdown başlık/kalın render edilmez (istek gelirse genişletilir).
- Kitap kapağı/resmi yok; sayfa sayısı bilinmeyen kitaplarda yüzde yerine sayfa sayısı gösterilir.
- Gerçek pencere görüntüsü alınamadı (bilinen ortam kısıtı) — iki yeni ekranın görsel incelemesi kullanıcıya ait.
