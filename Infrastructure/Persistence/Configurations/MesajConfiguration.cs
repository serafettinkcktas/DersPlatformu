using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class MesajConfiguration : IEntityTypeConfiguration<Mesaj>
{
    public void Configure(EntityTypeBuilder<Mesaj> builder)
    {
        builder.ToTable("mesaj");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.SohbetOdasiId).HasColumnName("sohbet_odasi_id");
        builder.Property(x => x.GonderenId).HasColumnName("gonderen_id");
        builder.Property(x => x.Icerik).HasColumnName("icerik");
        builder.Property(x => x.MesajTuru).HasColumnName("mesaj_turu").HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.YanitlananMesajId).HasColumnName("yanitlanan_mesaj_id");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.Property(x => x.DuzenlenmeZamani).HasColumnName("duzenlenme_zamani");
        builder.Property(x => x.SilinmeZamani).HasColumnName("silinme_zamani");
        builder.HasIndex(x => new { x.SohbetOdasiId, x.OlusturulmaZamani });
        builder.HasOne(x => x.SohbetOdasi).WithMany(x => x.Mesajlar).HasForeignKey(x => x.SohbetOdasiId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.Gonderen).WithMany().HasForeignKey(x => x.GonderenId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(x => x.YanitlananMesaj).WithMany().HasForeignKey(x => x.YanitlananMesajId).OnDelete(DeleteBehavior.NoAction);
    }
}
