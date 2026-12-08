namespace DedektifBurosu.Entities.Enums;

/// <summary>
/// Bir vakanın yaşam döngüsündeki durumu.
/// Kapali durumdaki vakaya yeni delil veya şüpheli eklenemez.
/// </summary>
public enum VakaDurumu
{
    Acik = 0,
    Kapali = 1
}
