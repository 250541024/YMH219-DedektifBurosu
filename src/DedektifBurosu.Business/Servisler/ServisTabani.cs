using DedektifBurosu.DataAccess;

namespace DedektifBurosu.Business.Servisler;

/// <summary>
/// Servislerin ortak temel sınıfı. Her işlem kendi kısa ömürlü DbContext'iyle çalışır:
/// işlem yarıda hata verirse bağlam atılır ve veritabanına eksik kayıt yazılmaz.
/// </summary>
public abstract class ServisTabani
{
    private readonly Func<DedektifBurosuDbContext> _baglamOlustur;

    protected ServisTabani(Func<DedektifBurosuDbContext> baglamOlustur)
    {
        _baglamOlustur = baglamOlustur;
    }

    protected TSonuc Calistir<TSonuc>(Func<DedektifBurosuDbContext, TSonuc> islem)
    {
        using var db = _baglamOlustur();
        return islem(db);
    }

    protected void Calistir(Action<DedektifBurosuDbContext> islem)
    {
        using var db = _baglamOlustur();
        islem(db);
    }
}
