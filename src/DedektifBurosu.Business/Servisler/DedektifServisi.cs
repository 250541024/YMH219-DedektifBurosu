using DedektifBurosu.DataAccess;
using DedektifBurosu.DataAccess.Repositories;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.Business.Servisler;

/// <summary>Dedektif kayıtlarının ekleme, listeleme, güncelleme ve silme işlemleri.</summary>
public class DedektifServisi : ServisTabani
{
    public DedektifServisi(Func<DedektifBurosuDbContext> baglamOlustur) : base(baglamOlustur) { }

    public List<Dedektif> HepsiniGetir() => Calistir(db => new DedektifRepository(db).HepsiniGetir());

    public Dedektif Getir(int id) => Calistir(db => Bul(new DedektifRepository(db), id));

    public Dedektif Ekle(string ad, string soyad, int yas, Rutbe rutbe) => Calistir(db =>
    {
        var repo = new DedektifRepository(db);
        var dedektif = new Dedektif(ad, soyad, yas, rutbe);
        repo.Ekle(dedektif);
        repo.Kaydet();
        return dedektif;
    });

    public void Guncelle(int id, string ad, string soyad, int yas, Rutbe rutbe) => Calistir(db =>
    {
        var repo = new DedektifRepository(db);
        var dedektif = Bul(repo, id);
        dedektif.Ad = ad;
        dedektif.Soyad = soyad;
        dedektif.Yas = yas;
        dedektif.Rutbe = rutbe;
        repo.Kaydet();
    });

    /// <summary>Dedektifi siler. Üzerinde vaka varsa GecersizIslemException fırlatılır.</summary>
    public void Sil(int id) => Calistir(db =>
    {
        var repo = new DedektifRepository(db);
        repo.Sil(Bul(repo, id));
        repo.Kaydet();
    });

    private static Dedektif Bul(DedektifRepository repo, int id) =>
        repo.IdIleGetir(id) ?? throw new KayitBulunamadiException("Dedektif", id);
}
