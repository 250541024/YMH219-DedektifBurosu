using System.Text.RegularExpressions;

namespace DedektifBurosu.Business.YapayZeka;

/// <summary>
/// Vaka dosyası üzerine yapay zeka ile yapılan bir sohbetin ortak kısmı: vaka metnini ilk mesajla
/// gönderir, soru-yanıt geçmişini tutar, yanıtı temizler. Modelin nasıl davranacağını
/// (Talimat) alt sınıflar belirler: VakaAsistani yardımcı asistan, SupheliSorgusu şüpheli rolü.
/// </summary>
public abstract class YapayZekaSohbeti
{
    private readonly List<SohbetMesaji> _gecmis = new();

    protected YapayZekaSohbeti(IYapayZekaServisi servis, string vakaDosyasi)
    {
        Servis = servis;
        VakaDosyasi = vakaDosyasi;
    }

    protected IYapayZekaServisi Servis { get; }

    /// <summary>Modele verilen vaka metni.</summary>
    protected string VakaDosyasi { get; }

    /// <summary>Modelin rolü ve kuralları.</summary>
    protected abstract string Talimat { get; }

    /// <summary>Boş soru gönderilince gösterilecek uyarı.</summary>
    protected virtual string BosSoruUyarisi => "Göndermek için bir soru yazın.";

    /// <summary>
    /// Soruyu gönderir. Önceki soru ve yanıtlar da gönderilir; böylece devam soruları anlaşılır.
    /// </summary>
    public async Task<string> SorAsync(string soru, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(soru))
            throw new YapayZekaException(BosSoruUyarisi);

        // İlk mesaj vaka dosyasını taşır; sonraki sorular ona eklenir.
        string mesaj = _gecmis.Count == 0 ? $"VAKA DOSYASI\n{VakaDosyasi}\n\nİSTEK\n{soru.Trim()}" : soru.Trim();
        var gonderilecek = new List<SohbetMesaji>(_gecmis) { new(true, mesaj) };

        string yanit = Temizle(await Servis.YanitAlAsync(Talimat, gonderilecek, iptal));

        // Geçmişe yalnızca yanıt gelince eklenir; hata olursa soru tekrar sorulabilir.
        _gecmis.Add(new SohbetMesaji(true, mesaj));
        _gecmis.Add(new SohbetMesaji(false, yanit));
        return yanit;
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
