using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Interfaces;

namespace DedektifBurosu.Entities.Kisiler;

/// <summary>
/// Sistemdeki tüm kişilerin soyut temel sınıfı (soyutlama).
/// Doğrudan nesnesi oluşturulamaz; Supheli ve Dedektif bu sınıftan türer (kalıtım).
/// </summary>
public abstract class Kisi : IVarlik
{
    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private int _yas;

    public int Id { get; private set; }

    /// <summary>Kişinin adı. Boş olamaz, en fazla 50 karakter (kapsülleme).</summary>
    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.BosOlamaz(value, "Ad", 50);
    }

    /// <summary>Kişinin soyadı. Boş olamaz, en fazla 50 karakter.</summary>
    public string Soyad
    {
        get => _soyad;
        set => _soyad = Dogrula.BosOlamaz(value, "Soyad", 50);
    }

    /// <summary>Kişinin yaşı. Alt sınır alt sınıfa göre değişir (EnKucukYas).</summary>
    public int Yas
    {
        get => _yas;
        set => _yas = Dogrula.Aralikta(value, EnKucukYas, 120, "Yaş");
    }

    public string TamAd => $"{Ad} {Soyad}";

    /// <summary>Kişinin sistemdeki rolü; her alt sınıf kendi rolünü bildirir.</summary>
    public abstract string Rol { get; }

    /// <summary>Bu rol için kabul edilen en küçük yaş. Alt sınıflar değiştirebilir.</summary>
    protected virtual int EnKucukYas => 0;

    /// <summary>EF Core'un nesneyi veritabanından okurken kullandığı yapıcı.</summary>
    protected Kisi() { }

    protected Kisi(string ad, string soyad, int yas)
    {
        Ad = ad;
        Soyad = soyad;
        Yas = yas;
    }

    public override string ToString() => $"{TamAd} ({Rol})";
}
