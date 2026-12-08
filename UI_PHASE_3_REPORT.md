# STUDY OS — Premium Polish 2.0 · Faz 3 Raporu
## Dashboard & Core Learning Screens (Dashboard, Planner, Subjects, Learning)

Tarih: Faz 3 çalışması · Branch: `main` · Commit/push: **yapılmadı** (kullanıcı incelemesi bekleniyor)

---

## 1. Değiştirilen ekranlar

| Ekran | Değişiklik düzeyi |
|---|---|
| Dashboard | Orta — 3 yeni bölüm eklendi |
| Planner | Orta — görev durumu görselleştirme + gün başlığı vurgusu |
| Subjects (ModuleView) | Küçük — satır detayına konu sayısı |
| Learning (ModuleView) | Mevcut hali korundu (bkz. madde 12) |

## 2. Eski → Yeni özet

- **Dashboard:** Önce hero + KPI + koç + bugünün akışı + konu ilerlemesi vardı; "ne yapmalıyım / nerede kalmıştım / neyi tekrar etmeliyim" sorularına cevap veren bölümler eksikti. → Sağ kolona **KALDIĞIN YER** (son çalışma: ders + konu + ilerleme, "Devam et" → course-center) ve **TEKRAR GEREKLİ** (ustalaşılmamış yanlışlar + vadesi gelen tekrarlar, "Yanlış Defterine Git" → wrongbook), KPI altına **HIZLI İŞLEMLER** satırı (Görev ekle / Soru ekle / Deneme ekle / Odak) eklendi. Tümü gerçek veri; sahte veri yok.
- **Planner:** Önce tüm görev kartları accent renkli aynı görünümdeydi, tamamlanan/ertelenen ayırt edilemiyordu; "bugün" günü vurgusuzdu. → Tamamlanan: success kenarlık + soluk + üstü çizili başlık; Ertelenen: warning kenarlık; Planlanan: accent. Bugünün başlığı dolu accent zeminli. İç içe gereksiz ScrollViewer kaldırıldı.
- **Subjects:** Satır detayı `kategori · sıra` idi → `kategori · N konu · sıra` (gerçek `topics` sayısı, alt sorgu ile; WHERE filtresiyle uyumlu).
- **Learning:** Mevcut detay (`durum · %ustalık`) faz 2 kart görünümünde zaten öne çıkıyor; bu aşamada değişiklik yapılmadı.

## 3–6. Ekran geliştirmeleri

**Dashboard:** Yeni ViewModel property'leri (`HasContinueLearning`, `ContinueLearningLabel/Detail`, `HasReviewNeeded`, `ReviewNeededLabel`) `LoadAsync` içinde iki salt-okunur SQL sorgusuyla besleniyor: son `study_sessions` kaydı (subject/topic join) ve `question_errors` + `learning_review_items` (is_mastered=0, due_at UTC karşılaştırması). Quick actions mevcut `NavigateCommand` ile planner/questions/exams/focus'a gider.

**Planner:** Model değişikliği yalnızca salt-okunur yardımcılar (`WeekTaskRow.IsDone`, `IsPostponed`) — iş mantığı, tarih/saat ve yeniden planlama akışı değişmedi. Durum ayrımı yalnızca renkle değil: tamamlanmışta üstü çizili + soluk metin + farklı kenarlık; StatusLabel metni zaten DetailLabel içinde okunuyor.

**Subjects:** `ModuleCatalog` subjects tanımına `ListSelectSql` eklendi (`SELECT s.*, (SELECT COUNT(*) FROM topics t WHERE t.subject_id = s.id) AS topic_count FROM subjects s`); arşiv filtresi (`is_active = 1`) mevcut WHERE mantığıyla sonrasına eklenir, çakışma yok. Form/düzenleme/arsiv akışları aynı.

## 7. Değiştirilen dosyalar

- `ViewModels/DashboardViewModel.cs` — son çalışma + tekrar sorguları, yeni property'ler
- `Views/DashboardView.xaml` — Hızlı işlemler, Kaldığın yer, Tekrar gerekli bölümleri
- `Models/PlannerModels.cs` — `IsDone`, `IsPostponed` (salt-okunur)
- `Views/PlannerView.xaml` — durum stilleri, bugün vurgusu, ScrollViewer temizliği
- `Services/ModuleCatalog.cs` — subjects `ListSelectSql` + detay formatı
- `Views/ModuleView.xaml` — form satır aralığı 10→12 (tek değişken; WrapPanel denendi, dar pencerede kırpma riski nedeniyle geri alındı)

## 8. Tasarım kararlarının gerekçesi

- Renkler yalnızca mevcut Theme tokenları (SuccessBrush/WarningBrush/AccentBrush/TextMutedBrush) — palet değişmedi.
- WrapPanel formu denendi ve geri alındı: sabit ItemWidth, 1000×650 gibi dar pencerelerde sağ MinWidth=360 kolonunda alan kırpıyordu. Tek sütun her boyutta güvenli.
- Learning'e ayrı görünüm yapılmadı: ModuleViewModel ~1126 satır ortak altyapı; modüle özel DataTemplate çoğaltması bakım riski > kazanım. Learning zaten Subjects'ten farklı veri gösteriyor (durum + ustalık %).

## 9. Responsive test sonuçları

- Kod analizi: Planner gün kartları `BreakpointColumns '7,7,2'` ile 1100 DIP altında 2 sütuna düşüyor; gün kartı `MinHeight=190`, içerik StackPanel + dış ScrollViewer — taşma yok. Dashboard sağ kolon kartları TextWrapping'li. ModuleView listesi 250–420 aralığında esnek.
- **Gerçek piksel doğrulaması yapılamadı** (bkz. madde 10).

## 10. Görsel doğrulama durumu

**Ekran görüntüsü alınamadı.** Ortamda Windows ön plan/otomasyon kısıtı nedeniyle uygulama penceresinin güvenli görüntü yakalama yöntemi yok; kullanıcı gizliliğini etkileyen masaüstü yakalama yolları kullanılmadı (faz 2'de bu denemeler yapılmış ve iptal edilmişti). Bu nedenle 1000×650 / 1366×768 / 1920×1080 pencere boyutlarında **gözle test edilemeyenler**: Planner haftalık 7 sütun yoğunluğu, Dashboard sağ kolon dikey dengesi, Subjects "N konu" satır uzunlukları. Koddan çıkarım olarak işaretlendi; kullanıcıdan bu üç ekranın gözden geçirilmesi önerilir.

## 11. Build sonucu

- Debug: **0 uyarı, 0 hata** (temiz sonrası; stale obj BG1002 bilinen sorunu `dotnet clean` ile çözüldü)
- Release: **0 uyarı, 0 hata**

## 12. Test sonucu

- **388/388 başarılı** (Release, 21 s) — başlangıç referansı ile aynı, hiçbir test silinmedi/değiştirilmedi.
- DesignTokenTests envanteri etkilenmedi (yeni token eklenmedi, silinmedi).

## 13. Kalan problemler / bilinen eksikler

1. Dashboard "Kaldığın yer" yalnızca son oturuma bakar; boş veritabanında bölüm gizlenir (EmptyState yok — bölüm tercihen gizli bırakıldı).
2. Planner tamamlanan görevlerde üstü çizili metin bazı low-end render'larda hafif pikselleşebilir ( kabul edilebilir).
3. ModuleView formu geniş ekranlarda tek sütun kalıyor (bilinçli karar, madde 8).
4. Gerçek görsel doğrulama eksik (madde 10) — kullanıcı incelemesi önerilir.
5. Bu aşama kapsamı dışında kalanlar: Topic Map, Questions, Exams ekranları (Faz 5), renk paleti ve sidebar yapısı (bilinçli korunuyor).

---
Sonraki adım: kullanıcı incelemesi → onay sonrası commit (isteğe bağlı push) → Faz 4 (Course Center, Learning Hub, Topic Map, Resource Catalog).
