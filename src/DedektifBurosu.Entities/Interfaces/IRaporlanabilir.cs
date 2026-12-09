namespace DedektifBurosu.Entities.Interfaces;

/// <summary>
/// Kendi raporunu üretebilen sınıfların sözleşmesi.
/// Vaka ve Dedektif bu arayüzü farklı biçimlerde uygular.
/// </summary>
public interface IRaporlanabilir
{
    /// <summary>Raporun başlığı (ör. "Vaka Kapanış Raporu").</summary>
    string RaporBasligi { get; }

    /// <summary>Raporun düz metin içeriğini üretir.</summary>
    string RaporOlustur();
}
