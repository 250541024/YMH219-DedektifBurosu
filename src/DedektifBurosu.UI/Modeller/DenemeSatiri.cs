using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.UI.Modeller;

/// <summary>Bir eğitim vakasını çözen dedektiflerden birinin satırı: kim çözdü, ne zaman, sonuç ne oldu.</summary>
public class DenemeSatiri
{
    public int Id { get; }
    public string Dedektif { get; }
    public string Rutbe { get; }
    public string Ekip { get; }
    public DateTime? KapanisTarihi { get; }
    public string Sonuc { get; }
    public bool? DogruMu { get; }

    public DenemeSatiri(Vaka deneme)
    {
        Id = deneme.Id;
        Dedektif = deneme.Dedektif?.TamAd ?? "Atanmadı";
        Rutbe = deneme.Dedektif?.Rutbe.GorunenAd() ?? "";
        Ekip = deneme.Dedektif?.Ekip?.Ad ?? "Ekipsiz";
        KapanisTarihi = deneme.KapanisTarihi;
        DogruMu = deneme.BulmacaDogruCozulduMu;
        Sonuc = DogruMu switch { true => "Doğru", false => "Yanlış", null => "Çözüyor" };
    }
}
