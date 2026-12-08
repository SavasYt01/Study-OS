# PLAN — Notlar (Obsidian tarzı) + Kitap Okuma Takibi

Tarih: Faz 3 kabul denetimi sonrası yeni özellik. Commit/push yapılmaz.

## 1. Veri modeli (Schema v17)

```sql
notes:
  id INTEGER PK
  title TEXT NOT NULL
  body TEXT NOT NULL DEFAULT ''
  tags TEXT NOT NULL DEFAULT ''          -- virgülle ayrılmış
  is_pinned INTEGER NOT NULL DEFAULT 0
  created_at, updated_at TEXT

reading_books:
  id INTEGER PK
  title TEXT NOT NULL
  author TEXT NOT NULL DEFAULT ''
  total_pages INTEGER NOT NULL DEFAULT 0
  current_page INTEGER NOT NULL DEFAULT 0
  status TEXT NOT NULL DEFAULT 'reading' -- reading / done / paused
  created_at TEXT

reading_sessions:
  id INTEGER PK
  book_id INTEGER NOT NULL REFERENCES reading_books(id) ON DELETE CASCADE
  read_date TEXT NOT NULL                -- yyyy-MM-dd (yerel)
  from_page INTEGER NOT NULL
  to_page INTEGER NOT NULL
  pages_read INTEGER NOT NULL
  minutes INTEGER NULL
  note TEXT NULL
  created_at TEXT
```

- `DatabaseSchema.cs`: `Version17`, `Version17Script`, `Version17Tables`, `CurrentVersion`, `RequiredTables` güncellenir.

## 2. Notlar ("notes" sayfası)

- **NotesViewModel**: liste (başlık + özet + tarih + pin), arama, yeni/sil, seçilen notu düzenleme (kaydet butonu + otomatik updated_at), etiketler, `[[Başlık]]` wiki-link ayrıştırma; önizleme modunda wiki-linkler tıklanabilir → hedef nota gider (yoksa yeni not oluşturma önerisi).
- **NotesView**: sol not listesi (ModuleView card-list dilinde), sağ editör/önizleme sekmeli; ContentMaxWidth uyumlu.
- Wiki-link hedefi başlığa göre (büyük/küçük harf duyarsız) çözülür; link tablosu tutulmaz (basit, Obsidian benzeri gevşek bağlılık).

## 3. Okuma Takibi ("reading" sayfası)

- **ReadingViewModel**: kitap kartları (başlık, yazar, ilerleme çubuğu `current_page/total_pages`, durum), kitap ekle/düzenle/sil, **"Okudum" günlüğü**: kitap seç + bugün hangi sayfaya kadar okundu (from = current_page+1, to = girilen) + istenirse dakika/not → `reading_sessions` kaydı + kitabın `current_page`'i güncellenir; bitti ise "Kitabı bitir" durumu değiştirir.
- **ReadingView**: üstte özet (okunan toplam sayfa, bugün, aktif kitap sayısı), kitap kartları WrapPanel, günlük kayıt formu ve son okumalar listesi.
- İş kuralları: to_page ≤ total_pages (total 0 ise sınırsız), pages_read = to - from + 1 > 0; aynı gün birden fazla kayıt serbest.

## 4. Navigasyon

- Anahtarlar: `notes` → "Notlarım" (E70B), `reading` → "Okuma Takibi" (E736).
- `OtherKeys`'e eklenir (Her zaman görünür); `NavigateTo` case'leri; `CreateNavItem` etiketleri.
- `WpfViewLoadTests` görünüm sayısı 17 → 19.

## 5. Testler (xUnit, gerçek DB)

- Not CRUD + wiki-link çözümleme + güncellenen updated_at.
- Okuma günlüğü: current_page güncellemesi, pages_read hesabı, to_page > total reddi, bugün toplamı.
- Kitap ekleme/bitiirme durum geçişi.

## 6. Sıra

1. Schema v17 → 2. ViewModel'ler → 3. View'lar → 4. Navigasyon → 5. Testler → 6. Build + tam test + rapor (`FEATURE_NOTES_READING_REPORT.md`).
