namespace YMH219Chatbot.Services;

/// <summary>Kullanıcıya gösterilebilecek, anlaşılır mesaj taşıyan servis hatası.</summary>
public class ChatHatasi : Exception
{
    public ChatHatasi(string mesaj) : base(mesaj) { }
    public ChatHatasi(string mesaj, Exception ic) : base(mesaj, ic) { }
}
