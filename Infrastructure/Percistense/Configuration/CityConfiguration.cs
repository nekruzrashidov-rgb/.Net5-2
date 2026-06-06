using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Percistense.Configuration;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name)
            .IsRequired().HasMaxLength(30);
        builder.Property(c => c.Country)
            .IsRequired().HasMaxLength(40);
        builder.Property(c => c.Region)
            .IsRequired().HasMaxLength(50);
    }

}