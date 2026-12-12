using System.Text;
using System.Text.RegularExpressions;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Business.YapayZeka;

/// <summary>
/// Bir vaka için yapay zeka asistanı. Vakanın bilgilerini metne çevirip modele verir,
/// sohbet geçmişini tutar. Hangi modelin kullanıldığını bilmez (IYapayZekaServisi).
/// </summary>
public class VakaAsistani
{
    private const string SistemTalimati = """
        Sen bir dedektif bürosunda çalışan yardımcı bir yapay zeka asistanısın.
        Görevin, dedektife verilen vaka dosyasını incelemesinde yardım etmek.
        Kurallar:
        - Her zaman Türkçe yanıt ver.
        - Yalnızca vaka dosyasındaki bilgilere dayan; dosyada olmayan olay, kişi veya kanıt uydurma.
          Bir bilgi dosyada yoksa bunu açıkça söyle.
        - Kimseyi kesin olarak suçlama. Değerlendirme yap, son kararın dedektife ait olduğunu unutma.
        - Şüphe yüzdeleri basit bir puanlama modelinden gelir; bunları kesin gerçek gibi sunma.
        - Düz metin yaz: Markdown kullanma (yıldız, diyez, kalın yazı yok). Başlıkları BÜYÜK HARFLE,
          maddeleri "- " ile yaz.
        - Kısa ve net ol; en fazla 250 kelime kullan.
        """;

    private const string AnalizIstegi = """
        Bu vaka dosyasını incele ve şu başlıklarla kısa bir değerlendirme yaz:
        ÖZET: Vakayı iki üç cümleyle özetle.
        ÇELİŞKİLER VE ZAYIF NOKTALAR: Tanık ifadeleri, alibiler ve deliller arasındaki çelişkileri,
        zayıf veya sahte olabilecek delilleri belirt.
        ÖNERİLER: Dedektifin bir sonraki adımda neyi araştırması gerektiğini maddeler halinde yaz.
        DEĞERLENDİRME: Şu anki bilgilere göre en güçlü şüpheliyi ve nedenini belirt; kesin olmadığını vurgula.
        """;

    private readonly IYapayZekaServisi _servis;
    private readonly string _vakaMetni;
    private readonly List<SohbetMesaji> _gecmis = new();

    public VakaAsistani(IYapayZekaServisi servis, Vaka vaka)
    {
        _servis = servis;
        _vakaMetni = VakaMetni(vaka);
    }

    /// <summary>Vakanın genel değerlendirmesini ister.</summary>
    public Task<string> AnalizEtAsync(CancellationToken iptal = default) => SorAsync(AnalizIstegi, iptal);

    /// <summary>
    /// Dedektifin sorusunu gönderir. Önceki soru ve yanıtlar da gönderilir; böylece
    /// "peki ya Kemal?" gibi devam soruları anlaşılır.
    /// </summary>
    public async Task<string> SorAsync(string soru, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
            throw new YapayZekaException("Asistana sormak için bir soru yazın.");

        // İlk mesaj vaka dosyasını taşır; sonraki sorular ona eklenir.
        string mesaj = _gecmis.Count == 0 ? $"VAKA DOSYASI\n{_vakaMetni}\n\nİSTEK\n{soru.Trim()}" : soru.Trim();
        var gonderilecek = new List<SohbetMesaji>(_gecmis) { new(true, mesaj) };

        string yanit = Temizle(await _servis.YanitAlAsync(SistemTalimati, gonderilecek, iptal));

        // Geçmişe yalnızca yanıt gelince eklenir; hata olursa soru tekrar sorulabilir.
        _gecmis.Add(new SohbetMesaji(true, mesaj));
        _gecmis.Add(new SohbetMesaji(false, yanit));
        return yanit;
    }

    /// <summary>Vakayı modelin okuyacağı düz metne çevirir.</summary>
    public static string VakaMetni(Vaka vaka)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Başlık: {vaka.Baslik}");
        sb.AppendLine($"Tür: {vaka.Tur.GorunenAd()}");
        sb.AppendLine($"Açılış tarihi: {vaka.AcilisTarihi:dd.MM.yyyy}");
        sb.AppendLine($"Sorumlu dedektif: {vaka.Dedektif?.TamAd ?? "Atanmadı"}");
        sb.AppendLine($"Durum: {vaka.Durum.GorunenAd()}");
        if (!vaka.AcikMi)
        {
            sb.AppendLine($"Dedektifin seçtiği suçlu: {vaka.SucluSupheli?.TamAd}");
            if (vaka.KapanisNotu is not null)
                sb.AppendLine($"Kapanış notu: {vaka.KapanisNotu}");
        }

        sb.AppendLine();
        sb.AppendLine("ŞÜPHELİLER");
        foreach (var s in vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi))
            sb.AppendLine($"- {s.TamAd}, {s.Yas} yaşında. Motivasyon: {s.Motivasyon.TrimEnd('.')}. " +
                          $"Alibi: {(s.AlibiVarMi ? "doğrulanmış alibisi var" : "yok")}. Şüphe yüzdesi: %{s.SupheYuzdesi:0.0}");

        sb.AppendLine();
        sb.AppendLine("DELİLLER");
        foreach (var d in vaka.Deliller.OrderBy(d => d.BulunmaTarihi))
        {
            sb.Append($"- {d.Ozetle()}. Bulunma: {d.BulunmaTarihi:dd.MM.yyyy}. " +
                      $"İlgili şüpheli: {d.Supheli?.TamAd ?? "yok"}. Güvenilirlik puanı: {d.EtkinGuvenilirlik:0}/100.");
            if (d.SahteMi)
                sb.Append(" DEDEKTİF BU DELİLİ SAHTE OLARAK İŞARETLEDİ.");
            if (d is TanikIfadesi tanik)
                sb.Append($" Tanığın ifadesi: \"{tanik.Ifade}\"");
            sb.AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine("Puanlama: Şüphelinin skoru ona bağlı delillerin puan toplamıdır; alibisi varsa yarıya iner, " +
                      "sahte delil 0 puan alır. Şüphe yüzdesi bu skorların oranıdır.");
        return sb.ToString();
    }

    /// <summary>Model kurala rağmen Markdown kullanırsa işaretleri temizler.</summary>
    private static string Temizle(string metin)
    {
        metin = metin.Replace("**", "").Replace("__", "");
        metin = Regex.Replace(metin, @"^\s*#+\s*", "", RegexOptions.Multiline);
        metin = Regex.Replace(metin, @"^(\s*)[*•]\s+", "$1- ", RegexOptions.Multiline);
        return metin.Trim();
    }
}
