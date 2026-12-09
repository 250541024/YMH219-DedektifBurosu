namespace DedektifBurosu.Entities.Exceptions;

/// <summary>
/// Büronun iş kurallarından doğan tüm hataların ortak temel sınıfı.
/// Mesajları kullanıcıya gösterilebilir; arayüz bu türü yakalayıp uyarı olarak sunar.
/// Diğer hatalar (veritabanı, dosya vb.) beklenmeyen hata sayılır.
/// </summary>
public abstract class BuroException : Exception
{
    protected BuroException(string mesaj) : base(mesaj) { }
}
