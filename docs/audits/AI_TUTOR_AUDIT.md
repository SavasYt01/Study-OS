# AI Öğretmen Denetimi (Faz 4 öncesi)

- **Tarih:** 2026-12-22
- **Temel commit:** `4fd4936` (Faz 3, CI success, 873/873 test)
- **Yöntem:** Salt okunur kod incelemesi. Bu denetimde **kod değiştirilmedi**, veritabanına dokunulmadı, gerçek LLM/ağ çağrısı yapılmadı.
- **Kapsam:** `Services/Learning/Tutor/`, `TeachingSessionService`, `TeachingContextBuilder`, `TeachingAnswerEvaluator`, `OfflineTutorService`, `Services/Integration/AiTutorProviders.cs`, `AiTutorViewModel`, ilgili test dosyaları.

## 1. Mevcut mimari (doğrulandı)

| Bileşen | Rol | Kanıt |
|---|---|---|
| `AiProviderManager` / `AiTutorProviderFactory` | Sağlayıcı seçimi, 2 denemeli retry, dürüst offline fallback | `Services/Integration/AiTutorProviders.cs` |
| Sağlayıcılar | `offline` (kural tabanlı, LLM değil), `ollama` (yerel), `external` (OpenAI uyumlu, DPAPI anahtar) | aynı dosya |
| `TutorOrchestrator` | Sohbet oturumu, bağlam, prompt, kalıcı `ai_interactions` kaydı | `Services/Learning/Tutor/TutorOrchestrator.cs` |
| `TutorContextBuilder` | Öncelikli bağlam bölümleri, 8000 karakter bütçesi, deterministik kırpma | `Tutor/TutorContextBuilder.cs` |
| `TutorPromptBuilder` | "Bağlamdan çıkma/uydurma", güvenilmez veri etiketi, quiz kararının modelde olmadığı kuralı | `Tutor/TutorPromptBuilder.cs` |
| `TeachingSessionService` | Deterministik rehberli ders: kavram → örnek → kural → alıştırma → quiz → özet; `teaching_evaluations` + `mastery_evidence` | `Services/Learning/TeachingSessionService.cs` |
| `TeachingAnswerEvaluator` | Metin/şık karşılaştırması; LLM kullanmaz | `Services/Learning/TeachingAnswerEvaluator.cs` |
| `StudentMemoryService` | Kaynaklı hafıza notları (`evaluation`/`activity`/`user`), konu+genel notları bağlama ekler | `Tutor/StudentMemoryService.cs` |
| `StudentContextService` | Bekleyen tekrar, açık görev, zayıf konu, hata nedenleri | `Services/Learning/StudentContextService.cs` |

## 2. Önerilen 6 hedefe göre durum

| # | Hedef | Durum | Kanıt / eksik |
|---|---|---|---|
| 1 | Öğrenciyi tanıma (ön bilgi, eksik, yanlış anlama, geçmiş) | **KISMEN TAMAMLANDI** | `StudentContext` + `TutorContextBuilder` zayıf konular/hata nedenlerini bağlama ekler; `GetMisconceptionsAsync` konu bazlı özet verir; zorluk önerisi `GetRecommendedDifficultyAsync` `AiTutorViewModel` tarafından kullanılır. Eksik: ön bilgi/placement sonucu öğretmen bağlamına sistematik alınmıyor; genel sohbet’te öğrenme geçmişi derin kullanılmıyor. |
| 2 | Gerçek öğretim döngüsü (anlat → örnek → birlikte uygulama → bağımsız soru → kontrol) | **DOĞRULANDI (deterministik çekirdek)** | `TeachingContextBuilder.BuildSteps` altı adım tipini üretir; quiz/alıştırma değerlendirmesi deterministik, `mastery_evidence` yazılır. LLM yalnızca anlatımı zenginleştirir (`EnrichStepAsync`), quiz kararına karışmaz. |
| 3 | Uyarlanabilir anlatım (anlaşılmadığında başka örnek/yöntem) | **EKSİK / KISMEN** | Yanlış cevapta akış `MoveNextAsync` ile bir sonraki adıma geçiyor; `next_action=retry` kaydedilse de adım tekrarlanmıyor veya alternatif örnek üretilmiyor. `ReviewAnswerAsync` yalnızca koçluk metni döndürür; otomatik yeniden öğretme döngüsü yok. Zorluk etiketi yalnızca raporda/öneride, ders akışını geri sarmıyor. |
| 4 | Kalıcı öğretmen hafızası | **KISMEN TAMAMLANDI** | `student_memory_notes` kalıcı ve kaynağa bağlı; silinen not bağlamda kullanılmıyor. Ancak kodda **otomatik `evaluation`/`activity` notu üreten çağıran yok**; `AiTutorViewModel.cs:284` yalnızca kullanıcı `fact` notu ekler. Yani hafıza ağırlıklı manuel not; yanlış anlama kayıtları ayrı `teaching_evaluations` tablosunda. |
| 5 | Kaynak temelli cevaplar, uydurmama | **KISMEN TAMAMLANDI** | Sistem prompt kuralı + `<untrusted_context>` kaçışı + konu içeriği bağlamda var; şüpheli not `UntrustedContentGuard` ile engellenir. Eksikler: konu seçilmeyen genel sohbet’te kaynak bağlamı yok; offline sağlayıcı `ChatAsync` sistem prompt’unu ve zengin bağlamı **kullanmadan yalnızca son mesajı kural motoruna verir** (`AiTutorProviders.cs`, `OfflineTutorProvider.ChatAsync`); alıntı/kanıt zorunluluğu yalnızca prompt kuralı, deterministik denetim yok. |
| 6 | AI kalite testleri (öğretme becerisi ölçümü) | **KISMEN TAMAMLANDI** | `Phase18AiTutorTests`, `Phase3TeachingTests`, `Phase4AdaptiveTests`, `AiTutorPhase6Tests` yapısal/davranışsal testleri fake provider’larla kapsar; gerçek ağ testi yok. Pedagojik sonuç ölçümü (yanlış anlama sonrası yeniden anlatımın etkinliği, kaynak sadakati skoru) yok. |

## 3. Ek bulgular (düzeltilmesi önerilir)

1. **Aktif sohbet oturumu konuya göre seçilmiyor:** `TutorOrchestrator.GetOrCreateActiveSessionAsync`, `topicKey/mode` filtresi olmadan en son `active` oturumu döndürüyor. Farklı konuya geçildiğinde önceki konu bağlamıyla devam etme riski var.
2. **Offline modda zengin bağlam kayboluyor:** `OfflineTutorProvider.ChatAsync` `systemPrompt`’u yok sayıyor; topic içeriği/hafıza notları offline yanıtları etkilemiyor. Offline yanıtlar genel anahtar-kelimeli öneriler (`OfflineTutorService`).
3. **Metin değerlendirmesi alt-dize karşılaştırması:** `TeachingAnswerEvaluator.EvaluateText` beklenen cevabın alt dizesini doğru sayabiliyor (yanlış pozitif riski). Semantik değerlendirme iddiası yok; sınırı testle belgelenmeli.
4. **Zenginleştirme/koçluk hataları yutuluyor:** `EnrichStepAsync`/`ReviewAnswerAsync`/`Coach*` genel `catch` ile `null` döner; bu bilinçli fallback ama gözlemlenebilirlik için sayaç/log önerilir.
5. **Streaming yok**, mikrofon/STT/telaffuz yok (bilinen sınır; iddiada bulunulmuyor).

## 4. Önerilen Faz 4 iş paketleri (onay sonrası)

| Paket | İçerik | Kabul kriteri / test |
|---|---|---|
| P4-01 Oturum doğruluğu | Aktif oturum seçimi `topicKey + mode` filtresine alınır; konu değişince yeni oturum açılır | Farklı konuya geçişte eski oturumun bağlamda yer almadığı test |
| P4-02 Yeniden öğretme döngüsü | Yanlış cevapta deterministik `retry`: aynı adım için ipucu/alternatif örnek adımı; quiz kararını LLM değiştirmez | Yanlış → retry → doğru akışı testi; mastery otomatik tamamlanmaz |
| P4-03 Otomatik hafıza notları | `evaluation` kaynaklı yanlış anlama notu `StudentMemoryService` üzerinden kaynağa bağlı üretilir; mükerrer üretim engellenir | Aynı olaydan iki not üretilmez; silinen not bağlamda yok |
| P4-04 Offline bağlam dürüstlüğü | Offline modda konu bağlamı kullanılmıyorsa arayüzde açıkça belirtilir; veya offline kural motoruna sınırlı konu özeti verilir | Offline yanıtın kaynak etiketinin test edilmesi |
| P4-05 Kaynak sadakati denetimi | Genel sohbet’te kaynak yoksa modelin "bilmiyorum" demesi prompt + deterministik kontrolle desteklenir; uydurma iddiası testle yakalanır | Fake provider ile kaynak dışı kesin bilgi senaryosu |
| P4-06 Kalite ölçümü | Ders raporuna retry sayısı, ilk deneme doğruluğu, yeniden anlatım sonucu eklenir | Rapor alanlarının gerçek kayıtlardan üretildiği test |

**Genel kural:** Bu paketlerde de kesin doğruluk/ustalık kararı deterministik çekirdekte kalır; LLM yalnızca açıklayıcı metin üretir. Yeni özellik build + tam test + regresyon geçmeden commit edilmez.

## Uygulama notu (2026-12-22)

- **P4-01 ve P4-02 implement edildi.** `TutorOrchestrator` oturum izolasyonu ve `TeachingSessionService` deterministik retry eklendi.
- **Test:** `Phase4TutorRetryTests` (P4-01 + P4-02 senaryoları tek izole testte). Tam Release suite **874/874** geçti; Debug + Release build 0 uyarı/0 hata.
- **Kalan:** P4-03 otomatik hafıza notları, P4-04 offline bağlam dürüstlüğü, P4-05 kaynak sadakati, P4-06 kalite metrikleri.
