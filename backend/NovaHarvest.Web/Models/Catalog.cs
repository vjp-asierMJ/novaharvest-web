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
}