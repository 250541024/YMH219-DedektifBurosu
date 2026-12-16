using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.UI.Modeller;

/// <summary>Vaka listesinin bir satırı: vakanın tabloda gösterilecek hali.</summary>
public class VakaSatiri
{
    public int Id { get; }
    public string Baslik { get; }
    public string Tur { get; }
    public DateTime AcilisTarihi { get; }
    public string Ekip { get; }
    public string Dedektif { get; }
    public int SupheliSayisi { get; }
    public int DelilSayisi { get; }
    public string Durum { get; }
    public bool AcikMi { get; }

    public VakaSatiri(Vaka vaka)
    {
        Id = vaka.Id;
        Baslik = vaka.Baslik;
        Tur = vaka.Tur.GorunenAd();
        AcilisTarihi = vaka.AcilisTarihi;
        Ekip = vaka.Ekip?.Ad ?? "Atanmadı";
        Dedektif = vaka.Dedektif?.TamAd ?? "Atanmadı";
        SupheliSayisi = vaka.Supheliler.Count;
        DelilSayisi = vaka.Deliller.Count;
        Durum = vaka.Durum.GorunenAd();
        AcikMi = vaka.AcikMi;
    }
}
