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
    public static readonly Color SeciliSatir = Color.FromArgb(222, 236, 252);
    public static readonly Color AcikVaka = Color.FromArgb(0, 84, 153);
    public static readonly Color CozulenVaka = Color.FromArgb(24, 107, 62);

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

    /// <summary>Pencereye programın büyüteç ikonunu verir.</summary>
    public static void ProgramIkonu(this XtraForm form) => form.IconOptions.Icon = Ikon;

    private static readonly Icon Ikon = new(typeof(Tema).Assembly.GetManifestResourceStream("DedektifBurosu.ico")!);

    /// <summary>Başlık sığmadığında kesilmez; küçülüp iki satıra iner. Tamamı ipucunda da görünür.</summary>
    public static void BasligiSigdir(this LabelControl baslik)
    {
        Font buyuk = baslik.Appearance.Font;
        var kucuk = new Font(buyuk.FontFamily, 12F, buyuk.Style);
        void Sigdir()
        {
            bool sigar = TextRenderer.MeasureText(baslik.Text, buyuk).Width <= baslik.Width - baslik.Padding.Horizontal;
            baslik.Appearance.Font = sigar ? buyuk : kucuk;
            baslik.Appearance.TextOptions.WordWrap = sigar ? DevExpress.Utils.WordWrap.NoWrap : DevExpress.Utils.WordWrap.Wrap;
            baslik.ToolTip = sigar ? "" : baslik.Text;
        }
        baslik.TextChanged += (_, _) => Sigdir();
        baslik.SizeChanged += (_, _) => Sigdir();
    }

    /// <summary>Süzgeç butonu: seçiliyken açık mavi zeminlidir, sayfanın ana butonuyla yarışmaz.</summary>
    public static void SuzgecButonu(this CheckButton buton)
    {
        // WXI teması seçili butonu ana buton rengiyle boyar; kendi rengimiz için düz çizim kullanılır.
        buton.LookAndFeel.UseDefaultLookAndFeel = false;
        buton.LookAndFeel.SetUltraFlatStyle();
        buton.ButtonStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        void Renklendir()
        {
            foreach (var gorunum in new[] { buton.Appearance, buton.AppearancePressed })
            {
                gorunum.BackColor = buton.Checked ? SeciliSatir : Color.Transparent;
                gorunum.ForeColor = buton.Checked ? AcikVaka : IkincilYazi;
                gorunum.Options.UseBackColor = gorunum.Options.UseForeColor = true;
            }
        }
        buton.CheckedChanged += (_, _) => Renklendir();
        Renklendir();
    }

    /// <summary>Listeyi sadeleştirir: dikey çizgiler kalkar, satırlar ferahlar.</summary>
    public static void SadeGorunum(this GridView view)
    {
        view.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
        view.FocusRectStyle = DrawFocusRectStyle.None;
        view.RowHeight = 30;
        // Seçili satır, odak başka yerdeyken de aynı renkte kalır.
        foreach (var gorunum in new[] { view.Appearance.FocusedRow, view.Appearance.SelectedRow, view.Appearance.HideSelectionRow })
        {
            gorunum.BackColor = SeciliSatir;
            gorunum.Options.UseBackColor = true;
        }
        view.Appearance.HeaderPanel.ForeColor = IkincilYazi;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;
    }
}
