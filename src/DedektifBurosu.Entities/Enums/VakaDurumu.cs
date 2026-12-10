using System.ComponentModel;

namespace DedektifBurosu.Entities.Enums;

/// <summary>
/// Bir vakanın yaşam döngüsündeki durumu.
/// Kapali durumdaki vakaya yeni delil veya şüpheli eklenemez.
/// </summary>
public enum VakaDurumu
{
    [Description("Açık")] Acik = 0,
    [Description("Çözüldü")] Kapali = 1
}
