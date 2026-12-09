namespace DedektifBurosu.Entities.Exceptions;

/// <summary>Veriler geçerli olsa da iş kurallarının izin vermediği işlemlerde fırlatılır.</summary>
public class GecersizIslemException : BuroException
{
    public GecersizIslemException(string mesaj) : base(mesaj) { }
}
