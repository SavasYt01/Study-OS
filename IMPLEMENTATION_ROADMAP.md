# Study OS - Uygulama Yol Haritası

## Mevcut Durum (v0.7.0)

### Tamamlanan Özellikler

| Özellik | Durum | Açıklama |
|---|---|---|
| Uygulama kabuğu | ✅ | WPF, 18 bölümlü navigasyon, koyu tema |
| İlk kurulum | ✅ | 6 adımlı sihirbaz, profil/slotlar |
| Derslerim | ✅ | CRUD, arşivleme, 5 alan |
| Dersler ve Konular | ✅ | Konu CRUD, ustalık, seed |
| İçerik Merkezi | ✅ | 15 konu, anlatım/örnek/alıştırma/mini test |
| Soru Merkezi | ✅ | CRUD, A/B/C/D, deneme |
| Yanlış Defteri | ✅ | Fotoğraf, hata nedeni, SRS |
| Denemeler | ✅ | CRUD, net hesabı, ders kırılımı |
| Gelişim Analizi | ✅ | İlerleme/ustalık/tekrar/grafik |
| AI Öğretmen | ✅ | Yerel kural tabanlı, çevrimdışı |
| İngilizce | ✅ | Kelime kartları, fiiller, okuma |
| Yazılım | ✅ | C# ve algoritmalar, adım adım |
| Kütüphane | ✅ | Dosya yolu/metadata |
| Çalışma Planım | ✅ | Haftalık, saat/öncelik, öneri |
| Ayarlar | ✅ | Profil, yedekleme, geri yükleme |

### Teknik Özellikler

| Özellik | Durum | Açıklama |
|---|---|---|
| SQLite migration | ✅ | Eklemeli, v1→v15, yedekli |
| Testler | ✅ | 360/360, izole TempDatabase |
| Backup/Restore | ✅ | VACUUM INTO + ZIP + manifest |
| MVVM | ✅ | CommunityToolkit.Mvvm |
| UI | ✅ | 1366×768, 1920×1080, koyu tema |

## Gelecek (Açık Karar)

### Sadece Kullanıcı İsteğinde

| Özellik | Açıklama |
|---|---|
| Tray toast | Hatırlatıcılar için |
| Aylık takvim | Alışkanlıklar için |
| Ortam sesleri |Varsayılan kapalı |
| PDF metin çıkarma | Lisanslı kütüphane |
| Python/Java | Algorithm Lab genişletme |
| Online AI | API anahtarı dışarıda |

### Uzun Vadeli

| Özellik | Açıklama |
|---|---|
| YKS hedefleri | TYT/AYT hedefler |
| Deneme analizi | Ders kırılımı grafikleri |
| AI öğretmen | İsteğe bağlı sağlayıcı |
| Windows installer | MSIX |