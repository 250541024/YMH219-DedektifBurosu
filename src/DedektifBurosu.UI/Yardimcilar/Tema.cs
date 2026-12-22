using System.Runtime.InteropServices;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Programın ortak görünümü: renkler, yazı tipi, ana buton ve liste biçimi tek yerde tanımlanır.</summary>
public static class Tema
{
    /// <summary>Karanlık mod açık mı? Aşağıdaki renkler buna göre değişir.</summary>
    public static bool Karanlik { get; private set; }

    public static Color MenuZemini => Karanlik ? Color.FromArgb(18, 22, 30) : Color.FromArgb(23, 37, 60);
    public static Color MenuSecili => Karanlik ? Color.FromArgb(44, 58, 82) : Color.FromArgb(48, 71, 108);
    public static Color MenuYazisi => Color.FromArgb(214, 222, 235);
    public static Color MetinYazisi => Karanlik ? Color.FromArgb(230, 233, 238) : Color.FromArgb(28, 32, 38);
    public static Color IkincilYazi => Karanlik ? Color.FromArgb(166, 175, 188) : Color.FromArgb(84, 94, 110);
    public static Color OkumaZemini => Karanlik ? Color.FromArgb(32, 34, 38) : Color.White;
    public static Color AyrintiZemini => Karanlik ? Color.FromArgb(38, 41, 46) : Color.FromArgb(246, 248, 251);
    public static Color SeciliSatir => Karanlik ? Color.FromArgb(38, 62, 92) : Color.FromArgb(222, 236, 252);
    public static Color AcikVaka => Karanlik ? Color.FromArgb(125, 185, 242) : Color.FromArgb(0, 84, 153);
    public static Color CozulenVaka => Karanlik ? Color.FromArgb(122, 204, 154) : Color.FromArgb(24, 107, 62);
    public static Color Hata => Karanlik ? Color.FromArgb(244, 140, 140) : Color.FromArgb(176, 42, 42);
    public static Color SoruZemini => Karanlik ? Color.FromArgb(38, 62, 92) : Color.FromArgb(217, 231, 247);
    public static Color YanitZemini => Karanlik ? Color.FromArgb(50, 54, 61) : Color.FromArgb(241, 243, 247);

    public static void Uygula(bool karanlik)
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75F);
        WindowsFormsSettings.EnableFormSkins();
        ModuDegistir(karanlik);
    }

    /// <summary>Açık veya karanlık temaya geçer. Açık pencereler renklerini StyleChanged olayında yeniler.</summary>
    public static void ModuDegistir(bool karanlik)
    {
        Karanlik = karanlik;
        // Palet açıkça verilir; yalnızca SkinStyle.WXI denirse karanlık palet yerinde kalır.
        UserLookAndFeel.Default.SetSkinStyle(karanlik ? SkinSvgPalette.WXI.Darkness : SkinSvgPalette.WXI.Default);
    }

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr pencere, string? tema, string? alt);

    /// <summary>
    /// Metin kutusunun renklerini verir. RichTextBox bir Windows bileşenidir ve DevExpress temasını
    /// izlemez; kaydırma çubuğunun koyu görünmesi Windows'tan ayrıca istenir.
    /// </summary>
    public static void MetinRenkleri(this RichTextBox kutu, Color zemin)
    {
        kutu.BackColor = zemin;
        kutu.ForeColor = MetinYazisi;
        if (Karanlik)
            SetWindowTheme(kutu.Handle, "DarkMode_Explorer", null);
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

    /// <summary>
    /// Başlık bölümünün sol üstüne "← Geri" butonu koyar, başlığı sağa kaydırır. Buton pencereyi
    /// kapatır ve bir önceki ekrana dönülür.
    /// </summary>
    public static SimpleButton GeriButonu(this XtraForm form, PanelControl baslikPaneli)
    {
        var geri = new SimpleButton
        {
            Name = "btnGeri",
            Text = "← Geri",
            ToolTip = "Önceki ekrana dön",
            PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light, // çerçevesiz; yalnızca üzerine gelince belirir
            TabStop = false, // açılışta odak listede veya soru kutusunda kalsın
            Location = new Point(form.LogicalToDeviceUnits(12), form.LogicalToDeviceUnits(14)),
            Size = form.LogicalToDeviceUnits(new Size(64, 36))
        };
        geri.Click += (_, _) => form.Close();
        baslikPaneli.Padding = new Padding(form.LogicalToDeviceUnits(78), 0, 0, 0);
        baslikPaneli.Controls.Add(geri);
        return geri;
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
        void TemaDegisti(object? sender, EventArgs e) => Renklendir();
        UserLookAndFeel.Default.StyleChanged += TemaDegisti;
        buton.Disposed += (_, _) => UserLookAndFeel.Default.StyleChanged -= TemaDegisti; // kapanan pencerenin butonu bellekte kalmasın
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
