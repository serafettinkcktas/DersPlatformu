using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class TeslimConfiguration : IEntityTypeConfiguration<Teslim>
{
    public void Configure(EntityTypeBuilder<Teslim> builder)
    {
        builder.ToTable("teslim");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.OdevCalismasiId).HasColumnName("odev_calismasi_id");
        builder.Property(x => x.TeslimEdenId).HasColumnName("teslim_eden_id");
        builder.Property(x => x.Icerik).HasColumnName("icerik");
        builder.Property(x => x.BaglantiAdresi).HasColumnName("baglanti_adresi");
        builder.Property(x => x.Durum).HasColumnName("durum").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.RevizyonNumarasi).HasColumnName("revizyon_numarasi");
        builder.Property(x => x.TeslimZamani).HasColumnName("teslim_zamani");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.Property(x => x.GuncellenmeZamani).HasColumnName("guncellenme_zamani");
        builder.Property(x => x.InceleyenId).HasColumnName("inceleyen_id");
        builder.Property(x => x.IncelemeZamani).HasColumnName("inceleme_zamani");
        builder.Property(x => x.IncelemeGeriBildirimi).HasColumnName("inceleme_geri_bildirimi");
        builder.HasIndex(x => new { x.OdevCalismasiId, x.RevizyonNumarasi }).IsUnique();
        builder.HasOne(x => x.OdevCalismasi).WithMany(x => x.Teslimler).HasForeignKey(x => x.OdevCalismasiId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.TeslimEdenKullanici).WithMany().HasForeignKey(x => x.TeslimEdenId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.InceleyenKullanici).WithMany().HasForeignKey(x => x.InceleyenId).OnDelete(DeleteBehavior.NoAction);
    }
}
