using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_Data;
using Microsoft.EntityFrameworkCore;

namespace Gabriel_Fiorini_DR4_TP3_.Services;

public class PropertyService : IPropertyService
{

    public async Task<List<Property>> GetFilteredAsync(
    decimal? minPrice, decimal? maxPrice, string? cityName, string? propertyName)
    {
        IQueryable<Property> query = _context.Properties
            .Include(p => p.City)
                .ThenInclude(c => c.Country)
            .Where(p => p.DeletedAt == null);

        if (minPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(p => p.PricePerNight <= maxPrice.Value);
        }

        if (!string.IsNullOrWhiteSpace(cityName))
        {
            query = query.Where(p => p.City.Name.Contains(cityName));
        }

        if (!string.IsNullOrWhiteSpace(propertyName))
        {
            query = query.Where(p => p.Name.Contains(propertyName));
        }

        return await query
            .OrderBy(p => p.PricePerNight)
            .ToListAsync();
    }
    public async Task<Property?> FindAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);

        if (property == null || property.DeletedAt != null)
        {
            return null;
        }

        return property;
    }

    public async Task DeleteAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);

        if (property == null)
        {
            return;
        }

        property.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    private readonly CityBreaksContext _context;

    public PropertyService(CityBreaksContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Property property)
    {
        await _context.Properties.AddAsync(property);
        await _context.SaveChangesAsync();
    }
}