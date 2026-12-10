using DedektifBurosu.Business;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.Modeller;

namespace DedektifBurosu.UI.Forms;

/// <summary>Vaka açma ve düzenleme formu.</summary>
public partial class VakaForm : KayitFormu
{
    private readonly BuroYonetimi _buro;
    private readonly int? _id;

    /// <summary>Kaydedilen vakanın numarası; listede o satıra gitmek için kullanılır.</summary>
    public int KayitId { get; private set; }

    /// <param name="vaka">Düzenlenecek vaka; null ise yeni vaka açılır.</param>
    public VakaForm(BuroYonetimi buro, Vaka? vaka = null)
    {
        InitializeComponent();
        _buro = buro;
        _id = vaka?.Id;

        AlanEsle("Vaka başlığı", txtBaslik);
        AlanEsle("Açılış tarihi", dateAcilis);
        AlanEsle("Dedektif", cmbDedektif);
        cmbTur.EnumIleDoldur<VakaTuru>();
        cmbDedektif.Doldur(buro.Dedektifler.HepsiniGetir()
            .ConvertAll(d => new Secenek<int>(d.Id, $"{d.TamAd} ({d.Rutbe.GorunenAd()})")));

        Text = vaka is null ? "Yeni Vaka" : $"Vaka Düzenle — {vaka.Baslik}";
        txtBaslik.Text = vaka?.Baslik;
        cmbTur.EditValue = vaka?.Tur ?? VakaTuru.Hirsizlik;
        dateAcilis.DateTime = vaka?.AcilisTarihi ?? DateTime.Today;
        cmbDedektif.EditValue = vaka?.DedektifId;
    }

    protected override void Kaydet()
    {
        if (cmbDedektif.EditValue is not int dedektifId)
            throw new GecersizVeriException("Dedektif", "Sorumlu dedektif seçilmelidir.");

        var tur = (VakaTuru)cmbTur.EditValue;

        if (_id is int id)
        {
            _buro.Vakalar.Guncelle(id, txtBaslik.Text, tur, dateAcilis.DateTime, dedektifId);
            KayitId = id;
        }
        else
        {
            KayitId = _buro.Vakalar.Ac(txtBaslik.Text, tur, dateAcilis.DateTime, dedektifId).Id;
        }
    }
}
