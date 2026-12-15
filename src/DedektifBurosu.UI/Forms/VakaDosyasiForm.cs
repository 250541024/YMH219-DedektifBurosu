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
/// Bir vakanın dosyası: üstte şüpheliler ve şüphe yüzdeleri, altta deliller.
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
        viewSupheli.BosListeYazisiGoster();
        viewDelil.BosListeYazisiGoster();
        _servis = servis;
        _asistanOlustur = asistanOlustur;
        _vaka = servis.Getir(vakaId);
        _yuzdeSirasi = colSupheliSupheYuzdesi.VisibleIndex;
        _puanSirasi = colDelilPuan.VisibleIndex;
        Goster();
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
            null => _vaka.BulmacaMi ? "   |   EĞİTİM VAKASI — satırlara çift tıklayarak okuyun" : ""
        };
        lblBilgi.Text = $"{_vaka.Tur.GorunenAd()}   |   Açılış: {_vaka.AcilisTarihi:dd.MM.yyyy}   |   " +
                        $"Dedektif: {_vaka.Dedektif?.TamAd ?? "Atanmadı"}   |   Durum: {_vaka.Durum.GorunenAd()}" +
                        (_vaka.SucluSupheli is null ? "" : $"   |   Suçlu: {_vaka.SucluSupheli.TamAd}") + sonuc;

        SutunGoster(colSupheliSupheYuzdesi, _yuzdeSirasi, !YuzdelerGizli);
        SutunGoster(colDelilPuan, _puanSirasi, !YuzdelerGizli);

        var supheliler = YuzdelerGizli ? _vaka.Supheliler.OrderBy(s => s.TamAd)
                                       : _vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi);
        viewSupheli.Doldur(supheliler.Select(s => new SupheliSatiri(s)).ToList());
        viewDelil.Doldur(_vaka.Deliller.OrderBy(d => d.BulunmaTarihi)
            .Select(d => new DelilSatiri(d)).ToList());

        // Sorgu soruları yalnızca okur; kapalı vakada da kullanılabilir.
        btnSupheliYeni.Enabled = btnSupheliDuzenle.Enabled = btnSupheliSil.Enabled = _vaka.AcikMi && !_vaka.BulmacaMi;
        // Eğitim vakası sabit bir senaryodur; şüpheliler sorgulanmaz, ifadeleri dosyadadır.
        btnSorgu.Visible = !_vaka.BulmacaMi;
        pnlDelilButon.Enabled = btnVakaKapat.Enabled = _vaka.AcikMi;
        btnDelilYeni.Enabled = btnDelilDuzenle.Enabled = btnDelilSil.Enabled = !_vaka.BulmacaMi;
        btnVakaKapat.Text = _vaka.BulmacaMi ? "Suçluyu Seç" : "Vakayı Kapat";
        btnBulmaca.Visible = OkumaButonuVar;
        btnBulmaca.Text = _vaka.CozumGorunurMu ? "Çözüm" : "Olay Anlatımı";
        btnRapor.Text = _vaka.AcikMi ? "Ara Rapor" : "Kapanış Raporu";
        SahteButonunuAyarla();
        BasligiSigdir();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        // Form kurulurken de çağrılır; o sırada vaka henüz yüklenmemiştir.
        if (_vaka is not null)
            BasligiSigdir();
    }

    /// <summary>Uzun başlık sağdaki butonların altında kalmasın diye yazı boyutu küçültülür.</summary>
    private void BasligiSigdir()
    {
        // Form ekranda değilken Visible her zaman false döner; bu yüzden en soldaki buton hesaplanır.
        int sag = OkumaButonuVar ? btnBulmaca.Left : btnAsistan.Left;
        int genislik = sag - lblBaslik.Padding.Left - 16;

        float boyut = 18;
        while (boyut > 10 && TextRenderer.MeasureText(lblBaslik.Text,
                   new Font(lblBaslik.Appearance.Font.FontFamily, boyut, FontStyle.Bold)).Width > genislik)
            boyut -= 1;
        if (Math.Abs(lblBaslik.Appearance.Font.Size - boyut) > 0.1)
            lblBaslik.Appearance.Font = new Font(lblBaslik.Appearance.Font.FontFamily, boyut, FontStyle.Bold);
    }

    private static void SutunGoster(DevExpress.XtraGrid.Columns.GridColumn sutun, int sira, bool gorunsun)
    {
        if (sutun.Visible == gorunsun)
            return;
        sutun.Visible = gorunsun;
        if (gorunsun)
            sutun.VisibleIndex = sira;
    }

    /// <summary>Çubuk tam sayıya yuvarladığı için yüzde, ondalığıyla birlikte ayrıca yazılır.</summary>
    private void viewSupheli_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
    {
        if (e.Column == colSupheliSupheYuzdesi && e.Value is double yuzde)
            e.DisplayText = $"%{yuzde:0.0}";
    }

    private void viewDelil_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (viewDelil.GetRow(e.RowHandle) is DelilSatiri { SahteMi: true })
        {
            e.Appearance.ForeColor = Color.Gray;
            e.Appearance.FontStyleDelta = FontStyle.Strikeout;
        }
    }

    private void viewDelil_FocusedRowObjectChanged(object sender, FocusedRowObjectChangedEventArgs e) =>
        SahteButonunuAyarla();

    private void SahteButonunuAyarla() =>
        btnSahte.Text = viewDelil.GetFocusedRow() is DelilSatiri { SahteMi: true } ? "Sahte Değil" : "Sahte İşaretle";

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

    // ---------- Şüpheli işlemleri ----------

    /// <summary>Seçili şüpheli için yapay zekaya sorgu soruları hazırlatır.</summary>
    private void btnSorgu_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        var satir = viewSupheli.SeciliSatir<SupheliSatiri>("şüpheli");
        using var form = new VakaAsistaniForm(_asistanOlustur(_vaka.Id), _vaka.Baslik, satir.TamAd);
        form.ShowDialog(this);
    });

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

    /// <summary>Açık normal vakada düzenleme, bulmacada veya kapalı vakada okuma penceresi açılır.</summary>
    private void viewSupheli_DoubleClick(object sender, EventArgs e)
    {
        if (!viewSupheli.SatiraTiklandi(e))
            return;
        if (_vaka.AcikMi && !_vaka.BulmacaMi)
            Mesaj.Calistir(SupheliDuzenle);
        else
            Mesaj.Calistir(() => BulmacaGosterici.SupheliGoster(this,
                _vaka.Supheliler.First(s => s.Id == viewSupheli.SeciliSatir<SupheliSatiri>("şüpheli").Id)));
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
        if (!viewDelil.SatiraTiklandi(e))
            return;
        if (_vaka.AcikMi && !_vaka.BulmacaMi)
            Mesaj.Calistir(DelilDuzenle);
        else
            Mesaj.Calistir(() => BulmacaGosterici.DelilGoster(this,
                _vaka.Deliller.First(d => d.Id == viewDelil.SeciliSatir<DelilSatiri>("delil").Id)));
    }
}
