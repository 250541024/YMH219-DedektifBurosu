using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DedektifBurosu.UI.Forms;

namespace DedektifBurosu.UI;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // DevExpress görünüm ayarları: tüm formlar aynı temayı kullanır.
        WindowsFormsSettings.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        Application.Run(new AnaForm());
    }
}
