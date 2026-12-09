using DedektifBurosu.Entities.Interfaces;

namespace DedektifBurosu.DataAccess.Repositories;

/// <summary>
/// Her varlık türü için ortak CRUD sözleşmesi (generic arayüz).
/// T yalnızca IVarlik uygulayan bir sınıf olabilir.
/// </summary>
public interface IRepository<T> where T : class, IVarlik
{
    T? IdIleGetir(int id);
    List<T> HepsiniGetir();
    void Ekle(T varlik);
    void Guncelle(T varlik);
    void Sil(T varlik);

    /// <summary>Bekleyen değişiklikleri veritabanına yazar.</summary>
    int Kaydet();
}
