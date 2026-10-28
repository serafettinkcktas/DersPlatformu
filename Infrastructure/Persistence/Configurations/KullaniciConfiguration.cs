using Domain.Entity;
using Domain.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class KullaniciConfiguration : IEntityTypeConfiguration<Kullanici>
{
    public void Configure(EntityTypeBuilder<Kullanici> builder)
    {
        builder.ToTable("kullanici");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.Ad).HasColumnName("ad").IsRequired().HasMaxLength(100);
        builder.Property(x => x.Soyad).HasColumnName("soyad").IsRequired().HasMaxLength(100);
        builder.Property(x => x.Eposta).HasColumnName("eposta").IsRequired().HasMaxLength(255);
        builder.Property(x => x.SifreHash).HasColumnName("sifre_hash").IsRequired().HasMaxLength(255);
        builder.Property(x => x.OgrenciNumarasi).HasColumnName("ogrenci_numarasi").HasMaxLength(30);
        builder.Property(x => x.BolumId).HasColumnName("bolum_id").IsRequired();
        builder.Property(x => x.Rol).HasColumnName("rol").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.AktifMi).HasColumnName("aktif_mi");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.Property(x => x.GuncellenmeZamani).HasColumnName("guncellenme_zamani");
        builder.HasIndex(x => x.Eposta).IsUnique();
        builder.HasIndex(x => x.OgrenciNumarasi).IsUnique().HasFilter("[ogrenci_numarasi] IS NOT NULL");
        builder.HasOne(x => x.Bolum).WithMany().HasForeignKey(x => x.BolumId).OnDelete(DeleteBehavior.NoAction);
    }
}
