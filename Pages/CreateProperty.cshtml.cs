using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gabriel_Fiorini_DR4_TP3_.Pages;

public class CreatePropertyModel : PageModel
{
    private readonly ICityService _cityService;
    private readonly IPropertyService _propertyService;

    public CreatePropertyModel(ICityService cityService, IPropertyService propertyService)
    {
        _cityService = cityService;
        _propertyService = propertyService;
    }

    [BindProperty]
    public Property Property { get; set; } = new();

    public SelectList Cities { get; set; } = null!;

    public async Task OnGetAsync()
    {
        await LoadCitiesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // City e Country são só navegação; não vêm do formulário
        ModelState.Remove("Property.City");

        if (!ModelState.IsValid)
        {
            await LoadCitiesAsync();
            return Page();
        }

        await _propertyService.AddAsync(Property);
        return RedirectToPage("Index");
    }

    private async Task LoadCitiesAsync()
    {
        var cities = await _cityService.GetAllAsync();
        Cities = new SelectList(cities, nameof(City.Id), nameof(City.Name));
    }
}