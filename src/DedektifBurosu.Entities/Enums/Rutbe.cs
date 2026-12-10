using System.ComponentModel;

namespace DedektifBurosu.Entities.Enums;

/// <summary>
/// Büroda çalışan dedektiflerin rütbesi.
/// </summary>
public enum Rutbe
{
    [Description("Stajyer")] Stajyer = 0,
    [Description("Dedektif")] Dedektif = 1,
    [Description("Kıdemli Dedektif")] KidemliDedektif = 2,
    [Description("Başdedektif")] BasDedektif = 3
}
