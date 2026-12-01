using Gabriel_Fiorini_DR4_TP3_.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gabriel_Fiorini_DR4_TP3_Data.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(c => c.Name)
               .HasColumnName("city_name");

        builder.HasData(
            new City { Id = 1, Name = "Rio de Janeiro", CountryId = 1 },
            new City { Id = 2, Name = "São Paulo", CountryId = 1 },
            new City { Id = 3, Name = "Lisboa", CountryId = 2 },
            new City { Id = 4, Name = "Porto", CountryId = 2 },
            new City { Id = 5, Name = "Barcelona", CountryId = 3 },
            new City { Id = 6, Name = "Madri", CountryId = 3 }
        );
    }
}