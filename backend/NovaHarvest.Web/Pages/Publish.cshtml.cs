
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using NovaHarvest.Web.Models;

namespace NovaHarvest.Web.Pages;

// Modelo que gestiona la publicación de nuevos excedentes.
public class PublishModel : PageModel
{
    // Datos que recibe el formulario.
    [BindProperty]
    [Display(Name = "Producto")]
    public string Product { get; set; } = "";

    [BindProperty]
    [Display(Name = "Categoría")]
    public string Category { get; set; } = "";

    [BindProperty]
    [Display(Name = "Productor")]
    public string Producer { get; set; } = "";

    [BindProperty]
    [Display(Name = "Pueblo")]
    public string Village { get; set; } = "";

    [BindProperty]
    [Display(Name = "Fecha de cosecha")]
    public DateTime HarvestDate { get; set; }

    [BindProperty]
    [Display(Name = "Kilos disponibles")]
    public int AvailableKg { get; set; }

    [BindProperty]
    [Display(Name = "Precio por kg")]
    public decimal PricePerKg { get; set; }

    [BindProperty]
    [Display(Name = "Nota")]
    public string? Note { get; set; }

    // Muestra el formulario de publicación.
    public void OnGet()
    {
    }

    // Recibe los datos enviados mediante POST y añade el excedente.
    public IActionResult OnPost()
    {
        // Creamos un identificador para el nuevo excedente.
        int id = Catalog.Surpluses.Count + 1;

        // Añadimos el nuevo excedente al catálogo compartido.
        Catalog.Surpluses.Add(new Surplus(
            id,
            Product,
            Category,
            Producer,
            Village,
            HarvestDate,
            AvailableKg,
            0,
            PricePerKg,
            Note
        ));

        // Volvemos al catálogo después de publicar.
        return RedirectToPage("/Catalog");
    }
}
