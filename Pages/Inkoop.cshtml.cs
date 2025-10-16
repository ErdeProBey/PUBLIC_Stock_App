using Microsoft.AspNetCore.Mvc.RazorPages;
using PokeTradeTrackerWeb.Models;
using PokeTradeTrackerWeb;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

public class InkoopModel : PageModel
{
    public List<ProductInkoop> Inkopen { get; set; } = new();

    public void OnGet()
    {
        using var db = new TradeContext();
        Inkopen = db.ProductInkopen
            .Include(pi => pi.Product)
            .Include(pi => pi.Website)
            .Include(pi => pi.PaymentMethod)
            .Include(pi => pi.Email)
            .Include(pi => pi.Address)
            .ToList();
    }
}