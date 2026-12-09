namespace DedektifBurosu.Entities.Exceptions;

/// <summary>İstenen kayıt veritabanında yoksa fırlatılır (ör. başka bir ekranda silinmiş vaka).</summary>
public class KayitBulunamadiException : BuroException
{
    public KayitBulunamadiException(string kayitTuru, int id)
        : base($"{kayitTuru} bulunamadı (kayıt no: {id}). Silinmiş olabilir.") { }
}
