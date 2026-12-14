using DedektifBurosu.Entities.Exceptions;

namespace DedektifBurosu.Entities.Vakalar;

/// <summary>
/// Eğitim vakasının gizli çözümü. Çözüm ekranda gösterilmez; dedektif suçluyu seçip
/// vakayı kapatınca açıklanır ve seçimi kontrol edilir.
/// Veritabanında vakanın kendi tablosunda saklanır (EF Core "owned" tip).
/// </summary>
public class BulmacaBilgisi
{
    private const int MetinSiniri = 5000;

    /// <summary>Gerçek suçlunun şüpheli numarası. Yalnızca çözüm kontrolünde kullanılır.</summary>
    public int GercekSucluId { get; private set; }

    public string CozumAciklamasi { get; private set; } = string.Empty;

    /// <summary>Çözümün adımları, her satırda bir adım.</summary>
    public string CozumYolu { get; private set; } = string.Empty;

    private BulmacaBilgisi() { }

    public BulmacaBilgisi(string cozumAciklamasi, IEnumerable<string> cozumAdimlari)
    {
        CozumAciklamasi = Dogrula.BosOlamaz(cozumAciklamasi, "Çözüm açıklaması", MetinSiniri);
        CozumYolu = Dogrula.BosOlamaz(
            string.Join("\n", cozumAdimlari.Where(a => !string.IsNullOrWhiteSpace(a)).Select(a => a.Trim())),
            "Çözüm yolu", MetinSiniri);
    }

    public IReadOnlyList<string> CozumAdimlari => CozumYolu.Split('\n');

    /// <summary>Gerçek suçlu, vaka kaydedilip şüphelilere numara verildikten sonra atanır.</summary>
    internal void GercekSucluyuAta(int supheliId) => GercekSucluId = supheliId;

    /// <summary>Dedektifin seçtiği şüpheli gerçek suçlu mu?</summary>
    public bool DogruMu(int? secilenSupheliId) => secilenSupheliId == GercekSucluId;
}
