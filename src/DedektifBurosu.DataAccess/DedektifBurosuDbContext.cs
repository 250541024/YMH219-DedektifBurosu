using DedektifBurosu.Entities.Deliller;
using DedektifBurosu.Entities.Kisiler;
using DedektifBurosu.Entities.Vakalar;
using Microsoft.EntityFrameworkCore;

namespace DedektifBurosu.DataAccess;

/// <summary>
/// Uygulamanın SQLite veritabanıyla konuşan EF Core bağlamı.
/// Tablo eşlemeleri Yapilandirmalar klasöründeki sınıflarda tanımlıdır.
/// </summary>
public class DedektifBurosuDbContext : DbContext
{
    public DbSet<Dedektif> Dedektifler => Set<Dedektif>();
    public DbSet<Ekip> Ekipler => Set<Ekip>();
    public DbSet<Vaka> Vakalar => Set<Vaka>();
    public DbSet<Supheli> Supheliler => Set<Supheli>();
    public DbSet<Delil> Deliller => Set<Delil>();

    public DedektifBurosuDbContext(DbContextOptions<DedektifBurosuDbContext> options)
        : base(options) { }

    /// <summary>Varsayılan konumdaki veritabanı dosyasına bağlanan bağlam oluşturur.</summary>
    public static DedektifBurosuDbContext Olustur(string? veritabaniYolu = null)
    {
        var options = new DbContextOptionsBuilder<DedektifBurosuDbContext>()
            .UseSqlite($"Data Source={veritabaniYolu ?? VeritabaniYolu.Varsayilan}")
            .Options;
        return new DedektifBurosuDbContext(options);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Kisi yalnızca kod tarafında ortak bir temel sınıftır; veritabanında ayrı
        // tablosu yoktur. Supheli ve Dedektif kendi tablolarında, Kisi'den gelen
        // Ad/Soyad/Yas sütunlarıyla birlikte saklanır.
        modelBuilder.Ignore<Kisi>();

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(DedektifBurosuDbContext).Assembly);
    }
}
