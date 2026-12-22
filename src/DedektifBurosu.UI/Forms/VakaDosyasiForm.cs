using DedektifBurosu.Business.Servisler;
using DedektifBurosu.Business.YapayZeka;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.Modeller;
using DedektifBurosu.UI.Raporlar;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Bir vakanın dosyası: solda şüpheliler ve deliller, sağda seçili kaydın bütün ayrıntısı.
/// Kapanmış vakanın dosyası yalnızca okunabilir.
/// </summary>
public partial class VakaDosyasiForm : XtraForm
{
    private readonly VakaServisi _servis;
    private readonly Func<int, VakaAsistani> _asistanOlustur;
    private Vaka _vaka;

    /// <param name="asistanOlustur">Vaka numarasından yapay zeka asistanı oluşturan metot.</param>
    /// <param name="olayAnlatiminiGoster">Dosyadan yeni yüklenen vakada olay anlatımı açılışta gösterilir.</param>
    public VakaDosyasiForm(VakaServisi servis, Func<int, VakaAsistani> asistanOlustur, int vakaId,
                           bool olayAnlatiminiGoster = false)
    {
        _olayAnlatiminiGoster = olayAnlatiminiGoster;
        InitializeComponent();
        this.ProgramIkonu();
        this.GeriButonu(pnlUst);
        lblBaslik.BasligiSigdir();
        viewSupheli.SadeGorunum();
        viewDelil.SadeGorunum();
        viewSupheli.BosListeYazisiGoster(() => "Henüz şüpheli eklenmedi.");
        viewDelil.BosListeYazisiGoster(() => "Henüz delil eklenmedi.");
        btnVakaKapat.AnaButon();
        btnSupheliDuzenle.ToolTip = btnDelilDuzenle.ToolTip = "F2";
        btnSupheliSil.ToolTip = btnDelilSil.ToolTip = "Delete";
        lblBilgi.ForeColor = Tema.IkincilYazi;
        pnlDetay.BackColor = pnlDetayMetin.BackColor = lblDetayBaslik.BackColor =
            pnlSupheliButon.BackColor = pnlDelilButon.BackColor = Tema.AyrintiZemini;
        txtDetay.MetinRenkleri(Tema.AyrintiZemini);
        _servis = servis;
        _asistanOlustur = asistanOlustur;
        _vaka = servis.Getir(vakaId);
        _yuzdeSirasi = colSupheliSupheYuzdesi.VisibleIndex;
        _puanSirasi = colDelilPuan.VisibleIndex;
        Goster();
        // Sekme tuşuyla bir listeye geçilince ayrıntı da o listenin satırını gösterir.
        gridSupheli.Enter += (_, _) => AyrintiSec(delil: false);
        gridDelil.Enter += (_, _) => AyrintiSec(delil: true);
    }

    private readonly int _yuzdeSirasi;
    private readonly int _puanSirasi;

    /// <summary>Açık bir bulmacada yüzdeler ve puanlar gizlenir; oyuncu kendisi karar verir.</summary>
    private bool YuzdelerGizli => _vaka.BulmacaMi && _vaka.AcikMi;

    // ---------- Görüntüleme ----------

    private void Yenile()
    {
        _vaka = _servis.Getir(_vaka.Id);
        Goster();
    }

    private void Goster()
    {
        Text = $"Vaka Dosyası — {_vaka.Baslik}";
        lblBaslik.Text = _vaka.Baslik;
        string sonuc = _vaka.BulmacaDogruCozulduMu switch
        {
            true => "   |   Eğitim vakası: DOĞRU ÇÖZÜLDÜ",
            false => "   |   Eğitim vakası: YANLIŞ ÇÖZÜLDÜ",
            null => _vaka.BulmacaMi ? "   |   Eğitim vakası" : ""
        };
        lblBilgi.Text = $"{_vaka.Tur.GorunenAd()}   |   Açılış: {_vaka.AcilisTarihi:dd.MM.yyyy}   |   " +
                        $"{(_vaka.Ekip is null ? "" : $"Ekip: {_vaka.Ekip.Ad}   |   ")}" +
                        $"{(_vaka.BulmacaMi ? "Dedektif" : "Sorumlu")}: {_vaka.Dedektif?.TamAd ?? "Atanmadı"}   |   Durum: {_vaka.Durum.GorunenAd()}" +
                        (_vaka.SucluSupheli is null ? "" : $"   |   Suçlu: {_vaka.SucluSupheli.TamAd}") + sonuc;

        SutunGoster(colSupheliSupheYuzdesi, _yuzdeSirasi, !YuzdelerGizli);
        SutunGoster(colSupheliCubuk, _yuzdeSirasi + 1, !YuzdelerGizli);
        SutunGoster(colDelilPuan, _puanSirasi, !YuzdelerGizli);

        var supheliler = YuzdelerGizli ? _vaka.Supheliler.OrderBy(s => s.TamAd)
                                       : _vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi);
        _yukleniyor = true;
        viewSupheli.Doldur(supheliler.Select(s => new SupheliSatiri(s)).ToList());
        viewDelil.Doldur(_vaka.Deliller.OrderBy(d => d.BulunmaTarihi)
            .Select(d => new DelilSatiri(d)).ToList());
        _yukleniyor = false;

        // Kullanılamayan işlemler gri durmaz, hiç görünmez.
        // Eğitim vakası sabit bir senaryodur; düzenlenmez.
        btnSupheliYeni.Visible = btnSupheliDuzenle.Visible = btnSupheliSil.Visible =
            btnDelilYeni.Visible = btnDelilDuzenle.Visible = btnDelilSil.Visible = Duzenlenebilir;
        btnIfadeler.Visible = AyrintiMetni.Ifadeler(_vaka).Count > 0;
        // "Yeni Şüpheli" gizliyken onun yerine geçer.
        btnIfadeler.Left = (Duzenlenebilir ? btnSupheliYeni.Left - LogicalToDeviceUnits(8) : btnSupheliYeni.Right) - btnIfadeler.Width;
        btnSahte.Visible = btnVakaKapat.Visible = _vaka.AcikMi;
        btnVakaKapat.Text = _vaka.BulmacaMi ? "Suçluyu Seç" : "Vakayı Kapat";
        btnBulmaca.Visible = OkumaButonuVar;
        btnBulmaca.Text = _vaka.CozumGorunurMu ? "Çözüm" : "Olay Anlatımı";
        btnRapor.Text = _vaka.AcikMi ? "Ara Rapor" : "Kapanış Raporu";
        AyrintiyiGoster();
    }

    private bool Duzenlenebilir => _vaka.AcikMi && !_vaka.BulmacaMi;

    // ---------- Ayrıntı bölümü ----------

    private bool _delilSecili;  // ayrıntıda delil mi, şüpheli mi gösteriliyor
    private bool _yukleniyor;   // listeler dolarken gelen seçim olayları sayılmaz

    /// <summary>Son seçilen şüphelinin veya delilin bütün bilgilerini sağdaki bölüme yazar.</summary>
    private void AyrintiyiGoster()
    {
        var delil = _delilSecili && viewDelil.GetFocusedRow() is DelilSatiri d
            ? _vaka.Deliller.FirstOrDefault(x => x.Id == d.Id) : null;
        var supheli = delil is null && viewSupheli.GetFocusedRow() is SupheliSatiri s
            ? _vaka.Supheliler.FirstOrDefault(x => x.Id == s.Id) : null;

        // Yalnızca ayrıntısı gösterilen satır renkli kalır; iki liste birden seçili görünmez.
        SecimiGoster(viewDelil, delil is not null);
        SecimiGoster(viewSupheli, delil is null);
        pnlDelilButon.Visible = delil is not null;
        pnlSupheliButon.Visible = supheli is not null;
        btnSahte.Text = delil is { SahteMi: true } ? "Sahte Değil" : "Sahte İşaretle";
        lblDetayBaslik.Text = delil?.TurAdi ?? supheli?.TamAd ?? "Ayrıntı";
        txtDetay.BolumleriYaz(delil is not null ? AyrintiMetni.Delil(delil)
                            : supheli is not null ? AyrintiMetni.Supheli(supheli)
                            : [new("", "Bir şüpheli veya delil seçince bütün bilgileri burada görünür.")]);
    }

    private static void SecimiGoster(GridView view, bool gorunsun) =>
        view.OptionsSelection.EnableAppearanceFocusedRow = view.OptionsSelection.EnableAppearanceHideSelection = gorunsun;

    private void AyrintiSec(bool delil)
    {
        if (_yukleniyor)
            return;
        _delilSecili = delil;
        AyrintiyiGoster();
    }

    private void viewSupheli_FocusedRowObjectChanged(object sender, FocusedRowObjectChangedEventArgs e) => AyrintiSec(delil: false);
    private void viewDelil_FocusedRowObjectChanged(object sender, FocusedRowObjectChangedEventArgs e) => AyrintiSec(delil: true);

    // Zaten seçili olan satıra yeniden tıklanınca seçim değişmez; ayrıntı yine de o satıra geçer.
    private void viewSupheli_RowClick(object sender, RowClickEventArgs e) => AyrintiSec(delil: false);
    private void viewDelil_RowClick(object sender, RowClickEventArgs e) => AyrintiSec(delil: true);

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.Escape)
            return base.ProcessCmdKey(ref msg, keyData);
        Close();
        return true;
    }

    private static void SutunGoster(DevExpress.XtraGrid.Columns.GridColumn sutun, int sira, bool gorunsun)
    {
        if (sutun.Visible == gorunsun)
            return;
        sutun.Visible = gorunsun;
        if (gorunsun)
            sutun.VisibleIndex = sira;
    }

    /// <summary>Yüzde, çubuğun solundaki sütuna ondalığıyla yazılır.</summary>
    private void viewSupheli_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column == colSupheliSupheYuzdesi && e.Value is double yuzde)
            e.DisplayText = $"%{yuzde:0.0}";
    }

    private void viewDelil_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (viewDelil.GetRow(e.RowHandle) is DelilSatiri { SahteMi: true })
        {
            e.Appearance.ForeColor = Tema.IkincilYazi;
            e.Appearance.FontStyleDelta = FontStyle.Strikeout;
        }
    }

    // ---------- Vaka işlemleri ----------

    private void btnVakaKapat_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new VakaKapatForm(_servis, _vaka);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Yenile();
        BulmacaGosterici.SonucuGoster(this, _vaka);
    });

    /// <summary>Olay anlatımı olan vakada veya kapanmış eğitim vakasında okuma butonu görünür.</summary>
    private bool OkumaButonuVar => _vaka.OlayAnlatimi is not null || _vaka.CozumGorunurMu;

    /// <summary>Olay anlatımını, kapanmış eğitim vakasında ise çözümü gösterir.</summary>
    private void btnBulmaca_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        if (_vaka.CozumGorunurMu)
            BulmacaGosterici.SonucuGoster(this, _vaka);
        else
            BulmacaGosterici.OlayAnlatiminiGoster(this, _vaka);
    });

    private readonly bool _olayAnlatiminiGoster;

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_olayAnlatiminiGoster)
            BulmacaGosterici.OlayAnlatiminiGoster(this, _vaka);
    }

    private void btnAsistan_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new VakaAsistaniForm(_asistanOlustur(_vaka.Id), _vaka.Baslik);
        form.ShowDialog(this);
    });

    private void btnRapor_Click(object sender, EventArgs e) => Mesaj.Calistir(() => RaporGosterici.Goster(new VakaRaporu(_vaka)));

    /// <summary>Vakadaki bütün ifadeleri ve sorgu tutanaklarını tek pencerede gösterir.</summary>
    private void btnIfadeler_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new OkumaForm($"İfadeler ve Sorgular — {_vaka.Baslik}", "İfadeler ve Sorgular", AyrintiMetni.Ifadeler(_vaka));
        form.ShowDialog(this);
    });

    // ---------- Şüpheli işlemleri ----------

    private void btnSupheliYeni_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new SupheliForm(_servis, _vaka.Id);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Yenile();
        viewSupheli.SatiraGit(form.KayitId);
    });

    private void btnSupheliDuzenle_Click(object sender, EventArgs e) => Mesaj.Calistir(SupheliDuzenle);

    private void SupheliDuzenle()
    {
        var satir = viewSupheli.SeciliSatir<SupheliSatiri>("şüpheli");
        using var form = new SupheliForm(_servis, _vaka.Id, _vaka.Supheliler.First(s => s.Id == satir.Id));
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnSupheliSil_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewSupheli.SeciliSatir<SupheliSatiri>("şüpheli");
        string delilNotu = satir.DelilSayisi == 0 ? "" : $" Ona bağlı {satir.DelilSayisi} delil vakada ilişkisiz kalacak.";
        if (!Mesaj.OnayAl($"{satir.TamAd} adlı şüpheli silinecek.{delilNotu}\n\nDevam edilsin mi?"))
            return;
        _servis.SupheliSil(_vaka.Id, satir.Id);
        Yenile();
    });

    private void viewSupheli_DoubleClick(object sender, EventArgs e)
    {
        if (Duzenlenebilir && viewSupheli.SatiraTiklandi(e))
            Mesaj.Calistir(SupheliDuzenle);
    }

    private void viewSupheli_KeyDown(object sender, KeyEventArgs e)
    {
        if (Duzenlenebilir && viewSupheli.DataRowCount > 0)
            KisayolCalistir(e.KeyCode, btnSupheliDuzenle, btnSupheliSil);
    }

    private void viewDelil_KeyDown(object sender, KeyEventArgs e)
    {
        if (Duzenlenebilir && viewDelil.DataRowCount > 0)
            KisayolCalistir(e.KeyCode, btnDelilDuzenle, btnDelilSil);
    }

    /// <summary>Listelerde F2 düzenler, Delete siler.</summary>
    private static void KisayolCalistir(Keys tus, SimpleButton duzenle, SimpleButton sil)
    {
        if (tus == Keys.F2)
            duzenle.PerformClick();
        else if (tus == Keys.Delete)
            sil.PerformClick();
    }

    // ---------- Delil işlemleri ----------

    private void btnDelilYeni_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new DelilForm(_servis, _vaka);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Yenile();
        viewDelil.SatiraGit(form.KayitId);
    });

    private void btnDelilDuzenle_Click(object sender, EventArgs e) => Mesaj.Calistir(DelilDuzenle);

    private void DelilDuzenle()
    {
        var satir = viewDelil.SeciliSatir<DelilSatiri>("delil");
        using var form = new DelilForm(_servis, _vaka, _vaka.Deliller.First(d => d.Id == satir.Id));
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    }

    private void btnDelilSil_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewDelil.SeciliSatir<DelilSatiri>("delil");
        if (!Mesaj.OnayAl($"\"{satir.Aciklama}\" delili kalıcı olarak silinecek.\n\nDevam edilsin mi?"))
            return;
        _servis.DelilSil(_vaka.Id, satir.Id);
        Yenile();
    });

    /// <summary>Delili sahte işaretler veya işareti kaldırır; yüzdeler hemen yeniden hesaplanır.</summary>
    private void btnSahte_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewDelil.SeciliSatir<DelilSatiri>("delil");
        _vaka = _servis.DelilSahteIsaretle(_vaka.Id, satir.Id, !satir.SahteMi);
        Goster();
    });

    private void viewDelil_DoubleClick(object sender, EventArgs e)
    {
        if (Duzenlenebilir && viewDelil.SatiraTiklandi(e))
            Mesaj.Calistir(DelilDuzenle);
    }
}
