namespace DedektifBurosu.Entities.Enums;

/// <summary>
/// Tanığın şüpheliyle ilişkisi. Tanık ifadesinin güvenilirliğini etkiler:
/// tanımayan tanık en güvenilir, şüphelinin rakibi olan tanık en az güvenilirdir.
/// </summary>
public enum TanikIliskisi
{
    Tanimiyor = 0,
    Arkadas = 1,
    Akraba = 2,
    Rakip = 3
}
