using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_Data;
using Microsoft.EntityFrameworkCore;

namespace Gabriel_Fiorini_DR4_TP3_.Services;

public class CityService : ICityService
{
    private readonly CityBreaksContext _context;

    public CityService(CityBreaksContext context)
    {
        _context = context;
    }

    public async Task<List<City>> GetAllAsync()
    {
        return await _context.Cities
            .Include(c => c.Country)
            .Include(c => c.Properties.Where(p => p.DeletedAt == null))
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<City?> GetByNameAsync(string name)
    {
        
        return await _context.Cities
            .Include(c => c.Country)
            .Include(c => c.Properties.Where(p => p.DeletedAt == null))
            .FirstOrDefaultAsync(c =>
                EF.Functions.Collate(c.Name, "Latin1_General_CI_AI") == name);
    }
}