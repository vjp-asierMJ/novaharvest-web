namespace NovaHarvest.Web.Models;

public static class Catalog
{
    public static readonly string[] Categories =
    [
        "Fruta",
        "Frutos secos",
        "Hortalizas"
    ];

    public static readonly string[] Villages =
    [
        "Cabezuela del Valle",
        "Jerte",
        "Navaconcejo",
        "Piornal",
        "Tornavacas",
        "Valdastillas"
    ];

    public static List<Surplus> Surpluses { get; } =
    [
        new(
            1,
            "Cereza Picota",
            "Fruta",
            "Huerta Los Castaños",
            "Cabezuela del Valle",
            DateTime.Today.AddDays(-2),
            343,
            120,
            3.20m,
            "<b>Recoger antes de las 14:00</b>"
        ),

        new(
            2,
            "Castaña",
            "Frutos secos",
            "Finca El Robledo",
            "Piornal",
            DateTime.Today.AddDays(-6),
            180,
            150,
            2.80m,
            null
        ),

        new(
            3,
            "Higo",
            "Fruta",
            "Casa Tomasa",
            "Navaconcejo",
            DateTime.Today.AddDays(-1),
            60,
            60,
            4.50m,
            "Muy maduros: ideales para mermelada"
        ),

        new(
            4,
            "Ciruela Claudia",
            "Fruta",
            "Huerta Los Castaños",
            "Cabezuela del Valle",
            DateTime.Today.AddDays(-5),
            95,
            20,
            1.90m,
            null
        ),

        new(
            5,
            "Pimiento",
            "Hortalizas",
            "Hermanos Sánchez",
            "Jerte",
            DateTime.Today.AddDays(-3),
            120,
            0,
            1.40m,
            "Calibre pequeño"
        ),

        new(
            6,
            "Nuez",
            "Frutos secos",
            "Finca El Robledo",
            "Tornavacas",
            DateTime.Today,
            45,
            5,
            6.00m,
            null
        )
    ];

    // Busca un excedente por su identificador que devuelve el excedente encontrado o null si no existe.
    public static Surplus? FindById(int id) =>
    Surpluses.FirstOrDefault(surplus => surplus.Id == id);

    // Filtra los excedentes por nombre de producto, categoría y pueblo.
    // También permite ocultar los excedentes que están agotados.
    public static List<Surplus> Search(
        string? text, string? category, string? village, bool hideSoldOut)
    {
        return Surpluses
            .Where(surplus =>
                (string.IsNullOrWhiteSpace(text) ||
                 surplus.Product.Contains(text, StringComparison.CurrentCultureIgnoreCase)) &&
                (string.IsNullOrEmpty(category) || surplus.Category == category) &&
                (string.IsNullOrEmpty(village) || surplus.Village == village) &&
                (!hideSoldOut || !surplus.IsSoldOut))
            .ToList();
    }

    // Datos generales del catálogo para el resumen de la portada.
    public static int TotalSurpluses { get; private set; }
    public static int AvailableCount { get; private set; }
    public static int LowStockCount { get; private set; }
    public static int SoldOutCount { get; private set; }
    public static decimal TotalValue { get; private set; }
    public static Surplus? MostUrgent { get; private set; }

    // Calcula los datos generales del catálogo.
    public static void CalculateSummary()
    {
        TotalSurpluses = 0;
        AvailableCount = 0;
        LowStockCount = 0;
        SoldOutCount = 0;
        TotalValue = 0;
        MostUrgent = null;

        foreach (Surplus surplus in Surpluses)
        {
            TotalSurpluses++;
            TotalValue += surplus.SurplusValue;

            if (surplus.StockStatus == "Disponible")
            {
                AvailableCount++;
            }
            else if (surplus.StockStatus == "¡Últimos kilos!")
            {
                LowStockCount++;
            }
            else if (surplus.StockStatus == "Agotado")
            {
                SoldOutCount++;
            }
            //Si no esta agotado y esta vacio o tiene menos dias para consumir, lo actualizamos.
            if (!surplus.IsSoldOut &&
                (MostUrgent is null ||
                 surplus.DaysToConsume < MostUrgent.DaysToConsume))
            {
                MostUrgent = surplus;
            }
        }
    }
}