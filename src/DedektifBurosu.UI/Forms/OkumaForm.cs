using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Uzun metinleri okumak için sade pencere: bulmacanın olay anlatımı, bir delilin
/// tamamı (tanık ifadesi dahil) ve bulmacanın çözümü bu pencerede gösterilir.
/// </summary>
public partial class OkumaForm : XtraForm
{
    public OkumaForm(string pencereBasligi, string baslik, string metin, Color? baslikRengi = null)
    {
        InitializeComponent();
        Text = pencereBasligi;
        lblBaslik.Text = baslik;
        if (baslikRengi is Color renk)
            lblBaslik.Appearance.ForeColor = renk;
        memoMetin.Text = metin.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);
        ActiveControl = btnKapat; // Metin seçili (mavi) görünmesin.
    }
}
