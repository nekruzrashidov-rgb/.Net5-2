namespace Infrastructure.Percistense.Configuration;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CarConfigurations : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Model)
            .IsRequired().HasMaxLength(50);

        builder.Property(c => c.Color)
            .IsRequired().HasMaxLength(30);
        
        builder.HasOne(c => c.Brand)
            .WithMany(c => c.Cars)
            .HasForeignKey(c => c.BrandId);
        builder.HasOne(c => c.Dealer)
            .WithMany(c => c.Cars)
            .HasForeignKey(c => c.DealerId);
    }

}