using Microsoft.AspNetCore.Mvc.RazorPages;
using NovaHarvest.Web.Models;


namespace NovaHarvest.Web.Pages;

public class IndexModel : PageModel
{
    // Datos que se mostrarán en el resumen de la portada.
    public int TotalSurpluses { get; private set; }
    public int AvailableCount { get; private set; }
    public int LowStockCount { get; private set; }
    public int SoldOutCount { get; private set; }
    public decimal TotalValue { get; private set; }
    public Surplus? MostUrgent { get; private set; }

    public void OnGet()
{
    // Calculamos el resumen del catálogo, primero lo llamamos para tomar los valores y no los por defecto.
    Catalog.CalculateSummary();

    // Obtenemos los resultados para mostrarlos en la portada.
    TotalSurpluses = Catalog.TotalSurpluses;
    AvailableCount = Catalog.AvailableCount;
    LowStockCount = Catalog.LowStockCount;
    SoldOutCount = Catalog.SoldOutCount;
    TotalValue = Catalog.TotalValue;
    MostUrgent = Catalog.MostUrgent;
}
}