using DedektifBurosu.Entities.Vakalar;
using DevExpress.XtraReports.UI;

namespace DedektifBurosu.UI.Raporlar;

public static class RaporGosterici
{
    /// <summary>Vaka raporunu önizlemede açar; kullanıcı buradan yazdırabilir veya PDF olarak kaydedebilir.</summary>
    public static void Goster(Vaka vaka)
    {
        using var rapor = new VakaRaporu(vaka);
        using var arac = new ReportPrintTool(rapor);
        arac.PreviewRibbonForm.Text = rapor.DisplayName;
        arac.PreviewRibbonForm.WindowState = FormWindowState.Maximized;
        arac.ShowRibbonPreviewDialog();
    }
}
