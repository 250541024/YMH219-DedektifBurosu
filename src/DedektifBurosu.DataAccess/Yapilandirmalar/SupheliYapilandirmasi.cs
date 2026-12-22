using DedektifBurosu.Entities.Kisiler;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DedektifBurosu.DataAccess.Yapilandirmalar;

public class SupheliYapilandirmasi : IEntityTypeConfiguration<Supheli>
{
    public void Configure(EntityTypeBuilder<Supheli> builder)
    {
        builder.ToTable("Supheliler");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Ad).HasMaxLength(50).IsRequired();
        builder.Property(s => s.Soyad).HasMaxLength(50).IsRequired();
        builder.Property(s => s.Motivasyon).HasMaxLength(250).IsRequired();
        builder.Property(s => s.Ifade).HasMaxLength(2000);
        builder.Property(s => s.SorguTutanagi).HasMaxLength(4000);

        // Şüphe yüzdesi her açılışta delillerden yeniden hesaplanır; saklanmaz.
        builder.Ignore(s => s.SupheYuzdesi);

        builder.Navigation(s => s.Deliller).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
