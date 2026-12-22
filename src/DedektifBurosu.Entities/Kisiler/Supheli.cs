using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Entities.Kisiler;

/// <summary>
/// Bir vakaya bağlı şüpheli. Kendisiyle ilişkili delillerden ham bir şüphe skoru üretir.
/// </summary>
public class Supheli : Kisi
{
    private string _motivasyon = string.Empty;
    private string? _ifade;
    private string? _sorguTutanagi;
    private double _supheYuzdesi;
    private readonly List<Delil> _deliller = new();

    public int VakaId { get; private set; }
    public Vaka? Vaka { get; private set; }

    /// <summary>Şüphelinin suçu işlemek için olası nedeni.</summary>
    public string Motivasyon
    {
        get => _motivasyon;
        set => _motivasyon = Dogrula.BosOlamaz(value, "Motivasyon", 250);
    }

    /// <summary>
    /// Şüphelinin soruşturmada alınmış ifadesi (kendi anlatımı). Dosyadan yüklenir ya da
    /// şüpheli formunda yazılır; boş olabilir.
    /// </summary>
    public string? Ifade
    {
        get => _ifade;
        set => _ifade = string.IsNullOrWhiteSpace(value) ? null : Dogrula.BosOlamaz(value, "Şüpheli ifadesi", 2000);
    }

    /// <summary>
    /// Dedektifin soruları ve şüphelinin yanıtları. İfade gibi bir beyandır: delil sayılmaz,
    /// şüphe yüzdesini etkilemez. Boş olabilir.
    /// </summary>
    public string? SorguTutanagi
    {
        get => _sorguTutanagi;
        set => _sorguTutanagi = string.IsNullOrWhiteSpace(value) ? null : Dogrula.BosOlamaz(value, "Sorgu tutanağı", 4000);
    }

    /// <summary>Şüphelinin doğrulanmış bir alibisi varsa skoru yarıya iner.</summary>
    public bool AlibiVarMi { get; set; }

    /// <summary>Bu şüpheliyle ilişkilendirilmiş deliller (dışarıdan yalnızca okunabilir).</summary>
    public IReadOnlyCollection<Delil> Deliller => _deliller;

    /// <summary>
    /// Tüm şüpheliler içindeki şüphe payı (%). Veritabanında saklanmaz,
    /// her hesaplamada yeniden bulunur. Her zaman 0–100 arasında kalır (kapsülleme).
    /// </summary>
    public double SupheYuzdesi => _supheYuzdesi;

    public override string Rol => "Şüpheli";

    protected Supheli() { }

    public Supheli(string ad, string soyad, int yas, string motivasyon, bool alibiVarMi)
        : base(ad, soyad, yas)
    {
        Motivasyon = motivasyon;
        AlibiVarMi = alibiVarMi;
    }

    /// <summary>
    /// Ham şüphe skoru: bağlı delillerin güvenilirlik toplamı.
    /// Alibisi varsa skor yarıya iner. Sahte deliller 0 puan getirir.
    /// </summary>
    public double HamSkorHesapla()
    {
        double toplam = _deliller.Sum(d => d.EtkinGuvenilirlik);
        return AlibiVarMi ? toplam / 2 : toplam;
    }

    /// <summary>Şüphe yüzdesini ayarlar; 0–100 dışındaki değerler reddedilir.</summary>
    public void SupheYuzdesiniAyarla(double yuzde)
    {
        _supheYuzdesi = Dogrula.Aralikta(yuzde, 0, 100, "Şüphe yüzdesi");
    }

    internal void VakayaBagla(Vaka vaka)
    {
        Vaka = vaka;
        VakaId = vaka.Id;
    }

    internal void DelilBagla(Delil delil)
    {
        if (!_deliller.Contains(delil))
            _deliller.Add(delil);
    }

    internal void DelilCoz(Delil delil) => _deliller.Remove(delil);
}
