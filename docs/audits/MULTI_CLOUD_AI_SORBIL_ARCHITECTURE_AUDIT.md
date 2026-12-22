# Multi-Cloud AI + Sorbil — Faz A Mimari Denetimi

- **Tarih:** 2026-12-22
- **HEAD:** `61dc165` (kullanıcının bilinen `e6ce17e`'den daha yeni)
- **Şema:** v39
- **CI:** Run `51000206503` — **success / completed**
- **Yerel doğrulama:** Bu HEAD ile Debug + Release build 0 hata/0 uyarı; tam Release suite **874/874**.
- **Kapsam:** Salt okunur analiz. Bu pakette kod, ayar, veritabanı veya dış mesaj değişikliği yapılmadı; commit/push yok.

## 1. Mevcut AI sağlayıcı mimarisi

| Bileşen | Mevcut durum | Kanıt |
|---|---|---|
| Ortak sözleşme | `IAiTutorProvider`, çok turlu `ITutorChatProvider` | `Services/Integration/AiTutorProviders.cs` |
| Sağlayıcılar | `offline`, `ollama`, `external` (OpenAI uyumlu) | aynı dosya |
| Factory | `AiTutorProviderFactory`: `offline/ollama/external` | aynı dosya |
| Manager | `AiProviderManager`: sağlayıcı seçimi, tek deneme/retry, hata halinde **offline fallback** | aynı dosya |
| Ayarlar | `ai_provider`, `ai_ollama_*`, `ai_external_*` | `AiSettingsStore` |
| Anahtar güvenliği | DPAPI `Protect/Unprotect`; düz metin kayıt yok | aynı dosya |
| Arayüz | Settings → AI: `Çevrimdışı`, `Yerel AI (Ollama)`, `Harici sağlayıcı` | `SettingsViewModel` |
| Testler | `AiProviderTests`, `Phase18AiTutorTests`, `SettingsAiSectionTests`; fake HTTP handler ile ağ testi yok | `tests/StudyOS.Tests` |

**Mevcut fallback:** Kullanılan bulut sağlayıcısı hata verdiğinde doğrudan Offline Basic'e dönülür. İkinci bulut sağlayıcısına otomatik geçiş, `Auto` modu, çapraz sağlayıcı onayı ve kota sayacı yoktur.

## 2. Groq + Gemini için boşluklar

| Gereksinim | Mevcut durum / eksik |
|---|---|
| `GroqTutorProvider` | Yok. Groq OpenAI uyumlu endpoint'i `ExternalTutorProvider` yapısıyla benzerlik gösterir; ayrı provider ID/model/anahtar ayarları gerekli. |
| `GeminiTutorProvider` | Yok; Gemini'nin system instruction/user/model mesaj dönüşümü yeni olacak. |
| `Auto` modu | Yok; yalnızca tek tercih + offline fallback var. |
| `AiUsageService` | Yok; istek/gün sayacı, rate-limit başlığı, Retry-After, token metadata'sı yok. |
| Ayrı DPAPI anahtarları | Yok; yalnızca `ai_external_key_enc` ve Ollama ayarları var. Yeni `ai.groq.*` / `ai.gemini.*` anahtarları gerekli. |
| Gizlilik onayı | Gemini ücretsiz katmanı veri kullanımı uyarısı ve çapraz sağlayıcı veri gönderim onayı yok. |
| Context minimizasyonu | Mevcut bağlamda öğrenci hafıza notları ve son harici eğitim metadata'ları bulunabiliyor. Yeni kural olan “Sorbil verisi ve özel notlar varsayılan AI'a gitmez” için mevcut bağlam filtrelemesi gerek. |
| Ollama | Ayarlar ekranında aktif seçenek; eski ayarları koruyarak UI'dan kaldırma ve güvenli geçiş tasarım gerektirir. |

## 3. Sorbil mevcut mimarisi

- `SorbilIntegrationService` + `ExternalLearningService`: kurs, manuel etkinlik, kullanıcı onaylı eşleştirme, rota modu ve özetleri yönetir.
- `data_origin`: `manual`, `official_api`, `official_export`; şu an üretici yalnızca `manual`.
- `external_learning_events` üzerinde `provider_id + external_event_id` için koşullu UNIQUE indeks vardır; manual dedupe ve harici event ID dedupe testleri mevcut.
- Harici kurs tamamlanması yerel `topic_progress/mastery` üretmez; ayrım testlerle korunuyor.
- Resmi API/izinli export veya Companion/Native Messaging yoktur; izin durumu modeli de yoktur.
- Mevcut politika belgeleri zaten izinsiz scraping, oturum/çerez/token saklamama ve manuel kayıtın otomatik senkron gibi gösterilmemesini şart koşuyor.

## 4. Önerilen uygulama sırası ve riskler

1. **Faz B — Multi-Cloud AI:** Groq/Gemini provider'ları, factory/manager genişletmesi, ayrı DPAPI anahtarları, Settings UI, bağlantı testi, `AiUsageService`, gizlilik onayı ve context minimizasyonu. Ollama UI'dan kaldırılırken eski ayarlarla geriye dönük güvenli davranış korunmalı.
2. **Faz C — Testler:** Groq/Gemini serialization, çok turlu sohbet, timeout/iptal, 401/403, 429/Retry-After, 5xx, bozuk JSON, DPAPI, log maskeleme, cross-provider consent ve Sorbil verisinin AI'a gitmemesi. Gerçek ağ/API anahtarı gerektirmeyen fake handler testleri.
3. **Faz D — Sorbil izin hazırlığı:** `docs/integrations/SORBIL_PERMISSION_REQUEST.md`, izin durumu modeli (`NotRequested/Requested/Approved/Rejected/Revoked`), Companion şartnamesi ve veri şeması. Canlı sayfaya bağlanan kod yok.
4. **Faz E — Yalnızca yazılı onay sonrası:** Companion + Native Messaging. Onay yoksa kod yazılmaz/etkinleştirilmez.
5. **Faz F — Dashboard entegrasyonu:** İzinli harici eğitim kartları ve gerçek kayıtlı öneriler.

**Kritik riskler:**

- Mevcut AI bağlamındaki hafıza notları ve harici eğitim metadata'ları yeni gizlilik kuralıyla çelişiyor; Faz B'de varsayılan paylaşım politikası değiştirilmeli.
- Ollama'nın UI'dan kaldırılması eski kayıtlı sağlayıcı seçimlerinde güvenli fallback gerektirir.
- Sorbil `data_origin` değerine yeni kaynak eklenecekse eklemeli migration ve mevcut kayıtların korunması şart.
- Sorbil'e izin mesajı göndermek dış etki doğurur; teknik geliştirmeden önce ayrıca kullanıcı onayı alınmalı.

## 5. Faz A sonucu

Mevcut mimari Groq/Gemini için genişletilebilir; ikinci AI motoru veya paralel Sorbil veritabanı gerekmez. Faz B için onay ve gizlilik kararları netleştirilmeli. Sorbil Companion yalnızca yazılı izin sonrası ele alınacak.
