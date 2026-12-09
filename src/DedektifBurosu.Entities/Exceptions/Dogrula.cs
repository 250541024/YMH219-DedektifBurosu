namespace DedektifBurosu.Entities.Exceptions;

/// <summary>
/// Varlık sınıflarının property'lerinde kullanılan ortak doğrulama yardımcıları.
/// Geçersiz değerde kullanıcıya gösterilebilecek Türkçe mesajlı ArgumentException fırlatır.
/// </summary>
internal static class Dogrula
{
    public static string BosOlamaz(string? deger, string alanAdi, int enFazlaUzunluk = 100)
    {
        if (string.IsNullOrWhiteSpace(deger))
            throw new ArgumentException($"{alanAdi} boş bırakılamaz.", alanAdi);

        deger = deger.Trim();
        if (deger.Length > enFazlaUzunluk)
            throw new ArgumentException($"{alanAdi} en fazla {enFazlaUzunluk} karakter olabilir.", alanAdi);

        return deger;
    }

    public static int Aralikta(int deger, int min, int max, string alanAdi)
    {
        if (deger < min || deger > max)
            throw new ArgumentOutOfRangeException(alanAdi, deger, $"{alanAdi} {min} ile {max} arasında olmalıdır.");
        return deger;
    }

    public static double Aralikta(double deger, double min, double max, string alanAdi)
    {
        if (double.IsNaN(deger) || deger < min || deger > max)
            throw new ArgumentOutOfRangeException(alanAdi, deger, $"{alanAdi} {min} ile {max} arasında olmalıdır.");
        return deger;
    }
}
