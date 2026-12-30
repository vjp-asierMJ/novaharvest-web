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

    // Valores de los filtros seleccionados en el formulario.
    public string? Text { get; private set; }
    public string? Category { get; private set; }
    public string? Village { get; private set; }
    public bool HideSoldOut { get; private set; }

    // Recibe los filtros enviados mediante GET y muestra los resultados.
    public void OnGet(string? text, string? category, string? village, bool hideSoldOut)
    {
        // Guardamos los valores recibidos para mantenerlos en el formulario.
        Text = text;
        Category = category;
        Village = village;
        HideSoldOut = hideSoldOut;

        // Obtenemos los excedentes que cumplen los filtros.
        Surpluses = Catalog.Search(text, category, village, hideSoldOut);
        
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