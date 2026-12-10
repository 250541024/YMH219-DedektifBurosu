using DedektifBurosu.Entities.Deliller;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.DelilAlanlari;

/// <summary>Belgeye özel alanlar: orijinal mi, imzalı mı.</summary>
public class BelgeAlanlari : DelilAlanlariTabani
{
    private readonly CheckEdit _orijinal;
    private readonly CheckEdit _imzali;

    public BelgeAlanlari()
    {
        _orijinal = SatirEkle("Orijinallik", new CheckEdit { Text = "Belge orijinal (fotokopi değil)" });
        _imzali = SatirEkle("İmza", new CheckEdit { Text = "Belge imzalı" });
    }

    public override Delil Olustur(string aciklama, DateTime bulunmaTarihi) =>
        new Belge(aciklama, bulunmaTarihi, _orijinal.Checked, _imzali.Checked);

    public override void Yukle(Delil delil)
    {
        var belge = (Belge)delil;
        _orijinal.Checked = belge.OrijinalMi;
        _imzali.Checked = belge.ImzaliMi;
    }

    public override void Uygula(Delil delil)
    {
        var belge = (Belge)delil;
        belge.OrijinalMi = _orijinal.Checked;
        belge.ImzaliMi = _imzali.Checked;
    }
}
