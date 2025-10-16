using Microsoft.AspNetCore.Mvc.RazorPages;
using PokeTradeTrackerWeb.Models;
using PokeTradeTrackerWeb;
using System.Collections.Generic;
using System.Linq;

public class EmailsModel : PageModel
{
    public List<Email> Emails { get; set; } = new();

    public void OnGet()
    {
        using var db = new TradeContext();
        Emails = db.Emails.ToList();
    }
}