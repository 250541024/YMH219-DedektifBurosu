using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DedektifBurosu.Business;
using DedektifBurosu.UI.Forms;
using DedektifBurosu.UI.Yardimcilar;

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
        TurkceMetinler.Uygula();

        // Formlarda yakalanmayan hatalar uygulamayı kapatmak yerine mesaj olarak gösterilir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesaj.HataGoster(e.Exception);

        var buro = new BuroYonetimi();
        try
        {
            buro.Baslat();
        }
        catch (Exception hata)
        {
            // Veritabanı hazırlanamadıysa uygulama çalışamaz; nedeni gösterilip çıkılır.
            Mesaj.HataGoster(hata);
            return;
        }

        Application.Run(new AnaForm(buro));
    }
}
