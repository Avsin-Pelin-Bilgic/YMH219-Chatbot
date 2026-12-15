using System.Drawing.Drawing2D;

namespace YMH219Chatbot.UI;

internal static class Cizim
{
    public static GraphicsPath Yuvarlak(Rectangle r, int yaricap)
    {
        int d = yaricap * 2;
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}

/// <summary>Yuvarlatılmış köşeli, gradyanlı/düz buton.</summary>
public class YuvarlakButon : Button
{
    private bool _ustunde, _basili;

    public bool Dolgulu { get; set; } = true;   // true: gradyan vurgu, false: sade yüzey
    public int Yaricap { get; set; } = 12;

    public YuvarlakButon()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        ForeColor = Color.White;
        Font = new Font(Tema.FontAilesi, 10f, FontStyle.Bold);
        Height = 38;
    }

    protected override void OnMouseEnter(EventArgs e) { _ustunde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _ustunde = false; _basili = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _basili = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _basili = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? BackColor);

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Cizim.Yuvarlak(r, Yaricap);

        if (!Enabled)
        {
            using var f = new SolidBrush(Tema.Yuzey2);
            g.FillPath(f, yol);
            TextRenderer.DrawText(g, Text, Font, r, Tema.Soluk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            return;
        }

        if (Dolgulu)
        {
            Color a = Tema.Vurgu1, b = Tema.Vurgu2;
            if (_basili) { a = ControlPaint.Dark(a, 0.1f); b = ControlPaint.Dark(b, 0.1f); }
            else if (_ustunde) { a = ControlPaint.Light(a, 0.15f); b = ControlPaint.Light(b, 0.15f); }
            using var f = new LinearGradientBrush(r, a, b, 25f);
            g.FillPath(f, yol);
        }
        else
        {
            Color c = _basili ? Tema.Kenar : _ustunde ? Color.FromArgb(44, 50, 70) : Tema.Yuzey2;
            using var f = new SolidBrush(c);
            g.FillPath(f, yol);
            using var kalem = new Pen(Tema.Kenar);
            g.DrawPath(kalem, yol);
        }

        TextRenderer.DrawText(g, Text, Font, r, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }
}

/// <summary>Yuvarlatılmış köşeli, odaklanınca vurgu çizgisi gösteren kapsayıcı panel.</summary>
public class YuvarlakPanel : Panel
{
    public int Yaricap { get; set; } = 16;
    public bool Odakta { get; set; }

    public YuvarlakPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? Color.Black);

        var r = new Rectangle(0, 0, Width - 1, Height - 1);
        using var yol = Cizim.Yuvarlak(r, Yaricap);
        using var f = new SolidBrush(BackColor);
        g.FillPath(f, yol);
        using var kalem = new Pen(Odakta ? Tema.Vurgu1 : Tema.Kenar, Odakta ? 1.6f : 1f);
        g.DrawPath(kalem, yol);
    }
}
