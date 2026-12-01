using Gabriel_Fiorini_DR4_TP3_.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gabriel_Fiorini_DR4_TP3_Data.Configurations;

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Name)
               .HasMaxLength(150)
               .HasColumnName("property_name");

        builder.Property(p => p.PricePerNight)
               .HasColumnName("price_per_night");

        builder.Property(p => p.DeletedAt)
               .HasColumnName("deleted_at");

        builder.HasData(
            new Property { Id = 1, Name = "Apartamento em Copacabana", PricePerNight = 350.00m, CityId = 1 },
            new Property { Id = 2, Name = "Loft na Avenida Paulista", PricePerNight = 280.00m, CityId = 2 },
            new Property { Id = 3, Name = "Casa no Alfama", PricePerNight = 420.00m, CityId = 3 },
            new Property { Id = 4, Name = "Flat na Ribeira", PricePerNight = 310.00m, CityId = 4 },
            new Property { Id = 5, Name = "Apartamento no Gótico", PricePerNight = 390.00m, CityId = 5 },
            new Property { Id = 6, Name = "Studio na Gran Vía", PricePerNight = 360.00m, CityId = 6 }
        );
    }
}