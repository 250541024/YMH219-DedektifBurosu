namespace DedektifBurosu.DataAccess;

/// <summary>
/// Veritabanı dosyasının konumu. Dosya repoda değil, kullanıcının
/// yerel uygulama verisi klasöründe tutulur (%LOCALAPPDATA%\YMH219-DedektifBurosu).
/// </summary>
public static class VeritabaniYolu
{
    public static string Klasor { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "YMH219-DedektifBurosu");

    public static string Varsayilan => Path.Combine(Klasor, "dedektif-burosu.db");
}
