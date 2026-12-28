using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

// Modelo que proporciona los datos del excedente a la página.
public class SurplusModel : PageModel
{
    // Accedemos al primero de la lista de catalogo y lo guardamos en surplus.
    public Surplus Surplus { get; } = Catalog.Surpluses[0];
}

