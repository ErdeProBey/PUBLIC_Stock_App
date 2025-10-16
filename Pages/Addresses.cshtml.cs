using Microsoft.AspNetCore.Mvc.RazorPages;
using PokeTradeTrackerWeb.Models;
using PokeTradeTrackerWeb;
using System.Collections.Generic;
using System.Linq;

public class AddressesModel : PageModel
{
    public List<Address> Addresses { get; set; } = new();

    public void OnGet()
    {
        using var db = new TradeContext();
        Addresses = db.Addresses.ToList();
    }
}