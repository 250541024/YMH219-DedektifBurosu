using DedektifBurosu.Entities.Exceptions;

namespace DedektifBurosu.Entities.Deliller;

/// <summary>
/// Olay yerinde bulunan parmak izi. Güvenilirliği izin netliğine bağlıdır.
/// </summary>
public class Parmakizi : Delil
{
    private double _netlikYuzdesi;

    /// <summary>İzin ne kadar net okunabildiği (%0–100).</summary>
    public double NetlikYuzdesi
    {
        get => _netlikYuzdesi;
        set => _netlikYuzdesi = Dogrula.Aralikta(value, 0, 100, "Netlik yüzdesi");
    }

    public override string TurAdi => "Parmak İzi";

    protected Parmakizi() { }

    public Parmakizi(string aciklama, DateTime bulunmaTarihi, double netlikYuzdesi)
        : base(aciklama, bulunmaTarihi)
    {
        NetlikYuzdesi = netlikYuzdesi;
    }

    /// <summary>Parmak izi en güçlü delildir: puan doğrudan netlik yüzdesidir.</summary>
    public override double GuvenilirlikHesapla() => NetlikYuzdesi;

    public override string Ozetle() => $"{base.Ozetle()} (netlik %{NetlikYuzdesi:0})";
}
