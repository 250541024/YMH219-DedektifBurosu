namespace DedektifBurosu.Entities.Interfaces;

/// <summary>
/// Veritabanında saklanan her varlığın ortak sözleşmesi.
/// Generic Repository&lt;T&gt; sınıfı bu arayüzü kısıt olarak kullanır.
/// </summary>
public interface IVarlik
{
    int Id { get; }
}
