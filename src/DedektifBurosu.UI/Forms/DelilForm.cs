using DedektifBurosu.Business.Servisler;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.DelilAlanlari;
using DedektifBurosu.UI.Modeller;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Delil ekleme ve düzenleme formu. Üstteki ortak alanlar sabittir; alttaki bölüm
/// seçilen delil türüne göre değişir.
/// </summary>
public partial class DelilForm : KayitFormu
{
    /// <summary>"İlişkisiz" seçeneğinin değeri; gerçek kayıt numaraları 1'den başlar.</summary>
    private const int IliskisizId = 0;

    /// <summary>Delil türü → o türün alanlarını oluşturan metot. Yeni tür eklemek için bir satır yeterlidir.</summary>
    private static readonly Dictionary<Type, (string Ad, Func<DelilAlanlariTabani> AlanlariOlustur)> Turler = new()
    {
        [typeof(Parmakizi)] = ("Parmak İzi", () => new ParmakiziAlanlari()),
        [typeof(Belge)] = ("Belge", () => new BelgeAlanlari()),
        [typeof(TanikIfadesi)] = ("Tanık İfadesi", () => new TanikIfadesiAlanlari()),
        [typeof(KameraKaydi)] = ("Kamera Kaydı", () => new KameraKaydiAlanlari())
    };

    private readonly VakaServisi _servis;
    private readonly int _vakaId;
    private readonly int? _id;
    private DelilAlanlariTabani _alanlar = null!;

    /// <summary>Kaydedilen delilin numarası; listede o satıra gitmek için kullanılır.</summary>
    public int KayitId { get; private set; }

    /// <param name="delil">Düzenlenecek delil; null ise yeni delil eklenir.</param>
    public DelilForm(VakaServisi servis, Vaka vaka, Delil? delil = null)
    {
        InitializeComponent();
        _servis = servis;
        _vakaId = vaka.Id;
        _id = delil?.Id;

        AlanEsle("Açıklama", txtAciklama);
        AlanEsle("Bulunma tarihi", dateBulunma);

        var supheliler = vaka.Supheliler.Select(s => new Secenek<int>(s.Id, s.TamAd));
        cmbSupheli.Doldur(supheliler.Prepend(new Secenek<int>(IliskisizId, "(İlişkisiz)")).ToList());
        cmbTur.Doldur(Turler.Select(t => new Secenek<Type>(t.Key, t.Value.Ad)).ToList());

        Text = delil is null ? "Yeni Delil" : $"Delil Düzenle — {delil.TurAdi}";
        txtAciklama.Text = delil?.Aciklama;
        dateBulunma.DateTime = delil?.BulunmaTarihi ?? DateTime.Today;
        cmbSupheli.EditValue = delil?.SupheliId ?? IliskisizId;

        // Tür atanınca cmbTur_EditValueChanged o türün alanlarını yerleştirir.
        cmbTur.EditValue = delil?.GetType() ?? typeof(Parmakizi);
        if (delil is not null)
        {
            _alanlar.Yukle(delil);
            cmbTur.Enabled = false; // Kayıtlı delilin türü değiştirilemez.
        }
    }

    private void cmbTur_EditValueChanged(object sender, EventArgs e)
    {
        if (cmbTur.EditValue is not Type tur)
            return;

        _alanlar?.Dispose();
        _alanlar = Turler[tur].AlanlariOlustur();
        _alanlar.ResumeLayout(performLayout: true);
        _alanlar.Location = new Point(0, 0);
        pnlAlanlar.Controls.Add(_alanlar);
        HatalariTemizle();
        foreach (var (alanAdi, kutu) in _alanlar.Alanlar)
            AlanEsle(alanAdi, kutu);

        // Form, türün alan sayısına göre uzar veya kısalır.
        ClientSize = new Size(ClientSize.Width, ClientSize.Height - pnlAlanlar.Height + _alanlar.Height);
    }

    protected override void Kaydet()
    {
        int? supheliId = cmbSupheli.EditValue is int secili && secili != IliskisizId ? secili : null;

        if (_id is int id)
        {
            _servis.DelilGuncelle(_vakaId, id, supheliId, delil =>
            {
                delil.Aciklama = txtAciklama.Text;
                delil.BulunmaTarihi = dateBulunma.DateTime;
                _alanlar.Uygula(delil);
            });
            KayitId = id;
        }
        else
        {
            Delil delil = _alanlar.Olustur(txtAciklama.Text, dateBulunma.DateTime);
            _servis.DelilEkle(_vakaId, delil, supheliId);
            KayitId = delil.Id;
        }
    }
}
