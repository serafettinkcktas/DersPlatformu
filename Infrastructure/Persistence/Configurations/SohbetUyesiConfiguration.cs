using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class SohbetUyesiConfiguration : IEntityTypeConfiguration<SohbetUyesi>
{
    public void Configure(EntityTypeBuilder<SohbetUyesi> builder)
    {
        builder.ToTable("sohbet_uyesi");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.SohbetOdasiId).HasColumnName("sohbet_odasi_id");
        builder.Property(x => x.KullaniciId).HasColumnName("kullanici_id");
        builder.Property(x => x.KatilmaZamani).HasColumnName("katilma_zamani");
        builder.Property(x => x.AyrilmaZamani).HasColumnName("ayrilma_zamani");
        builder.Property(x => x.SonOkunanMesajId).HasColumnName("son_okunan_mesaj_id");
        builder.Property(x => x.SessizeAlindiMi).HasColumnName("sessize_alindi_mi");
        builder.HasIndex(x => new { x.SohbetOdasiId, x.KullaniciId }).IsUnique().HasFilter("[ayrilma_zamani] IS NULL");
        builder.HasOne(x => x.SohbetOdasi).WithMany(x => x.Uyeler).HasForeignKey(x => x.SohbetOdasiId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Kullanici).WithMany().HasForeignKey(x => x.KullaniciId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.SonOkunanMesaj).WithMany().HasForeignKey(x => x.SonOkunanMesajId).OnDelete(DeleteBehavior.NoAction);
    }
}
