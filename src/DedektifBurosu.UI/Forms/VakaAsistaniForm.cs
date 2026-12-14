using System.Text.RegularExpressions;
using DedektifBurosu.Business.YapayZeka;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Yapay zeka Vaka Asistanı ekranı. Dedektif vakanın genel analizini isteyebilir veya
/// serbest soru sorabilir. İstek sürerken ekran donmaz (async/await).
/// </summary>
public partial class VakaAsistaniForm : XtraForm
{
    private readonly VakaAsistani _asistan;
    private readonly CancellationTokenSource _iptal = new();

    /// <param name="sorgulanacakSupheli">Verilirse form açılır açılmaz bu kişi için sorgu soruları istenir.</param>
    public VakaAsistaniForm(VakaAsistani asistan, string vakaBasligi, string? sorgulanacakSupheli = null)
    {
        _sorgulanacakSupheli = sorgulanacakSupheli;
        InitializeComponent();
        _asistan = asistan;
        _vakaBasligi = vakaBasligi;
        Text = $"Vaka Asistanı — {vakaBasligi}";
        lblBaslik.Text = $"Vaka Asistanı — {vakaBasligi}";
        memoSohbet.Text = "Vakanın genel değerlendirmesi için \"Vakayı Analiz Et\" butonuna basın veya " +
                          "aşağıya bir soru yazın. Örnek: \"Tanık ifadesi ne kadar güvenilir?\"";

        if (asistan.BulmacaModu)
        {
            // Bulmaca: asistan gizli çözümü bilmez; dosyayı inceleyip kendi tahminini verir.
            btnAnaliz.Text = "Tahmin Et";
            lblBilgi.Text = "Asistan gizli çözümü bilmez; dosyayı inceleyip tahmin yapar. Suçluyu seçip vakayı " +
                            "kapatmak size aittir. Yanıtlar Google Gemini ile üretilir.";
            memoSohbet.Text = "Asistanın her şüpheli için suçluluk yüzdesi ve gerekçesi için \"Tahmin Et\" " +
                              "butonuna basın veya bir soru yazın. Örnek: \"Selim'in alibisi sağlam mı?\"";
        }
        BasligiSigdir();
        ActiveControl = txtSoru; // Açılışta imleç soru kutusunda olur, karşılama yazısı seçili görünmez.
    }

    private readonly string? _sorgulanacakSupheli;
    private readonly string _vakaBasligi;
    private List<string> _hazirSorular = new();

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (lblBaslik is not null)
            BasligiSigdir();
    }

    /// <summary>Uzun vaka adı pencereye sığmazsa başlığın yazısı küçültülür.</summary>
    private void BasligiSigdir()
    {
        int genislik = ClientSize.Width - lblBaslik.Padding.Horizontal - 8;
        var yazi = lblBaslik.Appearance.Font;
        float boyut = 16;
        while (boyut > 10 && TextRenderer.MeasureText(lblBaslik.Text, new Font(yazi.FontFamily, boyut, FontStyle.Bold)).Width > genislik)
            boyut -= 1;
        if (Math.Abs(yazi.Size - boyut) > 0.1)
            lblBaslik.Appearance.Font = new Font(yazi.FontFamily, boyut, FontStyle.Bold);
    }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (_sorgulanacakSupheli is not string ad)
            return;

        string? sorular = null;
        await IstekGonder($"{ad} için sorgu soruları hazırla", async iptal => sorular = await _asistan.SorguSorulariAsync(ad, iptal));
        if (sorular is null)
            return;

        // "1. ..." ile başlayan satırlar sorgu odasında hazır soru olarak listelenir. Model bazen
        // "- 1." veya "1)" yazar; bu biçimler de tanınır.
        _hazirSorular = Regex.Matches(sorular, @"^\s*(?:[-–•*]\s*)?([1-9])\s*[.):]\s+(.+?)\s*$", RegexOptions.Multiline)
                             .Select(m => m.Groups[2].Value).ToList();
        btnSorguBaslat.Visible = true;
    }

    /// <summary>Yapay zekanın şüpheliyi canlandırdığı sorgu odasını açar.</summary>
    private void btnSorguBaslat_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var form = new SorguOdasiForm(_asistan.SorguBaslat(_sorgulanacakSupheli!), _vakaBasligi, _hazirSorular);
        form.ShowDialog(this);
    });

    private async void btnAnaliz_Click(object sender, EventArgs e) =>
        await IstekGonder(_asistan.BulmacaModu ? "Tahmin et" : "Vakayı analiz et", iptal => _asistan.AnalizEtAsync(iptal));

    private async void btnSor_Click(object sender, EventArgs e)
    {
        string soru = txtSoru.Text.Trim();
        if (await IstekGonder(soru, iptal => _asistan.SorAsync(soru, iptal)))
            txtSoru.Text = string.Empty;
    }

    /// <summary>
    /// Soruyu sohbete yazar, yanıtı bekler ve ekler. Beklerken butonlar kilitlenir.
    /// Başarılıysa true döner.
    /// </summary>
    private async Task<bool> IstekGonder(string soruMetni, Func<CancellationToken, Task<string>> istek)
    {
        if (string.IsNullOrWhiteSpace(soruMetni))
        {
            txtSoru.Focus();
            return false;
        }

        Mesgul(true);
        try
        {
            string yanit = await istek(_iptal.Token);
            Ekle("DEDEKTİF", soruMetni);
            Ekle("ASİSTAN", yanit);
            return true;
        }
        catch (OperationCanceledException)
        {
            return false; // Form kapatıldı; gösterilecek bir şey yok.
        }
        catch (Exception hata)
        {
            Mesaj.HataGoster(hata);
            return false;
        }
        finally
        {
            if (!IsDisposed)
                Mesgul(false);
        }
    }

    private bool _sohbetBasladi;

    private void Ekle(string kim, string metin)
    {
        if (!_sohbetBasladi)
        {
            memoSohbet.Text = string.Empty;
            _sohbetBasladi = true;
        }

        string ayrac = memoSohbet.Text.Length == 0 ? "" : Environment.NewLine + Environment.NewLine;
        memoSohbet.Text += $"{ayrac}{kim}:{Environment.NewLine}{metin.Replace("\n", Environment.NewLine)}";
        memoSohbet.SelectionStart = memoSohbet.Text.Length;
        memoSohbet.ScrollToCaret();
    }

    private void Mesgul(bool mesgul)
    {
        btnAnaliz.Enabled = btnSor.Enabled = txtSoru.Enabled = btnSorguBaslat.Enabled = !mesgul;
        pnlBekle.Visible = mesgul;
        UseWaitCursor = mesgul;
        if (!mesgul)
            txtSoru.Focus();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _iptal.Cancel(); // Süren istek varsa iptal edilir.
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _iptal.Dispose();
        base.OnFormClosed(e);
    }
}
