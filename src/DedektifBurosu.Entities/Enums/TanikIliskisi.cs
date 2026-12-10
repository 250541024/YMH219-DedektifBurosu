using System.ComponentModel;

namespace DedektifBurosu.Entities.Enums;

/// <summary>
/// Tanığın şüpheliyle ilişkisi. Tanık ifadesinin güvenilirliğini etkiler:
/// tanımayan tanık en güvenilir, şüphelinin rakibi olan tanık en az güvenilirdir.
/// </summary>
public enum TanikIliskisi
{
    [Description("Tanımıyor")] Tanimiyor = 0,
    [Description("Arkadaş")] Arkadas = 1,
    [Description("Akraba")] Akraba = 2,
    [Description("Rakip")] Rakip = 3
}
