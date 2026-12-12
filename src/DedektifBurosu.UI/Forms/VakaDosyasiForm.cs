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
    public VakaDosyasiForm(VakaServisi servis, Func<int, VakaAsistani> asistanOlustur, int vakaId)
    {
        InitializeComponent();
        viewSupheli.BosListeYazisiGoster();
        viewDelil.BosListeYazisiGoster();
        _servis = servis;
        _asistanOlustur = asistanOlustur;
        _vaka = servis.Getir(vakaId);
        Goster();
    }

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
        lblBilgi.Text = $"{_vaka.Tur.GorunenAd()}   |   Açılış: {_vaka.AcilisTarihi:dd.MM.yyyy}   |   " +
                        $"Dedektif: {_vaka.Dedektif?.TamAd ?? "Atanmadı"}   |   Durum: {_vaka.Durum.GorunenAd()}" +
                        (_vaka.SucluSupheli is null ? "" : $"   |   Suçlu: {_vaka.SucluSupheli.TamAd}");

        viewSupheli.Doldur(_vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi)
            .Select(s => new SupheliSatiri(s)).ToList());
        viewDelil.Doldur(_vaka.Deliller.OrderBy(d => d.BulunmaTarihi)
            .Select(d => new DelilSatiri(d)).ToList());

        pnlSupheliButon.Enabled = pnlDelilButon.Enabled = btnVakaKapat.Enabled = _vaka.AcikMi;
        btnRapor.Text = _vaka.AcikMi ? "Ara Rapor" : "Kapanış Raporu";
        SahteButonunuAyarla();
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
        if (form.ShowDialog(this) == DialogResult.OK)
            Yenile();
    });

    private void btnAsistan_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new VakaAsistaniForm(_asistanOlustur(_vaka.Id), _vaka.Baslik);
        form.ShowDialog(this);
    });

    private void btnRapor_Click(object sender, EventArgs e) => Mesaj.Calistir(() => RaporGosterici.Goster(_vaka));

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
        if (_vaka.AcikMi && viewSupheli.SatiraTiklandi(e))
            Mesaj.Calistir(SupheliDuzenle);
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
        if (_vaka.AcikMi && viewDelil.SatiraTiklandi(e))
            Mesaj.Calistir(DelilDuzenle);
    }
}
