using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Business.Hesaplama;

/// <summary>Bir vakadaki şüphelilerin şüphe yüzdesini hesaplayan motorun sözleşmesi.</summary>
public interface ISupheMotoru
{
    /// <summary>
    /// Yüzdeleri hesaplar, şüphelilerin üzerine yazar ve şüpheli → yüzde tablosu olarak döndürür.
    /// </summary>
    Dictionary<Supheli, double> Hesapla(Vaka vaka);
}
