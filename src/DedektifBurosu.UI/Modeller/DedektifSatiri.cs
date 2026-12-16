using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.UI.Modeller;

/// <summary>Dedektif listesinin bir satırı.</summary>
public class DedektifSatiri
{
    public int Id { get; }
    public string TamAd { get; }
    public string Rutbe { get; }
    public string Ekip { get; }
    public int AcikVaka { get; }
    public int KapattigiVaka { get; }

    // Eğitim takibi: dedektife verilen eğitim vakaları ve kapattıklarının sonucu.
    public int EgitimVaka { get; }
    public int DogruCozdugu { get; }
    public int YanlisCozdugu { get; }

    public DedektifSatiri(Dedektif dedektif)
    {
        Id = dedektif.Id;
        TamAd = dedektif.TamAd;
        Rutbe = dedektif.Rutbe.GorunenAd();
        Ekip = dedektif.Ekip?.Ad ?? "Ekipsiz";
        AcikVaka = dedektif.Vakalar.Count(v => v.AcikMi && !v.BulmacaMi); // eğitim vakaları sayılmaz
        KapattigiVaka = dedektif.KapattigiVakaSayisi;

        var egitim = dedektif.Vakalar.Where(v => v.BulmacaMi).ToList();
        EgitimVaka = egitim.Count;
        DogruCozdugu = egitim.Count(v => v.BulmacaDogruCozulduMu == true);
        YanlisCozdugu = egitim.Count(v => v.BulmacaDogruCozulduMu == false);
    }
}
