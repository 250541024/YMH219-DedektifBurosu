using DedektifBurosu.Entities.Exceptions;

namespace DedektifBurosu.Business.YapayZeka;

/// <summary>
/// Yapay zeka servisine ulaşılamadığında veya servis yanıt vermediğinde fırlatılır.
/// Mesajı kullanıcıya gösterilebilir; program çalışmaya devam eder.
/// </summary>
public class YapayZekaException : BuroException
{
    public YapayZekaException(string mesaj) : base(mesaj) { }
}
