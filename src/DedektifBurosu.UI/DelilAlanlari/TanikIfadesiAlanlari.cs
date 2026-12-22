using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.UI.Modeller;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.DelilAlanlari;

/// <summary>Tanık ifadesine özel alanlar: tanık, şüpheliyle ilişkisi, görüş mesafesi, tutumu ve ifade metni.</summary>
public class TanikIfadesiAlanlari : DelilAlanlariTabani
{
    private readonly TextEdit _tanikAdi;
    private readonly LookUpEdit _iliski;
    private readonly SpinEdit _mesafe;
    private readonly CheckEdit _lehine;
    private readonly MemoEdit _ifade;

    public TanikIfadesiAlanlari()
    {
        _tanikAdi = SatirEkle("Tanık adı", new TextEdit());
        _tanikAdi.Properties.MaxLength = 100;
        _iliski = SatirEkle("Şüpheliyle ilişkisi", new LookUpEdit());
        _iliski.EnumIleDoldur<TanikIliskisi>();
        _iliski.EditValue = TanikIliskisi.Tanimiyor;
        _mesafe = SatirEkle("Görüş mesafesi", SayiKutusu(enFazla: 1000, deger: 10, gorunum: "0 'm'"));
        _mesafe.ToolTip = "Tanığın olayı gördüğü mesafe (metre)";
        _lehine = SatirEkle("Tutumu", new CheckEdit { Text = "Şüphelinin lehine konuşuyor" });
        _lehine.ToolTip = "Şüpheliyi savunan tanığın ifadesi 0 puan alır, şüpheyi artırmaz";
        _ifade = SatirEkle("İfade", new MemoEdit(), yukseklik: 90);
        _ifade.Properties.MaxLength = 2000;
    }

    public override Delil Olustur(string aciklama, DateTime bulunmaTarihi) =>
        new TanikIfadesi(aciklama, bulunmaTarihi, _tanikAdi.Text, _ifade.Text,
            (TanikIliskisi)_iliski.EditValue, (double)_mesafe.Value, _lehine.Checked);

    public override void Yukle(Delil delil)
    {
        var tanik = (TanikIfadesi)delil;
        _tanikAdi.Text = tanik.TanikAdi;
        _iliski.EditValue = tanik.Iliski;
        _mesafe.Value = (decimal)tanik.GorusMesafesiMetre;
        _lehine.Checked = tanik.LehineMi;
        _ifade.Text = tanik.Ifade;
    }

    public override void Uygula(Delil delil)
    {
        var tanik = (TanikIfadesi)delil;
        tanik.TanikAdi = _tanikAdi.Text;
        tanik.Iliski = (TanikIliskisi)_iliski.EditValue;
        tanik.GorusMesafesiMetre = (double)_mesafe.Value;
        tanik.LehineMi = _lehine.Checked;
        tanik.Ifade = _ifade.Text;
    }
}
