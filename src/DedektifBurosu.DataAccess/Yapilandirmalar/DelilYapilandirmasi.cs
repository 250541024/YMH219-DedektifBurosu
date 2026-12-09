using DedektifBurosu.Entities.Deliller;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DedektifBurosu.DataAccess.Yapilandirmalar;

/// <summary>
/// Delil kalıtım ağacı TPH (Table-Per-Hierarchy) ile tek tabloda saklanır.
/// "DelilTuru" sütunu satırın hangi alt sınıfa ait olduğunu belirtir;
/// türe özel sütunlar (NetlikYuzdesi, Kalite...) diğer türlerde boş kalır.
/// </summary>
public class DelilYapilandirmasi : IEntityTypeConfiguration<Delil>
{
    public void Configure(EntityTypeBuilder<Delil> builder)
    {
        builder.ToTable("Deliller");
        builder.HasKey(d => d.Id);

        builder.HasDiscriminator<string>("DelilTuru")
               .HasValue<Parmakizi>("Parmakizi")
               .HasValue<Belge>("Belge")
               .HasValue<TanikIfadesi>("TanikIfadesi")
               .HasValue<KameraKaydi>("KameraKaydi");
        builder.Property("DelilTuru").HasMaxLength(20);

        builder.Property(d => d.Aciklama).HasMaxLength(500).IsRequired();

        // Delil (çok) — Şüpheli (1, isteğe bağlı). Şüpheli silinirse delil vakada kalır.
        builder.HasOne(d => d.Supheli)
               .WithMany(s => s.Deliller)
               .HasForeignKey(d => d.SupheliId)
               .OnDelete(DeleteBehavior.SetNull);
    }
}

public class TanikIfadesiYapilandirmasi : IEntityTypeConfiguration<TanikIfadesi>
{
    public void Configure(EntityTypeBuilder<TanikIfadesi> builder)
    {
        builder.Property(t => t.TanikAdi).HasMaxLength(100);
        builder.Property(t => t.Ifade).HasMaxLength(2000);
        builder.Property(t => t.Iliski).HasConversion<string>().HasMaxLength(20);
    }
}

public class KameraKaydiYapilandirmasi : IEntityTypeConfiguration<KameraKaydi>
{
    public void Configure(EntityTypeBuilder<KameraKaydi> builder)
    {
        builder.Property(k => k.KameraKonumu).HasMaxLength(100);
        builder.Property(k => k.Kalite).HasConversion<string>().HasMaxLength(10);
    }
}
