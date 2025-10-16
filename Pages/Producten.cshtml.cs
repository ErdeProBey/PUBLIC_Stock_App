using Microsoft.AspNetCore.Mvc.RazorPages;
using PokeTradeTrackerWeb;
using PokeTradeTrackerWeb.Models;
using System.Collections.Generic;
using System.Linq;

public class ProductenModel : PageModel
{
    public List<Product> Producten { get; set; } = new();

    public void OnGet()
    {
        using var db = new TradeContext();
        Producten = db.Products.ToList();
    }
}