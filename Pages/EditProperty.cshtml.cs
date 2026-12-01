using Gabriel_Fiorini_DR4_TP3_.Models;
using Gabriel_Fiorini_DR4_TP3_.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Gabriel_Fiorini_DR4_TP3_.Pages;

public class EditPropertyModel : PageModel
{
    private readonly IPropertyService _propertyService;

    public EditPropertyModel(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    public Property Property { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var property = await _propertyService.FindAsync(id);

        if (property == null)
        {
            return NotFound();
        }

        Property = property;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var property = await _propertyService.FindAsync(id);

        if (property == null)
        {
            return NotFound();
        }

        Property = property;

        // City é só navegação e não vem do formulário
        ModelState.Remove("Property.City");

        if (await TryUpdateModelAsync<Property>(
                property,
                nameof(Property),
                p => p.Name,
                p => p.PricePerNight))
        {
            await _propertyService.SaveChangesAsync();
            return RedirectToPage("Index");
        }

        return Page();
    }
}