using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class OdevCalismasiConfiguration : IEntityTypeConfiguration<OdevCalismasi>
{
    public void Configure(EntityTypeBuilder<OdevCalismasi> builder)
    {
        builder.ToTable("odev_calismasi", table => table.HasCheckConstraint("CK_odev_calismasi_tek_sahip", "([ogrenci_id] IS NOT NULL AND [grup_id] IS NULL) OR ([ogrenci_id] IS NULL AND [grup_id] IS NOT NULL)"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.OdevId).HasColumnName("odev_id");
        builder.Property(x => x.OgrenciId).HasColumnName("ogrenci_id");
        builder.Property(x => x.GrupId).HasColumnName("grup_id");
        builder.Property(x => x.Durum).HasColumnName("durum").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.GorevlendirilmeZamani).HasColumnName("gorevlendirilme_zamani");
        builder.Property(x => x.GuncellenmeZamani).HasColumnName("guncellenme_zamani");
        builder.Property(x => x.TamamlanmaZamani).HasColumnName("tamamlanma_zamani");
        builder.Property(x => x.SatirSurumu).HasColumnName("satir_surumu").IsRowVersion();
        builder.HasIndex(x => new { x.OdevId, x.OgrenciId }).IsUnique().HasFilter("[ogrenci_id] IS NOT NULL");
        builder.HasIndex(x => new { x.OdevId, x.GrupId }).IsUnique().HasFilter("[grup_id] IS NOT NULL");
        builder.HasOne(x => x.Odev).WithMany().HasForeignKey(x => x.OdevId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Ogrenci).WithMany().HasForeignKey(x => x.OgrenciId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Grup).WithMany().HasForeignKey(x => new { x.GrupId, x.OdevId }).HasPrincipalKey(x => new { x.Id, x.OdevId }).OnDelete(DeleteBehavior.NoAction);
    }
}
