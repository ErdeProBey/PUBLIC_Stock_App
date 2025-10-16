using Microsoft.AspNetCore.Mvc.RazorPages;
using PokeTradeTrackerWeb.Models;
using PokeTradeTrackerWeb;
using System.Collections.Generic;
using System.Linq;


public class WebsitesModel : PageModel
{
    public List<Website> Websites { get; set; } = new();

    public void OnGet()
    {
        using var db = new TradeContext();
        Websites = db.Websites.ToList();
    }
}