using System;

namespace PokeTradeTrackerWeb.Models;

public class ProductVerkoop
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public decimal? VerkoopPrijs { get; set; }
    public string Currency { get; set; } = "EUR";
    public int AantalVerkocht { get; set; } = 1;
    public string? VerkoopLocatie { get; set; }
    public string? Notes { get; set; }
    public DateTime VerkoopDatum { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}