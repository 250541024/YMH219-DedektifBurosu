using DedektifBurosu.Business.Servisler;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.Modeller;
using DedektifBurosu.UI.Yardimcilar;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Vakayı kapatma formu: dedektif suçluyu seçer ve isteğe bağlı bir kapanış notu yazar.
/// Kapanan vaka bir daha değiştirilemez.
/// </summary>
public partial class VakaKapatForm : KayitFormu
{
    private readonly VakaServisi _servis;
    private readonly int _vakaId;

    public VakaKapatForm(VakaServisi servis, Vaka vaka)
    {
        if (!vaka.AcikMi)
            throw new KapaliVakaException(vaka.Baslik, "kapatma");
        if (vaka.Supheliler.Count == 0)
            throw new GecersizIslemException("Vakayı kapatmak için önce şüpheli ekleyin.");

        InitializeComponent();
        lblUyari.ForeColor = Tema.IkincilYazi;
        _servis = servis;
        _vakaId = vaka.Id;

        AlanEsle("Suçlu", cmbSuclu);
        AlanEsle("Kapanış notu", memoNot);

        if (vaka.BulmacaMi)
        {
            // Eğitim vakasında yüzdeler gösterilmez ve kimse önceden seçilmez; karar dedektifin.
            cmbSuclu.Doldur(vaka.Supheliler.OrderBy(s => s.TamAd)
                .Select(s => new Secenek<int>(s.Id, s.TamAd)).ToList());
            lblUyari.Text = "Seçiminizden sonra eğitim vakasının çözümü açıklanır ve vaka kapanır.";
            KaydetYazisi = "Suçla";
            Text = $"Suçluyu Seç — {vaka.Baslik}";
            return;
        }

        // Şüpheliler yüzdeye göre sıralanır; kimse önceden seçilmez, karar dedektifin.
        var supheliler = vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi).ToList();
        cmbSuclu.Doldur(supheliler.ConvertAll(s => new Secenek<int>(s.Id, $"{s.TamAd} (%{s.SupheYuzdesi:0.0})")));

        KaydetYazisi = "Vakayı Kapat";
        Text = $"Vakayı Kapat — {vaka.Baslik}";
    }

    protected override void Kaydet()
    {
        if (cmbSuclu.EditValue is not int sucluId)
            throw new GecersizVeriException("Suçlu", "Suçlu seçilmelidir.");

        _servis.Kapat(_vakaId, sucluId, memoNot.Text);
    }
}
