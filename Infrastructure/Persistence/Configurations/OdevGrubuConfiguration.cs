using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class OdevGrubuConfiguration : IEntityTypeConfiguration<OdevGrubu>
{
    public void Configure(EntityTypeBuilder<OdevGrubu> builder)
    {
        builder.ToTable("odev_grubu");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.OdevId).HasColumnName("odev_id");
        builder.Property(x => x.Ad).HasColumnName("ad").IsRequired().HasMaxLength(150);
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.HasOne(x => x.Odev).WithMany().HasForeignKey(x => x.OdevId).OnDelete(DeleteBehavior.NoAction);
    }
}
