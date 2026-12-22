using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Ekleme ve düzenleme formlarının ortak temel sınıfı (kalıtım). Kaydet/İptal butonlarını
/// ve hata gösterimini üstlenir; her form yalnızca kendi Kaydet() metodunu yazar.
/// Visual Studio tasarımcısı soyut formu açamadığı için sınıf abstract değildir.
/// </summary>
public partial class KayitFormu : XtraForm
{
    private readonly Dictionary<string, BaseEdit> _alanlar = new();

    public KayitFormu()
    {
        InitializeComponent();
        lblHata.ForeColor = Tema.Hata;
        btnKaydet.AnaButon();
    }

    /// <summary>Kaydı veritabanına yazar. Geçersiz veride hata fırlatır; form açık kalır.</summary>
    protected virtual void Kaydet() => throw new NotImplementedException();

    /// <summary>Kaydet butonunun yazısı; ör. kapatma formunda "Vakayı Kapat".</summary>
    protected string KaydetYazisi
    {
        get => btnKaydet.Text;
        set => btnKaydet.Text = value;
    }

    /// <summary>Doğrulama hatasındaki alan adını, yanında uyarı gösterilecek kutuyla eşler.</summary>
    protected void AlanEsle(string alanAdi, BaseEdit kutu) => _alanlar[alanAdi] = kutu;

    protected void HatalariTemizle()
    {
        hataSaglayici.ClearErrors();
        lblHata.Text = string.Empty;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        HatalariTemizle();
        try
        {
            Kaydet();
            DialogResult = DialogResult.OK;
        }
        catch (GecersizVeriException hata) when (_alanlar.TryGetValue(hata.AlanAdi, out BaseEdit? kutu))
        {
            // Hangi kutunun hatalı olduğu belli: mesaj kutunun yanında gösterilir.
            hataSaglayici.SetError(kutu, hata.Message);
            lblHata.Text = hata.Message;
            kutu.Focus();
        }
        catch (Exception hata)
        {
            Mesaj.HataGoster(hata);
        }
    }
}
