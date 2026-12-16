using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.UI.Modeller;

/// <summary>Vaka dosyasındaki şüpheli listesinin bir satırı.</summary>
public class SupheliSatiri
{
    public int Id { get; }
    public string TamAd { get; }
    public int Yas { get; }
    public string Motivasyon { get; }
    public string Alibi { get; }
    public int DelilSayisi { get; }
    public double SupheYuzdesi { get; }

    /// <summary>Yüzdenin yanındaki çubuğun uzunluğu; aynı değer ayrı sütunda çizilir.</summary>
    public double SupheCubugu => SupheYuzdesi;

    public SupheliSatiri(Supheli supheli)
    {
        Id = supheli.Id;
        TamAd = supheli.TamAd;
        Yas = supheli.Yas;
        Motivasyon = supheli.Motivasyon;
        Alibi = supheli.AlibiVarMi ? "Var" : "Yok";
        DelilSayisi = supheli.Deliller.Count;
        SupheYuzdesi = supheli.SupheYuzdesi;
    }
}
