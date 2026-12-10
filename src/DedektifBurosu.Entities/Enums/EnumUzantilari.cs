using System.ComponentModel;
using System.Reflection;

namespace DedektifBurosu.Entities.Enums;

/// <summary>Enum değerlerinin ekranda ve raporda Türkçe görünmesini sağlar.</summary>
public static class EnumUzantilari
{
    /// <summary>Değerin [Description] ile verilen adını döndürür; yoksa kod adını kullanır.</summary>
    public static string GorunenAd(this Enum deger)
    {
        string kodAdi = deger.ToString();
        return deger.GetType().GetField(kodAdi)?.GetCustomAttribute<DescriptionAttribute>()?.Description ?? kodAdi;
    }
}
