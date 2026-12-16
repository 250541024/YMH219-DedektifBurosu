using DedektifBurosu.DataAccess;
using DedektifBurosu.DataAccess.Repositories;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.Business.Servisler;

/// <summary>Ekiplerin ekleme, listeleme, güncelleme ve silme işlemleri. Kadro kuralları Ekip sınıfındadır.</summary>
public class EkipServisi : ServisTabani
{
    public EkipServisi(Func<DedektifBurosuDbContext> baglamOlustur) : base(baglamOlustur) { }

    public List<Ekip> HepsiniGetir() => Calistir(db => new EkipRepository(db).HepsiniGetir());

    public Ekip Getir(int id) => Calistir(db => Bul(new EkipRepository(db), id));

    public Ekip Ekle(string ad, List<int> uyeIdleri) => Calistir(db =>
    {
        var repo = new EkipRepository(db);
        var ekip = new Ekip(ad);
        ekip.KadroyuBelirle(UyeleriBul(db, uyeIdleri));
        repo.Ekle(ekip);
        repo.Kaydet();
        return ekip;
    });

    /// <summary>Ekibin adını ve kadrosunu değiştirir; kıdemli değişirse açık vakalar yenisine geçer.</summary>
    public void Guncelle(int id, string ad, List<int> uyeIdleri) => Calistir(db =>
    {
        var repo = new EkipRepository(db);
        var ekip = Bul(repo, id);
        ekip.Ad = ad;
        ekip.KadroyuBelirle(UyeleriBul(db, uyeIdleri));
        repo.Kaydet();
    });

    /// <summary>Ekibi siler. Vakası varsa GecersizIslemException fırlatılır.</summary>
    public void Sil(int id) => Calistir(db =>
    {
        var repo = new EkipRepository(db);
        repo.Sil(Bul(repo, id));
        repo.Kaydet();
    });

    private static List<Dedektif> UyeleriBul(DedektifBurosuDbContext db, List<int> idler)
    {
        var dedektifler = new DedektifRepository(db);
        return idler.ConvertAll(id => dedektifler.IdIleGetir(id) ?? throw new KayitBulunamadiException("Dedektif", id));
    }

    private static Ekip Bul(EkipRepository repo, int id) =>
        repo.IdIleGetir(id) ?? throw new KayitBulunamadiException("Ekip", id);
}
