using DedektifBurosu.Entities.Vakalar;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DedektifBurosu.DataAccess.Yapilandirmalar;

public class VakaYapilandirmasi : IEntityTypeConfiguration<Vaka>
{
    public void Configure(EntityTypeBuilder<Vaka> builder)
    {
        builder.ToTable("Vakalar");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.Baslik).HasMaxLength(150).IsRequired();
        builder.Property(v => v.Tur).HasConversion<string>().HasMaxLength(20);
        builder.Property(v => v.Durum).HasConversion<string>().HasMaxLength(10);
        builder.Property(v => v.KapanisNotu).HasMaxLength(500);

        // Dedektif (1) — Vaka (çok). Vakası olan dedektif silinemez.
        builder.HasOne(v => v.Dedektif)
               .WithMany(d => d.Vakalar)
               .HasForeignKey(v => v.DedektifId)
               .OnDelete(DeleteBehavior.Restrict);

        // Vaka (1) — Şüpheli (çok). Vaka silinince şüphelileri de silinir.
        builder.HasMany(v => v.Supheliler)
               .WithOne(s => s.Vaka)
               .HasForeignKey(s => s.VakaId)
               .OnDelete(DeleteBehavior.Cascade);

        // Vaka (1) — Delil (çok). Vaka silinince delilleri de silinir.
        builder.HasMany(v => v.Deliller)
               .WithOne(d => d.Vaka)
               .HasForeignKey(d => d.VakaId)
               .OnDelete(DeleteBehavior.Cascade);

        // Kapanışta seçilen suçlu: vakanın şüphelilerinden birine ikinci bir ilişki.
        // Kapalı vaka silinirken şüphelileri de silindiği için bağlantı boşaltılır.
        builder.HasOne(v => v.SucluSupheli)
               .WithMany()
               .HasForeignKey(v => v.SucluSupheliId)
               .OnDelete(DeleteBehavior.SetNull);

        // Bulmaca bilgileri ayrı tablo yerine Vakalar tablosunun sütunlarında durur;
        // normal vakalarda bu sütunlar boştur.
        builder.OwnsOne(v => v.Bulmaca, b =>
        {
            b.Property(x => x.OlayAnlatimi).HasColumnName("BulmacaOlayAnlatimi").HasMaxLength(5000);
            b.Property(x => x.GercekSucluId).HasColumnName("BulmacaGercekSucluId");
            b.Property(x => x.CozumAciklamasi).HasColumnName("BulmacaCozumAciklamasi").HasMaxLength(5000);
            b.Property(x => x.CozumYolu).HasColumnName("BulmacaCozumYolu").HasMaxLength(5000);
        });

        builder.Navigation(v => v.Supheliler).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(v => v.Deliller).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
