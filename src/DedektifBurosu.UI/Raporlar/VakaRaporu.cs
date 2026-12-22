using System.ComponentModel;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;
using DevExpress.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace DedektifBurosu.UI.Raporlar;

/// <summary>
/// Vakanın yazdırılabilir raporu (XtraReports). Kapalı vakada kapanış raporu ve
/// "ÇÖZÜLDÜ" damgası, açık vakada ara rapor üretilir. Önizlemeden PDF olarak kaydedilebilir.
/// </summary>
[DesignerCategory("Code")]
public class VakaRaporu : BuroRaporu
{
    public VakaRaporu(Vaka vaka) : base(vaka, "DEDEKTİF BÜROSU — GİZLİ VAKA DOSYASI")
    {
        Bilgi("Tür", vaka.Tur.GorunenAd());
        Bilgi("Açılış", $"{vaka.AcilisTarihi:dd.MM.yyyy}");
        if (vaka.Ekip is not null)
            Bilgi("Ekip", vaka.Ekip.Ad);
        Bilgi(vaka.BulmacaMi ? "Dedektif" : "Sorumlu", vaka.Dedektif?.TamAd ?? "Atanmadı");
        Bilgi("Durum", vaka.Durum.GorunenAd());
        if (!vaka.AcikMi)
        {
            Bilgi("Kapanış", $"{vaka.KapanisTarihi:dd.MM.yyyy HH:mm}");
            Bilgi("Suçlu", $"{vaka.SucluSupheli?.TamAd}", bold: true);
            if (vaka.KapanisNotu is not null)
                Bilgi("Not", vaka.KapanisNotu);
            Icerik.Controls.Add(Damga());
        }

        // Açık eğitim vakasında yüzdeler ve puanlar yazılmaz; rapor okuma kâğıdı olarak verilebilir.
        bool yuzdelerGizli = vaka.BulmacaMi && vaka.AcikMi;
        if (vaka.OlayAnlatimi is not null)
        {
            Bosluk(16);
            Yaz("OLAY ANLATIMI", 11, bold: true);
            Yaz(vaka.OlayAnlatimi);
        }

        Bosluk(16);
        Yaz("ŞÜPHELİLER", 11, bold: true);
        var supheliler = yuzdelerGizli ? vaka.Supheliler.OrderBy(s => s.TamAd)
                                       : vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi);
        if (yuzdelerGizli)
            Tablo(new[] { "Ad Soyad", "Yaş", "Motivasyon", "Alibi" }, new float[] { 150, 45, 462, 70 },
                supheliler.Select(s => new[] { s.TamAd, s.Yas.ToString(), s.Motivasyon, s.AlibiVarMi ? "Var" : "Yok" }));
        else
            Tablo(new[] { "Ad Soyad", "Yaş", "Motivasyon", "Alibi", "Şüphe" }, new float[] { 150, 45, 377, 70, 85 },
                supheliler.Select(s => new[]
                {
                    s.TamAd, s.Yas.ToString(), s.Motivasyon, s.AlibiVarMi ? "Var" : "Yok", $"%{s.SupheYuzdesi:0.0}"
                }));

        // Şüphelilerin kendi ifadeleri (dosyadan yüklenen vakalarda) tam metin yazılır.
        var ifadeliler = vaka.Supheliler.Where(s => s.Ifade is not null).OrderBy(s => s.TamAd).ToList();
        if (ifadeliler.Count > 0)
        {
            Bosluk(16);
            Yaz("ŞÜPHELİ İFADELERİ", 11, bold: true);
            foreach (var s in ifadeliler)
            {
                Bosluk(6);
                Yaz(s.TamAd, bold: true);
                Yaz($"\"{s.Ifade}\"");
            }
        }

        var sorgulananlar = vaka.Supheliler.Where(s => s.SorguTutanagi is not null).OrderBy(s => s.TamAd).ToList();
        if (sorgulananlar.Count > 0)
        {
            Bosluk(16);
            Yaz("SORGU TUTANAKLARI", 11, bold: true);
            foreach (var s in sorgulananlar)
            {
                Bosluk(6);
                Yaz(s.TamAd, bold: true);
                Yaz(s.SorguTutanagi!);
            }
        }

        Bosluk(16);
        Yaz("DELİLLER", 11, bold: true);
        // Her delil kendi özetini yazar (Ozetle): tür adı ve türe özel ayrıntılar delilden gelir.
        var deliller = vaka.Deliller.OrderBy(d => d.BulunmaTarihi).ToList();
        string Ozet(Delil d) => d.SahteMi ? $"[SAHTE] {d.Ozetle()}" : d.Ozetle();
        if (yuzdelerGizli)
            Tablo(new[] { "Delil", "İlgili şüpheli" }, new float[] { 567, 160 },
                deliller.Select(d => new[] { Ozet(d), d.Supheli?.TamAd ?? "İlişkisiz" }));
        else
            Tablo(new[] { "Delil", "İlgili şüpheli", "Puan" }, new float[] { 502, 160, 65 },
                deliller.Select(d => new[] { Ozet(d), d.Supheli?.TamAd ?? "İlişkisiz", $"{d.EtkinGuvenilirlik:0}" }));

        // Dosyadan yüklenen vakalarda tanık ifadeleri incelemenin parçasıdır; tam metinleri yazılır.
        if (vaka.OlayAnlatimi is not null && deliller.OfType<TanikIfadesi>().Any())
        {
            Bosluk(16);
            Yaz("TANIK İFADELERİ", 11, bold: true);
            foreach (var tanik in deliller.OfType<TanikIfadesi>())
            {
                Bosluk(6);
                Yaz($"{tanik.TanikAdi} (ilgili şüpheli: {tanik.Supheli?.TamAd ?? "yok"}, " +
                            $"ilişki: {tanik.Iliski.GorunenAd()}, {tanik.GorusMesafesiMetre:0} m{(tanik.LehineMi ? ", şüphelinin lehine" : "")})", bold: true);
                Yaz($"\"{tanik.Ifade}\"");
            }
        }

        if (vaka.Bulmaca is not null && vaka.CozumGorunurMu)
        {
            string gercek = vaka.Supheliler.FirstOrDefault(s => s.Id == vaka.Bulmaca.GercekSucluId)?.TamAd ?? "bilinmiyor";
            Bosluk(16);
            Yaz(vaka.BulmacaDogruCozulduMu == true ? $"EĞİTİM VAKASI DOĞRU ÇÖZÜLDÜ — gerçek suçlu {gercek}"
                                                           : $"EĞİTİM VAKASI YANLIŞ ÇÖZÜLDÜ — gerçek suçlu {gercek}", 11, bold: true);
            Yaz(vaka.Bulmaca.CozumAciklamasi);
        }

        if (!yuzdelerGizli)
        {
            Bosluk(16);
            Yaz("Not: Şüphe yüzdeleri basit bir puanlama modeliyle hesaplanmıştır, adli bir model değildir.", 7.5f);
        }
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
}
