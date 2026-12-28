using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

// Modelo que proporciona los datos del excedente a la página.
public class SurplusModel : PageModel
{
    // Excedente que se obtiene mediante su identificador.
    public Surplus Surplus { get; private set; } = null!;

    public IActionResult OnGet(int id)
    {
        // Buscamos el excedente en el catálogo.
        Surplus? surplus = Catalog.FindById(id);

        if (surplus is null)
        {
            return NotFound();
        }

        Surplus = surplus;

        return Page();
    }
}

