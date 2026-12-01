using Gabriel_Fiorini_DR4_TP3_.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gabriel_Fiorini_DR4_TP3_Data.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.Property(c => c.CountryCode)
               .HasColumnName("country_code");

        builder.Property(c => c.CountryName)
               .HasMaxLength(100)
               .HasColumnName("country_name");

        builder.HasData(
            new Country { Id = 1, CountryCode = "BR", CountryName = "Brasil" },
            new Country { Id = 2, CountryCode = "PT", CountryName = "Portugal" },
            new Country { Id = 3, CountryCode = "ES", CountryName = "Espanha" }
        );
    }
}