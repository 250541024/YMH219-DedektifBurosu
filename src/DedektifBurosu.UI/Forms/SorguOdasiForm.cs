using DedektifBurosu.Business.YapayZeka;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Sorgu odası: dedektif soru sorar, yapay zeka şüpheliyi canlandırarak yanıt verir.
/// Asistanın hazırladığı sorular listeden seçilebilir. Konuşma kaydedilmez.
/// </summary>
public partial class SorguOdasiForm : XtraForm
{
    private readonly SupheliSorgusu _sorgu;
    private readonly CancellationTokenSource _iptal = new();
    private bool _sohbetBasladi;

    public SorguOdasiForm(SupheliSorgusu sorgu, string vakaBasligi, IEnumerable<string> hazirSorular)
    {
        InitializeComponent();
        _sorgu = sorgu;
        Text = $"Sorgu Odası — {sorgu.SupheliAdi} ({vakaBasligi})";
        lblBaslik.Text = $"Sorgu Odası — {sorgu.SupheliAdi}";
        memoSohbet.Text = $"{sorgu.SupheliAdi} sorgu odasında. Yukarıdaki listeden asistanın hazırladığı bir soruyu " +
                          "seçin ya da kendi sorunuzu yazıp \"Sor\" butonuna basın.";

        cboHazirSoru.Properties.Items.AddRange(hazirSorular.ToArray());
        cboHazirSoru.Enabled = cboHazirSoru.Properties.Items.Count > 0;
        if (!cboHazirSoru.Enabled)
            cboHazirSoru.Properties.NullValuePrompt = "Hazır soru yok; kendi sorunuzu yazın.";
        ActiveControl = txtSoru;
    }

    /// <summary>Listeden seçilen soru, düzenlenebilsin diye soru kutusuna yazılır.</summary>
    private void cboHazirSoru_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cboHazirSoru.SelectedItem is string soru)
        {
            txtSoru.Text = soru;
            txtSoru.Focus();
            txtSoru.SelectionStart = txtSoru.Text.Length;
        }
    }

    private async void btnSor_Click(object sender, EventArgs e)
    {
        string soru = txtSoru.Text.Trim();
        if (soru.Length == 0)
        {
            txtSoru.Focus();
            return;
        }

        Mesgul(true);
        try
        {
            string yanit = await _sorgu.SorAsync(soru, _iptal.Token);
            Ekle("DEDEKTİF", soru);
            Ekle(_sorgu.SupheliAdi.ToUpper(new System.Globalization.CultureInfo("tr-TR")), yanit);
            txtSoru.Text = string.Empty;

            // Sorulan hazır soru listeden çıkarılır; sıradaki sorular kalır.
            if (cboHazirSoru.Properties.Items.Contains(soru))
                cboHazirSoru.Properties.Items.Remove(soru);
            cboHazirSoru.SelectedIndex = -1;
        }
        catch (OperationCanceledException)
        {
            // Form kapatıldı; gösterilecek bir şey yok.
        }
        catch (Exception hata)
        {
            Mesaj.HataGoster(hata);
        }
        finally
        {
            if (!IsDisposed)
                Mesgul(false);
        }
    }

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
        btnSor.Enabled = txtSoru.Enabled = !mesgul;
        cboHazirSoru.Enabled = !mesgul && cboHazirSoru.Properties.Items.Count > 0;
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
