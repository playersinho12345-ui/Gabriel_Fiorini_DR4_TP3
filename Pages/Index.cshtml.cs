using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Gabriel_Fiorini_DR4_TP3_.Pages;

public class IndexModel : PageModel
{
    private readonly ICityService _cityService;
    private readonly IPropertyService _propertyService;

    public IndexModel(ICityService cityService, IPropertyService propertyService)
    {
        _cityService = cityService;
        _propertyService = propertyService;
    }

    public List<City> Cities { get; set; } = new();

    public async Task OnGetAsync()
    {
        Cities = await _cityService.GetAllAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        await _propertyService.DeleteAsync(id);
        return RedirectToPage();
    }
}