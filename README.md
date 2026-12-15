# YMH219-Chatbot

**Nesne Tabanlı Programlama (YMH219) · Ek Uygulama Ödevi — LLM ile Sohbet Botu**

Yerel çalışan bir büyük dil modeline (Ollama) bağlanıp kullanıcıyla sohbet eden, Windows Forms tabanlı, koyu temalı bir masaüstü uygulaması. Konuşma geçmişi tutulduğu için bot önceki mesajların bağlamını korur.

> **Öğrenci:** Ad Soyad — Öğrenci No: 000000000  *(kendi bilgilerinizle değiştirin)*

## Tercih edilen LLM
**Ollama (yerel, ücretsiz)** — varsayılan model `llama3.2`. Bulut API'si ve API anahtarı kullanılmamıştır; bu yüzden repoda gizli bilgi yoktur.

## Kullanılan teknolojiler
- C# / .NET 8 · Windows Forms (Visual Studio 2022)
- `HttpClient` ile POST (`/api/chat`) ve GET (`/api/tags`) istekler# YMH219-Chatbot

**Nesne Tabanlı Programlama (YMH219) · Ek Uygulama Ödevi — LLM ile Sohbet Botu**

Yerel çalışan bir büyük dil modeline (Ollama) bağlanıp kullanıcıyla sohbet eden, Windows Forms tabanlı, koyu temalı bir masaüstü uygulaması. Konuşma geçmişi tutulduğu için bot önceki mesajların bağlamını korur.

> **Öğrenci:** Avşin Pelin Bilgiç — **Öğrenci No:** 250541067  
> **Ders:** Nesne Tabanlı Programlama (YMH 219) · Fırat Üniversitesi

## Tercih edilen LLM
**Ollama (yerel, ücretsiz)** — varsayılan model `llama3.2`. Bulut API'si ve API anahtarı kullanılmamıştır; bu yüzden repoda gizli bilgi yoktur.

## Kullanılan teknolojiler
- C# / .NET 8 · Windows Forms (Visual Studio 2022 veya üzeri)
- `HttpClient` ile POST (`/api/chat`) ve GET (`/api/tags`) istekleri
- `async/await`, `CancellationToken` (yanıtı durdurma)
- `System.Text.Json` (serileştirme/çözümleme) — **ek NuGet paketi gerekmez**

## Kurulum ve çalıştırma
1. [Ollama](https://ollama.com/download)'yı kurun ve bir model indirin:
   ```
   ollama pull llama3.2
   ```
2. Ollama'nın çalıştığından emin olun (genelde kurulumdan sonra arka planda çalışır; `http://localhost:11434`).
3. `YMH219-Chatbot.csproj` dosyasını Visual Studio'da açın (.NET 8 SDK veya üzeri gerekir).
4. **F5** ile çalıştırın. Üstteki durum çubuğunda “● Bağlı” yazısını görmelisiniz.

## Temel özellikler
- Mesaj yazıp gönderme (Enter: gönder, Shift+Enter: yeni satır); yanıt balon olarak görünür
- Konuşma geçmişi `ChatServisi` içinde `List<Mesaj>` ile tutulur (son 40 mesaj bağlam olarak gönderilir)
- Servise erişilemezse / model yoksa / zaman aşımı olursa uygulama çökmez, anlaşılır hata balonu gösterilir
- Sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir; arayüz yalnızca bu sınıfı çağırır
- Yanıt beklerken **Durdur** düğmesi ile isteği iptal etme

### İsteğe bağlı geliştirmeler (tamamı yapıldı)
| Özellik | Nasıl kullanılır |
|---|---|
| Sistem talimatı / rol | Üstteki **Rol** listesi (Ders asistanı, Kısa ve öz, Kod inceleyici, Özel…) |
| Geçmişi dosyaya kaydet / oku | **💾 Kaydet** / **📂 Yükle** (JSON) |
| Model seçme | **Model** listesi (Ollama'daki modeller otomatik listelenir, elle de yazılabilir) · `/model <ad>` |
| Geçmişi temizleme | **🗑 Temizle** düğmesi veya `/temizle` komutu |

Ek komut: `/yardim`

## Proje yapısı
```
Models/     Mesaj, SohbetKaydi
Services/   ChatServisi (HTTP + JSON + geçmiş), GecmisDeposu (dosya), ChatHatasi
UI/         Tema, BalonKontrol, SohbetPaneli, YuvarlakButon/Panel (özel çizim)
MainForm.cs Ana pencere
```

## Ekran görüntüleri
| Sohbet | Rol seçimi / hata mesajı |
|---|---|
| ![Sohbet](docs/ekran1.png) | ![Rol](docs/ekran2.png) |

## Bilinen sınırlamalar / geliştirme notları
- Yanıtlar tek seferde gelir (akış/streaming yok); uzun yanıtlarda “Yazıyor…” gösterilir.
- Markdown biçimlendirmesi (kalın, kod bloğu) işlenmez, düz metin gösterilir.
- Yalnızca Ollama desteklenir; bulut API'si için `ChatServisi` içindeki istek/yanıt kısmı uyarlanabilir.
- Windows dışında çalışmaz (Windows Forms).
- Eğitsel amaçlı bir projedir; zararlı içerik üretimi için kullanılmamalıdır.
- `async/await`, `CancellationToken` (yanıtı durdurma)
- `System.Text.Json` (serileştirme/çözümleme) — **ek NuGet paketi gerekmez**

## Kurulum ve çalıştırma
1. [Ollama](https://ollama.com/download)'yı kurun ve bir model indirin:
   ```
   ollama pull llama3.2
   ```
2. Ollama'nın çalıştığından emin olun (genelde kurulumdan sonra arka planda çalışır; `http://localhost:11434`).
3. `YMH219-Chatbot.csproj` dosyasını Visual Studio 2022'de açın (.NET 8 SDK gerekir).
4. **F5** ile çalıştırın. Üstteki durum çubuğunda “● Bağlı” yazısını görmelisiniz.

## Temel özellikler
- Mesaj yazıp gönderme (Enter: gönder, Shift+Enter: yeni satır); yanıt balon olarak görünür
- Konuşma geçmişi `ChatServisi` içinde `List<Mesaj>` ile tutulur (son 40 mesaj bağlam olarak gönderilir)
- Servise erişilemezse / model yoksa / zaman aşımı olursa uygulama çökmez, anlaşılır hata balonu gösterilir
- Sohbet mantığı `ChatServisi` sınıfında kapsüllenmiştir; arayüz yalnızca bu sınıfı çağırır
- Yanıt beklerken **Durdur** düğmesi ile isteği iptal etme

### İsteğe bağlı geliştirmeler (tamamı yapıldı)
| Özellik | Nasıl kullanılır |
|---|---|
| Sistem talimatı / rol | Üstteki **Rol** listesi (Ders asistanı, Kısa ve öz, Kod inceleyici, Özel…) |
| Geçmişi dosyaya kaydet / oku | **💾 Kaydet** / **📂 Yükle** (JSON) |
| Model seçme | **Model** listesi (Ollama'daki modeller otomatik listelenir, elle de yazılabilir) · `/model <ad>` |
| Geçmişi temizleme | **🗑 Temizle** düğmesi veya `/temizle` komutu |

Ek komut: `/yardim`

## Proje yapısı
```
Models/     Mesaj, SohbetKaydi
Services/   ChatServisi (HTTP + JSON + geçmiş), GecmisDeposu (dosya), ChatHatasi
UI/         Tema, BalonKontrol, SohbetPaneli, YuvarlakButon/Panel (özel çizim)
MainForm.cs Ana pencere
```

## Ekran görüntüleri
| Sohbet | Rol seçimi / hata mesajı |
|---|---|
| ![Sohbet](docs/ekran1.png) | ![Rol](docs/ekran2.png) |

*(Uygulamayı çalıştırıp `docs/ekran1.png` ve `docs/ekran2.png` olarak ekran görüntülerinizi ekleyin.)*

## Bilinen sınırlamalar / geliştirme notları
- Yanıtlar tek seferde gelir (akış/streaming yok); uzun yanıtlarda “Yazıyor…” gösterilir.
- Markdown biçimlendirmesi (kalın, kod bloğu) işlenmez, düz metin gösterilir.
- Yalnızca Ollama desteklenir; bulut API'si için `ChatServisi` içindeki istek/yanıt kısmı uyarlanabilir.
- Windows dışında çalışmaz (Windows Forms).
- Eğitsel amaçlı bir projedir; zararlı içerik üretimi için kullanılmamalıdır.
