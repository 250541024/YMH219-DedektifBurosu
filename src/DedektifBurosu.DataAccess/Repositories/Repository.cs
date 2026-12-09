using DedektifBurosu.Entities.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.DataAccess.Repositories;

/// <summary>
/// IRepository&lt;T&gt; arayüzünün EF Core ile yazılmış genel uygulaması.
/// Dedektif, şüpheli ve delil için doğrudan; vaka için VakaRepository üzerinden kullanılır.
/// </summary>
public class Repository<T> : IRepository<T> where T : class, IVarlik
{
    protected readonly DedektifBurosuDbContext Context;
    protected readonly DbSet<T> Set;

    public Repository(DedektifBurosuDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public virtual T? IdIleGetir(int id) => Set.FirstOrDefault(x => x.Id == id);

    public virtual List<T> HepsiniGetir() => Set.ToList();

    public virtual void Ekle(T varlik) => Set.Add(varlik);

    public virtual void Guncelle(T varlik) => Set.Update(varlik);

    public virtual void Sil(T varlik) => Set.Remove(varlik);

    public int Kaydet() => Context.SaveChanges();
}
