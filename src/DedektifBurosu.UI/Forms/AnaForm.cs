using DedektifBurosu.Business;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.UI.Modeller;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Büronun ana paneli: solda vakalar, sağda dedektifler listelenir.
/// Kayıt işlemleri üstteki menüden veya satıra çift tıklanarak yapılır.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private readonly BuroYonetimi _buro;

    public AnaForm(BuroYonetimi buro)
    {
        InitializeComponent();
        _buro = buro;

        btnVakaYeni.ImageOptions.SvgImage = Simgeler.YeniVaka;
        btnDedektifYeni.ImageOptions.SvgImage = Simgeler.YeniDedektif;
        btnVakaDuzenle.ImageOptions.SvgImage = btnDedektifDuzenle.ImageOptions.SvgImage = Simgeler.Duzenle;
        btnVakaSil.ImageOptions.SvgImage = btnDedektifSil.ImageOptions.SvgImage = Simgeler.Sil;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Calistir(Yenile);
    }

    // ---------- Listeleme ----------

    /// <summary>Listeleri ve durum çubuğunu veritabanından yeniden okur, seçili satırları korur.</summary>
    private void Yenile()
    {
        VakalariYenile();
        ListeyiDoldur(viewDedektif, _buro.Dedektifler.HepsiniGetir().ConvertAll(d => new DedektifSatiri(d)));

        BuroOzeti ozet = _buro.OzetGetir();
        barStaticDurum.Caption =
            $"Açık vaka: {ozet.AcikVaka}   |   Çözülen vaka: {ozet.CozulenVaka}   |   Dedektif: {ozet.Dedektif}";
    }

    private void VakalariYenile()
    {
        var vakalar = chkAcik.Checked ? _buro.Vakalar.DurumaGoreGetir(VakaDurumu.Acik)
                    : chkCozulen.Checked ? _buro.Vakalar.DurumaGoreGetir(VakaDurumu.Kapali)
                    : _buro.Vakalar.HepsiniGetir();

        ListeyiDoldur(viewVaka, vakalar.ConvertAll(v => new VakaSatiri(v)));
    }

    private static void ListeyiDoldur<T>(GridView view, List<T> satirlar)
    {
        object? seciliId = view.GetFocusedRowCellValue("Id");
        view.GridControl.DataSource = satirlar;
        if (seciliId is int id)
            SatiraGit(view, id);
    }

    private static void SatiraGit(GridView view, int id)
    {
        for (int i = 0; i < view.DataRowCount; i++)
        {
            if (view.GetRowCellValue(i, "Id") is int satirId && satirId == id)
            {
                view.FocusedRowHandle = i;
                return;
            }
        }
    }

    private void VakaFiltresi_CheckedChanged(object sender, ItemClickEventArgs e)
    {
        // Seçim değişince olay hem bırakılan hem seçilen buton için gelir; seçilen yeterli.
        // Form kurulurken de gelir, o sırada _buro henüz atanmamıştır.
        if (_buro is not null && e.Item is BarCheckItem { Checked: true })
            Calistir(VakalariYenile);
    }

    private void viewVaka_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column == colVakaDurum && viewVaka.GetRow(e.RowHandle) is VakaSatiri satir)
        {
            e.Appearance.ForeColor = satir.AcikMi ? Color.Firebrick : Color.SeaGreen;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
    }

    private void Liste_CustomDrawEmptyForeground(object sender, CustomDrawEventArgs e)
    {
        if (((GridView)sender).DataRowCount > 0)
            return;
        e.Appearance.DrawString(e.Cache, "Gösterilecek kayıt yok.", Rectangle.Inflate(e.Bounds, -12, -12));
        e.Handled = true;
    }

    // ---------- Vaka işlemleri ----------

    private void btnVakaYeni_ItemClick(object sender, ItemClickEventArgs e) => Calistir(() =>
    {
        if (viewDedektif.DataRowCount == 0)
            throw new GecersizIslemException("Vaka açmak için önce bir dedektif ekleyin.");

        using var form = new VakaForm(_buro);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        // Yeni vaka açıktır; yalnızca çözülenler listeleniyorsa görünmesi için liste değiştirilir.
        if (chkCozulen.Checked)
            chkTumu.Checked = true;
        Yenile();
        SatiraGit(viewVaka, form.KayitId);
    });

    private void btnVakaDuzenle_ItemClick(object sender, ItemClickEventArgs e) => Calistir(VakaDuzenle);

    private void VakaDuzenle()
    {
        var satir = SeciliSatir<VakaSatiri>(viewVaka, "vaka");
        var vaka = _buro.Vakalar.Getir(satir.Id);
        if (!vaka.AcikMi)
            throw new KapaliVakaException(vaka.Baslik, "düzenleme");

        using var form = new VakaForm(_buro, vaka);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnVakaSil_ItemClick(object sender, ItemClickEventArgs e) => Calistir(() =>
    {
        var satir = SeciliSatir<VakaSatiri>(viewVaka, "vaka");
        if (!Mesaj.OnayAl($"\"{satir.Baslik}\" vakası {satir.SupheliSayisi} şüphelisi ve " +
                          $"{satir.DelilSayisi} deliliyle birlikte kalıcı olarak silinecek.\n\nDevam edilsin mi?"))
            return;

        _buro.Vakalar.Sil(satir.Id);
        Yenile();
    });

    private void viewVaka_DoubleClick(object sender, EventArgs e)
    {
        if (SatiraTiklandi(viewVaka, e))
            Calistir(VakaDuzenle);
    }

    // ---------- Dedektif işlemleri ----------

    private void btnDedektifYeni_ItemClick(object sender, ItemClickEventArgs e) => Calistir(() =>
    {
        using var form = new DedektifForm(_buro.Dedektifler);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        Yenile();
        SatiraGit(viewDedektif, form.KayitId);
    });

    private void btnDedektifDuzenle_ItemClick(object sender, ItemClickEventArgs e) => Calistir(DedektifDuzenle);

    private void DedektifDuzenle()
    {
        var satir = SeciliSatir<DedektifSatiri>(viewDedektif, "dedektif");
        using var form = new DedektifForm(_buro.Dedektifler, _buro.Dedektifler.Getir(satir.Id));
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnDedektifSil_ItemClick(object sender, ItemClickEventArgs e) => Calistir(() =>
    {
        var satir = SeciliSatir<DedektifSatiri>(viewDedektif, "dedektif");
        if (!Mesaj.OnayAl($"{satir.TamAd} adlı dedektif kalıcı olarak silinecek.\n\nDevam edilsin mi?"))
            return;

        _buro.Dedektifler.Sil(satir.Id);
        Yenile();
    });

    private void viewDedektif_DoubleClick(object sender, EventArgs e)
    {
        if (SatiraTiklandi(viewDedektif, e))
            Calistir(DedektifDuzenle);
    }

    // ---------- Yardımcılar ----------

    private static T SeciliSatir<T>(GridView view, string kayitTuru) where T : class =>
        view.GetFocusedRow() as T ?? throw new GecersizIslemException($"Önce listeden bir {kayitTuru} seçin.");

    /// <summary>Çift tıklamanın sütun başlığına veya boş alana değil, bir satıra yapıldığını denetler.</summary>
    private static bool SatiraTiklandi(GridView view, EventArgs e) =>
        e is DXMouseEventArgs fare && view.CalcHitInfo(fare.Location).InRow;

    /// <summary>İşlemi çalıştırır; hata olursa uygulama kapanmaz, kullanıcıya mesaj gösterilir.</summary>
    private static void Calistir(Action islem)
    {
        try
        {
            islem();
        }
        catch (Exception hata)
        {
            Mesaj.HataGoster(hata);
        }
    }
}
