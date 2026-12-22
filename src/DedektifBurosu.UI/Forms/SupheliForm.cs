using DedektifBurosu.Business.Servisler;
using DedektifBurosu.Entities.Kisiler;

namespace DedektifBurosu.UI.Forms;

/// <summary>Bir vakaya şüpheli ekleme ve düzenleme formu.</summary>
public partial class SupheliForm : KayitFormu
{
    private readonly VakaServisi _servis;
    private readonly int _vakaId;
    private readonly int? _id;

    /// <summary>Kaydedilen şüphelinin numarası; listede o satıra gitmek için kullanılır.</summary>
    public int KayitId { get; private set; }

    /// <param name="supheli">Düzenlenecek şüpheli; null ise yeni şüpheli eklenir.</param>
    public SupheliForm(VakaServisi servis, int vakaId, Supheli? supheli = null)
    {
        InitializeComponent();
        _servis = servis;
        _vakaId = vakaId;
        _id = supheli?.Id;

        AlanEsle("Ad", txtAd);
        AlanEsle("Soyad", txtSoyad);
        AlanEsle("Yaş", spnYas);
        AlanEsle("Motivasyon", txtMotivasyon);
        AlanEsle("Şüpheli ifadesi", txtIfade);
        AlanEsle("Sorgu tutanağı", txtSorgu);

        Text = supheli is null ? "Yeni Şüpheli" : $"Şüpheli Düzenle — {supheli.TamAd}";
        txtAd.Text = supheli?.Ad;
        txtSoyad.Text = supheli?.Soyad;
        spnYas.Value = supheli?.Yas ?? 30;
        txtMotivasyon.Text = supheli?.Motivasyon;
        chkAlibi.Checked = supheli?.AlibiVarMi ?? false;
        txtIfade.Text = supheli?.Ifade;
        txtSorgu.Text = supheli?.SorguTutanagi?.ReplaceLineEndings();
    }

    /// <summary>Kutu satır sonlarını Windows biçiminde tutar; kayıtta tek biçim kullanılır.</summary>
    private string SorguMetni => txtSorgu.Text.ReplaceLineEndings("\n");

    protected override void Kaydet()
    {
        int yas = (int)spnYas.Value;

        if (_id is int id)
        {
            _servis.SupheliGuncelle(_vakaId, id, txtAd.Text, txtSoyad.Text, yas, txtMotivasyon.Text,
                                    chkAlibi.Checked, txtIfade.Text, SorguMetni);
            KayitId = id;
        }
        else
        {
            var supheli = new Supheli(txtAd.Text, txtSoyad.Text, yas, txtMotivasyon.Text, chkAlibi.Checked)
            {
                Ifade = txtIfade.Text,
                SorguTutanagi = SorguMetni
            };
            _servis.SupheliEkle(_vakaId, supheli);
            KayitId = supheli.Id;
        }
    }
}
