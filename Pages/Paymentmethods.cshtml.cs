using Microsoft.AspNetCore.Mvc.RazorPages;
using PokeTradeTrackerWeb.Models;
using PokeTradeTrackerWeb;
using System.Collections.Generic;
using System.Linq;

public class PaymentMethodsModel : PageModel
{
    public List<PaymentMethod> PaymentMethods { get; set; } = new();

    public void OnGet()
    {
        using var db = new TradeContext();
        PaymentMethods = db.PaymentMethods.ToList();
    }
}