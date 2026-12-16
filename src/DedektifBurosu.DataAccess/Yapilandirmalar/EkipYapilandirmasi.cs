using DedektifBurosu.Entities.Kisiler;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DedektifBurosu.DataAccess.Yapilandirmalar;

public class EkipYapilandirmasi : IEntityTypeConfiguration<Ekip>
{
    public void Configure(EntityTypeBuilder<Ekip> builder)
    {
        builder.ToTable("Ekipler");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Ad).HasMaxLength(50).IsRequired();
        builder.Ignore(e => e.Kidemli); // üyelerin rütbesinden bulunur, saklanmaz

        // Ekip (1, isteğe bağlı) — Dedektif (çok). Ekip silinirse üyeleri büroda ekipsiz kalır.
        builder.HasMany(e => e.Uyeler)
               .WithOne(d => d.Ekip)
               .HasForeignKey(d => d.EkipId)
               .OnDelete(DeleteBehavior.SetNull);

        // Ekip (1) — Vaka (çok). Vakası olan ekip silinemez.
        builder.HasMany(e => e.Vakalar)
               .WithOne(v => v.Ekip)
               .HasForeignKey(v => v.EkipId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(e => e.Uyeler).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(e => e.Vakalar).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
