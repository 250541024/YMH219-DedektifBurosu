using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Butonlarda kullanılan, DevExpress ile gelen hazır simgeler.</summary>
public static class Simgeler
{
    public static SvgImage VakaDosyasi => Getir("business%20objects/bo_folder");
    public static SvgImage YeniVaka => Getir("outlook%20inspired/new");
    public static SvgImage YeniDedektif => Getir("outlook%20inspired/newemployee");
    public static SvgImage VakaKapat => Getir("icon%20builder/actions_checkcircled");
    public static SvgImage Rapor => Getir("outlook%20inspired/customerprofilereport");
    public static SvgImage Excel => Getir("export/exporttoxlsx");
    public static SvgImage Duzenle => Getir("dashboards/edit");
    public static SvgImage Bulmaca => Getir("find/find");
    public static SvgImage Sil => Getir("dashboards/delete");

    private static SvgImage Getir(string ad) => ImageResourceCache.Default.GetSvgImage($"svgimages/{ad}.svg");
}
