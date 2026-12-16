using System.Text;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Interfaces;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Entities.Kisiler;

/// <summary>
/// Büroda çalışan dedektif. Bir ekipte görev alır, vakalardan sorumlu olur, kapattığı vakaları sayar
/// ve kendi performans raporunu üretir (IRaporlanabilir).
/// </summary>
public class Dedektif : Kisi, IRaporlanabilir
{
    private readonly List<Vaka> _vakalar = new();

    private Rutbe _rutbe;

    /// <summary>Ekip kadrosu rütbeye göre kurulduğu için ekipteki dedektifin rütbesi değiştirilemez.</summary>
    public Rutbe Rutbe
    {
        get => _rutbe;
        set
        {
            if (Ekip is not null && value != _rutbe)
                throw new GecersizIslemException(
                    $"{TamAd}, {Ekip.Ad} ekibinde görevli; rütbesini değiştirmek için önce ekipten çıkarın.");
            _rutbe = value;
        }
    }

    /// <summary>Görevli olduğu ekip; ekipsiz dedektifte boştur. Yalnızca Ekip sınıfı değiştirir.</summary>
    public int? EkipId { get; private set; }
    public Ekip? Ekip { get; private set; }

    /// <summary>Yalnızca bir vaka kapatıldığında artar; dışarıdan değiştirilemez.</summary>
    public int KapattigiVakaSayisi { get; private set; }

    public IReadOnlyCollection<Vaka> Vakalar => _vakalar;

    public override string Rol => "Dedektif";

    /// <summary>Dedektifler reşit olmalıdır.</summary>
    protected override int EnKucukYas => 18;

    protected Dedektif() { }

    public Dedektif(string ad, string soyad, int yas, Rutbe rutbe)
        : base(ad, soyad, yas)
    {
        Rutbe = rutbe;
    }

    internal void EkibeBagla(Ekip? ekip) => Ekip = ekip;

    internal void VakaAta(Vaka vaka)
    {
        if (!_vakalar.Contains(vaka))
            _vakalar.Add(vaka);
    }

    internal void VakaBirak(Vaka vaka) => _vakalar.Remove(vaka);

    internal void VakaKapatildi() => KapattigiVakaSayisi++;

    public string RaporBasligi => $"Dedektif Performans Raporu — {TamAd}";

    public string RaporOlustur()
    {
        int acik = _vakalar.Count(v => v.AcikMi && !v.BulmacaMi); // eğitim vakaları sayılmaz

        var sb = new StringBuilder();
        sb.AppendLine(RaporBasligi);
        sb.AppendLine(new string('=', RaporBasligi.Length));
        sb.AppendLine($"Rütbe            : {Rutbe.GorunenAd()}");
        sb.AppendLine($"Ekip             : {Ekip?.Ad ?? "Ekipsiz"}");
        sb.AppendLine($"Yaş              : {Yas}");
        sb.AppendLine($"Açık vaka        : {acik}");
        sb.AppendLine($"Kapattığı vaka   : {KapattigiVakaSayisi}");
        return sb.ToString();
    }
}
