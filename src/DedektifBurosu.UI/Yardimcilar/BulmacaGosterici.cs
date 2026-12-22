using DedektifBurosu.Entities.Vakalar;
using DedektifBurosu.UI.Forms;

namespace DedektifBurosu.UI.Yardimcilar;

/// <summary>Vakanın olay anlatımını ve eğitim vakasının sonucunu gösterir.</summary>
public static class BulmacaGosterici
{
    public static void OlayAnlatiminiGoster(IWin32Window sahip, Vaka vaka)
    {
        var ifadeler = AyrintiMetni.Ifadeler(vaka);
        if (vaka.OlayAnlatimi is null && ifadeler.Count == 0)
            return;

        string yonerge = vaka.BulmacaMi
            ? "Bu bir eğitim vakası; çözümü önceden biliniyor. Yukarıdaki \"İfadeler ve Sorgular\" " +
              "bölümü herkesin anlattığını gösterir. Bir delili seçince " +
              "tamamı sağda görünür. Suçluyu bulduğunuzda \"Suçluyu Seç\" butonuna basın."
            : "Şüpheliler ve deliller vaka dosyasında. Yukarıdaki \"İfadeler ve Sorgular\" bölümü herkesin anlattığını gösterir. " +
              "Vakayı Asistan ile inceleyebilir, " +
              "kararınızı verdiğinizde \"Vakayı Kapat\" ile suçluyu seçebilirsiniz.";
        using var form = new OkumaForm($"Olay Anlatımı — {vaka.Baslik}", vaka.Baslik,
                                       new() { new("", vaka.OlayAnlatimi ?? "Bu vakanın olay anlatımı yazılmamış."), new("Ne yapmalı?", yonerge) });
        form.IfadeleriEkle("Olay Anlatımı", ifadeler);
        form.ShowDialog(sahip);
    }

    /// <summary>Kapanmış eğitim vakasının sonucunu ve çözümünü gösterir.</summary>
    public static void SonucuGoster(IWin32Window sahip, Vaka vaka)
    {
        if (vaka.Bulmaca is null || !vaka.CozumGorunurMu)
            return;

        bool dogru = vaka.BulmacaDogruCozulduMu == true;
        string gercek = vaka.Supheliler.FirstOrDefault(s => s.Id == vaka.Bulmaca.GercekSucluId)?.TamAd ?? "bilinmiyor";
        string baslik = dogru ? $"Doğru! Suçlu {gercek}." : $"Yanlış. Gerçek suçlu {gercek}.";

        string sonuc = dogru
            ? $"Tebrikler dedektif, {gercek} adlı şüpheliyi doğru seçtiniz."
            : $"{vaka.SucluSupheli?.TamAd} adlı şüpheliyi seçtiniz; ama gerçek suçlu {gercek}.";
        var adimlar = vaka.Bulmaca.CozumAdimlari.Select((adim, i) => $"{i + 1}. {adim}");
        var bolumler = new List<Bolum>
        {
            new("", sonuc),
            new("Çözüm", vaka.Bulmaca.CozumAciklamasi),
            new("Adım adım çözüm yolu", string.Join("\n\n", adimlar))
        };

        using var form = new OkumaForm($"Eğitim Vakasının Çözümü — {vaka.Baslik}", baslik, bolumler,
                                       dogru ? Tema.CozulenVaka : Tema.Hata);
        form.IfadeleriEkle("Çözüm", AyrintiMetni.Ifadeler(vaka));
        form.ShowDialog(sahip);
    }
}
