using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class TeslimDosyasiConfiguration : IEntityTypeConfiguration<TeslimDosyasi>
{
    public void Configure(EntityTypeBuilder<TeslimDosyasi> builder)
    {
        builder.ToTable("teslim_dosyasi");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.TeslimId).HasColumnName("teslim_id");
        builder.Property(x => x.DosyaAdi).HasColumnName("dosya_adi").IsRequired().HasMaxLength(255);
        builder.Property(x => x.DosyaAdresi).HasColumnName("dosya_adresi").IsRequired();
        builder.Property(x => x.DosyaBoyutu).HasColumnName("dosya_boyutu");
        builder.Property(x => x.MimeTuru).HasColumnName("mime_turu").IsRequired().HasMaxLength(100);
        builder.Property(x => x.YuklenmeZamani).HasColumnName("yuklenme_zamani");
        builder.HasOne(x => x.Teslim).WithMany(x => x.Dosyalar).HasForeignKey(x => x.TeslimId).OnDelete(DeleteBehavior.NoAction);
    }
}
