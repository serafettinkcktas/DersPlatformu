using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EgitimKaynagiConfiguration : IEntityTypeConfiguration<EgitimKaynagi>
{
    public void Configure(EntityTypeBuilder<EgitimKaynagi> builder)
    {
        builder.ToTable("egitim_kaynagi");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.DersAcilisiId).HasColumnName("ders_acilisi_id");
        builder.Property(x => x.DersModulId).HasColumnName("ders_modul_id");
        builder.Property(x => x.YukleyenId).HasColumnName("yukleyen_id");
        builder.Property(x => x.Baslik).HasColumnName("baslik").IsRequired().HasMaxLength(200);
        builder.Property(x => x.Aciklama).HasColumnName("aciklama");
        builder.Property(x => x.KaynakTuru).HasColumnName("kaynak_turu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.DosyaAdresi).HasColumnName("dosya_adresi");
        builder.Property(x => x.HariciAdres).HasColumnName("harici_adres");
        builder.Property(x => x.DosyaAdi).HasColumnName("dosya_adi").HasMaxLength(255);
        builder.Property(x => x.DosyaBoyutu).HasColumnName("dosya_boyutu");
        builder.Property(x => x.MimeTuru).HasColumnName("mime_turu").HasMaxLength(100);
        builder.Property(x => x.YayindaMi).HasColumnName("yayinda_mi");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.Property(x => x.GuncellenmeZamani).HasColumnName("guncellenme_zamani");
        builder.HasOne(x => x.DersAcilisi).WithMany().HasForeignKey(x => x.DersAcilisiId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.DersModul).WithMany().HasForeignKey(x => x.DersModulId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.YukleyenKullanici).WithMany().HasForeignKey(x => x.YukleyenId).OnDelete(DeleteBehavior.NoAction);
    }
}
