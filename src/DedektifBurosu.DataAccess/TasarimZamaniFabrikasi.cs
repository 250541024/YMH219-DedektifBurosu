using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DedektifBurosu.DataAccess;

/// <summary>
/// "dotnet ef migrations add" komutunun DbContext'i oluşturabilmesi için kullanılır.
/// Yalnızca geliştirme sırasında çalışır.
/// </summary>
public class TasarimZamaniFabrikasi : IDesignTimeDbContextFactory<DedektifBurosuDbContext>
{
    public DedektifBurosuDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DedektifBurosuDbContext>()
            .UseSqlite("Data Source=tasarim.db")
            .Options;
        return new DedektifBurosuDbContext(options);
    }
}
