using DedektifBurosu.Entities.Exceptions;

namespace DedektifBurosu.Business.Bulmacalar;

/// <summary>Bulmaca dosyası okunamadığında veya kurallara uymadığında fırlatılır.</summary>
public class BulmacaDosyasiException : BuroException
{
    public BulmacaDosyasiException(string mesaj) : base(mesaj) { }
}
