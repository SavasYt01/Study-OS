# Study OS - Geliştirme Planı

## Mevcut Durum

**Sürüm:** v0.7.0  
**Şema:** v15  
**Testler:** 360/360  
**Build:** 0 uyarı / 0 hata

## Kullanılan Teknolojiler

| Teknoloji | Sürüm | Açıklama |
|---|---|---|
| C# | 12 | Uygulama dili |
| .NET | 10.0.404 | Runtime |
| WPF | .NET 10 WPF | UI framework |
| SQLite | Microsoft.Data.Sqlite 10.0.15 | Yerel veritabanı |
| xUnit | 2.9.2 | Test framework |
| MVVM Toolkit | 8.4.2 | ViewModel support |

## Proje Yapısı

```
StudyOS.App/
├── Data/           # SQLite, Migration, Repository
├── Models/         # Record tabanlı veri modelleri
├── Services/       # İş mantığı + veri erişimi
├── ViewModels/     # MVVM ViewModel'ler
├── Views/          # XAML sayfaları
└── Controls/       # Ortak kontroller
```

## Çalışma Akışı

1. İlgili roadmap bölümünü oku
2. Kodu yaz: şema → migration → model → servis → ViewModel → View → test
3. `dotnet build -c Release` — 0 hata/0 uyarı
4. `dotnet test -c Release` — hepsi yeşil
5. UI'ı 1366×768 boyutunda kontrol et
6. Commit/push yalnızca açık istekle

## Sürüm Geçmişi

- v0.7.0 - Faz 6+7 + audit düzeltmeleri
- v0.6.0 - Ders/konu CRUD
- v0.5.0 - Sürüm tek kaynağı
- v0.4.0 - İngilizce, yazılım
- v0.3.0 - Ders/konu CRUD
- v0.2.0 - İlk kurulum
- v0.1.0 - Temel kabuk