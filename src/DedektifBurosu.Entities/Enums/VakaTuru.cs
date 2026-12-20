using System.ComponentModel;

namespace DedektifBurosu.Entities.Enums;

/// <summary>
/// Büronun üstlendiği vaka türleri.
/// </summary>
public enum VakaTuru
{
    [Description("Hırsızlık")] Hirsizlik = 0,
    [Description("Kayıp Kişi")] KayipKisi = 1,
    [Description("Dolandırıcılık")] Dolandiricilik = 2,
    [Description("Cinayet")] Cinayet = 4,
    [Description("Diğer")] Diger = 3
}
