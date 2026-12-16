using System.ComponentModel;
using DedektifBurosu.Entities.Interfaces;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace DedektifBurosu.UI.Raporlar;

/// <summary>
/// Büronun yazdırılabilir raporlarının temel sınıfı (XtraReports): sayfa düzeni, başlık,
/// alt bilgi ve yazı/tablo ekleme ortaktır; içeriği alt sınıflar yazar. Başlık, raporlanan
/// nesnenin kendisinden gelir (IRaporlanabilir).
/// </summary>
[DesignerCategory("Code")]
public abstract class BuroRaporu : XtraReport
{
    protected const string YaziTipi = "Segoe UI";
    protected const float SayfaGenisligi = 727; // A4 genişliği − kenar boşlukları (1/100 inç)

    private readonly Color _murekkep = Color.FromArgb(40, 40, 40);
    private readonly Color _baslikZemini = Color.FromArgb(232, 226, 212);
    private float _y;

    protected ReportHeaderBand Icerik { get; } = new();

    protected BuroRaporu(IRaporlanabilir kayit, string altBaslik)
    {
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(50, 50, 50, 50);
        DisplayName = kayit.RaporBasligi;
        Font = new DXFont(YaziTipi, 9);
        Bands.AddRange(new Band[] { new TopMarginBand(), Icerik, new DetailBand { HeightF = 0 }, AltBilgi(), new BottomMarginBand() });

        Yaz(kayit.RaporBasligi.ToUpper(new System.Globalization.CultureInfo("tr-TR")), 15, bold: true);
        Yaz(altBaslik, 8);
        Bosluk(12);
    }

    /// <summary>Sonraki yazının yerini aşağı kaydırır; içerik alanı da birlikte uzar.</summary>
    protected void Bosluk(float yukseklik)
    {
        _y += yukseklik;
        Icerik.HeightF = _y;
    }

    /// <summary>Raporun sonuna sırayla bir satır yazı ekler.</summary>
    protected void Yaz(string metin, float boyut = 9, bool bold = false) =>
        Bosluk(Etiket(metin, 0, boyut, bold).HeightF);

    /// <summary>Alan adını ve değerini aynı satıra yazar; değerler alt alta hizalı durur.</summary>
    protected void Bilgi(string ad, string deger, bool bold = false)
    {
        Etiket(ad, 0, 9, bold);
        Bosluk(Etiket(deger, 110, 9, bold).HeightF);
    }

    private XRLabel Etiket(string metin, float sol, float boyut, bool bold)
    {
        var etiket = new XRLabel
        {
            Text = metin,
            Font = new DXFont(YaziTipi, boyut, bold ? DXFontStyle.Bold : DXFontStyle.Regular),
            ForeColor = _murekkep,
            Multiline = true,
            CanGrow = true,
            WordWrap = true,
            LocationF = new PointF(sol, _y),
            SizeF = new SizeF(SayfaGenisligi - sol, boyut * 2.2f)
        };
        Icerik.Controls.Add(etiket);
        return etiket;
    }

    /// <summary>Başlık satırı gri zeminli, kenarlıklı bir tablo ekler.</summary>
    protected void Tablo(string[] basliklar, float[] genislikler, IEnumerable<string[]> satirlar)
    {
        var tablo = new XRTable
        {
            LocationF = new PointF(0, _y),
            Borders = BorderSide.All,
            BorderColor = Color.Gray,
            Padding = new PaddingInfo(4, 4, 3, 3)
        };
        tablo.BeginInit();
        tablo.Rows.Add(Satir(basliklar, genislikler, baslik: true));
        var veri = satirlar.ToList();
        foreach (var satir in veri)
            tablo.Rows.Add(Satir(satir, genislikler, baslik: false));
        if (veri.Count == 0)
            tablo.Rows.Add(Satir(new[] { "Kayıt yok." }, new[] { genislikler.Sum() }, baslik: false));
        tablo.SizeF = new SizeF(genislikler.Sum(), 22 * tablo.Rows.Count);
        tablo.EndInit();

        Icerik.Controls.Add(tablo);
        Bosluk(tablo.HeightF);
    }

    private XRTableRow Satir(string[] hucreler, float[] genislikler, bool baslik)
    {
        var satir = new XRTableRow { HeightF = 22 };
        for (int i = 0; i < hucreler.Length; i++)
        {
            satir.Cells.Add(new XRTableCell
            {
                Text = hucreler[i],
                WidthF = genislikler[i],
                CanGrow = true,
                WordWrap = true,
                Font = new DXFont(YaziTipi, 8, baslik ? DXFontStyle.Bold : DXFontStyle.Regular),
                BackColor = baslik ? _baslikZemini : Color.Transparent
            });
        }
        return satir;
    }

    private static PageFooterBand AltBilgi()
    {
        var bant = new PageFooterBand { HeightF = 30 };
        bant.Controls.Add(new XRPageInfo
        {
            PageInfo = PageInfo.DateTime,
            TextFormatString = "Oluşturulma: {0:dd.MM.yyyy HH:mm}",
            Font = new DXFont(YaziTipi, 7),
            LocationF = new PointF(0, 5),
            SizeF = new SizeF(300, 20)
        });
        bant.Controls.Add(new XRPageInfo
        {
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Sayfa {0} / {1}",
            Font = new DXFont(YaziTipi, 7),
            TextAlignment = TextAlignment.TopRight,
            LocationF = new PointF(SayfaGenisligi - 200, 5),
            SizeF = new SizeF(200, 20)
        });
        return bant;
    }
}
