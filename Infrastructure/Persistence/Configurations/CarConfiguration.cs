using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class CarConfiguration : IEntityTypeConfiguration<Car>
{
    public void Configure(EntityTypeBuilder<Car> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Model)
            .IsRequired()
            .HasMaxLength(100);
        
        builder.Property(c => c.ImageUrl)
            .HasMaxLength(500)
            .IsRequired(false);  

        builder.Property(c => c.Year)
            .IsRequired();

        builder.Property(c => c.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(c => c.Mileage)
            .IsRequired();

        builder.Property(c => c.Color)
            .HasMaxLength(50);

        builder.Property(c => c.FuelType)
            .HasMaxLength(50);

        builder.Property(c => c.Transmission)
            .HasMaxLength(50);

        builder.Property(c => c.Description)
            .HasMaxLength(500);
        
        builder.HasOne(c => c.Brand)
            .WithMany(b => b.Cars)
            .HasForeignKey(c => c.BrandId);

        builder.HasOne(c => c.Dealer)
            .WithMany(d => d.Cars)
            .HasForeignKey(c => c.DealerId);
    }
}