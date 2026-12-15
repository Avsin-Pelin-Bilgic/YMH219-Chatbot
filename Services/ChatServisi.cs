using System.Net;
using System.Text;
using System.Text.Json;
using YMH219Chatbot.Models;

namespace YMH219Chatbot.Services;

/// <summary>
/// Ollama (yerel LLM) ile konuşan servis sınıfı.
/// HTTP isteği, JSON işleme, konuşma geçmişi ve hata yönetimi burada kapsüllenir;
/// arayüz yalnızca MesajGonderAsync / ModelleriGetirAsync çağırır.
/// </summary>
public class ChatServisi : IDisposable
{
    private const int MaksGecmisMesaji = 40; // bağlam penceresini makul tutmak için

    private readonly HttpClient _http;
    private readonly List<Mesaj> _gecmis = new();

    public string Model { get; set; } = "llama3.2";
    public string SistemTalimati { get; set; } = "";
    public IReadOnlyList<Mesaj> Gecmis => _gecmis;

    public ChatServisi(string adres = "http://localhost:11434")
    {
        _http = new HttpClient
        {
            BaseAddress = new Uri(adres),
            Timeout = TimeSpan.FromMinutes(5) // model ilk yüklenirken yavaş olabilir
        };
    }

    /// <summary>Kullanıcı mesajını geçmişe ekler, modele gönderir, yanıtı geçmişe ekleyip döndürür.</summary>
    public async Task<string> MesajGonderAsync(string kullaniciMesaji, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(kullaniciMesaji))
            throw new ChatHatasi("Boş mesaj gönderilemez.");
        if (string.IsNullOrWhiteSpace(Model))
            throw new ChatHatasi("Lütfen önce bir model seçin veya yazın.");

        var kullanici = new Mesaj("user", kullaniciMesaji.Trim());
        _gecmis.Add(kullanici);

        try
        {
            var istek = new { model = Model.Trim(), stream = false, messages = MesajlariHazirla() };
            string json = JsonSerializer.Serialize(istek);

            using var icerik = new StringContent(json, Encoding.UTF8, "application/json");
            using var yanit = await _http.PostAsync("api/chat", icerik, ct);
            string govde = await yanit.Content.ReadAsStringAsync(ct);

            if (!yanit.IsSuccessStatusCode)
                throw new ChatHatasi(HataMetniCikar(govde, yanit.StatusCode));

            using var doc = JsonDocument.Parse(govde);
            string cevap = doc.RootElement
                .GetProperty("message")
                .GetProperty("content")
                .GetString()?.Trim() ?? "";

            _gecmis.Add(new Mesaj("assistant", cevap));
            return cevap;
        }
        catch (Exception ex)
        {
            // Başarısız istekte geçmiş tutarlı kalsın: kullanıcı mesajını geri al.
            _gecmis.Remove(kullanici);
            throw Cevir(ex, ct);
        }
    }

    /// <summary>Ollama'da yüklü modellerin adlarını getirir.</summary>
    public async Task<List<string>> ModelleriGetirAsync(CancellationToken ct = default)
    {
        try
        {
            using var kisa = CancellationTokenSource.CreateLinkedTokenSource(ct);
            kisa.CancelAfter(TimeSpan.FromSeconds(5));

            string govde = await _http.GetStringAsync("api/tags", kisa.Token);
            using var doc = JsonDocument.Parse(govde);

            var liste = new List<string>();
            foreach (var m in doc.RootElement.GetProperty("models").EnumerateArray())
            {
                string? ad = m.GetProperty("name").GetString();
                if (!string.IsNullOrWhiteSpace(ad)) liste.Add(ad);
            }
            return liste;
        }
        catch (Exception ex)
        {
            throw Cevir(ex, ct);
        }
    }

    public void GecmisiTemizle() => _gecmis.Clear();

    /// <summary>Dosyadan okunan sohbeti servise yükler.</summary>
    public void GecmisiYukle(SohbetKaydi kayit)
    {
        _gecmis.Clear();
        _gecmis.AddRange(kayit.Mesajlar.Where(m => !string.IsNullOrWhiteSpace(m.Icerik)));
        if (!string.IsNullOrWhiteSpace(kayit.Model)) Model = kayit.Model;
        SistemTalimati = kayit.SistemTalimati ?? "";
    }

    // ---- yardımcılar ----------------------------------------------------

    private List<object> MesajlariHazirla()
    {
        var liste = new List<object>();

        if (!string.IsNullOrWhiteSpace(SistemTalimati))
            liste.Add(new { role = "system", content = SistemTalimati });

        int baslangic = Math.Max(0, _gecmis.Count - MaksGecmisMesaji);
        for (int i = baslangic; i < _gecmis.Count; i++)
            liste.Add(new { role = _gecmis[i].Rol, content = _gecmis[i].Icerik });

        return liste;
    }

    private string HataMetniCikar(string govde, HttpStatusCode kod)
    {
        string? sunucuMesaji = null;
        try
        {
            using var doc = JsonDocument.Parse(govde);
            if (doc.RootElement.TryGetProperty("error", out var e))
                sunucuMesaji = e.GetString();
        }
        catch (JsonException) { /* gövde JSON değil, yok say */ }

        if (kod == HttpStatusCode.NotFound)
            return $"'{Model}' modeli bulunamadı. Terminalde şunu çalıştırın: ollama pull {Model}";

        return string.IsNullOrWhiteSpace(sunucuMesaji)
            ? $"Sunucu hata döndürdü ({(int)kod} {kod})."
            : $"Sunucu hatası: {sunucuMesaji}";
    }

    private static ChatHatasi Cevir(Exception ex, CancellationToken ct) => ex switch
    {
        ChatHatasi c => c,
        OperationCanceledException when ct.IsCancellationRequested
            => new ChatHatasi("İstek iptal edildi.", ex),
        TaskCanceledException
            => new ChatHatasi("Model zamanında yanıt vermedi (zaman aşımı). Biraz sonra tekrar deneyin.", ex),
        HttpRequestException
            => new ChatHatasi("Ollama servisine ulaşılamadı. Ollama'nın çalıştığından emin olun (adres: localhost:11434).", ex),
        JsonException or KeyNotFoundException or InvalidOperationException
            => new ChatHatasi("Sunucudan beklenmeyen bir yanıt alındı.", ex),
        _ => new ChatHatasi("Beklenmeyen bir hata oluştu: " + ex.Message, ex)
    };

    public void Dispose() => _http.Dispose();
}
