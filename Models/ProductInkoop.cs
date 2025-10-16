using System;

namespace PokeTradeTrackerWeb.Models;

public class ProductInkoop
{
    public int Id { get; set; }

    public int ProductId { get; set; }
    public Product? Product { get; set; }

    public int? WebsiteId { get; set; }
    public Website? Website { get; set; }

    public int? AddressId { get; set; }
    public Address? Address { get; set; }

    public int? EmailId { get; set; }
    public Email? Email { get; set; }

    public int? PaymentMethodId { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }

    public decimal? Price { get; set; }
    public string Currency { get; set; } = "EUR";
    public int Quantity { get; set; } = 0;
    public string? Location { get; set; }
    public string? Notes { get; set; }
    public DateTime? PurchaseDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}