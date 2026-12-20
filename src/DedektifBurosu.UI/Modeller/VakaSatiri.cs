using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.UI.Modeller;

/// <summary>
/// Vaka listesinin bir satırı: vakanın tabloda gösterilecek hali. Eğitim vakasında satır,
/// aynı vakanın dedektiflere verilmiş bütün kopyalarını (çözüm denemelerini) tek satırda toplar.
/// </summary>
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
    public int CozenSayisi { get; }
    public int BasariliSayisi { get; }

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

    /// <summary>Eğitim vakası satırı. Id en son verilen denemenin numarasıdır.</summary>
    public VakaSatiri(IReadOnlyList<Vaka> denemeler)
        : this(denemeler.MaxBy(v => v.Id)!)
    {
        Ekip = Dedektif = string.Empty;
        CozenSayisi = denemeler.Count(v => !v.AcikMi);
        BasariliSayisi = denemeler.Count(v => v.BulmacaDogruCozulduMu == true);
        AcikMi = denemeler.Any(v => v.AcikMi);
        Durum = AcikMi ? "Çözülüyor" : "Tamamlandı";
    }
}
