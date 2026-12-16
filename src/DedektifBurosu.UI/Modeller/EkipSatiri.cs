using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.UI.Modeller;

/// <summary>Ekip listesinin bir satırı.</summary>
public class EkipSatiri
{
    public int Id { get; }
    public string Ad { get; }
    public string Kidemli { get; }
    public string Dedektifler { get; }
    public string Stajyer { get; }
    public string Kadro { get; }
    public int AcikVaka { get; }
    public int CozduguVaka { get; }

    public EkipSatiri(Ekip ekip)
    {
        Id = ekip.Id;
        Ad = ekip.Ad;
        Kidemli = Adlar(ekip, Rutbe.KidemliDedektif);
        Dedektifler = Adlar(ekip, Rutbe.Dedektif);
        Stajyer = Adlar(ekip, Rutbe.Stajyer);
        Kadro = ekip.KadroDurumu;
        AcikVaka = ekip.Vakalar.Count(v => v.AcikMi);
        CozduguVaka = ekip.Vakalar.Count(v => !v.AcikMi);
    }

    private static string Adlar(Ekip ekip, Rutbe rutbe) =>
        string.Join(", ", ekip.Uyeler.Where(d => d.Rutbe == rutbe).Select(d => d.TamAd));
}
