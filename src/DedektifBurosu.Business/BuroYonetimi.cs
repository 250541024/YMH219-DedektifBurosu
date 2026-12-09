using DedektifBurosu.Business.Hesaplama;
using DedektifBurosu.Business.Servisler;
using DedektifBurosu.DataAccess;
using DedektifBurosu.DataAccess.Baslangic;
using DedektifBurosu.Entities.Enums;

namespace DedektifBurosu.Business;

/// <summary>
/// Büronun ana sınıfı ve arayüzün iş katmanına tek giriş noktası.
/// Veritabanını hazırlar, vaka ve dedektif servislerini bir arada sunar.
/// </summary>
public class BuroYonetimi
{
    private readonly string? _veritabaniYolu;

    public VakaServisi Vakalar { get; }
    public DedektifServisi Dedektifler { get; }

    /// <param name="veritabaniYolu">Boş bırakılırsa varsayılan konum kullanılır.</param>
    public BuroYonetimi(string? veritabaniYolu = null)
    {
        _veritabaniYolu = veritabaniYolu;
        Vakalar = new VakaServisi(BaglamOlustur, new SupheMotoru());
        Dedektifler = new DedektifServisi(BaglamOlustur);
    }

    /// <summary>Tabloları kurar; veritabanı boşsa demo veriyi yükler. Açılışta bir kez çağrılır.</summary>
    public void Baslat()
    {
        using var db = BaglamOlustur();
        VeritabaniBaslatici.Baslat(db);
    }

    /// <summary>Durum çubuğunda gösterilen sayılar.</summary>
    public BuroOzeti OzetGetir()
    {
        using var db = BaglamOlustur();
        return new BuroOzeti(
            AcikVaka: db.Vakalar.Count(v => v.Durum == VakaDurumu.Acik),
            CozulenVaka: db.Vakalar.Count(v => v.Durum == VakaDurumu.Kapali),
            Dedektif: db.Dedektifler.Count());
    }

    private DedektifBurosuDbContext BaglamOlustur() => DedektifBurosuDbContext.Olustur(_veritabaniYolu);
}
