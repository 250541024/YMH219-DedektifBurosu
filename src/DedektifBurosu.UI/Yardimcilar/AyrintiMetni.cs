using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Ayrıntıda gösterilen bir bölüm: koyu başlık ve altındaki metin.</summary>
public record Bolum(string Baslik, string Metin);

/// <summary>Şüphelinin ve delilin vaka dosyasında gösterilen ayrıntılarını hazırlar.</summary>
public static class AyrintiMetni
{
    public static List<Bolum> Supheli(Supheli supheli)
    {
        var bolumler = new List<Bolum>
        {
            new("", $"{supheli.Yas} yaşında, {(supheli.AlibiVarMi ? "alibisi var" : "alibisi yok")}"),
            new("Motivasyon", supheli.Motivasyon)
        };
        bolumler.Add(new("İlgili deliller", supheli.Deliller.Count == 0
            ? "Bu şüpheliyle ilişkili delil yok."
            : string.Join("\n", supheli.Deliller.OrderBy(d => d.BulunmaTarihi).Select(d => $"• {d.TurAdi}: {d.Aciklama}"))));
        return bolumler;
    }

    /// <summary>Vakadaki bütün beyanlar: önce şüphelilerin ifadeleri ve sorguları, sonra tanıklar.</summary>
    public static List<Bolum> Ifadeler(Vaka vaka)
    {
        var bolumler = new List<Bolum>();
        foreach (var supheli in vaka.Supheliler.OrderBy(s => s.TamAd))
        {
            if (supheli.Ifade is not null)
                bolumler.Add(new($"Şüpheli {supheli.TamAd}: ifadesi", $"\"{supheli.Ifade}\""));
            if (supheli.SorguTutanagi is not null)
                bolumler.Add(new($"Şüpheli {supheli.TamAd}: sorgu tutanağı", supheli.SorguTutanagi));
        }
        foreach (var tanik in vaka.Deliller.OfType<TanikIfadesi>().OrderBy(t => t.BulunmaTarihi))
            bolumler.Add(new($"Tanık {tanik.TanikAdi}" + (tanik.Supheli is null ? "" : $": {tanik.Supheli.TamAd} hakkında") +
                             (tanik.SahteMi ? " (sahte işaretlendi)" : ""), $"\"{tanik.Ifade}\""));
        return bolumler;
    }

    public static List<Bolum> Delil(Delil delil)
    {
        string turBilgisi = delil switch
        {
            Parmakizi p => $"Netlik: %{p.NetlikYuzdesi:0}",
            Belge b => $"Belge: {(b.OrijinalMi ? "orijinal" : "kopya")}, {(b.ImzaliMi ? "imzalı" : "imzasız")}",
            KameraKaydi k => $"Kamera: {k.KameraKonumu}, {k.Kalite.GorunenAd()} kalite",
            TanikIfadesi t => $"Tanık: {t.TanikAdi} (şüpheliyle ilişkisi: {t.Iliski.GorunenAd()}, " +
                              $"{t.GorusMesafesiMetre:0} m uzaktan)" +
                              (t.Supheli is null ? "" : $"\nTutumu: şüphelinin {(t.LehineMi ? "lehine" : "aleyhine")} konuşuyor"),
            _ => ""
        };
        string bilgiler = $"İlgili şüpheli: {delil.Supheli?.TamAd ?? "İlişkisiz"}\n" +
                          $"Bulunma tarihi: {delil.BulunmaTarihi:dd.MM.yyyy}\n{turBilgisi}";
        if (delil.SahteMi)
            bilgiler += "\nBu delil sahte olarak işaretlendi.";

        var bolumler = new List<Bolum> { new("", bilgiler), new("Açıklama", delil.Aciklama) };
        if (delil is TanikIfadesi tanik)
            bolumler.Add(new("Tanığın ifadesi", $"\"{tanik.Ifade}\""));
        return bolumler;
    }

    /// <summary>Bölümleri, başlıkları koyu olacak şekilde metin kutusuna yazar ve başa döner.</summary>
    public static void BolumleriYaz(this RichTextBox kutu, List<Bolum> bolumler)
    {
        kutu.Clear();
        using var koyu = new Font(kutu.Font, FontStyle.Bold);
        foreach (var bolum in bolumler)
        {
            if (kutu.TextLength > 0)
                kutu.AppendText("\n\n");
            if (bolum.Baslik != "")
            {
                kutu.SelectionFont = koyu;
                kutu.AppendText(bolum.Baslik + "\n");
                kutu.SelectionFont = kutu.Font;
            }
            kutu.AppendText(bolum.Metin);
        }
        kutu.Select(0, 0);
        kutu.ScrollToCaret();
    }
}
