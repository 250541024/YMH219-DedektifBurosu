using System.ComponentModel;
using System.Text.RegularExpressions;

namespace DedektifBurosu.UI.Kontroller;

/// <summary>
/// Sohbetteki tek bir konuşma balonu: üstte konuşanın adı, altında söylediği. Yapay zekanın
/// BÜYÜK HARFLE yazdığı başlıklar koyu gösterilir. Sağ tıkla metin kopyalanabilir.
/// </summary>
[DesignerCategory("Code")]
public class Balon : Control
{
    private const TextFormatFlags Bicim = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;

    // "ÖZET" veya "ÖZET: Vakada..." gibi satırlar başlık sayılır.
    private static readonly Regex BaslikDeseni = new(@"^([A-ZÇĞİÖŞÜ][A-ZÇĞİÖŞÜ ]{3,})(?::\s*(.*))?$");

    private static readonly Color SoruZemini = Color.FromArgb(217, 231, 247);
    private static readonly Color YanitZemini = Color.FromArgb(241, 243, 247);
    private static readonly Color AdYazisi = Color.FromArgb(84, 94, 110);
    private static readonly Color MetinYazisi = Color.FromArgb(28, 32, 38);

    private readonly List<(string Metin, bool Koyu)> _satirlar = new();
    private readonly Font _koyu;

    public Balon(string konusan, string metin, bool soru)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
                 ControlStyles.ResizeRedraw, true);
        Konusan = konusan;
        SoruMu = soru;
        Text = metin.Replace("\r\n", "\n").Trim();
        AccessibleRole = AccessibleRole.StaticText;
        AccessibleName = $"{konusan}: {Text}";
        Font = new Font("Segoe UI", 10.5F);
        _koyu = new Font(Font, FontStyle.Bold);

        foreach (string satir in Text.Split('\n'))
        {
            var baslik = BaslikDeseni.Match(satir.Trim());
            if (soru || !baslik.Success)
            {
                _satirlar.Add((satir.TrimEnd(), false));
                continue;
            }
            _satirlar.Add((baslik.Groups[1].Value, true));
            if (baslik.Groups[2].Length > 0)
                _satirlar.Add((baslik.Groups[2].Value, false));
        }

        ContextMenuStrip = new ContextMenuStrip();
        ContextMenuStrip.Items.Add("Kopyala", null, (_, _) => Clipboard.SetText(Text));
    }

    public string Konusan { get; }

    /// <summary>Dedektifin sorusu mu (sağda, mavi), yoksa yanıt mı (solda, gri)?</summary>
    public bool SoruMu { get; }

    private int Bosluk => LogicalToDeviceUnits(14);

    /// <summary>Balonu metnine göre boyutlandırır; kısa metinde balon da dar olur.</summary>
    public void Sigdir(int enFazlaGenislik)
    {
        using var g = CreateGraphics();
        var icerik = Yerlestir(g, enFazlaGenislik - 2 * Bosluk, ciz: false);
        Size = new Size(icerik.Width + 2 * Bosluk, icerik.Height + 2 * Bosluk);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var zemin = new SolidBrush(SoruMu ? SoruZemini : YanitZemini);
        e.Graphics.FillRoundedRectangle(zemin, new Rectangle(0, 0, Width - 1, Height - 1), new Size(Bosluk, Bosluk));
        Yerlestir(e.Graphics, Width - 2 * Bosluk, ciz: true);
    }

    /// <summary>Satırları alt alta ölçer, istenirse çizer; kapladıkları alanı döndürür.</summary>
    private Size Yerlestir(Graphics g, int genislik, bool ciz)
    {
        int y = 0, enGenis = 0;
        void Satir(string metin, Font yazi, Color renk)
        {
            var boyut = TextRenderer.MeasureText(g, metin, yazi, new Size(genislik, int.MaxValue), Bicim);
            if (ciz)
                TextRenderer.DrawText(g, metin, yazi, new Rectangle(Bosluk, Bosluk + y, genislik, boyut.Height), renk, Bicim);
            enGenis = Math.Max(enGenis, boyut.Width);
            y += boyut.Height;
        }

        Satir(Konusan, _koyu, AdYazisi);
        y += LogicalToDeviceUnits(3);
        foreach (var (metin, koyu) in _satirlar)
        {
            if (metin.Length == 0)
                y += LogicalToDeviceUnits(9);
            else
                Satir(metin, koyu ? _koyu : Font, MetinYazisi);
        }
        return new Size(Math.Min(enGenis, genislik), y);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _koyu.Dispose();
            ContextMenuStrip?.Dispose();
        }
        base.Dispose(disposing);
    }
}
