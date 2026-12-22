using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;

namespace DedektifBurosu.Entities.Deliller;

/// <summary>
/// Bir tanığın verdiği ifade. Güvenilirliği tanığın şüpheliyle ilişkisine
/// ve olayı ne kadar uzaktan gördüğüne bağlıdır.
/// </summary>
public class TanikIfadesi : Delil
{
    private const double TemelPuan = 20;

    private string _tanikAdi = string.Empty;
    private string _ifade = string.Empty;
    private double _gorusMesafesiMetre;

    public string TanikAdi
    {
        get => _tanikAdi;
        set => _tanikAdi = Dogrula.BosOlamaz(value, "Tanık adı", 100);
    }

    /// <summary>Tanığın kendi sözleriyle ifadesi. Yapay zeka asistanı bu metni inceler.</summary>
    public string Ifade
    {
        get => _ifade;
        set => _ifade = Dogrula.BosOlamaz(value, "İfade", 2000);
    }

    public TanikIliskisi Iliski { get; set; }

    /// <summary>Tanığın olayı gördüğü mesafe (metre, 0–1000).</summary>
    public double GorusMesafesiMetre
    {
        get => _gorusMesafesiMetre;
        set => _gorusMesafesiMetre = Dogrula.Aralikta(value, 0, 1000, "Görüş mesafesi");
    }

    /// <summary>Tanık şüpheliyi savunuyor mu (ör. "yanımdaydı")? Doğru söyleyip söylemediğini değil, ne anlattığını belirtir.</summary>
    public bool LehineMi { get; set; }

    public override string TurAdi => "Tanık İfadesi";

    protected TanikIfadesi() { }

    public TanikIfadesi(string aciklama, DateTime bulunmaTarihi, string tanikAdi, string ifade,
                        TanikIliskisi iliski, double gorusMesafesiMetre, bool lehineMi = false)
        : base(aciklama, bulunmaTarihi)
    {
        TanikAdi = tanikAdi;
        Ifade = ifade;
        Iliski = iliski;
        GorusMesafesiMetre = gorusMesafesiMetre;
        LehineMi = lehineMi;
    }

    /// <summary>
    /// 20 × ilişki çarpanı × mesafe çarpanı; lehte konuşan tanık şüpheyi artırmaz, 0 puan alır.
    /// Beyan somut delilden hafiftir: tek tanık bulanık kameranın bile altında kalır, aleyhte konuşan
    /// tanık sayısı arttıkça puanları toplanır.
    /// Şüpheliyi tanımayan, yakından gören tanık en güvenilirdir;
    /// şüphelinin rakibi olan tanığın sözü en az ağırlığı taşır.
    /// </summary>
    public override double GuvenilirlikHesapla() =>
        LehineMi ? 0 : TemelPuan * IliskiCarpani() * MesafeCarpani();

    private double IliskiCarpani() => Iliski switch
    {
        TanikIliskisi.Tanimiyor => 1.0,
        TanikIliskisi.Arkadas => 0.7,
        TanikIliskisi.Akraba => 0.5,
        TanikIliskisi.Rakip => 0.3,
        _ => 0.5
    };

    private double MesafeCarpani() => GorusMesafesiMetre switch
    {
        <= 10 => 1.0,
        <= 30 => 0.8,
        <= 100 => 0.5,
        _ => 0.3
    };

    public override string Ozetle() =>
        $"{base.Ozetle()} (tanık: {TanikAdi}, ilişki: {Iliski.GorunenAd()}, {GorusMesafesiMetre:0} m{(LehineMi ? ", şüphelinin lehine" : "")})";
}
