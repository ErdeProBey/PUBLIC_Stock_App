using Microsoft.AspNetCore.Mvc.RazorPages;
using PokeTradeTrackerWeb;
using PokeTradeTrackerWeb.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class VerkoopModel : PageModel
{
    public List<ProductVerkoop> Verkopen { get; set; } = new();

    public void OnGet()
    {
        using var db = new TradeContext();
        Verkopen = db.ProductVerkopen
            .Include(pv => pv.Product)
            .ToList();
    }
}