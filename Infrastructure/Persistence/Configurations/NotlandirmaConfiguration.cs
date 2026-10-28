using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class NotlandirmaConfiguration : IEntityTypeConfiguration<Notlandirma>
{
    public void Configure(EntityTypeBuilder<Notlandirma> builder)
    {
        builder.ToTable("notlandirma");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.TeslimId).HasColumnName("teslim_id");
        builder.Property(x => x.NotlandiranId).HasColumnName("notlandiran_id");
        builder.Property(x => x.Puan).HasColumnName("puan").HasPrecision(18, 2);
        builder.Property(x => x.GeriBildirim).HasColumnName("geri_bildirim");
        builder.Property(x => x.YayindaMi).HasColumnName("yayinda_mi");
        builder.Property(x => x.NotlandirmaZamani).HasColumnName("notlandirma_zamani");
        builder.Property(x => x.GuncellenmeZamani).HasColumnName("guncellenme_zamani");
        builder.HasOne(x => x.NotlandiranKullanici).WithMany().HasForeignKey(x => x.NotlandiranId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Teslim).WithOne(x => x.Notlandirma).HasForeignKey<Notlandirma>(x => x.TeslimId).OnDelete(DeleteBehavior.NoAction);
    }
}
