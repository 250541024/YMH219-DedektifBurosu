namespace DedektifBurosu.Business.YapayZeka;

/// <summary>
/// Dil modeli sağlayıcısının sözleşmesi. Asistan yalnızca bu arayüzü bilir; Gemini yerine
/// başka bir servis kullanmak için yeni bir sınıfın bu arayüzü uygulaması yeterlidir.
/// </summary>
public interface IYapayZekaServisi
{
    /// <summary>Sohbet geçmişine göre modelin yanıtını döndürür.</summary>
    /// <param name="sistemTalimati">Modelin nasıl davranacağını anlatan sabit metin.</param>
    /// <param name="mesajlar">Sırasıyla kullanıcı ve model mesajları; sonuncusu kullanıcınındır.</param>
    Task<string> YanitAlAsync(string sistemTalimati, IReadOnlyList<SohbetMesaji> mesajlar,
                              CancellationToken iptal = default);
}
