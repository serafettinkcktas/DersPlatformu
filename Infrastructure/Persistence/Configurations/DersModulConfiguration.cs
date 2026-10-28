using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class DersModulConfiguration : IEntityTypeConfiguration<DersModul>
{
    public void Configure(EntityTypeBuilder<DersModul> builder)
    {
        builder.ToTable("ders_modul");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.DersAcilisiId).HasColumnName("ders_acilisi_id");
        builder.Property(x => x.Sira).HasColumnName("sira");
        builder.Property(x => x.Baslik).HasColumnName("baslik").IsRequired().HasMaxLength(200);
        builder.Property(x => x.Aciklama).HasColumnName("aciklama");
        builder.Property(x => x.YayindaMi).HasColumnName("yayinda_mi");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.HasIndex(x => new { x.DersAcilisiId, x.Sira });
        builder.HasOne(x => x.DersAcilisi).WithMany().HasForeignKey(x => x.DersAcilisiId).OnDelete(DeleteBehavior.NoAction);
    }
}
