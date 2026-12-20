using DedektifBurosu.Business.Baslangic;
using DedektifBurosu.Business.Hesaplama;
using DedektifBurosu.Business.Servisler;
using DedektifBurosu.Business.YapayZeka;
using DedektifBurosu.DataAccess;
using DedektifBurosu.DataAccess.Baslangic;
using DedektifBurosu.Entities.Enums;

namespace DedektifBurosu.Business;

/// <summary>
/// Büronun ana sınıfı ve arayüzün iş katmanına tek giriş noktası.
/// Veritabanını hazırlar, vaka, dedektif ve ekip servislerini bir arada sunar.
/// </summary>
public class BuroYonetimi
{
    private readonly string? _veritabaniYolu;
    private readonly IYapayZekaServisi _yapayZeka;

    public VakaServisi Vakalar { get; }
    public DedektifServisi Dedektifler { get; }
    public EkipServisi Ekipler { get; }

    /// <param name="veritabaniYolu">Boş bırakılırsa varsayılan konum kullanılır.</param>
    /// <param name="yapayZeka">Boş bırakılırsa Gemini kullanılır.</param>
    public BuroYonetimi(string? veritabaniYolu = null, IYapayZekaServisi? yapayZeka = null)
    {
        _veritabaniYolu = veritabaniYolu;
        _yapayZeka = yapayZeka ?? new GeminiServisi();
        Vakalar = new VakaServisi(BaglamOlustur, new SupheMotoru());
        Dedektifler = new DedektifServisi(BaglamOlustur);
        Ekipler = new EkipServisi(BaglamOlustur);
    }

    /// <summary>Tabloları kurar; veritabanı boşsa demo veriyi ve eğitim geçmişini yükler. Açılışta bir kez çağrılır.</summary>
    public void Baslat()
    {
        bool demoYuklendi;
        using (var db = BaglamOlustur())
            demoYuklendi = VeritabaniBaslatici.Baslat(db);

        // Demo büroda dedektiflerin geçmişte çözdüğü eğitim vakaları da bulunur.
        if (demoYuklendi)
            EgitimGecmisi.Yukle(this, Path.Combine(AppContext.BaseDirectory, "VakaDosyalari", "egitim"));
    }

    /// <summary>Durum çubuğunda gösterilen sayılar.</summary>
    public BuroOzeti OzetGetir()
    {
        using var db = BaglamOlustur();
        return new BuroOzeti(
            AcikVaka: db.Vakalar.Count(v => v.Durum == VakaDurumu.Acik && v.Bulmaca == null),
            CozulenVaka: db.Vakalar.Count(v => v.Durum == VakaDurumu.Kapali && v.Bulmaca == null),
            EgitimVaka: db.Vakalar.Count(v => v.Bulmaca != null),
            Dedektif: db.Dedektifler.Count(),
            Ekip: db.Ekipler.Count());
    }

    /// <summary>Vakanın güncel bilgileriyle yeni bir asistan sohbeti başlatır.</summary>
    public VakaAsistani AsistanOlustur(int vakaId) => new(_yapayZeka, Vakalar.Getir(vakaId));

    private DedektifBurosuDbContext BaglamOlustur() => DedektifBurosuDbContext.Olustur(_veritabaniYolu);
}
