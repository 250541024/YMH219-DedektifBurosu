using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Interfaces;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Entities.Kisiler;

/// <summary>
/// Büro vakalarını soruşturan ekip: 1 kıdemli dedektif, 2 dedektif ve 1 stajyer.
/// Kadro yalnızca KadroyuBelirle ile değişir, kurallar burada denetlenir (kapsülleme).
/// Ekip eksik kadroyla da çalışabilir, ancak açık vakası varsa kıdemlisi olmak zorundadır.
/// </summary>
public class Ekip : IVarlik
{
    private static readonly Dictionary<Rutbe, int> Kontenjan = new()
    {
        [Rutbe.KidemliDedektif] = 1,
        [Rutbe.Dedektif] = 2,
        [Rutbe.Stajyer] = 1
    };

    private string _ad = string.Empty;
    private readonly List<Dedektif> _uyeler = new();
    private readonly List<Vaka> _vakalar = new();

    public int Id { get; private set; }

    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.BosOlamaz(value, "Ekip adı", 50);
    }

    public IReadOnlyCollection<Dedektif> Uyeler => _uyeler;
    public IReadOnlyCollection<Vaka> Vakalar => _vakalar;

    /// <summary>Ekibin başı; ekibin vakalarından sorumlu dedektif odur.</summary>
    public Dedektif? Kidemli => _uyeler.FirstOrDefault(d => d.Rutbe == Rutbe.KidemliDedektif);

    /// <summary>Kadrodaki boş yerler, ör. "1 dedektif, 1 stajyer eksik"; kadro doluysa "Tam".</summary>
    public string KadroDurumu
    {
        get
        {
            var eksikler = Kontenjan
                .Select(k => (Rutbe: k.Key, Sayi: k.Value - _uyeler.Count(d => d.Rutbe == k.Key)))
                .Where(e => e.Sayi > 0)
                .Select(e => $"{e.Sayi} {e.Rutbe.GorunenAd().ToLower()}")
                .ToList();
            return eksikler.Count == 0 ? "Tam" : $"{string.Join(", ", eksikler)} eksik";
        }
    }

    protected Ekip() { }

    public Ekip(string ad)
    {
        Ad = ad;
    }

    /// <summary>
    /// Ekibin üyelerini verilen listeyle değiştirir. Kıdemli değişirse ekibin açık vakaları
    /// yeni kıdemliye devredilir; kapanmış vakalarda çözen dedektif aynı kalır.
    /// </summary>
    public void KadroyuBelirle(IReadOnlyCollection<Dedektif> yeniKadro)
    {
        KadroUygunOlmali(yeniKadro);

        var acikVakalar = _vakalar.Where(v => v.AcikMi).ToList();
        if (acikVakalar.Count > 0 && yeniKadro.All(d => d.Rutbe != Rutbe.KidemliDedektif))
            throw new GecersizIslemException(
                $"{Ad} ekibinin {acikVakalar.Count} açık vakası var; ekip kıdemli dedektifsiz kalamaz.");

        foreach (var ayrilan in _uyeler.Except(yeniKadro).ToList())
        {
            _uyeler.Remove(ayrilan);
            ayrilan.EkibeBagla(null);
        }
        foreach (var gelen in yeniKadro.Except(_uyeler).ToList())
        {
            _uyeler.Add(gelen);
            gelen.EkibeBagla(this);
        }

        foreach (var vaka in acikVakalar.Where(v => v.Dedektif != Kidemli))
            vaka.EkipAta(this);
    }

    private void KadroUygunOlmali(IReadOnlyCollection<Dedektif> kadro)
    {
        foreach (var d in kadro)
        {
            if (kadro.Count(x => x == d) > 1)
                throw new GecersizIslemException($"{d.TamAd} kadroda iki kez seçilmiş.");
            if (d.Ekip is not null && d.Ekip != this)
                throw new GecersizIslemException($"{d.TamAd} zaten {d.Ekip.Ad} ekibinde.");
        }

        foreach (var grup in kadro.GroupBy(d => d.Rutbe))
        {
            int enFazla = Kontenjan.GetValueOrDefault(grup.Key);
            if (grup.Count() > enFazla)
                throw new GecersizIslemException(enFazla == 0
                    ? $"{grup.Key.GorunenAd()} ekip üyesi olamaz."
                    : $"Bir ekipte en fazla {enFazla} {grup.Key.GorunenAd().ToLower()} olabilir.");
        }
    }

    internal void VakaAl(Vaka vaka)
    {
        if (!_vakalar.Contains(vaka))
            _vakalar.Add(vaka);
    }

    internal void VakaBirak(Vaka vaka) => _vakalar.Remove(vaka);

    public override string ToString() => Ad;
}
