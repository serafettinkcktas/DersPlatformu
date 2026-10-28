using Domain.Enum;
using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class OdevConfiguration : IEntityTypeConfiguration<Odev>
{
    public void Configure(EntityTypeBuilder<Odev> builder)
    {
        builder.ToTable("odev");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.DersAcilisiId).HasColumnName("ders_acilisi_id");
        builder.Property(x => x.DersOgretmenId).HasColumnName("ders_ogretmen_id");
        builder.Property(x => x.DersModulId).HasColumnName("ders_modul_id");
        builder.Property(x => x.OlusturanId).HasColumnName("olusturan_id");
        builder.Property(x => x.Baslik).HasColumnName("baslik").IsRequired().HasMaxLength(200);
        builder.Property(x => x.Aciklama).HasColumnName("aciklama").IsRequired();
        builder.Property(x => x.OdevTuru).HasColumnName("odev_turu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.TeslimTuru).HasColumnName("teslim_turu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.CalismaTuru).HasColumnName("calisma_turu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.BaslangicZamani).HasColumnName("baslangic_zamani");
        builder.Property(x => x.SonTeslimZamani).HasColumnName("son_teslim_zamani");
        builder.Property(x => x.GecTeslimeIzinVer).HasColumnName("gec_teslime_izin_ver");
        builder.Property(x => x.NotlandirmaAktifMi).HasColumnName("notlandirma_aktif_mi");
        builder.Property(x => x.EnYuksekPuan).HasColumnName("en_yuksek_puan").HasPrecision(18, 2);
        builder.Property(x => x.Durum).HasColumnName("durum").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.Property(x => x.GuncellenmeZamani).HasColumnName("guncellenme_zamani");
        builder.HasOne(x => x.DersAcilisi).WithMany().HasForeignKey(x => x.DersAcilisiId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.DersModul).WithMany().HasForeignKey(x => x.DersModulId).OnDelete(DeleteBehavior.NoAction);
        // Gölge kolon: sabit 'OGRETMEN'. Bilesik FK'ye dahil edilerek DersOgretmenId'nin yalnizca ayni aclisin OGRETMEN katilimcisina
        // baglanmasini veritabaninda zorlar. Silmeyin; kural buna dayanir.
        builder.Property<DersKatilimciRolu>("OgretmenRolu").HasColumnName("ogretmen_rolu").HasConversion<string>().HasMaxLength(30)
            .HasComputedColumnSql("CAST(N'OGRETMEN' AS nvarchar(30))", stored: true);
        builder.HasOne(x => x.DersOgretmen).WithMany()
            .HasForeignKey("DersOgretmenId", "DersAcilisiId", "OgretmenRolu")
            .HasPrincipalKey(x => new { x.Id, x.DersAcilisiId, x.KatilimciRolu })
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.OlusturanKullanici).WithMany().HasForeignKey(x => x.OlusturanId).OnDelete(DeleteBehavior.NoAction);
    }
}
