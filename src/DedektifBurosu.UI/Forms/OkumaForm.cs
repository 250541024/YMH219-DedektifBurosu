using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Uzun metinleri okumak için sade pencere: vakanın olay anlatımı ve eğitim vakasının
/// çözümü bu pencerede gösterilir. Vakadaki ifadeler ve sorgular üstteki ikinci bölümdedir.
/// </summary>
public partial class OkumaForm : XtraForm
{
    private readonly List<Bolum> _bolumler;

    public OkumaForm(string pencereBasligi, string baslik, List<Bolum> bolumler, Color? baslikRengi = null)
    {
        InitializeComponent();
        pnlMetin.BackColor = Tema.OkumaZemini;
        txtMetin.MetinRenkleri(Tema.OkumaZemini);
        this.ProgramIkonu();
        lblBaslik.BasligiSigdir();
        Text = pencereBasligi;
        lblBaslik.Text = baslik;
        if (baslikRengi is Color renk)
            lblBaslik.Appearance.ForeColor = renk;
        _bolumler = bolumler;
        txtMetin.BolumleriYaz(bolumler);
        ActiveControl = btnKapat;
    }

    /// <summary>Pencerenin üstünde iki bölüm açar: asıl metin ve "İfadeler ve Sorgular".</summary>
    public void IfadeleriEkle(string ilkBolumAdi, List<Bolum> ifadeler)
    {
        if (ifadeler.Count == 0)
            return;
        chkMetin.Text = ilkBolumAdi;
        chkMetin.SuzgecButonu();
        chkIfadeler.SuzgecButonu();
        chkIfadeler.CheckedChanged += (_, _) =>
        {
            txtMetin.BolumleriYaz(chkIfadeler.Checked ? ifadeler : _bolumler);
            btnKapat.Focus(); // seçilen bölümün etrafında odak çerçevesi kalmasın
        };
        pnlBolum.Visible = true;
    }
}
