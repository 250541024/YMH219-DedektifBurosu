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

    public SorguOdasiForm(SupheliSorgusu sorgu, string vakaBasligi, IEnumerable<string> hazirSorular)
    {
        InitializeComponent();
        this.ProgramIkonu();
        lblBaslik.BasligiSigdir();
        _sorgu = sorgu;
        Text = $"Sorgu Odası — {sorgu.SupheliAdi} ({vakaBasligi})";
        lblBaslik.Text = $"Sorgu Odası — {sorgu.SupheliAdi}";
        btnSor.AnaButon();
        sohbet.Karsilama = $"{sorgu.SupheliAdi} sorgu odasında. Aşağıdaki listeden asistanın hazırladığı bir soruyu " +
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
        sohbet.SoruGonder(soru, _sorgu.SupheliAdi, "Düşünüyor…");
        try
        {
            sohbet.YanitGeldi(await _sorgu.SorAsync(soru, _iptal.Token));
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
            sohbet.Vazgec();
            Mesaj.HataGoster(hata);
        }
        finally
        {
            if (!IsDisposed)
                Mesgul(false);
        }
    }

    private void Mesgul(bool mesgul)
    {
        btnSor.Enabled = txtSoru.Enabled = !mesgul;
        cboHazirSoru.Enabled = !mesgul && cboHazirSoru.Properties.Items.Count > 0;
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
