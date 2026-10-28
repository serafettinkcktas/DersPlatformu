using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class MesajEkiConfiguration : IEntityTypeConfiguration<MesajEki>
{
    public void Configure(EntityTypeBuilder<MesajEki> builder)
    {
        builder.ToTable("mesaj_eki");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.MesajId).HasColumnName("mesaj_id");
        builder.Property(x => x.DosyaAdi).HasColumnName("dosya_adi").IsRequired().HasMaxLength(255);
        builder.Property(x => x.DosyaAdresi).HasColumnName("dosya_adresi").IsRequired();
        builder.Property(x => x.MimeTuru).HasColumnName("mime_turu").IsRequired().HasMaxLength(100);
        builder.Property(x => x.DosyaBoyutu).HasColumnName("dosya_boyutu");
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.HasOne(x => x.Mesaj).WithMany(x => x.Ekler).HasForeignKey(x => x.MesajId).OnDelete(DeleteBehavior.NoAction);
    }
}
