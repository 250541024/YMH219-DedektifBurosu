using DevExpress.XtraReports.UI;

namespace DedektifBurosu.UI.Raporlar;

public static class RaporGosterici
{
    /// <summary>Raporu önizlemede açar ve kapanınca bırakır; kullanıcı buradan yazdırabilir veya PDF olarak kaydedebilir.</summary>
    public static void Goster(BuroRaporu rapor)
    {
        using var kullanilan = rapor;
        using var arac = new ReportPrintTool(rapor);
        arac.PreviewRibbonForm.Text = rapor.DisplayName;
        arac.PreviewRibbonForm.WindowState = FormWindowState.Maximized;
        arac.ShowRibbonPreviewDialog();
    }
}
