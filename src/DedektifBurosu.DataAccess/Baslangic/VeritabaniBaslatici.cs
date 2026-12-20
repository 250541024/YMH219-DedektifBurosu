using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.DataAccess.Baslangic;

/// <summary>
/// Uygulama açılırken veritabanını hazırlar: dosya yoksa oluşturur, bekleyen
/// migration'ları uygular ve veritabanı boşsa demo veriyi yükler.
/// </summary>
public static class VeritabaniBaslatici
{
    /// <returns>Demo veri bu açılışta yüklendiyse true.</returns>
    public static bool Baslat(DedektifBurosuDbContext db, bool demoVeriYukle = true)
    {
        string? klasor = Path.GetDirectoryName(db.Database.GetDbConnection().DataSource);
        if (!string.IsNullOrEmpty(klasor))
            Directory.CreateDirectory(klasor);

        db.Database.Migrate();

        if (!demoVeriYukle || db.Dedektifler.Any())
            return false;

        DemoVeri.Yukle(db);
        return true;
    }
}
