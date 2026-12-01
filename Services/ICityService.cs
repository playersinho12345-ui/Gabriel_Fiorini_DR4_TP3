using Gabriel_Fiorini_DR4_TP3_.Models;

namespace Gabriel_Fiorini_DR4_TP3_.Services;

public interface ICityService
{
    Task<List<City>> GetAllAsync();
    Task<City?> GetByNameAsync(string name);
}