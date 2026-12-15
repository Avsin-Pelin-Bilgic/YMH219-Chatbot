namespace YMH219Chatbot.Models;

/// <summary>Konuşmadaki tek bir mesaj. Rol: "user" veya "assistant".</summary>
public class Mesaj
{
    public string Rol { get; set; } = "user";
    public string Icerik { get; set; } = "";
    public DateTime Zaman { get; set; } = DateTime.Now;

    public Mesaj() { }

    public Mesaj(string rol, string icerik)
    {
        Rol = rol;
        Icerik = icerik;
    }
}

/// <summary>Dosyaya kaydedilen/okunan sohbet paketi.</summary>
public class SohbetKaydi
{
    public string Model { get; set; } = "";
    public string SistemTalimati { get; set; } = "";
    public List<Mesaj> Mesajlar { get; set; } = new();
}
