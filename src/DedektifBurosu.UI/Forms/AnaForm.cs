using DedektifBurosu.Business;
using DevExpress.XtraBars.Ribbon;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Büronun ana paneli. Açık vakalar ve dedektifler bu formda listelenecek.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private readonly BuroYonetimi _buro;

    public AnaForm(BuroYonetimi buro)
    {
        InitializeComponent();
        _buro = buro;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        OzetiYenile();
    }

    /// <summary>Durum çubuğundaki sayıları veritabanından yeniden okur.</summary>
    private void OzetiYenile()
    {
        BuroOzeti ozet = _buro.OzetGetir();
        barStaticDurum.Caption =
            $"Açık vaka: {ozet.AcikVaka}   |   Çözülen vaka: {ozet.CozulenVaka}   |   Dedektif: {ozet.Dedektif}";
    }
}
