using System.IO;
using DedektifBurosu.UI.Raporlar;
using DedektifBurosu.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;

namespace DedektifBurosu.UI.Forms;

/// <summary>
/// Rapor önizlemesi. Her BuroRaporu alt sınıfını gösterebilir; buradan rapor yazdırılır
/// veya PDF olarak kaydedilir.
/// </summary>
public partial class RaporForm : XtraForm
{
    private readonly BuroRaporu _rapor;

    public RaporForm(BuroRaporu rapor)
    {
        InitializeComponent();
        this.ProgramIkonu();
        this.GeriButonu(pnlUst);
        lblBaslik.BasligiSigdir();
        _rapor = rapor;
        Text = $"Rapor — {rapor.DisplayName}";
        lblBaslik.Text = rapor.DisplayName;
        btnPdf.AnaButon();
        rapor.CreateDocument();
        viewerRapor.ShowPageMargins = false;
        viewerRapor.DocumentSource = rapor;
    }

    private void btnPdf_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var dialog = new SaveFileDialog
        {
            Title = "PDF Olarak Kaydet",
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = string.Join(" ", _rapor.DisplayName.Split(Path.GetInvalidFileNameChars())) + ".pdf"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        _rapor.ExportToPdf(dialog.FileName);
        Mesaj.BilgiGoster($"Rapor PDF olarak kaydedildi.\n\n{dialog.FileName}");
    });

    private void btnYazdir_Click(object sender, EventArgs e) => Mesaj.Calistir(() =>
    {
        using var arac = new ReportPrintTool(_rapor);
        arac.PrintDialog();
    });

    private void btnUzaklastir_Click(object sender, EventArgs e) => Yakinlastir(-0.25f);

    private void btnYakinlastir_Click(object sender, EventArgs e) => Yakinlastir(0.25f);

    private void Yakinlastir(float fark) => viewerRapor.Zoom = Math.Clamp(viewerRapor.Zoom + fark, 0.5f, 3f);

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData != Keys.Escape)
            return base.ProcessCmdKey(ref msg, keyData);
        Close();
        return true;
    }
}
