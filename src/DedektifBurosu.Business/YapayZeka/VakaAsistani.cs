using System.Text;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Business.YapayZeka;

/// <summary>
/// Bir vaka için yapay zeka asistanı. Vakanın bilgilerini metne çevirip modele verir,
/// sohbet geçmişini tutar. Hangi modelin kullanıldığını bilmez (IYapayZekaServisi).
/// </summary>
public class VakaAsistani : YapayZekaSohbeti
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
        - Kısa ve net ol; en fazla 300 kelime kullan.
        """;

    private const string AnalizIstegi = """
        Bu vaka dosyasını incele ve şu başlıklarla kısa bir değerlendirme yaz:
        ÖZET: Vakayı iki üç cümleyle özetle.
        ÇELİŞKİLER VE ZAYIF NOKTALAR: Tanık ifadeleri, alibiler ve deliller arasındaki çelişkileri,
        zayıf veya sahte olabilecek delilleri belirt.
        ÖNERİLER: Dedektifin bir sonraki adımda neyi araştırması gerektiğini maddeler halinde yaz.
        TAHMİN: Kendi incelemene göre her şüpheliye, toplamı 100 olan bir suçluluk yüzdesi ver ve bir
        cümleyle nedenini yaz ("- Ad Soyad: %yüzde — neden"). Bu yüzdeler puanlama modelininkinden
        farklı olabilir; farklıysa nedenini söyle.
        DEĞERLENDİRME: En güçlü şüpheliyi ve nedenini belirt; bunun bir tahmin olduğunu, kararın
        dedektife ait olduğunu vurgula.
        """;

    /// <summary>
    /// Açık eğitim vakasında eklenen kurallar. Asistan gizli çözümü bilmez; dosyayı kendisi inceleyip
    /// bir tahmin yapar. Suçluyu seçip vakayı kapatmak dedektife kalır.
    /// </summary>
    private const string BulmacaTalimati = """

        BU VAKA BİR EĞİTİM VAKASIDIR. Gerçek çözüm sana verilmedi; vakayı yalnızca dosyadaki
        bilgilerle sen çözmeye çalışıyorsun.
        - Saatleri, tanık ifadelerini ve belgeleri dikkatle karşılaştır. İlk bakışta en şüpheli
          görünen kişiye hemen karar verme; yanıltıcı olabilecek delilleri ve alibileri sorgula.
        - Dedektif tahminini sorarsa her şüpheliye, toplamı 100 olan bir suçluluk yüzdesi ver
          ve nedenini açıkla. Bunun bir tahmin olduğunu, son kararın dedektife ait olduğunu belirt.
        - Yüzdeli tahmin listesini yalnızca tahmin istendiğinde yaz. Diğer sorulara (örneğin
          "Neden Selim değil?") listeyi tekrarlamadan, doğrudan ve kısaca yanıt ver.
        - Dosyada olmayan ihtimaller uydurma (örneğin suç ortaklığı, gizli bir kişi).
        - Şüphelileri canlandırma, onların ağzından konuşma. Bu bir eğitim vakasıdır; şüphelilerin
          söyledikleri yalnızca dosyadaki ifadeleridir.
        - Bu vakada en fazla 300 kelime kullanabilirsin.
        """;

    private const string TahminIstegi = """
        Vaka dosyasını dikkatle incele: saatleri, tanık ifadelerini ve belgeleri birbiriyle
        karşılaştır, çelişkileri ve yanıltıcı olabilecek delilleri bul. Sonra şu biçimde yanıt ver:
        TAHMİN
        - Ad Soyad: %yüzde — bir iki cümlelik neden (her şüpheli için, en yüksekten en düşüğe;
          yüzdelerin toplamı 100 olsun)
        EN GÜÇLÜ ŞÜPHELİ: Ad Soyad
        GEREKÇE: Bu kişiyi gösteren en önemli çelişkileri maddeler halinde yaz.
        Son satırda bunun bir tahmin olduğunu ve kararın dedektife ait olduğunu belirt.
        """;

    /// <summary>{0}: sorgulanacak şüphelinin adı.</summary>
    private const string SorguIstegi = """
        {0} adlı şüpheliyi sorgulayacak dedektif için 5 sorgu sorusu hazırla.
        - Sorular bu kişinin motivasyonuna, alibisine, ona bağlı delillere ve tanık ifadelerindeki
          ayrıntılara dayansın; her soru dosyadaki belirli bir bilgiye (saat, yer, belge, ifade) işaret etsin.
        - Sorulardaki saatleri, yerleri ve kişi adlarını dosyada yazdığı gibi kullan; bir saatin kime
          ait olduğunu karıştırma ve dosyada olmayan bir ayrıntıyı soruya koyma.
        - Sorulan kişiye doğrudan "siz" diye hitap et. Soruları suçlayıcı değil, açıklama isteyen
          bir dille yaz.
        - Soruları 1'den 5'e "1. " biçiminde numaralandır; numaranın başına "- " koyma. Her sorunun altına "Amaç:" ile başlayan bir cümlede bu
          sorunun neyi ortaya çıkarmaya çalıştığını yaz.
        """;

    private readonly List<string> _supheliler;

    public VakaAsistani(IYapayZekaServisi servis, Vaka vaka) : base(servis, VakaMetni(vaka))
    {
        _supheliler = vaka.Supheliler.Select(s => s.TamAd).ToList();
        BulmacaModu = vaka.BulmacaMi && vaka.AcikMi;
        EgitimVakasi = vaka.BulmacaMi;
    }

    /// <summary>Açık bulmacada asistan çözümü bilmeden kendi tahminini ve yüzdelerini verir.</summary>
    public bool BulmacaModu { get; }

    /// <summary>Eğitim vakası sabit bir senaryodur: sorgu yapılmaz, şüpheliler yalnızca dosyadaki ifadeleriyle konuşur.</summary>
    public bool EgitimVakasi { get; }

    protected override string Talimat => BulmacaModu ? SistemTalimati + BulmacaTalimati : SistemTalimati;

    /// <summary>Vakanın genel değerlendirmesini, bulmacada ise suçluluk tahminini ister.</summary>
    public Task<string> AnalizEtAsync(CancellationToken iptal = default) =>
        SorAsync(BulmacaModu ? TahminIstegi : AnalizIstegi, iptal);

    /// <summary>
    /// Şüpheliyi sorgulamak için dosyadaki bilgilere dayanan 5 soru hazırlatır.
    /// Sorular sohbete eklenir; dedektif ardından "2. soruyu açıkla" gibi devam edebilir.
    /// </summary>
    public Task<string> SorguSorulariAsync(string supheliAdi, CancellationToken iptal = default)
    {
        SupheliyiDogrula(supheliAdi);
        return SorAsync(string.Format(SorguIstegi, supheliAdi), iptal);
    }

    protected override string BosSoruUyarisi => "Asistana sormak için bir soru yazın.";

    /// <summary>
    /// Sorgu odasını açar: yapay zeka bu şüpheliyi canlandırır. Asistanla aynı vaka metnini
    /// ve aynı servisi kullanır, yalnızca talimatı farklıdır.
    /// </summary>
    public SupheliSorgusu SorguBaslat(string supheliAdi)
    {
        SupheliyiDogrula(supheliAdi);
        return new SupheliSorgusu(Servis, VakaDosyasi, supheliAdi);
    }

    private void SupheliyiDogrula(string supheliAdi)
    {
        // Eğitim vakasında yapay zekanın ürettiği cevaplar senaryoya yeni bilgi katabilir; sorgu kapalıdır.
        if (EgitimVakasi)
            throw new YapayZekaException("Eğitim vakalarında sorgu yapılmaz. Şüphelilerin ifadeleri vaka dosyasındadır; okumak için şüpheliyi seçin.");
        if (!_supheliler.Contains(supheliAdi))
            throw new YapayZekaException($"{supheliAdi} bu vakanın şüphelileri arasında yok.");
    }

    /// <summary>
    /// Vakayı modelin okuyacağı düz metne çevirir. Açık bulmacada gizli çözüm metne hiç girmez,
    /// böylece asistanın tahmini kendi incelemesine dayanır. Programın puanlama modelinin
    /// yüzdeleri de verilmez; asistan onlara bakıp yanıltıcı delillere kapılmasın.
    /// </summary>
    public static string VakaMetni(Vaka vaka)
    {
        bool yuzdelerGizli = vaka.BulmacaMi && vaka.AcikMi;
        var sb = new StringBuilder();
        sb.AppendLine($"Başlık: {vaka.Baslik}");
        sb.AppendLine($"Tür: {vaka.Tur.GorunenAd()}");
        sb.AppendLine($"Açılış tarihi: {vaka.AcilisTarihi:dd.MM.yyyy}");
        if (vaka.Ekip is not null)
            sb.AppendLine($"Soruşturan ekip: {vaka.Ekip.Ad}");
        sb.AppendLine($"Sorumlu dedektif: {vaka.Dedektif?.TamAd ?? "Atanmadı"}");
        sb.AppendLine($"Durum: {vaka.Durum.GorunenAd()}");
        if (!vaka.AcikMi)
        {
            sb.AppendLine($"Dedektifin seçtiği suçlu: {vaka.SucluSupheli?.TamAd}");
            if (vaka.KapanisNotu is not null)
                sb.AppendLine($"Kapanış notu: {vaka.KapanisNotu}");
        }

        if (vaka.OlayAnlatimi is not null)
        {
            sb.AppendLine();
            sb.AppendLine("OLAY ANLATIMI");
            sb.AppendLine(vaka.OlayAnlatimi);
        }

        sb.AppendLine();
        sb.AppendLine("ŞÜPHELİLER");
        var supheliler = yuzdelerGizli ? vaka.Supheliler.OrderBy(s => s.TamAd)
                                       : vaka.Supheliler.OrderByDescending(s => s.SupheYuzdesi);
        foreach (var s in supheliler)
            sb.AppendLine($"- {s.TamAd}, {s.Yas} yaşında. Motivasyon: {s.Motivasyon.TrimEnd('.')}. " +
                          $"Alibi: {(s.AlibiVarMi ? "alibisi olduğunu söylüyor" : "yok")}." +
                          (yuzdelerGizli ? "" : $" Şüphe yüzdesi: %{s.SupheYuzdesi:0.0}") +
                          (s.Ifade is null ? "" : $" Kendi ifadesi: \"{s.Ifade}\""));

        sb.AppendLine();
        sb.AppendLine("DELİLLER");
        foreach (var d in vaka.Deliller.OrderBy(d => d.BulunmaTarihi))
        {
            sb.Append($"- {d.Ozetle()}. Bulunma: {d.BulunmaTarihi:dd.MM.yyyy}. " +
                      $"İlgili şüpheli: {d.Supheli?.TamAd ?? "yok"}." +
                      (yuzdelerGizli ? "" : $" Güvenilirlik puanı: {d.EtkinGuvenilirlik:0}/100."));
            if (d.SahteMi)
                sb.Append(" DEDEKTİF BU DELİLİ SAHTE OLARAK İŞARETLEDİ.");
            if (d is TanikIfadesi tanik)
                sb.Append($" Tanığın ifadesi: \"{tanik.Ifade}\"");
            sb.AppendLine();
        }

        if (!yuzdelerGizli)
        {
            sb.AppendLine();
            sb.AppendLine("Puanlama: Şüphelinin skoru ona bağlı delillerin puan toplamıdır; alibisi varsa yarıya iner, " +
                          "sahte delil 0 puan alır. Şüphe yüzdesi bu skorların oranıdır.");
        }

        // Eğitim vakası kapandıysa çözüm artık gizli değildir; asistan dedektife açıklayabilir.
        if (vaka.Bulmaca is not null && vaka.CozumGorunurMu)
        {
            string gercek = vaka.Supheliler.FirstOrDefault(s => s.Id == vaka.Bulmaca.GercekSucluId)?.TamAd ?? "bilinmiyor";
            sb.AppendLine();
            sb.AppendLine($"EĞİTİM VAKASININ GERÇEK ÇÖZÜMÜ (vaka kapandı): Gerçek suçlu {gercek}.");
            sb.AppendLine(vaka.Bulmaca.CozumAciklamasi);
        }

        return sb.ToString();
    }
}
