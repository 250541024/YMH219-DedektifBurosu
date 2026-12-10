using DedektifBurosu.Entities.Deliller;

namespace DedektifBurosu.UI.Modeller;

/// <summary>
/// Vaka dosyasındaki delil listesinin bir satırı. Dört delil türü de aynı satır sınıfıyla
/// gösterilir; tür adı ve puan delilin kendisinden gelir (çok biçimlilik).
/// </summary>
public class DelilSatiri
{
    public int Id { get; }
    public string Tur { get; }
    public string Aciklama { get; }
    public string Supheli { get; }
    public DateTime BulunmaTarihi { get; }
    public double Puan { get; }
    public string Durum { get; }
    public bool SahteMi { get; }

    public DelilSatiri(Delil delil)
    {
        Id = delil.Id;
        Tur = delil.TurAdi;
        Aciklama = delil.Aciklama;
        Supheli = delil.Supheli?.TamAd ?? "İlişkisiz";
        BulunmaTarihi = delil.BulunmaTarihi;
        Puan = delil.EtkinGuvenilirlik;
        SahteMi = delil.SahteMi;
        Durum = delil.SahteMi ? "Sahte" : "Geçerli";
    }
}
