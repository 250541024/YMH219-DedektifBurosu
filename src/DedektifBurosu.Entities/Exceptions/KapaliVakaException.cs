namespace DedektifBurosu.Entities.Exceptions;

/// <summary>
/// Kapanmış bir vaka üzerinde değişiklik yapılmak istendiğinde fırlatılır
/// (ör. kapalı vakaya delil veya şüpheli eklemek).
/// </summary>
public class KapaliVakaException : InvalidOperationException
{
    public string VakaBasligi { get; }

    public KapaliVakaException(string vakaBasligi, string islem)
        : base($"\"{vakaBasligi}\" vakası kapatılmış durumda; {islem} yapılamaz.")
    {
        VakaBasligi = vakaBasligi;
    }
}
