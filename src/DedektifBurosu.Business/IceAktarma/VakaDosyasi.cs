using System.Globalization;
using System.Text.Json;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Business.IceAktarma;

/// <summary>
/// Dışarıdan alınan vaka dosyasının (JSON) hali. Dosya okunur, her alan varlık sınıflarının
/// kendi doğrulamasından geçerek Vaka, Şüpheli ve Delil nesnelerine çevrilir.
/// "cozum" bölümü isteğe bağlıdır: varsa vaka bir eğitim vakası olur ve dedektifin kararı
/// kontrol edilir; yoksa cevabı bilinmeyen gerçek bir vakadır.
/// </summary>
public record VakaDosyasi(
    string? Baslik, string? Tur, string? AcilisTarihi, string? OlayAnlatimi,
    List<VakaDosyasi.SupheliBilgisi>? Supheliler,
    List<VakaDosyasi.DelilBilgisi>? Deliller,
    VakaDosyasi.CozumBilgisi? Cozum)
{
    public record SupheliBilgisi(string? Ad, string? Soyad, int Yas, string? Motivasyon, bool AlibiVar, string? Ifade = null);

    public record DelilBilgisi(
        string? Tur, string? Aciklama, string? BulunmaTarihi, string? IlgiliSupheli,
        double? NetlikYuzdesi,
        bool? OrijinalMi, bool? ImzaliMi,
        string? TanikAdi, string? Iliski, double? GorusMesafesiMetre, bool? LehineMi, string? Ifade,
        string? KameraKonumu, string? Kalite);

    public record CozumBilgisi(string? GercekSuclu, string? Aciklama, List<string>? CozumYolu);

    private static readonly JsonSerializerOptions Ayarlar = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>JSON metnini okur; biçim bozuksa anlaşılır bir Türkçe mesaj verir.</summary>
    public static VakaDosyasi Oku(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<VakaDosyasi>(json, Ayarlar)
                   ?? throw new VakaDosyasiException("Vaka dosyası boş.");
        }
        catch (JsonException hata)
        {
            string yer = hata.LineNumber is long satir ? $" ({satir + 1}. satır civarı)" : "";
            throw new VakaDosyasiException($"Vaka dosyası geçerli bir JSON değil{yer}.");
        }
    }

    /// <summary>
    /// Vakayı şüpheli ve delilleriyle oluşturur. Dosyada çözüm varsa gerçek suçlu ve çözüm de
    /// döndürülür (şüpheliler kaydedilince atanabildiği için ayrı); yoksa ikisi de boştur.
    /// </summary>
    public (Vaka Vaka, Supheli? GercekSuclu, BulmacaBilgisi? Bulmaca) Olustur()
    {
        if (Supheliler is not { Count: > 0 })
            throw new VakaDosyasiException("Vaka dosyasında en az bir şüpheli olmalıdır.");
        if (Cozum is not null && Supheliler.Count < 2)
            throw new VakaDosyasiException("Eğitim vakasında en az iki şüpheli olmalıdır.");
        if (Deliller is not { Count: > 0 })
            throw new VakaDosyasiException("Vaka dosyasında en az bir delil olmalıdır.");

        var vaka = new Vaka(Zorunlu(Baslik, "baslik"), Sec<VakaTuru>(Tur, "tur"),
                            Tarih(AcilisTarihi, "acilisTarihi"));
        try
        {
            vaka.OlayAnlatimi = Zorunlu(OlayAnlatimi, "olayAnlatimi");
        }
        catch (BuroException hata) when (hata is not VakaDosyasiException)
        {
            throw new VakaDosyasiException($"Olay anlatımı hatalı: {hata.Message}");
        }

        var adlar = new Dictionary<string, Supheli>(StringComparer.CurrentCultureIgnoreCase);
        foreach (var s in Supheliler)
        {
            var supheli = new Supheli(Zorunlu(s.Ad, "ad"), Zorunlu(s.Soyad, "soyad"), s.Yas,
                                      Zorunlu(s.Motivasyon, "motivasyon"), s.AlibiVar) { Ifade = s.Ifade };
            if (!adlar.TryAdd(supheli.TamAd, supheli))
                throw new VakaDosyasiException($"\"{supheli.TamAd}\" adlı şüpheli iki kez yazılmış.");
            vaka.SupheliEkle(supheli);
        }

        Supheli? Bul(string? ad, string alan) =>
            string.IsNullOrWhiteSpace(ad) ? null
            : adlar.TryGetValue(ad.Trim(), out var s) ? s
            : throw new VakaDosyasiException($"\"{alan}\" alanındaki \"{ad}\" şüpheliler arasında yok.");

        for (int i = 0; i < Deliller.Count; i++)
        {
            var d = Deliller[i];
            try
            {
                vaka.DelilEkle(DelilOlustur(d), Bul(d.IlgiliSupheli, "ilgiliSupheli"));
            }
            catch (BuroException hata) when (hata is not VakaDosyasiException)
            {
                throw new VakaDosyasiException($"{i + 1}. delil hatalı: {hata.Message}");
            }
        }

        // Çözüm yoksa gerçek vaka: cevabı kimse bilmez, kararı dedektif verir.
        if (Cozum is null)
            return (vaka, null, null);

        var gercekSuclu = Bul(Cozum.GercekSuclu, "gercekSuclu")
                          ?? throw new VakaDosyasiException("Çözümde gerçek suçlu yazılmamış.");
        var bulmaca = new BulmacaBilgisi(Zorunlu(Cozum.Aciklama, "cozum.aciklama"),
                                         Cozum.CozumYolu ?? new List<string>());
        return (vaka, gercekSuclu, bulmaca);
    }

    private static Delil DelilOlustur(DelilBilgisi d)
    {
        string aciklama = Zorunlu(d.Aciklama, "aciklama");
        DateTime tarih = Tarih(d.BulunmaTarihi, "bulunmaTarihi");

        return Zorunlu(d.Tur, "tur") switch
        {
            "Parmak İzi" => new Parmakizi(aciklama, tarih, Gerekli(d.NetlikYuzdesi, "netlikYuzdesi")),
            "Belge" => new Belge(aciklama, tarih, Gerekli(d.OrijinalMi, "orijinalMi"), Gerekli(d.ImzaliMi, "imzaliMi")),
            "Tanık İfadesi" => new TanikIfadesi(aciklama, tarih, Zorunlu(d.TanikAdi, "tanikAdi"),
                                                Zorunlu(d.Ifade, "ifade"), Sec<TanikIliskisi>(d.Iliski, "iliski"),
                                                Gerekli(d.GorusMesafesiMetre, "gorusMesafesiMetre"), d.LehineMi ?? false),
            "Kamera Kaydı" => new KameraKaydi(aciklama, tarih, Sec<GoruntuKalitesi>(d.Kalite, "kalite"),
                                              Zorunlu(d.KameraKonumu, "kameraKonumu")),
            var tur => throw new VakaDosyasiException($"\"{tur}\" diye bir delil türü yok.")
        };
    }

    // ---------- Alan okuma yardımcıları ----------

    private static string Zorunlu(string? deger, string alan) =>
        string.IsNullOrWhiteSpace(deger) ? throw new VakaDosyasiException($"\"{alan}\" alanı boş.") : deger.Trim();

    private static T Gerekli<T>(T? deger, string alan) where T : struct =>
        deger ?? throw new VakaDosyasiException($"\"{alan}\" alanı eksik.");

    private static DateTime Tarih(string? deger, string alan) =>
        DateTime.TryParseExact(Zorunlu(deger, alan), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                               DateTimeStyles.None, out var tarih)
            ? tarih
            : throw new VakaDosyasiException($"\"{alan}\" alanı GG.AA.YYYY biçiminde olmalı.");

    /// <summary>Türkçe görünen adı ("Hırsızlık", "Rakip" gibi) enum değerine çevirir.</summary>
    private static T Sec<T>(string? deger, string alan) where T : struct, Enum
    {
        string metin = Zorunlu(deger, alan);
        foreach (var secenek in Enum.GetValues<T>())
            if (string.Equals(secenek.GorunenAd(), metin, StringComparison.CurrentCultureIgnoreCase))
                return secenek;

        string gecerli = string.Join(", ", Enum.GetValues<T>().Select(s => s.GorunenAd()));
        throw new VakaDosyasiException($"\"{alan}\" alanı şunlardan biri olmalı: {gecerli}.");
    }
}
