using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.UI.Modeller;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.DelilAlanlari;

/// <summary>Kamera kaydına özel alanlar: kameranın yeri ve görüntü kalitesi.</summary>
public class KameraKaydiAlanlari : DelilAlanlariTabani
{
    private readonly TextEdit _konum;
    private readonly LookUpEdit _kalite;

    public KameraKaydiAlanlari()
    {
        _konum = SatirEkle("Kamera konumu", new TextEdit());
        _konum.Properties.MaxLength = 100;
        _kalite = SatirEkle("Görüntü kalitesi", new LookUpEdit());
        _kalite.EnumIleDoldur<GoruntuKalitesi>();
        _kalite.EditValue = GoruntuKalitesi.Orta;
    }

    public override Delil Olustur(string aciklama, DateTime bulunmaTarihi) =>
        new KameraKaydi(aciklama, bulunmaTarihi, (GoruntuKalitesi)_kalite.EditValue, _konum.Text);

    public override void Yukle(Delil delil)
    {
        var kamera = (KameraKaydi)delil;
        _konum.Text = kamera.KameraKonumu;
        _kalite.EditValue = kamera.Kalite;
    }

    public override void Uygula(Delil delil)
    {
        var kamera = (KameraKaydi)delil;
        kamera.KameraKonumu = _konum.Text;
        kamera.Kalite = (GoruntuKalitesi)_kalite.EditValue;
    }
}
