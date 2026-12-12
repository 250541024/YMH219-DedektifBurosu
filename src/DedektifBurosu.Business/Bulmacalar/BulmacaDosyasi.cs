using System.Globalization;
using System.Text.Json;
using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Enums;
using DedektifBurosu.Entities.Exceptions;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;

namespace DedektifBurosu.Business.Bulmacalar;

/// <summary>
/// Bulmaca vakasının JSON dosyasındaki hali. Dosya okunur, her alan varlık sınıflarının
/// kendi doğrulamasından geçerek Vaka, Şüpheli ve Delil nesnelerine çevrilir.
/// </summary>
public record BulmacaDosyasi(
    string? Baslik, string? Tur, string? AcilisTarihi, string? OlayAnlatimi,
    List<BulmacaDosyasi.SupheliBilgisi>? Supheliler,
    List<BulmacaDosyasi.DelilBilgisi>? Deliller,
    BulmacaDosyasi.CozumBilgisi? Cozum)
{
    public record SupheliBilgisi(string? Ad, string? Soyad, int Yas, string? Motivasyon, bool AlibiVar);

    public record DelilBilgisi(
        string? Tur, string? Aciklama, string? BulunmaTarihi, string? IlgiliSupheli,
        double? NetlikYuzdesi,
        bool? OrijinalMi, bool? ImzaliMi,
        string? TanikAdi, string? Iliski, double? GorusMesafesiMetre, string? Ifade,
        string? KameraKonumu, string? Kalite);

    public record CozumBilgisi(string? GercekSuclu, string? Aciklama, List<string>? CozumYolu);

    private static readonly JsonSerializerOptions Ayarlar = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    /// <summary>JSON metnini okur; biçim bozuksa anlaşılır bir Türkçe mesaj verir.</summary>
    public static BulmacaDosyasi Oku(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<BulmacaDosyasi>(json, Ayarlar)
                   ?? throw new BulmacaDosyasiException("Bulmaca dosyası boş.");
        }
        catch (JsonException hata)
        {
            string yer = hata.LineNumber is long satir ? $" ({satir + 1}. satır civarı)" : "";
            throw new BulmacaDosyasiException($"Bulmaca dosyası geçerli bir JSON değil{yer}.");
        }
    }

    /// <summary>
    /// Vakayı şüpheli ve delilleriyle oluşturur. Gerçek suçlu, şüpheliler kaydedilince
    /// atanabileceği için ayrıca döndürülür.
    /// </summary>
    public (Vaka Vaka, Supheli GercekSuclu, BulmacaBilgisi Bulmaca) Olustur(Dedektif dedektif)
    {
        if (Supheliler is not { Count: >= 2 })
            throw new BulmacaDosyasiException("Bulmacada en az iki şüpheli olmalıdır.");
        if (Deliller is not { Count: > 0 })
            throw new BulmacaDosyasiException("Bulmacada en az bir delil olmalıdır.");
        if (Cozum is null)
            throw new BulmacaDosyasiException("Bulmacanın çözüm bölümü eksik.");

        var vaka = new Vaka(Zorunlu(Baslik, "baslik"), Sec<VakaTuru>(Tur, "tur"),
                            Tarih(AcilisTarihi, "acilisTarihi"), dedektif);

        var adlar = new Dictionary<string, Supheli>(StringComparer.CurrentCultureIgnoreCase);
        foreach (var s in Supheliler)
        {
            var supheli = new Supheli(Zorunlu(s.Ad, "ad"), Zorunlu(s.Soyad, "soyad"), s.Yas,
                                      Zorunlu(s.Motivasyon, "motivasyon"), s.AlibiVar);
            if (!adlar.TryAdd(supheli.TamAd, supheli))
                throw new BulmacaDosyasiException($"\"{supheli.TamAd}\" adlı şüpheli iki kez yazılmış.");
            vaka.SupheliEkle(supheli);
        }

        Supheli? Bul(string? ad, string alan) =>
            string.IsNullOrWhiteSpace(ad) ? null
            : adlar.TryGetValue(ad.Trim(), out var s) ? s
            : throw new BulmacaDosyasiException($"\"{alan}\" alanındaki \"{ad}\" şüpheliler arasında yok.");

        for (int i = 0; i < Deliller.Count; i++)
        {
            var d = Deliller[i];
            try
            {
                vaka.DelilEkle(DelilOlustur(d), Bul(d.IlgiliSupheli, "ilgiliSupheli"));
            }
            catch (BuroException hata) when (hata is not BulmacaDosyasiException)
            {
                throw new BulmacaDosyasiException($"{i + 1}. delil hatalı: {hata.Message}");
            }
        }

        var gercekSuclu = Bul(Cozum.GercekSuclu, "gercekSuclu")
                          ?? throw new BulmacaDosyasiException("Çözümde gerçek suçlu yazılmamış.");
        var bulmaca = new BulmacaBilgisi(Zorunlu(OlayAnlatimi, "olayAnlatimi"),
                                         Zorunlu(Cozum.Aciklama, "cozum.aciklama"),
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
                                                Gerekli(d.GorusMesafesiMetre, "gorusMesafesiMetre")),
            "Kamera Kaydı" => new KameraKaydi(aciklama, tarih, Sec<GoruntuKalitesi>(d.Kalite, "kalite"),
                                              Zorunlu(d.KameraKonumu, "kameraKonumu")),
            var tur => throw new BulmacaDosyasiException($"\"{tur}\" diye bir delil türü yok.")
        };
    }

    // ---------- Alan okuma yardımcıları ----------

    private static string Zorunlu(string? deger, string alan) =>
        string.IsNullOrWhiteSpace(deger) ? throw new BulmacaDosyasiException($"\"{alan}\" alanı boş.") : deger.Trim();

    private static T Gerekli<T>(T? deger, string alan) where T : struct =>
        deger ?? throw new BulmacaDosyasiException($"\"{alan}\" alanı eksik.");

    private static DateTime Tarih(string? deger, string alan) =>
        DateTime.TryParseExact(Zorunlu(deger, alan), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                               DateTimeStyles.None, out var tarih)
            ? tarih
            : throw new BulmacaDosyasiException($"\"{alan}\" alanı GG.AA.YYYY biçiminde olmalı.");

    /// <summary>Türkçe görünen adı ("Hırsızlık", "Rakip" gibi) enum değerine çevirir.</summary>
    private static T Sec<T>(string? deger, string alan) where T : struct, Enum
    {
        string metin = Zorunlu(deger, alan);
        foreach (var secenek in Enum.GetValues<T>())
            if (string.Equals(secenek.GorunenAd(), metin, StringComparison.CurrentCultureIgnoreCase))
                return secenek;

        string gecerli = string.Join(", ", Enum.GetValues<T>().Select(s => s.GorunenAd()));
        throw new BulmacaDosyasiException($"\"{alan}\" alanı şunlardan biri olmalı: {gecerli}.");
    }
}
