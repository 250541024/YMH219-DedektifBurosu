using System.ComponentModel;

namespace DedektifBurosu.Entities.Enums;

/// <summary>
/// Kamera kaydının görüntü kalitesi. Kamera kaydı delilinin güvenilirliğini belirler.
/// </summary>
public enum GoruntuKalitesi
{
    [Description("Düşük")] Dusuk = 0,
    [Description("Orta")] Orta = 1,
    [Description("Yüksek")] Yuksek = 2
}
