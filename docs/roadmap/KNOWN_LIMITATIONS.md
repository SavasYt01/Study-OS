# KNOWN LIMITATIONS

- **HEAD:** `7843232`
- **Kural:** Bu sınırlar kullanıcıya dürüstçe gösterilmeli; "tamamlandı" gibi sunulmamalı.

## AI

- **Offline öğretmen LLM değildir.** Anahtar kelime + gerçek veri sayılarıyla kısa yanıt üretir.
  Ders anlatmaz, cevap değerlendirmez.
- **Ollama** yalnızca yerel model çalışıyorsa ve model yüklüyse çalışır. Model yoksa yanıt gelmez.
- **Harici sağlayıcı** API anahtarı ve ücret/kota gerektirir. Ücretsiz garanti yoktur.
- **AI sohbeti öğrenme kaydına bağlı değildir.** `ai_interactions`'a yazılır; mastery/history ile ilişkisi yoktur.
- **Streaming yok** (`stream=false`).
- **Bağlam globaldir.** Ders/konu bazlı filtreleme yoktur.

## Öğrenme

- **Birleşik etkinlik akışı v26 ile eklendi** (`learning_activities`). Eski tablolar hâlâ birincil kaynak; projeksiyon kademeli genişliyor.
- **SRS durumu 4 tabloda** (`learning_review_items`, `flashcards`, `question_errors`,
  `legacy_review_schedule`); tek projeksiyon yoktur.
- **Mastery 14 günlük pencereye** dayanır; gerileme 21 gün kuralıyla.
- **Yetersiz veri** durumunda mastery kesin hüküm vermez (bu doğru davranıştır).

## İngilizce

- **Dinleme yalnızca diktasyondur.** Cümle yerel TTS ile okunur, öğrenci yazar; telaffuz/akıcılık ölçülmez.
- **Telaffuz değerlendirmesi yok.** Mikrofon/STT yoktur.
- **Konuşma metin tabanlıdır.** Ses kaydı/değerlendirme yoktur.
- **Yazma kontrolü kural tabanlıdır**; anlam değerlendirmez.
- **Günlük ders dört adımla sınırlıdır** (kelime, okuma, konuşma, yazma); dinleme ayrı sekmede çalışır.
- Windows SAPI sesleri sınırlıdır; doğal konuşma değildir. TTS yoksa dinleme yerine yazarak çalışılır.

## Yazılım

- **Kod editörü yok.**
- **Kod derleme/çalıştırma yok.**
- **Otomatik kod testi yok.**
- **Python ve oyun geliştirme yolu yok.**
- **Proje laboratuvarı yok.**

## TYT/AYT

- Yalnızca **TYT Matematik** (15 konu) mevcuttı; **Faz 9 ile 8 yeni rota eklendi**: TYT Türkçe, Geometri, Fizik, Kimya, Biyoloji, Tarih, Coğrafya ve AYT Matematik (24 konu/soru/alıştırma).
- Diğer TYT dersleri (Felsefe, Din Kültürü) ve AYT'nın diğer dalları henüz eklenmemiştir.
- Yanlış nedeni kullanıcı seçimiyle kaydedilir; otomatik sınıflandırma yoktur.

## İçerik

- **OCR yok.** Taranmış PDF'lerde metin çıkarılamaz; sistem bunu dürüstçe bildirir.
- **YouTube altyazı işleme yok.**
- **YouTube araması API anahtarı gerektirir.**
- Materyal üretimi (özet/kart/test) çıkarılan metne dayanır; kaynak yoksa üretmez.

## Teknik

- **DI konteyneri yerine manuel kompozisyon kökü** (`AppServices`) kullanılıyor; tam DI konteyneri yok.
- **Sessiz `catch` (14)** hataları gizleyebilir; kritik yollar merkezi raporlamaya taşındı, kalanlar temizlik borcu.
- **`async void` (5)** yakalanmamış istisna riski; kalanlar olay işleyicileri.
- **Erişilebilirlik ve virtualization** otomatik test edilmiyor.
- **Kök dizinde 10 dağınık MD rapor**; bazıları güncel değil.
- **`fix/pr4-review`** eski branch olarak duruyor.

## Dokümantasyon

- README `v0.7.0` ve "360 test" diyor; gerçek `0.9.0` / 610 test / şema v29.
- CHANGELOG en üst `v0.8.0`; 0.9.0 girişi yok.
