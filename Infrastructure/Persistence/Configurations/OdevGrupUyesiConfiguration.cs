using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class OdevGrupUyesiConfiguration : IEntityTypeConfiguration<OdevGrupUyesi>
{
    public void Configure(EntityTypeBuilder<OdevGrupUyesi> builder)
    {
        builder.ToTable("odev_grup_uyesi");
        builder.HasKey(x => new { x.GrupId, x.OgrenciId });
        builder.Property(x => x.GrupId).HasColumnName("grup_id");
        builder.Property(x => x.OgrenciId).HasColumnName("ogrenci_id");
        builder.Property(x => x.KatilmaZamani).HasColumnName("katilma_zamani");
        builder.HasOne(x => x.Grup).WithMany(x => x.Uyeler).HasForeignKey(x => x.GrupId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Ogrenci).WithMany().HasForeignKey(x => x.OgrenciId).OnDelete(DeleteBehavior.NoAction);
    }
}
