using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Business.Hesaplama;

/// <summary>
/// Basit puanlama modeli: şüphelinin yüzdesi, kendi ham skorunun vakadaki tüm
/// şüphelilerin toplam skoruna oranıdır. Gerçek bir adli model değildir.
/// Motor delillerin türünü bilmez; her delil kendi puanını hesaplar (çok biçimlilik).
/// </summary>
public class SupheMotoru : ISupheMotoru
{
    public Dictionary<Supheli, double> Hesapla(Vaka vaka)
    {
        ArgumentNullException.ThrowIfNull(vaka);

        Dictionary<Supheli, double> skorlar = vaka.Supheliler.ToDictionary(s => s, s => s.HamSkorHesapla());
        double toplam = skorlar.Values.Sum();

        var yuzdeler = new Dictionary<Supheli, double>();
        foreach (var (supheli, skor) in skorlar)
        {
            // Hiç geçerli delil yoksa toplam 0'dır; kimse şüpheli gösterilmez.
            // Min: kayan nokta yuvarlaması yüzdeyi 100'ün kıl payı üstüne çıkarmasın.
            double yuzde = toplam > 0 ? Math.Min(100, skor / toplam * 100) : 0;
            supheli.SupheYuzdesiniAyarla(yuzde);
            yuzdeler[supheli] = yuzde;
        }

        return yuzdeler;
    }
}
