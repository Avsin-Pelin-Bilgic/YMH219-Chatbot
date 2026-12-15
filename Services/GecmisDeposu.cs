using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219Chatbot.Models;

namespace YMH219Chatbot.Services;

/// <summary>Sohbet geçmişini JSON dosyasına kaydeder / dosyadan okur.</summary>
public static class GecmisDeposu
{
    private static readonly JsonSerializerOptions Ayar = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Türkçe karakterler okunaklı kalsın
    };

    public static void Kaydet(string yol, SohbetKaydi kayit)
        => File.WriteAllText(yol, JsonSerializer.Serialize(kayit, Ayar), Encoding.UTF8);

    public static SohbetKaydi Yukle(string yol)
    {
        string json = File.ReadAllText(yol, Encoding.UTF8);
        return JsonSerializer.Deserialize<SohbetKaydi>(json, Ayar)
               ?? throw new InvalidDataException("Dosya geçerli bir sohbet kaydı içermiyor.");
    }
}
