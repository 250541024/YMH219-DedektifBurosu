using System.ComponentModel;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace DedektifBurosu.UI.Raporlar;

/// <summary>
/// Vakanın yazdırılabilir raporu (XtraReports). Kapalı vakada kapanış raporu ve
/// "ÇÖZÜLDÜ" damgası, açık vakada ara rapor üretilir. Önizlemeden PDF olarak kaydedilebilir.
/// </summary>
[DesignerCategory("Code")]
public class VakaRaporu : XtraReport
{
    private const string YaziTipi = "Courier New";
    private const float SayfaGenisligi = 727; // A4 genişliği − kenar boşlukları (1/100 inç)

    private readonly Color _murekkep = Color.FromArgb(40, 40, 40);
    private readonly Color _baslikZemini = Color.FromArgb(232, 226, 212);
    private float _y;

    public VakaRaporu(Vaka vaka)
    {
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(50, 50, 50, 50);
        DisplayName = vaka.RaporBasligi;
        Font = new DXFont(YaziTipi, 9);

        var icerik = new ReportHeaderBand();
        Bands.AddRange(new Band[] { new TopMarginBand(), icerik, new DetailBand { HeightF = 0 }, AltBilgi(), new BottomMarginBand() });

        Yaz(icerik, vaka.RaporBasligi.ToUpper(new System.Globalization.CultureInfo("tr-TR")), 15, bold: true);
        Yaz(icerik, "DEDEKTİF BÜROSU — GİZLİ VAKA DOSYASI", 8);
        _y += 12;
        Yaz(icerik, $"Tür       : {vaka.Tur.GorunenAd()}");
        Yaz(icerik, $"Açılış    : {vaka.AcilisTarihi:dd.MM.yyyy}");
        Yaz(icerik, $"Dedektif  : {vaka.Dedektif?.TamAd ?? "Atanmadı"}");
        Yaz(icerik, $"Durum     : {vaka.Durum.GorunenAd()}");
        if (!vaka.AcikMi)
        {
            Yaz(icerik, $"Kapanış   : {vaka.KapanisTarihi:dd.MM.yyyy HH:mm}");
            Yaz(icerik, $"Suçlu     : {vaka.SucluSupheli?.TamAd}", bold: true);
            if (vaka.KapanisNotu is not null)
                Yaz(icerik, $"Not       : {vaka.KapanisNotu}");
            icerik.Controls.Add(Damga());
        }

        // Açık eğitim vakasında yüzdeler ve puanlar yazılmaz; rapor okuma kâğıdı olarak verilebilir.
        bool yuzdelerGizli = vaka.BulmacaMi && vaka.AcikMi;
        if (vaka.OlayAnlatimi is not null)
        {
            _y += 16;
            Yaz(icerik, "OLAY ANLATIMI", 11, bold: true);
            Yaz(icerik, vaka.OlayAnlatimi);
        }

        _y += 16;
        Yaz(icerik, "ŞÜPHELİLER", 11, bold: true);
        var supheliler = yuzdelerGizli ? vaka.Supheliler.OrderBy(s => s.TamAd)
                                       : vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi);
        if (yuzdelerGizli)
            Tablo(icerik, new[] { "Ad Soyad", "Yaş", "Motivasyon", "Alibi" }, new float[] { 150, 45, 462, 70 },
                supheliler.Select(s => new[] { s.TamAd, s.Yas.ToString(), s.Motivasyon, s.AlibiVarMi ? "Var" : "Yok" }));
        else
            Tablo(icerik, new[] { "Ad Soyad", "Yaş", "Motivasyon", "Alibi", "Şüphe" }, new float[] { 150, 45, 377, 70, 85 },
                supheliler.Select(s => new[]
                {
                    s.TamAd, s.Yas.ToString(), s.Motivasyon, s.AlibiVarMi ? "Var" : "Yok", $"%{s.SupheYuzdesi:0.0}"
                }));

        // Şüphelilerin kendi ifadeleri (dosyadan yüklenen vakalarda) tam metin yazılır.
        var ifadeliler = vaka.Supheliler.Where(s => s.Ifade is not null).OrderBy(s => s.TamAd).ToList();
        if (ifadeliler.Count > 0)
        {
            _y += 16;
            Yaz(icerik, "ŞÜPHELİ İFADELERİ", 11, bold: true);
            foreach (var s in ifadeliler)
            {
                _y += 6;
                Yaz(icerik, s.TamAd, bold: true);
                Yaz(icerik, $"\"{s.Ifade}\"");
            }
        }

        _y += 16;
        Yaz(icerik, "DELİLLER", 11, bold: true);
        // Her delil kendi özetini yazar (Ozetle): tür adı ve türe özel ayrıntılar delilden gelir.
        var deliller = vaka.Deliller.OrderBy(d => d.BulunmaTarihi).ToList();
        string Ozet(Delil d) => d.SahteMi ? $"[SAHTE] {d.Ozetle()}" : d.Ozetle();
        if (yuzdelerGizli)
            Tablo(icerik, new[] { "Delil", "İlgili şüpheli" }, new float[] { 567, 160 },
                deliller.Select(d => new[] { Ozet(d), d.Supheli?.TamAd ?? "İlişkisiz" }));
        else
            Tablo(icerik, new[] { "Delil", "İlgili şüpheli", "Puan" }, new float[] { 502, 160, 65 },
                deliller.Select(d => new[] { Ozet(d), d.Supheli?.TamAd ?? "İlişkisiz", $"{d.EtkinGuvenilirlik:0}" }));

        // Dosyadan yüklenen vakalarda tanık ifadeleri incelemenin parçasıdır; tam metinleri yazılır.
        if (vaka.OlayAnlatimi is not null && deliller.OfType<TanikIfadesi>().Any())
        {
            _y += 16;
            Yaz(icerik, "TANIK İFADELERİ", 11, bold: true);
            foreach (var tanik in deliller.OfType<TanikIfadesi>())
            {
                _y += 6;
                Yaz(icerik, $"{tanik.TanikAdi} (ilgili şüpheli: {tanik.Supheli?.TamAd ?? "yok"}, " +
                            $"ilişki: {tanik.Iliski.GorunenAd()}, {tanik.GorusMesafesiMetre:0} m)", bold: true);
                Yaz(icerik, $"\"{tanik.Ifade}\"");
            }
        }

        if (vaka.Bulmaca is not null && vaka.CozumGorunurMu)
        {
            string gercek = vaka.Supheliler.FirstOrDefault(s => s.Id == vaka.Bulmaca.GercekSucluId)?.TamAd ?? "bilinmiyor";
            _y += 16;
            Yaz(icerik, vaka.BulmacaDogruCozulduMu == true ? $"EĞİTİM VAKASI DOĞRU ÇÖZÜLDÜ — gerçek suçlu {gercek}"
                                                           : $"EĞİTİM VAKASI YANLIŞ ÇÖZÜLDÜ — gerçek suçlu {gercek}", 11, bold: true);
            Yaz(icerik, vaka.Bulmaca.CozumAciklamasi);
        }

        if (!yuzdelerGizli)
        {
            _y += 16;
            Yaz(icerik, "Not: Şüphe yüzdeleri basit bir puanlama modeliyle hesaplanmıştır, adli bir model değildir.", 7.5f);
        }
        icerik.HeightF = _y;
    }

    /// <summary>Raporun sonuna sırayla bir satır yazı ekler.</summary>
    private void Yaz(Band bant, string metin, float boyut = 9, bool bold = false)
    {
        var etiket = new XRLabel
        {
            Text = metin,
            Font = new DXFont(YaziTipi, boyut, bold ? DXFontStyle.Bold : DXFontStyle.Regular),
            ForeColor = _murekkep,
            Multiline = true,
            CanGrow = true,
            WordWrap = true,
            LocationF = new PointF(0, _y),
            SizeF = new SizeF(SayfaGenisligi, boyut * 2.2f)
        };
        bant.Controls.Add(etiket);
        _y += etiket.HeightF;
    }

    /// <summary>Başlık satırı gri zeminli, kenarlıklı bir tablo ekler.</summary>
    private void Tablo(Band bant, string[] basliklar, float[] genislikler, IEnumerable<string[]> satirlar)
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

        bant.Controls.Add(tablo);
        _y += tablo.HeightF;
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

    /// <summary>Kapalı vakanın sağ üst köşesine eğik kırmızı damga.</summary>
    private static XRLabel Damga() => new()
    {
        Text = "ÇÖZÜLDÜ",
        Angle = 15,
        Font = new DXFont(YaziTipi, 26, DXFontStyle.Bold),
        ForeColor = Color.FromArgb(190, 30, 30),
        Borders = BorderSide.All,
        BorderColor = Color.FromArgb(190, 30, 30),
        BorderWidth = 3,
        TextAlignment = TextAlignment.MiddleCenter,
        LocationF = new PointF(SayfaGenisligi - 235, 40),
        SizeF = new SizeF(220, 90)
    };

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
