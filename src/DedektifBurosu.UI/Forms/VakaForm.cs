using DedektifBurosu.Business;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.Modeller;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Vaka açma ve düzenleme formu. Büro vakası bir ekibe verilir ve ekibin kıdemlisi sorumlu olur;
/// eğitim vakasında ise onu çözecek dedektif seçilir.
/// </summary>
public partial class VakaForm : KayitFormu
{
    private readonly BuroYonetimi _buro;
    private readonly int? _id;
    private readonly string _atananAdi;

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
        bool egitim = vaka is { BulmacaMi: true };
        lblAtanan.Text = _atananAdi = egitim ? "Dedektif" : "Ekip";
        cmbAtanan.Properties.NullText = $"{_atananAdi} seçin";
        AlanEsle(_atananAdi, cmbAtanan);
        cmbTur.EnumIleDoldur<VakaTuru>();
        cmbAtanan.Doldur(egitim ? buro.Dedektifler.Secenekler() : buro.Ekipler.Secenekler());

        Text = vaka is null ? "Yeni Vaka" : $"Vaka Düzenle — {vaka.Baslik}";
        txtBaslik.Text = vaka?.Baslik;
        cmbTur.EditValue = vaka?.Tur ?? VakaTuru.Hirsizlik;
        dateAcilis.DateTime = vaka?.AcilisTarihi ?? DateTime.Today;
        cmbAtanan.EditValue = egitim ? vaka!.DedektifId : vaka?.EkipId;
    }

    protected override void Kaydet()
    {
        if (cmbAtanan.EditValue is not int atananId)
            throw new GecersizVeriException(_atananAdi, $"{_atananAdi} seçilmelidir.");

        var tur = (VakaTuru)cmbTur.EditValue;

        if (_id is int id)
        {
            _buro.Vakalar.Guncelle(id, txtBaslik.Text, tur, dateAcilis.DateTime, atananId);
            KayitId = id;
        }
        else
        {
            KayitId = _buro.Vakalar.Ac(txtBaslik.Text, tur, dateAcilis.DateTime, atananId).Id;
        }
    }
}
