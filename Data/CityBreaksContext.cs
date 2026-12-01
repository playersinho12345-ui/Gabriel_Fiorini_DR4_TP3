using Microsoft.EntityFrameworkCore;
using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_Data.Configurations;

namespace Gabriel_Fiorini_DR4_TP3_Data;

public class CityBreaksContext : DbContext
{
    public CityBreaksContext(DbContextOptions<CityBreaksContext> options)
        : base(options)
    {
    }

    public DbSet<Country> Countries { get; set; }
    public DbSet<City> Cities { get; set; }
    public DbSet<Property> Properties { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CountryConfiguration());
        modelBuilder.ApplyConfiguration(new CityConfiguration());
        modelBuilder.ApplyConfiguration(new PropertyConfiguration());
    }
}