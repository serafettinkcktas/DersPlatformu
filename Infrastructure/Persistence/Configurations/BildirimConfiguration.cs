using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class BildirimConfiguration : IEntityTypeConfiguration<Bildirim>
{
    public void Configure(EntityTypeBuilder<Bildirim> builder)
    {
        builder.ToTable("bildirim");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.KullaniciId).HasColumnName("kullanici_id");
        builder.Property(x => x.Baslik).HasColumnName("baslik").IsRequired().HasMaxLength(200);
        builder.Property(x => x.Icerik).HasColumnName("icerik").IsRequired();
        builder.Property(x => x.BildirimTuru).HasColumnName("bildirim_turu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.IlgiliKayitId).HasColumnName("ilgili_kayit_id");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.Property(x => x.OkunmaZamani).HasColumnName("okunma_zamani");
        builder.HasIndex(x => new { x.KullaniciId, x.OkunmaZamani, x.OlusturulmaZamani });
        builder.HasOne(x => x.Kullanici).WithMany().HasForeignKey(x => x.KullaniciId).OnDelete(DeleteBehavior.NoAction);
    }
}
