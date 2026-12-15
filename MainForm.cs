using YMH219Chatbot.Models;
using YMH219Chatbot.Services;
using YMH219Chatbot.UI;

namespace YMH219Chatbot;

public class MainForm : Form
{
    // (görünen ad, sistem talimatı). Son eleman "Özel…" seçeneğidir.
    private static readonly (string Ad, string? Talimat)[] Roller =
    {
        ("Genel asistan", ""),
        ("Ders asistanı (NYP / C#)",
         "Sen Nesne Tabanlı Programlama dersi için yardımcı bir ders asistanısın. C# ve .NET konularında Türkçe, sade ve örnek odaklı yanıt ver. Ödevleri doğrudan çözmek yerine yönlendir ve ipuçları ver."),
        ("Kısa ve öz",
         "Her zaman Türkçe ve en fazla üç cümleyle yanıt ver."),
        ("Kod inceleyici",
         "Sen deneyimli bir C# kod inceleyicisisin. Verilen kodu okunabilirlik, nesne tabanlı tasarım ve hata yönetimi açısından Türkçe olarak değerlendir; somut iyileştirme önerileri sun."),
        ("Özel…", null)
    };

    private readonly ChatServisi _servis = new();
    private CancellationTokenSource? _cts;
    private bool _mesgul;
    private bool _yukleniyor;
    private int _oncekiRol;
    private string _ozelTalimat = "";

    private readonly SohbetPaneli _sohbet = new();
    private readonly Label _lblDurum = new();
    private readonly ComboBox _cmbModel = new();
    private readonly ComboBox _cmbRol = new();
    private readonly TextBox _txtGiris = new();
    private readonly YuvarlakPanel _kutu = new();
    private readonly YuvarlakButon _btnGonder = new();
    private readonly YuvarlakButon _btnTemizle = new();
    private readonly YuvarlakButon _btnKaydet = new();
    private readonly YuvarlakButon _btnYukle = new();
    private readonly YuvarlakButon _btnYenile = new();

    public MainForm()
    {
        Text = "YMH219 · LLM Sohbet Botu";
        ClientSize = new Size(1000, 720);
        MinimumSize = new Size(720, 560);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.Arka;
        ForeColor = Tema.Metin;
        Font = new Font(Tema.FontAilesi, 10f);
        DoubleBuffered = true;

        ArayuzuKur();

        Shown += async (_, _) =>
        {
            _sohbet.Ekle("Merhaba! 👋 Ben yerel bir dil modeliyle çalışan sohbet botuyum. " +
                         "Bir şey yazarak başlayın ya da /yardim yazıp komutlara göz atın.", BalonTuru.Bot);
            await ModelleriYenileAsync(ilkAcilis: true);
            _txtGiris.Focus();
        };

        FormClosing += (_, _) =>
        {
            _cts?.Cancel();
            _servis.Dispose();
        };
    }

    // ===================== ARAYÜZ =====================

    private void ArayuzuKur()
    {
        // --- Başlık ---
        var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 66, BackColor = Tema.Yuzey };

        var lblBaslik = new Label
        {
            Text = "✨ Sohbet Botu",
            Font = new Font(Tema.FontAilesi, 17f, FontStyle.Bold),
            ForeColor = Tema.Metin,
            AutoSize = true,
            Location = new Point(22, 8),
            BackColor = Color.Transparent
        };

        _lblDurum.Font = new Font(Tema.FontAilesi, 9f);
        _lblDurum.AutoSize = true;
        _lblDurum.Location = new Point(26, 42);
        _lblDurum.BackColor = Color.Transparent;
        DurumAyarla("Bağlanıyor…", Tema.Uyari);

        StilVer(_btnTemizle, "🗑 Temizle", 110);
        StilVer(_btnKaydet, "💾 Kaydet", 100);
        StilVer(_btnYukle, "📂 Yükle", 96);
        foreach (var b in new[] { _btnTemizle, _btnKaydet, _btnYukle })
        {
            b.Dolgulu = false;
            b.Height = 36;
            b.Margin = new Padding(8, 0, 0, 0);
        }

        var sagAraclar = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 15, 20, 0),
            BackColor = Tema.Yuzey
        };
        sagAraclar.Controls.AddRange(new Control[] { _btnTemizle, _btnKaydet, _btnYukle });

        pnlBaslik.Controls.Add(lblBaslik);
        pnlBaslik.Controls.Add(_lblDurum);
        pnlBaslik.Controls.Add(sagAraclar);
        pnlBaslik.Paint += (s, e) =>
        {
            using var kalem = new Pen(Tema.Kenar);
            e.Graphics.DrawLine(kalem, 0, pnlBaslik.Height - 1, pnlBaslik.Width, pnlBaslik.Height - 1);
        };

        // --- Model / rol çubuğu ---
        var pnlAraclar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 50,
            BackColor = Tema.Yuzey,
            Padding = new Padding(22, 9, 0, 0),
            WrapContents = false
        };

        _cmbModel.Text = _servis.Model;
        _cmbModel.Width = 210;
        StilVer(_cmbModel);
        _cmbModel.DropDownStyle = ComboBoxStyle.DropDown; // elle model adı yazılabilsin
        _cmbModel.TextChanged += (_, _) =>
        {
            if (!_yukleniyor) _servis.Model = _cmbModel.Text.Trim();
        };

        _cmbRol.Width = 230;
        StilVer(_cmbRol);
        _cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        foreach (var (ad, _) in Roller) _cmbRol.Items.Add(ad);
        _cmbRol.SelectedIndex = 0;
        _cmbRol.SelectedIndexChanged += (_, _) => RolDegisti();

        StilVer(_btnYenile, "⟳", 38);
        _btnYenile.Dolgulu = false;
        _btnYenile.Height = 30;
        _btnYenile.Yaricap = 9;
        _btnYenile.Margin = new Padding(8, 1, 0, 0);
        _btnYenile.Click += async (_, _) => await ModelleriYenileAsync(ilkAcilis: false);

        pnlAraclar.Controls.Add(EtiketYap("Model"));
        pnlAraclar.Controls.Add(_cmbModel);
        pnlAraclar.Controls.Add(_btnYenile);
        pnlAraclar.Controls.Add(EtiketYap("Rol", 20));
        pnlAraclar.Controls.Add(_cmbRol);

        // --- Giriş alanı ---
        var pnlGiris = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 96,
            BackColor = Tema.Arka,
            Padding = new Padding(22, 14, 22, 20)
        };

        _kutu.Dock = DockStyle.Fill;
        _kutu.BackColor = Tema.Yuzey2;
        _kutu.Padding = new Padding(16, 12, 12, 8);

        _txtGiris.Dock = DockStyle.Fill;
        _txtGiris.Multiline = true;
        _txtGiris.BorderStyle = BorderStyle.None;
        _txtGiris.BackColor = Tema.Yuzey2;
        _txtGiris.ForeColor = Tema.Metin;
        _txtGiris.Font = new Font(Tema.FontAilesi, 11f);
        _txtGiris.PlaceholderText = "Mesajınızı yazın…  (Enter: gönder · Shift+Enter: yeni satır · /yardim)";
        _txtGiris.ScrollBars = ScrollBars.None;
        _txtGiris.Enter += (_, _) => { _kutu.Odakta = true; _kutu.Invalidate(); };
        _txtGiris.Leave += (_, _) => { _kutu.Odakta = false; _kutu.Invalidate(); };
        _txtGiris.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                if (!_mesgul) await GonderAsync();
            }
        };
        _kutu.Controls.Add(_txtGiris);

        var bosluk = new Panel { Dock = DockStyle.Right, Width = 12, BackColor = Tema.Arka };

        StilVer(_btnGonder, "Gönder ➤", 118);
        _btnGonder.Dock = DockStyle.Right;
        _btnGonder.Height = 60;
        _btnGonder.Yaricap = 16;
        _btnGonder.Click += async (_, _) =>
        {
            if (_mesgul) _cts?.Cancel();
            else await GonderAsync();
        };

        pnlGiris.Controls.Add(_kutu);
        pnlGiris.Controls.Add(bosluk);
        pnlGiris.Controls.Add(_btnGonder);

        // --- Olaylar ---
        _btnTemizle.Click += (_, _) => GecmisiTemizle();
        _btnKaydet.Click += (_, _) => SohbetiKaydet();
        _btnYukle.Click += (_, _) => SohbetiYukle();

        // Sıra önemli: en son eklenen en dışa yerleşir.
        Controls.Add(_sohbet);
        _sohbet.Dock = DockStyle.Fill;
        Controls.Add(pnlGiris);
        Controls.Add(pnlAraclar);
        Controls.Add(pnlBaslik);
    }

    private static void StilVer(YuvarlakButon b, string metin, int genislik)
    {
        b.Text = metin;
        b.Width = genislik;
    }

    private static void StilVer(ComboBox c)
    {
        c.FlatStyle = FlatStyle.Flat;
        c.BackColor = Tema.Yuzey2;
        c.ForeColor = Tema.Metin;
        c.Font = new Font(Tema.FontAilesi, 10f);
        c.Margin = new Padding(8, 2, 0, 0);
    }

    private static Label EtiketYap(string metin, int solBosluk = 0) => new()
    {
        Text = metin,
        AutoSize = true,
        ForeColor = Tema.Soluk,
        Margin = new Padding(solBosluk, 6, 0, 0),
        BackColor = Color.Transparent
    };

    private void DurumAyarla(string metin, Color renk)
    {
        _lblDurum.Text = "● " + metin;
        _lblDurum.ForeColor = renk;
    }

    private void MesgulAyarla(bool mesgul)
    {
        _mesgul = mesgul;
        _btnGonder.Text = mesgul ? "■ Durdur" : "Gönder ➤";
        _btnTemizle.Enabled = _btnKaydet.Enabled = _btnYukle.Enabled = !mesgul;
        _cmbModel.Enabled = _cmbRol.Enabled = !mesgul;
        if (mesgul) DurumAyarla("Yanıt yazılıyor…", Tema.Uyari);
        else _txtGiris.Focus();
    }

    // ===================== SOHBET =====================

    private async Task GonderAsync()
    {
        string metin = _txtGiris.Text.Trim();
        if (metin.Length == 0) return;

        _txtGiris.Clear();

        if (metin.StartsWith('/'))
        {
            KomutCalistir(metin);
            return;
        }

        _sohbet.Ekle(metin, BalonTuru.Kullanici);
        MesgulAyarla(true);
        var bekle = _sohbet.Ekle("Yazıyor…", BalonTuru.Sistem);
        _cts = new CancellationTokenSource();

        try
        {
            string cevap = await _servis.MesajGonderAsync(metin, _cts.Token);
            _sohbet.Kaldir(bekle);
            _sohbet.Ekle(string.IsNullOrWhiteSpace(cevap) ? "(Model boş yanıt döndürdü.)" : cevap, BalonTuru.Bot);
            DurumAyarla("Hazır", Tema.Basari);
        }
        catch (ChatHatasi ex)
        {
            _sohbet.Kaldir(bekle);
            _sohbet.Ekle("⚠ " + ex.Message, BalonTuru.Hata);
            DurumAyarla("Hata oluştu", Tema.Hata);
        }
        finally
        {
            _cts?.Dispose();
            _cts = null;
            MesgulAyarla(false);
        }
    }

    private void KomutCalistir(string komut)
    {
        var parca = komut.Split(' ', 2, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        switch (parca[0].ToLowerInvariant())
        {
            case "/temizle":
                GecmisiTemizle();
                break;

            case "/model":
                if (parca.Length > 1) { _cmbModel.Text = parca[1]; _sohbet.Ekle($"Model: {parca[1]}", BalonTuru.Sistem); }
                else _sohbet.Ekle($"Geçerli model: {_servis.Model}", BalonTuru.Sistem);
                break;

            case "/yardim":
                _sohbet.Ekle("Komutlar:\n" +
                             "/temizle – konuşma geçmişini siler\n" +
                             "/model <ad> – kullanılacak modeli değiştirir\n" +
                             "/yardim – bu listeyi gösterir\n\n" +
                             "Üstteki çubuktan model ve bot rolünü seçebilir, sohbeti dosyaya kaydedip tekrar yükleyebilirsiniz.",
                             BalonTuru.Bot);
                break;

            default:
                _sohbet.Ekle($"Bilinmeyen komut: {parca[0]} (komutlar için /yardim)", BalonTuru.Hata);
                break;
        }
    }

    private void GecmisiTemizle()
    {
        _servis.GecmisiTemizle();
        _sohbet.Temizle();
        _sohbet.Ekle("Konuşma geçmişi temizlendi. Yeni bir sohbete başlayabilirsiniz.", BalonTuru.Sistem);
    }

    // ===================== MODEL & ROL =====================

    private async Task ModelleriYenileAsync(bool ilkAcilis)
    {
        DurumAyarla("Bağlanıyor…", Tema.Uyari);
        try
        {
            var modeller = await _servis.ModelleriGetirAsync();

            _yukleniyor = true;
            string mevcut = _cmbModel.Text;
            _cmbModel.Items.Clear();
            _cmbModel.Items.AddRange(modeller.Cast<object>().ToArray());

            if (modeller.Count > 0 && !modeller.Contains(mevcut))
                _cmbModel.SelectedIndex = 0;
            _yukleniyor = false;
            _servis.Model = _cmbModel.Text.Trim();

            if (modeller.Count == 0)
            {
                DurumAyarla("Bağlı · yüklü model yok", Tema.Uyari);
                _sohbet.Ekle("Ollama çalışıyor ama yüklü model yok. Terminalde şunu çalıştırın: ollama pull llama3.2",
                             BalonTuru.Hata);
            }
            else
            {
                DurumAyarla($"Bağlı · {modeller.Count} model", Tema.Basari);
                if (!ilkAcilis) _sohbet.Ekle("Model listesi yenilendi.", BalonTuru.Sistem);
            }
        }
        catch (ChatHatasi ex)
        {
            _yukleniyor = false;
            DurumAyarla("Ollama'ya ulaşılamadı", Tema.Hata);
            _sohbet.Ekle("⚠ " + ex.Message, BalonTuru.Hata);
        }
    }

    private void RolDegisti()
    {
        if (_yukleniyor) return;
        int i = _cmbRol.SelectedIndex;
        if (i < 0) return;

        if (i == Roller.Length - 1) // Özel…
        {
            string? yeni = OzelTalimatSor(_ozelTalimat);
            if (yeni == null)
            {
                _yukleniyor = true;
                _cmbRol.SelectedIndex = _oncekiRol;
                _yukleniyor = false;
                return;
            }
            _ozelTalimat = yeni;
            _servis.SistemTalimati = yeni;
        }
        else
        {
            _servis.SistemTalimati = Roller[i].Talimat ?? "";
        }

        _oncekiRol = i;
        _sohbet.Ekle($"Bot rolü: {Roller[i].Ad}", BalonTuru.Sistem);
    }

    private void RolSec(string talimat)
    {
        _yukleniyor = true;
        int idx = Array.FindIndex(Roller, r => r.Talimat != null && r.Talimat == talimat);
        if (idx < 0 && !string.IsNullOrWhiteSpace(talimat))
        {
            _ozelTalimat = talimat;
            idx = Roller.Length - 1;
        }
        if (idx < 0) idx = 0;
        _cmbRol.SelectedIndex = idx;
        _oncekiRol = idx;
        _yukleniyor = false;
    }

    private string? OzelTalimatSor(string mevcut)
    {
        using var f = new Form
        {
            Text = "Özel sistem talimatı",
            ClientSize = new Size(520, 270),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Tema.Yuzey,
            ForeColor = Tema.Metin,
            Font = Font
        };

        var aciklama = new Label
        {
            Text = "Botun nasıl davranacağını tarif edin (ör. \"Sen bir tarih öğretmenisin…\"):",
            Location = new Point(16, 14),
            AutoSize = true
        };
        var tb = new TextBox
        {
            Multiline = true,
            Location = new Point(16, 44),
            Size = new Size(488, 150),
            BackColor = Tema.Yuzey2,
            ForeColor = Tema.Metin,
            BorderStyle = BorderStyle.FixedSingle,
            Text = mevcut,
            ScrollBars = ScrollBars.Vertical
        };
        var tamam = new YuvarlakButon { Text = "Uygula", Width = 110, Location = new Point(394, 212), DialogResult = DialogResult.OK };
        var iptal = new YuvarlakButon { Text = "İptal", Width = 110, Dolgulu = false, Location = new Point(274, 212), DialogResult = DialogResult.Cancel };
        f.Controls.AddRange(new Control[] { aciklama, tb, tamam, iptal });
        f.AcceptButton = null;
        f.CancelButton = iptal;

        return f.ShowDialog(this) == DialogResult.OK ? tb.Text.Trim() : null;
    }

    // ===================== KAYDET / YÜKLE =====================

    private void SohbetiKaydet()
    {
        if (_servis.Gecmis.Count == 0)
        {
            _sohbet.Ekle("Kaydedilecek bir konuşma yok.", BalonTuru.Sistem);
            return;
        }

        using var dlg = new SaveFileDialog
        {
            Filter = "Sohbet dosyası (*.json)|*.json",
            FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}.json"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            GecmisDeposu.Kaydet(dlg.FileName, new SohbetKaydi
            {
                Model = _servis.Model,
                SistemTalimati = _servis.SistemTalimati,
                Mesajlar = _servis.Gecmis.ToList()
            });
            _sohbet.Ekle($"Sohbet kaydedildi: {Path.GetFileName(dlg.FileName)}", BalonTuru.Sistem);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _sohbet.Ekle("⚠ Dosya kaydedilemedi: " + ex.Message, BalonTuru.Hata);
        }
    }

    private void SohbetiYukle()
    {
        using var dlg = new OpenFileDialog { Filter = "Sohbet dosyası (*.json)|*.json" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var kayit = GecmisDeposu.Yukle(dlg.FileName);
            _servis.GecmisiYukle(kayit);

            _yukleniyor = true;
            _cmbModel.Text = _servis.Model;
            _yukleniyor = false;
            RolSec(_servis.SistemTalimati);

            _sohbet.Temizle();
            foreach (var m in _servis.Gecmis)
                _sohbet.Ekle(m.Icerik, m.Rol == "user" ? BalonTuru.Kullanici : BalonTuru.Bot, m.Zaman);
            _sohbet.Ekle($"Sohbet yüklendi: {Path.GetFileName(dlg.FileName)} ({_servis.Gecmis.Count} mesaj)", BalonTuru.Sistem);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException
                                    or System.Text.Json.JsonException or InvalidDataException)
        {
            _sohbet.Ekle("⚠ Dosya okunamadı: " + ex.Message, BalonTuru.Hata);
        }
    }
}
