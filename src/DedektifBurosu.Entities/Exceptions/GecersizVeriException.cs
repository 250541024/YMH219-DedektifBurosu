namespace DedektifBurosu.Entities.Exceptions;

/// <summary>Bir alana geçersiz değer girildiğinde fırlatılır (ör. boş ad, 15 yaşında dedektif).</summary>
public class GecersizVeriException : BuroException
{
    /// <summary>Hatalı alanın adı.</summary>
    public string AlanAdi { get; }

    public GecersizVeriException(string alanAdi, string mesaj) : base(mesaj)
    {
        AlanAdi = alanAdi;
    }
}
