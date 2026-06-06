using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Percistense.Configuration;

public class DealerConfiguration : IEntityTypeConfiguration<Dealer>
{
    public void Configure(EntityTypeBuilder<Dealer> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Name)
            .IsRequired().HasMaxLength(50);
        builder.HasIndex(d => d.Email)
            .IsUnique();
        builder.Property(d => d.Email)
            .IsRequired().HasMaxLength(40);
        builder.Property(d => d.Address)
            .IsRequired().HasMaxLength(40);
        builder.HasIndex(d => d.Phone)
            .IsUnique();
        builder.Property(d => d.Phone)
            .IsRequired().HasMaxLength(50);
        builder.HasOne(d => d.City)
            .WithMany(d => d.Dealers)
            .HasForeignKey(d => d.CityId);
    }

}