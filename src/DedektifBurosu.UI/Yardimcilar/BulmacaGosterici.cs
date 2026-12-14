using System.Text;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.Forms;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Vakanın olay anlatımını, delil ve şüpheli ayrıntılarını ve eğitim vakasının sonucunu gösterir.</summary>
public static class BulmacaGosterici
{
    public static void OlayAnlatiminiGoster(IWin32Window sahip, Vaka vaka)
    {
        if (vaka.OlayAnlatimi is null)
            return;

        string metin = vaka.OlayAnlatimi + "\n\n— — —\n" + (vaka.BulmacaMi
            ? "Bu bir eğitim vakası; çözümü önceden biliniyor. Sorgu yapılmaz; şüphelilerin ifadeleri, deliller ve " +
              "tanık ifadeleri vaka dosyasında. Bir satırın " +
              "tamamını okumak için üzerine çift tıklayın. Suçluyu bulduğunuzda \"Suçluyu Seç\" butonuna basın."
            : "Şüpheliler ve deliller vaka dosyasında. Vakayı Asistan ve sorgu odasıyla inceleyebilir, " +
              "kararınızı verdiğinizde \"Vakayı Kapat\" ile suçluyu seçebilirsiniz.");
        using var form = new OkumaForm($"Olay Anlatımı — {vaka.Baslik}", vaka.Baslik, metin);
        form.ShowDialog(sahip);
    }

    public static void DelilGoster(IWin32Window sahip, Delil delil)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Bulunma tarihi: {delil.BulunmaTarihi:dd.MM.yyyy}");
        sb.AppendLine($"İlgili şüpheli: {delil.Supheli?.TamAd ?? "İlişkisiz"}");
        sb.AppendLine(delil switch
        {
            Parmakizi p => $"Netlik: %{p.NetlikYuzdesi:0}",
            Belge b => $"Belge: {(b.OrijinalMi ? "orijinal" : "kopya")}, {(b.ImzaliMi ? "imzalı" : "imzasız")}",
            KameraKaydi k => $"Kamera: {k.KameraKonumu}, {k.Kalite.GorunenAd()} kalite",
            TanikIfadesi t => $"Tanık: {t.TanikAdi} (şüpheliyle ilişkisi: {t.Iliski.GorunenAd()}, " +
                              $"{t.GorusMesafesiMetre:0} m uzaktan)",
            _ => ""
        });
        if (delil.SahteMi)
            sb.AppendLine("Bu delili sahte olarak işaretlediniz.");
        sb.AppendLine().AppendLine("AÇIKLAMA").AppendLine(delil.Aciklama);
        if (delil is TanikIfadesi tanik)
            sb.AppendLine().AppendLine("TANIĞIN İFADESİ").AppendLine($"\"{tanik.Ifade}\"");

        using var form = new OkumaForm("Delil", delil.TurAdi, sb.ToString());
        form.ShowDialog(sahip);
    }

    public static void SupheliGoster(IWin32Window sahip, Supheli supheli)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Yaş: {supheli.Yas}");
        sb.AppendLine($"Alibi: {(supheli.AlibiVarMi ? "Var" : "Yok")}");
        sb.AppendLine().AppendLine("MOTİVASYON").AppendLine(supheli.Motivasyon);
        if (supheli.Ifade is not null)
            sb.AppendLine().AppendLine("ŞÜPHELİNİN İFADESİ").AppendLine($"\"{supheli.Ifade}\"");
        sb.AppendLine().AppendLine("İLGİLİ DELİLLER");
        if (supheli.Deliller.Count == 0)
            sb.AppendLine("Bu şüpheliyle ilişkili delil yok.");
        foreach (var d in supheli.Deliller.OrderBy(d => d.BulunmaTarihi))
            sb.AppendLine($"- {d.TurAdi}: {d.Aciklama}");

        using var form = new OkumaForm("Şüpheli", supheli.TamAd, sb.ToString());
        form.ShowDialog(sahip);
    }

    /// <summary>Kapanmış eğitim vakasının sonucunu ve çözümünü gösterir.</summary>
    public static void SonucuGoster(IWin32Window sahip, Vaka vaka)
    {
        if (vaka.Bulmaca is null || !vaka.CozumGorunurMu)
            return;

        bool dogru = vaka.BulmacaDogruCozulduMu == true;
        string gercek = vaka.Supheliler.FirstOrDefault(s => s.Id == vaka.Bulmaca.GercekSucluId)?.TamAd ?? "bilinmiyor";
        string baslik = dogru ? $"DOĞRU! Suçlu {gercek}." : $"YANLIŞ! Gerçek suçlu {gercek}.";

        var sb = new StringBuilder();
        sb.AppendLine(dogru
            ? $"Tebrikler dedektif, {gercek} adlı şüpheliyi doğru seçtiniz."
            : $"{vaka.SucluSupheli?.TamAd} adlı şüpheliyi seçtiniz; ama gerçek suçlu {gercek}.");
        sb.AppendLine().AppendLine("ÇÖZÜM").AppendLine(vaka.Bulmaca.CozumAciklamasi);
        sb.AppendLine().AppendLine("ADIM ADIM ÇÖZÜM YOLU");
        int sira = 1;
        foreach (string adim in vaka.Bulmaca.CozumAdimlari)
            sb.AppendLine($"{sira++}. {adim}").AppendLine();

        using var form = new OkumaForm($"Eğitim Vakasının Çözümü — {vaka.Baslik}", baslik, sb.ToString().TrimEnd(),
                                       dogru ? Color.SeaGreen : Color.Firebrick);
        form.ShowDialog(sahip);
    }
}
