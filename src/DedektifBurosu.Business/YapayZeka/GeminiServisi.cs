using System.Net;
using System.Text;
using System.Text.Json.Nodes;

namespace DedektifBurosu.Business.YapayZeka;

/// <summary>
/// Google Gemini API ile konuşan servis. API anahtarı koda veya repoya yazılmaz;
/// kullanıcının bilgisayarındaki GEMINI_API_KEY ortam değişkeninden okunur.
/// </summary>
public class GeminiServisi : IYapayZekaServisi
{
    public const string AnahtarDegiskeni = "GEMINI_API_KEY";
    private const string ModelDegiskeni = "GEMINI_MODEL";

    /// <summary>
    /// Google'ın her zaman güncel hafif (Lite) modelini gösteren adı. Lite model birkaç
    /// saniyede yanıt verir; büyük Flash modeli aynı iş için 40 saniye kadar bekletiyordu.
    /// </summary>
    private const string VarsayilanModel = "gemini-flash-lite-latest";

    private const string AdresKalibi = "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent";

    // Tek bir HttpClient bütün istekler için kullanılır (her istekte yenisini açmak bağlantıları tüketir).
    private static readonly HttpClient Istemci = new() { Timeout = TimeSpan.FromSeconds(90) };

    public async Task<string> YanitAlAsync(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar,
                                           CancellationToken iptal = default)
    {
        string anahtar = OrtamDegiskeni(AnahtarDegiskeni)
            ?? throw new YapayZekaException(
                "Yapay zeka anahtarı ayarlanmamış. Gemini API anahtarını GEMINI_API_KEY ortam değişkenine kaydedin.");
        string model = OrtamDegiskeni(ModelDegiskeni) ?? VarsayilanModel;

        string adres = string.Format(AdresKalibi, model);
        string govdeJson = IstekGovdesi(sistemTalimati, mesajlar).ToJsonString();

        // Google'ın sunucuları yoğunken "meşgulüm" (5xx) diyebilir. Bu geçici bir durumdur;
        // dedektife uyarı göstermeden önce kısa beklemelerle birkaç kez daha denenir.
        for (int deneme = 1; ; deneme++)
        {
            var (kod, govde) = await GonderAsync(adres, govdeJson, anahtar, iptal);
            if (kod == HttpStatusCode.OK)
                return YanitMetni(govde);
            if ((int)kod < 500 || deneme == TekrarBeklemeleri.Length + 1)
                throw new YapayZekaException(HataMesaji(kod, govde));
            await Task.Delay(TekrarBeklemeleri[deneme - 1], iptal);
        }
    }

    /// <summary>Meşgul yanıtından sonra yeniden denemeden önce beklenecek süreler.</summary>
    private static readonly TimeSpan[] TekrarBeklemeleri = { TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(5) };

    private static async Task<(HttpStatusCode Kod, string Govde)> GonderAsync(
        string adres, string govdeJson, string anahtar, CancellationToken iptal)
    {
        // Bir istek nesnesi yalnızca bir kez gönderilebilir; her denemede yenisi oluşturulur.
        using var istek = new HttpRequestMessage(HttpMethod.Post, adres)
        {
            Content = new StringContent(govdeJson, Encoding.UTF8, "application/json")
        };
        // Anahtar adres satırına değil başlığa yazılır; böylece kayıtlarda görünmez.
        istek.Headers.Add("x-goog-api-key", anahtar);

        try
        {
            using var yanit = await Istemci.SendAsync(istek, iptal);
            return (yanit.StatusCode, await yanit.Content.ReadAsStringAsync(iptal));
        }
        catch (TaskCanceledException) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException("Yapay zekadan zamanında yanıt gelmedi. Biraz sonra tekrar deneyin.");
        }
        catch (HttpRequestException)
        {
            throw new YapayZekaException("Yapay zeka servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.");
        }
    }

    private static JsonObject IstekGovdesi(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar)
    {
        var icerik = new JsonArray();
        foreach (var mesaj in mesajlar)
        {
            icerik.Add(new JsonObject
            {
                ["role"] = mesaj.KullanicidanMi ? "user" : "model",
                ["parts"] = new JsonArray(new JsonObject { ["text"] = mesaj.Metin })
            });
        }

        return new JsonObject
        {
            ["system_instruction"] = new JsonObject { ["parts"] = new JsonArray(new JsonObject { ["text"] = sistemTalimati }) },
            ["contents"] = icerik,
            ["generationConfig"] = new JsonObject { ["temperature"] = 0.4 }
        };
    }

    /// <summary>Yanıttaki metin parçalarını birleştirir; modelin kendi düşünme notları atlanır.</summary>
    private static string YanitMetni(string govde)
    {
        var json = JsonNode.Parse(govde);
        var parcalar = json?["candidates"]?[0]?["content"]?["parts"]?.AsArray();

        var metin = new StringBuilder();
        foreach (var parca in parcalar ?? new JsonArray())
        {
            if (parca?["thought"]?.GetValue<bool>() == true)
                continue;
            metin.Append(parca?["text"]?.GetValue<string>());
        }

        if (metin.Length == 0)
            throw new YapayZekaException("Yapay zeka bu isteğe yanıt vermedi. Soruyu farklı bir şekilde sormayı deneyin.");
        return metin.ToString().Trim();
    }

    private static string HataMesaji(HttpStatusCode kod, string govde) => (int)kod switch
    {
        400 when govde.Contains("API_KEY_INVALID") => "Yapay zeka anahtarı geçersiz. GEMINI_API_KEY ortam değişkenini kontrol edin.",
        401 or 403 => "Yapay zeka anahtarının Gemini kullanma izni yok. Anahtarı kişisel bir Google hesabıyla oluşturmayı deneyin.",
        404 => "Seçilen yapay zeka modeli bulunamadı.",
        429 => "Yapay zekanın ücretsiz kullanım sınırına ulaşıldı. Bir dakika bekleyip tekrar deneyin.",
        >= 500 => "Yapay zeka servisi şu anda çok yoğun; birkaç denemeye rağmen yanıt alınamadı. Biraz sonra tekrar deneyin.",
        _ => $"Yapay zeka isteği başarısız oldu (kod {(int)kod})."
    };

    /// <summary>
    /// Önce programın kendi ortamına, sonra kullanıcının kayıtlı değişkenlerine bakar. Böylece
    /// anahtar yeni kaydedildiyse Visual Studio yeniden başlatılmadan da bulunur.
    /// </summary>
    private static string? OrtamDegiskeni(string ad)
    {
        string? deger = Environment.GetEnvironmentVariable(ad);
        if (string.IsNullOrWhiteSpace(deger) && OperatingSystem.IsWindows())
            deger = Environment.GetEnvironmentVariable(ad, EnvironmentVariableTarget.User);
        return string.IsNullOrWhiteSpace(deger) ? null : deger.Trim();
    }
}
