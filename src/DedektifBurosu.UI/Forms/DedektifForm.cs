using DedektifBurosu.Business.Servisler;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.UI.Modeller;

namespace DedektifBurosu.UI.Forms;

/// <summary>Dedektif ekleme ve düzenleme formu.</summary>
public partial class DedektifForm : KayitFormu
{
    private readonly DedektifServisi _servis;
    private readonly int? _id;

    /// <summary>Kaydedilen dedektifin numarası; listede o satıra gitmek için kullanılır.</summary>
    public int KayitId { get; private set; }

    /// <param name="dedektif">Düzenlenecek dedektif; null ise yeni kayıt açılır.</param>
    public DedektifForm(DedektifServisi servis, Dedektif? dedektif = null)
    {
        InitializeComponent();
        _servis = servis;
        _id = dedektif?.Id;

        AlanEsle("Ad", txtAd);
        AlanEsle("Soyad", txtSoyad);
        AlanEsle("Yaş", spnYas);
        cmbRutbe.EnumIleDoldur<Rutbe>();

        Text = dedektif is null ? "Yeni Dedektif" : $"Dedektif Düzenle — {dedektif.TamAd}";
        txtAd.Text = dedektif?.Ad;
        txtSoyad.Text = dedektif?.Soyad;
        spnYas.Value = dedektif?.Yas ?? 30;
        cmbRutbe.EditValue = dedektif?.Rutbe ?? Rutbe.Stajyer;
    }

    protected override void Kaydet()
    {
        var rutbe = (Rutbe)cmbRutbe.EditValue;
        int yas = (int)spnYas.Value;

        if (_id is int id)
        {
            _servis.Guncelle(id, txtAd.Text, txtSoyad.Text, yas, rutbe);
            KayitId = id;
        }
        else
        {
            KayitId = _servis.Ekle(txtAd.Text, txtSoyad.Text, yas, rutbe).Id;
        }
    }
}
