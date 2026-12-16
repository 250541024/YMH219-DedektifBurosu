using System.ComponentModel;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.Utils;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Kontroller;

/// <summary>
/// Vaka Asistanı ve sorgu odasının ortak sohbet alanı: dedektifin soruları sağda, yanıtlar
/// solda balon olarak sıralanır. Boşken ortada ne yapılacağını anlatan yazı durur.
/// </summary>
[DesignerCategory("Code")]
public class SohbetGorunumu : XtraScrollableControl
{
    private readonly LabelControl _karsilama = new() { AutoSizeMode = LabelAutoSizeMode.Vertical };
    private readonly List<Balon> _balonlar = new();
    private Balon? _bekleyen;

    public SohbetGorunumu()
    {
        Appearance.BackColor = Color.White;
        Appearance.Options.UseBackColor = true;
        _karsilama.Appearance.ForeColor = Tema.IkincilYazi;
        _karsilama.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        _karsilama.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        Controls.Add(_karsilama);
    }

    /// <summary>Sohbet başlamadan önce ortada görünen yazı.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Karsilama
    {
        get => _karsilama.Text;
        set { _karsilama.Text = value; Yerlestir(); }
    }

    /// <summary>Soruyu hemen gösterir; altına yanıt gelene kadar "bekleniyor" balonu koyar.</summary>
    public void SoruGonder(string soru, string yanitlayan, string bekleyis)
    {
        Ekle(new Balon("Dedektif", soru, soru: true));
        _bekleyen = Ekle(new Balon(yanitlayan, bekleyis, soru: false));
        Yerlestir();
        ScrollControlIntoView(_bekleyen);
    }

    /// <summary>Bekleme balonunun yerine yanıtı koyar; uzun yanıt baştan okunabilsin diye soruya kaydırır.</summary>
    public void YanitGeldi(string yanit)
    {
        string yanitlayan = _bekleyen!.Konusan;
        Kaldir(_bekleyen);
        Ekle(new Balon(yanitlayan, yanit, soru: false));
        Yerlestir();
        AutoScrollPosition = new Point(0, _balonlar[^2].Top - AutoScrollPosition.Y - Aralik);
    }

    /// <summary>Yanıt alınamadıysa soruyu ve bekleme balonunu geri alır.</summary>
    public void Vazgec()
    {
        Kaldir(_balonlar[^1]);
        Kaldir(_balonlar[^1]);
        Yerlestir();
    }

    private int Aralik => LogicalToDeviceUnits(14);

    private Balon Ekle(Balon balon)
    {
        _balonlar.Add(balon);
        Controls.Add(balon);
        return balon;
    }

    private void Kaldir(Balon balon)
    {
        _balonlar.Remove(balon);
        Controls.Remove(balon);
        balon.Dispose();
        _bekleyen = null;
    }

    protected override void OnClientSizeChanged(EventArgs e)
    {
        base.OnClientSizeChanged(e);
        if (_balonlar is not null) // Temel sınıfın kurucusu çalışırken alanlar henüz hazır değildir.
            Yerlestir();
    }

    private void Yerlestir()
    {
        _karsilama.Visible = _balonlar.Count == 0;
        // Geniş pencerede sohbet ortada toplanır, balonlar iki uca dağılmaz.
        int kenar = Math.Max(LogicalToDeviceUnits(22), (ClientSize.Width - LogicalToDeviceUnits(900)) / 2);
        int genislik = ClientSize.Width - 2 * kenar;
        if (genislik < kenar)
            return;

        _karsilama.Width = Math.Min(genislik, LogicalToDeviceUnits(460));
        _karsilama.Location = new Point((ClientSize.Width - _karsilama.Width) / 2, (ClientSize.Height - _karsilama.Height) / 2);

        SuspendLayout();
        int y = AutoScrollPosition.Y + Aralik;
        foreach (var balon in _balonlar)
        {
            balon.Sigdir(Math.Min(genislik * 85 / 100, LogicalToDeviceUnits(680)));
            balon.Location = new Point(balon.SoruMu ? ClientSize.Width - kenar - balon.Width : kenar, y);
            y += balon.Height + Aralik;
        }
        AutoScrollMargin = new Size(0, Aralik);
        ResumeLayout(true);
    }
}
