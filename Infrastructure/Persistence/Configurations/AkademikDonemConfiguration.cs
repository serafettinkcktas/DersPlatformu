using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AkademikDonemConfiguration : IEntityTypeConfiguration<AkademikDonem>
{
    public void Configure(EntityTypeBuilder<AkademikDonem> builder)
    {
        builder.ToTable("akademik_donem");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.Ad).HasColumnName("ad").IsRequired().HasMaxLength(100);
        builder.Property(x => x.BaslangicTarihi).HasColumnName("baslangic_tarihi");
        builder.Property(x => x.BitisTarihi).HasColumnName("bitis_tarihi");
        builder.Property(x => x.Durum).HasColumnName("durum").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.AktifMi).HasColumnName("aktif_mi");
    }
}
