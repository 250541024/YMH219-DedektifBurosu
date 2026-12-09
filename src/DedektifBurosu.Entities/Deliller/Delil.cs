using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Interfaces;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Entities.Deliller;

/// <summary>
/// Tüm delil türlerinin soyut temel sınıfı.
/// Her alt sınıf güvenilirlik puanını kendi kuralına göre hesaplar (çok biçimlilik).
/// </summary>
public abstract class Delil : IVarlik
{
    private string _aciklama = string.Empty;
    private DateTime _bulunmaTarihi;

    public int Id { get; private set; }

    public int VakaId { get; private set; }
    public Vaka? Vaka { get; private set; }

    /// <summary>Delilin işaret ettiği şüpheli. Henüz kimseyle ilişkilendirilmemişse null.</summary>
    public int? SupheliId { get; private set; }
    public Supheli? Supheli { get; private set; }

    public string Aciklama
    {
        get => _aciklama;
        set => _aciklama = Dogrula.BosOlamaz(value, "Açıklama", 500);
    }

    /// <summary>Delilin bulunduğu tarih; ileri bir tarih olamaz.</summary>
    public DateTime BulunmaTarihi
    {
        get => _bulunmaTarihi;
        set
        {
            if (value.Date > DateTime.Today)
                throw new ArgumentOutOfRangeException(nameof(BulunmaTarihi), value, "Bulunma tarihi ileri bir tarih olamaz.");
            _bulunmaTarihi = value;
        }
    }

    /// <summary>Sahte olarak işaretlenen delil hesaplamada 0 puan alır.</summary>
    public bool SahteMi { get; private set; }

    /// <summary>Delil türünün ekranda görünen adı (ör. "Parmak İzi").</summary>
    public abstract string TurAdi { get; }

    protected Delil() { }

    protected Delil(string aciklama, DateTime bulunmaTarihi)
    {
        Aciklama = aciklama;
        BulunmaTarihi = bulunmaTarihi;
    }

    /// <summary>
    /// Delilin 0–100 arası güvenilirlik puanı. Her delil türü bunu farklı uygular:
    /// parmak izi netliğe, belge orijinalliğe, tanık ilişkiye, kamera kaliteye bakar.
    /// </summary>
    public abstract double GuvenilirlikHesapla();

    /// <summary>Hesaplamada kullanılan puan: sahte delil için 0, değilse 0–100'e sınırlanmış puan.</summary>
    public double EtkinGuvenilirlik => SahteMi ? 0 : Math.Clamp(GuvenilirlikHesapla(), 0, 100);

    /// <summary>Rapor ve listelerde kullanılan kısa açıklama. Alt sınıflar ayrıntı ekler.</summary>
    public virtual string Ozetle() => $"{TurAdi}: {Aciklama}";

    internal void VakayaBagla(Vaka vaka)
    {
        Vaka = vaka;
        VakaId = vaka.Id;
    }

    internal void SupheliyeBagla(Supheli? supheli)
    {
        Supheli?.DelilCoz(this);
        Supheli = supheli;
        SupheliId = supheli?.Id;
        supheli?.DelilBagla(this);
    }

    internal void SahteligiAyarla(bool sahte) => SahteMi = sahte;

    public override string ToString() => Ozetle();
}
