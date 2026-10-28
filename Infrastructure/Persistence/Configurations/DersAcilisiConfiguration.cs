using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class DersAcilisiConfiguration : IEntityTypeConfiguration<DersAcilisi>
{
    public void Configure(EntityTypeBuilder<DersAcilisi> builder)
    {
        builder.ToTable("ders_acilisi");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.DersId).HasColumnName("ders_id");
        builder.Property(x => x.AkademikDonemId).HasColumnName("akademik_donem_id");
        builder.Property(x => x.SubeKodu).HasColumnName("sube_kodu").IsRequired().HasMaxLength(20);
        builder.Property(x => x.Kontenjan).HasColumnName("kontenjan");
        builder.Property(x => x.Durum).HasColumnName("durum").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.HasIndex(x => new { x.DersId, x.AkademikDonemId, x.SubeKodu }).IsUnique();
        builder.HasOne(x => x.Ders).WithMany().HasForeignKey(x => x.DersId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.AkademikDonem).WithMany().HasForeignKey(x => x.AkademikDonemId).OnDelete(DeleteBehavior.NoAction);
    }
}
