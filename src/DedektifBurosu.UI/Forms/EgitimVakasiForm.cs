using DedektifBurosu.Business;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.Modeller;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Eğitim vakasının özeti: vakayı hangi dedektiflerin, ne zaman çözdüğü ve başarılı olup
/// olmadığı. Her dedektif vakayı kendi kopyası üzerinde tek başına çözer; bir satır açılınca
/// o dedektifin vaka dosyası gösterilir.
/// </summary>
public partial class EgitimVakasiForm : XtraForm
{
    private readonly BuroYonetimi _buro;
    private readonly string _baslik;
    private List<Vaka> _denemeler = [];

    public EgitimVakasiForm(BuroYonetimi buro, string baslik)
    {
        InitializeComponent();
        lblBilgi.ForeColor = Tema.IkincilYazi;
        this.ProgramIkonu();
        CancelButton = this.GeriButonu(pnlUst); // Esc de geri döner
        lblBaslik.BasligiSigdir();
        viewDeneme.SadeGorunum();
        btnAc.AnaButon();
        _buro = buro;
        _baslik = baslik;
        Text = $"Eğitim Vakası — {baslik}";
        lblBaslik.Text = baslik;
        Yenile();
    }

    private void Yenile()
    {
        _denemeler = _buro.Vakalar.EgitimDenemeleri(_baslik);
        if (_denemeler.Count == 0)
        {
            Close();
            return;
        }

        var vaka = _denemeler[0];
        lblBilgi.Text = $"{vaka.Tur.GorunenAd()}  ·  Açılış {vaka.AcilisTarihi:dd.MM.yyyy}  ·  " +
                        $"{vaka.Supheliler.Count} şüpheli  ·  {vaka.Deliller.Count} delil";

        int dogru = _denemeler.Count(v => v.BulmacaDogruCozulduMu == true);
        int yanlis = _denemeler.Count(v => v.BulmacaDogruCozulduMu == false);
        int suruyor = _denemeler.Count(v => v.AcikMi);
        lblOzet.Text = (dogru + yanlis == 0 ? "Henüz çözen yok." :
                           $"{dogru + yanlis} dedektif çözdü: {dogru} doğru, {yanlis} yanlış.") +
                       (suruyor > 0 ? $" {suruyor} dedektif hâlâ çözüyor." : "");

        // Önce çözenler bitirdikleri sırayla, en sonda hâlâ çözenler.
        viewDeneme.Doldur(_denemeler.OrderBy(v => v.KapanisTarihi ?? DateTime.MaxValue)
                                    .Select(v => new DenemeSatiri(v)).ToList());
    }

    private void DenemeyiAc()
    {
        var satir = viewDeneme.SeciliSatir<DenemeSatiri>("dedektif");
        using (var form = new VakaDosyasiForm(_buro.Vakalar, _buro.AsistanOlustur, satir.Id))
            form.ShowDialog(this);
        Yenile();
    }

    private void btnAc_Click(object sender, EventArgs e) => Mesaj.Calistir(DenemeyiAc);

    /// <summary>Henüz çözülmemiş denemeyi başka bir dedektife verir.</summary>
    private void btnDuzenle_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewDeneme.SeciliSatir<DenemeSatiri>("dedektif");
        var deneme = _buro.Vakalar.Getir(satir.Id);
        if (!deneme.AcikMi)
            throw new KapaliVakaException(deneme.Baslik, "düzenleme");

        using var form = new VakaForm(_buro, deneme);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    });

    /// <summary>Yalnızca seçili dedektifin denemesini siler; diğer dedektiflerin kayıtları kalır.</summary>
    private void btnSil_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewDeneme.SeciliSatir<DenemeSatiri>("dedektif");
        if (!Mesaj.OnayAl($"{satir.Dedektif} adlı dedektifin bu vakadaki denemesi kalıcı olarak silinecek.\n\nDevam edilsin mi?"))
            return;
        _buro.Vakalar.Sil(satir.Id);
        Yenile();
    });

    private void btnOlay_Click(object sender, EventArgs e) =>
        Mesaj.Calistir(() => BulmacaGosterici.OlayAnlatiminiGoster(this, _denemeler[0]));

    private void viewDeneme_DoubleClick(object sender, EventArgs e)
    {
        if (viewDeneme.SatiraTiklandi(e))
            Mesaj.Calistir(DenemeyiAc);
    }

    private void viewDeneme_KeyDown(object sender, KeyEventArgs e)
    {
        if (viewDeneme.DataRowCount == 0)
            return;
        switch (e.KeyCode)
        {
            case Keys.Enter: Mesaj.Calistir(DenemeyiAc); break;
            case Keys.F2: btnDuzenle.PerformClick(); break;
            case Keys.Delete: btnSil.PerformClick(); break;
        }
    }

    private void viewDeneme_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column != colSonuc || viewDeneme.GetRow(e.RowHandle) is not DenemeSatiri satir)
            return;
        e.Appearance.ForeColor = satir.DogruMu switch { true => Tema.CozulenVaka, false => Tema.Hata, null => Tema.AcikVaka };
        e.Appearance.FontStyleDelta = FontStyle.Bold;
    }
}
