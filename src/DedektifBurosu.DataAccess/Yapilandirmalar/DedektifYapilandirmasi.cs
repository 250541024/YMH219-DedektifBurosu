using DedektifBurosu.Entities.Kisiler;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DedektifBurosu.DataAccess.Yapilandirmalar;

public class DedektifYapilandirmasi : IEntityTypeConfiguration<Dedektif>
{
    public void Configure(EntityTypeBuilder<Dedektif> builder)
    {
        builder.ToTable("Dedektifler");
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Ad).HasMaxLength(50).IsRequired();
        builder.Property(d => d.Soyad).HasMaxLength(50).IsRequired();
        builder.Property(d => d.Rutbe).HasConversion<string>().HasMaxLength(20);

        builder.Navigation(d => d.Vakalar).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
