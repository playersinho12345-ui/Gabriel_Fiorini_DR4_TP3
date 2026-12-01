using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Gabriel_Fiorini_DR4_TP3_.Pages;

public class CityDetailsModel : PageModel
{
    private readonly ICityService _cityService;

    public CityDetailsModel(ICityService cityService)
    {
        _cityService = cityService;
    }

    public City City { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(string name)
    {
        var city = await _cityService.GetByNameAsync(name);

        if (city == null)
        {
            return NotFound();
        }

        City = city;
        return Page();
    }
}