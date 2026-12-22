using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Uzun metinleri okumak için sade pencere: vakanın olay anlatımı ve eğitim vakasının
/// çözümü bu pencerede gösterilir.
/// </summary>
public partial class OkumaForm : XtraForm
{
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
        txtMetin.BolumleriYaz(bolumler);
        ActiveControl = btnKapat;
    }
}
