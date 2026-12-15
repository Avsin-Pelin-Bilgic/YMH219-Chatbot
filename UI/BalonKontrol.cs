using System.Drawing.Drawing2D;

namespace YMH219Chatbot.UI;

public enum BalonTuru { Kullanici, Bot, Hata, Sistem }

/// <summary>Tek bir sohbet balonu. Genişliği panel belirler, yüksekliği metne göre hesaplanır.</summary>
public class BalonKontrol : Control
{
    private const int PadX = 14, PadY = 10, Dikey = 6, Yan = 16, Yaricap = 18, Kuyruk = 4, ZamanYuksekligi = 14;
    private const TextFormatFlags Bayrak = TextFormatFlags.WordBreak | TextFormatFlags.NoPadding |
                                           TextFormatFlags.Left | TextFormatFlags.NoPrefix;

    private readonly Font _metinFont = new(Tema.FontAilesi, 10.5f);
    private readonly Font _zamanFont = new(Tema.FontAilesi, 7.5f);
    private Rectangle _balon;
    private Size _metinBoyut;

    public string Metin { get; }
    public BalonTuru Tur { get; }
    public DateTime Zaman { get; }

    public BalonKontrol(string metin, BalonTuru tur, DateTime? zaman = null)
    {
        Metin = metin;
        Tur = tur;
        Zaman = zaman ?? DateTime.Now;

        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Tema.Arka;
        Margin = Padding.Empty;

        if (tur != BalonTuru.Sistem)
        {
            var menu = new ContextMenuStrip();
            menu.Items.Add("Kopyala", null, (_, _) => { try { Clipboard.SetText(Metin); } catch { } });
            ContextMenuStrip = menu;
        }
    }

    /// <summary>Verilen toplam genişliğe göre balonun boyutunu hesaplar.</summary>
    public void BoyutHesapla(int genislik)
    {
        genislik = Math.Max(genislik, 160);
        int maks = (int)(genislik * (Tur == BalonTuru.Sistem ? 0.9 : 0.72));

        _metinBoyut = TextRenderer.MeasureText(Metin, _metinFont, new Size(maks - 2 * PadX, int.MaxValue), Bayrak);

        int w = Math.Min(Math.Max(_metinBoyut.Width + 2 * PadX + 4, 76), maks);
        int zamanH = Tur == BalonTuru.Sistem ? 0 : ZamanYuksekligi;
        int h = _metinBoyut.Height + 2 * PadY + zamanH;
        if (Tur == BalonTuru.Sistem) h = _metinBoyut.Height + 6;

        int x = Tur switch
        {
            BalonTuru.Kullanici => genislik - w - Yan,
            BalonTuru.Sistem => (genislik - w) / 2,
            _ => Yan
        };

        _balon = new Rectangle(x, Dikey, w, h);
        Size = new Size(genislik, h + 2 * Dikey);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(BackColor);
        if (_balon.IsEmpty) return;

        if (Tur == BalonTuru.Sistem)
        {
            TextRenderer.DrawText(g, Metin, _metinFont, _balon, Tema.Soluk,
                                  Bayrak | TextFormatFlags.HorizontalCenter);
            return;
        }

        var r = new Rectangle(_balon.X, _balon.Y, _balon.Width - 1, _balon.Height - 1);
        int tl = Yaricap, tr = Yaricap, br = Yaricap, bl = Yaricap;
        if (Tur == BalonTuru.Kullanici) br = Kuyruk; else bl = Kuyruk;

        using var yol = YuvarlakYol(r, tl, tr, br, bl);

        if (Tur == BalonTuru.Kullanici)
        {
            using var firca = new LinearGradientBrush(r, Tema.Vurgu1, Tema.Vurgu2, 35f);
            g.FillPath(firca, yol);
        }
        else
        {
            using var firca = new SolidBrush(Tur == BalonTuru.Hata ? Tema.BalonHata : Tema.BalonBot);
            g.FillPath(firca, yol);
            using var kalem = new Pen(Tur == BalonTuru.Hata ? Tema.Hata : Tema.Kenar);
            g.DrawPath(kalem, yol);
        }

        var metinAlani = new Rectangle(_balon.X + PadX, _balon.Y + PadY,
                                       _balon.Width - 2 * PadX, _metinBoyut.Height + 2);
        TextRenderer.DrawText(g, Metin, _metinFont, metinAlani, Color.White, Bayrak);

        var zamanAlani = new Rectangle(_balon.X + PadX, _balon.Bottom - PadY - ZamanYuksekligi + 6,
                                       _balon.Width - 2 * PadX, ZamanYuksekligi);
        var zamanRenk = Tur == BalonTuru.Kullanici ? Color.FromArgb(210, 255, 255, 255) : Tema.Soluk;
        TextRenderer.DrawText(g, Zaman.ToString("HH:mm"), _zamanFont, zamanAlani, zamanRenk,
                              TextFormatFlags.Right | TextFormatFlags.NoPadding);
    }

    private static GraphicsPath YuvarlakYol(Rectangle r, int tl, int tr, int br, int bl)
    {
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, tl * 2, tl * 2, 180, 90);
        p.AddArc(r.Right - tr * 2, r.Y, tr * 2, tr * 2, 270, 90);
        p.AddArc(r.Right - br * 2, r.Bottom - br * 2, br * 2, br * 2, 0, 90);
        p.AddArc(r.X, r.Bottom - bl * 2, bl * 2, bl * 2, 90, 90);
        p.CloseFigure();
        return p;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _metinFont.Dispose();
            _zamanFont.Dispose();
            ContextMenuStrip?.Dispose();
        }
        base.Dispose(disposing);
    }
}
