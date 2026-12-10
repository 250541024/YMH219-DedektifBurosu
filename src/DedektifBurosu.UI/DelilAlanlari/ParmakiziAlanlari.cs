using DedektifBurosu.Entities.Deliller;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.DelilAlanlari;

/// <summary>Parmak izine özel alan: netlik yüzdesi.</summary>
public class ParmakiziAlanlari : DelilAlanlariTabani
{
    private readonly SpinEdit _netlik;

    public ParmakiziAlanlari()
    {
        _netlik = SatirEkle("Netlik yüzdesi", SayiKutusu(enFazla: 100, deger: 50, gorunum: "'%'0"));
    }

    public override Delil Olustur(string aciklama, DateTime bulunmaTarihi) =>
        new Parmakizi(aciklama, bulunmaTarihi, (double)_netlik.Value);

    public override void Yukle(Delil delil) => _netlik.Value = (decimal)((Parmakizi)delil).NetlikYuzdesi;

    public override void Uygula(Delil delil) => ((Parmakizi)delil).NetlikYuzdesi = (double)_netlik.Value;
}
