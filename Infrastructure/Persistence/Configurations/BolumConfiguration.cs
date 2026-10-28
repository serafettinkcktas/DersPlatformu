using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class BolumConfiguration : IEntityTypeConfiguration<Bolum>
{
    public void Configure(EntityTypeBuilder<Bolum> builder)
    {
        builder.ToTable("bolum");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.Ad).HasColumnName("ad").IsRequired().HasMaxLength(150);
        builder.Property(x => x.Kod).HasColumnName("kod").IsRequired().HasMaxLength(30);
        builder.Property(x => x.OlusturulmaZamani).HasColumnName("olusturulma_zamani");
        builder.Property(x => x.FakulteId).HasColumnName("fakulte_id").IsRequired();
        builder.HasIndex(x => x.Kod).IsUnique();
    }
}
