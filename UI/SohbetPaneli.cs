namespace YMH219Chatbot.UI;

/// <summary>Balonları alt alta dizen, kaydırılabilir sohbet alanı.</summary>
public class SohbetPaneli : FlowLayoutPanel
{
    private bool _yerlestiriyor;

    public SohbetPaneli()
    {
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        BackColor = Tema.Arka;
        Padding = new Padding(0, 10, 0, 10);
        DoubleBuffered = true;

        // Yatay kaydırma çubuğunu kalıcı olarak gizle
        AutoScroll = true;
        HorizontalScroll.Enabled = false;
        HorizontalScroll.Visible = false;
        HorizontalScroll.Maximum = 0;
        AutoScroll = false;
        VerticalScroll.Visible = false;
        AutoScroll = true;
    }

    private int Genislik => Math.Max(200, ClientSize.Width - Padding.Horizontal);

    public BalonKontrol Ekle(string metin, BalonTuru tur, DateTime? zaman = null)
    {
        var balon = new BalonKontrol(metin, tur, zaman);
        balon.BoyutHesapla(Genislik);
        Controls.Add(balon);
        PerformLayout();
        ScrollControlIntoView(balon);
        return balon;
    }

    public void Kaldir(BalonKontrol balon)
    {
        Controls.Remove(balon);
        balon.Dispose();
    }

    public void Temizle()
    {
        SuspendLayout();
        foreach (var c in Controls.Cast<Control>().ToList())
        {
            Controls.Remove(c);
            c.Dispose();
        }
        ResumeLayout(true);
    }

    protected override void OnClientSizeChanged(EventArgs e)
    {
        base.OnClientSizeChanged(e);
        if (_yerlestiriyor) return;

        _yerlestiriyor = true;
        try
        {
            SuspendLayout();
            foreach (var b in Controls.OfType<BalonKontrol>())
                b.BoyutHesapla(Genislik);
            ResumeLayout(true);
        }
        finally { _yerlestiriyor = false; }
    }
}
