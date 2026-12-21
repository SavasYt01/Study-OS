# Study OS v0.9.0

Windows için kişisel eğitim platformu - TYT/AYT hazırlığı, ders yönetimi, soru çözümü ve öğrenme analizi.

## 📋 İçindekiler

- [Nedir?](#nedir)
- [Özellikler](#özellikler)
- [Teknoloji Stack](#teknoloji-stack)
- [Kurulum](#kurulum)
- [Proje Yapısı](#proje-yapısı)
- [Kullanım](#kullanım)
- [Testler](#testler)
- [Geliştirme](#geliştirme)
- [Sürüm Geçmişi](#sürüm-geçmişi)

---

## 🎯 Nedir?

Study OS, öğrencinin tüm öğrenme süreçlerini tek bir masaüstü uygulamasında birleştirmek için geliştirilmiştir:

- **Ders yönetimi** - Okul, TYT, AYT, İngilizce, yazılım dersleri
- **Konu öğrenimi** - Adım adım anlatım, örnekler, alıştırmalar, mini testler
- **Soru çözümü** - Soru bankası, yanlış defteri, aralıklı tekrar
- **Deneme sınavları** - TYT/AYT simülasyonu, ders bazında analiz
- **Çalışma planlaması** - Haftalık plan, hedefler, süre takibi
- **İstatistikler** - İlerleme, ustalık, tekrar ihtiyaçları

---

## ✨ Özellikler

### Tamamlanan Modüller

| Modül | Açıklama |
|---|---|
| **Genel Bakış** | Bugünkü görevler, çalışma süresi, öneriler |
| **Çalışma Planım** | Haftalık gün gruplama, saat/öncelik, planlanan/gerçekleşen süre |
| **Dersler ve Konular** | 5 alan (TYT/AYT/Okul/İngilizce/Yazılım), CRUD, arşivleme |
| **İçerik Merkezi** | TYT Matematik, İngilizce A1, C# başlangıç - 15 konu, 75+ içerik |
| **Soru Merkezi** | Soru CRUD, A/B/C/D, deneme kayıtları |
| **Yanlış Defteri** | Fotoğraf ekleme, hata nedeni, aralıklı tekrar |
| **Denemeler** | Ders bazında doğru/yanlış/boş/net, kırılım |
| **Gelişim Analizi** | İlerleme, ustalık, tekrar, deneme trendi |
| **AI Öğretmen** | 3 mod: çevrimdışı kural tabanlı, yerel Ollama, harici API; çok turlu sohbet, bağlam ve hafıza |
| **İngilizce** | Kelime kartları, düzensiz fiiller, okuma metinleri, A1 müfredat sırası, beceri panosu, yanlış kelime tekrarı |
| **Yazılım Öğrenimi** | C# ve algoritmalar, adım adım görsel ilerleme, C# başlangıç rotası + önkoşul, kod koçu (ipucu/açıklama/inceleme), aşamalı kod denetimi (statik → Roslyn; kod çalıştırılmaz) |
| **PDF Çalışma** | Windows.Data.Pdf ile render, işaretleme, yer imi |
| **Alışkanlıklar** | Günlük/haftalık, seri takibi, Planner entegrasyonu |
| **Hatırlatıcılar** | Tek seferlik/günlük/haftalık, erteleme |
| **Odak Odası** | Çalışma süresine göre 1-5 seviye |
| **Akademik Koç** | Gerçek veriyle "şimdi ne çalışmalıyım?" önerileri |
| **YKS** | Hedefler, geri sayım, net trendi, haftalık hedefler |
| **Materyalden Çalışma** | TXT/MD → özet/kart/mini test üretimi |
| **Kaynak Ekosistemi (P22-01)** | Ortak provider sözleşmesi, lisans izi, PDF sayfa citation’ları, AI taslağı ve kullanıcı onayı |

### Teknik Özellikler

- **SQLite veritabanı** - Yerel, WAL, foreign key
- **Sürüm yönetimi** - Eklemeli migration (v1→v37)
- **Yedekleme** - `VACUUM INTO` + ZIP + SHA-256 manifest
- **Testler** - 787 xUnit testi, izole TempDatabase
- **MVVM** - CommunityToolkit.Mvvm
- **WPF** - .NET 10, koyu tema, responsive

---

## 🛠️ Teknoloji Stack

| Teknoloji | Sürüm | Kullanım |
|---|---|---|
| C# | 12 | Uygulama dili |
| .NET | 10.0.404 | Runtime, SDK |
| WPF | .NET 10 WPF | Windows masaüstü UI |
| MVVM Toolkit | 8.4.2 | ObservableObject, RelayCommand |
| SQLite | Microsoft.Data.Sqlite 10.0.15 | Yerel veritabanı |
| xUnit | 2.9.2 | Unit testler |

---

## 📦 Kurulum

### Gereksinimler
- Windows 10/11
- .NET 10 Runtime

### Kurulum Adımları
1. `StudyOS_v0.9.0.zip` dosyasını indir
2. İçeriği çıkar
3. `StudyOS.exe` dosyasını çalıştır

### Kaynak Kodla Kurulum
```powershell
git clone https://github.com/SavasYt01/Study-OS.git
cd Study-OS

dotnet restore
dotnet build -c Release
dotnet test -c Release

dotnet run --project src/StudyOS.App/StudyOS.App.csproj
```

---

## 📁 Proje Yapısı

```
StudyOS_Starter/
├── src/StudyOS.App/
│   ├── Data/              # SQLite, Migration, Repository
│   ├── Models/            # Record tabanlı veri modelleri
│   ├── Services/          # İş mantığı + veri erişimi
│   ├── ViewModels/        # MVVM ViewModel'ler
│   ├── Views/             # XAML sayfaları
│   ├── Controls/          # Ortak kontroller
│   └── Resources/         # Tema, style'lar
├── tests/StudyOS.Tests/   # xUnit testleri
├── README.md             # Bu dosya
├── CHANGELOG.md          # Sürüm geçmişi
├── docs/                 # Roadmap, audit ve teknik belgeler
└── CONTRIBUTING.md       # Katkı kılavuzu
```

---

## 🚀 Kullanım

### İlk Açılış
1. Uygulamayı başlat
2. Onboarding sihirbazını tamamla (sınıf, hedef, dersler)
3. "Daha sonra" diyerek atla veya tamamla

### Ana Akışlar

#### Ders/Konu Yönetimi
- **Derslerim** menüsü → Ekle/Düzenle/Arşivle
- **İçerik Merkezi** → Konu seç → 10 adım adım öğrenme (Giriş → Kavram → Anlatım → Örnek → Hata → Uygulama → Mini test → Sonuç → Durum → Tekrar)

#### Soru Çözümü
- **Soru Merkezi** → Ekle/Düzenle/Sil
- **Yanlış Defteri** → Hata nedeni seç → Tekrar listesine ekle

#### Çalışma Planlaması
- **Çalışma Planım** → Görev ekle → Tarih/Saat/Öncelik
- **Öneri hazırla** → Haftalık öneriyi önizle → Seç → Onayla

#### Analiz
- **Gelişim Analizi** → İlerleme/ustalık/tekrar grafiği
- **Akademik Koç** → Gerçek veriyle öneriler
- **YKS** → Hedefler, geri sayım, net trendi

---

## 🧪 Testler

```powershell
dotnet test -c Release
```

**Sonuç:** 787/787 Release testi geçti; Debug ve Release build 0 uyarı/0 hata

### Test Kategorileri
- MigrationTests (v1→v37)
- Phase22ContentProviderTests (kaynak provider/lisans/citation/onay güvenliği)
- Phase20SoftwareTests (yazılım rotası/önkoşul, kod koçu, aşamalı analiz)
- Phase19EnglishTests (A1 müfredat çapası, beceri panosu, yanlış kelime SRS, kalıcı diyalog)
- Phase18AiTutorTests (öğretmen orkestratörü, fallback, hafıza)
- Phase21PrerequisiteTests, Phase21PlacementTests, Phase21SolutionCoachTests, Phase21WrongBookTests
- WrongQuestionTests, SrsConsistencyTests
- ExamAnalyticsTests, AcademicCoachTests, MaterialStudyTests
- HabitTests, ReminderTests, FocusRoomTests
- BackupTests, WpfViewLoadTests, DesignTokenTests

---

## 🔧 Geliştirme

### Build
```powershell
dotnet build -c Release
```

### Test
```powershell
dotnet test -c Release
```

### Migration Ekleme
1. `DatabaseSchema.cs` → Yeni sürüm ekleyin
2. `DatabaseMigrationService.cs` → Migration script'ini ekleyin
3. Test → `MigrationTests.cs`'e yeni sürüm testi yazın

### MVVM Deseni
- **ViewModel:** `[ObservableProperty]`, `[RelayCommand]`
- **Service:** İş mantığı + Repository
- **View:** XAML + code-behind (UI mekaniği yalnızca)

---

## 📊 Sürüm Geçmişi

### v0.7.0 (2026-12-08)
- Faz 6+7 tamamlandı (habits/reminder/focus/pdf/software lab)
- Audit düzeltmeleri (BUG-001..013)
- Dead code temizleme

### Faz 1-5 (Önceki sürümler)
- Temel kabuk, profil, ders/konu, planlama, soru/yanlış/tekrar
- Denemeler, analiz, AI öğretmen
- İngilizce, yazılım, kütüphane

### Sürüm Geçmişi
Tam sürüm geçmişi için: [CHANGELOG.md](CHANGELOG.md)

---

## 🤝 Katkıda Bulunma

Katkıda bulunmak için: [CONTRIBUTING.md](CONTRIBUTING.md)

---

## 📄 Lisans

MIT License

---

## 📞 İletişim

Sorular için: [README.md](README.md)

---

**Not:** Bu proje açık kaynak değildir - özel bir depodur. Erişim için repo sahibinin onayı gerekir.