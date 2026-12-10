using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;

namespace DedektifBurosu.Entities.Deliller;

/// <summary>
/// Güvenlik kamerası kaydı. Güvenilirliği görüntü kalitesine bağlıdır.
/// </summary>
public class KameraKaydi : Delil
{
    private string _kameraKonumu = string.Empty;

    public GoruntuKalitesi Kalite { get; set; }

    /// <summary>Kameranın bulunduğu yer (ör. "Müze arka kapısı").</summary>
    public string KameraKonumu
    {
        get => _kameraKonumu;
        set => _kameraKonumu = Dogrula.BosOlamaz(value, "Kamera konumu", 100);
    }

    public override string TurAdi => "Kamera Kaydı";

    protected KameraKaydi() { }

    public KameraKaydi(string aciklama, DateTime bulunmaTarihi, GoruntuKalitesi kalite, string kameraKonumu)
        : base(aciklama, bulunmaTarihi)
    {
        Kalite = kalite;
        KameraKonumu = kameraKonumu;
    }

    /// <summary>Düşük kalite: 35, orta: 65, yüksek: 95.</summary>
    public override double GuvenilirlikHesapla() => Kalite switch
    {
        GoruntuKalitesi.Yuksek => 95,
        GoruntuKalitesi.Orta => 65,
        _ => 35
    };

    public override string Ozetle() => $"{base.Ozetle()} ({KameraKonumu}, {Kalite.GorunenAd()} kalite)";
}
