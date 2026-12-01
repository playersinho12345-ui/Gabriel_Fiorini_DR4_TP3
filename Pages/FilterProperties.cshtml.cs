using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Gabriel_Fiorini_DR4_TP3_.Pages;

public class FilterPropertiesModel : PageModel
{
    private readonly IPropertyService _propertyService;

    public FilterPropertiesModel(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [BindProperty(SupportsGet = true)]
    public decimal? MinPrice { get; set; }

    [BindProperty(SupportsGet = true)]
    public decimal? MaxPrice { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CityName { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? PropertyName { get; set; }

    public List<Property> Results { get; set; } = new();

    public async Task OnGetAsync()
    {
        Results = await _propertyService.GetFilteredAsync(
            MinPrice, MaxPrice, CityName, PropertyName);
    }
}