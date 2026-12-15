using System.IO;
using DedektifBurosu.Business;
using DedektifBurosu.Business.IceAktarma;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.UI.Modeller;
using DedektifBurosu.UI.Raporlar;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Columns;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Büronun ana paneli: solda vakalar, sağda dedektifler listelenir.
/// Vakaya çift tıklanınca dosyası, dedektife çift tıklanınca düzenleme formu açılır.
/// </summary>
public partial class AnaForm : RibbonForm
{
    private readonly BuroYonetimi _buro;

    public AnaForm(BuroYonetimi buro)
    {
        InitializeComponent();
        viewVaka.BosListeYazisiGoster();
        viewDedektif.BosListeYazisiGoster();
        _buro = buro;

        btnVakaDosya.ImageOptions.SvgImage = Simgeler.VakaDosyasi;
        btnVakaYeni.ImageOptions.SvgImage = Simgeler.YeniVaka;
        btnDedektifYeni.ImageOptions.SvgImage = Simgeler.YeniDedektif;
        btnVakaDuzenle.ImageOptions.SvgImage = btnDedektifDuzenle.ImageOptions.SvgImage = Simgeler.Duzenle;
        btnVakaKapat.ImageOptions.SvgImage = Simgeler.VakaKapat;
        btnVakaRapor.ImageOptions.SvgImage = btnDedektifRapor.ImageOptions.SvgImage = Simgeler.Rapor;
        btnExcel.ImageOptions.SvgImage = Simgeler.Excel;
        btnBulmacaYukle.ImageOptions.SvgImage = Simgeler.Bulmaca;
        btnVakaSil.ImageOptions.SvgImage = btnDedektifSil.ImageOptions.SvgImage = Simgeler.Sil;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Mesaj.Calistir(Yenile);
    }

    // ---------- Listeleme ----------

    /// <summary>Listeleri ve durum çubuğunu veritabanından yeniden okur, seçili satırları korur.</summary>
    private void Yenile()
    {
        VakalariYenile();
        viewDedektif.Doldur(_buro.Dedektifler.HepsiniGetir().ConvertAll(d => new DedektifSatiri(d)));

        BuroOzeti ozet = _buro.OzetGetir();
        barStaticDurum.Caption =
            $"Açık vaka: {ozet.AcikVaka}   |   Çözülen vaka: {ozet.CozulenVaka}   |   " +
            $"Eğitim vakası: {ozet.EgitimVaka}   |   Dedektif: {ozet.Dedektif}";
    }

    private void VakalariYenile()
    {
        var vakalar = chkAcik.Checked ? _buro.Vakalar.DurumaGoreGetir(VakaDurumu.Acik)
                    : chkCozulen.Checked ? _buro.Vakalar.DurumaGoreGetir(VakaDurumu.Kapali)
                    : _buro.Vakalar.HepsiniGetir();

        // Büro vakaları ile eğitim vakaları ayrı listelenir; ikisi birbirine karışmaz.
        bool egitim = chkEgitim.Checked;
        viewVaka.Doldur(vakalar.Where(v => v.BulmacaMi == egitim).Select(v => new VakaSatiri(v)).ToList());
        DedektifSutunlariniAyarla(egitim);
    }

    /// <summary>
    /// Dedektif listesi seçili vaka türüne uyar: büro görünümünde açık/kapattığı gerçek vakalar,
    /// eğitim görünümünde verilen eğitim vakaları ve kaçının doğru çözüldüğü gösterilir.
    /// </summary>
    private void DedektifSutunlariniAyarla(bool egitim)
    {
        grpDedektifler.Text = egitim ? "Dedektifler — eğitim durumu" : "Dedektifler";
        GridColumn[] buro = { colDedektifAcikVaka, colDedektifKapattigiVaka };
        GridColumn[] egitimSutunlari = { colDedektifEgitimVaka, colDedektifDogru, colDedektifYanlis };
        foreach (var sutun in egitim ? buro : egitimSutunlari)
            sutun.Visible = false;
        // Ad Soyad ve Rütbe her zaman başta kalır; sıra karışmasın diye hepsine yeniden sıra verilir.
        int sira = 0;
        foreach (var sutun in new[] { colDedektifTamAd, colDedektifRutbe }.Concat(egitim ? egitimSutunlari : buro))
            sutun.VisibleIndex = sira++;
    }

    private void VakaFiltresi_CheckedChanged(object sender, ItemClickEventArgs e)
    {
        // Seçim değişince olay hem bırakılan hem seçilen buton için gelir; seçilen yeterli.
        // Form kurulurken de gelir, o sırada _buro henüz atanmamıştır.
        if (_buro is not null && e.Item is BarCheckItem { Checked: true })
            Mesaj.Calistir(VakalariYenile);
    }

    private void viewVaka_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column == colVakaDurum && viewVaka.GetRow(e.RowHandle) is VakaSatiri satir)
        {
            e.Appearance.ForeColor = satir.AcikMi ? Color.Firebrick : Color.SeaGreen;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
    }

    // ---------- Vaka işlemleri ----------

    private void btnVakaYeni_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        if (viewDedektif.DataRowCount == 0)
            throw new GecersizIslemException("Vaka açmak için önce bir dedektif ekleyin.");

        using var form = new VakaForm(_buro);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        // Yeni vaka açık bir büro vakasıdır; listede görünmesi için gerekirse liste değiştirilir.
        if (chkCozulen.Checked)
            chkTumu.Checked = true;
        chkBuro.Checked = true;
        viewVaka.FindFilterText = ""; // arama kutusundaki yazı yeni vakayı gizlemesin
        Yenile();
        viewVaka.SatiraGit(form.KayitId);
    });

    private void btnVakaDosya_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(DosyayiAc);

    /// <summary>Vakanın şüpheli ve delillerini gösteren dosyayı açar; kapalı vakada salt okunurdur.</summary>
    private void DosyayiAc() => DosyayiAc(viewVaka.SeciliSatir<VakaSatiri>("vaka").Id);

    private void DosyayiAc(int vakaId, bool olayAnlatiminiGoster = false)
    {
        using var form = new VakaDosyasiForm(_buro.Vakalar, _buro.AsistanOlustur, vakaId, olayAnlatiminiGoster);
        form.ShowDialog(this);
        Yenile();
    }

    /// <summary>
    /// JSON dosyasından vaka yükler (dışarıdan vaka alma). Vaka sağdaki listede seçili dedektife
    /// atanır; yüklenen vakanın dosyası olay anlatımıyla birlikte hemen açılır. Dosyada çözüm
    /// varsa vaka bir eğitim vakası olur.
    /// </summary>
    private void btnBulmacaYukle_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        if (viewDedektif.DataRowCount == 0)
            throw new GecersizIslemException("Vaka yüklemek için önce bir dedektif ekleyin.");
        var dedektif = viewDedektif.SeciliSatir<DedektifSatiri>("dedektif (vakayı çözecek kişi)");

        using var dialog = new OpenFileDialog
        {
            Title = "Vaka Dosyası Seç",
            Filter = "Vaka dosyası (*.json)|*.json",
            InitialDirectory = Path.Combine(AppContext.BaseDirectory, "VakaDosyalari")
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        string json = File.ReadAllText(dialog.FileName);

        // Aynı vaka yanlışlıkla iki kez yüklenmesin; isteyen yine de yeni bir kopya yükleyebilir.
        string? baslik = VakaDosyasi.Oku(json).Baslik?.Trim();
        if (_buro.Vakalar.HepsiniGetir().Any(v => v.Baslik == baslik) &&
            !Mesaj.OnayAl($"\"{baslik}\" vakası listede zaten var.\n\nYine de yeni bir kopyası yüklensin mi?"))
            return;

        int vakaId = _buro.Vakalar.VakaYukle(json, dedektif.Id);
        if (chkCozulen.Checked)
            chkTumu.Checked = true;
        // Yüklenen vaka kendi listesinde gösterilir: çözümlü dosya eğitim, çözümsüz dosya büro vakası.
        if (_buro.Vakalar.Getir(vakaId).BulmacaMi)
            chkEgitim.Checked = true;
        else
            chkBuro.Checked = true;
        viewVaka.FindFilterText = "";
        Yenile();
        viewVaka.SatiraGit(vakaId);
        DosyayiAc(vakaId, olayAnlatiminiGoster: true);
    });

    private void btnVakaKapat_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewVaka.SeciliSatir<VakaSatiri>("vaka");
        using var form = new VakaKapatForm(_buro.Vakalar, _buro.Vakalar.Getir(satir.Id));
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Yenile();
        BulmacaGosterici.SonucuGoster(this, _buro.Vakalar.Getir(satir.Id));
    });

    private void btnVakaRapor_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewVaka.SeciliSatir<VakaSatiri>("vaka");
        RaporGosterici.Goster(new VakaRaporu(_buro.Vakalar.Getir(satir.Id)));
    });

    /// <summary>Listede o an görünen vakaları (arama ve filtreler uygulanmış haliyle) Excel dosyasına yazar.</summary>
    private void btnExcel_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        if (viewVaka.DataRowCount == 0)
            throw new GecersizIslemException("Listede aktarılacak vaka yok.");

        string tur = chkEgitim.Checked ? "Eğitim Vakaları" : "Büro Vakaları";
        using var dialog = new SaveFileDialog
        {
            Title = "Excel'e Aktar",
            Filter = "Excel dosyası (*.xlsx)|*.xlsx",
            FileName = $"{tur} {DateTime.Today:yyyy-MM-dd}.xlsx"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        viewVaka.ExceleYaz(dialog.FileName, tur);
        Mesaj.BilgiGoster($"{viewVaka.DataRowCount} vaka Excel dosyasına aktarıldı.\n\n{dialog.FileName}");
    });

    private void btnVakaDuzenle_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(VakaDuzenle);

    private void VakaDuzenle()
    {
        var satir = viewVaka.SeciliSatir<VakaSatiri>("vaka");
        var vaka = _buro.Vakalar.Getir(satir.Id);
        if (!vaka.AcikMi)
            throw new KapaliVakaException(vaka.Baslik, "düzenleme");

        using var form = new VakaForm(_buro, vaka);
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnVakaSil_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewVaka.SeciliSatir<VakaSatiri>("vaka");
        if (!Mesaj.OnayAl($"\"{satir.Baslik}\" vakası {satir.SupheliSayisi} şüphelisi ve " +
                          $"{satir.DelilSayisi} deliliyle birlikte kalıcı olarak silinecek.\n\nDevam edilsin mi?"))
            return;

        _buro.Vakalar.Sil(satir.Id);
        Yenile();
    });

    private void viewVaka_DoubleClick(object sender, EventArgs e)
    {
        if (viewVaka.SatiraTiklandi(e))
            Mesaj.Calistir(DosyayiAc);
    }

    // ---------- Dedektif işlemleri ----------

    private void btnDedektifYeni_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new DedektifForm(_buro.Dedektifler);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        Yenile();
        viewDedektif.SatiraGit(form.KayitId);
    });

    private void btnDedektifDuzenle_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(DedektifDuzenle);

    private void DedektifDuzenle()
    {
        var satir = viewDedektif.SeciliSatir<DedektifSatiri>("dedektif");
        using var form = new DedektifForm(_buro.Dedektifler, _buro.Dedektifler.Getir(satir.Id));
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnDedektifSil_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewDedektif.SeciliSatir<DedektifSatiri>("dedektif");
        if (!Mesaj.OnayAl($"{satir.TamAd} adlı dedektif kalıcı olarak silinecek.\n\nDevam edilsin mi?"))
            return;

        _buro.Dedektifler.Sil(satir.Id);
        Yenile();
    });

    private void btnDedektifRapor_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewDedektif.SeciliSatir<DedektifSatiri>("dedektif");
        RaporGosterici.Goster(new DedektifRaporu(_buro.Dedektifler.Getir(satir.Id)));
    });

    private void viewDedektif_DoubleClick(object sender, EventArgs e)
    {
        if (viewDedektif.SatiraTiklandi(e))
            Mesaj.Calistir(DedektifDuzenle);
    }
}
