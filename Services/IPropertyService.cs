using Gabriel_Fiorini_DR4_TP3_.Models;

namespace Gabriel_Fiorini_DR4_TP3_.Services;

public interface IPropertyService
{
    Task AddAsync(Property property);
    Task<Property?> FindAsync(int id);
    Task SaveChangesAsync();
    Task DeleteAsync(int id);
    Task<List<Property>> GetFilteredAsync(decimal? minPrice, decimal? maxPrice, string? cityName, string? propertyName);
}