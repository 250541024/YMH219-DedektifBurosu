using DedektifBurosu.Entities.Exceptions;

namespace DedektifBurosu.Business.IceAktarma;

/// <summary>Vaka dosyası okunamadığında veya kurallara uymadığında fırlatılır.</summary>
public class VakaDosyasiException : BuroException
{
    public VakaDosyasiException(string mesaj) : base(mesaj) { }
}
