using Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class FakulteConfiguration : IEntityTypeConfiguration<Fakulte>
{
    public void Configure(EntityTypeBuilder<Fakulte> builder)
    {
        builder.ToTable("fakulte");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.Ad).HasColumnName("ad").IsRequired().HasMaxLength(150);
        builder.HasIndex(x => x.Ad).IsUnique();
        builder.HasMany(x => x.Bolumler).WithOne(x => x.Fakulte).HasForeignKey(x => x.FakulteId).OnDelete(DeleteBehavior.NoAction);
    }
}
