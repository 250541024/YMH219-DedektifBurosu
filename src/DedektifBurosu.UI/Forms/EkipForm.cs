using DedektifBurosu.Business;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.UI.Modeller;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Forms;

/// <summary>Ekip kurma ve kadro düzenleme formu; her kadro yeri için ayrı bir seçim kutusu vardır.</summary>
public partial class EkipForm : KayitFormu
{
    private const int Bos = 0;

    private readonly BuroYonetimi _buro;
    private readonly int? _id;

    /// <summary>Kaydedilen ekibin numarası; listede o satıra gitmek için kullanılır.</summary>
    public int KayitId { get; private set; }

    /// <param name="ekip">Düzenlenecek ekip; null ise yeni ekip kurulur.</param>
    public EkipForm(BuroYonetimi buro, Ekip? ekip = null)
    {
        InitializeComponent();
        _buro = buro;
        _id = ekip?.Id;

        AlanEsle("Ekip adı", txtAd);
        Text = ekip is null ? "Yeni Ekip" : $"Ekip Düzenle — {ekip.Ad}";
        txtAd.Text = ekip?.Ad;

        // Kutularda yalnızca o rütbede olup boşta duran veya zaten bu ekipte olan dedektifler görünür.
        var adaylar = buro.Dedektifler.HepsiniGetir().Where(d => d.EkipId is null || d.EkipId == _id).ToList();
        KutulariDoldur(adaylar, Rutbe.KidemliDedektif, cmbKidemli);
        KutulariDoldur(adaylar, Rutbe.Dedektif, cmbDedektif1, cmbDedektif2);
        KutulariDoldur(adaylar, Rutbe.Stajyer, cmbStajyer);
    }

    private void KutulariDoldur(List<Dedektif> adaylar, Rutbe rutbe, params LookUpEdit[] kutular)
    {
        var uygunlar = adaylar.Where(d => d.Rutbe == rutbe).ToList();
        var uyeler = uygunlar.Where(d => d.EkipId is not null).ToList();
        for (int i = 0; i < kutular.Length; i++)
        {
            kutular[i].Doldur(uygunlar.Select(d => new Secenek<int>(d.Id, d.TamAd)).Prepend(new Secenek<int>(Bos, "Boş")).ToList());
            kutular[i].EditValue = i < uyeler.Count ? uyeler[i].Id : Bos;
        }
    }

    protected override void Kaydet()
    {
        var uyeler = new[] { cmbKidemli, cmbDedektif1, cmbDedektif2, cmbStajyer }
            .Select(kutu => (int)kutu.EditValue)
            .Where(id => id != Bos)
            .ToList();

        if (_id is int id)
        {
            _buro.Ekipler.Guncelle(id, txtAd.Text, uyeler);
            KayitId = id;
        }
        else
        {
            KayitId = _buro.Ekipler.Ekle(txtAd.Text, uyeler).Id;
        }
    }
}
