using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class DersConfiguration : IEntityTypeConfiguration<Ders>
{
    public void Configure(EntityTypeBuilder<Ders> builder)
    {
        builder.ToTable("ders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.BolumId).HasColumnName("bolum_id");
        builder.Property(x => x.DersKodu).HasColumnName("ders_kodu").IsRequired().HasMaxLength(30);
        builder.Property(x => x.Ad).HasColumnName("ad").IsRequired().HasMaxLength(150);
        builder.Property(x => x.Aciklama).HasColumnName("aciklama");
        builder.Property(x => x.Kredi).HasColumnName("kredi");
        builder.Property(x => x.AktifMi).HasColumnName("aktif_mi");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.HasIndex(x => new { x.BolumId, x.DersKodu }).IsUnique();
        builder.HasOne(x => x.Bolum).WithMany().HasForeignKey(x => x.BolumId).OnDelete(DeleteBehavior.NoAction);
    }
}
