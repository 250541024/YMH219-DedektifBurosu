using DedektifBurosu.Business.Servisler;
using DedektifBurosu.Entities.Enums;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace DedektifBurosu.UI.Modeller;

/// <summary>Açılır listedeki bir seçenek: saklanan değer ve ekranda görünen adı (generic).</summary>
public record Secenek<T>(T Deger, string Ad);

public static class SecenekUzantilari
{
    /// <summary>Açılır listeyi verilen seçeneklerle doldurur.</summary>
    public static void Doldur<T>(this LookUpEdit kutu, List<Secenek<T>> secenekler)
    {
        var ayar = kutu.Properties;
        ayar.Columns.Clear();
        ayar.Columns.Add(new LookUpColumnInfo(nameof(Secenek<T>.Ad)));
        ayar.ValueMember = nameof(Secenek<T>.Deger);
        ayar.DisplayMember = nameof(Secenek<T>.Ad);
        ayar.ShowHeader = false;
        ayar.ShowFooter = false;
        ayar.DropDownRows = Math.Clamp(secenekler.Count, 1, 10);
        ayar.DataSource = secenekler;
    }

    /// <summary>Seçim kutularında dedektifler rütbeleriyle görünür.</summary>
    public static List<Secenek<int>> Secenekler(this DedektifServisi servis) =>
        servis.HepsiniGetir().ConvertAll(d => new Secenek<int>(d.Id, $"{d.TamAd} ({d.Rutbe.GorunenAd()})"));

    /// <summary>Seçim kutularında ekipler, vakadan sorumlu olacak kıdemlileriyle görünür.</summary>
    public static List<Secenek<int>> Secenekler(this EkipServisi servis) =>
        servis.HepsiniGetir().ConvertAll(e => new Secenek<int>(e.Id, $"{e.Ad} ({e.Kidemli?.TamAd ?? "kıdemli yok"})"));

    /// <summary>Açılır listeyi bir enum'un bütün değerleriyle, Türkçe adlarını göstererek doldurur.</summary>
    public static void EnumIleDoldur<TEnum>(this LookUpEdit kutu) where TEnum : struct, Enum =>
        kutu.Doldur(Enum.GetValues<TEnum>().Select(d => new Secenek<TEnum>(d, d.GorunenAd())).ToList());
}
