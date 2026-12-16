using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Programın ortak görünümü: renkler, yazı tipi, ana buton ve liste biçimi tek yerde tanımlanır.</summary>
public static class Tema
{
    public static readonly Color MenuZemini = Color.FromArgb(23, 37, 60);
    public static readonly Color MenuSecili = Color.FromArgb(48, 71, 108);
    public static readonly Color MenuYazisi = Color.FromArgb(214, 222, 235);
    public static readonly Color IkincilYazi = Color.FromArgb(84, 94, 110);
    public static readonly Color AyrintiZemini = Color.FromArgb(246, 248, 251);

    public static void Uygula()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
        WindowsFormsSettings.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
    }

    /// <summary>Ekranın tek ana işlemini dolu renkli buton yapar; diğer butonlar sade kalır.</summary>
    public static void AnaButon(this SimpleButton buton, bool anaIslem = true)
    {
        buton.Appearance.BackColor = anaIslem ? DXSkinColors.FillColors.Primary : Color.Empty;
        buton.Appearance.Options.UseBackColor = anaIslem;
    }

    /// <summary>Listeyi sadeleştirir: dikey çizgiler kalkar, satırlar ferahlar.</summary>
    public static void SadeGorunum(this GridView view)
    {
        view.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
        view.FocusRectStyle = DrawFocusRectStyle.None;
        view.RowHeight = 30;
        view.Appearance.HeaderPanel.ForeColor = IkincilYazi;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
    }
}
