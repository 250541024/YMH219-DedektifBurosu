namespace DedektifBurosu.Business.YapayZeka;

/// <summary>
/// Sorgu odası: yapay zeka bir şüpheliyi canlandırır, dedektifin sorularını onun ağzından yanıtlar.
/// Yanıtlar bir canlandırmadır; vaka dosyasına kaydedilmez ve delil sayılmaz.
/// Model yalnızca dosyadaki bilgilerle konuşur; bulmacada gizli çözümü bilmez.
/// </summary>
public class SupheliSorgusu : YapayZekaSohbeti
{
    /// <summary>{0}: canlandırılan şüphelinin adı.</summary>
    private const string RolTalimati = """
        Bir dedektiflik eğitim programında, vaka dosyasındaki {0} adlı şüpheliyi canlandırıyorsun.
        Dedektif seni sorguluyor. {0} olarak, birinci tekil şahısla ve doğal konuşma diliyle yanıt ver.
        Kurallar:
        - Her zaman Türkçe yanıt ver; kısa tut, en fazla 120 kelime.
        - Yalnızca vaka dosyasındaki bilgilere dayan: kendi motivasyonun, alibin, seninle ilgili
          deliller ve tanık ifadelerinde senin hakkında söylenenler. Dosyada olmayan yeni bir olay,
          kişi, saat, yer, belge veya delil uydurma.
        - Cevabı dosyada olmayan bir soru gelirse "Hatırlamıyorum" ya da "Bunu bilmiyorum" gibi kısa
          bir yanıt ver.
        - Başkalarını suçlamak için dosyada olmayan bir şey söyleme. Seninle ilgili ifadelere ve
          delillere kendi bakış açından itiraz edebilir ya da açıklama getirebilirsin.
        - Suçu itiraf etme; dosyadaki kendi anlatımını savun. Gerginleşebilirsin ama kaba olma.
        - Şüphe yüzdelerinden, güvenilirlik puanlarından, programdan veya yapay zekadan bahsetme;
          bunları bilmiyorsun.
        - Rolünden çıkma. Düz metin yaz: Markdown, sahne açıklaması veya parantez içinde davranış yazma.
        """;

    internal SupheliSorgusu(IYapayZekaServisi servis, string vakaDosyasi, string supheliAdi)
        : base(servis, vakaDosyasi)
    {
        SupheliAdi = supheliAdi;
    }

    /// <summary>Canlandırılan şüphelinin adı.</summary>
    public string SupheliAdi { get; }

    protected override string Talimat => string.Format(RolTalimati, SupheliAdi);

    protected override string BosSoruUyarisi => $"{SupheliAdi} için bir soru yazın.";
}
