using System.IO;
using DedektifBurosu.Business;
using DedektifBurosu.Business.IceAktarma;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.UI.Modeller;
using DedektifBurosu.UI.Raporlar;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Büronun ana ekranı: soldaki menüden büro vakaları, eğitim vakaları, ekipler
/// veya dedektifler seçilir. Vakaya çift tıklanınca dosyası, ekibe veya dedektife çift tıklanınca düzenleme formu açılır.
/// </summary>
public partial class AnaForm : XtraForm
{
    private readonly BuroYonetimi _buro;

    public AnaForm(BuroYonetimi buro)
    {
        InitializeComponent();
        this.ProgramIkonu();
        _buro = buro;
        viewVaka.BosListeYazisiGoster(BosVakaYazisi);
        viewEkip.BosListeYazisiGoster(() => viewEkip.FindFilterText != "" ? "Aramaya uyan ekip yok." : "Henüz ekip yok. \"Yeni Ekip\" ile ilk ekibi kurun.");
        viewDedektif.BosListeYazisiGoster(() => "Dedektif bulunamadı.");
        btnVakaYeni.AnaButon();
        btnEkipYeni.AnaButon();
        btnDedektifYeni.AnaButon();
        chkTumu.SuzgecButonu();
        chkAcik.SuzgecButonu();
        chkCozulen.SuzgecButonu();
        Renklendir();
        tglKaranlik.IsOn = Tema.Karanlik;
        tglKaranlik.Toggled += tglKaranlik_Toggled;

        btnVakaDuzenle.ImageOptions.SvgImage = btnEkipDuzenle.ImageOptions.SvgImage = btnDedektifDuzenle.ImageOptions.SvgImage = Simgeler.Duzenle;
        btnVakaKapat.ImageOptions.SvgImage = Simgeler.VakaKapat;
        btnVakaRapor.ImageOptions.SvgImage = Simgeler.Rapor;
        btnVakaSil.ImageOptions.SvgImage = btnEkipSil.ImageOptions.SvgImage = btnDedektifSil.ImageOptions.SvgImage = Simgeler.Sil;
        btnVakaDuzenle.ShortcutKeyDisplayString = btnEkipDuzenle.ShortcutKeyDisplayString = btnDedektifDuzenle.ShortcutKeyDisplayString = "F2";
        btnVakaSil.ShortcutKeyDisplayString = btnEkipSil.ShortcutKeyDisplayString = btnDedektifSil.ShortcutKeyDisplayString = "Delete";
        btnVakaYeni.ToolTip = btnEkipYeni.ToolTip = btnDedektifYeni.ToolTip = btnBulmacaYukle.ToolTip = "Ctrl+N";
        araVaka.ToolTip = araEkip.ToolTip = araDedektif.ToolTip = "Ctrl+F";
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        gridEkip.ForceInitialize(); // bu listeler açılışta gizlidir, yine de hazır olsunlar
        gridDedektif.ForceInitialize();
        menu.SelectedElement = elmBuro;
        Mesaj.Calistir(Yenile);
    }

    // ---------- Karanlık mod ----------

    private void tglKaranlik_Toggled(object? sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        Tema.ModuDegistir(tglKaranlik.IsOn);
        Renklendir();
        TemaTercihi.Kaydet(tglKaranlik.IsOn);
    });

    /// <summary>Temadan gelmeyen kendi renklerimiz; mod değişince yeniden verilir.</summary>
    private void Renklendir()
    {
        viewVaka.SadeGorunum();
        viewEkip.SadeGorunum();
        viewDedektif.SadeGorunum();
        lblOzet.ForeColor = Tema.IkincilYazi;
        MenuRenkleri();
    }

    // ---------- Sol menü ----------

    private bool EgitimSayfasi => menu.SelectedElement == elmEgitim;
    private bool EkipSayfasi => menu.SelectedElement == elmEkipler;
    private bool DedektifSayfasi => menu.SelectedElement == elmDedektifler;

    private void MenuRenkleri()
    {
        pnlMenu.BackColor = lblMarka.BackColor = tglKaranlik.BackColor = Tema.MenuZemini;
        tglKaranlik.ForeColor = Tema.MenuYazisi;
        lblMarka.ForeColor = Color.White;
        menu.Appearance.AccordionControl.BackColor = Tema.MenuZemini;
        var yazilar = menu.Appearance.Item;
        yazilar.Normal.ForeColor = Tema.MenuYazisi;
        yazilar.Hovered.ForeColor = yazilar.Pressed.ForeColor = Color.White;
        yazilar.Hovered.BackColor = yazilar.Pressed.BackColor = Tema.MenuSecili;
    }

    private void menu_SelectedElementChanged(object sender, SelectedElementChangedEventArgs e)
    {
        if (_buro is not null)
            Mesaj.Calistir(Yenile);
    }

    /// <summary>Başlığı, özeti ve butonları seçili sayfaya göre ayarlar.</summary>
    private void SayfayiGoster()
    {
        BuroOzeti ozet = _buro.OzetGetir();
        lblSayfa.Text = menu.SelectedElement?.Text;
        lblOzet.Text = EkipSayfasi ? $"{ozet.Ekip} ekip; büro vakalarını ekipler soruşturur"
                     : DedektifSayfasi ? $"{ozet.Dedektif} dedektif görev yapıyor"
                     : EgitimSayfasi ? $"{ozet.EgitimVaka} vaka, çözümü önceden bilinen alıştırmalar"
                     : $"{ozet.AcikVaka} açık, {ozet.CozulenVaka} çözülen vaka";

        bool vakaSayfasi = !EkipSayfasi && !DedektifSayfasi;
        pnlVakalar.Visible = vakaSayfasi;
        pnlEkipler.Visible = EkipSayfasi;
        pnlDedektifler.Visible = DedektifSayfasi;
        btnVakaYeni.Visible = chkTumu.Visible = chkAcik.Visible = chkCozulen.Visible = vakaSayfasi && !EgitimSayfasi;
        btnBulmacaYukle.Visible = btnExcel.Visible = vakaSayfasi;
        btnBulmacaYukle.AnaButon(EgitimSayfasi); // eğitim vakaları yalnızca dosyadan gelir
        btnEkipYeni.Visible = EkipSayfasi;
        btnDedektifYeni.Visible = DedektifSayfasi;

        // Eğitim vakası tek satırda görünür; ekip ve sorumlu yerine kaç dedektifin çözdüğü yazar.
        GridColumn[] sutunlar = EgitimSayfasi
            ? [colVakaBaslik, colVakaTur, colVakaAcilisTarihi, colVakaSupheliSayisi, colVakaDelilSayisi, colVakaCozen, colVakaBasarili, colVakaDurum]
            : [colVakaBaslik, colVakaTur, colVakaAcilisTarihi, colVakaEkip, colVakaDedektif, colVakaSupheliSayisi, colVakaDelilSayisi, colVakaDurum];
        foreach (GridColumn sutun in viewVaka.Columns)
            sutun.VisibleIndex = -1;
        for (int i = 0; i < sutunlar.Length; i++)
            sutunlar[i].VisibleIndex = i;
        colVakaDedektif.Caption = "Sorumlu";
        araVaka.Properties.NullValuePrompt = EgitimSayfasi ? "Vaka, tür veya durum ara" : "Vaka, tür, ekip veya durum ara";
    }

    // ---------- Listeleme ----------

    /// <summary>Sayfayı ve listeleri veritabanından yeniden okur, seçili satırları korur.</summary>
    private void Yenile()
    {
        SayfayiGoster();
        VakalariYenile();
        viewEkip.Doldur(_buro.Ekipler.HepsiniGetir().ConvertAll(e => new EkipSatiri(e)));
        viewDedektif.Doldur(_buro.Dedektifler.HepsiniGetir().ConvertAll(d => new DedektifSatiri(d)));
    }

    private void VakalariYenile()
    {
        if (EgitimSayfasi)
        {
            // Aynı eğitim vakasını çözen her dedektifin kopyası tek satırda toplanır.
            var denemeler = _buro.Vakalar.HepsiniGetir().Where(v => v.BulmacaMi).ToList();
            var satirlar = denemeler.GroupBy(v => v.Baslik).Select(g => new VakaSatiri(g.ToList())).ToList();
            lblOzet.Text = $"{satirlar.Count} vaka, {denemeler.Count} çözüm denemesi";
            viewVaka.Doldur(satirlar);
            return;
        }

        var vakalar = chkAcik.Checked ? _buro.Vakalar.DurumaGoreGetir(VakaDurumu.Acik)
                    : chkCozulen.Checked ? _buro.Vakalar.DurumaGoreGetir(VakaDurumu.Kapali)
                    : _buro.Vakalar.HepsiniGetir();

        // Büro vakaları ile eğitim vakaları ayrı listelenir; ikisi birbirine karışmaz.
        viewVaka.Doldur(vakalar.Where(v => v.BulmacaMi == EgitimSayfasi).Select(v => new VakaSatiri(v)).ToList());
    }

    private string BosVakaYazisi() =>
        viewVaka.RowCount == 0 && (viewVaka.FindFilterText != "" || (!EgitimSayfasi && !chkTumu.Checked)) ? "Arama veya süzgece uyan vaka yok."
        : EgitimSayfasi ? "Henüz eğitim vakası yok. \"Vaka Yükle\" ile bir vaka dosyası seçin."
        : "Henüz vaka yok. \"Yeni Vaka\" ile ilk dosyayı açın.";

    private void VakaFiltresi_CheckedChanged(object sender, EventArgs e)
    {
        // Seçim değişince olay hem bırakılan hem seçilen buton için gelir; seçilen yeterli.
        // Form kurulurken de gelir, o sırada _buro henüz atanmamıştır.
        if (_buro is not null && sender is CheckButton { Checked: true })
            Mesaj.Calistir(VakalariYenile);
    }

    private void viewVaka_RowCellStyle(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column == colVakaDurum && viewVaka.GetRow(e.RowHandle) is VakaSatiri satir)
        {
            e.Appearance.ForeColor = satir.AcikMi ? Tema.AcikVaka : Tema.CozulenVaka;
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
    }

    // ---------- Vaka işlemleri ----------

    private void btnVakaYeni_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        if (_buro.OzetGetir().Ekip == 0)
            throw new GecersizIslemException("Vaka açmak için önce bir ekip kurun.");

        using var form = new VakaForm(_buro);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        // Yeni vaka açık bir büro vakasıdır; listede görünmesi için gerekirse liste değiştirilir.
        if (chkCozulen.Checked)
            chkTumu.Checked = true;
        araVaka.ClearFilter(); // arama kutusundaki yazı yeni vakayı gizlemesin
        menu.SelectedElement = elmBuro;
        Yenile();
        viewVaka.SatiraGit(form.KayitId);
    });

    private void btnVakaDosya_Click(object sender, EventArgs e) => Mesaj.Calistir(DosyayiAc);

    /// <summary>
    /// Vakanın şüpheli ve delillerini gösteren dosyayı açar; kapalı vakada salt okunurdur.
    /// Eğitim vakasında önce vakayı kimlerin çözdüğü gösterilir.
    /// </summary>
    private void DosyayiAc()
    {
        var satir = viewVaka.SeciliSatir<VakaSatiri>("vaka");
        if (!EgitimSayfasi)
        {
            DosyayiAc(satir.Id);
            return;
        }

        using var form = new EgitimVakasiForm(_buro, satir.Baslik);
        form.ShowDialog(this);
        Yenile();
    }

    private void DosyayiAc(int vakaId, bool olayAnlatiminiGoster = false)
    {
        using var form = new VakaDosyasiForm(_buro.Vakalar, _buro.AsistanOlustur, vakaId, olayAnlatiminiGoster);
        form.ShowDialog(this);
        Yenile();
    }

    /// <summary>
    /// JSON dosyasından vaka yükler (dışarıdan vaka alma). Dosyada çözüm varsa vaka bir eğitim
    /// vakası olur ve onu çözecek dedektif, yoksa soruşturacak ekip sorulur. Yüklenen vakanın
    /// dosyası olay anlatımıyla birlikte hemen açılır.
    /// </summary>
    private void btnBulmacaYukle_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Vaka Dosyası Seç",
            Filter = "Vaka dosyası (*.json)|*.json",
            InitialDirectory = Path.Combine(AppContext.BaseDirectory, "VakaDosyalari")
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        string json = File.ReadAllText(dialog.FileName);

        // Aynı büro vakası yanlışlıkla iki kez yüklenmesin; isteyen yine de yeni bir kopya yükleyebilir.
        // Eğitim vakasını ise her dedektif ayrı ayrı çözer, o yüzden tekrar yüklenmesi olağandır.
        var dosya = VakaDosyasi.Oku(json);
        bool egitim = dosya.Cozum is not null;
        string? baslik = dosya.Baslik?.Trim();
        if (!egitim && _buro.Vakalar.HepsiniGetir().Any(v => v.Baslik == baslik) &&
            !Mesaj.OnayAl($"\"{baslik}\" vakası listede zaten var.\n\nYine de yeni bir kopyası yüklensin mi?"))
            return;

        if ((egitim ? DedektifSor() : EkipSor()) is not int atananId)
            return;

        int vakaId = _buro.Vakalar.VakaYukle(json, atananId);
        if (chkCozulen.Checked)
            chkTumu.Checked = true;
        // Yüklenen vaka kendi listesinde gösterilir: çözümlü dosya eğitim, çözümsüz dosya büro vakası.
        araVaka.ClearFilter();
        menu.SelectedElement = egitim ? elmEgitim : elmBuro;
        Yenile();
        viewVaka.SatiraGit(vakaId);
        DosyayiAc(vakaId, olayAnlatiminiGoster: true);
    });

    private int? DedektifSor() =>
        VakaKimeVerilsin("Eğitim vakasını hangi dedektif çözecek?", _buro.Dedektifler.Secenekler(), viewDedektif.GetFocusedRowCellValue("Id"));

    private int? EkipSor() =>
        VakaKimeVerilsin("Vakayı hangi ekip soruşturacak?", _buro.Ekipler.Secenekler(), viewEkip.GetFocusedRowCellValue("Id"));

    /// <summary>Yüklenen vakanın kime verileceğini sorar; vazgeçilirse boş döner.</summary>
    private int? VakaKimeVerilsin(string soru, List<Secenek<int>> secenekler, object? seciliGelen)
    {
        if (secenekler.Count == 0)
            throw new GecersizIslemException("Vakayı verecek kimse yok; önce Ekipler veya Dedektifler sayfasından kayıt ekleyin.");

        var kutu = new LookUpEdit();
        kutu.Doldur(secenekler);
        return XtraInputBox.Show(new XtraInputBoxArgs
        {
            Owner = this,
            Caption = "Vaka Yükle",
            Prompt = soru,
            Editor = kutu,
            DefaultResponse = seciliGelen
        }) as int?;
    }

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
    private void btnExcel_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        if (viewVaka.DataRowCount == 0)
            throw new GecersizIslemException("Listede aktarılacak vaka yok.");

        string tur = EgitimSayfasi ? "Eğitim Vakaları" : "Büro Vakaları";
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
        if (EgitimSayfasi) // eğitim vakası sabit bir senaryodur, düzenlenmez
        {
            DosyayiAc();
            return;
        }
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
        if (EgitimSayfasi)
        {
            var denemeler = _buro.Vakalar.EgitimDenemeleri(satir.Baslik);
            if (!Mesaj.OnayAl($"\"{satir.Baslik}\" eğitim vakası {denemeler.Count} çözüm denemesiyle birlikte " +
                              "kalıcı olarak silinecek.\n\nDevam edilsin mi?"))
                return;
            foreach (var deneme in denemeler)
                _buro.Vakalar.Sil(deneme.Id);
            Yenile();
            return;
        }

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

    private void viewVaka_KeyDown(object sender, KeyEventArgs e)
    {
        if (viewVaka.DataRowCount == 0)
            return;
        switch (e.KeyCode)
        {
            case Keys.Enter: Mesaj.Calistir(DosyayiAc); break;
            case Keys.F2: Mesaj.Calistir(VakaDuzenle); break;
            case Keys.Delete: btnVakaSil.PerformClick(); break;
        }
    }

    private void viewEkip_KeyDown(object sender, KeyEventArgs e)
    {
        if (viewEkip.DataRowCount == 0)
            return;
        if (e.KeyCode is Keys.Enter or Keys.F2)
            Mesaj.Calistir(EkipDuzenle);
        else if (e.KeyCode == Keys.Delete)
            btnEkipSil.PerformClick();
    }

    private void viewDedektif_KeyDown(object sender, KeyEventArgs e)
    {
        if (viewDedektif.DataRowCount == 0)
            return;
        if (e.KeyCode is Keys.Enter or Keys.F2)
            Mesaj.Calistir(DedektifDuzenle);
        else if (e.KeyCode == Keys.Delete)
            btnDedektifSil.PerformClick();
    }

    /// <summary>Her sayfada çalışan kısayollar: Ctrl+N yeni kayıt, Ctrl+F arama.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Control | Keys.N:
                (DedektifSayfasi ? btnDedektifYeni : EkipSayfasi ? btnEkipYeni : EgitimSayfasi ? btnBulmacaYukle : btnVakaYeni).PerformClick();
                return true;
            case Keys.Control | Keys.F:
                (DedektifSayfasi ? araDedektif : EkipSayfasi ? araEkip : araVaka).Focus();
                return true;
            default:
                return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    /// <summary>Kapalı vaka düzenlenemez ve yeniden kapatılamaz; menüde bu seçenekler görünmez.</summary>
    private void popupVaka_BeforePopup(object sender, System.ComponentModel.CancelEventArgs e)
    {
        var satir = viewVaka.GetFocusedRow() as VakaSatiri;
        // Eğitim satırı birden çok denemeyi toplar; çözme ve yazdırma denemenin kendi dosyasından yapılır.
        btnVakaDuzenle.Visibility = btnVakaKapat.Visibility = satir is { AcikMi: true } && !EgitimSayfasi ? BarItemVisibility.Always : BarItemVisibility.Never;
        btnVakaRapor.Visibility = EgitimSayfasi ? BarItemVisibility.Never : BarItemVisibility.Always;
        btnVakaRapor.Enabled = btnVakaSil.Enabled = satir is not null;
    }

    /// <summary>Satıra sağ tıklanınca "İşlemler" menüsü açılır.</summary>
    private void viewVaka_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
    {
        if (e.HitInfo.InRow)
            popupVaka.ShowPopup(MousePosition);
    }

    private void viewEkip_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
    {
        if (e.HitInfo.InRow)
            popupEkip.ShowPopup(MousePosition);
    }

    private void viewDedektif_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
    {
        if (e.HitInfo.InRow)
            popupDedektif.ShowPopup(MousePosition);
    }

    // ---------- Ekip işlemleri ----------

    private void btnEkipYeni_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new EkipForm(_buro);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;

        araEkip.ClearFilter();
        Yenile();
        viewEkip.SatiraGit(form.KayitId);
    });

    private void btnEkipDuzenle_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(EkipDuzenle);

    private void EkipDuzenle()
    {
        var satir = viewEkip.SeciliSatir<EkipSatiri>("ekip");
        using var form = new EkipForm(_buro, _buro.Ekipler.Getir(satir.Id));
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnEkipSil_ItemClick(object sender, ItemClickEventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewEkip.SeciliSatir<EkipSatiri>("ekip");
        if (!Mesaj.OnayAl($"{satir.Ad} ekibi kalıcı olarak silinecek; üyeleri büroda ekipsiz kalacak.\n\nDevam edilsin mi?"))
            return;

        _buro.Ekipler.Sil(satir.Id);
        Yenile();
    });

    private void viewEkip_DoubleClick(object sender, EventArgs e)
    {
        if (viewEkip.SatiraTiklandi(e))
            Mesaj.Calistir(EkipDuzenle);
    }

    // ---------- Dedektif işlemleri ----------

    private void btnDedektifYeni_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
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

    private void btnDedektifRapor_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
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
