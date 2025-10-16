using System;
using System.Collections.Generic;

namespace PokeTradeTrackerWeb.Models;

public class Email
{
    public int Id { get; set; }
    public string? Address { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<Product> Products { get; set; } = new();
}
