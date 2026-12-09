namespace DedektifBurosu.Entities.Deliller;

/// <summary>
/// Yazılı belge (sözleşme, mektup, fatura vb.).
/// Orijinal ve imzalı belgeler fotokopi ve imzasız belgelerden daha güvenilirdir.
/// </summary>
public class Belge : Delil
{
    private const double TemelPuan = 30;
    private const double OrijinalPuani = 40;
    private const double ImzaPuani = 30;

    public bool OrijinalMi { get; set; }
    public bool ImzaliMi { get; set; }

    public override string TurAdi => "Belge";

    protected Belge() { }

    public Belge(string aciklama, DateTime bulunmaTarihi, bool orijinalMi, bool imzaliMi)
        : base(aciklama, bulunmaTarihi)
    {
        OrijinalMi = orijinalMi;
        ImzaliMi = imzaliMi;
    }

    /// <summary>Fotokopi ve imzasız: 30, orijinal: +40, imzalı: +30 (en fazla 100).</summary>
    public override double GuvenilirlikHesapla()
    {
        double puan = TemelPuan;
        if (OrijinalMi) puan += OrijinalPuani;
        if (ImzaliMi) puan += ImzaPuani;
        return puan;
    }

    public override string Ozetle() =>
        $"{base.Ozetle()} ({(OrijinalMi ? "orijinal" : "fotokopi")}, {(ImzaliMi ? "imzalı" : "imzasız")})";
}
