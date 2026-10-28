using Domain.Enum;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class SohbetOdasiConfiguration : IEntityTypeConfiguration<SohbetOdasi>
{
    public void Configure(EntityTypeBuilder<SohbetOdasi> builder)
    {
        builder.ToTable("sohbet_odasi");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.DersAcilisiId).HasColumnName("ders_acilisi_id");
        builder.Property(x => x.DersModulId).HasColumnName("ders_modul_id");
        builder.Property(x => x.OdevCalismasiId).HasColumnName("odev_calismasi_id");
        builder.Property(x => x.DersOgretmenId).HasColumnName("ders_ogretmen_id");
        builder.Property(x => x.SohbetTuru).HasColumnName("sohbet_turu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.Ad).HasColumnName("ad").HasMaxLength(200);
        builder.Property(x => x.OlusturanId).HasColumnName("olusturan_id");
        builder.Property(x => x.AktifMi).HasColumnName("aktif_mi");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.HasOne(x => x.DersAcilisi).WithMany().HasForeignKey(x => x.DersAcilisiId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.DersModul).WithMany().HasForeignKey(x => x.DersModulId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.OdevCalismasi).WithOne(x => x.SohbetOdasi).HasForeignKey<SohbetOdasi>(x => x.OdevCalismasiId).OnDelete(DeleteBehavior.NoAction);
        // Gölge kolon: ogretmen doluysa 'OGRETMEN', degilse null. Bilesik FK ile DersOgretmenId'nin ayni aclisin OGRETMEN
        // katilimcisina baglanmasini zorlar (null ise FK kontrol edilmez). Silmeyin; kural buna dayanir.
        builder.Property<DersKatilimciRolu?>("OgretmenRolu").HasColumnName("ogretmen_rolu").HasConversion<string>().HasMaxLength(30)
            .HasComputedColumnSql("CASE WHEN [ders_ogretmen_id] IS NULL THEN NULL ELSE CAST(N'OGRETMEN' AS nvarchar(30)) END", stored: true);
        builder.ToTable("sohbet_odasi", table => table.HasCheckConstraint("CK_sohbet_odasi_ogretmen_acilis", "[ders_ogretmen_id] IS NULL OR [ders_acilisi_id] IS NOT NULL"));
        builder.HasOne(x => x.DersOgretmen).WithMany()
            .HasForeignKey("DersOgretmenId", "DersAcilisiId", "OgretmenRolu")
            .HasPrincipalKey(x => new { x.Id, x.DersAcilisiId, x.KatilimciRolu })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.OlusturanKullanici).WithMany().HasForeignKey(x => x.OlusturanId).OnDelete(DeleteBehavior.NoAction);
    }
}
