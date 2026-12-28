using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

// Modelo que prepara los datos del catálogo.
public class CatalogModel : PageModel
{
    // Lista de excedentes que se muestran en el catálogo.
    public List<Surplus> Surpluses { get; private set; } = [];

    // Valor total de los excedentes mostrados.
    public decimal TotalValue { get; private set; }

    // Kilos restantes agrupados por categoría.
    public Dictionary<string, int> KgByCategory { get; private set; } = [];

    public void OnGet()
    {
        // Obtenemos los excedentes del catálogo compartido.
        Surpluses = Catalog.Surpluses;

        // Calculamos el valor total de los excedentes.
        TotalValue = Surpluses.Sum(surplus => surplus.SurplusValue);

        // Agrupamos los kilos restantes por categoría.
        KgByCategory = Surpluses
            .GroupBy(surplus => surplus.Category)
            .ToDictionary(
                group => group.Key,
                group => group.Sum(surplus => surplus.RemainingKg)
            );
    }
}