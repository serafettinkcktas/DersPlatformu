using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class DersKatilimciConfiguration : IEntityTypeConfiguration<DersKatilimci>
{
    public void Configure(EntityTypeBuilder<DersKatilimci> builder)
    {
        builder.ToTable("ders_katilimci", table => table.HasCheckConstraint(
            "CK_ders_katilimci_rol_durum",
            "([katilimci_rolu] = 'OGRETMEN' AND [ogrenci_durumu] IS NULL) OR ([katilimci_rolu] = 'OGRENCI' AND [ogrenci_durumu] IS NOT NULL)"));
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.DersAcilisiId, x.KatilimciRolu });
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.KullaniciId).HasColumnName("kullanici_id");
        builder.Property(x => x.KatilimciRolu).HasColumnName("katilimci_rolu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.DersAcilisiId).HasColumnName("ders_acilisi_id");
        builder.Property(x => x.KayitZamani).HasColumnName("kayit_zamani");
        builder.Property(x => x.OgrenciDurumu).HasColumnName("ogrenci_durumu").HasConversion<string>().HasMaxLength(30);
        builder.Property(x => x.CikarilmaZamani).HasColumnName("cikarilma_zamani");
        builder.Property(x => x.CikaranId).HasColumnName("cikaran_id");
        // Ayni acilista bir kullanici yalniz bir aktif kayda sahip olabilir. SQL Server filtreli indexte OR desteklemez, bu yuzden ikiye bolundu.
        builder.HasIndex(x => new { x.DersAcilisiId, x.KullaniciId }, "IX_ders_katilimci_aktif_ogrenci").IsUnique().HasFilter("[ogrenci_durumu] = 'AKTIF'");
        builder.HasIndex(x => new { x.DersAcilisiId, x.KullaniciId }, "IX_ders_katilimci_ogretmen").IsUnique().HasFilter("[ogrenci_durumu] IS NULL");
        builder.HasOne(x => x.Kullanici).WithMany().HasForeignKey(x => x.KullaniciId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.DersAcilisi).WithMany().HasForeignKey(x => x.DersAcilisiId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.CikaranKullanici).WithMany().HasForeignKey(x => x.CikaranId).OnDelete(DeleteBehavior.NoAction);
    }
}
