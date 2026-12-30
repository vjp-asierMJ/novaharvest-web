namespace NovaHarvest.Web.Models;

public class Surplus(
    int id,
    string product,
    string category,
    string producer,
    string village,
    DateTime harvestDate,
    int availableKg,
    int reservedKg,
    decimal pricePerKg,
    /* Puede estar vacio, null */
    string? note)
{
    //Añado el id y la categoria
    public int Id { get; init; } = id;
    public string Product { get; init; } = product;
    public string Category { get; init; } = category;
    public string Producer { get; init; } = producer;
    public string Village { get; init; } = village;
    public DateTime HarvestDate { get; init; } = harvestDate;
    public int AvailableKg { get; init; } = availableKg;
    public int ReservedKg { get; init; } = reservedKg;
    public decimal PricePerKg { get; init; } = pricePerKg;
    public string? Note { get; init; } = note;


    // Centralizamos todos los cálculos.

    private const decimal SurplusDiscount = 0.30m;
    private const int BoxKg = 5;
    private const int ShelfLifeDays = 7;
    private const int LowStockKg = 50;

    public decimal SurplusPrice => PricePerKg * (1 - SurplusDiscount);

    public int RemainingKg => AvailableKg - ReservedKg;

    public int Boxes => RemainingKg / BoxKg;

    public int LooseKg => RemainingKg % BoxKg;

    public decimal SurplusValue => RemainingKg * SurplusPrice;

    public DateTime ConsumeBefore => HarvestDate.AddDays(ShelfLifeDays);

    public int DaysToConsume => (ConsumeBefore - DateTime.Today).Days;

    public string StockStatus => RemainingKg switch
    {
        0 => "Agotado",
        < LowStockKg => "¡Últimos kilos!",
        _ => "Disponible"
    };

    public bool IsUrgent => DaysToConsume <= 2 && RemainingKg > 0;

    public bool IsSoldOut => RemainingKg == 0;
}



